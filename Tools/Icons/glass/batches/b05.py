"""b05: illusion, death and life, nature, bodies"""
from glass import *
from parts import *
from glass import cap
A_=AF
# ------------------------------------------------------------------ helpers
def LUM(c): r,g,b=rgb(c); return .3*r+.59*g+.11*b
def ghost(part,ramp,eyes=None):
    """same piece in one see-through ramp (light -> deep), chosen by brightness"""
    a=Part(grip=part.grip); n=len(ramp)
    def m(c): return ramp[min(n-1,max(0,int((.95-LUM(c))/.8*n)))]
    for sh,cs,cu,g in part.l: a.l.append((sh,m(cs) if isinstance(cs,str) else [m(c) for c in cs],cu,ramp[n//2]))
    a.marks=[(q,'#2a1a66') for q,_ in part.marks]; return a
def warp(part,f):
    a=Part(grip=part.grip); a.l=[(f(s),c,[f(l) for l in cu],g) for s,c,cu,g in part.l]; a.marks=[(f(q),c) for q,c in part.marks]; return a
def lay(i,q,region=None,x=None,y=None,size=None,rot=0,flip=False,group=None):
    """puts a finished Icon (auto, or a trial one) into icon i, moved, scaled and clipped"""
    if size:
        x0,y0,x1,y1=q.bounds(); k=size/max(x1-x0,y1-y0)
        T=lambda g:AF.translate(AF.rotate(AF.scale(AF.translate(g,-(x0+x1)/2,-(y0+y1)/2),-k if flip else k,k,origin=(0,0)),rot,origin=(0,0)),x,y)
    else: T=lambda g:g
    pp=[(T(p),c,group or g) for p,c,g in q.p]
    if region is not None: pp=[(d,c,g) for p,c,g in pp for d in polys(p.intersection(region)) if d.area>150]
    U=unary_union([p for p,_,_ in pp]).buffer(.05); i.p=[(d,c,g) for p,c,g in i.p for d in polys(p.difference(U)) if d.area>150]+pp
    for g,c in q.marks:
        g=T(g); g=g if region is None else g.intersection(region)
        if not g.is_empty: i.marks.append((g,c))
    return i
def trial(part,*a,**k): q=Icon(); q.put(part,*a,**k); return q
def both(f): return [f(lambda g:g),f(mirror)]
def flask(liquid,glass=('ice','aqua','sky'),shape='round',cork='wood'): return potion(liquid,glass,cork,shape)
# ------------------------------------------------------------------ illusion
def dragonhead(c=('cream','mint','aqua','teal'),horn=('straw','gold'),eye_='ruby'):
    a=Part()
    a.add(tube([(210,170),(120,110),(20,120)],[56,44,6]),list(horn),across([(210,170),(120,110),(20,120)],[.5],90),group='gold'); a.add(tube([(280,140),(210,60),(120,30)],[52,40,6]),list(horn),across([(280,140),(210,60),(120,30)],[.5],90),group='gold')
    a.add(P("M300 290L470 290L450 360L300 370Z"),'wine')
    a.add(S([(40,520,1),(46,380),(110,250),(210,150),(300,120),(362,150),(400,206),(470,214),(512,262),(500,316,1),(420,300),(340,296),(292,316,1),(270,380),(240,430),(260,520,1)]),list(c),[line((200,130),(230,230),(292,316)),line((340,120),(350,230),(330,310)),line((60,300),(160,330),(280,370)),line((20,420),(140,430),(270,440))],group=c[2])
    a.add(S([(292,316,1),(360,352),(440,360),(486,346,1),(470,404),(390,426),(300,410),(262,380)]),[c[2],c[3]],[L((370,330),(360,440))],group=c[2])
    for x in(474,410): a.add(Polygon([(x-15,300),(x+15,304),(x+2,346)]),'cream',group='cream')
    a.add(P("M278 196Q320 168 350 214Q310 232 278 196Z").buffer(4),eye_); a.mark(circ(320,204,9)); a.mark(circ(468,244,9)); return a
def portal_():
    """major image: a phantom dragon leans out of a whirl of coloured mist"""
    i=Icon(focus=(330,200)); w=warp(portal(('cream','pink','violet','purple','indigo'),None),lambda g:AF.scale(g,.86,1,origin=(256,256)))
    i.put(w,220,256,480,14,col={'violet':'pink','pink':'lilac'}); return i.put(dragonhead(),312,262,360)
def handmirror(rim=('straw','gold','amber','brown'),glass=('cream','ice','sky','azure','cobalt'),gem_='ruby',inside=None,sh=True):
    i=Icon(focus=(180,110)); a=28; o=(256,200); T=lambda g:AF.rotate(g,a,origin=o)
    i.add(T(tube([(256,350),(256,430),(256,520)],[54,34,50])),list(rim[1:]),[T(bow((210,430),(300,430),.08)),T(bow((210,480),(300,480),.08))],group=rim[1]); i.add(T(circ(256,536,34)),rim[0],group=rim[1])
    sc=unary_union([circ(256,200,158,190)]+[circ(256+150*math.cos(math.radians(t)),200+182*math.sin(math.radians(t)),34) for t in range(0,360,30)]).buffer(6).buffer(-6)
    i.add(T(sc),list(rim),[T(l) for l in rays(256,200,range(15,375,30))],group=rim[1])
    g=T(circ(256,200,122,152)); i.add(g,list(glass),[T(LineString([(60,300),(420,60)])),T(LineString([(100,400),(460,160)]))],group=glass[2])
    if inside: inside(i,g)
    i.add(T(circ(256,14,32)),gem_); i.add(T(tube([(204,372),(256,356),(308,372)],34)),rim[0],group=rim[1]); return i
def mirror_mirror():
    i=handmirror(); i.put(spark(),410,96,150,10); return i
def mirror_steel(): return handmirror(('cream','steel','slate','storm'),('cream','ice','sky','azure','slate'),'azure')
def mirror_illusion():
    i=handmirror(('straw','gold','amber','brown'),('cream','pink','lilac','violet','purple'),'aqua'); i.put(spark(('cream','pink','aqua','violet')),400,110,190,12,cuts=False); i.put(spark(('cream','pink','aqua','violet')),90,410,120,-8,cuts=False); return i
def mirror_trap():
    def f(i,g): lay(i,trial(skull(eyes='lime'),256,205,190,16),g)
    return handmirror(('lilac','violet','purple','indigo'),('mint','teal','teal','petrol','petrol'),'lime',f)
def mirror_image():
    """three of you: one real, two of glass"""
    i=Icon(focus=(256,120)); g=['ice','lilac','violet','purple']
    i.put(ghost(bust(),g),118,276,330); i.put(ghost(bust(),['ice','aqua','sky','azure']),394,276,330,flip=True)
    i.put(bust(('peach','tan'),('umber','brown'),('ruby','rose','wine')),256,262,440); return i
def desert_():
    """mirage arcane: a palm and water that are not there"""
    i=Icon(focus=(350,150)); D=S([(10,360),(110,310),(256,336),(400,300),(502,350),(500,440),(400,490),(256,502),(110,490),(14,440)])
    i.add(circ(330,190,170),['cream','straw','gold','amber'],rays(330,190,[-170,-130,-90,-50,-10,30]),group='gold')
    i.add(D,['straw','amber','copper','leather'],[line((0,390),(130,360),(256,400),(400,350),(512,400)),line((410,280),(430,380),(470,470))],group='amber')
    i.add(S([(120,440),(200,404),(300,396),(410,418),(436,446),(340,474),(210,476)]),['cream','aqua','teal'],[line((100,446),(260,430),(450,456))],group='aqua')
    p=[(180,424),(196,300),(150,180)]; i.add(tube(p,[50,38,32]),['wood','brown'],across(p,[.25,.5,.75],80),group='brown'); X,Y=150,180
    for k,(dx,dy) in enumerate(((-140,90),(-130,-40),(-30,-120),(110,-110),(190,-10),(130,100))): i.add(tube([(X,Y),(X+dx*.55,Y+(dy-46)*.7),(X+dx,Y+dy)],[30,60,6]),['lime','leaf','lime','leaf','emerald','emerald'][k],[],group='leaf')
    return i
def mislead():
    """you slip away unseen, your bright double runs the other way"""
    i=Icon(focus=(330,120)); i.put(ghost(profile(),['cream','ice','lilac','violet','purple']),160,250,400,flip=True)
    i.put(profile(('tan','tan','bronze'),('cocoa','umber'),'gold'),352,270,430)
    for q in([(60,470),(20,430),(30,370)],[(110,500),(50,490),(-10,500)]): i.add(tube(q,[6,40,6]),'lilac',group='lilac')
    return i
def terror_():
    i=Icon(focus=(240,190))
    i.add(Polygon([(256,96),(232,4),(196,70),(140,6),(136,86),(56,54),(92,128),(8,136),(76,196),(16,260),(90,270),(120,330),(392,330),(422,270),(496,260),(436,196),(504,136),(420,128),(456,54),(376,86),(372,6),(316,70),(280,4)]),['lilac','violet','violet','purple','purple'],rays(256,230,[-150,-122,-98,-82,-58,-30,-5,185]),group='violet')
    i.add(S([(256,60),(340,84),(376,180),(356,300),(316,420),(256,466),(196,420),(156,300),(136,180),(172,84)]),['cream','peach','peach','tan'],[line((256,40),(256,130),(250,190)),line((120,260),(190,280),(210,330)),line((392,260),(322,280),(302,330))],group='peach')
    for f in(lambda g:g,mirror):
        i.add(f(circ(202,196,48,56)),'cream',group='cream'); i.mark(f(circ(206,200,16,20))); i.mark(f(tube([(150,128),(190,106),(228,120)],[7,14,8]),),'#643420')
    i.add(S([(256,274),(306,304),(312,372),(290,426),(256,438),(222,426),(200,372),(206,304)]),'night'); i.add(S([(256,372),(290,390),(286,424),(256,436),(226,424),(222,390)]),'rose',group='ruby'); i.add(P("M216 304Q256 272 296 304Q256 318 216 304Z"),'cream')
    for k,f in enumerate((lambda g:g,mirror)):
        i.add(f(S([(20,512,1),(48,420),(150,416),(190,512,1)])),['azure','cobalt'],[f(L((100,400),(108,520)))],group='azure')
        i.add(f(S([(60,440),(50,370),(80,320),(150,330),(182,380),(166,446,1),(66,446,1)])),['peach','tan'],[],group='tan')
        for q,w in(([(150,400),(178,330),(176,262)],42),([(118,390),(136,300),(142,228)],44),([(84,390),(94,300),(104,224)],42),([(60,400),(56,320),(68,254)],36)): i.add(f(tube(q,[w,w,w*.75])),'peach' if k==0 else 'tan',group='tan')
    return i
def horse(coat=('copper','leather','leather','brown','umber'),mane=('straw','gold','amber'),tack=('ruby','gold'),eye_=None,feather=True):
    i=Icon(focus=(330,130)); m=list(mane); n=len(m)
    locks=[([(300,40),(200,26),(100,60)],[40,74,6]),([(270,70),(160,80),(50,140)],[50,86,6]),([(230,130),(120,160),(20,240)],[50,90,6]),([(180,210),(90,260),(10,350)],[50,90,6]),([(140,300),(70,360),(14,450)],[50,86,6]),([(110,390),(60,450),(40,510)],[50,60,6])]
    for k,(p,w) in enumerate(locks[::-1]): i.add(tube(p,w),[m[(k)%n],m[(k+1)%n]],across(p,[.52],130),group=m[1])
    i.add(Polygon([(322,100),(372,10),(384,130)]),coat[-1],group=coat[1])
    i.add(S([(318,72),(364,110),(400,190),(452,270),(492,330),(492,372),(462,404),(420,398),(392,372),(340,356),(306,372),(300,420),(356,512,1),(86,512,1),(104,400),(140,290),(200,170),(262,90)]),list(coat),[line((210,120),(300,170),(420,190)),line((420,190),(360,250),(400,390)),line((300,170),(262,270),(330,370)),line((120,300),(220,320),(262,270)),line((90,430),(220,420),(320,420))],group=coat[1])
    i.add(S([(286,120,1),(262,60),(296,0,1),(336,50),(336,100,1)]),coat[0],group=coat[1])
    i.add(tube([(330,56),(364,90),(366,150)],[40,44,6]),m[0],group=m[1])
    if tack:
        i.add(tube([(476,288),(434,318),(400,386)],26).intersection(circ(430,330,75)),tack[0]); i.add(tube([(290,110),(296,220),(400,360)],24),tack[0]); i.add(circ(404,346,20),tack[1],group='gold'); i.add(circ(290,206,18),tack[1],group='gold')
    if eye_: i.add(P("M336 190Q360 166 388 194Q360 214 336 190Z").buffer(6),eye_)
    i.mark(circ(362,190,13,15)); i.mark(circ(468,346,9,12)); i.mark(tube([(462,384),(434,372)],[9,6])); return i
def horse_phantom(): return horse(('ice','sky','lilac','violet','purple'),('cream','mint','aqua','teal'),None,'cream')
def horse_obsidian(): return horse(('lilac','violet','purple','indigo','indigo'),('gold','amber','flame','ruby'),('gold','cream'),'gold')
def horse_draft(): return horse(('cream','fog','steel','slate','storm'),('steel','slate','storm'),('leather','gold'))
def horse_pony(): return horse(('cream','straw','fur','fur','brown'),('copper','brown','umber'),('azure','gold'))
def drama():
    def mask(cols,cut,happy):
        a=Part(); O=S([(40,50,1),(150,84),(256,92),(362,84),(472,50,1),(476,210),(410,380),(256,486),(102,380),(36,210)])
        a.add(O,cols,[line((256,60),(244,180),(256,290)),line((20,250),(110,280),(190,300),(256,290)),line((492,250),(402,280),(322,300),(256,290)),line((256,440),(256,500))],group=cut)
        for f in(lambda g:g,mirror):
            if happy: a.add(f(P("M96 214Q156 120 220 206Q160 178 96 214Z").buffer(6)),'night',group='night'); a.mark(f(tube([(96,142),(150,112),(204,136)],[8,16,8])))
            else: a.add(f(P("M88 236Q140 160 216 172Q210 250 88 236Z").buffer(4)),'night',group='night'); a.mark(f(tube([(84,184),(140,140),(210,118)],[8,16,8])))
        a.add(P("M110 300Q256 370 402 300Q380 452 256 452Q132 452 110 300Z") if happy else P("M126 424Q150 312 256 312Q362 312 386 424Q256 366 126 424Z"),'night',group='night')
        if happy: a.add(P("M130 318Q256 380 382 318L374 346Q256 402 138 346Z"),'cream',group='cream')
        else: a.add(P("M150 262C176 300 184 322 168 340C152 354 128 344 128 320C130 300 144 286 150 262Z"),'cream',group='cream')
        return a
    i=Icon(focus=(150,150))
    for p in([(330,120),(430,60),(500,110)],[(420,200),(490,240),(470,320)]): i.add(tube(p,[30,40,12]),['ruby','wine'],across(p,[.5],80),group='ruby')
    i.put(mask(['ice','sky','azure','cobalt','cobalt'],'azure',False),350,180,320,16); 
    for p in([(70,250),(20,330),(50,420)],[(100,300),(70,400),(120,470)]): i.add(tube(p,[30,40,12]),['rose','ruby'],across(p,[.5],80),group='ruby')
    i.put(mask(['cream','straw','gold','gold','amber'],'gold',True),190,300,370,-12); return i
def shadowf():
    i=Icon(focus=(200,130))
    i.add(S([(300,8),(384,40),(420,130),(470,190),(504,330),(470,300,1),(476,420),(440,380,1),(436,500,1),(150,500,1),(110,380),(60,420,1),(56,300),(20,320,1),(60,190),(170,140),(214,50)]),['lilac','violet','violet','purple','purple','indigo'],[line((300,0),(290,100),(330,220),(320,510)),line((200,130),(300,150),(430,130)),line((420,130),(400,280),(420,510)),line((180,140),(110,240),(120,400)),line((400,280),(500,260)),line((40,260),(110,250))],group='purple')
    i.add(S([(310,40),(366,70),(384,130),(350,170),(300,172),(256,140),(258,74)]),'night',group='night')
    for q in("M276 106Q300 100 314 126Q286 132 276 106Z","M368 104Q342 100 328 126Q356 132 368 104Z"): i.add(P(q).buffer(4),'gold',group='gold')
    i.put(figure('stand',tunic=('aqua','teal','petrol'),legs=('copper','brown'),skin=('tan','bronze'),hair=('umber','cocoa'),cloak=None),196,334,330); return i
def seeming():
    """one face, two people: a human half and an orc half"""
    i=Icon(focus=(170,150)); l=box(-50,-50,256,600); r=box(256,-50,600,600)
    F=S([(256,40),(356,70),(396,190),(376,330),(320,430),(256,470),(192,430),(136,330),(116,190),(156,70)])
    i.add(S([(256,10),(150,20),(70,110),(56,260),(84,400),(40,470,1),(170,470),(256,400,1)]).intersection(l),['copper','leather','brown'],[line((0,300),(100,280),(140,250)),line((150,0),(150,100),(120,180))],group='leather')
    i.add(Polygon([(380,190),(504,120),(470,250),(384,300)]),['leaf','emerald'],[L((370,250),(500,130))],group='leaf')
    i.add(F.intersection(l),['peach','peach','tan'],[line((100,300),(200,320),(256,300)),line((190,480),(200,400),(260,390))],group='peach'); i.add(F.intersection(r),['lime','leaf','emerald','emerald'],[line((250,300),(330,320),(420,280)),line((250,390),(320,400),(330,480)),line((250,130),(320,150),(420,120))],group='leaf')
    i.add(S([(256,20,1),(256,110,1),(190,120),(150,190),(118,250,1),(100,130),(160,40)]),['copper','leather'],[line((256,60),(180,80),(100,170))],group='leather')
    i.add(P("M256 14L300 4L306 60L360 40L346 92L256 84Z"),'night',group='night')
    i.add(P("M150 226Q190 184 232 228Q192 256 150 226Z").buffer(3),'cream',group='cream'); i.mark(circ(194,224,13)); i.mark(tube([(146,186),(190,164),(232,180)],[7,13,9]),'#643420')
    i.add(P("M278 236Q320 236 366 200Q356 256 306 258Z").buffer(3),'gold',group='gold'); i.mark(circ(322,234,10)); i.mark(tube([(276,206),(320,196),(372,164)],[20,18,9]))
    i.add(P("M192 372Q230 354 256 364L256 404Q220 404 192 372Z"),'ruby',group='ruby'); i.add(P("M256 362Q300 350 344 366Q310 408 256 404Z"),'night',group='night'); i.add(Polygon([(318,392),(334,320),(352,372)]),'cream',group='cream')
    i.mark(tube([(232,300),(244,322),(256,322)],[6,11,8])); i.mark(tube([(256,322),(280,324),(292,300)],[8,14,8])); return i
def silence_():
    i=Icon(focus=(220,220))
    i.add(S([(256,6),(390,50),(470,190),(490,360),(508,506,1),(4,506,1),(22,360),(42,190),(122,50)]),['sky','azure','azure','cobalt','cobalt'],rays(256,260,[-150,-115,-90,-65,-30,8,172])+[],group='azure')
    i.add(S([(256,76),(350,100),(394,200),(380,320),(330,430),(256,480),(182,430),(132,320),(118,200),(162,100)]),['peach','peach','tan','tan'],[line((256,60),(256,160),(256,220)),line((100,260),(180,290),(256,360)),line((412,260),(332,290),(256,360))],group='peach')
    for f in(lambda g:g,mirror):
        i.mark(f(tube([(146,222),(186,244),(226,226)],[8,15,8]))); i.mark(f(tube([(140,176),(184,152),(226,170)],[7,13,8])),'#643420')
    i.add(P("M176 364Q220 330 256 346Q292 330 336 364Q300 404 256 404Q212 404 176 364Z"),['rose','ruby'],[L((160,366),(350,366))],group='ruby')
    i.add(S([(150,512,1),(156,450),(230,420),(340,430),(390,480),(390,512,1)]),['bronze','cocoa'],group='bronze')
    i.add(tube([(262,500),(258,390),(256,268)],[72,62,52]),['tan','bronze'],across([(262,500),(258,390),(256,268)],[.42],110),group='bronze'); i.add(P("M240 262Q256 236 272 262L270 288Q256 296 242 288Z"),'peach',group='bronze')
    for x,y in((318,440),(362,462)): i.add(tube([(x,y),(x+6,516)],[50,56]),'bronze' if x<330 else 'cocoa',group='bronze')
    i.add(tube([(180,512),(200,452),(250,440)],[60,56,40]),'bronze',group='bronze'); return i
def simulacrum():
    i=Icon(focus=(200,120)); i.put(ghost(bust(),['cream','ice','sky','azure','cobalt']),256,266,470)
    i.p=[(p,{'cream':'ice'}.get(c,c),g) for p,c,g in i.p]
    i.add(S([(108,150),(120,70),(200,14),(310,10),(392,64),(414,150),(390,130),(350,150),(318,92),(270,124),(230,90),(190,130),(150,120)]),['cream','cream','ice'],[line((230,0),(240,60),(230,100)),line((330,0),(320,60),(320,110))],group='cream')
    for f in(lambda g:g,mirror): i.add(f(S([(20,500),(36,420),(110,386),(186,374),(180,410),(140,420),(120,470),(90,440),(70,500)])),['cream','ice'],[f(line((90,370),(100,410),(96,460)))],group='cream')
    i.put(snowflake(('cream','sky','azure')),400,390,220,12,cuts=False); return i
def haunting_():
    i=Icon(focus=(240,120)); 
    B=S([(256,120),(330,170),(400,130),(420,40),(452,96,1),(506,50,1),(494,150),(500,300,1),(456,260),(450,360,1),(400,300),(380,420,1),(340,380),(330,504,1),(280,430),(236,508,1),(210,410),(160,470,1),(150,360),(96,410,1),(84,280),(30,350,1),(22,200),(6,60,1),(60,96,1),(92,40),(112,130),(182,170)])
    i.add(B,['ice','lilac','violet','violet','purple','indigo'],[line((256,200),(250,350),(240,520)),line((190,160),(180,300),(150,400)),line((322,160),(332,300),(390,400)),line((110,120),(96,200),(90,330)),line((402,120),(416,200),(450,330)),line((180,300),(250,350),(332,300))],group='violet')
    i.put(skull(eyes='lime'),256,140,262,-6); return i
def pipes():
    i=Icon(focus=(330,120)); i.put(skull(eyes='lime'),360,110,190,12)
    i.add(tube([(330,300),(420,260),(470,200),(480,110)],[60,60,44,6]),['aqua','teal','petrol'],across([(330,300),(420,260),(470,200),(480,110)],[.35,.65],100),group='teal'); i.add(tube([(250,250),(230,170),(260,90),(230,20)],[50,60,44,6]),['mint','aqua','teal'],across([(250,250),(230,170),(260,90),(230,20)],[.35,.65],100),group='teal')
    T=lambda g:AF.rotate(g,-24,origin=(230,330))
    for k in range(6):
        x=90+k*52; h=280-k*34; i.add(T(tube([(x,220),(x,220+h)],50)),['straw','wood','brown'] if k%2 else ['gold','copper','brown'],[T(bow((x-40,220+h*.45),(x+40,220+h*.45),.08))],group='wood'); i.add(T(circ(x,210,24,16)),'night',group='night')
    i.add(T(box(54,278,386,314)),['ruby','wine'],[T(L((220,250),(220,350)))],group='ruby'); return i
def lotus(skin=('peach','tan'),cloth=('ruby','rose','wine'),hair='umber'):
    """somebody who sits with crossed legs, from the front"""
    a=Part()
    a.add(S([(256,360),(360,340),(470,380),(500,440),(440,486),(256,470),(72,486),(12,440),(42,380),(152,340)]),[cloth[0],cloth[-1],cloth[0],cloth[-1]],[line((120,500),(256,420),(400,370)),line((256,420),(130,360))],group=cloth[0])
    a.add(S([(196,176),(256,190),(316,176),(362,220),(340,320),(338,400),(256,420),(174,400),(172,320),(150,220)]),[cloth[1],cloth[0]],[line((256,170),(256,430))],group=cloth[0])
    for f in(lambda g:g,mirror): a.add(f(tube([(170,212),(100,300),(92,376)],[62,50,40])),cloth[1] if f is not mirror else cloth[0],group=cloth[0]); a.add(f(circ(92,392,28)),skin[0],group=skin[0])
    a.add(tube([(256,150),(256,190)],48),skin[1],group=skin[0]); a.add(circ(256,96,62,72),skin[0],group=skin[0]); a.add(circ(256,86,68,76).difference(circ(256,118,54,66)),hair,group=hair)
    for f in(lambda g:g,mirror): a.mark(f(tube([(216,104),(230,112),(244,104)],[6,11,6])))
    return a
def astral():
    i=Icon(focus=(256,120)); i.add(S([(256,340),(200,420),(150,330),(110,300),(256,250),(402,300),(362,330),(312,420)]),['aqua','sky','azure'],rays(256,420,[-140,-110,-70,-40]),group='violet')
    i.put(ghost(lotus(),['cream','ice','ice','lilac','lilac','violet']),256,200,400); i.put(lotus(('tan','bronze'),('gold','amber','copper'),'cocoa'),256,406,230); i.put(spark(),70,90,120,cuts=False); i.put(spark(),446,150,90,cuts=False); return i
def evilhand():
    i=Icon(focus=(230,330)); v=['lilac','violet','purple','indigo']
    i.add(S([(160,512,1),(180,430),(330,430),(352,512,1),(300,488),(256,520,1),(214,488)]),['wine','ruby','wine'],[L((220,420),(214,520)),L((292,420),(300,520))],group='wine')
    i.add(S([(150,300),(230,262),(320,270),(376,330),(356,410),(330,456),(186,456),(150,400)]),['violet','purple','violet','purple'],[line((250,240),(256,340),(250,470)),line((130,340),(256,340),(390,350))],group='violet')
    for p,w,n in(([(180,420),(100,390),(56,316),(66,250)],[78,62,50,34],(96,176)),([(190,300),(130,200),(116,120),(160,66)],[62,54,46,32],(226,44)),([(252,290),(246,170),(262,86),(310,44)],[62,54,46,32],(372,52)),([(312,300),(352,196),(384,130),(430,110)],[60,52,44,32],(484,144)),([(350,350),(420,284),(456,236),(490,240)],[54,46,38,28],(508,300))):
        i.add(tube(p,w),v[:3],across(p,[.38,.7],100),group='violet'); a,b=p[-1]; dx,dy=n[0]-a,n[1]-b; d=math.hypot(dx,dy); q=w[-1]*.62; i.add(P(f"M{a-dy/d*q:.0f} {b+dx/d*q:.0f}L{n[0]} {n[1]}L{a+dy/d*q:.0f} {b-dx/d*q:.0f}Z"),'straw',group='gold')
    i.put(eye(lid=None,white='cream'),258,360,170,cuts=False); return i
def deadwood():
    """blight: half of the tree is still green, the other half is dead"""
    i=Icon(focus=(170,140)); R=[tube([(270,506),(240,400),(268,300),(256,200)],[110,76,64,50])]
    for p,k in(([(250,470),(180,488),(120,508)],[54,34,8]),([(280,470),(350,486),(410,506)],[54,34,8]),([(256,320),(170,250),(110,180)],[46,38,26]),([(258,260),(276,150),(256,8)],[50,40,7]),([(272,160),(340,90),(350,4)],[34,26,6]),([(262,320),(350,232),(410,140),(490,60)],[54,44,34,7]),([(394,166),(450,180),(508,160)],[30,24,6]),([(350,236),(430,268),(500,340)],[36,30,6])): R.append(tube(p,k))
    g=unary_union([circ(110,190,92),circ(180,100,88),circ(70,280,56),circ(180,250,70)]).buffer(8).buffer(-8)
    i.add(g,['lime','leaf','leaf','emerald','moss'],[line((40,100),(120,180),(130,340)),line((10,230),(120,180),(270,120)),line((120,180),(200,220),(270,300))],group='leaf')
    i.add(unary_union(R).buffer(4).buffer(-4),['fur','bone','bone','fur','brown','umber'],[line((190,330),(250,350),(330,330)),line((190,420),(250,430),(330,410)),bow((130,250),(220,200)),bow((220,200),(320,190)),bow((330,170),(420,240)),bow((372,110),(450,150)),bow((330,250),(420,230)),bow((290,90),(360,110))],group='brown')
    for x,y,s,r in((420,400,120,200),(346,350,84,150),(470,470,80,120)): i.put(leaf(('gold','amber','copper','brown')),x,y,s,r,cuts=False)
    return i
G1={'portal':portal_,'mirror-mirror':mirror_mirror,'mirror-mirror~steel':mirror_steel,'mirror-mirror~illusion':mirror_illusion,'mirror-mirror~trap':mirror_trap,'mirror-mirror~image':mirror_image,'desert':desert_,'own-mislead':mislead,'terror':terror_,'horse-head':horse,'horse-head~phantom':horse_phantom,'horse-head~obsidian':horse_obsidian,'horse-head~draft':horse_draft,'horse-head~pony':horse_pony,
 'drama-masks':drama,'shadow-follower':shadowf,'double-face-mask':seeming,'silence':silence_,'snowman':simulacrum,'haunting':haunting_,'haunting~pipes':pipes,'inner-self':astral,'evil-hand':evilhand,'dead-wood':deadwood}
# ------------------------------------------------------------------ death and life
def blindfold_():
    i=Icon(focus=(250,120)); p=profile(('tan','tan','bronze'),('copper','brown'),'emerald'); p.marks=[]
    for q,w in(([(100,236),(20,290),(-40,420)],[34,56,10]),([(100,230),(-10,250),(-80,330)],[34,54,10])): i.add(tube(q,w),['rose','ruby','wine'],across(q,[.5],100),group='ruby')
    i.put(p,262,276,472); H=unary_union([q for q,_,_ in i.p]); i.add(tube([(440,196),(256,206),(60,240)],78).intersection(H.buffer(8)).intersection(box(76,0,512,512)),['cream','rose','ruby','ruby','wine'],[line((420,214),(256,196),(80,228)),L((300,100),(290,300)),L((180,100),(190,300))],group='ruby')
    i.add(circ(92,234,40,36),['ruby','wine'],[bow((60,200),(110,280))],group='ruby'); i.mark(tube([(432,384),(404,380),(388,388)],[5,10,6])); return i
def chilltouch():
    i=Icon(focus=(330,170))
    for p,w,c in(([(250,330),(160,350),(90,430),(10,440)],[120,100,60,6],['teal','petrol','emerald']),([(220,290),(110,270),(60,330),(4,310)],[80,70,40,6],['aqua','teal','petrol']),([(290,370),(230,440),(150,450),(100,506)],[90,80,50,6],['violet','purple','indigo'])): i.add(tube(p,w),c,across(p,[.35,.65],160,.12),group=c[1])
    h=skeletal_hand(); i.put(h,310,212,430,42,col={'straw':'ice'},group='cream')
    for k,(p,c,g) in enumerate(list(i.p)):
        if g=='cream': i.p[k]=(p,'cream' if Point(400,110).distance(p.centroid)<150 else 'ice' if Point(400,110).distance(p.centroid)<270 else 'steel',g)
    return i
def deathzone():
    i=Icon(focus=(256,220)); 
    for R,a,c in((256,0,['violet','purple','indigo']),(236,15,['cream','lilac','violet'])): i.add(tilt(star(256,256,R,160,12),a),c,rays(256,256,range(a+75-60,a+75+300,30)),group='violet')
    i.add(circ(256,256,158),['lime','leaf','emerald','petrol'],rays(256,256,range(10,360,40)),group='emerald'); i.put(skull(eyes='lime'),256,262,300); return i
def clone_():
    i=Icon(focus=(170,130)); J=P("M250 470L250 170C250 70 310 14 382 14C454 14 510 70 510 170L510 470Z")
    i.add(J,['ice','aqua','aqua','teal'],[L((230,170),(290,170)),L((230,330),(290,330)),L((470,170),(530,170)),L((470,330),(530,330)),L((382,0),(382,60))],group='aqua'); I=J.buffer(-26); i.add(I,['azure','cobalt'],[L((382,30),(382,120)),line((260,250),(300,240))],group='cobalt')
    b=bust(('peach','tan'),('copper','leather'),('gold','amber','copper')); q=trial(b,392,300,330,flip=True); q.marks=[(tube([(x,y),(x+12,y+8),(x+26,y)],[6,11,6]),'#0b0720') for x,y in((360,280),(414,280))]
    lay(i,q,I); i.add(box(236,452,524,500),['gold','amber'],[L((330,440),(330,510)),L((430,440),(430,510))],group='gold'); i.add(circ(318,120,14,40),'cream',group='aqua')
    i.put(b,176,300,390); return i
def contagion_():
    i=Icon(focus=(200,160))
    i.add(S([(256,20),(380,50),(430,190),(420,340),(450,430,1),(380,420),(140,420),(66,430,1),(92,340),(82,190),(130,50)]),['brown','umber','cocoa'],[line((200,20),(130,200),(110,420)),line((330,30),(400,200),(400,420))],group='umber')
    i.add(S([(256,76),(350,96),(390,200),(376,310),(330,430),(256,490),(182,430),(136,310),(122,200),(162,96)]),['straw','lime','lime','leaf','emerald'],[line((256,60),(250,160),(256,230)),line((110,270),(190,300),(200,360)),line((402,280),(330,300),(312,360)),line((180,440),(256,430),(340,430))],group='lime')
    i.add(S([(130,190,1),(140,80),(256,40),(380,80),(386,190,1),(330,110),(290,140,1),(256,100),(210,150,1),(180,110)]),['brown','umber'],[L((256,20),(256,120))],group='umber')
    for f in(lambda g:g,mirror):
        i.add(f(P("M150 236Q194 200 236 240Q194 270 150 236Z").buffer(5)),'cream',group='cream'); i.add(f(P("M146 232Q194 188 240 236L236 214Q190 172 146 210Z").buffer(2)),'emerald',group='lime'); i.mark(f(circ(200,242,13))); i.mark(f(tube([(160,276),(196,284),(230,272)],[6,10,6])),'#12603f')
    i.add(P("M190 366Q256 330 322 366Q310 412 256 412Q202 412 190 366Z"),'night',group='night'); i.add(P("M222 384Q256 366 290 384L284 446Q256 474 228 446Z"),['pink','rose'],[L((256,370),(256,470))],group='rose')
    for x,y,r in((150,300,34),(352,330,38),(300,112,30),(206,440,24),(388,214,24)): i.add(circ(x,y,r),'magenta',group='magenta'); i.add(circ(x-3,y-3,r*.5),'straw',group='magenta') if r>25 else 0
    for x,y,r in((66,110,-25),(452,80,20),(474,300,30)):
        T=lambda g:AF.rotate(g,r,origin=(x,y)); i.add(T(circ(x-24,y-14,30,17)),'ice',group='ice'); i.add(T(circ(x+24,y-14,30,17)),'aqua',group='ice'); i.add(T(circ(x,y+6,17,28)),'violet',group='violet')
    return i
def zombie():
    i=Icon(focus=(280,90)); i.add(S([(20,506,1),(40,440),(110,410,1),(150,440),(230,430,1),(256,460),(340,436,1),(400,450),(470,440),(500,506,1)]),['brown','umber','cocoa','umber'],[L((150,420),(140,520)),L((256,440),(260,520)),L((380,430),(370,520))],group='umber')
    i.add(S([(20,430,1),(26,200),(90,150),(154,200),(150,430,1)]),['fog','stone','rock'],[line((10,280),(90,300),(170,270)),L((90,300),(80,450))],group='stone')
    J=[(268,84),(238,140),(214,286),(330,130),(440,110),(330,190),(450,196),(308,330),(300,470),(160,380),(100,470)]
    i.put(figure(J,tunic=('fur','brown','umber'),legs=('slate','storm'),skin=('lime','leaf'),hair=('moss','emerald'),boots='leaf',belt='wine'),270,254,460); return i
def evileyes():
    i=Icon(focus=(170,250))
    for k,f in enumerate((lambda g:g,mirror)):
        c=['lilac','violet','purple'] 
        for p,w in(([(70,210),(20,120),(50,20)],[90,60,6]),([(120,180),(90,90),(140,20)],[90,54,6]),([(170,200),(170,120),(214,70)],[80,46,6]),([(60,300),(40,360),(90,430)],[80,50,6]),([(130,320),(140,390),(196,450)],[80,50,6])): i.add(f(tube(p,w)),c,[f(l) for l in across(p,[.5],130)],group='violet')
        i.add(f(S([(4,130,1),(130,140),(252,300,1),(180,352),(80,330),(20,240)])),['violet','purple','indigo'],[f(L((110,120),(120,200))),f(L((10,260),(80,240))),f(L((130,360),(136,300)))],group='violet')
        i.add(f(S([(38,170,1),(140,186),(224,298,1),(150,318),(76,290),(46,236)])),['straw','gold','amber'],[f(L((80,160),(90,320))),f(L((170,180),(180,330)))],group='gold')
        i.add(f(circ(134,250,42)),'ruby',group='ruby'); i.mark(f(tube([(134,212),(134,250),(134,288)],[3,22,3]))); i.add(f(circ(116,234,10)),'cream',group='ruby')
    return i
def talisman():
    i=Icon(focus=(256,300)); 
    i.put(chain([(256,150),(150,110),(70,30)],80,('gold','amber')),160,86,220); i.put(chain([(256,150),(362,110),(442,30)],80,('gold','amber')),352,86,220)
    for t in range(0,360,45): i.add(tilt(Polygon([(222,170),(256,70),(290,170)]),t,(256,310)),['gold','amber'][t//45%2],group='gold')
    i.add(circ(256,310,170),['lilac','violet','purple','indigo'],rays(256,310,range(22,382,45)),group='purple'); i.add(circ(256,130,30),'cream',group='gold')
    i.put(eye(('gold','flame'),'slit',('ruby','wine'),'cream'),256,310,290); return i
def halfheart():
    i=Icon(focus=(150,140)); h=P("M256 480C150 394 34 300 34 180C34 96 96 40 164 40C212 40 242 72 256 112C270 72 300 40 348 40C416 40 478 96 478 180C478 300 362 394 256 480Z"); z=[(256,-10),(256,112),(290,170),(230,230),(284,290),(236,350),(270,400),(256,520)]
    a=Polygon([(-20,-20)]+z+[(-20,540)]); b=Polygon([(540,-20)]+z+[(540,540)])
    for p,w in(([(400,90),(470,40),(450,-30)],[70,50,6]),([(330,70),(380,10),(350,-50)],[60,40,6]),([(450,190),(512,150),(520,70)],[60,40,6])): i.add(tube(p,w),['lime','leaf'],across(p,[.5],100),group='leaf')
    i.add(h.intersection(a),['pink','rose','ruby','ruby','wine'],[line((20,230),(130,250),(256,250)),line((150,30),(140,250),(200,470))],group='ruby'); i.add(h.intersection(b),['lime','leaf','emerald','petrol','petrol'],[line((492,230),(382,250),(240,250)),line((360,30),(372,250),(310,470))],group='emerald')
    i.add(S([(86,184),(104,116),(164,88),(182,112),(134,142),(116,200)]),'cream',group='ruby')
    for x,y,r in((272,142,10),(258,202,-14),(258,262,12),(260,322,-12),(254,378,8)): i.add(tilt(box(x-46,y-10,x+46,y+10),r,(x,y)),'cream',group='cream')
    return i
def fingerdeath():
    i=Icon(focus=(430,130)); T=lambda g:AF.rotate(g,-34,origin=(256,256)); bn='cream'
    i.add(T(S([(-50,150,1),(60,170),(120,190,1),(128,340,1),(50,360),(-60,400,1),(-30,330,1),(-80,280,1),(-30,230,1)])),['lilac','violet','purple','indigo'],[T(line((-70,260),(40,262),(130,260))),T(L((40,150),(44,380)))],group='purple')
    i.add(T(tube([(116,186),(124,266),(118,346)],36)),['gold','amber'],[T(L((90,266),(150,266)))],group='gold')
    def bones(pts,w,c='cream'):
        for p,q in zip(pts,pts[1:]): i.add(T(unary_union([cap(*p,*q,w*.7),circ(*p,w*.52),circ(*q,w*.52)]).buffer(6).buffer(-6)),c,group='cream')
    i.add(T(S([(140,216),(230,190),(290,200),(296,300),(240,330),(140,316)])),['cream','straw','bone'],[T(bow((130,250),(300,236))),T(bow((130,286),(300,276)))],group='cream')
    bones([(284,214),(372,206),(450,204),(516,206)],50); bones([(210,206),(270,150),(336,140)],44)
    for y,w in((254,44),(292,42),(326,38)): bones([(286,y),(344,y+8),(300,y+22)],w,'bone')
    i.add(T(star(560,206,150,64,6,0)),['straw','lime','lime','leaf'],[T(l) for l in rays(560,206,range(30,390,60))],group='lime'); i.add(T(circ(560,206,38)),'cream',group='cream')
    for y,x in((90,470),(320,470)): i.add(T(tube([(x,y),(x+50,y+(30 if y<200 else -30)),(x+110,y+(-10 if y<200 else 10))],[6,34,6])),'leaf',group='lime')
    return i
def coffin_():
    """gentle repose: somebody at rest, fresh as on the first day"""
    i=Icon(focus=(200,120)); T=lambda g:AF.rotate(g,18,origin=(256,256)); K=Polygon([(196,-6),(316,-6),(404,130),(338,518),(174,518),(108,130)])
    i.add(T(K),['wood','brown','brown','cocoa','umber'],[T(L(a,b)) for a,b in(((196,-6),(226,40)),((316,-6),(286,40)),((404,130),(350,136)),((108,130),(162,136)),((338,518),(300,470)),((174,518),(212,470)))],group='brown')
    I=K.buffer(-38,join_style=2); i.add(T(I),['rose','ruby','wine'],[T(L((90,130),(420,130))),T(L((90,300),(420,300)))],group='ruby')
    i.add(T(circ(256,104,66,60)),['cream','straw'],[T(L((256,30),(256,180)))],group='cream')
    i.add(T(S([(256,170),(320,190),(334,260),(300,470,1),(212,470,1),(178,260),(192,190)])),['ice','sky','azure','sky'],[T(line((170,350),(256,360),(340,350))),T(L((256,350),(256,480)))],group='sky')
    i.add(T(circ(256,112,46,56)),'peach',group='peach'); i.add(T(circ(256,104,50,58).difference(circ(256,130,40,50))),'leather',group='leather')
    for x in(236,276): i.mark(T(tube([(x-9,114),(x,120),(x+9,114)],[6,10,6])))
    i.mark(T(tube([(246,142),(256,145),(266,142)],[6,9,6])))
    i.add(T(tube([(196,210),(210,290),(270,278)],[40,40,30])),'sky',group='sky'); i.add(T(tube([(316,210),(302,290),(242,278)],[40,40,30])),'azure',group='sky'); i.add(T(circ(256,280,24)),'peach',group='peach')
    i.add(T(tube([(256,300),(260,350)],14)),'emerald',group='emerald'); 
    for t in range(0,360,72): i.add(T(tilt(circ(256,212,17,26),t,(256,238))),'cream',group='cream')
    i.add(T(circ(256,238,13)),'gold',group='gold'); i.put(spark(),420,410,150,8); i.put(spark(),76,300,100,-8,cuts=False); return i
def brokenheart():
    i=Icon(focus=(130,140)); h=P("M256 480C150 394 34 300 34 180C34 96 96 40 164 40C212 40 242 72 256 112C270 72 300 40 348 40C416 40 478 96 478 180C478 300 362 394 256 480Z"); z=[(256,-10),(256,112),(300,190),(216,250),(286,320),(230,390),(256,520)]
    A1=lambda g:AF.translate(AF.rotate(g,-9,origin=(256,480)),-18,0); B1=lambda g:AF.translate(AF.rotate(g,9,origin=(256,480)),18,0)
    i.add(Polygon([(230,-20),(330,-20),(300,90),(350,180),(270,250),(330,320),(262,390),(262,540),(216,400),(250,330),(180,250),(250,170)]),['lilac','violet','purple','indigo'],[L((200,110),(330,90)),L((180,200),(350,190)),L((180,330),(340,310)),L((200,420),(300,420))],group='violet')
    i.add(A1(h.intersection(Polygon([(-20,-20)]+z+[(-20,540)]))),['pink','rose','ruby','ruby','wine'],[A1(line((20,220),(130,240),(300,190))),A1(line((60,330),(150,330),(240,300)))],group='ruby')
    i.add(B1(h.intersection(Polygon([(540,-20)]+z+[(540,540)]))),['rose','ruby','ruby','wine'],[B1(line((492,220),(382,240),(216,250))),B1(line((380,20),(370,240),(330,440)))],group='ruby')
    i.add(A1(S([(86,184),(104,116),(164,88),(182,112),(134,142),(116,200)])),'cream',group='ruby')
    for x,y,s in((390,440,90),(120,430,70)): i.put(drop(('cream','rose','ruby','wine')),x,y,s,cuts=False)
    return i
def magicjar():
    i=Icon(focus=(256,280)); B=S([(180,140,1),(332,140,1),(420,220),(440,340),(390,450),(340,480,1),(172,480,1),(122,450),(72,340),(92,220)])
    i.add(B,['ice','aqua','sky','azure'],[L((60,250),(120,262)),L((452,250),(392,262)),L((60,400),(150,380)),L((452,400),(362,380)),L((256,430),(256,500))],group='aqua'); I=B.buffer(-32); i.add(I,['violet','purple','indigo','indigo'],rays(256,300,[-150,-100,-40,10,60,120,170]),group='purple')
    G=S([(256,176),(320,204),(340,280),(326,350),(370,390),(330,410),(290,396),(250,430),(220,398),(176,408),(190,360),(170,280),(192,204)]); i.add(G.intersection(I),['cream','ice','aqua','sky'],[line((160,340),(256,350),(350,330)),line((256,340),(240,440)),L((256,160),(256,210))],group='ice')
    for f in(lambda g:g,mirror): i.mark(f(circ(222,262,17,23)))
    i.mark(circ(256,316,15,20)); i.add(tube([(166,140),(346,140)],44),['gold','amber','gold'],[L((226,100),(226,170)),L((286,100),(286,170))],group='gold'); i.add(S([(190,120,1),(210,60),(256,44),(302,60),(322,120,1)]),['rose','ruby'],[L((256,30),(256,130))],group='ruby'); i.add(circ(256,30,28),'gold',group='gold')
    i.add(S([(130,512,1),(150,470),(362,470),(382,512,1)]),['gold','amber','brown'],[L((210,450),(206,520)),L((302,450),(306,520))],group='gold'); return i
def raisedead():
    i=Icon(focus=(260,20)); i.add(Polygon([(170,0),(350,0),(500,430),(20,430)]),['cream','straw','straw','gold','amber'],[L((256,-240),(x,520)) for x in(110,200,312,410)]+[bow((0,230),(512,230),.05)],group='gold')
    i.add(S([(330,430,1),(336,250),(396,196),(466,250),(476,430,1)]),['fog','stone','rock'],[line((320,310),(400,330),(490,300)),L((400,330),(396,440))],group='stone')
    i.put(hand(('peach','peach','tan'),'azure'),220,240,370,8)
    i.add(S([(4,506,1),(30,430),(100,400,1),(150,420),(210,380,1),(256,410),(310,392,1),(380,420),(450,404),(506,506,1)]),['leaf','emerald','brown','umber'],[line((0,460),(130,450),(256,440),(380,460),(512,460)),L((130,390),(120,520)),L((256,390),(256,520)),L((390,390),(400,520))],order=lambda q:q.centroid.y,group='brown'); return i
def enfeeble():
    i=Icon(focus=(190,190)); J=[(306,210),(272,252),(212,372),(362,330),(376,446),(256,340),(304,460),(330,398),(400,480),(170,470),(60,484)]
    i.put(figure(J,tunic=('aqua','teal','petrol'),legs=('copper','brown'),skin=('peach','tan'),hair=('copper','leather')),290,370,430)
    i.add(Polygon([(-10,70),(70,-10),(240,232),(190,290)]),['lilac','violet','purple'],[L((-40,100),(260,280)),L((60,170),(160,90))],group='violet'); i.add(Polygon([(14,46),(46,14),(224,252),(206,272)]),['cream','straw','lime'],[L((60,150),(150,80)),L((130,220),(210,160))],group='lime')
    i.add(star(206,284,104,44,8,-70),['cream','lime','lime','leaf'],rays(206,284,[-70,-20,30,75,120,165,210,250]),group='lime')
    return i
def ankh_():
    i=Icon(focus=(200,120)); T=lambda g:AF.rotate(g,20,origin=(256,256)); g=['cream','straw','gold','gold','amber','amber','brown']
    O=S([(256,-10),(340,40),(350,130),(290,226),(222,226),(162,130),(172,40)]); I=S([(256,46),(300,70),(302,126),(270,180),(242,180),(210,126),(212,70)])
    X=unary_union([O,P("M226 200L286 200L300 226L450 186L450 328L300 288L328 520L184 520L212 288L62 328L62 186L212 226Z")]).difference(I)
    i.add(T(X),g,[T(l) for l in[*[LineString([(256,110),(256+300*math.cos(math.radians(a)),110+300*math.sin(math.radians(a)))]) for a in(-90,-25,30,150,205)],L((140,170),(140,340)),L((372,170),(372,340)),L((190,220),(322,220)),L((190,300),(322,300)),L((180,410),(330,410))]],group='gold')
    for x,y,rx,ry,c in((256,258,24,24,'ruby'),(106,257,13,30,'teal'),(406,257,13,30,'teal'),(256,466,28,16,'teal'),(256,350,14,26,'azure')): i.add(T(circ(x,y,rx,ry)),c)
    return i
G2={'blindfold':blindfold_,'skeletal-hand':chilltouch,'death-zone':deathzone,'backup':clone_,'own-contagion':contagion_,'shambling-zombie':zombie,'evil-eyes':evileyes,'evil-eyes~talisman':talisman,'half-heart':halfheart,'death-note':fingerdeath,
 'coffin':coffin_,'broken-heart':brokenheart,'own-magic-jar':magicjar,'raise-zombie':raisedead,'back-pain':enfeeble,'ankh':ankh_}
# ------------------------------------------------------------------ life, bodies
def balance():
    i=Icon(focus=(200,110)); g=['straw','gold','amber','brown']
    i.add(S([(130,506,1),(150,470),(220,450),(292,450),(362,470),(382,506,1)]),g[1:],[L((210,440),(200,520)),L((302,440),(312,520))],group='gold')
    p=[(256,460),(256,300),(256,60)]; i.add(tube(p,[60,34,40]),g,across(p,[.3,.6],90),group='gold')
    for x,y in((92,170),(420,120)):
        for d in(-76,76): i.add(tube([(x,y-20),(x+d,y+190)],13),'amber',group='gold')
    p=[(70,154),(256,116),(442,92)]; i.add(tube(p,[30,48,30]),g[:3],across(p,[.25,.75],80),group='gold'); i.add(circ(256,66,42),'ruby',group='ruby'); i.add(circ(244,54,13),'cream',group='ruby')
    i.put(heart(),92,288,190); i.put(skull(eyes='lime'),420,232,180)
    for x,y in((92,360),(420,310)): i.add(P(f"M{x-106} {y}L{x+106} {y}Q{x+80} {y+74} {x} {y+74}Q{x-80} {y+74} {x-106} {y}Z"),g[:3],[L((x-30,y-10),(x-30,y+90)),L((x+36,y-10),(x+36,y+90))],group='gold')
    return i
def bandage():
    i=Icon(focus=(200,200)); i.put(hand(('tan','bronze','bronze'),'azure'),250,256,480,10); U=unary_union([p for p,_,_ in i.p]).buffer(7)
    i.add(tube([(300,430),(410,460),(490,410)],[46,50,30]),['cream','fog'],[bow((390,420),(400,500))],group='cream')
    for q,w in(([(90,440),(230,470),(400,440)],54),([(100,390),(230,430),(420,390)],52),([(120,300),(240,360),(410,430)],54),([(420,270),(260,330),(90,440)],54)): i.add(tube(q,w).intersection(U),['cream','cream','fog'],across(q,[.4,.72],90),group='cream')
    for q in([(200,140),(240,126),(300,118)],[(200,190),(240,176),(300,166)]): i.add(tube(q,46).intersection(U).intersection(box(214,60,312,230)),'cream',group='cream')
    i.add(circ(262,366,44,38),'ruby',[],group='ruby'); i.add(circ(252,356,17),'rose',group='ruby'); return i
def speakdead():
    i=Icon(focus=(180,200))
    for p,w,c in(([(210,430),(330,440),(420,390),(400,300),(470,220),(440,110)],[60,84,80,60,44,6],['cream','mint','aqua','teal']),([(230,450),(350,500),(450,470),(500,390)],[50,60,46,6],['mint','teal'])): i.add(tube(p,w),c,across(p,[.3,.5,.7] if len(p)>4 else [.55],130,.12),group='aqua')
    T=lambda g:AF.rotate(g,-10,origin=(200,250))
    i.add(T(S([(100,330,1),(300,330,1),(306,430),(270,490),(200,506),(130,490),(94,430)])),['emerald','petrol'],[],group='emerald')
    i.add(T(P("M92 400L122 400L128 440L272 440L278 400L308 400L296 484Q256 516 200 516Q144 516 104 484Z")),['cream','bone','cream'],[T(L((x,430),(x,530))) for x in(156,200,244)],group='cream')
    q=skull(eyes='lime',jaw=False); i.put(q,190,196,384,-10)
    for x in(128,170,212,254): i.add(T(P(f"M{x} 356L{x+38} 356L{x+34} 402L{x+4} 402Z")),'cream',group='cream')
    return i
def sunrise_():
    i=Icon(focus=(256,300)); c=(256,330); H=box(-50,-50,562,350)
    i.add(circ(*c,250,300).intersection(H),['straw','gold','amber','straw','gold','amber','flame'],rays(*c,range(-168,0,24)),group='amber'); i.add(circ(*c,150).intersection(H),['cream','straw','gold'],rays(*c,[-150,-120,-60,-30]),group='gold')
    i.add(S([(6,360,1),(110,318),(200,346),(256,336),(312,346),(402,318),(506,360,1),(470,430),(380,492),(256,506),(132,492),(42,430)]),['aqua','teal','azure','cobalt'],[line((0,400),(130,380),(256,400),(382,380),(512,400)),line((30,450),(256,452),(482,450)),L((190,340),(170,520)),L((322,340),(342,520))],group='azure')
    a=Part(); a.add(S([(212,190),(256,176),(300,190),(312,300),(350,470,1),(256,490),(162,470,1),(200,300)]),['cream','ice','sky'],[line((230,180),(236,320),(210,500)),line((282,180),(276,320),(302,500))],group='ice')
    for f in(lambda g:g,mirror): a.add(f(tube([(216,206),(150,150),(124,60)],[56,52,40])),['ice','sky'],[f(bow((120,110),(180,170)))],group='ice'); a.add(f(circ(120,40,24)),'tan',group='tan')
    a.add(circ(256,120,50,58),'tan',group='tan'); a.add(circ(256,110,56,62).difference(circ(256,138,42,50)),'cocoa'); [a.mark(circ(x,126,7,9)) for x in(240,272)]
    i.put(a,256,260,330); return i
def vampire():
    i=Icon(focus=(220,150))
    for f in(lambda g:g,mirror): i.add(f(S([(256,506,1),(110,506,1),(6,440),(20,300),(4,190,1),(90,270),(170,390)])),['rose','ruby','wine'],[f(line((0,330),(90,380),(200,520))),f(L((60,230),(80,380)))],group='ruby')
    i.add(S([(256,8),(360,30),(404,130),(400,250),(256,290),(112,250),(108,130),(152,30)]),['lilac','violet','indigo','purple'],[L((256,0),(256,120)),line((180,0),(150,120),(100,200)),line((332,0),(362,120),(412,200))],group='purple')
    for f in(lambda g:g,mirror): i.add(f(Polygon([(130,300),(60,150),(150,200)])),'fog',group='ice')
    i.add(S([(256,150,1),(200,96),(146,120),(126,210),(140,320),(190,420),(256,474),(322,420),(372,320),(386,210),(366,120),(312,96)]),['cream','ice','fog','steel'],[line((256,140),(250,190),(256,250)),line((110,290),(180,310),(216,360)),line((402,290),(332,310),(296,360)),L((256,430),(256,490))],group='ice')
    for f in(lambda g:g,mirror): i.add(f(P("M152 218L236 256Q200 292 160 262Z").buffer(4)),'gold',group='gold'); i.mark(f(circ(204,254,12))); i.mark(f(Polygon([(138,186),(236,234),(240,250),(146,212)])))
    i.mark(tube([(238,318),(256,326),(274,318)],[8,12,8]))
    i.add(S([(174,350,1),(256,366),(338,350,1),(310,410),(256,424),(202,410)]),'wine',group='ruby')
    for x in(204,308): i.add(Polygon([(x-18,362),(x+18,364),(x,424)]),'cream',group='cream')
    i.add(circ(308,446,15,20),'ruby',group='ruby'); i.add(circ(204,440,11,14),'ruby',group='ruby'); i.add(S([(190,470,1),(256,496),(322,470,1),(310,512,1),(202,512,1)]),'gold'); return i
def alterself():
    i=Icon(focus=(180,180)); z=[(290,-50),(292,230),(250,290),(290,350),(240,410),(276,560)]; l=Polygon([(-50,-50)]+z+[(-50,560)]); r_=Polygon([(600,-50)]+z+[(600,560)])
    for q in(Polygon([(300,190),(330,150),(400,210),(360,320)]),): i.add(q,'aqua',group='aqua')
    lay(i,trial(hand(('peach','peach','tan'),'ruby'),256,266,480),l); lay(i,trial(hand(('lime','leaf','emerald'),'purple'),256,266,480),r_)
    b=i.bounds(); 
    for x,y,a in((340,74,8),(424,164,22)): i.add(tilt(P(f"M{x-24} {y+4}Q{x-20} {y-50} {x+8} {y-92}Q{x+28} {y-40} {x+24} {y+4}Z"),a,(x,y)),'straw',group='gold')
    for a_,b_,c_ in((398,330,30),(410,390,20)): i.add(Polygon([(a_-24,b_-20),(a_+44,b_-c_),(a_-20,b_+24)]),'straw',group='gold')
    for x,y in((310,330),(340,366),(300,390),(330,420)): i.mark(tube([(x-12,y-6),(x,y+4),(x+12,y-6)],[5,10,5]),'#12603f')
    i.put(spark(('cream','pink','lilac','violet')),84,110,130,8,cuts=False); return i
def pawfront():
    i=Icon(focus=(200,170))
    for p,w in(([(256,480),(60,470),(10,300),(60,150)],[40,64,50,6]),([(256,40),(450,30),(504,200),(460,350)],[6,50,60,6])): i.add(tube(p,w),['mint','leaf','emerald'],across(p,[.3,.5,.7],110),group='leaf')
    i.put(paw(('copper','leather','brown'),'cream'),256,262,420,8)
    for x,y,s_,t in((440,420,120,120),(90,70,110,-50),(390,480,80,160)): i.put(leaf(),x,y,s_,t,cuts=False)
    return i
def broom():
    i=Icon(focus=(180,330)); T=lambda g:AF.rotate(g,44,origin=(256,256)); p=[(256,-70),(262,90),(252,250)]
    i.add(T(tube(p,[34,38,44])),['wood','copper','brown'],[T(l) for l in across(p,[.3,.6],90)],group='wood')
    i.add(T(S([(206,270,1),(306,270,1),(350,380),(372,540,1),(330,520),(306,566,1),(270,530),(240,576,1),(214,530),(170,556,1),(166,510),(138,530,1),(162,380)])),['cream','straw','gold','amber','amber','brown'],[T(l) for l in(line((230,250),(200,400),(176,580)),line((248,250),(236,400),(226,590)),line((266,250),(280,400),(288,590)),line((284,250),(316,400),(340,590)),line((120,420),(256,440),(400,420)))],group='gold')
    i.add(T(S([(212,226,1),(300,226,1),(318,306,1),(194,306,1)])),['rose','ruby','wine'],[T(L((180,264),(330,264)))],group='ruby')
    for p in([(330,420),(420,380),(500,250)],[(190,60),(90,110),(40,230)]): i.add(tube(p,[6,44,6]),['lilac','violet'],across(p,[.5],80),group='violet')
    i.put(spark(),130,120,150,8); i.put(spark(('cream','aqua','sky','azure')),410,440,130,-8,cuts=False); return i
def treeface():
    i=Icon(focus=(230,240)); 
    for p,w in(([(150,330),(60,280),(30,190)],[60,44,8]),([(362,330),(450,280),(484,190)],[60,44,8]),([(170,460),(90,490),(20,506)],[70,40,8]),([(342,460),(420,490),(492,506)],[70,40,8])): i.add(tube(p,w),['wood','brown'],across(p,[.5],90),group='brown')
    i.add(S([(150,150),(256,130),(362,150),(372,260),(366,380),(390,506,1),(300,484),(256,506,1),(212,484),(122,506,1),(146,380),(140,260)]),['wood','copper','wood','brown','brown','cocoa'],[line((256,120),(246,220),(256,300)),line((120,300),(190,316),(206,360)),line((392,300),(322,316),(306,360)),line((130,400),(196,416),(190,520)),line((382,400),(316,416),(322,520)),L((256,440),(256,520))],group='brown')
    g=unary_union([circ(256,84,90),circ(140,110,84),circ(372,110,84),circ(70,170,52),circ(442,170,52)]).buffer(8).buffer(-8); i.add(g,['lime','leaf','leaf','emerald','moss'],[line((200,0),(190,100),(200,200)),line((312,0),(322,100),(312,200)),line((60,60),(100,140),(90,240)),line((452,60),(412,140),(422,240))],group='leaf')
    for f in(lambda g:g,mirror): i.add(f(P("M156 262Q200 210 240 268Q200 300 156 262Z").buffer(8)),'gold',group='gold'); i.mark(f(circ(204,264,15))); i.add(f(S([(142,226),(190,206),(244,244,1),(190,232),(146,250)])),'umber',group='brown')
    i.add(S([(240,290,1),(272,290,1),(290,346),(256,362),(222,346)]),'copper',group='brown'); i.add(S([(176,386,1),(256,400),(336,386,1),(300,440),(256,452),(212,440)]),'night',group='night'); i.add(S([(206,398,1),(256,406),(306,398,1),(290,414),(222,414)]),'straw',group='gold'); return i
def barkskin_():
    i=Icon(focus=(200,140))
    for x,y,s_,r_ in((110,350,170,-60),(410,380,170,60),(90,230,120,-30),(424,250,110,34)): i.put(leaf(),x,y,s_,r_)
    p=[(256,260),(262,400),(250,512)]; i.add(tube(p,[170,190,150]),['wood','copper','brown','brown','cocoa'],[line((200,240),(230,330),(200,420),(220,530)),line((310,240),(280,340),(310,420),(290,530)),line((140,340),(230,330),(280,340),(370,320)),line((150,430),(200,420),(310,420),(370,440))],group='brown')
    i.put(fist(('wood','brown'),None),256,170,330,0,col={'wood':'copper'})
    for q in([(176,70),(186,100),(178,130)],[(236,60),(246,90),(240,120)],[(300,64),(292,94),(300,124)],[(350,90),(344,116),(352,140)],[(200,250),(230,256),(262,250)],[(160,300),(176,330),(166,360)],[(330,360),(344,390),(334,420)],[(240,440),(256,466),(248,490)]): i.mark(tube(q,[5,13,5]),'#3b1c10')
    i.put(leaf(('cream','lime','leaf','emerald')),372,34,120,30,cuts=False); return i
def blink_():
    i=Icon(focus=(256,250)); i.add(star(256,256,256,96,8,-90),['cream','straw','gold','gold','amber'],rays(256,256,range(-90,270,45)),group='gold')
    f=lambda c:trial(c,256,262,430); l=Polygon([(-50,-50),(230,-50),(290,150),(220,260),(280,380),(230,560),(-50,560)]); r_=box(-60,-60,600,600).difference(l)
    q=figure('leap',tunic=('ruby','rose','wine'),legs=('azure','cobalt'),skin=('bronze','cocoa'),hair=('cocoa','umber'),belt='gold')
    lay(i,f(ghost(q,['lilac','violet','violet','purple'])),l); return lay(i,f(q),r_)
def bigwave():
    i=Icon(focus=(230,110))
    i.add(S([(250,170),(400,130),(470,220),(440,440,1),(240,440,1)]),['petrol','cobalt'],[line((230,300),(340,290),(480,330))],group='petrol')
    i.add(S([(6,506,1),(16,380),(70,220),(180,84),(320,36),(440,70),(500,170),(480,280,1),(446,206),(380,170),(310,190),(280,270),(310,360),(400,420),(506,424,1),(506,506,1)]),['aqua','sky','teal','azure','azure','cobalt'],[line((90,520),(100,350),(190,190),(320,110),(430,110),(510,190)),line((190,520),(180,380),(230,240),(320,160),(400,160)),line((310,520),(250,420),(240,300),(290,200)),line((420,520),(330,470),(260,380)),line((0,330),(110,330),(240,300)),line((180,80),(210,210),(300,200))],group='azure')
    F=unary_union([circ(x,y,r) for x,y,r in((210,76,34),(270,46,38),(340,40,40),(410,62,42),(464,110,42),(494,170,36),(488,226,30),(470,274,24),(430,140,24))]).buffer(6).buffer(-6); i.add(F,['cream','ice','cream'],[L((300,0),(310,100)),L((380,0),(376,110)),L((420,110),(520,80)),L((440,190),(540,190))],group='cream')
    i.add(S([(280,512,1),(330,440),(390,460),(430,410),(480,430),(512,400,1),(512,512,1)]),['cream','ice'],[L((380,440),(376,520)),L((440,400),(446,520))],group='cream')
    for x,y,r in((150,66,17),(100,130,13)): i.add(circ(x,y,r),'ice',group='cream')
    return i
G3={'life-in-the-balance':balance,'hand-bandage':bandage,'skull-mask':speakdead,'sunrise':sunrise_,'vampire-dracula':vampire,'body-swapping':alterself,'paw-front':pawfront,'magic-broom':broom,'tree-face':treeface,'birch-trees':barkskin_,'own-blink':blink_,'big-wave':bigwave}
# ------------------------------------------------------------------ weather, body, craft
def suncloud():
    i=Icon(focus=(150,120)); i.put(sun(),160,150,310); i.put(bolt(),300,410,230,6)
    for x,y in((150,400),(214,460),(400,390),(440,460)): i.put(drop(),x,y,96,14,cuts=False)
    i.put(cloud(('cream','fog','steel','slate')),290,250,420); return i
def drops_(c=('cream','aqua','sky','azure','cobalt'),d=('cream','sky','azure','cobalt')):
    i=Icon(focus=(200,260)); i.put(drop((c[0],c[1],c[3],c[4])),110,170,250,-8); i.put(drop((c[0],c[2],c[3],c[4])),420,150,230,8); i.put(drop(d),262,300,400)
    for x,y,r in((60,380,20),(450,340,24),(420,430,15)): i.add(circ(x,y,r),c[2],group=c[2])
    return i
def oil(): return drops_(('cream','straw','gold','amber','brown'),('cream','straw','gold','amber'))
def darkvision():
    i=Icon(focus=(256,250)); i.put(eye(lid=('lilac','violet','purple'),white='straw'),256,256,490); i.marks=[]; i.add(circ(256,256,112),['violet','purple','indigo'],rays(256,256,[-60,0,60,120,180,240]),group='purple'); i.add(circ(256,256,84),'night',group='night')
    i.add(circ(244,256,66).difference(circ(276,238,54)),['cream','straw'],[],group='cream'); i.add(star(286,238,30,11,4),'gold',group='cream')
    for a in(-46,0,46): i.add(tilt(P("M242 74Q256 40 256 0Q270 40 270 74Z").buffer(5),a,(256,330)),'lilac',group='violet')
    return i
def disint():
    i=Icon(focus=(330,190)); z=[(236,-50),(236,60),(290,60),(290,120),(250,120),(250,190),(310,190),(310,250),(262,250),(262,320),(330,320),(330,390),(280,390),(280,560)]; l=Polygon([(-60,-50)]+z+[(-60,560)])
    lay(i,trial(bust(('peach','tan'),('umber','brown'),('azure','sky','cobalt')),210,270,440),l)
    i.add(tube([(512,30),(330,176)],[70,40]),['lime','leaf'],[L((400,60),(450,130)),L((460,10),(510,90))],group='lime')
    r_=random.Random(4)
    for x,y,q,c in((340,96,30,'umber'),(336,226,28,'peach'),(372,290,30,'tan'),(364,360,34,'sky'),(330,440,34,'azure'),(392,424,30,'azure'),(420,236,26,'lime'),(430,330,28,'leaf'),(398,150,0,'lime'),(450,410,24,'leaf'),(394,490,24,'emerald'),(476,270,20,'emerald'),(484,360,20,'emerald'),(452,476,20,'emerald'),(500,440,16,'moss')):
        if q: i.add(tilt(box(x-q,y-q,x+q,y+q),r_.uniform(-30,30),(x,y)),c,group='azure' if c in('sky','azure') else 'leaf' if c in('lime','leaf','emerald','moss') else 'tan')
    i.put(spark(('cream','lime','cream','lime')),322,180,150,20,cuts=False); return i
def sprout_():
    i=Icon(focus=(230,120)); p=[(256,440),(246,330),(262,230)]; 
    i.add(S([(40,480),(110,410),(200,386),(256,376),(312,386),(402,410),(472,480),(400,506),(112,506)]),['copper','brown','umber','cocoa'],[line((40,460),(256,436),(472,460)),L((180,380),(170,520)),L((332,380),(342,520))],group='brown'); i.add(tube(p,[34,32,28]),['leaf','emerald'],across(p,[.5],70),group='leaf')
    i.put(leaf(),134,190,290,-62); i.put(leaf(('leaf','emerald','emerald','moss')),384,200,280,62,flip=True); i.put(leaf(('cream','lime','leaf','emerald')),260,130,240,4)
    i.put(spark(),80,66,110,8,cuts=False); i.put(spark(('cream','pink','cream','pink')),438,70,120,-8,cuts=False); return i
def armpart(c=('peach','peach','tan','bronze'),band=('gold','amber')):
    a=Part(); a.add(S([(6,512,1),(4,350),(60,276),(130,266),(190,214),(262,212),(312,262),(326,310,1),(318,240),(312,150),(420,150),(462,250),(466,350),(420,430),(320,450),(230,440),(180,512,1)]),list(c),[line((150,250),(170,340),(120,440),(100,520)),line((170,340),(260,360),(326,310)),line((326,310),(380,330),(480,310)),line((260,360),(310,400),(320,470))],group=c[1])
    a.add(S([(300,128,1),(430,128,1),(446,190,1),(306,190,1)]),list(band),[L((366,110),(372,200))],group='gold'); return a.put(fist((c[0],c[2]),None),366,64,170)
def strong_():
    """bull's strength: a snorting bull with the spell's light between its horns"""
    i=Icon(focus=(220,150)); f=lambda k,g:mirror(g) if k else g
    i.put(star5(),256,74,150)
    for k in(0,1):
        p=[(180,190),(80,190),(26,120),(50,16)]; i.add(f(k,tube(p,[76,78,52,6])),['bone','cream','straw'] if not k else ['straw','cream','gold'],[f(k,l) for l in across(p,[.3,.6],110)],group='cream')
        i.add(f(k,S([(150,214,1),(90,216),(36,262),(90,290),(160,270,1)])),['copper','leather'][k],group='leather')
    i.add(S([(256,134),(350,150),(382,220),(356,320),(338,420),(256,440),(174,420),(156,320),(130,220),(162,150)]),['copper','copper','leather','brown'],[line((256,120),(250,200),(256,350)),line((110,310),(190,300),(256,350)),line((402,310),(322,300),(256,350))],group='leather')
    i.add(S([(256,150),(296,190),(256,262),(216,190)]),['straw'],group='cream')
    i.add(S([(256,344),(336,356),(364,420),(330,484),(256,500),(182,484),(148,420),(176,356)]),['peach','peach','tan'],[L((256,440),(256,520))],group='tan')
    for k in(0,1):
        i.add(f(k,S([(156,234,1),(218,262,1),(200,286),(168,274)])),'gold',group='cream'); i.mark(f(k,circ(194,264,9))); i.mark(f(k,S([(196,404),(226,416),(222,440),(194,432)])))
    g=circ(256,462,46).difference(circ(256,458,26)).intersection(box(200,440,312,520)); i.add(g,['gold'],group='gold')
    return i
def giantflask(liq,arm,cork='wood',band=('gold','amber'),extra=None):
    i=Icon(focus=(190,220)); i.put(potion((liq[0],liq[1],liq[1],liq[2]),cork=cork),256,256,490); i.p=[(p,liq[2] if c=='navy' else c,liq[1] if g=='navy' else g) for p,c,g in i.p]
    I=circ(256,331,146); q=trial(armpart(arm,band),256,338,230,cuts=False); lay(i,q,I)
    if extra: extra(i)
    return i
def gf(*a,**k): return lambda:giantflask(*a,**k)
def shrink():
    i=Icon(focus=(190,220)); i.put(potion(('lilac','violet','purple','indigo')),256,256,490); q=trial(figure('cast',tunic=('gold','amber','copper'),legs=('ruby','wine')),256,336,226,cuts=False); return lay(i,q,circ(256,331,146))
def resize_():
    i=Icon(focus=(330,110)); i.put(figure('strike',tunic=('gold','amber','flame'),legs=('ruby','wine'),skin=('peach','tan'),hair=('copper','leather')),310,256,500)
    i.put(figure('strike',tunic=('sky','azure','cobalt'),legs=('violet','purple'),skin=('peach','tan'),hair=('copper','leather')),76,420,170,cuts=False)
    i.put(spark(),84,270,110,cuts=False); return i
def spectre_():
    """a see-through soul that drifts by, one arm reaching out"""
    i=Icon(focus=(330,130)); v=['cream','ice','ice','lilac','lilac','violet','purple']
    for p,w in(([(300,250),(190,220),(90,250),(40,200)],[84,64,46,14]),([(380,250),(450,300),(480,370),(450,430)],[80,64,46,14])): i.add(tube(p,w),['ice','lilac','violet'],across(p,[.3,.65],120),group='lilac')
    i.add(S([(330,10),(410,40),(440,130),(420,220),(420,320),(360,400),(270,440),(170,440),(100,500,1),(120,430),(20,470,1),(70,390),(4,380,1),(110,330),(200,270),(240,190),(232,90),(270,30)]),v,[line((220,190),(330,240),(440,210)),line((330,240),(290,340),(180,460)),line((180,270),(290,340),(440,330)),line((60,360),(150,370),(230,450))],group='lilac')
    for x,a in((292,8),(374,-8)): i.add(tilt(circ(x,110,28,38),a,(x,110)),'night',group='night'); i.add(circ(x+2,116,12),'aqua',group='aqua')
    i.add(circ(336,184,20,28),'night',group='night'); i.put(spark(),110,120,130,10,cuts=False); i.put(spark(('cream','aqua','cream','aqua')),470,470,90,cuts=False); return i
def etheroil():
    i=Icon(focus=(190,220)); i.put(potion(('sky','azure','cobalt','cobalt')),256,256,490); q=spectre_(); return lay(i,q,circ(256,331,146),256,332,246)
def run_():
    i=Icon(focus=(320,120))
    for p,w in(([(170,130),(70,120),(-60,150)],[50,44,6]),([(150,210),(40,220),(-90,200)],[50,40,6]),([(170,300),(60,300),(-40,290)],[50,40,6])): i.add(tube(p,w),['cream','aqua','sky'],across(p,[.35,.65],80),group='aqua')
    i.put(figure('run',tunic=('leaf','emerald','moss'),legs=('copper','leather'),skin=('bronze','cocoa'),hair=('cocoa','umber'),cloak=None,boots='gold'),280,256,480)
    i.put(wing(),6,390,130,-10,cuts=False); i.put(wing(),300,470,130,-20,cuts=False); return i
def manual():
    i=Icon(focus=(180,140)); i.put(tome(('leaf','emerald','moss')),256,256,470); i.put(wing(),214,220,190,10,cuts=False); i.put(boot(),290,260,210,-6); return i
def craft():
    i=Icon(focus=(190,250)); 
    i.add(S([(20,280,1),(120,276,1),(130,256,1),(430,256,1),(500,300,1),(400,344),(344,372),(330,430),(400,470,1),(404,506,1),(110,506,1),(114,470,1),(186,430),(180,376),(120,350),(60,330)]),['cream','ice','steel','slate','storm','storm'],[line((10,306),(200,310),(500,306)),line((150,390),(256,376),(370,390)),line((100,450),(256,440),(410,450)),L((230,240),(236,520))],group='steel')
    i.add(S([(120,226,1),(350,226,1),(396,244),(350,262,1),(120,262,1)]),['cream','gold','flame'],[L((200,200),(200,280)),L((290,200),(290,280))],group='amber')
    i.put(star5_(),206,214,150); i.put(hammer(),330,120,330,-52); 
    for x,y,s_ in((60,150,110),(120,60,80)): i.put(spark(('cream','lilac','violet','purple')),x,y,s_,8,cuts=False)
    for x,y,t in((70,220,-60),(100,190,-40)): pass
    return i
def star5_(): a=Part(); return a.add(star(0,0,100,38,7,-90),['cream','straw','gold','amber'],rays(0,0,range(-65,295,51)),group='gold')
def fearwand():
    i=Icon(focus=(350,130)); p=[(30,490),(180,350),(300,220)]
    i.add(tube(p,[56,46,40]),['violet','purple','wood','brown'],across(p,[.2,.4,.6,.8],90),group='purple')
    for q in([(320,230),(250,150),(260,40)],[(330,240),(440,280),(500,240)],[(310,180),(300,90),(350,10)],[(360,220),(470,190),(506,90)]): i.add(tube(q,[70,50,6]),['lilac','violet','purple'],across(q,[.5],100),group='violet')
    i.put(skull(eyes='ruby'),360,148,230,20); i.add(circ(36,484,32),'gold'); return i
G4={'sun-cloud':suncloud,'droplets':drops_,'droplets~oil':oil,'night-vision':darkvision,'own-disintegrate':disint,'sprout':sprout_,'strong':strong_,
 'strong~giant':gf(('rose','ruby','wine'),('gold','gold','amber','amber'),band=('azure','cobalt')),'strong~hill':gf(('lime','emerald','moss'),('tan','tan','peach','tan')),'strong~stone':gf(('copper','leather','brown'),('stone','stone','rock','rock'),'stone'),
 'strong~frost':gf(('azure','cobalt','navy'),('ice','ice','cream','ice'),'ice',('cream','ice')),'strong~fire':gf(('ruby','wine','umber'),('flame','flame','amber','flame'),'umber',('storm','slate')),
 'strong~cloud':gf(('violet','purple','indigo'),('cream','pink','cream','pink'),'fog'),'strong~storm':gf(('petrol','cobalt','night'),('aqua','aqua','cream','aqua'),'storm',extra=lambda i:i.put(bolt(),340,400,120,10,cuts=False)),
 'resize':resize_,'resize~potion':shrink,'spectre':spectre_,'spectre~oil':etheroil,'run':run_,'run~manual':manual,'crafting':craft,'terror~wand':fearwand}
ICONS={**G1,**G2,**G3,**G4}
USE={'gear.mirror-steel':'mirror-mirror~steel','item.mirror-of-life-trapping':'mirror-mirror~trap','spell.minor-illusion':'mirror-mirror~illusion','spell.mirror-image':'mirror-mirror~image',
 'item.wand-of-fear':'terror~wand','gear.horse-draft':'horse-head~draft','gear.pony':'horse-head~pony','item.figurine-of-wondrous-power-obsidian-steed':'horse-head~obsidian','spell.phantom-steed':'horse-head~phantom',
 'item.pipes-of-haunting':'haunting~pipes','item.talisman-of-ultimate-evil':'evil-eyes~talisman','item.oil-of-slipperiness':'droplets~oil','item.potion-of-giant-strength':'strong~giant',
 **{f'item.potion-of-giant-strength-{g}':f'strong~{g}' for g in('hill','stone','frost','fire','cloud','storm')},'item.potion-of-diminution':'resize~potion','item.oil-of-etherealness':'spectre~oil','item.manual-of-quickness-of-action':'run~manual'}
