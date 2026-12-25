"""Druid: a great tree whose crown is the disc, half sun and half moon, on antler boughs; its roots drink from a pool."""
from kit_a import *
PALETTE=dict(deep='#163d22',main='#2f7036',light='#6ba23f',accent='#d7dc6a',ink='#1d4a28')
AMB=.86; BLOOM=.5
LIGHTS=[(-60,-95,95,.20),(60,-95,80,.02),(0,-80,270,.10),(0,275,130,.32)]
BEADS=['#d7dc6a','#2f7036','#6ba23f','#2f8f98']
ROUND=('#2f7036','#1f5a34','#0f2f1c'); PRIME=('#2f7036','#8fb84a','#17462a')
SX,SY=0,-88

def tree(p):
    """trunk and antler boughs; drawn by halves so the sun side is warm and the moon side cool"""
    B1,B2,B3=('#a8693a','#7a4528','#d79a55'),('#5b3a4a','#3c2838','#7f6a86'),None
    for m in (-1,1):
        L,D,E=B1 if m<0 else B2
        def bough(pts,w0,w1,n=4):
            pts=[(m*x,y) for x,y in pts]; k=len(pts)-1; ed=[round(i*k/n) for i in range(n+1)]
            for i,(a,b) in enumerate(zip(ed,ed[1:])):
                g=taper(pts[a:b+1],w0+(w1-w0)*a/k,w0+(w1-w0)*b/k); q=pts[a:b+1]; p.add(g,L if i%2 else mix(L,D,.45),2.8)
        # tines first, then the main beam over their roots
        for t in (path((52,-52),((62,-84),(60,-108),(50,-134))),path((84,-74),((96,-102),(98,-130),(90,-162))),path((112,-100),((132,-118),(142,-140),(142,-172))),path((70,-62),((96,-64),(118,-58),(142,-66))),path((22,-20),((22,-60),(16,-90),(20,-122)))): bough(t,13,2.5,2)
        bough(path((14,70),((18,10),(34,-36),(70,-62)),((104,-86),(128,-110),(118,-206)),n=18),31,3,7)
    for m in (-1,1): p.add(poly((0,170),(m*44,176),((m*62,196),(m*50,214),(m*34,232)),((m*20,214),(m*10,206),(0,226))),'#8a5230' if m<0 else '#4a3348')
    T=poly((-34,60),((-30,110),(-40,150),(-72,196)),((-50,204),(50,204),(72,196)),((40,150),(30,110),(34,60)),((16,30),(-16,30),(-34,60)))
    xs=[-72,-26,-9,7,24,72]; C=['#d79a55','#a8693a','#8a5230','#5b3a4a','#443044']
    for i,(a,b) in enumerate(zip(xs,xs[1:])):
        f=lambda u,s=(1 if i%2 else -1):[(u*(.55 if y<120 else .55+.45*((y-120)/84)**1.4)*(1)+4*math.sin(y/24),y) for y in np.linspace(20,206,24)]
        p.add(T.intersection(Polygon(f(a*1.5 if i==0 else a)+f(b*1.5 if i==4 else b)[::-1]).buffer(0)),C[i])
    p.add(poly((-3,104),((11,112),(12,132),(1,146)),((-10,134),(-12,116),(-3,104))),'#20131f'); p.add(poly((-2,112),((5,118),(6,130),(0,138)),((-5,130),(-6,120),(-2,112))),'#d7f08a',2)

def roots(p):
    for m in (-1,1):
        L,D=('#b87842','#7a4528') if m<0 else ('#6a4a5e','#402c40')
        for pts,w0 in ((((40,188),((92,196),(120,232),(176,226)),((224,220),(262,250),(330,244))),34),(((30,196),((62,214),(76,252),(122,262)),((162,270),(176,300),(226,304))),30),(((14,200),((26,226),(20,250),(50,276)),((64,290),(60,306),(78,326))),22)):
            q=[(m*x,y) for x,y in path(pts[0],*pts[1:],n=16)]; k=len(q)-1; ed=[0,7,14,20,26,k]
            for i,(a,b) in enumerate(zip(ed,ed[1:])): p.add(taper(q[a:b+1],w0*(1-.86*a/k),w0*(1-.86*b/k)),L if i%2 else mix(L,D,.55),3)

def sprays(p,DY,NT):
    # leaf sprays at the tips of the boughs
    for m in (-1,1):
        for x,y,a in ((118,-206,-90),(142,-172,-60),(142,-66,-10),(90,-162,-95),(50,-134,-100),(20,-122,-90)):
            for d,l in ((-34,30),(30,28),(-2,34)): p.leaf(m*x,y,l,l*.55,(a+d) if m>0 else 180-(a+d),*((DY if m<0 else NT)[d%2]),lead=2.4)

def scene(P,cx,cy,R,clip):
    p=Pen(P,cx,cy,R/380,clip); FR=random.Random(7)
    def sky(x,y,i,k):
        t=min(1,math.hypot(x-SX,y-SY)/520); u=max(0,min(1,.5+x/150))
        d=ramp([(0,'#ffe9a0'),(.45,'#f6c25a'),(.62,'#d8b04c'),(1,'#7f9440')],t); n=ramp([(0,'#8fc4cc'),(.45,'#357a94'),(.7,'#235878'),(1,'#1a3560')],t); return vary(mix(d,n,u),i,k,'#ffffff','#10302a',.14)
    polar(p,SX,SY,[150,214,262,312,370,440,540,680],[32]*7,sky)
    for i in range(20):
        a=99+i*9; p.add(Polygon([pol(SX,SY,200,a-2.2),pol(SX,SY,360 if i%2 else 320,a),pol(SX,SY,200,a+2.2)]),'#ffe08a' if i%2 else '#f0a93c',2.8)
    for x,y,s in ((168,-312,12),(236,-292,8),(100,-344,9),(300,-120,10),(262,-30,8),(330,30,9),(60,-372,7),(130,-400,10)): p.star(x,y,s*2.1,s*.8,4,'#fff6dc','#bfe6ea',lead=1.4)
    # misty hills and far woods
    for y,h,cd,cn,s in ((58,26,('#c9c86a','#a8b24e'),('#4a8f92','#3a7c86'),1),(104,24,('#8fae48','#73983e'),('#2f7674','#27656a'),2),(150,20,('#5f9240','#4d8038'),('#205a56','#1b4c4e'),3)):
        for m in (-1,1):
            n=7
            for k in range(n):
                x=m*(30+k*62); w=44; top=y-h*(1.0+.5*math.sin(k*2.1+s)); c=(cd if m<0 else cn)
                if s<3:  # round-headed trees
                    g=poly((x-w*.62,y+30),((x-w*.75,top+6),(x-w*.3,top-22),(x,top-24)),((x+w*.3,top-22),(x+w*.75,top+6),(x+w*.62,y+30))); q=box(x if m>0 else -900,-900,900 if m>0 else x,900)
                    p.add(g.intersection(q),c[1],3); p.add(g.difference(q),c[0],3)
        g=band(wave(y+22,5,70,s),wave(y+90,5,70,s))
        for k in range(10): x=-460+k*92; p.add(g.intersection(box(x,0,x+92,400)),vary((cd if x<-40 else cn)[k%2],k,s,'#ffffff','#10302a',.12))
    # the disc: sun half, moon half
    p.add(disc(SX,SY,186),'#c9a24a')
    for i in range(36):
        a=i*10; day=90<a+5<270; p.add(ring(SX,SY,182,160).intersection(wedge(SX,SY,0,200,a,a+10)),(['#f2a03a','#ffc24e'] if day else ['#2f7f9c','#56a6b8'])[i%2],2.6)
    for r1,r0,n in ((160,118,24),(118,72,24),(72,0,12)):
        for i in range(n):
            a=(i+.5*(r1==118))*360/n; b=a+360/n; g=ring(SX,SY,r1,r0) if r0 else disc(SX,SY,r1); mid=((a+b)/2)%360; day=90<mid<270
            if r1==160: c=(['#ffd368','#ffe08c'] if day else ['#a5cfde','#82b8d0'])[i%2]
            elif r1==118: c=(['#ffe59a','#ffdb7c','#fff0bc'] if day else ['#c3e0e4','#a2cddb','#d5e9e4'])[i%3]
            else: c=(['#fff3c4','#ffe9a6'] if day else ['#dcecea','#bcdde2'])[i%2]
            p.add(g.intersection(wedge(SX,SY,0,200,a,b)),c)
    for i in range(9):
        a=100+i*20; p.add(Polygon([pol(SX,SY,74,a-5),pol(SX,SY,152,a),pol(SX,SY,74,a+5)]),'#f28a2e' if i%2 else '#ffb13c',2.8)
    for a,q,r in ((-50,.62,15),(12,.70,11),(-14,.36,10),(48,.55,17),(-28,.80,8)): x,y=pol(SX,SY,160*q,a); p.add(disc(x,y,r),'#8fc3cf',2.4)
    p.two(disc(SX,SY,27),'#ffcf6a','#a2cddb'); p.star(SX,SY,23,10,8,'#fff3c4','#ffc24e',lead=2)
    # crown behind the boughs' tips: three rows of leaves around the disc
    DY=[('#e6e06a','#a9b83c'),('#b9cc4e','#7ba23a'),('#8fb544','#5a8c36')]; NT=[('#7fc9a4','#3f9a84'),('#4fa588','#2a7a70'),('#2f8272','#1d5d5c')]
    for row,(rr,n,L) in enumerate(((240,34,74),(206,32,66),(176,30,56))):
        for i in range(n):
            a=(i+.5*(row%2))*360/n+FR.uniform(-3,3); 
            if 62<a%360<118: continue
            x,y=pol(SX,SY,rr-16,a); day=90<a%360<270; c=(DY if day else NT)[2-row]; l=L*FR.uniform(.88,1.12)
            p.leaf(x,y,l,l*.52,a+(24 if i%2 else -24),*c,bend=.1*(1 if i%2 else -1),lead=3)
    # meadow: folds of turf, sunlit on one side and moonlit on the other
    for X,Y,w,h,sd,k in ((-170,196,150,22,1,0),(180,200,150,22,2,0),(0,232,200,14,3,.08),(-190,330,170,30,4,.15),(200,338,170,30,5,.2),(-30,418,220,26,6,.3),(170,470,190,26,7,.42)):
        dune(p,X,Y,w,h,lambda x,i:mix((['#7db047','#5c9a40','#6ba23f'] if x<-20 else ['#2f8468','#256f5e','#3a9070'])[i%3],'#0c2a20',k),mix('#c5d66a','#4fa588',.5),6,sd)
    # pool with rings of light
    el=lambda a,b,y=318:af.translate(af.scale(disc(0,0,100),a/100,b/100,origin=(0,0)),0,y)
    p.add(el(236,76),'#0f3b46'); Z=[(228,70),(176,53),(126,37),(78,22),(34,9)]; WC=[('#1f6f80','#1a5f74'),('#2f94a0','#2a8494'),('#52b8b8','#3fa5ac'),('#8fdcc8','#6fcaba'),('#fff3c0','#ffe08a')]
    for j,(a,b) in enumerate(Z):
        g=el(a,b).difference(el(*Z[j+1])) if j<4 else el(a,b)
        for i in range([20,18,14,10,6][j]): n=[20,18,14,10,6][j]; h=wedge(0,0,0,100,i*360/n+j*9,(i+1)*360/n+j*9); h=af.translate(af.scale(h,4,1.24,origin=(0,0)),0,318); c=WC[j][i%2]; p.add(g.intersection(h),mix(c,'#ffd36b',.32) if h.centroid.x<0 and j in(1,2,3) and i%3==0 else c,3)
    roots(p); tree(p); sprays(p,DY,NT)
    # stones, mushrooms and ferns by the water
    for x,y,w,h in ((-250,300,30,20),(-206,350,34,22),(252,306,32,20),(204,356,36,24),(-120,392,30,18),(128,396,34,20)): p.two(poly((x-w,y+h*.6),((x-w*.9,y-h),(x+w*.6,y-h*1.2),(x+w,y+h*.6)),((x+w*.4,y+h),(x-w*.5,y+h),(x-w,y+h*.6))),'#a9b8a0','#6a8088',x=x)
    for m in (-1,1):
        for x,y in ((290,330),(230,410),(120,450)):
            for d,l in ((-150,58),(-120,74),(-90,82),(-60,74),(-30,58)): p.leaf(m*x,y,l,l*.32,d,*((DY[2] if d%20 else DY[1]) if m<0 else (NT[1] if d%20 else NT[0])),lead=2.8)
    for x,y,s in ((-158,206,1),(-138,214,.7),(166,204,.8)): q=p.sub(x,y,s); q.add(poly((-5,0),(-4,-18),(4,-18),(5,0)),'#fff0cc',2.4); q.add(poly((-17,-15),((-15,-36),(15,-36),(17,-15)),((8,-11),(-8,-11),(-17,-15))),'#e2572e',2.6); q.add(disc(-5,-23,2.6),'#fff0cc',0); q.add(disc(6,-21,2),'#fff0cc',0)
    # fireflies
    for x,y in ((-212,150),(-128,132),(-252,96),(196,146),(120,120),(256,84),(84,176),(-90,170)): p.add(disc(x,y,4.6),'#fff3b0',2)

def object_(P,x,y,s):
    """a vine-wound crook lying in leaves, with flowers and acorns"""
    p=Pen(P,x,y,s); r=random.Random(3); G=[('#a6cc5a','#5f9e36'),('#6fb06a','#2f7a50'),('#d7dc6a','#97b03c')]
    for m in (-1,1):
        for i,(u,v,L,a) in enumerate(((60,10,72,38),(110,2,78,28),(160,-2,80,14),(206,-6,66,-4),(80,2,70,-30),(134,-8,70,-34),(184,-12,56,-40),(40,20,56,66),(20,26,46,88))): p.leaf(m*u,v,L,L*.46,a if m>0 else 180-a,*G[i%3],bend=.1*m)
    # crook
    A=path((262,22),((180,2),(110,34),(20,14)),((-60,-4),(-120,18),(-172,2)),((-232,-18),(-238,-78),(-188,-84)),((-146,-88),(-136,-46),(-170,-42)),n=18); k=len(A)-1; ed=[round(i*k/14) for i in range(15)]
    for i,(a,b) in enumerate(zip(ed,ed[1:])):
        w=lambda t:25-13*t; C1=[tuple(z) for z in offset_curve(A[a:b+1],np.linspace(-w(a/k)/2,-w(b/k)/2,b-a+1))]; M=[tuple(z) for z in offset_curve(A[a:b+1],0.)]; C2=[tuple(z) for z in offset_curve(A[a:b+1],np.linspace(w(a/k)/2,w(b/k)/2,b-a+1))]
        p.add(Polygon(C1+M[::-1]).buffer(0),'#8a5230' if i%2 else '#7a4528',2.6); p.add(Polygon(M+C2[::-1]).buffer(0),'#d79a55' if i%2 else '#c98246',2.6)
    p.add(disc(-184,-56,0.1),'#fff',0); p.add(disc(262,22,13),'#ffd36b'); p.add(Polygon([(-186,-70),(-176,-60),(-186,-46),(-196,-58)]),'#8fe3c0',2)
    V=[(u,14+17*math.sin(u/26)+ (4 if u>0 else 0)) for u in range(-150,232,6)]; p.add(taper(V,6,4),'#6ba23f',2.2)
    for i,u in enumerate(range(-130,230,44)): yy=14+17*math.sin(u/26); p.leaf(u,yy,34,18,(-70 if i%2 else 60),*G[(i+1)%3],lead=2.4)
    def flower(x,y,r_,c1,c2,n=6):
        for i in range(n): p.leaf(*pol(x,y,r_*.14,i*360/n),r_,r_*.62,i*360/n+12,c1,c2,bend=0,lead=2.6)
        p.add(disc(x,y,r_*.27),'#ffd36b',2.4)
    flower(8,4,38,'#fff6e4','#f0d3dc'); flower(-52,22,27,'#ffb3c0','#e2779a'); flower(66,24,27,'#ffd98a','#f0a040')
    for x_,y_,a in ((118,40,20),(150,34,-24),(-112,44,-14),(-144,36,24)):
        q=p.sub(x_,y_,1.05,rot=a); q.two(poly((-11,-4),((-12,12),(-5,20),(0,26)),((5,20),(12,12),(11,-4))),'#f0b04a','#b8702a',lead=2.4); q.add(poly((-14,-2),((-14,-16),(14,-16),(14,-2)),((6,2),(-6,2),(-14,-2))),'#7a4528',2.4); q.add(box(-2,-20,2,-12),'#7a4528',2)
