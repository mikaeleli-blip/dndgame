"""glass artist 09: rogue and sorcerer and warlock features, dragon ancestry"""
from glass import *
from parts import *
def raw(i,p,rot=0,dx=0,dy=0,k=1,**kw):
    """put a piece in its own coordinates"""
    x0,y0,x1,y1=p.bounds(); return i.put(p,(x0+x1)/2+dx,(y0+y1)/2+dy,max(x1-x0,y1-y0)*k,rot,**kw)
def tl(i,x,y,s,c=('cream','gold'),r=12): return i.put(spark((c[0],c[0],c[1],c[1])),x,y,s,r)
def both(a,shape,cols,cuts=(),group=None):
    a.add(shape,cols,cuts,group); return a.add(mirror(shape),cols,[mirror(l) for l in cuts],group)
# ================================================= rogue
def climb():
    i=Icon(focus=(150,90))
    i.add(S([(512,0,1),(296,0,1),(336,56,1),(300,110,1),(352,190,1),(318,256,1),(366,330,1),(330,400,1),(392,512,1),(512,512,1)]),['fog','stone','stone','rock','rock','storm'],
      [L((336,56),(430,90),(520,60)),L((430,90),(420,200),(352,190)),L((420,200),(520,240)),L((420,200),(400,300),(366,330)),L((400,300),(520,350)),L((400,300),(440,420),(392,512)),L((440,420),(520,440))],group='rock')
    raw(i,Part().add(tube([(330,30),(250,150),(186,330),(150,430),(120,512)],20),['straw','gold','amber'],across([(330,30),(250,150),(186,330),(150,430),(120,512)],[.2,.6,.8],60),group='gold'))
    j=[(196,112),(178,178),(132,312),(262,152),(318,96),(236,262),(326,240),(250,300),(326,372),(196,424),(316,470)]
    raw(i,figure(j,tunic=('ruby','flame','wine'),legs=('sky','azure'),skin=('tan','bronze'),hair=('cocoa','umber'),boots='leather'))
    i.add(Polygon([(306,10),(372,34),(362,58),(300,40)]),'ice'); return i
def slippery():
    """a brain so slick that the charm slides off"""
    i=Icon(focus=(170,140)); B=S([(60,300),(26,220),(60,130),(140,70),(240,44),(350,60),(440,120),(484,210),(466,300),(400,340),(330,336),(290,372),(210,376),(150,336)])
    i.add(tube([(300,300),(330,390),(320,470)],[90,64,26]),['magenta','purple'],across([(300,300),(330,390),(320,470)],[.55],120),group='magenta')
    i.add(S([(290,330),(380,300),(456,310),(450,372),(380,404),(310,390)]),['magenta','violet'],[line((280,350),(370,350),(470,330))],group='magenta')
    i.add(B,['cream','pink','pink','pink','magenta','magenta','violet'],[line((20,230),(110,210),(150,260),(120,360)),line((150,260),(230,250),(260,320),(250,390)),line((130,60),(150,130),(110,210)),line((150,130),(230,150),(230,250)),line((250,30),(290,100),(230,150)),line((290,100),(370,130),(350,210),(230,250)),line((370,130),(450,110)),line((350,210),(400,260),(500,240)),line((400,260),(380,360))],group='pink')
    p=[(-10,96),(110,-10),(270,-46),(420,-6),(520,110)]; i.add(tube(p,[8,40,54,46,34]),['straw','gold','gold','amber'],across(p,[.3,.5,.7,.86],90),group='teal'); i.add(Polygon([(476,110),(566,76),(556,190)]),'gold',group='teal')
    for x,y,s_ in((110,420,104),(220,450,120)): i.put(drop(('cream','aqua','sky','azure')),x,y,s_,cuts=False)
    return i
def clover():
    i=Icon(focus=(170,130)); c=(256,230); p=[(256,240),(276,400),(370,520)]
    for a,cs in((-45,('mint','lime')),(45,('lime','leaf')),(135,('emerald','moss')),(-135,('leaf','emerald'))):
        r=math.radians(a-90+6); H=heart().l[0][0]; g=AF.translate(AF.rotate(AF.scale(H,.5,.52,origin=(256,484)),a+6,origin=(256,484)),c[0]-256+14*math.cos(r),c[1]-484+14*math.sin(r)); u=lambda d,t:(c[0]+d*math.cos(r+t),c[1]+d*math.sin(r+t))
        i.add(g,[*cs],[line(u(0,0),u(100,.06),u(280,0))],group=cs[0]); i.add(tube([u(74,-.32),u(120,-.42),u(164,-.36)],[5,22,7]),'cream' if a==-45 else cs[0] if a>90 or a<-90 else 'mint',group=cs[0])
    i.add(tube(p,[30,34,48]),['leaf','emerald','moss'],across(p,[.45,.75],90),group='leaf')
    i.add(circ(*c,30),'gold'); tl(i,64,420,130); return i
def sneak():
    i=Icon(focus=(110,110)); i.put(moon(),150,170,420,8)
    roof=S([(-20,430,1),(512,404,1),(520,512,1),(-20,512,1)]); i.add(roof,['copper','leather','brown','leather','umber'],[L((80,400),(60,520)),L((180,400),(170,520)),L((284,400),(284,520)),L((390,390),(400,520))],group='leather')
    j=[(338,166),(296,210),(186,270),(366,290),(440,252),(270,306),(342,344),(300,350),(288,462),(126,360),(52,440)]
    raw(i,figure(j,tunic=('violet','lilac','purple'),legs=('indigo','purple'),skin=('peach','tan'),hair=('purple','violet'),boots='violet',cloak=('lilac','violet','purple'),belt='gold'))
    i.add(S([(312,170,1),(384,182,1),(376,210),(346,222),(314,206)]),'violet',group='violet')
    i.put(dagger(),470,206,150,38); return i
# ================================================= sorcerer
def wandp(cr=('cream','lilac','violet','violet','purple','pink')):
    a=Part(); p=[(256,236),(256,560)]; a.add(tube(p,[46,64]),['wood','brown','wood','cocoa'],across(p,[.3,.52,.74],90,.14),group='wood')
    a.add(tube([(232,560),(280,560)],66),'gold',group='gold')
    v=[(256,-30),(346,70),(330,180),(256,250),(182,180),(166,70)]; o=(236,80); u=(248,186)
    for q,c in(([v[0],o,v[5]],0),([v[0],v[1],o],1),([v[5],o,u,v[4]],5),([o,v[1],v[2],u],3),([v[4],u,v[3]],2),([u,v[2],v[3]],4)): a.add(Polygon(q),cr[c],group=cr[2])
    for f in(lambda g:g,mirror): a.add(f(S([(256,290,1),(170,250),(136,170),(150,120,1),(190,190),(256,224,1)])),['straw','gold'],group='gold')
    return a.add(S([(196,240),(256,256),(316,240),(312,296),(256,310),(200,296)]),['gold','amber'],[L((256,230),(256,320))],group='gold')
def crystalwand():
    i=Icon(focus=(360,130)); i.put(wandp(),250,262,610,42); tl(i,150,110,150); tl(i,420,370,110,('ice','sky')); return i
def dragonface(c=('aqua','sky','azure','cobalt'),fr=('teal','petrol'),horn=('cream','straw','amber'),eye_='gold'):
    a=Part()
    for f in(lambda g:g,mirror):
        p=[(196,170),(110,130),(70,60),(92,-20)]; a.add(f(tube(p,[86,72,48,5])),list(horn),[f(l) for l in across(p,[.3,.6],120,.1)],group='straw')
        a.add(f(S([(170,190,1),(20,170,1),(76,232,1),(6,280,1),(84,310,1),(40,376,1),(150,350,1),(200,300,1)])),[fr[0],fr[1],fr[0]],[f(L((190,240),(76,232))),f(L((190,290),(84,310)))],group=fr[0])
        a.add(f(S([(256,100,1),(190,130),(130,200,1),(158,270),(176,330),(160,400),(196,450),(256,470,1)])),[c[1],c[2],c[3]],[f(line((120,280),(200,300),(270,250))),f(line((150,380),(200,370),(220,300)))],group=c[2])
    a.add(S([(256,60,1),(300,180),(290,260),(330,350),(320,410),(256,430),(192,410),(182,350),(222,260),(212,180)]),[c[0],c[1],c[1],c[2]],[bow((170,180),(342,180),.1),bow((190,262),(320,262),-.12),L((256,170),(256,262)),line((180,340),(256,320),(332,340))],group=c[1])
    for f in(lambda g:g,mirror):
        a.add(f(P("M138 212C176 206 214 230 226 268C190 280 150 256 138 212Z")),eye_,group='gold'); a.mark(f(tube([(186,222),(190,262)],[9,11])))
        a.mark(f(S([(212,372),(232,366),(240,390),(222,396)]))); a.add(f(Polygon([(176,402),(214,428),(190,486)])),'cream',group='cream')
    return a
def presence():
    i=Icon(focus=(256,250)); [i.add(Polygon([(256+r*math.cos(t+h),262+r*math.sin(t+h)) for r,h in((130,-.2),(R,0),(130,.2))]),c,group='gold') for k in range(14) for t,R,c in[(k*math.pi/7-math.pi/2,310 if k%2==0 else 250,('straw','gold','gold','amber')[k%4])]]; i.put(dragonface(),256,272,430); return i
def scales(c=('cream','ice','steel','slate','storm'),trim=('gold','amber'),lea=('leather','brown')):
    i=Icon(focus=(170,120)); 
    T=S([(150,70,1),(256,120),(362,70,1),(410,130),(372,250),(394,440,1),(118,440,1),(140,250),(102,130)]); W=100;H=66
    def sc(x,y,w=W): return S([(x-w/2,y-60,1),(x+w/2,y-60,1),(x+w/2,y+18),(x,y+58),(x-w/2,y+18)])
    i.add(S([(112,420,1),(400,420,1),(424,506,1),(338,482,1),(256,512,1),(174,482,1),(88,506,1)]),list(lea),[L((190,400),(174,520)),L((322,400),(338,520))],group='leather')
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        for k,(a,b) in enumerate((((26,214),(92,284)),((52,140),(134,214)))):
            i.add(q(S([(170,66,1),(a[0]+10,a[1]-60),(*a,1),((a[0]+b[0])/2-8,(a[1]+b[1])/2+22),(*b,1),(178,190,1)])),[c[1+k],c[2+k]] if not f else [c[2],c[3]],[q(L((160,80),((a[0]+b[0])/2-20,(a[1]+b[1])/2+40)))],group=c[2])
    n=len(c)
    for r in range(5,-1,-1):
        y=110+r*H
        for k in range(-3,4):
            x=256+k*W*.92+(W*.46 if r%2 else 0); g=sc(x,y).intersection(T)
            if g.area<900: continue
            t=min(n-1,max(0,int(((g.centroid.x-120)*.6+(g.centroid.y-70)*.8)/470*n+((k+r)%2)*.8-.2))); i.add(g,c[t],group=c[2])
    i.add(S([(140,52,1),(178,54),(256,110),(334,54),(372,52,1),(362,112),(256,170),(150,112)]).difference(S([(176,20,1),(336,20,1),(320,60),(256,92),(192,60)])),list(trim),[L((256,60),(256,200)),L((190,60),(170,140)),L((322,60),(342,140))],group='gold')
    b=S([(118,372,1),(256,388),(394,372,1),(398,424,1),(256,440),(114,424,1)]); i.add(b,list(lea),[L((180,360),(180,460)),L((332,360),(332,460))],group='leather'); i.add(circ(256,410,36),'gold'); i.add(circ(256,410,15),'ruby'); return i
def dragonhead():
    i=auto('dragon-head',['rose','ruby','ruby','wine'],['cream','straw','amber'],focus=(300,120),hole={0:['cream','gold','amber'],1:'gold'},panes=13,part={1:['cream','straw','amber'],2:['straw','amber']})
    i.mark(tube([(284,160),(280,204)],[8,14]))
    p=[(226,220),(134,260),(130,380),(220,486)]; w=tube([(200,226),(112,270),(104,380),(196,500)],[8,44,56,60]); U=unary_union([q for q,c,_ in i.p if c in('rose','ruby','wine')])
    i.add(w.intersection(U).buffer(-1),['straw','gold','amber','amber'],across([(200,226),(112,270),(104,380),(196,500)],[.3,.48,.66,.84],130),group='gold')
    for a,b in(((8,170),-50),((-6,260),-72),((-6,350),-88)): i.behind(tilt(Polygon([(a[0]-10,a[1]+40),(a[0]+16,a[1]-60),(a[0]+60,a[1]+40)]),b,a),['amber'],group='gold')
    i.behind(S([(300,250),(400,300),(500,330,1),(440,410),(360,410)]),['gold','amber'],group='gold')
    return i
def acid():
    """acid runs down a steel shield and eats holes in it"""
    i=Icon(focus=(170,110)); G=P("M256 20C322 58 390 72 458 70C470 246 424 408 256 504C88 408 42 246 54 70C122 72 190 58 256 20Z"); f=(256,260)
    i.add(G,['cream','ice','steel','steel','slate','storm'],[line((256,0),(256,520)),line((30,250),(256,230),(490,250)),line((60,380),(256,360),(450,380))],group='steel')
    U=[S([(20,60,1),(120,40),(256,-6),(392,40),(492,60,1),(486,140),(430,170),(300,150),(200,170),(80,160),(30,130)])]
    for pts,w in(([(92,110),(98,220),(94,330)],[84,58,66]),([(186,110),(184,170),(188,220)],[70,50,56]),([(286,100),(290,270),(284,430)],[94,62,78]),([(410,110),(408,200),(412,290)],[90,58,68])): U.append(tube(pts,w))
    i.add(unary_union(U).buffer(12).buffer(-12),['lime','lime','lime','leaf','leaf','emerald'],[line((130,20),(146,110),(120,220)),line((236,-10),(236,110),(240,230)),line((352,20),(348,120),(352,240)),L((240,300),(330,290)),L((50,240),(140,234)),L((360,220),(460,210))],group='leaf')
    for x,y,r in((192,330,34),(372,388,26)): i.add(circ(x,y,r+16,r+12),'lime',group='leaf'); i.add(circ(x,y,r,r-4),'night')
    i.add(S([(84,100),(100,66),(170,52),(180,68),(122,88),(104,122)]),'cream',group='leaf'); i.add(circ(296,410,15),'cream',group='leaf')
    for x,y,r in((40,440,30),(110,484,18),(462,440,24)): i.add(circ(x,y,r),'lime',group='leaf')
    return i
def bolts3():
    i=Icon(focus=(280,120)); b=lambda *c:bolt(c)
    i.put(b('cream','ice','sky','azure'),88,262,440,14); i.put(b('ice','sky','azure','cobalt'),424,262,440,-14,flip=True); i.put(bolt(),262,262,540,-14); return i
def stormorb():
    i=Icon(focus=(230,190)); c=(256,220)
    i.add(circ(*c,158),['ice','sky','azure','azure','cobalt'],rays(*c,[-160,-110,-20,30,75,130]),group='azure')
    i.put(bolt(),262,226,430,10)
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        p=[(236,470),(110,420),(50,290),(86,150)]; i.add(q(tube(p,[70,84,66,34])),['copper','bronze','cocoa'] if not f else ['copper','bronze','cocoa'],[q(l) for l in across(p,[.3,.55,.8],140,.1)],group='bronze')
        i.add(q(S([(66,180,1),(108,172,1),(136,110),(190,66,1),(116,72),(72,120)])),'cream',group='cream')
    p=[(256,500),(256,420),(256,330)]; i.add(tube(p,[110,74,40]),['copper','bronze'],across(p,[.5],160,.1),group='bronze'); i.add(Polygon([(234,346),(278,346),(256,270)]),'cream'); return i
def acidvial():
    i=Icon(focus=(180,200)); T=lambda g:tilt(g,34,(256,256))
    i.add(T(S([(214,-10,1),(298,-10,1),(290,60,1),(222,60,1)])),['wood','brown'],[T(L((250,-20),(256,70)))],group='wood')
    B=S([(212,80,1),(300,80,1),(306,140),(352,210),(356,440),(330,500),(256,512),(182,500),(156,440),(160,210),(206,140)]); i.add(T(B),['cream','ice','aqua','sky','aqua','sky'],[T(l) for l in(L((130,230),(380,230)),L((130,380),(380,380)),L((256,60),(256,150)),L((256,480),(256,520)))],group='aqua')
    I=T(B.buffer(-36)); i.add(I,'petrol'); q=I.intersection(S([(-60,222,1),(120,200),(220,226),(320,206),(560,222,1),(560,600,1),(-60,600,1)])); i.add(q,['lime','lime','leaf','leaf','emerald'],[line((60,330),(200,300),(260,360),(380,340)),line((190,180),(250,350),(200,480))],group='leaf')
    i.add(T(tube([(212,72),(300,72)],50)),['straw','amber'],[T(L((262,20),(262,110)))],group='gold')
    for x,y,r in((170,290,19),(236,260,14),(246,410,16)): i.add(circ(x,y,r),'cream',group='leaf')
    i.put(drop(('cream','lime','leaf','emerald')),436,290,130,8); i.put(drop(('cream','lime','leaf','emerald')),376,440,86,-6,cuts=False); i.add(circ(452,420,20),'lime',group='leaf'); return i
def fire1():
    i=Icon(focus=(256,400)); i.put(flame(),256,270,480)
    for x,y,s,r in((66,96,64,-14),(428,30,56,20)): i.put(flamelet(('flame','gold','cream')),x,y,s*1.6,r,cuts=False)
    return i
def breath():
    """a lotus of dragon fire"""
    i=Icon(focus=(256,400)); o=(256,500)
    for r,z,c in((-50,300,('wine','flame','gold')),(50,300,('wine','flame','gold')),(-26,430,('ruby','flame','gold')),(26,430,('ruby','flame','gold'))): i.put(flamelet(c),*o,z,r,grip=True,flip=r<0,group=None)
    i.put(flamelet(('rose','amber','cream')),*o,540,0,grip=True)
    i.cut([line((140,300),(256,220),(372,300)),line((60,390),(150,330)),line((452,390),(362,330)),line((130,250),(190,230)),line((382,250),(322,230)),line((200,130),(256,150),(330,120))]); return i
def poisoncloud():
    i=Icon(focus=(180,120))
    for x,y,r,c in((410,350,62,'moss'),(330,392,72,'emerald'),(220,440,54,'emerald'),(126,392,58,'leaf'),(130,476,28,'lime'),(300,486,30,'leaf')): i.add(circ(x,y,r),c,[bow((x-90,y+20),(x+90,y-10),.2)] if r>60 else (),group='emerald')
    i.put(cloud(('mint','lime','leaf','emerald')),256,200,500)
    i.cut([line((330,280),(400,310),(440,400)),line((80,230),(40,310)),line((300,40),(330,110),(460,180))]); i.put(skull(bone='cream',shade='bone'),262,236,270); return i
def snow():
    i=Icon(focus=(190,140)); i.put(snowflake(('cream','ice','sky')),256,256,490); q=[(256+140*math.cos(math.radians(60*k)),256+140*math.sin(math.radians(60*k))) for k in range(6)]
    i.behind(Polygon(q),['azure','cobalt','cobalt'],group='azure'); return i
def icespears():
    i=Icon(focus=(330,130)); o=(40,470)
    for a,s,c in((4,250,('ice','sky','azure','cobalt','indigo')),(86,250,('ice','sky','azure','cobalt','indigo')),(22,400,('cream','ice','aqua','teal','cobalt')),(70,400,('cream','ice','aqua','teal','cobalt')),(46,640,('cream','ice','sky','azure','cobalt'))):
        i.put(shard(c),*o,s,a,grip=True)
    for x,y,s in((90,150,50),(440,370,54)): i.put(shard(),x,y,s*1.7,46,cuts=False)
    return i
def dragonwing():
    i=Icon(focus=(200,110)); J=(150,130); T=[(500,20),(516,210),(430,350),(300,450),(150,500)]
    W=S([(20,330,1),(60,220),(110,120,1),(160,60),(300,20),(500,20,1),(470,120),(516,210,1),(440,250),(430,350,1),(350,360),(300,450,1),(230,420),(150,500,1),(120,400),(20,330,1)][:-1])
    i.add(W,['straw','amber','flame','ruby','wine'],[LineString([J,(t[0]+(t[0]-J[0])*.1,t[1]+(t[1]-J[1])*.1)]) for t in T[1:4]]+[line((300,0),(330,170),(210,440)),line((420,10),(450,190),(350,380))],group='ruby')
    for t,b in zip(T,(-.08,-.05,0,.05,.08)):
        m=((J[0]+t[0])/2+(t[1]-J[1])*b*-1,(J[1]+t[1])/2+(t[0]-J[0])*b); i.add(tube([J,m,t],[38,28,6]),'cream' if t[1]<200 else 'straw' if t[1]<360 else 'gold',group='gold')
    i.add(tube([(20,480),(20,330),(70,220),J],[84,74,58,50]),['rose','ruby','wine'],across([(20,480),(20,330),(70,220),J],[.3,.62],120),group='ruby'); i.add(circ(*J,38),'gold',group='gold'); i.add(Polygon([(120,118),(100,10),(172,100)]),'cream',group='gold'); return i
def kite(x,y,a,r0,r1,w,k=.36):
    """long diamond that points away from x,y: two halves"""
    t=math.radians(a); q=lambda r,o:(x+r*math.cos(t)-o*math.sin(t),y+r*math.sin(t)+o*math.cos(t)); m=r0+(r1-r0)*k
    return Polygon([q(r0,0),q(m,-w/2),q(r1,0)]),Polygon([q(r0,0),q(m,w/2),q(r1,0)])
def swirl(i,c,R,a0,a1,w,cols,cu=(.3,.52,.74),g=None,ry=None):
    ry=ry or R; p=[(c[0]+R*math.cos(math.radians(a0+(a1-a0)*t/6)),c[1]+ry*math.sin(math.radians(a0+(a1-a0)*t/6))) for t in range(7)]
    i.add(tube(p,[4+(w-4)*(t/6)**.7 for t in range(7)]),cols,across(p,cu,w*2,.1),group=g or cols[1]); return p[-1]
def firegem():
    i=Icon(focus=(190,120)); n=8; q=lambda r,k:(256+r*.9*math.cos(math.radians(22.5+45*k)),256+r*1.08*math.sin(math.radians(22.5+45*k)))
    for k,c in enumerate(('ruby','wine','wine','ruby','rose','cream','rose','ruby')): i.add(Polygon([q(256,k),q(256,k+1),q(176,k+1),q(176,k)]),c,group='ruby')
    H=Polygon([q(176,k) for k in range(8)]); i.add(H,['night'],group='night'); j=Icon(); j.put(flame(),256,262,310); 
    for g,c,z in j.p: i.add(g.intersection(H.buffer(-8)),c,group=z)
    return i
def convert():
    i=Icon(focus=(256,256)); c=(256,256); a=swirl(i,c,176,40,200,100,['indigo','purple','violet','lilac'],g='violet'); b=swirl(i,c,176,220,380,100,['brown','amber','gold','straw'],g='gold')
    i.put(gem(('cream','lilac','violet','purple','purple','indigo')),a[0]+8,a[1]-20,200,-14); i.put(star5(('cream','straw','gold')),b[0]-8,b[1]+20,200,10); i.put(spark(('cream','ice','sky','azure')),256,256,130); return i
def dia(i,x,y,w,h,c,r=0):
    T=lambda p:AF.rotate(Polygon(p),r,origin=(x,y)); W,H=w/2,h/2; a,b=W*.46,H*.4
    for p,k in(([(x,y-H),(x-W,y),(x-a,y),(x,y-b)],1),([(x,y-H),(x+W,y),(x+a,y),(x,y-b)],2),([(x,y+H),(x-W,y),(x-a,y),(x,y+b)],3),([(x,y+H),(x+W,y),(x+a,y),(x,y+b)],4)): i.add(T(p),c[k],group=c[2])
    i.add(T([(x,y-b),(x+a,y),(x,y+b),(x-a,y)]),c[0],group=c[2])
def diamonds():
    i=Icon(focus=(230,170)); dia(i,108,320,190,310,('ice','aqua','sky','azure','cobalt'),-20); dia(i,404,320,190,310,('straw','pink','rose','magenta','purple'),20); dia(i,256,236,270,450,('cream','lilac','violet','purple','indigo')); tl(i,86,84,120); tl(i,430,96,90); return i
def cuphand(i,sk=('peach','tan'),cl=('cobalt','navy'),dy=0):
    m=lambda p:[(x,y+dy) for x,y in p]
    p=m([(290,410),(180,410),(110,364),(96,290)]); i.add(tube(p,[70,62,50,36]),[sk[1]],across(p,[.5],100),group=sk[0])
    i.add(AF.translate(S([(430,350,1),(520,330,1),(530,512,1),(440,512,1)]),0,dy),list(cl),[L((400,430+dy),(540,420+dy))],group=cl[0])
    i.add(AF.translate(S([(396,382),(320,396),(230,412),(160,410),(170,470),(240,504),(340,508),(404,492)]),0,dy),[sk[0],sk[0],sk[1]],[AF.translate(line((250,380),(290,440),(270,530)),0,dy)],group=sk[0])
    p=m([(270,468),(150,474),(70,424),(40,334)]); i.add(tube(p,[80,70,56,38]),[sk[0],sk[1],sk[0]],across(p,[.4,.7],110),group=sk[0])
    p=m([(370,430),(352,360),(372,286)]); i.add(tube(p,[76,58,38]),[sk[0],sk[1]],across(p,[.52],110),group=sk[0])
    i.add(AF.translate(S([(388,360,1),(440,340,1),(450,512,1),(394,506,1)]),0,dy),['gold','amber'],[L((370,430+dy),(470,424+dy))],group='gold')
def spellhand():
    i=Icon(focus=(220,250)); cuphand(i,('tan','bronze'),dy=30); i.put(flame(),222,190,410); tl(i,430,150,120); tl(i,30,120,90); return i
def farshot():
    a=Part(); a.put(bow_arms(),220,256,490); a.add(tube([(40,256),(470,256)],30),['wood','brown','wood'],[L((180,200),(180,300)),L((420,200),(420,300))],group='wood')
    a.add(Polygon([(560,256),(420,186),(452,256)]),'cream',group='ice'); a.add(Polygon([(560,256),(420,326),(452,256)]),'sky',group='ice')
    for f in(0,1): g=Polygon([(140,250),(96,190),(-4,190),(40,250)]); a.add(AF.scale(g,1,-1,origin=(0,256)) if f else g,['rose','ruby'][f],[L((50,170),(90,256)) if not f else L((50,342),(90,256))],group='ruby')
    i=Icon(focus=(360,130)); i.put(a,250,262,620,-45); tl(i,110,110,120); tl(i,420,380,90); return i
def hg(gl=('ice','aqua','sky','azure'),sand=('cream','straw','gold','amber'),fr=('straw','gold','amber','brown')):
    a=Part(); 
    for x in(110,402): a.add(tube([(x,60),(x,452)],34),[fr[1],fr[2]] if x<256 else [fr[2],fr[3]],[L((x-40,256),(x+40,256))],group='gold')
    B=S([(150,60,1),(362,60,1),(368,130),(330,200),(278,256),(330,312),(368,382),(362,452,1),(150,452,1),(144,382),(182,312),(234,256),(182,200),(144,130)]); a.add(B,list(gl),[L((100,256),(420,256)),line((256,40),(250,150),(256,256))],group='sky')
    I=B.buffer(-20); a.add(I.intersection(S([(100,130,1),(256,150),(412,130,1),(412,256,1),(100,256,1)])),list(sand[1:3]),[line((256,120),(262,256))],group='gold'); a.add(I.intersection(S([(90,460,1),(150,400),(256,300),(362,400),(422,460,1)])),list(sand[:3]),[line((200,300),(230,470)),line((262,280),(320,470))],group='gold')
    a.add(tube([(256,240),(256,330)],15),'cream',group='gold')
    for y in(34,478): a.add(S([(70,y-32,1),(442,y-32,1),(456,y),(442,y+32,1),(70,y+32,1),(56,y)]),list(fr),[L((160,y-60),(160,y+60)),L((256,y-60),(256,y+60)),L((352,y-60),(352,y+60))],group='gold')
    return a
def hourglass():
    i=Icon(focus=(190,130)); i.put(hg(),256,256,490,14); return i
def extended():
    i=Icon(focus=(190,140)); c=(256,262); j=Icon(); swirl(j,c,250,180,360,56,['purple','violet','lilac','violet'],ry=96); k=Icon(focus=(120,300)); e=swirl(k,c,250,20,205,84,['indigo','purple','violet','lilac'],g='violet',ry=96)
    r=lambda g:AF.rotate(g,-18,origin=c); swirl(i,c,250,190,372,50,['violet','purple','purple','indigo'],ry=96); i.p=[(r(g),a,z) for g,a,z in i.p]; i.put(hg(),256,250,430,6)
    for g,a,z in k.p: i.add(r(g),a,group=z)
    x,y=r(Point(e)).coords[0]; i.put(spark(('cream','cream','straw','gold')),x,y,200,-10); return i
def heighten():
    i=Icon(focus=(256,256)); 
    for a in(0,90,180,270): x,y=kite(256,256,a,60,240,96); i.add(x,'pink',group='magenta'); i.add(y,'magenta',group='magenta')
    for k,a in enumerate((225,315,135,45)): x,y=kite(256,256,a,60,350,130,.5); i.add(x,['cream','ice','lilac','violet'][k],[L((256,256),(256,256.1))],group='violet'); i.add(y,['lilac','violet','violet','purple'][k],group='violet')
    i.add(circ(256,256,84),['gold','amber'],rays(256,256,range(0,360,60)),group='gold'); i.put(spark(('cream','cream','straw','straw')),256,256,180); return i
def quicken():
    i=Icon(focus=(400,250)); a=comet(outer=('lilac','violet','violet','purple','indigo'),mid=('pink','magenta','violet'),inner=('straw','gold','amber')); i.put(a,262,300,520,-47,flip=True)
    i.put(wing(('cream','ice','sky','azure')),180,130,330,-14); return i
def twin():
    i=Icon(focus=(60,470)); o=(40,476)
    for p,cs in(([o,(60,330),(110,200),(230,110)],['lilac','violet','purple','violet']),([o,(180,456),(310,400),(400,282)],['ice','sky','azure','sky'])): i.add(tube(p,[20,56,80,60]),cs,across(p,[.3,.5,.72],150,.12),group=cs[1])
    for x,y,c in((240,112,('cream','lilac','violet','purple')),(400,276,('cream','ice','sky','azure'))): i.add(star(x,y,150,62,6,-75),['gold','amber','gold','straw'],rays(x,y,[k*60-75 for k in range(6)]),group='gold'); i.add(circ(x,y,46),'cream',group='gold')
    i.add(circ(*o,34),'cream',group='gold'); return i
def refill():
    i=Icon(focus=(170,120)); i.put(heart(('pink','lilac','violet','purple','indigo')),256,268,460); i.put(star5(('cream','straw','gold')),262,262,250,8)
    p=[(20,300),(110,420),(300,430),(470,330),(480,170),(420,60)]; i.add(tube(p,[8,46,54,46,34,4]),['straw','gold','amber','gold','straw'],across(p,[.24,.4,.56,.72],100),group='gold'); tl(i,404,36,130); return i
def palm():
    i=Icon(focus=(256,340)); i.put(hand(skin=('bronze','bronze','cocoa'),cuff='gold'),262,280,430); x,y=272,360; i.add(circ(x,y,66),['pink','magenta'],rays(x,y,[-45,45,135,225]),group='magenta'); i.put(star5(('cream','straw','gold')),x,y,130,0,cuts=False)
    F=AF.scale(FLAME,1.12,1.02,origin=(256,256)); i.behind(F,['pink','lilac','violet','violet','purple'],rays(262,340,[-165,-140,-115,-95,-72,-50,-25,-5,25,155]),group='violet'); return i
def demonskull():
    i=Icon(focus=(190,190)); i.put(skull(eyes='flame'),256,320,370)
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        p=[(178,196),(70,190),(16,90),(80,-30)]; i.add(q(tube(p,[84,92,62,5])),['copper','ruby','wine'] if not f else ['ruby','ruby','wine'],[q(l) for l in across(p,[.3,.5,.7],140,.12)],group='ruby')
    i.behind(P("M256 -10C270 60 330 90 340 170L172 170C170 100 240 70 256 -10Z").union(S([(90,300),(20,360),(34,250,1),(-10,470),(70,520),(256,540),(442,520),(522,470),(478,250,1),(492,360),(420,300)])),['gold','amber','flame','flame'],rays(256,300,[-90,20,50,90,130,160]),group='flame'); return i
def die(i,o,u,v,w,cols,pips,pc):
    """near corner o, three edges u v w; pips=(top,left,right)"""
    P2=lambda a,b,s,t:(o[0]+a[0]*s+b[0]*t,o[1]+a[1]*s+b[1]*t); D={1:[(.5,.5)],2:[(.27,.27),(.73,.73)],3:[(.24,.24),(.5,.5),(.76,.76)],5:[(.25,.25),(.75,.25),(.5,.5),(.25,.75),(.75,.75)],4:[(.27,.27),(.73,.27),(.27,.73),(.73,.73)],6:[(.27,.22),(.27,.5),(.27,.78),(.73,.22),(.73,.5),(.73,.78)]}
    for (a,b),c,n in zip(((u,v),(u,w),(v,w)),cols,pips):
        f=Polygon([o,P2(a,b,1,0),P2(a,b,1,1),P2(a,b,0,1)]).buffer(10).buffer(-20).buffer(10); i.add(f,list(c),[LineString([P2(a,b,-.3,.55),P2(a,b,1.3,.4)])],group=cols[1][0])
        for s,t in D[n]: i.mark(Polygon([P2(a,b,s+.105*math.cos(k*.5),t+.105*math.sin(k*.5)) for k in range(13)]),pc)
def dice():
    i=Icon(focus=(150,110)); 
    die(i,(196,180),(-150,-34),(70,-126),(-30,160),(('cream','paper'),('straw','cream'),('gold','amber')),(1,5,3),'#0b0720')
    die(i,(330,330),(-172,-20),(130,-110),(24,176),(('rose','rose'),('ruby','ruby'),('wine','ruby')),(3,6,2),'#fff3d2'); tl(i,440,90,120); return i
def agony():
    i=Icon(focus=(180,330)); i.put(comet(outer=('leaf','emerald','petrol','purple','purple'),mid=('lime','leaf','emerald'),inner=('straw','lime','leaf'),core='lime'),256,256,490); i.put(skull(eyes='lime'),176,318,270,14); return i
# ================================================= warlock
def oldbook():
    i=Icon(focus=(256,150)); i.put(wisp(('cream','aqua','teal','violet')),256,150,350); i.put(book(cover=('violet','purple'),page=('cream','paper','straw')),256,370,490); i.put(spark(('cream','straw','gold','gold')),256,240,210)
    for x,y in((120,372),(388,372)): i.mark(star(x,y,38,14,5),'#6530c8')
    return i
def lock(b=('straw','gold','amber'),k='ruby'):
    a=Part(); a.add(tube([(160,240),(160,130),(256,60),(352,130),(352,240)],56),['cream','steel','slate'],across([(160,240),(160,130),(256,60),(352,130),(352,240)],[.3,.7],120),group='steel'); a.add(S([(110,210,1),(402,210,1),(410,360),(380,470),(256,500),(132,470),(102,360)]),list(b),[L((190,180),(200,520)),L((322,180),(312,520))],group='gold')
    a.add(circ(256,330,62),k); return a.mark(circ(256,316,22).union(Polygon([(246,316),(266,316),(280,372),(232,372)])))
def chains(hell=True):
    i=Icon(focus=(190,140)); c=(('cream','steel','slate'),('ice','slate','storm')); k=[('steel','slate'),('ice','storm')]
    i.put(chain([(20,20),(256,256),(492,492)],170,('steel','slate','cream')),256,256,520); i.put(chain([(492,20),(256,256),(20,492)],170,('ice','rock','cream')),256,256,520)
    if hell: i.put(lock(),256,262,250); 
    else: i.add(circ(256,256,92).difference(circ(256,256,46)),['straw','gold','amber','brown'],rays(256,256,[20,110,200,290]),group='gold')
    if hell: i.behind(circ(256,256,236).intersection(unary_union([Polygon([(256,256),(256+500*math.cos(math.radians(a-34)),256+500*math.sin(math.radians(a-34))),(256+500*math.cos(math.radians(a+34)),256+500*math.sin(math.radians(a+34)))]) for a in(0,180)]).difference(circ(256,256,100))).buffer(0),['flame','ruby','wine'],rays(256,256,[-12,12,168,192]),group='ruby')
    return i
def devil():
    i=Icon(focus=(180,170))
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        p=[(196,150),(90,150),(36,70),(84,-30)]; i.add(q(tube(p,[84,88,56,4])),['cream','straw','amber'] if not f else ['straw','amber','brown'],[q(l) for l in across(p,[.3,.52,.72],130,.12)],group='straw')
        i.add(q(S([(150,210,1),(20,170,1),(60,280),(140,320,1)])),['rose','ruby'] if not f else ['ruby','wine'],[q(L((40,190),(170,280)))],group='ruby')
        i.add(q(S([(256,110,1),(196,120),(140,180),(120,270),(140,350),(190,440),(256,500,1)])),['rose','ruby','ruby','wine'] if not f else ['ruby','ruby','wine','wine'],[q(line((130,300),(200,330),(270,290))),q(line((196,100),(210,190),(270,230))),q(line((190,460),(200,380),(200,330)))],group='ruby')
        i.add(q(S([(248,240,1),(196,196),(130,176,1),(150,220),(240,276,1)])),'wine' if f else 'ruby',group='wine')
        i.add(q(S([(236,268,1),(190,232),(146,226,1),(160,268),(200,284)])),'gold',group='gold'); i.mark(q(tube([(200,236),(196,276)],[9,12])))
    i.add(S([(256,230),(284,320),(256,348),(228,320)]),['copper'],group='ruby')
    i.add(S([(156,344,1),(210,372),(256,378),(302,372),(356,344,1),(330,410),(256,440),(182,410)]),'night')
    for x,w,h in((196,15,46),(230,11,24),(282,11,24),(316,15,46)): i.add(Polygon([(x-w,366),(x,366+h),(x+w,366)]).buffer(2),'cream',group='cream')
    i.add(S([(226,436,1),(286,436,1),(276,500),(290,560,1),(240,520)]),'indigo'); return i
def crystaleye():
    i=Icon(focus=(230,220)); a=eye(lid=('straw','gold','amber','brown'),white='cream',pupil=None); raw(i,a); c=(256,256); h=lambda r,k,o=0:(256+r*math.cos(math.radians(60*k+o)),256+r*math.sin(math.radians(60*k+o)))
    for k,col in enumerate(('azure','cobalt','azure','sky','ice','aqua')): i.add(Polygon([h(122,k),h(122,k+1),h(62,k+1),h(62,k)]),col,group='sky')
    i.add(Polygon([h(62,k) for k in range(6)]),['cream','ice'],[L(h(80,1),h(80,4))],group='ice')
    for a_,r in((-90,250),(-62,262),(-118,262),(90,250),(62,262),(118,262)):
        t=math.radians(a_); b=(256+185*math.cos(t),256+185*math.sin(t)); g=tilt(Polygon([(b[0],b[1]-24),(b[0]+(r-170),b[1]),(b[0],b[1]+24)]),a_,b); i.behind(g,'gold' if a_<0 else 'amber',group='gold')
    return i
def spearblast():
    a=Part(); p=[(256,190),(250,360),(256,560)]; a.add(tube(p,[40,46,8]),['lilac','violet','violet','purple'],across(p,[.25,.5,.75],100,.14),group='violet')
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        a.add(q(P("M256 -30C190 50 172 110 206 196L256 216Z")),['cream','lime'] if not f else ['leaf','emerald'],[q(bow((150,100),(262,120)))],group='lime'); a.add(q(S([(256,190,1),(150,180),(110,90,1),(120,210),(180,250),(256,250,1)])),['pink','magenta'][f],group='magenta')
    p=[(256,250),(330,330),(180,420),(300,520),(210,600)]; a.add(tube(p,[10,34,36,28,3]),['mint','lime','leaf','emerald'],across(p,[.3,.5,.72],90),group='leaf')
    i=Icon(focus=(360,130)); i.put(a,250,262,640,45); tl(i,120,150,110,('cream','lime')); tl(i,390,390,90,('cream','lime')); return i
def twominds():
    i=Icon(focus=(256,150)); A=profile(skin=('peach','peach','tan'),mind='violet',cloth='magenta'); B=profile(skin=('bronze','bronze','cocoa'),mind='aqua',cloth='teal')
    p=[(70,190),(120,60),(256,8),(392,60),(442,190)]; i.add(tube(p,[70,64,60,64,70]),['straw','gold','amber','gold'],across(p,[.22,.4,.6,.78],120),group='gold')
    i.put(A,112,310,390); i.put(B,400,310,390,flip=True,col={'purple':'teal'}); i.put(eye(iris=('lime','leaf'),lid=('gold','amber')),256,60,230); return i
def elemental():
    """a creature of the four elements"""
    i=Icon(focus=(256,150))
    for k,(y,w,cs) in enumerate(((470,90,('azure','cobalt')),(410,170,('aqua','azure','cobalt')),(340,240,('ice','aqua','sky')))): i.add(S([(256-w/2,y-20),(256,y-44),(256+w/2,y-34),(256+w/2-16,y+22),(256+20,y+44),(256-w/2+20,y+30)]),list(cs),[bow((256-w,y+10),(256+w,y-20),-.1),L((270,y-60),(250,y+60))],group='sky')
    i.add(S([(120,250),(140,190),(256,170),(372,190),(392,250),(340,320),(256,346),(172,320)]),['tan','copper','bronze','leather','umber'],[line((100,250),(200,240),(256,280),(320,240),(420,250)),L((256,150),(256,280)),L((256,280),(250,360))],group='copper')
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        p=[(150,220),(60,250),(50,350)]; i.add(q(tube(p,[96,80,70])),['leaf','emerald'] if not f else ['emerald','moss'],[q(l) for l in across(p,[.5],140)],group='leaf'); i.add(q(S([(6,340),(50,320),(104,340),(116,400),(76,440),(20,430),(-4,390)])),['tan','leather'] if not f else ['copper','umber'],[q(L((50,300),(56,460)))],group='copper')
    i.put(flame(),256,120,300); 
    for x in(222,290): i.add(circ(x,186,17,20),'cream'); i.mark(circ(x,188,8))
    return i
def pickpocket():
    i=Icon(focus=(230,330)); i.put(sack(cloth=('copper','leather','wood','brown'),rope='amber'),256,350,330)
    H=hand(skin=('peach','peach','tan'),cuff=None); i.put(H,262,190,350,178); i.add(S([(160,-40,1),(352,-40,1),(372,60,1),(256,84),(146,60,1)]),['violet','purple'],[L((256,-60),(256,100))],group='violet'); i.add(tube([(140,66),(256,92),(376,66)],34),'gold')
    for x,y,r in((74,450,46),(438,452,46),(420,360,30)): i.add(circ(x,y,r),['straw','gold'],[bow((x-60,y+10),(x+60,y-10))] if r>40 else (),group='gold')
    return i
def bloodsword():
    a=Part(); a.put(sword(blade=('cream','ice','steel','rose','ruby'),grip='wine'),256,280,560)
    i=Icon(focus=(330,130)); i.put(a,250,250,610,44)
    T=[(170,392,410),(236,330,480),(302,262,400),(368,196,330)]
    G=[tube([(x,y-10),(x+4,(y+z)/2),(x,z)],[44,26,40]) for x,y,z in T]+[tube([(150,410),(290,290),(420,150)],[30,44,14])]; i.add(unary_union(G).buffer(10).buffer(-10),['rose','ruby','ruby','wine'],[L((200,300),(300,400)),L((270,240),(370,330)),L((130,350),(230,440))],group='ruby')
    for x,y,s_ in((310,470,84),(400,420,96)): i.put(drop(('cream','rose','ruby','wine')),x,y,s_,cuts=False)
    return i
def raven(b=('sky','azure','cobalt','indigo'),w=('lilac','violet','purple','cobalt','indigo'),bk=('straw','amber'),v='lilac'):
    i=Icon(focus=(280,90)); p=[(-10,440),(200,452),(420,430),(520,440)]; i.add(tube(p,[40,54,50,26]),['wood','brown','leather','umber'],across(p,[.24,.5,.76],90),group='wood')
    for x in(236,300): i.add(tube([(x-14,380),(x,440)],[30,24]),'gold'); i.add(tube([(x-20,440),(x+26,446)],[26,20]),'gold')
    i.add(S([(256,60),(320,30),(382,70),(384,140),(350,190),(372,270),(330,360),(250,404),(170,390),(120,300),(190,170)]),list(b),[line((230,150),(310,170),(400,150)),line((250,250),(310,280),(390,260)),line((310,170),(290,260),(300,420))],group=b[1])
    for k,(x,y,q) in enumerate(((20,480,300),(66,500,320),(116,494,350),(166,470,370))): z=[(236,190),(130+k*24,300),(x,y)]; i.add(tube(z,[90,84,14]),[w[min(4,k+1)],w[min(4,k+2)]],across(z,[.6],130),group=w[1])
    i.add(S([(270,170),(320,210),(300,310),(230,350),(160,320),(150,250),(200,190)]),[w[0],w[1],w[2]],[line((290,150),(240,250),(220,370)),line((140,250),(240,250),(330,250))],group=w[1])
    i.add(S([(370,64,1),(440,60),(506,112,1),(430,112),(384,116,1)]),bk[0],group='gold'); i.add(S([(382,122,1),(430,128),(474,160,1),(420,156),(376,146,1)]),bk[1],group='gold'); i.add(circ(334,88,22),'gold'); i.mark(circ(338,88,11))
    for r in(60,104): i.add(tube([(470+r*math.cos(t)*.9-10,196+r*math.sin(t)) for t in(-.3,.35,1.0)],[8,24,8]),v,group='lilac')
    return i
def gravestones():
    i=Icon(focus=(330,120)); 
    def st(x,y,w,h,r,c):
        T=lambda g:AF.rotate(g,r,origin=(x,y)); i.add(T(S([(x-w/2,y,1),(x-w/2,y-h*.6),(x-w*.36,y-h*.9),(x,y-h),(x+w*.36,y-h*.9),(x+w/2,y-h*.6),(x+w/2,y,1)])),c,[T(line((x-w,y-h*.3),(x,y-h*.34),(x+w,y-h*.26))),T(L((x-w*.1,y-h*.33),(x-w*.16,y+10))),T(line((x-w*.05,y-h*1.1),(x+w*.02,y-h*.8),(x-w,y-h*.62)))],group='stone')
        X=T(unary_union([box(x-w*.09,y-h*.84,x+w*.09,y-h*.4),box(x-w*.25,y-h*.74,x+w*.25,y-h*.6)])); i.add(X,'gold' if w>180 else 'storm')
    st(118,450,170,260,-9,['fog','stone','rock','rock']); st(230,480,230,370,5,['cream','fog','stone','rock','rock'])
    p=[(420,470),(480,380),(360,290),(440,180),(400,30)]; i.add(tube(p,[80,96,84,90,8]),['cream','mint','aqua','teal','teal'],across(p,[.2,.4,.6,.8],160,.12),group='aqua')
    i.add(circ(400,170,56,62),'cream',group='aqua')
    for x,y,a,b in((380,164,12,17),(420,164,12,17),(400,202,10,15)): i.mark(circ(x,y,a,b))
    i.add(S([(-6,512,1),(20,440),(110,424),(200,452),(300,440),(400,456),(490,436),(520,512,1)]),['lime','leaf','emerald','moss'],[line((130,410),(120,530)),line((256,430),(262,530)),line((390,430),(396,530))],group='emerald'); return i
def witch():
    """old witch, her eyes burn with sight"""
    i=Icon('witch-face',focus=(200,250))
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(S([(150,190,1),(90,270),(40,400,1),(84,390),(70,470,1),(126,430),(150,480,1),(200,380,1),(200,200,1)])),['cream','fog','steel'] if not m else ['fog','steel','slate'],[f(line((130,180),(120,320),(76,430))),f(line((168,180),(160,320),(128,470)))],group='fog')
    i.add(S([(150,190,1),(362,190,1),(380,290),(340,400),(290,480),(256,510,1),(222,480),(172,400),(132,290)]),['lime','leaf','leaf','emerald'],[line((256,180),(256,250)),line((120,350),(190,360),(214,400)),line((392,350),(322,360),(298,400))],group='leaf')
    i.add(S([(232,250),(256,236),(282,250),(296,320),(318,360),(284,376),(262,418,1),(238,374),(214,352),(226,310)]),['lime','leaf'],[bow((190,350),(340,350),.1)],group='lime')
    for x,s in((192,1),(320,-1)):
        i.add(S([(x-44*s,268,1),(x-6*s,246),(x+40*s,284,1),(x,306)]),'straw',group='gold'); i.mark(circ(x+3*s,277,11,14))
    i.mark(tube([(204,424),(254,452),(316,418)],[8,15,8]))
    i.mark(circ(334,356,9))
    i.add(S([(130,190,1),(180,90),(250,10),(350,-40),(420,10,1),(350,20),(326,60),(382,190,1)]),['lilac','violet','violet','purple','indigo'],[line((150,120),(260,90),(350,100)),line((230,20),(290,40),(340,40))],group='violet')
    i.add(S([(140,130),(256,150),(368,130),(384,196),(256,216),(126,196)]),['gold','amber'],[L((200,110),(196,230)),L((312,110),(316,230))],group='gold')
    i.add(S([(10,210,1),(120,172),(256,196),(392,172),(502,210,1),(400,246),(256,256),(112,246)]),['lilac','violet','purple'],[L((130,150),(120,270)),L((256,170),(256,270)),L((382,150),(392,270))],group='violet'); return i
def eviltome():
    i=Icon(focus=(250,230)); a=tome(cover=('lilac','violet','violet','purple'),metal='gold'); raw(i,a)
    for f in(0,1):
        q=lambda g:AF.rotate(AF.translate(mirror(g) if f else g,10,0),-5,origin=(256,230)); i.add(q(S([(244,196,1),(200,160),(136,120,1),(140,180),(186,212)])),['lime','leaf'][f],group='lime'); i.mark(q(tube([(196,164),(196,206)],[8,14])))
    M=AF.rotate(AF.translate(S([(120,238,1),(180,262),(256,272),(332,262),(392,238,1),(380,300),(340,350),(256,374),(172,350),(132,300)]),10,0),-5,origin=(256,230)); i.add(M,'night')
    for x,w,h in((160,20,58),(206,20,42),(256,20,38),(306,20,42),(352,20,58)): i.add(AF.rotate(AF.translate(Polygon([(x-w,250),(x+w,250),(x,258+h)]),10,0),-5,origin=(256,230)).intersection(M),'cream',group='cream')
    for x,w,h in((206,17,40),(256,17,46),(306,17,40)): i.add(AF.rotate(AF.translate(Polygon([(x-w,368),(x+w,368),(x,366-h)]),36 if x<300 else -16,0),-5,origin=(256,230)).intersection(M),'cream',group='cream')
    i.add(tube([(300,440),(330,480),(310,540)],[46,40,4]),'ruby'); return i
def master():
    i=Icon(focus=(256,110))
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        i.add(q(S([(256,512,1),(60,512,1),(30,330),(-10,150,1),(90,230),(170,300),(230,420)])),['magenta','violet','purple'] if not f else ['violet','purple','purple'],[q(line((80,520),(90,360),(20,190))),q(line((170,520),(150,380),(90,230)))],group='violet')
        i.add(q(tube([(-10,150),(90,240),(170,312),(236,430)],[8,26,28,24])),['straw','gold','amber'],[q(l) for l in across([(-10,150),(90,240),(170,312),(236,430)],[.4,.7],70)],group='gold')
        i.add(q(S([(256,0,1),(190,40),(130,140),(110,260),(140,360),(200,430),(256,450,1)])),['lilac','violet','violet','purple'] if not f else ['violet','violet','purple','indigo'],[q(line((100,220),(180,210),(256,120))),q(line((110,310),(190,310)))],group='violet')
    i.add(S([(256,130),(326,200),(340,290),(306,380),(256,424),(206,380),(172,290),(186,200)]),['night','navy'],[bow((160,330),(350,330),.08)],group='night')
    for f in(0,1): q=lambda g:mirror(g) if f else g; i.add(q(S([(244,296,1),(210,262),(178,252,1),(188,290),(220,306)])),'lime',group='lime')
    i.add(S([(172,186,1),(256,150),(340,186,1),(330,222,1),(256,196),(182,222,1)]),['gold','amber'],[L((206,140),(210,240)),L((306,140),(302,240))],group='gold'); dia(i,256,150,90,140,('cream','lime','leaf','leaf','emerald'))
    i.add(circ(256,446,36),'gold',group='gold'); i.add(circ(256,446,17),'lime'); return i
def fiendhelm():
    i=Icon(focus=(190,130))
    for f in(0,1):
        q=lambda g:mirror(g) if f else g
        p=[(170,170),(60,190),(-10,90),(60,-40)]; i.add(q(tube(p,[90,100,66,4])),['cream','straw','straw','amber'] if not f else ['straw','gold','amber','brown'],[q(l) for l in across(p,[.28,.48,.68],150,.12)],group='straw')
        i.add(q(S([(256,20,1),(180,50),(130,130),(124,250,1),(256,250,1)])),['rose','ruby','ruby'] if not f else ['ruby','wine','wine'],[q(line((190,20),(180,130),(190,260))),q(line((100,160),(190,150),(270,160)))],group='ruby')
        i.add(q(S([(124,240,1),(256,240,1),(256,300,1),(120,310,1)])),'night'); i.add(q(S([(236,300,1),(200,262),(150,254,1),(156,292)])),['gold','amber'][f],group='gold')
        i.add(q(S([(118,300,1),(180,304),(232,330,1),(224,430),(196,520,1),(140,470),(112,390)])),['rose','ruby'] if not f else ['ruby','wine'],[q(line((100,390),(170,380),(240,390)))],group='ruby')
    i.add(S([(232,330,1),(280,330,1),(288,430),(256,480,1),(224,430)]),'night')
    i.add(S([(104,196,1),(256,212),(408,196,1),(410,246,1),(256,262),(102,246,1)]),['straw','gold','amber'],[L((180,180),(180,280)),L((332,180),(332,280))],group='gold'); i.add(S([(228,212,1),(284,212,1),(280,330),(256,400,1),(232,330)]),['cream','gold'],[L((200,290),(310,290))],group='gold'); i.add(S([(236,60,1),(256,0,1),(276,60,1),(280,212,1),(232,212,1)]),['gold','amber'],[L((200,130),(310,130))],group='gold'); return i
def hellfall():
    """a mouth of hell-fire, somebody tumbles into it"""
    i=Icon(focus=(256,256)); n=12; c=(256,256)
    for k in range(n):
        t=k*2*math.pi/n; q=[(256+r*math.cos(t+h),256+r*math.sin(t+h)) for r,h in((190,-.27),(270,-.12),(330,.22),(262,.2),(190,.27))]
        i.add(S([(*q[0],1),q[1],(*q[2],1),q[3],(*q[4],1)]),['amber','flame','ruby'][k%3],group='flame')
    i.add(circ(*c,212),['gold','amber','gold','flame'],rays(*c,range(10,370,30)),group='gold')
    i.add(circ(*c,166),['wine'],rays(*c,range(20,380,60)),group='wine')
    i.put(figure('fall',tunic=('ice','sky'),legs=('azure','cobalt'),skin=('peach','tan'),hair=('umber','brown'),belt='gold',boots='tan'),256,256,372,20,cuts=False); return i
def patron():
    i=Icon(focus=(256,250)); 
    for x0,p,w in((0,[(120,300),(60,380),(110,460),(30,500)],[70,60,44,8]),(0,[(190,350),(180,440),(230,510),(170,560)],[70,58,40,6]),(1,[(190,350),(180,440),(230,510),(170,560)],[70,58,40,6]),(1,[(120,300),(60,380),(110,460),(30,500)],[70,60,44,8])):
        g=tube(p,w); c=across(p,[.36,.62],110,.12); i.add(mirror(g) if x0 else g,['magenta','violet','purple'] if not x0 else ['violet','purple','indigo'],[mirror(l) if x0 else l for l in c],group='violet')
    for a,r,w in((-90,290,84),(-122,276,66),(-58,276,66),(-150,280,54),(-30,280,54)): x,y=kite(256,240,a,100,r,w,.42); i.add(x,'straw',group='gold'); i.add(y,'gold' if a<-60 else 'amber',group='gold')
    i.put(eye(iris=('lime','leaf','emerald'),lid=('lilac','violet','purple'),white='cream'),256,246,430); return i
def handshake():
    i=auto('shaking-hands',['peach','peach','tan'],['peach','tan'],focus=(230,200),part={0:['peach','peach','tan','tan'],1:['bronze','cocoa'],2:['rose','ruby','wine'],3:['aqua','teal','petrol'],4:'bronze',5:'bronze',6:'bronze',7:'cocoa',8:'cocoa'},panes=11)
    i.add(S([(76,150,1),(126,170,1),(74,310,1),(36,292,1)]),['straw','gold'],[L((40,220),(130,250))],group='gold'); i.add(S([(404,136,1),(450,120,1),(504,262,1),(466,290,1)]),['gold','amber'],[L((420,220),(500,190))],group='gold')
    i.put(spark(),256,86,180); return i
def pactblade():
    a=Part()
    for f in(0,1):
        q=lambda g:mirror(g) if f else g; c=('lilac','violet','purple') if not f else ('violet','purple','indigo'); J=(240,400)
        W=S([(240,360,1),(170,300),(120,200),(30,130,1),(-20,250),(-40,380,1),(10,360),(50,410,1),(100,390),(130,450,1),(180,430),(240,460,1)]); a.add(q(W),list(c),[q(LineString([(120,200),(50,410)])),q(LineString([(120,200),(130,450)])),q(LineString([(120,200),(-40,380)]))],group='violet')
        a.add(q(tube([(240,400),(170,300),(120,200),(30,130)],[40,34,26,5])),'pink' if not f else 'magenta',[],group='violet')
    a.put(sword(blade=('cream','ice','steel','sky','azure'),grip='magenta'),256,300,640); a.add(circ(256,440,40),'gold',group='gold'); a.add(circ(256,440,24),'lime'); a.mark(circ(256,440,7,19))
    i=Icon(focus=(340,130)); i.put(a,256,256,640,38); return i
ICONS={'mountain-climbing':climb,'slime':slippery,'clover':clover,'ninja-head':sneak,'crystal-wand':crystalwand,'dragon-spiral':presence,'scale-mail':scales,
 'scale-mail~dragon':lambda:scales(('straw','gold','flame','ruby','wine')),'dragon-head':dragonhead,'acid':acid,'lightning-trio':bolts3,'lightning-arc':stormorb,'acid-tube':acidvial,
 'flame':fire1,'poison-cloud':poisoncloud,'fire':breath,'snowflake-1':snow,'ice-spear':icespears,
 'spiky-wing':dragonwing,'fire-gem':firegem,'recycle':convert,'diamonds':diamonds,'fire-spell-cast':spellhand,'high-shot':farshot,'duration':extended,'expand':heighten,'fast-forward-button':quicken,'doubled':twin,
 'life-tap':refill,'magic-palm':palm,'daemon-skull':demonskull,'rolling-dices':dice,'beams-aura':agony,'hourglass':hourglass,
 'black-book':oldbook,'crossed-chains':chains,'crossed-chains~steel':lambda:chains(False),'devil-mask':devil,'crystal-eye':crystaleye,'thrown-spear':spearblast,'face-to-face':twominds,'minions':elemental,
 'robber-hand':pickpocket,'bloody-sword':bloodsword,'raven':raven,'raven~silver':lambda:raven(('cream','ice','steel','slate'),('cream','ice','steel','slate','storm'),v='ice'),'graveyard':gravestones,
 'witch-face':witch,'evil-book':eviltome,'warlock-hood':master,'horned-helm':fiendhelm,'flame-tunnel':hellfall,'warlock-eye':patron,'shaking-hands':handshake,'bat-blade':pactblade}
USE={'feature.draconic-resilience':'scale-mail~dragon','gear.chain-10-feet':'crossed-chains~steel','item.figurine-of-wondrous-power-silver-raven':'raven~silver'}
