"""Stained-glass engine: panes (shapely polygon + colour) -> SVG with lead, light and paint.
Do not edit while drawing icons: every number of the style lives here. Read RULES.md first."""
import re,math,random,subprocess,os,glob,zlib
import numpy as np,cv2
from shapely.geometry import Polygon,LineString,Point,MultiPolygon,box
from shapely.ops import unary_union,polygonize
from shapely.prepared import prep
from shapely import affinity as AF
HERE=os.path.dirname(os.path.abspath(__file__))
OWN=HERE+'/../own/'; GAME=os.path.join(os.environ.get('GAME_ICONS','game-icons/icons'),''); _src={}
def src(name):
    """the old one-colour drawing of a picture; same choice between authors as the game's build.py"""
    name=name.split('~')[0]
    if not _src:
        for f in sorted(glob.glob(GAME+'**/*.svg',recursive=True)):
            a=os.path.relpath(f,GAME).split(os.sep)[0]; n=os.path.basename(f)[:-4]
            if a!='badges' and (n not in _src or a in('lorc','delapouite') and _src[n][0]!='lorc'): _src[n]=(a,f)
        for f in glob.glob(OWN+'*.svg'): _src[os.path.basename(f)[:-4]]=('own',f)
    return _src[name][1]
LEAD='#0b1020'; SHEEN='#a9b2c9'; W_IN=11; W_OUT=11
C=dict(ruby='#d81c3c',wine='#8e1236',rose='#ff6d78',flame='#f4601e',amber='#ff9d1c',gold='#ffc93c',straw='#ffe48a',cream='#fff3d2',
 lime='#a4ee48',leaf='#4cc85a',emerald='#1c9a5c',moss='#12603f',mint='#a8f2c4',
 aqua='#7fe6e0',teal='#22a9b0',petrol='#126277',ice='#d6f1ff',sky='#58b6f4',azure='#2b78e0',cobalt='#2744c0',navy='#1c2478',
 lilac='#cdb0ff',violet='#9258f0',purple='#6530c8',indigo='#3b1f92',night='#241560',magenta='#c63cc0',pink='#ff9ed0',
 steel='#a9c4e0',slate='#6480b4',brown='#a0592c',umber='#643420',
 peach='#ffc79a',tan='#dd9058',bronze='#9c5a34',cocoa='#6e3b26',wood='#c07c3c',leather='#ad6432',stone='#a3adc6',rock='#69739a',
 fur='#b98a5e',fog='#c9d4ea',storm='#4a5c94',copper='#e0834a',bone='#ffeccb',paper='#fff3d2')
def rgb(h):
    h=C.get(h,h); return [int(h[i:i+2],16)/255 for i in(1,3,5)]
def hx(c): return '#'+''.join('%02x'%round(max(0,min(1,v))*255) for v in c)
def mix(a,b,t): return [x*(1-t)+y*t for x,y in zip(a,b)]
def polys(g):
    if g.is_empty: return []
    if g.geom_type=='Polygon': return [g]
    return [p for x in getattr(g,'geoms',[]) for p in polys(x)]
# ---------- drawing helpers
def P(s,n=14):
    """absolute M L C Q Z path -> polygon"""
    pts=[];cur=None
    for cmd,a in re.findall(r'([MLCQZ])([^MLCQZ]*)',s):
        v=[float(x) for x in re.findall(r'-?[\d.]+',a)]; q=[(v[i],v[i+1]) for i in range(0,len(v),2)]
        if cmd in'ML': pts+=q
        else:
            k=3 if cmd=='C' else 2
            for i in range(0,len(q),k) if cmd!='Z' else []:
                b=[pts[-1]]+q[i:i+k]
                for j in range(1,n+1):
                    t=j/n;u=1-t
                    w=[u**3,3*u*u*t,3*u*t*t,t**3] if k==3 else [u*u,2*u*t,t*t]
                    pts.append((sum(a*c[0] for a,c in zip(w,b)),sum(a*c[1] for a,c in zip(w,b))))
    g=Polygon(pts); return g if g.is_valid else g.buffer(0)
def circ(x,y,r,ry=None):
    g=Point(0,0).buffer(1,24); return AF.translate(AF.scale(g,r,ry or r,origin=(0,0)),x,y)
def cap(x1,y1,x2,y2,w): return LineString([(x1,y1),(x2,y2)]).buffer(w/2)
def star(x,y,R,r,n=4,a=-90):
    return Polygon([(x+(R if i%2==0 else r)*math.cos(math.radians(a+180*i/n)),y+(R if i%2==0 else r)*math.sin(math.radians(a+180*i/n))) for i in range(2*n)])
def bow(a,b,k=.0,n=10):
    (x1,y1),(x2,y2)=a,b; mx,my=(x1+x2)/2-(y2-y1)*k*2,(y1+y2)/2+(x2-x1)*k*2
    return LineString([((1-t)**2*x1+2*t*(1-t)*mx+t*t*x2,(1-t)**2*y1+2*t*(1-t)*my+t*t*y2) for t in [i/n for i in range(n+1)]])
def cutby(poly,lines):
    """split polygon along lines (each long enough to cross it)"""
    net=unary_union([poly.boundary]+list(lines)); pp=prep(poly.buffer(.05))
    return [q for q in polygonize(net) if pp.contains(q.representative_point()) and q.area>60]
def rays(x,y,angs,r=700,r0=0): return [LineString([(x+r0*math.cos(math.radians(a)),y+r0*math.sin(math.radians(a))),(x+r*math.cos(math.radians(a)),y+r*math.sin(math.radians(a)))]) for a in angs]
class Icon:
    """add() paints shapes back to front; later shapes cut into earlier ones, like a cartoon being cut into glass"""
    def __init__(s,name='',focus=(190,140),seed=1): s.name=name;s.f=focus;s.p=[];s.paint=[];s.small=None;s.lead=LEAD;s.r=random.Random(seed);s.wi=W_IN;s.over='';s.halo=.6;s.hot=('cream','straw','gold','bone','paper','peach');s.tex=zlib.crc32(name.encode())%89+1;s.keep=False;s.marks=[]
    def add(s,shape,cols,cuts=(),order=None,group=None):
        """cols: one colour or list handed out to the cut pieces (by distance from the light, near first)"""
        parts=[]
        for q in polys(shape): parts+=cutby(q,cuts) if cuts else [q]
        s.p=[(d,c,g) for p,c,g in s.p for d in polys(p.difference(shape.buffer(.01))) if d.area>150]
        if isinstance(cols,str): cols=[cols]
        parts.sort(key=order or (lambda q:Point(s.f).distance(q.centroid)))
        for i,q in enumerate(parts): s.p.append((q,cols[min(i,len(cols)-1)] if order else cols[int(i*len(cols)/len(parts))],group or cols[len(cols)//2]))
        return s
    def behind(s,shape,cols,cuts=(),group=None):
        """an aura or background: goes only where there is no glass yet"""
        old=s.p; s.p=[]; s.add(shape.difference(unary_union([p.buffer(.05) for p,_,_ in old])) if old else shape,cols,cuts,group=group); s.p=[x for x in s.p if x[0].area>150]+old; return s
    def cut(s,lines,where=None):
        """extra lead lines through panes that already exist (where: only inside this shape)"""
        s.p=[(q,c,g) for p,c,g in s.p for q in (cutby(p,lines) if where is None or where.contains(p.representative_point()) else [p])]; return s
    def paint_at(s,xy,col):
        """new colour for the pane under a point"""
        s.p=[(p,col if p.contains(Point(xy)) else c,col if p.contains(Point(xy)) else g) for p,c,g in s.p]; return s
    def mark(s,shape,col='#0b0720'):
        """dark painted detail on top of the glass (pupil, mouth line); keep it at least 9 wide"""
        s.marks.append((shape,col)); return s
    def put(s,part,x=256,y=256,size=470,rot=0,flip=False,col=None,cuts=None,grip=False,group=None):
        """places a shared piece: centre (or its grip) at x,y; size = its longest side; col={'old colour':'new'}; cuts=False: whole panes"""
        x0,y0,x1,y1=part.bounds(); k=size/max(x1-x0,y1-y0); ox,oy=part.grip if grip and part.grip else((x0+x1)/2,(y0+y1)/2)
        def T(g):
            g=AF.translate(g,-ox,-oy); g=AF.scale(g,-k if flip else k,k,origin=(0,0)); return AF.translate(AF.rotate(g,rot,origin=(0,0)),x,y)
        m=lambda c:(col or {}).get(c,c)
        for sh,cs,cu,g in part.l:
            q=T(sh); cs=[m(c) for c in ([cs] if isinstance(cs,str) else cs)]
            use=cu if cuts is not False and (cuts or q.area/(len(cu)+1)>1100) else ()
            s.add(q,cs,[T(l) for l in use],group=group or (m(g) if g else None))
        for sh,c in part.marks:
            q=T(sh)
            if q.area>50: s.marks.append((q,m(c)))
        return s
    def bounds(s): return unary_union([p for p,_,_ in s.p]).bounds
    def fit(s,size=472):
        """moves and scales the whole picture to fill the box (run.py does this for every icon that is not .keep)"""
        x0,y0,x1,y1=s.bounds(); k=size/max(x1-x0,y1-y0); T=lambda g:AF.translate(AF.scale(AF.translate(g,-(x0+x1)/2,-(y0+y1)/2),k,k,origin=(0,0)),256,256)
        s.p=[(T(p),c,g) for p,c,g in s.p]; s.marks=[(T(p),c) for p,c in s.marks]; s.f=T(Point(s.f)).coords[0]
        if s.small: s.small=[(T(p),c) for p,c in s.small]
        return s.clean()
    def clean(s):
        """crumbs left between shapes join a neighbour of the same kind, or vanish into the lead"""
        for p,c,g in sorted(s.p,key=lambda x:x[0].area):
            if p.area>=500 or (p.area>=200 and not p.buffer(-6.5).is_empty): continue
            i=next((k for k,x in enumerate(s.p) if x[0] is p),None)
            if i is None: continue
            s.p.pop(i); b=p.buffer(.4)
            n=[(b.intersection(q).area,k) for k,(q,_,h) in enumerate(s.p) if h==g and b.intersects(q)]
            if n and max(n)[0]>2: k=max(n)[1]; q,cc,h=s.p[k]; s.p[k]=(max(polys(unary_union([q,b]).buffer(.4).buffer(-.4)),key=lambda z:z.area),cc,h)
        return s
    def lint(s):
        """what the eye of the art director would complain about, as far as numbers can tell"""
        w=[];n=len(s.p);A=sum(p.area for p,_,_ in s.p);by={}
        for p,c,_ in s.p: by[c]=by.get(c,0)+p.area
        x0,y0,x1,y1=s.bounds()
        if min(x0,y0)<8 or max(x1,y1)>504: w.append('sticks out of the box')
        if max(x1-x0,y1-y0)<440: w.append('too small in the box')
        if min(x1-x0,y1-y0)<190: w.append('thin strip: tilt it or make it bolder')
        if n<5: w.append(f'only {n} panes')
        if n>40: w.append(f'{n} panes, too busy')
        t=sum(1 for p,_,_ in s.p if p.buffer(-6).is_empty or p.area<420)
        if t>3: w.append(f'{t} slivers')
        if len(by)<3: w.append(f'only {len(by)} colours')
        lum=sum((.3*rgb(c)[0]+.59*rgb(c)[1]+.11*rgb(c)[2])*a for c,a in by.items())/A
        if lum<.26: w.append('too dark for the discs')
        if max(by.values())/A>.72: w.append('one colour dominates, looks flat')
        if A<52000: w.append('little glass, too airy at 54')
        return w
class Part:
    """a shared piece: layers of (shape, colours, cuts, group) drawn back to front in any coordinates"""
    def __init__(s,grip=None): s.l=[];s.marks=[];s.grip=grip
    def add(s,shape,cols,cuts=(),group=None): s.l.append((shape,cols,list(cuts),group)); return s
    def mark(s,shape,col='#0b0720'): s.marks.append((shape,col)); return s
    def bounds(s): return unary_union([q for q,_,_,_ in s.l]).bounds
    def put(s,part,x,y,size,rot=0,flip=False,col=None):
        t=Icon('tmp'); x0,y0,x1,y1=part.bounds(); k=size/max(x1-x0,y1-y0); ox,oy=(x0+x1)/2,(y0+y1)/2
        T=lambda g:AF.translate(AF.rotate(AF.scale(AF.translate(g,-ox,-oy),-k if flip else k,k,origin=(0,0)),rot,origin=(0,0)),x,y); m=lambda c:(col or {}).get(c,c)
        for sh,cs,cu,g in part.l: s.l.append((T(sh),m(cs) if isinstance(cs,str) else [m(c) for c in cs],[T(l) for l in cu],m(g) if g else None))
        s.marks+=[(T(q),m(c)) for q,c in part.marks]; return s
# ---------- curves
def curve(pts,closed=False,n=10):
    """smooth line through points; a point written (x,y,1) is a sharp corner"""
    N=len(pts);out=[]
    for i in range(N if closed else N-1):
        a,b=pts[i],pts[(i+1)%N]; pa=pts[i-1] if closed or i>0 else a; nb=pts[(i+2)%N] if closed or i+2<N else b
        ta=(0,0) if len(a)>2 else((b[0]-pa[0])/6,(b[1]-pa[1])/6); tb=(0,0) if len(b)>2 else((nb[0]-a[0])/6,(nb[1]-a[1])/6)
        c=(a[0]+ta[0],a[1]+ta[1]);d=(b[0]-tb[0],b[1]-tb[1])
        for j in range(n):
            t=j/n;u=1-t; out.append(tuple(u**3*a[k]+3*u*u*t*c[k]+3*u*t*t*d[k]+t**3*b[k] for k in(0,1)))
    if not closed: out.append(tuple(pts[-1][:2]))
    return out
def S(pts,n=10):
    """smooth closed shape through points; (x,y,1) = corner"""
    g=Polygon(curve(pts,True,n)); return g if g.is_valid else max(polys(g.buffer(0)),key=lambda q:q.area)
def line(*pts): return LineString(curve(list(pts)))
def tube(pts,w,n=10):
    """limb, tail, tentacle, branch: smooth line with a width at every point (one number or a list)"""
    c=curve(pts,n=n); m=len(pts)-1; ws=w if isinstance(w,(list,tuple)) else[w]*(m+1)
    if len(ws)!=m+1: ws=[ws[0]+(ws[-1]-ws[0])*i/m for i in range(m+1)]
    W=[]
    for i in range(len(c)):
        t=min(i/n,m-1e-6);k=int(t);W.append((ws[k]*(1-t+k)+ws[k+1]*(t-k))/2)
    L=[]
    for (a,b,r,q) in zip(c,c[1:],W,W[1:]): L.append(unary_union([Point(a).buffer(max(r,.6),12),Point(b).buffer(max(q,.6),12)]).convex_hull)
    return unary_union(L).simplify(.3)
def across(pts,ts,w=90,k=.08):
    """lead lines across a tube, at fractions ts of its length"""
    l=LineString(curve(pts)); o=[]
    for t in ts:
        a,b=l.interpolate(max(0,t-.01),True),l.interpolate(min(1,t+.01),True); d=math.hypot(b.x-a.x,b.y-a.y) or 1; nx,ny=-(b.y-a.y)/d*w/2,(b.x-a.x)/d*w/2; o.append(bow((a.x+nx,a.y+ny),(a.x-nx,a.y-ny),k))
    return o
def tilt(g,a,o=(256,256)): return AF.rotate(g,a,origin=o)
def move(g,x,y): return AF.translate(g,x,y)
def grow(g,k,o=(256,256)): return AF.scale(g,k,k,origin=o)
def mirror(g): return AF.scale(g,-1,1,origin=(256,256))
def ds(g,d=1):
    o=''
    for p in polys(g):
        for ring in [p.exterior]+list(p.interiors):
            c=list(ring.coords)[:-1]; o+='M'+'L'.join(f'{round(x,d):g} {round(y,d):g}' for x,y in c)+'Z'
    return o
def mk(ic): return ''.join(f'<path fill-rule="evenodd" d="{ds(g)}" fill="{hx(rgb(c))}"/>' for g,c in ic.marks)
def render(ic,out):
    U=unary_union([p.buffer(.3) for p,_,_ in ic.p]); rim=U.boundary.buffer(1.2)
    net=unary_union([p.boundary for p,_,_ in ic.p]).difference(rim)
    came=net.buffer(ic.wi/2)
    body=U.buffer(W_OUT,join_style=1).buffer(5).buffer(-5)
    G=[];D=[];X=[];HI=[];fx,fy=ic.f
    for i,(p,c,_) in enumerate(ic.p):
        g=p.difference(came); g=g.buffer(-1.6).buffer(2.2).intersection(p).simplify(.35)
        if g.is_empty or g.area<40: continue
        b=rgb(c); j=ic.r.uniform(-.05,.05); b=[v*(1+j) for v in b]
        lum=.3*b[0]+.59*b[1]+.11*b[2]
        hot=mix(b,[1,.97,.82],.42 if lum>.35 else .28); deep=[v**1.3*.86 for v in b] if lum<.75 else mix(b,rgb('#c98a4a'),.38)
        hp=np.array(g.convex_hull.exterior.coords); cx,cy=p.centroid.coords[0]; ext=np.hypot(hp[:,0]-cx,hp[:,1]-cy).max()
        vx,vy=fx-cx,fy-cy; L=math.hypot(vx,vy) or 1; k=min(L,ext*.45)/L; cx+=vx*k; cy+=vy*k
        r=np.hypot(hp[:,0]-cx,hp[:,1]-cy).max()
        D.append(f'<radialGradient id="g{i}" gradientUnits="userSpaceOnUse" cx="{cx:.0f}" cy="{cy:.0f}" r="{r:.0f}"><stop stop-color="{hx(hot)}"/><stop offset=".5" stop-color="{hx(b)}"/><stop offset="1" stop-color="{hx(deep)}"/></radialGradient>')
        (X if c in ic.hot else G).append(f'<path d="{ds(g)}" fill="url(#g{i})"/>')
        a=g.buffer(-6)
        if g.area>900 and not a.is_empty: HI.append(ds(a.difference(AF.translate(a,5,6)).buffer(-.6).simplify(.5)))
    glass=unary_union([p for p,_,_ in ic.p]).difference(came)
    gd=ds(glass.simplify(.35)); bd=ds(body.simplify(.35))
    netd=''.join('M'+'L'.join(f'{x:.0f} {y:.0f}' for x,y in l.simplify(.6).coords) for l in (getattr(net,'geoms',None) or ([net] if not net.is_empty else [])) if l.geom_type=='LineString' and l.length>9)
    glow=''.join(f'<path d="{ds(p.simplify(2),0)}" fill="{hx(rgb(c))}"/>' for p,c,_ in ic.p)
    svg=f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><defs>{''.join(D)}
<clipPath id="k"><path clip-rule="evenodd" d="{gd}"/></clipPath>
<filter id="h" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="15"/></filter><filter id="m" x="-10%" y="-10%" width="120%" height="120%"><feGaussianBlur stdDeviation="9"/></filter>
<filter id="t" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".011 .024" numOctaves="4" seed="{ic.tex}"/><feColorMatrix values="0 0 0 0 1  0 0 0 0 .97  0 0 0 0 .85  0 0 2.6 0 -1.15"/></filter>
<filter id="u" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".02 .014" numOctaves="4" seed="{ic.tex+9}"/><feColorMatrix values="0 0 0 0 .06  0 0 0 0 .03  0 0 0 0 .16  0 0 2.6 0 -1.15"/></filter></defs>
<g filter="url(#h)" opacity="{ic.halo}">{glow}</g>
<path fill-rule="evenodd" d="{bd}" fill="{ic.lead}"/>
{''.join(G)}
<g clip-path="url(#k)"><path d="{gd}" fill="none" stroke="#0a0630" stroke-width="16" opacity=".34" filter="url(#m)"/><rect width="512" height="512" filter="url(#t)" opacity=".30"/><rect width="512" height="512" filter="url(#u)" opacity=".20"/></g>
<path d="{''.join(HI)}" fill="#fff8e0" opacity=".42"/>{''.join(X)}
<path d="{netd}" fill="none" stroke="{SHEEN}" stroke-width="2.2" stroke-linecap="round" opacity=".5"/>
{mk(ic)}{''.join(ic.paint)}{ic.over}</svg>'''
    open(f'{out}/{ic.name}.svg','w').write(svg)
    small(ic,f'{out}/{ic.name}.small.svg',U)
def small(ic,path,U):
    """21-26 px: same subject, no light effects, panes of one group melted together, one ink outline"""
    if ic.small: groups=ic.small
    else:
        d={}
        for p,c,g in ic.p: d.setdefault(g,[]).append(p.buffer(.4))
        groups=[(unary_union(v),g) for g,v in d.items()]
    ink='#14203a'; X=unary_union([g for g,_ in groups]); edge=[]
    lines=unary_union([g.boundary for g,_ in groups]).difference(X.boundary.buffer(2)).buffer(7)
    o=f'<path fill-rule="evenodd" d="{ds(X.buffer(16).simplify(1),0)}" fill="{ink}"/>'
    for g,c in groups:
        q=g.difference(lines); q=q.buffer(-3).buffer(3)
        b=rgb(c); o+=f'<path fill-rule="evenodd" d="{ds(q.simplify(1),0)}" fill="{hx(b)}"/>'
    o+=mk(ic)+''.join(ic.paint)
    open(path,'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-14 -14 540 540">{o}</svg>')
# ---------- automatic: one-colour silhouette -> panes
TRACED=set()   # old drawings used, for the credits
def trace(name,bold=0,tilt=0,fit=0):
    """parts of the old drawing, biggest first (white shapes as polygons with holes)"""
    TRACED.add(name)
    png=subprocess.run(['rsvg-convert','-w','1024','-h','1024','-b','black',src(name)],capture_output=True).stdout
    im=cv2.imdecode(np.frombuffer(png,np.uint8),0); im=cv2.GaussianBlur(im,(5,5),0); im=(im>127).astype(np.uint8)
    im=cv2.copyMakeBorder(im,2,2,2,2,cv2.BORDER_CONSTANT)
    cs,h=cv2.findContours(im,cv2.RETR_CCOMP,cv2.CHAIN_APPROX_NONE); out=[]
    ring=lambda c:[(p[0][0]/2-1,p[0][1]/2-1) for p in c]
    for i,c in enumerate(cs):
        if h[0][i][3]>=0 or len(c)<20: continue
        holes=[];j=h[0][i][2]
        while j>=0:
            if len(cs[j])>12: holes.append(ring(cs[j]))
            j=h[0][j][0]
        out+=polys(Polygon(ring(c),holes).buffer(0))
    if bold: out=polys(unary_union(out).buffer(bold))
    if tilt: out=[AF.rotate(p,tilt,origin=(256,256)) for p in out]
    if fit:
        x0,y0,x1,y1=unary_union(out).bounds; k=fit/max(x1-x0,y1-y0); out=[AF.translate(AF.scale(AF.translate(p,-(x0+x1)/2,-(y0+y1)/2),k,k,origin=(0,0)),256,256) for p in out]
    out=[q for p in out for q in polys(p.simplify(.6).buffer(0)) if q.area>120]
    return sorted(out,key=lambda p:-p.area)
def tidy(ps,amin):
    """no crumbs: a piece that is too small joins the neighbour it shares most lead with"""
    ps=list(ps)
    while len(ps)>1:
        i=min(range(len(ps)),key=lambda k:ps[k].area)
        if ps[i].area>=amin and not ps[i].buffer(-8).is_empty: break
        q=ps.pop(i).buffer(.4); j=max(range(len(ps)),key=lambda k:q.intersection(ps[k]).area)
        u=unary_union([q,ps[j]]).buffer(.4).buffer(-.4); ps[j]=max(polys(u),key=lambda z:z.area)
    return ps
def formcut(poly,amax,light):
    """a plain blob: gores that spread from the light, or bands across a long shape, like the arches of the big window"""
    r=np.array(poly.minimum_rotated_rectangle.exterior.coords) if poly.area>1 else None
    a,b=r[1]-r[0],r[2]-r[1]; la,lb=np.hypot(*a),np.hypot(*b)
    if la<lb: a,b,la,lb=b,a,lb,la
    n=max(2,min(7,round(poly.area/amax)+1)); c=np.array(poly.centroid.coords[0]); ln=[]
    if la>2.3*lb:
        for i in range(1,n):
            m=r.mean(0)*0+np.array(poly.minimum_rotated_rectangle.centroid.coords[0])+a*(i/n-.5); u=b*.75; ln.append(bow(tuple(m-u),tuple(m+u),.10))
    else:
        d=c-np.array(light); D=np.hypot(*d); d=d/D if D>30 else np.array([.35,.94]); R0=math.sqrt(poly.area/math.pi)
        o=c-d*R0*1.25; base=math.atan2(d[1],d[0]); far=np.hypot(*(np.array(poly.exterior.coords)-o).T)
        g=2 if n<4 else 3; sp=[-.02] if g==2 else [-.24,.24]
        for t in sp: ln.append(bow(tuple(o),(o[0]+math.cos(base+t)*R0*4,o[1]+math.sin(base+t)*R0*4),.06 if t>0 else -.06))
        if n>=3: 
            q=R0*1.15; ln.append(LineString([(o[0]+math.cos(base+t/20)*q,o[1]+math.sin(base+t/20)*q) for t in range(-28,29)]))
    return tidy(cutby(poly,ln) or [poly],amax*.22)
def neckcut(poly,amax,amin,rnd,depth=0,light=(200,150)):
    """glazier's rule: cut where the shape is narrow or has an inner corner; what is left as a big blob gets formcut"""
    rec=lambda q:neckcut(q,amax,amin,rnd,depth+1,light)
    if depth>7: return [poly]
    if poly.interiors:
        hs=[Polygon(r) for r in poly.interiors]; big=[h for h in hs if h.area>500]
        if big:
            h=max(big,key=lambda q:q.area); cx,cy=h.representative_point().coords[0]; best=None
            for a in range(0,180,10):
                l=LineString([(cx-900*math.cos(math.radians(a)),cy-900*math.sin(math.radians(a))),(cx+900*math.cos(math.radians(a)),cy+900*math.sin(math.radians(a)))])
                ln=l.intersection(poly).length
                if best is None or ln<best[0]: best=(ln,l)
            ps=cutby(poly,[best[1]])
            if len(ps)>1: return [r for q in ps for r in rec(q)]
        h=unary_union(hs); return [z for q in rec(Polygon(poly.exterior)) for z in polys(q.difference(h))]
    L=poly.length; n=min(150,max(24,int(L/7))); ln=poly.exterior
    pt=np.array([ln.interpolate(i/n,normalized=True).coords[0] for i in range(n)])
    sm=poly.simplify(2.5); con=[]
    v=np.array(sm.exterior.coords)[:-1]; sgn=1 if sm.exterior.is_ccw else -1
    for i in range(len(v)):
        a,b,c=v[i-1],v[i],v[(i+1)%len(v)]; u,w=b-a,c-b; cr=(u[0]*w[1]-u[1]*w[0])*sgn/(np.linalg.norm(u)*np.linalg.norm(w)+1e-6)
        if cr<-.45: con.append((b,-cr))
    bonus=np.ones(n)
    for b,k in con:
        i=int(np.argmin(((pt-b)**2).sum(1))); pt[i]=b; bonus[i]=1-.42*k
    x,y=pt[:,0],pt[:,1]; cr=np.append(0,np.cumsum(x*np.roll(y,-1)-np.roll(x,-1)*y)); tot=cr[-1]/2
    I,J=np.triu_indices(n,2); d=np.hypot(x[I]-x[J],y[I]-y[J])
    A=np.abs((cr[J]-cr[I]+x[J]*y[I]-x[I]*y[J])/2); B=abs(tot)-A; m=np.minimum(A,B)
    ok=(m>amin)&(d>8)
    end=lambda:formcut(poly,amax,light) if poly.area>amax*1.35 else [poly]
    if not ok.any(): return end()
    sc=np.where(ok,d/np.sqrt(np.maximum(m,1))*bonus[I]*bonus[J],9e9); lim=.74 if poly.area>amax else .5*min(1,poly.area/amax*1.6)
    pp=prep(poly.buffer(.6))
    for q in np.argsort(sc)[:250]:
        if sc[q]>lim: break
        a,b=pt[I[q]],pt[J[q]]
        l=bow(a,b,rnd.choice([-1,1])*rnd.uniform(.03,.09))
        if not pp.contains(l): l=bow(a,b,0)
        if not pp.contains(l): continue
        u=(b-a)/np.hypot(*(b-a)); l=LineString([tuple(a-u*2)]+list(l.coords)+[tuple(b+u*2)])
        ps=cutby(poly,[l])
        if len(ps)>1: return [r for z in ps for r in rec(z)]
    return end()
def silhouette(name,bold=0,tilt=0,invert=False,bridge=0,size=472):
    """the numbered parts that auto() and `run.py look name` use. invert: the subject is the hole, so holes become parts"""
    P_=trace(name,bold,tilt,size)
    if bridge: P_=sorted(polys(unary_union(P_).buffer(bridge).buffer(-bridge)),key=lambda p:-p.area)
    if invert:
        U=unary_union(P_); full=unary_union([Polygon(p.exterior) for p in polys(U.buffer(20).buffer(-20))]) if invert is True else invert
        P_=sorted([q for q in polys(full.difference(U.buffer(.5)).buffer(-1).buffer(1)) if q.area>300],key=lambda p:-p.area)
    return P_
def holes(ps):
    """the spaces enclosed by the old drawing, biggest first: h0, h1 .. in `run.py look`"""
    return sorted([Polygon(r) for p in ps for r in p.interiors if Polygon(r).area>150],key=lambda p:-p.area)
def auto(name,main,loose=None,ground=None,focus=(200,150),panes=11,whole=1.6,jit=.05,seed=3,bold=0,tilt=0,bridge=0,invert=False,back=None,hole=None,
         part=None,nocut=(),cuts=None,at=(),region=(),drop=(),size=472):
    """glass from the old silhouette. Hints use the numbers and coordinates that `python3 run.py look name` shows.
    main/loose/ground: colours (near the light -> far) for part 0, for the other parts, for enclosed space
    part={2:['gold','amber']} colours of one part; nocut=(1,3) or True: leave whole; cuts={0:[line(..),..]}: these leads and no automatic ones
    at=[((x,y),'gold')] colour of the pane under a point; region=[(shape,cols)] a shape cut out of the silhouette in its own colours
    hole={0:'gold',1:['azure','cobalt']} glass inside the enclosed spaces h0, h1 (two or more colours: cut as a fan); ground does all the others
    drop=(5,) leave a part out; bold=6 fattens hairlines; bridge=8 closes small gaps; tilt=20 turns it;
    invert=True: the subject is the hole (back = colours of the old white shape, behind it; invert=shape gives the outline to fill)"""
    ic=Icon(name,focus,seed); ic.old=name; ps=silhouette(name,bold,tilt,invert,bridge,size); main=[main] if isinstance(main,str) else main
    part={k:[v] if isinstance(v,str) else v for k,v in (part or {}).items()}; cuts=cuts or {}
    tot=sum(p.area for p in ps); amax=max(tot/panes,3800); amin=max(1100,amax*.17); isg=set()
    U=unary_union(ps)
    if ground:
        g=[ground] if isinstance(ground,str) else ground
        for q in polys(U.buffer(13).buffer(-13)):
            for r in q.interiors:
                h=Polygon(r)
                if h.area>2500: ic.add(h.buffer(5),g,cuts=rays(*h.centroid.coords[0],[22,80,135,200,255,315]) if h.area>16000 else (),group=g[len(g)//2])
    for k,c in (hole or {}).items():
        h=holes(ps)[k]; c=[c] if isinstance(c,str) else c; ic.add(h.buffer(5),c,rays(*h.representative_point().coords[0],[i*360/max(3,len(c)+1)+20 for i in range(max(3,len(c)+1))]) if len(c)>1 else (),group=c[len(c)//2])
    if back:
        old=unary_union(silhouette(name,bold,tilt,False,bridge,size)); b=[back] if isinstance(back,str) else back
        ic.add(old.buffer(1),b,rays(*focus,[-150,-100,-40,20,75,110,150,185]) if old.area>30000 else (),group=b[len(b)//2])
    for k,s in enumerate(ps):
        if k in drop: continue
        cols=part.get(k) or (main if k==0 or not loose else loose); cols=[cols] if isinstance(cols,str) else cols
        if k in cuts: qs=cutby(s,cuts[k])
        elif nocut is True or k in nocut or (s.area<amax*(.6 if k==0 else whole) and not(k==0 and s.interiors)): qs=[s]
        else: qs=neckcut(s,amax,amin,ic.r,light=focus)
        if len(qs)>1 and k not in cuts: qs=tidy(qs,amin*.6)
        ds_=[Point(focus).distance(q.centroid) for q in qs]; lo,hi=min(ds_),max(ds_)
        for q,d in zip(qs,ds_):
            t=min(.999,max(0,((d-lo)/(hi-lo) if hi-lo>90 else (d-lo)/90 if len(qs)>1 else 0)+ic.r.uniform(-jit,jit)))
            ic.p=[(z,c,g) for p,c,g in ic.p for z in polys(p.difference(q)) if z.area>90] if ground or back or hole else ic.p
            ic.p.append((q,cols[int(t*len(cols))],cols[len(cols)//2]))
    for sh,cs in region: ic.add(sh.intersection(U),cs)
    for xy,c in at: ic.paint_at(xy,c)
    return ic
