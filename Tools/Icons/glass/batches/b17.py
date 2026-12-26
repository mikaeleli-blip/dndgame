"""batch 17: the backgrounds"""
from glass import *
from parts import *
def criminal():
    """a hooded face over a drawn dagger"""
    i=Icon(focus=(230,190))
    i.put(hood(cloth=('violet','lilac','violet','purple','indigo')),256,210,430)
    i.put(dagger(),262,372,330,62); return i
def sage():
    """an owl sitting on an open book"""
    i=Icon(focus=(210,150))
    i.put(book(cover=('ruby','wine')),256,412,470)
    i.add(S([(256,60),(340,64),(372,130),(378,230),(340,330),(256,366),(172,330),(134,230),(140,130),(172,64)]),['fur','wood','brown','umber'],[line((120,200),(180,250),(190,350)),line((392,200),(332,250),(322,350)),line((256,40),(256,130))],group='wood')
    i.add(S([(256,206),(322,220),(332,290),(256,352),(180,290),(190,220)]),['cream','straw','bone','fur'],[line((170,262),(256,284),(342,262)),line((256,190),(256,360))],group='cream')
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(Polygon([(146,110),(134,18),(214,66)])),'brown',group='wood')
        i.add(f(circ(206,140,54)),['cream','straw'],[f(line((140,150),(206,140),(280,160)))],group='cream')
        i.add(f(circ(210,142,29)),'gold',group='gold'); i.mark(f(circ(212,142,16)))
    i.add(Polygon([(234,160),(278,160),(256,212)]),'amber',group='gold'); return i
def soldier():
    """a plumed helmet before two crossed spears"""
    i=Icon(focus=(200,190))
    for m in(0,1): i.put(spear(haft=('wood','brown')),256,262,560,-42 if m else 42)
    i.put(helmet(),250,250,350); return i
def survivor():
    """one hand reaching out of dark water at sunrise"""
    i=Icon(focus=(256,190))
    i.add(circ(256,250,232).intersection(box(0,0,512,340)),['cream','straw','gold','amber','flame'],rays(256,250,[-165,-140,-115,-90,-65,-40,-15]),group='gold')
    i.put(hand(cuff='azure'),256,216,350,6)
    w=P("M20 330C70 290 110 300 150 336C190 372 220 330 256 318C300 306 330 372 372 344C420 306 450 300 492 334L480 420C420 500 330 510 256 510C180 510 92 500 32 420Z")
    i.add(w,['aqua','sky','teal','azure','cobalt'],[line((10,400),(120,372),(230,410),(350,392),(500,412)),line((60,470),(200,452),(330,474),(470,452)),line((180,350),(190,410)),line((330,350),(320,400))],group='azure'); return i
def grave_keeper():
    """a gravestone, a shovel and a lantern that burns all night"""
    i=Icon(focus=(370,330))
    i.add(P("M20 470C90 420 180 410 256 416C340 408 430 420 492 470L470 506L40 506Z"),['leaf','emerald','moss'],[line((150,400),(140,520)),line((330,400),(350,520))],group='emerald')
    i.add(P("M70 440L70 170C70 20 312 20 312 170L312 440Z"),['fog','stone','stone','rock','storm'],[line((50,250),(180,236),(330,256)),line((190,240),(180,350),(200,460)),line((60,350),(190,340)),line((186,30),(196,130),(190,240)),line((190,330),(330,350))],group='stone')
    i.add(star(190,150,78,22,4),['cream','straw'],[L((190,60),(190,240))],group='cream')
    i.add(cap(452,30,400,330,26),['wood','brown'],[L((380,180),(480,190))],group='wood')
    i.add(cap(420,26,488,38,30),'wood',group='wood')
    # the lantern stands in front
    i.add(circ(362,262,46).difference(circ(362,262,26)).intersection(box(290,200,440,262)),'gold',group='gold')
    i.add(Polygon([(300,300),(362,250),(424,300)]),['gold','amber'],[L((362,230),(362,310))],group='gold')
    i.add(box(310,300,414,440),['cream','straw','gold','amber'],[L((362,290),(362,450)),L((300,372),(424,372))],group='gold')
    i.put(flamelet(('flame','straw','cream')),362,376,96,cuts=False)
    i.add(box(296,440,428,474),['amber','brown'],[L((362,430),(362,480))],group='gold'); return i
def runaway_noble():
    """knotted sheets from a tower window, by moonlight"""
    i=Icon(focus=(400,120))
    i.add(circ(256,256,236),['azure','cobalt','cobalt','indigo'],rays(400,120,[40,75,110,150]),group='cobalt')
    i.add(circ(400,104,48),['cream','straw'],[line((330,120),(400,96),(470,112))],group='cream')
    i.add(Polygon([(66,500),(90,170),(296,170),(320,500)]),['fog','stone','stone','rock'],[line((50,410),(190,400),(340,412)),line((80,280),(140,276)),line((246,276),(320,280)),line((190,400),(196,510))],group='stone')
    i.add(Polygon([(60,186),(60,92),(112,92),(112,130),(162,130),(162,92),(224,92),(224,130),(274,130),(274,92),(326,92),(326,186)]),['fog','stone','rock'],[L((193,120),(193,200))],group='stone')
    i.add(P("M140 334L140 270C140 200 246 200 246 270L246 334Z"),['cream','gold','amber'],[L((193,200),(193,340))],group='gold')
    i.add(tube([(200,330),(236,380),(300,392),(352,430),(372,500)],[40,46,46,46,60]),['cream','ruby','cream','ruby','cream'],[LineString([(196,392),(262,340)]),LineString([(276,430),(284,350)]),LineString([(312,440),(362,390)]),LineString([(320,472),(420,456)])],order=lambda q:q.centroid.x+q.centroid.y,group='ruby')
    i.put(crown(),416,272,142,20,cuts=False); return i
def bonesetter():
    """a broken bone, bound up, with a healing leaf"""
    i=Icon(focus=(200,200))
    i.put(leaf(),372,356,250,-38); i.put(leaf(('mint','leaf','emerald','moss')),142,150,230,140)
    b=unary_union([cap(110,402,402,110,74),circ(84,372,52),circ(140,428,52),circ(372,84,52),circ(428,140,52)])
    i.add(b,['cream','bone','straw','bone'],[L((120,320),(200,400)),L((316,120),(392,196))],group='cream')
    w=AF.rotate(box(168,196,344,316),-45,origin=(256,256))
    i.add(w,['cream','rose','cream','ruby','rose'],[AF.rotate(L((x-14,170),(x+18,340)),-45,origin=(256,256)) for x in(204,240,276,312)],order=lambda q:q.centroid.x-q.centroid.y,group='rose')
    return i
def failed_apprentice():
    """a bent wizard's hat that is on fire"""
    i=Icon(focus=(330,110))
    i.put(flame(),330,130,280,18)
    i.add(P("M116 400C140 300 160 220 236 150C276 112 330 112 386 150C420 176 424 214 398 244C382 214 356 206 336 216C360 280 384 340 398 400Z"),['lilac','violet','violet','purple','indigo'],[line((140,300),(240,280),(380,310)),line((200,180),(270,210),(350,216)),line((250,280),(236,350),(250,410)),line((300,110),(310,160),(336,216))],group='violet')
    i.add(S([(124,356),(256,390),(390,356),(404,408),(256,440),(110,408)]),['gold','amber'],[L((206,340),(200,460)),L((312,340),(318,460))],group='gold')
    i.add(S([(20,420),(120,396),(256,424),(392,396),(492,420),(430,478),(256,504),(82,478)]),['lilac','violet','purple','indigo'],[line((150,380),(136,510)),line((256,400),(256,520)),line((362,380),(376,510))],group='violet')
    i.put(star5(('cream','straw','gold')),262,336,84,-8,cuts=False)
    for x,y,s in((70,250,90),(120,130,60),(462,290,70)): i.put(spark(),x,y,s,cuts=False)
    return i
def caravan_guard():
    """a covered wagon with a spear and a shield at its side"""
    i=Icon(focus=(180,150))
    i.put(spear(),424,220,460,14)
    i.add(P("M40 330C30 120 90 60 226 60C360 60 410 120 400 330Z"),['cream','cream','paper','straw','fur'],[line((130,60),(110,200),(130,340)),line((226,40),(222,200),(226,340)),line((322,60),(332,200),(316,340)),line((30,220),(226,200),(410,220))],group='cream')
    i.add(Polygon([(24,320),(420,320),(396,400),(50,400)]),['wood','brown','umber'],[L((150,310),(154,410)),L((300,310),(296,410)),L((10,360),(430,360))],group='wood')
    for x in(122,):
        i.add(circ(x,410,86),['amber','wood','brown'],rays(x,410,range(20,380,60)),group='amber')
        i.add(circ(x,410,56),['gold','amber'],rays(x,410,range(20,380,60)),group='amber'); i.add(circ(x,410,22),'steel',group='amber')
    i.put(round_shield(),338,390,230); return i
def dragons_captive():
    """a dragon's eye under its horned brow, over a broken shackle"""
    i=Icon(focus=(256,230))
    for x,y,h,r in((70,96,150,-40),(150,50,150,-20),(256,34,150,0),(362,50,150,20),(442,96,150,40)):
        i.add(AF.rotate(Polygon([(x-42,y+h*.62),(x+(r*.6),y-h*.45),(x+42,y+h*.62)]),r,origin=(x,y)),['straw','amber'],[AF.rotate(L((x+(r*.6),y-h),(x,y+h)),r,origin=(x,y))],group='amber')
    i.add(P("M8 250C50 130 140 84 256 84C372 84 464 130 504 250C470 350 380 400 256 400C130 400 44 350 8 250Z"),['ruby','ruby','flame','wine','wine'],[line((130,60),(160,140),(96,200)),line((256,70),(256,140)),line((390,60),(352,140),(416,200)),line((100,290),(140,330),(120,420)),line((410,290),(376,330),(396,420)),line((256,330),(256,420))],group='ruby')
    i.put(eye(iris=('lime','leaf'),lid=('wine','umber'),white='straw'),256,238,400)
    for x in(146,366):
        i.add(circ(x,440,74,60).difference(circ(x,440,38,28)),['cream','steel','slate'],rays(x,440,[-60,30,140,230]),group='steel')
    i.add(cap(216,424,244,404,28),'steel',group='steel'); i.add(cap(298,430,272,452,28),'slate',group='steel'); return i
def witchs_child():
    """a cauldron on the fire, and a crow that knows your name"""
    i=Icon(focus=(190,220))
    for x,r,h in((130,-14,150),(256,0,170),(382,14,150)): i.put(flamelet(('ruby','amber','cream')),x,486,h,r,cuts=False)
    i.add(S([(50,300),(110,236),(236,220),(362,236),(422,300),(414,380),(350,440),(236,456),(122,440),(58,380)]),['steel','slate','slate','storm','storm'],[line((40,350),(236,372),(432,350)),line((150,290),(140,380),(170,470)),line((322,290),(332,380),(302,470))],group='slate')
    i.add(circ(236,244,206,50),['steel','slate','storm'],rays(236,244,[20,90,160,200,270,340]),group='slate'); i.add(circ(236,240,164,32),['cream','lime','leaf','emerald'],[line((150,200),(170,290)),line((236,200),(250,290)),line((320,200),(306,290))],group='lime')
    for x,y,r in((130,170,40),(196,104,30),(140,46,22)): i.add(circ(x,y,r),['cream','lime'],[line((x-60,y+4),(x,y-8),(x+60,y+10))],group='lime')
    # the crow: big bill, ragged tail, perched on the rim
    i.add(Polygon([(396,196),(500,300),(466,312),(456,344),(424,322),(372,250)]),['violet','indigo'],[L((380,200),(462,330))],group='violet')
    i.add(P("M262 92C290 52 352 50 378 88C430 120 450 180 424 250C400 280 350 274 326 250C296 220 306 170 290 138Z"),['lilac','violet','purple','indigo'],[line((280,140),(340,130),(400,100)),line((290,210),(360,190),(450,180))],group='violet')
    i.add(P("M340 150C400 140 440 190 440 280C400 280 350 240 340 150Z"),['purple','indigo'],[line((330,220),(390,210),(450,220))],group='violet')
    i.add(P("M286 78C250 80 216 104 206 146C236 130 262 134 292 138Z"),['steel','storm'],[line((200,150),(250,112),(300,108))],group='slate')
    for x in(346,384): i.add(cap(x,254,x-6,292,16),'amber',group='amber')
    i.mark(circ(318,96,15),'#ffc93c'); i.mark(circ(316,96,7)); return i
def tomb_robber():
    """a dead hand still holding the jewel it was buried with: thumb on one side, fingers around the other"""
    i=Icon(focus=(230,170))
    def bone(pts,w,tip=10):
        for k,(a,b) in enumerate(zip(pts,pts[1:])):
            last=k==len(pts)-2
            i.add(tube([a,((a[0]+b[0])/2,(a[1]+b[1])/2),b],[w,w*.8,tip if last else w]),'bone' if k%2 else 'cream',group='cream')
        for q in pts[1:-1]: i.add(circ(*q,w*.62),'straw',group='cream')
    # sleeve, wrist and palm behind the jewel
    i.add(P("M150 330C120 400 170 420 180 470L330 470C340 420 420 390 410 300Z"),['bone','cream','straw','fur'],[line((215,300),(220,400),(226,490)),line((275,300),(272,400),(276,490)),line((340,300),(326,400),(320,490))],group='cream')
    i.add(P("M130 440L200 456L256 438L312 456L380 440L400 512L112 512Z"),['violet','purple','indigo'],[L((200,430),(190,520)),L((312,430),(322,520))],group='violet')
    i.put(gem(('cream','rose','rose','ruby','ruby','wine')),256,206,330)
    # three fingers come round from behind on the right, the thumb closes on the left
    for y,x,t in((292,392,300),(222,436,322),(146,446,330)): bone([(x-30,y+58),(x,y),(t,y-16)],50)
    bone([(168,384),(92,306),(82,214),(196,176)],58,14)
    i.put(spark(),130,70,110,cuts=False); i.put(spark(),404,56,70,cuts=False)
    return i
def pit_fighter():
    """a fist raised over the sand, the chain broken"""
    i=Icon(focus=(256,170))
    i.behind(circ(256,240,228),['straw','gold','amber','flame','flame'],rays(256,240,range(12,372,36)),group='amber')
    i.put(fist(skin=('tan','bronze'),cuff='bronze'),256,196,330)
    i.add(box(160,336,352,424),['cream','steel','steel','slate'],[L((224,320),(224,440)),L((290,320),(290,440))],group='steel')
    i.add(cap(256,420,256,500,74),'bronze',group='tan')
    for x,y,r in((388,410,30),(436,452,-24)): i.add(AF.rotate(circ(x,y,44,29).difference(circ(x,y,22,11)),r,origin=(x,y)),['fog','slate'],rays(x,y,[90,270]),group='steel')
    return i
def disgraced_squire():
    """a cracked shield and his knight's broken sword"""
    i=Icon(focus=(190,150))
    s=Icon(); s.put(shield(rim=('steel','fog','steel','slate'),field=('rose','ruby','ruby','wine','wine')),236,266,460)
    crack=Polygon([(300,20),(250,150),(292,206),(232,300),(270,350),(236,500),(256,500),(298,346),(262,300),(322,204),(280,146),(336,20)])
    for q,c,g in s.p:
        for d in polys(q.difference(crack)): i.p.append((d,c,g))
    h=Part(); h.add(Polygon([(-34,40),(-34,-120),(-6,-86),(10,-138),(34,-104),(34,40)]),['cream','ice','steel','sky'],[L((0,-160),(0,60)),L((-60,-40),(60,-30))],group='ice')
    h.add(S([(-110,36),(0,46),(110,36),(116,66),(0,78),(-116,66)]),['gold','amber'],[L((0,20),(0,90))],group='gold'); h.add(cap(0,78,0,170,32),['ruby','wine'],[L((-40,124),(40,124))],group='ruby'); h.add(circ(0,186,26),'gold',group='gold')
    i.put(h,376,376,320,-34)
    p=Part(); p.add(Polygon([(-32,70),(-10,36),(8,84),(32,50),(32,-80),(0,-140),(-32,-80)]),['cream','ice','sky','azure'],[L((0,-160),(0,110)),L((-50,-20),(50,-10))],group='ice')
    i.put(p,436,84,170,72); return i
ICONS={'background-'+f.__name__.replace('_','-'):f for f in(criminal,sage,soldier,survivor,grave_keeper,runaway_noble,bonesetter,failed_apprentice,caravan_guard,dragons_captive,witchs_child,tomb_robber,pit_fighter,disgraced_squire)}
