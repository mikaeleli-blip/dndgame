"""batch 13: helms, horns, ioun stones, manuals, golems, necklaces, periapts, robes, spheres"""
from glass import *
from parts import *
# ===================================================== own helpers
def I(n='x',**k): return Icon(n,**k)
def sparks(i,*pts,cols=('cream','straw','gold','amber')):
    for x,y,r in pts: i.add(star(x,y,r,r*.3),[cols[0],cols[min(2,len(cols)-1)]] if r>45 else cols[0],rays(x,y,[-90,90]) if r>45 else (),group='gold')
    return i
def ell(x,y,a,b,r=0): return AF.rotate(circ(x,y,a,b),r,origin=(x,y))
def orbit(x,y,a,b,w,r=0):
    return ell(x,y,a,b,r).difference(ell(x,y,a-w,b-w*.72,r))
def swirl(x,y,r0,r1,t0,turn,w,n=5):
    p=[(x+(r0+(r1-r0)*k/n)*math.cos(math.radians(t0+turn*k/n)),y+(r0+(r1-r0)*k/n)*math.sin(math.radians(t0+turn*k/n))) for k in range(n+1)]
    return p,tube(p,w)
# ===================================================== helms, horns, shoes
def jewel_crown():
    """golden helm studded with gems, fire for a crest"""
    i=I(focus=(210,130))
    i.put(comet(('amber','flame','ruby','ruby','wine'),('gold','amber','flame'),('straw','gold','amber')),300,150,420,20)
    i.put(helmet(('cream','straw','gold','amber'),None,'ruby'),260,300,410)
    for x,y,s_,c in((262,176,128,('cream','ice','sky','azure','cobalt','navy')),(152,218,84,('cream','pink','rose','ruby','ruby','wine')),(378,200,84,('cream','pink','rose','ruby','ruby','wine')),(160,400,72,('cream','mint','lime','leaf','emerald','moss'))): i.put(gem(c),x,y,s_,cuts=False)
    return i
def elf_helmet():
    i=auto('elf-helmet',['cream','ice','steel','slate'],['cream','straw','gold','amber'],focus=(200,100),part={3:['mint','leaf']},hole={0:'cream'},panes=12)
    i.behind(S([(170,190),(345,190),(345,330),(300,400),(256,430),(212,400),(170,330)]),['night'],group='night'); return i
def light_helm():
    i=I(focus=(256,150))
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        for r,c in((262,'violet'),(200,'pink')):
            i.add(f(circ(256,250,r).difference(circ(256,250,r-28)).intersection(Polygon([(256,250),(-240,30),(-240,470)]))),c,group='pink')
    i.add(S([(256,14,1),(330,60),(384,160),(394,300),(380,420),(320,500,1),(192,500,1),(132,420),(118,300),(128,160),(182,60)]),['fog','ice','steel','steel','slate','storm'],[L((256,0),(256,220)),bow((90,400),(200,350),.05),bow((422,400),(312,350),-.05)],group='steel')
    i.add(S([(146,250,1),(256,236),(366,250,1),(352,330),(300,366),(286,512,1),(226,512,1),(212,366),(160,330)]),'night')
    i.add(S([(116,196,1),(256,166),(396,196,1),(398,250,1),(256,224),(114,250,1)]),['gold','straw','gold','amber'],[L((206,150),(204,250)),L((306,150),(308,250))],group='gold')
    i.add(S([(238,214,1),(274,214,1),(284,360),(256,390,1),(228,360)]),'gold',group='gold')
    for m in(0,1): g=S([(158,298,1),(188,272),(222,304,1),(188,322)]); i.add(mirror(g) if m else g,'pink')
    i.add(circ(256,112,46),['cream','pink','magenta'],[bow((200,130),(310,100)),L((256,112),(274,180))],group='pink'); return i
def visored_helm():
    i=I(focus=(170,130)); G=S([(70,190),(130,70),(256,30),(370,70),(420,190),(414,330),(330,440),(236,500,1),(140,440),(66,330)])
    V=lambda c:i.add(c,['cream','ice','steel','steel','slate'],[line((250,10),(240,120),(240,210)),line((40,130),(140,110),(240,120),(330,130)),bow((40,330),(320,350),.05),L((236,250),(236,520))],group='steel')
    cutline=S([(0,0,1),(330,0,1),(290,90,1),(350,170,1),(282,250,1),(340,330,1),(262,400,1),(290,512,1),(0,512,1)],2)
    V(G.intersection(cutline))
    i.add(S([(50,196,1),(150,176),(240,214,1),(330,186,1),(350,170,1),(286,250,1),(240,286,1),(140,260),(56,278,1)]).intersection(cutline),'gold',group='gold')
    i.add(S([(86,214,1),(150,204),(224,238,1),(220,262,1),(150,244),(88,254,1)]),'night')
    for x,y in((116,350),(164,366),(116,398),(168,414)): i.mark(circ(x,y,11))
    F=[([(352,50),(420,60),(390,130),(340,110)],'ice'),([(400,140),(470,150),(440,222),(384,200)],'lilac'),([(318,180),(376,226),(340,290),(306,250)],'sky'),([(408,240),(462,262),(420,326),(380,290)],'violet'),([(356,310),(396,336),(360,394),(320,366)],'lilac'),([(424,350),(470,370),(430,420),(400,390)],'purple'),([(310,414),(356,424),(330,480),(296,458)],'violet'),([(440,60),(488,40),(486,100),(452,110)],'violet')]
    for p,c in F: i.add(Polygon(p),c,group='violet')
    return sparks(i,(486,300,30),(398,460,34))
def horn_body(metal,band,mouth,i,bands=(.2,.5,.78)):
    """big curved horn, bell at the upper right, mouthpiece lower left"""
    p=[(40,300),(80,410),(190,450),(300,380),(370,240)]; w=[30,60,104,150,204]
    i.add(tube(p,w),list(metal),across(p,[.1,.34,.64,.9],260,.06),group=metal[1])
    l=LineString(curve(p))
    for t in bands:
        a,b=l.interpolate(t-.028,True),l.interpolate(t+.028,True); q=t*4; k=int(q); ww=w[k]+(w[k+1]-w[k])*(q-k)+22; dx,dy=b.x-a.x,b.y-a.y; d=math.hypot(dx,dy); nx,ny=-dy/d*ww/2,dx/d*ww/2
        i.add(Polygon([(a.x+nx,a.y+ny),(b.x+nx*1.05,b.y+ny*1.05),(b.x-nx*1.05,b.y-ny*1.05),(a.x-nx,a.y-ny)]),band[0],group=band[0])
    i.add(ell(40,290,34,22,-10),band[0],group=band[0]); i.add(ell(384,190,124,62,24),list(band),rays(384,190,[24,80,150,204,260,330]),group=band[0]); i.add(ell(384,188,90,38,24),mouth); return i
def bugle_blast():
    """thunder rolls out of the bell"""
    i=I(focus=(250,260)); c=(200,290)
    for r,w,cs in((372,42,('violet','purple','violet')),(294,38,('lilac','violet','lilac')),(220,34,('cream','ice','cream'))):
        i.add(circ(*c,r).difference(circ(*c,r-w)).intersection(Polygon([c,(c[0]+120,c[1]-700),(c[0]+700,c[1]-120),(c[0]+700,c[1]+60)])),list(cs),rays(*c,[-52,-26]),group=cs[1])
    p=[(30,190),(20,320),(70,430),(180,430),(240,310)]; w=[34,60,90,130,176]
    i.add(tube(p,w),['straw','gold','copper','leather'],across(p,[.3,.52,.74],240,.06),group='copper')
    i.add(ell(30,180,36,24),'gold'); i.add(ell(258,258,112,60,24),['straw','gold','amber'],rays(258,258,[24,95,150,204,275,330]),group='gold'); i.add(ell(260,254,78,34,24),'cream')
    for a,b in(((330,130),(420,20)),((400,300),(505,330))): pass
    return i
HORN={'brass':(('cream','straw','gold','amber'),('ruby','wine')),'silver':(('cream','ice','steel','slate'),('sky','azure')),'bronze':(('peach','copper','leather','brown'),('aqua','teal')),'iron':(('fog','slate','rock','storm'),('gold','amber'))}
def valhalla(k='brass',extra=1):
    m,b=HORN[k]; i=I(focus=(180,150)); i=horn_body(m,b,'cream',i)
    for x,y,r in((130,190,72),(236,90,46),(60,70,34)): i.add(star(x,y,r,r*.3),'cream',group='gold')
    return i
SHOE=lambda:P("M120 500C40 400 20 300 30 220C44 90 140 14 256 14C372 14 468 90 482 220C492 300 472 400 392 500L300 470C370 390 388 310 380 240C372 160 320 116 256 116C192 116 140 160 132 240C124 310 142 390 212 470Z")
def shoe_part(cols,nail='night'):
    a=Part(); a.add(SHOE(),list(cols),rays(256,250,[-150,-115,-78,-45,-10,25,155,190]),group=cols[1])
    a.add(S([(104,452,1),(196,452,1),(232,476,1),(212,512,1),(116,512,1)]),cols[0],group=cols[1]); a.add(mirror(S([(104,452,1),(196,452,1),(232,476,1),(212,512,1),(116,512,1)])),cols[-1],group=cols[1])
    for t in(-168,-140,-112,-68,-40,-12): a.mark(circ(256+176*math.cos(math.radians(t)),250+180*math.sin(math.radians(t)),13),'#241560')
    for x in(92,420): a.mark(circ(x,350,13),'#241560')
    return a
def winged_shoe():
    i=I(focus=(230,130)); i.put(wing(('cream','ice','aqua','sky')),190,190,430,-6); i.put(shoe_part(('cream','straw','gold','gold','amber')),400,290,370,12); return i
def horseshoe():
    i=I(focus=(330,120))
    for p,w in(([(300,90),(150,40),(0,90)],[90,64,4]),([(190,190),(100,190),(20,226)],[84,50,4]),([(190,330),(100,330),(20,300)],[84,50,4]),([(300,420),(150,476),(0,430)],[90,64,4])): i.add(tube(p,w),['straw','amber','flame','ruby'],across(p,[.4,.7],140),group='flame')
    i.put(shoe_part(('cream','ice','steel','steel','slate')),330,256,400,82); return i
def stone_tower():
    i=I(focus=(150,120))
    i.add(tube([(256,0),(256,110)],12),'gold'); i.add(S([(262,6,1),(320,20),(390,6,1),(366,44,1),(392,84,1),(320,72),(262,84,1)]),['ruby','wine'],[L((324,0),(324,100))],group='ruby')
    i.add(Polygon([(128,190),(384,190),(420,500),(92,500)]),['ice','steel','slate','steel','slate','storm'],[L((90,290),(420,290)),L((80,392),(430,392)),L((210,180),(206,292)),L((320,290),(326,392)),L((180,290),(176,392))],group='steel')
    M=Polygon([(84,100),(146,100),(146,140),(184,140),(184,100),(228,100),(228,140),(284,140),(284,100),(328,100),(328,140),(366,140),(366,100),(428,100),(428,190),(396,232),(116,232),(84,190)])
    i.add(M,['cream','steel','slate'],[L((60,186),(450,186)),L((206,90),(206,190)),L((306,90),(306,190))],group='steel')
    i.add(S([(196,512,1),(196,430),(256,376),(316,430),(316,512,1)]),['straw','gold','amber'],[L((256,360),(256,520)),L((180,446),(330,446))],group='gold')
    for x in(196,316): i.add(S([(x-20,346,1),(x-20,290),(x,264,1),(x+20,290),(x+20,346,1)]),'gold')
    i.add(S([(20,512,1),(60,470),(120,462),(180,512,1)]),'leaf'); i.add(S([(332,512,1),(392,462),(452,470),(492,512,1)]),'emerald'); return i
# ===================================================== ioun stones
def ioun(i,x,y,size,cols,rot=0,rim=('gold','amber')):
    """the floating stone with its golden orbit"""
    a=size*.62; o=orbit(x,y,a,a*.36,size*.1,-20); back=o.intersection(AF.rotate(box(x-900,y-900,x+900,y),-20,origin=(x,y))); front=o.difference(back)
    i.add(back,rim[1],group='gold'); return i,front
def orb_direction():
    """pale lavender stone drinks spells"""
    i=I(focus=(240,230)); 
    for k,(t,cs) in enumerate(((-60,('sky','azure')),(30,('pink','magenta')),(120,('straw','amber')),(210,('lime','emerald')))):
        p,g=swirl(256,256,120,262,t,-80,[60,52,40,28,14,4]); i.add(g,[cs[0],cs[1]],across(p,[.45],120),group=cs[1])
    i.add(ell(256,256,112,148,25),['cream','lilac','lilac','violet','violet','purple'],rays(236,226,[-70,0,60,120,190,240]),group='lilac'); i.add(S([(190,230),(206,180),(240,150),(262,160),(232,200),(222,250),(200,256)]),'cream',group='lilac'); return i
def extraction_orb():
    """lavender and green marbled stone drags whole spells in"""
    i=I(focus=(220,200))
    for t,cs in((-20,('straw','amber','flame','ruby')),(160,('cream','aqua','sky','azure'))):
        p,g=swirl(256,256,130,268,t,-130,[110,96,78,54,28,4]); i.add(g,list(cs),across(p,[.22,.45,.7],170),group=cs[1])
    c=(256,256); i.add(ell(*c,170,140,-35),'lilac',[line((60,230),(170,220),(240,280),(330,240),(460,250)),line((100,130),(200,160),(290,170),(420,110)),line((100,370),(200,320),(300,350),(420,330))],group='violet')
    for xy,col in(((260,130),'lilac'),((330,110),'lime'),((180,190),'mint'),((320,210),'mint'),((190,270),'violet'),((330,290),'violet'),((250,310),'violet'),((230,370),'emerald'),((200,360),'emerald')): i.paint_at(xy,col)
    i.add(S([(150,236),(176,190),(220,156),(234,180),(196,212),(176,250)]),'cream',group='violet'); return i
def crown_():
    i=I(focus=(220,110)); i.put(crown(('straw','gold','amber'),('ruby','azure','ruby')),256,370,420)
    i.add(circ(256,110,104),'rose',[line((130,80),(220,90),(280,50),(300,-10)),line((130,170),(240,130),(380,120)),line((210,240),(270,150),(380,180))],group='pink')
    for xy,col in(((210,40),'pink'),((310,80),'leaf'),((180,110),'mint'),((210,170),'magenta'),((290,200),'emerald'),((330,140),'rose')): i.paint_at(xy,col)
    i.add(circ(216,74,22),'cream',group='pink'); return sparks(i,(80,90,56),(436,90,56))
def ringed_planet():
    """vibrant purple prism that stores spells, with its ring"""
    i=I(focus=(200,150)); o=orbit(256,262,250,92,46,-20); half=AF.rotate(box(-900,-900,1400,262),-20,origin=(256,262))
    i.add(o.intersection(half),['amber','brown'],rays(256,262,[-60,-130]),group='gold')
    v=[(256,14),(360,120),(360,380),(256,500),(152,380),(152,120)]; U=(256,190); D_=(256,440)
    for q,c in(([v[0],v[5],U],'cream'),([v[0],U,v[1]],'lilac'),([v[5],U,D_,v[4]],'lilac'),([U,v[1],v[2],D_],'violet'),([v[4],D_,v[3]],'violet'),([D_,v[2],v[3]],'purple')): i.add(Polygon(q),c,group='violet')
    i.add(o.difference(half),['straw','gold','amber'],rays(256,262,[10,50,90,130]),group='gold')
    for x,y,c in((92,330,'ruby'),(216,344,'sky'),(400,236,'lime')): i.add(circ(x,y,25),c)
    return sparks(i,(80,90,48),(440,430,48))
def bread():
    i=I(focus=(160,220))
    i.add(S([(30,400),(60,270),(190,196),(350,200),(470,280),(486,400),(420,470),(256,482),(90,470)]),['straw','copper','wood','leather','brown'],[line((20,410),(256,436),(500,410)),line((120,200),(150,330),(140,430)),line((390,190),(380,320),(390,430))],group='wood')
    for x,r in((170,18),(262,14),(354,10)): i.add(ell(x,310,24,76,r),'cream' if x<300 else 'straw',group='straw')
    i.put(shard(('cream','ice','aqua','sky','azure')),256,84,300,76); return i
def acrobatic():
    """a tumbler flies through the hoop"""
    i=I(focus=(330,130)); H=ell(270,256,170,240,8); R=H.difference(ell(270,256,124,194,8)); left=box(-100,-100,262,700)
    i.add(R,['straw','gold','amber','gold','amber'],rays(270,256,[-120,-60,-90,-25,20,55,90,125,160,200]),group='gold')
    pose=[(392,150),(352,192),(238,262),(424,250),(490,200),(400,90),(476,50),(300,360),(210,410),(150,300),(20,350)]
    i.put(figure(pose,tunic=('leaf','emerald','moss'),legs=('violet','purple'),skin=('tan','bronze'),hair=('umber','cocoa'),boots='ruby',belt='gold'),256,236,500)
    i.add(R.intersection(Polygon([(300,-20),(420,-20),(420,120),(330,90)])),'straw',group='gold') if 0 else None
    return i
# ===================================================== balls, flasks, lanterns, manuals
def paste(i,src,x,y,size):
    """panes of another icon (auto) scaled into this one"""
    x0,y0,x1,y1=src.bounds(); k=size/max(x1-x0,y1-y0); T=lambda g:AF.translate(AF.scale(AF.translate(g,-(x0+x1)/2,-(y0+y1)/2),k,k,origin=(0,0)),x,y)
    ps=[(T(p),c,g) for p,c,g in src.p]; U=unary_union([p.buffer(.4) for p,_,_ in ps]); i.p=[(q,c,g) for p,c,g in i.p for q in polys(p.difference(U)) if q.area>150]+ps; i.marks+=[(T(p),c) for p,c in src.marks]; return i
def openbook(i,cover=('ruby','wine'),y=0):
    """the manual itself, open in front of what it teaches"""
    for m in(0,1):
        f=mirror if m else (lambda g:g); D=lambda g:f(move(g,0,y))
        i.add(D(S([(256,404,1),(130,366),(10,392,1),(10,504,1),(130,484),(256,512,1)])),cover[m],group=cover[0])
        i.add(D(S([(256,376,1),(140,330),(36,350,1),(36,466,1),(140,448),(256,486,1)])),['cream','paper','straw'],[D(line((10,410),(140,390),(262,432)))],group='cream')
    return i
def caged_ball():
    i=I(focus=(170,130)); c=(256,256)
    for p in([(400,120),(480,80),(490,10),(420,14)],[(110,400),(30,430),(24,500),(96,496)]): i.add(tube(p,[46,42,36,26]),['straw','amber','copper'],across(p,[.35,.66],90),group='amber')
    i.add(circ(*c,206),['ice','steel','slate','slate','storm','storm'],rays(190,170,[-60,20,75,130,200]),group='slate')
    B=circ(*c,206)
    for cc,r,cs in(((470,20),330,('straw','amber','copper','leather')),((40,20),340,('gold','amber','leather')),((256,620),370,('gold','copper','brown'))):
        g=circ(*cc,r+23).difference(circ(*cc,r-23)).intersection(B.buffer(12)); a=math.degrees(math.atan2(256-cc[1],256-cc[0])); i.add(g,list(cs),rays(*cc,[a-20,a,a+20]),group='amber')
        for t in(-27,-10,10,27): x,y=cc[0]+r*math.cos(math.radians(a+t)),cc[1]+r*math.sin(math.radians(a+t)); i.mark(circ(x,y,8))
    return i
def glassblower():
    """molten bulb on the blowpipe"""
    i=I(focus=(170,340)); p=[(500,14),(270,240)]; i.add(tube(p,[34,34]),['cream','steel','slate','steel'],across(p,[.3,.5,.7],80),group='steel'); q=[(470,44),(400,113)]; i.add(tube(q,[50,50]),['wood','brown'],across(q,[.5],80),group='wood')
    B=unary_union([circ(170,342,150),S([(300,180,1),(336,216,1),(290,290),(240,300),(216,260),(226,226)])]).buffer(20).buffer(-20)
    i.add(B,['amber','flame','flame','ruby'],rays(150,360,[-100,-70,-20,10,60,120,180,220]),group='flame'); i.add(grow(circ(170,342,96),1),['straw','gold','gold','amber'],rays(150,360,[-60,40,150]),group='gold'); i.add(ell(150,366,44,50),'cream',group='gold')
    i.add(S([(56,320),(74,264),(120,232),(130,254),(96,286),(82,330)]),'cream',group='flame'); return sparks(i,(380,330,46),(330,440,40),(120,90,40),cols=('straw','amber','flame'))
def iron_flask():
    """spirit boils out of the open iron flask"""
    i=I(focus=(300,90)); p=[(196,344),(188,290),(250,250),(350,250),(430,190),(400,110)]
    i.add(tube(p,[70,74,92,110,130,120]),['lilac','violet','purple','purple'],across(p,[.3,.5,.66],150),group='violet')
    for q in([(230,196),(140,206),(90,150),(110,90)],[(400,220),(480,260),(494,330),(456,364)]): i.add(tube(q,[56,46,38,12]),['lilac','violet'],across(q,[.45,.7],80),group='violet')
    i.add(S([(196,60),(170,10,1),(236,30),(300,14),(370,30),(440,4,1),(410,70),(424,140),(390,214),(306,250),(222,214),(186,140)]),['lilac','violet','violet','purple'],[line((305,0),(296,60),(306,116)),line((170,90),(240,84),(306,116),(372,84),(440,90)),line((306,200),(306,260))],group='violet')
    i.add(S([(214,112,1),(246,116),(284,146,1),(236,150)]),'gold',group='gold'); i.add(S([(398,112,1),(366,116),(328,146,1),(376,150)]),'gold',group='gold')
    i.mark(S([(250,180,1),(306,174),(362,180,1),(306,214)]))
    i.add(S([(146,336,1),(246,336,1),(246,362),(320,400),(330,460),(290,508,1),(102,508,1),(62,460),(72,400),(146,362)]),['fog','steel','slate','slate','storm'],[line((180,330),(150,400),(160,520)),line((214,330),(240,400),(232,520))],group='slate')
    i.add(tube([(130,334),(262,334)],30),['straw','amber'],[L((196,300),(196,360))],group='gold'); i.add(S([(60,420,1),(196,436),(332,420,1),(332,462,1),(196,480),(60,462,1)]),['straw','gold','amber'],[L((120,400),(120,500)),L((272,400),(272,500))],group='gold')
    i.add(Polygon([(196,412),(240,456),(196,500),(152,456)]),['rose','ruby'],[L((196,400),(196,510))],group='ruby'); return i
def lantern(beam=('cream','straw','gold','amber'),glow=('cream','gold','amber'),metal=('straw','amber','copper','brown'),star_=False):
    i=I(focus=(230,300)); i.add(Polygon([(230,250),(506,110),(506,470),(230,360)]),list(beam),[*rays(150,300,[-14,1,14]),bow((400,100),(400,480),-.05)],group=beam[1])
    p=[(66,170),(70,40),(150,10),(230,40),(234,170)]; i.add(tube(p,18),metal[1],group=metal[1])
    i.add(S([(100,150,1),(120,96,1),(180,96,1),(200,150,1)]),metal[1],group=metal[1]); i.add(S([(44,206,1),(84,142,1),(216,142,1),(256,206,1)]),[metal[0],metal[1],metal[2]],[L((120,130),(108,220)),L((180,130),(192,220))],group=metal[1])
    i.add(box(62,206,238,430),[metal[1],metal[2],metal[2],metal[3]],[L((150,200),(150,440)),L((50,320),(250,320))],group=metal[1])
    i.add(S([(36,430,1),(264,430,1),(276,490,1),(24,490,1)]),[metal[0],metal[2],metal[3]],[L((110,420),(100,500)),L((196,420),(204,500))],group=metal[1])
    i.add(circ(180,312,92),[metal[0],metal[1],metal[2]],rays(180,312,[-80,-20,40,100,160,220]),group=metal[1]); i.add(circ(184,312,60),glow[1],group=glow[1]); i.add(circ(176,304,32),glow[0],group=glow[1])
    if star_: i.add(star(420,292,66,20),'cream',group='gold')
    return i
def resist_cloak():
    """a burning spell breaks on the warded cloak"""
    i=I(focus=(300,170)); i.put(comet(),404,112,220); i.put(cloak(('lilac','violet','violet','purple'),'night','gold'),220,280,450)
    i.put(shield(charge=None),270,276,230); i.add(star(270,264,76,22),['cream','gold'],rays(270,264,[-90,90]),group='gold')
    return i
def heart_manual():
    i=I(focus=(210,120)); h=auto('heart-organ',['pink','rose','ruby','ruby','wine'],['azure'],focus=(170,170),panes=9,hole={0:'wine',1:'navy',2:'wine'},at=[((70,130),'sky'),((420,180),'azure'),((310,60),'rose')]); paste(i,h,256,186,370); return openbook(i,('emerald','moss'))
def exercise_manual():
    """one fist, two stone weights"""
    i=I(focus=(200,90)); i.add(tube([(60,190),(452,190)],40),['cream','steel','slate'],[L((160,100),(160,300)),L((352,100),(352,300))],group='steel')
    for x in(74,438): i.add(circ(x,190,104),['fog','stone','rock','rock'],[line((x-120,150),(x,170),(x+120,140)),line((x-10,170),(x+10,300))],group='rock'); 
    for x in(180,332): i.add(box(x-18,136,x+18,244),'gold',group='gold')
    i.put(fist(('tan','bronze'),'gold'),256,220,290); return openbook(i,('ruby','wine'))
# ----- golems: always the bust, rising from the open manual
def golem_stone():
    i=I(focus=(180,90))
    i.add(S([(6,400,1),(14,260),(90,180,1),(422,180,1),(498,260),(506,400,1)]),['fog','stone','rock','rock','storm'],[line((120,160),(140,300),(100,420)),line((392,160),(372,300),(412,420)),line((0,300),(80,280),(135,300)),line((512,300),(432,280),(377,300))],group='rock')
    i.add(Polygon([(140,40),(230,4),(356,20),(400,110),(384,250),(306,316),(200,310),(126,240),(112,120)]),['fog','stone','stone','rock','rock'],[line((230,0),(216,70),(150,130),(100,140)),line((216,70),(300,90),(410,80)),line((110,250),(210,220),(256,240),(306,220),(400,250)),L((256,150),(256,240))],group='stone')
    i.add(Polygon([(140,122),(246,154),(270,154),(378,118),(368,172),(296,204),(222,204),(156,176)]),'navy',group='rock')
    for x,s in((200,1),(322,-1)): i.add(Polygon([(x-32,152-7*s),(x+32,152+7*s),(x+20,190),(x-20,190)]),'sky',group='sky')
    i.mark(Polygon([(194,264),(256,256),(326,264),(326,278),(256,270),(194,278)]))
    i.add(S([(320,10),(390,40),(410,120),(370,110),(340,60)]),'leaf',group='leaf'); i.add(S([(14,250),(90,176),(160,184),(140,220),(80,230),(50,270)]),['lime','emerald'],[L((90,160),(96,280))],group='leaf'); return openbook(i,('azure','cobalt'))
def golem_clay():
    i=I(focus=(190,100))
    i.add(S([(20,400,1),(40,290),(140,250),(372,250),(472,290),(492,400,1)]),['copper','leather','brown'],[line((160,230),(170,410)),line((352,230),(342,410))],group='leather')
    i.add(S([(256,8),(350,40),(390,140),(372,250),(300,320),(212,320),(140,250),(122,140),(162,40)]),['peach','peach','copper','copper','leather'],[line((256,0),(250,90),(256,150)),line((110,170),(180,120),(256,130),(332,120),(410,170)),line((130,270),(200,240)),line((382,270),(312,240))],group='copper')
    for x in(196,316): i.add(ell(x,176,36,30),'night'); i.add(circ(x,178,14),'gold')
    i.add(ell(256,262,46,28),'night'); 
    i.put(spark(),256,74,110,cuts=False); return openbook(i,('teal','petrol'))
def golem_flesh():
    """sewn together from many"""
    i=I(focus=(180,110))
    i.add(S([(14,400,1),(34,280),(150,230),(362,230),(478,280),(498,400,1)]),['tan','fog','bronze','mint'],[line((180,210),(190,410)),line((330,210),(322,410))],group='tan')
    i.add(S([(256,10),(350,36),(396,120),(372,240),(306,326),(214,326),(140,250),(112,140),(156,42)]),'mint',[line((300,-10),(256,90),(220,190),(120,260)),line((256,90),(330,110),(420,100)),line((220,190),(280,240),(400,250)),line((262,230),(256,340))],group='leaf')
    for xy,c in(((190,80),'mint'),((350,70),'peach'),((330,180),'leaf'),((200,280),'tan'),((310,290),'fog')): i.paint_at(xy,c)
    i.add(S([(150,150),(196,128),(236,150),(228,186),(186,196),(154,182)]),'night'); i.add(circ(194,164,18),'straw'); i.add(S([(286,160),(324,142),(364,160),(356,192),(318,200),(288,188)]),'night'); i.add(circ(324,174,18),'rose')
    i.mark(tube([(196,276),(256,262),(326,274)],11))
    for a,b in(((262,40),(296,62)),((240,78),(276,98)),((330,92),(334,130)),((370,90),(372,126)),((140,226),(156,262)),((178,208),(196,244)),((210,256),(214,290)),((256,246),(258,280)),((300,252),(298,288)),((330,228),(326,260))): i.mark(tube([a,b],10))
    i.add(tube([(180,30),(150,6),(120,20)],[30,22,4]),'umber',group='brown'); i.add(tube([(220,18),(214,-14),(190,-26)],[30,22,4]),'brown',group='brown'); return openbook(i,('violet','purple'))
def golem_iron():
    i=I(focus=(190,110))
    i.add(S([(10,400,1),(20,280),(110,220,1),(402,220,1),(492,280),(502,400,1)]),['steel','slate','storm'],[line((140,200),(120,420)),line((372,200),(392,420))],group='slate')
    for x in(70,442): i.add(circ(x,286,40),['gold','amber'],[L((x-60,286),(x+60,286))],group='gold')
    i.add(S([(256,10,1),(350,50),(384,140),(372,280,1),(310,330,1),(202,330,1),(140,280,1),(128,140),(162,50)]),['ice','steel','steel','slate','slate','storm'],[L((226,0),(226,140)),L((286,0),(286,140)),L((190,220),(180,340)),L((322,220),(332,340))],group='steel')
    i.add(S([(116,132,1),(256,110),(396,132,1),(392,220,1),(256,206),(120,220,1)]),['slate','storm','slate'],[L((256,90),(256,220))],group='slate')
    for m in(0,1): g=Polygon([(146,150),(234,172),(224,196),(158,190)]); i.add(mirror(g) if m else g,'gold',group='amber')
    i.add(S([(202,250,1),(310,250,1),(300,316,1),(212,316,1)]),['gold','amber','flame'],[L((238,240),(238,330)),L((274,240),(274,330))],group='amber')
    for x,y in((150,254),(362,254),(180,70),(332,70)): i.mark(circ(x,y,9))
    return openbook(i,('amber','copper'))
def owl_tome():
    i=I(focus=(256,120)); 
    for t in(-165,-140,-115,-90,-65,-40,-15): i.add(Polygon([(256+90*math.cos(math.radians(t-13)),200+90*math.sin(math.radians(t-13))),(256+250*math.cos(math.radians(t)),200+ 225*math.sin(math.radians(t))),(256+90*math.cos(math.radians(t+13)),200+90*math.sin(math.radians(t+13)))]),'gold' if t in(-140,-90,-40) else 'amber',group='gold')
    i.add(S([(110,60,1),(180,84),(256,76),(332,84),(402,60,1),(396,170),(410,280),(370,400,1),(142,400,1),(102,280),(116,170)]),['fur','fur','brown','brown','umber'],[line((256,60),(256,130)),line((90,250),(170,260),(200,410)),line((422,250),(342,260),(312,410))],group='brown')
    i.add(S([(200,240),(256,230),(312,240),(320,330),(300,400,1),(212,400,1),(192,330)]),['cream','bone','straw'],[bow((180,310),(332,310),-.1)],group='cream')
    for x in(188,324): i.add(circ(x,176,64),['cream','straw','straw'],rays(x,176,[-90,30,150]),group='cream'); i.add(circ(x,176,38),'amber'); i.mark(circ(x,176,20)); i.add(circ(x-14,162,9),'cream')
    i.add(Polygon([(232,196),(280,196),(256,250)]),'flame'); return openbook(i,('violet','purple'))
def palette_(): return auto('palette',['straw','wood','wood','brown','leather'],['cream'],focus=(150,130),hole={0:'ruby',1:'gold',2:'azure',3:'violet',4:'emerald'},part={1:['cream','wood','brown'],2:['pink','magenta']},panes=8,bold=3)
def palette_marvel():
    i=palette_(); p=[(300,250),(250,120),(360,60),(500,10)]
    return sparks(i,(430,60,64),(60,60,50),(470,380,50))
# ===================================================== necklaces and periapts
def cords(i,cols=('straw','gold','amber'),w=26,top=170,spread=190,beads=None):
    for m in(0,1):
        f=mirror if m else (lambda g:g); p=[(250,top),(256-spread*.62,top-70),(256-spread,top-160)]; i.add(f(tube(p,w)),list(cols),[f(l) for l in across(p,[.25,.5,.75],w*2.4)],group=cols[1])
        if beads:
            l=LineString(curve(p))
            for t in(.3,.66,.98): q=l.interpolate(t,True); i.add(f(circ(q.x,q.y,beads[1])),beads[0],group=beads[0])
    return i
def loop(i,pts,cols,r=25,n=14,skip=()):
    l=LineString(curve(pts,True)); 
    for k in range(n):
        if k in skip: continue
        q=l.interpolate(k/n,True); rr=r*(1.25 if k%4==0 else 1); i.add(circ(q.x,q.y,rr),cols[k%len(cols)],group=cols[0])
    return i
def thought_medal():
    i=I(focus=(200,230)); cords(i,('straw','gold','amber'),30,130,200); c=(256,316)
    i.add(circ(256,112,34).difference(circ(256,112,12)),'gold',group='gold'); i.add(circ(*c,196),['straw','gold','gold','amber','amber','brown'],rays(*c,range(-100,260,40)),group='gold')
    i.add(circ(*c,150),['violet','purple','violet','indigo'],rays(*c,[-120,-60,0,60,120,180]),group='purple'); i.put(profile(('peach','peach','tan'),cloth='azure',mind='pink'),256,316,250)
    return i
def adaptation():
    i=I(focus=(210,290)); loop(i,[(256,190),(110,150),(90,60),(256,20),(422,60),(402,150)],['aqua','gold','sky','gold'],24,16)
    g=P("M256 150C290 220 400 270 400 370C400 450 336 506 256 506C176 506 112 450 112 370C112 270 222 220 256 150Z"); i.add(g,['straw','gold','amber','brown'],rays(256,360,[-60,0,60,120,180,240]),group='gold')
    i.add(grow(g,.76,(256,380)),['cream','ice','aqua','teal','petrol'],[line((130,340),(220,300),(330,320),(400,300)),line((130,400),(230,360),(310,390),(400,360)),line((130,460),(240,420),(320,450),(400,420))],group='aqua'); i.add(circ(220,290,16),'cream',group='aqua'); return i
def fire_necklace():
    i=I(focus=(256,360)); p=[(40,20),(60,170),(150,280),(256,310),(362,280),(452,170),(472,20)]; i.add(tube(p,24),['straw','gold','amber'],across(p,[.08,.18,.3,.42,.58,.7,.82,.92],60),group='gold')
    for x,y,s,r in((60,150,120,0),(452,150,120,0),(134,280,170,0),(378,280,170,0)): i.put(flamelet(),x,y,s,r)
    for x,y in((60,196),(452,196)): pass
    i.put(flame(),256,356,300); return i
def prayer():
    i=I(focus=(200,140)); loop(i,[(256,300),(120,250),(50,140),(130,36),(256,10),(382,36),(462,140),(392,250)],['copper','azure','wood','azure'],35,16,skip=(0,))
    i.add(tube([(256,250),(256,310)],26),'gold'); i.put(sun(),256,390,250,cuts=False); return i
def dragon_orb():
    """a dragon looks out of the crystal, claws hold it"""
    i=I(focus=(190,130)); c=(256,210)
    i.add(S([(110,512,1),(150,430),(200,390),(312,390),(362,430),(402,512,1)]),['gold','amber','brown'],[L((210,380),(180,520)),L((302,380),(332,520))],group='amber')
    i.add(circ(*c,204),['cream','lilac','violet','violet','purple','indigo'],[swirl(256,210,60,220,t,100,10)[1].exterior for t in()]+[line(*swirl(256,210,40,230,t,100,10)[0]) for t in(0,60,120,180,240,300)],group='violet')
    i.add(P("M96 214Q180 100 256 100Q340 104 420 206Q340 310 256 312Q170 310 96 214Z"),['straw','gold','amber','flame'],rays(256,206,[-120,-60,60,120]),group='gold'); i.add(circ(256,206,70),['cream','straw'],rays(256,206,[-30,150]),group='gold'); i.mark(P("M256 124Q296 206 256 288Q216 206 256 124Z"))
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        for p,w in(([(170,440),(60,400),(20,290),(70,200)],[80,74,62,40]),([(220,450),(170,410),(150,360),(176,316)],[70,64,54,38])):
            i.add(f(tube(p,w)),['amber','gold','straw'] if not m else ['amber','copper','gold'],[f(l) for l in across(p,[.35,.66],110)],group='amber'); x,y=p[-1]; i.add(f(tube([(x-4,y+6),(x+14,y-30),(x+50,y-62)],[40,28,4])),'cream',group='cream')
    return i
def pearl():
    i=I(focus=(230,230))
    fan=lambda a0,a1,R,cx,cy,n:[S([(cx,cy,1),(cx+R*.6*math.cos(math.radians(a)),cy+R*.6*math.sin(math.radians(a))),(cx+R*math.cos(math.radians(a+(b-a)*.22)),cy+R*math.sin(math.radians(a+(b-a)*.22))),(cx+R*1.06*math.cos(math.radians((a+b)/2)),cy+R*1.06*math.sin(math.radians((a+b)/2))),(cx+R*math.cos(math.radians(b-(b-a)*.22)),cy+R*math.sin(math.radians(b-(b-a)*.22))),(cx+R*.6*math.cos(math.radians(b)),cy+R*.6*math.sin(math.radians(b)))]) for a,b in[(a0+(a1-a0)*k/n,a0+(a1-a0)*(k+1)/n) for k in range(n)]]
    for g,c in zip(fan(-172,-8,280,256,320,7),('aqua','lilac','pink','lilac','pink','lilac','violet')): i.add(g,c,group='pink')
    i.add(S([(4,330,1),(80,300),(256,290),(432,300),(508,330,1),(430,440),(256,490),(82,440)]),['sky','teal','petrol'],[line((130,280),(150,380),(160,480)),line((382,280),(362,380),(352,480)),L((256,280),(256,500))],group='teal')
    i.add(ell(256,336,196,46),'rose',group='pink')
    i.add(circ(256,250,108),['cream','fog','ice','lilac'],[bow((130,270),(380,300),-.12),bow((300,130),(290,370),-.14)],group='cream'); i.add(ell(218,206,30,22,-40),'cream',group='cream'); return i
def health_periapt():
    i=I(focus=(190,250)); cords(i,('straw','gold','amber'),30,150,210)
    H=P("M256 496C150 410 50 330 50 236C50 160 100 120 162 120C208 120 242 148 256 184C270 148 304 120 350 120C412 120 462 160 462 236C462 330 362 410 256 496Z"); i.add(circ(256,140,40).difference(circ(256,140,16)),'gold',group='gold')
    i.add(H.buffer(14),['straw','gold','gold','amber','amber','brown'],rays(256,290,[-140,-90,-40,10,50,90,130,170]),group='gold')
    i.add(H.buffer(-26),['pink','rose','ruby','ruby','wine'],[line((256,150),(230,300),(256,500)),line((40,290),(150,300),(240,290)),line((472,290),(372,310),(240,290))],group='ruby')
    i.add(S([(104,240),(120,184),(164,168),(178,190),(142,212),(130,250)]),'cream',group='ruby'); i.put(leaf(('lime','leaf','emerald','emerald')),330,320,170,35,cuts=False); return i
def poison_periapt():
    """snake stone on a silver chain"""
    i=I(focus=(200,230)); cords(i,('cream','steel','slate'),30,130,200)
    v=[(256,120),(376,200),(376,370),(256,450),(136,370),(136,200)]; g=Polygon(v); i.add(g.buffer(24,join_style=2),['cream','ice','steel','slate'],rays(256,285,[-90,-30,30,90,150,210]),group='steel')
    n=grow(g,.52,(256,285)); w=list(n.exterior.coords)[:-1]
    for k,c in enumerate(('lime','leaf','emerald','moss','emerald','mint')): i.add(Polygon([v[k],v[(k+1)%6],w[(k+1)%6],w[k]]),c,group='leaf')
    i.add(n,['cream','mint','lime'],[L((150,330),(360,220))],group='leaf')
    p=[(420,130),(450,230),(400,330),(250,400),(110,430),(60,350),(96,260)]; q=p[:4]; i.add(tube(p,[8,34,48,56,54,48,44]),['pink','violet','violet','purple','purple'],across(p,[.2,.36,.5,.64,.8],100),group='violet')
    i.add(S([(70,270),(60,220),(96,170),(130,190),(142,240),(120,280)]),['lilac','violet'],[line((50,230),(100,226),(150,234))],group='violet'); i.add(circ(92,212,11),'gold'); i.mark(circ(92,212,5)) if 0 else None; i.add(tube([(104,176),(116,146),(140,132)],[14,12,8]).union(tube([(116,146),(106,122)],[12,8])),'ruby'); return i
def wound_periapt():
    """the red gash is laced shut with gold"""
    i=I(focus=(210,240)); cords(i,('ruby','wine','ruby'),30,120,190); c=(256,316); i.add(circ(256,112,36).difference(circ(256,112,13)),'gold',group='gold')
    i.add(ell(*c,190,186),['cream','ice','steel','slate','slate'],rays(*c,range(-80,280,45)),group='steel'); i.add(ell(*c,146,142),['peach','peach','tan','tan'],[bow((90,350),(420,280),.1)],group='tan')
    i.add(P("M176 430Q170 320 256 290Q300 268 340 196Q352 300 276 336Q220 366 176 430Z"),['rose','ruby','wine'],[bow((200,300),(300,350),0),L((270,250),(340,300))],group='ruby')
    for x,y,a in((206,366,42),(252,316,40),(304,276,48)): i.add(tilt(tube([(x-52,y),(x+52,y)],22),a,(x,y)),'gold',group='gold')
    i.add(tube([(330,220),(400,130),(452,40)],[10,22,30]),['cream','ice'],across([(330,220),(400,130),(452,40)],[.55],60),group='steel'); i.mark(tube([(440,62),(450,44)],8)); return i
def rat_pipes():
    i=I(focus=(180,130))
    p=[(400,470),(480,440),(500,330),(440,250),(470,170)]; i.add(tube(p,[40,32,26,20,6]),['pink','rose','rose'],across(p,[.3,.6],60),group='pink')
    for k in range(5):
        x=66+k*66; h=(440,400,350,300,250)[k]; i.add(S([(x-30,40+k*4,1),(x+30,40+k*4,1),(x+28,h,1),(x,h+14),(x-28,h,1)]),['straw','wood','brown'] if k%2 else ['gold','copper','leather'],[bow((x-50,170+k*8),(x+50,170+k*8),.1)],group='wood'); i.add(ell(x,42+k*4,30,15),'night')
    i.add(tube([(30,130),(366,140)],40),['ruby','wine'],[L((132,90),(132,190)),L((264,90),(264,190))],group='ruby')
    i.add(S([(200,500,1),(190,420),(250,330),(340,300),(430,340),(460,430),(430,500,1)]),['fog','stone','rock','rock'],[line((300,290),(320,400),(280,512)),line((470,400),(390,400),(320,400))],group='rock')
    i.add(S([(120,430),(170,340),(250,300),(310,340),(300,420),(230,462),(140,462)]),['fog','stone','rock'],[line((200,300),(230,390),(320,430))],group='rock')
    for x,y,r in((294,290,44),(226,290,36)): i.add(circ(x,y,r),'stone',group='rock'); i.add(circ(x-3,y+4,r-20),'pink')
    i.add(circ(200,380,15),'ruby'); i.add(circ(120,446,18),'pink'); i.add(tube([(250,486),(200,500)],24),'pink'); return i
def portable_hole():
    """black cloth on the ground, bottomless, a ladder leads down"""
    i=I(focus=(180,150)); c=(256,310)
    i.add(S([(8,330),(40,220),(150,160),(300,140),(430,180),(506,280),(496,390),(400,470),(240,490),(80,450)]),['cream','lilac','violet','violet','purple','purple','indigo'],rays(*c,[-150,-110,-75,-40,-5,30,65,100,140,175]),group='violet')
    i.add(ell(256,310,178,112),['night','night','navy'],[bow((60,280),(450,280),.12)],group='night')
    i.add(S([(420,170,1),(500,270,1),(450,280),(400,250),(390,200)]),'pink',group='violet')
    for x,y,r in((130,310,22),(350,350,28),(200,386,16),(392,300,14)): i.add(star(x,y,r,r*.36),'cream')
    for a,b in(((196,20),(214,370)),((290,20),(284,370))): i.add(tube([a,b],26),['straw','wood','brown'],across([a,b],[.35,.7],60),group='wood')
    for y in(76,146,216,286,350): i.add(tube([(202+y*.03,y),(288-y*.01,y)],20),'gold' if y<200 else 'wood',group='wood')
    return i
def ointment():
    i=I(focus=(200,150)); 
    i.add(S([(70,270,1),(442,270,1),(450,380),(390,500,1),(122,500,1),(62,380)]),['cream','ice','aqua','sky','azure'],[line((150,260),(140,380),(180,512)),line((362,260),(372,380),(332,512))],group='sky')
    i.add(S([(60,366,1),(256,392),(452,366,1),(444,420,1),(256,446),(68,420,1)]),['straw','gold','amber'],[L((190,360),(186,460)),L((322,360),(326,460))],group='gold')
    i.add(S([(76,250),(110,180),(170,170),(200,110),(270,60),(290,20,1),(340,90),(330,150),(390,180),(436,250),(256,290)]),['cream','mint','mint','leaf','emerald'],[line((90,190),(210,220),(330,150)),line((180,120),(260,140),(340,100)),line((210,220),(320,240),(440,210))],group='mint')
    i.add(ell(256,266,204,40).difference(ell(256,250,180,30)),['straw','gold','amber'],[L((160,200),(160,330)),L((352,200),(352,330))],group='gold')
    i.put(leaf(('lime','leaf','emerald','moss')),116,120,190,-40); i.put(leaf(('lime','leaf','emerald','moss')),416,130,160,40); return i
# ===================================================== robes
def garment(i,cols,trim='gold',inner='night',wide=False,sash='gold',collar=None):
    """a robe on nobody: sleeves down, or wide open like on a stretcher"""
    for m in(0,1):
        f=mirror if m else (lambda g:g); c=list(cols) if not m else list(cols[1:])
        sl=S([(190,70,1),(120,100),(4,190,1),(30,310,1),(120,270),(190,220,1)]) if wide else S([(190,60,1),(120,100),(70,230),(16,370,1),(96,420,1),(160,300),(200,180,1)])
        i.add(f(sl),c,[f(line((60,120),(110,200),(110,310)) if wide else line((40,230),(110,250),(190,260)))],group=cols[1])
        i.add(f(S([(4,190,1),(30,310,1),(62,298,1),(34,170,1)]) if wide else S([(28,344,1),(16,370,1),(96,420,1),(112,390,1)]).buffer(8)),trim,group='gold')
        i.add(f(S([(256,70,1),(176,56),(150,110),(160,260),(110,496,1),(256,512,1)])),c,[f(line((210,60),(206,260),(180,520))),f(bow((120,360),(256,380),.05))],group=cols[1])
    i.add(S([(210,50,1),(256,40),(302,50,1),(256,190,1)]),inner)
    i.add(S([(172,60,1),(208,34,1),(256,190,1),(304,34,1),(340,60,1),(276,250,1),(236,250,1)]),trim,[L((256,100),(256,270))],group='gold')
    if sash: i.add(S([(150,244,1),(256,262),(362,244,1),(366,290,1),(256,308),(146,290,1)]),sash,group=sash)
    return i
def eye_at(i,x,y,w,iris='sky',r=0):
    g=AF.rotate(P(f"M{x-w} {y}Q{x} {y-w*1.05} {x+w} {y}Q{x} {y+w*1.05} {x-w} {y}Z"),r,origin=(x,y)); i.add(g,'cream',group='cream'); i.add(circ(x,y,w*.40),iris,group=iris); i.mark(circ(x,y,w*.19)); return i
def eye_robe():
    i=I(focus=(180,120)); garment(i,('lilac','violet','violet','purple','purple'),'gold','night',True,None)
    for x,y,w,c,r in((256,300,76,'sky',0),(92,214,44,'lime',-24),(420,214,44,'lime',24),(180,170,40,'pink',0),(334,170,40,'pink',0),(166,410,44,'lime',10),(346,410,44,'pink',-10),(256,450,38,'sky',0)): eye_at(i,x,y,w,c,r)
    return i
def star_robe():
    """a cape of night sky"""
    i=I(focus=(180,130))
    i.add(S([(200,50,1),(130,120),(60,300),(4,470,1),(110,460),(190,508,1),(256,470),(322,508,1),(402,460),(508,470,1),(452,300),(382,120),(312,50,1)]),['ice','sky','azure','azure','cobalt','cobalt','navy'],[line((190,60),(150,260),(100,480)),line((230,60),(220,280),(190,520)),line((282,60),(292,280),(322,520)),line((322,60),(362,260),(412,480)),line((30,330),(256,350),(482,330))],group='cobalt')
    i.add(S([(256,4),(334,36),(362,130),(320,190,1),(256,214),(192,190,1),(150,130),(178,36)]),['sky','azure','cobalt'],[L((256,-10),(256,60)),L((140,100),(200,120)),L((372,100),(312,120))],group='cobalt'); i.add(S([(256,46),(302,76),(312,140),(256,184),(200,140),(210,76)]),'night')
    i.add(circ(256,208,28),'gold')
    for x,y,r in((256,320,74),(140,400,48),(386,300,46),(130,250,36),(380,430,40),(256,450,34)): i.add(star(x,y,r,r*.42,5),['cream','gold'] if r>45 else 'straw',rays(x,y,[-90,90]) if r>45 else (),group='gold')
    return i
def plain_robe(): i=I(focus=(180,120)); return garment(i,('aqua','sky','azure','azure','cobalt'),'gold','navy',False,'ruby')
def vestments():
    i=I(focus=(180,120)); garment(i,('cream','bone','fog','stone'),'gold','umber',True,None)
    for m in(0,1): g=S([(196,60,1),(236,60,1),(232,250),(236,440,1),(180,440,1),(196,250)]); i.add(mirror(g) if m else g,['rose','ruby','wine'],[L((150,200),(260,200)),L((150,330),(260,330))],group='ruby'); g=S([(180,440,1),(236,440,1),(232,480,1),(178,480,1)]); i.add(mirror(g) if m else g,'gold',group='gold')
    i.put(sun(),256,190,130,cuts=False); return i
def archmagi():
    i=I(focus=(256,250)); 
    i.add(S([(120,20,1),(200,70),(256,60),(312,70),(392,20,1),(372,150),(300,200),(212,200),(140,150)]),['lilac','violet','purple'],[L((190,30),(210,200)),L((322,30),(302,200))],group='violet')
    garment(i,('cream','ice','steel','fog','slate'),'gold','indigo',False,'violet')
    i.put(spark(),256,360,190); 
    for x,y in((92,260),(420,260)): i.add(star(x,y,34,11),'gold',group='gold')
    return i
def useful_robe():
    """patches sewn on: every one is a thing"""
    i=I(focus=(180,120)); garment(i,('wood','copper','leather','leather','brown'),'straw','umber',True,None)
    for g,c in((Polygon([(130,300),(230,310),(222,410),(120,400)]),'azure'),(Polygon([(280,320),(384,306),(396,404),(288,420)]),'ruby'),(Polygon([(280,180),(356,170),(360,260),(286,268)]),'emerald'),(Polygon([(60,176),(130,150),(150,230),(80,254)]),'violet'),(Polygon([(180,430),(330,436),(326,500),(176,496)]),'gold')): i.add(g,c,group=c)
    for x,y in((84,204),): i.add(circ(x+20,y,20),'straw')
    i.put(dagger(),174,356,110,40,cuts=False); i.add(tube([(320,216),(320,236)],36),'cream'); i.add(circ(338,362,28).difference(circ(338,362,11)),'gold'); 
    p=[(440,250),(470,360),(400,430),(450,500)]; i.add(tube(p,12),'cream'); i.add(tube([(380,250),(440,130),(490,30)],[6,20,28]),['cream','ice','steel'],across([(380,250),(440,130),(490,30)],[.5],60),group='steel'); i.mark(tube([(476,58),(484,42)],8)); return i
def scarab():
    i=auto('scarab-beetle',['aqua','teal','azure','cobalt'],['gold','amber'],focus=(200,120),bold=7,part={2:['straw','gold','amber'],9:'ruby',10:'ruby'},panes=14); return i
def slippers():
    """curled slipper with a gold spider, walks up a web"""
    i=I(focus=(180,200)); n=(20,20); A=[-4,19,42,65,88]
    pt=lambda r,a:(n[0]+r*math.cos(math.radians(a)),n[1]+r*math.sin(math.radians(a)))
    i.add(unary_union([tube([n,pt(470,a)],12) for a in A]+[tube([pt(r,A[k]),pt(r*.92,(A[k]+A[k+1])/2),pt(r,A[k+1])],11) for r in(120,230,340,440) for k in range(4)]),['cream','ice'],group='ice')
    i.add(S([(50,300,1),(140,326),(240,296,1),(310,340),(384,350),(430,300),(424,250),(388,236),(410,196),(470,210),(500,280),(480,370),(420,440),(300,470),(180,462,1),(150,486),(60,486,1),(44,400),(60,320)]),['pink','rose','magenta','violet','purple'],[line((240,280),(210,360),(220,490)),line((330,300),(310,390),(330,480)),line((400,310),(430,370),(420,460))],group='violet')
    i.add(tube([(46,300),(140,328),(244,296)],34),['straw','gold','amber'],across([(46,300),(140,328),(244,296)],[.35,.7],60),group='gold'); i.add(circ(400,232,32),['cream','gold'],[L((360,240),(440,224))],group='gold')
    x,y=(290,410); i.mark(unary_union([tube([(x,y),(x+s*34,y+d-22),(x+s*56,y+d*1.7)],[9,9,7]) for s in(-1,1) for d in(-24,-6,12,30)]),'#ffd45a'); i.mark(circ(x,y+8,20,25).union(circ(x,y-22,13)),'#ffd45a')
    W=unary_union([tube([n,pt(400,a)],22) for a in(4,42,82)]+[tube([pt(r,4),pt(r*.92,23),pt(r,42),pt(r*.92,62),pt(r,82)],20) for r in(190,340)])
    shoe=unary_union([g[0] for g in i.p if g[2]=='violet']).buffer(4) if hasattr(i,'p') else None; rim=tube([(46,300),(140,328),(244,296)],50); i.small=[(W.difference(shoe.union(rim).buffer(14)),'steel'),(shoe.difference(rim),'violet'),(rim,'gold')]
    return i
def sticky_glue():
    i=I(focus=(200,200))
    i.add(S([(130,130,1),(382,130,1),(376,170),(440,230),(450,400),(400,480,1),(112,480,1),(62,400),(72,230),(136,170)]),['cream','ice','aqua','sky','azure'],[L((60,300),(160,300)),L((352,300),(460,300)),L((256,420),(256,500))],group='sky')
    i.add(S([(150,190,1),(362,190,1),(410,250),(414,390),(376,440,1),(136,440,1),(98,390),(102,250)]),['straw','gold','amber','amber'],[line((90,330),(200,300),(300,340),(420,310)),line((256,180),(230,310),(256,450))],group='amber')
    i.add(S([(110,70,1),(256,54),(402,70,1),(410,140),(388,210),(396,300),(366,330),(344,290),(346,200),(310,170),(286,190),(284,256),(256,280),(232,250),(230,180),(180,166),(168,210),(160,390),(130,430),(104,390),(116,230),(100,140)]),['cream','straw','straw','gold'],[line((90,120),(256,130),(420,120)),line((190,50),(200,180)),line((330,50),(320,190))],group='straw')
    i.put(hammer(),330,60,260,64); return i
def annihilation():
    """a hole in the world that eats light"""
    i=I(focus=(256,256)); c=(256,256)
    for k,t in enumerate(range(0,360,60)):
        p,g=swirl(*c,130,262,t,-75,[90,84,66,44,22,3]); i.add(g,['cream','lilac','violet','purple'] if k%2 else ['pink','magenta','purple'],across(p,[.4,.68],150),group='violet' if k%2 else 'magenta')
    i.add(circ(*c,152),['cream','straw','gold','amber','gold','straw'],rays(*c,range(0,360,45)),group='gold'); i.add(circ(*c,116),['#120a34','#120a34'],group='night'); i.add(S([(176,226),(200,184),(240,166),(246,178),(214,198),(190,236)]),'violet',group='night'); return i
def sling_stones():
    """leather sling with its bullets"""
    i=I(focus=(180,200)); 
    for p in([(120,300),(60,180),(140,60),(270,14)],[(400,300),(440,190),(380,90),(300,20)]): i.add(tube(p,[30,24,22,22]),['wood','copper','leather'],across(p,[.3,.6],60),group='leather')
    for x,y,r in((190,230,72),(320,220,76),(256,130,66)): i.add(circ(x,y,r),['cream','fog','stone','rock'],[bow((x-90,y+10),(x+90,y-10),.1),bow((x+10,y),(x+20,y+100),.05)],group='stone')
    i.add(S([(30,280,1),(140,260),(256,300),(372,260),(482,280,1),(440,400),(340,480),(172,480),(72,400)]),['copper','leather','leather','brown'],[line((150,250),(160,360),(190,500)),line((362,250),(352,360),(322,500)),line((30,350),(256,390),(482,350))],group='leather')
    return i
def earth_stone():
    """rough stone, an elemental wakes in it"""
    i=I(focus=(256,250)); i.add(Polygon([(150,40),(290,10),(420,80),(500,230),(470,390),(340,490),(170,480),(40,400),(14,240),(60,120)]),['tan','copper','leather','brown','brown','umber'],[line((60,120),(170,160),(256,130),(420,80)),line((150,40),(170,160)),line((256,130),(290,0)),line((0,260),(110,280),(140,380),(170,490)),line((512,240),(400,280),(372,380),(340,500)),line((140,390),(256,430),(372,390)),L((256,430),(250,500))],group='brown')
    for m in(0,1): g=Polygon([(110,190),(226,236),(210,290),(134,270)]); i.add(mirror(g) if m else g,['cream','gold'],[mirror(L((170,180),(160,300))) if m else L((170,180),(160,300))],group='gold')
    i.add(Polygon([(160,340),(210,330),(256,344),(302,330),(352,340),(320,386),(256,376),(192,386)]),['gold','amber'],[L((210,320),(210,400)),L((302,320),(302,400))],group='gold'); i.add(Polygon([(256,60),(290,100),(256,140),(222,100)]),'lime',group='leaf')
    i.add(S([(14,240,1),(60,120,1),(110,110),(90,170),(50,230)]),'leaf',group='leaf'); i.add(S([(330,20),(420,80,1),(460,150,1),(400,130),(350,80)]),'emerald',group='leaf'); return i
def luckstone():
    """four-leaf clover in polished agate"""
    i=I(focus=(180,140)); i.add(S([(256,8),(400,40),(496,160),(490,330),(390,470),(230,502),(80,440),(12,300),(30,130),(130,30)]),['lilac','violet','violet','purple','purple','indigo'],rays(256,250,[-160,-120,-70,-25,20,65,110,155]),group='violet')
    i.add(tube([(260,280),(290,380),(360,440)],[22,24,30]),'moss',group='leaf')
    for a,cs in((-45,('lime','leaf','emerald')),(45,('lime','leaf','emerald')),(225,('cream','lime','leaf')),(135,('leaf','emerald','moss'))): i.put(heart(cs+cs[-1:],False),256+100*math.cos(math.radians(a)),244+100*math.sin(math.radians(a)),170,a+90)
    i.add(circ(256,244,20),'gold'); i.add(S([(60,200),(80,130),(130,80),(144,96),(104,146),(86,206)]),'cream',group='violet'); return i
def sphere_talisman():
    i=I(focus=(200,240)); cords(i,('cream','steel','slate'),28,110,200); c=(256,310); i.add(circ(256,104,34).difference(circ(256,104,12)),'gold',group='gold')
    R=[]
    for r in(35,-35): o=orbit(*c,238,92,46,r); h=AF.rotate(box(-900,-900,1500,c[1]),r,origin=c); R.append((o,h)); i.add(o.intersection(h),['amber','brown'],rays(*c,[r-120,r-60]),group='gold')
    i.add(circ(*c,136),['cream','lilac','violet','violet','purple'],rays(*c,range(-70,290,45)),group='violet'); i.add(circ(*c,100),'night'); i.add(S([(186,290),(206,250),(240,232),(248,246),(218,264),(204,298)]),'lilac',group='violet')
    for o,h in R: i.add(o.difference(h),['cream','straw','gold','amber'],rays(*c,[30,60,90,120,150]),group='gold')
    return i
def many_worlds():
    """the cloth lies open, other worlds rise out of it"""
    i=I(focus=(256,360)); c=(256,390)
    i.add(Polygon([(120,390),(20,40),(492,40),(392,390)]).intersection(circ(256,260,262)),['ice','sky','azure','sky','azure'],[L((190,390),(140,0)),L((322,390),(372,0)),L((256,390),(256,0))],group='sky')
    i.add(ell(*c,250,112),['straw','gold','amber','gold','amber'],rays(*c,[-150,-90,-30,15,50,90,130,165]),group='gold'); i.add(ell(*c,204,82),['lilac','violet','violet','purple','indigo'],[line(*[(256+(x-256),390+(y-390)*.4) for x,y in swirl(256,390,20,230,t,110,1)[0]]) for t in range(0,360,60)],group='violet'); i.add(ell(*c,54,24),'cream',group='violet')
    i.add(circ(256,220,86),['mint','leaf','sky','azure','cobalt'],[line((160,190),(230,200),(270,150),(300,120)),line((170,260),(250,230),(350,250))],group='azure')
    o=orbit(110,110,96,34,22,-18); i.add(circ(110,110,58),['straw','amber','flame'],[bow((40,110),(180,90),.1),bow((40,140),(180,130),.1)],group='amber'); i.add(o.difference(AF.rotate(box(-200,-200,600,110),-18,origin=(110,110))),'cream',group='cream')
    i.add(circ(400,120,54),['pink','magenta','purple'],[bow((330,130),(470,100),.12)],group='magenta'); return i
def wind_fan():
    i=I(focus=(150,150)); o=(150,420); A=[-108,-90,-72,-54,-36,-18,0]; q=lambda r,a:(o[0]+r*math.cos(math.radians(a)),o[1]+r*math.sin(math.radians(a)))
    for k,(a,b) in enumerate(zip(A,A[1:])): i.add(Polygon([q(110,a),q(330,a),q(344,(a+b)/2-3),q(330,b),q(110,b)]),['cream','ice','aqua','sky','teal','azure'][k],[LineString([q(230,t) for t in range(a-4,b+5,2)])],group='aqua')
    for k,a in enumerate(A): i.add(tube([q(0,a),q(120,a)],[14,24]),'gold' if k%2==0 else 'amber',group='gold')
    for a in(A[0],A[-1]): i.add(tube([q(-14,a),q(345,a)],[26,30]),['straw','gold','amber'],across([q(-14,a),q(345,a)],[.35,.7],60),group='gold')
    i.add(circ(*o,28),'ruby'); p=[(140,440),(110,480),(130,512)]; i.add(tube(p,[18,20,30]),'ruby')
    for p,w in(([(330,60),(420,20),(480,50),(460,110),(410,96)],[6,34,38,28,6]),([(440,220),(500,170),(560,190),(560,250),(510,250)],[6,30,36,28,6])): i.add(tube(p,w),['cream','ice','sky'],across(p,[.35,.7],80),group='ice')
    return i
ICONS={'jewel-crown':jewel_crown,'elf-helmet':elf_helmet,'light-helm':light_helm,'visored-helm':visored_helm,'bugle-call':bugle_blast,
 'own-horn-of-valhalla':valhalla,'own-horn-of-valhalla~silver':lambda:valhalla('silver'),'own-horn-of-valhalla~bronze':lambda:valhalla('bronze'),'own-horn-of-valhalla~iron':lambda:valhalla('iron'),
 'winged-leg':winged_shoe,'horseshoe':horseshoe,'stone-tower':stone_tower,'orb-direction':orb_direction,'acrobatic':acrobatic,'extraction-orb':extraction_orb,'crown':crown_,'ringed-planet':ringed_planet,'bread':bread,
 'caged-ball':caged_ball,'round-bottom-flask':glassblower,'round-bottom-flask~iron':iron_flask,'old-lantern':lantern,
 'old-lantern~reveal':lambda:lantern(('cream','ice','aqua','sky'),('cream','aqua'),('cream','steel','slate','storm'),True),
 'wing-cloak':resist_cloak,'heart-organ':heart_manual,'weight-lifting-up':exercise_manual,'robot-golem':golem_stone,'golem-head':golem_clay,'frankenstein-creature':golem_flesh,'metal-golem-head':golem_iron,'wisdom':owl_tome,
 'palette':palette_,'palette~marvel':palette_marvel,'medal':thought_medal,'necklace':adaptation,'necklace-display':fire_necklace,'prayer-beads':prayer,'dragon-orb':dragon_orb,
 'oyster-pearl':pearl,'heart-drop':health_periapt,'emerald-necklace':poison_periapt,'stitched-wound':wound_periapt,'mouse':rat_pipes,'hole':portable_hole,'mason-jar':ointment,
 'six-eyes':eye_robe,'stars-stack':star_robe,'robe':plain_robe,'robe~vestments':vestments,'robe~archmagi':archmagi,'sewing-string':useful_robe,'scarab-beetle':scarab,'slippers':slippers,'honey-jar':sticky_glue,
 'black-hole-bolas':annihilation,'stone-pile':sling_stones,'stone-pile~earth':earth_stone,'shamrock':luckstone,'double-ringed-orb':sphere_talisman,'well':many_worlds,'handheld-fan':wind_fan}
USE={'item.horn-of-valhalla-silver':'own-horn-of-valhalla~silver','item.horn-of-valhalla-bronze':'own-horn-of-valhalla~bronze','item.horn-of-valhalla-iron':'own-horn-of-valhalla~iron',
 'item.iron-flask':'round-bottom-flask~iron','item.lantern-of-revealing':'old-lantern~reveal','item.marvelous-pigments':'palette~marvel','gear.vestments':'robe~vestments','item.robe-of-the-archmagi':'robe~archmagi','item.stone-of-controlling-earth-elementals':'stone-pile~earth'}
