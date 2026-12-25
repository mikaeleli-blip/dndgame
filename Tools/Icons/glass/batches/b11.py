"""batch 11: rods, staves, wands, magic weapons, bags, belts, boots"""
from glass import *
from parts import *
A3=(-90,0,90,180)
def graft(i,o,x,y,size,rot=0):
    """panes of a finished icon go into another one"""
    x0,y0,x1,y1=o.bounds(); k=size/max(x1-x0,y1-y0)
    T=lambda g:AF.translate(AF.rotate(AF.scale(AF.translate(g,-(x0+x1)/2,-(y0+y1)/2),k,k,origin=(0,0)),rot,origin=(0,0)),x,y)
    U=T(unary_union([p.buffer(.4) for p,_,_ in o.p])); i.p=[(d,c,g) for p,c,g in i.p for d in polys(p.difference(U)) if d.area>150]
    i.p+=[(T(p),c,g) for p,c,g in o.p]; i.marks+=[(T(p),c) for p,c in o.marks]; return i
def plain(p):
    p.l=[(s,c,[],g) for s,c,_,g in p.l]; return p
def one(part,rot=38,focus=(300,170),**k):
    i=Icon(focus=focus); i.put(part,256,256,560,rot,**k); return i
def shaft(a,y0,y1,w=46,cols=('wood','brown','cocoa'),ts=(.3,.6,.85),wob=0,cap_=None):
    p=[(256,y0),(256+wob,(2*y0+y1)/3),(256-wob,(y0+2*y1)/3),(256,y1)]; a.add(tube(p,w),list(cols),across(p,ts,w*2.4),group=cols[0])
    if cap_: a.add(S([(256-w*.72,y1-34,1),(256+w*.72,y1-34,1),(256+w*.6,y1+22),(256,y1+40),(256-w*.6,y1+22)]),cap_,group='gold')
    return a
def ringband(a,y,w,h=30,col='gold'): return a.add(box(256-w/2,y-h/2,256+w/2,y+h/2).buffer(8).buffer(0),col,group='gold')
def sparks(i,pts,col=('cream','gold')):
    for k,(x,y,r) in enumerate(pts): i.add(star(x,y,r,r*.36),col[k%2],() ,group='gold')
    return i
# ---------------------------------------------------------------- rings
def heat_haze():
    """ring of warmth: a little sun set in gold"""
    i=Icon(focus=(256,170)); hoop=circ(256,400,150).difference(circ(256,400,90))
    i.add(hoop,['copper','flame','ruby','ruby','wine'],rays(256,400,[-40,-4,32,64,90,116,148,184,220]),group='ruby')
    i.put(burst(256,256,120,250,('gold','amber','flame','amber'),16,.75),256,160,400); i.add(circ(256,160,112),['cream','straw','gold'],[bow((120,150),(390,120),.16),bow((250,120),(290,330),.12)],group='gold'); return i
def skeleton_inside():
    """x-ray vision: the bones shine through the living hand that wears the ring"""
    sk=skeletal_hand(); U=unary_union([s for s,_,_,_ in sk.l]); fl=U.buffer(21)
    i=Icon(focus=(256,360)); i.add(unary_union([Polygon(p.exterior) for p in polys(fl)]),['sky','azure','cobalt','purple'],[line((60,180),(190,250),(330,240),(470,240)),L((60,420),(180,360)),L((330,330),(400,420))],group='azure')
    i.put(sk,(U.bounds[0]+U.bounds[2])/2,(U.bounds[1]+U.bounds[3])/2,max(U.bounds[2]-U.bounds[0],U.bounds[3]-U.bounds[1]))
    p=(309,170); g=tilt(box(p[0]-50,p[1]-17,p[0]+50,p[1]+17).buffer(6),14,p); i.add(g,'gold',group='gold'); i.add(tilt(Polygon([(p[0]-36,p[1]),(p[0],p[1]-38),(p[0]+36,p[1]),(p[0],p[1]+38)]),14,p),['rose','ruby'],[L((250,190),(370,150))],group='ruby'); return i
# ---------------------------------------------------------------- rods
def metal_bar():
    """immovable rod: fixed in the air by rings of force"""
    i=Icon(focus=(200,150)); r=38; T=lambda g:tilt(g,r)
    halo=[(150,118),(362,118)]
    E=lambda y,k:circ(256,y,k,k*.36).difference(circ(256,y,k-34,(k-34)*.26))
    for y,k in((190,158),(330,158)): i.add(T(E(y,k)),['ice','aqua','sky','violet'],[T(l) for l in rays(256,y,(20,160,200,340))],group='sky')
    a=Part(); a.add(box(208,0,304,512),['cream','ice','steel','slate','storm'],[L((240,-20),(240,540)),L((276,-20),(276,540)),L((190,150),(320,150)),L((190,256),(320,256)),L((190,370),(320,370))],group='steel')
    for y in(66,446): ringband(a,y,112,34,['gold','amber'])
    a.add(S([(222,-6,1),(290,-6,1),(284,-44),(256,-56),(228,-44)]),['rose','ruby'],[L((256,-80),(256,10))],group='ruby')
    i.put(a,256+15,256-20,570,r)
    for y,k in((190,158),(330,158)): i.add(T(E(y,k).intersection(box(0,y+6,512,y+99))),['ice','aqua','sky','violet'],[T(L((200,y+30),(190,y+90))),T(L((312,y+30),(322,y+90)))],group='sky')
    return i
def bird_scepter():
    """rod of alertness: a golden falcon that never sleeps"""
    a=Part(); shaft(a,290,600,48,('sky','azure','cobalt'),(.35,.68),cap_='gold')
    for f in(False,True): a.put(plain(wing(('cream','straw','gold','amber'))),256+(150 if f else -150),190,280,0,f)
    a.add(S([(210,150),(306,150),(330,230),(296,316,1),(256,340,1),(216,316,1),(182,230)]),['gold','amber','brown'],[line((180,220),(256,250),(340,220)),L((256,250),(256,360))],group='gold')
    a.add(S([(200,196),(168,120),(186,46,1),(214,30),(290,16),(352,52),(394,90),(414,150,1),(356,140),(334,160),(330,206,1),(256,226)]),['cream','straw','gold'],[line((160,120),(250,130),(330,150)),line((250,0),(262,70),(250,130))],group='gold')
    a.add(S([(336,52,1),(396,66),(436,112),(424,176,1),(398,134),(344,128,1)]),['amber','brown'],group='amber'); a.add(S([(244,74,1),(330,92,1),(306,118),(268,112)]),'ruby',group='ruby'); a.mark(tube([(222,62),(286,70),(344,92)],[10,16,10])); a.mark(circ(294,98,9)); ringband(a,336,86)
    return one(a,26,(300,130))
def mace_():
    a=Part(); shaft(a,210,500,44,('leather','brown','umber'),(.3,.48,.66,.84)); ringband(a,254,72); ringband(a,506,58); a.add(circ(256,548,36),['gold','amber'],[L((200,548),(310,548))],group='gold')
    for m in(0,1):
        f=mirror if m else (lambda g:g); c=('steel','slate') if not m else ('slate','storm')
        a.add(f(S([(250,14,1),(150,40),(76,110,1),(104,150),(96,190,1),(170,232),(250,244,1)])),list(c),[f(L((60,130),(260,130)))],group='steel')
        a.add(f(S([(252,10,1),(196,60),(164,124),(196,190),(252,244,1)])),['cream','ice'] if not m else ['steel','sky'],[f(L((150,130),(260,130)))],group='ice')
    a.add(S([(256,-12,1),(286,60),(292,124),(284,190),(256,252,1),(228,190),(220,124),(226,60)]),['cream','straw'],[L((200,128),(310,128))],group='cream')
    a.add(Polygon([(222,14),(256,-60),(290,14),(256,34)]),['gold','amber'],[L((256,-80),(256,60))],group='gold'); return a
def flanged_mace(): return one(mace_(),40,(330,140))
def queen_crown():
    """rod of rulership: a sceptre that wears a crown"""
    a=Part(); shaft(a,320,610,50,('violet','purple','indigo'),(.35,.68),cap_='gold'); ringband(a,470,66,24)
    a.add(S([(196,310,1),(316,310,1),(290,380),(222,380)]),['gold','amber'],[L((256,300),(256,400))],group='gold')
    a.add(circ(256,140,92),['pink','ruby','wine'],[bow((150,120),(360,120),.1),L((256,20),(256,140))],group='ruby')
    a.put(crown(stones=('azure','ruby','azure')),256,180,380); return one(a,30,(230,100))
def stone_throne():
    """rod of security: a safe paradise inside the crystal"""
    a=Part(); shaft(a,330,620,50,('gold','amber','brown'),(.35,.68),cap_='steel'); ringband(a,350,96,34,['gold','amber'])
    O=circ(256,170,170); a.add(O,['sky','ice','sky','azure'],rays(330,110,[-140,-60,20,110,150,190]),group='sky')
    a.add(circ(330,110,42),'cream',group='gold')
    a.add(S([(40,240,1),(150,214),(256,250),(360,206),(470,240,1),(470,400,1),(40,400,1)]).intersection(O),['lime','leaf','emerald'],[line((256,240),(230,300),(256,360)),line((60,290),(180,270),(240,300))],group='leaf')
    a.put(tree(),196,170,190)
    for m in(0,1): g=tube([(256,346),(140,330),(60,250),(52,150)],[40,44,34,8]); a.add(mirror(g) if m else g,['gold','amber'],[(mirror if m else (lambda q:q))(bow((90,340),(170,270)))],group='gold')
    return one(a,34,(340,130))
# ---------------------------------------------------------------- scrolls
def scroll_(mode):
    i=Icon(focus=(230,190)); T=lambda g:tilt(g,10)
    G=S([(92,70,1),(400,70,1),(392,190),(424,300),(404,440,1),(110,440,1),(126,320),(88,200)])
    i.add(T(G),['cream','paper','straw'],[T(bow((60,190),(440,190),.05)),T(bow((60,322),(450,322),-.05))],group='cream')
    if mode=='spell':
        c=T(Point(256,254)).coords[0]; i.add(circ(*c,98),['lilac','violet','purple'],rays(*c,range(-60,300,60)),group='violet'); i.add(star(*c,92,34,5,-80),['cream','gold','gold','amber'],rays(*c,[-80,-8,64,136,208]),group='gold')
    else:
        for y,x1 in((134,360),(168,330),(236,372),(270,350),(304,300),(376,250)): i.mark(T(tube([(136,y),(x1,y+2)],12)),'#7a3f2c')
    for y,s in((52,1),(462,-1)):
        x0,x1=(46,440) if s>0 else(72,470); i.add(T(tube([(x0,y),(x1,y)],76)),['cream','straw','gold','amber'],[T(L((x0+90,y-60),(x0+84,y+60))),T(L((x1-96,y-60),(x1-90,y+60))),T(L(((x0+x1)/2,y-60),((x0+x1)/2,y+60)))],group='straw')
        for x in((x0+4,),(x1-4,)): i.add(T(circ(*x,y,28,38)),'amber',group='amber'); i.mark(T(circ(*x,y,8,13)),'#643420')
    if mode!='spell': c=T(Point(356,398)).coords[0]; i.add(Polygon([(c[0]-34,c[1]),(c[0]-40,c[1]+100),(c[0]-6,c[1]+76),(c[0]+26,c[1]+104),(c[0]+30,c[1])]),['ruby','wine'],[L((c[0]-4,c[1]),(c[0]-6,c[1]+100))],group='ruby'); i.add(circ(*c,46),['rose','ruby','wine'],[bow((c[0]-60,c[1]),(c[0]+60,c[1]))],group='ruby')
    if mode=='spell': sparks(i,[(470,120,60),(30,350,46)])
    return i
def parchment():
    i=Icon(focus=(190,140)); T=lambda g:tilt(g,9)
    i.add(T(S([(96,20,1),(200,34),(300,16),(416,30,1),(406,150),(424,260),(410,356,1),(330,380),(300,480,1),(200,470),(98,486,1),(108,380),(88,260),(104,130)])),['cream','cream','paper','straw'],[T(bow((60,170),(450,170),.05)),T(bow((60,330),(330,330),-.04)),T(line((250,0),(262,90),(256,180)))],group='cream')
    i.add(T(S([(410,356,1),(372,392),(300,480,1),(312,420),(300,350,1),(360,366)])),['gold','amber'],[T(L((306,352),(372,430)))],group='amber'); return i
# ---------------------------------------------------------------- staves
def caduceus():
    """staff of healing: a blossoming staff with a heart of light"""
    a=Part(); shaft(a,250,640,46,('wood','brown','brown'),(.35,.7),10)
    for m in(0,1):
        g=tube([(256,330),(150,290),(90,180),(130,50)],[44,44,34,10]); f=mirror if m else (lambda q:q); a.add(f(g),['wood','brown'],[f(bow((70,250),(170,210)))],group='wood')
    a.put(leaf(('mint','leaf','emerald','moss')),60,70,170,-30); a.put(leaf(('lime','leaf','emerald','moss')),452,70,170,30); a.put(leaf(('mint','leaf','emerald','moss')),380,360,150,115); a.put(leaf(('mint','leaf','emerald','moss')),150,420,140,-115)
    a.put(heart(('pink','rose','ruby','ruby')),256,150,280); i=one(a,30,(300,110))
    for x,y,s in((60,130,40),(480,430,34),(110,40,26)): i.add(unary_union([box(x-s*.36,y-s,x+s*.36,y+s),box(x-s,y-s*.36,x+s,y+s*.36)]),'mint' if s<40 else 'cream',group='leaf')
    return i
def wizard_staff():
    """staff of power: great curl of wood around a burning blue star"""
    a=Part(); p=[(250,640),(262,500),(236,380),(256,290),(150,240),(100,130),(170,20),(300,-10),(400,60),(400,180),(340,240)]
    a.add(tube(p,[50,58,64,74,72,68,64,58,52,42,14]),['copper','wood','brown','cocoa'],across(p,[.12,.24,.36,.48,.58,.68,.78,.88],110),group='wood')
    a.add(circ(256,122,94),['ice','sky','azure','cobalt'],rays(256,122,[-60,0,60,120,180,240]),group='sky'); a.add(star(256,122,84,32,4),['cream','straw'],group='gold'); ringband(a,350,70,26); i=one(a,32,(330,150)); return sparks(i,[(90,120,56),(480,330,44)])
def bo():
    """quarterstaff, a fist holds it"""
    i=Icon(focus=(170,150)); a=Part(); shaft(a,-60,580,74,('copper','wood','brown'),(.12,.3,.7,.88))
    for y in(-50,570): a.add(box(204,y-54,308,y+54).buffer(8),['cream','steel','slate'],[L((180,y-14),(330,y-14)),L((180,y+20),(330,y+20))],group='steel')
    for y in(60,460): a.add(box(212,y-16,300,y+16).buffer(6),'gold',group='gold')
    p=[(262,262),(380,360),(500,470)]; i.add(tube(p,[90,120,150]),['azure','cobalt'],across(p,[.5,.78],200),group='azure'); i.put(a,256,256,680,45)
    i.put(fist(('tan','bronze'),None),262,262,196,-45); i.put(spark(),96,120,150,cuts=False); return i
def bee(cols=('straw','gold','amber'),w=('cream','ice','sky')):
    """insect from above, head up"""
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g); a.add(f(S([(236,210,1),(150,120),(40,90),(10,150),(60,220),(160,240)])),[w[0],w[1]],[f(line((236,215),(120,170),(0,140)))],group='ice'); a.add(f(S([(236,240,1),(140,250),(60,300),(80,350),(160,340)])),w[2],group='ice')
    a.add(S([(256,190),(326,240),(340,330),(300,430),(256,500,1),(212,430),(172,330),(186,240)]),[cols[0],'umber',cols[1],'umber',cols[2]],[bow((150,y),(360,y),-.06) for y in(262,312,366,416)],order=lambda q:q.centroid.y,group='gold') if 0 else None
    B=S([(256,190),(326,240),(340,330),(300,430),(256,510,1),(212,430),(172,330),(186,240)]); a.add(B,cols[1],group='gold')
    for y0,y1 in((262,312),(364,412)): a.add(B.intersection(box(100,y0,420,y1)),'umber',group='umber')
    a.add(circ(256,190,62,54),cols[2],group='gold'); a.add(circ(256,116,46,40),'umber',group='umber'); return a
def beehive():
    a=Part(); shaft(a,260,640,52,('wood','brown','cocoa'),(.4,.72),12)
    hx_=lambda x,y,r:Polygon([(x+r*math.cos(math.radians(30+60*k)),y+r*math.sin(math.radians(30+60*k))) for k in range(6)])
    C=[(256,150)]+[(256+118*math.cos(math.radians(60*k)),150+118*math.sin(math.radians(60*k))) for k in range(6)]
    a.add(unary_union([hx_(x,y,70) for x,y in C]).buffer(12),'brown',group='amber')
    for k,(x,y) in enumerate(C): a.add(hx_(x,y,62),('cream','amber','gold','straw','gold','amber','flame')[k],group='gold')
    i=one(a,34,(340,150)); i.put(bee(),110,130,220,-24); i.put(bee(),420,420,190,60); return i
def crescent_staff():
    """staff of the magi: moon, star and violet orb"""
    a=Part(); shaft(a,330,640,48,('violet','purple','indigo'),(.35,.68),cap_='gold'); ringband(a,420,64,22)
    M=circ(256,150,190).difference(circ(256,92,158)); a.add(M,['cream','straw','gold','gold','amber'],rays(256,92,[35,65,90,115,145]),group='gold')
    a.add(S([(206,322,1),(306,322,1),(284,384,1),(228,384,1)]),'amber',group='gold')
    a.add(circ(256,110,88),['pink','lilac','violet','purple'],[bow((150,90),(360,90),.14),bow((250,80),(290,220),.1),bow((250,90),(180,210),-.1)],group='violet'); i=one(a,32,(330,120)); return sparks(i,[(90,130,70),(470,400,54)])
def snake_totem():
    """staff of the python: wood becomes a living snake"""
    a=Part(); shaft(a,40,640,66,('copper','wood','brown'),(.2,.55,.8),cap_='gold')
    p=[(150,600),(250,560),(350,500),(256,430),(150,370),(256,300),(362,240),(280,160)]
    back=[(350,500),(362,240),(150,370)]
    def seg(q,w,c): a.add(tube(q,w),c,across(q,[.34,.67],110),group='leaf')
    seg([(140,590),(256,570),(366,510),(340,460)],[8,46,64,66],['emerald','leaf','emerald'])
    seg([(340,470),(256,440),(160,400),(150,340)],[60,70,72,68],['leaf','lime','leaf','emerald'])
    a.add(box(229,376,283,420),'brown')
    seg([(150,350),(256,320),(360,280),(372,200)],[66,72,72,68],['lime','leaf','emerald'])
    a.add(box(229,250,283,292),'wood')
    seg([(372,220),(350,110),(250,60)],[66,72,70],['lime','leaf'])
    a.add(tube([(120,50),(70,46),(30,14)],[16,14,8]).union(tube([(74,46),(36,76)],[14,8])),'ruby',group='ruby')
    a.add(S([(330,60),(300,-4),(210,-14),(120,24),(108,60),(150,96),(240,124),(320,120)]),['lime','lime','leaf'],[line((90,60),(200,64),(340,50))],group='leaf'); a.add(circ(214,24,22),'gold',group='gold'); a.mark(circ(212,24,7,15))
    return one(a,20,(180,110))
def tree_branch():
    """staff of the woodlands: a living staff"""
    a=Part(); p=[(262,650),(240,500),(272,360),(236,230),(290,120),(260,20)]; a.add(tube([(250,300),(360,220),(420,130)],[40,32,10]),'brown',group='wood'); a.add(tube([(256,430),(150,350),(90,340)],[38,28,10]),'wood',group='wood')
    a.add(tube(p,[46,52,56,52,44,16]),['copper','wood','brown','cocoa'],across(p,[.2,.4,.6,.8],110),group='wood')
    for x,y,s,r,c in((150,80,250,-40,0),(300,-20,210,8,1),(436,70,230,42,0),(60,330,220,-72,1),(440,300,210,92,1),(370,470,150,120,0),(150,230,150,-100,0)): a.put(leaf(('lime','leaf','emerald','moss') if c else ('straw','lime','leaf','emerald')),x,y,s,r)
    a.add(circ(262,196,30),'ruby',group='ruby'); a.add(circ(318,236,26),'rose',group='ruby'); return one(a,26,(230,130))
def skull_staff():
    """staff of withering"""
    a=Part(); 
    for m in(0,1): f=mirror if m else (lambda q:q); q=[(256,380),(90,330),(16,190),(70,50),(20,-60)]; a.add(f(tube(q,[50,66,60,40,5])),['lime','emerald','petrol'] if m else ['lime','leaf','emerald'],[f(l) for l in across(q,[.4,.62,.8],130)],group='emerald')
    shaft(a,300,650,50,('violet','purple','indigo'),(.35,.68),14); a.put(skull(eyes='lime'),256,150,330); ringband(a,350,96,34,['fog','slate']); return one(a,30,(300,150))
# ---------------------------------------------------------------- wands
def stick(a,y0,y1,w=(34,54),cols=('wood','brown','cocoa'),b='gold'):
    p=[(256,y0),(256,y1)]; a.add(tube(p,list(w)),list(cols),across(p,[.3,.62],120),group=cols[0]); ringband(a,y0+(y1-y0)*.45,60,24,b); ringband(a,y1-6,70,28,b); return a
def wand_fireballs():
    i=Icon(focus=(330,170)); a=stick(Part(),0,360,(36,62),('leather','brown','umber')); i.put(a,140,400,380,42); i.put(comet(),340,190,380,flip=False,rot=0)
    return i
def missile_swarm():
    """wand that lets three darts of force fly"""
    i=Icon(focus=(400,60)); i.put(stick(Part(),0,360,(46,72),('copper','brown','umber')),120,420,330,45)
    for x,y,k in((236,70,1),(440,60,1.15),(460,280,1)):
        T=lambda a,b:(x+(a+b)*.7071*k,y+(b-a)*.7071*k); q=[T(-230,34),T(-170,-14),T(-90,8),T(0,0)]
        i.add(tube(q,[4,38*k,62*k,74*k]),['ice','sky','lilac','violet','purple'],across(q,[.28,.52,.76],150),order=lambda g:g.centroid.y-g.centroid.x,group='violet')
        i.add(S([(*T(92,0),1),T(40,44),(*T(-26,62),1),T(-10,0),(*T(-26,-62),1),T(40,-44)]),['cream','ice'],[LineString([T(-60,0),T(120,0)])],group='cream')
    i.add(star(228,312,80,30),['gold'],group='gold'); return i
def secret_door():
    """a piece of wall swings open and light falls out"""
    i=Icon(focus=(230,300)); W=S([(36,500,1),(30,40,1),(120,22),(300,30),(478,36,1),(482,500,1)])
    ys=[130,226,322,414]; ln=[line((0,y),(256,y+5),(520,y-3)) for y in ys]
    for k,(a,b) in enumerate(zip([10]+ys,ys+[510])): ln+=[L((x+(50 if k%2 else 0),a-4 if k else -10),(x+(50 if k%2 else 0),b+4)) for x in(110,230,350,440)]
    i.add(W,['fog','stone','rock','storm','rock'],ln,group='stone')
    D=S([(130,512,1),(130,220),(230,120),(340,220),(340,512,1)]); i.add(D,['cream','straw','gold','amber'],rays(150,330,[-60,-28,4,34,60]),group='gold')
    i.add(S([(256,520,1),(250,240),(320,130),(440,190),(452,540,1)]),['stone','slate','storm','rock'],[line((240,256),(330,246),(460,254)),line((240,352),(340,350),(460,366)),line((240,440),(340,446),(460,468)),L((330,246),(332,350)),L((376,250),(378,130)),L((380,350),(384,460))],group='rock'); i.add(circ(296,398,22),'gold',group='gold'); return i
def orb_wand(col=('cream','rose','ruby','wine'),n=0,g='ruby'):
    """wand of the war mage: a battle orb in steel claws"""
    a=Part(); stick(a,280,650,(48,66),('slate','storm','navy')); 
    a.add(circ(256,130,120),list(col[1:]),[bow((120,110),(400,90),.12),bow((250,90),(300,270),.1)],group=g); a.add(S([(176,110),(190,60),(240,36),(250,58),(214,84),(200,124)]),'cream',group=g)
    for m in(0,1):
        f=mirror if m else (lambda q:q); a.add(f(P("M250 330C130 320 70 230 84 110C92 60 110 30 146 0C128 60 128 110 146 160C166 214 210 240 256 250Z")),['cream','steel','slate'] if not m else ['steel','slate','storm'],[f(bow((60,170),(170,150))),f(bow((110,300),(190,220)))],group='steel')
    a.add(Polygon([(256,196),(298,266),(256,346),(214,266)]),['gold','amber'],[L((256,180),(256,360))],group='gold'); i=one(a,38,(320,140))
    return sparks(i,[(110,130,66),(250,50,50),(450,400,58)][:n] if n else [])
def fairy_wand():
    """wand of wonder: anything may come out"""
    i=Icon(focus=(330,180)); i.put(stick(Part(),0,360,(36,58),('lilac','violet','purple')),130,406,370,42)
    for p,c in(([(330,190),(180,180),(110,90),(170,20)],('pink','magenta')),([(330,190),(440,300),(410,420),(320,440)],('aqua','teal'))): i.add(tube(p,[70,56,44,8]),[*c],across(p,[.4,.62,.82],110),group=c[1])
    i.put(star5(('cream','straw','gold','amber')),336,176,320,14)
    i.add(circ(60,170,30),'lime',group='leaf'); i.add(circ(430,470,28),'rose',group='ruby'); i.add(circ(486,360,26),'gold',group='gold'); i.add(star(230,490,46,16),'aqua',group='teal'); return i
def yew_wand():
    a=Part(); p=[(256,600),(240,420),(270,240),(250,60)]; a.add(tube(p,[66,58,48,20]),['copper','wood','brown','cocoa'],across(p,[.25,.5,.75],110),group='wood')
    for x,y,s,r in((170,150,200,-46),(346,110,200,40),(150,300,160,-70),(360,280,170,70)): a.put(leaf(('lime','leaf','emerald','moss')),x,y,s,r)
    a.add(circ(236,200,28),'ruby',group='ruby'); a.add(circ(290,176,26),'rose',group='ruby'); ringband(a,470,76,26); return one(a,34,(300,150))
# ---------------------------------------------------------------- weapons
def battered_axe():
    """berserker axe: notched by rage, red to the edge"""
    a=Part(); p=[(262,20),(252,300),(262,620)]; a.add(tube(p,[44,46,56]),['wood','brown','cocoa'],across(p,[.45,.6,.75,.9],110),group='wood')
    a.add(S([(236,60,1),(190,40),(120,10,1),(140,110),(110,200,1),(190,180),(236,190,1)]),['steel','slate'],[L((120,110),(240,120))],group='steel')
    B=S([(280,60,1),(340,50),(430,-20,1),(500,60),(520,140),(490,250),(420,320,1),(350,220),(280,200,1)]); N=unary_union([Polygon([(540,40),(462,56),(530,84)]),Polygon([(560,150),(474,150),(550,186)]),Polygon([(520,262),(440,230),(490,300)])])
    a.add(B.difference(N),['cream','ice','steel','slate'],[line((270,130),(400,130),(480,120)),L((330,130),(320,240)),L((360,30),(366,130))],group='ice')
    a.add(B.difference(grow(B,.80,(270,130))).difference(N).intersection(box(400,-40,560,340)),['rose','ruby','ruby','wine'],[L((420,60),(560,30)),L((420,180),(560,220))],group='ruby')
    a.add(S([(222,44,1),(296,44,1),(296,216,1),(222,216,1)]),['gold','amber'],[L((200,130),(310,130))],group='gold')
    i=Icon(focus=(330,130)); 
    i.put(flame(core=('gold','straw')),300,190,470,14)
    i.put(a,256,256,600,34); return i
def drip(i,x,y,l,w=34,cols=('lime','leaf','emerald')):
    i.add(unary_union([tube([(x,y),(x+2,y+l*.5),(x,y+l)],[w*.8,w*.5,w*.75]),circ(x,y+l,w*.62,w*.75)]),cols[1],group='leaf')
def dripping_blade():
    """dagger of venom"""
    i=Icon(focus=(330,150)); T=lambda g:tilt(g,52)
    for x,y,l,w in((250,330,110,50),(330,250,170,58),(410,190,90,46)): drip(i,x,y,l,w)
    i.put(dagger(blade=('cream','lime','leaf','emerald'),hilt=('violet','purple'),grip='indigo'),240,250,600,52,col={'ice':'leaf'})
    for x,y,s in((250,520,70),(420,370,64)): i.add(AF.translate(grow(drop().l[0][0],s/500),x-256,y-256),'lime',group='leaf')
    return i
def sword_hilt():
    """defender: the blade that is also a shield"""
    i=Icon(focus=(200,130)); i.put(shield(charge=None,rim=('straw','gold','amber'),field=('ice','sky','azure','cobalt','azure','cobalt')),256,270,440,-8); i.put(sword(blade=('cream','ice','steel','steel','slate'),hilt=('straw','gold','amber'),grip='ruby'),262,250,600,38); return i
def dwarf_hammer(gem='ruby'):
    a=Part(); p=[(256,120),(256,560)]; a.add(tube(p,[52,60]),['copper','leather','brown'],across(p,[.35,.52,.69,.86],110),group='wood'); a.add(box(218,540,294,590).buffer(8),['gold','amber'],[L((256,500),(256,640))],group='gold')
    a.add(S([(60,40,1),(100,0,1),(412,0,1),(452,40,1),(452,180,1),(412,220,1),(100,220,1),(60,180,1)]),['cream','steel','steel','slate','storm'],[L((166,-20),(166,240)),L((346,-20),(346,240)),L((40,110),(166,110)),L((346,110),(470,110))],group='steel')
    a.add(S([(166,-20,1),(346,-20,1),(330,110),(346,240,1),(166,240,1),(182,110)]),['straw','gold','amber'],[L((256,-40),(256,260)),L((150,110),(360,110))],group='gold'); return a.add(Polygon([(256,44),(308,110),(256,176),(204,110)]),[gem,'wine'] if gem=='ruby' else gem,[L((190,110),(320,110))],group=gem)
def thor_hammer():
    """dwarven thrower: it flies, streaks of light behind it"""
    i=Icon(focus=(330,150)); i.put(dwarf_hammer(),290,226,520,45)
    for (x0,y0),(x1,y1),w,c in(((180,130),(20,290),52,['straw','gold','amber']),((390,350),(200,510),52,['gold','amber','flame'])):
        q=[(x0,y0),((x0+x1)/2-6,(y0+y1)/2-6),(x1,y1)]; i.behind(tube(q,[4,w*1.15,4]),c,across(q,[.36,.64],110),group='gold')
    for x,y in((40,150),(440,470)): i.put(spark(),x,y,90,cuts=False)
    return i
def frost_brand():
    i=Icon(focus=(250,170)); i.put(snowflake(('ice','sky','azure')),130,150,280,12); a=Part()
    a.add(Polygon([(256,-60),(312,40),(296,90),(340,130),(302,190),(322,240),(300,390),(256,390)]),['ice','sky','azure','cobalt'],[L((256,60),(320,80)),L((256,180),(330,180)),L((256,290),(330,300))],group='sky')
    a.add(Polygon([(256,-60),(200,50),(218,100),(170,150),(210,200),(190,250),(212,390),(256,390)]),['cream','ice','ice','sky'],[L((190,110),(256,90)),L((180,210),(256,220)),L((180,310),(256,300))],group='sky')
    for m in(0,1):
        f=mirror if m else (lambda g:g); a.add(f(Polygon([(262,376),(190,360),(90,300),(120,390),(180,430),(262,430)])),['sky','azure'] if not m else ['azure','cobalt'],[f(L((180,340),(170,440)))],group='azure')
    a.add(Polygon([(256,350),(292,400),(256,450),(220,400)]),'cream',group='cream'); a.add(box(232,440,280,556),['violet','purple'],[bow((220,480),(290,470)),bow((220,520),(290,510))],group='purple'); a.add(Polygon([(256,540),(294,580),(256,630),(218,580)]),['ice','sky'],[L((256,530),(256,640))],group='sky')
    i.put(a,280,270,600,38); i.put(snowflake(('ice','sky','azure')),430,400,170,0,cuts=False); return i
def hammer_bolts():
    i=Icon(focus=(230,170)); 
    for x,y,s,r in((440,130,330,-14),(430,420,240,-40),(60,400,250,28)): i.put(bolt(),x,y,s,r)
    a=Part(); p=[(256,150),(256,580)]; a.add(tube(p,[48,54]),['violet','purple','indigo'],across(p,[.35,.55,.75],110),group='purple'); a.add(circ(256,596,40),['gold','amber'],[L((200,596),(310,596))],group='gold')
    a.add(S([(40,-10,1),(120,10),(256,20),(392,10),(472,-10,1),(480,110),(472,230,1),(392,210),(256,200),(120,210),(40,230,1),(32,110)]),['cream','ice','sky','azure','cobalt','cobalt'],[bow((130,-10),(130,230),.08),bow((382,-10),(382,230),-.08),line((20,110),(256,110),(500,110))],group='azure')
    a.add(box(190,-8,322,226).buffer(8),['gold','amber'],group='gold'); a.add(grow(bolt().l[0][0],.40,(256,256)),'cream',group='cream') if 0 else None
    b=AF.translate(grow(bolt().l[0][0],.40,(261,256)),-5,-147); a.add(b,'cream',group='cream'); i.put(a,220,240,500,-26); return i
def thunder_blade():
    """javelin of lightning: thrown, it turns into a bolt"""
    a=Part(); z=[(214,640),(330,452),(262,462),(350,300),(268,312),(290,150),(222,150),(196,350),(262,340),(170,500),(250,494)]
    a.add(Polygon(z),['cream','straw','gold','amber'],[L((190,320),(330,310)),L((262,462),(240,420)),L((180,480),(340,460)),L((210,400),(320,390)),L((200,230),(300,230))],group='gold')
    a.add(S([(256,-90,1),(180,30),(160,110),(226,190,1),(256,190,1)]),['cream','ice'],[L((150,70),(256,70))],group='ice'); a.add(S([(256,-90,1),(332,30),(352,110),(286,190,1),(256,190,1)]),['sky','azure'],[L((360,70),(256,70))],group='ice'); a.add(box(214,176,298,212).buffer(6),'violet',group='violet')
    i=Icon(focus=(330,150)); i.put(branch((200,60),(20,250),44,cols=('lilac','violet'),seed=3),110,150,250); i.put(branch((480,250),(330,470),44,cols=('lilac','violet'),seed=5),420,370,250); i.put(a,256,256,640,42); return i
def winged_scepter():
    """mace of disruption: undead turn to dust in its light"""
    a=Part(); shaft(a,300,640,50,('cream','straw','gold'),(.3,.55,.8),cap_='amber')
    for f in(False,True): a.put(plain(wing(('cream','ice','sky','azure'))),256+(170 if f else -170),220,300,0,f)
    a.put(burst(256,256,120,250,('gold','amber'),8,.9),256,150,330); a.add(circ(256,150,96),['cream','straw','gold'],[bow((140,150),(370,130),.14),bow((250,130),(280,270),.1)],group='gold'); ringband(a,346,96,34,'amber'); return one(a,28,(320,110))
def rod():
    """a caster's rod"""
    a=Part(); shaft(a,250,600,66,('violet','purple','purple','indigo'),(.3,.5,.7)); ringband(a,300,100,34); ringband(a,440,92,26); a.add(S([(206,586,1),(306,586,1),(290,650),(256,672),(222,650)]),['gold','amber'],[L((256,570),(256,690))],group='gold')
    a.put(shard(('cream','ice','aqua','teal','petrol')),256,110,350)
    for m in(0,1): g=tube([(250,290),(160,240),(150,130),(190,60)],[44,46,34,8]); f=mirror if m else (lambda q:q); a.add(f(g),['gold','amber'],[f(bow((130,190),(190,170)))],group='gold')
    return sparks(one(a,40,(330,130)),[(150,130,70),(440,390,58)])
def mace_head():
    """mace of smiting: iron spikes that shatter constructs"""
    i=Icon(focus=(300,190)); i.put(burst(256,256,90,250,('straw','gold','amber','flame'),14,.8),330,180,470); a=Part(); shaft(a,240,640,54,('leather','brown','umber'),(.35,.55,.75),cap_='steel')
    c=(256,150)
    for k in range(8):
        t=k*45+22; a.add(AF.rotate(Polygon([(222,60),(256,-58),(290,60)]),t,origin=c),'cream' if k in(0,5,6,7) else 'steel',group='ice')
    a.add(circ(*c,122),['ice','steel','slate','storm'],[bow((120,150),(400,150),.12),bow((256,20),(256,290),.12)],group='steel'); a.add(Polygon([(256,104),(296,150),(256,196),(216,150)]),'gold',group='gold'); ringband(a,290,84,30); i.put(a,236,276,560,38)
    for x,y,s in((60,150,44),(470,400,50),(400,480,32)): i.add(Polygon([(x-s,y),(x-s*.2,y-s),(x+s,y-s*.3),(x+s*.5,y+s),(x-s*.6,y+s*.7)]),'stone',group='stone')
    return i
def bone_mace():
    """mace of terror: a screaming horned skull on a bone"""
    a=Part(); a.add(unary_union([tube([(256,300),(250,450),(256,590)],[62,54,64]),circ(222,604,40),circ(292,604,40)]).buffer(6).buffer(-6),['cream','bone','straw'],[bow((200,440),(310,440)),bow((200,520),(310,520))],group='cream')
    for m in(0,1):
        f=mirror if m else (lambda q:q); q=[(170,90),(60,90),(-10,10),(20,-110)]; a.add(f(tube(q,[84,84,60,5])),['violet','violet','purple'],[f(l) for l in across(q,[.3,.55,.78],130)],group='violet')
    a.add(S([(160,220),(352,220),(330,350),(290,386,1),(222,386,1),(182,350)]),'wine',group='wine')
    a.add(S([(140,220,1),(180,300),(210,340,1),(302,340,1),(332,300),(372,220,1),(362,350),(310,408,1),(202,408,1),(150,350)]),['cream','bone'],[L((256,330),(256,420))],group='cream')
    for x in(200,256,312): a.add(Polygon([(x-20,350),(x,300),(x+20,350)]),'cream',group='cream')
    a.put(skull(eyes='magenta',jaw=False),256,120,300); ringband(a,420,90,32,'violet')
    i=Icon(focus=(300,150)); i.put(a,256,256,600,26); return i
def cat_():
    """nine lives stealer: the blade and the cat with nine lives"""
    i=Icon(focus=(200,160)); i.put(sword(blade=('cream','ice','steel','sky','azure'),grip='ruby'),256,250,660,40)
    q=[(330,470),(450,460),(470,360),(420,310),(440,250)]; i.add(tube(q,[56,54,48,40,16]),['violet','purple','indigo'],across(q,[.3,.55,.78],110),group='purple')
    i.add(S([(190,250),(120,330),(90,440),(110,500,1),(390,500,1),(396,420),(340,320),(290,250)]),['lilac','violet','purple','indigo'],[line((170,300),(190,400),(180,520)),line((320,290),(290,400),(310,520)),line((190,400),(240,420),(290,400))],group='violet')
    i.add(S([(120,40,1),(180,84),(240,80),(310,84),(370,40,1),(376,150),(350,236),(296,276),(240,286),(190,276),(140,236),(112,150)]),['lilac','violet','violet','purple'],[line((245,60),(236,150),(244,196)),line((90,170),(180,140),(236,150),(310,140),(400,170)),line((130,250),(200,230),(244,196),(290,230),(360,250))],group='violet')
    for m in(-1,1): i.add(S([(244+m*24,190),(244+m*56,148),(244+m*106,150,1),(244+m*88,196),(244+m*54,212)]),'gold',group='gold'); i.mark(circ(244+m*64,178,8,24)); i.add(Polygon([(244+m*110,64),(244+m*106,112),(244+m*70,96)]),'pink',group='pink')
    i.add(Polygon([(224,214),(264,214),(244,240)]),'pink',group='pink'); i.mark(tube([(212,256),(244,248),(276,256)],9)); return i
def bowman():
    """oathbow: one sworn enemy, one arrow"""
    a=Part(); s='#cfd8ee'; a.add(tube([(150,-60),(20,256)],14).union(tube([(20,256),(150,572)],14)),s,group='ice')
    p=[(150,-70),(230,-30),(330,70),(330,170),(366,256),(330,342),(330,442),(230,542),(150,582)]; a.add(tube(p,[8,44,62,54,58,54,62,44,8]),['lime','leaf','emerald','moss'],across(p,[.17,.31,.43,.57,.69,.83],120),group='leaf')
    for m in(0,1):
        f=(lambda g:AF.scale(g,1,-1,origin=(256,256))) if m else (lambda g:g); a.add(f(S([(350,40,1),(420,10),(470,50,1),(420,90),(352,100,1)])),['gold','amber'],[f(L((340,70),(480,50)))],group='gold')
    a.add(box(334,214,390,298).buffer(6),'ruby',group='ruby')
    a.add(tube([(20,256),(500,256)],26),['wood','brown'],[L((180,220),(180,300)),L((420,220),(420,300))],group='wood')
    a.add(Polygon([(610,256),(470,190),(500,256)]),'cream',group='gold'); a.add(Polygon([(610,256),(470,322),(500,256)]),'gold',group='gold')
    for m in(-1,1): a.add(Polygon([(24,256),(-20,256+m*48),(80,256+m*48),(130,256)]),['rose','ruby'][m>0],[L((40,256+m*60),(90,256))],group='ruby')
    return one(a,-40,(380,120))
def curved(cols=('cream','ice','steel','sky','azure'),hilt=('straw','gold','amber'),grip='ruby'):
    """scimitar, point up, edge right"""
    a=Part(); B=S([(224,430,1),(210,320),(214,200),(190,60),(130,-80,1),(270,-10),(350,120),(344,280),(290,430,1)]); a.add(B,list(cols[2:]),[bow((190,300),(360,320)),bow((190,170),(370,180)),bow((180,50),(330,30))],group='steel')
    e=B.intersection(AF.translate(B,56,20)); a.add(B.difference(e).buffer(-2).buffer(2),cols[2]) if 0 else None
    a.add(B.difference(AF.translate(B,-52,16)),list(cols[:2]),[bow((280,300),(370,320)),bow((280,150),(380,150))],group='ice')
    a.add(S([(150,420,1),(256,440),(330,424),(390,380,1),(384,452),(300,484),(200,476)]),list(hilt),[L((220,410),(214,490)),L((310,410),(316,490))],group='gold'); a.add(S([(232,470,1),(286,470,1),(296,550),(270,620,1),(212,616,1),(236,550)]),[grip,'wine'] if grip=='ruby' else grip,[bow((210,530),(310,510)),bow((210,580),(310,570))],group=grip); return a.add(circ(236,634,36),'gold',group='gold')
def saber_slash():
    """a scimitar's cut, so fast that the air shines"""
    i=Icon(focus=(330,110))
    i.add(P("M330 0C500 60 590 250 500 480C480 540 440 580 390 600C470 440 460 250 300 120Z"),['cream','straw','gold','amber','flame'],rays(120,330,[-42,-20,2,22]),group='gold')
    i.add(P("M290 190C380 260 410 380 330 540C320 430 290 360 220 310Z"),['gold','amber','flame'],rays(120,330,[-6,22]),group='amber')
    i.put(curved(),190,270,620,24); return i
def quick_slash():
    """sword of sharpness: cuts a shield clean in two"""
    i=Icon(focus=(200,140)); s=Icon(); s.put(round_shield(rim=('gold','amber'),field=('azure','cobalt')),256,256,460); a=math.radians(42); n=(math.cos(a),math.sin(a))
    for m in(-1,1):
        H=AF.rotate(box(256+(16 if m>0 else -900),-900,256+(900 if m>0 else -16),900),42,origin=(256,256)); o=Icon(); o.p=[(q,c,g) for p,c,g in s.p for q in polys(p.intersection(H)) if q.area>300]; sl=m*46
        T=lambda g:AF.rotate(AF.translate(g,m*n[0]*78+m*n[1]*20,m*n[1]*78-m*n[0]*20),m*13,origin=(256+100,256-100)); i.p+=[(T(p),c,g) for p,c,g in o.p]
    i.put(sword(blade=('cream','cream','ice','steel','sky'),grip='violet'),256,256,640,42,cuts=None); return i
def sword_wound():
    """sword of wounding: the cut that will not close"""
    i=Icon(focus=(300,170)); T=lambda g:tilt(g,40)
    i.add(S([(0,60,1),(150,120),(230,130,1),(270,170),(350,220,1),(370,300),(500,440,1),(370,390),(340,350,1),(260,330),(230,280,1),(140,250),(110,190,1)]),['rose','ruby','ruby','wine'],[line((-20,40),(240,220),(520,460)),L((250,100),(180,300)),L((380,230),(300,400))],group='ruby')
    i.put(sword(blade=('cream','ice','steel','steel','slate'),grip='indigo'),280,236,640,40)
    d=drop(('cream','rose','ruby','wine'))
    for x,y,s in((150,440,150),(250,520,110),(400,520,100)): i.put(d,x,y,s,0,cuts=False)
    return i
def fish(a,x,y,s,r,flip=False,cols=('straw','amber','flame','ruby')):
    p=Part(); p.add(S([(60,150),(130,190),(90,256,1),(120,320),(50,370,1),(30,260)]),[cols[2],cols[3]],[L((20,256),(120,256))],group=cols[2]); p.add(S([(200,170,1),(260,90),(360,130),(330,190,1)]),cols[3],group=cols[2])
    p.add(S([(96,256),(220,160),(360,160),(480,256),(360,350),(220,350)]),[cols[0],cols[1],cols[2]],[bow((210,120),(210,390),.1),bow((300,120),(300,390),.1),bow((376,120),(376,390),-.14)],group=cols[1]); p.add(circ(410,232,20),'night',group='night'); return a.put(p,x,y,s,r,flip)
def harpoon_trident():
    """trident of fish command"""
    i=Icon(focus=(300,130)); a=Part(); shaft(a,190,640,50,('aqua','teal','petrol'),(.4,.6,.8),cap_='gold')
    for m in(0,1):
        f=mirror if m else (lambda q:q); a.add(f(tube([(256,250),(150,220),(120,130),(140,20)],[52,52,46,40])),['gold','amber'],[f(bow((90,180),(180,150)))],group='gold'); a.add(f(Polygon([(140,-90),(82,30),(140,14),(200,40)])),['cream','straw'],[f(L((140,-100),(140,40)))],group='gold')
    a.add(tube([(256,250),(256,0)],48),['straw','gold'],[L((200,130),(300,130))],group='gold'); a.add(Polygon([(256,-160),(188,10),(256,-14),(324,10)]),['cream','straw'],[L((256,-170),(256,20))],group='gold'); ringband(a,256,90,34,'amber'); i.put(a,256,250,640,36)
    fish(i,370,390,290,-24,cols=('sky','azure','violet','purple')); fish(i,100,170,200,-24,cols=('peach','flame','ruby','wine')); return i
def serrated_slash():
    """vicious weapon: teeth on both edges"""
    a=Part(); n=5; Lp=[(256,-70)]; Rp=[(256,-70)]
    for k in range(n): y=20+k*78; Lp+=[(166-0*k,y+20),(206,y+34)]; Rp+=[(346,y+20),(306,y+34)]
    a.add(Polygon(Lp+[(206,420),(256,420)]),['cream','ice','steel','steel'],[L((150,60+k*78-6),(256,30+k*78)) for k in(1,3)],group='ice'); a.add(Polygon(Rp+[(306,420),(256,420)]),['steel','slate','storm'],[L((360,60+k*78-6),(256,30+k*78)) for k in(1,3)],group='slate')
    a.add(S([(256,40,1),(280,120),(274,410,1),(238,410,1),(232,120)]),['rose','ruby','wine'],[L((200,200),(300,200)),L((200,310),(300,310))],group='ruby')
    for m in(0,1): f=mirror if m else (lambda q:q); a.add(f(S([(262,410,1),(180,406),(80,340,1),(90,420),(150,460),(110,520,1),(200,480),(262,474,1)])),['gold','amber'] if not m else ['amber','brown'],[f(L((176,390),(180,500)))],group='gold')
    a.add(box(232,470,280,590),['purple','indigo'],[bow((220,510),(290,500)),bow((220,550),(290,540))],group='purple'); a.add(Polygon([(256,570),(300,614),(256,670),(212,614)]),['ruby','wine'],[L((256,560),(256,680))],group='ruby')
    i=Icon(focus=(320,140)); i.add(P("M20 60C190 30 400 140 470 470C440 420 400 380 380 380C380 340 360 310 330 300C330 260 300 230 270 224C264 190 230 170 200 170C180 130 120 80 20 60Z"),['gold','flame','ruby','wine'],rays(60,420,[-80,-62,-46,-30,-14]),group='ruby'); i.put(a,250,262,660,40); return i
def vorpal():
    """vorpal sword: off with the head"""
    i=Icon(focus=(230,330)); i.add(P("M-10 330C120 250 330 200 520 60C500 250 330 400 60 430C160 390 260 340 330 280C230 330 110 350 -10 330Z"),['aqua','mint','leaf','emerald'],rays(-100,560,[-54,-42,-32,-24]),group='leaf')
    i.put(helmet(plume=('rose','ruby','wine')),180,130,300,-24)
    i.put(sword(blade=('cream','cream','ice','aqua','teal'),hilt=('straw','gold','amber'),grip='violet'),270,350,640,64)
    return sparks(i,[(430,60,60)])
def swords_emblem(n=0,gem=('rose','ruby'),g='ruby'):
    """enchanted weapon: sword and axe, one gem of magic"""
    i=Icon(focus=(190,140)); i.put(axe(blade=('cream','steel','slate','storm'),haft=('copper','brown')),256,270,540,-40); i.put(sword(grip='azure'),256,270,600,42)
    c=(262,262); i.add(star(*c,96,44,8),['straw','gold','amber'],rays(*c,[0,90,180,270]),group='gold'); i.add(circ(*c,40),gem[1],group=g); i.add(circ(c[0]-10,c[1]-10,14),'cream',group=g)
    return sparks(i,[(256,-10,64),(30,300,58),(486,300,58)][:n])
# ---------------------------------------------------------------- wondrous things
def heart_necklace():
    """amulet of health"""
    i=Icon(focus=(200,230)); i.put(chain([(216,150),(110,110),(40,-40)],92,('straw','amber','gold')),120,60,250); i.put(chain([(296,150),(402,110),(472,-40)],92,('gold','amber','gold')),392,60,250)
    i.add(circ(256,140,44).difference(circ(256,140,20)),['gold','amber'],[L((200,140),(320,140))],group='gold'); H=AF.translate(AF.scale(heart().l[0][0],.86,.86),0,70)
    i.add(H.buffer(28),['straw','gold','gold','amber','amber'],rays(256,310,[-90,-40,10,55,90,125,170,220]),group='gold'); i.put(heart(('pink','rose','ruby','ruby','wine')),256,330,390); return i
def crab_():
    """apparatus of the crab: a brass crab with portholes"""
    i=Icon(focus=(200,200))
    for m in(0,1):
        f=mirror if m else (lambda q:q)
        for q in([(130,330),(50,300),(-20,390)],[(150,380),(80,390),(40,480)],[(190,410),(140,450),(130,520)]): i.add(f(tube(q,[46,42,10])),'brown' if m else 'copper',[f(l) for l in across(q,[.5],80)],group='copper')
        i.add(f(tube([(130,280),(50,220),(70,130)],[56,54,48])),['copper','brown'],[f(L((0,240),(110,190)))],group='copper')
        i.add(f(S([(40,150),(-10,60),(40,-40),(130,-70,1),(96,10),(110,40,1),(180,-30,1),(180,60),(130,140),(84,166)])),['straw','gold','amber'] if not m else ['gold','amber','brown'],[f(line((-20,60),(90,70),(200,60))),f(L((90,70),(80,180)))],group='gold')
        i.add(f(box(192,140,214,220)),'amber',group='gold')
        i.add(f(circ(203,130,30)),'cream',group='cream'); i.mark(f(circ(207,130,12)))
    i.add(S([(60,310),(110,220),(256,180),(402,220),(452,310),(400,410),(256,450),(112,410)]),['straw','gold','copper','amber','copper','brown'],[bow((60,310),(452,310),.02),L((256,170),(256,460)),line((150,190),(130,310),(170,440)),line((362,190),(382,310),(342,440))],group='gold')
    for x,y,w in((256,300,62),(136,312,34),(376,312,34)): i.add(circ(x,y,w+13),'brown',group='copper'); i.add(circ(x,y,w),['cream','aqua','teal'] if w>50 else 'aqua',[bow((x-90,y+20),(x+90,y-30),.15),L((x,y),(x+30,y+90))] if w>50 else (),group='teal')
    return i
def bag(cloth=('copper','leather','leather','brown'),rim=('copper','brown'),inside='night'):
    """open bag seen a little from above; mouth centre (256,190)"""
    b=Part(); b.add(S([(70,190,1),(442,190,1),(410,250),(470,370),(440,480),(256,510),(72,480),(42,370),(102,250)]),list(cloth),[line((160,180),(130,340),(150,520)),line((256,180),(250,340),(256,530)),line((352,180),(382,340),(362,520))],group=cloth[1])
    b.add(circ(256,190,206,66),list(rim),rays(256,190,[20,70,110,160,200,340]),group=rim[0]); b.add(circ(256,184,166,42),inside,group=inside); return b
def front(i,cloth,rope='gold'):
    """front lip and body of the bag, over whatever climbs out"""
    B=S([(56,300,1),(150,340),(256,352),(362,340),(456,300,1),(420,360),(476,460),(440,560),(256,590),(72,560),(36,460),(92,360)])
    i.add(B,list(cloth),[line((160,320),(130,450),(150,600)),line((256,330),(250,450),(256,610)),line((352,320),(382,450),(362,600))],group=cloth[1])
    q=[(50,296),(150,340),(256,352),(362,340),(462,296)]; i.add(tube(q,[44,50,52,50,44]),[cloth[0],cloth[-1]],across(q,[.25,.5,.75],90),group=cloth[1]); q=[(84,372),(160,400),(256,408),(352,400),(428,372)]; i.add(tube(q,26),[rope,'amber'],across(q,[.5],60),group='gold'); return i
def beans():
    """bag of beans: plant one and see"""
    i=Icon(focus=(230,150)); i.add(circ(256,296,204,70),'night',group='night')
    q=[(250,300),(300,200),(210,90),(290,-30),(380,-40),(380,30)]; 
    B=lambda x,y,s,r,c:(i.add(AF.translate(AF.rotate(AF.scale(S([(-60,0),(-40,-44),(10,-40),(52,-30),(64,10),(40,36),(10,14),(-16,22),(-40,34)]),s,s,origin=(0,0)),r,origin=(0,0)),x,y),c[0],group=c[1]),i.add(AF.translate(AF.rotate(AF.scale(S([(-44,-4),(-30,-30),(-8,-28),(-24,-6)]),s,s,origin=(0,0)),r,origin=(0,0)),x,y),'cream',group=c[1]) if s>1 else 0)
    i.add(tube(q,[48,46,40,32,22,8]),['lime','leaf','emerald'],across(q,[.2,.4,.6,.78],100),group='leaf'); i.put(leaf(),130,60,190,-62); i.put(leaf(),370,130,180,64); i.put(leaf(('straw','lime','leaf','emerald')),200,-60,150,-30)
    for x,y,s,r,c in((120,268,1.15,-20,('ruby','ruby')),(390,268,1.15,200,('violet','violet')),(210,290,1.2,15,('gold','gold')),(312,296,1.15,-15,('teal','teal'))): B(x,y,s,r,c)
    return front(i,('copper','leather','leather','brown'))
def devour():
    """bag of devouring: the mouth of the bag is a mouth"""
    i=Icon(focus=(200,140)); T=[(130,20),(60,-30,1),(180,-10),(256,-50,1),(332,-10),(452,-30,1),(382,20)]
    i.add(S([(110,60),(60,-20,1),(170,10),(210,-50,1),(270,0),(340,-50,1),(360,10),(456,-20,1),(404,60),(440,170),(500,320),(470,470),(256,512),(42,470),(12,320),(72,170)]),['lilac','violet','violet','purple','purple','indigo'],[line((170,-20),(150,100),(60,240),(80,500)),line((342,-20),(362,100),(452,240),(432,500)),line((0,350),(110,390),(256,400),(402,390),(512,350)),L((256,390),(256,520))],group='violet')
    q=[(110,70),(256,96),(402,70)]; i.add(tube(q,32),['gold','amber'],across(q,[.33,.66],70),group='gold')
    M=S([(76,250,1),(150,206),(256,196),(362,206),(436,250,1),(420,350),(340,420),(256,434),(172,420),(92,350)]); i.add(M,'night',group='night')
    q=[(256,340),(290,430),(370,480),(420,560)]; i.add(tube(q,[120,110,84,40]),['rose','ruby'],across(q,[.35,.65],150),group='ruby')
    tee=lambda x,y,w,h:Polygon([(x-w,y),(x+w,y),(x,y+h)])
    for x,y,h in((128,214,74),(192,196,92),(256,190,70),(320,196,92),(384,214,74)): i.add(tee(x,y,30,h),'cream',group='cream')
    for x,y,h in((130,392,-74),(192,426,-70),(388,388,-70)): i.add(tee(x,y,28,h),'straw',group='cream')
    for x,r_ in((170,14),(342,-14)): i.add(tilt(P(f"M{x-56} 150Q{x} 106 {x+56} 150Q{x} 186 {x-56} 150Z"),r_,(x,150)),'gold',group='gold'); i.mark(circ(x,149,8,19))
    return i
def rabbit_():
    """bag of tricks: who comes out today?"""
    i=Icon(focus=(230,130)); i.add(circ(256,296,204,70),'night',group='night')
    for m in(0,1):
        f=mirror if m else (lambda q:q); e=tube([(210,60),(170,-40),(150,-150)],[70,84,30]) if not m else tube([(210,60),(160,-20),(70,-60)],[70,84,30]); n=tube([(204,40),(172,-40),(154,-116)],[26,38,8]) if not m else tube([(200,30),(158,-14),(100,-44)],[26,38,8])
        i.add(f(e),['cream','fur'] if not m else ['fur','brown'],group='fur'); i.add(f(n),'rose',group='rose')
    i.add(S([(130,320),(150,240),(256,210),(362,240),(382,320),(256,370)]),['fur','brown'],[L((256,200),(256,380))],group='fur')
    i.add(S([(256,30),(340,56),(384,140),(360,220),(256,262),(152,220),(128,140),(172,56)]),['cream','fur','fur','brown'],[line((256,20),(240,90),(256,170)),line((110,170),(190,130),(256,170)),line((402,170),(322,130),(256,170))],group='fur')
    i.add(S([(256,150),(310,170),(326,216),(290,250),(256,246),(222,250),(186,216),(202,170)]),['cream','straw'],[L((256,190),(256,270))],group='cream')
    for m in(-1,1): i.add(circ(256+m*66,128,25,29),'night',group='night'); i.add(circ(256+m*66-8,118,10),'cream',group='cream')
    i.add(S([(228,166),(256,160),(284,166),(256,194,1)]),'rose',group='rose')
    front(i,('sky','azure','cobalt','cobalt'))
    for m in(-1,1): i.add(tube([(256+m*110,290),(256+m*112,346)],[62,58]),'cream',group='fur'); i.mark(L((256+m*102,350),(256+m*102,370)).buffer(4)); i.mark(L((256+m*122,350),(256+m*122,370)).buffer(4))
    return i
L=lambda *p:LineString(p)
def boar_():
    """bag of tricks, rust: a boar charges out"""
    i=Icon(focus=(230,120)); i.add(circ(256,296,204,70),'night',group='night')
    i.add(Polygon([(120,150),(90,60),(150,80),(160,-10),(212,40),(256,-60),(300,40),(352,-10),(362,80),(422,60),(392,150)]),['umber','brown','cocoa'],[L((212,40),(220,150)),L((300,40),(292,150)),L((150,80),(170,150)),L((362,80),(342,150))],group='umber')
    for m in(0,1): f=mirror if m else (lambda q:q); i.add(f(S([(150,120),(90,100),(30,20,1),(120,20),(196,70)])),['fur','brown'][m],group='fur'); i.add(f(Polygon([(130,92),(70,42),(130,46),(164,74)])),'rose',group='rose')
    i.add(S([(256,50),(350,80),(400,180),(370,300),(256,350),(142,300),(112,180),(162,80)]),['copper','fur','brown','brown','umber'],[line((256,30),(250,120),(256,200)),line((90,240),(180,210),(256,200)),line((422,240),(332,210),(256,200))],group='fur')
    for m in(-1,1): i.add(S([(256+m*40,160),(256+m*104,120,1),(256+m*106,156),(256+m*70,176)]),'gold',group='gold'); i.mark(circ(256+m*78,152,9,13)); i.mark(tube([(256+m*30,142),(256+m*120,104)],[17,10]))
    i.add(S([(256,196),(330,210),(350,264),(316,310),(256,318),(196,310),(162,264),(182,210)]),['peach','rose'],[bow((150,290),(362,290),.04)],group='rose')
    for m in(-1,1): i.mark(circ(256+m*36,254,13,19))
    for m in(0,1): f=mirror if m else (lambda q:q); i.add(f(P("M196 312C130 330 80 280 96 176C116 230 150 262 210 266Z")),'cream',[f(L((80,250),(180,240)))],group='cream')
    return front(i,('copper','flame','leather','brown'))
def tiger():
    """bag of tricks, tan: a tiger"""
    i=Icon(focus=(230,120)); i.add(circ(256,296,204,70),'night',group='night')
    f=[(lambda q:q),mirror]
    for g in f: i.add(g(circ(120,-6,56)),['gold','amber'],[g(L((60,-60),(180,60)))],group='amber'); i.add(g(circ(124,2,26)),'cocoa',group='umber')
    F=S([(256,-50),(350,-24),(420,70),(450,180,1),(420,190),(430,270,1),(370,290),(256,350),(142,290),(82,270,1),(92,190),(62,180,1),(92,70),(162,-24)]); i.add(F,['straw','gold','amber','amber','flame'],[line((256,-60),(250,40),(256,140)),line((60,130),(170,170),(256,140)),line((452,130),(342,170),(256,140))],group='amber')
    for g in f:
        for q in([(160,-24),(186,14),(228,26)],[(88,76),(130,84),(160,72)],[(70,160),(110,162),(140,186)],[(90,240),(124,226),(150,232)]): i.add(g(tube(q,[34,24,6])).intersection(F),'umber',group='umber')
        i.add(g(S([(256,196),(190,204),(150,250),(180,300),(256,320)])),'cream',group='cream'); i.add(g(P("M150 116Q200 74 232 142Q184 164 150 116Z")),'lime',group='leaf'); i.mark(g(circ(196,122,8,19))); i.mark(g(tube([(140,102),(190,82),(238,132)],[8,13,10])))
        i.add(g(Polygon([(214,282),(244,280),(226,334)])),'cream',group='cream')
    i.add(tube([(256,-40),(256,46)],[34,6]),'umber',group='umber'); i.add(S([(210,186,1),(302,186,1),(286,222),(256,242,1),(226,222)]),'rose',group='rose'); i.mark(tube([(196,272),(226,280),(256,250),(286,280),(316,272)],9)); i.mark(L((256,236),(256,256)).buffer(5))
    return front(i,('straw','tan','fur','brown'),'ruby')
def ball(i,x,y,r,cols=('cream','steel','slate','storm'),g='steel'):
    i.add(circ(x,y,r),list(cols[1:]),[bow((x-r*1.4,y+r*.3),(x+r*1.4,y-r*.2),.18)] if r>50 else (),group=g); i.add(tube([(x-r*.62,y+r*.02),(x-r*.46,y-r*.46),(x+r*.04,y-r*.62)],[r*.2,r*.36,r*.2]),cols[0],group=g)
def marbles():
    """steel ball bearings roll out of their pouch"""
    i=Icon(focus=(330,200)); T=lambda g:tilt(g,68,(170,200))
    s=Part(); i.put(sack(),170,190,400,-112) 
    for x,y,r in((330,330,66),(440,250,56),(440,400,72),(300,460,60),(190,430,48),(530,330,44)): ball(i,x,y,r)
    return i
def bead_force():
    """bead of force: a black pearl that bursts into a sphere"""
    i=Icon(focus=(210,190)); c=(256,256); i.put(burst(256,256,150,250,('ice','sky','lilac','violet'),12,.8),256,256,510)
    i.add(circ(*c,176),['ice','aqua','sky','azure','violet','sky'],rays(*c,[-120,-60,0,60,120,180]),group='sky'); ball(i,*c,112,('cream','lilac','violet','purple','indigo'),'violet'); return i
def dwarf():
    """a dwarf: beard first"""
    i=Icon(focus=(220,150)); f=[(lambda q:q),mirror]
    i.add(S([(100,190,1),(130,280),(60,330),(90,400),(130,400,1),(140,470),(200,470,1),(256,560,1),(312,470,1),(372,470),(382,400,1),(422,400),(452,330),(382,280),(412,190,1),(256,230)]),['gold','amber','copper','flame','leather','brown'],[line((90,250),(170,330),(130,420)),line((422,250),(342,330),(382,420)),line((200,250),(210,380),(196,490)),line((312,250),(302,380),(316,490)),bow((190,400),(322,400),.05)],group='amber')
    for g in f: i.add(g(circ(98,220,30,36)),'tan',group='peach')
    i.add(S([(120,130,1),(392,130,1),(396,240),(340,300),(256,310),(172,300),(116,240)]),['peach','peach','tan'],[line((100,240),(190,232),(256,200)),line((412,240),(322,232),(256,200))],group='peach')
    i.add(S([(96,150,1),(110,50),(190,-30),(256,-50),(322,-30),(402,50),(416,150,1)]),['cream','ice','steel','slate','storm'],[line((180,-40),(170,60),(176,160)),line((332,-40),(342,60),(336,160))],group='steel')
    i.add(S([(226,-70,1),(286,-70,1),(290,150,1),(256,190,1),(222,150,1)]),['straw','gold','amber'],[L((200,40),(310,40))],group='gold'); q=[(84,150),(170,134),(256,130),(342,134),(428,150)]; i.add(tube(q,46),['gold','amber','amber'],across(q,[.3,.7],90),group='gold'); i.add(Polygon([(256,96),(286,134),(256,172),(226,134)]),'azure',group='azure')
    for g in f: i.add(g(S([(132,196,1),(170,168),(240,196,1),(228,214),(170,204)])),'copper',group='amber'); i.mark(g(circ(188,224,12,13)))
    i.add(S([(256,196),(286,230),(304,272),(256,290),(208,272),(226,230)]),['rose','copper'],[L((256,240),(300,300))] if 0 else (),group='peach')
    for g in f: i.add(g(S([(262,284),(200,272),(130,300),(96,270,1),(110,340),(180,350),(262,320)])),'gold',[g(L((180,250),(176,370)))],group='amber'); i.add(g(box(134,404,200,436).buffer(6)),['straw','gold'],group='gold')
    W=lambda g:AF.scale(g,1.24,1,origin=(256,256)); i.p=[(W(p),c,g) for p,c,g in i.p]; i.marks=[(W(p),c) for p,c in i.marks]; return i
def belt(kind='fist'):
    """belt of giant strength; the buckle shows the giant"""
    K=dict(fist=(('copper','leather','brown'),('gold','amber'),'wine'),hill=(('lime','leaf','emerald','moss'),('copper','brown'),'moss'),stone=(('fog','stone','rock','storm'),('gold','amber'),'night'),frost=(('ice','sky','azure','cobalt'),('cream','steel'),'cobalt'),fire=(('amber','flame','ruby','wine'),('gold','amber'),'night'),cloud=(('cream','ice','fog','sky'),('straw','gold'),'azure'),storm=(('lilac','violet','purple','indigo'),('steel','slate'),'navy'))
    c,m,bg=K[kind]; i=Icon(focus=(210,190)); q=[(30,190),(100,90),(256,56),(412,90),(482,190)]; i.add(tube(q,[74,70,66,70,74]),c[-1],across(q,[.25,.5,.75],110),group=c[1])
    B=S([(-10,150,1),(60,190),(256,220),(452,190),(522,150,1),(516,330,1),(440,384),(256,410),(72,384),(-4,330,1)]); i.add(B,list(c),[L((60,140),(66,420)),L((130,140),(136,420)),L((382,140),(376,420)),L((452,140),(446,420))],group=c[1])
    e=S([(-10,150,1),(60,190),(256,220),(452,190),(522,150,1),(520,186,1),(452,226),(256,256),(60,226),(-8,186,1)])
    i.add(e,m[0],[L((60,140),(66,420)),L((452,140),(446,420))],group='gold'); i.add(AF.translate(e,0,154).intersection(B.buffer(3)),m[1],[L((60,140),(66,480)),L((452,140),(446,480))],group='gold')
    C=(256,300); i.add(circ(*C,168),list(m)*2,rays(*C,range(-112,248,45)),group='gold'); i.add(circ(*C,124),bg,group=bg)
    if kind=='fist': i.put(fist(cuff='gold'),256,300,196)
    if kind=='hill': i.put(fist(skin=('peach','tan'),cuff='gold'),256,300,196)
    if kind=='stone': R=S([(160,330,1),(186,250),(250,206,1),(318,226),(356,300,1),(330,372),(250,394,1),(180,376)]); i.add(R,['cream','fog','stone','rock'],[line((250,200),(240,290),(180,390)),line((240,290),(300,300),(370,290)),line((300,300),(290,350),(300,400))],group='stone')
    if kind=='frost': i.put(snowflake(('ice','sky','aqua')),256,300,216,cuts=False)
    if kind=='fire': i.put(flame(outer=('amber','flame'),mid=('gold','gold'),core=('cream','cream')),256,294,220,cuts=False)
    if kind=='cloud': i.put(cloud(),256,300,214)
    if kind=='storm': i.put(bolt(),256,300,222,6)
    return i
def elven_boot(a=None):
    a=Part(); a.add(S([(150,90,1),(330,70,1),(318,220),(330,310),(420,350),(500,340),(520,270),(490,230,1),(560,270),(550,390),(470,450,1),(140,450,1),(146,300)]),['lime','leaf','emerald','moss'],[line((130,210),(230,240),(340,200)),line((130,350),(230,320),(340,280)),line((350,290),(310,380),(320,470))],group='leaf')
    a.add(S([(130,440,1),(490,440,1),(450,490,1),(270,490,1),(250,470,1),(236,500,1),(130,500,1)]),['leather','brown'],[L((250,430),(250,520))],group='brown')
    for x,y,s,r in((170,60,170,-34),(310,50,170,34),(240,40,190,0)): a.put(leaf(('straw','gold','amber','brown')),x,y,s,r)
    a.add(tube([(140,130),(240,150),(336,116)],30),['copper','leather'],[L((240,120),(240,180))],group='copper'); a.add(circ(240,150,24),'ruby',group='ruby'); return a
def leather_boot():
    i=Icon(focus=(240,160)); i.put(elven_boot(),256,256,500); return i
def cobbler():
    """a boot on the last, hammer above"""
    i=Icon(focus=(230,170)); i.put(hammer(head=('cream','steel','slate')),360,170,400,38); i.put(boot(cols=('copper','leather','brown'),cuff='ruby'),210,290,420,-6)
    for y in(150,196,242): i.mark(tilt(tube([(250,y+50),(296,y+40)],10),-6),'#ffe48a')
    return i
def platforms():
    """boots of levitation: the ground lets go"""
    i=Icon(focus=(230,300)); 
    for y,k,c in((520,240,('sky','azure','cobalt')),(486,160,('ice','aqua','sky'))): i.add(circ(256,y,k,k*.3).difference(circ(256,y,k-56,(k-56)*.2)),list(c),rays(256,y,[20,65,115,160,200,245,295,340]),group='sky')
    for q in([(60,440),(20,330),(70,240),(30,150)],[(470,430),(500,320),(450,230),(490,130)]): i.add(tube(q,[12,44,36,5]),['cream','ice','aqua'],across(q,[.4,.7],90),group='sky')
    i.put(boot(cols=('violet','purple','indigo'),sole='umber',cuff='amber'),320,190,330,-14); i.put(boot(cols=('pink','violet','purple'),sole='brown',cuff='gold'),206,240,350,-8); return i
def speed_boots():
    """boots of speed"""
    i=Icon(focus=(260,170))
    for q in([(210,440),(60,430),(-60,470)],[(200,360),(60,340),(-90,370)],[(210,520),(100,520),(-20,556)]): i.add(tube(q,[56,46,5]),['gold','amber','flame'],across(q,[.35,.65],80),group='gold')
    i.put(boot(cols=('rose','ruby','wine'),sole='umber',cuff='gold'),320,310,460,-10); i.put(plain(wing(('cream','ice','sky','azure'))),110,150,330,-6); i.add(circ(232,262,30),'gold',group='gold'); return i
ICONS={'heat-haze':heat_haze,'skeleton-inside':skeleton_inside,'metal-bar':metal_bar,'bird-scepter':bird_scepter,'flanged-mace':flanged_mace,'queen-crown':queen_crown,'stone-throne':stone_throne,
 'scroll-unfurled':lambda:scroll_('text'),'scroll-unfurled~spell':lambda:scroll_('spell'),'scroll-unfurled~sheet':parchment,'caduceus':caduceus,'wizard-staff':wizard_staff,'bo':bo,'beehive':beehive,'crescent-staff':crescent_staff,
 'snake-totem':snake_totem,'tree-branch':tree_branch,'skull-staff':skull_staff,'own-wand-of-fireballs':wand_fireballs,'missile-swarm':missile_swarm,'secret-door':secret_door,'orb-wand':orb_wand,
 'orb-wand~1':lambda:orb_wand(('cream','lime','leaf','emerald'),1,'leaf'),'orb-wand~2':lambda:orb_wand(('cream','sky','azure','cobalt'),2,'azure'),'orb-wand~3':lambda:orb_wand(('cream','lilac','violet','purple'),3,'violet'),'fairy-wand':fairy_wand,'fairy-wand~yew':yew_wand,
 'battered-axe':battered_axe,'dripping-blade':dripping_blade,'sword-hilt':sword_hilt,'thor-hammer':thor_hammer,'own-frost-brand':frost_brand,'own-hammer-of-thunderbolts':hammer_bolts,'thunder-blade':thunder_blade,'winged-scepter':winged_scepter,'winged-scepter~rod':rod,
 'mace-head':mace_head,'bone-mace':bone_mace,'cat':cat_,'bowman':bowman,'saber-slash':saber_slash,'quick-slash':quick_slash,'sword-wound':sword_wound,'harpoon-trident':harpoon_trident,'serrated-slash':serrated_slash,'own-vorpal-sword':vorpal,
 'swords-emblem':swords_emblem,'swords-emblem~1':lambda:swords_emblem(1,('leaf','emerald'),'emerald'),'swords-emblem~2':lambda:swords_emblem(2,('sky','azure'),'azure'),'swords-emblem~3':lambda:swords_emblem(3,('lilac','violet'),'violet'),
 'heart-necklace':heart_necklace,'crab':crab_,'pouch-with-beads':beans,'mimic-chest':devour,'rabbit':rabbit_,'boar':boar_,'tiger-head':tiger,'marbles':marbles,'marbles~force':bead_force,'dwarf-face':dwarf,'own-belt-of-giant-strength':belt,
 **{'own-belt-of-giant-strength~'+k:(lambda k=k:belt(k)) for k in('hill','stone','frost','fire','cloud','storm')},'leather-boot':leather_boot,'leather-boot~cobbler':cobbler,'floating-platforms':platforms,'own-boots-of-speed':speed_boots}
USE={'item.spell-scroll'+s:'scroll-unfurled~spell' for s in('','-cantrip','-1st','-2nd','-3rd','-4th','-5th','-6th','-7th','-8th','-9th')}
USE.update({'gear.parchment-one-sheet':'scroll-unfurled~sheet','gear.yew-wand':'fairy-wand~yew'}); USE.update({f'item.wand-of-the-war-mage-{n}':f'orb-wand~{n}' for n in(1,2,3)})
USE.update({'gear.rod':'winged-scepter~rod'}); USE.update({f'item.weapon-{n}':f'swords-emblem~{n}' for n in(1,2,3)})
USE.update({'item.bead-of-force':'marbles~force','gear.cobblers-tools':'leather-boot~cobbler'}); USE.update({'item.belt-of-giant-strength-'+k:'own-belt-of-giant-strength~'+k for k in('hill','stone','frost','fire','cloud','storm')})
