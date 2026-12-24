"""Stained-glass renderer: shapely pieces -> SVG passes (chromium) -> numpy glass + lead shading -> PNG."""
import math, random, numpy as np, io
from shapely.geometry import Polygon, LineString, Point, box, MultiPolygon
from shapely.ops import unary_union
from shapely import affinity as af
from scipy import ndimage as nd
from PIL import Image

def rgb(h): h=h.lstrip('#'); return np.array([int(h[i:i+2],16) for i in (0,2,4)],float)
def hx(c): return '#%02x%02x%02x'%tuple(int(max(0,min(255,v))) for v in c)
def mix(a,b,t): return hx(rgb(a)*(1-t)+rgb(b)*t)
def ramp(stops,t):
    t=max(stops[0][0],min(stops[-1][0],t))
    for (a,ca),(b,cb) in zip(stops,stops[1:]):
        if t<=b: return mix(ca,cb,(t-a)/(b-a) if b>a else 0)
    return stops[-1][1]
def pol(cx,cy,r,a): a=math.radians(a); return (cx+r*math.cos(a),cy+r*math.sin(a))
def arc(cx,cy,r,a0,a1,n=None):
    n=n or max(4,int(abs(a1-a0)*r/180)+4)
    return [pol(cx,cy,r,a0+(a1-a0)*i/n) for i in range(n+1)]
def wedge(cx,cy,r0,r1,a0,a1):
    return Polygon(arc(cx,cy,r1,a0,a1)+(arc(cx,cy,r0,a1,a0) if r0>0 else [(cx,cy)]))
def bez(p0,p1,p2,p3,n=24):
    return [tuple((1-t)**3*a+3*(1-t)**2*t*b+3*(1-t)*t*t*c+t**3*d for a,b,c,d in zip(p0,p1,p2,p3)) for t in [i/n for i in range(n+1)]]
def path(start,*segs,n=24):
    """segs: (x,y) line or (c1,c2,p) cubic"""
    pts=[start]
    for s in segs:
        if isinstance(s[0],tuple): pts+=bez(pts[-1],s[0],s[1],s[2],n)[1:]
        else: pts.append(s)
    return pts
def poly(*a,**k): return Polygon(path(*a,**k)).buffer(0)
def mirror(g,cx=50): return af.scale(g,-1,1,origin=(cx,0))
def disc(x,y,r): return Point(x,y).buffer(r,quad_segs=48)
def ring(x,y,r1,r0): return disc(x,y,r1).difference(disc(x,y,r0))
def taper(pts,w0,w1):
    P=np.array(pts,float); T=np.gradient(P,axis=0); T/=np.linalg.norm(T,axis=1)[:,None]+1e-9
    N=np.c_[-T[:,1],T[:,0]]; w=np.linspace(w0,w1,len(P))[:,None]/2
    return Polygon(np.r_[P+N*w,(P-N*w)[::-1]]).buffer(0)
def star(x,y,R,r,n,rot=-90):
    return Polygon([pol(x,y,R if i%2==0 else r,rot+180*i/n) for i in range(2*n)])
def leaf(x,y,L,W,ang,bend=.12):
    """returns (half,half) of a pointed elven leaf starting at x,y"""
    top=bez((0,0),(L*.25,-W*.75),(L*.8,-W*.62+bend*L*.3),(L,bend*L*.6)); mid=bez((0,0),(L*.35,bend*L*.05),(L*.7,bend*L*.25),(L,bend*L*.6))
    bot=bez((0,0),(L*.25,W*.75),(L*.82,W*.62+bend*L*.35),(L,bend*L*.6))
    big=lambda q:max(getattr(q,'geoms',[q]),key=lambda z:z.area)
    f=lambda a,b:af.translate(af.rotate(big(Polygon(a+b[::-1]).buffer(0)).simplify(.05),ang,origin=(0,0)),x,y)
    return f(top,mid),f(bot,mid)

class Panel:
    def __init__(s,w,h,lead=4): s.w,s.h,s.lead,s.it=w,h,lead,[]
    def add(s,g,col,lead=None,clip=None):
        """lead None=default width, 0=painted detail without came"""
        if clip is not None: g=g.intersection(clip)
        if g.is_empty: return
        s.it.append((g,col,s.lead if lead is None else lead))
    def star2(s,x,y,R,r,n,c1,c2,rot=-90,lead=None):
        """faceted star: each point split light/dark"""
        for i in range(n):
            a=rot+360*i/n; tip=pol(x,y,R,a); l=pol(x,y,r,a-180/n); q=pol(x,y,r,a+180/n)
            s.add(Polygon([(x,y),l,tip]),c1,lead); s.add(Polygon([(x,y),q,tip]),c2,lead)
    def svg(s,mode):
        o=[]
        for g,c,l in s.it:
            gs=getattr(g,'geoms',[g]); d=''
            for q in gs:
                if q.geom_type!='Polygon': continue
                for rg in [q.exterior,*q.interiors]: d+='M'+'L'.join('%.2f %.2f'%p[:2] for p in rg.coords)+'Z'
            if not d: continue
            if mode=='col': st=f'fill="{c}"'
            elif mode=='lead': st='fill="#fff"'+(f' stroke="#000" stroke-width="{l}" stroke-linejoin="round"' if l else '')
            else: st='fill="#000"'+(f' stroke="#000" stroke-width="{l}"' if l else '')
            if mode=='lead' and not l: continue
            o.append(f'<path fill-rule="evenodd" d="{d}" {st}/>')
        return f'<svg xmlns="http://www.w3.org/2000/svg" width="{s.w}" height="{s.h}" style="display:block">{"".join(o)}</svg>'

_b=None
def browser():
    global _b
    if not _b:
        from playwright.sync_api import sync_playwright
        _b=sync_playwright().start().chromium.launch()
    return _b
def raster(svg,w,h,S,bg):
    c=browser().new_context(viewport={'width':math.ceil(w),'height':math.ceil(h)},device_scale_factor=S); p=c.new_page()
    p.set_content(f'<body style="margin:0;background:{bg}">{svg}'); b=p.screenshot(omit_background=True); c.close()
    return Image.open(io.BytesIO(b)).convert('RGBA')
def blur(a,s,q=4):
    """wide blur at reduced size"""
    if s<6: return nd.gaussian_filter(a,(s,s)+(0,)*(a.ndim-2))
    H,W=a.shape[:2]; f=lambda c:Image.fromarray(c.astype(np.float32)).resize((max(2,W//q),max(2,H//q)),Image.BILINEAR)
    ch=[a] if a.ndim==2 else [a[...,i] for i in range(a.shape[2])]
    r=[np.asarray(Image.fromarray(nd.gaussian_filter(np.asarray(f(c)),s/q)).resize((W,H),Image.BICUBIC)) for c in ch]
    return r[0] if a.ndim==2 else np.stack(r,-1)
def noise(H,W,sy,sx,rs):
    n=rs.standard_normal((max(4,int(H/max(1,sy/2))),max(4,int(W/max(1,sx/2))))).astype(np.float32)
    n=nd.gaussian_filter(n,1.); n=np.asarray(Image.fromarray(n).resize((W,H),Image.BICUBIC)); return (n-n.mean())/(n.std()+1e-6)

def render(P,out,S=2,lights=(),ambient=.72,bloom=.35,seed=1,leadcol='#0b161c',rim='#c9a765',jit=.10,shadow=0,final=1,rimk=.55,tex=1.):
    """lights: (x,y,radius,gain) in panel units"""
    rs=np.random.RandomState(seed); w,h=P.w,P.h
    col=np.asarray(raster(P.svg('col'),w,h,S,'#000')).astype(np.float32)[...,:3]/255
    lm=1-np.asarray(raster(P.svg('lead'),w,h,S,'#fff').convert('L')).astype(np.float32)/255
    al=np.asarray(raster(P.svg('a'),w,h,S,'transparent'))[...,3].astype(np.float32)/255
    H,W=lm.shape; lab,n=nd.label(lm<.5)
    j=1+rs.randn(n+1)*jit; hue=1+rs.randn(n+1,3)*jit*.35
    yy,xx=np.mgrid[0:H,0:W].astype(np.float32)
    ang=rs.rand(n+1)*6.28; idx=np.arange(1,n+1); c=np.array(nd.center_of_mass(np.ones_like(lab),lab,idx)) if n else np.zeros((0,2)); c=np.vstack([[0,0],c])
    sz=np.sqrt(np.bincount(lab.ravel(),minlength=n+1))+8
    g=((xx-c[lab,1])*np.cos(ang)[lab]+(yy-c[lab,0])*np.sin(ang)[lab])/sz[lab]
    d=nd.distance_transform_edt(lm<.5).astype(np.float32)/S
    t=1+tex*(.055*noise(H,W,60*S,9*S,rs)+.05*noise(H,W,14*S,5*S,rs)+.03*noise(H,W,3*S,2*S,rs))
    L=np.full((H,W),ambient,np.float32)
    for x,y,r,k in lights: L+=k*np.exp(-(((xx/S-x)**2+(yy/S-y)**2)/(2*r*r)))
    pc=col[np.clip(c[:,0],0,H-1).astype(int),np.clip(c[:,1],0,W-1).astype(int)].min(1); k_=np.where(pc>.6,.25,1.); j=1+(j-1)*k_; hue=1+(hue-1)*k_[:,None]
    m=j[lab]*(1+.16*np.clip(g,-1.2,1.2))*t*(1-.42*np.exp(-d/3.2))*L
    glass=col*m[...,None]*hue[lab].astype(np.float32)
    # glass pushes to white when over-lit
    over=np.clip(glass-1,0,None).sum(-1,keepdims=True); glass=np.clip(glass+over*.5,0,1)
    b=blur(glass*(1-lm)[...,None],16*S)
    # lead came: rounded profile lit from the top-left
    p=nd.gaussian_filter(lm,.9*S); gy,gx=np.gradient(p); hi=np.clip((gx*.6+gy*.8)*3.2*S,0,1)
    lead=(rgb(leadcol)/255)[None,None]+hi[...,None]*(rgb(rim)/255)*rimk+b*.35
    img=glass*(1-lm)[...,None]+lead*lm[...,None]
    img=1-(1-np.clip(img,0,1))*(1-np.clip(b*bloom,0,1))
    a=al
    if shadow:
        sh=np.clip(blur(np.roll(al,int(6*S),0),shadow*S)*.75,0,1); A=al+sh*(1-al)
        img=img*(al/np.maximum(A,1e-4))[...,None]+(np.array([.02,.05,.07]))*(1-al/np.maximum(A,1e-4))[...,None]; a=A
    o=(np.clip(np.dstack([img,a]),0,1)*255).astype(np.uint8)
    im=Image.fromarray(o,'RGBA')
    if final: im=im.resize((int(round(w*final)),int(round(h*final))),Image.LANCZOS)
    im.save(out); print(out,im.size,n,'pieces')
