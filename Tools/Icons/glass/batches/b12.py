"""glass artist 12: worn magic, figurines, feather tokens, dusts, gems"""
from glass import *
from parts import *
L=lambda *p:LineString(p)
# ---------------------------------------------------- own helpers
def spiral(cx,cy,r,a0,a1,k=.4,n=9):
    return [(cx+r*(1-(1-k)*i/n)*math.cos(math.radians(a0+(a1-a0)*i/n)),cy+r*(1-(1-k)*i/n)*math.sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)]
def gust(x,y,w,r,th=26,cols=('cream','ice','sky'),up=True,cuts=(.3,.62)):
    """a line of wind that ends in a curl, blowing right"""
    s=-1 if up else 1
    p=[(x,y),(x+w*.35,y+s*10),(x+w*.7,y-s*4)]+spiral(x+w,y+s*r,r,-s*90,s*170,.42)
    return Part().add(tube(p,[th*.35]+[th]*(len(p)-3)+[th*.8,th*.5]),list(cols),across(p,cuts,th*2.4),group=cols[1])
def puff(x,y,r,cols,seed=1,n=6):
    """a billow of smoke"""
    R=random.Random(seed); g=unary_union([circ(x,y,r*.72)]+[circ(x+r*.62*math.cos(a),y+r*.55*math.sin(a),r*R.uniform(.36,.5)) for a in [i*6.283/n+.3 for i in range(n)]]).buffer(5).buffer(-5)
    return g
def plinth(i,y,w,cols=('straw','gold','amber'),x=256,h=70):
    i.add(S([(x-w/2,y,1),(x+w/2,y,1),(x+w/2-12,y+h*.45,1),(x-w/2+12,y+h*.45,1)]),[cols[0],cols[1]],[L((x-w*.1,y-9),(x-w*.1,y+h))],group=cols[1])
    i.add(S([(x-w/2-6,y+h*.45,1),(x+w/2+6,y+h*.45,1),(x+w/2+22,y+h,1),(x-w/2-22,y+h,1)]),[cols[1],cols[2]],[L((x-w*.22,y),(x-w*.22,y+h+9)),L((x+w*.2,y),(x+w*.2,y+h+9))],group=cols[1])
def glint(i,x,y,R,cols=('cream','straw','gold','amber')): i.put(spark(cols),x,y,2*R*1.12,cuts=False)
def mapped(M,uv,n=8):
    """polygon in (u,v) -> picture through M, edges subdivided so that they bend"""
    o=[]
    for a,b in zip(uv,uv[1:]+uv[:1]):
        for k in range(n): t=k/n; o.append(M(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t))
    g=Polygon(o); return g if g.is_valid else g.buffer(0)
def mline(M,a,b,n=16): return LineString([M(a[0]+(b[0]-a[0])*k/n,a[1]+(b[1]-a[1])*k/n) for k in range(-1,n+2)])
# ---------------------------------------------------- group 1
def bouncing_spring():
    i=Icon('bouncing-spring'); X=lambda t,s:(250+s*(128-8*t),486-t*54)
    for k in range(3): a,b=X(k+.5,1),X(k+1,-1); i.add(tube([a,((a[0]+b[0])/2,(a[1]+b[1])/2-22),b],26),'brown',group='gold')
    for k in range(4): a,b=X(k,-1),X(k+.5,1); m=((a[0]+b[0])/2,(a[1]+b[1])/2+26); i.add(tube([a,m,b],36),['straw','gold','amber'],across([a,m,b],[.33,.68],80),group='gold')
    i.put(boot(('lime','leaf','emerald'),'moss','gold'),268,160,310,-12)
    for x,y,h in((54,250,150),(454,330,130)): i.add(P(f"M{x} {y-h/2}L{x+34} {y}L{x+14} {y-4}L{x+14} {y+h/2}L{x-14} {y+h/2}L{x-14} {y-4}L{x-34} {y}Z"),['cream','aqua','teal'],[L((x-50,y+2),(x+50,y+2)),L((x-50,y+h*.27),(x+50,y+h*.27))],group='aqua')
    return i
def fur_boot():
    i=Icon('fur-boot'); i.put(boot(('copper','leather','leather','brown'),'umber','leather'),230,290,440)
    fur=[(70,90),(60,40),(96,14),(140,24),(180,4),(226,20),(272,6),(312,30),(344,60),(330,104),(340,140),(300,150),(278,176),(240,154),(206,182),(170,156),(130,176),(106,146),(72,136)]
    i.add(S(fur),['cream','paper','fog','steel'],[line((140,0),(150,80),(130,190)),line((226,0),(214,90),(240,190)),line((290,0),(280,80),(300,190))],group='cream')
    for y in(214,262): i.add(tube([(190,y+26),(236,y),(282,y+14)],20),'gold')
    i.put(snowflake(('ice','sky','azure')),408,190,210); return i
def bubbling_bowl():
    i=Icon('bubbling-bowl',focus=(230,110)); i.add(circ(256,344,226,52),['gold','amber','brown'],rays(256,344,[20,60,120,160,200,340]),group='gold'); i.add(circ(256,340,186,34),['teal','petrol'],[L((256,280),(256,400))],group='teal')
    B=S([(150,350),(166,270),(96,236),(40,120,1),(120,160),(176,160),(178,80),(236,26),(330,6,1),(306,50),(340,100),(336,160),(392,160),(472,120,1),(416,236),(346,270),(362,350),(256,366)])
    i.add(B,['aqua','sky','sky','azure','azure','cobalt'],[line((110,250),(200,200),(256,190),(312,200),(400,250)),line((190,60),(256,100),(340,90)),line((256,190),(236,280),(262,380)),line((150,150),(176,200),(160,280)),line((362,150),(336,200),(352,280))],group='sky')
    for s in(-1,1): i.add(Polygon([(256+s*18,150),(256+s*62,128),(256+s*56,164)]),'straw')
    i.add(P("M30 350C120 396 392 396 482 350C470 430 390 486 256 486C122 486 42 430 30 350Z"),['copper','leather','leather','brown','brown'],[line((150,360),(170,430),(210,500)),line((256,370),(256,500)),line((362,360),(342,430),(302,500))],group='leather')
    i.add(S([(186,478,1),(326,478,1),(350,512,1),(162,512,1)]),['gold','amber'],[L((256,470),(256,520))]); return i
def armguard(cols,trim,open_='night'):
    a=Part(); a.add(P("M96 70L416 70C404 210 384 330 366 452C300 474 212 474 146 452C128 330 108 210 96 70Z"),list(cols),[line((80,190),(256,216),(432,190)),line((90,320),(256,346),(422,320)),line((200,60),(212,260),(220,480)),line((312,60),(300,260),(292,480))],group=cols[1])
    a.add(circ(256,72,176,54),list(trim)*2,rays(256,72,[10,50,90,130,170,-60,-120]),group=trim[0]); a.add(circ(256,68,130,30),open_)
    return a.add(S([(138,430),(256,456),(374,430),(368,482),(256,508),(144,482)]),list(trim),[L((200,420),(196,520)),L((312,420),(316,520))],group=trim[0])
def bracers():
    i=Icon('bracers'); i.put(arrow(('cream','ice','azure'),('gold','amber'),('leaf','emerald')),256,256,620,48); i.put(armguard(('copper','copper','leather','brown'),('straw','gold','amber'),'cocoa'),256,262,440,-34)
    for k in(-1,0,1):
        x,y=256+k*62*math.sin(math.radians(34)),262+k*62*math.cos(math.radians(34)); i.add(tilt(unary_union([cap(x-34,y-20,x,y+12,17),cap(x+34,y-20,x,y+12,17)]),-34,(x,y)),'straw',group='gold')
    return i
def bracer():
    i=Icon('bracer'); i.put(fist(('bronze','cocoa'),None),256,128,250)
    i.add(P("M118 226C200 250 312 250 394 226L416 300C404 380 384 440 360 500L152 500C128 440 108 380 96 300Z"),['cream','ice','steel','steel','slate','storm'],[line((80,310),(256,336),(432,310)),line((100,410),(256,436),(412,410)),line((180,220),(196,512)),line((332,220),(316,512))],group='steel')
    i.add(S([(104,214),(256,240),(408,214),(424,262),(256,290),(88,262)]),['straw','gold','amber'],[L((190,200),(186,300)),L((322,200),(326,300))],group='gold')
    i.add(S([(130,470),(256,488),(382,470),(372,512),(256,526),(140,512)]),['gold','amber'],[L((256,460),(256,540))],group='gold'); i.put(shield(),256,374,186,cuts=False); return i
def brasero():
    i=Icon('brasero',focus=(250,210)); i.put(flame(),256,186,372)
    for s in(-1,1): i.add(Polygon([(256+s*16,262),(256+s*62,236),(256+s*52,280)]),'wine'); 
    i.add(S([(212,296),(256,314),(300,296),(286,334),(256,344),(226,334)]),'wine')
    for x0,x1 in((130,72),(382,440),(256,256)): p=[(x0,420),((x0+x1)/2+(x1-x0)*.05,460),(x1,520)]; i.add(tube(p,[44,34,42]),['amber','brown'],across(p,[.55],70),group='gold')
    i.add(P("M66 350C130 392 382 392 446 350C440 420 370 462 256 462C142 462 72 420 66 350Z"),['copper','leather','brown','brown'],[line((180,350),(196,470)),line((332,350),(316,470))],group='leather')
    i.add(S([(48,336),(150,358),(256,364),(362,358),(464,336),(462,374),(362,398),(256,404),(150,398),(50,374)]),['straw','gold','amber'],[L((160,340),(156,420)),L((352,340),(356,420)),L((256,340),(256,420))],group='gold'); return i
def gem_pendant():
    i=Icon('gem-pendant'); i.put(chain([(20,10),(90,120),(236,178)],110,('gold','amber','cream')),128,96,250); i.put(chain([(492,10),(422,120),(276,178)],110,('gold','amber','cream')),384,96,250)
    c=(256,338); i.add(circ(256,178,34).difference(circ(256,178,12)),'straw',group='gold')
    i.add(unary_union([circ(*c,146)]+[circ(c[0]+146*math.cos(math.radians(a)),c[1]+146*math.sin(math.radians(a)),30) for a in range(-90,270,60)]),['straw','gold','gold','amber','amber','brown'],rays(*c,range(-60,300,60)),group='gold')
    h=[(c[0]+108*math.cos(math.radians(a)),c[1]+108*math.sin(math.radians(a))) for a in range(-90,270,60)]; k=[(c[0]+(x-c[0])*.5,c[1]+(y-c[1])*.5) for x,y in h]
    for n in range(6): i.add(Polygon([h[n],h[(n+1)%6],k[(n+1)%6],k[n]]),['azure','cobalt','indigo','cobalt','sky','aqua'][n],group='azure')
    i.add(Polygon(k),['cream','ice'],[L((c[0]-60,c[1]+50),(c[0]+60,c[1]-50))],group='azure'); return i
def candle_holder():
    i=Icon('candle-holder',focus=(256,110)); i.put(burst(256,128,96,176,('straw','gold','amber'),14,.6),256,132,330)
    i.add(circ(420,410,62).difference(circ(420,410,30)),['copper','brown'],rays(410,410,[-40,60]),group='gold')
    i.add(P("M60 410L452 410C440 470 380 496 256 496C132 496 72 470 60 410Z"),['copper','leather','brown','brown'],[line((170,400),(190,510)),line((342,400),(322,510)),line((90,452),(256,464),(422,452))],group='leather')
    W=S([(182,220,1),(330,220,1),(336,300),(330,412,1),(182,412,1),(176,320)])
    i.add(W,['cream','paper','straw','bone'],[line((160,330),(256,312),(350,336))],group='cream')
    i.add(S([(176,206),(256,196),(336,206),(342,250),(326,290),(310,252),(290,250),(276,330),(256,262),(232,256),(214,300),(198,262),(176,250)]),['cream','ice','sky'],[line((224,190),(230,270)),line((296,190),(292,270))],group='cream')
    i.put(star5(),256,366,84,cuts=False); i.put(flamelet(('flame','gold','cream')),256,110,196); return i
def vampire_cape():
    i=Icon('vampire-cape'); 
    for x,y,r,c in((90,440,84,['cream','fog','steel']),(420,446,80,['fog','steel']),(256,484,84,['fog','steel','slate'])): i.add(puff(x,y,r,c,x),c,[line((x-r,y+10),(x,y-14),(x+r,y+10))],group='lilac')
    i.add(S([(190,130),(256,110),(330,130),(372,260),(356,430,1),(256,410),(160,430,1),(146,260)]),['rose','ruby','wine'],[line((256,90),(262,430)),line((130,290),(256,270),(390,290))],group='ruby')
    i.add(S([(206,120,1),(120,150),(66,250),(20,380,1),(70,372),(100,418,1),(140,372),(176,394,1),(206,280),(234,170,1)]),['lilac','violet','violet','purple','indigo'],[line((190,120),(120,260),(90,430)),line((60,240),(130,262),(220,250))],group='violet')
    i.add(S([(306,120,1),(392,150),(446,250),(492,380,1),(442,372),(412,418,1),(372,372),(336,394,1),(306,280),(278,170,1)]),['violet','purple','purple','indigo'],[line((322,120),(392,260),(422,430)),line((452,240),(382,262),(292,250))],group='violet')
    i.add(S([(256,170,1),(180,150),(130,90),(110,4,1),(180,40),(226,60),(256,110,1)]),['rose','ruby','wine'],[line((100,60),(180,100),(240,170))],group='ruby'); i.add(S([(256,170,1),(332,150),(382,90),(402,4,1),(332,40),(286,60),(256,110,1)]),['ruby','wine'],[line((412,60),(332,100),(272,170))],group='ruby')
    i.add(circ(256,176,32),'gold'); return i
def blanket():
    i=Icon('rolled-cloth'); T=lambda g:tilt(g,-28)
    body=box(40,150,390,362); i.add(T(body),['rose','ruby','straw','ruby','azure','ruby','wine'],[T(L((x,100),(x,400))) for x in(84,120,166,270,304,340)]+[T(line((0,256),(400,250)))],order=lambda q:Point(T(Point(0,256))).distance(q.centroid),group='ruby')
    c=(390,256); i.add(T(circ(40,256,26,106)),'wine',group='ruby'); i.add(T(circ(*c,62,110)),['rose','ruby'],group='ruby')
    sp=[(390+x*.56,256+y) for x,y in [(r*math.cos(a),r*math.sin(a)) for r,a in[(84-6.5*k,k*.8) for k in range(12)]]]
    i.add(T(tube(sp,15)),'cream',group='cream')
    for x in(110,300): i.add(T(S([(x-16,140,1),(x+16,140,1),(x+22,256),(x+16,374,1),(x-16,374,1),(x-10,256)])),['copper','brown'],[T(L((x-50,250),(x+50,262)))],group='leather'); i.add(T(box(x-20,226,x+34,284)),'gold')
    return i
def carpet():
    i=Icon('rolled-cloth~carpet'); M=lambda u,v:(30+372*u+92*v,300-150*u+150*v+44*math.sin(6.283*(u*.95+.08))-10*v)
    for v in range(5):
        for u,s in((0,-1),(1,1)): a=M(u,.06+v*.22); i.add(tube([a,(a[0]+s*22,a[1]+12),(a[0]+s*30,a[1]+44)],[24,20,8]),'gold' if v%2 else 'amber',group='gold')
    i.add(mapped(M,[(0,0),(1,0),(1,1),(0,1)]),['straw','gold','gold','amber','amber'],[mline(M,(u,-.05),(u,1.05)) for u in(.25,.5,.75)],group='gold')
    i.add(mapped(M,[(.08,.17),(.92,.17),(.92,.83),(.08,.83)]),['rose','ruby','ruby','ruby','wine','wine'],[mline(M,(u,.1),(u,.9)) for u in(.28,.5,.72)]+[mline(M,(0,.5),(1,.5))],group='ruby')
    i.add(mapped(M,[(.26,.5),(.5,.22),(.74,.5),(.5,.78)]),['sky','azure','cobalt'],[mline(M,(.5,.1),(.5,.9))],group='azure'); i.add(mapped(M,[(.4,.5),(.5,.36),(.6,.5),(.5,.64)]),'cream')
    i.put(gust(60,440,230,30,26),200,462,300); i.put(gust(60,440,150,26,26),410,390,170)
    glint(i,110,130,46); glint(i,200,60,28); return i
def brazier_bowl(i,y,w=170,cols=('straw','gold','amber','brown')):
    i.add(S([(196,y+110,1),(316,y+110,1),(340,y+160,1),(172,y+160,1)]),['gold','amber'],[L((256,y+100),(256,y+170))],group='gold')
    i.add(P(f"M{256-w} {y}L{256+w} {y}C{256+w-10} {y+80} {256+80} {y+126} 256 {y+126}C{256-80} {y+126} {256-w+10} {y+80} {256-w} {y}Z"),list(cols),[line((256-w*.4,y-9),(256-w*.25,y+140)),line((256+w*.4,y-9),(256+w*.25,y+140)),line((256-w,y+50),(256,y+62),(256+w,y+50))],group='gold')
SM=('cream','lilac','violet','purple')
def smoke(i,pts,w,cols,cuts=(.2,.4,.6,.8),g=None): i.add(tube(pts,w),list(cols),across(pts,cuts,150,.12),group=g or cols[1])
def incense():
    i=Icon('incense',focus=(250,330)); smoke(i,[(236,300),(150,240),(170,160),(120,100)]+spiral(90,64,38,40,-220,.5,5),[30,52,50,40,34,30,24,18,14,10],('fog','steel','slate'),(.25,.5),'fog')
    smoke(i,[(280,310),(360,230),(250,150),(330,70)]+spiral(370,50,44,170,440,.5,6),[34,66,62,50,40,34,28,22,18,14,10],SM,(.16,.34,.52),'lilac')
    i.add(S([(160,262,1),(262,232,1),(352,264,1),(346,360,1),(166,360,1)]),['flame','ruby','brown'],[line((150,262),(250,296),(360,262)),L((250,290),(250,380))],group='ruby'); i.add(Polygon([(160,262),(262,232),(352,264),(250,296)]),'straw',group='gold')
    brazier_bowl(i,346); i.add(box(66,328,446,366),['straw','gold','amber'],[L((180,320),(180,380)),L((332,320),(332,380))],group='gold'); return i
def censer():
    i=Icon('incense~censer',focus=(250,340)); smoke(i,[(180,330),(80,300),(110,210),(40,150)]+spiral(64,110,42,150,400,.5,5),[30,60,60,46,40,34,28,22,16,12],('ice','sky','azure'),(.3,.55),'sky'); smoke(i,[(330,330),(440,300),(400,210),(476,150)]+spiral(440,104,44,30,-230,.5,5),[30,60,60,46,40,34,28,22,16,12],('ice','sky','azure','cobalt'),(.3,.55),'sky')
    for x in(150,256,362): p=[(256,40),((256+x)/2+(x-256)*.12,160),(x,312)]; i.add(tube(p,22),['straw','gold','amber'],across(p,[.4,.7],60),group='gold')
    i.add(circ(256,28,40).difference(circ(256,28,16)),'straw',group='gold')
    i.add(P("M150 312C160 236 210 206 256 196C302 206 352 236 362 312Z"),['cream','straw','gold','amber'],[line((210,190),(206,320)),line((302,190),(306,320))],group='gold')
    for x in(206,306,256): i.add(P(f"M{x} 226C{x+22} 256 {x+22} 290 {x} 292C{x-22} 290 {x-22} 256 {x} 226Z"),'flame')
    brazier_bowl(i,330,130); i.add(box(110,302,402,342),['straw','gold','amber'],[L((200,290),(200,350)),L((312,290),(312,350))],group='gold'); return i
def windchimes():
    i=Icon('windchimes'); T=lambda g:tilt(g,38,(200,230))
    for r,c in((190,['violet','purple','purple']),(134,['lilac','violet','violet'])): i.add(circ(200,230,r).difference(circ(200,230,r-30)).intersection(Polygon([(200,230),(-600,300),(-500,-500),(190,-600)])),c,rays(200,230,[-145,-115]),group='violet')
    p=[(150,24),(200,10),(250,24)]; 
    i.add(T(box(160,60,240,440)),['cream','ice','steel','slate'],[T(L((206,40),(206,460)))]+[T(bow((150,y),(250,y),.12)) for y in(170,290)],group='steel')
    i.add(T(S([(150,64),(200,50),(250,64),(250,104),(200,116),(150,104)])),['straw','amber'],[T(L((206,30),(206,130)))],group='gold'); i.add(T(circ(200,18,38).difference(circ(200,18,15))),'gold'); i.add(T(circ(200,440,42,20)),'night',group='steel')
    # the lock springs open
    i.add(tilt(circ(380,300,74).difference(circ(380,300,40)).intersection(box(290,200,470,310)).union(box(306,298,340,350)).union(box(420,298,454,316)),-24,(322,350)),['ice','steel','slate'],[L((380,300),(330,180)),L((380,300),(460,230))],group='steel')
    i.add(S([(286,338,1),(476,338,1),(484,420),(466,500,1),(296,500,1),(278,420)]),['straw','gold','amber','brown'],[line((270,420),(490,420)),line((381,330),(381,512))],group='gold'); i.add(circ(381,402,26).union(Polygon([(368,410),(394,410),(404,464),(358,464)])),'night'); return i
def tiara():
    i=Icon('tiara',focus=(256,190)); c=(256,240)
    for a,l,w in((-90,236,56),(-126,262,46),(-54,262,46)):
        e=(c[0]+l*math.cos(math.radians(a)),c[1]+l*math.sin(math.radians(a))); p=[c,((c[0]+e[0])/2+(a+90)*.4,(c[1]+e[1])/2),e]; i.add(tube(p,[w,w,5]),['cream','straw','amber','flame','ruby'],across(p,[.4,.58,.78],100),group='flame')
    i.add(circ(256,346,226,72).difference(circ(256,354,196,50)),['brown','amber'],rays(256,350,[-150,-90,-30]),group='gold')
    f=lambda x:384+86*math.sqrt(max(0,1-((x-256)/236)**2)); top=lambda x:f(x)-58
    xs=[20,60,96,132,176,216,256,296,336,380,416,452,492]; hi=[30,0,44,0,64,0,150,0,64,0,44,0,30]
    pts=[(x,top(x)-h) for x,h in zip(xs,hi)]+[(x,f(x)) for x in range(492,19,-20)]
    i.add(Polygon(pts),['straw','gold','gold','amber','amber'],[LineString([(x,f(x)-26) for x in range(10,503,12)])]+[L((x,200),(x+(256-x)*-.06,520)) for x in(110,186,326,402)],group='gold')
    for x in(148,364): i.add(circ(x,f(x)-44,22,26),'azure')
    i.add(P("M256 168C300 224 326 262 324 312C318 356 288 378 256 392C224 378 194 356 188 312C186 262 212 224 256 168Z"),['rose','ruby','ruby','wine'],[L((256,140),(256,420)),L((160,296),(350,296))],group='ruby'); i.add(star(256,290,54,20),'cream',group='cream'); return i
def cloak_elven():
    i=Icon('cloak'); i.add(S([(256,6,1),(330,50),(366,130),(350,220),(256,250),(162,220),(146,130),(182,50)]),['lime','leaf','emerald','emerald'],[line((256,0),(256,60)),line((130,110),(190,110)),line((382,110),(322,110))],group='leaf'); i.add(S([(256,58,1),(312,100),(322,170),(256,226),(190,170),(200,100)]),'night')
    for s in(-1,1): i.add(P(f"M{256+s*14} 138Q{256+s*30} 118 {256+s*52} 126Q{256+s*38} 148 {256+s*14} 138Z"),'lime')
    c=cloak(('lime','leaf','emerald','emerald','moss','moss'),'night','gold'); c.l=c.l[:-1]; i.put(c,256,336,360)
    for x,y,r in((130,440,20),(386,440,-20),(150,330,14),(362,330,-14)): i.add(tilt(P(f"M{x} {y-34}Q{x+34} {y} {x} {y+34}Q{x-34} {y} {x} {y-34}Z"),r,(x,y)),'lime' if x<256 else 'leaf',group='leaf')
    i.put(leaf(('cream','straw','gold','amber')),256,216,104,180,cuts=False); return i
def cape():
    i=Icon('cape'); n=[(300,96),(330,104),(362,108),(394,104),(424,92)]; e=[(20,300),(80,420),(190,470),(330,500),(480,470)]; m=[(190,170),(230,250),(290,300),(370,320),(450,290)]
    cs=[curve([a,b,c]) for a,b,c in zip(n,m,e)]; cl=['sky','azure','cobalt','azure']
    for k in range(4):
        a,b=cs[k],cs[k+1]; h=((a[-1][0]+b[-1][0])/2+10,(a[-1][1]+b[-1][1])/2-26); g=Polygon(a+curve([a[-1],h,b[-1]])+b[::-1]).buffer(0)
        i.add(g,[cl[k],['azure','cobalt','indigo','cobalt'][k]],[line((m[k][0]-60,m[k][1]+40),(m[k+1][0]+40,m[k+1][1]+30))],group='azure')
    i.add(S([(280,60),(300,20,1),(360,40),(430,10,1),(452,60),(430,112),(362,128),(300,112)]),['cream','ice','sky'],[L((340,20),(330,140)),L((396,20),(400,140))],group='sky'); i.add(circ(362,96,30),'gold')
    i.put(shield(('straw','gold','amber','gold'),('rose','ruby','wine','ruby','wine')),160,170,290); return i
def travel_clothes():
    i=Icon('cape~travel')
    for s,c in((-1,['copper','leather','brown']),(1,['leather','brown','umber'])): i.add(S([(256+s*40,60),(256+s*130,90),(256+s*190,250),(256+s*216,440,1),(256+s*150,420),(256+s*100,470,1),(256+s*60,300)]),c,[line((256+s*120,60),(256+s*140,480)),line((256+s*220,290),(256+s*60,270))],group='leather')
    for s,c in((-1,['cream','paper']),(1,['paper','straw'])): p=[(256+s*88,130),(256+s*140,220),(256+s*126,310)]; i.add(tube(p,[70,64,50]),c,across(p,[.55],90),group='cream')
    i.add(S([(170,96,1),(342,96,1),(350,250),(384,460,1),(256,478),(128,460,1),(162,250)]),['lime','leaf','emerald','emerald','moss'],[line((256,80),(256,500)),line((200,290),(190,480)),line((312,290),(322,480)),line((140,190),(256,210),(372,190))],group='leaf')
    i.add(Polygon([(214,90),(298,90),(256,190)]),'cream'); i.add(S([(156,264),(256,282),(356,264),(360,302),(256,322),(152,302)]),['copper','brown'],[L((200,250),(196,330)),L((312,250),(316,330))],group='leather'); i.add(box(230,266,282,326),'gold'); i.add(S([(316,308,1),(376,308,1),(384,370),(346,386),(310,370)]),['copper','leather'],[L((300,336),(390,336))],group='leather')
    i.add(S([(156,50),(210,20),(256,44),(302,20),(356,50),(378,110),(300,116),(256,96),(212,116),(134,110)]),['copper','copper','leather','brown'],[L((256,20),(256,120)),L((190,20),(180,130)),L((322,20),(332,130))],group='leather'); return i
# ---------------------------------------------------- group 2
def bat_wing():
    i=Icon('bat-wing',focus=(256,150)); A=(214,120)
    T=[(10,150),(0,300),(50,420),(140,500),(250,470)]
    for s in(0,1):
        f=(lambda g:mirror(g)) if s else (lambda g:g)
        d="M214 96L120 60L10 150Q56 210 0 300Q62 330 50 420Q120 420 140 500Q190 440 262 480L262 96Z"
        i.add(f(P(d)),[['lilac','violet','violet','purple'],['violet','violet','purple','indigo']][s],[f(line(A,((A[0]+x)/2-10,(A[1]+y)/2-14),(x-(A[0]-x)*.05,y+(y-A[1])*.05))) for x,y in T[1:4]]+[f(line((-10,215),(110,250),(190,330),(262,360)))],group='violet')
    for s in(0,1):
        f=(lambda g:mirror(g)) if s else (lambda g:g); i.add(f(tube([(236,112),(120,58),(16,140)],[30,24,12])),['lilac','violet'],[f(L((120,20),(130,110)))],group='lilac'); i.add(f(Polygon([(196,96),(170,0),(250,52)])),'lilac',group='lilac')
    h=hood(('lilac','violet','purple','violet','lilac'),'gold'); i.put(h,256,140,240,cuts=False); return i
def manta():
    i=auto('manta-ray',['aqua','sky','azure','cobalt','indigo'],hole={0:'cream',1:'cream',2:'cream',3:'cream'},focus=(330,150),panes=12); return i
def cubeforce():
    i=Icon('cubeforce',focus=(256,250)); H=[(256,22),(458,138),(458,372),(256,488),(54,372),(54,138)]; c=(256,255)
    for q,k,m,n in(([c,H[5],H[0],H[1]],('cream','ice','aqua','ice'),L((100,40),(412,236)),L((412,40),(100,236))),([c,H[3],H[4],H[5]],('sky','azure','cobalt','azure'),L((155,150),(155,500)),L((20,236),(290,390))),([c,H[1],H[2],H[3]],('lilac','violet','purple','violet'),L((357,150),(357,500)),L((492,236),(222,390)))):
        g=Polygon(q); i.add(g,list(k),[m,n],group=k[1]); i.add(grow(g,.42,g.centroid.coords[0]),{'cream':'sky','sky':'aqua','lilac':'pink'}[k[0]],group=k[1])
    e=unary_union([cap(*H[n],*H[(n+1)%6],30) for n in range(6)]+[cap(*c,*H[n],30) for n in(1,3,5)]+[circ(x,y,28) for x,y in H]).buffer(1)
    i.add(e,['straw','gold','gold','amber','amber'],[L((0,250),(120,262)),L((392,262),(512,250)),L((130,40),(190,130)),L((382,40),(322,130)),L((130,470),(190,390)),L((382,470),(322,390)),L((200,372),(312,372))],group='gold')
    i.put(star5(('cream','straw','gold')),256,254,180); return i
def decanter():
    """a tipped jug, the water never ends"""
    i=Icon('pouring-pot',focus=(150,110)); a=Part()
    a.add(S([(216,80,1),(296,80,1),(290,180),(390,270),(410,380),(340,480),(172,480),(102,380),(122,270),(222,180)]),['rose','ruby','ruby','wine','wine'],[line((256,60),(210,280),(220,500)),line((256,60),(302,280),(292,500)),line((100,350),(256,372),(410,350))],group='ruby')
    a.add(S([(184,30,1),(328,30,1),(304,96,1),(208,96,1)]),['straw','gold'],[L((256,20),(256,110))],group='gold'); a.add(S([(212,170),(256,182),(300,170),(310,214),(256,226),(202,214)]),'gold'); a.add(S([(166,464,1),(346,464,1),(366,514,1),(146,514,1)]),['gold','amber'],[L((256,450),(256,530))],group='gold')
    w=[(330,176),(410,220),(424,330),(410,430)]
    i.add(unary_union([tube(w,[70,110,120,170]),S([(90,500),(130,440),(80,372,1),(200,410),(280,380),(400,400),(470,380),(530,410),(610,360,1),(576,440),(606,500),(350,524)])]),['ice','aqua','sky','azure','azure','cobalt'],[line((320,170),(410,240),(420,350),(390,540)),line((340,330),(420,320),(500,330)),line((60,450),(250,440),(400,460),(620,440)),line((230,380),(240,540)),line((490,380),(500,540))],group='sky')
    i.put(a,176,170,370,122)
    for x,y,s in((230,336,80),(540,280,80)): i.put(drop(),x,y,s,cuts=False)
    return i
HEARTP=P("M0 46C-28 24 -50 4 -50 -20C-50 -40 -34 -50 -22 -50C-10 -50 -2 -40 0 -30C2 -40 10 -50 22 -50C34 -50 50 -40 50 -20C50 4 28 24 0 46Z")
SPADE=unary_union([P("M0 -56C26 -28 50 -10 50 12C50 32 34 40 22 38C12 37 4 30 0 22C-4 30 -12 37 -22 38C-34 40 -50 32 -50 12C-50 -10 -26 -28 0 -56Z"),Polygon([(-6,10),(6,10),(18,56),(-18,56)])])
CLUB=unary_union([circ(0,-26,26),circ(-26,10,26),circ(26,10,26),Polygon([(-6,0),(6,0),(18,54),(-18,54)])])
DIAM=S([(0,-58,1),(42,0,1),(0,58,1),(-42,0,1)])
def card(i,x,y,rot,edge,field,deco=(),w=170,h=250,cuts=True):
    T=lambda g:AF.translate(AF.rotate(g,rot,origin=(0,0)),x,y); b=lambda m:box(-w/2+m+16,-h/2+m+16,w/2-m-16,h/2-m-16).buffer(16)
    i.add(T(b(0)),[edge] if isinstance(edge,str) else list(edge),[T(L((-200,-200),(200,200)))] if not isinstance(edge,str) else (),group=edge if isinstance(edge,str) else edge[0])
    if field: i.add(T(b(18)),list(field),[T(L((-200,-150),(200,150))),T(L((200,-150),(-200,150)))] if len(field)>1 else (),group=field[0])
    for g,c in deco: i.add(T(g),c,[T(L((0,-200),(0,200)))] if not isinstance(c,str) else (),group=c if isinstance(c,str) else c[0])
def cards():
    i=Icon('card-random',focus=(120,120)); PV=(256,520)
    for a,p,c,e in((-48,CLUB,['emerald','moss'],['ice','sky']),(-16,DIAM,['flame','ruby'],['cream','paper']),(16,SPADE,['azure','cobalt'],['straw','gold']),(48,HEARTP,['rose','ruby'],['cream','paper'])):
        t=math.radians(a); x,y=PV[0]+300*math.sin(t),PV[1]-300*math.cos(t)
        card(i,x,y,a,e,None,[(move(grow(p,1.15,(0,0)),-20 if a<48 else 0,-60 if a<48 else -20),c)],190,300)
    return i
def illusions():
    i=Icon('card-random~illusions',focus=(256,190))
    smoke(i,[(180,330),(80,240),(130,150),(60,90)]+spiral(94,60,38,140,400,.5,5),[60,80,66,46,40,34,28,22,16,12],('aqua','teal','teal'),(.25,.5),'aqua'); smoke(i,[(340,330),(440,240),(380,150),(450,90)]+spiral(416,60,38,40,-220,.5,5),[60,80,66,46,40,34,28,22,16,12],('pink','magenta','violet'),(.25,.5),'magenta')
    for x,r in((150,-24),(362,24)): card(i,x,350,r,'straw',['violet','purple','indigo'],[],180,270)
    card(i,256,330,0,['straw','gold'],['lilac','violet','purple','violet'],[],200,300); i.put(eye(('aqua','teal'),'round',('pink','magenta'),'cream'),256,316,250,cuts=False); glint(i,256,60,54); return i
def many_things():
    i=Icon('own-deck-of-many-things',focus=(256,240))
    card(i,120,290,-22,['straw','gold'],['sky','azure','cobalt','indigo'],[],186,290); card(i,392,290,22,['gold','amber'],['rose','ruby','wine'],[],186,290); card(i,256,270,0,['cream','straw'],['violet','purple','indigo','purple'],[],204,320)
    i.put(moon(),108,286,110,-22,cuts=False); i.put(sun(('cream','straw'),('gold','amber')),404,286,140,cuts=False); i.put(skull('ruby'),256,268,136,cuts=False)
    glint(i,60,70,46); glint(i,452,70,46); glint(i,256,54,54); return i
def shackle(cols=('cream','ice','steel','slate')):
    a=Part(); c=(256,280); a.add(circ(*c,190).difference(circ(*c,118)),list(cols),rays(*c,[-150,-95,-30,20,80,140]),group=cols[2]); a.add(circ(256,86,52).difference(circ(256,86,20)),cols[1],group=cols[2])
    a.add(S([(196,420,1),(316,420,1),(326,506,1),(186,506,1)]),['straw','gold'],[L((256,400),(256,430))],group='gold'); return a.mark(circ(256,452,13).union(box(250,452,262,486)))
def manacles(name='manacles',m=('cream','ice','steel','slate'),ch=('ice','steel','slate'),rift=None):
    i=Icon(name); 
    if rift:
        for x,y in((124,344),(388,344)): i.put(portal(rift,None),x,y,190)
    i.put(chain([(20,330),(130,60),(256,20),(382,60),(492,330)],150,ch),256,130,330)
    i.put(shackle(m),118,330,330,14); i.put(shackle(m),394,330,330,-14)
    if rift: glint(i,256,330,56); glint(i,256,440,34)
    return i
def pouch(i,cols,tie,inside,x=256,y=300,flapcols=None):
    i.add(circ(x,y-126,122,40),cols[-1],group=cols[1]); i.add(circ(x,y-128,96,26),inside)
def pouch_front(i,cols,tie,x=256,y=300,tag=None):
    i.add(S([(x-124,y-128),(x-60,y-104),(x,y-98),(x+60,y-104),(x+124,y-128),(x+112,y-60),(x+176,y+40),(x+186,y+130),(x+130,y+196),(x,y+206),(x-130,y+196),(x-186,y+130),(x-176,y+40),(x-112,y-60)]),list(cols),[line((x-70,y-130),(x-60,y-60),(x-104,y+60),(x-90,y+230)),line((x+70,y-130),(x+60,y-60),(x+104,y+60),(x+90,y+230)),line((x,y-130),(x-4,y+230))],group=cols[1])
    p=[(x-126,y-72),(x-60,y-54),(x,y-50),(x+60,y-54),(x+126,y-72)]; i.add(tube(p,30),['straw',tie,'amber'],across(p,[.3,.7],60),group=tie)
    for s in(-1,1): q=[(x+s*6,y-48),(x+s*40,y),(x+s*30,y+56)]; i.add(tube(q,[18,18,16]),tie); i.add(circ(x+s*30,y+66,18),'amber',group=tie)
LE=('copper','leather','leather','brown','brown')
def pouch_plain():
    i=Icon('powder-bag'); i.add(S([(130,60),(170,20),(256,44),(342,20),(382,60),(350,120),(256,140),(162,120)]),['copper','leather','leather','brown'],[line((190,0),(210,150)),line((322,0),(302,150)),line((256,0),(256,160))],group='leather'); pouch_front(i,LE,'gold',256,268)
    i.add(circ(256,400,42),'gold'); i.add(circ(256,400,22),'ruby'); return i
def pouch_components():
    i=Icon('powder-bag~components',focus=(256,120)); pouch(i,('leaf','emerald','moss'),'gold','night'); i.put(leaf(),130,120,210,-30); i.put(plume(('cream','ice','sky','azure')),380,110,250,28); i.put(crystals(('cream','pink','magenta','violet','purple')),256,110,190); i.add(box(110,240,402,300).intersection(box(0,0,0,0)),'gold') if 0 else None
    pouch_front(i,('emerald','emerald','moss','petrol'),'gold'); i.put(star5(),256,410,96,cuts=False); return i
def pouch_sand():
    i=Icon('powder-bag~sand'); i.add(S([(120,170),(180,90),(256,50),(332,90),(392,170),(256,210)]),['cream','straw','gold','amber'],[line((256,40),(220,120),(200,220)),line((256,40),(300,120),(330,220))],group='straw'); pouch_front(i,('fur','fur','wood','brown'),'ruby')
    i.add(S([(20,506,1),(60,440),(120,404),(180,440),(236,506,1)]),['straw','gold'],[line((110,390),(130,520))],group='straw'); i.add(tube([(150,190),(118,260),(110,410)],[26,34,30]),['straw','gold'],across([(150,190),(118,260),(110,410)],[.5],60),group='straw'); return i
def pouch_vanish():
    i=Icon('powder-bag~vanish',focus=(256,130)); pouch(i,('ice','sky','azure'),'gold','violet')
    smoke(i,[(236,190),(170,120),(250,70),(190,30)],[70,72,50,12],('cream','lilac','pink'),(.35,.65),'lilac'); smoke(i,[(290,190),(370,130),(330,60),(400,20)],[56,60,44,10],('lilac','violet'),(.35,.65),'lilac')
    pouch_front(i,('cream','ice','sky','azure','cobalt'),'gold'); i.add(circ(256,416,44).difference(circ(280,402,40)),'cream',group='cream'); glint(i,90,110,50); glint(i,452,130,38); glint(i,60,230,26); return i
def powder():
    i=Icon('powder',focus=(230,190)); i.add(S([(20,470),(70,400),(140,330),(196,250),(256,220),(316,250),(372,330),(442,400),(492,470),(420,494),(256,500),(92,494)]),['cream','straw','straw','gold','gold','amber','copper','copper'],[line((256,200),(200,330),(140,520)),line((256,200),(300,340),(330,520)),line((40,400),(170,410),(256,370),(360,410),(480,390))],group='gold')
    i.add(circ(256,160,86),['sky','azure','cobalt'],[line((160,170),(250,130),(350,170)),line((250,130),(262,260))],group='azure'); i.add(S([(196,150),(214,112),(250,100),(240,122),(218,142),(210,170)]),'cream',group='azure')
    for x,y,s,r in((86,150,130,0),(420,110,120,0),(400,240,80,0)): s and i.put(drop(),x,y,s,r+(180 if 0 else 0),cuts=s>100)
    return i
def dust_cloud():
    """a mighty sneeze"""
    i=Icon('dust-cloud',focus=(300,300)); i.put(profile(('tan','tan','bronze'),('night','indigo'),'ruby'),150,270,400,-8)
    for x,y,r,c in((500,190,84,['straw','gold']),(500,420,84,['gold','amber']),(560,306,90,['straw','gold','amber']),(430,310,66,['cream','straw'])):
        i.add(puff(x,y,r,c,int(x)),c,[line((x-r*1.2,y+8),(x,y-10),(x+r*1.2,y+8))],group='amber')
    i.add(S([(312,322,1),(350,312),(390,290),(392,350),(350,344)]),['cream','straw'],group='cream')
    for x,y,r in((390,190,24),(400,430,24),(440,110,20)): i.add(circ(x,y,r),'lime',group='lime')
    return i
def plume(cols=('cream','ice','sky','azure'),shaft='gold'):
    """one feather, tip up, stem = grip"""
    a=Part(grip=(256,500)); a.add(P("M262 60C180 60 150 170 160 270L196 262L164 320C170 370 200 410 250 420Z"),list(cols[:3]),[bow((262,190),(140,130),.05),bow((258,280),(140,220),.05),bow((254,370),(140,330),.05)],group=cols[1])
    a.add(P("M262 60C250 20 290 0 300 4C360 60 376 180 356 270L322 262L346 320C336 370 300 410 250 420Z"),list(cols[1:]),[bow((262,190),(390,110),-.05),bow((258,280),(390,200),-.05),bow((254,370),(390,310),-.05)],group=cols[1])
    return a.add(tube([(272,70),(258,260),(236,506)],[8,18,22]),shaft)
def quiver_body(i,T,cols,trim,w=78):
    i.add(T(S([(256-w,190,1),(256+w,190,1),(256+w-16,470,1),(256,500),(256-w+16,470,1)])),list(cols),[T(line((256-w-20,290),(256,306),(256+w+20,290))),T(line((256-w-20,390),(256,406),(256+w+20,390))),T(L((256,180),(256,520)))],group=cols[1])
    for y in(176,430): i.add(T(S([(256-w-10+(y>300)*14,y,1),(256,y+14),(256+w+10-(y>300)*14,y,1),(256+w+6-(y>300)*14,y+46,1),(256,y+60),(256-w-6+(y>300)*14,y+46,1)])),list(trim),[T(L((256-w*.4,y-20),(256-w*.4,y+90))),T(L((256+w*.4,y-20),(256+w*.4,y+90)))],group=trim[1])
def fletch(i,T,x,y,c,lean=0):
    R=lambda g:T(tilt(g,lean,(x,240))); i.add(R(cap(x,y,x,240,16)),'wood')
    i.add(R(Polygon([(x-3,y),(x-34,y-22),(x-34,y+78),(x-3,y+104)])),c[0],group=c[0]); i.add(R(Polygon([(x+3,y),(x+34,y-22),(x+34,y+78),(x+3,y+104)])),c[1],group=c[0])
def quiver():
    i=Icon('quiver'); T=lambda g:tilt(g,28); p=[(330,220),(440,260),(420,420),(312,470)]; i.add(T(tube(p,26)),['copper','brown'],[T(l) for l in across(p,[.35,.65],70)],group='leather')
    for x,y,c,l in((200,20,('sky','azure'),-9),(312,20,('gold','amber'),9),(256,-20,('rose','ruby'),0)): fletch(i,T,x,y,c,l)
    quiver_body(i,T,LE,('straw','gold','amber')); return i
def quiver_bolts():
    i=Icon('quiver~bolts'); T=lambda g:tilt(g,24)
    for x,y in((186,90),(326,90),(256,60)):
        i.add(T(cap(x,y+40,x,260,20)),'wood'); i.add(T(Polygon([(x,y-60),(x-32,y+44),(x,y+30)])),'cream',group='ice'); i.add(T(Polygon([(x,y-60),(x+32,y+44),(x,y+30)])),'sky',group='ice')
    i.add(T(S([(130,220,1),(382,220,1),(366,490,1),(146,490,1)])),('ruby','ruby','wine','wine'),[T(L((256,200),(256,520))),T(L((100,350),(400,350)))],group='ruby')
    for y in(206,420): i.add(T(box(120+(y>300)*10,y,392-(y>300)*10,y+44)),['straw','gold','amber'],[T(L((210,y-9),(210,y+60))),T(L((302,y-9),(302,y+60)))],group='gold')
    i.add(T(circ(256,340,40)),'gold'); i.add(T(circ(256,340,20)),'cream',group='gold'); return i
def quiver_efficient():
    i=Icon('quiver~efficient'); T=lambda g:tilt(g,24)
    i.add(T(tube([(120,470),(60,330),(70,170),(150,30)],[16,30,30,14])),['wood','brown','brown'],[T(l) for l in across([(120,470),(60,330),(70,170),(150,30)],[.35,.65],70)],group='wood')
    i.add(T(cap(330,30,330,240,20)),'wood'); i.add(T(Polygon([(330,-70),(292,20),(330,56)])),'cream',group='ice'); i.add(T(Polygon([(330,-70),(368,20),(330,56)])),'sky',group='ice')
    for x,y,c,l in((196,40,('lime','leaf'),-6),(258,10,('rose','ruby'),0)): fletch(i,T,x,y,c,l)
    quiver_body(i,T,('aqua','sky','azure','cobalt','cobalt'),('straw','gold','amber'),96); i.put(star5(),T(Point(256,340)).x,T(Point(256,340)).y,110,24,cuts=False); return i
def vessel(cols=('straw','gold','amber','brown'),band='ruby',rnd=1):
    """brass bottle, long neck; mouth at (256,60)"""
    a=Part(grip=(256,60)); a.add(S([(226,70,1),(286,70,1),(282,190),(360,260),(400,360),(330,450),(182,450),(112,360),(152,260),(230,190)]),list(cols),[line((256,50),(204,280),(214,470)),line((256,50),(308,280),(298,470)),line((100,320),(256,340),(412,320))],group=cols[1])
    a.add(S([(190,440,1),(322,440,1),(356,504,1),(156,504,1)]),[cols[1],cols[2]],[L((256,430),(256,520))],group=cols[1]); a.add(S([(206,46,1),(306,46,1),(296,90,1),(216,90,1)]),cols[0],group=cols[1]); a.add(S([(220,170),(256,180),(292,170),(300,204),(256,216),(212,204)]),band); return a.add(circ(256,374,40),band,group=band)
def efreeti():
    """fire genie with crossed arms rises from his brass bottle"""
    i=Icon('bottle-vapors',focus=(256,130))
    p=[(256,250),(300,330),(220,370),(256,420)]; i.add(tube(p,[150,110,64,34]),['amber','flame','ruby'],across(p,[.3,.55,.78],220),group='flame')
    i.put(vessel(),256,440,190)
    i.put(flame(('ruby','flame','ruby','wine'),('gold','amber','flame'),('gold','straw')),256,20,250)
    i.add(S([(210,130,1),(302,130,1),(330,160),(420,170),(456,240),(430,310,1),(256,330),(82,310,1),(56,240),(92,170),(182,160)]),['flame','ruby','ruby','wine'],[line((256,120),(256,330)),line((170,150),(150,220),(160,330)),line((342,150),(362,220),(352,330))],group='ruby')
    for m in(1,0):
        f=mirror if m else (lambda g:g); q=[(70,250),(130,318),(330,262)]; i.add(f(tube(q,[84,74,58])),['amber','flame'] if not m else ['flame','ruby'],[f(l) for l in across(q,[.32],140)],group='amber')
        i.add(f(circ(330,262,34)),'amber',group='amber'); i.add(f(tilt(box(196,266,234,330),-16,(214,298))),'gold',group='gold')
    for m in(0,1):
        f=mirror if m else (lambda g:g); q=[(206,60),(140,50),(120,-10),(150,-70)]; i.add(f(tube(q,[46,44,32,4])),['cream','straw','gold'],[f(l) for l in across(q,[.5],90)],group='cream')
    i.add(S([(196,40),(256,16),(316,40),(320,110),(290,160),(256,200,1),(222,160),(192,110)]),['amber','flame'],[line((256,10),(256,60)),line((186,130),(226,134),(256,126),(286,134),(326,130))],group='amber')
    for m in(0,1):
        f=mirror if m else (lambda g:g); i.add(f(Polygon([(206,66),(246,86),(212,98)])),'cream',group='cream')
    i.mark(S([(228,140),(256,150),(284,140),(256,166)])); return i
def gaseous():
    i=Icon('bottle-vapors~gaseous',focus=(256,200))
    smoke(i,[(256,250),(340,190),(230,120),(300,60)]+spiral(340,58,40,180,440,.5,5),[50,96,80,56,46,40,32,24,18,12],('cream','fog','ice','steel'),(.16,.36,.56),'fog'); smoke(i,[(246,250),(130,200),(150,110),(80,70)]+spiral(110,44,34,130,390,.5,5),[40,70,60,44,36,30,24,20,16,12],('ice','aqua','teal'),(.28,.5),'aqua')
    a=Part(); a.add(S([(218,210,1),(294,210,1),(294,270),(400,480,1),(380,506,1),(132,506,1),(112,480,1),(218,270)]),['cream','ice','aqua','sky'],[line((190,200),(200,520)),line((322,200),(312,520))],group='ice'); a.add(S([(196,350),(256,364),(316,350),(364,470),(346,482,1),(166,482,1),(148,470)]),['fog','steel','aqua','teal'],[line((200,330),(256,420),(220,500)),line((330,340),(256,420),(330,500))],group='teal'); a.add(box(200,196,312,236),'gold'); i.put(a,256,356,320); return i
RU=('pink','rose','ruby','ruby','wine','wine'); SA=('cream','ice','sky','azure','cobalt','navy'); EM=('cream','mint','leaf','emerald','moss','moss'); TO=('cream','straw','gold','amber','copper','brown')
def stepcut(c):
    a=Part(); o=[(120,20),(392,20),(492,120),(492,392),(392,492),(120,492),(20,392),(20,120)]; q=[(256+(x-256)*.55,256+(y-256)*.55) for x,y in o]; k=[c[0],c[1],c[2],c[4],c[4],c[3],c[3],c[2]]
    for n in range(8): a.add(Polygon([o[n],o[(n+1)%8],q[(n+1)%8],q[n]]),k[n],group=c[2])
    return a.add(Polygon(q),[c[1],c[2],c[3]],[L((60,300),(330,30)),L((180,480),(480,180))],group=c[2])
def roundcut(c,r=1.0):
    a=Part(); O=[(256+240*r*math.cos(math.radians(t)),256+240*math.sin(math.radians(t))) for t in range(-90,270,45)]; I=[(256+126*r*math.cos(math.radians(t)),256+126*math.sin(math.radians(t))) for t in range(-67,293,45)]; k=[2,3,4,4,3,3,2,1]
    for n in range(8): a.add(Polygon([O[n],O[(n+1)%8],I[n]]),c[k[n]],group=c[2]); a.add(Polygon([O[n],I[n],I[n-1]]),c[max(0,k[n]-1)],group=c[2])
    return a.add(Polygon(I),[c[0],c[1],c[2]],[L((100,300),(380,120)),L((150,420),(420,240))],group=c[2])
def gems_():
    i=Icon('gems'); i.put(stepcut(EM),142,146,230,-14,cuts=False); i.put(roundcut(SA),378,150,220,10,cuts=False); i.put(gem(RU),148,376,250,-8); i.put(roundcut(TO,.72),380,380,250,24,cuts=False); return i
def gem_air():
    i=Icon('saphir')
    for y,x,w,u in((110,40,360,True),(300,-10,430,True),(410,60,310,False)): i.put(gust(x,y,w,52,46,('cream','ice','aqua','teal'),u,(.2,.66)),250+(x+w-390)*.4,y,w+60)
    i.put(roundcut(SA,.8),226,256,370,-14); return i
def gem_earth():
    i=Icon('topaz')
    for x,y,s,r,c in((90,390,220,-26,('copper','copper','wood','brown','umber')),(424,396,210,26,('copper','wood','brown','umber','umber'))): i.put(shard(c),x,y,s,r,cuts=False)
    i.add(S([(20,506,1),(60,430,1),(140,410,1),(200,440,1),(320,430,1),(390,404,1),(460,440,1),(496,506,1)]),['tan','copper','brown','umber'],[line((140,400),(170,520)),line((320,420),(300,520)),line((400,390),(420,520))],group='brown'); i.put(gem(TO),256,230,430); return i
def gem_water():
    i=Icon('emerald'); i.put(stepcut(EM),256,206,370,0)
    W=S([(6,470),(30,360),(110,300),(190,330),(196,390),(150,400),(140,370),(190,420),(290,430),(380,400),(420,330),(506,320,1),(470,400),(500,480,1),(256,506)]); i.add(W,['cream','aqua','sky','azure','cobalt'],[line((60,300),(90,420),(80,520)),line((190,400),(220,460),(210,520)),line((360,390),(340,520)),line((0,450),(200,470),(500,430))],group='sky')
    i.put(drop(),452,240,84,20,cuts=False); return i
def eversmoking():
    i=Icon('smoking-orb',focus=(200,130))
    for x,y,r,c in((90,110,92,['fog','steel','slate']),(210,80,96,['cream','fog','steel']),(340,110,92,['fog','steel','slate']),(420,200,70,['steel','slate','slate']),(350,236,54,['cream','fog','steel'])): i.add(puff(x,y,r,c,int(x),7),c,[line((x-r*1.3,y+16),(x-10,y-12),(x+r*1.3,y+20))],group='steel')
    a=Part(grip=(256,30)); a.add(circ(256,280,170),['mint','leaf','emerald','emerald','moss'],[line((256,60),(170,280),(220,470)),line((256,60),(342,280),(292,470)),line((60,270),(256,300),(452,270))],group='emerald'); a.add(S([(216,20,1),(296,20,1),(290,130,1),(222,130,1)]),['gold','amber'],[L((180,70),(330,70))],group='gold'); a.add(S([(170,426,1),(342,426,1),(362,466,1),(150,466,1)]),['gold','amber'],[L((256,410),(256,480))],group='gold'); i.put(a,330,264,300,38,grip=True); i.add(tilt(S([(20,330,1),(76,320,1),(84,400,1),(12,400,1)]),-24,(50,360)),['wood','brown'],[L((0,350),(110,370))],group='wood'); return i
def eagle():
    i=Icon('eagle-head',focus=(300,140))
    N=P("M250 40C330 20 396 60 410 120L400 210C360 250 330 280 330 330L372 420L318 400L300 480L250 420L200 506L170 420L96 480L104 400L14 440C70 380 90 320 100 250C110 130 160 60 250 40Z")
    i.add(N,['cream','cream','paper','straw','fur','brown','brown','umber'],[line((250,20),(190,150),(110,220),(80,250)),line((400,215),(280,230),(190,280),(90,320)),line((340,330),(260,340),(180,380),(60,420)),line((190,150),(210,290),(180,430)),line((290,230),(270,340),(260,430))],group='cream')
    i.add(P("M392 100C450 100 500 150 500 250C470 222 446 214 404 224L356 214C350 170 360 120 392 100Z"),['straw','gold','amber'],[line((350,172),(420,176),(510,240)),line((420,80),(430,240))],group='gold'); i.add(S([(286,120,1),(390,126,1),(372,164),(330,172),(300,150)]),'gold'); i.mark(circ(342,144,15)); i.mark(tube([(272,108),(396,118)],[8,14])); return i
def feathers():
    i=Icon('two-feathers'); i.put(plume(('straw','gold','amber','copper')),170,280,440,-34); i.put(plume(('cream','aqua','sky','azure')),334,250,480,24); glint(i,440,440,44); return i
def anchor():
    i=Icon('anchor'); a=Part(); r=[(256,40),(400,90),(330,200),(180,250),(190,360),(330,400),(350,300)]
    p=[(60,300),(110,420),(256,476),(402,420),(452,300)]; a.add(tube(p,[30,58,72,58,30]),['ice','steel','slate','slate'],across(p,[.25,.5,.75],100),group='steel')
    a.add(box(226,110,286,470),['cream','ice','steel','slate'],[bow((200,250),(300,250),.08),bow((200,370),(300,370),.08)],group='steel'); 
    for s in(0,1): f=mirror if s else (lambda g:g); a.add(f(Polygon([(10,330),(44,216),(126,316)])),['cream','steel'][s],group='steel')
    a.add(tube([(130,150),(382,150)],44),['copper','leather','brown'],[L((200,100),(200,200)),L((312,100),(312,200))],group='leather'); a.add(circ(130,150,28),'gold'); a.add(circ(382,150,28),'gold'); a.add(circ(256,62,62).difference(circ(256,62,30)),['straw','gold','amber'],rays(256,62,[-20,90,200]),group='gold')
    i.put(a,256,256,440,18); q=[(300,60),(420,120),(330,250),(200,280),(190,380),(330,360),(400,440)]; i.add(tube(q[2:5],[30,34,30]),['straw','fur'],across(q[2:5],[.3,.6],60),group='fur'); return i
def roc():
    i=Icon('bird-claw',focus=(256,120)); c=('straw','gold','amber','copper')
    i.add(S([(210,360,1),(302,360,1),(356,490,1),(300,470),(256,506,1),(212,470),(156,490,1)]),['copper','brown','umber'],[line((236,340),(216,500)),line((276,340),(296,500))],group='brown')
    i.put(wing(('gold','amber','copper','leather')),130,210,290); i.put(wing(('amber','copper','leather','brown')),382,210,290,flip=True)
    i.add(S([(256,110),(330,190),(330,300),(290,390),(256,410),(222,390),(182,300),(182,190)]),['straw','gold','amber','copper','brown'],[line((160,230),(256,260),(352,230)),line((160,310),(256,344),(352,310)),line((256,230),(256,420))],group='amber')
    i.add(S([(256,30),(320,70),(326,140),(290,190),(256,204),(222,190),(186,140),(192,70)]),['cream','paper'],[L((256,20),(256,90))],group='cream'); i.add(P("M222 118Q256 90 290 118Q286 170 256 214Q226 170 222 118Z"),['gold','amber'],[L((256,80),(256,220))],group='gold')
    for s in(-1,1): i.mark(circ(256+s*42,108,11)); i.add(S([(256+s*20,380),(256+s*50,372),(256+s*70,420),(256+s*56,456,1),(256+s*44,424),(256+s*30,460,1),(256+s*18,420)]),'gold')
    return i

# ---------------------------------------------------- group 3
def fan():
    i=Icon('fluffy-wing',focus=(230,120))
    for a,c in((-64,('aqua','teal','teal','petrol')),(64,('teal','petrol','teal','petrol')),(-33,('straw','gold','amber','copper')),(33,('gold','amber','copper','copper')),(0,('cream','aqua','sky','azure'))): i.put(plume(c),256,400,420,a,grip=True,cuts=abs(a)<60 or None)
    i.add(S([(256,250),(330,300),(312,380),(256,400),(200,380),(182,300)]),['straw','gold','amber'],rays(256,330,[-90,30,150]),group='gold'); i.add(tube([(256,390),(256,520)],[44,34]),['copper','brown'],[L((200,450),(312,456))],group='leather'); i.add(circ(256,330,34),'ruby')
    i.put(gust(0,200,170,44,36),420,440,210); i.put(gust(0,200,170,44,36),92,440,210,flip=True); return i
def swan():
    i=auto('swan',['cream','cream','paper','ice','fog'],['ice','sky','steel'],focus=(420,80),drop=(2,),panes=9,region=[(box(438,118,520,175),'amber')]); i.mark(circ(433,108,12))
    i.add(S([(60,330,1),(150,372),(260,380),(350,360),(410,300,1),(400,372),(350,420),(120,420)]),['straw','gold','gold','amber'],[line((170,340),(180,440)),line((260,340),(260,440)),line((340,330),(330,440))],group='gold')
    for x in(180,260,335): i.add(circ(x,398,16),'ruby',group='gold')
    i.add(S([(4,440,1),(60,410),(120,430),(180,412),(250,430),(320,412),(390,430),(440,404),(508,430,1),(440,490),(256,506),(70,490)]),['aqua','sky','azure','azure','cobalt'],[line((0,460),(120,456),(256,470),(400,456),(510,460)),line((180,400),(200,520)),line((330,400),(320,520))],group='azure'); return i
def whip(name='whip',c=('fur','copper','leather','brown','umber'),h=('ruby','wine'),g='gold',sp=False):
    i=Icon(name,focus=(250,130)); p=[(140,360),(120,210),(210,80),(360,60),(462,170),(440,320),(320,390),(230,310),(270,210),(360,220)]
    i.add(tube(p,[46,46,44,42,40,36,32,28,22,10]),list(c),across(p,[.08,.18,.28,.38,.48,.58,.68,.78,.88],80,.14),group=c[2])
    q=[(144,340),(100,430),(40,500)]; i.add(tube(q,[62,58,64]),[g,h[0],h[1],h[0],h[1],g],across(q,[.2,.36,.52,.68,.84],110),order=lambda z:-z.centroid.y*-1,group=h[0]); glint(i,374,222,52)
    if sp: i.put(plume(('cream','ice','sky','azure')),420,430,170,40); glint(i,300,470,30)
    return i
def totem():
    i=Icon('totem',focus=(260,120)); i.put(wing(('cream','straw','gold','amber')),150,136,290,6)
    t=[(150,370),(66,380),(40,300),(84,250)]; i.add(tube(t,[36,30,26,24]),['leaf','emerald'],across(t,[.4,.7],60),group='emerald'); i.add(S([(84,270),(50,240),(80,190,1),(124,220),(120,260)]),'gold')
    i.add(S([(220,170),(300,160),(352,230),(340,320),(330,424,1),(120,424,1),(110,340),(160,250)]),['mint','leaf','emerald','emerald','moss'],[line((200,160),(270,250),(360,250)),line((270,250),(250,330),(262,440))],group='emerald')
    i.add(S([(170,270),(236,300),(250,370),(270,424,1),(120,424,1),(100,360),(120,300)]),['leaf','emerald','moss'],[line((90,350),(180,350),(260,380))],group='emerald')
    f=[(320,270),(330,350),(334,412)]; i.add(tube(f,[62,48,50]),['mint','leaf','emerald'],across(f,[.35,.75],80),group='emerald'); i.add(S([(306,392),(380,396),(400,430,1),(300,430,1)]),'gold')
    i.add(S([(216,200),(214,110),(200,40,1),(256,66),(310,52),(364,80),(376,120),(350,160),(350,230),(290,256)]),['cream','mint','leaf','emerald'],[line((240,40),(270,120),(260,260)),line((270,130),(380,170))],group='emerald'); i.add(P("M360 76C420 76 450 120 440 184C420 156 400 150 366 154C350 130 350 96 360 76Z"),['straw','gold'],[line((340,116),(396,118),(460,170))],group='gold'); i.mark(circ(326,108,14))
    plinth(i,432,320,x=240); glint(i,430,290,48); glint(i,470,370,26); return i
def goat():
    i=auto('goat',['cream','paper','bone','fog','fog','steel'],['paper','bone'],part={1:['straw','gold','amber','copper'],6:'amber',2:['paper','straw'],3:'rose'},focus=(380,150),panes=11); i.mark(circ(343,195,14)); plinth(i,486,300,x=130,h=60); return i
EC=dict(focus=(200,110),panes=13)
def elephant():
    i=auto('elephant',['cream','fog','stone','stone','rock','slate'],['fog','stone','rock'],part={4:'cream',1:['fog','stone','stone','rock']},**EC); B=unary_union(silhouette('elephant'))
    i.add(S([(76,30),(250,30),(258,150),(244,246,1),(90,246,1),(70,150)]).intersection(B),['rose','ruby','ruby','wine'],[line((160,20),(166,260)),line((60,150),(270,150))],group='ruby'); i.add(box(82,236,250,268).intersection(B),['straw','gold','amber'],[L((140,200),(140,300)),L((196,200),(196,300))],group='gold'); i.mark(circ(434,154,13)); return i
def elephant_marble():
    i=auto('elephant',['cream','ice','fog','ice','steel','sky'],['cream','fog','steel'],part={4:'gold',1:['cream','ice','fog','steel']},**EC); i.name='elephant~marble'; i.mark(circ(434,154,13)); plinth(i,424,390,x=180); return i
def dog():
    i=auto('sitting-dog',['lilac','violet','violet','purple','indigo'],part={1:['lilac','violet','purple']},focus=(250,140),panes=10); t=[(214,186),(286,204),(362,186)]
    i.add(tube(t,36),['straw','gold','amber'],across(t,[.3,.7],60),group='gold'); i.add(circ(300,228,26),'aqua'); i.add(P("M318 74Q344 48 374 72Q346 92 318 74Z"),'straw'); i.mark(circ(346,71,9)); plinth(i,490,420,x=262); return i
def folding_boat():
    i=Icon('paper-boat'); i.add(box(238,20,262,320),['wood','brown'],[L((200,200),(300,200))],group='wood')
    i.add(P("M276 34C380 90 430 190 440 296L276 296Z"),['cream','ruby','paper','ruby'],[line((260,110),(420,110)),line((260,180),(440,176)),line((260,240),(460,236))],order=lambda q:q.centroid.y,group='cream'); i.add(P("M224 74C140 140 100 210 84 296L224 296Z"),['paper','rose','straw'],[line((60,160),(240,166)),line((40,232),(240,234))],order=lambda q:q.centroid.y,group='cream'); i.add(Polygon([(238,4),(238,52),(160,30)]),'gold')
    i.add(Polygon([(10,280),(502,280),(430,440),(84,440)]),['gold','copper','wood','wood','leather','brown','brown'],[L((10,280),(170,450)),L((502,280),(342,450)),L((170,270),(170,460)),L((342,270),(342,460)),L((170,280),(256,440)),L((342,280),(256,440))],group='wood')
    i.add(S([(2,262,1),(130,296),(256,300),(382,296),(510,262,1),(500,308),(382,334),(256,338),(130,334),(12,308)]),['straw','gold','amber'],[line((170,280),(168,350)),line((342,280),(344,350))],group='gold')
    i.add(S([(4,430,1),(70,396),(140,424),(210,398),(286,424),(360,398),(430,424),(508,396,1),(490,470),(256,506),(20,470)]),['cream','aqua','sky','azure','cobalt'],[line((0,450),(140,456),(286,452),(430,458),(510,440)),line((200,380),(220,520)),line((360,380),(340,520))],group='azure'); return i
def ogre_fist():
    s=['cream','ice','steel']; return auto('mailed-fist',['cream','ice','steel','slate','storm'],'steel',part={7:'cream',3:['cream','ice'],4:'ice',5:'steel',8:'straw',9:'gold',10:'gold',11:'amber',1:['straw','gold','amber'],2:['ruby','wine'],12:['gold','amber'],14:'amber',6:'ice',13:'cream'},focus=(180,120),panes=16)
def brightness():
    i=Icon('crystal-shine',focus=(256,250)); i.put(burst(256,256,130,250,('straw','gold','amber'),16,.8),256,256,500); i.put(roundcut(('cream','cream','ice','sky','azure','cobalt')),256,256,310,8); return i
def snare_gloves():
    i=Icon('gloves'); i.put(arrow(('cream','ice','azure'),('gold','amber'),('ruby','rose')),256,220,640,62); i.put(fist(('leaf','emerald'),'gold'),256,250,390,-8)
    for a in((20,60,110,96),(60,20,130,56),(400,440,470,476),(440,392,500,424)): i.add(cap(*a,22),'aqua')
    return i
def web_gloves():
    i=Icon('winter-gloves'); a=Part()
    a.add(S([(100,300,1),(130,200),(176,116,1),(215,110),(262,76,1),(300,100),(336,92,1),(372,130),(400,180,1),(380,340),(250,380)]),['cream','mint','mint','cream','mint'],rays(262,400,[-125,-106,-90,-74,-58]),group='aqua')
    for x,y,r in((157,52,-16),(260,14,-2),(345,32,10),(422,146,24),(82,252,-46)): a.add(tilt(Polygon([(x-20,y+24),(x,y-46),(x+20,y+24)]),r,(x,y)),'cream',group='aqua')
    h=hand(('teal','teal','petrol'),'gold'); a.l+=h.l; i.put(a,256,230,440)
    i.add(S([(20,470),(60,400),(130,380),(180,420),(250,400),(330,430),(400,390),(470,410),(500,470),(420,506),(100,506)]),['aqua','sky','azure','cobalt'],[line((0,450),(180,456),(330,470),(510,440)),line((180,400),(200,520)),line((330,410),(320,520))],group='azure'); return i
def goggles():
    i=Icon('steampunk-goggles',focus=(120,170))
    for s in(0,1):
        f=mirror if s else (lambda g:g); i.add(f(S([(0,190,1),(70,170),(90,340),(0,320,1)])),['copper','brown'] if not s else ['brown','umber'],[f(L((38,100),(38,400)))],group='leather')
    i.add(S([(206,200),(256,176),(306,200),(300,262),(256,236),(212,262)]),['gold','amber'],[L((256,100),(256,300))],group='gold')
    for x,g in((146,('straw','gold','gold','amber')),(366,('gold','gold','amber','brown'))):
        c=(x,256); i.add(circ(*c,120),list(g),rays(*c,range(22,382,45)),group='gold'); i.add(circ(*c,84),['lilac','violet','purple','indigo'],[bow((x-120,290),(x+70,150),.16),bow((x-70,350),(x+120,220),.16)],group='violet')
    i.put(moon(),146,258,96,-10,cuts=False); i.put(star5(),366,250,96,cuts=False); return i
def pack(name='light-backpack',b=('copper','leather','leather','brown','brown'),fl=('tan','copper','leather'),roll=('rose','ruby','wine'),t='gold',mag=False):
    i=Icon(name)
    for s in(-1,1): i.add(S([(256+s*150,280,1),(256+s*216,300),(256+s*226,400),(256+s*204,460),(256+s*150,464,1)]),[b[0],b[3]] if s<0 else [b[2],b[4]],[L((0,372),(512,372))],group=b[1])
    i.add(S([(110,190,1),(402,190,1),(420,360),(400,490),(256,504),(112,490),(92,360)]),list(b),[line((60,440),(256,456),(450,440)),L((256,300),(256,520))],group=b[1])
    i.add(S([(170,350,1),(342,350,1),(346,450),(256,468),(166,450)]),[b[0],b[2]],[line((150,392),(256,402),(360,392))],group=fl[1])
    i.add(S([(100,170),(150,130),(256,120),(362,130),(412,170),(410,270),(350,322),(256,340),(162,322),(102,270)]),list(fl)+[fl[2]],[line((186,100),(178,240),(190,350)),line((326,100),(334,240),(322,350))],group=fl[1])
    i.add(box(64,34,448,146).buffer(-20).buffer(20),list(roll),[L((x,0),(x,200)) for x in(222,290)],group=roll[1]); 
    for x in(64,448): i.add(circ(x,90,34,56),roll[0],group=roll[1]); i.add(circ(x,90,14,26),'cream',group=roll[1])
    for x in(152,360): i.add(S([(x-17,24,1),(x+17,24,1),(x+17,330,1),(x-17,330,1)]),['wood','brown'],[L((x-40,150),(x+40,150))],group='brown'); i.add(box(x-28,262,x+28,312),t)
    i.add(circ(256,322,30),t)
    if mag: glint(i,256,216,62); glint(i,50,220,40); glint(i,470,220,32)
    return i
def disguise():
    i=Icon('pointy-hat',focus=(200,120)); F=S([(140,260),(372,260),(382,360),(330,460),(256,500),(182,460),(130,360)])
    i.add(F.intersection(box(0,0,256,512)),['peach','peach'],group='peach'); i.add(F.intersection(box(256,0,512,512)),['leaf','emerald'],[line((256,430),(330,410),(400,420))],group='emerald'); i.add(Polygon([(376,330),(440,290),(384,384)]),'leaf',group='emerald'); i.add(circ(130,356,22,32),'tan',group='peach')
    i.add(P("M168 352Q200 326 232 354Q200 376 168 352Z"),'cream'); i.add(P("M280 354Q312 326 344 352Q312 376 280 354Z"),'straw'); i.mark(circ(202,353,10)); i.mark(circ(310,353,10)); i.mark(tube([(200,432),(256,446),(312,430)],[9,11,9])); i.add(Polygon([(292,438),(302,392),(320,432)]),'cream',group='cream')
    i.add(S([(150,250),(180,150),(250,60),(360,10),(450,40,1),(370,70),(350,120),(366,250)]),['lilac','violet','violet','purple','indigo'],[line((150,170),(260,170),(380,160)),line((250,30),(300,80),(380,90)),line((262,170),(250,280))],group='violet')
    i.add(S([(4,270),(80,226),(150,222),(256,250),(362,222),(432,226),(508,270),(440,326),(256,344),(72,326)]),['lilac','violet','purple','purple','indigo'],[line((130,200),(120,350)),line((256,200),(256,360)),line((382,200),(392,350))],group='violet')
    i.add(S([(146,204),(256,226),(364,204),(372,256),(256,282),(140,256)]),['straw','gold','amber'],[L((200,190),(196,290)),L((312,190),(318,290))],group='gold'); i.put(gem(RU),256,250,64,cuts=False); glint(i,452,130,42); return i
def intellect():
    i=Icon('headband-knot',focus=(390,150)); i.put(profile(('peach','tan','tan'),('cocoa','umber'),'azure'),256,270,470)
    for p,c in(([(100,250),(40,300),(50,380),(10,440)],['violet','purple']),([(110,250),(80,330),(110,400),(80,470)],['lilac','violet'])): i.add(tube(p,[30,40,44,30]),c,across(p,[.5],80),group='violet')
    p=[(96,236),(180,232),(290,200),(398,146)]; i.add(tube(p,[52,54,54,52]),['straw','gold','gold','amber','amber'],across(p,[.2,.42,.64,.82],90),group='gold'); i.add(circ(98,240,34),'violet')
    i.put(roundcut(('cream','ice','aqua','sky','azure','cobalt')),386,146,96,cuts=False)
    for a in(-75,-35,5): x,y=410+90*math.cos(math.radians(a)),136+90*math.sin(math.radians(a)); i.add(cap(x,y,x+34*math.cos(math.radians(a)),y+34*math.sin(math.radians(a)),24),'pink')
    return i

ICONS={'bouncing-spring':bouncing_spring,'fur-boot':fur_boot,'bubbling-bowl':bubbling_bowl,'bracers':bracers,'bracer':bracer,'brasero':brasero,'gem-pendant':gem_pendant,'candle-holder':candle_holder,'vampire-cape':vampire_cape,
 'rolled-cloth':blanket,'rolled-cloth~carpet':carpet,'incense':incense,'incense~censer':censer,'windchimes':windchimes,'tiara':tiara,'cloak':cloak_elven,'cape':cape,'cape~travel':travel_clothes,
 'bat-wing':bat_wing,'manta-ray':manta,'cubeforce':cubeforce,'pouring-pot':decanter,'card-random':cards,'card-random~illusions':illusions,'own-deck-of-many-things':many_things,'manacles':manacles,
 'manacles~dimensional':lambda:manacles('manacles~dimensional',('straw','gold','amber','brown'),('lilac','violet','purple'),('cream','lilac','violet','purple','indigo')),
 'powder-bag':pouch_plain,'powder-bag~components':pouch_components,'powder-bag~sand':pouch_sand,'powder-bag~vanish':pouch_vanish,'powder':powder,'dust-cloud':dust_cloud,'quiver':quiver,'quiver~bolts':quiver_bolts,'quiver~efficient':quiver_efficient,
 'bottle-vapors':efreeti,'bottle-vapors~gaseous':gaseous,'gems':gems_,'saphir':gem_air,'topaz':gem_earth,'emerald':gem_water,'smoking-orb':eversmoking,'eagle-head':eagle,'two-feathers':feathers,'anchor':anchor,'bird-claw':roc
,
 'fluffy-wing':fan,'swan':swan,'whip':whip,'whip~token':lambda:whip('whip~token',('cream','sky','azure','azure','cobalt'),('violet','purple'),'gold',True),'totem':totem,'goat':goat,'elephant':elephant,'elephant~marble':elephant_marble,'sitting-dog':dog,'paper-boat':folding_boat,'mailed-fist':ogre_fist,
 'crystal-shine':brightness,'gloves':snare_gloves,'winter-gloves':web_gloves,'steampunk-goggles':goggles,'light-backpack':pack,'light-backpack~haversack':lambda:pack('light-backpack~haversack',('sky','azure','azure','cobalt','cobalt'),('lilac','violet','purple'),('aqua','teal','petrol'),'gold',True),'pointy-hat':disguise,'headband-knot':intellect}
USE={**{'item.carpet-of-flying'+x:'rolled-cloth~carpet' for x in('','-3x5','-4x6','-5x7','-6x9')},'item.censer-of-controlling-air-elementals':'incense~censer','gear.clothes-travelers':'cape~travel','item.deck-of-illusions':'card-random~illusions','item.dimensional-shackles':'manacles~dimensional',
 'gear.component-pouch':'powder-bag~components','gear.little-bag-of-sand':'powder-bag~sand','item.dust-of-disappearance':'powder-bag~vanish','gear.case-crossbow-bolt':'quiver~bolts','item.efficient-quiver':'quiver~efficient','item.potion-of-gaseous-form':'bottle-vapors~gaseous',
 'item.feather-token-whip':'whip~token','item.figurine-of-wondrous-power-marble-elephant':'elephant~marble','item.handy-haversack':'light-backpack~haversack'}
