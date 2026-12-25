"""glass artist 06: spells of change, movement and the barbarian"""
from glass import *
from parts import *
# ============================================================ my own helpers
def ln(*p): return LineString(p)
def person(i,pose,x,y,size,rot=0,flip=False,**kw):
    """puts a figure and returns a function: own point of the figure -> point in the icon"""
    p=figure(pose,**kw); x0,y0,x1,y1=p.bounds(); k=size/max(x1-x0,y1-y0); cx,cy=(x0+x1)/2,(y0+y1)/2; i.put(p,x,y,size,rot,flip)
    def T(q):
        a,b=(q[0]-cx)*k*(-1 if flip else 1),(q[1]-cy)*k; r=math.radians(rot); return (x+a*math.cos(r)-b*math.sin(r),y+a*math.sin(r)+b*math.cos(r))
    return T
def plume(i,pts,wl,wr,cl,cr,n=6,notch=(),shaft='gold',sw=(16,9),group=('ice','sky')):
    """feather along pts (quill end first)"""
    l=LineString(curve(pts,n=16)); L_=l.length
    def at(t,o):
        a,b=l.interpolate(max(0,t-.01),True),l.interpolate(min(1,t+.01),True); d=math.hypot(b.x-a.x,b.y-a.y); c=l.interpolate(t,True); return (c.x+(b.y-a.y)/d*o,c.y-(b.x-a.x)/d*o)
    prof=lambda t:max(0,math.sin(math.pi*min(1,max(0,(t-.2)/.8))**.75))**.62
    for s,w,c,g in((-1,wl,cl,group[0]),(1,wr,cr,group[1])):
        T=[.2+.8*j/40 for j in range(41)]; e=[at(t,s*w*prof(t)) for t in T]; q=Polygon([at(t,0) for t in T]+e[::-1]).buffer(0)
        for t in notch: q=q.difference(Polygon([at(t-.1,s*w*.32),at(t,s*w*1.5),at(t+.05,s*w*1.5)]))
        q=max(polys(q),key=lambda z:z.area)
        i.add(q,c,[ln(at(t,-s*4),at(min(1,t+.05),s*w*.5),at(min(1,t+.13),s*w*1.3)) for t in [.2+.8*(j+.6)/(n+1) for j in range(1,n)]],group=g)
    i.add(tube(pts,[sw[0]]*(len(pts)-1)+[sw[1]]),shaft,group='gold')
def swirl(x,y,r0,r1,a0,a1,w,n=12):
    """points of a spiral, for tube()"""
    return [(x+(r0+(r1-r0)*k/n)*math.cos(math.radians(a0+(a1-a0)*k/n)),y+(r0+(r1-r0)*k/n)*math.sin(math.radians(a0+(a1-a0)*k/n))) for k in range(n+1)]
def ring_(x,y,rx,ry,w,rot=0): return AF.rotate(circ(x,y,rx,ry).difference(circ(x,y,rx-w,ry-w)),rot,origin=(x,y))
# ============================================================ 1-15
def feather():
    i=Icon(focus=(330,120)); plume(i,[(58,486),(120,372),(236,232),(440,40)],84,118,['ice','cream','sky','ice'],['cream','ice','sky','azure'],7,(.42,.66),sw=(22,10))
    for p,w in(([(300,450),(380,440),(430,386),(400,340),(360,366)],[6,24,26,20,8]),([(60,250),(70,170),(130,130),(160,170)],[6,22,22,8])): i.add(tube(p,w),['aqua','teal'],across(p,[.5],70),group='aqua')
    return i
def stone_block():
    i=Icon(focus=(190,120))
    A,B,C_,D,E,F,G=(256,24),(476,120),(476,372),(256,490),(36,372),(36,120),(256,226)
    i.add(S([(*A,1),(*B,1),(*G,1),(*F,1)]),['cream','fog','cream','fog'],[line((140,60),(230,130),(380,190)),line((380,60),(230,130),(130,180))],group='fog')
    i.add(S([(*F,1),(*G,1),(*D,1),(36,372,1)]),['fog','stone','stone','rock'],[ln((30,250),(262,370)),ln((160,170),(150,310)),ln((100,280),(96,430))],group='stone')
    i.add(S([(*G,1),(*B,1),(476,372,1),(*D,1)]),['rock','storm','rock','storm'],[ln((250,370),(480,250)),ln((340,180),(346,325)),ln((410,280),(416,420))],group='rock')
    c=[(300,190),(330,250),(296,300),(350,350),(330,420),(372,470)]
    i.add(tube([(210,108),(262,150),(256,226),(292,286),(262,346),(300,400)],[12,26,30,28,24,6]),['cream','straw','gold','amber'],across([(210,108),(262,150),(256,226),(292,286),(262,346),(300,400)],[.3,.55,.78],70),group='gold')
    return i
def flesh_stone():
    """flesh to stone: the hand is turning to stone from the wrist up"""
    i=Icon(focus=(300,90)); q=Icon(); q.put(hand(skin=('peach','peach','tan'),cuff=None),256,250,480); W=unary_union([p for p,_,_ in q.p]).buffer(.5).buffer(-.5)
    edge=S([(0,250,1),(120,300),(170,220),(215,300),(250,190),(300,290),(345,200),(400,310),(512,240,1),(512,520,1),(0,520,1)],4)
    i.p=[(d,c,g) for p,c,g in q.p for d in polys(p.difference(edge)) if d.area>120]; st=['fog','stone','stone','rock','rock','storm']
    for p,c,g in q.p:
        for d in polys(p.intersection(edge)):
            if d.area>120: i.p.append((d,'x','stone'))
    ds_=sorted([p for p,c,_ in i.p if c=='x'],key=lambda p:p.centroid.x+p.centroid.y*.4); i.p=[x for x in i.p if x[1]!='x']+[(p,st[min(5,k*6//len(ds_))],'stone') for k,p in enumerate(ds_)]
    i.mark(tube([(230,350),(256,390),(236,420),(262,470)],[4,11,9,4])); i.mark(tube([(330,340),(312,380),(334,410)],[4,10,4]))
    for x,y,r in((60,130,17),(120,56,12),(452,120,14)): pass
    return i
def feathered_wing():
    i=Icon(focus=(256,150)); i.put(wing(cols=('cream','ice','aqua','sky')),140,250,330,8); i.put(wing(cols=('cream','ice','sky','azure')),372,250,330,-8,flip=True)
    i.add(S([(256,150,1),(300,300),(256,470,1),(212,300)]),['gold','amber'],[ln((256,100),(256,500))],group='gold'); i.add(S([(256,216,1),(284,290),(256,370,1),(228,290)]),['cream'],group='cream'); return i
def flying_potion():
    i=Icon(focus=(256,220)); i.put(wing(),112,190,250,14); i.put(wing(),400,190,250,-14,flip=True); i.put(potion(liquid=('cream','aqua','sky','azure'),glass=('ice','fog','steel')),256,270,440); return i
def fluffy_cloud():
    """gaseous form: from the waist down the person is already mist"""
    i=Icon(focus=(230,110)); T=person(i,'strike',262,196,390,tunic=('rose','ruby','wine'),legs=('fog','steel'),skin=('peach','tan'),hair=('umber','brown'),boots='fog',belt=None)
    hx_,hy=T(POSES['strike'][2]); i.p=[(d,c,k) for z,c,k in i.p for d in polys(z.difference(box(0,hy+10,512,512))) if d.area>150]
    x=hx_
    g=unary_union([circ(x-4,hy+26,58),circ(x-66,hy+62,56),circ(x+66,hy+58,54),circ(x,hy+110,84),circ(x-150,hy+130,60),circ(x+142,hy+124,64),circ(x-70,hy+150,62),circ(x+70,hy+150,64)]).buffer(10).buffer(-10)
    i.add(g,['cream','cream','fog','ice','aqua','steel','sky'],[line((x-130,hy+20),(x-60,hy+90),(x+20,hy+50),(x+60,hy-10)),line((x-230,hy+80),(x-130,hy+130),(x-60,hy+90)),line((x-60,hy+90),(x-20,hy+160),(x-40,hy+240)),line((x+20,hy+50),(x+80,hy+110),(x+230,hy+70)),line((x+80,hy+110),(x+60,hy+170),(x+90,hy+240))],group='fog')
    for a,b,r in((x-186,hy+20,26),(x+190,hy+6,28),(x+158,hy-56,17)): i.add(circ(a,b,r),'ice',group='fog')
    return i
def ant():
    i=Icon(focus=(230,150)); R=lambda g:AF.rotate(g,38,origin=(256,256))
    for m in(0,1):
        f=(lambda g:R(mirror(g))) if m else R
        for k,(p,w) in enumerate((([(270,210),(350,170),(388,70),(420,24)],[26,24,18,10]),([(276,240),(390,220),(452,300),(476,370)],[28,26,20,10]),([(270,270),(370,310),(400,430),(440,500)],[30,28,22,10]))): i.add(f(tube(p,w)),['copper','leather','umber'],[f(l) for l in across(p,[.38,.72],60)],group='leather')
        i.add(f(tube([(272,70),(310,20),(356,-14)],[16,14,9])),'copper',group='leather'); i.add(f(tube([(272,46),(290,4),(262,-24)],[30,22,6])),'cream',group='cream')
    i.add(R(S([(256,270),(330,330),(340,430),(256,540,1),(172,430),(182,330)])),['gold','amber','flame','ruby','wine'],[R(bow((160,350),(352,350),.12)),R(bow((160,410),(352,410),.12)),R(bow((180,470),(332,470),.12))],group='flame')
    i.add(R(circ(256,226,44,62)),['amber','flame'],[R(ln((190,226),(320,226)))],group='flame'); i.add(R(S([(256,30),(312,60),(318,120),(256,176),(194,120),(200,60)])),['amber','flame','ruby'],[R(ln((256,0),(256,200)))],group='flame')
    for x in(212,300): i.add(R(circ(x,92,20,26)),'straw',group='cream')
    return i
def snake_tongue():
    """glibness: a smiling mouth with a snake's tongue"""
    i=Icon(focus=(256,190))
    O=S([(16,130,1),(130,70),(206,44),(256,72),(306,44),(382,70),(496,130,1),(430,250),(330,316),(256,326),(182,316),(82,250)]); I=S([(76,142,1),(190,118),(256,130),(322,118),(436,142,1),(366,222),(256,262),(146,222)])
    i.add(O,['pink','rose','ruby','ruby','wine'],[ln((256,30),(256,140)),ln((130,40),(170,140)),ln((382,40),(342,140)),ln((60,250),(150,205)),ln((452,250),(362,205)),ln((190,340),(206,240)),ln((322,340),(306,240))],group='ruby')
    i.add(I,'night',group='night'); i.add(S([(96,142,1),(190,122),(256,134),(322,122),(416,142,1),(340,176),(256,184),(172,176)]),'cream',[ln((206,100),(210,200)),ln((256,100),(256,200)),ln((306,100),(302,200))],group='cream')
    p=[(256,214),(266,290),(230,360),(256,410)]
    T=unary_union([tube(p,[96,84,62,48]),tube([(256,404),(170,450),(96,410)],[50,36,6]),tube([(256,404),(350,456),(420,400)],[50,36,6])]).buffer(5).buffer(-5)
    i.add(T,['lime','leaf','leaf','emerald'],[bow((180,284),(340,284),.1),bow((170,350),(320,350),.1),line((190,400),(256,396),(320,400)),ln((256,396),(262,470))],group='leaf')
    return i
def berry(i,x,y,r,c,d):
    i.add(circ(x,y,r),[c,d],[bow((x-r*1.3,y+r*.5),(x+r*1.3,y-r*.1),.18)],group=c); i.add(circ(x-r*.32,y-r*.36,r*.27),'cream',group=c)
def berries_bowl():
    i=Icon(focus=(220,130))
    i.put(leaf(),96,150,170,-50); i.put(leaf(),420,140,170,48); i.put(leaf(),300,60,150,14)
    for a in((150,196,54,'ruby','wine'),(366,200,54,'violet','purple'),(212,110,52,'rose','ruby'),(316,116,54,'magenta','purple'),(256,196,60,'rose','ruby'),(90,244,42,'violet','purple'),(424,246,42,'ruby','wine')): berry(i,*a)
    i.add(S([(20,262,1),(140,276),(256,280),(372,276),(492,262,1),(456,380),(356,462),(340,490,1),(172,490,1),(156,462),(56,380)]),['straw','wood','leather','leather','brown','umber'],[line((160,240),(170,380),(200,500)),line((340,240),(340,380),(312,500)),line((30,350),(150,376),(256,382),(362,376),(482,350))],group='leather')
    i.add(tube([(24,266),(140,284),(256,290),(372,284),(488,266)],36),['gold','copper','amber'],across([(24,266),(140,284),(256,290),(372,284),(488,266)],[.25,.5,.75],80),group='copper')
    i.put(spark(),256,392,110,cuts=False); return i
def sprint():
    i=Icon(focus=(330,120))
    for p,w in(([(270,150),(150,130),(6,170)],[60,50,4]),([(250,240),(120,240),(-20,290)],[74,60,4]),([(240,330),(130,350),(10,420)],[60,46,4])): i.add(tube(p,w),['cream','straw','gold','amber','flame'],across(p,[.3,.55,.78],110),group='gold')
    person(i,'run',310,256,440,tunic=('sky','azure','cobalt'),legs=('steel','slate'),skin=('tan','bronze'),hair=('umber','cocoa'),boots='leather',belt='gold'); i.put(bolt(),470,420,130,20); return i
def speed_potion():
    i=Icon(focus=(200,260)); 
    for y,l,w in((150,30,40),(260,0,56),(370,40,40)): p=[(200,y),(90,y+6),(l-40,y+30)]; i.add(tube(p,[w,w*.8,4]),['straw','gold','amber'],across(p,[.4,.7],90),group='gold')
    i.put(potion(liquid=('cream','straw','gold','amber'),cork='violet'),310,256,480,14); i.put(bolt(cols=('violet','purple')),300,350,150,14); return i
def melting_metal():
    """heat metal: the blade glows white hot and runs"""
    i=Icon(focus=(330,190))
    i.add(S([(150,480),(196,440),(262,452),(300,404),(350,440),(400,400),(440,436),(496,440),(506,480),(440,500),(380,492),(320,510),(250,496),(190,506)]),['cream','straw','gold','amber','flame','ruby'],[line((250,430),(262,470),(240,530)),line((330,400),(330,460),(350,530)),line((424,400),(410,460),(430,530)),line((290,478),(400,470),(520,474))],group='amber')
    i.put(flamelet(('ruby','amber','cream')),92,190,190,-8); i.put(flamelet(('ruby','amber','cream')),232,84,170,6)
    s=sword(blade=('cream','straw','gold','amber','flame'),hilt=('steel','slate'),grip='brown'); i.put(s,256,232,600,45)
    for x,y,h in((292,262,120),(366,192,150),(436,128,80)):
        i.add(tube([(x,y-14),(x+2,y+h*.55),(x,y+h)],[34,18,40]).union(circ(x,y+h,21)),['straw','amber','flame'],[L((x-40,y+h*.55),(x+40,y+h*.5))],group='amber')
    return i
def jump_across():
    i=Icon(focus=(220,130))
    for g,m in((S([(0,330,1),(130,322,1),(150,360),(120,410),(134,512,1),(0,512,1)]),0),(S([(512,300,1),(376,296,1),(356,340),(390,400),(368,512,1),(512,512,1)]),1)):
        i.add(g,['copper','leather','brown','umber'],[ln((-10,420),(200,400)),ln((60,400),(80,520)),ln((330,390),(520,380)),ln((440,380),(430,520))],group='leather')
        x0,x1,y=(0,146,330) if not m else (360,512,302); i.add(S([(x0,y-26),(x1,y-26),(x1+4,y+14),((x0+x1)/2+20,y+34),((x0+x1)/2-30,y+14),(x0,y+30)]),['lime','leaf','emerald'],[ln(((x0+x1)/2,0),((x0+x1)/2,500))],group='leaf')
    p=[(70,270),(140,130),(262,60)]; 
    i.add(tube([(30,290),(90,180),(190,150)],[4,40,56]),['gold','straw','amber'],across([(30,290),(90,180),(190,150)],[.4,.7],90),group='gold')
    person(i,'leap',262,170,350,rot=4,tunic=('leaf','emerald','moss'),legs=('leather','brown'),boots='umber',hair=('copper','brown')); return i
def padlock_open():
    i=Icon(focus=(256,340)); p=[(150,250),(140,130),(230,50),(330,90),(352,176)]
    i.add(tube([(140,270),(136,150),(216,56),(320,70),(364,150)],[52]*5),['cream','steel','ice','slate'],across([(140,270),(136,150),(216,56),(320,70),(364,150)],[.25,.5,.75],100),group='steel')
    i.add(S([(70,250,1),(442,250,1),(462,300),(450,440),(400,500,1),(112,500,1),(62,440),(50,300)]),['straw','gold','gold','amber','amber','brown'],rays(256,370,[-150,-110,-70,-30,20,60,120,160]),group='gold')
    i.add(circ(256,370,96),['violet','purple'],rays(256,370,[-90,-18,54,126,198]),group='violet'); i.add(unary_union([circ(256,344,34),Polygon([(240,350),(272,350),(290,430),(222,430)])]).buffer(3),'cream',group='cream')
    i.put(spark(),440,86,150,12,cuts=False); i.put(spark(('ice',)),450,196,70,0,cuts=False); return i
def floating_crystal():
    i=Icon(focus=(230,170)); c=(256,256); O=ring_(256,276,236,92,30,-14)
    up=AF.rotate(box(-50,-200,600,276),-14,origin=(256,276)); i.add(O.intersection(up),['amber','gold','brown'],rays(256,276,[-160,-60,-20]),group='gold')
    i.put(shard(('cream','lilac','violet','violet','purple')),256,250,484,8)
    i.add(O.difference(up),['straw','gold','amber'],rays(256,276,[30,60,90,120,150]),group='gold')
    i.put(shard(),66,150,150,-20); i.put(shard(('cream','pink','magenta','magenta','purple')),440,110,120,18); i.add(circ(140,366,30),'cream',group='gold'); return i
def wingfoot():
    i=Icon(focus=(180,150)); i.put(wing(),140,190,400,4); i.put(boot(cols=('copper','leather','leather','brown')),330,300,400,-8); i.put(gem(('cream','rose','ruby','ruby','wine','wine')),316,146,74,-8,cuts=False); return i
def magic_weapon():
    i=Icon(focus=(300,190)); R=lambda g:AF.rotate(g,40,origin=(256,256))
    A=S([(256,-60,1),(300,30),(350,10,1),(336,90),(386,110,1),(346,180),(380,230,1),(330,290),(330,350,1),(182,350,1),(182,290),(132,240,1),(166,190),(126,130,1),(176,100),(162,20,1),(212,40)])
    i.add(R(A),['lilac','violet','violet','purple','purple','indigo'],[R(l) for l in rays(256,190,[-160,-125,-50,-15,20,160])],group='violet')
    i.put(sword(blade=('cream','ice','aqua','aqua','sky'),grip='purple'),244,270,590,40)
    i.put(spark(),90,120,140,0,cuts=False); i.put(spark(),430,380,110,0,cuts=False); return i
def stone_bust():
    """petrified: stone climbs over a living head"""
    i=Icon(focus=(330,110)); q=Icon(); q.put(bust(skin=('peach','tan'),hair=('leather','brown'),cloth=('rock',)*3,eyes=False),256,222,410); s=Icon(); s.put(bust(skin=('fog','stone'),hair=('stone','rock'),cloth=('fog','stone','rock'),eyes=False),256,222,410)
    E=S([(520,-20,1),(236,-20,1),(262,60),(248,130),(274,190),(252,262),(280,320),(262,372),(296,440),(520,440,1)],3)
    i.p=[(d,c,g) for p,c,g in q.p for d in polys(p.intersection(E)) if d.area>150]+[(d,c,'stone') for p,c,g in s.p for d in polys(p.difference(E)) if d.area>150]
    i.mark(S([(202,196),(226,184),(248,198),(226,208)]),'#4a5c94'); i.mark(S([(280,198),(302,184),(326,198),(302,210)]),'#1a1030'); i.mark(tube([(238,282),(262,276),(292,284)],[7,12,7]))
    i.mark(tube([(196,60),(180,100),(204,130),(190,160)],[4,11,9,4])); i.mark(tube([(200,250),(214,274),(206,310)],[4,10,4])); i.mark(tube([(330,350),(310,376),(330,400)],[4,11,4]))
    i.add(S([(96,424,1),(416,424,1),(400,462,1),(436,506,1),(76,506,1),(112,462,1)]),['fog','stone','rock','storm'],[ln((200,400),(196,520)),ln((320,400),(326,520)),ln((60,464),(460,464))],group='rock'); return i
# ============================================================ 16-35
def sewing_needle():
    """mending: needle and red thread close a tear"""
    i=Icon(focus=(330,150))
    i.add(S([(20,250,1),(120,214),(230,226),(330,210),(492,236,1),(478,340),(496,490,1),(360,476),(220,496),(96,480),(16,492,1),(34,370)]),['sky','azure','cobalt','azure','cobalt'],[line((120,190),(140,350),(110,510)),line((400,190),(380,350),(410,510)),line((0,410),(256,430),(512,400))],group='azure')
    i.add(S([(256,206,1),(286,250),(262,300),(290,350),(256,420,1),(238,350),(222,300),(240,250)]),'night',group='night')
    for y in(262,318,374): i.add(tube([(204,y+12),(256,y),(312,y-10)],22),'ruby',group='ruby')
    N=S([(150,346,1),(196,276),(420,30),(462,18),(476,50),(452,88),(220,300)]); E_=S([(404,76),(440,36),(454,46),(424,92)])
    p=[(430,66),(330,20),(200,40),(110,110),(60,60),(20,130)]
    i.add(tube(p,[20,22,24,24,20,8]),['rose','ruby','ruby','wine'],across(p,[.25,.5,.75],60),group='ruby')
    i.add(N.difference(E_),['cream','ice','steel','sky'],[ln((180,230),(260,300)),ln((260,150),(350,220)),ln((360,60),(420,130))],group='ice'); i.add(E_.buffer(-1),'ruby',group='ruby'); return i
def blowgun_needle():
    i=Icon(focus=(330,130))
    for x,y,c,d in((180,176,'ruby','rose'),(256,256,'gold','amber'),(332,336,'emerald','leaf')):
        q=Part(); q.add(Polygon([(256,-20),(236,130),(240,360),(272,360),(276,130)]),['cream','ice','steel'],[ln((200,120),(320,120)),ln((200,250),(320,250))],group='ice'); q.add(S([(256,310,1),(312,360),(330,450),(300,530,1),(256,500,1),(212,530,1),(182,450),(200,360)]),[d,c,c],[ln((256,300),(256,540)),line((226,300),(214,540)),line((286,300),(298,540))],group=c); q.add(tube([(228,350),(284,350)],26),'wood'); i.put(q,x,y,470,45)
    return i
def talk():
    """message: a whisper that travels from mouth to ear"""
    i=Icon(focus=(256,170))
    i.put(profile(skin=('peach','peach','tan'),hair=('umber','brown'),cloth='ruby'),122,330,330); i.put(profile(skin=('tan','tan','bronze'),hair=('cocoa','umber'),cloth='teal'),392,330,330,flip=True)
    p=[(236,330),(262,250),(190,150),(120,70),(250,20),(390,60),(410,130)]
    i.add(tube([(228,372),(256,300),(256,220),(196,140),(256,66),(330,110),(300,170)],[8,28,42,50,46,32,8]),['cream','straw','gold','amber','lilac','violet'][::1],across([(228,372),(256,300),(256,220),(196,140),(256,66),(330,110),(300,170)],[.2,.35,.5,.64,.8],100),group='gold')
    i.put(spark(('cream',)),110,70,110,8,cuts=False); i.put(spark(('ice',)),412,70,120,0,cuts=False); return i
def earth_spit():
    """move earth: a clod torn out of the ground"""
    i=Icon(focus=(200,110))
    i.add(S([(0,500,1),(10,420),(90,392,1),(150,440),(256,462),(360,440),(420,392,1),(500,420),(512,500,1)]),['leaf','emerald','moss'],[ln((130,360),(120,520)),ln((256,400),(256,520)),ln((390,360),(396,520))],group='emerald')
    i.add(S([(60,130,1),(256,170),(450,130,1),(430,230),(372,270),(340,350),(286,376),(262,430,1),(226,370),(170,340),(140,260),(80,226)]),['copper','leather','leather','brown','umber'],[line((30,220),(200,250),(330,240),(480,210)),line((180,130),(190,250),(230,390)),line((330,130),(320,240),(290,390)),line((130,330),(256,330),(380,320))],group='leather')
    for x,y,r in((130,206,22),(300,206,26),(236,296,22)): i.add(S([(x-r*1.3,y),(x-r*.3,y-r),(x+r*1.2,y-r*.4),(x+r,y+r*.8),(x-r*.6,y+r*.9)]),'fog',group='stone')
    i.add(S([(36,120),(110,60),(256,40),(400,60),(476,120),(450,162),(400,150),(376,196,1),(340,160),(300,186,1),(256,166),(200,196,1),(160,160),(120,186,1),(90,152),(56,160)]),['lime','lime','leaf','leaf','emerald'],[line((150,30),(140,110),(150,200)),line((256,20),(250,120),(256,190)),line((360,30),(372,110),(360,200))],group='leaf')
    for x,y,r in((60,320,30),(110,400,20),(440,320,32),(392,396,18)): i.add(S([(x-r*1.2,y+r*.2),(x-r*.4,y-r),(x+r,y-r*.7),(x+r*1.1,y+r*.6),(x,y+r)]),['copper','brown'],[ln((x-r*2,y+r*.4),(x+r*2,y-r*.3))] if r>25 else (),group='leather')
    for x,h in((180,70),(214,86),(330,74)): i.add(tube([(x,h),(x+6,h-50),(x+30,h-84)],[24,18,4]),'lime',group='leaf')
    return i
def broken_wall():
    """passwall: a glowing passage opens in solid stone"""
    i=Icon(focus=(256,300)); W=S([(24,60,1),(150,60,1),(156,24,1),(360,24,1),(366,60,1),(490,60,1),(490,490,1),(24,490,1)]); 
    A=S([(120,490,1),(120,280),(170,170),(256,132),(342,170),(392,280),(392,490,1)]); f=(256,310)
    cu=[ln((0,y),(512,y)) for y in(140,220,300,390)]+[ln((x,y0),(x,y1)) for x,y0,y1 in((256,20,140),(110,140,220),(400,140,220),(70,220,300),(440,220,300),(106,300,390),(408,300,390),(66,390,500),(446,390,500),(110,50,140),(390,50,140))]
    i.add(W,['fog','stone','stone','rock','storm','rock'],cu,order=lambda q:q.centroid.x*.6+q.centroid.y+((q.centroid.x*7+q.centroid.y*13)%150),group='stone')
    i.add(A.buffer(30).intersection(box(0,0,512,490)),['violet','purple','violet','purple'],rays(256,310,[-165,-140,-115,-90,-65,-40,-15]),group='violet')
    i.add(A,['straw','gold','gold','amber','amber'],rays(256,330,[-150,-120,-90,-60,-30,14,166]),group='gold')
    i.add(S([(196,490,1),(196,350),(256,270),(316,350),(316,490,1)]),['cream','straw'],[ln((256,250),(256,500))],group='cream')
    return i
def high_grass():
    i=Icon(focus=(230,130)); f=[([(230,500),(210,300),(150,130),(60,20)],[60,50,34,4],0),([(290,500),(320,300),(380,140),(486,50)],[60,50,34,4],1),([(160,500),(120,360),(60,270),(-10,240)],[56,46,30,4],2),([(350,500),(400,370),(450,300),(520,290)],[56,46,30,4],2),([(110,500),(60,430),(20,410),(-14,420)],[44,32,20,4],1),([(400,500),(450,440),(490,420),(524,440)],[44,32,20,4],0),([(256,500),(262,300),(270,140),(240,-20)],[66,54,36,4],0)]
    for p,w,k in f: i.add(tube(p,w),[('lime','leaf','emerald'),('leaf','leaf','moss'),('leaf','emerald','moss')][k][::-1],across(p,[.3,.6],110,.14),order=lambda q:-q.centroid.y,group='leaf' if k<2 else 'emerald')
    for x,y,r in((150,250,-30),(376,236,34)):
        p=[(256+(x-256)*.35,500),(256+(x-256)*.8,380),(x,y)]; i.add(tube(p,14),'emerald',group='emerald')
        q=Part(); [q.add(AF.rotate(circ(256,256+o*46,24,40),a,origin=(256,276+o*46)),c,group='gold') for o,a,c in((1,-46,'amber'),(1,46,'amber'),(0,-46,'gold'),(0,46,'gold'),(-1,-40,'gold'),(-1,40,'straw'),(-1.9,0,'cream'))]; i.put(q,x,y-10,190,r)
    i.add(S([(20,506,1),(80,470),(180,484),(256,462),(340,484),(430,468),(496,506,1)]),['leather','brown','umber'],[ln((180,440),(180,520)),ln((340,440),(340,520))],group='brown'); return i
def sheep():
    i=Icon(focus=(230,170))
    for p,w in(([(150,370),(60,400),(20,320),(70,270),(110,310)],[90,60,44,26,8]),([(400,380),(480,400),(500,320),(460,290)],[70,50,30,6])): i.add(tube(p,w),['pink','magenta','violet','purple'],across(p,[.3,.6],110),group='violet')
    for x,l in((150,476),(216,490),(310,476),(362,490)): i.add(S([(x-22,370,1),(x+22,370,1),(x+18,l,1),(x-18,l,1)]),['umber','cocoa'],[ln((x-40,l-26),(x+40,l-26))],group='umber')
    g=unary_union([circ(*c) for c in((130,300,70),(170,210,70),(260,170,72),(350,200,70),(390,290,68),(330,360,66),(240,370,70),(160,360,62),(256,270,120))]).buffer(6).buffer(-6)
    i.add(g,['cream','cream','fog','ice','steel'],[bow((100,170),(200,280),-.2),bow((256,90),(290,220),.2),bow((200,280),(290,220),.25),bow((290,220),(480,240),-.2),bow((200,280),(60,340),.2),bow((200,280),(270,350),.25),bow((270,350),(290,220),.22),bow((270,350),(220,460),-.15),bow((270,350),(440,380),.2)],group='cream')
    for m in(0,1):
        g=S([(330,120),(270,90),(240,130),(280,160),(330,156)]); g=AF.scale(g,-1,1,origin=(366,0)) if m else g; i.add(g,'umber',group='umber')
    i.add(S([(366,70),(420,96),(424,170),(400,240),(366,262),(332,240),(308,170),(312,96)]),['brown','umber','umber'],[line((290,150),(366,196),(440,150))],group='umber')
    i.add(unary_union([circ(330,86,30),circ(366,66,34),circ(404,86,30)]),'cream',group='cream')
    for x in(342,392): i.add(circ(x,142,15),'straw',group='cream'); i.mark(circ(x+2,143,6))
    i.mark(tube([(352,226),(366,234),(380,226)],[6,10,6]))
    i.put(spark(('pink',)),70,130,120,10,cuts=False); i.put(spark(),480,120,90,0,cuts=False); return i
def sparkles():
    i=Icon(focus=(300,180)); p=[(20,480),(120,470),(200,380),(150,290),(230,240)]
    i.add(tube(p,[6,40,58,50,20]),['lilac','violet','violet','purple'],across(p,[.3,.5,.7,.85],110),group='violet')
    i.put(spark(),306,196,380,8); i.put(spark(('ice','aqua','aqua','teal')),96,130,180,-8); i.put(spark(('cream','pink','magenta','magenta')),410,410,190,10); i.put(spark(('cream','lime','leaf','leaf')),270,436,100,0,cuts=False); i.put(spark(('cream','rose','rose','ruby')),460,60,110,0,cuts=False); return i
def meal():
    """purify food and drink"""
    i=Icon(focus=(300,120))
    i.add(S([(20,420),(120,392),(256,386),(392,392),(492,420),(430,474),(256,494),(82,474)]),['fog','steel','slate','steel'],[ln((140,380),(120,500)),ln((256,380),(256,500)),ln((372,380),(392,500))],group='steel')
    i.add(S([(190,240),(280,180),(400,190),(480,270),(486,360),(440,420),(290,424),(190,400)]),['straw','gold','copper','wood','brown'],[bow((270,160),(290,300),.12),bow((360,160),(370,300),.12),line((160,330),(300,310),(500,330)),ln((400,320),(410,440)),bow((440,180),(440,320),.1)],group='copper')
    i.add(S([(60,110,1),(270,110,1),(262,210),(200,276),(180,300,1),(180,370),(236,410),(244,430,1),(86,430,1),(94,410),(150,370),(150,300,1),(130,276),(68,210)]),['straw','gold','amber','gold','amber','brown'],[ln((165,100),(165,450)),line((40,206),(165,226),(290,206)),ln((100,300),(230,300))],group='gold')
    i.add(circ(165,110,106,38),['cream','sky','azure','sky'],[bow((50,110),(290,100),.1)],group='sky')
    q=S([(400,330),(450,322),(490,360),(480,420),(440,446),(396,436),(366,396),(370,346)]); i.add(q,['rose','ruby','wine'],[line((340,390),(420,400),(510,370)),line((420,310),(424,460))],group='ruby'); i.add(tube([(424,336),(430,300)],14),'brown'); i.add(circ(396,370,13),'cream',group='ruby')
    i.put(spark(),330,86,190,8); i.put(spark(('cream',)),440,130,100,0,cuts=False); return i
def severed_hand():
    """regenerate: a new hand of green life grows from the wrist"""
    i=Icon(focus=(256,250)); i.put(hand(skin=('mint','mint','leaf'),cuff=None),256,190,390)
    A=S([(256,-10),(330,40),(420,70),(470,160),(430,260),(400,370,1),(120,370,1),(90,300),(40,200),(70,130),(130,60)])
    i.add(S([(178,392,1),(338,392,1),(352,512,1),(160,512,1)]),['peach','tan','bronze'],[bow((140,460),(370,460),.05)],group='tan')
    e=[(168,372),(200,396),(226,366),(256,398),(286,366),(316,396),(346,372)]; i.add(Polygon([(166,356),(196,380),(226,350),(256,382),(286,350),(316,380),(348,356),(348,400),(316,424),(286,396),(256,426),(226,396),(196,424),(166,400)]),['rose','ruby','ruby'],[ln((226,330),(226,430)),ln((286,330),(286,430))],group='ruby')
    i.behind(A,['straw','gold','gold','amber'],rays(256,300,[-165,-140,-115,-90,-65,-40,-15]),group='gold')
    i.put(spark(),76,60,110,0,cuts=False); i.put(spark(),456,60,90,0,cuts=False); return i
def cycle():
    """reincarnate: the snake that bites its tail, a soul in the middle"""
    i=Icon(focus=(256,256)); c=(256,262); p=[(c[0]+190*math.cos(math.radians(a)),c[1]+190*math.sin(math.radians(a))) for a in range(-62,-392,-22)]; n=len(p)-1; w=[78-8*abs(k-5)/5 if k<9 else max(8,72-(k-8)*11) for k in range(n+1)]
    i.add(tube(p,w),['leaf','lime','leaf','emerald','leaf','emerald','moss','emerald'],across(p,[.09+.1*k for k in range(9)],130),order=lambda q:math.degrees(math.atan2(q.centroid.y-c[1],q.centroid.x-c[0]))*-1%360,group='leaf')
    H=S([(300,40),(350,20),(420,50),(478,120),(488,176,1),(446,158),(430,190,1),(404,150),(356,150),(306,130)]); i.add(H,['lime','leaf','emerald'],[line((300,86),(380,80),(480,140)),ln((350,0),(352,170))],group='leaf'); i.add(circ(390,74,15),'gold'); i.mark(circ(392,74,6)); 
    for a,b in(((452,150),(448,184)),((420,164),(414,196))): i.add(Polygon([(a[0]-10,a[1]),(b[0],b[1]),(a[0]+10,a[1]+2)]),'cream',group='cream')
    i.add(tube([(300,82),(360,100),(420,128),(452,160),(462,210)],[40,40,40,36,34]).intersection(box(404,100,512,512)),['emerald','moss'],group='emerald')
    i.put(flamelet(('violet','lilac','cream')),256,262,230); return i
def gravitation():
    """reverse gravity: a person and the rocks fall upwards, off the ground"""
    i=Icon(focus=(256,110))
    person(i,'fall',262,170,360,rot=196,tunic=('gold','amber','flame'),legs=('sky','azure'),skin=('peach','tan'),hair=('umber','brown'),boots='ruby',belt='cream')
    for x,y,r in((52,230,44),(462,250,42),(70,96,28),(150,340,46),(262,366,30),(372,346,42)): i.add(S([(x-r*1.1,y+r*.2),(x-r*.4,y-r),(x+r*.9,y-r*.7),(x+r,y+r*.6),(x,y+r)]),['copper','brown'],[ln((x-r*2,y+r*.4),(x+r*2,y-r*.3))] if r>40 else (),group='leather')
    i.add(S([(14,506,1),(10,450),(90,430),(170,452),(256,432),(350,452),(430,430),(502,450),(498,506,1)]),['leaf','leaf','emerald','moss'],[ln((130,400),(140,520)),ln((256,400),(256,520)),ln((380,400),(372,520))],group='leaf'); return i
def twist(i,g,pts,w,cols,step=46,group='wood',over=None):
    """rope: diagonal lays along a line"""
    l=LineString(curve(pts)); n=max(2,int(l.length/step)); cu=[]
    for k in range(1,n):
        a,b=l.interpolate(k/n-.004,True),l.interpolate(k/n+.004,True); t=math.atan2(b.y-a.y,b.x-a.x)+.95; c=l.interpolate(k/n,True); cu.append(ln((c.x-math.cos(t)*w*1.1,c.y-math.sin(t)*w*1.1),(c.x+math.cos(t)*w*1.1,c.y+math.sin(t)*w*1.1)))
    ps=cutby(g,cu); ps.sort(key=lambda q:l.project(q.centroid))
    i.add(g,[cols[0]],group=group); i.p=[x for x in i.p]; i.cut(cu,g.buffer(1))
    N=[]
    for p,c,gg in i.p:
        if g.buffer(1).contains(p.representative_point()) and gg==group: N.append((p,cols[int(l.project(p.centroid)/l.length*n)%len(cols)],gg))
        else: N.append((p,c,gg))
    i.p=N
def rope_coil(cols=('straw','fur','wood'),tie=('ruby','wine'),grp='wood'):
    def f():
        i=Icon(focus=(170,140))
        T=[(330,330),(420,400),(400,470),(480,496)]; twist(i,tube(T,[46,46,44,40]),T,46,cols,52,grp)
        for k,(x,y,rx,ry) in enumerate(((286,286,190,170),(250,246,200,186),(210,206,186,176))):
            p=[(x+rx*math.cos(math.radians(a)),y+ry*math.sin(math.radians(a))) for a in range(0,361,20)]; twist(i,tube(p,52),p,52,cols[k%2:]+cols[:k%2],62,grp)
        i.add(S([(30,250),(60,196),(150,250),(130,310),(60,360),(30,310)]) if 0 else tube([(16,300),(70,270),(140,250)],[64,60,50]),list(tie),[ln((70,200),(80,340))],group=tie[0]); return i
    return f
def rope_rising(cols=('straw','gold','amber'),tie=('violet','purple')):
    def f():
        i=Icon(focus=(280,90)); p=[(256,420),(330,330),(210,240),(300,150),(256,30)]
        i.add(circ(256,56,120,46),['lilac','violet','purple','violet','purple'],rays(256,56,[-90,-20,30,90,150,200]),group='violet'); i.add(circ(256,56,62,22),'cream',group='cream')
        for y,rx in((450,200),(410,176),(372,150)):
            q=[(256+rx*math.cos(math.radians(a)),y+46*math.sin(math.radians(a))) for a in range(0,361,20)]; twist(i,tube(q,44),q,44,cols,56,cols[1])
        p=[(300,404),(352,320),(196,250),(320,160),(256,60)]; twist(i,tube(p,[46,46,44,40,34]),p,46,cols,50,cols[1])
        return i
    return f
def cryo_chamber():
    """sequester: a sleeper sealed in crystal"""
    i=Icon(focus=(200,130)); H=Polygon([(256,6),(400,90),(424,400),(256,500),(88,400),(112,90)])
    for x,y,s,r in((70,390,230,-30),(446,390,230,30)): i.put(shard(('cream','lilac','violet','violet','purple')),x,y,s,r)
    i.add(H,['cream','ice','sky','ice','sky','azure','sky','azure','cobalt'],rays(256,230,[-90,-45,-135,20,55,90,125,160]),group='sky')
    q=Icon(); q.put(bust(skin=('cream','ice'),hair=('azure','cobalt'),cloth=('violet','purple','indigo'),eyes=False),256,272,300); I=H.buffer(-44)
    i.add(I,['azure','cobalt'],rays(256,250,[-90,0,180]),group='cobalt')
    for p,c,g in q.p:
        z=p.intersection(I)
        if z.area>150: i.add(z,c,group=g)
    for x in(238,292): i.mark(tube([(x-14,218),(x,226),(x+14,218)],[6,9,6]))
    i.mark(tube([(250,280),(266,283),(282,279)],[5,8,5]))
    i.add(Polygon([(112,90),(150,68),(150,300),(100,240)]).intersection(H).difference(I) ,'cream',group='sky'); i.add(AF.rotate(box(140,120,166,290),10),'ice',group='sky'); return i
def werewolf():
    """shapechange: one face, two beings"""
    i=Icon(focus=(180,150)); q=Icon(); q.put(wolf(fur=('steel','slate','cobalt','indigo')),256,256,476); R=box(256,0,600,520)
    i.add(S([(256,20,1),(150,40),(90,130),(84,260),(110,400),(170,470,1),(256,470,1)]),['copper','brown','umber'],[line((60,170),(140,200),(256,120)),line((60,330),(130,340),(170,300)),line((160,20),(170,110),(256,130))],group='brown')
    i.add(S([(256,96,1),(180,120),(140,200),(144,300),(176,392),(230,446),(256,452,1)]),['peach','peach','tan'],[line((120,320),(200,330),(256,380)),line((256,190),(196,140),(170,100))],group='peach')
    i.add(S([(150,200),(196,184),(236,206,1),(232,222,1),(194,206),(152,220)]),'umber',group='brown'); i.add(S([(164,248),(196,230),(230,250),(196,266)]),'cream',group='cream'); i.mark(circ(198,248,11)); i.mark(tube([(256,372),(232,378),(212,368)],[11,10,5])); i.mark(tube([(256,322),(238,322),(232,308)],[9,8,5]))
    i.p+=[(d,c,g) for p,c,g in q.p for d in polys(p.intersection(R)) if d.area>150]; i.add(tube([(256,-4),(262,120),(250,240),(262,360),(256,490)],[10,18,20,18,8]),['cream','straw','gold'],across([(256,-4),(262,120),(250,240),(262,360),(256,490)],[.35,.65],60),group='gold'); return i
def wood_club():
    i=Icon(focus=(330,110)); G=[(50,470),(150,366),(250,262),(340,172),(404,108)]
    b=unary_union([tube(G,[58,66,120,190,196]),circ(404,108,94),circ(440,190,44),circ(300,96,40),circ(286,296,34)]).buffer(14).buffer(-14)
    i.add(b,['straw','wood','wood','leather','brown','brown'],across(G,[.36,.56],260,.14)+[line((200,340),(290,240),(370,170),(500,120)),line((240,230),(320,150),(400,60),(420,-20))],group='wood')
    for x,y,r in((398,112,36),(262,248,20)): i.add(circ(x,y,r,r*.8),['amber'],group='wood'); i.mark(circ(x,y,r*.42,r*.34),'#5a3018')
    for t,k in((.02,0),(.13,1),(.24,2)):
        l=LineString(curve(G)); a,c=l.interpolate(t,True),l.interpolate(t+.07,True); i.add(cap(a.x,a.y,c.x,c.y,74).intersection(tube(G,[80,84,120,190,196])),['ruby','wine','ruby'][k],group='ruby')
    return i
def shillelagh():
    i=wood_club(); i.f=(330,110); p=[(130,460),(110,330),(230,330),(230,200),(360,250),(350,120),(470,150)]
    i.p=[(a,{'ruby':'emerald','wine':'moss'}.get(c,c),{'ruby':'emerald'}.get(g,g)) for a,c,g in i.p]
    i.add(tube(p,[8,24,28,28,28,26,10]),['leaf','emerald','lime','leaf'],across(p,[.2,.4,.6,.8],50),group='leaf')
    for x,y,s,r in((90,300,130,-50),(200,180,130,-30),(390,290,140,120),(480,190,130,100),(330,60,120,-20)): i.put(leaf(),x,y,s,r)
    i.behind(tube([(60,460),(250,250),(420,80)],[60,150,230]).buffer(10),['mint','lime','leaf','emerald'],across([(60,460),(250,250),(420,80)],[.3,.5,.7,.9],400),group='mint'); return i
def snail():
    i=Icon(focus=(170,180))
    i.add(S([(10,470,1),(90,420),(250,400),(360,400),(390,330),(380,240),(400,190),(450,190),(486,240),(470,330),(450,430),(400,476),(256,484)]),['lime','lime','leaf','leaf','emerald'],[line((130,390),(130,500)),line((256,380),(262,500)),line((360,390),(400,500)),line((340,320),(400,330),(500,340))],group='leaf')
    for p in([(410,220),(390,130),(350,80)],[(456,220),(470,130),(476,70)]): i.add(tube(p,[30,20,18]),'leaf',group='leaf'); i.add(circ(p[2][0],p[2][1],25),'gold',group='gold'); i.mark(circ(p[2][0]+4,p[2][1],9))
    i.mark(tube([(440,270),(462,274),(476,264)],[5,10,6]))
    c=(196,266); i.add(circ(*c,176),['pink','rose','magenta','violet','purple','violet','purple'],rays(*c,range(-170,190,40)),group='violet')
    i.add(circ(206,282,118),['straw','gold','amber','flame','amber'],rays(206,282,range(-150,210,60)),group='gold'); i.add(circ(212,294,66),['pink','magenta','violet'],rays(212,294,[-120,0,120]),group='magenta'); i.add(circ(216,300,27),'cream',group='cream'); return i
def daisy():
    """speak with plants: this flower talks"""
    i=Icon(focus=(220,150)); p=[(250,240),(270,370),(236,506)]; i.add(tube(p,[30,34,40]),['leaf','emerald'],across(p,[.7],80),group='emerald'); i.put(leaf(),130,424,210,-58); i.put(leaf(),366,430,200,60)
    c=(256,196)
    for k in range(12):
        a=30*k+8; g=S([(236,70),(228,26),(256,2),(284,26),(276,70),(270,150),(242,150)]); i.add(AF.rotate(g,a,origin=c),'cream' if k%2 or k>9 else ('ice' if 2<k<9 else 'paper'),group='cream')
    i.add(circ(*c,98),['straw','gold','gold','amber','amber'],rays(256,170,[-90,20,70,110,160]),group='gold')
    for x in(222,290): i.mark(circ(x,176,11,16))
    m=S([(204,214,1),(256,226),(308,214,1),(290,262),(256,276),(222,262)]); i.add(m,'wine',group='ruby'); i.add(circ(256,262,22,11).intersection(m),'rose',group='ruby'); return i
def hanging_spider():
    i=Icon(focus=(230,190)); R=lambda g:AF.rotate(g,0)
    i.add(tube([(256,-30),(256,110)],16),'ice',group='ice')
    for m in(0,1):
        f=mirror if m else R
        for p,w in(([(280,300),(370,210),(400,90),(350,10)],[36,34,26,6]),([(290,320),(420,270),(490,170),(500,70)],[34,34,24,6]),([(290,340),(430,350),(490,420),(470,506)],[34,34,24,6]),([(280,360),(360,400),(380,460),(330,524)],[32,32,22,6])): i.add(f(tube(p,w)),['violet','purple','violet','indigo'] if 0 else ['lilac','violet','purple'],[f(l) for l in across(p,[.36,.68],80)],group='violet')
    i.add(S([(256,76),(336,110),(366,190),(330,276),(256,310),(182,276),(146,190),(176,110)]),['lilac','violet','violet','purple','indigo'],[bow((130,150),(382,150),.14),bow((120,220),(392,220),.14),ln((256,60),(256,110)),ln((256,250),(256,320))],group='violet')
    i.add(Polygon([(214,130),(298,130),(268,190),(300,252),(212,252),(244,190)]),['rose','ruby'],[ln((200,190),(310,190))],group='ruby')
    i.add(S([(256,290),(310,320),(318,380),(284,424),(228,424),(194,380),(202,320)]),['violet','purple'],[ln((256,270),(256,350))],group='purple')
    for x,y,r in((232,372,18),(280,372,18),(214,340,11),(298,340,11)): i.add(circ(x,y,r),'gold',group='gold')
    for m in(0,1): g=tube([(236,414),(226,450),(246,474)],[24,18,5]); i.add(mirror(g) if m else g,'cream',group='cream')
    return i
def spike_growth():
    """the ground sprouts thorns"""
    i=Icon(focus=(250,170))
    def spike(b,m,t,w,c): p=[b,m,t]; i.add(tube(p,[w,w*.62,3]),c,across(p,[.3,.56,.78],140,.14),order=lambda q:q.centroid.y,group=c[1])
    A=['cream','straw','leaf','emerald']; B=['cream','lime','emerald','moss']
    spike((90,440),(50,330),(70,200),84,B); spike((420,440),(470,330),(450,180),88,B); spike((190,440),(130,250),(170,50),100,A); spike((340,440),(390,240),(340,70),100,A); spike((262,450),(270,220),(240,0),120,A)
    p=[(10,440),(90,370),(180,430),(270,360),(360,430),(440,370),(506,430)]
    i.add(tube(p,[40,48,52,54,52,48,36]),['copper','leather','brown','umber'],across(p,[.16,.33,.5,.67,.84],110),group='leather')
    for x,y,r in((90,350,-10),(272,336,6),(440,350,12),(150,384,-34),(390,384,30)): i.add(tilt(Polygon([(x-20,y+14),(x,y-62),(x+20,y+14)]),r,(x,y)),'cream',group='cream')
    i.add(S([(10,500,1),(40,450),(130,470),(256,452),(380,470),(470,450),(502,500,1)]),['leaf','emerald','moss'],[ln((170,430),(170,520)),ln((340,430),(340,520))],group='emerald'); return i
def stone_crafting():
    """stone shape: the stone flows like clay between two hands"""
    i=Icon(focus=(230,120)); c=(256,220)
    p=[(300,440),(150,390),(130,250),(256,170),(360,220),(330,310),(252,290)]
    i.add(S([(110,506,1),(120,440),(256,410),(392,440),(402,506,1)]),['fog','stone','rock','storm'],[ln((200,400),(196,520)),ln((312,400),(318,520))],group='stone')
    i.add(tube([(256,470),(176,420),(330,360),(180,290),(320,230),(210,160),(290,100),(250,10)],[150,150,150,130,112,90,60,8]),['cream','fog','stone','rock','stone','rock','storm'],[bow((60,400),(440,430),.1),bow((440,310),(60,370),.1),bow((60,250),(440,290),.1),bow((440,180),(90,230),.1),bow((120,130),(400,160),.1),bow((400,70),(150,100),.1)],order=lambda q:q.centroid.y,group='stone')
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(S([(-10,520,1),(-6,400),(60,330),(120,350),(110,430),(80,520,1)])),['ruby','wine'],[f(ln((-20,440),(140,430)))],group='ruby')
        i.add(f(S([(40,380),(40,290),(90,220),(130,260),(140,330),(110,390)])),['peach','tan'],[f(line((20,320),(90,310),(150,300)))],group='tan')
        for a in([(60,300),(70,200),(130,130)],[(84,300),(110,220),(166,170)],[(100,320),(140,262),(190,228)]): i.add(f(tube(a,[46,40,28])),'peach' if not m else 'tan',group='tan')
    for x,y,s in((90,50,120),(430,60,100)): i.put(spark(),x,y,s,0,cuts=False)
    return i
# ============================================================ 36-53
def arcband(x,y,r,w,a0,a1,n=16):
    p=[(x+r*math.cos(math.radians(a0+(a1-a0)*k/n)),y+r*math.sin(math.radians(a0+(a1-a0)*k/n))) for k in range(n+1)]; return tube(p,[6,w,w*1.1,w,6]) if 0 else tube(p,[max(6,w*math.sin(math.pi*(k+.6)/(n+1.2))**.6) for k in range(n+1)])
def psychic_waves():
    i=Icon(focus=(230,190)); c=(230,220)
    for r,w,cs in((300,46,['pink','magenta','violet','purple']),(232,44,['cream','pink','magenta','violet'])): i.add(arcband(*c,r,w,-170,40),cs,rays(*c,[-140,-105,-70,-35,0]),group='magenta')
    i.put(profile(skin=('ice','sky','azure'),cloth='purple',mind='magenta'),236,300,390); i.put(spark(),226,190,150,0,cuts=False); return i
def shouting():
    """thaumaturgy: a voice like thunder"""
    i=Icon(focus=(290,280)); c=(236,290)
    for r,w,cs in((276,54,['lilac','violet','purple']),(200,52,['cream','gold','amber'])): i.add(arcband(*c,r,w,-48,44),cs,rays(*c,[-22,0,20]),group=cs[1])
    i.add(Polygon([(238,250),(330,246),(318,360),(238,340)]),'wine',group='ruby')
    i.add(S([(60,512,1),(80,420),(20,300),(20,170),(100,70),(210,50),(290,100),(304,160),(352,216,1),(322,232),(330,254,1),(250,272),(226,300,1),(250,330),(312,340,1),(316,390),(270,420),(214,424),(220,512,1)]),['peach','peach','tan','copper'],[line((150,180),(210,300),(230,300)),line((60,400),(150,380),(226,300)),line((120,380),(170,440),(230,430))],group='peach')
    i.add(S([(56,440),(0,320),(0,150),(80,50),(200,24),(290,70),(300,120,1),(230,120),(190,190,1),(160,190),(140,240),(160,300,1),(110,380)]),['copper','flame','brown','umber'],[line((190,0),(120,130),(130,260)),line((-10,190),(70,220),(150,270)),line((-10,330),(60,320),(150,300))],group='brown')
    i.add(S([(20,512,1),(50,440),(150,460),(236,440),(270,512,1)]),['violet','purple'],[ln((146,430),(150,520))],group='violet')
    i.add(S([(262,268,1),(326,252,1),(322,276,1),(268,290,1)]),'cream',group='cream'); i.mark(tube([(226,150),(262,158),(290,176)],[10,14,8])); i.add(circ(262,186,17,12),'gold',group='gold'); return i
def stopwatch():
    """time stop: a clock caught in ice"""
    i=Icon(focus=(190,140)); c=(256,256); i.add(circ(*c,240),['straw','gold','amber','gold','amber','brown'],rays(*c,range(0,360,30)),group='gold')
    i.add(circ(*c,186),['aqua','teal','teal','petrol'],rays(*c,range(15,375,60)),group='teal')
    for k in range(12):
        if k%3==0: i.add(AF.rotate(Polygon([(242,80),(270,80),(256,122)]),30*k,origin=c),'cream',group='cream')
    i.add(circ(*c,96),['cream','ice'],rays(*c,[-90,0,90,180]),group='cream')
    i.add(S([(240,266,1),(236,150),(256,96,1),(276,150),(272,266,1)]),'ruby',group='ruby'); i.add(AF.rotate(S([(242,266,1),(238,180),(256,140,1),(274,180),(270,266,1)]),-62,origin=c),'ruby',group='ruby'); i.add(circ(*c,28),'gold',group='gold')
    for x,y,s,r in((424,318,250,38),(318,440,240,-66+180),(420,430,330,134)): i.put(shard(('cream','ice','sky','azure','cobalt')),x,y,s,r,cuts=False)
    return i
def butterfly():
    i=Icon(focus=(256,190)); R=lambda g:AF.rotate(g,16,origin=(256,256))
    U_=S([(262,240,1),(300,130),(390,40),(490,20),(516,90),(480,200),(400,260),(300,276)]); D_=S([(262,262,1),(340,276),(430,300),(456,370),(400,410),(410,480,1),(350,440),(290,370)])
    for m in(0,1):
        f=(lambda g:R(mirror(g))) if m else R
        i.add(f(D_),['violet','purple','purple'],[f(ln((262,262),(470,340))),f(ln((262,262),(380,460)))],group='violet'); i.add(f(grow(D_,.66,(320,310))),['pink','magenta'],[f(ln((262,262),(430,400)))],group='magenta')
        i.add(f(U_),['lilac','violet','violet','purple'],[f(ln((262,250),(420,-10))),f(ln((262,250),(560,90))),f(ln((262,250),(520,220)))],group='violet'); i.add(f(grow(U_,.70,(330,190))),['gold','amber','flame','rose'],[f(ln((262,250),(470,20))),f(ln((262,250),(540,140)))],group='amber')
        for x,y,r in((428,96,24),(384,340,18)): i.add(f(circ(x,y,r)),'cream',group='cream')
        i.add(f(tube([(262,160),(290,90),(330,60)],[10,10,16])),'gold',group='gold')
    i.add(R(S([(256,130),(280,160),(276,250),(256,420,1),(236,250),(232,160)])),['aqua','teal','petrol'],[R(ln((200,190),(312,190))),R(ln((200,270),(312,270)))],group='teal'); return i
def water_breathing():
    i=Icon(focus=(300,150)); W=S([(10,120),(70,60),(150,100),(220,50),(300,96),(380,50),(450,96),(502,70),(500,300),(440,440),(256,504),(80,440),(12,300)])
    i.add(W,['aqua','sky','sky','azure','teal','azure','cobalt'],[line((0,190),(130,160),(256,196),(390,160),(520,190)),line((0,340),(130,320),(256,350),(390,330),(520,350)),ln((420,0),(430,520)),ln((90,0),(80,520)),ln((256,0),(256,196))],group='sky')
    i.add(S([(10,120),(70,60),(150,100),(220,50),(300,96),(380,50),(450,96),(502,70),(500,120),(450,146),(380,100),(300,146),(220,100),(150,150),(70,110),(12,170)]),['cream','ice','cream','ice'],[ln((x,0),(x,200)) for x in(150,300,450)],group='ice')
    i.put(profile(skin=('peach','peach','tan'),hair=('leaf','moss'),cloth='violet'),220,320,350)
    for x,y,r in((420,372,24),(446,300,32),(414,228,24),(456,180,17)): i.add(circ(x,y,r),['cream'],group='cream')
    return i
WALK=[(276,60),(262,126),(244,264),(330,176),(396,150),(180,200),(130,252),(322,340),(330,458),(188,362),(104,430)]
def wave_surfer():
    """water walk: strolling over the sea, rings where the feet touch"""
    i=Icon(focus=(230,120))
    i.add(S([(4,500,1),(8,392),(80,372),(160,392),(256,372),(350,392),(430,372),(504,392),(508,500,1)]),['sky','azure','azure','teal','cobalt'],[line((-10,446),(130,436),(300,452),(520,436)),line((160,360),(150,420),(170,520)),line((350,360),(360,420),(340,520))],group='azure')
    for x,y,rx in((352,412,96),(146,400,100)):
        i.add(circ(x,y,rx,34),['cream','ice'],[ln((x-rx*.6,y-50),(x-rx*.6,y+50)),ln((x+rx*.6,y-50),(x+rx*.6,y+50))],group='ice'); i.add(circ(x,y,rx-32,14),'aqua',group='ice')
    i.add(S([(214,474),(256,450),(300,462),(330,446,1),(326,494,1),(300,482),(256,496)]),['gold','flame'],[ln((290,440),(290,510))],group='gold')
    person(i,WALK,262,200,410,tunic=('gold','amber','flame'),legs=('leather','brown'),skin=('bronze','cocoa'),hair=('umber','cocoa'),boots='umber',belt='ruby'); return i
def cloud_ring():
    """wind walk: striding over clouds, half wind already"""
    i=Icon(focus=(260,110))
    for p,w in(([(230,130),(110,90),(20,120),(30,190),(80,180)],[50,50,38,24,8]),([(210,250),(90,230),(-20,290)],[60,48,4])): i.add(tube(p,w),['cream','ice','aqua','teal'],across(p,[.3,.6],110),group='aqua')
    g=unary_union([circ(110,430,60),circ(200,410,72),circ(310,420,74),circ(410,410,66),circ(470,446,40),S([(50,440),(500,440),(450,494),(256,504),(90,490)])]).buffer(8).buffer(-8)
    person(i,'run',290,210,400,tunic=('ice','sky','azure'),legs=('aqua','teal'),skin=('peach','tan'),hair=('straw','gold'),boots='violet',belt='gold')
    i.add(g,['cream','cream','fog','ice','steel'],[line((150,340),(170,430),(140,520)),line((256,340),(250,430),(280,520)),line((360,340),(350,430),(380,520)),line((20,450),(250,464),(510,450))],group='fog'); return i
def ability_score():
    """a level gained: star, laurel, and the climb"""
    i=Icon(focus=(256,190))
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(tube([(250,488),(110,430),(44,300),(60,150)],[18,18,16,10])),'emerald',group='emerald')
        for x,y,r,c in((52,130,8,'lime'),(18,214,-26,'lime'),(98,226,36,'leaf'),(20,316,-46,'leaf'),(108,330,20,'emerald'),(60,408,-66,'emerald'),(150,420,2,'emerald'),(140,480,-84,'moss')): i.add(f(AF.rotate(S([(x,y-54,1),(x+27,y),(x,y+48,1),(x-27,y)]),r,origin=(x,y))),c,group='leaf')
    for y,cs in((388,['rose','ruby','wine']),(312,['sky','azure','cobalt'])): i.add(Polygon([(256,y-20),(372,y+66),(372,y+128),(256,y+42),(140,y+128),(140,y+66)]),cs,[ln((256,0),(256,512)),ln((196,0),(196,520)),ln((316,0),(316,520))],group=cs[1])
    i.put(star5(cols=('cream','straw','gold','amber')),256,186,370); return i
def sword_clash():
    """extra attack: one sword, two strokes"""
    i=Icon(focus=(330,130)); o=(96,430)
    def cres(r,w,a0,a1,cs,g):
        p=[(o[0]+r*math.cos(math.radians(a0+(a1-a0)*k/12)),o[1]+r*math.sin(math.radians(a0+(a1-a0)*k/12))) for k in range(13)]; i.add(tube(p,[4+w*(k/12)**.7 for k in range(13)]),cs,across(p,[.35,.6,.82],160),order=lambda q:-q.centroid.x,group=g)
    cres(390,104,-100,-33,['cream','straw','gold','amber'],'gold'); cres(256,92,-104,-36,['cream','ice','sky','azure'],'sky')
    i.put(sword(),280,334,540,64); return i
def cuirass():
    i=Icon(focus=(190,130)); f=mirror; idd=lambda g:g
    for m in(0,1):
        t=f if m else idd
        i.add(t(S([(150,440,1),(256,446,1),(256,506,1),(196,500),(126,512,1)])),['steel','slate'] if not m else ['slate','storm'],[t(ln((206,430),(196,520)))],group='slate')
        i.add(t(S([(256,96,1),(196,86),(160,40,1),(110,70),(96,170),(120,250),(108,340),(150,440,1),(256,456,1)])),['cream','ice','steel','steel'] if not m else ['ice','steel','slate','storm'],[t(line((90,250),(170,284),(256,262))),t(line((190,60),(170,180),(190,290))),t(line((110,350),(190,370),(256,356)))],group='steel')
        i.add(t(tube([(150,36),(190,86),(262,104)],[26,28,28])),'gold',group='gold')
        for (x,y,r1,r2,c) in((84,214,64,50,1),(74,160,74,54,0),(84,102,78,58,0)): i.add(t(AF.rotate(circ(x,y,r1,r2),-24,origin=(x,y))),[['cream','ice'],['steel','slate']][c if not m else 1],[t(ln((x-90,y+30),(x+90,y-40)))],group='steel')
    i.add(S([(108,416,1),(256,440),(404,416,1),(408,452,1),(256,478),(104,452,1)]),['gold','amber'],[ln((190,400),(186,490)),ln((322,400),(326,490))],group='gold')
    i.add(S([(256,150,1),(296,210),(256,300,1),(216,210)]),['rose','ruby'],[ln((200,214),(312,214))],group='ruby'); return i
def torso_panes(i,skin,ink=None,y=0):
    """muscled bare chest from the front"""
    M=lambda g:move(g,0,y); a,b,c,d=skin
    for m in(0,1):
        t=(lambda g:M(mirror(g))) if m else M
        i.add(t(S([(256,60,1),(206,70),(150,110),(110,190),(120,280),(142,380),(134,512,1),(256,512,1)])),[b,c,d] if m else [b,b,c],[t(line((110,290),(170,310),(190,420),(180,520))),t(line((190,60),(180,110),(256,130)))],group=b)
        i.add(t(S([(256,140,1),(200,124),(140,160),(130,230),(180,272),(256,254,1)])),b if m else a,group=b)
        for y0,y1 in((264,326),(332,394),(400,470)): i.add(t(S([(256,y0,1),(206,y0+4),(194,(y0+y1)/2),(208,y1),(256,y1,1)])),(b if y0<390 else c) if m else (a if y0<390 else b),group=b)
def unarmored():
    i=Icon(focus=(190,130)); sk=('peach','peach','tan','tan'); torso_panes(i,sk)
    for m in(0,1):
        t=mirror if m else (lambda g:g)
        i.add(t(S([(170,100),(90,110),(30,190),(20,300),(40,400,1),(110,400,1),(126,290),(146,200)])),['peach','tan'] if not m else ['tan','tan','bronze'],[t(line((10,270),(80,240),(150,200))),t(ln((10,350),(130,350)))],group='tan')
        i.add(t(S([(26,372,1),(116,372,1),(110,470,1),(40,470,1)])),['leather','brown'],[t(ln((0,420),(130,420)))],group='leather')
        i.add(t(tube([(60,170),(100,200),(74,240),(112,262)],[8,20,20,6])),'azure',group='azure')
    i.add(tube([(140,150),(190,180),(178,220),(214,232)],[8,20,20,6]),'azure',group='azure'); i.add(S([(196,40,1),(316,40,1),(326,100),(256,128),(186,100)]),'tan',[ln((256,30),(256,140))],group='tan')
    for x in(176,336): i.mark(circ(x,236,9),'#8a4a34')
    p=[(170,96),(210,150),(256,170),(302,150),(342,96)]; i.add(tube(p,14),'leather'); [i.add(tilt(Polygon([(x-14,y),(x+14,y),(x,y+46)]),r,(x,y)),'cream',group='cream') for x,y,r in((212,152,14),(256,170,0),(300,152,-14))]
    i.add(S([(116,452,1),(256,470),(396,452,1),(404,506,1),(256,520),(108,506,1)]),['leather','brown'],[ln((180,440),(180,520)),ln((332,440),(332,520))],group='leather'); i.add(circ(256,490,36),['gold','amber'],[ln((200,490),(312,490))],group='gold'); return i
def bloody_axe():
    """brutal critical: the axe bites, blood bursts"""
    i=Icon(focus=(300,170)); i.add(star(310,210,290,130,9,-70),['rose','ruby','ruby','wine','wine'],rays(310,210,range(-90,270,40)),group='ruby')
    i.put(axe(double=True,blade=('cream','ice','steel','azure')),246,266,600,38)
    for x,y,r in((420,430,34),(330,480,22),(486,350,20)): i.add(unary_union([circ(x,y,r),Polygon([(x-r*.8,y-r*.55),(x-r*.9,y-r*2.2),(x+r*.75,y-r*.6)])]),'ruby',group='ruby')
    B=S([(360,40,1),(420,60),(470,130),(480,200,1),(440,170),(430,220),(400,170),(380,190),(372,130)]); i.add(B.intersection(unary_union([p for p,c,g in i.p if g=='ice'])),['ruby','wine'],group='ruby'); return i
def danger_eye():
    """danger sense: an eye that snaps open"""
    i=Icon(focus=(256,256))
    for k in range(12):
        a=30*k; L_=250 if k%2==0 else 214; q=Polygon([(256-34,120),(256,256-L_-(0 if k%6 else 0)),(256+34,120)]); q=AF.rotate(q,a,origin=(256,256)); i.add(q,['gold','flame','ruby'][0 if k%2==0 else 1],group='amber')
    i.put(eye(iris=('gold','amber','flame'),lid=('rose','ruby','wine'),white='cream'),256,256,440); return i
def bestial_fangs():
    """frenzy: a maw wide open"""
    i=Icon(focus=(256,150)); O=S([(256,16),(370,30),(470,110),(500,250),(460,390),(370,480),(256,498),(142,480),(52,390),(12,250),(42,110),(142,30)]); c=(256,256)
    i.add(O,['copper','brown','umber','brown','umber'],rays(*c,range(-160,200,36)),group='brown'); 
    for k in range(-160,200,36): i.add(AF.rotate(Polygon([(470,226),(530,256),(470,286)]),k+18,origin=c),'umber',group='brown')
    i.add(grow(O,.84),['pink','rose','ruby','rose','ruby'],rays(*c,range(-142,218,60)),group='rose'); I_=grow(O,.66); i.add(I_,'wine',group='wine'); i.add(I_.intersection(circ(256,250,90,120)),'night',group='night')
    i.add(S([(150,420),(170,330),(220,290),(256,310),(292,290),(342,330),(362,420),(256,470)]).intersection(grow(O,.74)),['pink','rose','ruby'],[line((256,280),(250,490))],group='rose')
    for x,w,h in((160,60,150),(352,60,150),(222,36,70),(290,36,70),(104,34,64),(408,34,64)):
        y=78+abs(x-256)*.18+(18 if abs(x-256)>120 else 0); s_=1 if x<256 else -1; i.add(S([(x-w/2,y,1),(x,y-14),(x+w/2,y,1),(x+w*.2,y+h*.6),(x+s_*w*.2,y+h,1),(x-w*.3,y+h*.6)]),['cream','straw'],[ln((x-w,y+h*.3),(x+w,y+h*.36))] if h>100 else (),group='cream')
    for x,w,h in((140,52,124),(372,52,124),(200,34,54),(256,34,48),(312,34,54)):
        y=440-abs(x-256)*.22; s_=1 if x<256 else -1; i.add(S([(x-w/2,y,1),(x,y+12),(x+w/2,y,1),(x+w*.2,y-h*.6),(x+s_*w*.2,y-h,1),(x-w*.3,y-h*.6)]),['cream'],group='cream')
    return i
def biceps():
    i=Icon(focus=(230,210))
    A=S([(0,512,1),(0,300),(50,210),(130,196),(196,236),(256,190),(316,200),(346,256,1),(330,190),(344,110,1),(446,110,1),(492,220),(496,340),(460,424),(370,430),(300,456),(200,440),(130,512,1)])
    i.add(A,['cream','peach','peach','tan','tan','copper','bronze'],[bow((196,236),(130,520),-.12),bow((180,250),(366,330),.24) if 0 else line((190,232),(210,330),(290,350),(346,256)),line((210,330),(170,400),(180,520)),line((346,256),(400,290),(510,280)),line((290,350),(360,370),(400,450)),line((-10,380),(60,330),(180,340))],group='tan')
    i.add(S([(322,104,1),(456,96,1),(480,190,1),(330,204,1)]),['gold','amber'],[ln((300,152),(500,140)),ln((390,80),(400,220))],group='gold'); i.add(circ(394,148,24),'ruby',group='ruby')
    i.put(fist(cuff=None),384,42,180,-6)
    i.add(S([(-6,400,1),(60,420),(130,470),(146,520,1),(-6,520,1)]),['ruby','wine'],[ln((60,390),(50,530))],group='ruby')
    for a,r in((-150,0),(-120,0),(-92,0)): x,y=(210+190*math.cos(math.radians(a)),260+190*math.sin(math.radians(a))); i.add(AF.rotate(Polygon([(x-14,y+26),(x,y-44),(x+14,y+26)]),a+90,origin=(x,y)),'gold',group='gold')
    return i
def angry_eyes():
    i=Icon(focus=(256,250)); F=S([(10,120,1),(120,40),(256,70),(392,40),(502,120,1),(490,270),(440,390),(330,440),(290,400,1),(256,470,1),(222,400,1),(182,440),(72,390),(22,270)])
    i.add(F,['magenta','violet','violet','purple','indigo'],[ln((256,40),(256,200)),line((130,20),(180,120),(256,190)),line((382,20),(332,120),(256,190)),line((0,300),(120,350),(190,450)),line((512,300),(392,350),(322,450)),line((120,350),(210,330),(256,240)),line((392,350),(302,330),(256,240)),ln((256,320),(256,480))],group='purple')
    for m in(0,1):
        t=mirror if m else (lambda g:g)
        i.add(t(S([(50,214,1),(130,206),(236,280,1),(180,322),(100,300)])),['cream','straw'],[t(ln((96,180),(100,330)))],group='gold'); i.add(t(circ(160,256,34)),['flame'],group='ruby'); i.mark(t(S([(160,224,1),(170,256),(160,290,1),(150,256)])))
        i.add(t(S([(24,170,1),(90,130),(180,166),(250,236,1),(240,276,1),(150,212),(70,200)])),['flame','ruby','wine'],[t(ln((90,110),(96,230))),t(ln((186,140),(160,240)))],group='ruby')
    return i
def brain_rage():
    """mindless rage: a brain on fire"""
    i=Icon(focus=(220,230)); i.put(flame(mid=('amber','amber','gold'),core=('gold','amber')),256,214,640)
    i.add(tube([(290,380),(310,440),(290,506)],[60,48,30]),['rose','ruby'],across([(290,380),(310,440),(290,506)],[.5],90),group='rose')
    B=unary_union([circ(140,310,66),circ(170,240,68),circ(250,206,74),circ(330,222,70),circ(384,290,62),circ(356,350,52),circ(230,350,70),circ(280,290,100)]).buffer(8).buffer(-8)
    i.add(B,['pink','pink','rose','pink','magenta','rose','magenta'],[line((60,300),(150,280),(200,320),(290,300),(350,330),(460,300)),line((190,150),(210,220),(160,280)),line((300,120),(280,210),(320,250),(290,300)),line((380,200),(340,260),(350,330)),line((200,320),(180,370),(200,440)),line((290,300),(280,370),(310,440))],group='pink')
    q=unary_union([B,tube([(290,380),(310,440),(290,506)],[60,48,30])]); return i
def rage_fist():
    """persistent rage: the fist that never stops burning"""
    i=Icon(focus=(230,240)); i.put(comet(outer=('flame','ruby','ruby','ruby','wine'),inner=('gold','amber')),270,236,520)
    i.put(fist(skin=('peach','tan'),cuff='azure'),190,316,340,28); return i
def strong_man():
    """primal champion"""
    i=Icon(focus=(210,150)); q=Icon(); torso_panes(q,('peach','tan','tan','copper'),y=70)
    for m in(0,1):
        t=mirror if m else (lambda g:g); c=[['peach','peach','tan'],['tan','tan','copper']][m]
        p=[(160,210),(70,226),(20,190)]; q.add(t(S([(180,170),(130,140),(80,150),(20,170),(-10,230),(30,280),(110,276),(170,290)])),c,[t(line((120,120),(130,210),(110,300))),t(line((40,140),(50,220),(20,300)))],group='tan')
        q.add(t(S([(-16,220),(-6,130),(16,60,1),(70,60,1),(84,140),(60,200),(30,240)])),c[1:],[t(ln((-20,150),(100,150)))],group='tan'); q.add(t(S([(6,60,1),(78,60,1),(84,116,1),(-2,116,1)])),['gold','amber'],[t(ln((-20,88),(100,88)))],group='gold'); q.put(fist(cuff=None,skin=('peach','tan') if not m else ('tan','copper')),42 if not m else 470,20,104)
    q.add(S([(180,130),(170,40),(256,-10),(342,40),(332,130),(320,210),(256,250,1),(192,210)]),['flame','ruby','wine'],[ln((256,-20),(256,40)),ln((150,170),(210,150)),ln((362,170),(302,150)),ln((226,190),(220,260)),ln((286,190),(292,260))],group='brown')
    q.add(S([(204,70),(256,50),(308,70),(312,130),(292,150),(220,150),(200,130)]),['peach','tan'],[ln((256,40),(256,84))],group='tan')
    for x in(232,280): q.mark(circ(x,106,8,10))
    q.mark(tube([(214,86),(246,96)],10)); q.mark(tube([(298,86),(266,96)],10)); q.mark(tube([(236,172),(256,166),(276,172)],[6,11,6]))
    q.add(S([(116,470,1),(256,490),(396,470,1),(410,560,1),(330,540),(300,590,1),(256,556),(212,590,1),(182,540),(102,560,1)]),['fur','brown','umber'],[ln((190,460),(180,600)),ln((322,460),(332,600))],group='brown'); q.add(circ(256,500,36),['gold'],group='gold')
    i.p=q.p; i.marks=q.marks; H=[]
    for a in range(-176,0,16):
        c_,d_=math.radians(a-7),math.radians(a+7); R_=300 if (a//16)%2 else 350; H.append(Polygon([(256+80*math.cos(c_),250+80*math.sin(c_)),(256+R_*math.cos(math.radians(a)),250+R_*math.sin(math.radians(a))),(256+80*math.cos(d_),250+80*math.sin(d_))]))
    i.behind(S([(100,230,1),(256,120),(412,230,1),(440,400),(480,580,1),(400,556),(330,590),(180,590),(110,556),(32,580,1),(72,400)]),['rose','ruby','ruby','wine'],[ln((60,400),(140,390)),ln((452,400),(372,390))],group='ruby'); i.p=[x for x in i.p if x[0].area>420]; return i
ICONS={'feather':feather,'stone-block':stone_block,'stone-block~flesh':flesh_stone,'feathered-wing':feathered_wing,'feathered-wing~potion':flying_potion,'fluffy-cloud':fluffy_cloud,'ant':ant,'snake-tongue':snake_tongue,'berries-bowl':berries_bowl,'sprint':sprint,'sprint~potion':speed_potion,
 'melting-metal':melting_metal,'jump-across':jump_across,'padlock-open':padlock_open,'floating-crystal':floating_crystal,'wingfoot':wingfoot,'own-magic-weapon':magic_weapon,'stone-bust':stone_bust,
 'sewing-needle':sewing_needle,'sewing-needle~blowgun':blowgun_needle,'talk':talk,'earth-spit':earth_spit,'broken-wall':broken_wall,'high-grass':high_grass,'sheep':sheep,'sparkles':sparkles,'meal':meal,'severed-hand':severed_hand,'cycle':cycle,'gravitation':gravitation,
 'rope-coil':rope_coil(),'rope-coil~silk':rope_coil(('cream','lilac','ice'),('gold','amber'),'lilac'),'rope-coil~rising':rope_rising(),'cryo-chamber':cryo_chamber,'werewolf':werewolf,'wood-club':wood_club,'wood-club~shillelagh':shillelagh,'snail':snail,'daisy':daisy,'hanging-spider':hanging_spider,'own-spike-growth':spike_growth,'stone-crafting':stone_crafting}
ICONS.update({'psychic-waves':psychic_waves,'shouting':shouting,'stopwatch':stopwatch,'butterfly':butterfly,'own-water-breathing':water_breathing,'wave-surfer':wave_surfer,'cloud-ring':cloud_ring,'own-ability-score-improvement':ability_score,'sword-clash':sword_clash,'abdominal-armor':cuirass,'abdominal-armor~unarmored':unarmored,'bloody-stash':bloody_axe,'hazard-sign':danger_eye,'bestial-fangs':bestial_fangs,'biceps':biceps,'angry-eyes':angry_eyes,'brain-stem':brain_rage,'fire-dash':rage_fist,'strong-man':strong_man})
USE={'spell.flesh-to-stone':'stone-block~flesh','item.potion-of-flying':'feathered-wing~potion','item.potion-of-speed':'sprint~potion','gear.blowgun-needle':'sewing-needle~blowgun','gear.rope-silk-50-feet':'rope-coil~silk','item.rope-of-climbing':'rope-coil~rising','spell.rope-trick':'rope-coil~rising','spell.shillelagh':'wood-club~shillelagh','feature.barbarian-unarmored-defense':'abdominal-armor~unarmored'}
