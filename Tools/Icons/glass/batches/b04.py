"""glass artist 04: evocation and illusion spells"""
from glass import *
from parts import *
U_=unary_union
def cross(x,y,s,w): return box(x-w/2,y-s/2,x+w/2,y+s/2).union(box(x-s/2,y-w/2,x+s/2,y+w/2))
def spir(x,y,r0,r1,a0,a1,n=9):
    """points on a spiral from radius r0 at angle a0 to r1 at a1"""
    return [(x+(r0+(r1-r0)*i/n)*math.cos(math.radians(a0+(a1-a0)*i/n)),y+(r0+(r1-r0)*i/n)*math.sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)]
def sect(x,y,r0,r1,a0,a1,n=16):
    A=[math.radians(a0+(a1-a0)*i/n) for i in range(n+1)]
    return Polygon([(x+r1*math.cos(a),y+r1*math.sin(a)) for a in A]+[(x+r0*math.cos(a),y+r0*math.sin(a)) for a in A[::-1]]).buffer(0)
def spk(i,x,y,r,cols=('straw','gold')): i.add(star(x,y,r,r*.3),cols[0],group='gold')
HOLY=('cream','straw','gold','amber'); FIRE=('amber','flame','ruby','wine'); ICE=('cream','ice','sky','azure','cobalt')
def fire_shield():
    i=Icon('fire-shield',focus=(256,200)); i.put(flame(),256,246,490)
    i.put(shield(rim=('straw','gold','amber','gold'),field=('azure','cobalt','azure','cobalt','indigo'),charge=None),256,318,350)
    i.put(flamelet(('flame','gold','cream')),256,310,200); return i
def wildfires():
    """a whirlwind of fire"""
    i=Icon('wildfires',focus=(220,130))
    i.add(S([(30,90),(20,20,1),(80,56),(256,40),(420,50),(500,6,1),(490,100),(440,170),(476,190,1),(420,250),(370,280),(400,310,1),(340,350),(316,400),(300,450),(240,508,1),(236,450),(200,400),(150,380,1),(176,350),(150,300),(90,270,1),(110,240),(60,170)]),['ruby','flame','ruby','flame','ruby','wine'],[line((0,130),(130,190),(520,60)),line((60,230),(200,270),(500,140)),line((110,320),(230,340),(440,240)),line((150,410),(250,400),(400,300)),line((190,470),(260,450),(350,380))],group='ruby')
    for k,(x0,x1,y,w) in enumerate(((56,440,132,60),(110,404,216,52),(162,362,294,44),(206,326,366,36))):
        p=[(x0,y-14),(x0+(x1-x0)*.35,y+14),(x0+(x1-x0)*.7,y-4),(x1,y-46)]; i.add(tube(p,[10,w,w*.8,6]),[('cream','straw','gold','amber'),('straw','gold','amber'),('gold','amber','amber'),('gold','amber')][k],across(p,[.3,.6] if k<3 else [.45],120),group='gold')
    i.add(circ(256,64,150,24),['wine','umber'],[L((256,20),(256,110))],group='wine')
    for x,y,s,r in((60,390,130,-14),(436,400,140,14)): i.put(flamelet(('flame','gold','cream')),x,y,s,r,cuts=False)
    return i
def flame_blade():
    i=Icon('own-flame-blade',focus=(300,170)); t=lambda g:g
    # fire that streams off the back of the blade
    i.add(S([(150,372,1),(96,300),(110,220),(70,160,1),(140,190),(170,120),(150,50,1),(226,96),(286,50),(300,4,1),(350,36),(430,30),(500,8,1),(470,110),(420,230),(320,330),(210,400,1)]),['amber','flame','ruby','ruby','wine'],[line((150,200),(260,260)),line((180,120),(330,190)),line((300,40),(390,130)),line((120,310),(230,320))],group='ruby')
    B=S([(150,380,1),(176,280),(260,170),(380,80),(486,20,1),(456,140),(370,270),(280,350),(210,410,1)])
    i.add(B,['straw','gold','amber'],[line((180,240),(300,350)),line((250,150),(390,270)),line((340,80),(470,160))],group='gold')
    i.add(S([(170,382,1),(210,290),(300,190),(420,90),(470,44,1),(430,140),(350,240),(270,320),(200,396,1)]),['cream'],[line((200,280),(290,320)),line((300,170),(370,240))],group='cream')
    i.add(tube([(96,322),(150,390),(206,396),(236,470)],[16,44,44,16]),['leaf','emerald'],[L((130,420),(220,350))],group='leaf')
    i.add(tube([(166,410),(96,486)],[40,34]),['wood','brown'],across([(166,410),(96,486)],[.5],60),group='wood'); i.add(circ(74,500,32),'lime',group='leaf'); return i
def flame_strike():
    """a holy star sends a pillar of fire to the ground"""
    i=Icon('celebration-fire',focus=(256,90))
    i.add(S([(212,90,1),(300,90,1),(322,200),(362,180,1),(340,270),(346,350),(396,320),(420,240,1),(444,320),(436,380),(490,350,1),(480,450),(400,502),(256,512),(112,502),(32,450),(22,350,1),(76,380),(68,320),(92,240,1),(116,320),(166,350),(172,270),(150,180,1),(190,200)]),['flame','flame','flame','ruby','ruby','wine'],[bow((130,240),(382,240),.1),bow((140,340),(372,340),.1),L((200,440),(50,310)),L((312,440),(462,310)),L((130,530),(210,420)),L((382,530),(302,420))],group='ruby')
    i.add(S([(226,90,1),(286,90,1),(304,250),(310,370),(350,420),(400,400,1),(370,470),(256,490),(142,470),(112,400,1),(162,420),(202,370),(208,250)]),['gold','gold','amber','amber'],[bow((180,190),(332,190),.12),bow((180,300),(332,300),.12),L((220,410),(130,490)),L((292,410),(382,490))],group='amber')
    i.add(S([(242,90,1),(270,90,1),(280,260),(284,400),(300,468,1),(212,468,1),(228,400),(232,260)]),['cream','straw'],[bow((200,250),(312,250),.12),bow((200,370),(312,370),.12)],group='cream')
    i.add(star(256,96,124,48,8),['straw','gold','amber'],rays(256,96,[-67.5+45*k for k in range(8)]),group='gold'); i.add(circ(256,96,34),'cream',group='cream'); return i
def forcecage():
    i=Icon('cage',focus=(230,250)); F=Polygon([(30,120),(360,120),(360,490),(30,490)]); T_=Polygon([(30,120),(150,24),(482,24),(360,120)]); R_=Polygon([(360,120),(482,24),(482,390),(360,490)])
    i.add(F,['violet','purple','indigo'],[L((30,300),(360,300)),L((195,120),(195,490))],group='purple'); i.add(T_,['lilac','violet'],[L((195,120),(316,24))],group='violet'); i.add(R_,['purple','indigo'],[L((360,300),(482,205))],group='purple')
    i.put(figure('kneel',tunic=('amber','gold','flame'),legs=('emerald','moss')),196,330,290)
    b=lambda p,q,c,w=22:i.add(tube([p,q],w),c,group='sky')
    for x in(112,196,278): b((x,120),(x,490),['ice','sky'])
    b((421,72),(421,440),'sky'); b((116,72),(446,56),'aqua',20)
    for p,q in(((30,490),(360,490)),((360,490),(482,390)),((482,390),(482,24)),((30,120),(150,24)),((150,24),(482,24)),((482,24),(360,120))): b(p,q,'sky',26)
    for p,q in(((30,120),(30,490)),((30,120),(360,120)),((360,120),(360,490))): b(p,q,['cream','ice'],30)
    for x,y in((30,120),(360,120),(482,24),(150,24),(30,490),(360,490),(482,390)): i.add(tilt(box(x-22,y-22,x+22,y+22),45,(x,y)),'gold',group='gold')
    return i
def frozen_orb():
    i=Icon('frozen-orb',focus=(200,190)); c=(256,256)
    for k in range(10):
        a=36*k+8; r=math.radians(a); i.put(shard(('cream','ice','sky','azure','azure')),256+math.sin(r)*196,256-math.cos(r)*196,(200,150)[k%2],a,cuts=False)
    i.add(circ(*c,186),['cream','aqua','sky','azure','azure','cobalt'],rays(*c,range(15,375,45)),group='azure'); i.add(circ(*c,150),['azure','cobalt','cobalt','indigo'],rays(*c,range(0,360,60)),group='cobalt')
    i.put(snowflake(('cream','ice','ice'),heart='gold'),*c,284); return i
def guiding_bolt():
    i=Icon('own-guiding-bolt',focus=(350,160)); 
    for p,w,c in(([(330,190),(180,340),(20,496)],110,('straw','gold','amber','flame')),([(250,130),(140,220),(40,320)],64,('gold','amber','flame')),([(390,260),(290,370),(180,480)],64,('gold','amber','flame'))): i.put(trail(p,w,c,(.3,.6)),(min(a for a,_ in p)+max(a for a,_ in p))/2,(min(b for _,b in p)+max(b for _,b in p))/2,max(max(a for a,_ in p)-min(a for a,_ in p),max(b for _,b in p)-min(b for _,b in p))+w*.6,cuts=True)
    i.put(star5(),344,168,350,14); spk(i,70,110,62); spk(i,450,420,56); return i
def gust():
    i=Icon('wind-slap',focus=(160,170))
    for p,w in(([(270,262),(370,210),(450,180),(484,110),(430,74),(396,116)],[24,48,50,44,34,14]),([(270,272),(380,300),(500,268)],[24,52,10]),([(262,286),(350,360),(430,370),(470,430),(420,476),(376,436)],[24,50,50,44,34,14])): i.add(tube(p,w),['ice','aqua','sky','teal'],across(p,[.3,.52,.76],90),group='aqua')
    H=U_([circ(56,190,56),circ(80,100,62),circ(166,62,64),circ(244,96,46),circ(60,290,58),circ(116,360,56),circ(110,200,110)]).buffer(8).buffer(-8)
    i.add(H,['cream','fog','steel','sky','slate'],[line((0,130),(90,160),(130,220)),line((110,20),(120,100),(150,160)),line((210,30),(190,100),(190,150)),line((0,250),(70,240),(130,230)),line((60,330),(110,300),(150,280))],group='fog')
    i.add(S([(150,120),(230,122),(262,160),(300,196),(268,220,1),(286,240),(280,262),(288,284),(262,318),(190,336),(126,300),(104,220)]),['ice','aqua','sky'],[line((100,200),(180,190),(290,190))],group='aqua')
    i.add(circ(206,268,46),'pink',group='pink'); i.mark(tube([(214,168),(238,180),(258,172)],11)); i.mark(tube([(206,146),(236,142),(262,152)],10)); i.mark(circ(276,264,12,15)); return i
def hallow():
    i=Icon('church',focus=(256,150)); i.put(burst(256,190,60,250,('straw','gold','amber'),18,1),256,206,440)
    for m in(0,1):
        f=mirror if m else(lambda g:g)
        i.add(f(box(70,330,190,490)),['fog','stone','rock'] if not m else ['stone','rock'],[f(L((60,410),(200,410)))],group='stone'); i.add(f(Polygon([(50,340),(80,250),(200,250),(200,340)])),['azure','cobalt'],[f(L((130,240),(124,350)))],group='azure'); i.add(f(S([(112,460,1),(112,390),(130,366,1),(148,390),(148,460,1)])),'gold',group='gold')
    i.add(box(170,220,342,490),['cream','fog','stone','rock'],[L((160,350),(352,350)),L((256,350),(256,500)),L((200,200),(200,350)),L((312,200),(312,350))],group='stone')
    i.add(Polygon([(150,232),(256,60),(362,232)]),['sky','azure','cobalt'],[L((256,50),(222,240)),L((256,50),(292,240))],group='azure')
    i.add(circ(256,290,50),['rose','violet','aqua','ruby','azure','magenta'],rays(256,290,range(0,360,60)),group='violet'); i.add(circ(256,290,16),'cream')
    i.add(S([(206,492,1),(206,420),(256,372,1),(306,420),(306,492,1)]),['gold','amber'],[L((256,360),(256,500))],group='gold'); i.add(star(256,56,50,16,4),'cream',group='gold')
    i.add(S([(20,500,1),(60,474),(256,482),(452,474),(492,500,1),(480,516,1),(32,516,1)]),['leaf','emerald'],[L((180,460),(170,520)),L((340,460),(350,520))],group='leaf'); return i
def philter():
    i=Icon('heart-bottle',focus=(210,250)); a=Part(); G=S([(214,110,1),(298,110,1),(300,190),(400,260),(436,390),(380,486),(256,504),(132,486),(76,390),(112,260),(212,190)])
    a.add(G,['ice','pink','lilac','violet','lilac'],[L((90,250),(160,280)),L((422,250),(352,280)),L((60,400),(130,400)),L((452,400),(382,400)),L((200,170),(312,170))],group='lilac'); I=G.buffer(-32).intersection(box(0,215,512,512)); a.add(I,['magenta','magenta','violet','purple'],[L((256,200),(256,520)),L((60,360),(450,360))],group='magenta')
    a.add(S([(196,60,1),(316,60,1),(310,112,1),(202,112,1)]),'gold'); a.add(S([(210,4,1),(302,4,1),(292,60,1),(220,60,1)]),['wood','brown'],[L((256,0),(256,70))]); a.put(heart(),256,362,190); i.put(a,232,280,430,16)
    i.put(heart(('pink','rose','rose','ruby'),False),430,96,96,18,cuts=False); i.put(heart(('pink','rose','rose','ruby'),False),386,20,60,-12,cuts=False); i.put(heart(('pink','rose','rose','ruby'),False),470,214,64,-14,cuts=False); return i
def heal():
    i=Icon('heart-bottle~heal',focus=(256,240)); i.add(star(256,256,250,186,14),['mint','leaf','leaf','emerald'],rays(256,256,[-90+(k+.5)*360/14 for k in range(14)]),group='leaf')
    i.put(heart(('pink','rose','ruby','ruby','wine')),256,268,330); i.add(cross(256,250,180,62),['cream','straw'],group='cream'); return i
def speak(i,skin,hair,cloth,x=160,y=320,s=360,flip=False,rot=0): i.put(profile(skin,hair,cloth),x,y,s,rot,flip); return i
def healing_word():
    i=Icon('own-healing-word',focus=(380,180)); 
    for p,w in(([(292,394),(350,420),(450,392),(486,300)],[12,30,34,8]),([(290,372),(350,350),(400,300)],[12,30,20])): i.add(tube(p,w),['mint','leaf','emerald'],across(p,[.35,.68],70),group='leaf')
    speak(i,('peach','peach','tan'),('umber','copper'),'emerald',156,322,370); i.put(heart(('mint','leaf','emerald','emerald','moss')),376,166,270,10); i.add(tilt(cross(376,160,142,50),10,(376,160)),'cream'); spk(i,220,60,44); return i
def mass_healing_word():
    i=Icon('own-mass-healing-word',focus=(300,120))
    speak(i,('bronze','bronze','cocoa'),('violet','purple'),'gold',140,300,370)
    for x,y,s,r in((340,86,164,-10),(424,248,164,6),(346,414,164,-6)):
        i.put(heart(('mint','leaf','emerald','emerald','moss'),False),x,y,s,r,cuts=True); i.add(tilt(cross(x,y-4,s*.54,s*.2),r,(x,y)),'cream')
    return i
def hellish_rebuke():
    i=Icon('fire-silhouette',focus=(256,300)); a=flame(('flame','ruby','ruby','wine'),('amber','flame','amber'),('gold','cream')); i.put(a,256,256,500)
    i.add(S([(256,150),(330,230),(380,340),(360,470,1),(150,470,1),(130,340),(186,230)]),['straw','gold','gold','amber'],rays(256,330,[-90,-20,40,140,200]),group='gold')
    P_=[(262,206),(256,262),(262,362),(330,300),(364,212),(190,300),(142,226),(320,412),(330,484),(206,416),(180,484)]
    i.put(figure(P_,tunic=('violet','purple','indigo'),legs=('purple','indigo'),skin=('cocoa','umber'),hair=('night','night'),boots='indigo',belt='gold'),254,340,310); return i
def ice_storm():
    i=Icon('own-ice-storm',focus=(170,110))
    for x,y,s,r in((90,320,190,204),(196,390,240,200),(300,330,200,206),(404,390,230,200)): i.put(shard(),x,y,s,r)
    for x,y in((110,452),(300,474),(470,300)): i.add(circ(x,y,24),['ice'],group='ice')
    i.put(cloud(('cream','fog','steel','slate')),256,140,490); i.cut([line((90,190),(230,170),(420,200))],box(0,0,512,240)); return i
def sun_():
    i=Icon('sun',focus=(230,220)); c=(256,256)
    for k in range(16):
        a=22.5*k; g=Polygon([(230,150),(282,150),(256,6)]) if k%2==0 else S([(228,150,1),(222,100),(248,66),(240,22,1),(282,60),(272,104),(284,150,1)])
        i.add(tilt(g,a),'gold' if k%2==0 else ('amber' if k<8 else 'flame'),group='gold' if k%2==0 else 'amber')
    i.add(circ(*c,126),['gold','amber'],rays(*c,range(0,360,45)),group='gold'); i.add(circ(*c,100),['cream','straw','straw'],[line((256,140),(250,236),(262,276),(236,282)),line((150,290),(204,300),(256,372))],group='straw')
    for x in(214,300): i.mark(tube([(x-20,232),(x,222),(x+20,232)],11)); 
    i.mark(tube([(212,302),(256,322),(300,302)],11)); i.add(circ(200,274,1),'gold'); return i
def lightning_bolt():
    i=Icon('bolt-spell-cast',focus=(330,140)); a=bolt(); 
    B=AF.rotate(AF.scale(Polygon([(310,4),(112,284),(234,272),(150,508),(410,190),(280,206),(396,4)]),1,1,origin=(256,256)),14,origin=(256,256)); B=AF.translate(B,74,-28)
    i.add(B.buffer(34,join_style=2,mitre_limit=2.5),['sky','azure','cobalt'],rays(330,230,[-60,-15,40,100,170,220]),group='azure')
    i.add(B,list(HOLY),[line((240,250),(420,150)),line((230,320),(420,240)),line((280,140),(440,60))],group='gold')
    i.put(hand(('tan','tan','bronze'),'purple'),140,366,330,-24,flip=True)
    return i
def mass_cure():
    i=Icon('own-mass-cure-wounds',focus=(256,190)); i.put(burst(256,200,60,250,('mint','leaf','emerald'),18,1),256,230,430)
    i.put(heart(),256,176,250); i.add(cross(256,164,132,46),'cream')
    for f,s in((False,-1),(True,1)): i.put(hand((('peach','peach','tan') if not f else('bronze','bronze','cocoa')),'azure'),256+s*150,366,300,s*22 if f else -22,flip=not f)
    return i
def heart_wings():
    i=Icon('heart-wings',focus=(256,200))
    for f,x in((False,116),(True,396)): i.put(wing(('cream','straw','gold','amber')),x,200,300,0,flip=f)
    i.put(heart(('pink','rose','ruby','ruby','wine')),256,300,300); i.add(sect(256,96,0,1,0,360).buffer(0) if 0 else circ(256,70,92,34).difference(circ(256,70,60,14)),['cream','gold'],[L((256,20),(256,60)),L((256,80),(256,120))],group='gold'); return i

def tongues(y0,spec,base):
    """row of flames: spec=[(tip x, tip y, valley x, valley y)..] left to right on a base line y=base"""
    pts=[(y0,base,1)]
    for tx,ty,vx,vy in spec: pts+=[(tx,ty,1),(vx,vy)]
    return S(pts[:-1]+[(spec[-1][2],base,1)])
def meteors():
    i=Icon('burning-meteor',focus=(180,320))
    def one(x,y,s):
        k=s/468; i.put(comet(('amber','flame','ruby','ruby','wine'),('gold','amber','flame'),('gold','straw','gold')),x,y,s); X=x-72*k; Y=y+66*k
        R=[(-104,-10),(-70,-84),(4,-104),(76,-74),(104,0),(80,78),(8,106),(-74,82)]; i.add(S([(X+a*k,Y+b*k) for a,b in R]),['copper','leather','brown','umber'],[line((X-120*k,Y+20*k),(X-10*k,Y-10*k),(X+20*k,Y-120*k)),line((X-10*k,Y-10*k),(X+40*k,Y+50*k),(X+30*k,Y+130*k))] if s>250 else [bow((X-60*k,Y+130*k),(X+120*k,Y-60*k),.1)],group='brown')
        if s>250: i.add(circ(X-46*k,Y-46*k,24*k),'cream',group='gold'); i.add(circ(X+58*k,Y-14*k,20*k),'amber',group='gold'); i.add(circ(X-40*k,Y+54*k,20*k),'amber',group='gold')
    one(414,120,196); one(424,392,190); one(190,290,390); return i
def moonbeam():
    i=Icon('moon',focus=(230,130)); i.add(S([(20,470),(120,430),(256,420),(392,430),(492,470),(392,506),(256,512),(120,506)]),['azure','cobalt','azure'],[L((150,400),(130,520)),L((362,400),(382,520))],group='azure')
    i.add(Polygon([(176,150),(336,150),(440,466),(256,486),(72,466)]),['ice','sky','lilac','azure'],[L((206,140),(170,520)),L((256,140),(256,520)),L((306,140),(342,520)),bow((100,300),(412,300),.08)],group='sky')
    i.add(circ(256,140,136),['indigo','purple'],rays(300,110,[60,180,300]),group='purple'); g=circ(256,140,136).difference(circ(304,112,106)); i.add(g,['cream','cream','ice','ice','lilac'],rays(304,112,[75,115,150,185,215]),group='cream')
    spk(i,318,112,48); spk(i,60,250,44); spk(i,456,270,50); return i
def prayer():
    i=Icon('prayer',focus=(230,130)); i.put(burst(256,220,60,250,('straw','gold','amber','gold'),20,1),256,220,440)
    i.add(S([(300,360,1),(366,330,1),(500,440),(512,512,1),(330,512,1)]),['azure','cobalt'],[line((340,340),(420,520))],group='azure'); i.add(S([(212,360,1),(146,330,1),(12,440),(0,512,1),(182,512,1)]),['sky','azure'],[line((172,340),(92,520))],group='azure')
    i.add(tilt(box(292,318,372,360),40,(332,340)),'gold'); i.add(tilt(box(140,318,220,360),-40,(180,340)),'gold')
    for m in(0,1):
        f=mirror if m else(lambda g:g); c=('tan','bronze','bronze') if m else ('peach','peach','tan')
        i.add(f(S([(256,40,1),(232,44),(216,90),(204,190),(168,256),(164,330),(206,374,1),(256,392,1)])),list(c),[f(line((190,170),(262,186))),f(line((160,270),(214,280),(262,300)))],group=c[0])
        i.add(f(tube([(204,344),(222,280),(236,216)],[52,44,30])),c[0],group=c[0])
    i.add(circ(256,412,22),'ruby'); i.add(cross(256,462,72,26),'gold'); return i
def prism():
    i=Icon('prism',focus=(170,190)); o=(150,256); e=[(500,20),(506,96),(512,166),(512,232),(512,300),(508,372),(500,444),(480,506)]
    for a,b,c in zip(e,e[1:],('ruby','flame','gold','leaf','aqua','azure','violet')): i.add(Polygon([o,a,b]),[c],group=c)
    i.add(Polygon([(0,120),(0,176),(150,250),(150,200)]),'cream',group='cream')
    v=[(176,10),(284,170),(284,342),(176,502),(56,342),(56,170)]; m=(196,180); n=(196,350)
    for q,c in(([v[0],v[5],m],'cream'),([v[0],m,v[1]],'sky'),([v[5],m,n,v[4]],'ice'),([m,v[1],v[2],n],'azure'),([v[4],n,v[3]],'lilac'),([n,v[2],v[3]],'cobalt')): i.add(Polygon(q),c,group='ice')
    return i
def ray_frost():
    i=Icon('own-ray-of-frost',focus=(350,160)); 
    i.put(shard(('cream','ice','sky','azure','cobalt')),110,240,250,45); i.put(shard(('cream','ice','sky','azure','cobalt')),280,410,250,45); i.put(shard(('cream','cream','ice','sky','azure')),175,337,440,45)
    i.put(snowflake(('cream','ice','sky'),heart='gold'),348,164,320,14); spk(i,88,90,60); spk(i,446,414,56); return i
def sphere():
    i=Icon('glass-ball',focus=(170,150)); c=(256,256); i.add(circ(*c,238),['ice','aqua','sky','sky','azure','azure','violet'],rays(*c,range(10,370,40)),group='sky')
    i.add(circ(*c,196),['violet','purple','purple','indigo'],[bow((20,300),(490,300),-.14),bow((190,20),(190,500),.12),bow((322,20),(322,500),-.12)],group='purple')
    i.put(figure('stand',tunic=('gold','amber','flame'),legs=('emerald','moss'),skin=('tan','bronze'),cloak=None),256,264,326)
    i.add(S([(76,236),(100,150),(170,84),(186,106),(130,160),(104,240)]),'cream',group='cream'); i.add(circ(390,372,20),'cream',group='cream'); return i
def fire_ray():
    i=Icon('fire-ray',focus=(370,370))
    i.add(S([(4,20,1),(110,44),(200,60),(180,20,1),(280,70),(380,130),(390,90,1),(460,190),(504,300),(490,430),(400,504),(280,494),(190,420),(150,350),(96,366,1),(120,290),(80,210),(30,200,1),(56,150),(30,80)]),['flame','ruby','ruby','ruby','wine'],[*rays(360,360,[172,200,248,275,300,340,40,110]),line((10,150),(110,140),(170,30))],group='ruby')
    i.add(S([(40,44,1),(180,110),(270,120),(262,86,1),(370,170),(446,280),(440,400),(370,452),(280,436),(216,370),(180,290),(140,290,1),(148,230),(110,150)]),['amber','amber','flame'],[*rays(360,360,[205,232,300,20,130]),line((90,190),(200,80))],group='amber')
    i.add(S([(90,84,1),(230,180),(330,210),(400,290),(396,380),(330,408),(270,380),(236,310),(180,190)]),['straw','gold','gold'],[line((160,240),(260,150)),line((230,330),(370,230))],group='gold')
    i.add(S([(290,240,1),(360,290),(366,356),(322,376),(288,340),(296,290)]),'cream',group='cream'); return i
def sacred_flame():
    i=Icon('fire-ray~sacred',focus=(256,330)); i.put(burst(256,256,140,250,('straw','amber','gold','amber'),20,.7),256,256,500)
    i.put(flame(('sky','azure','azure','cobalt'),('gold','straw','amber'),('cream','cream')),256,250,380); return i
def scorching():
    """three separate beams of fire from one point"""
    i=Icon('own-scorching-ray',focus=(100,420)); o=(60,452)
    for a,k in((-80,.88),(-10,.88),(-45,1.14)):
        t=lambda g:move(AF.rotate(AF.scale(g,k,k,origin=(0,0)),a,origin=(0,0)),*o)
        i.add(t(S([(20,-16,1),(200,-34),(290,-50),(270,-84,1),(370,-60),(480,0,1),(370,60),(270,84,1),(290,50),(200,34),(20,16,1)])),['flame','ruby','ruby','wine'],[t(L((130,-90),(130,90))),t(L((250,-90),(250,90))),t(L((0,0),(500,0)))],group='ruby')
        i.add(t(S([(20,-8,1),(230,-16),(340,-34),(440,0,1),(340,34),(230,16),(20,8,1)])),['gold','amber'],[t(L((200,-50),(200,50)))],group='amber'); i.add(t(S([(280,0,1),(350,-17),(415,0,1),(350,17)])),'cream',group='cream')
    i.add(star(*o,96,34,8),list(HOLY),rays(*o,[-90,0,90,180]),group='gold'); i.add(circ(*o,26),'cream',group='gold'); return i
def sending():
    i=Icon('envelope',focus=(200,200)); w=('cream','ice','sky','azure')
    i.put(wing(w),112,150,290,-4); i.put(wing(w),404,140,290,8,flip=True); a=Part()
    a.add(box(0,0,360,240),['paper','straw','paper'],[L((0,240),(150,120)),L((360,240),(210,120)),L((0,0),(180,140)),L((360,0),(180,140))],group='paper')
    a.add(Polygon([(0,0),(360,0),(180,150)]),['cream','straw'],[L((180,-10),(180,160))],group='cream'); a.add(star(180,140,54,46,9),'ruby'); a.add(circ(180,140,22),'rose',group='ruby'); i.put(a,256,330,390,-8); return i
def shatter():
    """a goblet that bursts: its rim flies away in splinters"""
    i=Icon('shattered-glass',focus=(190,190))
    B=S([(84,120,1),(170,130,1),(190,210,1),(236,150,1),(270,250,1),(330,200,1),(384,230,1),(366,300),(256,372),(130,316),(92,220)])
    i.add(B,['cream','ice','sky','azure','azure'],[L((190,190),(170,380)),L((270,240),(256,390)),L((330,190),(330,360)),bow((80,240),(400,290),-.08)],group='sky')
    i.add(S([(226,360,1),(286,360,1),(280,430),(310,466),(390,488),(394,512,1),(118,512,1),(122,488),(202,466),(232,430)]),['ice','sky','azure','cobalt'],[L((200,436),(312,436)),L((256,450),(256,520))],group='sky')
    for p,c in(([(200,20),(262,60),(214,120)],'cream'),([(300,30),(370,10),(350,96),(296,130)],'ice'),([(410,70),(486,60),(440,140)],'sky'),([(400,170),(470,170),(496,240),(424,232)],'azure'),([(90,20),(150,50),(110,90)],'ice'),([(410,270),(470,300),(420,340)],'violet'),([(20,110),(66,60),(62,150)],'lilac')): i.add(Polygon(p),c,group='sky')
    return i
def shocking():
    i=Icon('lightning-branches',focus=(250,240))
    b=[((150,250),(20,150),1),((178,150),(120,0),2),((262,120),(290,-30),3),((340,150),(440,20),4),((390,220),(520,170),5),((150,380),(10,390),6),((370,370),(510,420),7)]
    ps=[branch(p,q,58,.2,('cream','straw','gold'),k,4) for p,q,k in b]
    i.add(unary_union([g for a in ps for g,_,_,_ in a.l]).buffer(20,join_style=2,mitre_limit=2),['sky','azure','cobalt'],group='azure')
    i.put(hand(('bronze','bronze','cocoa'),'ruby'),256,310,380)
    for a in ps:
        for g,c,k,_ in a.l: i.add(g,c,k[:1],group='gold')
    return i
def winged_sword():
    i=Icon('winged-sword',focus=(230,150)); w=('cream','ice','sky','azure')
    i.put(wing(w),126,216,310,6,group='azure'); i.put(wing(w),386,216,310,-6,flip=True,group='azure'); i.put(sword(blade=('cream','straw','gold','gold','amber'),hilt=('gold','amber'),grip='azure'),256,262,560); return i
def sun_blade():
    i=Icon('sun-spear',focus=(256,256)); i.put(burst(256,256,70,250,('gold','flame','amber','ruby'),18,1),256,256,1) if 0 else None
    i.add(star(256,256,250,130,12,-90),['amber','amber','flame','ruby'],rays(256,256,range(0,360,30)),group='flame'); i.add(star(256,256,170,100,12,-75),['gold','amber'],rays(256,256,range(15,375,60)),group='gold')
    i.put(sword(blade=('cream','cream','straw','cream','straw'),hilt=('sky','azure'),grip='cobalt'),256,256,620,45); return i
def sunbeam():
    i=Icon('sun-spear~beam',focus=(130,130)); a=sun()
    i.add(Polygon([(110,190),(190,110),(512,330),(512,512),(330,512)]),['straw','cream','gold','gold','amber'],[L((130,170),(420,520)),L((150,150),(512,512)),L((170,130),(520,420)),bow((200,360),(360,200),-.1)],group='gold')
    i.put(a,140,140,300); return i
def sunburst():
    i=Icon('sun-radiations',focus=(256,256)); c=(256,256); r=random.Random(4)
    def st(R,q,n,off,j): return Polygon([(256+(R*(1-j*r.random()) if k%2==0 else q)*math.cos(math.radians(off+180*k/n)),256+(R*(1-j*r.random()) if k%2==0 else q)*math.sin(math.radians(off+180*k/n))) for k in range(2*n)])
    i.add(st(250,130,14,-90,.18),['flame','ruby','wine'],rays(*c,[k*360/7-77 for k in range(7)]),group='ruby'); i.add(st(196,104,14,-77,.12),['amber','flame'],rays(*c,[k*360/7-64 for k in range(7)]),group='amber')
    i.add(st(140,74,10,-90,.1),['straw','gold'],rays(*c,[k*72-72 for k in range(5)]),group='gold'); i.add(circ(*c,52),'cream',group='cream'); return i
def thunderwave():
    """zigzag walls of sound that roll out from one clap"""
    i=Icon('sonic-boom',focus=(110,400)); o=(80,432)
    def wave(r0,r1,n,cols,m,a0=-100,a1=10):
        A=lambda k:math.radians(a0+(a1-a0)*k/(2*n)); z=lambda r:[(o[0]+(r+(24 if k%2 else -24))*math.cos(A(k)),o[1]+(r+(24 if k%2 else -24))*math.sin(A(k))) for k in range(2*n+1)]
        i.add(Polygon(z(r1)+z(r0)[::-1]).buffer(0),cols,rays(*o,[a0+(a1-a0)*q/m for q in range(1,m)]),group=cols[0])
    wave(366,446,6,['violet','purple','violet'],3); wave(258,326,4,['lilac','violet','lilac'],2); wave(166,218,3,['ice','sky'],2)
    i.add(star(*o,124,56,9,-90),['straw','gold','amber'],rays(*o,range(-70,290,60)),group='gold'); i.add(circ(*o,40),'cream',group='cream'); return i
def tiny_hut():
    i=Icon('igloo',focus=(180,190)); D=circ(256,420,240,370).intersection(box(0,0,512,424))
    i.add(S([(4,430,1),(60,410),(256,404),(452,410),(508,430,1),(480,476),(256,496),(32,476)]),['leaf','emerald','moss'],[L((150,390),(130,500)),L((362,390),(382,500))],group='leaf')
    i.add(D,['ice','lilac','lilac','violet','violet','purple','purple'],[line((256,40),(130,200),(100,430)),line((256,40),(210,200),(200,430)),line((256,40),(302,200),(312,430)),line((256,40),(382,200),(412,430)),bow((20,300),(492,300),-.08),bow((60,170),(452,170),-.08)],group='violet')
    A_=S([(150,440,1),(150,320),(186,250),(256,220),(326,250),(362,320),(362,440,1)]); i.add(A_,['gold','amber'],rays(256,400,[-140,-110,-70,-40]),group='gold'); i.add(A_.buffer(-34).union(box(184,380,328,440)),['flame','ruby','wine'],rays(256,400,[-120,-60]),group='ruby')
    i.put(flamelet(('amber','gold','cream')),256,372,140); i.add(tube([(196,446),(316,428)],24),'wood'); i.add(tube([(196,428),(316,446)],24),'brown',group='wood'); return i
def wall_fire():
    i=Icon('firewall',focus=(256,470))
    i.add(tongues(14,[(26,190,66,250),(84,60,134,190),(176,120,200,190),(222,6,284,150),(330,90,352,180),(404,30,428,190),(480,140,498,300)],480),['flame','ruby','ruby','wine'],[L((x,-10),(x+6,520)) for x in(66,134,200,284,352,428)],group='ruby')
    i.add(tongues(22,[(50,280,92,330),(116,180,160,310),(196,230,220,310),(250,130,296,290),(330,210,352,300),(388,160,424,310),(462,260,490,370)],480),['gold','amber','flame'],[L((x,100),(x,520)) for x in(92,160,220,296,352,424)],group='amber')
    i.add(tongues(30,[(76,370,110,400),(140,290,180,390),(214,330,236,390),(268,240,316,390),(350,310,372,390),(410,290,446,400),(470,370,482,430)],480),['cream','straw','gold'],[L((x,200),(x,520)) for x in(110,180,236,316,372,446)],group='gold'); return i
def wall_force():
    """an arrow stopped dead by a wall of honeycombed force"""
    i=Icon('energy-shield',focus=(262,256)); R=88; w=R*3**.5; cols=['ice','sky','lilac','azure','violet','azure','violet','purple']
    H=[(x*w+(w/2 if y%2 else 0),y*R*1.5) for y in(-1,0,1) for x in(-1,0,1) if (x,y)!=(-1,1)]
    for k,(x,y) in enumerate(sorted(H,key=lambda p:math.hypot(p[0]+60,p[1]+60))): i.add(Polygon([(290+x+(R-5)*math.cos(math.radians(30+60*q)),256+y+(R-5)*math.sin(math.radians(30+60*q))) for q in range(6)]),[cols[k%8],'cream' if k==0 else cols[k%8]],[L((290+x-60,256+y+70),(290+x+60,256+y-70))],group='azure')
    f=(290,256); i.put(arrow(),140,382,440,50); i.add(star(*f,112,50,8),['cream','straw','gold'],rays(*f,[22,112,202,292]),group='gold'); return i
def wall_ice():
    i=Icon('icicles-fence',focus=(200,120)); c=('cream','ice','sky','azure','cobalt')
    for x,y,s,r in((60,330,290,-16),(454,330,290,14),(146,270,400,-8),(372,280,390,8),(256,240,470,0),(200,370,230,-10),(320,376,220,10)): i.put(shard(c),x,y,s,r,cuts=False if s<300 else None)
    i.add(S([(4,500,1),(20,456),(90,436),(170,452),(256,430),(350,452),(430,436),(494,456),(508,500,1),(256,512)]),['cream','ice','fog','sky'],[L((130,430),(120,520)),L((256,420),(256,520)),L((390,430),(400,520))],group='ice'); return i
def wall_stone():
    i=Icon('stone-wall',focus=(170,120)); r=random.Random(7); cols=['fog','stone','stone','rock','rock','slate']; B=[]
    for k,(y0,y1,xs) in enumerate(((120,206,(30,150,276,390,482)),(206,292,(30,96,220,340,482)),(292,378,(30,160,270,410,482)),(378,464,(30,104,230,350,482)))):
        for a,b in zip(xs,xs[1:]): B.append([(a,y0),(b,y0),(b,y1),(a,y1)])
    for a,b in((30,130),(206,306),(382,482)): B.append([(a,40),(b,40),(b,120),(a,120)])
    for q in B: 
        g=Polygon([(x+r.uniform(-4,4),y+r.uniform(-4,4)) for x,y in q]).buffer(-1); d=(g.centroid.x-170)*.6+(g.centroid.y-60)*.9; i.add(g.buffer(3,join_style=2),cols[max(0,min(5,int(d/88+r.uniform(-.5,.7))))],group='stone')
    i.add(S([(4,500,1),(20,450),(60,466),(110,440),(170,470),(256,452),(330,474),(400,444),(460,466),(500,446),(510,500,1)]),['leaf','emerald','moss'],[L((140,430),(130,520)),L((300,430),(300,520)),L((420,430),(430,520))],group='leaf')
    p=[(400,470),(420,380),(380,300),(430,220),(400,150)]; i.add(tube(p,[24,22,20,16,8]),['leaf','emerald'],across(p,[.5],60),group='leaf')
    for x,y,t in((452,340,60),(346,330,-70),(396,220,-50),(452,170,50),(392,110,-10)): i.put(leaf(),x,y,96,t,cuts=False)
    return i
def wall_wind():
    i=Icon('windy-stripes',focus=(170,120))
    for k,(x,h) in enumerate(((100,60),(220,20),(340,50))):
        p=[(x-60,500),(x-40,400),(x-24,280),(x-20,h+110),(x+36,h+24),(x+104,h+70),(x+84,h+140),(x+44,h+116)]; i.add(tube(p,[70,76,72,64,56,46,34,14]),[('cream','ice','aqua','teal'),('ice','aqua','sky','azure'),('ice','aqua','teal','petrol')][k],across(p,[.18,.36,.54,.72],120),group=('ice','aqua','teal')[k])
    i.add(S([(4,500,1),(60,446),(200,452),(340,440),(500,420,1),(470,480),(380,512,1)]),['ice','aqua','teal'],[line((170,430),(150,520)),line((320,430),(310,520))],group='aqua')
    i.put(arrow(),356,310,330,112); return i
def magic_aura():
    i=Icon('rear-aura',focus=(256,150)); H=circ(256,140,62,70); R=S([(200,200,1),(256,214),(312,200,1),(372,270),(392,400),(366,410,1),(350,500,1),(162,500,1),(146,410,1),(120,400),(140,270)]); U=H.union(R)
    A=U.buffer(94).intersection(box(0,0,512,512)); i.add(A,['aqua','sky','lilac','violet','violet','purple'],rays(256,250,range(-90,270,30)),group='violet'); i.add(U.buffer(46).intersection(box(0,0,512,512)),['pink','magenta','rose','magenta'],rays(256,250,range(-75,285,45)),group='magenta')
    i.add(R,['azure','cobalt','azure','cobalt'],[line((256,200),(250,350),(256,520)),line((170,240),(200,340),(190,520)),line((342,240),(312,340),(322,520))],group='azure'); i.add(circ(256,146,66,76).union(Polygon([(210,90),(256,40),(302,90)])),['sky','azure'],[L((256,20),(256,240))],group='azure'); i.add(circ(256,158,42,50),'tan')
    i.mark(circ(240,154,7,9)); i.mark(circ(272,154,7,9)); i.mark(tube([(242,182),(256,187),(270,182)],8)); i.put(gem(('cream','straw','gold','amber','flame','ruby')),256,316,110); return i
def blur():
    i=Icon('two-shadows',focus=(300,150))
    for dx,a,b,c in((-104,'violet','purple','indigo'),(-52,'lilac','violet','violet')):
        f=figure('run',tunic=(a,b,a),legs=(b,b),skin=(a,a),hair=(b,b),boots=b,belt=None,cloak=(b,c)); i.put(f,256+dx,256,420,group=a,cuts=False)
    i.put(figure('run',tunic=('gold','amber','flame'),legs=('azure','cobalt'),skin=('bronze','cocoa'),hair=('umber','umber'),cloak=('aqua','teal')),256+16,256,430); return i
def rainbow_star():
    i=Icon('rainbow-star',focus=(330,360)); o=(40,480)
    for k,(c,d) in enumerate((('ruby','rose'),('flame','amber'),('gold','straw'),('leaf','lime'),('azure','sky'),('violet','lilac'))):
        r1=462-k*46; i.add(sect(*o,r1-46,r1,-93,-12,20),[c,c,d],rays(*o,[-64,-38]),group=c)
    i.put(star5(),376,356,300,14); spk(i,84,130+0,1); spk(i,456,66,54); return i
def proj(part,A,B,C_):
    """puts a part (box 512) on a slanted face: corner C_, sides A and B"""
    m=[A[0]/512,B[0]/512,A[1]/512,B[1]/512,C_[0],C_[1]]; q=Part(); q.l=[(AF.affine_transform(s,m),c,[AF.affine_transform(l,m) for l in k],g) for s,c,k,g in part.l]; return q
def cubic_gate():
    i=Icon('cube',focus=(200,120)); T_,Rr,Bm,Lf=(256,8),(476,120),(256,236),(36,120); h=270
    for (A,B,C_),pc in((((220,112),(-220,116),(256,8)),portal(('cream','ice','sky','azure','cobalt'),None)),(((220,116),(0,h),(36,120)),flame(('flame','ruby','ruby','wine'))),(((220,-116),(0,h),(256,236)),tree())):
        F=Polygon([C_,(C_[0]+A[0],C_[1]+A[1]),(C_[0]+A[0]+B[0],C_[1]+A[1]+B[1]),(C_[0]+B[0],C_[1]+B[1])]); mid=F.centroid.coords[0]
        i.add(F,['straw','gold','amber'],[L(mid,(p[0]*1.4-mid[0]*.4,p[1]*1.4-mid[1]*.4)) for p in list(F.exterior.coords)[:4]],group='gold'); n=AF.scale(F,.76,.76,origin=mid)
        bg={0:['indigo'],1:['violet','purple'],2:['sky','azure']}[0 if A[0]>0 and B[0]<0 else 1 if A[1]>0 else 2]; i.add(n,bg,[bow((n.bounds[0]-5,mid[1]),(n.bounds[2]+5,mid[1]))] if len(bg)>1 else (),group=bg[0])
        k=.68 if A[0]>0 and B[0]<0 else .6; a=(A[0]*k,A[1]*k); b=(B[0]*k,B[1]*k); q=proj(pc,a,b,(mid[0]-a[0]/2-b[0]/2,mid[1]-a[1]/2-b[1]/2))
        for s,c,cu,g in q.l: i.add(s,c,cu if s.area>4000 and len(cu)<5 else (),group=g)
    return i
def quill(cols=('cream','ice','sky','azure')):
    """feather pen, nib down"""
    a=Part(grip=(256,508)); a.add(S([(262,4,1),(340,60),(366,170),(340,290),(290,370,1),(256,390,1),(262,200)]),list(cols[1:]),[bow((250,250),(380,150),.05),bow((250,340),(370,250),.05),bow((250,150),(360,70),.05)],group=cols[1]); a.add(S([(262,4,1),(196,90),(160,200),(180,250,1),(196,240,1),(190,320),(230,386,1),(256,390,1),(270,200)]),list(cols[:2]),[bow((270,220),(150,140),-.05),bow((270,310),(160,250),-.05)],group=cols[1])
    a.add(tube([(262,30),(262,240),(254,430)],[8,20,24]),'straw',group='gold'); return a.add(Polygon([(240,424),(268,424),(252,510)]),'gold',group='gold')
def disguise():
    i=Icon('domino-mask',focus=(200,240))
    for x,y,r,c in((330,130,-28,('ruby','rose','ruby','wine')),(420,130,34,('cream','aqua','teal','petrol')),(372,110,4,('cream','straw','gold','amber'))): i.put(quill(c),x,y,300,r,col={'straw':'cream'} if 0 else None)
    M=S([(6,236,1),(60,220),(150,214),(256,250),(362,214),(452,220),(506,236,1),(492,340),(430,420),(340,424),(290,370),(256,350),(222,370),(172,424),(82,420),(20,340)]); i.add(M,['straw','gold','amber','gold','amber'],rays(256,320,[-150,-110,-70,-30,20,60,120,160]),group='gold')
    i.add(M.buffer(-24),['pink','magenta','violet','purple'],[L((256,200),(256,400)),line((120,200),(130,320),(120,440)),line((392,200),(382,320),(392,440))],group='magenta')
    for m in(0,1):
        e=S([(76,316,1),(110,272),(170,274),(216,330,1),(160,356),(104,348)]); e=mirror(e) if m else e; i.add(e.buffer(10),'cream',group='cream'); i.add(e,'night',group='night')
    i.add(Polygon([(256,250),(280,286),(256,326),(232,286)]),['cream','aqua'],[L((256,240),(256,330))],group='aqua'); return i
def dream():
    i=Icon('dream-catcher',focus=(220,150)); c=(256,176)
    for x,y,s,r,k in((116,390,220,14,('cream','pink','magenta','violet')),(396,390,220,-14,('cream','aqua','teal','petrol')),(256,404,250,0,('cream','straw','gold','amber'))): i.put(quill(k),x,y,s,180+r if 0 else r,col={'gold':'amber'} if 0 else None)
    i.add(circ(*c,170),['copper','wood','leather','brown'],rays(*c,range(0,360,40)),group='wood'); i.add(circ(*c,136),['cobalt','purple','indigo','purple'],rays(*c,range(0,360,45)),group='purple')
    w=star(*c,136,70,8,-90); i.add(w,['ice','lilac','violet'],rays(*c,[k*45-67.5 for k in range(8)]),group='lilac'); i.add(star(*c,70,40,8,-67.5),['pink','magenta'],group='magenta'); i.add(circ(*c,30),'cream',group='cream')
    for x,y,k in((116,306,'gold'),(396,306,'gold'),(256,346,'ruby')): i.add(circ(x,y,20),k)
    return i
def fear():
    i=Icon('screaming',focus=(230,200)); i.put(burst(256,256,100,250,('lilac','purple','violet','indigo'),22,1),256,256,480) if 0 else i.add(star(256,240,262,170,11,-90),['violet','purple','violet','indigo'],rays(256,240,[k*360/11-106 for k in range(11)]),group='violet')
    i.add(S([(120,512,1),(150,440),(256,410),(362,440),(392,512,1)]),['azure','cobalt'],[L((256,400),(256,520))],group='azure')
    i.add(S([(130,230),(110,130),(90,60,1),(150,90),(170,24,1),(220,70),(262,10,1),(296,66),(356,26,1),(360,96),(424,70,1),(398,140),(382,240)]),['copper','brown','umber'],[line((190,40),(200,150)),line((320,40),(310,150))],group='brown')
    i.add(S([(144,220),(160,130),(256,92),(352,130),(368,220),(350,340),(300,440),(256,456),(212,440),(162,340)]),['peach','peach','tan'],[line((130,320),(190,330),(210,460)),line((382,320),(322,330),(302,460))],group='peach')
    i.add(circ(208,212,38,42),'cream',group='cream'); i.add(circ(304,212,38,42),'cream',group='cream'); i.mark(circ(212,214,12)); i.mark(circ(300,214,12)); i.mark(tube([(166,166),(200,142),(228,150)],11)); i.mark(tube([(346,166),(312,142),(284,150)],11))
    i.add(circ(256,348,42,66),'night',group='night'); i.add(S([(226,384),(256,366),(286,384),(276,404),(256,412),(236,404)]),'ruby')
    for m in(0,1):
        f=mirror if m else(lambda g:g)
        i.add(f(tube([(40,512),(70,420),(120,370)],[90,78,62])),['azure'] if not m else ['cobalt'],group='azure')
        for a,b in(((128,390),(196,376)),((112,350),(186,328)),((104,310),(168,280)),((108,272),(150,234))): i.add(f(tube([a,b],[50,34])),'tan' if not m else 'bronze',group='tan')
    return i
def hidden():
    i=Icon('hidden',focus=(256,256)); i.add(circ(256,256,190,150),['night','navy','night'],[L((256,60),(256,440))],group='night')
    for x,y,s,r,c in((60,170,210,-70,0),(110,90,220,-34,1),(210,60,210,-8,2),(320,64,220,16,0),(420,100,220,44,1),(466,200,200,78,2),(456,330,210,112,0),(400,420,230,140,1),(300,450,210,172,2),(190,452,220,196,0),(96,408,230,226,1),(46,300,200,256,2)): i.put(leaf((('lime','leaf','emerald','moss'),('leaf','emerald','moss','moss'),('mint','leaf','emerald','moss'))[c]),x,y,s,r)
    for m in(0,1):
        e=P("M112 244C150 196 214 214 238 282C196 312 134 300 112 244Z"); f=mirror if m else(lambda g:g); i.add(f(e),['straw','gold'],[f(L((176,190),(176,320)))],group='gold'); i.mark(f(circ(182,254,11,36)))
    return i
def greater_invis():
    i=Icon('hidden~invisible',focus=(170,130)); R=figure.hands('strike')
    i.put(figure('strike',tunic=('cream','ice','aqua'),legs=('sky','aqua'),skin=('ice','ice'),hair=('sky','aqua'),boots='sky',belt='lilac',cloak=('lilac','violet')),270,290,430)
    x,y=128,96; i.put(sword(),x+36,y+4,330,48,grip=True); 
    for a,b,r in((70,420,44),(440,130,54),(60,250,34)): i.add(star(a,b,r,r*.34),'ice',group='ice')
    return i
def palm(i,p,s,lean):
    x,y=p[-1]; i.add(tube(p,[s*.17,s*.13,s*.1]),['wood','brown'],across(p,[.25,.5,.75],80),group='wood')
    for a,c in((195,'emerald'),(-15,'moss'),(150,'emerald'),(30,'moss'),(235,'leaf'),(-55,'emerald'),(-95,'lime')):
        t=math.radians(a+lean); q=lambda r,d:(x+r*math.cos(t)+0,y+r*math.sin(t)+d); m=q(s*.34,-s*.13); e=q(s*.62,s*.06); i.add(tube([(x,y),m,e],[s*.08,s*.2,4]),c,group='leaf')
    i.add(circ(x-6,y+12,s*.07),'copper'); i.add(circ(x+16,y+14,s*.07),'leather',group='copper')
def oasis():
    i=Icon('oasis',focus=(200,190))
    i.add(circ(300,170,110),['cream','straw','gold','amber'],[bow((180,130),(420,130)),bow((180,190),(420,190))],group='gold')
    for p,w in(([(20,330),(90,280),(180,300),(270,260),(360,290),(490,250)],[8,44,50,50,44,8]),): i.add(tube(p,w),['lilac','pink','violet'],across(p,[.25,.5,.75],90),group='lilac')
    i.add(S([(6,470,1),(30,370),(130,330),(256,320),(390,330),(484,370),(506,470,1),(400,504),(256,510),(110,504)]),['straw','gold','amber','copper'],[line((120,310),(100,520)),line((400,310),(420,520)),L((256,300),(256,530))],group='gold')
    i.add(S([(90,430),(160,386),(270,376),(390,390),(440,430),(360,472),(240,482),(140,470)]),['aqua','sky','teal','azure'],[line((170,370),(200,440),(180,490)),line((330,370),(310,430),(340,490))],group='aqua'); i.add(S([(190,426),(240,412),(300,420),(240,436)]),'cream',group='aqua')
    palm(i,[(118,400),(104,260),(150,130)],250,0); palm(i,[(420,400),(430,300),(390,210)],190,0); return i
def swirl(c=(256,256),R=250,cols=('magenta','aqua','violet','gold','pink','azure','purple','straw'),turn=150,r0=34,eye_='cream'):
    a=Part(); n=len(cols)
    sp=lambda k,e=0:[(c[0]+(r0+(R-r0)*t)*math.cos(math.radians(k*360/n+turn*t**.8)),c[1]+(r0+(R-r0)*t)*math.sin(math.radians(k*360/n+turn*t**.8))) for t in [q/16 for q in range(17)]]
    for k,col in enumerate(cols):
        A,B=sp(k),sp(k+1); g=Polygon([(c[0],c[1])]+A+B[:-1][::-1]).buffer(0); a.add(g,col,[circ(*c,R*.52).exterior],group=col)
    return a.add(circ(*c,r0+8),eye_)
def hypnotic(): i=Icon('divided-spiral',focus=(256,256)); i.put(swirl(),256,256,500); return i
def rod():
    i=Icon('divided-spiral~rod',focus=(340,170)); p=[(20,496),(230,284)]; i.add(tube(p,[40,56]),['wood','brown'],across(p,[.25,.5,.75],90),group='wood'); i.add(tube([(196,262),(254,320)],54),'gold'); i.add(circ(28,488,34),'gold')
    for m in((230,120),(420,310)): i.add(tube([(250,268),m,(m[0]+70 if m[0]<300 else m[0]+40,m[1]-90 if m[0]<300 else m[1]-60)] ,[50,40,6]),['gold','amber'],group='gold')
    i.put(swirl(),344,170,300); return i
def illusory_script():
    i=Icon('scroll-quill',focus=(200,180)); a=scroll(lines=False,seal=None)
    for y,c in((140,'#c63cc0'),(200,'#6530c8'),(260,'#c63cc0'),(320,'#6530c8'),(380,'#2744c0')): 
        e=350 if y<300 else 270; pts=[(156+k*24,y+(10 if k%2 else -10)) for k in range(int((e-156)/24)+1)]; a.mark(tube(pts,12),c)
    i.put(a,226,262,450,-8); i.put(quill(('pink','violet','purple','indigo')),376,236,440,34); i.add(star(250,420,54,16),'cream',group='gold'); return i
def invisible():
    i=Icon('invisible',focus=(200,120)); i.put(figure([(256,66),(256,132),(256,280),(350,170),(420,110),(160,190),(130,280),(310,376),(340,486),(210,378),(176,486)],tunic=('flame','ruby','wine'),legs=('azure','cobalt'),skin=('tan','bronze'),hair=('umber','brown'),cloak=None),240,256,480)
    l=line((330,-20),(262,120),(290,260),(214,400),(236,540)); W=Polygon(list(l.coords)+[(700,540),(700,-20)]); i.cut([l]); new=[]; g_=('cream','ice','aqua','ice','sky')
    for k,(p,c,g) in enumerate(i.p): new.append((p,g_[k%5],'ice') if W.contains(p.representative_point()) else (p,c,g))
    i.p=new; i.marks=[m for m in i.marks]
    for x,y,s in((440,220,40),(400,300,32),(470,330,30),(420,410,38),(372,200,26),(480,130,28)): i.add(tilt(Polygon([(x-s*.7,y),(x,y-s),(x+s*.7,y),(x,y+s)]),18,(x,y)),'aqua' if s<33 else 'ice',group='ice')
    return i
def magic_mouth():
    i=Icon('lips',focus=(230,200)); i.add(star(256,256,256,176,12,-90),['violet','lilac','violet','purple'],rays(256,256,[k*30-75 for k in range(12)]),group='violet') if 0 else None
    O=S([(6,240,1),(90,160),(180,96),(256,126),(332,96),(422,160),(506,240,1),(430,360),(330,430),(256,440),(182,430),(82,360)]); I=S([(70,240,1),(170,196),(256,206),(342,196),(442,240,1),(370,320),(256,350),(142,320)])
    i.add(O.difference(I),['rose','ruby','ruby','wine'],[L((256,60),(256,215)),line((120,100),(140,220)),line((392,100),(372,220)),line((60,380),(150,310)),L((256,340),(256,460)),line((452,380),(362,310)),L((0,240),(80,240)),L((432,240),(512,240))],group='ruby')
    i.add(I,'night',group='night'); i.add(I.intersection(S([(60,190,1),(452,190,1),(440,240,1),(340,256),(256,262),(172,256),(70,240,1)])),'cream',[L((x,180),(256+(x-256)*.92,280)) for x in(140,198,256,314,372)],group='cream'); i.add(S([(160,322),(200,290),(256,300),(312,290),(352,322),(256,346)]).intersection(I),['rose','magenta'],[L((256,280),(256,360))],group='rose')
    i.add(S([(130,176),(176,132),(206,138),(180,164),(142,192)]),'cream',group='ruby')
    for x,y,r in((70,90,58),(440,86,66),(452,440,46)): spk(i,x,y,r)
    for m in(0,1):
        for r0,r1 in((0,0),): pass
    return i
ICONS={'fire-shield':fire_shield,'wildfires':wildfires,'own-flame-blade':flame_blade,'celebration-fire':flame_strike,'cage':forcecage,'frozen-orb':frozen_orb,'own-guiding-bolt':guiding_bolt,'wind-slap':gust,'church':hallow,'heart-bottle':philter,'heart-bottle~heal':heal,'own-healing-word':healing_word,'fire-silhouette':hellish_rebuke,'own-ice-storm':ice_storm,'sun':sun_,'bolt-spell-cast':lightning_bolt,'own-mass-cure-wounds':mass_cure,'heart-wings':heart_wings,'own-mass-healing-word':mass_healing_word,
 'burning-meteor':meteors,'moon':moonbeam,'prayer':prayer,'prism':prism,'own-ray-of-frost':ray_frost,'glass-ball':sphere,'fire-ray':fire_ray,'fire-ray~sacred':sacred_flame,'own-scorching-ray':scorching,'envelope':sending,'shattered-glass':shatter,'lightning-branches':shocking,'winged-sword':winged_sword,'sun-spear':sun_blade,'sun-spear~beam':sunbeam,'sun-radiations':sunburst,'sonic-boom':thunderwave,'igloo':tiny_hut,'firewall':wall_fire,'energy-shield':wall_force,
 'icicles-fence':wall_ice,'stone-wall':wall_stone,'windy-stripes':wall_wind,'rear-aura':magic_aura,'two-shadows':blur,'rainbow-star':rainbow_star,'cube':cubic_gate,'domino-mask':disguise,'dream-catcher':dream,'screaming':fear,'hidden':hidden,'hidden~invisible':greater_invis,'oasis':oasis,'divided-spiral':hypnotic,'divided-spiral~rod':rod,'scroll-quill':illusory_script,'invisible':invisible,'lips':magic_mouth}
USE={'spell.heal':'heart-bottle~heal','spell.sacred-flame':'fire-ray~sacred','spell.sunbeam':'sun-spear~beam','spell.greater-invisibility':'hidden~invisible','item.rod-of-absorption':'divided-spiral~rod'}
