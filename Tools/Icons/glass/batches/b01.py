"""glass artist 01: wards, shields, holy signs, summoned creatures"""
from glass import *
from parts import *
V=lambda *p:LineString(p)
def ring_(x,y,R,r,ry=None,rr=None): return circ(x,y,R,ry).difference(circ(x,y,r,rr))
def arch(x0,y0,x1,y1):
    r=(x1-x0)/2; return unary_union([box(x0,y0+r,x1,y1),circ(x0+r,y0+r,r)])
def cross(x,y,R,w): return unary_union([box(x-w,y-R,x+w,y+R),box(x-R,y-w,x+R,y+w)])
def panes(i,src_,clip=None,T=lambda g:g):
    """lays the panes of another icon over i, clipped and moved"""
    new=[(T(d),c,g) for p,c,g in src_.p for d in polys(p.intersection(clip) if clip is not None else p) if d.area>150]
    U=unary_union([p.buffer(.05) for p,_,_ in new]); i.p=[(d,c,g) for p,c,g in i.p for d in polys(p.difference(U)) if d.area>150]+new; i.marks+=[(T(g),c) for g,c in src_.marks]; return i
def polar(x,y,r,a): return (x+r*math.cos(math.radians(a)),y+r*math.sin(math.radians(a)))
# ------------------------------------------------------------------ group 1
def spell_book():
    i=Icon(focus=(256,120)); g=S([(256,420,1),(120,330),(40,200),(70,60,1),(140,130),(180,20,1),(256,90),(332,20,1),(372,130),(442,60,1),(472,200),(392,330)])
    i.add(g,['lilac','violet','violet','purple'],rays(256,420,[-128,-110,-90,-70,-52]),group='violet'); i.put(book(('azure','cobalt')),256,430,500)
    i.put(spark(),256,150,240,cuts=True); i.put(spark(('cream','cream','straw','straw')),118,196,84,cuts=False); i.put(spark(('cream','cream','straw','straw')),394,196,84,cuts=False); return i
def heart_plus():
    i=Icon(focus=(180,150)); i.put(burst(256,256,120,256,('straw','gold','amber','gold'),20,.66),256,256,500); i.put(heart(),256,268,370)
    g=cross(256,250,92,32); i.add(g.buffer(15,join_style=2),'wine'); return i.add(g,['cream'],group='cream')
def bell_part(cols=('cream','straw','gold','amber','brown')):
    a=Part(grip=(256,60)); a.add(ring_(256,40,42,18),['gold','amber'],[V((200,40),(312,40))],group='gold')
    a.add(circ(256,430,40),['amber','brown'],[bow((210,440),(300,440),.1)],group='gold')
    a.add(S([(256,66),(326,92),(352,190),(368,290),(430,384,1),(82,384,1),(144,290),(160,190),(186,92)]),list(cols),[line((222,50),(196,200),(170,400)),line((300,60),(330,220),(350,400)),bow((120,290),(400,290),-.06),bow((130,150),(380,150),-.06)],group='gold')
    return a.add(tube([(78,392),(256,408),(434,392)],[44,50,44]),['gold','cream','amber'],[V((180,360),(176,440)),V((330,360),(336,440))],group='gold')
def ringing_bell():
    i=Icon(focus=(190,130)); i.put(bell_part(),262,262,400,18)
    for s,r,c in((1,214,('ice','lilac')),(1,270,('lilac','violet')),(-1,214,('ice','lilac')),(-1,270,('violet','purple'))):
        p=[polar(256,240,r,(0 if s>0 else 180)+a+18) for a in(-36,0,36)]; i.behind(tube(p,[8,38,8]),list(c),across(p,[.5],70),group='violet')
    return i
def antilife():
    i=Icon(focus=(256,330)); c=(256,430)
    for s in(1,-1):
        f=(lambda g:mirror(g)) if s<0 else (lambda g:g)
        p=[(500,500),(486,380),(510,260),(470,150),(416,150),(420,196)]; i.add(f(tube(p,[50,40,34,28,20,10])),['emerald','leaf','moss'],[f(l) for l in across(p,[.3,.6],90)],group='emerald')
        i.put(leaf(),256+s*212,84,130,s*30,cuts=False)
    d=circ(256,330,200).intersection(box(0,0,512,460)); i.add(d,['ice','lilac','lilac','violet','violet','purple'],rays(*c,[-150,-120,-90,-60,-30]),group='violet')
    i.add(circ(256,400,156).intersection(box(0,0,512,460)),['cream','straw','gold'],rays(256,400,[-150,-90,-30]),group='gold')
    i.put(figure('cast',tunic=('azure','cobalt','cobalt'),cloak=('ruby','wine')),250,346,280,cuts=False); return i.add(S([(40,480,1),(140,462),(256,456),(372,462),(472,480,1),(400,504),(256,510),(112,504)]),['leather','brown','umber'],[V((180,440),(170,520)),V((330,440),(340,520))])
def padlock(body=('straw','gold','amber','brown'),sh=('cream','steel','slate'),glow=None,band='amber'):
    i=Icon(focus=(170,240)); T=lambda g:tilt(g,-10)
    p=[(146,270),(146,150),(190,66),(256,46),(322,66),(366,150),(366,270)]; i.add(T(tube(p,60)),list(sh),[T(l) for l in across(p,[.2,.42,.62,.82],100)],group='steel')
    B=S([(96,226,1),(256,212),(416,226,1),(430,360),(390,452),(256,504),(122,452),(82,360)]); i.add(T(B),list(body),[T(l) for l in rays(256,350,[-140,-90,-40,10,55,90,125,170])],group=body[1])
    i.add(T(B.difference(B.buffer(-34))),[band,body[0],band],[T(l) for l in rays(256,350,[-120,-60,0,60,120,180])],group=body[1])
    k=unary_union([circ(256,326,42),Polygon([(240,340),(272,340),(294,440),(218,440)])]); i.add(T(k.buffer(20)),glow[1] if glow else 'gold',group=glow[1] if glow else 'cream'); i.add(T(k),glow[0] if glow else 'night'); 
    if not glow:
        for x in(130,382): i.add(T(circ(x,262,15)),'cream',group=body[1])
    return i
def padlock_arcane():
    i=padlock(('sky','azure','cobalt','purple'),('cream','straw','gold','amber'),('cream','gold'),'violet'); i.f=(256,330)
    i.put(spark(),92,86,150,cuts=True); i.put(spark(('cream','cream','ice','ice')),440,120,90,cuts=False); return i
def banish():
    i=Icon(focus=(330,310)); i.put(portal(('cream','lilac','violet','purple','indigo')),310,310,400); i.put(figure('fall',tunic=('straw','gold','amber'),legs=('sky','azure'),cloak=None,skin=('tan','bronze'),hair=('umber','brown')),206,196,400,28,cuts=False)
    for x,y,s in((430,60,90),(60,440,80)): i.put(spark(),x,y,s,cuts=False)
    return i
def lighthouse():
    i=Icon(focus=(236,110))
    i.add(Polygon([(250,110),(512,20),(512,210)]),['cream','straw','gold'],[V((340,0),(340,300)),V((430,0),(430,300)),V((250,110),(520,112))],group='straw'); i.add(Polygon([(230,110),(0,52),(0,176)]),['straw','gold'],[V((110,0),(110,300))],group='straw')
    i.add(Polygon([(176,168),(300,168),(350,450),(126,450)]),['cream','ruby','cream','wine','bone'],[bow((100,y),(400,y),-.05) for y in(222,282,342,402)]+[line((252,160),(262,460))],group='cream',order=lambda q:round((q.centroid.y-168)/58))
    P2=[]
    for k,(p,c,g) in enumerate(i.p):
        if g=='cream': r=int(max(0,(p.centroid.y-168))//58); c=(('cream','bone') if r%2==0 else ('ruby','wine'))[p.centroid.x>250]; g=c if r%2==0 else 'ruby'; g='cream' if r%2==0 else 'ruby'
        P2.append((p,c,g))
    i.p=P2; i.add(arch(216,344,262,452),'night'); 
    i.add(S([(156,150,1),(320,150,1),(306,186,1),(170,186,1)]),['gold','amber'],[V((238,130),(238,200))]); i.add(box(186,74,290,150),['cream'],[],group='gold'); i.add(box(186,74,204,150).union(box(272,74,290,150)),'amber',group='gold')
    i.add(S([(164,82,1),(200,40),(238,6,1),(276,40),(312,82,1)]),['rose','ruby','wine'],[line((238,0),(230,90)),line((238,0),(276,90))],group='ruby')
    i.add(S([(30,470,1),(80,420),(130,430),(170,400),(250,440),(330,410),(400,436),(450,470,1),(440,500),(60,500)]),['stone','rock','storm'],[line((160,390),(150,520)),line((256,420),(270,520)),line((350,400),(360,520))],group='rock')
    return i.add(S([(6,476,1),(60,452),(110,480),(170,456),(230,484),(300,456),(360,484),(430,454),(506,474,1),(470,510,1),(40,510,1)]),['aqua','sky','azure','teal'],[V((120,440),(130,520)),V((250,440),(240,520)),V((380,440),(390,520))],group='azure')
def shield_reflect():
    i=Icon(focus=(170,210)); i.put(shield(('straw','gold','gold','amber'),('rose','ruby','ruby','wine'),None),336,268,430,16)
    p=[(196,214),(110,130),(10,20)]; i.add(tube(p,[60,48,6]),['cream','sky','azure'],across(p,[.3,.6],90),group='sky')
    q=[(196,240),(130,330),(70,420)]; i.add(tube(q,[56,44,40]),['cream','sky','azure'],across(q,[.4],80),group='sky'); i.add(Polygon([(14,496),(26,372),(130,444)]),['sky','azure'],[V((14,496),(90,396))],group='sky')
    i.put(burst(0,0,30,110,('straw','gold','cream'),12,.62),200,224,230); return i.add(circ(200,224,46),'cream',group='gold')
def halo(i,x,y,rx,ry,w=26): return i.add(ring_(x,y,rx,rx-w,ry,ry-w*.72),['cream','straw','gold','amber'],rays(x,y,[-150,-60,30,120]),group='gold')
def angel_wings():
    """a holy pendant on sheltering wings: a heart kept safe in gold"""
    i=Icon(focus=(230,240)); i.put(wing(),206,476,450,34,grip=True,cuts=False); i.put(wing(),306,476,450,-34,flip=True,grip=True,cuts=False)
    i.add(circ(256,300,150),['cream','straw','gold','amber','amber'],rays(256,300,range(-80,280,45)),group='gold')
    i.add(circ(256,300,106),['sky','azure','azure','cobalt'],rays(256,300,[0,90,180,270]),group='azure'); i.put(heart(('pink','rose','ruby','ruby','wine'),False),256,306,146,cuts=True); return i
def angel_outfit():
    i=Icon(focus=(230,170)); i.put(wing(),200,470,420,20,grip=True); i.put(wing(),312,470,420,-20,flip=True,grip=True)
    i.add(circ(256,170,146),['cream','straw','gold','amber'],rays(256,170,range(-150,30,30)),group='gold')
    return i.put(bust(('peach','tan'),('brown','copper'),('cream','ice','sky')),256,330,360)
def hell_crosses():
    i=Icon(focus=(230,220)); G=star(256,256,262,150,4,-45)
    i.add(G,['straw','gold','amber','flame'],rays(256,256,[45+90*k+d for k in range(4) for d in(-16,0,16)]),group='gold')
    arm=P("M226 232C218 150 200 80 166 6L346 6C312 80 294 150 286 232Z")
    for k in range(4): i.add(tilt(arm,90*k),[['cream','ice'],['ice','sky'],['sky','azure'],['cream','ice']][k],[tilt(V((256,-20),(256,256)),90*k)],group='ice')
    i.add(circ(256,256,78),['gold','amber','gold'],rays(256,256,[-90,30,150]),group='gold'); i.add(circ(256,256,52),['rose','ruby','wine'],[bow((200,262),(320,250),.12)],group='ruby'); return i.add(circ(238,236,13),'cream')
def magic_ring(R=212,cols=('lilac','violet','violet','purple'),st=('straw','gold','amber'),n=5,k=.42,inner=('indigo','purple')):
    q=Icon(focus=(190,160)); q.add(circ(256,256,R),list(cols),rays(256,256,range(0,360,40)),group=cols[1]); q.add(circ(256,256,R-42),list(inner),rays(256,256,[-90+360/n*j+180/n for j in range(n)]),group=inner[-1])
    q.add(star(256,256,R-30,(R-30)*k,n),list(st),rays(256,256,[-90+360/n*j for j in range(n)]),group='gold'); return q
def dispel():
    i=Icon(focus=(256,200)); q=magic_ring()
    z=[(300,-10),(250,90),(296,150),(226,250),(280,320),(220,400),(250,530)]; A=Polygon(z+[(-50,530),(-50,-10)]); B=Polygon(z+[(560,530),(560,-10)])
    panes(i,q,A,lambda g:move(tilt(g,-9),-44,8)); panes(i,q,B,lambda g:move(tilt(g,9),44,-4))
    for x,y,s,r in((262,40,70,20),(330,30,44,-30),(236,470,60,200),(300,486,40,140)): i.add(tilt(Polygon([(x-s*.3,y+s*.5),(x,y-s*.6),(x+s*.35,y+s*.3)]),r,(x,y)),'lilac',group='violet')
    return i.put(spark(('cream','cream','straw','cream')),258,256,210,14,cuts=True)
def forbiddance():
    i=Icon(focus=(256,250)); O=arch(56,10,456,470); i.add(O,['fog','stone','stone','rock','rock'],rays(256,210,[-165,-140,-115,-90,-65,-40,-15])+[V((0,y),(512,y)) for y in(230,310,390)],group='stone')
    D=arch(114,70,398,470); i.add(D,['wood','leather','brown','umber'],[V((x,0),(x,512)) for x in(185,256,327)],group='brown')
    for a,b in(((130,130),(382,440)),((382,130),(130,440))): i.add(tube([a,b],34),['straw','gold','amber'],across([a,b],[.25,.75],60),group='gold')
    i.add(circ(256,286,104),['gold','amber','gold','amber'],rays(256,286,range(20,380,60))); i.add(circ(256,286,72),['ruby','wine'],rays(256,286,[0,180])); i.put(eye(('lime','leaf'),'slit',None,'cream'),256,286,136,cuts=False); 
    return i.add(S([(26,462,1),(486,462,1),(502,506,1),(10,506,1)]),['fog','stone','rock'],[V((170,440),(166,520)),V((340,440),(346,520))])
def breaking_chain():
    i=Icon(focus=(200,90))
    for s in(1,-1):
        f=mirror if s<0 else (lambda g:g)
        g=tilt(ring_(432,404,82,42,54,22),24,(432,404)); i.add(f(g),['ice','steel','slate'],[f(l) for l in rays(432,404,[-60,60,180])],group='steel')
        h=tilt(ring_(474,250,66,34,46,18).difference(box(440,250,500,330)),-60,(474,250)); i.add(f(h),['cream','steel','slate'],[f(l) for l in rays(474,250,[-150,-60])],group='steel')
    i.add(S([(184,300,1),(328,300,1),(342,520,1),(170,520,1)]),['peach','tan'],[line((262,300),(250,520))]); i.put(fist(('peach','tan'),None),256,160,320)
    i.add(S([(144,346,1),(368,346,1),(376,456,1),(136,456,1)]),['cream','ice','steel','slate'],[V((206,330),(202,470)),V((312,330),(318,470))],group='steel'); i.add(circ(256,401,26),'gold')
    for x in(66,446): i.put(spark(('cream','cream','straw','straw')),x,326,96,cuts=False)
    return i
def orbital():
    i=Icon(focus=(330,170)); i.put(comet(),410,104,250); 
    i.put(bolt(),86,120,250,-58,cuts=True); i.add(circ(256,300,206),['ice','sky','azure','azure','cobalt'],rays(256,300,range(-80,280,36)),group='sky'); i.add(circ(256,300,168),['sky','azure','azure','cobalt','cobalt'],rays(256,300,[-125,-55,0,60,120,180]),group='azure')
    i.put(figure('cast',tunic=('gold','amber','amber'),legs=('violet','purple'),skin=('tan','bronze'),cloak=('ruby','wine'),belt='cream'),250,306,290); 
    i.add(S([(110,240),(130,186),(176,150),(190,166),(150,210),(134,250)]),'cream',group='sky'); return i
def star_altar():
    i=Icon(focus=(256,220)); i.put(flame(('amber','flame','ruby','wine'),('gold','amber','flame')),256,220,560)
    i.add(S([(136,470,1),(126,270),(150,140),(206,96),(300,84),(366,134),(388,270),(376,470,1)]),['fog','stone','stone','rock','storm'],[line((100,220),(180,210),(200,70)),line((420,210),(330,210),(300,60)),line((90,380),(180,350),(190,490)),line((420,370),(330,350),(320,490)),V((256,300),(256,480))],group='stone')
    i.add(circ(256,252,114),['rose','ruby','ruby','wine'],rays(256,252,[-60,0,60,120,180,240]),group='ruby')
    i.add(star(256,252,112,40,6),['straw','gold','amber'],rays(256,252,[-90,-30,30,90,150,210]),group='gold'); i.add(circ(256,252,26),'cream',group='gold')
    return i.add(S([(60,452,1),(452,452,1),(490,508,1),(22,508,1)]),['stone','rock','storm'],[V((190,440),(180,520)),V((322,440),(332,520))],group='stone')
def regeneration(cols=('mint','leaf','emerald','moss')):
    i=Icon(focus=(190,140))
    for k in range(3):
        p=[polar(256,256,r,t+120*k-60) for r,t in((70,-30),(150,16),(205,68),(236,128))]; i.add(tube(p,[70,112,84,4]),list(cols),across(p,[.3,.52,.74],150,.12),group='leaf')
    i.add(circ(256,256,100),['straw','gold','amber'],rays(256,256,range(-90,270,60)),group='gold'); return i.put(heart(),256,262,158)
def guarded_tower():
    i=Icon(focus=(200,160)); 
    i.add(Polygon([(142,170),(370,170),(396,450),(116,450)]),['fog','stone','stone','rock','rock'],[bow((90,y),(420,y),-.04) for y in(240,310,380)]+[V((200,160),(190,240)),V((320,160),(326,240)),V((190,380),(180,460)),V((330,380),(336,460))],group='stone')
    C=Polygon([(100,186),(84,110),(84,40),(142,40),(142,82),(200,82),(200,40),(312,40),(312,82),(370,82),(370,40),(428,40),(428,110),(412,186)]); i.add(C,['cream','fog','stone','rock'],[V((60,122),(460,122)),V((170,60),(170,122)),V((256,20),(256,122)),V((342,60),(342,122)),V((210,122),(210,200)),V((302,122),(302,200))],group='fog')
    for s in(1,-1): f=mirror if s<0 else (lambda g:g); i.add(f(arch(340,214,366,266)),'gold')
    i.put(shield(),256,310,250)
    for x,y,s in((92,470,170),(420,470,170),(256,486,190)): i.put(cloud(('ice','lilac','violet','purple')),x,y,s,cuts=True)
    return i
def imprisonment():
    i=Icon(focus=(180,110)); i.put(gem(('cream','lilac','violet','purple','indigo','purple')),256,266,500,cuts=False)
    for a,b in(((14,410),(498,80)),((14,80),(498,410))): i.put(chain([a,b],150,('cream','steel')),256,245,600,cuts=False)
    q=Icon(focus=(170,240)); p=[(156,270),(156,150),(200,76),(256,56),(312,76),(356,150),(356,270)]; q.add(tube(p,62),['cream','ice','steel'],across(p,[.3,.7],100),group='steel'); q.add(S([(188,240,1),(188,150),(256,90),(324,150),(324,240,1)]),'night',group='night')
    B=S([(96,226,1),(256,212),(416,226,1),(430,360),(390,452),(256,504),(122,452),(82,360)]); q.add(B,['straw','gold','amber'],rays(256,350,[-90,30,150]),group='gold'); q.add(unary_union([circ(256,322,48),Polygon([(234,340),(278,340),(304,456),(208,456)])]),'night')
    return panes(i,q,None,lambda g:move(grow(g,.72),0,-22))
G1={'spell-book':spell_book,'heart-plus':heart_plus,'ringing-bell':ringing_bell,'circle-cage':antilife,'padlock':padlock,'padlock~arcane':padlock_arcane,'interstellar-path':banish,'lighthouse':lighthouse,'shield-reflect':shield_reflect,'angel-wings':angel_wings,
 'hell-crosses':hell_crosses,'own-dispel-magic':dispel,'own-forbiddance':forbiddance,'breaking-chain':breaking_chain,'orbital':orbital,'star-altar':star_altar,'regeneration':regeneration,'guarded-tower':guarded_tower,'triple-lock':imprisonment,'angel-outfit':angel_outfit}
# ------------------------------------------------------------------ group 2
def remedy():
    """apothecary's flask: healing herbs in mint-green cordial"""
    i=Icon(focus=(190,250)); B=S([(180,140,1),(332,140,1),(344,190),(440,240),(452,300),(452,450),(410,500),(102,500),(60,450),(60,300),(72,240),(168,190)])
    i.add(B,['ice','aqua','sky','teal'],rays(256,330,[-150,-90,-30,20,90,160]),group='ice'); i.add(B.buffer(-34).intersection(box(0,236,512,512)),['mint','leaf','leaf','emerald','emerald'],[bow((40,360),(470,350),.04),V((170,200),(160,512)),V((342,200),(352,512))],group='leaf')
    i.add(S([(158,96,1),(354,96,1),(362,150,1),(150,150,1)]),['gold','straw','amber'],[V((220,80),(218,160)),V((292,80),(294,160))],group='gold'); i.add(S([(192,16),(320,16),(330,100,1),(182,100,1)]),['wood','brown'],[V((262,0),(258,120))],group='wood')
    g=cross(256,360,84,30); i.add(g.buffer(13,join_style=2),'moss'); i.add(g,'cream',group='cream')
    i.put(leaf(),424,170,170,42); i.put(leaf(('leaf','emerald','moss')),470,262,140,82,cuts=False); return i
def armor_vest():
    """breastplate made of force"""
    i=Icon(focus=(200,150)); 
    for k in(0,1):
        f=mirror if k else (lambda g:g)
        i.add(f(S([(170,92),(90,86),(28,150),(16,250,1),(70,268),(130,230)])),['lilac','violet'],[f(bow((20,180),(150,170),.12))],group='violet')
        i.add(f(S([(256,480,1),(110,430,1),(74,506,1),(170,540),(256,560,1)])),['violet','purple'],[f(V((180,430),(160,560)))],group='purple')
    B=S([(150,60,1),(196,116),(256,132),(316,116),(362,60,1),(396,130),(384,220),(410,290),(376,390),(390,446,1),(256,476),(122,446,1),(136,390),(102,290),(128,220),(116,130)])
    i.add(B,['ice','ice','sky','sky','azure','azure','cobalt'],[line((256,100),(262,280),(256,490)),line((90,280),(180,310),(256,270)),line((422,280),(332,310),(256,270)),bow((100,392),(412,392),-.04)],group='sky')
    i.add(S([(138,66,1),(170,40),(200,92),(256,112),(312,92),(342,40),(374,66,1),(330,140),(256,162),(182,140)]),['straw','gold','amber'],[V((256,90),(256,180))],group='gold')
    i.put(spark(),256,264,190,cuts=True); return i.add(tube([(120,446),(256,474),(392,446)],36),['gold','amber','gold'],[V((210,420),(206,500)),V((302,420),(306,500))],group='gold')
def candle(i,x,y,h,w=34):
    i.add(box(x-w/2,y-h,x+w/2,y),['cream','paper'],[],group='cream'); i.put(flamelet(('flame','gold','cream')),x,y-h-w*1.05,w*2.5,cuts=False)
def magic_circle():
    """ritual circle on the ground, a candle at every point of the star"""
    i=Icon(focus=(256,330)); c=(256,320); E=lambda r,a:(256+r*math.cos(math.radians(a)),320+.58*r*math.sin(math.radians(a)))
    i.add(circ(*c,250,146),['lilac','violet','violet','purple'],[V(c,E(400,a)) for a in range(18,378,36)],group='violet'); i.add(circ(*c,200,114),['purple','indigo','purple'],[V(c,E(400,a)) for a in range(-54,300,72)],group='purple')
    st=Polygon([E(214 if k%2==0 else 84,-90+36*k) for k in range(10)]); i.add(st,['cream','straw','gold','gold','amber'],[V(c,E(400,-90+72*k)) for k in range(5)],group='gold')
    for k,h in((0,90),(1,96),(4,96),(2,104),(3,104)): x,y=E(222,-90+72*k); candle(i,x,y+12,h,40)
    return i
def mind_blank():
    i=Icon(focus=(230,170)); i.put(profile(('peach','peach','tan'),('umber','brown'),'cobalt',mind='violet'),256,256,480); i.put(shield(('straw','gold','amber'),('aqua','sky','azure','azure')),244,172,250,-6); return i
def nondetection():
    """the scrying eye is barred: a blessed ribbon tied over it"""
    i=Icon(focus=(200,170)); i.put(eye(pupil='round'),256,256,500); p=[(30,440),(150,346),(256,256),(362,166),(482,72)]
    i.add(tube(p,[112]*5).buffer(0),['straw','gold','amber'],across(p,[.2,.4,.6,.8],180),group='gold')
    return i.add(tube([(6,460)]+p[1:-1]+[(506,52)],[72]*5),['rose','ruby','ruby','ruby','wine'],across(p,[.12,.34,.5,.66,.88],140),group='ruby')
def footprint():
    """a footprint that turns into falling leaves"""
    i=Icon(focus=(260,150)); T=lambda g:tilt(g,14)
    F=S([(200,120),(290,110),(350,170),(350,250),(316,320),(320,400),(290,480),(220,490),(176,430),(190,350),(160,260),(160,170)])
    i.add(T(F),['lilac','violet','violet','purple','purple'],[T(line((140,230),(250,250),(370,220))),T(line((150,330),(250,320),(340,340))),T(line((250,90),(256,250))),T(line((160,420),(250,410),(340,420)))],group='violet')
    for x,y,r in((186,66,30),(248,42,27),(302,52,24),(346,82,21),(380,122,18)): i.add(T(circ(x,y,r,r*1.15)),'lilac',group='violet')
    for x,y,s,r in((90,300,170,-50),(120,440,130,-110),(440,330,170,50),(400,460,140,120),(60,150,110,-20)): i.put(leaf(('lime','leaf','emerald','moss')),x,y,s,r,cuts=False)
    return i
def pentacle():
    """five-pointed star in a circle of power"""
    i=Icon(focus=(190,150)); q=star(256,268,252,96,5); i.add(ring_(256,268,214,166),['lilac','violet','violet','purple'],rays(256,268,range(-90,270,36)),group='violet'); i.add(circ(256,268,166),['purple','violet','purple'],rays(256,268,range(-54,300,72)),group='purple')
    o=[polar(256,268,250,-90+72*k) for k in range(5)]
    for k in range(5):
        a,b=o[k],o[(k+2)%5]; i.add(cap(*a,*b,40).intersection(star(256,268,300,119,5).buffer(4)),[['cream','straw'],['straw','gold'],['gold','amber'],['gold','amber'],['cream','gold']][k],across([a,b],[.38,.62],60,0),group='gold')
    for x,y in o: i.add(circ(x,y,30),['cream'],group='gold')
    return i.add(circ(256,268,40),['rose','ruby'],[bow((200,274),(310,262),.1)],group='ruby')
def sanctum():
    """timbered house under a sealed dome"""
    i=Icon(focus=(256,340)); i.add(circ(256,300,246).intersection(box(0,0,512,470)),['lilac','violet','violet','purple','purple'],rays(256,470,[-160,-140,-118,-90,-62,-40,-20]),group='violet')
    i.add(box(330,120,372,220),['rock'],[]); W=S([(130,270,1),(382,270,1),(382,472,1),(130,472,1)]); i.add(W,['cream','paper','straw'],[],group='cream')
    for g in(box(130,270,154,472),box(358,270,382,472),box(130,340,382,362),Polygon([(154,362),(176,362),(216,472),(192,472)]),Polygon([(358,362),(336,362),(296,472),(320,472)])): i.add(g,'brown',group='brown')
    i.add(arch(212,366,300,472),['leather','brown'],[V((256,340),(256,480))],group='brown')
    for x in(170,292): i.add(box(x,284,x+50,334),'gold',group='gold')
    i.add(S([(256,96,1),(424,282,1),(396,304,1),(116,304,1),(88,282,1)]),['rose','ruby','ruby','wine'],[bow((60,232),(450,232),-.04),V((256,90),(256,232)),V((190,232),(180,310)),V((322,232),(332,310))],group='ruby')
    i.add(circ(256,198,26),'straw',group='gold'); return i.add(S([(4,470,1),(256,452),(508,470,1),(480,506),(32,506)]),['leaf','emerald','moss'],[V((170,440),(160,520)),V((342,440),(352,520))],group='emerald')
def energy_shield():
    """shield of five energies: fire, cold, acid, thunder, and the bolt between them"""
    i=Icon(focus=(180,130)); G=S([(256,10,1),(330,44),(470,40,1),(452,120),(470,210),(420,360),(256,504,1),(92,360),(42,210),(60,120),(42,40,1),(182,44)])
    i.add(G,['straw','gold','amber'],rays(256,230,range(-70,290,45)),group='gold'); q=G.buffer(-38)
    for c,b in((['rose','flame','ruby'],box(0,0,256,240)),(['ice','sky','azure'],box(256,0,512,240)),(['lime','leaf','emerald'],box(0,240,256,512)),(['lilac','violet','purple'],box(256,240,512,512))):
        x=q.intersection(b); a=x.centroid; i.add(x,c,rays(256,240,[math.degrees(math.atan2(a.y-240,a.x-256))+d for d in(-14,14)]),group=c[1])
    return i.put(bolt(('cream','cream','straw','straw')),256,250,400,8,cuts=True)
def surrounded_shield():
    """a kneeling warrior behind a blessed shield; dark claws break on its light"""
    i=Icon(focus=(330,250)); 
    for y,r in((60,28),(190,8),(310,-10),(440,-28)): p=[(560,y-20),(500,y+6),(424,250+(y-250)*.66)]; i.add(tube(p,[84,62,3]),['purple','violet'],across(p,[.45],100),group='violet')
    c=S([(270,40,1),(360,90),(404,250),(360,410),(270,470,1),(326,370),(346,250),(326,130)]); i.add(c,['cream','straw','straw','gold','gold'],rays(180,250,[-32,-11,11,32]),group='gold')
    i.put(figure([(170,120),(160,184),(110,320),(250,240),(300,250),(170,260),(280,290),(240,340),(240,470),(120,430),(10,470)],tunic=('sky','azure','cobalt'),cloak=('ruby','wine')),140,290,390,cuts=False)
    i.put(round_shield(('straw','gold','amber'),('cream','ice','sky'),'gold'),282,300,250); return i
def healing_shield():
    i=Icon(focus=(180,150)); G=S([(256,40),(340,14,1),(400,64),(486,90,1),(452,190),(470,300),(380,420),(256,500,1),(132,420),(42,300),(60,190),(26,90,1),(112,64),(172,14,1)])
    i.add(G,['cream','straw','gold','amber'],rays(256,250,[-130,-90,-50,-15,20,60,120,160,195]),group='gold'); i.add(G.buffer(-40),['mint','leaf','leaf','emerald','emerald','moss'],rays(256,240,[-135,-90,-45,0,45,90,135,180]),group='leaf')
    g=cross(256,240,112,40); i.add(g.buffer(16,join_style=2),'moss'); i.add(g,['cream','paper'],[],group='cream'); return i
def key(cols=('cream','straw','gold','amber')):
    a=Part(grip=(256,500)); a.add(box(232,190,280,500),list(cols[1:]),[V((200,280),(300,280)),V((200,390),(300,390))],group='gold')
    for y,w in((400,84),(460,64)): a.add(box(274,y,280+w,y+42),cols[2],group='gold')
    a.add(ring_(256,110,104,56),list(cols),rays(256,110,[-90,-20,50,130,200]),group='gold'); return a.add(box(204,196,308,236),['rose','ruby'],[V((256,190),(256,240))],group='ruby')
def remove_curse():
    """a golden key opens the cursed lock"""
    i=Icon(focus=(230,300)); p=[(210,250),(206,130),(262,50),(346,44),(400,110),(410,170)]; i.add(tube(p,56),['ice','steel','slate'],across(p,[.22,.45,.7],100),group='steel')
    B=S([(160,230,1),(310,216),(460,230,1),(484,350),(430,470),(310,506),(190,470),(136,350)]); i.add(B,['violet','purple','purple','indigo'],rays(310,350,[-150,-90,-30,30,90,150]),group='purple'); i.add(B.difference(B.buffer(-32)),['lilac','violet','violet'],rays(310,350,[-120,-60,0,60,120,180]),group='violet')
    i.add(star(310,350,120,52,8,-90),['straw','gold','amber','gold'],rays(310,350,[-90,0,90,180]),group='gold'); i.put(key(),322,338,400,52,grip=True)
    for x,y,z in((466,60,100),(70,250,90)): i.put(spark(('cream','cream','straw','straw')),x,y,z,cuts=False)
    return i
def checked_shield():
    i=Icon(focus=(170,130)); G=S([(40,30,1),(256,44),(472,30,1),(474,230),(410,390),(256,504,1),(102,390),(38,230)]); T=lambda g:tilt(g,-8)
    i.add(T(G),['straw','gold','amber','brown'],[T(l) for l in rays(256,240,[-110,-70,-20,20,70,110,160,200])],group='gold'); q=G.buffer(-36)
    for k,b in enumerate((box(0,0,256,240),box(256,0,512,240),box(0,240,256,512),box(256,240,512,512))):
        w=k in(0,3); i.add(T(q.intersection(b)),['cream','ice','steel'] if w else ['rose','ruby','wine'],[T(l) for l in rays(256,240,[(-155,-65,155,65)[k]+0,(-120,-25,115,25)[k]])],group='ice' if w else 'ruby')
    i.add(T(circ(256,240,58)),['straw','gold','amber'],[T(l) for l in rays(256,240,[-90,30,150])],group='gold'); return i.add(T(circ(248,232,20)),'cream',group='gold')
def temple():
    i=Icon(focus=(256,300)); i.put(burst(256,190,100,256,('straw','gold','amber'),20,.7),256,170,560); i.p=[(p,c,g) for p,c,g in i.p if p.centroid.y<170]
    i.add(box(80,200,432,420),['cream','straw','gold','amber'],rays(256,400,[-150,-125,-100,-80,-55,-30]),group='gold')
    for x in(96,176,336,416): i.add(S([(x-26,196,1),(x+26,196,1),(x+22,420,1),(x-22,420,1)]),['cream','ice','steel'] if x<256 else ['ice','steel','slate'],[V((x+4,180),(x+4,440)),bow((x-40,310),(x+40,310),.05)],group='ice')
    for x in(96,176,336,416): i.add(box(x-36,188,x+36,214),'cream',group='ice')
    i.add(S([(256,40,1),(490,170,1),(490,196,1),(22,196,1),(22,170,1)]),['cream','ice','steel','steel','slate'],[V((0,168),(512,168)),V((170,168),(176,200)),V((342,168),(336,200))],group='ice'); i.add(Polygon([(256,72),(410,158),(102,158)]),['azure','cobalt'],rays(256,130,[180,90,0,-90]),group='azure'); i.put(sun(),256,122,96,cuts=False)
    for y,w in((410,220),(446,250)): i.add(box(256-w,y,256+w,y+40),['cream','fog','stone'],[V((256-w*.35,y-5),(256-w*.35,y+45)),V((256+w*.35,y-5),(256+w*.35,y+45))],group='fog')
    i.put(flamelet(('flame','gold','cream')),256,336,130,cuts=False); return i
def winged_shield():
    i=Icon(focus=(220,170)); i.put(wing(),200,460,420,24,grip=True); i.put(wing(),312,460,420,-24,flip=True,grip=True)
    G=S([(256,40,1),(330,84),(390,84,1),(396,230),(350,360),(256,460,1),(162,360),(116,230),(122,84,1),(182,84)]); i.add(G,['cream','straw','gold','amber'],rays(256,230,[-125,-90,-55,-10,45,90,135,190]),group='gold'); i.add(G.buffer(-32),['rose','ruby','ruby','wine'],rays(256,230,[-135,-45,45,135]),group='ruby')
    return i.put(sun(),256,226,190,cuts=False)
def rock_golem():
    return auto('rock-golem',['stone','rock','rock'],['fog','stone','stone','rock'],focus=(200,120),panes=16,hole={0:'gold',1:'gold'},part={3:['cream','fog','stone'],0:['rock','storm'],8:'leaf',9:'lime',5:['fog','stone'],4:['stone','rock']},region=[(star(256,262,60,30,4),['gold','amber'])])
def heptagram():
    """a sign that kills: burning seven-pointed star around an eye"""
    i=Icon(focus=(256,256)); o=[polar(256,262,250,-90+360/7*k) for k in range(7)]; i.add(circ(256,262,176),['wine','ruby','wine'],rays(256,262,[-90+360/7*(k+.5) for k in range(7)]),group='wine')
    for k in range(7): a,b=o[k],o[(k+3)%7]; i.add(cap(*a,*b,30).intersection(star(256,262,330,104,7).buffer(3)),['straw','gold','amber','flame'] if k%2 else ['cream','gold','amber'],across([a,b],[.36,.64],60,0),group='gold')
    i.add(circ(256,262,92),['gold','amber'],rays(256,262,range(0,360,60)),group='gold'); i.put(eye(('flame','ruby'),'slit',None,'cream'),256,262,166,cuts=False); return i
def bonded_rings():
    i=Icon(focus=(170,130)); 
    def R(x,y,m,r=138,w=44): i.add(ring_(x,y,r,r-w),m,rays(x,y,range(10,360,45)),group=m[1])
    R(176,310,['cream','straw','gold','amber','gold','amber']); R(336,226,['cream','ice','steel','sky','steel','slate'])
    over=circ(176,310,140).difference(circ(176,310,92)).intersection(box(200,170,330,300)); q=Icon(focus=(170,130)); q.add(ring_(176,310,138,94),['gold','amber'],rays(176,310,range(10,360,45)),group='straw'); panes(i,q,circ(282,230,62))
    i.put(gem(('cream','pink','rose','ruby','wine','wine')),92,190,130,-46,cuts=False); i.put(gem(),424,112,130,42,cuts=False); return i.put(spark(),254,64,120,cuts=False)
G2={'remedy':remedy,'armor-vest':armor_vest,'pentagram-rose':magic_circle,'own-mind-blank':mind_blank,'sight-disabled':nondetection,'footprint':footprint,'pentacle':pentacle,'family-house':sanctum,'lightning-shield':energy_shield,'surrounded-shield':surrounded_shield,
 'healing-shield':healing_shield,'unlocking':remove_curse,'checked-shield':checked_shield,'greek-temple':temple,'winged-shield':winged_shield,'rock-golem':rock_golem,'heptagram':heptagram,'linked-rings':bonded_rings}
# ------------------------------------------------------------------ group 3
ACID=('cream','lime','leaf','emerald')
def acid_splash():
    """a hurled glob of acid, stringy at the back, bubbling inside"""
    i=Icon(focus=(170,300))
    i.add(S([(190,500),(80,470),(16,370),(30,250),(110,170),(190,130),(240,60),(296,10),(340,30),(320,90),(284,150),(310,180),(390,130),(466,90),(500,124),(476,170),(400,220),(350,270),(370,300),(430,300),(470,324),(452,364),(390,370),(340,400),(280,470)]),['leaf','leaf','emerald','emerald','moss'],[line((20,170),(120,230),(180,120)),line((230,180),(300,150),(360,130),(320,40)),line((290,230),(360,190),(420,240)),line((420,90),(430,150),(470,230)),line((310,340),(370,330),(400,400)),line((300,360),(330,420),(330,500)),line((60,480),(110,410),(150,520)),line((260,70),(290,90),(360,90))],group='emerald')
    i.add(S([(180,450),(90,420),(60,340),(84,250),(160,200),(250,190),(310,250),(306,350),(260,420)]),['straw','lime','lime','leaf'],[line((40,320),(160,310),(340,240)),line((160,310),(190,380),(180,470)),line((150,180),(190,240),(200,310))],group='lime')
    for x,y,r in((124,266,27),(238,286,34),(126,372,25),(236,378,22)): i.add(circ(x,y,r),'cream',group='cream')
    for x,y,s,r in((440,460,84,-50),(440,226,70,60),(410,30,70,40)): i.put(drop(('cream','lime','leaf','emerald')),x,y,s,r,cuts=False)
    return i
def tentacles(cols=('lilac','violet','purple','indigo')):
    i=Icon(focus=(200,120)); 
    def T(p,w,side,n):
        i.add(tube(p,w),list(cols),across(p,[.2,.4,.6,.8],160,.12),group='violet'); l=line(*p)
        for k in range(n):
            t=.12+.72*k/n; a,b=l.interpolate(t,True),l.interpolate(t+.02,True); d=math.hypot(b.x-a.x,b.y-a.y); W=w[0]+(w[-1]-w[0])*t; r=max(9,W*.17); i.add(circ(a.x-(b.y-a.y)/d*side*W*.24,a.y+(b.x-a.x)/d*side*W*.24,r),'pink',group='pink')
    T([(390,470),(480,380),(410,280),(480,180),(420,110),(380,150)],[84,72,58,44,28,12],-1,5)
    T([(130,470),(40,380),(110,290),(30,190),(80,110),(126,140)],[84,72,58,44,28,12],1,5)
    T([(256,480),(330,370),(200,260),(290,130),(210,30),(150,66)],[120,104,84,62,36,12],1,6)
    return i.add(S([(10,480,1),(70,440),(140,460),(200,430),(270,456),(340,430),(400,460),(450,440),(502,480,1),(420,512),(256,520),(90,512)]),['purple','indigo','purple','violet'],[V((170,420),(160,530)),V((340,420),(350,530))],group='purple')
def call_lightning():
    i=Icon(focus=(250,300)); i.put(branch((110,220),(40,470),50,.2),90,350,250); i.put(branch((400,220),(470,470),50,.2,seed=4),430,350,250); i.put(bolt(),262,350,360,4,cuts=True); i.put(cloud(('ice','steel','slate','storm')),256,160,500,cuts=True); return i
def gas(i,cs,cols,lines): return i.add(unary_union([circ(*c) for c in cs]).buffer(8).buffer(-8),list(cols),lines,group=cols[len(cols)//2])
def cloudkill():
    i=Icon(focus=(256,210)); i=gas(i,[(130,180,96),(250,110,100),(380,170,100),(430,300,76),(80,310,74),(150,410,84),(270,430,76),(390,410,80),(256,280,150)],['straw','lime','lime','leaf','leaf','emerald','emerald','moss'],rays(256,256,[-160,-128,-90,-52,-20,14,48,90,132,168]))
    i.put(skull('lime'),256,250,280,cuts=False)
    for x,y,r in((40,60,30),(470,70,36),(26,470,26)): i.add(circ(x,y,r),'lime',group='leaf')
    return i
def wolf_snarl():
    i=auto('wolf-head',['ice','steel','slate','slate','cobalt'],focus=(330,140),panes=14,hole={0:'gold'},region=[(Polygon([(345,178),(465,166),(465,215),(345,215)]),'cream'),(Polygon([(336,224),(455,212),(455,264),(336,264)]),'cream')])
    i.behind(Polygon([(334,190),(458,176),(452,262),(334,268)]),'wine'); i.mark(circ(300,160,10)); return i.add(S([(448,134,1),(494,132,1),(488,166),(456,164)]),'night',group='night')
def djinni():
    i=Icon(focus=(200,130)); p=[(256,330),(330,400),(220,456),(110,450),(50,380),(100,340)]; i.add(tube(p,[170,130,100,66,36,6]),['cream','ice','aqua','aqua','teal'],across(p,[.2,.36,.54,.72],190,.12),group='aqua')
    p=[(420,470),(380,400),(450,350),(490,390)]; i.add(tube(p,[8,34,30,6]),['ice','aqua'],across(p,[.5],70),group='aqua')
    i.add(S([(130,200),(200,168),(312,168),(382,200),(372,290),(330,360),(182,360),(140,290)]),['sky','azure','azure','cobalt'],[V((256,150),(256,380)),bow((120,300),(400,300),.06)],group='azure')
    i.add(S([(170,330,1),(256,346),(342,330,1),(334,382,1),(256,400),(178,382,1)]),['rose','ruby','wine'],[V((226,320),(222,410)),V((292,320),(296,410))],group='ruby')
    for s in(0,1): f=mirror if s else (lambda g:g); i.add(f(tube([(136,214),(92,290)],[84,66])),'sky' if not s else 'azure',group='azure')
    i.add(tube([(416,292),(300,300),(190,256)],[62,58,40]),['sky','azure'],[V((350,250),(344,350))],group='azure'); i.add(tube([(96,292),(210,304),(326,254)],[64,60,44]),['ice','sky','sky'],[V((150,240),(150,350))],group='sky'); i.add(Polygon([(226,264),(258,256),(276,322),(240,332)]),'gold',group='gold')
    i.add(circ(256,120,62,66),['sky','azure'],[V((256,150),(256,200))],group='azure'); i.add(S([(206,146,1),(256,136),(306,146,1),(290,190),(256,216,1),(222,190)]),'night',group='night')
    i.add(S([(184,106),(190,40),(256,4),(322,40),(328,106),(256,88)]),['cream','straw','gold','amber'],[line((190,40),(260,60),(330,100)),line((256,0),(230,50),(190,110))],group='gold'); i.add(circ(256,72,20),'ruby',group='ruby')
    for x in(232,280): i.mark(S([(x-15,118),(x,110),(x+15,118),(x,126)]),'cream')
    return i
def fey_wing(i,cols,x=256,y=270,k=1,f=(0,1),sq=1,rot=0):
    U=S([(262,268,1),(286,130),(380,30),(484,20,1),(500,130),(430,240),(340,286)]); D=S([(262,276,1),(350,296),(430,350),(440,430),(390,500,1),(330,440),(280,360)])
    for s in f:
        m=mirror if s else (lambda g:g); T=lambda g:move(tilt(grow(m(g),k,(256,270)),rot,(256,270)),x-256,y-270)
        i.add(T(D),[cols[1],cols[2],cols[3]],[T(line((262,270),(360,370),(460,420))),T(line((262,270),(320,390),(340,500)))],group=cols[2])
        i.add(T(U),[cols[0],cols[0],cols[1],cols[2],cols[1],cols[3]],[T(line((262,268),(340,170),(420,0))),T(line((262,268),(400,170),(520,90))),T(line((280,60),(360,130),(400,200),(420,300)))],group=cols[1])
        i.add(T(circ(432,92,22)),'straw',group='gold')
    return i
def fairy_wings():
    i=Icon(focus=(256,250)); fey_wing(i,('cream','mint','pink','violet')); 
    for y,r in((210,22),(256,27),(306,23),(350,17)): i.add(circ(256,y,r,r*1.1),'gold' if r>20 else 'amber',group='gold')
    return i.put(spark(),256,150,120,cuts=True)
def eyes_(i,x,y,d,r):
    for s in(-1,1): i.add(circ(x+s*d,y,r,r*1.25),'cream',group='cream'); i.mark(circ(x+s*d,y+r*.2,r*.5))
def minor_elementals():
    """three small elementals: fire, water, earth"""
    i=Icon(focus=(230,130)); i.put(flame(),256,190,380,cuts=True); i.p=[(p,c,g) for p,c,g in i.p]; eyes_(i,256,250,40,24)
    i.put(drop(('cream','ice','sky','azure')),120,340,320,-8,cuts=True); eyes_(i,132,390,34,20)
    R=S([(270,500,1),(256,430),(286,350),(340,310,1),(400,300),(462,340,1),(496,420),(490,500,1)]); i.add(R,['tan','copper','brown','umber'],[line((240,430),(320,400),(350,290)),line((350,290),(400,360),(510,390)),line((320,400),(380,470),(380,520)),line((400,360),(440,440),(500,460))],group='brown'); eyes_(i,376,420,36,20)
    i.add(Polygon([(330,316),(322,268),(362,302)]),'lime',group='leaf'); return i
def fairy():
    i=Icon(focus=(330,120)); w=Icon(); fey_wing(w,('cream','ice','lilac','violet'),k=1); panes(i,w,None,lambda g:move(tilt(grow(g,.98),-14),-40,-20)); 
    i.put(figure('leap',tunic=('lime','leaf','emerald'),legs=('peach','tan'),skin=('peach','tan'),hair=('copper','brown'),boots='emerald',belt='gold'),268,300,400,-10,cuts=False)
    i.put(spark(),462,110,170,cuts=True)
    for x,y,s in((470,270,70),(420,380,56),(490,20,50)): i.put(spark(('cream','cream','straw','straw')),x,y,s,cuts=False)
    return i
def cornucopia():
    i=Icon(focus=(220,150)); p=[(170,40),(80,30),(36,110),(80,220),(180,290),(270,320)]; i.add(tube(p,[8,44,90,150,210,250]),['cream','straw','gold','amber','amber','wood','brown'],across(p,[.2,.36,.5,.64,.78],320,-.1),group='gold')
    m=lambda g:tilt(g,18,(300,330)); i.add(m(circ(300,330,66,140)),['straw','gold','amber'],[m(V((200,y),(400,y))) for y in(260,330,400)],group='gold'); i.add(m(circ(306,330,38,108)),'umber')
    i.put(leaf(),330,196,150,-10); i.put(leaf(('leaf','emerald','moss')),440,216,130,40,cuts=False)
    for x,y in((370,236),(414,262),(356,284),(402,310),(446,300)): i.add(circ(x,y,30),['lilac','violet','purple','violet','purple'][(x+y)%5],group='violet')
    i.add(circ(312,430,66),['gold','amber','flame'],[bow((250,440),(380,410),.12),bow((300,360),(320,500),.1)],group='amber')
    i.add(circ(420,410,74),['rose','ruby','ruby','wine'],[line((420,330),(400,410),(430,490)),bow((340,420),(500,410),.08)],group='ruby'); i.add(tube([(424,346),(440,316)],[12,16]),'brown'); i.add(S([(380,380),(396,360),(410,366),(392,400)]),'cream',group='ruby')
    i.put(drop(),216,440,120,cuts=False); return i
def doorway():
    """a door that opens on a starry nowhere"""
    i=Icon(focus=(250,170)); O=arch(110,6,500,470); i.add(O,['fog','fog','stone','stone','rock','rock'],rays(305,200,[-165,-140,-115,-90,-65,-40,-15])+[V((0,y),(512,y)) for y in(230,310,390)],group='stone')
    D=arch(166,62,444,470); i.add(D,['lilac','violet','violet','purple','indigo','purple'],[line((150,200),(260,250),(460,180)),line((150,330),(300,360),(460,300)),line((300,40),(290,250),(330,480))],group='purple')
    i.put(moon(),350,170,120,cuts=False); i.put(spark(),256,300,130,cuts=True); i.put(spark(('cream','cream','ice','ice')),388,350,80,cuts=False)
    i.add(S([(166,200,1),(166,470,1),(20,508,1),(20,150),(70,100),(130,90),(162,140)]),['copper','wood','leather','brown'],[V((70,80),(70,520)),V((118,80),(118,520))],group='brown')
    for y in(210,380): i.add(Polygon([(16,y+10),(166,y),(166,y+30),(16,y+44)]),['gold','amber'],[V((92,y-20),(92,y+60))],group='gold')
    return i.add(S([(160,462,1),(500,462,1),(512,506,1),(176,506,1)]),['fog','stone','rock'],[V((280,440),(290,520)),V((390,440),(400,520))],group='stone')
def magic_gate():
    """stepping out of a blue rift"""
    i=Icon(focus=(190,200)); T=lambda g:tilt(g,8,(190,256))
    i.add(T(circ(190,256,170,250)),['cream','straw','gold','amber'],[T(l) for l in rays(190,256,range(0,360,40))],group='gold'); i.add(T(circ(190,256,132,208)),['ice','sky','azure','azure','cobalt'],[T(l) for l in rays(190,256,range(20,380,60))]+[T(circ(190,256,80,130).exterior)],group='azure'); i.add(T(circ(190,256,64,110)),['cream','ice'],[T(V((190,0),(190,512)))],group='ice')
    i.put(figure('run',tunic=('violet','purple','purple'),legs=('leather','brown'),skin=('bronze','cocoa'),hair=('night','umber'),cloak=('rose','ruby','wine')),310,290,420,cuts=False)
    for x,y,s in((470,60,100),(490,200,60)): i.put(spark(),x,y,s,cuts=False)
    return i
def entangle():
    """vines hold a boot fast"""
    i=Icon(focus=(190,140)); 
    p=[(470,500),(500,380),(440,270),(470,170),(420,90),(380,120)]; i.add(tube(p,[40,40,34,28,20,8]),['leaf','emerald','moss'],across(p,[.3,.6],80),group='emerald')
    i.put(boot(('copper','leather','leather','brown')),236,236,440)
    for p,w in(([(16,440),(60,330),(170,350),(300,300),(330,250),(300,220)],[44,48,48,44,30,8]),([(60,480),(170,430),(300,440),(420,360),(470,330)],[40,48,50,46,30]),([(30,300),(20,200),(110,170),(230,190),(300,130),(280,90)],[36,40,44,42,30,8])): i.add(tube(p,w),['lime','leaf','emerald','moss'],across(p,[.2,.42,.62,.8],90),group='leaf')
    for x,y,s,r in((60,130,130,-30),(360,190,130,40),(480,300,130,70),(360,60,120,-20)): i.put(leaf(),x,y,s,r)
    for x,y,r in((130,325,0),(240,170,-10),(250,408,10),(120,450,180)): i.add(tilt(Polygon([(x-15,y+16),(x,y-30),(x+15,y+16)]),r,(x,y)),'straw',group='leaf')
    return i.add(S([(4,490,1),(60,450),(120,476),(190,452),(260,480),(330,454),(400,478),(460,450),(508,490,1),(470,512),(40,512)]),['leaf','emerald','moss'],[V((150,440),(150,520)),V((290,440),(290,520)),V((400,440),(400,520))],group='emerald')
def hound():
    """the phantom watchdog"""
    i=Icon(focus=(330,190)); 
    for p,w in(([(150,420),(60,440),(70,510),(10,530)],[90,60,36,4]),([(230,440),(210,500),(130,530),(120,590)],[110,80,50,4]),([(300,440),(310,510),(250,550),(270,610)],[90,70,44,4])): i.add(tube(p,w),['sky','azure','cobalt'],across(p,[.45],110),group='azure')
    H=S([(90,440,1),(76,300),(120,170),(200,90),(290,84),(350,120),(386,168),(480,180),(512,214),(500,262),(440,282),(360,292,1),(372,312,1),(450,316),(452,352),(400,392),(340,396),(330,470,1)])
    i.add(H,['ice','ice','sky','sky','azure','azure','cobalt'],[line((240,60),(300,170),(290,250),(360,300)),line((290,250),(200,320),(60,330)),line((290,250),(300,340),(290,480)),line((386,150),(380,220),(430,300)),line((200,320),(210,400),(190,480))],group='sky')
    i.add(S([(356,284,1),(500,258,1),(462,322,1),(372,316,1)]),'wine',group='ruby')
    for x,b in((400,1),(440,1),(478,1)): i.add(Polygon([(x-14,274),(x+12,268),(x+2,312)]),'cream',group='cream')
    i.add(S([(470,176),(510,184),(520,216),(494,226),(468,206)]),'night',group='night')
    i.add(S([(150,130,1),(210,74),(250,110),(250,200),(206,290),(150,320,1),(120,240)]),['sky','azure','cobalt'],[line((110,230),(190,200),(260,190)),line((220,60),(200,190),(160,320))],group='azure')
    i.add(S([(300,180),(332,162),(362,184),(332,200)]),'gold',group='gold'); i.mark(circ(336,182,9))
    p=[(82,372),(200,420),(340,410)]; i.add(tube(p,[56,60,56]),['straw','gold','amber'],across(p,[.35,.68],90),group='gold')
    for x,y,r in((140,424,18),(240,446,2)): i.add(tilt(Polygon([(x-18,y),(x,y+50),(x+18,y)]),r,(x,y)),'cream',group='gold')
    return i
def owl(c=('fur','brown','umber'),belly=('cream','straw','tan'),disc=('cream','bone','tan'),iris=('gold','amber'),beak='amber'):
    i=Icon(focus=(200,140)); p=[(6,452),(150,470),(340,446),(506,470)]; i.add(tube(p,[40,48,44,30]),['wood','brown','cocoa'],across(p,[.2,.8],80),group='wood')
    i.add(S([(196,430,1),(316,430,1),(300,540),(256,560,1),(212,540)]),[c[1],c[2]],[V((236,420),(230,570)),V((276,420),(282,570))],group=c[1])
    i.add(S([(256,150),(350,180),(384,300),(350,430),(256,470),(162,430),(128,300),(162,180)]),list(belly),[V((256,200),(256,480))]+[line((110,y),(190,y+34),(256,y),(322,y+34),(402,y)) for y in(290,342,394)],group=belly[1])
    for s in(0,1):
        f=mirror if s else (lambda g:g); i.add(f(S([(150,170),(84,220),(56,330),(86,440),(140,500,1),(176,410),(180,300)])),[c[0],c[1],c[2]],[f(line((40,290),(110,310),(190,270))),f(line((40,390),(120,390),(200,350))),f(line((70,460),(130,440),(190,400)))],group=c[1])
        for d in(-24,8,40): i.add(f(tube([(196+d,440),(192+d,478)],[24,22])),'gold',group='gold')
    i.add(S([(256,96,1),(180,74),(76,4,1),(76,120),(100,220),(180,280),(256,290),(332,280),(412,220),(436,120),(436,4,1),(332,74)]),[c[0],c[0],c[1],c[1],c[2]],[V((256,80),(256,200)),line((60,110),(150,90),(256,180)),line((452,110),(362,90),(256,180))],group=c[1])
    for s in(0,1):
        f=mirror if s else (lambda g:g); i.add(f(circ(178,176,78)),list(disc),[f(l) for l in rays(178,176,[-150,-90,-30,60,120,180])],group=disc[0]); i.add(f(circ(182,176,48)),iris[0],[],group='gold'); i.mark(f(circ(184,176,25))); i.mark(circ((174,320)[s],166,8),'#fff3d2')
    return i.add(Polygon([(256,176),(284,214),(256,276),(228,214)]),[beak,'flame'] if beak=='amber' else beak,[V((256,170),(256,290))],group='amber')
G3={'own-acid-splash':acid_splash,'floating-tentacles':tentacles,'lightning-storm':call_lightning,'poison-gas':cloudkill,'wolf-head':wolf_snarl,'djinn':djinni,'fairy-wings':fairy_wings,'ice-golem':minor_elementals,'fairy':fairy,'cornucopia':cornucopia,'doorway':doorway,'magic-gate':magic_gate,
 'own-entangle':entangle,'sniffing-dog':hound,'owl':owl,'owl~serpentine':lambda:owl(('leaf','emerald','moss'),('mint','leaf','emerald'),('straw','lime','leaf'))}
ICONS={**G1,**G2,**G3}
USE={'item.figurine-of-wondrous-power-serpentine-owl':'owl~serpentine','spell.arcane-lock':'padlock~arcane'}
