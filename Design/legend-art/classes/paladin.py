"""Paladin: a sun-shield hung on a planted lance, spread with wings of light, over a white citadel at daybreak."""
from _martial import *
PALETTE=dict(deep='#123a6b',main='#2a6fb5',light='#6fb4e2',accent='#ffe08a',ink='#123a6b')
SY=-62
LIGHTS=[(380,380+SY,120,.34),(380,380+SY,300,.16),(380,560,190,.22)]
SK=[(-400,'#0f2f63'),(-240,'#184f94'),(-90,'#1b5aa3'),(40,'#2d7cc4'),(110,'#8cc4e0'),(150,'#ffe2a0'),(200,'#ffcf7a')]
def feather(P,x,y,L,W,a,c1,c2,m=1,lead=2.8):
    up=poly((0,0),((L*.2,-W*.55),(L*.7,-W*.62),(L*.93,-W*.42)),((L*1.0,-W*.30),(L*1.01,0),(L,W*.12)),((L*.7,0),(L*.3,0),(0,0)))
    lo=poly((0,0),((L*.3,0),(L*.7,0),(L,W*.12)),((L*.9,W*.5),(L*.4,W*.45),(0,0)))
    for g,c in ((up,c1),(lo,c2)): g=place(g,x,y,a); P.add(g if m==1 else mx(g),c,lead)
def wing(P,m):
    b=path((72,-64),((74,-138),(108,-196),(176,-208)),n=24); W1,W2='#ffffff','#b5d9ee'
    if m<0: W1,W2='#f2f8fb','#ffffff'
    def fan(n,p0,p1,a0,a1,L0,L1,w,cs):
        for i in range(n):
            t=i/(n-1); p=b[int((p0+(p1-p0)*t)*24)]; c=cs[i%len(cs)]
            feather(P,*p,L0+(L1-L0)*math.sin(t*math.pi/2)**.8,w,a0+(a1-a0)*t,c[0] if m>0 else c[1],c[1] if m>0 else c[0],m)
    fan(9,.16,1,80,-62,128,164,46,[('#ffffff','#9fd0ee'),('#e3f2fb','#7dbde6')])
    fan(7,.12,.97,90,-58,84,104,40,[('#fff3cc','#f6cf6e'),('#ffe9ab','#eebb52')])
    fan(5,.10,.92,96,-52,46,58,36,[('#ffffff','#cfe6f3'),('#ffffff','#b5d9ee')])
    g=taper(b,20,9); P.add(g if m==1 else mx(g),BR3,2.4)
def heater(k=0,s=1.):
    g=poly((0,-124),((34,-108),(74,-104),(104,-114)),((110,-20),(84,74),(0,138)),((-84,74),(-110,-20),(-104,-114)),((-74,-104),(-34,-108),(0,-124)))
    return af.translate(g.buffer(-k),0,SY)
def shield_(P):
    P.add(heater(-5),BR2); A,B=heater(0),heater(13)
    for i in range(36): P.add(A.difference(B).intersection(wedge(0,SY,0,260,i*10,i*10+10)),BR1 if i%2 else BR3,2.2)
    I=heater(15); P.add(heater(12.5),BR2,2.4)
    for i in range(24):
        a=i*15-7.5; w=wedge(0,SY,0,260,a,a+15); o=I.intersection(w).difference(disc(0,SY,74)); P.add(o,['#2f7fc4','#f4f9fb'][i%2])
        P.add(I.intersection(w).intersection(disc(0,SY,74)),['#eaf4f9','#4a9bd6'][i%2],2.6)
    for i in range(12): a=-90+i*30; L=66 if i%2==0 else 50; tip=pol(0,SY,L,a); P.add(P4((0,SY),pol(0,SY,30,a-15),tip),'#ffe9a8',2.4); P.add(P4((0,SY),pol(0,SY,30,a+15),tip),'#e8a53a',2.4)
    P.add(disc(0,SY,24),BR2); 
    for i in range(8): P.add(wedge(0,SY,0,20,i*45,i*45+45),'#ffffff' if i%2 else '#fff0c4',1.8)
def scene(P,cx,cy,R,clip):
    P=Loc(P,cx,cy,R/380,clip)
    def col(x,y,i,k): return mix(ramp(SK,y),['#ffffff','#0f3a78','#7fc0ea'][(k*5+i)%3],.11)
    sky(P,0,SY,[0,150,205,262,325,400,520,680,900],32,col,off=5.6)
    for i in range(24): # daybreak rays
        a=-90+i*15
        if 25<abs(((a+90+180)%360)-180)<112: continue
        P.add(P4(pol(0,SY,150,a-2.6),pol(0,SY,330 if i%2==0 else 278,a),pol(0,SY,150,a+2.6)),'#ffe9a8' if i%2==0 else '#f4c765',2.4)
    P.add(disc(0,SY,168),BR2); 
    for i in range(48): P.add(wedge(0,SY,156,165,i*7.5,i*7.5+7.5),BR1 if i%2 else BR3,1.8)
    for i in range(32): P.add(wedge(0,SY,0,154,i*11.25,i*11.25+11.25),['#ffe6a0','#ffd772','#fff0c4','#f9c65a'][i%4],2.6)
    for a in ((-300,226,130,140),(300,226,130,126),(-190,226,120,92),(200,226,120,98)): peak(P,*a,'#5b9acb','#2c6aa6','#ffffff')
    # lance
    two(P,box(-7,-250,7,262),'#fff3cc','#d3a552')
    wing(P,-1); wing(P,1)
    P.add(P4((0,-372),(-17,-300),(0,-268)),'#ffffff'); P.add(P4((0,-372),(17,-300),(0,-268)),'#8fb9d4'); P.add(P4((-15,-262),(-9,-274),(9,-274),(15,-262),(9,-250),(-9,-250)),BR1,2.4)
    flag(P,7,-246,92,38,'#ffd36b','#f0ad3c',1,.2,20,n=3)
    shield_(P)
    # hill and citadel
    P.add(poly((-420,262),((-250,214),(-150,196),(0,194)),((150,196),(250,214),(420,262))),'#4f9a72'); P.add(poly((0,194),((150,196),(250,214),(420,262)),(0,262)),'#3a7f68')
    wh,sh='#fffaf0','#9cc3de'; r1,r2='#3a86cc','#174a86'
    for x,by,w,h,rh in ((-228,218,24,62,52),(228,218,24,56,50),(-150,212,30,112,78),(152,212,30,120,80),(-46,210,22,56,38),(46,210,22,56,38)): cone(P,x,by,w,h,rh,wh,sh,r1,r2,win='#ffcf62')
    wl=['#f4f1e6','#dfeaf0','#ffffff','#cfe0ea']; wall(P,-262,262,176,226,wl,'#fffaf0',11,9,30,17,seed=4)
    for x,by,w,h,rh in ((-190,228,34,88,66),(190,228,34,84,64),(-98,230,40,128,92),(98,230,40,124,90)): cone(P,x,by,w,h,rh,wh,sh,r1,r2,win='#ffcf62')
    P.add(poly((-32,230),(-32,164),((-32,150),(32,150),(32,164)),(32,230)),'#fffaf0'); P.add(poly((-20,230),(-20,190),((-20,164),(20,164),(20,190)),(20,230)),'#ffcf62')
    # meadows and road
    band(P,228,264,['#7fc08a','#5fa87c','#a5d08c'],5,0,seed=1); band(P,260,306,['#4a9478','#3d8573','#5fa87c'],6,1,seed=2); band(P,302,362,['#2f7374','#38807a'],6,2,seed=3); band(P,358,440,['#235f74','#2a6a78'],6,3,seed=4); band(P,436,900,['#174a6b','#1c5472'],6,4,seed=5)
    e=[(230,-20,20),(248,-34,26),(270,-58,28),(296,-76,34),(330,-70,58),(372,-46,92),(424,-40,128),(490,-60,160)]
    for i,((a,l,r),(b,l2,r2)) in enumerate(zip(e,e[1:])):
        for k in range(3): u=lambda L,R_,t:L+(R_-L)*t/3; P.add(P4((u(l,r,k),a),(u(l,r,k+1),a),(u(l2,r2,k+1),b),(u(l2,r2,k),b)),mix(['#fff3d6','#e6d3ac','#f7e6bf'][(i+k)%3],'#1c5472',max(0,i-3)*.13))
    P.add(box(-6,196,6,268),'#fff3cc'); P.add(box(0,196,6,268),'#d3a552'); P.add(P4((-13,274),(-9,260),(9,260),(13,274)),BR1,2.4)
WIN_OBJ=.62
def object_(P,x,y,s):
    P=Loc(P,x,y,s)
    # blue cloth across the foot
    n=11; T=lambda u:26+math.sin(u*9.4)*7-34*(abs(u-.5)*2)**2.4
    for i in range(n):
        a,b=i/n,(i+1)/n; us=[a+(b-a)*k/5 for k in range(6)]; X=lambda u:-272+544*u
        P.add(Polygon([(X(u),T(u)-15) for u in us]+[(X(u),T(u)+17) for u in us[::-1]]),['#2a6fb5','#1d5796','#3f8fd0'][i%3]); P.add(Polygon([(X(u),T(u)+11) for u in us]+[(X(u),T(u)+17) for u in us[::-1]]),BR1,1.8)
    for m in(1,-1):
        pts=[(m*q[0],q[1]) for q in path((40,28),((110,34),(190,10),(252,-46)),n=30)]
        laurel(P,pts,('#d9efc2','#5fae88'),n=9,L=52,W=.38,seed=4,stem='#f3ead0',berry='#ffd36b')
    # sun plate
    for i in range(16): a=-90+i*22.5; P.add(P4(pol(0,-34,60,a-9),pol(0,-34,76 if i%2==0 else 70,a),pol(0,-34,60,a+9)),BR1 if i%2==0 else BR3,2.4)
    P.add(disc(0,-34,64),BR2)
    for i in range(16): P.add(wedge(0,-34,0,60,i*22.5,i*22.5+22.5),['#1d5796','#2a6fb5'][i%2],2.2)
    # raised gauntlet
    c=[('#ffffff','#a9c9da')]
    P.add(poly((-32,-12),((-34,14),(-44,28),(-58,42)),(4,48),(4,-12)),'#f2f8fa'); P.add(poly((4,-12),(4,48),(58,42),((44,28),(34,14),(32,-12))),'#8db3c9')
    P.add(poly((-52,34),(4,40),(4,49),(-60,43)),BR3,2.4); P.add(poly((52,34),(4,40),(4,49),(60,43)),'#d3923a',2.4); P.add(P4((4,-4),(15,14),(4,32),(-7,14)),BR1,2.2)
    P.add(box(-35,-20,35,-8),BR1,2.6)
    P.add(poly((-40,-20),(-44,-64),(40,-64),(38,-20)),'#7fa5ba')
    for i in range(4):
        x0=-44+i*21.5; t=[-96,-103,-101,-92][i]; w=20.5; q=x0+w*.62
        for a,b,k in ((t,-72,0),(-72,-46,1)):
            P.add(poly((x0,b),(x0,a+7),((x0+1,a),(x0+5,a),(x0+8,a)),(q,a),(q,b)),mix('#ffffff','#b9d3e0',.35*k+.12*i),2.4); P.add(poly((q,b),(q,a),((x0+w-1,a),(x0+w,a+3),(x0+w,a+8)),(x0+w,b)),mix('#9fc0d1','#6f97ae',.4*k+.15*i),2.4)
    P.add(poly((-46,-26),((-52,-44),(-40,-54),(-22,-52)),(14,-46),((26,-44),(26,-28),(14,-26)),(-20,-20)),'#eef6f9',3); P.add(P4((-14,-51),(-8,-50),(-10,-21.5),(-16,-20.6)),BR1,1.8)
