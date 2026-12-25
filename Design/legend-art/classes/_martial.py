"""Shared helpers for fighter, monk, paladin, ranger. Everything is drawn in local units: disc centre (0,0), R=380."""
import sys; sys.path.insert(0,'/home/claude/design/heroic/src')
from glasslib import *
BR1,BR2,BR3,CR='#f2bd4e','#b9782a','#ffe3a0','#fff3cc'
class Loc(Panel):
    """draws local units into panel P, scaled and clipped"""
    def __init__(s,P,x,y,k,clip=None): s.P,s.x,s.y,s.k,s.c=P,x,y,k,clip; s.w,s.h,s.lead,s.it=P.w,P.h,P.lead,[]
    def add(s,g,col,lead=None,clip=None):
        if g.is_empty: return
        if clip is not None: g=g.intersection(clip)
        if g.is_empty: return
        g=af.translate(af.scale(g,s.k,s.k,origin=(0,0)),s.x,s.y); L=s.lead if lead is None else lead
        s.P.add(g,col,L*(.55+.45*min(1.3,s.k)),clip=s.c)
def P4(*p): return Polygon(p).buffer(0)
def two(P,g,c1,c2,x=0,lead=None):
    P.add(g.intersection(box(-2000,-2000,x,2000)),c1,lead); P.add(g.intersection(box(x,-2000,2000,2000)),c2,lead)
def mx(g,x=0): return af.scale(g,-1,1,origin=(x,0))
def both(P,g,c1,c2=None,lead=None): P.add(g,c1,lead); P.add(mx(g),c2 or c1,lead)
def place(g,x,y,a=0,s=1.): return af.translate(af.rotate(af.scale(g,s,s,origin=(0,0)),a,origin=(0,0)),x,y)
def sky(P,cx,cy,radii,ndiv,colf,off=0):
    for i,(a,b) in enumerate(zip(radii,radii[1:])):
        n=ndiv[i] if isinstance(ndiv,(list,tuple)) else ndiv
        for k in range(n):
            a0=off+360/n*(k+(.5 if i%2 else 0)); g=wedge(cx,cy,a,b,a0,a0+360/n); P.add(g,colf(g.centroid.x,g.centroid.y,i,k))
def wavy(y,x0,x1,amp,ph,n=40,f=.018): return [(x0+(x1-x0)*i/n,y+amp*math.sin((x0+(x1-x0)*i/n)*f+ph)) for i in range(n+1)]
def band(P,y0,y1,cols,amp=5,ph=0,x0=-700,x1=700,cut=120,sk=26,f=.018,lead=None,seed=0):
    """a wavy strip of ground or water cut into sloping panes"""
    g=Polygon(wavy(y0,x0,x1,amp,ph,f=f)+wavy(y1,x0,x1,amp,ph+1.1,f=f)[::-1]).buffer(0); r=random.Random(seed+int(y0)); x=x0-r.random()*cut; i=0; P.add(g,cols[0],lead)
    while x<x1+cut:
        w=cut*r.uniform(.75,1.3); m=.5*(2*x+w); d=sk*(1 if m>0 else -1)
        P.add(g.intersection(P4((x,y0-40),(x+w,y0-40),(x+w+d,y1+40),(x+d,y1+40))),cols[(i*2+r.randrange(2))%len(cols)],lead); x+=w; i+=1
def peak(P,x,by,w,h,c1,c2,snow=None,k=.15,seed=0):
    r=random.Random(seed+int(x)); ax=x-w*k*.6; ay=by-h; rx=x+w*.12
    P.add(P4((x-w,by),(x-w*.52,by-h*.50),(ax,ay),(rx-w*.08,by-h*.45),(rx-w*.2,by)),c1); P.add(P4((rx-w*.2,by),(rx-w*.08,by-h*.45),(ax,ay),(x+w*.5,by-h*.42),(x+w,by)),c2)
    if snow: P.add(P4((ax,ay),(ax-w*.21,by-h*.79),(ax-w*.13,by-h*.75),(ax-w*.05,by-h*.68),(ax+w*.03,by-h*.80),(ax+w*.10,by-h*.72),(ax+w*.17,by-h*.80)),snow)
def slit(P,x,y,w,h,c='#ffd772',lead=1.8):
    P.add(poly((x,y),((x+w*.7,y+h*.18),(x+w*.55,y+h*.35),(x+w*.55,y+h*.5)),(x+w*.55,y+h),(x-w*.55,y+h),(x-w*.55,y+h*.5),((x-w*.55,y+h*.35),(x-w*.7,y+h*.18),(x,y))),c,lead)
def tower(P,x,by,w,h,c1,c2,cap1,cap2,course=0,wins=1,mer=4,win='#ffd772'):
    """battlemented tower, lit from the left"""
    t=by-h; q=w*.18
    P.add(P4((x-w/2,by),(x-w/2+w*.05,t),(x+q,t),(x+q,by)),c1); P.add(P4((x+q,by),(x+q,t),(x+w/2-w*.05,t),(x+w/2,by)),c2)
    if course:
        y=t+course
        while y<by-6: P.add(LineString([(x-w/2+2,y),(x+w/2-2,y)]).buffer(.35),c2,1.1); y+=course
    hw=w*.62; ch=w*.26; mh=w*.22; mw=2*hw/(2*mer-1)
    P.add(P4((x-w*.46,t+w*.10),(x-hw,t-w*.10),(x-hw,t-ch),(x+q,t-ch),(x+q,t+w*.10)),cap1); P.add(P4((x+q,t+w*.10),(x+q,t-ch),(x+hw,t-ch),(x+hw,t-w*.10),(x+w*.46,t+w*.10)),cap2)
    for i in range(mer): a=x-hw+i*2*mw; P.add(box(a,t-ch-mh,a+mw,t-ch),cap1 if i<mer-1 else cap2,2.4)
    if wins:
        for i in range(wins): slit(P,x-w*.12,t+w*.34+i*w*1.0,w*.20,w*.46,win)
def wall(P,x0,x1,top,by,cols,cap,mw=13,mh=11,bw=34,bh=20,seed=1):
    r=random.Random(seed); y=top; j=0
    while y<by:
        x=x0-(bw/2 if j%2 else 0)
        while x<x1: P.add(box(max(x,x0),y,min(x+bw,x1),min(by,y+bh)) if min(x+bw,x1)-max(x,x0)>2 else Point(0,0).buffer(0),r.choice(cols),1.5); x+=bw
        y+=bh; j+=1
    P.add(box(x0,top-7,x1,top+3),cap,2.4); x=x0
    while x<x1-mw*.6: P.add(box(x,top-7-mh,min(x+mw,x1),top-7),cap,2.4); x+=mw*1.75
def cone(P,x,by,w,h,rh,c1,c2,r1,r2,fin=BR1,win=None,ov=.66,course=0):
    """round tower with a tall cone roof"""
    t=by-h; q=w*.12
    P.add(P4((x-w/2,by),(x-w/2,t),(x+q,t),(x+q,by)),c1); P.add(P4((x+q,by),(x+q,t),(x+w/2,t),(x+w/2,by)),c2)
    P.add(box(x-w*.56,t+w*.16,x+w*.56,t+w*.30),c1,1.8)
    a=(x,t-rh); P.add(poly(a,((x-w*.12,t-rh*.6),(x-w*.40,t-rh*.22),(x-w*ov,t+3)),(x+q,t+7)),r1); P.add(poly(a,(x+q,t+7),(x+w*ov,t+3),((x+w*.40,t-rh*.22),(x+w*.12,t-rh*.6),a)),r2)
    P.add(P4((x-1.8,t-rh+5),(x,t-rh-w*.62),(x+1.8,t-rh+5)),fin,1.4); P.add(disc(x,t-rh-1,max(2.2,w*.075)),fin,1.4)
    if win:
        y=t+w*.52; 
        while y+w*.55<by-4: slit(P,x-w*.1,y,w*.17,w*.5,win); y+=w*1.25
def flag(P,x,y,L,W,c1,c2,d=1,ph=0.,staff=60,trim=BR1,n=4):
    """swallow-tailed banner on a staff, streaming to side d"""
    P.add(box(x-1.7,y-8,x+1.7,y+staff),BR2,1.8); P.add(P4((x-3.5,y-8),(x,y-20),(x+3.5,y-8)),trim,1.6)
    T=lambda u:(y+math.sin(u*5.6+ph)*W*.17*u**.5+u*W*.10); H=lambda u:W*(1-.28*u)
    for i in range(n):
        a,b=i/n,(i+1)/n; us=[a+(b-a)*k/6 for k in range(7)]
        top=[(x+d*L*u,T(u)) for u in us]; bot=[(x+d*L*u,T(u)+H(u)) for u in us]
        if i==n-1: g=Polygon(top+[(x+d*L*.84,T(1)+H(1)*.5)]+bot[::-1])
        else: g=Polygon(top+bot[::-1])
        P.add(g.buffer(0),[c1,c2][i%2])
def blade(L,w,tip=.16):
    """blade along +x from the origin: (upper half, lower half)"""
    t=L*(1-tip); return P4((0,0),(0,-w/2),(t,-w*.42),(L,0)),P4((0,0),(0,w/2),(t,w*.42),(L,0))
def fern(P,x,y,L,ang,c1,c2,n=9,W=.34,lead=2,bend=.5,stem='#d8e29a'):
    pts=[(0,0)]; a=ang
    N=24
    for i in range(N): a+=bend*60/N; pts.append((pts[-1][0]+L/N*math.cos(math.radians(a)),pts[-1][1]+L/N*math.sin(math.radians(a))))
    pts=[(x+p,y+q) for p,q in pts]
    for i in range(1,n+1):
        k=int(i/(n+1)*N); p,q=pts[k],pts[k+1]; an=math.degrees(math.atan2(q[1]-p[1],q[0]-p[0])); ln=L*W*(1-.80*(i/(n+1))**1.4)*(.75+.25*min(1,i/2))
        for s in(1,-1):
            g,h=leaf(p[0],p[1],ln,ln*.36,an+s*58,.12*s); P.add(g.union(h).buffer(0),c1 if s==1 else c2,lead)
    P.add(taper(pts,L*.045+1,1),stem,1.4)
def laurel(P,pts,c,n=9,L=46,W=.36,seed=1,stem='#d8b46a',w0=6,lead=2.6,berry=None):
    r=random.Random(seed); N=len(pts)-1
    for i in range(1,n+1):
        k=min(N-1,int(i/(n+.6)*N)); p,q=pts[k],pts[k+1]; an=math.degrees(math.atan2(q[1]-p[1],q[0]-p[0])); ln=L*(1.05-.40*i/n)
        for s in(1,-1):
            g,h=leaf(p[0],p[1],ln,ln*W,an+s*(34+r.uniform(-5,7)),.14*s); P.add(g,c[0],lead); P.add(h,c[1],lead)
    g,h=leaf(*pts[-3],L*.62,L*W*.6,math.degrees(math.atan2(pts[-1][1]-pts[-4][1],pts[-1][0]-pts[-4][0])),0); P.add(g,c[0],lead); P.add(h,c[1],lead)
    P.add(taper(pts,w0,2),stem,2)
    if berry:
        for i in (2,5,7):
            if i<n: p=pts[int(i/(n+.6)*N)+1]; P.add(disc(p[0],p[1]-3,4.6),berry,1.8)
