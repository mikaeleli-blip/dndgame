"""Cleric: dawn over still water, seen through a marble colonnade; a staff with a radiant sun stands on the steps."""
from kit_a import *
PALETTE=dict(deep='#7a5310',main='#c58a1f',light='#efbf4a',accent='#fff3cc',ink='#5c3d08')
AMB=.92; BLOOM=.5
LIGHTS=[(0,-95,100,.30),(0,-95,290,.14),(0,120,110,.30)]
BEADS=['#fff3cc','#c58a1f','#efbf4a','#4f86b8']
SILL=['#7a5310','#a87420','#3a5f8a']
ROUND=('#f0b840','#b8741a','#6b3006'); PRIME=('#f0a83a','#ffe9a0','#7c3e07'); CHIP=('#a8641a','#8c4f10')
SX,SY=0,-95; VX,VY=0,72
S_=lambda s,x,y:(VX+s*x,VY+s*y)

def sunhead(p,k=1.):
    """staff head, centre (0,0): beaded disc, straight and flaming rays"""
    q=p.sub(0,0,k)
    for i in range(8):
        a=i*45+22.5; f=af.rotate(poly((-15,-52),((-26,-76),(6,-88),(-8,-108)),((-9,-120),(-4,-128),(2,-136)),((2,-120),(22,-104),(17,-86)),((14,-74),(12,-66),(15,-52))),a,origin=(0,0))
        q.add(f.intersection(af.rotate(box(-200,-300,2,0),a,origin=(0,0))),'#ff9a3d'); q.add(f.intersection(af.rotate(box(2,-300,200,0),a,origin=(0,0))),'#d8641f')
    for i in range(8):
        a=i*45-90; L=168 if i%2==0 else 150
        q.add(Polygon([pol(0,0,40,a-26),pol(0,0,L,a),(0,0)]),'#fff0b8'); q.add(Polygon([pol(0,0,40,a+26),pol(0,0,L,a),(0,0)]),'#f0ae35')
    q.add(disc(0,0,60),'#b8761c'); q.add(ring(0,0,57,45),'#ffd36b')
    for i in range(16): q.add(disc(*pol(0,0,51,i*22.5),4.2),'#fff6dc' if i%2 else '#e2572e',1.8)
    for i in range(16): q.add(wedge(0,0,0,43,i*22.5,i*22.5+22.5),['#fff6dc','#ffe08a'][i%2],2.8)
    q.star(0,0,36,13,8,'#ffb43c','#d8641f',lead=2.2); q.add(disc(0,0,11),'#fffbea',2.4)

def column(p,s,x,m,yb,yt,w,shade):
    """a marble column with its base and capital, at depth s"""
    X,B=S_(s,m*x,yb); _,T=S_(s,0,yt); w=w*s; M=lambda c:mix(c,'#6f78b8',shade)
    fl=[M(c) for c in (['#fff3cf','#f9dc9c','#e6b980','#a98ab4','#6f6cac'] if m>0 else ['#6f6cac','#a98ab4','#e6b980','#f9dc9c','#fff3cf'])]
    for i in range(5):
        u0,u1=-1+i*.4,-1+(i+1)*.4; g=Polygon([(X+u0*w*.86,T+w*.9),(X+u1*w*.86,T+w*.9),(X+u1*w,B-w*.8),(X+u0*w,B-w*.8)])
        cut=[T+w*.9,T+(B-T)*(.36+.06*(i%2)),T+(B-T)*(.68-.05*(i%2)),B]
        for a,b in zip(cut,cut[1:]): p.add(g.intersection(box(-900,a,900,b)),mix(fl[i],'#ffd98a',.12 if a==cut[1] else 0),3 if s>.8 else 2.2)
    for y0,y1,k,c in ((B-w*.8,B-w*.42,1.12,'#ffd98a'),(B-w*.42,B,1.34,'#f3cf96')): p.add(box(X-w*k,y0,X+w*k,y1),M(c),3 if s>.8 else 2.2)
    p.add(poly((X-w*.9,T+w*1.0),((X-w*1.0,T+w*.5),(X-w*1.4,T+w*.4),(X-w*1.42,T)),(X+w*1.42,T),((X+w*1.4,T+w*.4),(X+w*1.0,T+w*.5),(X+w*.9,T+w*1.0))),M('#f3b84a'),3 if s>.8 else 2.2)
    for k in (-.5,0,.5): p.add(poly((X+k*w*1.6,T+w*.95),((X+(k*1.7-.34)*w,T+w*.6),(X+(k*1.8-.2)*w,T+w*.2),(X+k*w*2,T+w*.12)),((X+(k*1.8+.2)*w,T+w*.2),(X+(k*1.7+.34)*w,T+w*.6),(X+k*w*1.6,T+w*.95))),M('#fff0c4'),1.8)

def scene(P,cx,cy,R,clip):
    p=Pen(P,cx,cy,R/380,clip)
    def sky(x,y,i,k):
        t=math.hypot(x-SX,y-SY)/480; c=ramp([(0,'#ffeaa6'),(.22,'#ffd878'),(.36,'#ffba4e'),(.385,'#f7a24c'),(.42,'#7fb6e6'),(.55,'#4d92d8'),(.75,'#2f6cba'),(1,'#254f98')],t); return vary(c,i,k,'#ffffff','#3a5fa0',.17)
    polar(p,SX,SY,[0,100,146,190,236,290,350,430,560,700],[16,32,32,32,32,32,32,32,24],sky)
    for i in range(16):
        a=i*22.5+11.25; L=330 if i%2 else 260; p.add(Polygon([pol(SX,SY,160,a-3),pol(SX,SY,L,a),pol(SX,SY,160,a+3)]),'#ffe9a8' if i%2 else '#ffc04e',2.8)
    p.add(ring(SX,SY,186,176),'#efbf4a')
    # hills and far shore
    for X,w,h,c1,c2 in ((-150,170,78,'#9a9ad6','#7a80c4'),(160,190,88,'#9a9ad6','#7078bc'),(-60,120,44,'#8fb0b4','#6f98a4'),(74,130,40,'#8fb0b4','#648e9e'),(-250,150,66,'#7a9cae','#5f8499'),(250,150,60,'#7a9cae','#5f8499')):
        g=poly((X-w,VY+4),((X-w*.5,VY-h*.2),(X-w*.35,VY-h),(X,VY-h)),((X+w*.35,VY-h),(X+w*.5,VY-h*.2),(X+w,VY+4))); q=poly((X,VY-h-2),((X-18,VY-h*.6),(X+26,VY-h*.4),(X+6,VY+6)),(X+w+4,VY+6),(X+w+4,VY-h-2))
        sun_left=X>0; a,b=(c1,c2) if sun_left else (c2,c1); p.add(g.difference(q),mix(a,'#ffe3a8',.3 if sun_left else 0)); p.add(g.intersection(q),mix(b,'#ffe3a8',0 if sun_left else .3))
    # water with the sun's path
    W=['#a6dce4','#62bfd6','#3aa0c6','#2a83b2','#226c9e','#1d5a8c']; yy=[VY,82,94,109,128,152,190]
    for i,(a,b) in enumerate(zip(yy,yy[1:])):
        for k in range(12): p.add(band(wave(a,1.2+i*.5,40,i*1.7),wave(b+4,1.2+i*.5,40,i*1.7+1)).intersection(box(-460+k*77+i%2*30,0,-383+k*77+i%2*30,400)),vary(W[i],i,k,'#ffffff','#2a4a88',.14),3)
        for x,l in ((0,30+i*9),((-1)**i*(34+i*8),18+i*5)): y=(a+b)/2; p.add(poly((x-l,y),((x-l*.4,y-4-i),(x+l*.4,y-4-i),(x+l,y)),((x+l*.4,y+4+i),(x-l*.4,y+4+i),(x-l,y))),'#fff0b8' if x==0 else '#ffd98a',2.2)
    # terrace: marble floor in perspective, with steps
    e=lambda X,y:(X*(y-VY)/218,y); ys=[150,168,192,226,264,308,360,420,490,570]; XS=lambda j:[-1200+i*(150 if j<3 else 75) for i in range(17 if j<3 else 33)]
    p.add(box(-460,146,460,600),'#c9b8b0')
    for j,(a,b) in enumerate(zip(ys,ys[1:])):
        for i,(u,v) in enumerate(zip(XS(j),XS(j)[1:])):
            q=Polygon([e(u,a),e(v,a),e(v,b),e(u,b)]); X=q.centroid.x
            if abs(X)>480: continue
            c=(['#ffeec0','#f9d48c'] if (i+j)%2 else ['#dc9a38','#c9842a'])[j%2]; t=min(1,abs(X)/300); c=mix(c,'#5f78c0',.55*t); c=mix(c,'#5a5a96',max(0,min(.5,(a-270)/420))); p.add(q,c,3.2)
    p.add(box(-460,143,460,151),'#ffe3a0',2.6)
    # colonnade, near to far on both sides (draw far first)
    D=[.40,.52,.70,1.0]; XX,YB,YC,YE=318,205,-268,-352
    for m in (1,-1):
        for i in range(3,0,-1): pass
        for s0,s1 in ((.52,.40),(.70,.52),(1.0,.70),(1.5,1.0)):
            # wall over the arch between two columns, then its brass lines
            a,b=S_(s0,m*XX,YC),S_(s1,m*XX,YC); A,B_=S_(s0,m*XX,YE),S_(s1,m*XX,YE); sh=.05+.5*(1-min(1,s0))
            sp=[]
            for k in range(25):
                t=k/24; z=1/(1/s0+(1/s1-1/s0)*t); yv=YC+66-math.sin(math.pi*t)**.6*96; sp.append(S_(z,m*XX,yv))
            sp[0]=S_(s0,m*XX,YC+20); sp[-1]=S_(s1,m*XX,YC+20)
            g=Polygon([A,B_]+[sp[-1]]+sp[::-1]).buffer(0); n=7 if s0>.6 else 3; ld=3 if s0>.6 else 1.6
            for k in range(n):
                x0,x1=sorted((A[0]+(B_[0]-A[0])*k/n,A[0]+(B_[0]-A[0])*(k+1)/n)); p.add(g.intersection(box(x0,-900,x1,900)),mix(['#f7d694','#e3b67e','#f0c67a'][k%3],'#6f78b8',sh),ld)
            for u,v,c in ((YE-26,YE,'#ffd36b'),(YE-60,YE-26,'#e8bf8a')): p.add(Polygon([S_(s0,m*XX,u),S_(s1,m*XX,u),S_(s1,m*XX,v),S_(s0,m*XX,v)]),mix(c,'#8f86b8',sh*.6),ld)
        for s in D: column(p,s,XX,m,YB,YC,38,.45*(1-s))
    # dais
    for y0,y1,w,c in ((214,228,92,'#fff3d6'),(228,246,124,'#f0d2a0'),(246,268,160,'#ffe2a6')):
        for k in range(5): p.add(box(-w+k*w*.4,y0,-w+(k+1)*w*.4,y1),mix(c,'#6f78b8',.04+.17*abs(k-2)),3)
    # white and flame-red banners flying from the staff
    for m in (1,-1):
        for L,w,o,c in ((path((0,8),((m*44,2),(m*52,56),(m*96,46)),((m*128,40),(m*128,84),(m*168,70))),19,0,('#fffaf0','#f1ddb8','#e2572e')),(path((0,22),((m*30,30),(m*24,92),(m*62,96)),((m*88,100),(m*84,140),(m*116,140))),16,1,('#ffeccb','#fffaf0','#efa03a'))):
            ribbon(p,L,lambda t:4+w*math.sin(min(1,t*1.8)*1.57)*(1-.25*t),3,6,lambda b,k:mix(c[b] if m>0 else c[2-b] if b!=1 else c[1],'#a58fb4',.16*(k%2)),2.6)
    # staff
    p.two(box(-8.5,-40,8.5,216),'#ffe08a','#b8761c')
    for y,h,w in ((58,9,14),(76,5,12),(140,8,13),(198,18,16)): p.add(box(-w,y,w,y+h),'#fff3cc')
    p.both(poly((0,-20),(16,-16),((30,-6),(26,22),(9,30)),(9,44),(0,44)),'#d9932a','#f3b84a')
    sunhead(p.sub(SX,SY),.98)

def object_(P,x,y,s):
    """a pierced golden censer on folded white cloth, with a flanged mace and its chain"""
    p=Pen(P,x,y,s)
    # cloth
    for m in (1,-1):
        g=lambda *a:poly(*a) if m>0 else mirror(poly(*a),0)
        for i,(q,c) in enumerate(((g((0,18),((90,2),(170,6),(236,-4)),((262,10),(272,30),(262,52)),((190,72),(80,70),(0,64))),'#e3d2c2'),(g((60,20),((130,6),(190,12),(236,-4)),((226,20),(196,40),(150,68)),((110,66),(84,50),(60,20))),'#fffaf0'),(g((0,22),((40,16),(80,30),(110,66)),((70,72),(30,66),(0,66))),'#fff3dc'),(g((196,40),((226,24),(246,24),(262,52)),((240,62),(200,68),(150,68)),((170,60),(186,50),(196,40))),'#f3e2c8'))): p.add(q,mix(c,'#b9a6c4',.0 if m<0 else .14))
        p.add(g((262,48),((190,68),(80,68),(0,62)),(0,72),((80,78),(190,78),(264,58))),'#e2572e')
        for u in (40,84,128,172,214): p.add(Polygon([(m*u-5,69-.04*max(0,u-90)),(m*u,63-.05*max(0,u-90)),(m*u+5,69-.04*max(0,u-90)),(m*u,75-.05*max(0,u-90))]),'#ffd36b',1.6)
    # mace, lying behind the bowl
    q=p.sub(0,8,rot=-9); q.two(box(-210,-8,150,8),'#c98246','#9a5a30',x=0)
    for u in (-214,-150,-92,96,140): q.add(box(u,-11,u+9,11),'#ffd36b')
    q.add(disc(-220,0,12),'#ffd36b')
    for sg in (1,-1):
        for d,L in ((0,40),(1,24)): q.add(poly((150,sg*4),((156,sg*(L+2)),(172,sg*(L+8)),(188,sg*L)),((198,sg*(L-10)),(206,sg*14),(214,sg*4))),['#ffe9b0','#e9a93a'][d] if sg<0 else ['#d9932a','#b8761c'][d])
    q.add(box(150,-7,214,7),'#fff3cc'); q.add(Polygon([(214,-9),(236,0),(214,9)]),'#ffd36b')
    # censer
    p.add(poly((-24,54),((-20,44),(-12,38),(-12,30)),(12,30),((12,38),(20,44),(24,54))),'#d9932a'); p.add(box(-32,52,32,62),'#ffd36b')
    bowl=poly((-52,-12),((-52,18),(-28,36),(0,36)),((28,36),(52,18),(52,-12)))
    p.fan(bowl,0,-60,40,140,7,lambda i:['#b8761c','#d9932a','#efb23e','#ffd36b','#fff0b8','#ffd36b','#e09a2c'][i])
    lid=poly((-50,-20),((-46,-48),(-22,-58),(0,-76)),((22,-58),(46,-48),(50,-20))); p.fan(lid,0,20,215,325,7,lambda i:['#ffd36b','#fff0b8','#ffe08a','#efb23e','#e09a2c','#d9932a','#b8761c'][i])
    for a in (-30,0,30): X=a; p.add(poly((X,-54+abs(a)*.25),((X+8,-44),(X+8,-36),(X,-28)),((X-8,-36),(X-8,-44),(X,-54+abs(a)*.25))),'#ff7a2e',2.2)
    p.add(box(-57,-22,57,-10),'#fff3cc'); p.star(0,8,17,6,8,'#fff6dc','#e2572e',lead=1.6); p.add(disc(0,-82,8),'#ffd36b')
    for m in (1,-1):
        for i in range(9): t=i/8; X=m*(57+t*118); Y=-14-40*math.sin(t*3.1)*(1-t*.5)+t*28; p.add(af.rotate(af.scale(ring(X,Y,8.5,4),1.2,.8 if i%2 else .55,origin=(X,Y)),m*(-40+t*95),origin=(X,Y)),'#ffd98a',1.8)
