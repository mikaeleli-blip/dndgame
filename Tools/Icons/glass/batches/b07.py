"""batch 07: barbarian, bard, cleric, druid, fighter"""
from glass import *
from parts import *
M=mirror
def both(a,g,cols,cuts=(),group=None):
    a.add(g,cols,list(cuts),group=group); a.add(M(g),cols,[M(c) for c in cuts],group=group); return a
def U_(*g): return unary_union(list(g))
def note(x,y,k=1,two=False):
    """musical note, head at x,y"""
    h=lambda a,b:tilt(circ(a,b,42,30),-24,(a,b))
    if two: g=U_(h(0,0),h(150,-22),Polygon([(20,-8),(40,-14),(40,-200),(20,-196)]),Polygon([(170,-30),(190,-36),(190,-240),(170,-236)]),Polygon([(20,-226),(190,-262),(190,-204),(20,-168)]))
    else: g=U_(h(0,0),Polygon([(18,-6),(40,-14),(40,-200),(18,-210)]),P("M18 -210C40 -150 110 -150 104 -60C92 -100 60 -112 32 -118Z"))
    return AF.translate(AF.scale(g,k,k,origin=(0,0)),x,y)
def strings(a,ls,w=8,col='straw'):
    for l in ls: a.mark(l.buffer(w/2),col)
def laurel(a,cx=256,cy=270,R=205,cols=('lime','leaf','emerald'),n=6,a0=100,a1=235,s=92):
    """two branches of leaves, open at the top"""
    for m in(0,1):
        pts=[(cx+R*math.cos(math.radians(t)),cy+R*math.sin(math.radians(t))) for t in range(a0-8,a1,12)]; g=tube(pts,[18,8]); a.add(M(g) if m else g,cols[-1],group=cols[1])
        for k in range(n):
            t=a0+(a1-a0)*(k+.4)/n; x,y=cx+R*math.cos(math.radians(t)),cy+R*math.sin(math.radians(t))
            for o,c in((24,0),(-20,1)):
                xx,yy=x+o*math.cos(math.radians(t)),y+o*math.sin(math.radians(t)); d=t+90+(28 if o<0 else -28)
                g=S([(0,0,1),(s*.4,-s*.22),(s,0,1),(s*.4,s*.22)]); g=AF.translate(AF.rotate(g,d,origin=(0,0)),xx,yy); a.add(M(g) if m else g,cols[(k+c)%2 if k<n-1 else 0],group=cols[1])
# ============================================================ barbarian
def barbarian():
    i=Icon(focus=(230,210))
    both(i,S([(150,150),(96,220),(84,330),(52,420),(96,500,1),(150,480),(190,400),(200,200)]),['flame','ruby','wine'],[line((60,330),(130,330),(200,310)),line((130,190),(130,330),(100,500))],'ruby')
    for f in(lambda g:g,M):
        p=[(150,150),(66,150),(18,92),(34,8)]; i.add(f(tube(p,[84,74,50,6])),['bone','straw','amber'],[f(l) for l in across(p,[.3,.6],120)],group='bone')
    i.add(S([(150,170,1),(362,170,1),(378,250),(350,350),(256,400),(162,350),(134,250)]),['peach','peach','tan'],[line((140,300),(206,320),(256,300)),line((372,300),(306,320),(256,300))],group='peach')
    i.add(S([(118,196,1),(130,100),(256,34),(382,100),(394,196,1),(256,168)]),['fur','brown','umber'],[line((190,40),(200,110),(180,200)),line((322,40),(312,110),(332,200))],group='brown')
    i.add(S([(112,172,1),(256,136),(400,172,1),(396,222,1),(256,184),(116,222,1)]),['gold','amber'],[L((180,130),(184,230)),L((332,130),(328,230))],group='gold')
    both(i,Polygon([(140,226),(160,216),(244,256),(238,280),(150,250)]),'umber')
    both(i,P("M156 258L232 284C216 306 170 302 156 258Z"),'cream'); both(i,Polygon([(150,296),(196,310),(180,350),(158,340)]),'azure')
    for x in(204,308): i.mark(circ(x,281,10))
    i.add(S([(236,270,1),(276,270,1),(294,330),(256,346),(218,330)]),'tan',group='peach')
    b=S([(140,330,1),(196,356),(256,342),(316,356),(372,330,1),(366,420),(310,470),(256,512,1),(202,470),(146,420)])
    i.add(b,['amber','flame','ruby','flame'],[line((220,340),(214,400),(196,480)),line((292,340),(298,400),(316,480)),line((256,390),(256,512))],group='flame')
    i.add(S([(204,374),(256,360),(308,374),(290,396),(256,390),(222,396)]),'night'); i.add(circ(256,166,28),'ruby'); return i
def scimitar(blade=('cream','ice','sky','azure'),hilt=('gold','amber'),grip='ruby'):
    a=Part(grip=(256,450)); e=P("M236 380C250 260 210 160 120 70C250 90 346 210 300 380Z")
    a.add(e,list(blade),[bow((180,250),(340,210),.05),bow((180,320),(340,300),.05),bow((120,150),(290,110),.1)],group='ice')
    a.add(S([(176,372),(256,384),(352,362),(360,396),(256,418),(172,404)]),list(hilt),[L((256,360),(256,430))],group='gold'); a.add(tube([(266,410),(270,460),(292,500)],[42,40,46]),grip); return a.add(circ(300,516,28),hilt[0],group='gold')
def axe_swing():
    i=Icon(focus=(330,110)); L_,R=figure.hands('strike')
    for R,w,cs,e in((262,66,('cream','straw','gold','amber','flame'),74),(180,40,('amber','flame','ruby'),30)):
        p=[(236+R*math.cos(math.radians(t)),262+R*math.sin(math.radians(t))) for t in range(-112,e,14)]; i.add(tube(p,[w*(1-k/(len(p)-1))+2 for k in range(len(p))]),list(cs),across(p,[.2,.42,.66],140),group=cs[1])
    i.put(axe(double=True),160,66,350,-58,col={'azure':'steel'})
    i.put(figure('strike',tunic=('ruby','wine','flame'),skin=('tan','bronze'),hair=('flame','ruby'),legs=('leather','brown'),cloak=None,boots='umber'),240,300,420); return i
def burning_passion():
    i=Icon(focus=(230,300))
    i.put(flame(outer=('gold','amber','flame','ruby','wine'),mid=('straw','gold','amber'),core=('straw','straw')),256,236,480)
    i.put(heart(),256,340,310); return i
def spiked_shield():
    i=Icon()
    for k in range(8):
        t=45*k-90+8; g=Polygon([(196,-40),(300,0),(196,40)]); i.add(AF.translate(AF.rotate(g,t,origin=(0,0)),256,256),['cream','steel'] if k in(0,6,7) else ['steel','slate'],[AF.translate(AF.rotate(L((150,0),(320,0)),t,origin=(0,0)),256,256)],group='steel')
    c=(256,256); i.add(circ(*c,206),['gold','amber','gold','amber','brown'],rays(*c,range(30,390,60)),group='gold')
    i.add(circ(*c,160),['rose','ruby','ruby','wine'],rays(*c,range(8,368,60)),group='ruby')
    i.add(circ(*c,92),['gold','amber'],rays(*c,[20,140,260]),group='gold')
    i.add(S([(200,268),(256,312),(312,268),(290,220),(196,104,1),(206,220)]),['cream','steel','slate'],[line((196,100),(244,220),(236,320)),line((190,100),(280,220),(290,310))],group='steel'); return i
def tome2(cover,edge,strap,lock,sign=None):
    a=Part(); a.add(S([(80,466,1),(420,466,1),(440,486,1),(440,30,1),(420,40,1),(110,512,1)]),'cream')
    a.add(box(96,20,452,500),['cream','straw','paper'],[L((90,482),(460,482))],group='cream')
    a.add(S([(60,40),(80,10),(410,10,1),(424,24,1),(424,452,1),(90,452),(60,470)]),list(cover),[line((60,130),(256,120),(424,130)),line((60,340),(256,330),(424,340)),L((250,0),(250,460))],group=cover[1])
    a.add(S([(40,40),(64,8),(108,8,1),(108,470),(108,492,1),(70,492),(40,460)]),list(edge),[L((30,150),(120,150)),L((30,330),(120,330))],group=edge[0]); return a
def secret_book(cover=('violet','purple','purple','indigo'),edge=('lilac','violet','purple'),glow=('cream','straw','gold')):
    i=Icon(focus=(300,240)); a=tome2(cover,edge,None,None)
    for y in(96,372): a.add(box(40,y-26,440,y+26),['gold','amber'],[L((150,y-40),(150,y+40)),L((330,y-40),(330,y+40))],group='gold')
    a.add(tube([(206,236),(206,170),(266,130),(326,170),(326,236)],30),['steel','cream'],[L((266,100),(266,180))],group='steel')
    a.add(S([(172,214,1),(360,214,1),(360,320),(340,350),(192,350),(172,320)]),['straw','gold','amber'],[L((266,200),(266,360)),L((160,284),(370,284))],group='gold')
    a.mark(U_(circ(266,264,22),Polygon([(256,270),(276,270),(288,326),(244,326)])),'#241560')
    i.put(a,256,256,480,-12); return i
def harp():
    i=Icon(focus=(200,120))
    inner=S([(130,100,1),(220,140),(330,120),(420,110,1),(330,300),(180,440,1),(140,440,1)])
    i.add(inner,['lilac','violet','purple','indigo'],[L((190,90),(180,460)),L((250,90),(232,460)),L((316,90),(290,460)),L((376,90),(340,400))],group='purple')
    sb=[(440,100),(400,240),(300,370),(140,470)]; i.add(tube(sb,[40,62,74,84]),['wood','leather','brown','umber'],across(sb,[.25,.5,.75],120),group='wood')
    p=[(114,470),(108,300),(110,110)]; i.add(tube(p,[46,40,50]),['straw','gold','amber'],across(p,[.3,.55,.8],90),group='gold')
    q=[(96,96),(150,60),(240,110),(340,84),(430,50),(470,90),(440,120)]; i.add(tube(q,[56,64,56,52,56,44,20]),['cream','straw','gold','amber'],across(q,[.2,.4,.6,.8],110),group='gold')
    i.add(S([(40,470,1),(256,452),(250,506,1),(40,506,1)]),['gold','amber'],[L((140,440),(140,512))],group='gold'); i.add(circ(100,92,40),'cream',group='gold')
    strings(i,[L((172,122),(172,430)),L((212,134),(208,410)),L((254,134),(250,380)),L((296,128),(292,346)),L((338,120),(334,300)),L((380,110),(374,236))]); i.put(spark(),410,400,170); return i
def dulcimer():
    i=Icon(focus=(200,160)); T=Polygon([(120,110),(392,110),(500,400),(12,400)])
    a=Part(); a.add(T,['copper','leather','brown','umber'],[L((160,100),(90,410)),L((352,100),(422,410))],group='leather'); a.add(T.buffer(-34,join_style=2),['gold','amber','wood','wood'],[L((200,100),(180,410)),L((312,100),(332,410))],group='gold')
    a.add(circ(256,330,40),'ruby').add(circ(256,330,17),'cream',group='ruby')
    strings(a,[L((256-w,y),(256+w,y)) for y,w in((166,108),(196,118),(226,130),(256,142),(286,154))],8,'cream'); i.put(a,256,300,500,0)
    for f in(lambda g:g,M):
        p=[(60,40),(200,150),(330,220)]; i.add(f(tube(p,[20,24,22])),['wood','brown'],[f(l) for l in across(p,[.5],60)],group='wood'); i.add(f(tilt(circ(344,226,42,24),30,(344,226))),'ruby')
    return i
def quill(a=None):
    a=Part(); a.add(P("M256 0C330 60 370 180 330 290C312 330 286 350 262 356C250 240 262 120 256 0Z"),['ice','sky','azure'],[bow((250,250),(360,170),.1),bow((250,150),(350,80),.1)],group='sky')
    a.add(P("M256 0C180 70 160 190 200 300C214 330 240 350 262 356C250 240 262 120 256 0Z"),['cream','ice'],[bow((262,270),(170,190),.1)],group='sky'); a.add(tube([(260,330),(262,430),(256,508)],[20,18,6]),['gold','amber'],[L((230,440),(290,440))],group='gold'); return a
def key():
    a=Part(); a.add(tube([(256,170),(256,500)],34),['straw','gold','amber'],[L((220,260),(290,260)),L((220,380),(290,380))],group='gold')
    a.add(U_(box(262,400,346,434),box(262,460,330,494)),'gold'); a.add(U_(circ(256,54,56),circ(190,130,56),circ(322,130,56)),['straw','gold','amber'],[L((256,90),(256,-20)),L((256,100),(130,170)),L((256,100),(390,170))],group='gold'); a.add(circ(256,104,34),'ruby'); return a
def skills():
    """expertise: the thief's key and the scholar's quill, crossed under a star"""
    i=Icon(focus=(256,120)); i.put(quill(),196,280,520,-38); i.put(key(),318,290,480,38)
    i.put(star5(),262,66,140); return i
def lyre():
    i=Icon(focus=(200,150))
    i.add(S([(150,90,1),(362,90,1),(400,250),(330,390),(256,410),(182,390),(112,250)]),['sky','azure','cobalt','indigo'],[L((214,60),(214,420)),L((298,60),(298,420)),line((90,250),(256,240),(420,250))],group='azure')
    for f in(lambda g:g,M):
        p=[(230,430),(110,360),(80,220),(130,110),(90,34),(40,60),(62,96)]; i.add(f(tube(p,[80,96,70,56,48,34,24])),['straw','gold','amber','brown'],[f(l) for l in across(p,[.18,.36,.54,.72],130)],group='gold')
    i.add(tube([(120,96),(256,84),(392,96)],38),['straw','cream','gold'],[L((200,60),(200,130)),L((312,60),(312,130))],group='gold')
    i.add(S([(130,372),(256,330),(382,372),(400,430),(330,490),(256,502),(182,490),(112,430)]),['copper','ruby','ruby','wine'],[line((200,330),(190,420),(210,510)),line((312,330),(322,420),(302,510))],group='ruby')
    i.add(star(256,424,58,24),'cream',group='gold'); strings(i,[L((x,104),(256+(x-256)*.8,346)) for x in(178,217,256,295,334)],9); return i
def sing():
    i=Icon(focus=(330,280)); a=Part()
    H=S([(130,480,1),(150,400),(96,320),(90,200),(256,120),(380,170),(396,230),(430,290,1),(402,306,1),(410,326,1),(346,344),(350,372),(388,384,1),(382,430),(340,462),(290,456),(290,500,1)])
    a.add(H,['peach','peach','tan','tan'],[line((250,300),(330,330),(420,320)),line((300,470),(250,400),(250,300))],group='peach')
    a.add(S([(410,326,1),(346,336),(330,360),(350,384),(388,386,1),(376,356)]),'wine')
    a.add(S([(170,430,1),(90,380),(66,240),(130,150),(300,150),(370,180,1),(280,220),(250,300,1),(220,270),(196,320)]),['brown','umber'],[line((60,300),(150,290),(230,280))],group='umber')
    a.add(S([(70,512,1),(110,440),(220,470),(310,440),(360,512,1)]),['violet','purple'],[L((210,430),(210,520))],group='purple')
    a.add(S([(50,190),(70,70),(220,20),(360,90),(410,190,1),(256,160),(100,226)]),['rose','ruby','ruby','wine'],[line((150,20),(170,110),(160,210)),line((290,30),(290,110),(320,180))],group='ruby')
    p=[(140,70),(60,20),(10,90),(0,190)]; a.add(tube(p,[14,64,60,6]),['straw','gold','amber'],across(p,[.4,.68],100),group='gold'); a.mark(tube([(330,240),(352,228),(376,240)],[7,12,7])); a.add(circ(150,150,20),'gold')
    i.put(a,170,280,400)
    for r,h,w,c in((90,60,34,('straw','gold')),(158,104,40,('pink','magenta')),(232,150,46,('lilac','violet'))):
        x=292+r; i.add(S([(x-h*.3,316-h,1),(x+w*.5,316-h*.5),(x+w,316),(x+w*.5,316+h*.5),(x-h*.3,316+h,1),(x-h*.08,316+h*.5),(x+w*.12,316),(x-h*.08,316-h*.5)]),list(c),[L((x-60,316),(x+90,316))],group=c[0])
    i.add(note(376,140,.62,True),['gold','straw'],[L((420,60),(460,160))],group='gold'); return i
def fountain():
    i=Icon(focus=(256,90)); 
    for f in(lambda g:g,M):
        for p,w,c in(([(250,100),(170,40),(80,110),(56,330)],[30,44,52,40],['cream','aqua','sky','teal']),([(250,120),(204,90),(160,140),(146,230)],[26,36,38,26],['ice','aqua','teal'])): i.add(f(tube(p,w)),c,[f(l) for l in across(p,[.36,.68],100)],group='aqua')
    i.add(tube([(256,60),(256,260)],[44,60]),['cream','aqua'],[L((200,180),(320,180))],group='aqua')
    i.add(S([(224,250,1),(288,250,1),(282,320),(306,400,1),(206,400,1),(230,320)]),['fog','stone','rock'],[bow((190,320),(320,320))],group='stone')
    i.add(S([(118,216,1),(394,216,1),(350,280),(256,300),(162,280)]),['cream','fog','stone','rock'],[L((210,200),(222,310)),L((302,200),(290,310))],group='stone')
    i.add(S([(30,360,1),(256,330),(482,360,1),(440,400),(72,400)]),['aqua','teal','azure','petrol'],[line((60,372),(256,360),(460,372)),L((170,320),(150,410)),L((342,320),(362,410))],group='teal')
    i.add(S([(16,376,1),(256,404),(496,376,1),(470,470),(440,504,1),(72,504,1),(42,470)]),['cream','fog','stone','rock','stone'],[L((150,380),(160,510)),L((256,390),(256,510)),L((362,380),(352,510)),line((20,446),(256,460),(492,446))],group='stone')
    i.put(star5(),256,70,150); return i
def juggler():
    i=Icon(focus=(220,150)); f_=lambda g:g
    for f,c in((f_,('ruby','flame')),(M,('azure','sky'))):
        p=[(196,316),(110,400),(66,300)]; i.add(f(tube(p,[70,62,46])),[c[0],c[1]],[f(l) for l in across(p,[.5],110)],group=c[0]); i.add(f(circ(62,282,30)),'peach')
    i.add(S([(176,284,1),(256,270),(336,284,1),(340,400),(364,512,1),(256,500),(148,512,1),(172,400)]),['ruby','azure','ruby','azure'],[L((256,260),(256,520)),line((140,404),(256,396),(372,404))],order=lambda q:(q.centroid.y>400,(q.centroid.x>256)!=(q.centroid.y>400)),group='ruby')
    i.add(Polygon([(170,300),(200,262),(256,286),(312,262),(342,300),(312,340),(284,308),(256,350),(228,308),(200,340)]),['gold','straw','amber'],[L((228,260),(228,320)),L((284,260),(284,320))],group='gold')
    i.add(circ(256,216,58,64),'peach')
    i.add(P("M196 214C190 150 160 130 120 170C110 110 190 70 246 120Z"),'ruby'); i.add(P("M316 214C322 150 352 130 392 170C402 110 322 70 266 120Z"),'azure'); i.add(P("M196 196C200 150 220 130 256 60C292 130 312 150 316 196C280 180 232 180 196 196Z"),['gold','amber'],[L((256,50),(256,200))],group='gold')
    for x,y in((118,176),(394,176),(256,60)): i.add(circ(x,y,20),'cream',group='gold')
    for x in(234,278): i.mark(circ(x,216,8,10))
    i.mark(tube([(226,246),(256,262),(286,246)],[6,12,6]),'#8e1236')
    for (x,y),c in zip(((52,206),(108,80),(404,80),(460,206)),(('straw','gold'),('mint','emerald'),('pink','magenta'),('lilac','violet'))): i.add(circ(x,y,40),list(c),[bow((x-60,y+4),(x+60,y+4),.2)],group=c[1])
    return i
def music_spell():
    i=Icon(focus=(200,300)); c=(250,262)
    for k,(cs,w) in enumerate(((('lilac','violet','purple'),64),(('aqua','sky','azure'),52),(('pink','magenta','violet'),58))):
        p=[(c[0]+(214-d*.1)*math.cos(math.radians(120*k+d-60)),c[1]+(214-d*.1)*math.sin(math.radians(120*k+d-60))) for d in range(0,116,18)]; i.add(tube(p,[4,w*.6,w*.9,w,w*.9,w*.6,6][:len(p)]),list(cs),across(p,[.35,.68],110),group=cs[1])
    n=note(168,352,1.02,True); i.add(n.buffer(24),['indigo','purple'],rays(230,250,[-60,40,150]),group='purple'); i.add(n,['cream','straw','gold','amber'],[L((150,150),(420,110)),L((190,240),(230,240)),L((340,240),(380,240)),L((270,90),(270,200))],group='straw')
    return i
def inspiration():
    i=Icon(focus=(256,220)); i.add(circ(256,230,220).intersection(box(0,0,512,330)),['amber','violet','magenta','violet','purple'],rays(256,300,[-168,-146,-124,-102,-78,-56,-34,-12]),group='violet') if 0 else i.put(burst(256,190,60,262,('straw','gold','amber'),14,.66))
    i.p=[x for x in i.p if x[0].centroid.y<290]; i.put(book(cover=('ruby','wine')),256,400,440); i.put(flamelet(('ruby','amber','cream')),256,196,290); return i
def self_love():
    i=Icon(focus=(220,200)); p=[(400,60),(256,20),(80,90),(30,270),(120,440),(280,486),(420,410),(480,280)]
    i.add(tube(p,[8,40,62,72,76,72,64,56]),['mint','leaf','leaf','emerald','emerald','moss'],across(p,[.22,.36,.5,.64,.78],130),group='leaf'); i.add(Polygon([(396,300),(484,150),(512,320)]),'lime',group='leaf')
    i.put(heart(),264,256,330); g=U_(box(240,176,288,320),box(192,224,336,272)); i.add(g.buffer(14,join_style=2),'wine',group='ruby'); i.add(g,'cream'); return i
def chest_armor():
    i=Icon()
    b=S([(180,56,1),(214,104),(256,116),(298,104),(332,56,1),(392,150),(392,280),(352,380,1),(256,400),(160,380,1),(120,280),(120,150)])
    i.add(b,['cream','ice','steel','sky','slate','slate'],[L((256,90),(256,410)),line((100,250),(200,280),(256,230)),line((412,250),(312,280),(256,230)),line((140,330),(200,326),(256,310)),line((372,330),(312,326),(256,310))],group='steel')
    i.add(S([(180,40,1),(206,88),(256,102),(306,88),(332,40,1),(346,66,1),(312,120),(256,138),(200,120),(166,66,1)]),['straw','gold','amber'],[L((220,60),(214,150)),L((292,60),(298,150))],group='gold')
    both(i,S([(150,384,1),(250,404,1),(246,500,1),(140,484),(116,440)]),['steel','sky','slate'],[line((120,430),(190,446),(260,450))],'steel')
    i.add(S([(146,364,1),(256,386),(366,364,1),(372,402,1),(256,426),(140,402,1)]),['ruby','wine'],[L((200,360),(200,430)),L((312,360),(312,430))],group='gold'); i.add(star(256,212,58,24),'gold'); i.add(circ(256,405,26),'gold')
    for f in(lambda g:g,M):
        i.add(f(S([(60,200),(30,270),(52,322,1),(124,310,1),(150,220)])),['sky','slate'],[f(line((20,266),(90,260),(150,250)))],group='steel')
        g=S([(196,76),(110,50),(30,110),(8,216,1),(80,214),(150,240,1),(190,170)]); i.add(f(g),['gold','amber'],[f(L((60,170),(40,240)))],group='gold'); i.add(f(g.buffer(-26)),['cream','ice','steel'],[f(line((60,60),(110,120),(130,230)))],group='steel')
    return i
def tombstone():
    i=Icon(focus=(256,200)); i.put(burst(256,210,150,262,('straw','gold','amber','flame'),18,.62)); i.p=[x for x in i.p if x[0].centroid.y<330]
    i.add(S([(104,480,1),(108,190),(150,90),(256,50),(362,90),(404,190),(408,480,1)]),['fog','stone','rock','storm'],[line((90,330),(190,340),(256,330)),line((422,350),(330,340),(256,330)),L((256,330),(250,490))],group='stone')
    i.add(S([(142,330,1),(146,196),(180,116),(256,86),(332,116),(366,196),(370,330,1)]),['violet','purple','purple','indigo'],rays(256,214,[-135,-90,-45,0,45,90,135,180]),group='purple')
    for k in range(8): t=45*k; i.add(AF.rotate(Polygon([(238,160),(274,160),(256,104)]),t,origin=(256,214)),'gold',group='gold')
    i.add(circ(256,214,46),'cream',group='gold')
    i.put(skeletal_hand(),110,390,230,-24); i.add(S([(10,506,1),(30,440),(70,470),(110,430),(160,474),(230,440),(300,474),(370,424),(420,470),(470,430),(502,506,1)]),['leaf','emerald','emerald','moss'],[L((130,420),(150,512)),L((250,420),(260,512)),L((370,420),(380,512))],group='emerald'); return i
def broken_skull():
    i=Icon(focus=(280,150)); 
    for t,q,c in((-150,250,'amber'),(-128,290,'gold'),(-106,250,'straw'),(-84,300,'gold'),(-60,260,'straw'),(-36,290,'amber'),(-14,240,'flame')): i.add(AF.rotate(Polygon([(280,210),(280+q,180),(280+q,250)]),t,origin=(280,215)),c,group='gold')
    k=Icon(focus=(200,200)); k.put(skull(eyes='gold'),240,306,410,-8); crack=Polygon([(150,60),(205,190),(236,166),(262,236),(296,178),(334,206),(352,140),(420,170),(440,40)])
    for p,c,g in k.p:
        q=p.difference(crack); i.add(q,c,group=g) if q.area>100 else 0
    i.cut([line((262,230),(240,300),(256,420)),line((205,180),(140,230),(60,240)),line((334,200),(380,240),(460,250))])
    for pts in([(196,90),(150,60),(170,10),(226,40)],[(300,70),(350,30),(392,80),(340,110)],[(410,130),(470,110),(480,170),(430,180)]): i.add(Polygon(pts),'cream')
    return i
def bookmarklet(cover=('sky','azure','cobalt','cobalt'),edge=('ice','sky','azure'),rib=('rose','ruby')):
    i=Icon(focus=(250,200)); a=Part()
    for x,c in((330,rib),(392,('straw','gold'))): a.add(S([(x-26,430,1),(x+26,430,1),(x+40,600,1),(x+6,570,1),(x-26,610,1)]),list(c),[L((x-50,510),(x+60,510))],group=c[1])
    a.put(tome2(cover,edge,None,None),246,256,492)
    for x,y in((410,30),(410,440)): a.add(circ(x,y,60).intersection(box(100,10,422,452)),'gold')
    for k in range(12): t=30*k; a.add(AF.rotate(Polygon([(240,150),(284,150),(262,66 if k%2==0 else 96)]),t,origin=(262,230)),'gold' if k%2 else 'straw',group='gold')
    a.add(circ(262,230,66),['cream','straw'],[bow((180,240),(340,220),.12)],group='gold')
    i.put(a,256,256,490,14); return i
# ============================================================ druid
def crownof(cs): return unary_union([circ(*c) for c in cs]).buffer(10).buffer(-10)
def big_oak(crown,trunk,extra=None,focus=(190,110)):
    i=Icon(focus=focus)
    roots=[tube([(250,210),(240,330),(252,440)],[84,84,120])]+[tube([(250,400),(250+d*.5,450),(250+d,500)],[70,44,10]) for d in(-190,-90,100,200)]+[tube([(246,320),(150,250),(80,200)],[56,36,20]),tube([(254,320),(360,250),(430,200)],[56,36,20]),tube([(250,300),(270,200),(290,120)],[60,40,24])]
    i.add(unary_union(roots).buffer(6).buffer(-6),trunk,[line((230,200),(214,340),(190,520)),line((270,200),(280,340),(316,520)),line((120,300),(230,330),(400,300))],group=trunk[1])
    for cs,cl,cu in crown: i.add(crownof(cs),cl,cu,group=cl[len(cl)//2])
    return i
def oak():
    i=big_oak([([(70,190,62),(130,130,70),(150,210,50)],('lime','leaf','emerald'),[line((40,120),(120,170),(130,280))]),([(440,190,64),(390,130,70),(366,210,46)],('leaf','emerald','moss'),[line((470,110),(400,170),(390,280))]),([(200,80,70),(290,70,74),(340,120,56),(256,150,66),(190,140,50)],('lime','lime','leaf','emerald'),[line((190,10),(230,100),(200,220)),line((330,10),(290,100),(320,220)),line((120,130),(240,110),(400,130))])],('wood','copper','leather','brown'))
    for x,y in((96,216),(196,120),(330,186),(424,150)): i.add(circ(x,y+8,17,22),'cream',group='gold'); i.add(circ(x,y-10,24,13),'amber',group='gold')
    return i
def holy_oak():
    i=big_oak([([(80,190,66),(150,110,74),(256,80,80),(362,110,74),(432,190,66),(256,160,70),(170,190,46),(342,190,46)],('mint','aqua','teal','petrol','petrol'),[line((100,60),(170,150),(130,270)),line((230,-10),(240,110),(200,260)),line((330,10),(310,130),(350,270)),line((0,170),(170,150),(300,130),(520,170))])],('lilac','violet','purple','indigo'))
    sp=[(256+r*math.cos(math.radians(t)),350+r*math.sin(math.radians(t))) for r,t in((62,170),(60,240),(56,310),(46,380),(34,450),(20,530))]; i.add(circ(256,350,74),'indigo',group='indigo'); i.add(tube(sp,[12,20,22,22,20,16]),['straw','gold'],group='gold')
    for x,y,s in((104,170,84),(400,150,100),(250,90,120)): i.put(spark(),x,y,s,cuts=False)
    return i
def magic_swirl():
    i=Icon(focus=(256,250)); c=(256,256)
    for k,cs in enumerate((('ice','aqua','sky','azure'),('lilac','violet','purple','indigo'),('pink','magenta','violet','purple'))):
        p=[(c[0]+(232-max(0,d-40)*.62)*math.cos(math.radians(120*k+d-100)),c[1]+(232-max(0,d-40)*.62)*math.sin(math.radians(120*k+d-100))) for d in range(0,145,16)]; i.add(tube(p,[70,92,88,78,66,52,38,24,12,4][:len(p)]),list(cs),across(p,[.2,.42,.66],130),group=cs[1])
    i.put(hand(skin=('peach','peach','tan'),cuff=None),250,262,280,10); i.add(star(262,290,70,28),['cream','straw','gold'],rays(262,300,[-90,0,90,180]),group='gold'); return i
def pine(cols=('lime','leaf','emerald','moss'),trunk='brown',n=4,snow=None):
    a=Part(grip=(256,500)); a.add(box(226,420,286,508),trunk)
    for k in range(n)[::-1]:
        y=20+k*88; w=88+k*40; h=150
        g=S([(256,y,1),(256+w*.45,y+h*.6),(256+w,y+h,1),(256+w*.55,y+h*.92),(256+w*.3,y+h*1.12,1),(256,y+h*.95),(256-w*.35,y+h*1.12,1),(256-w*.55,y+h*.92),(256-w,y+h,1),(256-w*.45,y+h*.6)])
        a.add(g,[cols[min(k//3,len(cols)-1)],cols[min(k//3+1,len(cols)-1)],cols[min(k//2+2,len(cols)-1)]],[line((250,y-10),(236,y+90),(210,y+190)),line((262,y-10),(290,y+90),(300,y+190))],group=cols[1])
        if snow: a.add(S([(256,y,1),(256+w*.3,y+h*.42),(256+w*.12,y+h*.36),(256,y+h*.5),(256-w*.14,y+h*.36),(256-w*.3,y+h*.42)]),snow,group=snow)
    return a
def pine_tree():
    i=Icon(focus=(220,80)); i.put(pine(('leaf','emerald','moss','moss'),'umber',3),110,360,300); i.put(pine(('leaf','emerald','moss','moss'),'umber',3),420,380,260)
    i.put(pine(),256,250,500); i.add(S([(20,512,1),(60,470),(180,484),(300,466),(440,474),(496,512,1)]),['emerald','moss'],[L((170,460),(180,520)),L((340,460),(330,520))],group='moss'); return i
def circle_forest():
    i=Icon(focus=(256,170)); i.add(circ(256,210,186),['cream','straw','gold','amber','gold'],[bow((40,170),(470,130),.12),L((190,0),(170,150)),L((330,0),(350,150))],group='gold')
    i.add(S([(14,470,1),(40,380),(150,330),(256,320),(362,330),(472,380),(498,470,1),(256,506)]),['lime','leaf','emerald'],[line((60,440),(256,400),(452,440)),L((180,300),(150,500)),L((332,300),(362,500))],group='leaf')
    def simple(x,y,h,c1,c2,t='umber'):
        i.add(box(x-h*.05,y+h*.4,x+h*.05,y+h*.56),t)
        o=[(0,-.5)]
        for k,(w0,w1,yy) in enumerate(((.10,.20,-.16),(.13,.27,.14),(.0,.33,.44))): o+=[(w1,yy)]+([(w0,yy)] if k<2 else [])
        g=Polygon([(x+a*h,y+b*h) for a,b in o]+[(x-a*h,y+b*h) for a,b in o[::-1]]); i.add(g,[c1,c2],[L((x+h*.03,y-h),(x+h*.03,y+h))],order=lambda q:q.centroid.x,group=c1)
    simple(170,190,220,'emerald','moss'); simple(342,190,220,'emerald','moss'); simple(74,300,270,'leaf','emerald'); simple(438,300,270,'leaf','emerald'); simple(256,310,330,'lime','leaf','brown'); return i
def iceberg():
    i=Icon(focus=(200,110))
    i.add(S([(6,250,1),(80,236),(150,254),(256,238),(360,254),(440,236),(506,250,1),(486,390),(400,480),(256,506),(112,480),(26,390)]),['aqua','teal','azure','cobalt','cobalt'],[line((-10,340),(80,350),(160,340)),line((360,350),(440,340),(520,350)),line((60,520),(120,430),(180,420)),line((460,520),(400,430),(340,420))],group='teal')
    for p,c in [([(110,250),(256,250),(236,360),(140,350)],'sky'),([(256,250),(410,250),(384,356),(236,360)],'azure'),([(140,350),(236,360),(250,476),(180,430)],'azure'),([(236,360),(384,356),(330,430),(250,476)],'cobalt')]: i.add(Polygon(p),c,group='sky')
    for p,c in [([(96,250),(130,150),(166,120),(190,250)],'cream'),([(166,120),(226,16),(250,130),(190,250)],'cream'),([(226,16),(290,70),(300,160),(250,130)],'ice'),([(250,130),(300,160),(310,250),(190,250)],'ice'),([(300,160),(340,120),(400,176),(424,250),(310,250)],'sky')]: i.add(Polygon(p),c,group='ice')
    i.put(spark(),430,80,130); return i
def palm_tree():
    i=Icon(focus=(230,130)); i.add(circ(380,330,96),['cream','straw','gold','amber'],rays(380,330,[-140,-90,-40]),group='gold')
    p=[(20,430),(110,412),(210,428),(310,410),(410,428),(496,414)]; i.add(U_(tube(p,[40]*6),box(40,424,476,480)).buffer(8).buffer(-8),['aqua','teal','azure'],[line((20,450),(256,446),(500,452)),L((330,380),(340,500)),L((420,390),(410,500))],group='teal')
    i.add(S([(20,506,1),(90,450),(190,430),(300,456),(370,506,1)]),['cream','straw','gold'],[L((130,420),(140,520)),L((240,420),(250,520))],group='straw')
    t=[(180,470),(180,360),(210,250),(270,160)]; i.add(tube(t,[62,48,42,38]),['wood','copper','leather','brown'],across(t,[.2,.4,.6,.8],90),group='wood')
    for q,w,cs in(([(270,150),(200,60),(70,70),(10,150)],[26,66,54,4],('lime','leaf')),([(270,150),(330,50),(440,60),(500,140)],[26,64,54,4],('leaf','emerald')),([(270,150),(160,150),(90,220),(80,310)],[26,60,48,4],('leaf','emerald')),([(270,150),(390,150),(450,220),(450,300)],[26,60,48,4],('emerald','moss')),([(270,150),(250,60),(280,10),(330,0)],[30,52,34,4],('lime','lime'))): i.add(tube(q,w),list(cs),across(q,[.5],120)+[line(*q)] if w[1]>60 else across(q,[.5],120),group='leaf')
    for x,y in((250,176),(294,180)): i.add(circ(x,y,24),'copper',group='wood')
    return i
def cactus():
    i=Icon(focus=(230,120)); i.add(circ(350,190,150),['cream','straw','gold','amber'],rays(350,190,[-160,-110,-60,-10,40,90,140]),group='gold')
    i.add(S([(6,500,1),(60,440),(190,410),(330,430),(440,404),(506,440),(506,500,1)]),['straw','copper','copper','leather'],[line((100,400),(200,460),(180,510)),line((500,410),(360,460),(340,510))],group='copper')
    for q,w in(([(210,320),(110,310),(90,250),(92,190)],[64,64,64,60]),([(260,360),(370,350),(392,290),(388,230)],[62,62,60,56])): i.add(tube(q,w),['leaf','emerald','emerald'],across(q,[.35,.62],110)+[line(*[(a-2,b) for a,b in q])],group='emerald')
    i.add(tube([(236,470),(234,250),(236,80)],[104,112,100]),['lime','leaf','emerald','emerald','moss'],[line((206,20),(204,250),(208,480)),line((262,20),(266,250),(262,480)),line((160,200),(236,190),(310,200)),line((160,330),(236,320),(310,330))],group='leaf')
    i.add(S([(120,512,1),(160,440),(240,424),(330,446),(370,512,1)]),['straw','gold'],[L((240,410),(230,520))],group='straw')
    for k,(x,y) in enumerate(((232,62),(92,160),(388,200))):
        s=1 if k==0 else .72
        for t in(-60,0,60): i.add(tilt(circ(x,y-26*s,17*s,28*s),t,(x,y+8*s)),'pink' if t else 'rose',group='rose')
    strings(i,[L((x-8,y),(x+8,y-8)) for x,y in((186,130),(236,140),(284,130),(184,264),(236,254),(288,268),(186,380),(238,374),(284,382))],8,'cream'); return i
def mountains():
    i=Icon(focus=(230,110)); i.add(circ(388,120,86),['cream','gold','amber'],rays(388,120,[-120,-20,80]),group='gold')
    def peak(x,y,w,h,cs,cap=.36):
        i.add(Polygon([(x,y),(x-w,y+h),(x+w,y+h)]),list(cs),[line((x,y),(x+w*.06,y+h*.4),(x-w*.1,y+h*.7),(x+w*.1,y+h+9)),L((x-w,y+h*.72),(x+w,y+h*.62))],group=cs[1])
        z=h*cap; q=w*cap; i.add(Polygon([(x,y),(x-q,y+z),(x-q*.5,y+z*.82),(x-q*.2,y+z*1.3),(x+q*.25,y+z*.86),(x+q*.6,y+z*1.2),(x+q,y+z)]),['cream','ice'],[line((x,y-5),(x+q*.1,y+z*.6),(x+q*.1,y+z*1.4))],group='cream')
    peak(110,170,150,300,('lilac','violet','purple','indigo')); peak(410,200,140,270,('violet','purple','indigo')); peak(250,40,210,430,('sky','azure','cobalt','cobalt','indigo'))
    i.add(S([(0,500,1),(20,440),(120,410),(256,440),(390,404),(490,430),(512,500,1)]),['lime','leaf','emerald','moss'],[line((130,400),(180,450),(170,510)),line((400,400),(330,450),(340,510))],group='leaf'); return i
def swamp():
    i=Icon(focus=(250,150)); i.add(circ(300,180,150),['cream','mint','leaf','emerald'],[bow((130,130),(470,90),.12),bow((130,210),(470,190),.1),bow((130,290),(470,280),.06)],group='mint')
    i.add(S([(4,400,1),(120,384),(256,396),(390,384),(508,400,1),(470,470),(256,506),(42,470)]),['aqua','teal','petrol','petrol'],[line((20,440),(256,430),(490,440)),L((180,370),(150,500)),L((340,370),(370,500))],group='teal')
    for q,w in(([(120,420),(100,250),(20,130)],[40,34,4]),([(190,420),(240,280),(330,200)],[40,34,4]),([(60,420),(40,340),(4,280)],[30,24,4])): i.add(tube(q,w),['lime','emerald'],across(q,[.5],70),group='emerald')
    for x0,x1,y in((140,130,60),(210,214,130)):
        i.add(tube([(x0,420),(x1,y)],16),'moss'); i.add(tube([(x1,y),(x1,y-34)],[14,6]),'gold'); i.add(tube([(x1-1,y+110),(x1,y+24)],52),['copper','brown'],[bow((x1-50,y+70),(x1+50,y+70),.1)],group='copper')
    i.add(circ(356,424,120,42).difference(Polygon([(356,424),(250,360),(330,350)])),['lime','leaf','emerald'],rays(356,424,[-20,60,130,190]),group='leaf')
    for t,c in((-70,'magenta'),(70,'magenta'),(-36,'rose'),(36,'rose'),(0,'pink')): i.add(tilt(S([(370,410,1),(342,360),(370,300,1),(398,360)]),t,(370,404)),c,group='pink')
    i.add(circ(370,402,20,15),'gold'); return i
def book_aura(leafc=('lime','leaf','emerald','moss'),cover=('teal','petrol'),core='leaf'):
    i=Icon(focus=(256,250))
    for f in(lambda g:g,M):
        for (x,y,s,r) in((58,330,190,-62),(86,220,200,-38),(150,120,200,-20),(110,430,170,-96)):
            a=Part(); g=S([(0,0,1),(-46,-90),(0,-200,1),(46,-90)]); a.add(g,list(leafc[1:3]),[line((0,10),(4,-100),(0,-210))],group=leafc[1]); a.l[0]=(g,[leafc[0],leafc[2]] if s==200 else [leafc[1],leafc[3]],a.l[0][2],leafc[1]); 
            q=Icon(); q.put(a,x,y,s,r); i.p+=[] ; [i.add(f(p),c,group=leafc[1]) for p,c,_ in q.p]
    i.put(book(cover=cover),256,340,400); return i
def leader_tome():
    """tome of leadership: the open book under a crown"""
    i=Icon(focus=(256,110)); i.put(book(cover=('ruby','wine')),256,360,470); i.put(crown(stones=('ruby','azure','ruby')),256,88,290); return i
def thief_book():
    i=Icon(focus=(200,140)); a=tome2(('leaf','emerald','emerald','moss'),('lime','leaf','emerald'),None,None)
    for y in(96,372): a.add(box(40,y-26,440,y+26),['gold','amber'],[L((150,y-40),(150,y+40)),L((330,y-40),(330,y+40))],group='gold')
    i.put(a,256,256,480,-12); i.put(dagger(grip='ruby'),262,236,430,215); return i
def dolmen():
    i=Icon(focus=(256,280)); i.add(box(170,170,350,470),['cream','straw','gold','amber'],rays(262,420,[-150,-122,-95,-66,-36]),group='gold'); i.add(circ(262,400,54),'cream',group='gold')
    i.add(S([(96,470,1),(92,330),(116,180,1),(196,180,1),(206,320),(196,470,1)]),['fog','stone','rock','storm'],[line((80,300),(150,290),(220,310)),line((160,170),(150,290),(130,400),(140,480))],group='stone')
    i.add(S([(320,470,1),(314,320),(326,180,1),(400,180,1),(424,330),(416,470,1)]),['stone','rock','rock','storm'],[line((300,350),(370,340),(440,360)),line((360,170),(370,340),(380,480))],group='stone')
    i.add(S([(20,150,1),(60,96),(220,70),(400,44),(484,70),(494,130,1),(440,180),(240,196),(60,200)]),['cream','fog','stone','rock','rock'],[line((150,60),(160,130),(130,220)),line((310,40),(300,120),(330,210)),line((20,150),(160,130),(300,120),(500,100))],group='stone')
    i.add(S([(4,504,1),(40,450),(130,440),(256,456),(380,436),(470,450),(508,504,1)]),['lime','leaf','emerald','moss'],[L((150,430),(160,520)),L((256,430),(250,520)),L((360,430),(350,520))],group='leaf')
    i.add(S([(20,150,1),(60,96),(130,84),(180,96),(150,120),(90,128)]),'leaf'); return i
def hiking():
    i=Icon(focus=(220,150)); 
    for q,w in(([(508,440),(390,500),(210,484),(60,500),(4,420)],[10,34,38,34,6]),([(20,330),(70,380),(120,470)],[4,30,34]),([(490,300),(470,390),(400,480)],[4,28,34])): i.add(tube(q,w),['emerald','emerald','moss'],across(q,[.3,.6],80),group='emerald')
    for x,y,r in((30,400,-60),(470,350,50),(150,502,170)): i.add(tilt(Polygon([(x-13,y+18),(x,y-34),(x+13,y+18)]),r,(x,y)),'straw')
    i.put(boot(cols=('copper','leather','brown'),sole='umber',cuff='gold'),268,226,410,-8)
    for x,y,s,r in((90,110,170,-80),(66,220,190,-100),(120,320,150,-120)): i.put(leaf(),x,y,s,r)
    i.put(leaf(),330,480,140,-100); return i
def empty_hourglass():
    i=Icon(focus=(220,170)); a=Part()
    G=P("M130 80L382 80C390 190 330 220 284 256C330 292 390 322 382 432L130 432C122 322 182 292 228 256C182 220 122 190 130 80Z"); a.add(G,['cream','ice','aqua','teal','ice','aqua'],[line((196,60),(210,160),(256,256),(210,352),(196,450))],group='ice')
    a.add(P("M168 150L344 150C336 190 300 210 262 238L250 238C212 210 176 190 168 150Z"),['straw','gold','amber'],[L((240,140),(250,250)),L((300,140),(262,240))],group='gold'); a.add(S([(160,420,1),(180,370),(256,330),(332,370),(352,420,1)]),['gold','amber','amber'],[L((230,310),(220,430)),L((290,310),(300,430))],group='gold')
    for f in(lambda g:g,M): a.add(f(tube([(96,80),(96,432)],38)),['copper','wood','brown'],[f(L((60,190),(130,190))),f(L((60,322),(130,322)))],group='wood'); a.add(f(circ(96,256,32)),'gold')
    for y,c in((58,('straw','gold','amber')),(454,('gold','amber','brown'))): a.add(S([(50,y-32,1),(462,y-32,1),(470,y),(462,y+32,1),(50,y+32,1),(42,y)]),list(c),[L((190,y-50),(190,y+50)),L((322,y-50),(322,y+50))],group='gold')
    i.put(a,256,256,490,16)
    for x,y,s,r in((70,390,190,-40),(120,460,150,-80),(440,110,170,30)): i.put(leaf(),x,y,s,r)
    return i
def stump_regrowth():
    i=Icon(focus=(256,150)); i.put(spark(),420,50,130); i.put(spark(),84,60,90)
    i.add(S([(120,300,1),(256,330),(392,300,1),(400,400),(500,490,1),(400,480),(340,506,1),(256,476),(170,506,1),(110,480),(12,490,1),(112,400)]),['copper','leather','brown','umber'],[line((190,310),(180,400),(120,500)),line((256,310),(250,420),(256,500)),line((322,310),(336,400),(400,500))],group='leather')
    i.add(circ(256,306,146,54),['bone','straw','wood'],[],group='straw'); i.add(circ(256,306,96,33),'wood',group='straw'); i.add(circ(256,306,50,16),'cream',group='straw')
    t=[(256,310),(248,230),(262,130)]; i.add(tube(t,[34,28,20]),['leaf','emerald'],across(t,[.5],60),group='emerald')
    i.put(leaf(),160,150,220,-66); i.put(leaf(),362,166,210,62); i.put(leaf(),262,66,150,4); return i
def stag_head():
    i=Icon(focus=(256,250))
    for f in(lambda g:g,M):
        B=[([(232,190),(150,150),(60,70),(60,-70)],[44,46,40,6]),([(180,170),(160,60),(190,-40)],[34,32,6]),([(110,120),(116,30),(126,-80)],[32,30,6]),([(80,90),(10,70),(-30,-10)],[32,28,6])]
        i.add(f(unary_union([tube(*b) for b in B]).buffer(5).buffer(-5)),['cream','straw','amber','gold'],[f(L((150,90),(160,220))),f(L((110,100),(80,170))),f(L((30,30),(100,30))),f(L((130,90),(200,70)))],group='straw')
        i.add(f(S([(200,232),(120,206),(50,250,1),(110,290),(200,276)])),['copper','brown'],[f(line((40,250),(130,250),(210,256)))],group='brown')
    i.add(S([(256,170),(330,200),(344,280),(316,370),(306,440),(256,470),(206,440),(196,370),(168,280),(182,200)]),['fur','copper','leather','brown'],[line((210,160),(236,280),(222,400),(230,480)),line((302,160),(276,280),(290,400),(282,480)),line((150,320),(230,330),(256,300),(282,330),(362,320))],group='leather')
    i.add(S([(218,424),(256,404),(294,424),(286,460),(256,478),(226,460)]),'night'); i.add(P("M256 180L276 230L256 270L236 230Z"),'cream')
    for x,m in((206,1),(306,-1)): i.add(S([(x-22,276),(x,262),(x+22,280),(x,294)]),'gold'); i.mark(circ(x,278,8,11))
    for f in(lambda g:g,M):
        for x,y,r,c in((130,470,-70,0),(90,390,-40,1),(196,500,-100,1)): 
            q=Icon(); q.put(leaf(),x,y,150,r); [i.behind(f(p),cc,group='leaf') for p,cc,_ in q.p]
    return i
def tribal_shield():
    i=Icon(focus=(200,130)); i.put(spear(),256,256,600,45); i.put(spear(),256,256,600,-45)
    G=S([(256,20,1),(350,60),(420,170),(390,330),(256,496,1),(122,330),(92,170),(162,60)]); c=(256,220)
    i.add(G,['gold','wood','copper','brown'],rays(*c,[-140,-90,-40,10,60,120,170]),group='wood'); i.add(G.buffer(-38),['aqua','teal','teal','petrol','petrol'],rays(*c,[-120,-60,0,40,140,180]),group='teal')
    i.put(leaf(),256,240,330,0,col={'moss':'gold'}); 
    for x,y in((256,46),(120,190),(392,190)): i.add(circ(x,y,17),'cream',group='wood')
    return i
def oak_leaf():
    i=Icon(focus=(200,140)); half=[(256,20),(310,50),(318,104),(290,140,1),(350,130),(404,170),(396,230),(320,240,1),(390,250),(420,310),(380,362),(306,340,1),(330,390),(300,430),(256,440,1)]
    Lf=S([(256,20,1)]+[(x-(x-256)*2,y,*z) for x,y,*z in half[1:-1]]+[(256,440,1)]); R=S([(256,20,1)]+half[1:-1]+[(256,440,1)]); a=Part(grip=(256,500)); a.add(tube([(256,420),(252,470),(268,520)],[24,22,26]),'brown')
    v=[L((256,200),(130,130)),L((256,300),(110,220)),L((256,390),(140,320))]
    a.add(Lf,['lime','lime','leaf','leaf'],v,group='leaf'); a.add(R,['leaf','emerald','emerald','moss'],[M(q) for q in v],group='leaf'); i.put(a,230,250,500,32)
    for x,y,r in((400,400,-24),(320,440,14)): i.add(tilt(circ(x,y+20,42,54),r,(x,y)),['straw','gold','amber'],[tilt(L((x-6,y-50),(x+4,y+90)),r,(x,y))],group='gold'); i.add(tilt(S([(x-52,y),(x-30,y-40),(x,y-50),(x+30,y-40),(x+52,y),(x,y+10)]),r,(x,y)),['copper','brown'],[tilt(L((x-60,y-18),(x+60,y-18)),r,(x,y))],group='brown')
    return i
def half(g,m): return M(g) if m else g
# ============================================================ fighter
def fast_arrow():
    """action surge: an arrow of light at full speed"""
    i=Icon(focus=(390,120)); T=lambda g:tilt(g,45)
    for x,y0,y1,w,cs in((150,250,540,50,('cream','sky','azure')),(362,250,540,50,('ice','azure','cobalt'))): i.add(T(tube([(x,y0),(x,(y0+y1)/2-40),(x,y1)],[w,w*.8,4])),list(cs),[T(L((x-60,y0+k),(x+60,y0+k))) for k in(80,160)],group='azure')
    i.add(T(box(228,110,284,560)),['cream','straw','gold','amber'],[T(L((180,y),(330,y))) for y in(240,330)],group='gold')
    for s in(-1,1): i.add(T(Polygon([(256,380),(256+76*s,450),(256+76*s,610),(256,540)])),['rose','ruby'] if s<0 else ['ruby','wine'],[T(L((256,460),(256+90*s,540)))],group='ruby')
    i.add(T(Polygon([(256,-70),(120,170),(256,120)])),['cream','straw'],[T(L((150,60),(262,70)))],group='gold'); i.add(T(Polygon([(256,-70),(392,170),(256,120)])),['gold','amber'],[T(L((250,70),(360,60)))],group='gold')
    return i
def gsword(blade=('cream','ice','steel','sky','azure'),hilt=('straw','gold','amber'),grip=('ruby','wine')):
    """greatsword: broad blade, side hooks, long two-hand grip, ring pommel"""
    a=Part(grip=(256,600)); a.add(Polygon([(194,430),(204,90),(256,-20),(256,430)]),list(blade[:3]),[bow((180,130),(270,130)),bow((180,260),(270,260))],group='ice'); a.add(Polygon([(318,430),(308,90),(256,-20),(256,430)]),list(blade[2:]),[bow((240,190),(330,190)),bow((240,320),(330,320))],group='ice')
    for f in(lambda g:g,M): a.add(f(Polygon([(200,330),(150,350),(196,400)])),blade[1],group='ice')
    a.add(S([(90,420),(120,440),(256,424),(392,440),(422,420),(420,470),(380,486),(256,474),(132,486),(92,470)]),list(hilt),[L((200,400),(206,500)),L((312,400),(306,500))],group='gold')
    a.add(tube([(256,470),(256,680)],44),[grip[0],grip[1]]*3,[bow((220,y),(292,y-18)) for y in(530,575,620)],group=grip[0]); a.add(circ(256,706,40),['gold','amber'],[L((200,706),(320,706))],group='gold'); return a.add(circ(256,450,28),'cream',group='gold')
def two_handed_sword():
    i=Icon(focus=(330,120)); i.put(gsword(),256,256,640,42); return i
def crossed_swords():
    i=Icon(focus=(190,120)); i.put(sword(blade=('cream','fog','steel','slate','slate'),hilt=('straw','gold'),grip='azure'),256,250,540,42); i.put(sword(),256,250,540,-42); return i
def swords_power():
    i=Icon(focus=(256,150)); i.put(sword(),262,130,440,-62); i.put(sword(blade=('cream','fog','steel','sky','azure'),grip='azure'),250,130,440,62)
    i.add(S([(110,512,1),(126,400),(190,350),(256,340),(322,350),(386,400),(402,512,1)]),['leaf','emerald','emerald','moss'],[line((190,340),(214,430),(210,520)),line((322,340),(298,430),(302,520))],group='emerald')
    for f in(lambda g:g,M):
        p=[(170,410),(84,330),(70,232)]; i.add(f(tube(p,[80,66,50])),['bronze','bronze','cocoa'],[f(l) for l in across(p,[.5],110)],group='bronze'); i.add(f(tube([(82,300),(74,258)],62)),['gold','amber'],group='gold'); i.add(f(circ(72,208,38,34)),'bronze',group='bronze')
    i.add(S([(226,330,1),(286,330,1),(296,380),(256,400),(216,380)]),'cocoa',group='bronze'); i.add(circ(256,276,60,70),'bronze'); i.add(S([(192,280),(196,214),(256,186),(316,214),(320,280),(296,244),(216,244)]),['umber','cocoa'],group='umber'); i.add(S([(192,250,1),(256,234),(320,250,1),(318,268,1),(256,254),(194,268,1)]),'ruby')
    for x in(234,278): i.mark(circ(x,284,8,10))
    i.mark(tube([(236,318),(256,322),(278,316)],[7,10,7])); return i
def bow_arrow():
    i=Icon(focus=(360,150)); a=Part(); a.put(bow_arms(string='ice'),236,256,500,0); 
    a.add(tube([(60,256),(470,256)],24),['wood','copper','brown'],[L((200,230),(200,280)),L((420,230),(420,280))],group='wood'); a.add(Polygon([(560,256),(440,200),(470,256)]),'cream',group='ice'); a.add(Polygon([(560,256),(440,312),(470,256)]),'sky',group='ice')
    for f in(lambda g:g,lambda g:AF.scale(g,1,-1,origin=(256,256))): a.add(f(Polygon([(56,250),(20,190),(120,190),(156,250)])),['rose','ruby'],[f(L((70,180),(106,256)))],group='ruby')
    i.put(a,256,256,540,-42); i.put(spark(),450,60,110) if 0 else None; return i
def shoulder_armor():
    i=Icon(focus=(200,130)); 
    i.add(S([(240,420,1),(420,380,1),(440,512,1),(250,512,1)]),['slate','storm'],[line((230,470),(340,450),(450,440))],group='slate')
    for k,(cs) in enumerate((('sky','azure','cobalt'),('ice','sky','azure'),('sky','azure','cobalt'))):
        y=330-k*66; g=S([(150+k*-10,y-40,1),(300,y-60),(440+k*8,y-10,1),(462+k*4,y+80),(440,y+110,1),(330,y+70),(150-k*10,y+96,1),(124-k*12,y+30)]); i.add(g,['gold','amber','gold','brown'],[L((230,y-90),(236,y+130)),L((360,y-90),(356,y+130))],group='gold'); i.add(g.buffer(-22),list(cs),[L((250,y-90),(240,y+130)),L((370,y-90),(366,y+130))],group='azure')
    D=S([(60,250,1),(70,130),(160,50),(290,40),(410,100),(480,210),(484,290,1),(390,230),(250,216),(130,236)]); i.add(D,['straw','gold','amber','brown'],rays(270,260,[-160,-120,-80,-40,-10]),group='gold'); i.add(D.buffer(-28),['cream','ice','steel','slate'],[line((160,20),(170,130),(150,260)),line((300,20),(290,120),(300,260)),line((430,80),(390,150),(400,260))],group='steel')
    i.add(S([(40,180,1),(20,60),(60,20,1),(110,60),(190,70,1),(150,130),(90,200,1)]),['cream','ice','steel'],[line((30,100),(90,110),(150,70))],group='steel'); i.add(circ(284,140,40),['gold','amber'],[L((230,140),(340,140))],group='gold'); i.add(circ(284,140,18),'ruby'); return i
def sword_brandish():
    i=Icon(focus=(330,120)); a=Part()
    a.put(sword(),256,150,560,0)
    a.add(S([(196,440,1),(316,440,1),(330,640,1),(182,640,1)]),['steel','slate','storm'],[bow((170,510),(340,510)),bow((170,580),(340,580))],group='slate'); a.add(S([(176,420,1),(336,420,1),(350,480,1),(162,480,1)]),['gold','amber'],[L((230,400),(230,500)),L((290,400),(290,500))],group='gold')
    for k,y in enumerate((326,356,386)): a.add(tube([(198,y+6),(256,y-4),(316,y+6)],[36,42,38]),['cream','ice','steel'] if k==0 else ['ice','steel','slate'],[L((236,y-40),(236,y+40)),L((280,y-40),(280,y+40))],group='steel')
    a.add(tube([(196,410),(190,360),(236,330)],[44,42,32]),['ice','steel'],[L((160,370),(220,384))],group='steel'); i.put(a,256,256,600,26)
    i.put(spark(),110,110,190); i.put(spark(),420,330,110); return i
def shield_bash():
    i=Icon(focus=(330,200)); i.put(burst(376,240,120,250,('straw','gold','amber'),16,.6)); i.p=[x for x in i.p if x[0].centroid.x>330 or x[0].centroid.y<120]
    for y,x0 in((190,10),(270,-20),(350,0)): i.add(Polygon([(x0,y),(190,y-18),(190,y+18)]),['aqua','sky'],[L((110,y-40),(110,y+40))],group='sky')
    j=[(214,90),(216,150),(180,290),(300,196),(376,220),(280,230),(330,250),(270,350),(230,460),(110,376),(30,460)]
    i.put(figure(j,tunic=('azure','cobalt','cobalt'),cloak=None,legs=('leather','brown'),hair=('amber','gold'),skin=('peach','tan')),170,290,430)
    i.put(shield(rim=('straw','gold','amber','brown'),field=('rose','ruby','ruby','wine')),350,250,370,10); return i
def dervish_swords():
    i=Icon(focus=(180,110)); i.put(scimitar(blade=('cream','fog','steel','slate'),grip='azure'),270,256,520,-38,flip=True); i.put(scimitar(),242,256,520,38); return i
def deadly_strike():
    i=Icon(focus=(190,330)); c=(176,336)
    i.add(star(*c,196,92,11,-80),['flame','ruby','ruby','wine'],rays(*c,[-150,-100,-20,40,90,140,185]),group='ruby'); i.add(star(*c,130,62,9,-70),['straw','gold','amber'],rays(*c,[-160,-110,20,70,120,170]),group='gold'); i.add(circ(*c,40),'cream',group='gold')
    i.put(sword(),320,192,520,222); return i
def flexer(skin=('tan','bronze'),pants=('ruby','wine'),band='gold',hair=('umber','brown')):
    """strong man from the front, both arms flexed"""
    a=Part(grip=(256,300)); l,m=skin
    for f in(lambda g:g,M):
        a.add(f(tube([(160,236),(76,250)],[96,84])),[l,m],[f(L((120,170),(120,320)))],group=l); a.add(f(tube([(66,250),(70,170),(104,108)],[72,66,50])),[l,m],[f(L((20,190),(130,180)))],group=l); a.add(f(tube([(82,146),(94,120)],58)),band,group='gold'); a.add(f(circ(112,82,38,34)),l,group=l)
    a.add(S([(170,180),(256,196),(342,180),(372,240),(340,340),(322,430,1),(190,430,1),(172,340),(140,240)]),[l,l,m,m],[L((256,180),(256,440)),line((130,270),(200,300),(256,286),(312,300),(382,270)),line((170,360),(256,366),(342,360))],group=l)
    a.add(S([(186,416,1),(326,416,1),(346,512,1),(166,512,1)]),list(pants),[L((256,410),(256,520))],group=pants[0]); a.add(S([(180,400,1),(332,400,1),(336,440,1),(176,440,1)]),band,group='gold')
    a.add(tube([(256,150),(256,196)],70),m,group=l); a.add(circ(256,118,52,60),l); a.add(S([(200,130),(200,64),(256,40),(312,64),(312,130),(294,92),(218,92)]),hair[0],group=hair[0]); a.add(S([(214,140),(236,150),(256,142),(276,150),(298,140),(290,176),(256,194),(222,176)]),hair[0],group=hair[0])
    for x in(236,276): a.mark(circ(x,118,7,9))
    return a.add(circ(256,420,20),'cream',group='gold')
def mighty_force():
    i=Icon(focus=(256,170)); F=AF.scale(FLAME,1.14,1.02,origin=(256,256)); i.add(F,['straw','gold','amber','amber','flame','ruby'],rays(256,330,[-170,-140,-116,-90,-64,-40,-10,40,140]),group='gold'); i.put(flexer(),256,330,400); return i
def mighty_arcane():
    i=Icon(focus=(256,150)); i.put(burst(256,190,60,262,('ice','violet','lilac','purple'),16,.66)); i.add(star(256,180,150,80,8),['straw','gold','amber'],rays(256,180,[-70,-20,30,80,130,190,240]),group='gold'); i.p=[x for x in i.p if x[0].centroid.y<300]; i.add(circ(256,170,70),'cream',group='gold'); i.put(fist(cuff='purple'),256,366,310); return i
def champions():
    i=Icon(focus=(220,170)); laurel(i,256,250,205,('lime','leaf','emerald'),6,98,238,100)
    for f in(lambda g:g,M):
        p=[(176,120),(96,110),(100,210),(200,250)]; i.add(f(tube(p,[30,34,34,30])),['straw','gold','amber'],[f(l) for l in across(p,[.35,.65],80)],group='gold')
    i.add(S([(232,280,1),(280,280,1),(278,350),(330,400,1),(182,400,1),(234,350)]),['gold','amber'],[L((200,340),(310,340))],group='gold'); i.add(S([(160,390,1),(352,390,1),(368,450,1),(144,450,1)]),['copper','brown'],[L((256,380),(256,460))],group='brown')
    i.add(P("M150 70L362 70C366 200 330 280 256 296C182 280 146 200 150 70Z"),['cream','straw','gold','amber','brown'],[line((206,50),(214,180),(246,310)),line((306,50),(298,180),(266,310)),line((130,190),(256,204),(382,190))],group='gold')
    i.add(S([(136,46,1),(376,46,1),(376,90,1),(136,90,1)]),['straw','gold'],[L((220,30),(220,100)),L((300,30),(300,100))],group='gold'); i.add(star(256,176,62,26,5),'ruby'); return i
def jumping_rope():
    i=Icon(focus=(220,120)); 
    p=[(20,420),(60,250),(170,120),(330,60)]
    for d,w,cs in((0,34,('cream','aqua','teal')),(60,30,('ice','sky','azure'))): q=[(x+d*.9,y+d) for x,y in p]; i.add(tube(q,[4,w,w,4]),list(cs),across(q,[.35,.65],90),group=cs[1])
    i.add(S([(4,512,1),(10,440),(70,424),(140,440,1),(120,512,1)]),['lime','stone','rock'],[line((0,460),(70,454),(150,466))],group='stone'); i.add(S([(380,512,1),(364,440,1),(430,420),(500,436),(508,512,1)]),['leaf','stone','rock'],[line((350,466),(430,452),(520,460))],group='stone')
    i.put(figure('leap',tunic=('gold','amber','amber'),legs=('azure','cobalt'),skin=('bronze','cocoa'),hair=('umber','cocoa'),belt='ruby',boots='leather'),270,250,450); return i
def heart_battery():
    i=Icon(focus=(200,170)); i.put(heart(),262,250,370)
    for p,w,cs in(([(20,330),(130,370),(300,330),(440,220),(470,110),(400,60),(350,110),(392,150)],[6,54,66,62,52,42,32,14],('cream','ice','aqua','sky')),([(60,440),(180,460),(330,420),(450,330),(500,260)],[4,44,54,40,4],('ice','aqua','teal')),([(10,230),(60,130),(110,60),(60,24),(26,70)],[4,34,40,30,8],('cream','ice','aqua'))): i.add(tube(p,w),list(cs),across(p,[.2,.38,.56,.74],120),group='aqua')
    return i
def decapitation():
    i=Icon(focus=(300,190)); h=helmet(); a=Icon(); a.put(h,240,270,400,0,col={'cream':'ice'}); cut=line((-60,350),(200,300),(560,170))
    top=Polygon([(-60,350),(200,300),(560,170),(560,-300),(-60,-300)])
    for up in(0,1):
        for p,c,g in a.p:
            q=p.intersection(top) if up else p.difference(top); q=AF.translate(AF.rotate(q,14,origin=(240,250)),34,-44) if up else AF.translate(q,-6,40)
            for z in polys(q):
                if z.area>200: i.add(z,c,group=g)
    b=P("M-40 400C120 350 330 280 548 110C440 290 200 400 -40 400Z"); i.add(b,['cream','straw','gold','amber','flame'],[L((120,280),(160,460)),L((260,240),(320,420)),L((380,160),(440,340))],group='gold')
    for x,y,r in((410,400,16),(350,446,12),(450,330,11)): i.add(star(x,y,r*3,r*1.1,4),'ruby',group='ruby')
    return i
def heart_armor():
    i=Icon(focus=(256,230))
    for f in(lambda g:g,M):
        i.add(f(S([(190,56,1),(90,70),(16,150),(4,240,1),(70,250),(130,270,1),(160,160)])),['rose','ruby','wine'],[f(line((50,80),(110,150),(130,260))),f(line((0,190),(70,170),(150,150)))],group='ruby')
        i.add(f(S([(6,226,1),(70,232),(136,258,1),(130,296,1),(66,270),(2,262,1)])),'gold',group='gold')
    i.add(S([(170,50,1),(256,110),(342,50,1),(400,130),(384,290),(410,500,1),(330,480),(256,508),(182,480),(102,500,1),(128,290),(112,130)]),['ruby','ruby','wine','wine'],[line((190,60),(180,250),(186,500)),line((322,60),(332,250),(326,500)),L((256,360),(256,520))],group='ruby')
    i.add(S([(116,340),(256,364),(396,340),(400,386),(256,410),(112,386)]),['straw','gold','amber'],[L((200,330),(200,420)),L((312,330),(312,420))],group='gold')
    i.add(S([(160,40,1),(256,96),(352,40,1),(372,70),(256,150),(140,70)]),['straw','gold','amber'],[L((256,80),(256,160)),L((200,40),(190,130)),L((312,40),(322,130))],group='gold')
    H=P("M256 330C196 286 140 240 140 194C140 156 168 136 198 136C226 136 244 152 256 172C268 152 286 136 314 136C344 136 372 156 372 194C372 240 316 286 256 330Z"); i.add(H.buffer(8),['gold','amber'],rays(256,230,[-120,-60,0,60,120,180]),group='gold')
    i.add(H.buffer(-18),['cream','pink','rose','magenta'],[line((256,160),(246,240),(256,330)),line((140,220),(256,226),(372,220))],group='pink'); return i
ICONS={'barbarian':barbarian,'axe-swing':axe_swing,'burning-passion':burning_passion,'spiked-shield':spiked_shield,'secret-book':secret_book,'secret-book~thief':thief_book,
 'harp':harp,'harp~dulcimer':dulcimer,'skills':skills,'lyre':lyre,'sing':sing,'fountain':fountain,'juggler':juggler,'music-spell':music_spell,'inspiration':inspiration,'self-love':self_love,'chest-armor':chest_armor,'tombstone':tombstone,'broken-skull':broken_skull,'bookmarklet':bookmarklet,
 'bookmarklet~oath':lambda:bookmarklet(('cream','paper','straw','paper'),('straw','gold','amber'),('sky','azure')),
 'oak':oak,'holy-oak':holy_oak,'magic-swirl':magic_swirl,'pine-tree':pine_tree,'circle-forest':circle_forest,'iceberg':iceberg,'palm-tree':palm_tree,'cactus':cactus,'mountains':mountains,'swamp':swamp,'book-aura':book_aura,
 'book-aura~gold':leader_tome,'dolmen':dolmen,'hiking':hiking,'empty-hourglass':empty_hourglass,'stump-regrowth':stump_regrowth,'stag-head':stag_head,'tribal-shield':tribal_shield,'oak-leaf':oak_leaf,
 'fast-arrow':fast_arrow,'swords-power':swords_power,'crossed-swords':crossed_swords,'bow-arrow':bow_arrow,'shoulder-armor':shoulder_armor,'sword-brandish':sword_brandish,'two-handed-sword':two_handed_sword,'shield-bash':shield_bash,'dervish-swords':dervish_swords,
 'deadly-strike':deadly_strike,'mighty-force':mighty_force,'mighty-force~arcane':mighty_arcane,'champions':champions,'jumping-rope':jumping_rope,'heart-battery':heart_battery,'decapitation':decapitation,'heart-armor':heart_armor}
USE={'gear.dulcimer':'harp~dulcimer','feature.thieves-cant':'secret-book~thief','feature.oath-spells':'bookmarklet~oath','item.tome-of-leadership-and-influence':'book-aura~gold','feature.metamagic-empowered-spell':'mighty-force~arcane'}
