"""Fighter: a monumental great sword before an ember sun crowned with blades, over a steel-blue fortress."""
from _martial import *
PALETTE=dict(deep='#26323c',main='#4d6675',light='#86a3ad',accent='#d8493a',ink='#2b4152')
FY=-88
LIGHTS=[(380,380+FY,95,.55),(380,380+FY,300,.20),(380,500,230,.28)]
SK=[(-420,'#0f2440'),(-250,'#1c4468'),(-120,'#2f6b90'),(0,'#6fa3b8'),(70,'#f0b878'),(150,'#ffc060')]
def small_sword(P,a,r0,L,w):
    h=blade(L,w,.22)
    for g,c in zip(h,('#e4eff0','#7e9fb0')): P.add(place(g,*pol(0,FY,r0,a),a),c,2.8)
def rays(P):
    for i in range(16):
        a=-90+i*22.5
        if i%2: P.add(P4(pol(0,FY,140,a-3.4),pol(0,FY,262,a),pol(0,FY,140,a+3.4)),'#f0a24a',2.6)
    for i in range(16):
        a=-90+i*22.5
        if i%2==0 and i not in(0,4,12): small_sword(P,a,146,150,27)
        elif i and i not in(4,12): small_sword(P,a,146,72,19)
    for i in range(1,16):
        if i%2==0 and i not in(4,12): a=-90+i*22.5; P.add(place(box(-5,-23,5,23),*pol(0,FY,157,a),a),BR1,2.4)
def sun(P):
    P.add(disc(0,FY,148),BR2); 
    for i in range(32): P.add(wedge(0,FY,136,145,i*11.25,i*11.25+11.25),BR1 if i%2 else BR3,2)
    P.add(disc(0,FY,134),'#5a1512')
    for r0,r1,n,c in ((92,131,16,('#c23a2c','#9c2524','#d8493a')),(46,92,16,('#ef7a35','#e05a30','#f69446')),(0,46,8,('#ffd77a','#ffc25a'))):
        for i in range(n): st=360/n; o=0 if r0!=46 else st/2; P.add(wedge(0,FY,r0,r1,o+i*st,o+i*st+st),c[i%len(c)])
def fortress(P):
    A,B,C,D='#5d7f92','#33505f','#7093a4','#3d5c6c'
    for x,w,t in ((-262,50,66),(268,50,74)): tower(P,x,232,w,232-t,A,B,C,D,wins=2)
    wall(P,-330,330,132,235,['#48687a','#3f5d6e','#54768a','#3a5565'],'#6f92a3')
    for x,w,t,k in ((-176,62,4,3),(180,62,-6,3),(-92,46,72,2),(94,46,72,2)): tower(P,x,234,w,234-t,A,B,C,D,wins=k)
    flag(P,-176,-94,98,40,'#ee5a44','#c2322e',-1,0,72); flag(P,180,-104,98,40,'#ee5a44','#c2322e',1,.3,72)
def great_sword(P):
    T,S,G=-338,-286,98; w=30
    ys=[S,-196,-104,-6,G]
    L=lambda y:w*(.90+.10*(y-S)/(G-S))
    P.add(P4((0,T),(-L(S),S),(0,S)),'#ffffff'); P.add(P4((0,T),(L(S),S),(0,S)),'#a9c6d2')
    for i,(a,b) in enumerate(zip(ys,ys[1:])):
        P.add(P4((-L(a),a),(0,a),(0,b),(-L(b),b)),['#eef7f8','#ffffff'][i%2]); P.add(P4((L(a),a),(0,a),(0,b),(L(b),b)),['#8fb0c0','#a9c6d2'][i%2])
    P.add(P4((0,-262),(7.5,-240),(7.5,G),(-7.5,G),(-7.5,-240)),'#3f647a',2.4)
    for y in (-218,-150,-55,42): P.add(P4((0,y-13),(5.5,y),(0,y+13),(-5.5,y)),'#ffd772',1.4)
    # hilt
    P.add(box(-11,G+18,11,196),'#7a2a20')
    for i in range(5): P.add(P4((-11,G+30+i*15),(11,G+24+i*15),(11,G+30+i*15),(-11,G+36+i*15)),BR1,1.6)
    q=poly((0,G-10),((26,G-10),(50,G-2),(78,G-2)),((98,G-3),(104,G-18),(116,G-20)),((132,G-20),(134,G+4),(118,G+6)),((108,G+24),(64,G+28),(28,G+22)),(14,G+34),(0,G+34))
    P.add(mx(q),BR3); P.add(q,'#d3923a')
    P.add(P4((0,G-8),(13,G+10),(0,G+28),(-13,G+10)),'#d8493a',2.6)
    P.add(disc(0,206,20),BR1); P.add(disc(0,206,11),'#d8493a',2.4)
def scene(P,cx,cy,R,clip):
    P=Loc(P,cx,cy,R/380,clip)
    def col(x,y,i,k): return mix(ramp(SK,y+(k*7+i*3)%5*9-18),['#0f2233','#9fc0cc','#33586e'][(k*5+i)%3],.13)
    sky(P,0,FY,[0,150,205,262,325,400,520,680,900],32,col)
    for a in ((-300,214,150,120),(300,214,150,132),(-120,214,130,86),(140,214,140,92)): peak(P,*a,'#6d8fa3','#44677d','#f7dcb0')
    rays(P); sun(P); fortress(P)
    # ground
    band(P,226,262,['#5d6b45','#4c5d42','#6f7848'],5,0,seed=1); band(P,258,304,['#40533f','#35493c','#4c5d42'],6,1,seed=2)
    band(P,300,360,['#2c4040','#33494a','#263a3e'],6,2,seed=3); band(P,356,440,['#22343d','#294049'],6,3,seed=4); band(P,436,900,['#1a2a34','#20333e'],6,4,seed=5)
    for i,(a,b) in enumerate(((232,252),(252,278),(278,312),(312,358),(358,420),(420,500))):
        f=lambda y:46+(y-232)*.36
        for k in range(3+i%2): 
            n=3+i%2; u=lambda y,j:-f(y)+2*f(y)*j/n
            P.add(P4((u(a,k),a),(u(a,k+1),a),(u(b,k+1),b),(u(b,k),b)),mix(['#c9a878','#a98a68','#dcc090','#8f7860'][(i*2+k*3)%4],'#1c2c38',[0,0,.12,.3,.45,.6][i]))
    P.add(P4((-40,232),(-32,216),(32,216),(40,232)),'#b9cad0'); P.add(P4((-54,250),(-46,232),(46,232),(54,250)),'#7f9aa8')
    for x,y,h in ((-168,430,130),(168,430,130),(-138,300,96),(-196,316,112),(142,300,96),(200,316,112)):
        P.add(box(x-2,y-h,x+2,y),'#c99a55',2); P.add(P4((x-6,y-h),(x,y-h-24),(x+6,y-h)),'#eaf3f3',2)
        P.add(P4((x+2,y-h+6),(x+34,y-h+17),(x+2,y-h+28)),'#d8493a',2.2)
    great_sword(P)
def sword_lying(P,x,y,a,m):
    """long sword along +x, hilt at the origin end; m mirrors"""
    f=lambda g:af.translate(af.scale(af.rotate(g,a,origin=(0,0)),m,1,origin=(0,0)),x,y)
    bl=blade(395,27,.12); P.add(f(af.translate(bl[0],0,0)),'#ffffff'); P.add(f(bl[1]),'#8fb0c0'); P.add(f(box(6,-3.4,280,3.4)),'#54788c',1.8)
    P.add(f(box(-54,-6.5,0,6.5)),'#8d2a20'); 
    for i in range(4): P.add(f(box(-48+i*12,-6.5,-43+i*12,6.5)),BR1,1.4)
    P.add(f(poly((-7,0),(-7,-22),((-4,-34),(8,-36),(14,-34)),(8,-20),(8,20),(14,34),((8,36),(-4,34),(-7,22)),(-7,0))),BR1); P.add(f(disc(-62,0,12)),BR1); P.add(f(disc(-62,0,5.5)),'#d8493a',1.8)
def object_(P,x,y,s):
    P=Loc(P,x,y,s)
    sword_lying(P,-196,34,-14,1); sword_lying(P,196,34,-14,-1)
    # plume
    for i,(L,a) in enumerate(((84,-188),(90,-177),(86,-166),(76,-155),(62,-144))):
        g,h=leaf(4,-62,L,32,a,.12); P.add(g,['#e8604a','#d8493a'][i%2]); P.add(h,['#a82a2a','#8d2222'][i%2])
    # great helm, three-quarter lit
    H=poly((-50,30),(-54,-30),((-54,-78),(-28,-96),(4,-96)),((36,-96),(56,-76),(56,-30)),(52,30),(8,46)); 
    P.add(H.intersection(box(-99,-99,6,99)),'#e4eff0'); P.add(H.intersection(box(6,-99,99,99)),'#86a6b6')
    P.add(poly((-54,-34),(6,-28),(6,-14),(-54,-20)),'#1b2a35',2.4); P.add(poly((56,-34),(6,-28),(6,-14),(55,-20)),'#1b2a35',2.4)
    P.add(poly((-1,-95),(13,-95),(13,46),(-1,44)),BR1); P.add(poly((-54,-46),(6,-40),(6,-30),(-54,-36)),BR3,2.4); P.add(poly((56,-46),(6,-40),(6,-30),(56,-36)),'#d3923a',2.4)
    for i in range(3):
        for j in range(2): P.add(disc(24+j*13,2+i*12,2.6),'#1b2a35',0); P.add(disc(-16-j*13,0+i*12,2.6),'#1b2a35',0)
    P.add(poly((-51,22),(6,34),(6,46),(-50,32)),BR3,2.4); P.add(poly((53,22),(6,34),(6,46),(52,32)),'#d3923a',2.4)
