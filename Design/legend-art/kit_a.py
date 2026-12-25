"""Shared drawing kit for barbarian, bard, cleric and druid. Scenes are drawn in scene units: (0,0) = disc centre, R=380."""
import sys; sys.path.insert(0,'/home/claude/design/heroic/src')
from glasslib import *
FRAME=box(-440,-660,440,680)
class Pen:
    """draws in local units onto a Panel: scale k, optional rotation, moved to (x,y)"""
    def __init__(s,P,x,y,k=1.,clip=None,rot=0,sx=1): s.P,s.x,s.y,s.k,s.clip,s.rot,s.sx=P,x,y,k,clip,rot,sx
    def tf(s,g):
        if s.rot: g=af.rotate(g,s.rot,origin=(0,0))
        return af.translate(af.scale(g,s.k*s.sx,s.k,origin=(0,0)),s.x,s.y)
    def add(s,g,col,lead=None,clip=None):
        if clip is not None: g=g.intersection(clip)
        if g.is_empty: return
        g=s.tf(g)
        if lead is None: lead=s.P.lead*min(1,s.k**.5)
        elif lead: lead=max(.8,lead*min(1,s.k**.5))
        s.P.add(g,col,lead,clip=s.clip)
    def sub(s,x,y,k=1.,rot=0,sx=1):
        """child pen (parent must be unrotated)"""
        return Pen(s.P,s.x+x*s.k*s.sx,s.y+y*s.k,s.k*k,s.clip,rot,sx*s.sx)
    def both(s,g,c1,c2=None,lead=None): s.add(g,c1,lead); s.add(mirror(g,0),c2 or c1,lead)
    def two(s,g,c1,c2,x=0,lead=None): s.add(g.intersection(box(-900,-900,x,900)),c1,lead); s.add(g.intersection(box(x,-900,900,900)),c2,lead)
    def star(s,x,y,R,r,n,c1,c2,rot=-90,lead=None):
        for i in range(n):
            a=rot+360*i/n; tip=pol(x,y,R,a); l=pol(x,y,r,a-180/n); q=pol(x,y,r,a+180/n)
            s.add(Polygon([(x,y),l,tip]),c1,lead); s.add(Polygon([(x,y),q,tip]),c2,lead)
    def fan(s,g,px,py,a0,a1,n,colf,lead=None,clip=None):
        """cut g by n wedges seen from (px,py); colf(i) colour"""
        st=(a1-a0)/n
        for i in range(n): s.add(g.intersection(wedge(px,py,0,1500,a0+i*st,a0+i*st+st)),colf(i),lead,clip)
    def strips(s,g,ys,colf,lead=None):
        for i,(a,b) in enumerate(zip(ys,ys[1:])): s.add(g.intersection(box(-900,a,900,b)),colf(i),lead)
    def leaf(s,x,y,L,W,a,c1,c2,bend=.1,lead=None):
        g,h=leaf(x,y,L,W,a,bend); s.add(g,c1,lead); s.add(h,c2,lead)
def polar(pen,cx,cy,radii,ndiv,colf,clip=FRAME,off=0,lead=None):
    for i,(a,b) in enumerate(zip(radii,radii[1:])):
        n=ndiv[i]
        for k in range(n):
            a0=off+360/n*(k+(.5 if i%2 else 0)); g=wedge(cx,cy,a,b,a0,a0+360/n); c=g.centroid
            pen.add(g,colf(c.x,c.y,i,k),lead,clip=clip)
def vary(c,i,k,a='#ffffff',b='#000000',t=.12): return mix(c,a if (i*3+k*5)%7<2 else b,t if (i+k)%2 else t*.35)
def crag(pen,peak,bl,br,by,n,seed,lit,shade,cap=None,ncap=1,lead=None,side=1):
    """facetted peak. lit/shade are ramps top->bottom; side=1 lit side is on the left"""
    r=random.Random(seed); px,py=peak; L=[peak];M=[peak];Rr=[peak]
    for i in range(1,n+1):
        t=(i/n)**1.12; y=py+(by-py)*t; j=(1 if i<n else 0)
        L.append((px+(bl-px)*t+j*r.uniform(-.07,.07)*(br-bl),y+j*r.uniform(-9,9)))
        Rr.append((px+(br-px)*t+j*r.uniform(-.07,.07)*(br-bl),y+j*r.uniform(-9,9)))
        M.append((px+((bl+br)/2-px)*t*.7+(-1)**i*(br-bl)*.055*(1.2-t),y+j*r.uniform(4,16)))
    for i in range(n):
        t=(i+.5)/n; a=ramp(lit,t); b=ramp(shade,t)
        if cap and i<ncap: a,b=cap
        if side<0: a,b=b,a
        for Q,c in ((L,a),(Rr,b)):
            q=[Q[i],Q[i+1],M[i+1],M[i]]
            if i==0: pen.add(Polygon([Q[0],Q[1],M[1]]).buffer(0),c,lead)
            elif (i+seed)%2: 
                pen.add(Polygon([Q[i],Q[i+1],M[i]]).buffer(0),mix(c,'#ffffff',.08),lead); pen.add(Polygon([M[i],Q[i+1],M[i+1]]).buffer(0),mix(c,'#000000',.12),lead)
            else: pen.add(Polygon(q).buffer(0),c,lead)
def wave(y,amp,w,ph=0,x0=-460,x1=460,n=60): return [(x0+(x1-x0)*i/n,y+amp*math.sin((x0+(x1-x0)*i/n)/w+ph)) for i in range(n+1)]
def band(top,bot): return Polygon(top+bot[::-1]).buffer(0)
def offset_curve(pts,d):
    P=np.array(pts,float); T=np.gradient(P,axis=0); T/=np.linalg.norm(T,axis=1)[:,None]+1e-9
    d=np.asarray(d); d=d[:,None] if d.ndim else d
    return P+np.c_[-T[:,1],T[:,0]]*d
def ribbon(pen,pts,wf,bands,cuts,colf,lead=None):
    """a banded ribbon along pts; wf(t) half width, cut into `cuts` lengths"""
    n=len(pts); w=np.array([wf(i/(n-1)) for i in range(n)])
    C=[offset_curve(pts,w*(2*b/bands-1)) for b in range(bands+1)]
    ed=[round(i*(n-1)/cuts) for i in range(cuts+1)]
    for c in range(cuts):
        for b in range(bands):
            q=[tuple(p) for p in C[b][ed[c]:ed[c+1]+1]]+[tuple(p) for p in C[b+1][ed[c]:ed[c+1]+1]][::-1]
            pen.add(Polygon(q).buffer(0),colf(b,c),lead)
def lum(h): v=rgb(h)/255; v=np.where(v<=.03928,v/12.92,((v+.055)/1.055)**2.4); return float(v@[.2126,.7152,.0722])
def contrast(a,b): x,y=sorted((lum(a),lum(b)),reverse=True); return (x+.05)/(y+.05)
def bank(pen,lobes,x0,y0,col,rim,px,py,n,a0,a1,rw=9,up=False,sx=1):
    """cloud bank: one silhouette of lobes cut by wedges from (px,py), with a lit underside (or top)"""
    U=unary_union([disc(x0+sx*x,y0+y,r) for x,y,r in lobes]); q=af.translate(U,0,rw if up else -rw)
    pen.fan(U.intersection(q),px,py,a0,a1,n,col); r=U.difference(q)
    pen.fan(r,px,py,a0,a1,n,(rim if callable(rim) else lambda i:rim),2.6)
def dune(pen,cx,y,w,h,cols,rim,n=6,seed=0,depth=300,clip=FRAME,spread=1.):
    """a drift: crest curve, bright rim, long glass strips that run down from the crest"""
    top=[(x,y-h*math.exp(-((x-cx)/w)**2)+3*math.sin(x/60+seed)) for x in range(-450,451,12)]; g=band(top,[(x,y+depth) for x,_ in top]); r=af.translate(g,0,8)
    pen.add(g.difference(r),rim,3,clip)
    b=g.intersection(r); e=[-450]+[cx+(i/(n-1)*2-1)*w*2.2*spread for i in range(n)]+[450]
    for i,(a,c) in enumerate(zip(e,e[1:])):
        if c<=a: continue
        f=lambda u:bez((cx+(u-cx)*.35,y-h-20),(cx+(u-cx)*.5,y),(u,y+40),(cx+(u-cx)*2.1,y+depth)); q=Polygon(f(a)+f(c)[::-1]).buffer(0)
        pen.add(b.intersection(q),cols((a+c)/2,i),None,clip)
