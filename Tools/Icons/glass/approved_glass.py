"""Stained-glass engine: panes (shapely polygon + colour) -> SVG with lead, light and paint."""
import re,math,random,subprocess,colorsys,os
import numpy as np,cv2
from shapely.geometry import Polygon,LineString,Point,MultiPolygon,box
from shapely.ops import unary_union,polygonize
from shapely.prepared import prep
from shapely import affinity as AF
NOW=os.path.dirname(os.path.abspath(__file__))+'/approved/'
LEAD='#0b1020'; SHEEN='#a9b2c9'; W_IN=11; W_OUT=11
C=dict(ruby='#d81c3c',wine='#8e1236',rose='#ff6d78',flame='#f4601e',amber='#ff9d1c',gold='#ffc93c',straw='#ffe48a',cream='#fff3d2',
 lime='#a4ee48',leaf='#4cc85a',emerald='#1c9a5c',moss='#12603f',mint='#a8f2c4',
 aqua='#7fe6e0',teal='#22a9b0',petrol='#126277',ice='#d6f1ff',sky='#58b6f4',azure='#2b78e0',cobalt='#2744c0',navy='#1c2478',
 lilac='#cdb0ff',violet='#9258f0',purple='#6530c8',indigo='#3b1f92',night='#241560',magenta='#c63cc0',pink='#ff9ed0',
 steel='#a9c4e0',slate='#6480b4',brown='#a0592c',umber='#643420')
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
    def __init__(s,name,focus=(256,256),seed=1): s.name=name;s.f=focus;s.p=[];s.paint=[];s.small=None;s.lead=LEAD;s.r=random.Random(seed);s.wi=W_IN;s.over='';s.halo=.6;s.hot=('cream','straw','gold')
    def add(s,shape,cols,cuts=(),order=None,group=None):
        """cols: one colour or list handed out to the cut pieces (by distance from the light, near first)"""
        parts=[]
        for q in polys(shape): parts+=cutby(q,cuts) if cuts else [q]
        s.p=[(d,c,g) for p,c,g in s.p for d in polys(p.difference(shape.buffer(.01))) if d.area>150]
        if isinstance(cols,str): cols=[cols]
        parts.sort(key=order or (lambda q:Point(s.f).distance(q.centroid)))
        for i,q in enumerate(parts): s.p.append((q,cols[min(i,len(cols)-1)] if order else cols[int(i*len(cols)/len(parts))],group or cols[len(cols)//2]))
        return s
def ds(g,d=1):
    o=''
    for p in polys(g):
        for ring in [p.exterior]+list(p.interiors):
            c=list(ring.coords)[:-1]; o+='M'+'L'.join(f'{round(x,d):g} {round(y,d):g}' for x,y in c)+'Z'
    return o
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
{''.join(ic.paint)}{ic.over}</svg>'''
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
    o+=''.join(ic.paint)
    open(path,'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-14 -14 540 540">{o}</svg>')
# ---------- automatic: one-colour silhouette -> panes
def trace(name):
    png=subprocess.run(['rsvg-convert','-w','1024','-h','1024',NOW+name+'.svg'],capture_output=True).stdout
    im=cv2.imdecode(np.frombuffer(png,np.uint8),0); im=cv2.GaussianBlur(im,(5,5),0); im=(im>127).astype(np.uint8)
    cs,h=cv2.findContours(im,cv2.RETR_CCOMP,cv2.CHAIN_APPROX_NONE); out=[]
    ring=lambda c:[(p[0][0]/2,p[0][1]/2) for p in c]
    for i,c in enumerate(cs):
        if h[0][i][3]>=0 or len(c)<20: continue
        holes=[];j=h[0][i][2]
        while j>=0:
            if len(cs[j])>12: holes.append(ring(cs[j]))
            j=h[0][j][0]
        g=Polygon(ring(c),holes).buffer(0).simplify(.6)
        out+=[p for p in polys(g) if p.area>120]
    return sorted(out,key=lambda p:-p.area)
def neckcut(poly,amax,amin,rnd,depth=0):
    """glazier's rule: cut where the shape is narrow or has an inner corner, never leave a deep notch in one pane"""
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
            if len(ps)>1: return [r for q in ps for r in neckcut(q,amax,amin,rnd,depth+1)]
        else: return [q.difference(unary_union(hs)) for q in neckcut(Polygon(poly.exterior),amax,amin,rnd,depth) for q in polys(q.difference(unary_union(hs)))]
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
    ok=(m>amin)&(d>8); 
    if not ok.any(): return [poly]
    sc=np.where(ok,d/np.sqrt(np.maximum(m,1))*bonus[I]*bonus[J],9e9); lim=2.6 if poly.area>amax else .62*min(1,poly.area/amax*1.6)
    pp=prep(poly.buffer(.6))
    for q in np.argsort(sc)[:250]:
        if sc[q]>lim: break
        a,b=pt[I[q]],pt[J[q]]
        l=bow(a,b,rnd.choice([-1,1])*rnd.uniform(.03,.09))
        if not pp.contains(l): l=bow(a,b,0)
        if not pp.contains(l): continue
        u=(b-a)/np.hypot(*(b-a)); l=LineString([tuple(a-u*2)]+list(l.coords)+[tuple(b+u*2)])
        ps=cutby(poly,[l])
        if len(ps)>1: return [r for z in ps for r in neckcut(z,amax,amin,rnd,depth+1)]
    return [poly]
def auto(name,theme,focus=None,seed=3,panes=11,whole=1.6,jit=.1):
    """theme: main ramp (near light -> far), accent ramp for separate parts, ground colours for enclosed holes"""
    main,acc,ground=theme; S=trace(name); tot=sum(p.area for p in S); big=S[0]
    ic=Icon(name,focus or big.centroid.coords[0],seed); amax=max(tot/panes,3800); amin=max(1000,amax*.17)
    if ground:                     # glass behind the drawing wherever the outline encloses space (small gaps are bridged)
        cl=unary_union(S).buffer(13).buffer(-13)
        for q in polys(cl):
            for r in q.interiors:
                h=Polygon(r)
                if h.area>2500: ic.add(h.buffer(5),ground,cuts=rays(*h.centroid.coords[0],[22,80,135,200,255,315]) if h.area>16000 else (),group='ground')
    for k,s in enumerate(S):
        cols=main if k==0 or not acc else acc
        for q in ([s] if (s.area<amax*(.6 if k==0 else whole) and k<99) else neckcut(s,amax,amin,ic.r)):
            d=min(.999,max(0,Point(ic.f).distance(q.centroid)/250+ic.r.uniform(-jit,jit)))
            ic.p=[(z,c,g) for p,c,g in ic.p for z in polys(p.difference(q)) if z.area>90] if ground else ic.p
            ic.p.append((q,cols[int(d*len(cols))],cols[len(cols)//2]))
    ic.p=[(p,c,ground[len(ground)//2] if g=='ground' else g) for p,c,g in ic.p]
    return ic
