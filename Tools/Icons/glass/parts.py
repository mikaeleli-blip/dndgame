"""Shared pieces in the style. Each function returns a Part; place it with  icon.put(sword(),x,y,size,rot=30,flip=True,col={'gold':'steel'})
`python3 run.py parts` draws them all with their names -> sheet_parts.png. Coordinates inside a piece are free (about 0..512)."""
from glass import *
ALL=[]
def piece(f): ALL.append(f.__name__); return f
L=lambda *p:LineString(p)
def spin(g,a,c): return AF.rotate(g,a,origin=c)
# ===================================================== hands
@piece
def hand(skin=('peach','peach','tan'),cuff='cobalt'):
    """open hand, palm to us, fingers up; thumb left (flip=True for right)"""
    a=Part(grip=(262,370)); l,m,d=(list(skin)*3)[:3] if not isinstance(skin,str) else (skin,)*3
    if cuff: a.add(S([(186,452,1),(344,452,1),(362,512,1),(168,512,1)]),cuff)
    a.add(S([(178,300),(250,268),(330,278),(366,330),(356,410),(338,462,1),(192,462,1),(172,400)]),[l,m,d],[line((300,262),(268,340),(262,470)),line((160,350),(214,336),(280,360))],group=m)
    a.add(tube([(196,424),(128,352),(82,262)],[82,64,42]),[m,d],[bow((90,330),(160,290),.1)],group=m)
    for p,w in(([(204,300),(178,180),(160,74)],[62,56,44]),([(258,290),(252,160),(250,30)],[64,58,46]),([(308,296),(322,176),(338,66)],[62,54,44]),([(346,336),(384,238),(414,150)],[54,48,38])):
        a.add(tube(p,w),[l,m],across(p,[.5],90),group=m)
    return a
@piece
def fist(skin=('peach','tan'),cuff='ruby'):
    """fist towards us, knuckles on top"""
    a=Part(); l,m=(list(skin)*2)[:2] if not isinstance(skin,str) else (skin,skin)
    if cuff: a.add(S([(150,424,1),(364,424,1),(382,512,1),(132,512,1)]),cuff,[L((256,400),(256,520))])
    a.add(S([(96,230),(256,200),(420,230),(424,350),(372,440,1),(146,440,1),(92,350)]),m)
    for i,(x,t) in enumerate(((122,112),(210,78),(300,84),(386,122))):
        a.add(S([(x-42,t+44),(x,t),(x+42,t+44),(x+44,t+180),(x,t+206),(x-44,t+180)]),[l,m],[bow((x-60,t+92),(x+60,t+92),-.12)],group=l)
    a.add(tube([(104,322),(200,352),(318,344)],[70,80,66]),[l,m],[bow((236,300),(226,400),.1)],group=l); return a
@piece
def skeletal_hand():
    a=Part(grip=(256,400))
    def fing(pts,w):
        for p,q in zip(pts,pts[1:]):
            a.add(unary_union([cap(*p,*q,w*.72),circ(*p,w*.5),circ(*q,w*.5)]).buffer(6).buffer(-6),'cream',group='cream'); w*=.93
    fing([(196,300),(150,214),(136,136),(150,72)],50); fing([(240,284),(226,186),(230,104),(248,42)],52)
    fing([(288,288),(304,196),(318,120),(344,64)],50); fing([(326,316),(372,246),(396,186),(416,136)],44); fing([(190,366),(120,330),(76,274)],48)
    return a.add(P("M176 300C200 270 310 270 336 304C346 340 322 380 306 404L206 404C190 380 166 340 176 300Z"),['cream','straw','cream'],[bow((220,260),(232,420)),bow((278,260),(276,420))],group='cream')
# ===================================================== head, people
@piece
def skull(eyes=None,jaw=True,bone='cream',shade='bone'):
    """eyes='lime' gives glowing sockets"""
    a=Part()
    if jaw: a.add(P("M150 372L362 372L346 474C304 502 208 502 166 474Z"),[bone,shade,bone],[L((190,380),(196,500)),L((232,380),(234,510)),L((280,380),(278,510)),L((322,380),(316,500)),bow((140,428),(372,428),.06)],group=bone)
    a.add(P("M256 16C392 16 470 104 466 220C464 276 446 300 430 330C420 350 424 372 398 384C372 394 350 384 340 396C320 414 192 414 172 396C162 384 140 394 114 384C88 372 92 350 82 330C66 300 48 276 46 220C42 104 120 16 256 16Z"),[bone,bone,shade],[line((216,6),(226,120),(250,200)),line((40,250),(80,236),(130,262)),line((472,250),(432,236),(382,262))],group=bone)
    for m in(0,1):
        e=S([(94,246),(130,196),(196,200),(226,252),(200,312),(136,318),(98,292)]); a.add(mirror(e) if m else e,'night',group='night')
        if eyes: g=circ(166,262,27); a.add(mirror(g) if m else g,eyes,group=eyes)
    return a.add(P("M256 284C266 300 292 336 288 352C276 362 264 350 256 344C248 350 236 362 224 352C220 336 246 300 256 284Z"),'night',group='night')
@piece
def bust(skin=('peach','tan'),hair=('umber','brown'),cloth=('cobalt','azure','navy'),eyes=True):
    """head and shoulders, turned a little"""
    a=Part(); l,m=skin; h1,h2=hair
    a.add(S([(120,270),(118,130),(196,34),(310,28),(394,110),(404,230),(380,330),(330,360),(170,350)]),[h1,h2],[line((256,10),(236,120),(120,250)),line((330,30),(370,180),(370,350))],group=h1)
    a.add(S([(206,300,1),(320,300,1),(330,420,1),(196,420,1)]),m)
    a.add(S([(26,512,1),(50,424),(150,386),(206,372,1),(262,440,1),(322,372,1),(376,386),(464,424),(490,512,1)]),list(cloth),[bow((110,380),(150,520),.1),bow((410,380),(368,520),-.1),L((262,430),(262,520))],group=cloth[0])
    a.add(S([(168,190),(176,130),(260,116),(346,140),(358,220),(340,300),(290,362),(256,370),(208,330),(176,260)]),[l,m],[line((250,300,1),(330,322),(400,300))],group=l)
    a.add(S([(156,216,1),(166,96),(280,70),(376,120),(366,226,1),(336,160),(270,150),(214,164)]),[h2,h1],[bow((262,60),(256,170),.1)],group=h1)
    if eyes: a.mark(S([(196,232),(222,220),(246,234),(222,244)]));a.mark(S([(280,234),(304,220),(330,232),(304,244)]));a.mark(tube([(238,322),(264,330),(296,318)],[6,11,6]))
    return a
@piece
def profile(skin=('peach','peach','tan'),hair=('umber','brown'),cloth='azure',mind=None):
    """head from the side, facing right. mind='violet': the skull is one glowing pane field instead of hair"""
    a=Part(); H=S([(150,470,1),(160,410),(104,330),(84,210),(140,90),(256,42),(360,78),(404,160),(406,216),(446,286,1),(410,304,1),(416,330),(404,350,1),(410,374),(392,412),(330,424),(312,440),(322,470,1)])
    a.add(H,list(skin),[line((236,300),(330,330),(420,340)),line((300,480),(250,380),(230,300))],group=skin[0])
    a.add(S([(96,512,1),(130,450),(230,476),(340,448),(388,512,1)]),cloth)
    if mind: a.add(S([(120,240),(136,130),(240,76),(340,100),(372,170),(340,240),(260,270),(180,290)]),['cream',mind,'purple'],[line((100,200),(240,180),(400,150)),line((230,60),(240,180),(220,300))],group=mind); 
    else: a.add(S([(160,420),(96,336),(76,210),(130,84),(256,30),(372,72),(404,142,1),(330,150),(290,220,1),(262,196),(230,250),(244,300,1),(200,340)]),[hair[1],hair[0],hair[1]],[line((250,20),(200,130),(210,300)),line((70,220),(140,240),(210,340))],group=hair[0])
    a.mark(S([(338,214),(364,200),(388,214),(364,224)])); return a
POSES=dict( # head, neck, hip, far elbow/hand, near elbow/hand, far knee/foot, near knee/foot   (facing right)
 run=[(300,66),(278,130),(226,268),(352,190),(404,132),(178,206),(128,262),(312,316),(300,424),(160,352),(56,404)],
 strike=[(252,86),(240,150),(222,290),(316,206),(372,250),(166,112),(128,20),(316,352),(352,476),(156,374),(84,478)],
 cast=[(222,80),(214,146),(212,290),(290,172),(370,124),(270,214),(376,210),(280,370),(300,482),(172,384),(120,482)],
 stand=[(256,66),(256,132),(256,280),(330,196),(320,280),(178,192),(196,280),(296,376),(306,486),(222,378),(200,486)],
 kneel=[(286,128),(268,190),(214,318),(344,246),(396,300),(262,276),(340,330),(322,356),(330,474),(212,446),(92,470)],
 leap=[(318,80),(290,136),(218,244),(376,150),(446,102),(206,128),(142,74),(326,276),(372,376),(158,330),(48,372)],
 fall=[(116,252),(172,286),(300,330),(120,376),(58,430),(196,190),(160,108),(396,268),(478,214),(400,384),(484,440)],
 sneak=[(330,176),(290,214),(186,276),(352,292),(420,268),(268,310),(330,356),(288,360),(276,474),(130,376),(60,470)])
@piece
def figure(pose='strike',tunic=('ruby','flame','wine'),legs=('slate','storm'),skin=('peach','tan'),hair=('umber','brown'),boots='leather',belt='gold',cloak=None,sleeve=None):
    """a whole person in motion. pose = one of POSES or your own list of 11 joints; cloak=('violet','purple') streams behind.
    Hands are at joints 4 (far) and 6 (near): figure.hands(pose) gives the points for a weapon"""
    j=POSES[pose] if isinstance(pose,str) else pose; a=Part(grip=j[2]); hd,nk,hp,e1,h1,e2,h2,k1,f1,k2,f2=j
    ux,uy=hp[0]-nk[0],hp[1]-nk[1]; d=math.hypot(ux,uy); ux/=d;uy/=d; vx,vy=uy,-ux   # u down the spine, v to the front
    q=lambda p,u,v:(p[0]+ux*u+vx*v,p[1]+uy*u+vy*v); sl=sleeve or tunic
    def arm(e,h,s,col):
        a.add(tube([s,e],[64,54]),col[0],group=tunic[0]); a.add(tube([e,h],[54,34]),col[0] if sleeve else col[-1],group=tunic[0]); a.add(circ(h[0]+(h[0]-e[0])*.1,h[1]+(h[1]-e[1])*.1,29),skin[0],group=skin[0])
    def leg(k,f,col):
        dx,dy=f[0]-k[0],f[1]-k[1]; l=math.hypot(dx,dy); fx,fy=(dy/l,-dx/l); 
        a.add(tube([q(hp,0,0),k],[86,64]),col,group=legs[0]); m=(k[0]+dx*.42,k[1]+dy*.42); a.add(tube([k,(k[0]+dx*.6,k[1]+dy*.6)],[64,50]),col,group=legs[0])
        a.add(unary_union([tube([m,f],[60,44]),tube([f,(f[0]+fx*48,f[1]+fy*48)],[44,30])]),boots,group=boots)
    if cloak:
        c=S([(*q(nk,-6,34),1),q(nk,-22,-20),q(nk,60,-92),(*q(hp,60,-200),1),q(hp,70,-140),(*q(hp,130,-130),1),q(hp,110,-70),(*q(hp,120,-10),1),q(hp,0,20)])
        a.add(c,list(cloak),[bow(q(nk,0,0),q(hp,120,-170),.08),bow(q(nk,10,10),q(hp,170,-80),.06)],group=cloak[0])
    arm(e1,h1,q(nk,20,26),(sl[-1],skin[-1])); leg(k1,f1,legs[-1]); leg(k2,f2,legs[0])
    t=S([q(nk,-4,46),q(nk,50,50),q(hp,-30,34),(*q(hp,52,64),1),q(hp,64,0),(*q(hp,52,-62),1),q(hp,-30,-38),q(nk,40,-50),q(nk,-4,-34)])
    a.add(t,list(tunic),[bow(q(nk,-20,8),q(hp,90,4),.05)],group=tunic[0])
    if belt: a.add(tube([q(hp,-18,-46),q(hp,-10,0),q(hp,-18,46)],[22,24,22]).intersection(t),belt,group='gold')
    a.add(circ(*hd,50,54),skin[0],group=skin[0])
    a.add(circ(*hd,56,60).difference(AF.translate(circ(*hd,50,54),*[vx*26-ux*-16,vy*26+uy*16])).buffer(-1).buffer(1),hair[0],group=hair[0])
    for t in(12,36): a.mark(AF.translate(circ(0,0,6.5,9),hd[0]+vx*t-ux*-4,hd[1]+vy*t-uy*-4))
    arm(e2,h2,q(nk,24,-14),(sl[0],skin[0])); return a
figure.hands=lambda pose:((POSES[pose] if isinstance(pose,str) else pose)[4],(POSES[pose] if isinstance(pose,str) else pose)[6])
@piece
def eye(iris=('lime','leaf'),pupil='slit',lid=('violet','purple'),white='straw'):
    a=Part()
    if lid: a.add(P("M4 256Q130 78 256 78Q382 78 508 256Q382 434 256 434Q130 434 4 256Z"),list(lid)+[lid[0]],rays(256,256,[-125,-90,-55,55,90,125]),group=lid[0])
    a.add(P("M44 256Q256 60 468 256Q256 452 44 256Z"),white,rays(256,256,[-118,-62,62,118]),group=white)
    a.add(circ(256,256,92),list(iris)+[iris[0]],rays(256,256,[-90,-30,30,90,150,210]),group=iris[0]); a.add(circ(256,256,46),'gold' if pupil=='slit' else 'night',group='gold' if pupil=='slit' else 'night')
    if pupil=='slit': a.mark(P("M256 172Q290 256 256 340Q222 256 256 172Z"))
    else: a.add(circ(236,234,15),'cream')
    return a
# ===================================================== arms
@piece
def sword(blade=('cream','ice','steel','sky','azure'),hilt=('gold','amber'),grip='ruby'):
    """point up; grip point = the handle"""
    a=Part(grip=(256,470)); a.add(Polygon([(208,384),(208,96),(256,0),(256,384)]),list(blade[:3]),[bow((200,150),(270,150)),bow((200,270),(270,270))],group='ice')
    a.add(Polygon([(304,384),(304,96),(256,0),(256,384)]),list(blade[2:]),[bow((240,200),(310,200)),bow((240,310),(310,310))],group='ice')
    a.add(P("M140 360C168 378 200 374 256 374C312 374 344 378 372 360L362 408C336 420 306 416 256 416C206 416 176 420 150 408Z"),list(hilt),[bow((222,350),(222,430)),bow((290,350),(290,430))],group='gold')
    a.add(box(234,416,278,506),[grip,'wine'] if grip=='ruby' else grip,[bow((226,470),(286,456))]); return a.add(circ(256,528,31),hilt[0],group='gold')
@piece
def dagger(blade=('cream','ice','sky','azure'),hilt=('gold','amber'),grip='wine'):
    a=Part(grip=(256,420)); a.add(P("M256 0C210 80 200 190 216 316L256 316Z"),list(blade[:2]),[bow((180,190),(270,190))],group='ice'); a.add(P("M256 0C302 80 312 190 296 316L256 316Z"),list(blade[2:]),[bow((240,140),(330,140))],group='ice')
    a.add(P("M130 300C150 340 200 312 256 312C312 312 362 340 382 300C394 350 340 368 256 364C172 368 118 350 130 300Z"),list(hilt),[bow((256,300),(256,380))],group='gold')
    a.add(S([(232,360,1),(280,360,1),(288,410),(278,462,1),(234,462,1),(224,410)]),grip,[bow((210,420),(300,404))]); return a.add(circ(256,486,32),hilt[0],group='gold')
@piece
def axe(blade=('cream','ice','steel','azure'),haft=('wood','brown'),double=False):
    a=Part(grip=(256,420)); a.add(tube([(262,14),(252,260),(262,508)],[34,34,40]),list(haft),across([(262,14),(252,260),(262,508)],[.42,.7,.86],70),group='wood')
    B=S([(272,60,1),(330,70),(420,10,1),(486,130),(420,262,1),(330,196),(272,204,1)]); E=S([(420,10,1),(486,130),(420,262,1),(438,130)])
    for m in((0,1) if double else (0,)):
        f=mirror if m else (lambda g:g); a.add(f(B),list(blade[1:]),[f(L((260,130),(450,132)))],group='ice'); a.add(f(E),blade[0],group='ice')
    if not double: a.add(S([(240,70,1),(180,96),(150,134,1),(180,172),(240,196,1)]),blade[2],group='ice')
    return a.add(S([(226,54,1),(288,54,1),(288,212,1),(226,212,1)]),'gold')
@piece
def hammer(head=('cream','steel','slate'),haft=('wood','brown')):
    a=Part(grip=(256,420)); a.add(tube([(256,60),(256,508)],[36,42]),list(haft),across([(256,60),(256,508)],[.55,.8],70),group='wood')
    a.add(S([(110,66,1),(402,66,1),(402,214,1),(110,214,1)]),list(head),[L((190,50),(190,230)),L((322,50),(322,230)),bow((180,140),(330,140))],group='steel')
    a.add(S([(64,44,1),(118,54,1),(118,226,1),(64,236,1)]),head[0],group='steel'); return a.add(S([(448,44,1),(394,54,1),(394,226,1),(448,236,1)]),head[1],group='steel')
@piece
def spear(blade=('cream','ice','sky','azure'),haft=('wood','brown')):
    a=Part(grip=(256,330)); a.add(tube([(256,130),(256,510)],[26,26]),list(haft),across([(256,130),(256,510)],[.35,.65],60),group='wood')
    a.add(P("M256 0C212 60 204 110 236 172L256 172Z"),list(blade[:2]),group='ice'); a.add(P("M256 0C300 60 308 110 276 172L256 172Z"),blade[2],group='ice'); return a.add(box(230,166,282,200),'gold')
@piece
def staff(orb=('cream','sky','azure','cobalt'),wood=('wood','brown','cocoa')):
    """gnarled wizard's staff with a glowing orb"""
    a=Part(grip=(256,330)); p=[(262,512),(246,380),(266,260),(252,170)]; a.add(tube(p,[30,36,38,40]),list(wood),across(p,[.3,.6],70),group='wood')
    a.add(circ(256,86,58),list(orb),[bow((190,110),(320,60),.18),bow((256,86),(300,150),.1)],group=orb[1])
    for m in(0,1): g=tube([(250,186),(192,150),(178,86),(204,30)],[36,34,26,8]); a.add(mirror(g) if m else g,wood[m],group='wood')
    return a
@piece
def wand(tip='gold',wood=('wood','cocoa')):
    a=Part(grip=(256,430)); p=[(256,150),(256,510)]; a.add(tube(p,[22,40]),list(wood),across(p,[.35,.7],60),group='wood'); a.add(tube([(230,300),(282,292)],20),'gold'); return a.add(star(256,96,96,30),[tip,'cream',tip,'amber'],rays(256,96,[-90,0,90,180]),group=tip)
@piece
def arrow(head=('cream','ice','azure'),shaft=('wood','brown'),feather=('ruby','rose')):
    """points up"""
    a=Part(grip=(256,300)); a.add(tube([(256,120),(256,470)],[22,22]),list(shaft),across([(256,120),(256,470)],[.5],50),group='wood')
    a.add(Polygon([(256,0),(200,146),(256,116)]),head[0],group='ice'); a.add(Polygon([(256,0),(312,146),(256,116)]),head[2],group='ice')
    for m in(0,1):
        g=Polygon([(250,360),(196,404),(196,508),(250,462)]); a.add(mirror(g) if m else g,feather[m],[L((180,470),(262,410))],group=feather[0])
    return a
@piece
def bow_arms(wood=('wood','brown','amber'),string='#cfd8ee'):
    """drawn bow without arrow, shooting right"""
    a=Part(grip=(330,256)); p=[(110,14),(250,50),(340,170),(352,256),(340,342),(250,462),(110,498)]; a.add(tube([(110,18),(60,256)],13).union(tube([(60,256),(110,494)],13)),string,group='ice')
    a.add(tube(p,[20,34,44,40,44,34,20]),list(wood),across(p,[.2,.38,.62,.8],80),group='wood'); return a.add(tube([(350,216),(354,256),(350,296)],56),'ruby')
@piece
def shield(rim=('aqua','sky','aqua','teal'),field=('azure','cobalt','azure','cobalt','indigo'),charge='star'):
    """charge='star', None, or put your own on top at (256,214)"""
    a=Part(); f=(256,214); G=P("M256 14C322 52 390 66 458 64C470 240 424 402 256 498C88 402 42 240 54 64C122 66 190 52 256 14Z")
    a.add(G,list(rim),rays(*f,[-125,-90,-55,-20,18,52,90,128,162,200]),group=rim[0]); a.add(G.buffer(-46),list(field),rays(*f,[-112,-67,-22,22,67,112,157,202]),group=field[0])
    if charge: a.add(star(*f,150,46,4,-90),['straw','gold'],rays(*f,[0,90,180,270]),group='gold'); a.add(circ(*f,34),'cream',group='gold')
    return a
@piece
def round_shield(rim=('gold','amber'),field=('ruby','wine'),boss='steel'):
    a=Part(); c=(256,256); a.add(circ(*c,240),list(rim)*3,rays(*c,range(0,360,45)),group=rim[0]); a.add(circ(*c,192),[field[0],field[1]]*3,rays(*c,range(22,382,60)),group=field[0]); a.add(circ(*c,70),boss); return a.add(circ(244,242,30),'cream',group=boss)
# ===================================================== fire, sky, water
FLAME=P("M256 502C134 502 50 424 50 312C50 250 78 206 72 146C104 168 122 192 128 220C146 174 134 126 160 64C180 92 194 114 200 144C226 106 232 58 276 6C280 60 312 88 324 136C340 114 344 90 340 58C382 98 394 152 388 208C402 192 410 172 410 146C450 196 462 250 462 312C462 424 378 502 256 502Z")
@piece
def flame(outer=('flame','ruby','ruby','wine'),mid=('amber','amber','flame'),core=('gold','cream')):
    """upright fire: core cream, then gold, amber, ruby. For cold fire give blues"""
    a=Part(grip=(256,400)); a.add(FLAME,list(outer),rays(256,370,[-140,-112,-84,-58,-32,60,120]),group=outer[1]); a.add(grow(mirror(FLAME),.70,(256,486)),list(mid),rays(256,390,[-125,-80,-45,90]),group=mid[0])
    a.add(grow(FLAME,.44,(256,470)),core[0],[line((256,240),(236,360),(262,480))]); return a.add(P("M256 452C222 452 206 426 214 396C220 374 244 360 252 326C276 350 304 376 300 412C298 438 282 452 256 452Z"),core[1],group=core[1])
@piece
def flamelet(cols=('ruby','amber','cream')):
    """one small tongue, for edges and candles"""
    a=Part(grip=(256,470)); g=P("M256 500C150 500 96 420 120 320C140 236 226 190 240 12C330 110 420 230 398 350C384 446 330 500 256 500Z"); a.add(g,cols[0],group=cols[0]); a.add(grow(g,.68,(256,490)),cols[1],group=cols[1]); return a.add(grow(g,.36,(256,480)),cols[2],group=cols[2])
@piece
def comet(outer=('flame','ruby','ruby','ruby','wine'),mid=('amber','amber','flame'),inner=('gold','gold','amber'),core='cream'):
    """burning ball that flies to the lower left (the approved fireball); other colours make a frost, acid or shadow ball"""
    a=Part(); f=(190,322)
    a.add(P("M196 492C92 492 24 412 24 318C24 236 66 184 104 126C112 158 122 176 144 188C158 118 214 58 300 20C290 60 292 86 308 106C346 62 412 32 490 24C450 64 432 100 430 134C450 130 470 120 490 102C480 176 444 220 410 250C426 254 442 252 460 242C440 300 400 322 374 342C362 428 290 492 196 492Z"),list(outer),rays(*f,[-128,-97,-66,-42,-20,30,85,140,195]),group=outer[2%len(outer)])
    a.add(P("M194 454C112 454 62 392 62 322C62 268 84 232 112 204C122 226 136 238 158 240C174 184 208 138 254 106C252 136 260 156 276 166C306 130 342 106 392 88C366 124 358 152 364 178C356 206 350 214 334 234C344 238 352 238 364 236C352 268 338 280 328 300C330 392 276 454 194 454Z"),list(mid),rays(*f,[-104,-72,-46,-20,40,130,190]),group=mid[0])
    K=P("M172 416C112 406 88 360 98 312C108 266 146 240 196 232C236 224 262 204 290 172C290 212 300 232 296 270C308 268 316 262 324 254C322 300 304 330 288 356C264 404 224 424 172 416Z"); a.add(K,list(inner),[bow((60,250),f,-.18),bow(f,(330,330),-.12),bow(f,(150,460),-.16)],group=inner[0])
    return a.add(AF.scale(K,.5,.5,origin=(178,372)),core,group=core)
def trail(pts,w=70,cols=('straw','amber','flame','ruby'),cuts=(.25,.5,.75)):
    """tapering tail behind anything that flies: pts from the head to the thin end"""
    return Part().add(tube(pts,[w,w*.8,3] if len(pts)==3 else [w,3]),list(cols),across(pts,cuts,w*2,.12),group=cols[1])
@piece
def flame_trail(): return trail([(430,80),(260,190),(30,470)],120)
@piece
def bolt(cols=('cream','straw','gold','amber')):
    a=Part(grip=(150,500)); return a.add(Polygon([(310,4),(112,284),(234,272),(150,508),(410,190),(280,206),(396,4)]),list(cols),[L((234,272),(280,206)),L((150,190),(400,120)),L((180,400),(330,300))],group='gold')
def branch(p0,p1,w=30,jag=.16,cols=('cream','straw','gold'),seed=1,n=5):
    """long thin lightning between two points"""
    r=random.Random(seed); (x0,y0),(x1,y1)=p0,p1; d=math.hypot(x1-x0,y1-y0); nx,ny=-(y1-y0)/d,(x1-x0)/d
    m=[(x0+(x1-x0)*i/n+nx*o,y0+(y1-y0)*i/n+ny*o) for i in range(n+1) for o in[0 if i in(0,n) else (1 if i%2 else -1)*d*jag*r.uniform(.6,1)]]
    k=[w*(1-.8*i/n)/2 for i in range(n+1)]; g=Polygon([(x+nx*q,y+ny*q) for (x,y),q in zip(m,k)]+[(x-nx*q,y-ny*q) for (x,y),q in list(zip(m,k))[::-1]]).buffer(2,join_style=2)
    return Part().add(g,list(cols),[L((m[i][0]-nx*w,m[i][1]-ny*w),(m[i][0]+nx*w,m[i][1]+ny*w)) for i in range(2,n,2)],group='gold')
@piece
def snowflake(cols=('ice','sky','azure'),heart='cream'):
    a=Part(); c=(256,256)
    for i in range(6):
        arm=unary_union([Polygon([(238,256),(236,70),(256,10),(276,70),(274,256)])]+[tube([(256,q),(256+s*l,q-l*.75)],[32,18]) for q,l in((172,82),(98,48)) for s in(1,-1)])
        a.add(spin(arm,60*i,c),[cols[i%2],cols[1+i%2]] if len(cols)>2 else cols,[spin(L((200,150),(312,150)),60*i,c)],group=cols[1])
    return a.add(Polygon([(256+58*math.cos(math.radians(30+60*i)),256+58*math.sin(math.radians(30+60*i))) for i in range(6)]),heart)
@piece
def shard(cols=('cream','ice','sky','azure','cobalt')):
    """one ice or crystal splinter, point up"""
    a=Part(grip=(256,490)); v=[(250,4),(330,150),(318,420),(262,508),(192,430),(178,170)]; o=(250,190); u=(256,440)
    a.add(Polygon([v[0],v[5],o]),cols[0],group=cols[1]);a.add(Polygon([v[0],o,v[1]]),cols[2],group=cols[1]);a.add(Polygon([v[5],o,u,v[4]]),cols[1],[L((160,330),(270,290))],group=cols[1]);a.add(Polygon([o,v[1],v[2],u]),cols[3],[L((240,320),(340,280))],group=cols[1]);return a.add(Polygon([v[4],u,v[2],v[3]]),cols[4],group=cols[1])
@piece
def crystals(cols=('cream','ice','sky','azure','cobalt'),ground=None):
    a=Part(grip=(256,480))
    for x,y,s,r in((140,330,300,-34),(384,330,310,32),(200,250,400,-12),(306,236,450,9)): a.put(shard(cols),x,y,s,r)
    return a.add(S([(30,500,1),(120,440),(256,452),(400,436),(486,500,1)]),ground or cols[4],[L((180,400),(190,520)),L((330,400),(320,520))])
@piece
def drop(cols=('cream','sky','azure','cobalt')):
    a=Part(); g=P("M262 6C300 110 420 220 420 338C420 440 350 506 256 506C162 506 92 440 92 338C92 220 224 110 262 6Z")
    a.add(g,list(cols[1:]),[line((262,0),(300,200),(250,360),(262,520)),line((80,330),(250,360),(440,320))],group=cols[2]); return a.add(S([(140,340),(168,260),(196,250),(186,330),(196,410),(160,400)]),cols[0],group=cols[2])
@piece
def cloud(cols=('cream','fog','steel','slate')):
    a=Part(); g=unary_union([circ(108,316,92),circ(210,226,118),circ(340,216,104),circ(420,312,86),S([(60,300),(440,300),(480,360),(440,398),(100,408),(40,370)])]).buffer(10).buffer(-10)
    return a.add(g,list(cols),[line((92,220),(150,250),(178,330),(150,420)),line((300,100),(270,220),(330,300),(320,420)),line((480,230),(410,250),(330,300)),line((178,330),(250,350),(330,300))],group=cols[1])
@piece
def wisp(cols=('cream','lilac','violet','purple'),n=3):
    """smoke or spirit, rising"""
    a=Part(grip=(256,500)); 
    for p,w in(([(236,506),(330,400),(190,280),(290,150),(250,6)],[96,104,84,56,6]),([(200,500),(110,400),(130,290),(60,190),(100,90)],[60,70,50,34,4]),([(310,500),(420,410),(376,300),(450,210),(400,110)],[56,66,48,32,4]))[:n][::-1]: a.add(tube(p,w),list(cols),across(p,[.25,.5,.75],150,.12),group=cols[1])
    return a
def burst(x,y,r0,r1,cols=('straw','gold','amber'),n=16,wedge=.5):
    """rays around a point. wedge=1: closed fan of panes; .5: separate pointed rays"""
    a=Part()
    for i in range(n):
        t=2*math.pi*i/n-math.pi/2; h=math.pi/n*(1 if wedge>=1 else wedge*1.5); R=r1 if i%2==0 or wedge>=1 else r0+(r1-r0)*.62; q=lambda r,t:(x+r*math.cos(t),y+r*math.sin(t))
        a.add(Polygon([q(r0,t-h),q(r0,t+h)]+([q(R,t+h),q(R,t-h)] if wedge>=1 else [q(R,t)])),cols[i%len(cols)],group=cols[min(1,len(cols)-1)])
    return a
@piece
def sun(disc=('cream','straw','gold'),rays_=('gold','amber')):
    a=burst(256,256,122,252,rays_,16,.62); return a.add(circ(256,256,112),list(disc),[bow((140,230),(370,190),.16),bow((256,235),(290,380),.12)],group='gold')
@piece
def holy_rays(cols=('cream','straw','gold','amber')):
    """light from above, as a cone of panes; top at (256,0)"""
    a=Part(grip=(256,0)); return a.add(Polygon([(206,0),(306,0),(470,500),(42,500)]),[cols[1],cols[0],cols[2],cols[3]],[L((256,-160),(130,520)),L((256,-160),(214,520)),L((256,-160),(298,520)),L((256,-160),(382,520)),bow((60,290),(450,290),.06)],group='gold')
@piece
def spark(cols=('cream','straw','gold','amber')):
    """four-pointed star"""
    a=Part(); return a.add(star(256,256,250,70),list(cols),rays(256,256,[-90,0,90,180]),group='gold')
@piece
def star5(cols=('straw','gold','amber')):
    a=Part(); a.add(star(256,270,258,112,5),list(cols),rays(256,270,[-90,-18,54,126,198]),group='gold'); return a.add(circ(256,270,50),'cream',group='gold')
@piece
def moon(cols=('cream','straw','gold','amber')):
    a=Part(); g=circ(256,256,240).difference(circ(346,200,196)); return a.add(g,list(cols),rays(346,200,[70,105,140,175,208]),group='gold')
@piece
def portal(cols=('cream','lilac','violet','purple','indigo'),rim=('gold','amber')):
    a=Part(); c=(256,256)
    if rim: a.add(circ(*c,246),list(rim)*4,rays(*c,range(0,360,40)),group=rim[0])
    a.add(circ(*c,204 if rim else 246),cols[-1])
    for k in range(4):
        p=[(256+r*math.cos(math.radians(t+90*k)),256+r*math.sin(math.radians(t+90*k))) for r,t in((26,0),(80,60),(140,110),(196 if rim else 236,150))]; a.add(tube(p,[22,54,64,10]),[cols[1],cols[2],cols[3]],across(p,[.4,.72],120),group=cols[2])
    return a.add(circ(*c,42),cols[0])
# ===================================================== living things
@piece
def heart(cols=('pink','rose','ruby','ruby','wine'),shine=True):
    a=Part(); a.add(P("M256 480C150 394 34 300 34 180C34 96 96 40 164 40C212 40 242 72 256 112C270 72 300 40 348 40C416 40 478 96 478 180C478 300 362 394 256 480Z"),list(cols),[line((256,90),(236,280),(256,500)),line((20,230),(130,250),(240,250)),line((492,230),(382,250),(240,250))],group=cols[2])
    if shine: a.add(S([(86,184),(104,116),(164,88),(182,112),(134,142),(116,200)]),'cream',group=cols[2])
    return a
@piece
def leaf(cols=('lime','leaf','emerald','moss')):
    """tip up; stem point = grip"""
    a=Part(grip=(256,508)); a.add(tube([(256,360),(244,440),(262,508)],[20,18,14]),cols[-1]); a.add(P("M256 4C130 110 90 220 124 320C148 390 206 420 252 430C256 280 270 140 256 4Z"),list(cols[:2]),[bow((250,300),(90,220),.08),bow((250,190),(150,90),.08)],group=cols[1])
    return a.add(P("M256 4C382 110 422 220 388 320C364 390 306 420 252 430C256 280 270 140 256 4Z"),list(cols[1:3]),[bow((250,330),(420,250),-.08),bow((250,220),(390,120),-.08)],group=cols[1])
@piece
def vine(cols=('leaf','emerald','moss'),leaves=5,thorns=False):
    a=Part(); p=[(60,506),(180,430),(120,300),(300,250),(420,150),(330,60),(260,120),(310,166)]; a.add(tube(p,[46,42,38,34,30,24,18,10]),list(cols),across(p,[.14,.28,.42,.56,.7],80),group=cols[1])
    if thorns:
        for x,y,r in((186,370,60),(96,350,-80),(226,240,0),(400,230,70),(420,86,40)): a.add(tilt(Polygon([(x-15,y+20),(x,y-34),(x+15,y+20)]),r,(x,y)),'straw')
    else:
        for x,y,r in((250,410,70),(56,300,-60),(214,180,-20),(440,250,120),(440,50,40))[:leaves]: a.put(leaf(),x,y,130,r)
    return a
@piece
def tree(crown=('lime','leaf','emerald','moss'),trunk=('wood','brown','cocoa')):
    a=Part(grip=(256,500)); p=[(256,240),(250,380),(256,470)]; a.add(unary_union([tube(p,[46,56,90]),tube([(256,470),(200,500),(150,508)],[50,30,12]),tube([(256,470),(320,500),(366,508)],[50,30,12]),tube([(252,350),(180,290),(150,230)],[36,28,20]),tube([(254,330),(330,280),(360,220)],[36,28,20])]),list(trunk),[line((262,240),(256,400),(270,520))],group='wood')
    g=unary_union([circ(256,110,106),circ(128,190,96),circ(384,186,98),circ(200,240,70),circ(320,240,70)]).buffer(8).buffer(-8); return a.add(g,list(crown),[line((150,60),(220,150),(190,320)),line((340,40),(310,150),(340,320)),line((20,210),(120,190),(220,190),(320,180),(500,210))],group=crown[1])
@piece
def wing(cols=('cream','ice','sky','azure')):
    """one raised wing, joint at the lower right (flip for the other)"""
    a=Part(grip=(450,430)); J=(440,420)
    tips=[(20,60),(8,160),(30,250),(80,330),(150,396),(230,444)]
    for k,t in enumerate(tips): m=((J[0]+t[0])/2+10,(J[1]+t[1])/2-70+k*9); p=[J,m,t]; a.add(tube(p,[40,74,16]),[cols[1],cols[2+k%2]],across(p,[.52],130),group=cols[1])
    for k,t in enumerate([(120,70),(150,150),(196,230),(256,300),(320,360)]): m=((J[0]+t[0])/2+24,(J[1]+t[1])/2-46+k*6); a.add(tube([J,m,t],[44,72,26]),cols[1] if k%2 else cols[0],group=cols[1])
    return a.add(S([(480,460),(424,440),(360,300),(250,120),(130,12,1),(250,30),(350,100),(436,220),(494,390)]),['cream',cols[1],cols[2]],[bow((200,130),(330,20),.1),bow((280,260),(420,110),.1),bow((360,390),(520,270),.1)],group=cols[1])
@piece
def wolf(fur=('steel','slate','cobalt','indigo'),eyes='gold'):
    """wolf's face from the front"""
    a=Part(); f=lambda k,g:mirror(g) if k else g
    for k in(0,1):
        a.add(f(k,Polygon([(110,250),(66,8),(236,130)])),fur[2],group=fur[1]); a.add(f(k,Polygon([(134,190),(104,76),(196,140)])),'rose',group='rose')
        a.add(f(k,S([(256,120,1),(180,120),(110,190),(84,280),(20,330,1),(80,340),(56,400,1),(116,396),(120,440,1),(186,420),(256,470,1)])),[fur[1],fur[2],fur[3]],[f(k,line((60,270),(150,300),(200,440)))],group=fur[1])
        a.add(f(k,S([(256,96,1),(196,140),(210,230),(150,262,1),(186,300),(200,380),(256,400,1)])),[fur[0],fur[1]],[f(k,L((190,262),(270,262)))],group=fur[0])
        a.add(f(k,P("M138 244L222 270C214 304 158 296 138 244Z")),eyes)
    a.add(S([(256,300),(206,350),(196,420),(228,476),(256,484),(284,476),(316,420),(306,350)]),['cream','ice'],[L((256,440),(256,500))],group='cream'); return a.add(S([(212,374),(256,360),(300,374),(286,410),(256,428),(226,410)]),'night')
@piece
def wolf_howl(fur=('sky','azure','cobalt','#3a3fc0','indigo')):
    """head thrown back, howling to the upper right"""
    a=Part(); 
    a.add(S([(306,186,1),(352,176),(420,116,1),(434,136),(410,190),(350,250),(318,300,1)]),fur[2],[bow((372,150),(394,220),.08)],group=fur[2])
    a.add(S([(210,140),(276,112),(330,70),(392,16),(420,20),(424,44,1),(404,66),(390,92),(340,150),(300,196,1),(330,250),(318,310,1),(250,320),(170,240)]),[fur[0],fur[1],fur[1],fur[2]],[line((230,120),(290,150),(350,150)),line((330,60),(352,130),(360,160)),line((300,196),(240,220),(180,300))],group=fur[2])
    a.add(S([(224,196),(120,150),(16,168,1),(70,226),(160,260)]),[fur[3],fur[4]],[line((10,168),(120,196),(230,220))],group=fur[2])
    a.add(S([(170,226),(236,226),(300,270),(336,290,1),(322,350),(362,400,1),(336,410),(356,512,1),(44,512,1),(66,440),(20,420,1),(80,370),(50,340,1),(110,310),(100,270,1)]),[fur[1],fur[2],fur[3],fur[4]],[line((190,220),(220,340),(180,520)),line((40,425),(130,400),(210,330)),line((330,300),(270,400),(290,520)),line((190,440),(240,430),(280,420))],group=fur[2])
    a.add(P("M250 158C274 144 296 148 306 160C292 176 266 178 250 158Z"),'gold'); a.add(circ(410,30,18),'night'); a.add(Polygon([(368,112),(394,86),(392,128)]),'cream'); return a
@piece
def snake(cols=('lime','leaf','emerald','moss'),eye_='ruby'):
    a=Part(); p=[(60,470),(200,500),(400,480),(440,390),(300,350),(130,350),(90,260),(210,214),(330,220),(380,150),(320,90)]
    a.add(tube(p[:5],[10,56,74,80,80]),list(cols[1:]),across(p[:5],[.3,.5,.7,.86],120),group=cols[1]); a.add(tube(p[4:],[80,80,76,72,66,60,56]),[cols[0],cols[1],cols[1],cols[2]],across(p[4:],[.2,.4,.6,.8],120),group=cols[1])
    a.add(tube([(236,60),(180,60),(140,40)],[14,12,6]).union(tube([(180,60),(146,84)],[12,6])),'ruby'); a.add(S([(380,130),(370,60),(300,20),(230,40),(206,66),(240,96),(300,110),(330,150)]),[cols[0],cols[1]],[line((200,66),(290,70),(400,90))],group=cols[1]); a.add(circ(300,54,16),eye_); return a
@piece
def paw(cols=('fur','brown','umber'),claws='cream'):
    a=Part()
    for x,y,r in((86,210,-22),(192,130,-8),(320,130,8),(426,210,22)): a.add(tilt(Polygon([(x-20,y-60),(x,y-128),(x+20,y-60)]),r,(x,y)),claws); a.add(tilt(circ(x,y,46,64),r,(x,y)),cols[0],group=cols[0])
    return a.add(S([(256,240),(340,280),(410,370),(390,460),(320,470),(256,450),(192,470),(122,460),(102,370),(172,280)]),list(cols),[line((256,220),(250,340),(256,480)),line((90,390),(250,340),(420,390))],group=cols[0])
# ===================================================== things
@piece
def book(cover=('purple','indigo'),page=('cream','paper','straw'),clasp='gold'):
    """open book, seen from the front"""
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g); a.add(f(S([(256,150,1),(130,96),(6,116,1),(6,440,1),(130,420),(256,474,1)])),cover[m],group=cover[0]); a.add(f(S([(256,130,1),(140,70),(34,84,1),(34,396,1),(140,380),(256,436,1)])),list(page),[f(line((30,200),(140,180),(262,240))),f(line((30,300),(140,280),(262,340)))],group='cream')
    return a
@piece
def tome(cover=('ruby','ruby','wine'),metal='gold',page='cream'):
    """closed book, tilted cover; put a sign on it at (236,220)"""
    a=Part(); a.add(S([(96,440,1),(440,396,1),(446,446,1),(110,498),(76,470)]),page,group='cream'); a.add(S([(70,40),(90,20),(400,14,1),(440,400,1),(110,446),(76,470)]),list(cover),[line((130,0),(140,250),(150,470)),line((130,230),(300,220),(460,210))],group=cover[0])
    for x,y,s in((404,40,1),(430,376,2)): a.add(circ(x,y,50).intersection(S([(70,40),(90,20),(400,14,1),(440,400,1),(110,446),(76,470)])),metal)
    return a.add(tube([(74,50),(76,460)],34),metal)
@piece
def scroll(paper=('cream','paper','straw'),rod=('gold','amber'),lines=True,seal='ruby'):
    a=Part(); a.add(S([(110,70,1),(410,70,1),(396,250),(410,440,1),(110,440,1),(122,250)]),list(paper),[bow((90,190),(430,190),.04),bow((90,320),(430,320),-.04)],group='cream')
    for y in(56,456): a.add(tube([(66,y),(446,y)],62),[paper[2],paper[0],paper[2]],[L((150,y-50),(146,y+50)),L((362,y-50),(366,y+50))],group='cream'); [a.add(circ(x,y,40),rod[0]) for x in(48,464)]
    if lines:
        for y,b in((130,350),(238,330),(276,356)): a.mark(tube([(160,y),(b,y+3)],10),'#7a3f2c')
    return a.add(circ(326,384,40),seal) if seal else a
@piece
def potion(liquid=('pink','rose','ruby','wine'),glass=('ice','aqua','sky'),cork='wood',shape='round'):
    """shape 'round' or 'heart'"""
    a=Part(); c=(256,326)
    B=circ(*c,178) if shape=='round' else P("M256 502C150 420 40 350 40 252C40 180 96 140 160 140C206 140 240 152 256 180C272 152 306 140 352 140C416 140 472 180 472 252C472 350 362 420 256 502Z")
    a.add(S([(206,20,1),(306,20,1),(298,84,1),(214,84,1)]),cork); a.add(unary_union([box(214,96,298,200),B]).buffer(8).buffer(-8),list(glass),[L((150,205),(362,205)),*rays(256,330,[20,90,160])],group=glass[1])
    I=B.buffer(-34); a.add(I,'navy',group='navy'); liq=I.intersection(S([(0,290,1),(100,262),(200,290),(300,262),(420,280),(512,262,1),(512,600,1),(0,600,1)]) if shape=='round' else box(0,0,512,512))
    a.add(liq,list(liquid),[line((60,380),(200,360),(300,420),(330,520)),line((256,160),(290,280),(250,370),(480,360))] if shape=='round' else [line((256,150),(244,300),(256,520)),line((30,290),(140,300),(244,300))],group=liquid[2]); a.add(tube([(186,84),(326,84)],36),'gold')
    a.add(circ(208,436,17),'cream',group=liquid[2]).add(circ(330,400,13),'cream',group=liquid[2]) if shape=='round' else a.add(S([(98,248),(116,196),(160,182),(172,204),(138,222),(126,266)]),'cream',group=liquid[2]); return a
@piece
def gem(cols=('cream','ice','sky','azure','cobalt','navy')):
    """cut stone; a red, green or violet ramp makes the other stones"""
    a=Part(); T=[(128,70),(256,70),(384,70)]; M=[(14,206),(176,206),(336,206),(498,206)]; q=(256,486)
    for t,c in(([T[0],M[0],M[1]],2),([T[0],M[1],T[1]],0),([T[1],M[1],M[2]],1),([T[1],M[2],T[2]],2),([T[2],M[2],M[3]],3),([M[0],M[1],q],3),([M[1],M[2],q],2),([M[2],M[3],q],4)): a.add(Polygon(t),cols[c],group=cols[2])
    return a
@piece
def ring(metal=('straw','gold','amber','gold','amber','amber','brown'),stone=('cream','ice','sky','azure','cobalt','navy')):
    a=Part(); c=(256,326); a.add(circ(*c,176).difference(circ(*c,116)),list(metal),rays(*c,[-35,-5,28,60,90,120,152,185,215]),group='gold'); a.add(S([(150,120,1),(362,120,1),(320,220,1),(192,220,1)]),'gold'); return a.put(gem(stone),256,100,210)
@piece
def crown(metal=('straw','gold','amber'),stones=('ruby','azure','ruby')):
    a=Part(); a.add(Polygon([(50,400),(20,150),(134,250),(190,96),(256,230),(322,96),(378,250),(492,150),(462,400)]),list(metal),[L((134,250),(140,420)),L((256,230),(256,420)),L((378,250),(372,420)),bow((30,320),(480,320),.03)],group='gold')
    for x,y in((20,136),(190,80),(322,80),(492,136)): a.add(circ(x,y,30),'cream',group='gold')
    a.add(S([(46,392,1),(256,372),(466,392,1),(452,470,1),(256,450),(60,470,1)]),['gold','amber'],[L((176,360),(180,480)),L((336,360),(332,480))],group='gold')
    for x,c in zip((112,256,400),stones): a.add(tilt(box(x-22,398,x+22,442),45,(x,420)),c)
    return a
@piece
def hood(cloth=('violet','lilac','violet','purple','lilac'),eyes='gold'):
    a=Part(); H=P("M262 14C372 74 470 232 498 392C440 392 398 414 366 462L256 498L146 462C114 414 72 392 14 392C40 246 146 76 262 14Z"); F=P("M256 140C330 184 392 280 392 356C360 390 330 420 318 470L256 500L194 470C182 420 152 390 120 356C120 280 182 184 256 140Z")
    a.add(H.difference(F),list(cloth),[bow((256,0),(256,180)),bow((20,215),(190,262),.1),bow((492,215),(322,262),-.1),bow((0,330),(150,350),.05),bow((512,330),(362,350),-.05),bow((90,90),(226,196),.1),bow((422,90),(286,196),-.1),bow((90,470),(170,400)),bow((422,470),(342,400))],group='purple')
    a.add(F,['night','navy','night'],[bow((256,120),(256,300)),bow((100,330),(256,300),.05),bow((256,300),(412,330),.05),bow((256,300),(256,520))],group='night')
    if eyes: a.add(P("M140 296C182 284 224 300 240 340C204 358 158 342 140 296Z"),eyes); a.add(P("M372 296C330 284 288 300 272 340C308 358 354 342 372 296Z"),eyes)
    return a
@piece
def cloak(cloth=('rose','ruby','ruby','wine'),lining='night',clasp='gold'):
    a=Part(); a.add(S([(190,60),(256,40),(322,60),(360,130),(330,480,1),(180,480,1),(150,130)]),lining)
    a.add(S([(196,40),(130,110),(80,260),(20,480,1),(90,470),(150,506,1),(220,440),(236,260),(250,100,1)]),list(cloth),[line((180,60),(150,260),(90,490)),line((210,60),(200,280),(170,500))],group=cloth[1]); a.add(S([(316,40),(382,110),(432,260),(492,480,1),(422,470),(362,506,1),(292,440),(276,260),(262,100,1)]),list(cloth[1:]),[line((332,60),(362,260),(422,490)),line((302,60),(312,280),(342,500))],group=cloth[1])
    a.add(S([(160,70),(196,14),(256,40),(316,14),(352,70),(300,110),(256,96),(212,110)]),cloth[0],[L((256,20),(256,120))],group=cloth[1]); return a.add(circ(256,104,28),clasp)
@piece
def boot(cols=('copper','leather','brown'),sole='umber',cuff='gold'):
    """toe to the right"""
    a=Part(); a.add(S([(130,70,1),(300,70,1),(290,220),(310,300),(400,340),(486,390),(494,450,1),(120,450,1),(132,300)]),list(cols),[line((120,230),(210,250),(300,220)),line((110,360),(210,330),(320,300)),line((330,290),(300,380),(310,470))],group=cols[1])
    a.add(S([(108,20,1),(320,20,1),(314,100,1),(116,100,1)]),cuff,[L((210,0),(214,120))]); return a.add(S([(112,440,1),(496,440,1),(496,490,1),(270,490,1),(256,466,1),(230,500,1),(112,500,1)]),sole)
@piece
def helmet(metal=('cream','steel','steel','slate'),plume=('ruby','rose','wine'),trim='gold'):
    a=Part()
    if plume: p=[(276,96),(200,20),(90,50),(30,190),(50,320)]; a.add(tube(p,[40,80,96,80,8]),list(plume),across(p,[.3,.5,.72],140),group=plume[0])
    a.add(S([(120,300),(150,150),(280,80),(410,140),(446,280),(430,400),(372,486,1),(190,486,1),(130,410)]),list(metal),[line((280,70),(290,200),(300,250)),line((100,330),(200,350),(210,500)),line((410,120),(400,240),(460,300))],group='steel')
    a.add(S([(196,250,1),(330,232),(456,262,1),(444,306,1),(330,292),(206,306,1)]),'night'); a.add(S([(306,236,1),(338,236,1),(350,480,1),(306,486,1)]),trim)
    for x,y in((382,360),(388,404),(254,364),(258,408)): a.mark(circ(x,y,9))
    return a
def chain(pts,link=92,cols=('steel','slate','cream')):
    """links along a line"""
    l=LineString(curve(pts)); n=max(2,round(l.length/(link*.62))); a=Part()
    for i in range(n+1):
        c=l.interpolate(i/n,True); d=l.interpolate(min(1,i/n+.02),True); e=l.interpolate(max(0,i/n-.02),True); r=math.degrees(math.atan2(d.y-e.y,d.x-e.x))
        g=S([(-link/2,0),(-link*.3,-link*.27),(link*.3,-link*.27),(link/2,0),(link*.3,link*.27),(-link*.3,link*.27)]); g=g.difference(g.buffer(-link*.17)) if i%2==0 else tube([(-link*.46,0),(link*.46,0)],link*.2); a.add(AF.translate(AF.rotate(g,r,origin=(0,0)),c.x,c.y),cols[0] if i%2==0 else cols[1],group='steel')
    return a
@piece
def chain_piece(): return chain([(20,120),(180,260),(340,240),(490,400)],150)
@piece
def sack(cloth=('copper','leather','leather','brown'),rope='gold'):
    """tied bag with folds that run down from the neck"""
    a=Part(); a.add(S([(250,150),(330,190),(420,300),(450,420),(390,492),(256,502),(122,492),(62,420),(92,300),(180,190)]),list(cloth),[line((226,130),(150,290),(140,520)),line((256,130),(250,320),(262,520)),line((286,130),(362,290),(372,520))],group=cloth[1])
    a.add(S([(216,140,1),(150,40),(130,10,1),(210,40),(250,4,1),(300,40),(384,10,1),(360,50),(296,140,1)]),[cloth[0],cloth[1]],[line((230,20),(246,150)),line((310,30),(270,150))],group=cloth[1]); a.add(tube([(188,150),(256,164),(324,150)],38),rope); return a.add(tube([(316,152),(380,190),(396,250)],[22,20,14]),rope)
