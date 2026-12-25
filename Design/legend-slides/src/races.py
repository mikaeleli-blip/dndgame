"""Nine race homelands + the Acolyte's temple. Local units: disc centre (0,0), R=380. python3 races.py [draft] name ..."""
import sys,os; sys.path[:0]=['/home/claude/design/art_src','/home/claude/design/art_src/classes','/home/claude/design/heroic/src']
from kit_a import *
import _martial as M
from scene import spire, moonstar
ART='/home/claude/design/art/'; TMP='/home/claude/design/slides/build/'
from kit_c import flame
_st=Pen.star
def _star(s,x,y,R,r,n,c1,c2,rot=-90,lead=None): _st(s,x,y,R,r,n,c1,c2,rot,lead or min(3.4,max(1.1,R*.05)))
Pen.star=_star
G2,GG,GP='#b9782a','#f2bd4e','#fff0c4'
def sky(p,x,y,stops,r=(0,60,120,185,255,335,430,560,720),n=(12,20,24,24,28,28,28,28),y0=-380,y1=160,a='#ffffff',b='#101840',t=.14):
    polar(p,x,y,r,n,lambda X,Y,i,k:vary(ramp(stops,(Y-y0)/(y1-y0)),i,k,a,b,t))
def sun(p,x,y,r,c1='#fff6d8',c2='#ffd98a',rays=16,L=1.5,rc=('#ffe08f','#f5ad55'),rim=GG):
    for i in range(rays):
        a=i*360/rays; p.add(Polygon([pol(x,y,r*.95,a-5.5),pol(x,y,r*(L if i%2==0 else L*.82),a),pol(x,y,r*.95,a+5.5)]),rc[i%2])
    p.add(disc(x,y,r*1.06),rim)
    for i in range(12): p.add(wedge(x,y,r*.55,r*.96,i*30,i*30+30),mix(c2,c1,.35 if i%2 else 0))
    for i in range(8): p.add(wedge(x,y,0,r*.55,i*45+15,i*45+60),c1 if i%2 else mix(c1,c2,.4))
def ground(p,ys,cols,**k):
    for i,(a,b) in enumerate(zip(ys,ys[1:])): M.band(p,a,b+14,cols[i%len(cols)],ph=i*1.7,seed=i,x0=-460,x1=460,**k)
def road(p,y0,y1,w0,w1,bend=40,n=7,c=('#ffe9b8','#e9c78a','#f7d9a0'),x0=0,x1=0):
    L=[];R=[]
    for i in range(n*6+1):
        t=i/(n*6); y=y0+(y1-y0)*t**1.35; w=w0+(w1-w0)*t**1.35; x=x0+(x1-x0)*t+math.sin(t*math.pi*2)*bend*(1-.35*t); L.append((x-w/2,y)); R.append((x+w/2,y))
    for i in range(n): p.add(Polygon(L[i*6:i*6+7]+R[i*6:i*6+7][::-1]).buffer(0),c[i%3])
def tree(p,x,y,h,w,c1,c2,tr='#7a4a2a'):
    p.add(box(x-w*.07,y-h*.4,x+w*.07,y),tr); g=poly((x,y-h),((x+w*.5,y-h*.8),(x+w*.55,y-h*.2),(x,y-h*.18)),((x-w*.55,y-h*.2),(x-w*.5,y-h*.8),(x,y-h)))
    p.two(g,c1,c2,x)
def dwarf(p):
    sky(p,0,-150,[(0,'#1d3f77'),(.45,'#4b86b8'),(.8,'#bcd6dd'),(1,'#ffe2b0')])
    crag(p,(-235,-255),-470,-30,220,6,2,[(0,'#8fb1cc'),(1,'#4a6c93')],[(0,'#4c6b94'),(1,'#2b4469')],('#ffffff','#cfe0ec'),2)
    crag(p,(238,-235),30,470,220,6,5,[(0,'#8fb1cc'),(1,'#4a6c93')],[(0,'#4c6b94'),(1,'#2b4469')],('#ffffff','#cfe0ec'),2)
    crag(p,(0,-345),-330,330,250,7,3,[(0,'#a9bccd'),(1,'#5f7896')],[(0,'#607a99'),(1,'#33496b')],('#ffffff','#dbe7ef'),2)
    # the gate
    arch=lambda w,t,b:poly((-w,b),(-w,t+w*.7),(-w*.55,t),(w*.55,t),(w,t+w*.7),(w,b))
    p.two(arch(168,-120,250),'#c3cfd8','#8295ab')
    for y in (-60,-8,44,96,148,200):
        for m in (-1,1): p.add(box(min(m*118,m*168),y,max(m*118,m*168),y+3),'#3b4d68',0)
    p.add(arch(118,-72,250),G2); G=arch(106,-58,250)
    p.fan(G,0,150,180,360,14,lambda i:['#ffe9a0','#ffb347','#f58a34'][i%3]); p.add(G.intersection(box(-200,150,200,260)),'#ffd573')
    # half open doors with a hammer band
    for m in (-1,1):
        d=Polygon([(m*106,250),(m*106,-10),(m*58,-58),(m*58,-58),(m*52,226)]).intersection(box(-300,-58,300,260)); p.add(d,'#28507a' if m<0 else '#1e3d61')
        for y in (20,110,200): p.add(d.intersection(box(-200,y,200,y+18)),GG)
    # anvil silhouette against the fire
    p.add(poly((-44,150),(46,150),((40,172),(20,172),(16,184)),(16,204),(32,220),(-32,220),(-16,204),(-16,184),((-22,172),(-50,170),(-66,154))),'#2a3050')
    p.star(0,128,30,9,8,'#ffffff','#ffe08f')
    p.add(Polygon([(0,-190),(34,-150),(0,-110),(-34,-150)]),GG); p.two(Polygon([(0,-178),(23,-150),(0,-122),(-23,-150)]),'#8fe3e6','#2f8798')
    for i in range(6): w=130+i*34; p.add(box(-w,246+i*26,w,274+i*26),['#d5dde2','#9fb0c1'][i%2])
    for m in (-1,1):
        x=m*232; p.add(box(x-22,150,x+22,300),'#6d83a0'); p.add(Polygon([(x-34,150),(x+34,150),(x+24,128),(x-24,128)]),GG)
        a,b=(poly((x,40),((x-30,86),(x-28,120),(x,128)),(x,40)),poly((x,40),((x+30,86),(x+28,120),(x,128)),(x,40))); p.add(a,'#ffd35e'); p.add(b,'#f0803a')
    ground(p,(300,345,400),[['#3f587a','#4c688b'],['#2c4263','#35507a']])
def birch(p,x,yb,yt,w,lean=0,seed=1):
    r=random.Random(seed); f=lambda t:(x+lean*t*t,yb+(yt-yb)*t); n=9
    for i in range(n):
        t0,t1=i/n,(i+1)/n; (a,b),(c,d)=f(t0),f(t1); k0,k1=w*(1-.45*t0),w*(1-.45*t1)
        p.add(Polygon([(a-k0/2,b),(a,b),(c,d),(c-k1/2,d)]),'#f7f3e2' if i%2 else '#e2e9e0'); p.add(Polygon([(a,b),(a+k0/2,b),(c+k1/2,d),(c,d)]),'#a9c4c4' if i%2 else '#8fb0b5')
        s=r.choice((-1,1)); y=(b+d)/2; X=(a+c)/2+s*k0*.18; p.add(Polygon([(X-k0*.22,y),(X,y-4),(X+k0*.22,y),(X,y+4)]),'#3a4650',0)
def canopy(p,x,y,n,rad,seed,cols,L=70,asp=.7):
    r=random.Random(seed)
    for i in range(n):
        a=r.uniform(0,360); d=rad*r.random()**.5; c=cols[i%len(cols)]; p.leaf(x+d*math.cos(math.radians(a)),y+d*asp*math.sin(math.radians(a)),L*r.uniform(.8,1.2),L*.45,a+r.uniform(-30,30),c[0],c[1])
def elf(p):
    sky(p,0,-120,[(0,'#123a5e'),(.4,'#1f7f93'),(.75,'#7fd0c4'),(1,'#f7efc4')])
    sun(p,0,-120,120,'#fffef2','#dff0df',16,1.6,('#e9f6d8','#9fd9c8'),'#d9e6cf')
    for x,h,c in ((-300,230,0),(-215,180,1),(215,190,1),(300,240,0),(-140,120,2),(140,126,2)): tree(p,x,150,h,95,['#2a8d86','#4aa79a','#86c9b4'][c],['#17636a','#2a7f82','#5fae9f'][c],'#285a60')
    # leaf-roofed hall
    for dx,w,h,r in ((-104,34,70,70),(104,34,70,70),(-56,40,118,96),(56,40,118,96),(0,58,176,140)): spire(p,dx,150,w,h,r,'#f3efdc','#a9c4c4','#a8dc9a','#3f9a7a')
    p.add(poly((-22,152),(-22,104),((-22,80),(-8,70),(0,58)),((8,70),(22,80),(22,104)),(22,152)),'#ffd772')
    # bridge over the falls
    ground(p,(150,190),[['#3a9a7e','#5bb48c','#2f8570']],amp=3)
    for i in range(7): p.add(Polygon([(-66+i*19,196),(-47+i*19,196),(-52+i*21+(i-3)*5,400),(-73+i*21+(i-3)*5,400)]),['#dff6ee','#8fdcd6','#4fb7c2','#bfeee6'][i%4])
    for m in (-1,1):
        g=Polygon([(m*66,190),(m*470,176),(m*470,400),(m*108,400)]); p.fan(g,m*60,120,0,180,10,lambda i:['#1d6f68','#2a8d7a','#185a60'][i%3])
    top=bez((-190,232),(-90,140),(90,140),(190,232),28); lo=bez((-190,270),(-80,176),(80,176),(190,270),28)
    for i in range(14): p.add(Polygon(top[i*2:i*2+3]+lo[i*2:i*2+3][::-1]),'#fff6dc' if i%2 else '#d5e2d2')
    p.add(taper([(x,y-22) for x,y in top],6,6),GG)
    for i in range(2,28,4): x,y=top[i]; p.add(box(x-2.5,y-20,x+2.5,y),GG,1.6)
    for m,s in ((-1,3),(1,8)):
        birch(p,m*330,400,-400,54,m*-14,s); birch(p,m*222,400,-400,36,m*-46,s+1)
        canopy(p,m*285,-300,22,140,s,[('#c9efc4','#3f9f86'),('#7fd6c4','#2a8d86'),('#e6f3b0','#8ab860')],84)
def halfling(p):
    sky(p,0,-60,[(0,'#3f94c9'),(.45,'#8fcbe0'),(.8,'#ffe7a8'),(1,'#ffc86a')],b='#2a6aa8')
    sun(p,0,-70,140,'#fffbe0','#ffdf7a',20,1.5)
    for x,w,h in ((-300,240,90),(310,250,100)): p.two(poly((x-w,170),((x-w*.5,170-h*1.5),(x+w*.5,170-h*1.5),(x+w,170))),'#8fc05a','#5f9a44',x)
    # the hill
    H=poly((-330,260),((-250,40),(-140,-110),(0,-112)),((140,-110),(250,40),(330,260)))
    p.fan(H,0,340,180,360,18,lambda i:['#7cc04e','#5fa83f','#93cf5c','#4d9238'][(i*3)%4])
    p.add(poly((-330,262),((-250,42),(-140,-108),(0,-112)),((140,-108),(250,42),(330,262)),((236,74),(130,-84),(0,-86)),((-130,-84),(-236,74),(-330,262))),'#b9e07a')
    # chimney
    p.add(box(84,-168,118,-78),'#c9764a'); p.add(box(78,-178,124,-164),'#8f4526')
    for i,(x,y,r) in enumerate(((112,-206,17),(134,-240,23),(118,-284,29))): p.add(af.scale(disc(x,y,r),1.25,.9),'#fff8e6' if i%2 else '#e6edf0')
    # arched door under a stone porch
    arch=lambda x,w,t,b:poly((x-w,b),(x-w,t+w),((x-w,t+w*.45),(x-w*.55,t),(x,t)),((x+w*.55,t),(x+w,t+w*.45),(x+w,t+w)),(x+w,b))
    O=arch(0,98,10,222); I=arch(0,70,40,222)
    for i in range(13): p.add(O.difference(I).intersection(wedge(0,120,0,240,170+i*200/13,170+(i+1)*200/13)),['#f2e2c0','#d5b98c','#e6cfa4'][i%3])
    for m in (-1,1): p.add(O.difference(I).intersection(box(min(m*60,m*110),100+0,max(m*60,m*110),162)),'#e6cfa4'); p.add(O.difference(I).intersection(box(min(m*60,m*110),162,max(m*60,m*110),224)),'#d5b98c')
    for i in range(5): p.add(I.intersection(box(-70+i*28,0,-42+i*28,230)),['#e2573a','#c73f32'][i%2])
    for y in (92,176): p.add(I.intersection(box(-70,y,70,y+9)),GG,2)
    p.add(disc(44,142,8),GG,2); p.star(0,66,16,6,8,'#fff3c0','#ffc04a')
    for m in (-1,1):
        x=m*172; p.add(arch(x,40,72,164),'#8f4526'); W=arch(x,31,82,156); p.two(W,'#ffe89a','#ffd05a',x); p.add(box(x-3,82,x+3,156),'#8f4526',1.4); p.add(box(x-31,116,x+31,122),'#8f4526',1.4); p.add(box(x-46,160,x+46,174),'#a8683a')
        for i in range(4): p.add(disc(x-33+i*22,157,9),['#f06a7a','#ffd35e'][i%2],2)
    ground(p,(214,262,320,400),[['#e9b94a','#f7d46a','#d99a3c'],['#8fbf4a','#a9d05e','#74a83f'],['#4f9038','#5fa345','#3f7d34']])
    road(p,214,400,70,200,18,6)
    for m in (-1,1):
        for i in range(5):
            x=m*(150+i*52); y=330+(i%2)*26; p.add(taper([(x,y+60),(x+m*3,y-50)],5,3),'#d9a63c',1.6)
            for j in range(4):
                for s in (-1,1): p.leaf(x+m*2,y-20-j*17,30,17,-90+s*30,'#ffe08a','#e9a93a')
def human(p):
    sky(p,20,-40,[(0,'#2b4f9c'),(.4,'#7a78c0'),(.72,'#f2a07a'),(1,'#ffdc8a')])
    sun(p,20,-40,104,'#fff8dc','#ffd98a',18,1.7)
    for x,w,h in ((-330,190,120),(330,200,130)): p.two(poly((x-w,150),(x-w*.3,150-h),(x+w*.1,150-h*.8),(x+w,150)),'#8a7cb8','#5a5596',x-w*.3)
    ground(p,(140,176,220,275,335,400),[['#ffd98a','#8fc3cf','#f2b27a'],['#5fb0c4','#3f97b0','#8fd0d6'],['#2f86a3','#2a759a','#4aa0b5'],['#226a90','#1d5c82'],['#174c70','#1d5a7c']],cut=90)
    # lighthouse and quay
    p.add(Polygon([(-400,190),(-168,190),(-150,232),(-400,250)]),'#7d6a72'); 
    for i in range(5): y0,y1=182-i*52,182-(i+1)*52; w0,w1=36-i*3.4,36-(i+1)*3.4; p.two(Polygon([(-225-w0,y0),(-225+w0,y0),(-225+w1,y1),(-225-w1,y1)]),['#fff4dc','#e2574a'][i%2],['#d9c3b0','#a8323a'][i%2],-225)
    p.add(box(-255,-90,-195,-76),G2); p.add(box(-243,-122,-207,-90),'#fff3a8'); p.add(Polygon([(-254,-122),(-196,-122),(-225,-158)]),'#c23a42')
    for a in (-14,12): p.add(Polygon([(-243,-106),pol(-243,-106,220,180+a-7),pol(-243,-106,220,180+a+7)]),'#fff0b8'); 
    # houses on the right quay
    p.add(Polygon([(400,250),(196,232),(214,196),(400,190)]),'#6a5a70')
    for x,w,h,c in ((226,44,56,'#f0d9b0'),(272,50,84,'#e9b98a'),(326,56,64,'#f5e3c0'),(378,50,96,'#dca880')):
        p.two(box(x-w/2,196-h,x+w/2,196),c,mix(c,'#5a4a70',.3),x); p.two(Polygon([(x-w/2-5,196-h),(x+w/2+5,196-h),(x,196-h-34)]),'#d8583e','#9c3038',x); p.add(box(x-6,196-h+14,x+6,196-h+32),'#ffd772',1.8)
    # ship
    p.add(box(-6,-236,6,170),'#7a4a2a'); p.add(box(82,-120,90,176),'#7a4a2a')
    def sail(x0,x1,y0,y1,bulge,n,c):
        f=lambda t,s:( (x0+(x1-x0)*s)+bulge*math.sin(math.pi*t)*(1+.35*s) , y0+(y1-y0)*t+ (12*math.sin(math.pi*s)*(t)) )
        for i in range(n):
            a=[f(t/12,i/n) for t in range(13)]; b=[f(t/12,(i+1)/n) for t in range(13)]; p.add(Polygon(a+b[::-1]).buffer(0),c[i%2])
    sail(-86,78,-196,18,20,6,('#fff6e0','#e2574a')); sail(-100,94,30,130,22,6,('#fff6e0','#d8453e')); sail(50,140,-92,96,20,3,('#ffe7b8','#f2c98a'))
    p.add(poly((0,-236),((24,-256),(44,-230),(70,-248)),(66,-222),((42,-206),(24,-232),(0,-214))),GG)
    p.add(Polygon([(-94,-202),(94,-202),(94,-194),(-94,-194)]),'#7a4a2a'); 
    p.add(poly((-172,150),((-120,166),(90,170),(188,128)),((184,200),(140,236),(110,240)),(-96,240),((-134,224),(-160,190),(-172,150))),'#9c5a30')
    p.add(poly((-172,150),((-120,166),(90,170),(188,128)),((186,150),(184,160),(180,168)),((90,200),(-110,196),(-160,184))),GG); 
    p.add(poly((-152,206),((-90,222),(80,226),(168,196)),((150,226),(130,236),(110,240)),(-96,240)),'#6f3a24')
    p.add(taper([(-160,154),(-236,112)],8,4),'#7a4a2a')
    for i in range(5): x=-120+i*56; p.add(poly((x-34,252),((x-10,236),(x+10,236),(x+34,252)),((x+10,262),(x-10,262),(x-34,252))),'#dff3ee' if i%2 else '#a9dcdc',2)
def dragonborn(p):
    sky(p,0,-190,[(0,'#4a1438'),(.35,'#a32a3a'),(.7,'#f07a35'),(1,'#ffd35e')],b='#4a0a30',a='#ffd98a')
    for m in (-1,1): crag(p,(m*300,-70),m*300-190,m*300+190,220,5,4 if m<0 else 9,[(0,'#b0484a'),(1,'#6b2444')],[(0,'#7a2a44'),(1,'#421638')],side=1)
    # fire fountain
    for a,L,W,c,d,e in ((-112,215,70,.5,'#ff8a3a','#d8402e'),(-68,215,70,-.5,'#ff8a3a','#d8402e'),(-90,235,76,.45,'#ffb347','#f0702e'),(-98,165,52,-.4,'#ffe98a','#ffc04a'),(-82,120,40,.4,'#fffbe0','#ffe98a')):
        g,h=flame(0,-104,L,W,a,c); p.add(g,d); p.add(h,e)
    crag(p,(0,-150),-300,300,260,7,6,[(0,'#c0585a'),(1,'#7a2a48')],[(0,'#7f2f4a'),(1,'#3f1536')])
    p.add(poly((-74,-104),((-40,-128),(40,-128),(74,-104)),((40,-84),(-40,-84),(-74,-104))),'#fff0a8')
    pts=[(0,-100),(-16,-50),(18,0),(-10,60),(34,120),(16,190),(60,260)]
    for q,w0,w1 in ((bez((0,-104),(-46,-20),(50,50),(-4,250),40),26,70),(bez((26,-100),(60,-30),(70,60),(150,250),40),14,40),(bez((-26,-100),(-70,-20),(-60,80),(-160,250),40),14,42)):
        for i in range(8): s=q[i*5:i*5+6]; p.add(taper(s,w0+(w1-w0)*i/8,w0+(w1-w0)*(i+1)/8),['#ffe07a','#ff9a3a','#ffc04a'][i%3])
    # horn gate and stepped terrace
    ground(p,(236,280,335,400),[['#ffb347','#ffd573','#f58a34'],['#8f2f3f','#6f2340','#a63c40'],['#4f1a38','#3a1230']],cut=100)
    for m in (-1,1):
        c=bez((m*250,330),(m*262,140),(m*220,20),(m*96,-24),40); c=[(x,y) for x,y in c]
        for i in range(8):
            s=c[i*5:i*5+6]; w0,w1=62*(1-i/8.4),62*(1-(i+1)/8.4); g=taper(s,w0,w1); V=np.array(s); p.add(g,['#fff0c8','#f2cf8a'][i%2]); 
            q=taper([(x+m*w0*.24,y+w0*.10) for x,y in s],w0*.46,w1*.46).intersection(g); p.add(q,['#c98f4a','#a8703a'][i%2])
    for i in range(5): w=150+i*34; p.add(box(-w,296+i*24,w,322+i*24),['#d9874a','#a84f3a'][i%2])
def mush(p,x,yb,h,w,c1,c2,win=0,spots=True):
    st=poly((x-w*.20,yb),((x-w*.13,yb-h*.4),(x-w*.15,yb-h*.5),(x-w*.13,yb-h*.62)),(x+w*.13,yb-h*.62),((x+w*.15,yb-h*.5),(x+w*.13,yb-h*.4),(x+w*.20,yb))); p.two(st,'#fff0cc','#c9b3b8',x)
    y=yb-h*.56; p.add(af.scale(disc(x,y,w*.5),1,.20),'#e9c79a')
    cap=poly((x-w*.54,y),((x-w*.5,y-h*.36),(x-w*.2,y-h*.5),(x,y-h*.5)),((x+w*.2,y-h*.5),(x+w*.5,y-h*.36),(x+w*.54,y)),((x+w*.25,y-h*.07),(x-w*.25,y-h*.07),(x-w*.54,y)))
    p.fan(cap,x,y+h*.12,180,360,7,lambda i:mix(c1,c2,i/6))
    if spots:
        for dx,dy,r in ((-.26,.17,.06),(-.02,.33,.075),(.24,.2,.06),(.05,.13,.04),(-.36,.07,.035)): p.add(disc(x+dx*w,y-dy*h,r*w),'#fff6dc',2)
    if win: 
        p.add(poly((x-w*.07,yb),(x-w*.07,yb-h*.16),((x-w*.07,yb-h*.24),(x+w*.07,yb-h*.24),(x+w*.07,yb-h*.16)),(x+w*.07,yb)),'#8f4526'); p.add(disc(x,yb-h*.38,w*.05),'#ffd772')
def crystal(p,x,y,L,w,a,c):
    pts=[(0,0),(-w*.42,-L*.12),(-w/2,-L*.72),(0,-L),(w/2,-L*.72),(w*.42,-L*.12)]; m=(-w*.05,-L*.6); f=lambda q:M.place(Polygon(q),x,y,a)
    p.add(f([pts[3],pts[2],m]),c[0]); p.add(f([pts[3],pts[4],m]),c[1]); p.add(f([pts[2],pts[1],pts[0],m]),c[1]); p.add(f([pts[4],pts[5],pts[0],m]),c[2])
def cog(p,x,y,R,n,c=('#ffcf66','#c98530'),rot=0):
    t=[]
    for i in range(n): a=rot+i*360/n; w=360/n; t+=[pol(x,y,R*.82,a-w*.3),pol(x,y,R,a-w*.18),pol(x,y,R,a+w*.18),pol(x,y,R*.82,a+w*.3)]
    p.two(Polygon(t),c[0],c[1],x)
    for i in range(6): p.add(wedge(x,y,R*.28,R*.64,i*60+6,i*60+54),'#2a5f7c' if i%2 else '#1f4f6b',2)
    p.add(disc(x,y,R*.2),GG)
V1=('#e6b8ff','#a45ce0','#6a35a8'); T1=('#c8fff2','#5fd6cc','#2a8a9a')
def gnome(p):
    polar(p,0,-20,(0,70,140,210,290,380,560),(12,20,24,24,24,24),lambda x,y,i,k:vary(['#fff0b0','#ffc86a','#e07a5a','#8f4a8a','#4f3580','#2c2360'][i],i,k,'#ffffff','#1a1440',.16))
    # cave mouth
    r=random.Random(5)
    for m in (-1,1):
        for i in range(5):
            x=m*(70+i*74); L=[70,120,96,180,230][i]; p.two(Polygon([(x-40,-400),(x+40,-400),(x+m*6,-372+L)]),'#6a56a8','#3f3278',x)
        crag(p,(m*330,-180),m*330-120,m*330+130,300,6,3+m,[(0,'#7a62b0'),(1,'#4a3a86')],[(0,'#4a3a86'),(1,'#2a2058')])
    for x,y,L,w,a,c in ((-232,190,170,52,-12,V1),(-280,200,120,40,-30,T1),(-190,200,110,36,12,T1),(240,196,160,50,14,T1),(290,204,120,40,30,V1),(196,204,100,34,-14,V1)): crystal(p,x,y,L,w,a,c)
    cog(p,-138,-70,58,11); cog(p,-196,-150,40,9,('#f0a878','#b0613a'),12); cog(p,146,-84,48,10,('#f0a878','#b0613a'),8)
    p.add(box(-142,-70,-134,190),G2); p.add(box(142,-84,150,190),G2)
    mush(p,-112,216,170,150,'#ffcf66','#d9702e',1); mush(p,124,222,190,166,'#8fe3d6','#2a8a9a',1); mush(p,0,240,390,320,'#ff7a62','#a8264a',1)
    p.add(disc(-46,-24+94,1),'#fff',0)
    ground(p,(212,256,312,400),[['#5fae8a','#7cc48f','#3f8f80'],['#2f7f8c','#3f97a0','#256a80'],['#3a2f70','#2c2458','#4a3f88']],cut=100)
    road(p,226,400,60,170,22,6,('#ffe3a0','#e9b878','#f7cf8a'))
    for x,h,w,c in ((-250,84,74,V1),(250,90,80,V1),(-170,50,46,T1),(176,54,48,T1)): mush(p,x,330,h,w,c[1],c[2],0)
def half_elf(p):
    # night and day meet over one bridge
    polar(p,0,-120,(0,70,130,195,265,345,440,560,720),(12,20,24,24,28,28,28,28),lambda x,y,i,k:vary(ramp([(0,'#16305e'),(.5,'#1f7488'),(1,'#9fdccb')] if x<0 else [(0,'#d9702e'),(.5,'#f5a94a'),(1,'#ffeaa0')],(y+380)/520),i,k,'#ffffff','#101840' if x<0 else '#a8323a',.13))
    x,y,r=0,-120,112
    for i in range(16):
        a=i*22.5+11.25; day=math.cos(math.radians(a))>0; p.add(Polygon([pol(x,y,r,a-6),pol(x,y,r*(1.62 if i%2 else 1.4),a),pol(x,y,r,a+6)]),'#ffe08f' if day else '#bfeee6')
    p.add(disc(x,y,r*1.07),GG); R=box(0,-500,500,500); L=box(-500,-500,0,500); D=disc(x,y,r)
    for i in range(12): g=wedge(x,y,0,r,i*30,i*30+30); p.add(g.intersection(R),'#fff6c8' if i%2 else '#ffd76a'); 
    p.add(D.intersection(L),'#1b3a78'); C=D.difference(disc(x+34,y-4,r*.80)).intersection(L)
    for i in range(8): p.add(C.intersection(wedge(x,y,0,r*1.2,90+i*22.5,112.5+i*22.5)),'#ffffff' if i%2 else '#cfe9e6')
    for sx,sy,s in ((-150,-300,16),(-210,-190,12),(-62,-120,17),(-90,-330,11)): p.star(sx,sy,s,s*.35,4,'#ffffff','#9fdfe6',lead=1.6)
    for x,h in ((-330,150),(-255,190),(-180,150)): tree(p,x,140,h,90,'#3f9a96','#1d6470','#23505c')
    p.two(poly((40,150),((120,40),(300,30),(470,120)),(470,170),(40,170)),'#e9c04e','#c98a35',230)
    for x,w,h,c in ((190,42,54,'#f5e3c0'),(236,48,78,'#f0d0a0'),(288,46,58,'#f5e3c0')):
        p.two(box(x-w/2,120-h,x+w/2,120),c,mix(c,'#a85a3a',.3),x); p.two(Polygon([(x-w/2-5,120-h),(x+w/2+5,120-h),(x,120-h-36)]),'#c2473a','#8f2f38',x); p.add(box(x-5,120-h+14,x+5,120-h+30),'#7a4a2a',1.6)
    ground(p,(146,190),[['#2f8f86','#3fa08a','#2f8f86']],amp=3); p.add(box(0,146,470,196).intersection(FRAME),'#a9c04a')
    for i in range(6): p.add(Polygon(M.wavy(190+i*36,-460,460,4,i*1.3)+[(460,250+i*36),(-460,250+i*36)]),['#bfeee6','#7fd0d0','#4fb0c0','#3596ad','#28809a','#1f6a86'][i])
    top=bez((-300,250),(-130,70),(130,70),(300,250),32); inner=Polygon(arc(0,262,120,180,360,24)); body=Polygon(top+[(300,330),(-300,330)]).difference(af.scale(inner,1.0,.86,origin=(0,262))).difference(box(-120,261,120,400))
    p.fan(body,0,280,180,360,20,lambda i:(['#cfe0dc','#a3c4c6'] if i<10 else ['#ffe6b0','#e9bf84'])[i%2]); p.add(body.intersection(box(-400,280,400,340)),'#8a94a0')
    for i in range(16): p.add(Polygon([(x,y-16) for x,y in top[i*2:i*2+3]]+[(x,y+6) for x,y in top[i*2:i*2+3][::-1]]),('#ffffff' if i%2 else '#dbe9e4') if i<8 else ('#fff0c4' if i%2 else '#f2cf8a'))
    for m in (-1,1):
        q=pol; x=m*300; p.add(box(x-9,110,x+9,300),GG); p.star(x,96,30,11,8,'#ffffff' if m<0 else '#fff3a8','#8fe3e6' if m<0 else '#ffb347')
    ground(p,(330,400),[['#256a80','#1f5a76']])
    birch(p,-352,400,-400,50,26,4); canopy(p,-320,-290,20,130,3,[('#c9efc4','#3f9f86'),('#7fd6c4','#2a8d86')],84)
    p.two(Polygon([(328,400),(388,400),(372,60),(400,-400),(330,-400),(346,60)]),'#a8683a','#6f3f24',360); canopy(p,315,-290,20,135,6,[('#f7c04a','#c9702a'),('#c9d85a','#6f9a3a'),('#f0903a','#b84a2a')],88)
def half_orc(p):
    sky(p,0,-130,[(0,'#26304a'),(.4,'#5a4a6a'),(.72,'#c24a42'),(1,'#ffab5a')],a='#ffb08a')
    sun(p,0,-130,122,'#ffe0b0','#f0704a',14,1.0,rim='#8f2f38')
    for m in (-1,1):
        bank(p,[(0,0,80),(90,-20,70),(170,10,90),(260,0,90)],m*120,-350,lambda i:['#4a5570','#38425c','#5d6a86'][i%3],'#ffb08a',0,-130,180,360,7,7,sx=m)
    M.peak(p,-280,190,190,190,'#8a6a80','#54466a',seed=1); M.peak(p,290,190,200,210,'#8a6a80','#54466a',seed=2)
    ground(p,(176,220,275,335,400),[['#d9874a','#c26a40','#e9a35a'],['#a8563a','#94463a','#bb6a42'],['#6f3438','#7f3f3c'],['#432838','#523040']])
    # palisade
    for m in (-1,1):
        for i in range(6): x=m*(188+i*36); h=130-(i%2)*18; p.two(Polygon([(x-15,232),(x-13,232-h),(x,232-h-32),(x+13,232-h),(x+15,232)]),'#a8764a','#6a4030',x)
        p.add(box(min(m*170,m*400),158,max(m*170,m*400),170),'#8c2f3c')
    # tusk gate
    for m in (-1,1):
        c=bez((m*120,262),(m*220,90),(m*190,-130),(m*34,-248),40)
        for i in range(8):
            s=c[i*5:i*5+6]; w0,w1=66*(1-i/8.3)**.8,66*max(.02,1-(i+1)/8.3)**.8; g=taper(s,w0,w1); p.add(g,['#fff8e2','#f2deb8'][i%2]); p.add(taper([(x+m*w0*.26,y+w0*.08) for x,y in s],w0*.42,w1*.42).intersection(g),['#d0a878','#b58a60'][i%2])
        for t in (6,18): x,y=c[t]; p.add(af.rotate(box(x-40,y-8,x+40,y+8),m*(-8-t*.9)),'#5d7486')
    # banner drum: a plain shield of iron
    p.add(disc(0,-60,1),'#fff',0)
    # bonfire
    for a,L,W,c,d,e in ((-114,170,58,.5,'#ff8a3a','#d8402e'),(-66,170,58,-.5,'#ff8a3a','#d8402e'),(-90,215,74,.45,'#ffc04a','#f0702e'),(-86,130,48,-.4,'#fffbe0','#ffe07a')):
        g,h=flame(0,266,L,W,a,c); p.add(g,d); p.add(h,e)
    for a in (-24,24,0): p.add(af.rotate(box(-76,256,76,276),a*.6),'#7a4a34')
    for i in range(7): x=-96+i*32; p.add(af.scale(disc(x,290,18),1,.72),['#8fa0ae','#6d8092'][i%2])
def tiefling(p):
    sky(p,0,-150,[(0,'#170f38'),(.35,'#3a1f6a'),(.7,'#8f2f78'),(1,'#f0604a')],a='#c9a0ff')
    # horned moon
    p.add(disc(0,-150,150),'#2a1650'); cr=disc(0,-150,146).difference(disc(0,-206,118))
    for i in range(14): p.add(cr.intersection(wedge(0,-150,0,200,-30+i*17.2,-30+i*17.2+17.2)),['#fff0dc','#ffb0a0','#ffd6b8'][i%3])
    p.star(0,-216,46,15,4,'#ffe9b0','#f0803a'); p.star(0,-216,26,10,4,'#ffffff','#ffd98a',rot=-45)
    for x,y,s in ((-190,-300,13),(200,-290,15),(-250,-160,10),(255,-150,11),(120,-350,9),(-110,-355,9)): p.star(x,y,s,s*.35,4,'#ffffff','#c9a0ff',lead=1.6)
    # crooked city
    r=random.Random(7)
    def house(x,w,h,rh,lean,c1,c2,r1,r2):
        yb=230; t=yb-h; f=lambda px,py:(px+lean*(yb-py)/200,py)
        p.add(Polygon([f(x-w/2,yb),f(x-w*.42,t),f(x+w*.06,t),f(x+w*.06,yb)]),c1); p.add(Polygon([f(x+w*.06,yb),f(x+w*.06,t),f(x+w*.42,t),f(x+w/2,yb)]),c2)
        ap=f(x+lean*.2,t-rh); p.add(Polygon([f(x-w*.62,t+6),ap,f(x+w*.08,t+6)]),r1); p.add(Polygon([f(x+w*.08,t+6),ap,f(x+w*.62,t+6)]),r2)
        n=int((h-30)/52)
        for i in range(max(1,n)): X,Y=f(x-w*.12,t+34+i*52); p.add(poly((X-8,Y+24),(X-8,Y+4),((X-7,Y-8),(X+7,Y-8),(X+8,Y+4)),(X+8,Y+24)),'#ffb347' if i%2 else '#ffd772',2)
    for a in ((-320,90,150,110,10),(320,90,160,120,-10),(-236,80,200,130,-14),(238,84,210,140,14),(-90,70,150,120,18),(96,72,160,120,-18)): house(*a,'#5a3a86','#34205e','#7a3a8a','#4a2068')
    for a in ((-160,86,240,170,12),(164,86,230,160,-14)): house(*a,'#6f4a9c','#3f2670','#c23a5a','#7a1f4a')
    house(0,120,220,190,0,'#8a5cb8','#4a2f80','#e0506a','#8a1f4a')
    p.add(poly((-24,232),(-24,176),((-24,140),(24,140),(24,176)),(24,232)),'#ffd772')
    ground(p,(226,268,322,400),[['#ff9a4a','#ffc86a','#f0603a'],['#a82a5a','#c23a5a','#8a2458'],['#3a1a58','#2a1246','#4a2468']],cut=90)
    road(p,232,400,48,150,16,6,('#ffe0b0','#f0a878','#ffc890'))
    for x,y,s in ((-170,352,1.0),(176,350,1.0),(-250,318,.8),(256,320,.8),(-110,378,.7),(118,380,.7)):
        p.add(taper([(x,y+60),(x+4,y)],5,4),'#3f8a8a',1.6)
        for i in range(5):
            a=-90+i*72; g,h=leaf(x,y,44*s,30*s,a,0); p.add(g,'#f4e9ff'); p.add(h,'#a98af0')
        p.add(disc(x,y,8*s),GG,2)
def acolyte(p):
    """a wayside temple that shelters travellers: open door, lamps, road; no real-world symbols"""
    sky(p,0,-150,[(0,'#2a3f8a'),(.4,'#5f78b8'),(.72,'#f2b08a'),(1,'#ffe3a0')])
    sun(p,0,-150,112,'#fffbe6','#ffdf9a',24,1.75)
    M.peak(p,-300,130,200,170,'#8a86c0','#5a5c9c','#fff0dc',seed=2); M.peak(p,300,130,210,190,'#8a86c0','#5a5c9c','#fff0dc',seed=4)
    p.fan(poly((-470,190),((-250,90),(-120,84),(0,84)),((120,84),(250,90),(470,190))),0,330,180,360,14,lambda i:['#6fa85a','#5a944e','#86b866'][i%3])
    # steps, columns, pediment
    for i in range(4): w=214-i*13; p.add(box(-w,150-i*15,w,166-i*15),['#e9e0cc','#c9bfb8'][i%2])
    p.add(box(-160,-62,160,106),'#6a5a8a')
    p.add(poly((-40,106),(-40,-2),((-40,-46),(40,-46),(40,-2)),(40,106)),GG); D=poly((-31,106),(-31,0),((-31,-34),(31,-34),(31,0)),(31,106)); p.fan(D,0,106,180,360,8,lambda i:['#fff6c8','#ffd35e','#ffe694'][i%3])
    for x in (-150,-96,96,150): 
        for j,c in enumerate(('#fffaf0','#e6dcd0','#b5abc0')): p.add(box(x-17+j*11.4,-62,x-17+(j+1)*11.4,96),c)
        p.add(box(x-24,-74,x+24,-60),GG); p.add(box(x-23,94,x+23,107),'#e9e0cc')
    p.add(box(-190,-96,190,-73),'#f3ead8'); p.add(box(-198,-104,198,-94),GG)
    T=Polygon([(-204,-104),(0,-196),(204,-104)]); p.two(T,'#4aa0b0','#2a7088'); p.two(Polygon([(-146,-112),(0,-178),(146,-112)]),'#fff4dc','#e0cdb0')
    p.star(0,-134,34,13,8,'#ffd36b','#d8713a'); p.add(disc(0,-134,9),'#fffdf0',2)
    for x,h in ((-276,170),(-232,130),(236,136),(282,176)): p.add(box(x-5,150,x+5,176),'#6a4030'); p.two(poly((x,172-h),((x+34,172-h*.45),(x+30,166),(x,166)),((x-30,166),(x-34,172-h*.45),(x,172-h))),'#3f8f6a','#1f5f56',x)
    ground(p,(166,216,275,335,400),[['#7fb85c','#93c86a','#6aa450'],['#5a984a','#6fac58'],['#3f7d4a','#4a8c50'],['#28604a','#326c4e']])
    road(p,166,400,66,240,46,8)
    for m,y,s in ((-1,250,1.),(1,250,1.),(-1,330,1.5),(1,330,1.5)):
        x=m*(120 if s==1 else 205); p.add(box(x-4*s,y-62*s,x+4*s,y+20*s),'#7a4a2a'); p.add(Polygon([(x-15*s,y-62*s),(x+15*s,y-62*s),(x+18*s,y-94*s),(x-18*s,y-94*s)]),'#ffd35e'); p.add(Polygon([(x-22*s,y-94*s),(x+22*s,y-94*s),(x,y-112*s)]),'#2a7088')
D=dict(dwarf=(dwarf,[(0,120,120,.4),(0,-150,260,.15)],0),elf=(elf,[(0,-120,130,.35),(0,100,150,.15)],0),halfling=(halfling,[(0,-70,170,.3),(0,110,110,.12)],0),human=(human,[(20,-40,150,.4)],0),
 dragonborn=(dragonborn,[(0,-160,150,.45),(0,120,140,.2)],0),gnome=(gnome,[(0,-10,170,.35)],0),half_elf=(half_elf,[(0,-120,140,.35)],0),half_orc=(half_orc,[(0,200,140,.45),(0,-130,140,.2)],0),
 tiefling=(tiefling,[(0,-120,150,.4),(0,200,140,.3)],0),acolyte=(acolyte,[(0,-150,140,.4),(0,60,70,.4)],0))
def scene(n,draft):
    P=Panel(760,760,4.2); D[n][0](Pen(P,380,380)); 
    out=TMP+f's_{n}.png'; render(P,out,S=1 if draft else 3,lights=[(380+x,380+y,r,g) for x,y,r,g in D[n][1]],ambient=.84,bloom=.5,seed=4,final=.7 if draft else 1360/760)
    if not draft:
        o=ART+('bg_acolyte.jpg' if n=='acolyte' else f'race_scene_{n}.jpg'); Image.open(out).convert('RGB').save(o,quality=92,subsampling=0)
def win(n):
    """arched window 108x204 units with 8 pad (124x220), baked 2.5x"""
    w,h,pad=108,204,8; W,H=w+16,h+16; P=Panel(W,H,1.7); cx=W/2; x0,x1,yb=pad,pad+w,pad+h; rise=w*.86
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.18,pad+rise*.14+k*.6),(cx,pad+k*1.3)),((cx+w*.18,pad+rise*.14+k*.6),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),G2); P.add(arch(2.2),'#ffd98a',1); 
    k=.262; D[n][0](Pen(P,cx,pad+h*.535,k,arch(6.5)))
    render(P,ART+f'racewin_{n}.png',S=5,lights=[(cx+x*k,pad+h*.535+y*k,r*k,g) for x,y,r,g in D[n][1]],ambient=.92,bloom=.35,seed=3,shadow=4,final=2.5)
if __name__=='__main__':
    a=sys.argv[1:]; dr='draft' in a; names=[x for x in a if x in D] or list(D)
    for n in names:
        scene(n,dr)
        if not dr and n!='acolyte': win(n)
    if dr:
        S=Image.new('RGB',(4*400,3*400))
        for i,n in enumerate(D):
            if os.path.exists(TMP+f's_{n}.png'): S.paste(Image.open(TMP+f's_{n}.png').convert('RGB').resize((400,400)),(i%4*400,i//4*400))
        S.save(TMP+'races.png')
