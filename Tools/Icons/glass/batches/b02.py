"""glass batch 02"""
from glass import *
from parts import *
from glass import cap
cos=lambda a:math.cos(math.radians(a)); sin=lambda a:math.sin(math.radians(a))
def clip(part,shape):
    a=Part(part.grip); a.marks=list(part.marks)
    for sh,c,cu,g in part.l:
        q=sh.intersection(shape)
        if not q.is_empty: a.add(q,c,cu,g)
    return a
def fits(part,x,y,size):
    """a piece moved into icon coordinates, so that it can be clipped there"""
    return Part().put(part,x,y,size)
def el(x,y,rx,ry): return circ(x,y,rx,ry)
def puffs(i,cs,group=None):
    """clouds made of layered balls: (x,y,r,colour,shade)"""
    for x,y,r,c,d in cs: i.add(circ(x,y,r),[c,d],[bow((x+r*1.2,y-r*.75),(x-r*.75,y+r*1.2),-.22)],group=group or c)
def spk(i,*l):
    for x,y,s in l: i.put(spark(),x,y,s,cuts=False)

# ------------------------------------------------ horses
def horse(coat,mane,bridle=False,eye_='night'):
    a=Part()
    for p,w in(([(270,120),(200,40),(110,60),(60,20)],[50,66,40,4]),([(230,170),(150,120),(80,150),(16,120)],[56,72,44,4]),([(196,230),(120,210),(60,250),(4,230)],[60,74,44,4]),([(176,310),(110,300),(60,350),(10,340)],[60,74,44,4]),([(170,400),(110,390),(70,440),(24,440)],[56,68,40,4])):
        a.add(tube(p,w),list(mane),across(p,[.42],120,.15),group=mane[1])
    a.add(Polygon([(238,130),(222,14),(292,96)]),coat[-1],group=coat[1])
    a.add(S([(150,506,1),(146,390),(166,270),(212,170),(256,110),(276,18,1),(312,92),(352,132),(410,212),(466,300),(486,350),(468,396),(424,410),(388,384),(346,338),(306,318),(300,370),(330,436),(362,506,1)]),list(coat),
        [line((120,300),(230,290),(300,322)),line((230,120),(290,220),(306,330)),line((306,250),(380,250),(450,250)),line((120,430),(220,400),(330,400)),line((372,140),(340,260),(392,400))],group=coat[1])
    a.add(tube([(262,120),(306,116),(344,150)],[40,44,6]),mane[0],group=mane[1])
    if bridle:
        s,m=bridle
        a.add(tube([(410,204),(400,290),(364,360)],24),s,group='ruby'); a.add(tube([(262,120),(300,220),(368,330)],22),s,group='ruby'); a.add(tube([(256,122),(320,150),(372,150)],20),s,group='ruby')
        a.add(tube([(376,366),(300,430),(170,440)],22),s,group='ruby'); a.add(circ(376,358,38).difference(circ(376,358,17)),m,group='gold'); a.add(circ(312,146,17),m,group='gold')
    a.mark(S([(318,196),(342,180),(366,204),(340,212)])); a.mark(circ(452,346,10,13)); a.mark(tube([(462,384),(430,378),(412,364)],[8,10,4])); return a
def steed():
    i=Icon('mounted-knight',focus=(330,120)); i.put(horse(('cream','ice','sky','azure','cobalt'),('straw','gold','amber')),256,256,470); spk(i,(440,110,120)); return i
def steed_bridle():
    i=Icon('b',focus=(330,120)); i.put(horse(('fur','copper','leather','brown'),('straw','bone','fur'),('ruby','gold')),256,256,470); return i
# ------------------------------------------------ evocations
def flaming_sphere():
    i=Icon('own-flaming-sphere',focus=(250,200)); c=(296,262)
    i.add(S([(10,496,1),(60,446),(200,430),(400,440),(500,496,1)]),['amber','umber','brown'],[line((150,400),(140,510)),line((370,400),(390,510))],group='brown')
    for p,w,k in(([(300,120),(200,60),(150,10),(80,6)],[150,90,44,4],0),([(200,190),(110,140),(70,90),(10,80)],[150,88,46,4],1),([(170,290),(80,260),(50,210),(4,214)],[140,80,40,4],0),([(190,380),(90,370),(50,330),(6,340)],[120,76,36,4],1),([(390,130),(330,50),(300,30),(240,4)],[130,80,40,4],1)):
        i.add(tube(p,w),[['flame','ruby'],['ruby','wine']][k],across(p,[.5],170,.14),group='ruby')
    i.add(circ(*c,190),['flame','ruby','ruby','wine'],[bow((90,230),(500,330),.2),line((340,60),(420,220),(380,460))],group='ruby')
    for t in(0,120,240):
        q=[(c[0]+r*cos(a+t),c[1]+r*sin(a+t)) for r,a in((20,0),(84,60),(140,120),(176,186))]; i.add(tube(q,[40,74,58,8]),['gold','amber','amber'],across(q,[.45,.75],120),group='amber')
    i.add(circ(*c,54),'cream',group='cream'); return i
def floating_disk():
    i=Icon('concentric-crescents',focus=(230,250)); y=330
    for x,h,w in((130,110,50),(256,140,66),(382,110,50)): i.add(tube([(x,y+30),(x,y+30+h)],[w,3]),['lilac','violet'],across([(x,y+30),(x,y+30+h)],[.62],90),group='violet')
    G=unary_union([el(256,y,246,84),el(256,y+34,240,82)]).buffer(6).buffer(-6)
    i.add(G,['sky','azure','cobalt','purple','cobalt','azure'],[L((x,300),(x+(x-256)*.1,480)) for x in(90,176,256,336,422)],group='cobalt')
    i.add(el(256,y,240,78),['ice','sky','azure','sky','azure'],[L((256+500*cos(a),y+165*sin(a)),(256,y)) for a in range(10,370,45)],group='sky')
    i.add(el(256,y,150,48),['cream','ice'],[L((90,y),(420,y))],group='sky')
    i.put(tome(),336,268,170,8); i.put(sack(),196,170,290,-4); i.put(gem(),350,150,100,14); spk(i,(66,180,90),(446,196,80)); return i
def pine(a,x,y,h,cols):
    w=h*.36
    for k,(t,b,s) in enumerate(((.50,.95,1),(.25,.68,.8),(0,.42,.58))):
        a.add(Polygon([(x,y+h*t),(x+w*s,y+h*b),(x,y+h*(b-.06)),(x-w*s,y+h*b)]),[cols[0],cols[1]],[L((x,y-10),(x,y+h))],group=cols[1])
def fog():
    i=Icon('fog',focus=(150,240))
    for x,y,h in((410,60,340),(100,40,340),(256,-10,390)): pine(i,x,y,h,('leaf','emerald') if x<200 else('emerald','moss') if x<300 else ('teal','petrol'))
    i.put(cloud(('ice','stone','fog','rock')),350,290,320); i.put(cloud(('cream','fog','ice','stone')),160,320,330,flip=True)
    for p,w,c in(([(6,400),(130,440),(260,400),(380,440),(506,390)],[8,70,84,70,8],['cream','ice','fog','stone']),([(60,492),(170,476),(290,500),(400,476),(470,488)],[6,50,60,46,6],['cream','fog','stone'])): i.add(tube(p,w),c,across(p,[.24,.5,.74],130,.14),group='ice')
    return i
def gate():
    i=Icon('heaven-gate',focus=(256,240))
    A=P("M72 450L72 226C72 104 152 20 256 20C360 20 440 104 440 226L440 450Z"); B=P("M134 460L134 232C134 142 190 82 256 82C322 82 378 142 378 232L378 460Z")
    i.add(A,['cream','straw','gold','amber','gold','amber','amber'],rays(256,232,[-168,-140,-112,-68,-40,-12])+[L((40,330),(200,330)),L((310,330),(480,330))],group='gold')
    i.add(B,'cobalt',group='cobalt')
    for sh,cs,cu,g in clip(fits(portal(('cream','ice','sky','azure','cobalt'),None),256,262,420),B).l: i.add(sh,cs,cu,group=g)
    i.add(el(256,262,44,44),'cream',group='cream')
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(box(52,212,154,248)),'straw',group='gold')
        i.add(f(Polygon([(134,240),(196,268),(196,440),(134,460)])),['violet','purple'],[f(L((120,350),(210,356)))],group='purple')
    i.put(gem(('cream','pink','rose','ruby','ruby','wine')),256,54,92)
    i.put(cloud(('cream','ice','fog','stone')),392,430,270); i.put(cloud(('cream','ice','fog','fog')),126,434,280,flip=True); return i
def grease():
    i=Icon('grease-trap',focus=(170,330))
    i.add(S([(8,420),(70,366),(190,380),(300,340),(430,362),(504,420),(440,476),(300,470),(200,504),(90,476)]),['straw','gold','amber','amber','brown'],[line((130,340),(180,430),(160,510)),line((290,330),(300,420),(330,500)),line((0,440),(180,430),(300,420),(510,410))],group='amber')
    i.add(S([(210,420),(270,400),(330,412),(270,430)]),'cream',group='amber'); i.add(S([(60,410),(100,392),(140,400),(104,420)]),'cream',group='amber')
    i.put(figure('fall',tunic=('sky','azure','cobalt'),legs=('violet','purple'),hair=('flame','ruby'),cloak=None),262,210,430)
    for x,y,s,r in((456,290,76,40),(30,300,70,-40),(350,64,60,16)): i.put(drop(('cream','gold','amber','brown')),x,y,s,r,cuts=False)
    return i
def templar():
    i=Icon('templar-shield',focus=(200,130)); c=(256,236)
    i.put(burst(*c,150,262,('straw','gold','amber'),20,.95),*c,524)
    G=P("M256 40C312 74 366 86 420 84C430 250 390 392 256 478C122 392 82 250 92 84C146 86 200 74 256 40Z")
    i.add(G,['straw','gold','amber','brown'],rays(*c,[-125,-90,-55,-10,35,90,145,190]),group='gold'); F=G.buffer(-34); i.add(F,['cream','ice','steel','ice'],[L((256,0),(256,512)),L((0,206),(512,206))],group='ice')
    X=unary_union([P("M222 90L290 90C280 130 276 160 276 186C302 186 332 182 366 172L366 240C332 230 302 226 276 226C276 300 282 350 296 410L216 410C230 350 236 300 236 226C210 226 180 230 146 240L146 172C180 182 210 186 236 186C236 160 232 130 222 90Z")]).intersection(F.buffer(-6))
    i.add(X,['rose','ruby','ruby','wine'],[L((200,206),(300,206)),L((256,60),(256,186)),L((220,310),(300,310))],group='ruby'); i.add(circ(256,206,34),'gold',group='gold'); return i
def feast():
    i=Icon('hot-meal',focus=(200,240))
    for p in([(170,170),(130,110),(190,70),(160,10)],[(290,150),(250,96),(306,56),(280,4)]): i.add(tube(p,[10,34,30,4]),['cream','ice'],across(p,[.5],70),group='ice')
    i.add(unary_union([el(256,416,246,42),S([(150,430,1),(362,430,1),(330,494,1),(182,494,1)])]),['straw','gold','amber','brown'],[L((x,360),(256+(x-256)*.8,520)) for x in(120,210,302,392)],group='gold')
    for x,y,r in((52,374,-60),(120,384,-30),(396,384,34),(462,372,62)): i.put(leaf(),x,y,120,r)
    i.add(S([(92,340),(120,240),(220,178),(330,190),(410,260),(416,350),(360,398),(250,410),(140,398)]),['straw','gold','copper','copper','leather','brown'],[line((220,150),(190,280),(230,430)),line((80,320),(190,290),(330,300),(430,290)),line((330,170),(320,300),(350,420))],group='copper')
    i.add(tube([(300,320),(372,250),(430,186)],[128,96,40]),['gold','amber','leather'],across([(300,320),(372,250),(430,186)],[.36,.7],170,.12),group='amber')
    i.add(unary_union([tube([(428,190),(454,156)],28),circ(446,136,23),circ(476,160,23)]).buffer(5).buffer(-5),'cream',group='cream')
    for x,y in((76,300),(44,340),(104,346),(72,372),(130,306)): i.add(circ(x,y,29),'violet' if (x+y)%4 else 'purple',group='purple')
    for x,y in((396,378),(440,392)): i.add(circ(x,y,30),'ruby',group='ruby')
    return i
def incendiary():
    """a dark cloud with fire in its belly"""
    i=Icon('smoke-bomb',focus=(256,330)); f=(256,330)
    i.add(billow([(90,230,84),(170,120,92),(290,90,92),(400,150,88),(440,260,72),(400,360,64),(110,350,70),(256,300,140)]),['fog','steel','slate','slate','storm','slate','storm'],[*rays(*f,[-165,-135,-105,-75,-48,-20,10,170]),line((60,150),(150,210),(230,170),(300,200),(390,190),(480,220))],group='slate')
    i.put(flame(),256,320,380); return i
def locust(cols=('lime','leaf','emerald','moss'),wing_=('cream','ice','aqua','sky')):
    a=Part()
    a.add(S([(330,250,1),(270,120),(160,20),(70,4),(80,110),(170,230)]),wing_[2:],[line((330,250),(230,130),(90,30))],group='ice')
    a.add(S([(320,260,1),(200,150),(70,96),(4,110),(50,200),(190,268)]),list(wing_),[line((330,260),(180,180),(0,110)),line((120,80),(120,160),(90,260))],group='ice')
    for x in(310,366): a.add(tube([(x,310),(x+34,390),(x+6,460)],[34,28,14]),cols[3],group=cols[1])
    a.add(tube([(20,390),(180,340),(350,270)],[26,106,124]),list(cols[:3]),across([(20,390),(180,340),(350,270)],[.26,.46,.66],180,.12),group=cols[1])
    for q in([(424,190),(456,110),(506,70)],[(440,210),(490,160),(540,150)]): a.add(tube(q,[18,16,10]),cols[2],group=cols[1])
    a.add(S([(350,200),(400,170),(456,186),(478,240),(450,310),(400,318),(356,280)]),cols[0],group=cols[1]); a.add(circ(424,226,30),'ruby',group='ruby')
    a.add(tube([(270,350),(176,240),(110,196)],[84,62,34]),[cols[0],cols[1]],across([(270,350),(176,240),(110,196)],[.45],110),group=cols[1]); a.add(tube([(110,196),(90,340),(20,480)],[34,26,12]),cols[3],group=cols[1]); return a
def plague():
    i=Icon('fly',focus=(330,200)); i.put(locust(),256,276,470,-8,cuts=True)
    i.put(locust(('straw','gold','leaf','moss'),('ice','ice','aqua','aqua')),440,80,150,-20,cuts=False); return i
def ebony_fly():
    i=auto('fly',['cream','ice','aqua','sky'],['violet','purple'],part={2:['lilac','violet','purple'],1:['cream','ice','aqua','sky'],3:'violet',4:'violet'},hole={0:'gold',1:'ruby',2:'ruby',3:'amber'},drop=(5,6),cuts={0:[line((290,200),(350,330),(440,500)),line((270,360),(350,330),(460,330))],1:[line((222,200),(162,330),(72,500)),line((242,360),(162,330),(52,330))]},focus=(200,160))
    i.behind(S([(256,170),(320,220),(316,340),(256,480),(196,340),(192,220)]),['gold','violet','indigo','purple'],[bow((150,250),(360,250),.1),bow((150,320),(360,320),.1),bow((150,390),(360,390),.1)],group='violet'); return i
def snatch():
    i=Icon('snatch',focus=(190,150))
    for p,w in(([(150,60),(80,70),(6,60)],[34,26,3]),([(120,150),(60,160),(4,156)],[34,26,3]),([(110,250),(50,258),(4,254)],[34,24,3])): i.add(tube(p,w),['straw','gold'],across(p,[.5],60),group='gold')
    i.put(sack(('gold','copper','leather','brown'),'ruby'),200,350,320,-6)
    i.add(tube([(300,140),(420,64),(506,4)],[92,130,170]).intersection(box(0,0,512,512)),['lilac','violet','purple'],across([(300,140),(420,64),(506,4)],[.36,.68],220),group='violet')
    i.put(fist(('peach','tan'),None),230,176,196,238); i.add(tilt(box(292,86,330,196),-32,(311,141)),'gold')
    for x,y,s in((60,430,70),(430,300,90)): i.add(circ(x,y,s*.42),['straw','amber'],[bow((x-40,y+20),(x+40,y-20),.15)],group='gold')
    spk(i,(400,410,110)); return i
def mage_hand():
    i=Icon('hand',focus=(262,320))
    for p,w in(([(300,420),(390,470),(460,430),(500,360)],[70,54,34,4]),([(250,430),(210,490),(120,490),(30,430)],[90,62,40,4])): i.add(tube(p,w),['lilac','violet','purple'],across(p,[.36,.68],120),group='violet')
    i.put(hand(('ice','sky','azure'),None),256,232,440); i.add(tube([(186,420),(262,436),(340,420)],44),['straw','gold','amber'],across([(186,420),(262,436),(340,420)],[.33,.66],70),group='gold')
    i.add(star(262,340,64,20),['cream','straw'],rays(262,340,[-90,0,90,180]),group='gold')
    spk(i,(70,110,100),(446,270,84)); return i
def mansion():
    i=Icon('castle',focus=(256,360))
    def tower(x0,x1,y,rh,roof,win,w):
        m=(x0+x1)/2; i.add(box(x0,y,x1,450),w,[L((x0-9,y+110),(x1+9,y+110))],group='stone'); i.add(Polygon([(x0-26,y+8),(m,y-rh),(x1+26,y+8)]),roof,[L((m,y-rh-9),(m,y+20))],group='ruby')
        for wy in win: i.add(P(f"M{m-19} {wy+54}L{m-19} {wy+16}Q{m} {wy-14} {m+19} {wy+16}L{m+19} {wy+54}Z"),'straw',group='gold')
    for x,y in((92,60),(256,-20),(420,60)): i.add(Polygon([(x,y),(x+66,y+18),(x,y+40)]),'gold',group='gold')
    tower(46,140,216,150,['rose','ruby'],(250,),['cream','fog']); tower(372,466,216,150,['ruby','wine'],(250,),['stone','rock'])
    i.add(box(128,300,384,450),['cream','fog','stone','rock'],[L((184,280),(184,460)),L((328,280),(328,460))],group='stone')
    tower(192,320,166,180,['lilac','violet'],(196,),['ice','stone'])
    i.add(P("M190 456L190 372Q256 250 322 372L322 456Z"),['gold','amber'],[L((256,280),(256,470))],group='gold'); i.add(P("M222 456L222 380Q256 306 290 380L290 456Z"),'cream',group='gold')
    i.put(cloud(('cream','lilac','violet','purple')),390,440,270); i.put(cloud(('cream','ice','lilac','lilac')),124,444,280,flip=True); return i
def maze():
    i=Icon('maze',focus=(256,200)); hw,hh,H=34,30,13; o=(256,50)
    W={(a,b) for a in range(7) for b in range(7) if a in(0,6) or b in(0,6)}-{(6,2)}
    W|={(a,b) for a in range(2,5) for b in range(2,5)}-{(3,3),(2,3)}; W|={(1,4),(5,3)}
    pt=lambda a,b,z=0:(o[0]+(a-b)*hw,o[1]+(a+b)*hh-z*H); vis={}
    def paint(k,g):
        for q in vis: vis[q]=vis[q].difference(g)
        vis[k]=vis.get(k,Polygon()).union(g.buffer(.3))
    fl=Polygon([pt(0,0),pt(7,0),pt(7,7),pt(0,7)]); paint('floor',fl)
    paint('goal',Polygon([pt(3,3),pt(4,3),pt(4,4),pt(3,4)]))
    for a,b in sorted(W,key=sum):
        paint(('R',a),Polygon([pt(a+1,b),pt(a+1,b+1),pt(a+1,b+1,1),pt(a+1,b,1)])); paint(('L',b),Polygon([pt(a,b+1),pt(a+1,b+1),pt(a+1,b+1,1),pt(a,b+1,1)]))
        paint('T%d'%(a in(0,6) or b in(0,6)),Polygon([pt(a,b,1),pt(a+1,b,1),pt(a+1,b+1,1),pt(a,b+1,1)]))
    c=pt(3.5,3.5,1); C=[L(pt(k,-1,1),pt(k,8,1)) for k in(1,6)]+[L(pt(-1,k,1),pt(8,k,1)) for k in(1,6)]
    for k,g in vis.items():
        g=g.buffer(-.4)
        if k=='floor': i.add(g,['straw','gold','gold','amber'],[L(pt(k,-1),pt(k,8)) for k in(2,5)],group='amber')
        elif k=='goal': i.add(g,'cream',group='cream')
        elif k=='T1': i.add(g,['cream','ice','lilac','lilac'],C,group='lilac')
        elif k=='T0': i.add(g,['lilac','violet'],[L(pt(3,1,1),pt(3,5,1))],group='lilac')
        elif k[0]=='R': i.add(g,['purple','indigo'],[L(pt(9,3),pt(3,3))],group='purple')
        else: i.add(g,['violet','purple'],[],group='violet')
    i.put(spark(),*pt(3.5,3.5,.4),104); return i
GHOST={'peach':'ice','tan':'ice','umber':'lilac','brown':'lilac','leather':'violet','gold':'lilac'}
def teleport():
    i=Icon('teleport',focus=(330,190))
    for x,c in((124,('violet','purple','purple')),(212,('ice','lilac','lilac'))):
        t=Icon('t'); t.put(figure('run',belt=None),x,240,420); g=unary_union([p.buffer(.5) for p,_,_ in t.p]).buffer(6).buffer(-6)
        i.add(g,list(c),[bow((x-240,170),(x+240,120),.05),bow((x-240,270),(x+240,250),.05),bow((x-240,350),(x+240,350),.05)],group=c[1])
    i.put(figure('run',tunic=('sky','azure','cobalt'),legs=('slate','storm'),hair=('gold','amber'),boots='leather'),318,240,440)
    p=[(4,460),(110,420),(230,474),(360,430),(490,470)]; i.add(tube(p,[14,70,84,66,8]),['ice','cream','lilac','ice'],across(p,[.25,.5,.75],130,.12),group='lilac')
    spk(i,(50,70,110),(470,300,90)); return i
def griffin(c=('cream','straw','gold','amber','brown'),w=('cream','ice','sky'),claw='cream'):
    W=P("M176 0L100 80L120 290L240 296L250 200C230 160 190 100 176 0Z")
    i=auto('griffin-symbol',c,w,hole={0:'ruby'},focus=(300,90),panes=16,region=[(W,list(w))])
    i.p=[(p.buffer(0),k,g) for p,k,g in i.p]; K=lambda *p:line(*p)
    i.cut([K((120,120),(170,130),(230,110)),K((120,190),(180,190),(250,170)),K((130,250),(190,240),(250,220))],W)
    B=unary_union([p for p,_,_ in i.p]).difference(W)
    i.cut([K((215,130),(280,160),(345,125)),K((225,215),(290,240),(400,215)),K((230,300),(300,300),(380,280)),K((290,150),(280,230),(290,300),(262,390)),K((160,330),(230,350),(262,390)),K((290,300),(320,350),(345,400)),K((345,20),(338,80),(350,130))],B)
    n=len(c)-1; d=(('M',(270,100),0),('N',(255,190),1),('C',(330,190),0),('b',(255,265),2),('v',(330,265),1),('h',(215,400),3),('m',(240,330),2),('l',(320,400),3))
    for _,xy,k in d: i.paint_at(xy,c[min(k,n)])
    i.paint_at((375,72),'amber' if c[0]=='cream' else 'gold'); i.add(circ(306,62,16),'ruby'); return i
def billow(cs,b=14): return unary_union([circ(x,y,r) for x,y,r in cs]).buffer(b).buffer(-b)
# ------------------------------------------------ planes, storms, spirits
def plane_shift():
    i=Icon('star-cycle',focus=(170,150)); c=(256,256); R=tilt(el(*c,250,96).difference(el(*c,206,60)),-28)
    i.add(R,['straw','gold','amber','gold','amber','brown','amber'],rays(*c,[-170,-130,-80,-28,20,60,110,150]),group='gold')
    w=circ(*c,158); s=line((330,60),(300,170),(220,240),(230,340),(170,460)); l,r=sorted(cutby(w,[s]),key=lambda g:g.centroid.x)
    i.add(l,['ice','sky','azure','cobalt'],[line((60,220),(180,200),(300,240)),line((60,320),(180,300),(260,340)),line((190,90),(210,180),(180,300))],group='azure')
    i.add(S([(120,220),(170,160),(230,150),(210,220),(160,260)]).intersection(l.buffer(-3)),['lime','leaf'],[L((90,230),(260,170))],group='leaf')
    i.add(r,['gold','flame','ruby','wine'],[line((230,200),(330,190),(460,220)),line((210,300),(320,290),(440,320)),line((340,180),(320,260),(350,430))],group='ruby')
    front=R.intersection(tilt(box(-60,256,580,560),-28)); i.add(front,['straw','gold','amber','gold','amber'],rays(*c,[20,60,100,130]),group='gold')
    i.add(star(440,96,76,24),['cream','straw','gold'],rays(440,96,[-90,0,90,180]),group='gold'); i.add(circ(66,402,42),['lilac','violet'],[bow((20,430),(110,370),.15)],group='violet'); return i
def fire_bowl():
    i=Icon('fire-bowl',focus=(256,240)); i.put(flame(),256,200,400)
    for x in(-1,1): i.add(tube([(256+x*90,430),(256+x*120,470),(256+x*160,500)],[44,34,26]),'brown',group='amber')
    i.add(P("M40 310C60 430 150 480 256 480C362 480 452 430 472 310Z"),['gold','amber','copper','leather','brown','brown'],[line((130,300),(160,400),(220,490)),line((382,300),(352,400),(292,490)),line((40,400),(256,440),(470,400))],group='amber')
    i.add(tube([(36,310),(256,336),(476,310)],50),['cream','straw','gold','amber'],[L((x,280),(x,370)) for x in(110,200,312,402)],group='gold')
    for x,y in((170,382),(256,394),(342,382)): i.add(star(x,y,34,20),'flame',group='flame')
    return i
def hand_flame():
    i=Icon('b',focus=(270,250)); i.put(flame(),276,176,340)
    i.add(tube([(20,500),(110,448)],[110,120]).intersection(box(0,0,512,512)),['violet','purple'],[L((40,400),(80,540))],group='violet')
    for p,w,c in(([(210,372),(350,396),(452,320)],[70,58,34],['tan','bronze']),([(190,400),(340,430),(480,370)],[80,62,38],['tan','bronze','cocoa']),([(190,436),(330,462),(454,424)],[90,62,38],['bronze','cocoa'])): i.add(tube(p,w),c,across(p,[.4,.7],80),group='tan')
    i.add(S([(100,420),(150,372),(230,366),(270,400),(250,470),(180,496),(110,480)]),['tan','bronze'],[line((90,440),(180,430),(290,440))],group='tan')
    i.add(tube([(170,410),(116,350),(110,290)],[70,52,38]),['tan','tan','bronze'],across([(170,410),(116,350),(110,290)],[.55],80),group='tan'); i.add(tilt(box(84,404,122,516),24,(103,460)),'gold'); return i
def chest():
    w=['wood','leather','brown','umber']; i=auto('locked-chest',w,w,part={1:['copper','leather','brown'],3:['leather','brown'],2:['wood','leather','brown'],0:['leather','brown','umber'],4:['gold','amber'],5:['amber','brown'],6:['straw','gold'],7:['gold','amber'],8:['cream','straw']},hole={0:'night'},
        cuts={0:[L((310,370),(500,300)),L((310,430),(500,360))],1:[line((90,140),(200,160),(330,190)),line((130,80),(240,95),(350,130))],3:[line((330,210),(420,180),(500,170))],2:[L((90,340),(270,410))]},focus=(150,120),bold=5)
    spk(i,(470,60,110),(40,470,90)); return i
def sleet():
    """wind-driven snow and freezing rain: everything flies slantwise"""
    i=Icon('snowing',focus=(180,120))
    for x,y,l in((150,250,150),(262,290,190),(470,270,140),(60,300,120),(400,400,110)): p=[(x,y),(x-l*.42,y+l)]; i.add(tube(p,[30,16]),['ice','sky'],across(p,[.5],70),group='sky')
    i.put(cloud(('steel','slate','slate','storm')),276,120,460)
    for x,y,s,r in((104,420,170,8),(290,360,230,20),(440,474,130,0)): i.put(snowflake(('cream','ice','sky'),'gold'),x,y,s,r,cuts=False)
    return i
def spirits():
    i=Icon('own-spirit-guardians',focus=(256,256)); c=(256,262)
    for t,cs in((-90,('cream','ice','sky','azure')),(30,('ice','lilac','violet','purple')),(150,('ice','aqua','teal','petrol'))):
        q=[(c[0]+r*cos(t+a),c[1]+r*sin(t+a)) for a,r in((0,158),(40,186),(80,206),(112,232))]; i.add(tube(q,[156,128,78,4]),list(cs),across(q,[.36,.58,.78],200,.12),group=cs[2] if cs[2]!='sky' else 'ice',order=lambda g,q=q:Point(q[0]).distance(g.centroid))
        x,y=q[0]
        for d in(-26,26): i.mark(S([(x+d-13,y-12),(x+d,y-26),(x+d+13,y-10),(x+d,y+8)]))
        i.mark(el(x,y+34,11,16))
    i.add(el(256,16,56,17).difference(el(256,16,34,6)),'gold',group='gold')
    i.add(star(*c,78,30,8),['cream','straw','gold','cream'],rays(*c,[-68,22,112,202]),group='gold'); return i
def stink():
    i=Icon('bad-breath',focus=(200,180))
    for p,w in(([(130,120),(70,70),(120,30),(90,-20)],[50,40,26,4]),([(270,90),(320,30),(270,-20),(310,-70)],[56,44,28,4]),([(410,150),(470,100),(430,50),(470,10)],[50,38,24,4])): i.add(tube(p,w),['lime','leaf'],across(p,[.5],70),group='leaf')
    G=billow([(100,220,90),(210,150,104),(340,150,96),(420,250,86),(390,370,86),(270,400,92),(140,360,96),(256,270,130)])
    i.add(G,['straw','lime','lime','leaf','leaf','emerald','emerald','moss'],[line((0,250),(110,270),(150,330),(120,470)),line((140,40),(160,150),(110,270)),line((290,30),(310,130),(400,190),(520,190)),line((150,330),(256,340),(370,320),(500,330)),line((250,340),(256,420),(240,520))],group='lime')
    i.mark(tube([(150,190),(206,218),(150,240)],15)); i.mark(tube([(366,190),(310,218),(366,240)],15))
    m=[(166,300),(206,282),(246,306),(290,284),(346,304)]; i.add(S([(256,300,1),(322,296,1),(330,350),(296,382),(262,350)]),['pink','rose'],[L((290,280),(298,400))],group='rose'); i.mark(tube(m,16)); return i
def storm_v():
    i=Icon('heavy-lightning',focus=(256,160))
    i.put(bolt(),256,370,280,6); i.put(bolt(('cream','aqua','sky','azure')),104,366,230,24,cuts=False); i.put(bolt(('cream','aqua','sky','azure')),408,366,230,-10,cuts=False)
    G=billow([(80,200,74),(150,110,88),(270,90,90),(376,120,84),(440,206,70),(256,200,90),(150,230,66),(360,230,66)])
    i.add(G,['lilac','slate','violet','storm','purple','storm'],[line((0,150),(110,170),(170,150),(256,196)),line((520,150),(400,170),(340,150),(256,196)),line((190,-10),(210,80),(170,150)),line((330,-10),(300,80),(340,150)),line((256,196),(250,260),(262,330)),line((110,170),(80,230),(90,300)),line((400,170),(430,230),(420,300))],group='violet')
    for m in(0,1): 
        e=P("M140 176L236 214C222 250 160 246 140 176Z"); e=mirror(e) if m else e; i.add(e,'gold',group='gold'); i.mark(circ(196 if not m else 316,216,9))
    return i
def tele_circle():
    i=Icon('magic-portal',focus=(256,290)); c=(256,330); E=lambda rx,ry:el(*c,rx,ry); Q=[L((c[0]+600*cos(a),c[1]+420*sin(a)),c) for a in range(15,375,45)]
    spk(i,(256,96,190),(110,130,110),(402,130,110))
    i.add(E(250,172),['straw','gold','amber','gold','amber','amber'],Q,group='gold'); i.add(E(212,142),['violet','purple','indigo','purple','indigo'],Q[::2],group='purple')
    for k in range(5): x,y=c[0]+176*cos(-54+72*k),c[1]+116*sin(-54+72*k); i.add(Polygon([(x-24,y),(x,y-18),(x+24,y),(x,y+18)]),'aqua',group='aqua')
    s=[(c[0]+176*(1 if k%2==0 else .42)*cos(-90+36*k),c[1]+118*(1 if k%2==0 else .42)*sin(-90+36*k)) for k in range(10)]; i.add(Polygon(s),['cream','straw','straw','gold'],[L(c,(c[0]+300*cos(-90+72*k),c[1]+200*sin(-90+72*k))) for k in range(5)],group='gold')
    i.add(E(40,27),'cream',group='cream'); return i
def via_plants():
    i=Icon('tree-roots',focus=(256,230)); c=(256,256)
    i.add(circ(*c,190),['straw','lime','lime','leaf','emerald'],rays(*c,range(10,370,45)),group='leaf')
    p=[(256+200*cos(a),256+200*sin(a)) for a in range(100,451,25)]; i.add(tube(p,[90]+[56,44]*6+[56,90]),['wood','brown','leather','umber'],across(p,[.12,.3,.5,.7,.88],110,.2),group='wood')
    for x,y,r,s in((64,110,-50,190),(200,30,-14,160),(350,40,24,170),(470,150,64,180),(30,330,-110,150),(484,340,110,150)): i.put(leaf(),x,y,s,r)
    i.put(figure('run',tunic=('ruby','rose','wine'),legs=('slate','storm'),skin=('peach','peach'),hair=('gold','amber')),270,280,380,cuts=False); return i
def tree_door():
    i=Icon('tree-door',focus=(256,380))
    t=unary_union([S([(190,200,1),(322,200,1),(336,330),(360,440),(440,504,1),(320,490),(256,504),(192,490),(72,504,1),(152,440),(176,330)]),tube([(210,300),(130,250),(90,190)],[46,34,20]),tube([(302,300),(382,250),(420,190)],[46,34,20])])
    i.add(t,['wood','leather','brown','cocoa','umber'],[line((180,180),(196,330),(150,520)),line((332,180),(316,330),(362,520)),L((120,330),(400,330))],group='wood')
    G=billow([(256,104,104),(120,150,92),(392,150,92),(60,220,56),(452,220,56),(196,220,66),(316,220,66)],8)
    i.add(G,['lime','leaf','leaf','emerald','emerald','moss'],[line((160,20),(220,130),(180,300)),line((340,20),(300,130),(340,300)),line((0,190),(110,180),(220,190),(320,180),(400,190),(512,190))],group='leaf')
    for x,y in((110,130),(300,80),(400,170)): i.add(circ(x,y,20),'rose',group='rose')
    i.add(P("M178 500L178 380C178 316 216 290 256 290C296 290 334 316 334 380L334 500Z"),['straw','gold','amber'],rays(256,390,[-150,-115,-65,-30]),group='gold'); i.add(P("M206 500L206 386C206 340 230 320 256 320C282 320 306 340 306 386L306 500Z"),['cream','aqua','teal'],[L((256,300),(256,510)),bow((190,420),(320,420),.08)],group='aqua')
    return i
def vanish():
    i=Icon('invisible-face',focus=(170,160)); z=[(300,-20),(256,70),(296,130),(262,210),(300,280),(256,360),(296,430),(262,540)]
    Lh=Polygon([(-20,-20)]+z+[(-20,540)]); Rh=Polygon([(540,-20)]+z+[(540,540)]); b=bust(skin=('tan','bronze'),hair=('umber','cocoa'),cloth=('rose','ruby','wine'))
    for sh,c,cu,g in clip(b,Rh).l: i.add(sh,['ice','sky','lilac'] if len(cu) else 'ice',cu,group='ice')
    for sh,c,cu,g in clip(b,Lh).l: i.add(sh,c,cu,group=g)
    for m,c in b.marks: i.mark(m) if m.centroid.x<270 else i.add(m,'lilac',group='lilac') if m.centroid.x>300 else None
    for x,y,s,r in((440,120,40,10),(484,190,28,50),(456,270,36,80),(490,340,26,20),(430,40,30,40)): i.add(tilt(Polygon([(x-s*.8,y+s*.5),(x,y-s),(x+s*.8,y+s*.7)]),r,(x,y)),'lilac' if s<32 else 'sky',group='ice')
    return i
def servant():
    i=Icon('b',focus=(200,120))
    for p,w in(([(230,440),(150,500),(90,450),(30,480)],[60,56,34,4]),([(280,440),(350,506),(420,450),(484,480)],[60,56,34,4])): i.add(tube(p,w),['lilac','violet','purple'],across(p,[.4,.7],110),group='violet')
    i.put(hand(('cream','ice','steel'),'gold'),262,340,300)
    i.add(el(256,236,250,46),['cream','steel','slate','steel','slate'],[L((x,180),(x,300)) for x in(100,190,322,412)],group='steel'); i.add(el(256,226,196,24),['fog','slate'],[L((256,190),(256,260))],group='steel')
    i.add(P("M70 220C70 110 130 50 200 50C270 50 330 110 330 220C260 236 140 236 70 220Z"),['cream','straw','gold','amber'],[bow((160,40),(130,240),-.1),bow((240,40),(270,240),.1),bow((60,160),(340,160),.06)],group='gold'); i.add(circ(200,42,24),'gold',group='gold')
    i.add(S([(350,90,1),(450,90,1),(440,150),(412,172),(410,206),(436,232,1),(364,232,1),(390,206),(388,172),(360,150)]),['aqua','azure','cobalt'],[L((340,130),(460,130))],group='azure'); i.add(el(400,90,50,14),'ruby',group='ruby'); return i
def thorns():
    i=Icon('own-wall-of-thorns',focus=(190,120))
    def bram(p,w,k,ts):
        l=LineString(curve(p))
        for n,t in enumerate(ts):
            a,b=l.interpolate(t-.01,True),l.interpolate(t+.01,True); d=math.hypot(b.x-a.x,b.y-a.y); ux,uy=(b.x-a.x)/d,(b.y-a.y)/d; s=1 if n%2 else -1; nx,ny=-uy*s,ux*s
            i.add(Polygon([(a.x-ux*32,a.y-uy*32),(a.x+nx*92+ux*30,a.y+ny*92+uy*30),(a.x+ux*32,a.y+uy*32)]),'cream' if n%2 else 'straw',group='straw')
        i.add(tube(p,w),k,across(p,[.22,.42,.62,.82],130,.14),group=k[1])
    G=['lime','leaf','emerald','moss']; D=['leaf','emerald','moss','petrol']; B=['copper','leather','brown','umber']
    bram([(500,500),(430,360),(480,220),(400,120),(440,16)],[90,84,74,56,8],D,[.2,.42,.62,.82]); bram([(10,500),(90,370),(30,240),(110,130),(60,16)],[90,84,74,56,8],D,[.2,.42,.64,.82])
    bram([(500,440),(340,390),(210,440),(110,330),(200,230),(300,250)],[84,86,82,70,50,10],B,[.14,.34,.56,.78])
    bram([(250,508),(330,380),(210,260),(310,140),(230,10)],[96,90,80,62,8],G,[.16,.36,.56,.76])
    for x,y in((150,240),(400,300)): i.put(drop(('cream','rose','ruby','wine')),x,y,70,cuts=False)
    return i
def lamp():
    i=auto('magic-lamp',['cream','straw','gold','gold','amber','brown'],focus=(200,170),cuts={0:[bow((120,190),(420,230),.12),line((170,140),(256,140),(300,130)),line((250,130),(220,260),(230,370)),line((330,170),(330,260),(300,400)),L((160,330),(420,330)),bow((90,230),(170,350),-.2),line((420,120),(450,190),(480,240))]})
    i.add(star(236,262,58,24),['cream','rose','ruby','ruby'],rays(236,262,[-90,0,90,180]),group='ruby')
    p=[(478,96),(400,20),(470,-70),(360,-150),(250,-110),(210,-170)]; i.add(tube(p,[20,70,96,100,60,4]),['ice','lilac','violet','purple','lilac','ice'],across(p,[.2,.36,.52,.68,.84],150,.12),group='violet')
    spk(i,(90,60,110),(130,-110,70)); return i
def lamp_plain():
    i=auto('magic-lamp',['gold','amber','copper','leather','brown'],focus=(400,100),cuts={0:[bow((120,190),(420,230),.12),line((170,140),(256,140),(300,130)),line((250,130),(220,260),(230,370)),line((330,170),(330,260),(300,400)),L((160,330),(420,330)),bow((90,230),(170,350),-.2)]})
    i.put(flamelet(('flame','gold','cream')),450,10,250,-6); return i
def recall():
    i=Icon('return-arrow',focus=(300,330))
    p=[(486,300),(480,130),(350,30),(190,34),(70,140),(46,290),(100,400)]; i.add(tube(p,[4,50,64,70,72,72,70]),['lilac','violet','violet','azure','sky','aqua'],across(p,[.2,.36,.5,.64,.78,.9],130,.12),order=lambda g:-g.centroid.x+ (300 if g.centroid.y>200 and g.centroid.x<200 else 0)*-1,group='violet')
    i.add(Polygon([(30,430),(150,330),(196,470)]),['cream','straw'],[L((30,440),(180,390))],group='gold')
    i.add(Polygon([(300,86),(276,130),(300,150),(324,130)]),'gold',group='gold'); i.add(box(290,130,310,190),'gold',group='gold')
    i.add(box(212,300,392,490),['cream','straw','gold','amber'],[L((200,400),(400,400)),L((256,290),(256,500)),L((346,290),(346,500))],group='gold'); i.add(Polygon([(180,312),(300,166),(422,312)]),['rose','ruby','ruby','wine'],[L((300,160),(262,320)),L((300,160),(340,320)),L((200,254),(420,254))],group='ruby')
    i.add(circ(300,266,24),'cream',group='cream'); i.add(P("M262 490L262 420Q300 350 338 420L338 490Z"),['cream','ice'],[L((300,370),(300,500))],group='cream'); return i
# ------------------------------------------------ eyes and knowledge
def arcane_eye():
    i=Icon('all-seeing-eye',focus=(256,280)); c=(256,286)
    i.add(circ(*c,250),['straw','gold','amber','gold','amber'],[],group='gold'); i.p=[]
    i.put(burst(*c,120,262,('straw','gold','amber'),18,.95),*c,524)
    T=Polygon([(256,30),(486,430),(26,430)]).buffer(10); i.add(T,['lilac','violet','purple','violet','indigo'],[L((256,0),(256,180)),L((0,210),(512,210)),L((60,470),(200,330)),L((452,470),(312,330)),L((256,330),(256,470))],group='purple')
    i.put(eye(('aqua','azure'),'slit',('straw','gold','amber'),'cream'),256,300,330); i.add(star(256,130,54,18),['cream','straw'],rays(256,130,[-90,0,90,180]),group='gold'); return i
def rune_stone():
    i=Icon('rune-stone',focus=(250,230))
    i.add(S([(96,470,1),(76,300),(110,130),(190,40),(300,18),(392,90),(430,240),(424,474,1)]),['ice','fog','stone','rock','slate','rock'],[line((60,250),(170,230),(200,20)),line((450,200),(350,200),(310,10)),line((50,390),(170,380),(180,490)),line((460,380),(350,370),(340,490)),line((170,230),(150,310),(170,380)),line((350,200),(370,290),(350,370))],group='stone')
    i.add(S([(20,500,1),(70,452),(170,466),(256,440),(360,462),(450,448),(496,500,1)]),['leaf','emerald','moss'],[L((170,430),(180,520)),L((350,430),(340,520))],group='emerald')
    D=Polygon([(256,96),(336,196),(256,296),(176,196)]); g=unary_union([D.difference(D.buffer(-32)),cap(256,280,256,410,36),cap(186,316,256,372,32),cap(326,316,256,372,32)])
    i.add(g,['aqua','aqua','teal','teal'],[L((160,196),(210,196)),L((300,196),(350,196)),L((256,90),(256,140)),L((230,300),(290,300)),L((256,372),(180,420))],group='teal'); i.add(circ(256,196,24),'cream',group='cream')
    i.p=[(tilt(p,-7),c,g) for p,c,g in i.p]
    spk(i,(430,60,110),(60,110,80)); return i
def eyeball():
    i=Icon('eyeball',focus=(300,210))
    for p,c in(([(150,360),(70,390),(60,450),(4,480)],'rose'),([(110,300),(40,300),(10,350)],'ruby'),([(200,410),(170,470),(100,506)],'wine')): i.add(tube(p,[60,34,24,4][:len(p)]),c,across(p,[.5],70),group='ruby')
    i.add(circ(280,240,216),['cream','cream','ice','fog','stone'],[line((60,150),(190,170),(300,20)),line((40,300),(170,310),(260,480)),line((180,170),(160,240),(170,310))],group='cream')
    for p in([(80,190),(130,200),(160,180),(200,196)],[(110,330),(160,340),(176,370),(220,370)],[(170,70),(196,110),(236,116)],[(290,450),(310,410),(350,400)]): i.add(tube(p,[16,14,12,5][:len(p)]),'ruby',group='ruby')
    i.add(circ(330,226,126),['sky','azure','cobalt','azure','sky','aqua','azure','cobalt'],rays(330,226,range(10,370,45)),group='azure'); i.add(circ(336,226,84),['gold','amber','gold'],rays(336,226,[30,90,150,210,270,330]),group='gold')
    i.add(circ(340,226,50),'night',group='night'); i.add(circ(318,200,20),'cream',group='cream'); return i
def dark_eye():
    i=Icon('b',focus=(256,300)); i.put(moon(),300,120,250,20)
    i.put(eye(('gold','lime','leaf'),'slit',('lilac','violet','purple'),'ice'),256,320,500); spk(i,(96,110,110),(440,170,70)); return i
def god_hand():
    i=Icon('hand-of-god',focus=(256,250)); i.add(Polygon([(120,130),(392,130),(506,506),(6,506)]),['straw','gold','gold','amber','amber'],rays(256,-160,[62,72,82,98,108,118]),group='gold')
    i.put(hand(('cream','peach','tan'),None),256,290,410,180,flip=True); i.add(tube([(170,130),(256,146),(342,130)],56),['straw','amber'],across([(170,130),(256,146),(342,130)],[.33,.66],80),group='amber')
    i.put(cloud(('cream','ice','fog','stone')),150,96,320,flip=True); i.put(cloud(('cream','ice','fog','stone')),370,96,300); return i
def leaves():
    i=Icon('three-leaves',focus=(256,250)); i.put(leaf(('lime','leaf','emerald','moss')),130,310,370,-56); i.put(leaf(('leaf','emerald','moss','moss')),382,310,370,56); i.put(leaf(('straw','lime','leaf','emerald')),256,190,390,4)
    i.add(circ(256,410,38),['cream','gold'],[bow((210,430),(300,400),.15)],group='gold')
    for x,y,s in((60,120,90),(450,110,100)): i.put(spark(),x,y,s,cuts=False)
    i.put(drop(('cream','aqua','sky','azure')),330,470,74,-20,cuts=False); return i
def talk():
    i=Icon('conversation',focus=(256,110))
    i.put(profile(('peach','peach','tan'),('amber','copper'),'emerald'),122,346,320); i.put(profile(('bronze','bronze','cocoa'),('umber','cocoa'),'ruby'),390,346,320,flip=True)
    p=[(238,330),(200,270),(150,230),(150,160)]; i.add(tube(p,[8,34,46,40]),['cream','straw','gold'],across(p,[.4,.7],80),group='gold'); p=[(276,330),(312,270),(362,230),(362,160)]; i.add(tube(p,[8,34,46,40]),['ice','sky','azure'],across(p,[.4,.7],80),group='azure')
    i.add(S([(40,60,1),(256,84),(472,60,1),(472,176,1),(256,200),(40,176,1)]),['cream','paper','straw','cream'],[bow((180,40),(180,220)),bow((332,40),(332,220))],group='cream')
    for x in(40,472): i.add(tube([(x,40),(x,196)],54),['straw','gold','amber'],[L((x-40,90),(x+40,90)),L((x-40,146),(x+40,146))],group='gold')
    for x,c in((116,'#7a3f2c'),(256,'#2744c0'),(396,'#7a3f2c')): i.mark(tube([(x-36,130),(x-14,108),(x+4,146),(x+36,122)],[8,13,13,8]),c)
    i.put(spark(),256,262,96,cuts=False); return i
def stargate():
    i=Icon('star-gate',focus=(256,220)); c=(256,226)
    i.add(Polygon([(60,508),(100,430),(412,430),(452,508)]),['fog','stone','rock'],[L((40,468),(480,468)),L((190,420),(170,520)),L((322,420),(342,520))],group='stone')
    i.add(circ(*c,226),['fog','stone','rock','stone','rock','slate','storm','rock'],rays(*c,range(0,360,40)),group='stone'); i.put(portal(('cream','sky','violet','purple','indigo'),None),*c,322)
    i.add(star(*c,134,40),['cream','straw','gold','amber'],rays(*c,range(0,360,90)),group='gold')
    for k,a in enumerate((-90,-30,30,150,210)): x,y=c[0]+193*cos(a),c[1]+193*sin(a); i.add(tilt(box(x-22,y-22,x+22,y+22),45+a,(x,y)),('ruby','aqua','gold','aqua','gold')[k],group='aqua')
    return i
def amulet():
    i=Icon('b',focus=(230,280)); i.put(chain([(200,150),(110,120),(90,50),(140,4)],74,('straw','amber')),130,80,170); i.put(chain([(200,150),(110,120),(90,50),(140,4)],74,('straw','amber')),382,80,170,flip=True)
    i.add(star(256,316,206,140,8),['straw','gold','amber','gold','amber','brown'],rays(256,316,range(0,360,45)),group='gold'); i.put(portal(('cream','aqua','azure','cobalt','indigo'),None),256,316,250)
    i.put(gem(('cream','pink','rose','ruby','ruby','wine')),256,130,96); return i
def good_evil():
    i=Icon('surrounded-eye',focus=(200,260)); i.put(wing(('cream','cream','ice','straw')),130,210,280,8)
    B=P("M290 330C300 230 330 130 372 40C420 70 480 130 508 220C480 210 460 220 446 244C424 234 404 244 392 272C370 268 350 290 340 330Z"); i.add(B,['rose','ruby','ruby','wine'],[bow((372,40),(330,340),.05),bow((372,30),(392,280),-.05),bow((372,30),(450,250),-.08)],group='ruby')
    i.put(eye(('gold','amber'),'slit',('violet','purple'),'cream'),256,340,440)
    i.p=[(q,(({'violet':'straw','purple':'gold'}.get(c,c)) if q.centroid.x<250 else ({'violet':'ruby','purple':'wine','cream':'straw'}.get(c,c))),('gold' if q.centroid.x<250 else 'ruby') if c in('violet','purple') else g) for p,c,g in i.p for q in (cutby(p,[L((256,0),(256,512))]) if c in('violet','purple') else [p])]
    i.add(el(170,56,74,24).difference(el(170,56,46,8)),'gold',group='gold')
    for x,s in((330,-1),(396,1)): i.add(tube([(x,480),(x+s*6,500)],3),'ruby') if 0 else None
    return i
def detect_magic():
    i=Icon('own-detect-magic',focus=(256,280)); c=(256,330)
    for a,l,col in((-160,1,('pink','magenta')),(-137,.97,('lilac','violet')),(-113,1,('aqua','teal')),(-90,1,('straw','gold')),(-67,1,('lime','leaf')),(-43,.97,('sky','azure')),(-20,1,('rose','ruby'))):
        q=[(c[0]+r*cos(a),c[1]+r*sin(a)*.98) for r in(150,250,316*l)]; i.add(tube(q,[34,62,3]),list(col)[::-1],across(q,[.55],90,.15),group=col[1])
    i.put(eye(('ice','lilac','violet'),'round',('lilac','violet','purple'),'cream'),*c,480); i.add(star(*c,78,24),['cream','straw','gold','amber'],rays(*c,[-90,0,90,180]),group='gold'); return i
def thoughts():
    i=Icon('brainstorm',focus=(200,150)); i.put(profile(('tan','tan','bronze'),mind='pink',cloth='violet'),196,290,430)
    i.p=[(p,{'purple':'magenta'}.get(c,c) if p.centroid.y<300 else c,g) for p,c,g in i.p]
    for k,(r,w) in enumerate(((190,30),(256,38),(322,44))):
        p=[(190+r*cos(a),200+r*sin(a)*.95) for a in(-62,-38,-12,8)]; i.add(tube(p,[24,w,w,24]),[['cream','pink'],['pink','magenta'],['lilac','violet']][k],across(p,[.5],80),group=['pink','magenta','violet'][k])
    i.add(star(196,176,74,26),['cream','straw','gold'],rays(196,176,[-90,0,90,180]),group='gold'); spk(i,(60,50,90)); return i
def priestess():
    i=Icon('tarot-02-the-high-priestess',focus=(256,200))
    for x0,cs in((14,['cream','ice','fog']),(410,['violet','purple','indigo'])):
        i.add(box(x0+10,100,x0+78,508),cs,[L((x0-9,230),(x0+99,230)),L((x0-9,370),(x0+99,370))],group=cs[1]); i.add(box(x0-8,60,x0+96,106),['straw','gold'],[L((x0+44,40),(x0+44,120))],group='gold')
    b=bust(('tan','bronze'),('azure','sky'),('ice','cream','azure','cobalt'),eyes=True); i.put(b,256,320,390)
    i.add(tube([(166,206),(256,176),(346,206)],36),['straw','gold','amber'],across([(166,206),(256,176),(346,206)],[.33,.66],60),group='gold')
    i.add(circ(256,84,80).difference(circ(256,56,66)),['straw','gold','amber'],rays(256,56,[50,90,130]),group='gold'); i.add(circ(256,70,38),'cream',group='cream')
    i.add(unary_union([cap(256,430,256,500,22),cap(228,456,284,456,22)]),'gold',group='gold'); return i
def find_path():
    i=Icon('own-find-the-path',focus=(290,110))
    i.add(Polygon([(20,330),(130,160),(200,250),(290,140),(380,250),(420,200),(500,330)]),['lilac','violet','azure','purple','purple'],[L((130,140),(150,350)),L((290,130),(270,350)),L((200,250),(190,350)),L((420,190),(400,350))],group='violet')
    for q in(Polygon([(130,160),(98,210),(130,226),(166,206)]),Polygon([(290,140),(248,192),(290,212),(334,192)])): i.add(q,'cream',group='cream')
    i.add(S([(6,500,1),(10,340),(110,290),(256,310),(400,284),(504,340),(506,500,1)]),['lime','leaf','emerald','emerald','moss'],[line((0,400),(140,370),(260,400)),line((250,360),(400,350),(520,400)),line((140,280),(130,370),(110,510)),line((400,270),(400,350),(440,510))],group='emerald')
    p=[(210,508),(330,450),(170,384),(300,330),(250,290)]; i.add(tube(p,[130,84,56,32,14]),['straw','gold','gold','amber'],across(p,[.2,.42,.64],140,.1),group='gold')
    i.put(star5(),290,76,150); spk(i,(80,90,80),(450,100,90)); return i
def wtrap():
    i=auto('wolf-trap',['cream','ice','steel','slate'],['ice','steel','slate','storm'],part={2:['gold','amber'],3:'gold',4:'amber',5:'brown'},hole=None,focus=(200,150),bold=9,panes=14)
    i.behind(S([(60,300),(90,240),(256,224),(430,240),(456,300),(400,360),(256,384),(110,360)]),['brown','umber','cocoa'],rays(256,300,[-160,-90,-20,45,135]),group='brown')
    i.add(tube([(248,400),(330,450),(440,440),(500,480)],[30,28,28,28]),['steel','slate','storm'],across([(248,400),(330,450),(440,440),(500,480)],[.2,.4,.6,.8],50),group='steel'); return i
def third_eye():
    i=Icon('third-eye',focus=(256,130)); i.put(burst(256,190,60,256,('straw','gold','amber'),16,.95),256,200,500)
    i.put(bust(('bronze','bronze'),('cocoa','umber'),('straw','gold','amber'),eyes=False),256,300,410); f=(256,142)
    for x in(206,298): i.mark(tube([(x-22,252),(x,266),(x+22,252)],[8,13,8]))
    i.mark(tube([(230,334),(254,342),(280,332)],[6,11,6])); i.put(eye(('aqua','azure'),'round',('cream','straw','gold'),'cream'),254,158,196,cuts=False); return i
def compass():
    i=Icon('compass',focus=(200,190)); c=(256,286)
    i.add(circ(256,38,36).difference(circ(256,38,16)),'gold',group='gold'); i.add(box(232,62,280,92),'amber',group='gold')
    i.add(circ(*c,220),['straw','gold','amber','gold','amber','brown'],rays(*c,range(20,380,45)),group='gold'); i.add(circ(*c,168),['cream','cream','ice','ice','fog'],rays(*c,range(45,405,90)),group='cream')
    i.add(tilt(star(*c,120,40),45,c),['sky','azure','cobalt'],group='azure'); i.add(star(*c,158,40),['sky','azure','cobalt','azure'],rays(*c,[0,90,180,270]),group='azure')
    n=lambda s:tilt(Polygon([(c[0]-34,c[1]),(c[0],c[1]-s*178),(c[0]+34,c[1])]),32,c); i.add(n(1),['rose','ruby'],[tilt(L((c[0],c[1]+5),(c[0],0)),32,c)],group='ruby'); i.add(n(-1),['steel','slate'],[tilt(L((c[0],c[1]-5),(c[0],600)),32,c)],group='slate'); i.add(circ(*c,30),'gold',group='gold'); return i
def hunters_mark():
    i=Icon('own-hunters-mark',focus=(230,280)); c=(226,286)
    i.add(circ(*c,204).difference(circ(*c,146)),['lime','leaf','emerald','leaf','emerald','moss'],rays(*c,range(0,360,45)),group='leaf'); i.add(circ(*c,146),['wine','purple','indigo','wine'],rays(*c,range(0,360,60)),group='purple')
    for a in(0,90,180,270): i.add(tilt(Polygon([(c[0]-34,c[1]-224),(c[0]+34,c[1]-224),(c[0],c[1]-92)]),a+45,c),['straw','gold'],[tilt(L((c[0],c[1]-240),(c[0],c[1]-60)),a+45,c)],group='gold')
    i.add(circ(*c,76),['rose','ruby','ruby','wine'],rays(*c,[30,120,210,300]),group='ruby'); i.add(circ(*c,30),'cream',group='cream')
    i.put(arrow(feather=('lime','leaf')),350,162,400,225,cuts=False); return i
def magnifier():
    i=Icon('magnifying-glass',focus=(190,150)); p=[(320,320),(480,480)]; i.add(tube(p,[56,76]),['wood','brown','cocoa'],across(p,[.4,.7],110),group='wood'); i.add(tube([(306,306),(350,350)],66),['gold','amber'],across([(306,306),(350,350)],[.5],110),group='gold')
    c=(200,200); i.add(circ(*c,194),['straw','gold','amber','gold','amber','brown'],rays(*c,range(20,380,45)),group='gold'); i.add(circ(*c,148),['ice','sky','azure','cobalt','azure'],[bow((40,250),(370,130),.12),bow((90,60),(300,360),.12)],group='sky')
    i.put(gem(('cream','pink','rose','ruby','ruby','wine')),204,214,176); i.add(S([(84,190),(100,122),(150,82),(166,100),(124,140),(106,196)]),'cream',group='cream'); return i
def books():
    i=Icon('book-pile',focus=(180,140))
    for x,y,w,h,cs,gd in((30,400,440,96,('sky','azure','cobalt'),'gold'),(76,300,400,96,('rose','ruby','wine'),'gold'),(40,204,390,92,('leaf','emerald','moss'),'gold')):
        i.add(S([(x+20,y,1),(x+w,y,1),(x+w,y+h,1),(x+20,y+h,1),(x,y+h/2)]),list(cs),[L((x+w*.62,y-9),(x+w*.62,y+h+9))],group=cs[1]); i.add(S([(x+w*.36,y+20,1),(x+w+4,y+20,1),(x+w-12,y+h/2),(x+w+4,y+h-20,1),(x+w*.36,y+h-20,1),(x+w*.33,y+h/2)]),['cream','straw'],[L((x+w*.7,y),(x+w*.7,y+h))],group='cream')
        for t in(.1,.24): i.add(box(x+w*t,y,x+w*t+26,y+h),gd,group='gold')
    i.add(P("M306 214L306 330L326 306L346 330L346 214Z"),'ruby',group='ruby')
    i.add(el(150,196,76,20),['gold','amber'],[L((150,160),(150,230))],group='gold'); i.add(S([(116,190,1),(120,96),(150,86),(180,96),(184,190,1)]),['cream','straw'],[bow((100,150),(200,140),.1)],group='cream'); i.put(flamelet(),152,26,150)
    i.put(scroll(seal=None,lines=False),316,150,150,68,cuts=False); return i
def pawp():
    i=Icon('paw-print',focus=(200,240)); i.put(leaf(),84,420,220,-120); i.put(leaf(('leaf','emerald','moss','moss')),428,420,220,120); i.put(paw(),256,250,470); 
    i.put(heart(('pink','rose','ruby','ruby','wine'),False),256,360,120); return i
def tracks():
    i=Icon('deer-track',focus=(400,90))
    def hoof(x,y,s,r,cs):
        a=Part()
        for m in(0,1):
            f=mirror if m else (lambda g:g); a.add(f(S([(226,30,1),(160,110),(128,240),(150,366),(200,384),(232,330)])),[cs[m],cs[m+1]],[f(L((120,230),(260,250)))],group=cs[1]); a.add(f(el(186,448,36,46)),cs[2],group=cs[1])
        i.put(a,x,y,s,r,cuts=True)
    i.add(S([(20,330),(90,200),(200,90),(340,20),(470,60),(496,190),(430,320),(300,440),(150,500),(40,450)]),['straw','lime','leaf','leaf','emerald','emerald','moss'],[line((10,180),(230,240),(340,500)),line((180,40),(290,190),(520,300)),line((400,0),(360,120),(230,240)),line((230,240),(170,340),(20,400))],group='leaf')
    hoof(160,350,270,30,('cream','amber','copper')); hoof(356,160,270,38,('cream','gold','amber')); return i
def key(cs=('cream','straw','gold','amber')):
    a=Part(); a.add(tube([(256,190),(256,480)],[40,40]),list(cs[1:]),[L((200,300),(300,300)),L((200,400),(300,400))],group='gold'); a.add(box(268,400,348,436),cs[2],group='gold'); a.add(box(268,452,330,488),cs[3],group='gold')
    a.add(circ(256,110,104).difference(circ(256,110,52)),list(cs),rays(256,110,[-45,45,135,225]),group='gold'); return a
def dowsing():
    i=Icon('radar-sweep',focus=(330,330)); c=(350,356)
    i.add(circ(*c,190),['sky','azure','cobalt','azure','cobalt'],rays(*c,range(10,370,45)),group='azure'); i.add(circ(*c,138),['ice','aqua','teal','aqua'],rays(*c,range(32,392,45)),group='aqua')
    i.put(key(),*c,300,-40)
    q=[(280,280),(180,180)]; i.add(tube([(180,180),(110,150),(40,170)],[54,42,30]),['brown','umber'],across([(180,180),(110,150),(40,170)],[.5],80),group='wood'); i.add(tube([(180,180),(150,110),(176,30)],[54,42,30]),['wood','brown'],across([(180,180),(150,110),(176,30)],[.5],80),group='wood'); i.add(tube(q,[56,44]),['wood','brown'],across(q,[.5],80),group='wood')
    i.put(leaf(),84,84,150,-40); spk(i,(290,90,90),(80,300,90)); return i
def enemy_wand():
    i=Icon('b',focus=(330,170)); c=(340,170)
    i.put(wand(),170,344,420,45)
    for r,w,cs in((130,34,['pink','rose']),(196,42,['rose','ruby'])):
        for a0 in(-135,-45,45): p=[(c[0]+r*cos(a0+a),c[1]+r*sin(a0+a)) for a in(-30,-10,10,30)]; i.add(tube(p,[6,w,w,6]),cs,across(p,[.5],80),group='ruby')
    i.put(eye(('flame','ruby'),'slit',('straw','gold','amber'),'cream'),*c,210); return i
def ball(cs,sw):
    i=Icon('crystal-ball',focus=(190,140)); c=(256,210)
    i.add(S([(96,504,1),(120,440),(190,400),(322,400),(392,440),(416,504,1)]),['straw','gold','amber','brown'],[L((60,458),(460,458)),L((200,380),(180,520)),L((312,380),(332,520))],group='gold')
    i.add(circ(*c,204),cs,rays(*c,range(20,380,45)),group=cs[3])
    for k in range(3):
        q=[(c[0]+r*cos(a+120*k),c[1]+r*sin(a+120*k)) for r,a in((40,0),(90,60),(130,120),(168,170))]; i.add(tube(q,[34,62,50,5]),sw,across(q,[.36,.7],100,.12),group=sw[1])
    for m in(0,1): g=tube([(150,440),(84,380),(60,310),(76,270)],[60,48,34,8]); i.add(mirror(g) if m else g,['gold','amber'][m],group='gold')
    return i
def crystal():
    i=ball(['ice','lilac','violet','purple','indigo','purple'],['cream','pink','magenta']); i.put(eye(('aqua','azure'),'slit',None,'cream'),256,214,290,cuts=False); i.add(S([(104,170),(124,110),(172,66),(190,84),(146,130),(128,176)]),'cream',group='cream'); return i
def orb():
    i=Icon('b',focus=(200,170)); c=(256,256); R=lambda t:tilt(el(*c,250,86).difference(el(*c,212,54)),t,c); C=rays(*c,[-160,-120,-60,-10,30,70,120,160])
    i.add(R(-32),['straw','gold','amber','amber','brown'],C,group='gold'); i.add(circ(*c,168),['cream','aqua','sky','azure','cobalt','cobalt'],[bow((80,200),(430,300),.16),bow((250,80),(230,440),-.14),bow((90,340),(400,140),.1)],group='azure')
    i.add(R(-32).intersection(tilt(box(-80,256,600,560),-32,c)),['straw','gold','amber','amber'],C,group='gold'); i.add(star(236,214,80,24),['cream','straw'],rays(236,214,[-90,0,90,180]),group='gold'); spk(i,(80,90,90),(440,430,80)); return i
ICONS={'mounted-knight':steed,'mounted-knight~bridle':steed_bridle,'own-flaming-sphere':flaming_sphere,'concentric-crescents':floating_disk,'fog':fog,'heaven-gate':gate,'grease-trap':grease,'templar-shield':templar,'hot-meal':feast,
 'smoke-bomb':incendiary,'fly':plague,'fly~ebony':ebony_fly,'snatch':snatch,'hand':mage_hand,'castle':mansion,'maze':maze,'teleport':teleport,'griffin-symbol':griffin,
 'griffin-symbol~bronze':lambda:griffin(('straw','amber','copper','leather','brown'),('aqua','teal','petrol'))}
ICONS.update({'star-cycle':plane_shift,'fire-bowl':fire_bowl,'fire-bowl~hand':hand_flame,'locked-chest':chest,'snowing':sleet,'own-spirit-guardians':spirits,'bad-breath':stink,'heavy-lightning':storm_v,'magic-portal':tele_circle,
 'tree-roots':via_plants,'tree-door':tree_door,'invisible-face':vanish,'invisible-face~servant':servant,'own-wall-of-thorns':thorns,'magic-lamp':lamp,'magic-lamp~plain':lamp_plain,'return-arrow':recall})
ICONS.update({'all-seeing-eye':arcane_eye,'rune-stone':rune_stone,'eyeball':eyeball,'eyeball~dark':dark_eye,'hand-of-god':god_hand,'three-leaves':leaves,'conversation':talk,'star-gate':stargate,'star-gate~amulet':amulet,'surrounded-eye':good_evil,
 'own-detect-magic':detect_magic,'brainstorm':thoughts,'tarot-02-the-high-priestess':priestess,'own-find-the-path':find_path,'wolf-trap':wtrap,'third-eye':third_eye,'compass':compass,'own-hunters-mark':hunters_mark,'magnifying-glass':magnifier,
 'book-pile':books,'paw-print':pawp,'deer-track':tracks,'radar-sweep':dowsing,'radar-sweep~wand':enemy_wand,'crystal-ball':crystal,'crystal-ball~orb':orb})
USE={'trait.darkvision':'eyeball~dark','item.amulet-of-the-planes':'star-gate~amulet','item.wand-of-enemy-detection':'radar-sweep~wand','gear.orb':'crystal-ball~orb','spell.produce-flame':'fire-bowl~hand','spell.unseen-servant':'invisible-face~servant','gear.lamp':'magic-lamp~plain','gear.bit-and-bridle':'mounted-knight~bridle','item.figurine-of-wondrous-power-ebony-fly':'fly~ebony','item.figurine-of-wondrous-power-bronze-griffon':'griffin-symbol~bronze'}
