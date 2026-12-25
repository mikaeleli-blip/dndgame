"""Warlock: an eclipse that is also an eye looks out of the violet void between two tentacle arches; a broken stair on a floating island leads up to it."""
from glasslib import *
from kit_c import *
PALETTE=dict(deep='#241048',main='#4f2a86',light='#7c46b4',accent='#8fe04e',ink='#43187a')
LIGHTS=[(0,-80,110,.34),(0,-80,260,.18),(0,200,110,.18)]
LIGHTS_TALL=[(0,-80,110,.34),(0,-80,260,.18),(0,400,120,.2)]
RENDER=dict(ambient=.86,bloom=.42)
BEADS=['#8fe04e','#4f2a86','#a65fd0','#241048']
GEMS=dict(r0='#3a1d70',r1='#7c46b4',core='#1e0c3e',p0='#4c9a34',p1='#a6ea5c',pcore='#28104e',pip='#8fe04e',chip=('#5f35a0','#43237a'))
EY=-80; G=['#e9ffb4','#a9ee5e','#6cc23e','#3b8a3c','#1f5a40']
def almond(w,h): return poly((-w,0),((-w*.55,-h*1.05),(-w*.2,-h*1.33),(0,-h*1.33)),((w*.2,-h*1.33),(w*.55,-h*1.05),(w,0)),((w*.55,h*1.05),(w*.2,h*1.33),(0,h*1.33)),((-w*.2,h*1.33),(-w*.55,h*1.05),(-w,0)))
def tentacle(P,pts,w0,w1,c,seg,side=1,suck=True,lead=3.4,s0=.05,s1=.92,m=None):
    """two strips: lit belly with suckers, dark back"""
    N=140; p=resample(pts,N); n=normals(p); wf=lambda t:w0+(w1-w0)*t**.9
    ribbon(P,pts,wf,[-1,-.15,1] if side>0 else [-1,.15,1],seg,lambda i,j,t:mix(c[0] if (j==0)==(side>0) else c[1],'#ffffff' if i%2 else '#0d0626',.09),lead,skew=4)
    if suck:
        t=s0
        while t<s1:
            i=int(t*N); w=wf(t); q=p[i]-n[i]*w*.5*side*.56; r=w*.17
            if r>2: P.add(disc(q[0],q[1],r*1.25),c[2],1.8); P.add(disc(q[0],q[1],r*.58),c[1],0)
            t+=max(.018,w*.43/ (np.hypot(*np.diff(p,axis=0).T).sum()))
def island(P,x,y,w,h,seed,top=('#8f6ac0','#6a48a0')):
    r=random.Random(seed); n=max(4,int(w/30)); xs=[x-w/2+w*i/n for i in range(n+1)]
    bot=[y+8]+[y+h*(1-abs((a-x)/(w/2))**1.3)*r.uniform(.72,1.1)+8 for a in xs[1:-1]]+[y+8]; mid=[y+(b-y)*r.uniform(.40,.55) for b in bot]
    for i in range(n):
        cc=[('#6a4a92','#4a2f74'),('#503680','#33205c')][i%2]
        P.add(Polygon([(xs[i],y),(xs[i+1],y),(xs[i+1],mid[i+1]),(xs[i],mid[i])]),cc[0],3); P.add(Polygon([(xs[i],mid[i]),(xs[i+1],mid[i+1]),(xs[i+1],bot[i+1]),(xs[i],bot[i])]),cc[1],3)
    P.add(poly((x-w*.54,y+4),((x-w*.34,y-w*.075),(x+w*.34,y-w*.075),(x+w*.54,y+4)),((x+w*.3,y+w*.05),(x-w*.3,y+w*.05),(x-w*.54,y+4))),top[0],3)
def pillar(P,x,y,w,h,br=0):
    P.add(Polygon([(x-w/2,y),(x-w/2,y-h),(x,y-h-(br*.4)),(x,y)]),'#c9b4e8',2.6); P.add(Polygon([(x,y),(x,y-h-(br*.4)),(x+w/2,y-h+br),(x+w/2,y)]),'#7a5cae',2.6); P.add(box(x-w*.72,y-5,x+w*.72,y+3),'#a98fd6',2.4)
def seal(P,x,y,r1,r0,n=9):
    """pact seal: nine hooked signs between two rims, of our own making"""
    P.add(ring(x,y,r1+5,r0-5),'#c9a24a'); 
    for i in range(n*2): P.add(wedge(x,y,r0,r1,i*180/n-90,(i+1)*180/n-90),['#2b1258','#381a6e'][i%2],2.4)
    m=(r1+r0)/2; h=(r1-r0)
    for i in range(n):
        a=i*360/n-90+10; X,Y=pol(x,y,m,a); f=lambda g:tw(g,X,Y,h/34,a+90)
        k=[[taper(path((-8,11),((-14,-6),(2,-14),(9,-6)),((12,0),(4,6),(-1,1))),4.6,3),Polygon([(6,12),(9,7),(12,12),(9,17)])],
           [taper([(0,13),(0,-13)],4.4,4.4),taper(path((-10,-9),((-10,2),(10,2),(10,-9))),4,4)],
           [taper(path((9,-11),((-8,-12),(-12,10),(8,11))),4.6,3),disc(4,0,3.2)]][i%3]
        for g in k: P.add(f(g),'#b4f56a',0)
    for i in range(n):
        X,Y=pol(x,y,m,i*360/n-90-10); P.add(Polygon([pol(X,Y,h*.30,b*90+i*40-90) for b in range(4)]),'#c04ad0',1.8)
def scene(P0,cx,cy,R,clip):
    P=Local(P0,cx,cy,R/380,clip); D=215 if P.tall else 0
    def sky(x,y,i,q):
        r=math.hypot(x,(y-EY)*(.8 if P.tall else 1)); c=ramp([(90,'#8a50cc'),(190,'#5a2ea4'),(270,'#331a6e'),(360,'#1d0e46'),(560,'#140934')],r)
        v=math.sin(x*.013+y*.021+1)+math.sin(x*.024-y*.011); return mix(c,'#c04ab8' if v>.55 else ['#0f0630','#2f5a9a'][(q+i)%2],.36*min(1,v) if v>.55 else .17)
    tiles(P,0,EY,[0,110,160,212,270,330,400,490,620,780],[12,20,24,24,24,24,24,24,24],sky)
    for a,r,s in ((-118,300,8),(-70,318,6),(-28,322,8),(-150,318,7),(-92,345,5),(158,300,6),(20,310,6)): P.star2(*pol(0,EY,r,a),s*1.7,s*.55,4,'#f4e6ff','#c79af0',lead=1.4)
    seal(P,0,EY,222,188)
    # rays of the eclipse
    for i in range(18):
        a=i*20-90; L=182 if i%3==0 else 158; w=7 if i%3==0 else 5; t1,t2=pol(0,EY,60,a-w*1.6),pol(0,EY,60,a+w*1.6); tp=pol(0,EY,L,a); P.add(Polygon([t1,tp,pol(0,EY,60,a)]),'#d58cf0',2.6); P.add(Polygon([pol(0,EY,60,a),tp,t2]),'#8f4cc8',2.6)
    # the eye
    for k,(w,h) in enumerate(((186,84),(166,71))):
        A=af.translate(almond(w,h),0,EY)
        if k==0: P.add(A,'#1f4f3a')
        for i in range(24): g=A.intersection(wedge(0,EY,0,240,i*15-90,i*15-75)); d=abs(math.cos(math.radians(i*15-82.5))); P.add(g,[mix(G[3],G[4],d*.8*(i%2)),mix(G[1] if i%2 else G[0],G[2],d*.75)][k],2.8)
    P.add(disc(0,EY,84),G[2]); 
    for i in range(24): P.add(wedge(0,EY,66,84,i*15,i*15+15),['#f1ffc4','#b9f56e'][i%2],2.2)
    P.add(disc(0,EY,70),'#1a0a34')
    for i in range(12): P.add(wedge(0,EY,30,66,i*30,i*30+30),['#2c1158','#1d0b40'][i%2],2.2)
    P.add(ring(0,EY,46,42.5),'#6a35a8',0)
    half(P,af.translate(poly((0,-60),((17,-26),(17,26),(0,60)),((-17,26),(-17,-26),(0,-60))),0,EY),'#f1ffc4','#8fe04e',0,2.6)
    P.add(af.translate(poly((0,-40),((6,-18),(6,18),(0,40)),((-6,18),(-6,-18),(0,-40))),0,EY),'#1a0a34',0)
    # far islands
    q=36 if P.tall else 0
    island(P,-168+q,96+D*.6,92,58,3,('#b48ae0',0)); pillar(P,-186+q,92+D*.6,17,48,8); pillar(P,-150+q,92+D*.6,17,30,-7)
    island(P,176-q,74+D*.4,84,52,8,('#b48ae0',0)); pillar(P,176-q,70+D*.4,18,44,10)
    # tentacle arches
    TC=(('#66c878','#256a7c','#dcffa6'),('#4aa88a','#27507e','#b4f0b0'))
    for m in (1,-1):
        f=lambda L:[(m*x*(.80 if P.tall else 1),y) for x,y in L]
        tentacle(P,f(path((60,470+D),((170,400+D),(330,300+D),(292,150+D*.6)),((262,60+D*.3),(300,-60),(268,-170)),((244,-262),(150,-300),(124,-250)),((106,-212),(150,-190),(158,-222)))),112,15,TC[0],22,side=m,s1=.93)
        tentacle(P,f(path((40,460+D),((90,360+D),(210,350+D),(222,250+D)),((230,180+D),(150,160+D),(146,206+D)),((144,236+D),(180,236+D),(178,212+D)))),64,10,TC[1],13,side=m,lead=3,s1=.9)
    # the near island: stair and gate below the eye
    Y=196+D; island(P,0,Y,236,108,5,('#a07ad0','#6a48a0'))
    for i in range(6):
        w=112-i*13; y=Y-2-i*11; P.add(Polygon([(-w/2,y),(-w/2+3,y-11),(w/2-3,y-11),(w/2,y)]),['#d9c8f2','#a98fd6'][i%2] if i<5 else '#d6ff9a',2.6)
    for m in (1,-1):
        pillar(P,m*84,Y-2,22,92 if m<0 else 62,0 if m<0 else 12); x=m*84; h=(92 if m<0 else 0)
        if m<0: P.add(Polygon([(x-17,Y-94),(x+17,Y-94),(x+12,Y-104),(x-12,Y-104)]),'#a98fd6',2.6); P.add(poly((x,Y-140),((x+16,Y-124),(x+12,Y-106),(x,Y-104)),((x-12,Y-106),(x-14,Y-122),(x,Y-140))),'#b9f56e',2.4)

def object_(P0,x,y,s):
    """chained grimoire, an eye for a clasp"""
    P=Local(P0,x,y,s); B1,B2='#f2c25a','#a8702c'
    # chain behind
    def chain(pts,n,r=15):
        p=resample(pts,n)
        for i in range(n+1):
            a=math.degrees(math.atan2(*(p[min(n,i+1)]-p[max(0,i-1)])[::-1]))
            g=ring(0,0,r,r*.52) if i%2==0 else box(-r*1.0,-r*.30,r*1.0,r*.30).buffer(2); g=af.scale(g,1.22,.82,origin=(0,0)) if i%2==0 else g
            P.add(tw(g,p[i][0],p[i][1],1,a),['#cfd6e4','#8b93b0'][i%2],2.6)
    # page block and covers, lying on its back edge, seen from the front and above
    P.add(poly((-176,18),(176,18),(184,70),((90,80),(-90,80),(-184,70))),'#2c1458')
    for i in range(3): P.add(poly((-166,24+i*13),(166,24+i*13),(170,35+i*13),(-170,35+i*13)),['#f3e6bf','#dcc48e','#c9ad78'][i],2)
    C=poly((-158,-84),(158,-84),(184,22),(-184,22)); P.add(C,'#4a2590')
    V=(0,-30)
    for i in range(20): P.add(C.buffer(-7,join_style=2).intersection(wedge(V[0],V[1],0,300,i*18,i*18+18)),['#6a3cb4','#4a2590','#5a2fa2','#3a1c78'][i%4],2.8)
    for m in (1,-1):
        P.add(Polygon([(m*158,-84),(m*112,-84),(m*120,-70),(m*150,-58),(m*165,-44),(m*168,-44)]),B1 if m<0 else B2); P.add(Polygon([(m*184,22),(m*124,22),(m*132,6),(m*158,-6),(m*170,-28),(m*172,-28)]),B1 if m<0 else B2)
        P.add(disc(m*146,-72,5),'#8fe04e',1.8); P.add(disc(m*160,8,6),'#8fe04e',1.8)
    P.add(box(-186,18,186,27),'#8a5cc8',2.6)
    chain(path((-282,58),((-230,66),(-200,20),(-150,-14)),((-110,-34),(-90,-32),(-70,-30))),13); chain(path((282,58),((230,66),(200,20),(150,-14)),((110,-34),(90,-32),(70,-30))),13)
    # eye clasp
    f=lambda g:af.translate(g,0,-28)
    P.add(f(almond(100,46)),B2); P.add(f(almond(92,40)),B1); W=f(almond(80,32)); P.add(W,'#dff7a4')
    for i in range(12): P.add(W.intersection(wedge(0,-28,0,120,i*30,i*30+30)),['#eaffc0','#b9e880'][i%2],2.2)
    for i in range(12): P.add(wedge(0,-28,0,36,i*30,i*30+30),['#8fe04e','#4fae36'][i%2],2.2)
    P.add(f(poly((0,-34),((13,-14),(13,14),(0,34)),((-13,14),(-13,-14),(0,-34)))),'#160726'); P.add(disc(-9,-42,5),'#ffffff',0)
    P.add(box(-18,18,18,62),B1); P.add(box(0,18,18,62),B2,0); P.add(disc(0,40,8),'#160726',2.4); P.add(Polygon([(-4,42),(4,42),(6,56),(-6,56)]),'#160726',0)
