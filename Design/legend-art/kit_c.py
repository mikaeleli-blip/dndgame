"""Drawing kit for rogue, sorcerer, warlock, wizard. Everything is drawn in local units (disc centre 0,0, R=380) and mapped onto the panel."""
from glasslib import *

class Local:
    """Draws in local units onto a glasslib Panel. Drops slivers thinner than the lead."""
    def __init__(s,P,cx,cy,k,clip=None,leadk=None):
        s.P,s.cx,s.cy,s.k=P,cx,cy,k; s.lk=k**.45 if leadk is None else leadk
        s.clip=None if clip is None else af.scale(af.translate(clip,-cx,-cy),1/k,1/k,origin=(0,0))
        s.lead=P.lead; s.it=P.it; s.w,s.h=P.w,P.h
        b=s.clip.bounds if s.clip is not None else (-380,-380,380,380); s.b=b; s.tall=(b[3]-b[1])>1.4*(b[2]-b[0])
    def add(s,g,col,lead=None,clip=None):
        c=s.clip if clip is None else (clip if s.clip is None else clip.intersection(s.clip))
        whole=c is None or c.contains(g)
        if not whole: g=g.intersection(c)
        if g.is_empty: return
        l=s.P.lead if lead is None else lead
        if l:
            m=l*.75/s.k*s.lk
            gs=[q for q in getattr(g,'geoms',[g]) if q.geom_type=='Polygon' and (not q.buffer(-m).is_empty or (whole and q.area>30))]
            if not gs: return
            g=MultiPolygon(gs) if len(gs)>1 else gs[0]
        s.P.add(af.translate(af.scale(g,s.k,s.k,origin=(0,0)),s.cx,s.cy),col,l*s.lk)
    star2=Panel.star2

def half(P,g,c1,c2,x=0,lead=None,clip=None):
    b=g.bounds; P.add(g.intersection(box(b[0]-1,b[1]-1,x,b[3]+1)),c1,lead,clip); P.add(g.intersection(box(x,b[1]-1,b[2]+1,b[3]+1)),c2,lead,clip)
def resample(pts,n):
    p=np.array(pts,float); d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))]; t=np.linspace(0,d[-1],n+1)
    return np.c_[np.interp(t,d,p[:,0]),np.interp(t,d,p[:,1])]
def normals(p):
    T=np.gradient(p,axis=0); T/=np.linalg.norm(T,axis=1)[:,None]+1e-9; return np.c_[-T[:,1],T[:,0]]
def ribbon(P,pts,wf,strips,seg,colf,lead=None,sub=8,clip=None,skew=0):
    """band along a curve, cut in `seg` lengths and across at `strips` (-1..1). wf(t)=width, colf(i,j,t)=colour"""
    N=seg*sub; p=resample(pts,N); n=normals(p); w=np.array([wf(i/N) for i in range(N+1)])[:,None]/2
    for j,(a,b) in enumerate(zip(strips,strips[1:])):
        A=p+n*w*a; B=p+n*w*b
        for i in range(seg):
            q=slice(i*sub,(i+1)*sub+1); q2=slice(min(N,max(0,i*sub+(j%2)*skew)),min(N,(i+1)*sub+(j%2)*skew)+1)
            g=Polygon(np.r_[A[q2],B[q2][::-1]]).buffer(0)
            if not g.is_empty: P.add(g,colf(i,j,(i+.5)/seg),lead,clip)
def spiral(cx,cy,r0,r1,a0,a1,n=80,p=1.):
    return [pol(cx,cy,r0+(r1-r0)*(i/n)**p,a0+(a1-a0)*i/n) for i in range(n+1)]
def tiles(P,cx,cy,radii,ndiv,colf,clip=None,lead=None,off=0):
    """polar glass panes, offset row by row"""
    for i,(a,b) in enumerate(zip(radii,radii[1:])):
        n=ndiv[i]
        for q in range(n):
            a0=off+360/n*(q+(.5 if i%2 else 0)); g=wedge(cx,cy,a,b,a0,a0+360/n); c=g.representative_point() if a==0 else g.centroid
            P.add(g,colf(c.x,c.y,i,q),lead,clip)
def flame(x,y,L,W,ang,curl=.3):
    """S-curved flame: returns light half, dark half"""
    m=bez((0,0),(L*.3,curl*W*1.1),(L*.65,-curl*W*1.2),(L,curl*W*.6)); a=bez((0,0),(L*.05,-W*.8),(L*.55,-W*.75),(L,curl*W*.6)); b=bez((0,0),(L*.1,W*.8),(L*.55,W*.35),(L,curl*W*.6))
    big=lambda q:max(getattr(q,'geoms',[q]),key=lambda z:z.area)
    f=lambda u,v:af.translate(af.rotate(big(Polygon(u+v[::-1]).buffer(0)),ang,origin=(0,0)),x,y)
    return f(a,m),f(b,m)
def tw(g,x,y,s=1,r=0,m=1): return af.translate(af.rotate(af.scale(g,s*m,s,origin=(0,0)),r,origin=(0,0)),x,y)
