"""12 classes: colour world + attribute (object that identifies them, as saints are identified in window glass). Box 100x300."""
import sys; sys.path.insert(0,'/home/claude/design/heroic/src')
from glasslib import *
G1,G2,CR='#ffd36b','#c9862c','#fff3cc'; ST1,ST2='#e6f0ee','#9db8c4'; W1,W2='#b9763f','#7d4526'
C={ # dark, mid, light, accent
'Barbarian':('#5a1512','#a82f1c','#d9552b','#f2a03d'),'Bard':('#5c1440','#a52a63','#da5a87','#ffc46b'),'Cleric':('#7a5310','#c58a1f','#efbf4a','#fff3cc'),
'Druid':('#163d22','#2f7036','#6ba23f','#d7dc6a'),'Fighter':('#26323c','#4d6675','#86a3ad','#d8493a'),'Monk':('#7a3208','#cf6a17','#f09a3a','#ffe19a'),
'Paladin':('#123a6b','#2a6fb5','#6fb4e2','#ffe08a'),'Ranger':('#16423d','#2a7a63','#66b08a','#e3c36b'),'Rogue':('#1f1b2b','#45395c','#74618a','#c8324a'),
'Sorcerer':('#5b1030','#c22a3a','#f0603a','#ffd35e'),'Warlock':('#241048','#4f2a86','#7c46b4','#8fe04e'),'Wizard':('#1a2268','#3440a8','#5f58cf','#f2bd4e')}
def two(P,g,c1,c2,cx=50,lead=None):
    """split an object at its axis into lit and shaded glass"""
    P.add(g.intersection(box(-200,-500,cx,900)),c1,lead); P.add(g.intersection(box(cx,-500,300,900)),c2,lead)
def shaft(P,x0,x1,w,c1,c2,wraps=()):
    w*=1.45
    two(P,box(50-w/2,x0,50+w/2,x1),c1,c2)
    for y,h,c in wraps: P.add(box(50-w/2-2,y,50+w/2+2,y+h),c)
def barbarian(P):
    shaft(P,28,300,9,W1,W2,[(150,7,G1),(214,26,'#8d2a1c'),(286,14,G1)])
    b=poly((46,58),((34,56),(20,44),(12,22)),((-4,56),(-4,100),(12,136)),((20,114),(34,102),(46,100)))
    for g in(b,mirror(b)):
        P.add(g,ST2); P.add(g.intersection(g.buffer(-.1)).difference(af.translate(g,9 if g is b else -9,0)),ST1)
    P.add(Polygon([(43,50),(57,50),(60,79),(57,108),(43,108),(40,79)]),G1); P.add(star(50,79,9,4,4),'#d8493a',2)
    P.add(Polygon([(45,46),(50,14),(55,46)]),ST1)
def bard(P):
    body=poly((50,150),((62,166),(92,186),(92,232)),((92,272),(70,292),(50,292)),((30,292),(8,272),(8,232)),((8,186),(38,166),(50,150)))
    two(P,body,'#f0a24a','#b8642a'); two(P,body.buffer(-7),'#ffc97a','#d98a3c')
    P.add(ring(50,222,19,14),G1); P.add(disc(50,222,14),'#4a1420'); P.add(box(33,262,67,269),'#5a2418')
    shaft(P,52,205,13,'#6b2f1e','#4a1d16',[(y,3,G1) for y in (74,94,112,129,145,160)])
    P.add(poly((43,54),(40,22),((40,8),(60,8),(60,22)),(57,54)),G1)
    for y in (22,34,45): P.add(disc(35,y,4.5),CR,2); P.add(disc(65,y,4.5),CR,2)
    for x in (47.5,50,52.5): P.add(box(x-.5,40,x+.5,265),CR,0)
def cleric(P):
    # sun standard with one broad white banner
    shaft(P,96,300,9,'#fff0b8','#b8701c',[(288,12,CR)])
    for i in range(8):
        a=-90+i*45; L=56 if i%2==0 else 47; P.add(Polygon([pol(50,58,22,a-21),pol(50,58,L,a),pol(50,58,22,a)]),'#fffbe6'); P.add(Polygon([pol(50,58,22,a),pol(50,58,L,a),pol(50,58,22,a+21)]),'#ffb52e')
    P.add(disc(50,58,29),'#c23a1e'); P.add(disc(50,58,21),'#ffd84f'); P.add(disc(50,58,9),'#fffdf0',2)
    P.add(box(0,122,100,133),'#ffd84f'); P.add(disc(0,127.5,7),'#c23a1e',2); P.add(disc(100,127.5,7),'#c23a1e',2)
    g=Polygon([(8,133),(92,133),(92,262),(71,238),(50,262),(29,238),(8,262)]); two(P,g,'#fffaf0','#e6d3b0')
    P.add(Polygon([(8,133),(92,133),(92,147),(8,147)]),'#c23a1e',2)
    for i in range(8): a=-90+i*45; P.add(Polygon([pol(50,192,12,a-20),pol(50,192,30,a),pol(50,192,12,a+20)]),'#d2551f',1.4)
    P.add(disc(50,192,13),'#c23a1e',2); P.add(disc(50,192,7),'#ffd84f',1.6)
def druid(P):
    c=taper(path((50,300),((44,230),(58,190),(49,128)),((44,90),(20,88),(20,58)),((20,26),(48,10),(68,24)),((88,40),(78,72),(56,68)),((44,66),(42,50),(54,46))),11,5)
    P.add(c,W1)
    for y in (150,205,255): P.add(poly((44,y),(57,y+7),(57,y+14),(44,y+7)),G1)
    for x,y,L,a in [(20,60,34,200),(24,36,32,232),(48,14,30,-80),(74,34,30,-20),(47,130,44,200),(52,150,46,-25),(47,185,40,165),(54,200,44,20),(48,236,38,195),(50,250,40,-10),(26,82,30,150)]:
        g,h=leaf(x,y,L,L*.5,a,.1); P.add(g,'#c5e06a'); P.add(h,'#5f9e36')
    P.add(disc(54,47,8),'#8fe3c0'); P.add(disc(54,47,3.5),CR,0)
def fighter(P):
    sh=poly((50,150),((70,162),(86,162),(96,156)),((100,220),(84,262),(50,288)),((16,262),(0,220),(4,156)),((14,162),(30,162),(50,150)))
    two(P,sh,'#e25a42','#a82a2a'); I=sh.buffer(-8); 
    P.add(I.intersection(box(-9,150,50,215)),'#f2e6c8'); P.add(I.intersection(box(50,215,120,300)),'#f2e6c8'); P.add(I.intersection(box(50,150,120,215)),'#c23a32'); P.add(I.intersection(box(-9,215,50,300)),'#c23a32')
    # sword, point up, in front
    bl=Polygon([(50,6),(59,28),(58,206),(42,206),(41,28)]); two(P,bl,'#ffffff','#a9c3cc'); P.add(box(48,40,52,196),'#7b97a5',1.6)
    P.add(poly((20,204),((34,212),(66,212),(80,204)),(84,216),((66,224),(34,224),(16,216))),G1); shaft(P,222,264,9,'#6b2f1e','#4a1d16',[(232,4,G1),(246,4,G1)]); P.add(disc(50,273,10),G1); P.add(disc(50,273,4.5),'#e25a42',2)
def monk(P):
    for r,c in ((48,'#ffd36b'),(39,'#f7a53a'),(30,'#fff0b8')): 
        for i in range(12): P.add(wedge(50,86,0,r,i*30+(15 if r==39 else 0),i*30+30+(15 if r==39 else 0)),c if i%2 else mix(c,'#e2702a',.25))
    P.add(disc(50,86,20),'#d8491f'); g=poly((50,70),((60,82),(62,92),(50,102)),((38,92),(40,82),(50,70))); two(P,g,'#fff8d8','#ffd36b',lead=2)
    P.add(taper(path((50,236),((42,205),(56,170),(50,136))),7,4),'#5f9e4e')
    for a,L,c1,c2 in [(-172,50,'#d9477a','#a52a5a'),(-8,50,'#d9477a','#a52a5a'),(-150,58,'#f07ba0','#c74777'),(-30,58,'#f07ba0','#c74777'),(-122,64,'#ffb3c6','#e2779a'),(-58,64,'#ffb3c6','#e2779a'),(-90,72,'#ffe3ea','#f5a5bd')]:
        g,h=leaf(50,268,L,L*.56,a,0); P.add(g,c1); P.add(h,c2)
    P.add(poly((14,266),((30,280),(70,280),(86,266)),((80,290),(20,290),(14,266))),'#3f8a5a'); P.add(poly((4,288),((30,278),(70,278),(96,288)),((70,300),(30,300),(4,288))),'#2f7a80')
def paladin(P):
    shaft(P,60,300,7,CR,'#d8b46a',[(150,6,G1),(290,10,G1)]); two(P,Polygon([(50,2),(60,36),(50,62),(40,36)]),'#ffffff','#a9c3cc')
    P.add(poly((54,66),((74,58),(84,78),(104,66)),(92,84),(104,104),((84,112),(74,96),(54,104))),'#ffd36b')
    sh=poly((50,134),((68,146),(82,146),(94,142)),((96,214),(80,254),(50,280)),((20,254),(4,214),(6,142)),((18,146),(32,146),(50,134)))
    P.add(sh,G1); I=sh.buffer(-7)
    for i in range(16): P.add(I.intersection(wedge(50,200,0,120,i*22.5,i*22.5+22.5)),'#fff8e4' if i%2 else '#4a9bd6')
    for i in range(12): a=-90+i*30; P.add(Polygon([pol(50,200,14,a-15),pol(50,200,27,a),pol(50,200,14,a+15)]),G1,2)
    P.add(disc(50,200,15),G1); P.add(disc(50,200,9),'#fff8e4',2)
def ranger(P):
    # strung longbow, wide D, with one broad arrow
    P.add(LineString([(78,14),(78,286)]).buffer(1.5),'#fffbe6',2.2)
    bow=path((82,8),((66,14),(74,30),(60,48)),((22,82),(0,112),(4,150)),((0,188),(22,218),(60,252)),((74,270),(66,286),(82,292)))
    t1,t2=taper(bow[:50],8,22),taper(bow[49:],22,8); P.add(t1,'#f0b566'); P.add(t2,'#c47a34')
    P.add(box(-8,130,17,170),'#c8402e'); 
    for y in (137,150,163): P.add(box(-8,y-1.6,17,y+1.6),'#ffe2a0',0)
    P.add(box(43.5,56,54.5,286),'#fff0c4'); P.add(box(49,56,54.5,286),'#c99a52',0)
    two(P,Polygon([(49,2),(70,56),(49,44),(28,56)]),'#ffffff','#a9c6d2',cx=49)
    for q in range(3):
        y=206+q*26; g=Polygon([(54.5,y),(76,y+17),(76,y+40),(54.5,y+23)]); P.add(g,['#e0452e','#ffd35e'][q%2]); P.add(af.scale(g,-1,1,origin=(49,0)),['#ff7a4e','#fff0b0'][q%2])
def rogue(P):
    # one big dagger, point down, a key on each side of the blade
    bl=Polygon([(32,126),(68,126),(65,238),(50,300),(35,238)]); two(P,bl,'#ffffff','#8fa3c4'); P.add(Polygon([(46,136),(54,136),(52.5,232),(50,252),(47.5,232)]),'#5a5688',1.6)
    g=poly((50,110),((34,110),(18,100),(6,92)),((-6,88),(-10,104),(0,110)),((14,122),(32,134),(50,136))); P.add(g,'#ffd96b'); P.add(mirror(g),'#d08a2a')
    P.add(Polygon([(50,106),(62,123),(50,140),(38,123)]),'#ff5468')
    shaft(P,56,110,15,'#d63a54','#8a1c38',[(66,4,G1),(80,4,G1),(94,4,G1)])
    P.add(ring(50,32,27,12),'#ffd96b'); P.add(disc(50,32,13),'#ff5468')
    for x,s in ((13,-1),(87,1)):
        P.add(disc(x,170,15),'#ffd96b'); P.add(disc(x,170,6),'#2a1f3e',2); P.add(box(x-4.2,184,x+4.2,264),'#ffd96b' if s<0 else '#d08a2a'); P.add(box(min(x,x-s*15),238,max(x,x-s*15),247),'#ffd96b',2) if 0 else None
        for y in (238,254): P.add(box(min(x,x+s*13),y,max(x,x+s*13),y+9),'#ffd96b' if s<0 else '#d08a2a',2)
def sorcerer(P):
    def fl(s,c1,c2,dy=0):
        g=poly((50,8),((40,60),(80,80),(84,130)),((98,120),(96,104),(92,92)),((112,140),(108,250),(50,292)),((-8,250),(-10,170),(14,128)),((14,146),(18,156),(26,160)),((20,110),(54,70),(50,8)))
        two(P,af.translate(af.scale(g,s,s,origin=(50,292)),0,dy),c1,c2)
    fl(1,'#e8432e','#a81f36'); fl(.80,'#ff7d2e','#e2522a'); fl(.60,'#ffb63e','#f58d2e'); fl(.40,'#ffe98a','#ffcf52')
    P.add(poly((50,176),((68,196),(68,232),(50,252)),((32,232),(32,196),(50,176))),'#8f1737'); P.add(poly((50,184),((57,202),(57,226),(50,244)),((43,226),(43,202),(50,184))),'#fff3a8')
    for x,y,s in ((16,70,7),(86,56,6),(28,34,5),(76,24,4.5)): P.add(Polygon([(x,y-s*1.7),(x+s,y),(x,y+s*1.7),(x-s,y)]),'#ffd35e',2)
def warlock(P):
    for m in(1,-1):
        for pts,w,c in [(((50,300),((18,280),(4,240),(22,206)),((36,178),(10,160),(10,138)),((10,120),(28,118),(28,132))),17,'#6fbf3c'),(((50,300),((44,270),(24,250),(38,214)),((50,188),(30,170),(34,150))),13,'#4a9a3a')]:
            g=taper(path(*pts),w,3); g=g if m==1 else mirror(g); P.add(g,c)
        for x,y,r in ((23,262,3.6),(17,238,3.2),(21,214,3),(25,190,2.5)): P.add(disc(x if m==1 else 100-x,y,r),'#d9ff9a',1.4)
    P.add(taper(path((50,300),((56,250),(44,210),(50,150))),16,7),'#8fe04e')
    for i in range(12):
        a=-90+i*30; P.add(Polygon([pol(50,82,34,a-9),pol(50,82,54 if i%2==0 else 46,a),pol(50,82,34,a+9)]),'#8fe04e' if i%2==0 else '#c04ad0')
    P.add(disc(50,82,38),'#2a1050'); eye=poly((10,82),((28,54),(72,54),(90,82)),((72,110),(28,110),(10,82))); P.add(eye,'#f2ffd8')
    for i in range(10): P.add(wedge(50,82,0,19,i*36,i*36+36),'#a6f05a' if i%2 else '#4fae36',2)
    P.add(poly((50,64),((57,76),(57,88),(50,100)),((43,88),(43,76),(50,64))),'#160726')
def wizard(P):
    shaft(P,96,300,8,W1,W2,[(120,6,G1),(200,6,G1),(290,10,G1)])
    P.add(ring(50,56,46,39),G1); P.add(disc(50,56,39),'#27307f')
    cr=disc(50,56,39).difference(disc(62,50,30)); 
    for i in range(6): P.add(cr.intersection(wedge(50,56,0,60,i*60,i*60+60)),'#fff6d8' if i%2 else '#f4cf86')
    P.star2(62,50,27,10,4,'#ffffff','#6fd0e0',lead=.9); P.add(Polygon([(42,102),(50,94),(58,102),(50,114)]),'#6fd0e0')
    for m in(1,-1):
        g=poly((50,226),((62,214),(84,212),(98,220)),(98,262),((84,254),(62,256),(50,268))); P.add(af.translate(g,0,5) if m==1 else mirror(af.translate(g,0,5)),'#2f8798'); P.add(g if m==1 else mirror(g),'#fff6dc')
        for i in range(3): L=taper(bez((58,232+i*9),(68,225+i*9),(80,224+i*9),(91,227+i*9)),1.8,1.8); P.add(L if m==1 else mirror(L),'#a5793f',0)
ATT={'Barbarian':barbarian,'Bard':bard,'Cleric':cleric,'Druid':druid,'Fighter':fighter,'Monk':monk,'Paladin':paladin,'Ranger':ranger,'Rogue':rogue,'Sorcerer':sorcerer,'Warlock':warlock,'Wizard':wizard}

HALO={'Cleric':('#a86a1a','#8a4a14'),'Ranger':('#2f8a6a','#1f6650'),'Rogue':('#6a5490','#4c3c70')}
def lancet(name,w,h,lit=True):
    """arched window: gold frame, bead border, quarry glass, halo and the class attribute"""
    d,m,l,a=C[name]; pad=8; W,H=w+2*pad,h+2*pad; P=Panel(W,H,2.6)
    x0,x1,yb=pad,pad+w,pad+h; rise=w*1.02; cx=W/2
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.5),(cx-w*.16,pad+rise*.2+k*.6),(cx,pad+k*1.5)),((cx+w*.16,pad+rise*.2+k*.6),(x1-k,pad+rise*.5),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),G2 if lit else '#8a6a3a'); 
    F=arch(4)
    # bead border
    n=int(h/15); B=F.difference(arch(11))
    for i in range(n+1):
        for s in(0,1): P.add(B.intersection(box(x0+s*w/2,pad+i*15,x0+(s+1)*w/2,pad+i*15+15)),[a,l,m,l][i%4],1.8)
    I=arch(12); qw=(w-24)/3; qh=qw*1.5
    for r in range(-1,int(h/qh*2)+2):
        for c in range(-1,5):
            x=x0+12+c*qw+(qw/2 if r%2 else 0); y=pad+r*qh/2; t=(y/h)
            col=mix(mix(l,m,min(1,abs(t-.35)*2.2)),d,max(0,t-.25)*.9); col=mix(col,[l,d,m][(r*2+c)%3],.22)
            if c==1 and r%6==0 and r>1 and r%2==0 and y<h*.5: col=a
            P.add(Polygon([(x,y-qh/2),(x+qw/2,y),(x,y+qh/2),(x-qw/2,y)]),col,2,clip=I)
    ah=min(h*.74,w*3.0); s=ah/300; sx=min(s*1.0,(w-15)/100); oy=yb-12-ah
    Q=Panel(1,1,2.2); ATT[name](Q); hy=oy+ah*.27
    for i in range(16):
        g=wedge(cx,hy,0,w*.44,i*22.5,i*22.5+22.5); P.add(g,HALO.get(name,(mix(l,'#ffffff',.25),mix(l,a,.35)))[1-i%2],2,clip=I)
    f=lambda g:af.translate(af.scale(g,sx,s,origin=(50,0)),cx-50,oy)
    for g,c,L in Q.it: P.add(f(g),c,min(L,1.7),clip=arch(4))
    render(P,OUTF%name.lower(),S=3,lights=[(cx,hy,w*.9,.38),(cx,h*.95,w,-.12)],ambient=.92,bloom=.34,seed=len(name)*7+ord(name[1]),shadow=0,final=2)
W_=78
HEIGHTS=[int(322+510*(i/11)**2.1) for i in range(12)]
def big_wizard():
    from scene import polar_sky,moonstar,world,book,SKY
    w,h=430,890; pad=16; W,H=w+2*pad,h+2*pad; P=Panel(W,H,3.6); cx=W/2; x0,x1,yb=pad,pad+w,pad+h; rise=250
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.2,pad+rise*.12+k*.5),(cx,pad+k*1.25)),((cx+w*.2,pad+rise*.12+k*.5),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),G2); P.add(arch(4),G1); F=arch(9)
    for i in range(40):
        for s in(0,1): P.add(F.difference(arch(34)).intersection(box(x0+s*w/2,pad+i*23,x0+(s+1)*w/2,pad+i*23+23)),['#f2bd4e','#3440a8','#5f58cf','#2f8798'][i%4],2.6)
    P.add(arch(33),G2); I=arch(39); mx,my=cx,306
    def col(x,y,i,k): return mix(ramp(SKY,(y-60)/560),'#ffffff' if (k*5+i)%7==0 else '#1b2272',.16 if (k+i)%2 else .05)
    polar_sky(P,mx,my,[0,112,160,212,270,340,430,540,700],[16,24,24,24,24,24,24,24],col,clip=I)
    er=ring(mx,my,176,164)
    moonstar(P,mx,my,99)
    for a,r in ((-90,216),(-128,212),(-52,212),(-160,196),(-20,196)):
        x,y=pol(mx,my,r,a); P.star2(x,y,17,6,4,'#fff3cc','#f0b54a',lead=1.6)
    world(P,cx,644,w*.72,I,1.0,.92)
    P.add(box(0,762,W,H),'#1a2f6a',clip=I)
    for i in range(12): P.add(wedge(cx,840,0,330,180+i*15,195+i*15).intersection(box(0,762,W,H)),['#22407f','#2b3a96','#1f5a80'][i%3],clip=I)
    for m in (1,-1):
        pts=bez((cx+m*20,890),(cx+m*150,880),(cx+m*165,840),(cx+m*158,770)); 
        for t,L_,an in ((.45,56,-20),(.6,60,-70),(.6,46,10),(.78,54,-100),(.8,46,-30),(.97,54,-86)):
            x,y=pts[int(t*24)]; a=an if m==1 else 180-an; g,q=leaf(x,y,L_,L_*.42,a,.1*m); P.add(g,'#9be0c8',clip=arch(12)); P.add(q,'#2f938c',clip=arch(12))
        P.add(taper(pts,8,3),'#f3ead0',clip=I)
    book(P,cx,838,.80)
    render(P,'../assets/window-wizard.png',S=3,lights=[(mx,my,85,.6),(mx,my,240,.25),(cx,830,120,.25)],ambient=.82,bloom=.5,seed=11,shadow=10,final=2)
def class_bg():
    from scene import polar_sky
    P=Panel(1920,1080,4); cx,cy=1200,330
    def col(x,y,i,k):
        t=min(1,math.hypot(x-cx,y-cy)/1100); return mix(ramp([(0,'#3a3f9c'),(.3,'#1f4d78'),(1,'#0f2c42')],t),['#2a3a86','#17647a','#1b2c5c'][(k*7+i*3)%3],.34)
    polar_sky(P,cx,cy,[0,230,330,450,600,790,1020,1420],[24,32,32,32,24,24,24],col)
    P.add(box(-10,914,1930,1090),'#0b1f2d')
    render(P,'../build/class-bg0.png',S=2,lights=[(cx,cy,420,.35)],ambient=.46,bloom=.35,seed=5)
    im=np.asarray(Image.open('../build/class-bg0.png').convert('RGB')).astype(np.float32)/255
    yy,xx=np.mgrid[0:1080,0:1920].astype(np.float32); v=1-.55*np.exp(-((xx-280)/430)**2-((yy-260)/230)**2); im*=v[...,None]
    im[914:]=np.array([.035,.10,.15]); G=np.zeros_like(im)
    # coloured light spilled on wall and floor by each window
    for i,(n,hh) in enumerate(zip(C,HEIGHTS)):
        L=Image.open('../assets/lancet-%s.png'%n.lower()).convert('RGBA'); L=L.resize((94,hh+16)); a=np.asarray(L).astype(np.float32)/255; a=a[...,:3]*a[...,3:]
        x=XS[i]-8; y=898-hh-0; y0=max(0,y); G[y0:y0+a.shape[0],x:x+94]=np.maximum(G[y0:y0+a.shape[0],x:x+94],a)
    wB=Image.open('../assets/window-wizard.png').resize((462,922)); a=np.asarray(wB).astype(np.float32)/255; G[0:0+922,969:969+462]=(a[...,:3]*a[...,3:])[:922]
    halo=blur(G,26); im=1-(1-np.clip(im,0,1))*(1-np.clip(halo*.75,0,1))
    fl=G[914-330:914][::-1]*1.0; fl=nd.gaussian_filter(fl,(5,13,0)); k=166; f=np.stack([np.asarray(Image.fromarray(fl[...,c]).resize((1920,k),Image.BILINEAR)) for c in range(3)],-1)
    im[914:914+k]+=f*np.linspace(.62,.05,k)[:,None,None]
    im+=np.random.RandomState(1).randn(1080,1920,1)*.006
    Image.fromarray((np.clip(im,0,1)*255).astype(np.uint8)).save('../assets/class-bg.png'); print('bg')
def class_parch():
    from scene import parchment
    g=box(1200,-60,2000,1100).difference(box(1100,924,2050,1200))
    g=af.translate(g,-1140,0); cx,cy=60,330
    rh=[(LineString([pol(cx,cy,100,i*7.5+3.75),pol(cx,cy,1500,i*7.5+3.75)]),1.6 if i%4==0 else .8) for i in range(48)]+[(LineString(arc(cx,cy,r,-90,90,160)),1.) for r in (330,470,476,640)]
    parchment('class-parchment.png',780,1080,g,seed=12,lines=rh)
XS=[24+i*80 for i in range(12)]
if __name__=='__main__':
    import sys
    OUTF=sys.argv[1] if len(sys.argv)>1 else '/home/claude/design/art/lancet_%s.png'
    for n in C: lancet(n,78,832)
