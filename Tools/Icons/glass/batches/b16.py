"""batch 16: gear, conditions, languages, skills, racial traits"""
from glass import *
from parts import *
R=lambda x0,y0,x1,y1:Polygon([(x0,y0),(x1,y0),(x1,y1),(x0,y1)])
def both(fn):
    for m in(0,1): fn(mirror if m else (lambda g:g),m)
def gear_part(n=10,R0=240,r=186,hole=70,metal=('straw','gold','amber'),inner=('amber','brown'),hub='cream',c=(256,256)):
    """toothed wheel with a ring of panes, a darker web and a jewel hub"""
    a=Part(); cx,cy=c; teeth=[]
    for k in range(n):
        t=360*k/n; h=360/n*.27; q=lambda rr,d:(cx+rr*math.cos(math.radians(t+d)),cy+rr*math.sin(math.radians(t+d))); teeth.append(Polygon([q(r-20,-h*1.25),q(R0,-h*.8),q(R0,h*.8),q(r-20,h*1.25)]))
    a.add(unary_union([circ(cx,cy,r)]+teeth),list(metal),rays(cx,cy,[360*(k+.5)/n for k in range(0,n,2 if n>8 else 1)]),group=metal[1])
    a.add(circ(cx,cy,r*.68),list(inner),rays(cx,cy,range(15,375,60)),group=inner[0])
    if hub: a.add(circ(cx,cy,hole),hub,group=hub)
    return a
# ============================================================ gear
def spikes():
    """three square iron spikes fanned, tied with a red cord"""
    i=Icon(focus=(170,90)); T=lambda g,r:AF.rotate(g,r,origin=(256,640))
    for r in(-25,25,0):
        i.add(T(Polygon([(212,90),(256,90),(256,500)]),r),['cream','ice'],[T(L((180,250),(270,250)),r)],group='steel'); i.add(T(Polygon([(300,90),(256,90),(256,500)]),r),['sky','slate','storm'],[T(L((240,200),(340,200)),r)],group='steel')
        i.add(T(S([(190,24,1),(256,8),(322,24,1),(312,96,1),(200,96,1)]),r),['cream','steel','slate'],[T(L((256,-20),(256,110)),r)],group='steel')
    i.add(S([(120,268),(256,226),(392,268),(372,326),(256,288),(140,326)]),['rose','ruby','wine','ruby'],[bow((206,190),(190,340)),bow((306,190),(322,340))],group='ruby')
    i.add(S([(350,290),(420,330),(430,420),(390,384,1),(350,404),(346,340)]),'ruby',group='ruby'); return i
def mleaf(i,x,y,l,w,rot,cols=('lime','leaf','emerald')):
    T=lambda g:AF.translate(AF.rotate(g,rot,origin=(0,0)),x,y)
    i.add(T(S([(0,0,1),(-w*.5,-l*.35),(-w*.55,-l*.78),(0,-l),(8,-l*.5)])),cols[0],group='leaf'); i.add(T(S([(0,0,1),(8,-l*.5),(0,-l),(w*.55,-l*.78),(w*.5,-l*.35)])),cols[1],group='leaf')
def elderberry():
    """mistletoe: paired blunt leaves, pearl berries, hung on a red ribbon"""
    i=Icon(focus=(236,240))
    for p,w in(([(256,70),(250,170),(256,250)],30),([(256,240),(190,290),(130,330)],24),([(256,240),(320,290),(384,322)],24),([(256,240),(256,320),(250,370)],24)): i.add(tube(p,w),'moss',group='leaf')
    for x,y,l,w,r,c in((236,170,190,84,-78,('leaf','emerald')),(276,170,190,84,74,('leaf','moss')),(130,326,150,76,-112,('lime','leaf')),(136,326,170,78,-172,('leaf','emerald')),(384,320,150,76,108,('leaf','emerald')),(376,320,170,78,170,('emerald','moss')),(250,366,140,74,-158,('lime','leaf')),(256,366,140,74,156,('leaf','emerald'))): mleaf(i,x,y,l,w,r,c)
    for x,y,r,c in((206,300,36,'cream'),(306,300,36,'cream'),(256,262,42,'cream'),(256,338,36,'ice')): i.add(circ(x,y,r),c,group='cream')
    for x,y in((256,262),(206,300),(306,300),(256,338)): i.mark(circ(x+8,y+10,5.5),'#8a6a3c')
    both(lambda f,m:i.add(f(S([(256,70,1),(200,14),(140,20),(136,84),(196,108)])),('rose','ruby')[m],group='ruby'))
    both(lambda f,m:i.add(f(S([(250,84,1),(196,120),(180,176,1),(212,166),(228,184,1),(262,110)])),('ruby','wine')[m],group='ruby')); i.add(circ(256,78,28),'gold'); return i
def spyglass():
    i=Icon(focus=(400,90)); p=Part()
    p.add(Polygon([(0,226),(110,214),(110,298),(0,286)]),['gold','amber'],[L((60,200),(60,310))],group='gold')
    p.add(Polygon([(110,206),(270,190),(270,322),(110,306)]),['copper','leather','brown'],[L((100,250),(280,244)),L((190,180),(190,330))],group='leather')
    p.add(Polygon([(270,176),(440,156),(440,356),(270,336)]),['rose','ruby','wine'],[L((260,236),(450,226)),L((356,150),(356,360))],group='ruby')
    for x,h,w in((104,56,30),(264,82,34),(436,112,44)): p.add(S([(x-w/2,256-h),(x+w/2,256-h),(x+w/2+8,256),(x+w/2,256+h),(x-w/2,256+h),(x-w/2+8,256)]),['straw','gold','amber'],[bow((x-50,226),(x+60,226)),bow((x-50,290),(x+60,290))],group='gold')
    p.add(circ(472,256,44,112),['straw','amber'],[L((400,256),(540,256))],group='gold'); p.add(circ(478,256,30,86),['cream','ice','sky','azure'],[L((440,220),(520,236)),L((440,290),(520,280))],group='sky')
    p.add(tube([(-4,214),(-4,298)],30),'gold')
    i.put(p,240,272,520,-38,cuts=True); i.put(spark(),330,40,110,cuts=False); return i
def horse(i):
    i.add(S([(230,84),(150,110),(84,220),(44,370),(30,506,1),(350,506,1),(330,430),(290,350),(310,200)]),['fog','stone','rock'],[line((150,90),(200,280),(180,520)),line((40,330),(190,300),(320,380))],group='stone')
    p=[(236,84),(130,120),(80,240),(24,420)]; i.add(tube(p,[40,90,90,20]),['umber','brown','cocoa'],across(p,[.3,.5,.72],130),group='cocoa')
    i.add(S([(254,110,1),(262,50),(300,10,1),(312,60),(300,120,1)]),'stone',group='stone')
    i.add(S([(214,120),(270,84),(346,140),(412,260),(486,372),(486,426),(446,456),(392,440),(346,398),(286,372),(224,330),(196,220)]),['cream','fog','fog','stone'],[line((200,250),(300,270),(380,340),(500,330))],group='stone')
    i.add(S([(206,120,1),(196,56),(222,2,1),(256,54),(262,110,1)]),'fog',group='stone'); i.add(S([(270,92,1),(318,120),(340,210,1),(300,176),(270,140)]),'brown',group='cocoa')
    p=[(340,392),(376,330),(430,290)]; i.add(tube(p,24),'ruby',group='ruby'); i.mark(circ(284,214,20)); i.mark(circ(456,392,13)); return i
def stable():
    """grey horse looks out over the half door"""
    i=Icon(focus=(250,180)); i.add(R(70,130,442,420),['indigo','night'],[L((256,100),(256,500))],group='night'); q=Part(); horse(q); i.put(q,262,262,350)
    for x,c in((44,'wood'),(468,'brown')): i.add(R(x-26,130,x+26,500),[c,'brown'],[L((x-50,290),(x+50,300))],group='wood')
    i.add(R(70,400,442,500),['wood','copper','brown','umber'],[L((170,300),(170,520)),L((256,300),(256,520)),L((342,300),(342,520))],group='wood'); i.add(R(70,384,442,420),['gold','wood'],[L((256,300),(256,520))],group='wood')
    i.add(S([(4,150,1),(120,80),(256,4,1),(392,80),(508,150,1),(486,196,1),(400,150),(256,74,1),(112,150),(26,196,1)]),['cream','straw','gold','amber'],[L((256,-10),(256,100)),L((90,80),(110,190)),L((176,30),(190,150)),L((336,30),(322,150)),L((422,80),(402,190))],group='gold'); return i
def yarn():
    """ball of string with a loose end"""
    i=Icon(focus=(180,150)); B=circ(236,232,214); p=[(250,420),(370,476),(470,440),(500,350)]
    i.add(tube(p,[40,36,32,18]),['amber','gold','straw'],across(p,[.4,.62,.82],70),group='amber')
    i.add(B,['copper','amber','leather','brown'],[bow((0,330+k),(260,480+k),.14) for k in(-60,0,60)]+[line((300,480),(400,330),(460,160)),line((250,480),(340,330),(400,60))],group='amber')
    s=S([(40,180),(120,40),(250,10),(330,40),(260,150),(170,280),(130,420),(60,380),(20,280)]).intersection(B); i.add(s,['cream','straw','gold','amber'],[line((70,400),(120,230),(250,0)),line((20,340),(60,190),(170,20)),line((100,420),(160,260),(300,20))],group='gold')
    s=S([(150,330),(230,230),(330,140),(430,100),(480,200),(440,270),(330,310),(230,380),(170,420)]).intersection(B); i.add(s,['cream','straw','gold','amber'],[line((130,380),(260,270),(470,130)),line((150,440),(290,310),(480,190))],group='gold'); return i
def camping_tent():
    i=Icon(focus=(170,390)); i.add(S([(4,440),(120,404),(400,390),(508,400),(470,460),(250,492),(60,478)]),['leaf','emerald','moss'],[L((150,380),(140,500)),L((360,380),(380,500))],group='emerald')
    sd=Polygon([(166,90),(404,44),(500,400),(300,452)]); i.add(sd,['cream','ruby','straw','wine'],[line((226,70),(290,240),(356,460)),line((285,60),(350,240),(410,450)),line((344,40),(410,220),(460,440))],order=lambda q:q.centroid.x,group='ruby')
    i.add(Polygon([(166,90),(300,452),(28,440)]),'purple',group='purple')
    i.add(S([(166,250),(206,330),(236,450,1),(90,446,1),(126,330)]),['gold','amber'],[L((166,200),(166,400))],group='gold'); i.add(circ(168,398,30,36),'cream',group='gold')
    i.add(S([(166,90,1),(150,220),(96,330),(84,446,1),(14,440,1),(80,300)]),['cream','straw'],[line((50,320),(110,310))],group='cream'); i.add(S([(166,90,1),(186,220),(238,330),(252,452,1),(312,454,1),(240,270)]),['straw','tan'],[line((210,320),(290,300))],group='cream')
    for x,y in((166,90),(404,44)): i.add(tube([(x,y+14),(x,y-50)],[22,18]),'wood',group='wood'); i.add(S([(x+4,y-66,1),(x+90,y-44),(x+6,y-10,1)]),'ruby',group='ruby')
    return i
def lockpicks():
    """hook, skeleton key and rake on one ring"""
    i=Icon(focus=(230,80)); A=Polygon
    def one(sh,m,h,r):
        T=lambda g:AF.rotate(g,r,origin=(256,440)); i.add(T(sh),m,[T(L((150,110),(370,110)))],group='steel' if m[0]!='straw' else 'gold')
        i.add(T(S([(226,214,1),(286,214,1),(298,330),(284,440),(228,440),(214,330)])),h,[T(L((190,290),(320,290)))],group=h[0]); i.add(T(tube([(220,214),(292,214)],24)),'gold',group='gold')
    one(unary_union([tube([(256,230),(256,40),(226,-16),(170,-14),(158,30)],[36,34,34,28,16])]),['cream','ice','steel'],['rose','ruby','wine'],-37)
    one(unary_union([tube([(256,230),(256,0)],[36,22])]+[A([(250,y),(250,y+54),(318,y+20)]) for y in(-10,44,98)]),['ice','sky','slate'],['sky','azure','cobalt'],37)
    one(unary_union([tube([(256,230),(256,-40)],38),R(256,-40,346,-6),R(256,34,346,66),R(312,-40,346,66)]),['straw','gold','amber'],['leaf','emerald','moss'],0)
    i.add(circ(256,436,84).difference(circ(256,436,40)),['cream','steel','slate'],rays(256,436,[-60,20,100,190]),group='steel'); return i
def flint_spark():
    """fire steel struck on flint"""
    i=Icon(focus=(240,250))
    for sh,c,cu,g in burst(246,250,40,230,('straw','gold','amber','flame'),12,.9).l: i.add(AF.rotate(sh,10,origin=(246,250)),c,group='gold')
    i.add(Polygon([(236,290),(330,226),(452,250),(508,352),(470,468),(346,508),(262,436)]),['cream','fog','stone','rock','slate'],[line((236,290),(350,340),(460,470)),L((350,340),(520,350)),L((350,340),(300,520)),L((350,340),(420,220))],group='stone')
    p=[(120,250),(130,190),(70,180),(40,250),(80,330),(190,280),(270,190),(320,80),(250,34),(180,70),(200,124),(256,120)]
    i.add(tube(p,[18,28,36,46,56,62,62,54,44,36,28,18]),['cream','ice','steel','sky','slate'],across(p,[.22,.36,.5,.64,.8],100),group='steel')
    i.add(star(250,270,92,36,8,-80),'cream',group='gold')
    for x,y,s in((440,130,120),(120,440,110)): i.put(spark(('cream','gold','gold','amber')),x,y,s,cuts=False)
    return i
def gear_hammer():
    i=Icon(focus=(190,120)); i.put(gear_part(10,240,190,hub='azure'),236,270,440); p=hammer(head=('cream','ice','slate'),haft=('wood','copper','brown')); 
    i.put(p,280,232,500,40); return i
def torch():
    i=Icon(focus=(330,190)); p=[(60,500),(140,400),(220,300)]; i.add(tube(p,[44,60,76]),['wood','copper','brown','umber'],across(p,[.25,.5,.75],110),group='wood')
    i.put(flame(outer=('flame','ruby','ruby','wine'),mid=('gold','amber','flame'),core=('straw','cream')),336,150,370,20)
    p=[(172,366),(216,314)]; i.add(tube(p,[96,120]),['tan','leather','umber'],across(p,[.4],170),group='leather')
    a=[(160,266),(220,280),(278,338),(290,372)]; i.add(tube(a,[26,38,38,26]),['straw','gold','amber'],across(a,[.35,.66],60),group='gold')
    i.put(spark(('gold','straw','amber','amber')),88,120,100,cuts=False); i.put(spark(('gold','straw','amber','amber')),150,40,70,cuts=False); return i
def totem_head():
    """carved pole: eagle above, bear below, painted"""
    i=Icon(focus=(256,120))
    def w(f,m):
        i.add(f(Polygon([(180,140),(20,40),(4,96),(96,160)])),('ruby','flame')[m],group='ruby'); i.add(f(Polygon([(190,140),(96,160),(4,100),(10,158),(80,200),(190,196)])),('straw','gold')[m],group='gold'); i.add(f(Polygon([(190,190),(80,200),(12,164),(28,226),(100,244),(190,240)])),('aqua','teal')[m],group='teal')
    both(w)
    i.add(S([(160,500,1),(150,220,1),(362,220,1),(352,500,1)]),['wood','copper','brown'],[L((100,430),(420,430))],group='wood')
    i.add(S([(160,232,1),(156,110),(196,30),(256,8),(316,30),(356,110),(352,232,1)]),['tan','wood','copper','brown'],[line((256,0),(256,120)),line((140,196),(256,186),(372,196))],group='wood')
    both(lambda f,m:i.add(f(S([(172,92,1),(214,62),(252,100,1),(246,142),(200,150),(172,124)])),'cream',group='cream')); both(lambda f,m:i.mark(f(circ(212,108,14))))
    i.add(S([(256,96,1),(292,140),(280,190),(256,226,1),(232,190),(220,140)]),['gold','amber'],[L((256,80),(256,240))],group='gold')
    both(lambda f,m:i.add(f(circ(150,262,34)),'brown',group='wood'))
    both(lambda f,m:i.add(f(S([(162,252,1),(200,240),(250,276,1),(236,300),(172,296)])),'teal',group='teal')); both(lambda f,m:i.add(f(circ(206,296,22)),'gold')); both(lambda f,m:i.mark(f(circ(208,298,9))))
    i.add(S([(226,300,1),(286,300,1),(276,336),(256,346),(236,336)]),'umber'); i.add(S([(172,352),(256,336),(340,352),(340,410),(256,424),(172,410)]),['ruby','wine'],[L((256,300),(256,440))],group='ruby')
    for x in(190,232,280,322): i.add(Polygon([(x-18,350),(x+18,350),(x+2,392)]),'cream',group='cream')
    i.add(S([(120,470,1),(392,470,1),(410,510,1),(102,510,1)]),['gold','amber'],[L((256,400),(256,520))],group='gold'); return i
def trident():
    i=Icon(focus=(360,110)); p=Part(); p.add(tube([(256,240),(256,600)],[36,36]),['wood','copper','brown'],across([(256,240),(256,600)],[.35,.55,.78],70),group='wood')
    for f in(lambda g:g,mirror):
        c=('sky','azure') if f is mirror else('cream','ice'); a=[(256,262),(180,250),(140,190),(136,96)]
        p.add(f(tube(a,[44,50,44,30])),[c[0],c[1]],[f(L((200,160),(130,300))) ],group='steel'); p.add(f(Polygon([(130,-10),(96,110),(130,92),(168,118),(166,100)])),c[0],group='steel')
    p.add(Polygon([(256,-50),(204,96),(236,90),(236,230),(256,230)]),['cream','ice'],[L((190,90),(260,90))],group='steel'); p.add(Polygon([(256,-50),(308,96),(276,90),(276,230),(256,230)]),['sky','slate'],[L((250,90),(320,90))],group='steel')
    p.add(S([(206,214,1),(306,214,1),(296,300,1),(216,300,1)]),['straw','gold','amber'],[L((190,256),(320,256))],group='gold'); p.add(circ(256,612,32),'gold')
    i.put(p,256,256,620,40,cuts=True); return i
def violin():
    i=Icon(focus=(180,220)); p=Part()
    p.add(S([(256,196),(330,206),(356,262),(322,322),(340,366),(388,420),(376,500),(256,528),(136,500),(124,420),(172,366),(190,322),(156,262),(182,206)]),['gold','amber','copper','leather','brown'],[line((130,330),(256,350),(380,330)),line((256,180),(256,540)),line((110,440),(256,456),(400,440))],group='amber')
    p.add(S([(236,-10,1),(276,-10,1),(286,330,1),(226,330,1)]),['umber','cocoa'],[L((200,100),(300,100))],group='cocoa')
    p.add(S([(226,10,1),(220,-50),(262,-80),(296,-54),(286,10,1)]),'copper',group='amber')
    for y in(-20,14): p.add(circ(206,y,17),'gold').add(circ(306,y,17),'gold')
    p.add(S([(206,376,1),(306,376,1),(300,404,1),(212,404,1)]),'cream'); p.add(S([(234,404,1),(278,404,1),(284,500),(228,500)]),'umber',group='cocoa')
    for x in(246,266): p.mark(L((x,-20),(x,420)).buffer(3),'#ffe9b0')
    p.mark(tube([(184,350),(196,380),(176,420),(188,446)],[10,11,11,10])); p.mark(tube([(328,350),(316,380),(336,420),(324,446)],[10,11,11,10]))
    b=Part(); a=[(256,-40),(276,240),(256,540)]; b.add(tube(a,[22,26,28]),['wood','brown','umber'],across(a,[.3,.6],60),group='wood'); b.add(Polygon([(236,-30),(248,-30),(248,520),(228,520)]),'cream',group='cream'); b.add(circ(248,520,24),'gold')
    i.put(b,300,250,540,-32); i.put(p,250,260,600,36,cuts=True); return i
def war_pick():
    i=Icon(focus=(330,100)); p=Part(); a=[(256,40),(252,280),(256,560)]; p.add(tube(a,[38,38,44]),['wood','copper','brown'],across(a,[.4,.6,.8],80),group='wood'); p.add(tube([(256,470),(256,560)],56),['rose','wine'],across([(256,470),(256,560)],[.5],80),group='ruby')
    p.add(S([(290,56,1),(400,66),(500,116),(584,204,1),(470,180),(390,168),(290,168,1)]),['ice','sky','azure','cobalt'],[line((280,112),(400,116),(590,206)),L((370,40),(360,180))],group='steel')
    p.add(S([(222,70,1),(150,84),(120,60,1),(82,60,1),(82,172,1),(120,172,1),(150,144),(222,156,1)]),['cream','ice','steel'],[L((150,40),(150,190))],group='steel')
    p.add(Polygon([(256,-60),(226,30),(286,30)]),'cream',group='steel'); p.add(S([(212,24,1),(300,24,1),(306,190,1),(206,190,1)]),['straw','gold','amber'],[L((190,106),(320,106))],group='gold'); p.add(circ(256,106,24),'ruby')
    i.put(p,250,260,560,30,cuts=True); return i
def warhammer():
    i=Icon(focus=(330,110)); p=Part(); a=[(256,60),(256,560)]; p.add(tube(a,[42,46]),['wood','copper','brown'],across(a,[.45,.62],80),group='wood'); a=[(256,400),(256,540)]; p.add(tube(a,58),['rose','ruby','wine'],across(a,[.33,.66],90),group='ruby'); p.add(circ(256,572,36),'gold')
    p.add(S([(300,40,1),(400,20,1),(400,212,1),(300,190,1)]),['ice','steel','slate'],[L((290,116),(410,116))],group='steel'); p.add(S([(396,-2,1),(470,-2,1),(470,234,1),(396,234,1)]),['cream','ice','sky'],[L((390,80),(480,80)),L((390,160),(480,160))],group='steel')
    p.add(S([(212,54,1),(140,76),(30,150,1),(140,162),(212,186,1)]),['steel','slate','storm'],[line((20,146),(120,116),(230,116))],group='steel')
    p.add(Polygon([(256,-90),(222,20),(290,20)]),'ice',group='steel')
    p.add(S([(200,14,1),(312,14,1),(320,218,1),(192,218,1)]),['straw','gold','amber'],[L((180,64),(330,64)),L((180,168),(330,168))],group='gold'); p.add(star(256,116,46,20,4),'cream',group='gold')
    i.put(p,250,260,620,34,cuts=True); return i
def pirate_cannon():
    """warship: fighting galley with ram, shields and a swollen sail"""
    i=Icon(focus=(190,140)); i.add(tube([(262,20),(262,380)],[20,28]),['wood','brown'],[L((200,200),(300,200))],group='wood')
    i.add(S([(270,10,1),(360,10),(400,44),(330,50),(270,60,1)]),'gold')
    i.add(S([(96,72,1),(256,92),(430,64,1),(462,170),(420,300,1),(270,270),(110,306,1),(70,190)]),['cream','ruby','cream','wine','straw'],[line((180,60),(152,190),(190,310)),line((256,60),(240,190),(262,300)),line((340,60),(352,180),(330,310))],order=lambda q:q.centroid.x,group='ruby')
    i.add(star(248,180,66,30,8,-90),['gold'],group='gold')
    H=S([(10,250,1),(56,300),(80,346),(250,360),(400,340),(446,276),(430,210,1),(484,236),(494,310),(440,420),(370,462,1),(130,462,1),(60,440),(4,428,1),(46,400),(40,330)]); i.add(H,['wood','copper','leather','brown','umber'],[line((30,400),(250,414),(470,390)),L((180,410),(170,480)),L((320,410),(330,480))],group='wood')
    for k,x in enumerate((112,190,268,346)): i.add(circ(x,366,34),['ruby','azure','ruby','azure'][k]); i.add(circ(x,366,13),'gold')
    i.add(S([(0,470,1),(50,436),(110,464),(180,436),(250,464),(320,436),(390,464),(450,432),(512,470,1),(490,512,1),(20,512,1)]),['aqua','sky','azure','cobalt'],[line((110,420),(150,480),(130,530)),line((250,420),(290,480),(270,530)),line((390,420),(420,480),(400,530))],group='azure'); return i
def waterskin():
    i=Icon(focus=(180,230)); p=[(404,110),(330,40),(200,30),(80,90),(50,220),(84,320)]; i.add(tube(p,24),['gold','amber','brown'],across(p,[.25,.5,.75],60),group='amber')
    i.add(S([(330,130,1),(412,176,1),(420,280),(380,410),(280,490),(150,492),(60,430),(44,340),(110,290),(210,260),(290,200)]),['tan','copper','leather','brown','umber'],[line((370,150),(330,290),(180,400),(40,420)),line((300,190),(330,290),(400,370)),line((180,270),(180,400),(220,510))],group='leather')
    i.add(S([(330,72,1),(440,132,1),(416,186,1),(316,130,1)]),['straw','gold','amber'],[L((390,90),(360,170))],group='gold'); i.add(S([(368,22,1),(440,62,1),(416,122,1),(346,86,1)]),['copper','brown'],group='wood')
    for x,y in((232,318),(262,346),(292,374)): i.mark(tube([(x-18,y+16),(x+16,y-16)],9))
    i.mark(tube([(212,306),(312,396)],7)); i.put(drop(),462,420,170); return i
def spinning_wheel():
    """weaver's loom with half-finished cloth"""
    i=Icon(focus=(170,250)); i.add(R(96,70,416,200),['cream','paper','straw'],[L((x,50),(x,220)) for x in(150,203,256,309,362)],group='cream')
    i.add(R(96,196,416,440),['ruby','ruby','wine'],[L((80,230),(430,230)),L((80,400),(430,400))],group='ruby')
    i.add(R(96,196,416,226),['gold','amber'],[L((256,100),(256,300))],group='gold'); i.add(R(96,408,416,440),['azure','cobalt'],[L((256,400),(256,450))],group='azure')
    for x,c in((150,('sky','azure')),(256,('straw','gold')),(362,('azure','cobalt'))): i.add(Polygon([(x,236),(x+50,317),(x,398),(x-50,317)]),list(c),[L((x-60,317),(x+60,317))],group=c[1]); i.add(Polygon([(x,286),(x+19,317),(x,348),(x-19,317)]),'cream',group=c[1])
    for x,c in((66,'wood'),(446,'brown')): i.add(R(x-30,20,x+30,500),[c,'copper',c],[L((x-50,180),(x+50,180)),L((x-50,340),(x+50,340))],group='wood')
    for y,h in((66,28),(462,26)): i.add(tube([(14,y),(498,y)],h*2),['tan','wood','copper','brown'],[L((140,y-40),(140,y+40)),L((372,y-40),(372,y+40))],group='wood'); i.add(circ(16,y,26),'gold'); i.add(circ(496,y,26),'gold')
    return i
def sword_smithing():
    """blade drawn over a whetstone"""
    i=Icon(focus=(230,300)); 
    i.add(Polygon([(40,372),(330,300),(476,350),(180,436)]),['cream','ice','aqua','stone'],[L((180,340),(330,392)),L((60,300),(420,460))],group='aqua'); i.add(Polygon([(40,372),(180,436),(180,508),(40,440)]),['fog','stone'],[L((110,360),(110,500))],group='stone'); i.add(Polygon([(180,436),(476,350),(476,420),(180,508)]),['stone','rock','slate','storm'],[L((270,380),(270,510)),L((370,350),(370,480))],group='stone')
    for a,l,c in((-168,150,'gold'),(-150,190,'straw'),(-130,170,'amber'),(-108,140,'gold')): 
        q=lambda r,d:(196+r*math.cos(math.radians(a+d)),330+r*math.sin(math.radians(a+d))); i.add(Polygon([q(30,-14),q(l,0),q(30,14)]),c,group='gold')
    p=Part(); p.add(P("M256 -40C214 40 204 190 212 330L256 330Z"),['cream','ice','cream'],[bow((180,120),(270,120)),bow((180,230),(270,230))],group='steel'); p.add(P("M256 -40C298 40 308 190 300 330L256 330Z"),['sky','steel','azure'],[bow((240,90),(330,90)),bow((240,210),(330,210))],group='steel')
    p.add(P("M150 316C180 350 210 326 256 326C302 326 332 350 362 316L368 366C330 386 300 374 256 374C212 374 182 386 144 366Z"),['straw','gold','amber'],[L((230,300),(230,400)),L((284,300),(284,400))],group='gold'); p.add(tube([(256,376),(256,480)],50),['rose','ruby','wine'],across([(256,376),(256,480)],[.33,.66],80),group='ruby'); p.add(circ(256,506,34),'gold')
    i.put(p,284,216,470,-126,cuts=True); return i
def wood_axe():
    """mallet crossed with a chisel, a curl of wood below"""
    i=Icon(focus=(170,110)); p=Part(); a=[(256,130),(256,560)]; p.add(tube(a,[44,56]),['wood','copper','brown'],across(a,[.42,.6,.8],80),group='wood')
    p.add(S([(110,-40,1),(402,-40,1),(388,60),(402,160,1),(110,160,1),(124,60)]),['tan','wood','copper','brown'],[line((100,60),(410,60))],group='wood')
    for x in(166,346): p.add(R(x-20,-44,x+20,164),['straw','amber'],[L((x-40,60),(x+40,60))],group='gold')
    q=Part(); q.add(Polygon([(208,-60),(304,-20),(286,270),(226,270)]),['cream','ice','sky','azure'],[L((256,-80),(256,280)),L((190,110),(320,110))],group='steel'); q.add(R(212,262,300,304),'gold',group='gold'); q.add(S([(214,304,1),(298,304,1),(310,420),(290,560),(222,560),(202,420)]),['rose','ruby','wine'],[L((180,390),(330,390)),L((180,470),(330,470))],group='ruby')
    i.put(p,280,250,560,42,cuts=True); i.put(q,236,250,560,-42,cuts=True)
    a=[(190,440),(210,500),(280,506),(312,458),(270,430)]; i.add(tube(a,[14,36,40,34,14]),['cream','straw','gold'],across(a,[.35,.65],80),group='cream'); return i
def toolbox():
    """open wooden tote full of tools"""
    i=Icon(focus=(190,130))
    i.put(hammer(head=('cream','ice','slate')),152,210,330,-16)
    p=Part(); p.add(Polygon([(210,0),(300,0),(300,300),(250,300)]),['ice','steel','sky'],[L((190,100),(320,100)),L((190,200),(320,200))],group='steel'); p.add(S([(220,-90,1),(300,-90,1),(316,-40),(306,20,1),(206,20,1),(200,-40)]),['ruby','wine'],[L((256,-100),(256,30))],group='ruby'); i.put(p,392,190,340,20,cuts=True)
    i.add(tube([(276,300),(268,90)],[40,30]),['gold','amber'],[L((240,200),(300,200))],group='gold'); i.add(S([(240,96,1),(294,94,1),(304,40),(268,-14,1),(238,40)]),['rose','violet'],[L((230,50),(310,46))],group='violet')
    i.add(S([(40,250,1),(472,250,1),(490,310,1),(22,310,1)]),['umber','cocoa'],group='brown')
    i.add(S([(22,292,1),(490,292,1),(462,496,1),(50,496,1)]),['tan','wood','copper','leather','brown'],[L((0,394),(512,394)),L((190,280),(196,394)),L((330,394),(330,510))],group='wood')
    for x in(84,428): k=8 if x<200 else -8; i.add(Polygon([(x-26-k,284),(x+26-k,284),(x+22+k,504),(x-22+k,504)]),['gold','amber'],[L((x-50,394),(x+50,394))],group='gold')
    i.add(S([(212,340,1),(300,340,1),(300,400),(256,440,1),(212,400)]),['straw','gold'],group='gold'); i.mark(circ(256,378,12)); i.mark(R(251,380,261,408)); return i
def hearing_disabled():
    """ear split by a jagged crack, sound breaks on it"""
    i=Icon(focus=(300,130)); 
    i.add(S([(150,210),(170,90),(270,20),(390,40),(456,140),(440,260),(376,340),(356,430),(290,500),(210,480),(180,400),(190,320)]),['peach','peach','tan','tan','bronze'],[line((270,0),(290,60),(300,100)),line((470,150),(410,160),(370,170)),line((400,360),(340,310),(300,290)),line((170,420),(230,410),(280,430))],group='peach')
    a=[(210,250),(214,140),(290,86),(370,120),(382,210),(320,290),(306,380),(260,430)]; i.add(tube(a,[24,34,38,38,38,36,34,20]),['copper','bronze','cocoa'],across(a,[.3,.52,.74],70),group='bronze'); i.add(S([(258,210),(300,180),(320,220),(280,280),(250,330),(226,290)]),'cocoa',group='bronze')
    for r,c in((120,'ice'),(176,'lilac'),(232,'violet')):
        for a0,a1 in((150,172),(188,210)): 
            q=[(236+r*math.cos(math.radians(t)),260+r*math.sin(math.radians(t))) for t in(a0,(a0+a1)/2,a1)]; i.add(tube(q,[12,32,16]),c,group='lilac')
    i.add(Polygon([(478,20),(330,176),(382,206),(230,330),(284,356),(116,506),(212,340),(170,318),(296,206),(244,180)]),['rose','ruby','ruby','wine'],[L((330,176),(296,206)),L((230,330),(212,340)),L((400,60),(420,130))],group='ruby'); return i
def tired_eye():
    """heavy drooping lid, sore eye, dark bags, a bead of sweat"""
    i=Icon(focus=(220,250)); 
    i.add(S([(20,270,1),(90,350),(230,420),(380,400),(492,300,1),(480,380),(380,460),(240,480),(90,430),(16,340)]),['lilac','violet','purple','indigo'],[line((120,340),(90,480)),line((256,400),(252,520)),line((390,360),(410,480))],group='violet')
    i.add(S([(14,262,1),(100,320),(250,368),(400,350),(498,296,1),(430,380),(330,422),(220,424),(100,384)]),['pink','rose','magenta'],[line((160,320),(140,450)),line((340,320),(360,450))],group='rose')
    i.add(S([(14,240,1),(130,170),(300,170),(498,290,1),(400,350),(250,370),(110,326)]),'cream',group='cream')
    c=(262,264); i.add(circ(*c,92),['sky','azure','cobalt'],rays(*c,[20,90,160]),group='azure'); i.add(circ(*c,46),'night'); i.add(circ(236,290,15),'cream')
    i.add(S([(2,256,1),(60,160),(170,104),(320,112),(440,190),(510,300,1),(390,262),(250,246),(110,240)]),['peach','tan','copper','bronze'],[line((120,90),(150,170),(160,260)),line((262,60),(262,270)),line((390,120),(360,190),(350,280))],group='tan')
    i.add(S([(0,254,1),(110,214),(256,222),(400,240),(514,304,1),(396,276),(250,262),(110,254)]),['purple','indigo'],group='violet')
    i.put(drop(),452,96,130); return i
def dizzy(b):
    for x in(212,304): b.add(circ(x,226,37),'cream',group='cream'); b.mark(tube([(x-20,232),(x-6,206),(x+18,216),(x+14,242),(x-6,242),(x-4,226)],9))
    b.mark(circ(258,322,17,21)); return b
def star_struck():
    """dazed face, stars wheel over the head"""
    i=Icon(focus=(250,220)); E=circ(256,120,206,74).difference(circ(256,120,180,52)); i.add(E,['ice','lilac','violet','purple'],rays(256,120,[-60,-120,20,160,60,120]),group='violet')
    b=bust(skin=('peach','tan'),hair=('copper','brown'),cloth=('leaf','emerald','moss'),eyes=False)
    for x in(214,310): b.mark(circ(x,238,33)); b.mark(circ(x,238,24),'#fff6da'); b.mark(circ(x+(7 if x<250 else -7),244,10))
    b.mark(circ(260,320,17,21)); i.put(b,262,330,370,-8)
    for x,y,s,r in((66,140,150,-14),(170,52,120,-6),(330,44,130,14),(448,130,150,16)): i.put(star5(),x,y,s,r)
    return i
def sleepy():
    """knocked out: flat on the ground, one arm limp, the senses drift off"""
    i=Icon(focus=(130,270)); i.add(S([(4,430,1),(120,400),(260,408),(400,400),(508,430,1),(470,490),(256,506),(40,490)]),['leaf','emerald','moss'],[L((160,390),(150,520)),L((340,390),(350,520))],group='emerald')
    for p,w in(([(100,230),(60,170),(130,120),(110,50),(60,50)],[10,42,42,32,8]),([(190,230),(180,160),(260,110),(250,40),(200,30)],[10,46,46,34,8])): i.add(tube(p,w),['cream','lilac','violet','purple'],across(p,[.34,.62],90),group='violet')
    for p,c in(([(330,370),(400,330),(440,392)],('slate','storm')),([(330,392),(420,400)],('steel','slate'))): i.add(tube(p,[80,66,56][:len(p)]),list(c),across(p,[.5],100),group='slate')
    i.add(S([(410,370,1),(450,372),(462,330),(496,320),(508,360),(496,430,1),(410,432,1)]),['copper','brown'],[L((400,400),(520,396))],group='leather')
    i.add(S([(170,310),(250,290),(350,322),(366,380),(340,430,1),(180,430,1),(150,370)]),['sky','azure','cobalt'],[line((250,270),(236,350),(250,440)),line((140,370),(240,360),(330,370))],group='azure'); i.add(tube([(338,318),(352,376),(338,430)],24),'gold',group='gold')
    i.add(circ(104,330,98,92),['rose','ruby','wine'],[L((30,230),(104,330)),L((-10,330),(104,340)),L((40,440),(104,330))],group='ruby')
    i.add(circ(124,346,72,70),['peach','tan'],[line((150,260),(170,350),(150,430))],group='peach')
    for y in((348),): 
        for x in(92,146): i.mark(tube([(x-20,y-6),(x,y+8),(x+20,y-6)],[8,11,8]))
    i.mark(circ(120,388,13,9))
    p=[(230,330),(280,390),(236,454)]; i.add(tube(p,[56,50,40]),['azure','cobalt'],across(p,[.5],80),group='azure'); i.add(circ(222,464,32,26),'peach',group='peach'); return i
def death_skull():
    i=Icon(focus=(256,250)); i.put(flame(outer=('leaf','emerald','petrol','purple'),mid=('emerald','petrol','violet'),core=('purple','purple')),256,250,500); s=skull(eyes='lime',bone='cream',shade='straw'); i.put(s,256,320,350); 
    i.mark(P("M296 158L282 196L306 214L292 250L322 210L300 194Z")); return i
def octopus():
    i=auto('octopus',['pink','lilac','violet','violet','purple'],['gold'],focus=(180,120),panes=16,bold=3)
    for x,y in((186,184),(264,176)): i.add(circ(x,y,30),'gold',group='gold'); i.mark(circ(x+3,y+2,8,17))
    return i
ELF=S([(256,86),(330,110),(352,200),(338,290),(300,360),(256,398),(212,360),(174,290),(160,200),(182,110)])
def woman_elf_face():
    i=Icon(focus=(220,150)); 
    i.add(S([(256,20),(370,50),(420,180),(420,330),(470,490,1),(390,470),(340,500,1),(172,500,1),(122,470),(42,490,1),(92,330),(92,180),(142,50)]),['cream','straw','gold','amber'],[line((130,30),(130,240),(110,490)),line((382,30),(382,240),(402,490))],group='gold')
    i.add(S([(212,340,1),(300,340,1),(310,460,1),(202,460,1)]),'bronze',group='tan'); i.add(S([(120,512,1),(150,450),(210,424,1),(256,480,1),(302,424,1),(362,450),(392,512,1)]),['leaf','emerald','moss'],[L((256,440),(256,520))],group='emerald')
    both(lambda f,m:i.add(f(S([(176,190,1),(110,150),(0,90,1),(50,190),(120,260),(178,270,1)])),('tan','bronze')[m],group='tan')); both(lambda f,m:i.add(f(S([(160,206,1),(110,182),(50,140,1),(90,200),(160,244,1)])),'copper',group='tan'))
    i.add(ELF,['tan','tan','copper'],[line((256,280,1),(286,300),(360,270)),line((256,280,1),(226,300),(150,270)),line((256,280),(256,250))] if 0 else [line((236,250,1),(250,310),(200,330),(150,300))],group='tan')
    both(lambda f,m:i.add(f(S([(258,30,1),(176,60),(136,180),(140,300),(120,420,1),(176,350),(172,240),(196,150),(258,96,1)])),[('cream','straw','gold'),('straw','gold','amber')][m],[f(line((100,220),(200,230)))],group='gold'))
    both(lambda f,m:i.add(f(S([(182,220,1),(212,198),(242,226,1),(212,240)])),'cream',group='cream')); both(lambda f,m:i.add(f(circ(214,219,13)),'emerald',group='emerald')); both(lambda f,m:i.mark(f(tube([(176,216),(210,193),(246,222)],[6,9,6])))) ; both(lambda f,m:i.mark(f(circ(214,219,6)))); both(lambda f,m:i.mark(f(tube([(180,184),(212,170),(240,184)],[5,9,5])),'#6a3a1c'))
    i.add(S([(224,326,1),(246,316),(256,321),(266,316),(288,326,1),(256,348)]),'ruby'); i.mark(tube([(246,288),(256,293),(266,288)],7),'#5a2c18')
    both(lambda f,m:i.add(f(tube([(256,126),(206,128),(160,170)],[26,22,18])),('straw','gold')[m],group='gold')); i.add(Polygon([(256,84),(284,126),(256,176),(228,126)]),['mint','leaf','emerald'],[L((256,60),(256,190)),L((200,126),(300,126))],group='leaf'); return i
def goblin_head():
    i=Icon(focus=(200,140))
    both(lambda f,m:i.add(f(S([(170,180,1),(100,130),(0,60,1),(10,170),(60,270),(170,320,1)])),[('lime','leaf'),('leaf','emerald')][m],[f(line((180,250),(90,200),(-10,130)))],group='leaf')); both(lambda f,m:i.add(f(S([(156,216,1),(100,170),(42,116,1),(56,180),(100,240),(160,270,1)])),('pink','rose')[m],group='rose'))
    i.add(S([(256,40),(340,60),(392,150),(386,270),(330,390),(256,480),(182,390),(126,270),(120,150),(172,60)]),['lime','leaf','leaf','emerald','moss'],[line((256,20),(256,180)),line((110,300),(180,290),(230,270)),line((402,300),(332,290),(282,270)),line((256,440),(256,500))],group='leaf')
    both(lambda f,m:i.add(f(S([(140,176,1),(190,176),(242,230,1),(210,256),(164,240)])),('straw','gold')[m],group='gold')); both(lambda f,m:i.mark(f(circ(200,220,10,17))))
    both(lambda f,m:i.add(f(S([(124,150,1),(180,138),(256,200,1),(250,234,1),(190,184),(132,186,1)])),('emerald','moss')[m],group='emerald'))
    i.add(S([(256,196),(282,236),(300,300),(272,330),(256,346,1),(240,330),(212,300),(230,236)]),['lime','leaf'],[L((256,180),(256,350))],group='lime')
    i.add(S([(136,306,1),(200,350),(256,358),(312,350),(376,306,1),(340,390),(256,430),(172,390)]),'night',group='cream')
    for x,y,s in((176,336,20),(214,353,20),(256,357,20),(298,353,20),(336,336,20)): i.add(Polygon([(x-s,y-3),(x+s,y-3),(x,y+40)]),'cream',group='cream')
    for x,y in((196,408),(236,425),(278,425),(316,408)): i.add(Polygon([(x-15,y),(x+15,y),(x,y-34)]),'straw',group='cream')
    i.add(circ(52,268,30).difference(circ(52,268,13)),'gold',group='gold'); return i
def hobbit_dwelling():
    i=Icon(focus=(236,330)); i.add(tube([(384,60),(420,20),(390,-20),(440,-60)],[24,46,50,20]),['cream','fog','steel'],across([(384,60),(420,20),(390,-20),(440,-60)],[.4,.7],80),group='fog'); i.add(R(346,60,412,200),['copper','ruby'],[L((330,120),(430,120))],group='copper'); i.add(R(334,46,424,76),'gold')
    i.add(S([(4,470,1),(16,330),(90,200),(230,110),(370,140),(470,260),(508,470,1)]),['lime','leaf','leaf','emerald','emerald','moss'],[line((236,330),(200,200),(210,90)),line((236,330),(330,210),(390,120)),line((236,330),(90,270),(0,290)),line((236,330),(400,300),(520,340)),line((236,330),(110,400),(0,440))],group='leaf')
    d=(222,350); i.add(circ(*d,142).intersection(box(0,0,512,470)),['fog','stone','rock'],rays(*d,[-165,-130,-95,-60,-25,10]),group='stone'); D=circ(*d,104).intersection(box(0,0,512,470)); i.add(D,['rose','ruby','ruby','wine'],[L((170,200),(170,500)),L((222,200),(222,500)),L((274,200),(274,500))],group='ruby'); i.add(circ(222,350,20),'gold')
    w=(420,366); i.add(circ(*w,52),'wood',group='wood'); i.add(circ(*w,34),['cream','straw','gold','amber'],[L((420,300),(420,420)),L((360,366),(480,366))],group='gold')
    i.add(S([(4,456,1),(120,452),(256,462),(400,450),(508,456,1),(500,512,1),(12,512,1)]),['emerald','moss'],[L((150,440),(130,520)),L((330,440),(350,520))],group='leaf'); i.add(S([(160,462,1),(288,462,1),(330,512,1),(120,512,1)]),['straw','tan'],[L((224,440),(224,520))],group='straw')
    for x,y,c in((66,372,'pink'),(96,300,'cream'),(330,190,'pink')): i.add(circ(x,y,17),c,group='pink')
    return i
def orc_head():
    i=Icon(focus=(190,130)); i.add(S([(210,60,1),(240,20),(200,-40,1),(290,-20),(330,-60,1),(320,10),(300,60,1)]),['umber','cocoa'],[L((256,-60),(262,70))],group='umber'); i.add(tube([(216,50),(298,50)],36),'gold')
    both(lambda f,m:i.add(f(S([(130,190,1),(60,150),(0,150,1),(30,220),(60,290),(130,300,1)])),('emerald','moss')[m],group='emerald'))
    i.add(S([(256,56),(350,80),(396,180),(410,300),(440,390),(380,480),(256,506),(132,480),(72,390),(102,300),(116,180),(162,80)]),['leaf','emerald','emerald','moss','moss'],[line((220,40),(226,140),(256,220)),line((292,40),(286,140),(256,220)),line((60,330),(150,330),(210,310)),line((452,330),(362,330),(302,310)),line((180,470),(190,520)),line((332,470),(322,520))],group='emerald')
    i.add(Polygon([(236,60),(276,60),(268,196),(244,196)]),'ruby',group='ruby')
    both(lambda f,m:i.add(f(S([(134,236,1),(190,226),(238,262,1),(196,284),(150,274)])),('straw','gold')[m],group='gold')); both(lambda f,m:i.mark(f(circ(198,256,12))))
    both(lambda f,m:i.add(f(S([(104,190,1),(180,184),(256,230,1),(250,266,1),(180,234),(112,238,1)])),('emerald','moss')[m],group='emerald'))
    i.add(S([(256,250),(300,300),(306,336),(256,346),(206,336),(212,300)]),['leaf','emerald'],[L((256,240),(256,350))],group='emerald'); both(lambda f,m:i.mark(f(circ(236,328,8,6))))
    i.add(S([(128,384),(256,362),(384,384),(370,424),(256,436),(142,424)]),'night',group='ruby')
    for x in(208,256,304): i.add(S([(x-20,366,1),(x+20,366,1),(x+15,398,1),(x-15,398,1)]),'straw',group='cream')
    both(lambda f,m:i.add(f(S([(122,436,1),(188,440,1),(184,380),(150,300,1),(124,370)])),('cream','cream')[m],[f(L((100,390),(200,396)))],group='cream')); 
    i.add(circ(466,266,30).difference(circ(466,266,13)),'gold',group='gold'); return i
def cave_entrance():
    """the Underdark: a cave mouth with glowing mushrooms"""
    i=Icon(focus=(256,360)); o=(256,340); i.add(S([(4,490,1),(20,330),(60,300,1),(70,170),(140,140,1),(170,50),(260,4,1),(350,40),(400,120,1),(450,160),(460,280,1),(500,340),(508,490,1)]),['fog','stone','slate','rock','storm','slate'],[bow(o,p,k) for p,k in(((-20,400),.06),((10,240),-.05),((90,60),.05),((215,-20),-.04),((330,-20),.05),((460,90),-.05),((530,250),.05),((530,410),-.05))],group='stone')
    M=S([(76,490,1),(90,350),(150,220),(256,130),(362,220),(422,350),(436,490,1)]); i.add(M,['violet','purple','purple','indigo'],rays(256,400,[-150,-112,-68,-30]),group='purple')
    for x,y,l in((176,190,80),(256,130,110),(336,190,80)): i.add(Polygon([(x-30,y),(x+30,y),(x,y+l)]).intersection(M.buffer(6)),'lilac',group='stone')
    for x,y,k,c in((148,430,.62,('mint','leaf')),(372,424,.66,('pink','magenta')),(256,366,1.25,('cream','aqua','teal'))):
        i.add(S([(x-15*k-4,y,1),(x+15*k+4,y,1),(x+24*k,498,1),(x-24*k,498,1)]),'cream',group='ice'); i.add(S([(x-84*k,y+14*k,1),(x-56*k,y-52*k),(x,y-84*k),(x+56*k,y-52*k),(x+84*k,y+14*k,1),(x,y-2*k)]),list(c),[bow((x-20*k,y-100*k),(x-34*k,y+30*k),.1)]+([bow((x+20*k,y-100*k),(x+34*k,y+30*k),-.1)] if k>1 else []),group=c[1])
    i.add(S([(0,484,1),(130,474),(256,486),(380,474),(512,484,1),(506,512,1),(6,512,1)]),['storm','cobalt'],[L((170,460),(170,520)),L((350,460),(350,520))],group='rock'); return i
def muscle_up():
    """a strongman heaves a boulder overhead"""
    i=Icon(focus=(200,60)); pose=[(256,206),(256,262),(256,360),(360,214),(338,110),(152,214),(174,110),(342,410),(352,494),(168,410),(146,494)]
    i.put(figure(pose,tunic=('ruby','rose','wine'),legs=('azure','cobalt'),skin=('tan','bronze'),hair=('umber','cocoa'),boots='leather',sleeve=('tan','bronze')),250,320,430)
    i.add(S([(70,60,1),(130,-40),(250,-90,1),(370,-60),(446,30,1),(420,120),(320,150,1),(180,150),(90,130,1)]),['cream','fog','stone','rock','slate'],[line((250,-90),(230,10),(270,160)),line((60,60),(230,10),(450,30)),line((180,150),(200,80),(230,10)),line((370,-60),(340,20),(320,160))],group='stone')
    b=[(180,120),(332,120)]; [i.add(circ(x,y+4,34),c,group='tan') for (x,y),c in zip(b,('tan','bronze'))]; return i
def duality_mask():
    """the mask that smiles on one side only"""
    i=Icon(focus=(170,150)); 
    for f,c in((lambda g:g,('rose','ruby')),(mirror,('ruby','wine'))): a=[(80,190),(20,260),(50,360),(8,450)]; i.add(f(tube(a,[50,46,44,8])),list(c),[f(x) for x in across(a,[.35,.66],80)],group='ruby')
    O=S([(256,40),(350,46),(440,14,1),(462,160),(430,320),(350,440),(256,500),(162,440),(82,320),(50,160),(72,14,1),(162,46)])
    i.add(O.intersection(box(0,0,256,512)),['cream','straw','gold','amber'],[line((40,120),(150,130),(260,90)),line((60,300),(130,270),(230,250),(260,250)),line((110,420),(180,400),(190,520))],group='gold'); i.add(O.intersection(box(256,0,512,512)),['lilac','violet','purple','purple','indigo'],[line((250,90),(362,130),(480,120)),line((250,250),(290,250),(380,270),(460,300)),line((330,520),(330,420),(400,400))],group='violet')
    i.add(S([(100,220,1),(160,160),(224,214,1),(160,192)]).buffer(9),'night',group='night'); i.add(S([(290,206,1),(350,186),(412,236,1),(350,244)]).buffer(6),'night',group='night'); i.add(circ(350,216,17),'gold')
    i.add(S([(118,316,1),(180,350),(256,356,1),(256,420,1),(180,400)]),['ruby'],group='night'); i.add(S([(256,356,1),(330,360),(388,424,1),(330,406),(256,420,1)]),'night',group='night')
    i.add(S([(350,262,1),(374,310),(350,336),(326,310)]),'aqua',group='aqua'); return i
def think():
    """insight: the inner eye reads people"""
    i=Icon(focus=(220,170)); i.put(profile(skin=('tan','tan','bronze'),cloth='emerald',mind='violet'),256,256,500)
    i.add(P("M116 178Q210 88 320 170Q220 262 116 178Z"),'cream',group='cream'); i.add(circ(216,176,37),['gold','amber'],[L((216,100),(216,240))],group='gold'); i.mark(circ(216,176,14))
    for a,l in((-150,90),(-120,110),(-90,120),(-60,110),(-30,90)):
        q=lambda r,d:(236+r*math.cos(math.radians(a+d)),90+r*.8*math.sin(math.radians(a+d))); i.behind(Polygon([(q(120,-7)),q(130+l,0),q(120,7)]),'gold' if a%60 else 'straw',group='gold')
    return i
def semi_closed_eye():
    """perception: a wide open eye that throws light"""
    i=Icon(focus=(236,236))
    for k,a in enumerate(range(-160,-10,28)): 
        q=lambda r,d:(256+r*math.cos(math.radians(a+d)),262+r*.92*math.sin(math.radians(a+d))); i.add(Polygon([q(150,-9),q(262 if k%2 else 236,0),q(150,9)]),('gold','straw')[k%2],group='gold')
    p=eye(iris=('sky','azure','cobalt'),pupil='round',lid=('aqua','teal','petrol'),white='cream'); i.put(p,256,290,500,cuts=True); i.put(spark(('cream','cream','cream','cream')),222,256,60,cuts=False); return i
def candles():
    """altar candles, the middle flame shines"""
    i=Icon(focus=(256,100))
    for sh,c,cu,g in burst(256,96,50,150,('gold','amber'),12,.8).l: i.add(sh,c,group='gold')
    for x,t,w,c in((116,240,74,('cream','straw','tan')),(396,214,74,('straw','gold','tan')),(256,190,92,('cream','straw','gold'))):
        i.add(S([(x-w/2,t,1),(x-w*.2,t+10),(x+w*.2,t-6),(x+w/2,t,1),(x+w/2,430,1),(x-w/2,430,1)]),list(c),[bow((x-80,t+80),(x+80,t+60)),bow((x-80,t+150),(x+80,t+160))],group='cream')
        i.add(tube([(x-w*.26,t+6),(x-w*.28,t+66)],[24,30]),'cream',group='cream'); i.put(flamelet(('flame','gold','cream')),x,t-74*w/84,150*w/84)
    i.add(S([(40,414,1),(472,414,1),(450,450),(62,450)]),['straw','gold','amber'],[L((180,400),(180,470)),L((332,400),(332,470))],group='gold')
    i.add(S([(20,446,1),(492,446,1),(500,540,1),(440,520,1),(380,540,1),(320,520,1),(256,546,1),(192,520,1),(132,540,1),(72,520,1),(12,540,1)]),['rose','ruby','ruby','wine'],[L((132,430),(132,560)),L((380,430),(380,560))],group='ruby'); i.add(Polygon([(256,452),(284,484),(256,516),(228,484)]),'gold',group='gold'); return i
def campfire():
    i=Icon(focus=(256,300)); i.put(flame(),256,200,400)
    for a,b,c in(((40,380),(470,480),('copper','brown','umber')),((472,380),(42,480),('tan','wood','copper','brown'))):
        i.add(tube([a,b],74),list(c),across([a,b],[.3,.5,.72],110),group='wood')
        i.add(circ(*b,40),'straw',group='tan'); i.mark(circ(*b,17).difference(circ(*b,8)),'#8a5428')
    return i
def gears():
    i=Icon(focus=(170,130)); i.put(gear_part(8,240,180,80,('cream','steel','slate'),('azure','cobalt'),'aqua'),400,130,230,10); i.put(gear_part(8,240,180,80,('tan','copper','brown'),('leaf','emerald'),'straw'),404,390,240,22)
    p=gear_part(10,240,186,78,('straw','gold','amber'),('copper','leather','brown'),None); p.add(circ(256,256,78),['pink','rose','ruby','wine'],rays(256,256,[-30,60,150,240])); i.put(p,196,262,390,6,cuts=True); return i
def dragon_breath():
    i=Icon(focus=(230,240)); F=S([(200,236,1),(320,190),(400,90,1),(400,170),(500,130,1),(462,220),(520,280,1),(456,310),(500,420,1),(400,380),(390,470,1),(310,370)])
    f=lambda k:AF.scale(F,k,k,origin=(204,246)); a=[-28,-8,14,36]; i.add(F,['flame','ruby','ruby','wine'],rays(204,246,a),group='ruby'); i.add(f(.74),['gold','amber','flame'],rays(204,246,[-12,18]),group='amber'); i.add(f(.46),['cream','straw'],[L((290,150),(290,380))],group='gold')
    for p,w,c in(([(110,130),(60,50),(-40,20)],[60,44,6],('cream','straw')),([(80,190),(10,150),(-70,170)],[54,38,6],('straw','tan'))): i.add(tube(p,w),list(c),across(p,[.45],90),group='straw')
    i.add(S([(-40,500,1),(-30,380),(10,270),(60,180),(110,110),(180,84),(214,104),(290,120),(346,112,1),(362,160),(340,196,1),(270,204),(200,232,1),(176,262),(230,290),(300,290,1),(296,330),(220,356),(160,360),(140,420),(150,500,1)]),['lime','leaf','emerald','emerald','moss'],[line((110,90),(130,200),(200,236)),line((230,90),(210,160),(130,200)),line((-20,280),(60,280),(176,262)),line((-60,380),(40,370),(160,360)),line((60,280),(130,200))],group='emerald')
    for x,y,d in((334,196,40),(296,200,34),(250,212,28)): i.add(Polygon([(x-13,y-6),(x+13,y-6),(x,y+d)]),'cream',group='straw')
    i.add(Polygon([(268,294),(296,292),(286,256)]),'cream',group='straw'); i.add(S([(156,146,1),(190,134),(222,160,1),(188,170)]),'gold',group='gold'); i.mark(circ(194,152,7,14)); i.mark(circ(332,142,8))
    for x,y in((30,240),(0,310),(-24,390)): i.add(Polygon([(x+4,y-34),(x-56,y-26),(x-10,y+30)]),'amber',group='straw')
    return i
def dragon_shield():
    """scaled shield with a dragon's eye"""
    i=Icon(focus=(230,210)); G=P("M256 14C322 52 390 66 458 64C470 240 424 402 256 498C88 402 42 240 54 64C122 66 190 52 256 14Z"); f=(256,214)
    i.add(G,['straw','gold','amber'],rays(*f,[-125,-90,-55,-20,18,52,90,128,162,200]),group='gold'); I=G.buffer(-44); i.add(I,'moss',group='emerald')
    for r in range(6,-1,-1):
        for k in range(-3,4):
            x=256+k*82+(41 if r%2 else 0); y=76+r*58; sc=S([(x-41,y-30,1),(x+41,y-30,1),(x+38,y+24),(x,y+58,1),(x-38,y+24)]).intersection(I)
            if sc.area>300: i.add(sc,('lime','leaf','emerald','leaf','emerald','emerald','moss')[min(6,r+(1 if k>0 else 0))],group='emerald')
    i.add(P("M76 210Q256 80 436 210Q256 356 76 210Z").intersection(I.buffer(10)),['wine','ruby','ruby'],rays(256,214,[-90,-20,90,200]),group='ruby'); i.add(P("M110 212Q256 122 402 212Q256 314 110 212Z"),['straw','gold','amber'],rays(256,214,[-60,60,120,240]),group='gold'); i.add(circ(256,214,42),'cream',group='gold'); i.mark(P("M256 160Q280 214 256 268Q232 214 256 160Z")); return i
def spiked_dragon_head(): return auto('spiked-dragon-head',['gold','amber','flame','ruby','ruby','wine'],['cream','straw','gold'],focus=(330,170),panes=16)
def war_axe():
    """dwarf warrior before crossed axe and hammer"""
    i=Icon(focus=(220,150)); i.put(axe(double=True),256,250,560,42); i.put(hammer(head=('cream','ice','slate')),256,250,540,-42)
    i.add(S([(130,230),(256,200),(382,230),(400,330),(360,430),(300,470),(256,530,1),(212,470),(152,430),(112,330)]),['amber','copper','flame','copper','brown'],[line((256,300),(256,540)),line((170,220),(180,340),(212,480)),line((342,220),(332,340),(300,480))],group='copper')
    i.add(S([(164,200,1),(348,200,1),(340,284),(256,310),(172,284)]),['peach','tan'],[L((256,180),(256,250))],group='peach')
    both(lambda f,m:i.add(f(S([(256,290,1),(210,276),(150,310),(120,370,1),(200,356),(256,330,1)])),('amber','copper')[m],group='copper')); i.add(S([(256,216),(286,256),(280,294),(232,294),(226,256)]),'copper',group='peach')
    both(lambda f,m:i.mark(f(circ(204,244,11,13))))
    i.add(S([(136,206,1),(150,110),(256,50),(362,110),(376,206,1),(256,190)]),['cream','ice','steel','slate'],[line((206,40),(196,120),(196,220)),line((306,40),(316,120),(316,220))],group='steel'); i.add(tube([(124,206),(256,190),(388,206)],38),['straw','gold','amber'],[L((190,150),(190,240)),L((322,150),(322,240))],group='gold')
    i.add(S([(236,50,1),(276,50,1),(280,240),(256,262,1),(232,240)]),'gold',group='gold'); i.add(circ(256,128,20),'ruby',group='ruby'); i.add(tube([(230,440),(282,440)],28),'gold',group='gold'); return i
def beer_stein():
    i=Icon(focus=(190,110)); a=[(350,190),(460,190),(470,330),(350,390)]; i.add(tube(a,[46,50,50,46]),['straw','gold','amber'],across(a,[.33,.66],90),group='gold')
    i.add(S([(84,130,1),(364,130,1),(388,480,1),(256,500),(60,480,1)]),['tan','wood','copper','leather','brown'],[L((160,100),(144,520)),L((226,100),(226,520)),L((294,100),(308,520))],group='wood')
    for y,h in((226,40),(420,44)): i.add(tube([(70,y),(224,y+14),(380,y)],h),['straw','gold','amber'],[L((140,y-50),(140,y+60)),L((308,y-50),(308,y+60))],group='gold')
    i.add(unary_union([circ(90,120,56),circ(170,70,70),circ(270,60,64),circ(354,112,58),R(80,90,360,160),tube([(130,130),(130,250)],[60,50]),tube([(250,130),(250,200)],[60,48])]).buffer(8).buffer(-8),['cream','cream','fog','ice'],[line((150,-10),(170,80),(200,180)),line((40,150),(120,130),(172,90)),line((250,0),(280,100),(290,180))],group='cream')
    i.add(S([(224,286,1),(262,330),(224,376,1),(186,330)]),'ruby',group='ruby'); return i
def pocket_bow():
    i=Icon(focus=(360,130)); p=Part(); b=[(70,-30),(210,0),(330,110),(346,256),(330,402),(210,512),(70,542)]
    p.add(tube([(74,-20),(40,256)],15).union(tube([(40,256),(74,532)],15)),'ice',group='ice'); p.add(tube(b,[18,48,60,56,60,48,18]),['tan','gold','copper','leather','brown'],across(b,[.18,.34,.66,.82],100),group='wood')
    p.add(tube([(334,190),(346,256),(334,322)],72),['leaf','emerald'],across([(334,190),(346,256),(334,322)],[.5],100),group='emerald')
    for y,r in((60,-20),(452,-160)): p.put(leaf(),300,y,130,r+60)
    q=Part(); q.put(arrow(),256,256,500); T=q.l
    i.put(p,250,262,520,-45,cuts=True); i.put(arrow(head=('cream','ice','sky')),274,238,560,45); return i
def brain(): return auto('brain',['cream','pink','pink','rose','magenta','violet'],['pink','rose'],ground=['wine'],focus=(180,120),panes=16,bold=4)
def crystal_ball():
    i=Icon(focus=(200,140)); i.add(S([(120,400,1),(392,400,1),(430,500,1),(82,500,1)]),['straw','gold','amber'],[L((200,380),(190,520)),L((312,380),(322,520))],group='gold')
    C=circ(256,220,206); i.add(C,['ice','sky','azure','violet','cobalt'],rays(256,220,range(-150,210,45)),group='azure'); b=brain(); T=lambda g:AF.translate(AF.scale(g,.62,.62,origin=(256,256)),2,-28)
    U=unary_union([p for p,_,_ in b.p]).buffer(6).buffer(-6); i.add(T(U),'pink'); [i.add(T(p),c,group='pink') for p,c,_ in b.p]; i.add(S([(100,190),(140,100),(196,64),(170,130),(130,200)]),'cream',group='azure'); return i
def ioun(cols,inner,sz):
    i=Icon(focus=(180,140)); v=[(256,10),(420,150),(420,360),(256,502),(92,360),(92,150)]; m=(256,256)
    i.add(Polygon(v),cols,rays(*m,[-90,-35,35,90,145,215]),group=cols[2]); i.put(inner,256,256,sz)
    a=[(40,330),(10,250),(60,170)]; i.behind(tube([(30,360),(-20,250),(50,150)],[8,30,8]),'gold'); i.behind(tube([(482,150),(532,250),(462,360)],[8,30,8]),'gold'); return i
def heart_tower():
    i=Icon(focus=(230,220))
    i.add(S([(120,130,1),(392,130,1),(400,430,1),(112,430,1)]),['cream','fog','stone','rock','slate'],[L((90,200),(420,200)),L((90,350),(420,350)),L((180,100),(180,200)),L((256,100),(256,200)),L((332,100),(332,200)),L((190,350),(190,450)),L((322,350),(322,450))],group='stone')
    i.add(Polygon([(70,20),(142,20),(142,64),(184,64),(184,20),(328,20),(328,64),(370,64),(370,20),(442,20),(442,110),(400,150),(112,150),(70,110)]),['cream','fog','stone','slate'],[L((160,0),(160,170)),L((256,0),(256,170)),L((352,0),(352,170))],group='stone')
    i.add(Polygon([(106,420),(406,420),(456,500),(56,500)]),['stone','rock','slate'],[L((190,400),(170,520)),L((322,400),(342,520))],group='stone'); H=heart()
    q=Icon(); q.put(H,256,276,250); i.add(unary_union([p for p,_,_ in q.p]).buffer(22),['straw','gold','amber'],rays(256,276,[-90,-30,30,90,150,210]),group='gold'); i.put(H,256,276,250,cuts=True); return i
def horned_skull(b=('violet','purple','indigo'),eyes='gold',horn=('straw','tan','copper','brown')):
    i=Icon(focus=(256,250)); i.put(flame(outer=b,mid=(b[0],b[1],b[1]),core=(b[1],b[1])),256,220,420)
    def h(f,m): a=[(190,170),(90,90),(-20,150),(-30,290),(60,340),(110,280)]; i.add(f(tube(a,[84,96,88,72,48,8])),list(horn),[f(x) for x in across(a,[.18,.34,.5,.66,.82],130)],group='tan')
    both(h); i.put(skull(eyes=eyes),256,320,370)
    both(lambda f,m:i.add(f(S([(140,270,1),(180,262),(256,316,1),(246,340,1),(190,306)])),'bone',group='cream')); both(lambda f,m:i.add(f(Polygon([(196,440),(226,440),(212,500)])),'straw',group='cream')); return i
def hunter_eyes():
    """keen senses: a lynx, all ears and eyes"""
    i=Icon(focus=(230,170))
    both(lambda f,m:i.add(f(Polygon([(100,250),(84,90),(40,-20),(130,50),(226,140)])),('copper','brown')[m],group='copper')); both(lambda f,m:i.add(f(Polygon([(122,200),(106,96),(192,146)])),'rose',group='rose')); both(lambda f,m:i.add(f(Polygon([(40,-20),(78,54),(112,34)])),'umber',group='umber'))
    both(lambda f,m:i.add(f(S([(256,120,1),(160,140),(96,230),(80,320),(10,360,1),(80,376),(40,440,1),(116,430),(130,490,1),(200,450),(256,470,1)])),(('gold','amber','copper'),('amber','copper','brown'))[m],[f(line((50,300),(140,330),(210,460))),f(line((90,230),(170,210),(260,200)))],group='amber'))
    i.add(S([(256,90),(290,130),(276,230),(256,260,1),(236,230),(222,130)]),['straw','gold'],[L((256,60),(256,270))],group='amber')
    both(lambda f,m:i.add(f(S([(110,262,1),(150,196),(210,212),(240,282,1),(180,306)])),'umber',group='umber')); both(lambda f,m:i.add(f(S([(130,258,1),(160,214),(206,228),(226,276,1),(176,290)])),('lime','leaf')[m],group='lime')); both(lambda f,m:i.mark(f(circ(182,252,11,30)))); 
    both(lambda f,m:i.add(f(S([(256,330,1),(190,326),(160,370),(200,424),(256,420,1)])),('cream','straw')[m],group='cream')); i.add(S([(256,420),(290,424),(256,476,1),(222,424)]),'cream',group='cream'); i.add(S([(212,304,1),(300,304,1),(256,356,1)]),'rose',group='rose')
    both(lambda f,m:[i.mark(f(circ(x,y,6))) for x,y in((200,366),(190,392))]); return i
def fanged_skull():
    """menacing: tusked war skull with painted brow"""
    i=Icon(focus=(230,130)); 
    for k,(x,y,r) in enumerate(((60,150,-62),(110,60,-34),(196,0,-12),(316,0,12),(402,60,34),(452,150,62))): i.add(AF.rotate(Polygon([(x-44,y+110),(x,y-70),(x+44,y+110)]),r,origin=(x,y+110)),('flame','ruby','flame','ruby','ruby','wine')[k],group='ruby')
    i.put(skull(eyes='ruby'),256,300,440)
    both(lambda f,m:i.add(f(S([(96,232,1),(150,220),(256,286,1),(246,318,1),(180,278),(104,284,1)])),('ruby','wine')[m],group='ruby')); i.add(Polygon([(230,90),(282,90),(268,236),(244,236)]),'ruby',group='ruby')
    both(lambda f,m:i.add(f(S([(128,470,1),(186,476,1),(188,410),(150,320,1),(124,396)])),('cream','straw')[m],[f(L((100,410),(210,414)))],group='cream')); return i
def ninja():
    """a small folk sneaks past, wrapped in a leaf-green cloak"""
    i=Icon(focus=(330,150)); i.put(figure('sneak',tunic=('copper','leather','brown'),legs=('slate','storm'),skin=('peach','tan'),hair=('copper','brown'),boots='tan',cloak=('leaf','emerald','moss')),240,270,430)
    for x,y,s,r in((40,470,170,-40),(130,480,150,10),(420,470,190,-14),(490,470,170,34),(340,490,130,-30)): i.put(leaf(('leaf','emerald','moss','moss')),x,y,s,r)
    return i
def crossed_axes():
    i=Icon(focus=(190,120))
    for k,f in enumerate((False,True)):
        p=Part(); a=[(256,30),(256,560)]; p.add(tube(a,[40,48]),['wood','copper','brown'],across(a,[.5,.72],80),group='wood'); p.add(tube([(256,470),(256,550)],60),['ruby','wine'],[L((200,510),(310,510))],group='ruby'); p.add(circ(256,580,34),'gold')
        p.add(S([(274,70,1),(340,70),(420,-10,1),(480,130),(420,290,1),(340,206),(274,206,1)]),['ice','steel','azure'] if not k else ['sky','steel','slate'],[line((260,138),(460,138)),line((380,0),(390,130),(380,270))],group='steel'); p.add(S([(420,-10,1),(500,130),(420,290,1),(446,130)]),'cream',group='steel')
        p.add(S([(238,84,1),(170,60,1),(150,138,1),(170,216,1),(238,192,1)]),['steel','slate'],group='steel'); p.add(S([(216,44,1),(296,44,1),(296,232,1),(216,232,1)]),['straw','gold','amber'],[L((200,138),(310,138))],group='gold'); i.put(p,256,250,570,-40 if f else 40,flip=f,cuts=True)
    for x,y,s in((256,450,130),): i.put(drop(('pink','rose','ruby','wine')),x,y,s)
    return i
def anvil():
    i=Icon(focus=(250,190)); 
    for sh,c,cu,g in burst(256,206,40,190,('straw','gold','amber'),14,.7).l: i.add(sh,c,group='gold')
    i.add(S([(10,250,1),(110,240,1),(420,240,1),(420,336,1),(350,350),(316,400),(350,440),(400,456,1),(400,506,1),(112,506,1),(112,456,1),(170,440),(200,400),(170,356),(110,346),(50,306)]),['ice','steel','sky','slate','azure','storm','cobalt'],[L((110,200),(110,360)),L((90,342),(430,342)),L((256,342),(256,456)),L((90,456),(420,456)),L((266,220),(266,342)),L((256,456),(256,520))],group='steel'); i.add(R(420,250,500,310),['steel','slate'],[L((460,230),(460,330))],group='steel')
    i.add(tube([(130,216),(400,216)],44),['cream','gold','amber','flame'],[L((200,180),(200,250)),L((290,180),(290,250)),L((350,180),(350,250))],group='amber'); i.put(hammer(head=('cream','ice','slate'),haft=('wood','copper','brown')),330,90,380,64); return i
def tiefling():
    """infernal legacy: red skin, swept horns, burning eyes, hellfire behind"""
    i=Icon(focus=(256,250)); i.put(flame(outer=('gold','amber','flame','ruby'),mid=('amber','flame','flame'),core=('flame','flame')),256,190,400)
    def hn(f,m): a=[(200,200),(110,170),(50,90),(84,-10)]; i.add(f(tube(a,[84,78,54,6])),['cream','bone','tan','brown'],[f(x) for x in across(a,[.25,.45,.65,.83],120)],group='tan')
    def er(f,m): i.add(f(S([(150,300,1),(90,260),(20,250,1),(70,330),(150,372,1)])),['rose','wine'],[f(L((150,336),(20,250)))],group='ruby')
    both(er); i.add(S([(256,130),(350,150),(400,240),(386,350),(330,440),(256,506,1),(182,440),(126,350),(112,240),(162,150)]),['rose','ruby','ruby','wine'],[L((256,100),(256,250)),line((100,360),(180,370),(256,400)),line((412,360),(332,370),(256,400)),L((256,440),(256,520))],group='ruby')
    both(hn); i.add(S([(130,300,1),(116,200),(180,130),(256,112),(332,130),(396,200),(382,300,1),(346,210),(256,250,1),(166,210)]),['violet','purple','indigo'],[L((256,90),(256,260)),line((190,110),(170,230)),line((322,110),(342,230))],group='purple')
    both(lambda f,m:i.add(f(S([(150,276,1),(196,282),(238,318,1),(180,324)])),'gold',group='gold')); both(lambda f,m:i.mark(f(circ(200,304,9,13))))
    i.mark(S([(186,406,1),(256,424),(326,406,1),(256,446)])); both(lambda f,m:i.mark(f(Polygon([(214,412),(236,418),(224,440)])),'#fff6da')); both(lambda f,m:i.mark(f(circ(242,370,6)))); return i
ICONS={'spikes':spikes,'elderberry':elderberry,'spyglass':spyglass,'stable':stable,'yarn':yarn,'camping-tent':camping_tent,'lockpicks':lockpicks,'flint-spark':flint_spark,'gear-hammer':gear_hammer,'torch':torch,
 'totem-head':totem_head,'trident':trident,'violin':violin,'war-pick':war_pick,'warhammer':warhammer,'pirate-cannon':pirate_cannon,'waterskin':waterskin,
 'spinning-wheel':spinning_wheel,'sword-smithing':sword_smithing,'wood-axe':wood_axe,'toolbox':toolbox,'hearing-disabled':hearing_disabled,'tired-eye':tired_eye,'star-struck':star_struck,'sleepy':sleepy,'death-skull':death_skull,
 'octopus':octopus,'woman-elf-face':woman_elf_face,'goblin-head':goblin_head,'hobbit-dwelling':hobbit_dwelling,'orc-head':orc_head,'cave-entrance':cave_entrance,'muscle-up':muscle_up,'duality-mask':duality_mask,
 'think':think,'semi-closed-eye':semi_closed_eye,'candles':candles,'campfire':campfire,'gears':gears,'dragon-breath':dragon_breath,'dragon-shield':dragon_shield,'spiked-dragon-head':spiked_dragon_head,'war-axe':war_axe,'beer-stein':beer_stein,'pocket-bow':pocket_bow,
 'brain':brain,'horned-skull':horned_skull,'hunter-eyes':hunter_eyes,'fanged-skull':fanged_skull,'ninja-heroic-stance':ninja,'heart-tower':heart_tower,'crossed-axes':crossed_axes,'anvil':anvil,
 'horned-skull~red':tiefling,'brain~ball':crystal_ball,
 'heart-tower~ioun':lambda:ioun(['cream','pink','rose','pink','magenta','rose'],heart(),210)}
USE={'trait.infernal-legacy':'horned-skull~red','item.crystal-ball-of-mind-reading':'brain~ball','item.ioun-stone-of-fortitude':'heart-tower~ioun'}
