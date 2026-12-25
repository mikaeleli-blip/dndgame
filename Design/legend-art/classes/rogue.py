"""Rogue: a dagger hangs over the moonlit roofs like a clock hand and points at the one lit window. A key swings from its guard."""
from glasslib import *
from kit_c import *
PALETTE=dict(deep='#1f1b2b',main='#45395c',light='#74618a',accent='#c8324a',ink='#4a2350')
LIGHTS=[(0,-85,150,.26),(0,215,60,.55),(0,215,190,.22),(0,-420,200,-.2)]
LIGHTS_TALL=[(0,-85,150,.26),(0,425,60,.5),(0,425,190,.2)]
RENDER=dict(ambient=.84,bloom=.42)
BEADS=['#c8324a','#45395c','#a08bb5','#2b2440']
GEMS=dict(r0='#3a2f52',r1='#74618a',core='#241d36',p0='#8f1f38',p1='#c8324a',pcore='#3a1230',pip='#d2455c',chip=('#5a4a78','#45395c'))
AMB,AMB2,BR1,BR2='#ffd27a','#f29a3e','#f0c05a','#a8702c'
SKY=[(-380,'#241c3c'),(-200,'#382b57'),(-60,'#55406f'),(60,'#80567b'),(150,'#b0696f'),(230,'#d98d62')]

def window_(P,x,y,w,h,lit=True):
    a=poly((x-w/2,y),(x-w/2,y-h*.55),((x-w/2,y-h*.85),(x-w*.2,y-h),(x,y-h)),((x+w*.2,y-h),(x+w/2,y-h*.85),(x+w/2,y-h*.55)),(x+w/2,y))
    P.add(a,AMB if lit else '#2b2140',2.4)
def house(P,x,by,w,h,rh,c,roofc,win=(),over=.12):
    top=by-h
    P.add(box(x-w/2,top,x-w*.08,by),c[0]); P.add(box(x-w*.08,top,x+w/2,by),c[1])
    o=w*over; L=Polygon([(x-w/2-o,top+6),(x-w*.08,top-rh),(x-w*.08,top+6)]); Rr=Polygon([(x+w/2+o,top+6),(x-w*.08,top-rh),(x-w*.08,top+6)])
    n=max(2,int(rh/34))
    for i in range(n):
        s=box(x-w,top+6-(i+1)*(rh+6)/n,x+w,top+6-i*(rh+6)/n); P.add(L.intersection(s),mix(roofc[0],'#ffffff',.05*(i%2))); P.add(Rr.intersection(s),mix(roofc[1],'#000000',.10*(i%2)))
    for wx,wy,ww,wh,l in win: window_(P,x+wx,top+wy,ww,wh,l)
def chimney(P,x,y,w,h,c1='#8a4a5a',c2='#4a2a44'):
    P.add(box(x-w/2,y-h,x,y),c1); P.add(box(x,y-h,x+w/2,y),c2); P.add(box(x-w*.68,y-h-7,x+w*.68,y-h+2),'#b06a68')
def smoke(P,pts,w0,w1,cols,seg=7):
    ribbon(P,pts,lambda t:(w0+(w1-w0)*math.sin(t*math.pi))*(1 if t<.6 else ((1-t)/.4)**.7),[-1,.1,1],seg,lambda i,j,t:mix(cols[0],cols[1],t*.8+.2*j),2.2,skew=0,sub=14)
def key(P,x,y,s,r=0,c1=BR1,c2=BR2):
    f=lambda g:tw(g,x,y,s,r)
    for a in (-90,30,150): P.add(f(ring(*pol(0,0,13,a),14,6.5)),c1 if a!=30 else c2,2.4)
    P.add(f(box(-4.5,12,4.5,98)),c1,2.6); P.add(f(box(-9,20,9,27)),c2,2); P.add(f(Polygon([(4,68),(27,68),(27,77),(18,77),(18,83),(29,83),(29,94),(4,94)])),c2,2.4)
def dagger(P,y0,yt,w):
    """pommel at y0, point at yt"""
    g=y0+118; hw=w/2
    bl=Polygon([(-hw,g+8),(hw,g+8),(hw*.9,yt-95),(0,yt),(-hw*.9,yt-95)]); 
    for i in range(6):
        a=g+8+(yt-g-8)*i/6; b=g+8+(yt-g-8)*(i+1)/6; s=box(-99,a,99,b)
        P.add(bl.intersection(box(-99,-900,0,900)).intersection(s),['#f4f6fa','#dfe6f0','#eef2f8'][i%3],2.6); P.add(bl.intersection(box(0,-900,99,900)).intersection(s),['#6a78a4','#58669a','#7684ae'][i%3],2.6)
    P.add(Polygon([(-7,g+14),(7,g+14),(4.5,yt-120),(0,yt-88),(-4.5,yt-120)]),'#4c4a74',2.4)
    for m in (1,-1):
        q=poly((0,g-14),((40,g-16),(64,g-30),(92,g-44)),((108,g-50),(118,g-36),(108,g-26)),((86,g-4),(52,g+10),(0,g+16))); P.add(af.scale(q,m,1,origin=(0,0)),BR1 if m<0 else BR2)
        P.add(disc(m*102,g-39,13),BR1); P.add(disc(m*102,g-39,6),'#c8324a',2)
    P.add(Polygon([(0,g-22),(20,g),(0,g+24),(-20,g)]),'#e8485a',2.6); P.add(Polygon([(0,g-22),(0,g+24),(-20,g)]),'#ff8a86',0)
    for i in range(5):
        y=y0+22+i*15; P.add(poly((-13,y),(13,y+5),(13,y+20),(-13,y+15)),'#a8273f' if i%2 else '#7d1c36',2.2)
    P.add(box(-16,y0+18,16,y0+26),BR1,2.2); P.add(ring(0,y0,25,12),BR1); P.add(ring(0,y0,25,12).intersection(box(0,-900,60,900)),BR2,0); P.add(disc(0,y0,12),'#e8485a')
def cat(P,x,y,s,m=1,c='#1c1629'):
    b=poly((-20,0),((-26,-26),(-14,-44),(-4,-50)),(-7,-70),(1,-62),(9,-63),(16,-71),(16,-54),((22,-44),(12,-38),(12,-32)),((18,-20),(18,-8),(20,0)))
    t=taper(path((-16,-4),((-40,-2),(-46,18),(-34,34)),((-28,46),(-44,52),(-46,42))),8,4)
    P.add(tw(t,x,y,s,0,m),c,2); P.add(tw(b,x,y,s,0,m),c,2); P.add(tw(disc(5,-54,1.9),x,y,s,0,m),AMB,0); P.add(tw(disc(12.5,-54,1.9),x,y,s,0,m),AMB,0)
def slates(P,g,y0,y1,rh,sw,lx,ly):
    n=int((y1-y0)/rh)+1
    for r in range(n,-1,-1):
        y=y0+r*rh
        for i in range(-14,15):
            x=i*sw+(sw/2 if r%2 else 0); d=math.hypot((x-lx),(y-ly)*1.15); t=max(0,1-d/190)
            c=mix(['#4a3d6c','#3a3058','#5a4a7c','#43305c'][(r*3+i*5)%4],'#e8783e',t*.5)
            P.add(poly((x-sw/2,y-4),(x+sw/2,y-4),(x+sw/2,y+rh*.55),((x+sw*.3,y+rh*1.12),(x-sw*.3,y+rh*1.12),(x-sw/2,y+rh*.55))),c,2.4,clip=g)
def scene(P0,cx,cy,R,clip):
    P=Local(P0,cx,cy,R/380,clip); D=210 if P.tall else 0; my=-85
    def sky(x,y,i,q):
        c=ramp(SKY,y*(.62 if P.tall and y>0 else 1)); return mix(c,['#ffffff','#1b1530','#7f86a8'][(q*5+i)%3],[.05,.18,.14][(q+i)%3])
    tiles(P,0,my,[0,214,262,322,392,480,600,760],[8,28,28,28,28,28,28],sky)
    # smoky halo and the moon
    for i in range(28): P.add(wedge(0,my,196,216,i*360/28+4,(i+1)*360/28+4),['#7a5f8c','#6a5080','#8a6a92'][i%3],2.4)
    def mc(x,y,i,q): t=math.hypot(x+70,y-my+60)/260; return mix(ramp([(0,'#f2e4c8'),(.5,'#dfc8c4'),(1,'#b290ae')],t),['#fff4dc','#9b86a8'][(q*3+i)%2],.10)
    tiles(P,0,my,[0,78,140,198],[8,14,20],mc)
    for x,y,r in ((-108,-50,24),(-62,-128,14),(118,24,20),(84,-116,28),(128,-46,11),(-126,38,13)): P.add(disc(x,my+y,r),'#b29ab4',2.2); P.add(disc(x+r*.18,my+y+r*.15,r*.66),'#c9b3c2',0)
    # far city, two rows of haze
    rnd=random.Random(5)
    for row,(by,c1,c2,h0) in enumerate(((150+D*.8,'#c08e90','#9a6c86',95+D*.55),(205+D*.9,'#6e4a74','#44305a',95+D*.25))):
        x=-400
        while x<400:
            w=rnd.uniform(46,78); h=h0*rnd.uniform(.35,1.)*(.55+.45*min(1,abs(x+w/2)/190)); rf=rnd.random()
            t=by-h; g=Polygon([(x,by+90),(x,t),(x+w*.42,t-w*(.62 if rf<.5 else .95 if rf<.85 else 1.6)),(x+w,t),(x+w,by+90)])
            half(P,g,c1,c2,x+w*.42,3.0)
            if rf<.4: P.add(box(x+w*.62,t-w*.5,x+w*.82,t-w*.1),c2,2.4)
            if row and rnd.random()<.75: window_(P,x+w*.68,t+34,11,18,rnd.random()<.6)
            x+=w*.96
    # smoke from the chimneys, crossing the moon
    smoke(P,path((-196,84+D),((-290,20+D*.7),(-130,0+D*.4),(-196,-70)),((-250,-130),(-150,-150),(-196,-215)),((-214,-240),(-196,-262),(-172,-270))),16,52,('#6f5c86','#94809f'),5)
    smoke(P,path((206,56+D),((290,0+D*.7),(140,-20+D*.4),(200,-90)),((246,-140),(170,-150),(214,-212))),14,46,('#645480','#8b7799'),4)
    # near houses
    hc=('#6a4a72','#33264c'); rc=('#8a3f58','#4a2342')
    chimney(P,-196,112+D,30,34); chimney(P,204,84+D,28,36)
    house(P,-190,400+D,150,200,120,hc,rc,[(-34,58,26,38,True),(20,58,26,38,False),(-34,122,26,38,False),(20,122,26,38,True)])
    house(P,196,400+D,124,232,150,('#5a4a7c','#2b2348'),('#4a5a86','#2a3560'),[(-22,56,24,38,False),(22,56,24,38,True),(-22,120,24,38,True)])
    # the target roof
    Y=196+D; roof=Polygon([(-116,Y),(120,Y),(290,Y+260),(-290,Y+260)]); P.add(roof,'#3a3058'); slates(P,roof,Y+6,Y+250,27,36,0,Y+44)
    for i in range(8): P.add(box(-124+i*31.5,Y-8,-124+(i+1)*31.5,Y+8),['#a0566a','#7c4260'][i%2],2.6)
    # dormer with the lit window
    a,b=Y-22,Y+92
    P.add(box(-54,a,54,b),'#5a3550'); P.add(poly((-40,b),(-40,a+26),((-40,a+4),(-18,a-8),(0,a-16)),((18,a-8),(40,a+4),(40,a+26)),(40,b)),AMB2)
    W=poly((-35,b-5),(-35,a+28),((-35,a+8),(-16,a-2),(0,a-9)),((16,a-2),(35,a+8),(35,a+28)),(35,b-5))
    for i in range(16): P.add(W.intersection(wedge(0,a+58,0,120,i*22.5,i*22.5+22.5)),'#ffe9a8' if i%2 else '#ffcf6a',2.2)
    P.add(box(-2.4,a-8,2.4,b-4),'#7a3a34',1.6); P.add(box(-35,a+50,35,a+55),'#7a3a34',1.6)
    P.add(Polygon([(-72,a+16),(0,a-52),(0,a-28),(-56,a+26)]),'#d0566a'); P.add(Polygon([(72,a+16),(0,a-52),(0,a-28),(56,a+26)]),'#7a2a48')
    P.add(box(-60,b-2,60,b+9),'#c07a5a'); 
    for m,c in ((-1,'#8a3f58'),(1,'#5a2848')): P.add(Polygon([(m*41,a+22),(m*66,a+34),(m*66,b-2),(m*41,b-4)]),c)
    cat(P,-96,Y-6,.86,-1)
    dagger(P,-312,Y-78,50)
    # the key on its ribbon
    kx=-112; gy=-233
    ribbon(P,path((-100,gy),((-128,gy+26),(-92,gy+44),(kx,gy+72))),lambda t:9-2*t,[-1,1],3,lambda i,j,t:'#e0455a' if i%2 else '#a8273f',2.2)
    ribbon(P,path((-100,gy),((-76,gy+30),(-96,gy+60),(-70,gy+86))),lambda t:8+3*t,[-1,1],3,lambda i,j,t:'#c8324a' if i%2 else '#8f1f38',2.2)
    key(P,kx-4,gy+98,1.32,8)

def object_(P0,x,y,s):
    """folded cloak, big key, picks in a roll, coins"""
    P=Local(P0,x,y,s)
    out=poly((-292,58),((-266,40),(-276,-10),(-232,-34)),((-190,-52),(-150,-26),(-110,-40)),((-60,-58),(-10,-30),(30,-42)),((80,-58),(120,-28),(160,-40)),((210,-56),(256,-20),(262,20)),((264,40),(276,48),(292,54)),((250,72),(226,50),(190,62)),((130,80),(70,52),(10,68)),((-60,84),(-110,54),(-168,66)),((-220,78),(-250,58),(-292,58)))
    P.add(out,'#4a3a68')
    folds=[(-276,-196,-250),(-196,-128,-150),(-128,-50,-86),(-50,34,-10),(34,112,70),(112,190,150),(190,280,238)]
    for i,(a,b,m) in enumerate(folds):
        g=poly((a,90),((a+14,30),(m-8,0),(m,-70)),(b+18,-70),((b-4,0),(b-10,30),(b,90))); P.add(out.intersection(g),['#6a5490','#4a3a68','#5c4880','#3c2f58'][i%4])
    # crimson lining turned over along the lower edge
    for i in range(9):
        a=-262+i*58; t0,t1=a,a+58; yy=lambda u:46+12*math.sin(u*.03+1)-abs(u/280)**3*26
        P.add(Polygon([(u,yy(u)-9) for u in np.linspace(t0,t1,8)]+[(u,yy(u)+13) for u in np.linspace(t1,t0,8)]),['#d0405a','#a02640'][i%2],2.6)
    # leather roll with picks
    P.add(poly((-236,-12),((-200,-26),(-150,-26),(-104,-14)),(-108,34),((-150,22),(-200,22),(-240,32))),'#a86a3c'); P.add(poly((-238,14),((-200,2),(-150,2),(-107,14)),(-108,34),((-150,22),(-200,22),(-240,32))),'#74422a')
    for i in range(5):
        x0=-222+i*25; a=[-7,-3,0,4,8][i]; f=lambda g:tw(g,x0,6,1,a)
        P.add(f(box(-3.4,-66+(i%2)*8,3.4,6)),'#eef2f6' if i%2==0 else '#c3cede',2); yy=-66+(i%2)*8
        P.add(f([poly((-3.4,yy),((-3,yy-14),(8,yy-16),(13,yy-7)),(8,yy-3),((5,yy-9),(3.4,yy-6),(3.4,yy))),Polygon([(-3.4,yy),(-7,yy-7),(0,yy-16),(7,yy-7),(3.4,yy)]),Polygon([(-3.4,yy),(-3.4,yy-14),(12,yy-14),(12,yy-7),(3.4,yy-7),(3.4,yy)])][i%3]),'#ffffff' if i%2==0 else '#c3cede',2)
        P.add(f(box(-6,4,6,20)),'#d0405a' if i%2 else BR1,2)
    # key
    key2(P,-72,2)
    # coins
    def coin(x,y,r=27):
        P.add(af.scale(disc(x,y+6,r),1,.42,origin=(x,y+6)),BR2,2.4); P.add(af.scale(disc(x,y,r),1,.42,origin=(x,y)),BR1,2.4); P.add(af.scale(ring(x,y,r*.74,r*.6),1,.42,origin=(x,y)),BR2,0); P.add(Polygon([(x-7,y),(x,y-4.5),(x+7,y),(x,y+4.5)]),'#fff0bd',0)
    for i in range(3): coin(236,24-i*9,24)
    for i in range(6): coin(186,26-i*10.5)
    coin(214,40,24); coin(150,42,23)
    P.add(disc(120,20,24),BR2); P.add(disc(120,20,18),BR1,2); P.add(star(120,20,12,5,4),'#fff0bd',1.6)
def key2(P,x,y):
    for a in (90,210,330): P.add(ring(*[u+v for u,v in zip(pol(0,0,24,a),(x,y))],25,12),BR1 if a!=90 else '#d99a3c')
    P.add(disc(x,y,11),'#e8485a'); P.add(box(x+36,y-8,x+150,y),'#ffdf90'); P.add(box(x+36,y,x+150,y+8),BR2); P.add(box(x+40,y-14,x+52,y+14),BR1); P.add(box(x+58,y-12,x+65,y+12),BR1,2.4)
    P.add(Polygon([(x+104,y+8),(x+148,y+8),(x+148,y+42),(x+134,y+42),(x+134,y+28),(x+122,y+28),(x+122,y+36),(x+104,y+36)]),BR1); P.add(disc(x+152,y,10),BR1)
