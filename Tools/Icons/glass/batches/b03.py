"""batch 03: minds, words, charms, light and fire"""
from glass import *
from parts import *
FACE=(('peach','tan'),('tan','bronze'),('bronze','cocoa'))
def T(g,x,y,s=1,rot=0,flip=False,o=(256,256)):
    g=AF.translate(g,-o[0],-o[1]); g=AF.scale(g,-s if flip else s,s,origin=(0,0)); return AF.translate(AF.rotate(g,rot,origin=(0,0)),x,y)
HEART=P("M256 480C150 394 34 300 34 180C34 96 96 40 164 40C212 40 242 72 256 112C270 72 300 40 348 40C416 40 478 96 478 180C478 300 362 394 256 480Z")
def hrt(x,y,size,rot=0): return T(HEART,x,y,size/444,rot,o=(256,260))
def spiral(x,y,r0,r1,a0,turns,n=None,sy=1):
    n=n or int(turns*8)+1; return [(x+(r0+(r1-r0)*i/(n-1))*math.cos(math.radians(a0+360*turns*i/(n-1))),y+sy*(r0+(r1-r0)*i/(n-1))*math.sin(math.radians(a0+360*turns*i/(n-1)))) for i in range(n)]
def arc(x,y,r,a0,a1,w,tip=6):
    """a crescent sound wave: thick in the middle, thin at both ends"""
    p=[(x+r*math.cos(math.radians(a0+(a1-a0)*i/6)),y+r*math.sin(math.radians(a0+(a1-a0)*i/6))) for i in range(7)]; return tube(p,[tip,w*.6,w*.9,w,w*.9,w*.6,tip])
def tubes(i,p,w,cols,ts=(.25,.5,.75),lw=None,group=None): i.add(tube(p,w),cols,across(p,ts,lw or 2*max(w if isinstance(w,(list,tuple)) else [w]),.1),group=group); return i
def shouter(skin=('peach','peach','tan'),hair=('umber','brown'),cloth='azure',mind=None,brow=True):
    """side view of a head, facing right, mouth wide open"""
    a=Part(); H=S([(150,500,1),(156,420),(104,336),(84,214),(140,92),(256,42),(356,74),(398,150),(402,204),(446,262,1),(408,284,1),(430,312,1),(330,356,1),(404,412,1),(396,452),(330,470),(306,474),(320,512,1)])
    a.add(Polygon([(300,320),(424,300),(424,430),(300,430)]),'wine',group='wine'); a.add(tube([(300,384),(350,380),(396,394)],[30,34,16]),'rose',group='wine')
    a.add(H,list(skin),[line((236,280),(320,296),(420,280)),line((300,490),(262,390),(230,300))],group=skin[0]); a.add(S([(96,512,1),(130,456),(230,480),(340,458),(388,512,1)]),cloth)
    if mind: a.add(S([(116,240),(136,130),(240,74),(340,98),(368,160),(340,220),(260,256),(180,290)]),['cream',mind,'purple'],[line((100,200),(240,170),(400,140)),line((230,60),(240,180),(220,300))],group=mind)
    else: a.add(S([(160,440),(92,340),(74,210),(130,84),(256,28),(368,68),(398,140,1),(330,146),(290,214,1),(262,190),(230,250),(244,300,1),(204,350)]),[hair[1],hair[0],hair[1]],[line((250,20),(200,130),(210,300)),line((70,220),(140,240),(210,340))],group=hair[0])
    a.mark(S([(332,206),(356,190),(382,202),(358,216)])); 
    if brow: a.mark(tube([(322,168),(354,164),(386,184)],[8,12,8]),'#2a1510')
    return a
# ------------------------------------------------------------- group 1
def seeinv():
    """an eye that sees the ghost nobody else sees"""
    i=Icon(focus=(256,250)); i.put(eye(iris=('aqua','teal'),pupil='round',lid=('violet','purple'),white='straw'),256,262,500); i.marks=[]
    i.add(circ(256,256,118),['azure','cobalt','indigo','cobalt'],rays(256,256,[-60,30,130,210]),group='cobalt')
    g=S([(256,154),(300,176),(312,226),(334,300),(330,364,1),(304,340),(282,372,1),(256,346),(230,372,1),(208,340),(182,364,1),(178,300),(200,226),(212,176)])
    i.add(g,['cream','ice','aqua'],[bow((180,262),(332,262),.08)],group='ice')
    for x in(236,276): i.mark(circ(x,214,10,14))
    for a in(-138,-114,-90,-66,-42): 
        c,s=math.cos(math.radians(a)),math.sin(math.radians(a)); i.add(tube([(256+214*c,256+160*s),(256+272*c,256+236*s)],[30,8]),'lilac',group='violet')
    return i
def parrot():
    i=auto('parrot-head',['ruby','flame','ruby','wine'],focus=(180,110),part={0:['gold','leaf','teal','azure','cobalt'],1:['cream','bone','straw'],2:['flame','ruby','ruby','wine'],3:['slate','storm']},hole={0:'cream'},
      cuts={0:[line((0,200),(70,190),(130,170)),line((0,290),(70,280),(150,270)),line((0,370),(80,360),(180,360)),line((80,520),(120,440),(200,390))],1:[line((330,90),(400,200),(400,420)),line((400,200),(450,190),(520,200))],2:[line((250,0),(236,80),(230,170)),line((230,170),(140,200),(60,200)),line((230,170),(250,220),(220,280)),line((230,170),(290,130),(390,90))]})
    i.add(circ(232,170,42),'cream',group='cream'); i.add(circ(236,170,24),'gold',group='cream'); i.mark(circ(238,170,13))
    i.behind(tube([(280,20),(330,-40),(420,-50)],[70,44,8]).union(tube([(230,14),(230,-50),(290,-100)],[70,44,8])),['ruby','flame'],group='ruby'); return i
def telepathy(back=None):
    """two minds joined by one spark"""
    i=Icon(focus=(256,120))
    i.put(profile(skin=('tan','tan','bronze'),mind='violet',cloth='azure'),124,300,330); i.put(profile(skin=('peach','peach','tan'),mind='magenta',cloth='ruby'),388,300,330,flip=True)
    for r,c in((96,'lilac'),(146,'pink')): pass
    p=[(112,150),(170,70),(256,40),(342,70),(400,150)]; i.behind(tube(p,[8,40,50,40,8]),['pink','lilac','violet','magenta'],across(p,[.2,.36,.64,.8],120),group='violet')
    i.put(spark(),256,48,150); return i
def tongues():
    """one mouth, three languages: speech ribbons as in old paintings"""
    i=Icon(focus=(250,240)); i.put(shouter(skin=('bronze','bronze','cocoa'),hair=('night','indigo'),cloth='violet'),150,290,360,cuts=None)
    for p,c in(([(256,330),(330,270),(360,170),(300,90),(380,30),(470,60)],['gold','straw','gold','amber']),([(262,338),(350,320),(410,250),(480,230),(500,160)],['rose','ruby','ruby','wine']),([(258,346),(340,370),(400,440),(470,410),(500,330)],['aqua','teal','teal','petrol'])):
        i.add(tube(p,[10,34]+[46]*(len(p)-3)+[14]),c,across(p,[.3,.5,.7,.86],90),group=c[2])
    return i
def horus():
    i=Icon(focus=(250,250))
    i.add(tube([(30,150),(120,92),(250,70),(380,92),(486,150)],[14,40,50,40,14]),['straw','gold','gold','amber'],across([(30,150),(120,92),(250,70),(380,92),(486,150)],[.25,.45,.6,.78],90),group='gold')
    i.add(S([(280,300,1),(330,350),(400,410),(462,404),(474,350),(436,322),(404,346),(420,366),(440,360),(436,384),(404,380),(370,340),(360,290,1)]),['gold','amber'],[line((330,300),(350,340),(320,370)),line((400,360),(420,420))],group='gold')
    p=[(280,300),(340,370),(420,408),(474,370),(456,316),(410,330),(420,364)]; i.add(tube(p,[40,40,38,34,30,26,22]),['gold','amber','amber','brown'],across(p,[.2,.4,.6,.8],70),group='gold')
    i.add(S([(170,300,1),(236,320,1),(226,400),(196,486,1),(172,400)]),['azure','cobalt'],[L((150,390),(250,390))],group='azure')
    i.add(P("M10 250Q120 120 262 120Q400 130 504 236Q390 350 256 356Q110 350 10 250Z"),['straw','gold','amber','gold'],rays(256,240,[-140,-100,-60,-25,30,75,115,155]),group='gold')
    i.add(P("M66 246Q160 166 260 164Q370 172 436 238Q360 306 256 312Q150 308 66 246Z"),['cream','paper','fog'],[L((256,240),(210,120)),L((256,240),(210,360)),L((256,240),(320,120)),L((256,240),(320,360))],group='cream')
    i.add(circ(256,238,70),['sky','azure','cobalt','azure'],rays(256,238,[-90,0,90,180]),group='azure'); i.add(circ(256,238,30),'night',group='night'); i.add(circ(236,216,13),'cream',group='cream')
    for a,r in((-150,.8),(-120,1),(-90,1.1),(-60,1),(-30,.8)): pass
    return i
def target():
    i=Icon(focus=(190,190)); c=(230,286)
    for r,cs,n in((222,['ruby','rose','ruby','wine','ruby'],[-150,-100,-20,30,80,150]),(166,['cream','paper','straw','cream'],[-120,-10,60,170]),(112,['ruby','ruby','wine'],[-160,20,100])): i.add(circ(*c,r),cs,rays(*c,n),group='ruby' if r!=166 else 'cream')
    i.add(circ(*c,58),'gold',group='gold')
    a=(232,284); b=(470,46); i.add(tube([a,b],[26,26]),['wood','brown','wood'],across([a,b],[.35,.68],60),group='wood')
    for s in(1,-1):
        d=lambda u,v:(b[0]-u*.707+v*s*.707,b[1]+u*.707+v*s*.707)
        i.add(Polygon([d(130,8),d(104,58),d(-20,58),d(10,8)]),['azure','sky'] if s<0 else ['cobalt','azure'],[L(d(80,0),d(40,70))],group='azure')
    i.add(star(230,286,62,20,6,10),['cream','straw'],group='gold'); return i
def pawheart():
    i=Icon(focus=(150,140)); i.put(heart(('pink','rose','ruby','ruby','wine')),256,256,480)
    i.put(paw(('straw','gold','amber'),claws='cream'),262,250,250,cuts=None); return i
def dove():
    """a messenger dove with a sealed letter"""
    i=auto('dove',['cream','ice','ice','sky','azure'],focus=(230,170),panes=17)
    i.add(S([(256,190),(276,150),(310,140),(338,160),(330,200),(290,250),(262,240)]),'cream',group='ice'); i.add(Polygon([(328,152),(376,172),(330,186)]),'amber',group='gold'); i.mark(circ(312,166,8))
    k=Part(); k.add(box(0,0,190,120),['cream','paper','straw'],[L((-10,-6),(95,70)),L((200,-6),(95,70))],group='cream'); k.add(circ(95,66,25),'ruby')
    i.put(k,396,410,180,14); i.add(tube([(300,300),(340,330),(384,350)],[10,12,10]),'gold'); return i
def magnet():
    """lodestone: one pole pulls a heart, the other drives sparks away"""
    i=Icon(focus=(170,120)); U=tube([(140,60),(140,250),(256,380),(372,250),(372,60)],112).difference(box(0,-200,512,140)); g=lambda q:AF.rotate(move(q,0,60),12,origin=(256,300))
    i.add(g(U.intersection(box(0,0,256,512))),['rose','ruby','ruby','wine'],[g(l) for l in(L((60,240),(210,240)),L((60,390),(230,270)))],group='ruby')
    i.add(g(U.intersection(box(256,0,512,512))),['sky','azure','cobalt'],[g(l) for l in(L((300,240),(450,240)),L((282,270),(450,390)))],group='azure')
    for x in(140,372): i.add(g(box(x-62,118,x+62,196)),['cream','ice'],[g(L((x,100),(x,210)))],group='ice')
    i.add(hrt(190,72,150,-10),['pink','rose','ruby'],[L((180,-20),(200,170)),L((100,70),(290,64))],group='ruby')
    for x,y,r,k in((452,94,38,150),(362,50,4,120)): i.put(bolt(('cream','straw','gold','amber')),x,y,k,r-20,cuts=False,group='gold')
    return i
def bane():
    i=auto('cursed-star',['lilac','violet','purple'],['lilac','violet','violet','purple'],focus=(256,280),part={0:['gold','amber'],5:['lilac','lilac','violet'],3:['lilac','violet','violet']},panes=14)
    i.behind(circ(256,280,120),['wine','ruby','wine','magenta','wine'],rays(256,280,[-126,-54,18,90,162]),group='wine'); i.add(S([(256,212),(300,244),(326,286,1),(300,326),(256,352),(212,326),(186,286,1),(212,244)]),['straw','gold','amber'],rays(256,284,[-60,60,180]),group='gold')
    i.add(P("M256 222Q284 284 256 344Q228 284 256 222Z"),'night'); return i
def robed(robe=('cream','paper','straw','fog'),stole='gold',skin=('peach','tan'),hair='umber'):
    """a blessed figure from the front, arms spread"""
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        a.add(f(circ(96,176,26)),skin[m],group=skin[0]); a.add(f(S([(236,170,1),(170,186),(106,152,1),(76,206,1),(110,290),(140,300,1),(180,262),(230,280,1)])),[robe[0],robe[2]],[f(line((200,160),(180,220),(170,290)))],group=robe[0])
    a.add(S([(206,166),(256,156),(306,166),(312,270),(350,480,1),(256,498),(162,480,1),(200,270)]),[robe[0],robe[1],robe[2],robe[3]],[line((226,250),(214,380),(206,510)),line((286,250),(298,380),(306,510))],group=robe[0])
    a.add(S([(232,160,1),(280,160,1),(276,300),(284,420,1),(256,440,1),(228,420,1),(236,300)]),[stole,'amber'],[L((210,290),(300,290))],group='gold')
    a.add(circ(256,100,56,62),hair); a.add(S([(222,92),(256,72),(290,92),(290,124),(256,156),(222,124)]),skin[0])
    for x in(240,272): a.mark(circ(x,112,6.5,8.5))
    return a
def aura():
    i=Icon(focus=(256,150)); i.put(robed(('sky','azure','azure','cobalt'),skin=('tan','bronze')),256,282,430)
    i.add(circ(256,98,86).difference(circ(256,104,68)),['straw','gold'],rays(256,100,[-60,60,180]),group='gold')
    b=burst(256,256,150,262,('straw','gold','amber','gold'),16,.62); i.behind(circ(256,256,176),['cream','straw','straw','gold','gold'],rays(256,200,[-160,-125,-90,-55,-20,20,60,120,160]),group='straw')
    j=Icon(); j.put(b,256,256,520); U=unary_union([q for q,_,_ in i.p]).buffer(.05); i.p=[(d,c,g) for p,c,g in j.p for d in polys(p.difference(U)) if d.area>250]+i.p; return i
def calm():
    """closed eyes, and a heart that has turned to still water"""
    i=Icon(focus=(256,370)); i.put(bust(skin=('tan','bronze'),hair=('cocoa','umber'),cloth=('teal','aqua','petrol'),eyes=False),256,230,480); i.marks=[]
    s=480/484; q=lambda x,y:(256+(x-258)*s,230+(y-270)*s)
    for x0 in(196,282): i.mark(tube([q(x0,232),q(x0+25,246),q(x0+50,232)],[7,12,7]))
    i.mark(tube([q(232,314),q(262,330),q(296,312)],[7,11,7]))
    i.add(hrt(256,424,196),'cream',group='cream'); i.add(hrt(256,424,150),['ice','sky','azure','cobalt'],[line((170,410),(220,396),(262,414),(300,428),(350,410)),line((160,450),(230,440),(290,458),(350,446))],group='sky')
    return i
def charm():
    i=Icon(focus=(180,190)); i.put(heart(('pink','rose','ruby','ruby','wine')),300,300,410,14); i.put(heart(('pink','pink','magenta','magenta','violet')),116,120,220,-20)
    i.put(spark(),330,54,110,8); i.put(spark(),76,300,80,cuts=False); i.put(spark(),60,420,50,cuts=False); return i
def command():
    """a pointing hand whose finger gives the order"""
    i=Icon(focus=(400,150))
    k=Part()
    k.add(S([(0,190,1),(110,170,1),(120,360,1),(0,350,1)]),['violet','purple'],[L((60,150),(60,380))],group='violet'); k.add(S([(96,160,1),(144,156,1),(150,372,1),(100,374,1)]),['straw','gold'],[L((80,266),(160,262))],group='gold')
    k.add(S([(146,190,1),(210,176),(270,180),(290,250),(270,340),(200,356),(150,346,1)]),['peach','tan'],[line((190,150),(196,260),(180,370))],group='peach')
    for y,x,w in((336,270,50),(296,288,52),(252,294,52)): k.add(tube([(220,y),(x,y)],w),'tan' if y>300 else 'peach',group='peach')
    k.add(tube([(210,204),(330,196),(446,188)],[62,54,42]),['peach','cream','peach'],across([(210,204),(330,196),(446,188)],[.34,.68],90),group='peach')
    k.add(tube([(180,210),(226,238),(276,246)],[58,52,40]),'peach',group='peach')
    c=(350,180); i.add(star(*c,180,96,10),['gold','ruby','amber','ruby'],rays(*c,range(-72,288,36)),group='ruby'); i.add(star(*c,112,60,10,-72),['cream','straw','gold','gold'],rays(*c,range(-90,270,72)),group='gold')
    i.put(k,180,330,430,-26); return i
def puppet():
    i=Icon(focus=(256,60)); st='#cfd8ee'
    for a,b in(((110,70),(104,220)),((402,70),(420,186)),((256,70),(256,170)),((170,70),(150,400)),((342,70),(384,340))): i.add(cap(*a,*b,12),'straw',group='gold')
    i.add(tube([(70,86),(256,64),(442,86)],[34,46,34]),['gold','amber','gold','amber'],[L((160,30),(160,120)),L((352,30),(352,120))],group='gold'); i.add(tube([(256,14),(256,120)],[36,36]),['straw','gold'],[L((230,66),(290,66))],group='gold')
    w=['copper','wood','brown']; J=lambda x,y:i.add(circ(x,y,17),'gold',group='gold')
    for p in([(226,282),(150,300)],[(150,300),(104,226)],[(290,282),(356,276)],[(356,276),(420,196)]): i.add(tube(p,[40,34]),'azure',group='azure')
    for p,c in(([(236,390),(150,408)],'ruby'),([(150,408),(130,488)],'ruby'),([(282,390),(386,352)],'wine'),([(386,352),(420,440)],'wine')): i.add(tube(p,[48,38]),c,group='ruby')
    i.add(S([(204,264),(256,254),(312,264),(300,330),(310,406,1),(256,420),(206,406,1),(214,330)]),['sky','azure','azure','cobalt'],[L((256,240),(256,430)),L((190,336),(320,336))],group='azure')
    for x,y in((104,222),(424,190)): i.add(circ(x,y,27),'wood',group='wood')
    for x,y,s in((116,492,-1),(436,446,1)): i.add(S([(x-30,y+16),(x-10,y-18),(x+26,y-14),(x+40,y+18)] if s>0 else [(x-40,y+18),(x-26,y-14),(x+10,y-18),(x+30,y+16)]),'gold',group='gold')
    for x,y in((150,300),(356,276),(150,408),(386,352)): J(x,y)
    i.add(circ(256,200,62,64),['straw','wood','brown'],[line((256,120),(250,200),(262,280))],group='wood') if 0 else i.add(circ(256,200,62,64),['copper'],group='wood')
    i.add(S([(192,196),(210,140),(256,124),(306,140),(320,196,1),(280,166),(230,166)]),'umber',group='umber')
    for x in(234,280): i.mark(circ(x,200,9))
    i.mark(tube([(226,226),(256,238),(288,226)],[6,10,6])); i.mark(L((226,226),(226,256)).buffer(4.5)); i.mark(L((288,226),(288,256)).buffer(4.5)); return i
def confused():
    i=Icon(focus=(200,300)); k=Icon()
    i.put(skull(),240,342,320,-10); i.marks=[]
    i.add(circ(188,356,52),['aqua','teal'],group='teal'); i.mark(tube(spiral(188,356,2,38,0,1.6),10))
    i.add(circ(296,334,38),'gold',group='gold'); i.mark(circ(300,336,14))
    for p,w,c in(([(330,220),(400,190),(420,120),(300,90),(140,100),(80,150),(150,190),(250,170)],[10,40,56,58,56,50,40,10],['magenta','pink','lilac','violet','purple']),([(250,70),(330,40),(420,44),(470,84)],[8,34,30,6],['aqua','teal'])): i.add(tube(p,w),c,across(p,[.2,.36,.52,.68,.84] if len(p)>5 else [.5],110),group=c[2] if len(c)>2 else c[1])
    i.put(spark(),420,290,110,10); i.put(spark(),66,250,76,cuts=False); return i
def rope(p,w,cols=('straw','gold','amber','wood'),n=8): return tube(p,w),[cols[k%len(cols)] for k in range(n+1)],[L((a-w*.62*(math.cos(t)*.9-math.sin(t)*.5),b-w*.62*(math.sin(t)*.9+math.cos(t)*.5)),(a+w*.62*(math.cos(t)*.9-math.sin(t)*.5),b+w*.62*(math.sin(t)*.9+math.cos(t)*.5))) for a,b,t in ropept(p,n)]
def ropept(p,n):
    l=LineString(curve(p)); o=[]
    for k in range(1,n+1):
        t=k/(n+1); a,b=l.interpolate(t-.01,True),l.interpolate(t+.01,True); o.append((*l.interpolate(t,True).coords[0],math.atan2(b.y-a.y,b.x-a.x)+math.pi/3.2))
    return o
def lasso():
    """a beast's head caught in the loop"""
    i=Icon(focus=(200,200)); G=dict(gold=0)
    s,c,l=rope([(60,300),(90,210),(256,170),(420,210),(452,300)],40,n=7); i.add(s,c,l,group='gold')
    i.put(wolf(fur=('fur','brown','umber','cocoa'),eyes='gold'),250,250,420)
    s,c,l=rope([(60,290),(90,376),(256,420),(420,376),(452,290)],46,n=9); i.add(s,c,l,group='gold')
    s,c,l=rope([(452,300),(500,220),(440,120),(470,10)],40,n=6); i.add(s,c,l,group='gold')
    i.add(circ(452,300,36),['straw','amber'],[L((420,270),(490,330))],group='gold'); return i
def dhead(cols=('lime','leaf','emerald'),eye_='gold',horn='bone'):
    """dragon head from the side, facing right, jaws open"""
    a=Part(grip=(30,90))
    for p in([(70,40),(20,4),(-50,0)],[(50,64),(-6,44),(-60,54)]): a.add(tube(p,[30,24,4]),horn,group=horn)
    a.add(Polygon([(110,84),(200,80),(190,140),(110,140)]),'ruby',group='ruby')
    for x in(136,166): a.add(Polygon([(x-10,88),(x+12,88),(x+2,116)]),'cream',group='cream')
    a.add(S([(20,60),(70,20),(130,34),(196,46),(214,74),(206,94,1),(120,98,1),(112,124,1),(190,134,1),(176,156),(100,164),(30,140)]),[cols[0],cols[1],cols[2]],[line((90,10),(96,60),(116,110)),line((0,100),(60,100),(118,112))],group=cols[1])
    a.add(S([(98,54,1),(130,52),(140,66),(116,72)]),eye_,group='gold'); return a
def hydra():
    i=Icon(focus=(300,120)); C_=['lime','leaf','emerald','teal','petrol']
    p3=[(60,512),(140,440),(230,470),(310,424)]; p1=[(110,512),(60,330),(110,140),(250,92)]; p2=[(120,512),(130,390),(200,270),(300,262)]
    for p,w in((p1,[150,110,90,70]),):
        i.add(tube(p,w),C_[::-1][1:]+[],across(p,[.2,.36,.52,.68,.84],170),order=lambda q:-q.centroid.y,group='emerald')
        for x,y,r in((52,300,-80),(54,220,-70),(84,140,-50),(140,84,-24),(204,54,-10)): i.add(tilt(Polygon([(x-24,y+22),(x,y-34),(x+24,y+22)]),r,(x,y)).difference(tube(p,w)),'gold',group='gold')
    i.put(dhead(('lime','leaf','emerald')),340,86,270,-4)
    i.add(tube(p2,[150,110,84,64]),['teal','emerald','leaf','lime'],across(p2,[.3,.5,.7,.88],170),order=lambda q:-q.centroid.y,group='emerald')
    i.put(dhead(('lime','leaf','emerald')),386,262,250,6)
    i.add(tube(p3,[140,110,80,62]),['petrol','teal','emerald','leaf'],across(p3,[.3,.55,.8],160),order=lambda q:q.centroid.x,group='emerald')
    i.put(dhead(('lime','leaf','emerald')),392,424,240,-2); return i
# ------------------------------------------------------------- group 2
def voodoo():
    i=Icon(focus=(230,110)); st='#5a2a1c'
    for p,w in(([(210,250),(120,200),(60,130)],[92,78,70]),([(300,250),(390,240),(462,190)],[92,78,70]),([(216,370),(170,430),(130,480)],[100,84,74]),([(300,370),(340,430),(392,474)],[100,84,74])): i.add(tube(p,w),['fur','leather','brown'],across(p,[.42],120),group='fur')
    i.add(S([(200,200),(256,190),(316,200),(340,300),(320,400),(256,420),(190,400),(172,300)]),['tan','fur','leather','brown'],[line((262,180),(258,300),(262,430)),line((150,330),(256,340),(360,330))],group='fur')
    i.add(tilt(circ(250,120,104,98),-8,(250,120)),['straw','tan','fur','leather'],[line((262,0),(250,110),(262,240)),line((130,150),(250,158),(370,130))],group='tan')
    for p in([(230,40),(200,-20),(150,-30)],[(256,30),(262,-30),(300,-60)],[(282,44),(330,0),(370,10)]): i.add(tube(p,[22,20,8]),'umber',group='umber')
    i.add(hrt(230,292,96,-6),['rose','ruby'],[L((160,290),(300,296))],group='ruby')
    i.add(circ(202,112,29),'azure',group='azure'); 
    for d in((-9,-9),(9,9),(9,-9),(-9,9)): i.mark(circ(202+d[0],112+d[1],5))
    for r in(45,-45): i.mark(tilt(box(270,104,322,116),r,(296,110)))
    i.mark(tube([(200,172),(250,184),(300,164)],8)); [i.mark(cap(x,y-13,x+2,y+13,8)) for x,y in((216,178),(250,184),(284,171))]
    def pin(x0,y0,x1,y1,c): i.add(cap(x0,y0,x1,y1,17),['cream','steel'],[L(((x0+x1)/2-20,(y0+y1)/2-30),((x0+x1)/2+20,(y0+y1)/2+30))],group='ice'); i.add(circ(x0,y0,31),c,group=c[1])
    pin(440,320,250,300,['pink','magenta']); pin(60,330,186,350,['lime','leaf']); pin(410,60,316,96,['straw','gold']); return i
def smitten():
    """an eye lost in love: the pupil is a heart"""
    i=Icon(focus=(230,230))
    for a in(-150,-128,-106,-84,-62,-40): 
        c,s=math.cos(math.radians(a)),math.sin(math.radians(a)); p=[(256+190*c,260+140*s),(256+250*c+18,260+206*s),(256+276*c+46,260+262*s)]; i.add(tube(p,[40,28,6]),['violet','purple'][(a//22)%2],group='purple')
    i.put(eye(iris=('pink','rose'),pupil='round',lid=('magenta','purple'),white='cream'),256,270,500); i.marks=[]
    i.add(circ(256,268,112),['pink','rose','pink','magenta','magenta','violet'],rays(256,268,[-90,-30,30,90,150,210]),group='pink')
    i.add(hrt(256,274,150),['rose','ruby','wine'],[L((256,150),(256,400))],group='ruby'); i.add(circ(222,240,13),'cream',group='cream')
    i.add(hrt(440,440,120,14),['rose','ruby'],[L((360,430),(520,450))],group='ruby'); i.add(hrt(78,430,84,-14),'magenta',group='magenta'); return i
def brain(cols=('cream','pink','pink','rose','magenta','violet')):
    a=Part(); g=unary_union([circ(110,190,84),circ(180,120,88),circ(280,100,88),circ(376,140,84),circ(420,220,76),circ(140,260,76),circ(250,250,110),circ(350,260,80)]).buffer(6).buffer(-14).buffer(8)
    a.add(tube([(290,300),(312,380),(300,450)],[80,64,44]),['magenta','purple'],[L((250,376),(360,372))],group='purple')
    a.add(S([(330,290),(400,270),(462,290),(454,350),(390,376),(330,350)]),['violet','purple'],[line((300,330),(390,316),(480,330))],group='violet')
    a.add(g,list(cols),[line((150,0),(190,80),(150,140),(200,190),(180,240)),line((180,240),(110,220),(0,240)),line((180,240),(200,300),(170,400)),line((300,0),(270,70),(310,130),(280,190),(200,190)),line((280,190),(330,240),(290,300),(300,400)),line((310,130),(390,150),(400,60)),line((330,240),(420,230),(520,270)),line((60,100),(120,150),(150,140))],group='pink'); return a
def feeble():
    """a mind that melts and runs away"""
    i=Icon(focus=(180,130)); G='pink'
    for p,w,c in(([(120,250),(112,340),(118,400)],[70,40,48],['pink','magenta']),([(206,280),(212,390),(206,460)],[80,46,56],['pink','rose','magenta']),([(380,270),(390,350),(386,390)],[70,38,46],['magenta','violet'])): i.add(tube(p,w),c,across(p,[.5],100),group='magenta')
    i.put(brain(),256,190,480); i.p=[x for x in i.p]
    i.add(Polygon([(300,-20),(262,70),(310,96),(258,170),(300,190),(262,280),(346,176),(300,160),(352,88),(312,70),(356,-20)]),'night',group='night')
    for x,y,s in((306,452,86),(118,470,60),(388,462,70)): i.put(drop(('cream','pink','rose','magenta')),x,y,s,cuts=False)
    return i
def geas():
    i=Icon(focus=(160,140)); i.put(heart(('pink','rose','ruby','ruby','wine')),256,250,470)
    i.put(chain([(10,150),(150,250),(330,300),(500,330)],112,('steel','slate')),256,250,520); i.put(chain([(500,150),(360,250),(180,300),(10,330)],112,('ice','steel')),256,250,520)
    i.add(tube([(210,250),(214,190),(256,164),(298,190),(302,250)],28),['cream','steel','slate'],[L((256,120),(256,200))],group='steel')
    i.add(S([(184,240,1),(328,240,1),(334,340),(256,374),(178,340)]),['straw','gold','amber'],[L((256,220),(256,390)),bow((160,310),(350,310),-.05)],group='gold'); i.add(unary_union([circ(256,290,20),Polygon([(246,296),(266,296),(274,338),(238,338)])]),'night',group='night'); return i
def lion(m=('cream','straw','gold','amber','amber','flame','brown')):
    """a proud lion from the front, mane like a sun"""
    i=Icon('lion',focus=(220,180)); c=(256,256)
    def mane(R,r,n,a0):
        q=[]
        for k in range(n):
            a=a0+360*k/n; q+=[(c[0]+R*math.cos(math.radians(a)),c[1]+R*math.sin(math.radians(a)),1),(c[0]+r*math.cos(math.radians(a+180/n)),c[1]+r*math.sin(math.radians(a+180/n)))]
        return S(q)
    i.add(mane(250,196,14,-90),['flame','amber','flame','flame','brown','ruby','brown'],rays(*c,[-90+(k+.5)*360/14 for k in range(14)]),group='flame')
    i.add(mane(206,158,12,-75),['straw','gold','gold','amber','amber','amber'],rays(*c,[-75+(k+.5)*30 for k in range(12)]),group='gold')
    for s in(-1,1): i.add(circ(256+s*104,148,40),'amber',group='amber'); i.add(circ(256+s*102,152,19),'brown',group='brown')
    F=S([(256,120),(330,136),(362,200),(350,280),(316,350),(256,382),(196,350),(162,280),(150,200),(182,136)]); i.add(F,['straw','gold','gold','amber'],[line((214,110),(232,190),(226,290)),line((298,110),(280,190),(286,290)),line((140,262),(200,262),(226,290)),line((372,262),(312,262),(286,290))],group='gold')
    i.add(S([(256,274),(318,286),(326,330),(290,366),(256,372),(222,366),(186,330),(194,286)]),['cream','cream'],[L((256,260),(256,390))],group='cream')
    i.add(S([(214,254,1),(256,246),(298,254,1),(276,290),(256,302),(236,290)]),'umber',group='umber')
    for s in(-1,1): i.add(S([(256+s*36,212,1),(256+s*62,192),(256+s*90,204,1),(256+s*62,222)]),'cream',group='cream'); i.mark(circ(256+s*62,207,12)); i.mark(tube([(256+s*26,196),(256+s*58,178),(256+s*98,186)],[13,12,5])); i.mark(tube([(256,322),(256+s*22,340),(256+s*48,328)],[10,10,5]))
    return i
def laugh():
    """an imp helpless with laughter: eyes squeezed shut, tears flying"""
    i=Icon(focus=(256,180))
    for m in(0,1):
        f=mirror if m else (lambda g:g); p=[(170,130),(100,80),(96,6)]; i.add(f(tube(p,[72,50,6])),['bone','straw'],[f(l) for l in across(p,[.42,.7],100)],group='bone')
        i.add(f(S([(120,220),(60,150),(-10,120,1),(16,230),(110,310)])),['flame','ruby'],[f(line((-20,120),(60,200),(130,270)))],group='ruby')
    i.add(S([(256,76),(360,100),(420,190),(420,300),(360,420),(300,440,1),(286,490),(256,540,1),(226,490),(212,440,1),(152,420),(92,300),(92,190),(152,100)]),['amber','flame','flame','ruby','ruby','wine'],[line((256,60),(256,190),(250,250)),line((60,300),(130,270),(200,250),(256,190)),line((452,300),(382,270),(312,250),(256,190)),line((130,270),(130,380),(160,470)),line((382,270),(382,380),(352,470))],group='ruby')
    M=S([(112,270,1),(180,300),(256,308),(332,300),(400,270,1),(376,380),(256,448),(136,380)]); i.add(M,'night',group='night')
    U_=M.buffer(-6)
    i.add(M.buffer(-8).intersection(S([(100,250,1),(180,290),(256,298),(332,290),(412,250,1),(390,310),(330,350),(256,358),(182,350),(122,310)])),['cream','bone','cream'],[L((x,260),(x+(x-256)*.06,400)) for x in(170,212,256,300,342)],group='cream')
    i.add(S([(190,404),(256,372),(322,404),(256,438)]),'rose',group='rose')
    for m in(0,1):
        f=mirror if m else (lambda g:g); i.mark(f(tube([(130,232),(170,190),(222,226)],[10,18,10]))); i.mark(f(tube([(128,168),(170,134),(214,168)],[8,16,10])),'#3a0716')
        i.add(f(Polygon([(150,316),(182,322),(172,376)])),'cream',group='cream')
    i.add(S([(256,214),(276,250),(256,262),(236,250)]),'amber',group='ruby'); return i
def held(skin=('peach','tan'),hair=('umber','brown'),pants='azure',monster=False):
    """hanging in chains, bound by a ring of magic: nothing moves"""
    i=Icon(focus=(256,250)); a,b=skin
    for x,s in((92,1),(420,-1)): i.put(chain([(x,-10),(x,130)],78,('ice','steel')),x,56,150)
    for m in(0,1):
        f=mirror if m else (lambda g:g); p=[(186,300),(116,250),(94,160)]; i.add(f(tube(p,[92,70,50])),[a,b],[f(l) for l in across(p,[.5],110)],group=a); i.add(f(circ(92,136,34)),a,group=a); i.add(f(tube([(66,186),(124,178)],34)),['cream','steel'] if 0 else 'steel',group='steel')
    i.add(S([(160,270),(256,250),(352,270),(356,360),(322,470,1),(190,470,1),(156,360)]),[a,a,b,b],[line((256,240),(256,480)),line((140,350),(200,372),(256,352),(312,372),(372,350))],group=a)
    i.add(S([(184,452,1),(328,452,1),(344,520,1),(168,520,1)]),[pants,'cobalt'],[L((256,440),(256,530))],group='azure')
    if monster:
        for m in(0,1):
            f=mirror if m else (lambda g:g); i.add(f(tube([(210,170),(150,150),(140,90)],[46,34,6])),'bone',group='bone'); i.add(f(S([(190,190),(120,190,1),(180,250)])),b,group=a)
    i.add(S([(256,140),(316,164),(326,230),(300,290),(256,310),(212,290),(186,230),(196,164)]),[a,b],[] if not monster else [],group=a)
    if monster:
        i.mark(tube([(208,262),(256,254),(304,262)],10))
        for x in(222,290): i.add(Polygon([(x-13,280),(x+13,280),(x,230)]),'cream',group='bone')
    else: i.add(S([(184,240,1),(178,170),(220,126),(292,126),(334,170),(328,240,1),(300,200),(256,212),(212,200)]),[hair[0],hair[1]],[line((256,110),(250,170),(256,230))],group=hair[0])
    for x in(230,282): i.mark(tube([(x-15,236),(x,244),(x+15,236)],[7,10,7])) if not monster else i.add(circ(x,214,17),'gold',group='gold')
    p=[(120,330),(180,392),(256,410),(332,392),(392,330)]; i.add(tube(p,[12,34,40,34,12]),['straw','gold','gold','amber'],across(p,[.3,.5,.7],70),group='gold')
    p=[(130,420),(190,460),(256,472),(322,460),(382,420)]; i.add(tube(p,[10,28,34,28,10]),['gold','straw','gold','amber'],across(p,[.35,.65],70),group='gold'); return i
def shackled():
    i=Icon(focus=(256,330))
    for x,m,c,r in((124,0,('peach','tan'),14),(388,1,('peach','tan'),-14)):
        i.put(fist(skin=c,cuff=None),x,170,270,r,flip=bool(m))
        T_=lambda g:AF.rotate(g,r,origin=(x,170))
        i.add(T_(S([(x-92,360,1),(x+92,360,1),(x+112,500,1),(x-112,500,1)])),['azure','cobalt'],[T_(L((x,340),(x,520)))],group='azure')
        i.add(T_(S([(x-104,290,1),(x,304),(x+104,290,1),(x+108,366,1),(x,382),(x-108,366,1)])),['cream','ice','steel','slate'],[T_(L((x-46,270),(x-46,390))),T_(L((x+10,270),(x+10,390))),T_(L((x+62,270),(x+62,390)))],group='steel')
    i.put(chain([(170,350),(256,420),(342,350)],96,('gold','amber')),256,384,216); return i
def dancer():
    """whirling dancer who cannot stop"""
    i=Icon(focus=(250,150)); s=('tan','bronze')
    for p in([(238,360),(214,430),(236,500)],[(290,350),(390,400),(430,330)]): i.add(tube(p,[54,42,26]),s,across(p,[.5],70),group='tan')
    i.add(S([(222,470),(250,476),(262,520,1),(226,520)]),'gold',group='gold'); i.add(S([(408,344),(446,350),(466,280,1),(424,300)]),'gold',group='gold')
    p=[(286,176),(370,130),(340,30)]; i.add(tube(p,[40,34,24]),s[::-1],across(p,[.5],70),group='tan')
    i.add(S([(206,250),(280,240),(400,250),(500,330,1),(440,340),(400,400,1),(330,366),(260,420,1),(200,370),(110,410,1),(100,340),(10,330,1),(90,270)]),['rose','ruby','magenta','ruby','wine','ruby','wine'],[line((236,240),(150,280),(60,350)),line((244,240),(190,320),(150,420)),line((252,240),(262,330),(232,430)),line((262,240),(330,310),(350,420)),line((270,240),(380,290),(480,380))],group='ruby')
    i.add(S([(210,170),(250,160),(298,170),(284,220),(290,262,1),(206,262,1),(214,220)]),['gold','amber'],[L((250,150),(248,270))],group='gold')
    p=[(218,180),(130,150),(150,50)]; i.add(tube(p,[40,34,24]),s,across(p,[.5],70),group='tan')
    p=[(212,80),(150,96),(120,180),(60,190)]; i.add(tube(p,[50,52,34,4]),['umber','cocoa'],across(p,[.45],90),group='umber')
    i.add(tilt(circ(250,104,58,62),-12,(250,104)),'umber',group='umber'); i.add(tilt(circ(262,112,45,50),-12,(262,112)),s[0],group='tan')
    i.mark(tube([(240,112),(250,118),(260,112)],[6,8,6])); i.mark(tube([(276,108),(286,114),(296,108)],[6,8,6])); i.mark(tube([(260,136),(274,142),(288,132)],[5,8,5]))
    p=[(150,40),(70,20),(20,90),(60,150),(20,230)]; i.behind(tube(p,[10,34,40,34,6]),['pink','magenta','violet'],across(p,[.35,.6],70),group='magenta')
    p=[(340,24),(420,20),(480,90),(430,170),(492,230)]; i.behind(tube(p,[10,34,40,34,6]),['pink','magenta','violet'],across(p,[.35,.6],70),group='magenta'); return i
def mass():
    """one thought sinks into every head"""
    i=Icon(focus=(256,110))
    for x,y,k,b in((110,390,270,bust(('bronze','cocoa'),('night','indigo'),('ruby','flame','wine'))),(402,390,270,bust(('tan','bronze'),('cocoa','umber'),('leaf','emerald','moss'))),(256,370,310,bust(('peach','tan'),('copper','leather'),('azure','sky','cobalt')))): i.put(b,x,y,k)
    i.add(box(-80,496,600,700),'night'); i.p=[x for x in i.p if x[0].centroid.y<498]
    for p in([(150,130),(80,150),(76,240)],[(362,130),(432,150),(436,240)]): i.add(tube(p,[44,40,6]),'pink',(),group='magenta')
    i.add(circ(256,108,112),['violet','purple','purple','indigo'],(),group='purple')
    p=spiral(256,108,8,100,40,1.9); i.add(tube(p,[20]*6+[30]*(len(p)-10)+[24,16,10,4]),['cream','pink','pink','magenta','lilac'],across(p,[.22,.36,.5,.62,.74,.86],60),order=lambda q:Point(256,108).distance(q.centroid),group='pink'); return i
def memory():
    """a memory drawn out of the head by a wand"""
    i=Icon(focus=(330,120)); i.put(profile(skin=('peach','peach','tan'),mind='violet',cloth='emerald'),180,320,384)
    p=[(170,240),(200,150),(130,90),(180,26),(270,50),(270,140),(350,170),(390,96)]; i.add(tube(p,[8,26,32,34,36,34,30,12]),['ice','cream','aqua','teal','aqua','ice','aqua'],across(p,[.16,.3,.44,.58,.72,.86],80),order=lambda q:q.centroid.x,group='aqua')
    a,b=(396,96),(494,396); i.add(tube([a,b],[26,44]),['wood','brown','cocoa'],across([a,b],[.45,.72],70),group='wood'); i.add(star(396,92,104,28,4,-72),['cream','straw','gold','amber'],rays(396,92,[-72,18,108,198]),group='gold'); return i
def mouth(lip=('rose','ruby','ruby','wine'),deep=('wine','night')):
    a=Part(); O=P("M6 236Q70 90 176 60Q222 52 256 84Q290 52 336 60Q442 90 506 236Q470 440 256 462Q42 440 6 236Z"); N=P("M56 232Q120 140 256 136Q392 140 456 232Q420 384 256 400Q92 384 56 232Z")
    a.add(O,list(lip),[*rays(256,250,[-160,-128,-90,-52,-20,35,75,105,145])],group=lip[1]); a.add(N,deep[1],group=deep[1])
    a.add(N.intersection(P("M40 236Q120 150 256 146Q392 150 472 236L472 100L40 100Z").union(P("M80 200Q256 130 432 200L400 214Q256 176 112 214Z"))),'cream',[L((x,100),(256+(x-256)*.9,260)) for x in(128,170,212,256,300,342,384)],group='cream'); return a
def power(skin,hair,cloth,cone):
    """a word of power leaves the mouth"""
    i=Icon(focus=(330,240)); i.add(S([(150,318,1),(250,150),(380,30),(500,20,1),(478,110),(512,190,1),(480,260),(520,350,1),(470,400),(490,500,1),(370,470),(240,400)]),cone,rays(150,318,[-50,-32,-14,4,22]),group=cone[1])
    i.put(shouter(skin=skin,hair=hair,cloth=cloth),104,330,270); return i
def kill():
    i=power(('fog','stone','rock'),('night','indigo'),'wine',['violet','magenta','purple','ruby','wine']); i.put(skull(eyes='lime'),352,256,290,8); return i
def stun():
    i=power(('tan','bronze','bronze'),('copper','leather'),'azure',['lilac','violet','violet','purple','indigo'])
    i.add(star(346,252,176,80,8,-80),['gold','amber','flame'],rays(346,252,[45*k-57 for k in range(8)]),group='gold'); i.add(star(346,252,100,48,8,-80),['cream','straw'],rays(346,252,[-80,10,100,190]),group='straw')
    for x,y,k,r in((250,58,100,-12),(452,474,100,14)): i.put(star5(('straw','gold','amber')),x,y,k,r,cuts=False)
    return i
def asleep():
    i=Icon(focus=(120,180)); g=circ(230,280,214).difference(circ(330,240,166)); f_=S([(150,250),(206,240),(232,276,1),(252,306,1),(216,322,1),(232,340),(214,356,1),(230,376),(204,410),(140,400)])
    G=g.union(f_).buffer(4).buffer(-4); i.add(G,['cream','straw','straw','gold','amber'],[line((0,200),(90,250),(150,330)),line((40,420),(120,390),(150,330)),line((170,520),(200,440),(210,400)),line((300,520),(300,440),(290,400))],group='straw')
    i.mark(tube([(142,272),(168,290),(198,278)],[7,13,7])); i.mark(tube([(196,362),(214,366),(226,362)],[7,9,6]))
    p=[(110,190),(180,60),(330,30),(420,110),(420,190)]; i.add(S([(20,226,1),(60,110),(170,24),(310,10),(420,70),(440,180,1),(404,184,1),(370,110),(300,90),(270,130),(262,200,1),(150,180)]),['lilac','violet','purple','purple','indigo'],[line((120,20),(150,120),(150,200)),line((240,0),(240,80),(270,140)),line((330,0),(320,60),(300,100)),line((460,80),(400,100),(360,120))],group='violet')
    i.add(tube([(20,238),(140,186),(276,210)],[48,54,48]),['cream','lilac','cream'],across([(20,238),(140,186),(276,210)],[.33,.66],90),group='lilac'); i.put(star5(),424,226,110,8)
    i.put(spark(),420,360,120); i.put(spark(),350,452,76,cuts=False); return i
def whisper():
    """a honeyed word goes in at the ear"""
    i=Icon(focus=(250,200)); i.put(profile(skin=('peach','peach','tan'),mind='magenta',cloth='azure'),392,310,300)
    i.put(shouter(skin=('bronze','bronze','cocoa'),hair=('night','indigo'),cloth='gold',brow=False),110,320,280)
    p=[(196,362),(250,350),(262,270),(210,170),(270,80),(370,90),(400,170),(372,240)]; i.add(tube(p,[8,30,44,50,50,48,38,10]),['pink','cream','pink','rose','magenta'],across(p,[.2,.36,.5,.64,.8],80),order=lambda q:q.centroid.x,group='pink')
    i.add(hrt(216,60,104,-14),['pink','rose'],[L((150,60),(290,64))],group='ruby'); return i
def mockery():
    """a jester sticks out the tongue"""
    i=Icon(focus=(256,250))
    for m,c in((0,['violet','violet','purple']),(1,['gold','amber','amber'])):
        f=mirror if m else (lambda g:g); i.add(f(S([(250,40,1),(170,30),(80,60),(20,150),(24,216,1),(70,204,1),(90,170),(130,210,1),(250,230,1)])),c,[f(line((170,10),(170,110),(200,240))),f(line((70,40),(90,120),(60,210)))],group=c[0]); i.add(f(circ(44,238,34)),['straw','amber'],[f(L((0,238),(90,238)))],group='gold')
    i.add(S([(256,-20,1),(300,60),(330,170),(256,230),(182,170),(212,60)]),['ruby','rose','ruby','wine'],[line((256,-30),(250,120),(256,240)),L((170,100),(340,100))],group='ruby'); i.add(circ(256,-26,32),['straw','amber'],[L((210,-26),(310,-26))],group='gold')
    i.add(S([(130,190),(256,160),(382,190),(392,290),(350,390),(256,440),(162,390),(120,290)]),['cream','peach','peach','tan'],[line((120,320),(170,330),(170,420)),line((392,320),(342,330),(342,420))],group='peach')
    i.add(tube([(120,214),(256,184),(392,214)],[40,46,40]),['gold','ruby','gold','ruby','gold'],across([(120,214),(256,184),(392,214)],[.2,.4,.6,.8],80),group='gold')
    i.add(circ(256,296,30),'rose',group='rose'); 
    i.add(S([(160,336,1),(256,350),(352,336,1),(330,390),(256,408),(182,390)]),'night',group='night'); i.add(tube([(256,376),(262,440),(280,500)],[90,96,70]),['rose','ruby','ruby'],[line((258,350),(264,440),(286,560)),L((190,440),(340,436))],group='ruby')
    i.mark(tube([(164,270),(196,250),(228,274)],[8,15,8])); i.add(circ(318,264,30),'cream',group='cream'); i.mark(circ(312,270,13)); i.mark(tube([(286,222),(326,212),(352,232)],[7,12,7])); return i
def scales():
    i=Icon(focus=(200,130)); ti=lambda g:AF.rotate(g,-8,origin=(256,110))
    i.add(tube([(256,100),(262,240),(250,340),(256,440)],[40,46,60,64]),['straw','gold','gold','amber'],[L((200,200),(320,200)),L((200,300),(320,300)),L((200,370),(320,370))],group='gold'); i.add(S([(120,500,1),(150,450),(256,424),(362,450),(392,500,1)]),['gold','amber','brown'],[L((206,400),(196,520)),L((306,400),(316,520))],group='gold')
    pl=ti(Point(56,110)).coords[0]; pr=ti(Point(456,110)).coords[0]
    for (x,y),c in((pl,'azure'),(pr,'ruby')):
        i.add(cap(x,y,x-66,y+200,13).union(cap(x,y,x+66,y+200,13)),'straw',group='gold')
        if c=='azure': i.add(hrt(x,y+168,96),['rose','ruby'],[L((x-60,y+160),(x+60,y+166))],group='ruby')
        else: i.put(wing(('cream','ice','sky','azure')),x+2,y+154,120,30,cuts=False) if 0 else [i.add(circ(x+d,y+q,28),k,group='gold') for d,q,k in((-26,182,'gold'),(26,182,'amber'),(0,146,'straw'))]
        i.add(S([(x-92,y+196,1),(x,y+206),(x+92,y+196,1),(x+60,y+258),(x,y+276),(x-60,y+258)]),['straw','gold','amber','brown'],[L((x-30,y+180),(x-24,y+300)),L((x+30,y+180),(x+24,y+300))],group='gold')
    p=[(20,96),(110,120),(256,96),(402,120),(492,96)]; i.add(ti(tube(p,[20,36,50,36,20])),['straw','gold','gold','amber','amber'],[ti(l) for l in across(p,[.2,.38,.62,.8],80)],group='gold'); i.add(circ(256,98,46),['aqua','azure'],[L((200,120),(310,76))],group='azure'); i.add(circ(242,84,12),'cream',group='azure')
    i.add(Polygon([(256,-10),(286,50),(226,50)]),'gold',group='gold'); return i
def acidarrow():
    """an arrow that sheds burning acid"""
    i=Icon(focus=(400,90)); q=('cream','lime','leaf','emerald')
    for p,w in(([(300,130),(190,190),(90,250),(14,250)],[30,60,40,6]),([(390,230),(310,320),(260,430),(262,506)],[30,60,40,6])): i.add(tube(p,w),['lime','lime','leaf','emerald'],across(p,[.3,.52,.74],110,.12),group='leaf')
    i.put(arrow(head=('straw','lime','leaf'),shaft=('wood','brown'),feather=('gold','amber')),256,256,600,45)
    i.add(S([(300,190),(330,170),(362,130),(392,170),(420,196),(380,240),(376,290),(350,300),(340,250),(306,240),(276,268),(262,250),(270,214)]),['lime','leaf'],[L((280,160),(400,260))],group='leaf')
    for x,y,k in((410,330,110),(350,430,130),(456,436,84),(150,110,84),(72,150,60)): i.put(drop(q if k>90 else ('straw','lime','lime','leaf')),x,y,k,cuts=None if k>90 else False)
    return i
G2={'voodoo-doll':voodoo,'smitten':smitten,'brain-leak':feeble,'chained-heart':geas,'lion':lion,'imp-laugh':laugh,'imprisoned':held,'imprisoned~monster':lambda:held(('leaf','emerald'),pants='leather',monster=True),'handcuffed':shackled,'ballerina-shoes':dancer,
 'own-mass-suggestion':mass,'brain-dump':memory,'own-power-word-kill':kill,'own-power-word-stun':stun,'night-sleep':asleep,'convince':whisper,'tongue':mockery,'scales':scales,'own-acid-arrow':acidarrow}
ICONS={'extra-vision':seeinv,'parrot-head':parrot,'telepathy':telepathy,'discussion':tongues,'eye-of-horus':horus,'bullseye':target,'paw-heart':pawheart,'dove':dove,'magnet':magnet,'cursed-star':bane,'aura':aura,
 'heart-inside':calm,'charm':charm,'own-command':command,'puppet':puppet,'stoned-skull':confused,'lasso':lasso,'hydra':hydra}
ICONS.update(G2)
# ------------------------------------------------------------- group 3
def under(i,part,x,y,size,rot=0,**k):
    """a finished piece behind everything that is already there"""
    b=Icon(); b.put(part,x,y,size,rot,**k); U=unary_union([q for q,_,_ in i.p]).buffer(.05); i.p=[(d,c,g) for p,c,g in b.p for d in polys(p.difference(U)) if d.area>300]+i.p; return i
def giant():
    """a huge hand of force has caught someone"""
    i=Icon(focus=(200,200)); s=('peach','tan')
    for p in([(214,110),(130,80),(90,-10)],[(298,110),(390,70),(410,-30)]): i.add(tube(p,[52,44,30]),['ruby','ruby'],across(p,[.5],70),group='ruby'); i.add(circ(p[2][0],p[2][1]-8,25),'peach',group='peach')
    i.add(S([(200,80),(256,70),(312,80),(330,200,1),(186,200,1)]),['flame','ruby'],[L((256,50),(256,210))],group='ruby'); i.add(circ(256,14,64,68),'umber',group='umber'); i.add(circ(258,26,48,50),'peach',group='peach')
    for x in(240,278): i.mark(circ(x,18,7,10))
    i.mark(circ(260,50,10,12)); 
    k=Part(); k.put(fist(skin=('ice','sky'),cuff=None),256,300,512); 
    p1=[(256,520),(200,600),(120,620)]; 
    for p,w,c in(([(330,520),(390,600),(480,590)],[90,50,6],['purple','violet','lilac']),([(180,520),(120,590),(40,570)],[90,50,6],['purple','violet','lilac']),([(256,500),(270,600),(230,680)],[170,90,6],['violet','purple','violet'])): i.add(tube(p,w),c,across(p,[.36,.68],200),group='violet')
    q=[('cream','sky'),('ice','sky'),('sky','azure'),('azure','cobalt')]
    i.add(S([(96,250),(256,220),(420,250),(424,380),(372,500,1),(146,500,1),(92,380)]),['azure','cobalt'],[L((256,400),(256,520))],group='azure')
    for (x,t),c in zip(((122,132),(210,98),(300,104),(386,142)),q): i.add(S([(x-42,t+44),(x,t),(x+42,t+44),(x+44,t+190),(x,t+220),(x-44,t+190)]),list(c),[bow((x-60,t+96),(x+60,t+96),-.12)],group='sky')
    i.add(tube([(104,352),(200,384),(318,374)],[74,84,70]),['ice','sky'],[bow((236,330),(226,430),.1)],group='sky')
    i.add(tube([(140,494),(256,512),(372,494)],[40,44,40]),['straw','gold','amber'],[L((200,460),(196,550)),L((312,460),(316,550))],group='gold'); return i
def swish(i,x,y,R,w,a0,a1,cols,n=4):
    p=[(x+R*math.cos(math.radians(a0+(a1-a0)*k/8)),y+R*math.sin(math.radians(a0+(a1-a0)*k/8))) for k in range(9)]; i.behind(tube(p,[4]+[w*(k/8)**.8 for k in range(1,8)]+[w*.5]),cols[::-1],across(p,[(k+1)/(n+1) for k in range(n)],w*2.2,.05),group=cols[1]); return i
def arcsword():
    i=Icon(focus=(330,170)); i.put(sword(blade=('cream','ice','sky','violet','purple'),hilt=('gold','amber'),grip='magenta'),262,250,560,40)
    swish(i,256,256,212,74,60,205,['lilac','violet','purple','indigo']); swish(i,256,256,212,74,240,385,['ice','sky','azure','cobalt']); i.put(spark(),110,90,110); return i
def blades():
    i=Icon(focus=(256,256)); c=(256,256)
    for k in range(6):
        r=lambda g:AF.rotate(g,60*k,origin=c); 
        i.add(r(S([(226,230,1),(238,130),(300,50),(400,6,1),(350,80),(330,150),(300,236,1)])),['ice','steel','slate'] if k%2 else ['ice','sky','azure'],[r(bow((200,150),(380,130),.04))],group='ice')
        i.add(r(S([(226,230,1),(224,120),(290,34),(400,6,1),(312,66),(262,140),(252,236,1)])),['cream','ice'],[r(L((200,120),(290,140)))],group='cream')
        i.behind(r(arc(256,256,214,-34,2,34)),['violet','magenta'][k%2],group='violet')
    i.add(circ(*c,66),['straw','gold','amber'],rays(*c,[30*q for q in(1,5,9)]),group='gold'); i.add(circ(*c,34),'ruby',group='ruby'); i.add(circ(246,246,12),'cream',group='ruby'); return i
def brand():
    """the blade burns its mark: a star of light"""
    i=Icon(focus=(380,120)); i.put(sword(blade=('cream','cream','straw','gold','amber'),hilt=('amber','brown'),grip='ruby'),236,276,520,45)
    p=[(500,330),(440,440),(320,490),(190,470)]
    i.add(star(396,116,124,52,8,-68),['rose','magenta','rose','ruby'],rays(396,116,[45*k-90 for k in range(8)]),group='magenta'); i.add(star(396,116,92,26,4,-90),['cream','straw'],rays(396,116,[-90,0,90,180]),group='straw')
    for R,w,c in((330,84,['straw','gold','amber','flame']),(246,40,['pink','rose','magenta','ruby'])):
        q=[(150+R*math.cos(math.radians(a)),180+R*math.sin(math.radians(a))) for a in range(4,92,12)]; i.behind(tube(q,[w*.5]+[w*(1-k/7.) for k in range(6)]+[4]),c,across(q,[.18,.38,.6],w*2.2),group=c[1])
    return i
def burnhands():
    i=Icon(focus=(256,200)); i.put(flame(outer=('flame','ruby','ruby','wine'),mid=('gold','amber','flame'),core=('gold','cream')),256,180,480)
    i.put(flamelet(('ruby','amber','straw')),66,170,190,-16,group=None); i.put(flamelet(('ruby','amber','straw')),446,170,190,16)
    i.put(hand(skin=('peach','peach','tan'),cuff='cobalt'),134,350,360,-10,flip=True); i.put(hand(skin=('peach','tan','tan'),cuff='cobalt'),378,350,360,10); return i
def zig(p0,p1,w0,w1,j=26):
    (x0,y0),(x1,y1)=p0,p1; d=math.hypot(x1-x0,y1-y0); u=((x1-x0)/d,(y1-y0)/d); v=(-u[1],u[0]); q=lambda a,b:(x0+u[0]*d*a+v[0]*b,y0+u[1]*d*a+v[1]*b)
    g=Polygon([q(0,-w0/2),q(.52,-w0/2-j*.2),q(.44,w0*.05-j*.2+4),q(1,0),q(.42,w1/2+j),q(.52,w1*.1+j*.5),q(0,w0/2)]); return g if g.is_valid else g.buffer(0)
def chainbolt():
    """one bolt leaps from target to target"""
    i=Icon(focus=(190,190)); A,B,D=(196,206),(420,120),(330,420)
    for (x,y),r in((A,92),(B,84),(D,92)): i.add(star(x,y,r,r*.52,8,-80),['ice','sky','azure','cobalt'],rays(x,y,[45*k-57 for k in range(8)]),group='azure')
    def z(p,w,c,cu): i.add(Polygon(p),c,cu,group='gold')
    z([(10,20),(96,10),(136,92),(172,74),(200,212),(100,118),(70,138)],0,['cream','straw','gold'],[L((40,100),(150,50)),L((80,130),(190,110))])
    z([(196,190),(290,96),(300,140),(420,104),(310,200),(296,158),(200,222)],0,['straw','gold','amber'],[L((284,80),(306,170)),L((310,90),(300,210))])
    z([(178,214),(222,196),(270,290),(306,270),(338,424),(232,320),(208,340)],0,['straw','gold','amber'],[L((190,320),(290,250)),L((230,330),(330,300))])
    z([(420,130),(446,120),(470,190),(500,180),(490,310),(440,226),(418,236)],0,['gold','amber'],[L((400,220),(500,190))])
    z([(320,420),(326,446),(210,470),(222,500),(80,500),(190,430),(196,452)],0,['gold','amber'],[L((200,410),(230,510))])
    for x,y in(A,B,D): i.add(star(x,y,42,18,4,-80),'cream',group='cream')
    return i
def icecone():
    i=Icon(focus=(150,370)); o=(120,400)
    i.add(Polygon([o,(150,60),(210,130),(230,20),(300,96),(350,14),(390,110),(490,50),(440,150),(506,190),(420,226),(500,290),(396,300),(460,370)]),['ice','sky','sky','azure','azure','cobalt'],rays(*o,[-74,-62,-50,-38,-26,-14])+[line((100,250),(220,250),(280,330),(290,430))],group='sky')
    for x,y,k,r in((230,150,190,20),(400,300,180,68)): i.put(shard(('cream','ice','ice','sky','azure')),x,y,k,r)
    i.put(snowflake(('cream','ice','sky'),'cream'),338,190,220,12)
    i.put(hand(skin=('peach','peach','tan'),cuff='violet'),104,410,290,42); return i
def gear(x,y,R,r,n,a0=0):
    g=circ(x,y,r)
    for k in range(n):
        a=math.radians(a0+360*k/n); q=lambda d,t:(x+d*math.cos(a+t),y+d*math.sin(a+t)); h=math.pi/n; g=g.union(Polygon([q(r-10,-h*.62),q(R,-h*.42),q(R,h*.42),q(r-10,h*.62)]))
    return g
def clock():
    """clockwork that waits for its moment"""
    i=Icon(focus=(170,160)); 
    i.add(gear(382,384,128,96,9,8),['copper','leather','brown','umber'],rays(382,384,[-20,60,130,200,280]),group='leather'); i.add(circ(382,384,44),['aqua','teal'],[L((330,384),(440,384))],group='teal')
    x,y=206,206; i.add(gear(x,y,206,166,12,0),['straw','gold','gold','amber','amber','brown'],rays(x,y,[30*k+15 for k in range(12)][::2]),group='gold')
    i.add(circ(x,y,126),['sky','azure','azure','cobalt'],rays(x,y,[-90,-30,30,90,150,210]),group='azure')
    for k in range(4): 
        a=math.radians(90*k); i.add(circ(x+100*math.cos(a),y+100*math.sin(a),13),'cream',group='azure')
    for a,l,w in((-50,112,44),(-170,80,40)):
        t=lambda g:AF.rotate(g,a,origin=(x,y)); i.add(t(Polygon([(x-24,y),(x+30,y-w/2),(x+l,y),(x+30,y+w/2)])),['cream','straw'],[t(L((x,y),(x+l+9,y)))],group='cream')
    i.add(circ(x,y,27),'ruby',group='ruby'); return i
def torch():
    i=Icon(focus=(340,150)); a,b=(40,506),(268,262); 
    i.add(tube([a,(150,384),b],[46,60,74]),['wood','wood','brown','cocoa'],across([a,(150,384),b],[.25,.5,.75],110,.12),order=lambda q:-q.centroid.x,group='wood')
    i.put(flame(),336,166,360,22)
    c=[(206,214),(256,280),(316,328)]; i.add(tube(c,[56,64,56]),['cream','steel','slate'],[l for l in across(c,[.33,.66],90)],group='steel'); i.add(circ(200,206,24),'gold',group='gold'); i.add(circ(324,334,24),'gold',group='gold')
    for x,y,k,r in((130,160,74,0),(96,290,50,0)): i.put(spark(),x,y,k,r,cuts=False)
    return i
def lanternlights():
    i=Icon(focus=(230,280)); k=Part()
    k.add(circ(256,40,44).difference(circ(256,40,24)),'amber',group='gold'); k.add(S([(256,60),(330,96),(394,164,1),(118,164,1),(182,96)]),['straw','gold','amber','brown'],[L((220,40),(190,180)),L((292,40),(322,180))],group='gold')
    k.add(Polygon([(138,164),(374,164),(346,410),(166,410)]),['straw','gold','amber','flame'],[L((256,286),(100,120)),L((256,286),(412,120)),L((256,286),(120,440)),L((256,286),(392,440))],group='amber')
    k.add(box(126,152,386,186),['gold','amber'],[L((256,140),(256,200))],group='gold'); k.add(S([(150,400,1),(362,400,1),(386,460,1),(126,460,1)]),['gold','amber','brown'],[L((220,390),(212,470)),L((292,390),(300,470))],group='gold')
    k.put(flamelet(('ruby','amber','cream')),256,300,180); i.put(k,226,270,450,10)
    for p,c in(([(470,110),(410,40),(300,20),(230,10)],('cream','aqua','teal')),([(60,150),(20,230),(40,330),(24,400)],('cream','pink','magenta')),([(452,360),(490,270),(440,190),(470,150)],('cream','lime','emerald'))):
        i.behind(tube(p,[46,36,20,4]),[c[1],c[2]],across(p,[.4,.7],80),group=c[1]); i.add(circ(*p[0],44),c[1],group=c[1]); i.add(circ(p[0][0],p[0][1],21),c[0],group='cream')
    return i
def eclipse():
    """the sun is swallowed; only its crown still shows"""
    i=Icon(focus=(140,130)); i.put(burst(256,256,140,256,('violet','magenta','purple','violet'),16,.8),256,256,500)
    i.add(circ(256,256,178),['cream','straw','gold','lilac','violet','violet','purple'],rays(256,256,[25*k-170 for k in range(14)]),group='violet')
    i.add(circ(276,274,152),['purple','indigo','night','navy'],[bow((110,240),(440,300),.12),bow((250,100),(290,450),.1)],group='night')
    i.put(spark(('cream','cream','straw','gold')),150,142,190,20); return i
def daylight():
    i=Icon(focus=(256,170)); c=(256,190); fan=burst(*c,96,330,('straw','gold','cream','gold','amber'),18,1); m=circ(*c,256).intersection(box(-100,-70,612,440)); 
    for k in range(18):
        a=math.radians(20*k); q=lambda d,t:(c[0]+d*math.cos(a+t),c[1]+d*math.sin(a+t)); R=258 if k%2==0 else 196; i.add(Polygon([q(90,-.15),q(R-24,-.13),q(R,0),q(R-24,.13),q(90,.15)]) if k%2==0 else Polygon([q(90,-.17),q(R,0),q(90,.17)]),['straw','gold'][k%2],[L(q(168,-.3),q(168,.3))] if 0 else (),group='gold')
    i.put(sun(rays_=('gold','amber')),256,190,10) if 0 else None
    i.add(circ(*c,112),['cream','straw','gold'],[bow((130,170),(390,140),.16),bow((256,170),(290,310),.12)],group='straw')
    for p,cs,cu in((S([(-20,420),(80,350),(200,360),(330,430),(420,512,1),(-20,512,1)]),['lime','leaf','emerald'],[line((90,330),(120,420),(90,520)),line((200,340),(230,430),(220,520))]),(S([(230,512,1),(320,420),(430,370),(532,400),(532,512,1)]),['leaf','emerald','moss'],[line((400,360),(380,440),(400,520))])): i.add(p,cs,cu,group='leaf')
    i.put(cloud(('cream','cream','fog','steel')),92,300,190); i.put(cloud(('cream','cream','fog','steel')),424,266,170,flip=True); return i
def delayed():
    """an hourglass running with fire"""
    i=Icon(focus=(256,380)); G=P("M130 74L382 74C382 180 306 206 290 256C306 306 382 332 382 438L130 438C130 332 206 306 222 256C206 206 130 180 130 74Z")
    i.add(G,['ice','ice','sky','aqua'],[L((100,256),(412,256))],group='sky'); I=G.buffer(-20)
    i.add(I,['purple','violet'],[L((256,60),(256,460))],group='violet')
    i.add(I.intersection(box(90,150,420,256)),['gold','amber'],[L((256,130),(256,270))],group='amber')
    i.add(I.intersection(S([(256,250,1),(272,300),(330,350),(400,400,1),(400,460,1),(110,460,1),(110,400,1),(182,350),(240,300)])),['amber','flame'],[L((256,280),(170,440)),L((256,280),(342,440))],group='amber'); i.add(circ(256,376,36),'cream',group='cream')
    for y in(52,460): i.add(S([(86,y-32,1),(426,y-32,1),(434,y),(426,y+32,1),(86,y+32,1),(78,y)]),['straw','gold','amber'],[L((190,y-50),(190,y+50)),L((322,y-50),(322,y+50))],group='gold')
    under(i,flame(outer=('flame','ruby','ruby','wine'),mid=('flame','ruby'),core=('amber','amber')),256,200,640); return i
def divine():
    """a fist lifts the blade and the light of heaven answers"""
    i=Icon(focus=(256,130)); c=(256,186)
    i.put(sword(blade=('cream','ice','sky','azure','azure'),hilt=('gold','amber'),grip='wine'),256,250,500)
    i.put(fist(('bronze','cocoa'),'azure'),256,424,190,cuts=False)
    under(i,Part().add(star(*c,120,120,12),['cream','straw','straw','gold'],rays(*c,range(0,360,30))),*c,250)
    under(i,Part().add(star(*c,236,128,12),['gold','amber','gold','amber','flame'],rays(*c,range(-75,285,30)),group='gold'),*c,472); return i
def divword():
    i=Icon(focus=(330,280)); i.add(circ(170,196,196).difference(circ(170,196,150)),['straw','gold','amber'],rays(170,196,[-170,-130,-95,-60,-25,120,160]),group='gold')
    i.put(shouter(skin=('tan','tan','bronze'),hair=('gold','amber'),cloth='cream'),170,300,400,cuts=None)
    for r,w,c in((70,40,['cream','straw']),(136,50,['straw','gold','gold']),(210,62,['gold','amber','amber'])): i.add(arc(262,342,r+36,-52,44,w),c,rays(262,342,[-18,12] if r>70 else [-2]),group='gold')
    i.put(spark(),454,120,120); return i
def quake():
    """the ground opens and a tower breaks"""
    i=Icon(focus=(256,400)); 
    i.add(S([(150,360,1),(256,330,1),(362,350,1),(330,520,1),(190,520,1)]),['cream','gold','amber','flame','ruby'],[L((256,300),(256,530)),L((120,430),(400,440))],group='amber')
    t=lambda g:move(tilt(g,-9,(200,360)),-24,0); u=lambda g:move(tilt(g,17,(330,360)),40,-6); st=['cream','fog','stone','rock']
    W=unary_union([box(150,90,350,390),box(130,60,370,120)]+[box(x,10,x+48,80) for x in(130,226,322)]); K=Polygon([(100,-50),(262,-50),(238,60),(276,120),(232,190),(270,260),(236,330),(256,420),(100,420)])
    cr=[line((100,120),(400,120)),L((100,210),(400,210)),L((100,300),(400,300)),L((190,120),(190,210)),L((310,210),(310,300)),L((186,300),(186,400))]
    i.add(t(W.intersection(K)),st,[t(l) for l in cr],group='stone'); i.add(u(W.difference(K)),['fog','stone','rock','storm'],[u(l) for l in cr],group='stone')
    i.add(t(S([(176,190,1),(176,164),(194,148),(212,164),(212,190,1)])),'gold',group='gold') if 0 else None
    i.add(Polygon([(-20,360),(90,340),(170,362),(196,400),(178,440),(214,520),(-20,520)]),['lime','copper','leather','brown'],[line((-30,404),(80,392),(200,404)),L((80,392),(70,530))],group='brown'); i.add(Polygon([(532,350),(430,336),(340,362),(316,400),(336,440),(300,520),(532,520)]),['copper','leather','brown','umber'],[line((310,404),(430,390),(540,400)),L((430,390),(440,530))],group='brown')
    i.paint_at((20,376),'leaf').paint_at((120,370),'leaf').paint_at((470,366),'emerald').paint_at((380,370),'leaf')
    for x,y,k,r in((266,26,54,20),(256,250,40,40),(470,250,56,14),(40,270,48,-20)): i.add(tilt(box(x-k/2,y-k/2,x+k/2,y+k*.4),r,(x,y)),'stone',group='stone')
    return i
def firebolt():
    """a bolt with its head ablaze, the fire torn back along the shaft"""
    i=Icon(focus=(370,140)); i.put(flame(),292,220,400,225)
    i.put(arrow(head=('cream','ice','sky'),shaft=('brown','umber'),feather=('azure','cobalt')),256,256,680,45); return i
G3={'grab':giant,'spinning-sword':arcsword,'spinning-blades':blades,'sword-spin':brand,'own-burning-hands':burnhands,'chain-lightning':chainbolt,'ice-spell-cast':icecone,'clockwork':clock,'primitive-torch':torch,'lantern-flame':lanternlights,
 'eclipse':eclipse,'sunbeams':daylight,'own-delayed-blast-fireball':delayed,'shining-sword':divine,'sonic-shout':divword,'quake-stomp':quake,'flaming-arrow':firebolt}
ICONS.update(G3)
