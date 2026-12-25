"""batch 10: arcane features, armour, shields, potions, rings"""
from glass import *
from parts import *
def sym(r):
    """closed shape from its right half (top centre to bottom centre)"""
    return S(list(r)+[(512-p[0],)+tuple(p[1:]) for p in reversed(r) if p[0]!=256])
def both(i,g,cols,cuts=(),group=None):
    """a shape and its mirror; the mirror (right side) gets the deeper colours"""
    cols=[cols] if isinstance(cols,str) else list(cols)
    i.add(mirror(g),cols[1:] or cols,[mirror(l) for l in cuts],group=group or cols[0]); i.add(g,cols[:-1] or cols,cuts,group=group or cols[0])
def ringarcs(i,area,col,pitch=46,rowh=40,w=8,y0=60,y1=480):
    """mail: rows of little hanging links painted on the glass"""
    a=area.buffer(-9)
    for r,y in enumerate(range(y0,y1,rowh)):
        for k in range(-1,13):
            x=k*pitch+(pitch/2 if r%2 else 0)
            g=circ(x,y,pitch*.36).difference(circ(x,y,pitch*.36-w)).intersection(box(x-60,y-6,x+60,y+60)).intersection(a)
            if g.area>90: i.mark(max(polys(g),key=lambda q:q.area),col)
# ============================================================ features
def wizard():
    i=Icon(focus=(210,250))
    i.add(S([(108,236,1),(92,330),(130,400),(150,452,1),(196,440),(226,480),(262,512,1),(290,474),(330,440),(368,446,1),(384,396),(420,330),(404,236,1)]),['cream','cream','fog','fog','steel','slate'],[line((226,330),(196,400),(200,470)),line((290,330),(316,400),(320,470)),line((256,340),(250,420),(262,520)),line((90,300),(160,330),(150,460)),line((422,300),(352,330),(366,460))],group='cream')
    i.add(S([(142,200),(256,180),(370,200),(364,290),(320,350),(192,350),(148,290)]),['peach','peach','tan'],[line((256,170),(250,260),(256,360))],group='peach')
    i.add(S([(256,236),(276,270),(292,308),(256,328),(220,308),(236,270)]),'tan',group='peach')
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(tube([(254,330),(196,326),(140,360),(96,350)],[40,56,40,5])),['cream','fog'] if not m else ['fog','steel'],[f(bow((180,290),(170,370)))],group='cream')
        i.add(f(tube([(240,262),(196,238),(140,238),(112,222)],[20,38,30,5])),'cream' if not m else 'fog',group='cream'); i.mark(f(circ(196,276,13,11)))
    i.add(S([(120,196,1),(168,84),(262,16),(392,20),(436,86,1),(372,74),(346,104),(396,200,1),(256,150)]),['lilac','violet','violet','purple','indigo'],[line((262,6),(220,90),(200,190)),line((346,104),(290,110),(210,110)),line((300,10),(330,60),(346,104))],group='violet')
    i.add(S([(120,150),(256,128),(396,150),(410,206),(256,180),(104,206)]),['gold','amber'],[L((190,120),(186,210)),L((322,120),(328,210))],group='gold')
    i.add(S([(16,236),(110,180),(256,164),(402,180),(496,236),(420,252),(256,212),(92,252)]),['lilac','violet','purple'],[line((130,160),(150,260)),line((256,150),(256,230)),line((382,160),(362,260))],group='violet')
    i.add(star(262,86,46,20,5,-100),'gold',group='gold'); return i
def firewave():
    """a breaking wave made of fire"""
    i=Icon(focus=(330,250))
    i.add(P("M8 496C40 440 30 400 10 356C54 366 76 350 80 300C84 262 70 236 44 208C96 206 122 178 134 140C142 112 132 88 116 62C168 72 196 58 230 34C300 -10 420 6 474 80C504 124 510 170 494 222C478 200 460 190 436 192C452 226 446 254 424 282C410 246 384 236 352 246C312 260 304 330 350 372C390 406 450 400 502 356L502 496Z"),['flame','ruby','ruby','wine'],[line((60,300),(180,250),(310,300)),line((120,130),(220,170),(330,260)),line((230,20),(310,90),(380,250)),line((10,400),(150,400),(340,370)),line((390,0),(420,90),(500,190))],group='ruby')
    i.add(P("M90 496C130 420 110 380 128 320C146 270 178 250 186 186C240 190 260 150 262 90C330 60 410 80 440 140C400 136 380 160 378 196C330 196 300 220 284 260C262 330 300 400 370 420C420 432 470 420 502 402L502 496Z"),['gold','amber','amber','flame'],[line((120,390),(210,370),(300,370)),line((180,220),(250,230),(300,260)),line((280,70),(320,140),(370,200))],group='amber')
    i.add(P("M176 496C200 440 170 400 196 340C220 300 226 280 232 226C270 226 296 206 316 160C350 170 360 176 350 200C300 210 260 260 254 320C250 390 300 440 380 456C430 464 470 460 502 446L502 496Z"),['cream','straw','gold'],[line((180,380),(230,360),(290,370)),line((300,496),(310,450),(330,420))],group='gold')
    for x,y,s,r in((436,318,62,40),(480,262,44,20)): i.put(flamelet(),x,y,s*1.5,r,cuts=False)
    return i
def openbook():
    i=Icon(focus=(256,200))
    i.put(book(cover=('ruby','wine')),256,366,490)
    i.behind(P("M256 330L40 250C40 150 90 70 160 20C190 60 226 40 256 6C286 40 322 60 352 20C422 70 472 150 472 250Z"),['straw','gold','gold','amber','flame','flame'],rays(256,336,[-158,-139,-120,-101,-79,-60,-41,-22]),group='amber')
    i.put(star5(('cream','straw','gold')),256,176,190,10); i.put(spark(),112,120,74,cuts=False); i.put(spark(),404,130,64,cuts=False); return i
def overdrive():
    """a spell pushed past its limit: the core cracks and energy tears out"""
    i=Icon(focus=(250,262)); c=(250,262); q=lambda r,t:(c[0]+r*math.cos(math.radians(t)),c[1]+r*math.sin(math.radians(t)))
    R=[(-112,232,130),(-78,210,120),(-20,236,126),(14,220,122),(62,214,124),(100,240,126),(150,226,124),(186,240,126)]
    pts=[]
    for k,(t,r,v) in enumerate(R):
        n=R[(k+1)%8][0]+(360 if k==7 else 0); pts+=[q(r,t),q(v,(t+n)/2)]
    i.add(Polygon(pts),['pink','lilac','magenta','violet','purple','magenta','violet','purple'],rays(*c,[(R[k][0]+(R[(k+1)%8][0]+(360 if k==7 else 0)))/2 for k in range(8)]),group='violet')
    for t,L_,w in((-48,300,1.15),(40,262,.9),(126,262,.95),(-146,276,1.0)):
        z=lambda x,y:q(math.hypot(x,y*w),t+math.degrees(math.atan2(y*w,x)))
        i.add(Polygon([z(60,-38),z(L_*.62,-44),z(L_*.56,-10),z(L_,0),z(L_*.5,46),z(L_*.56,14),z(60,34)]),['straw','gold','amber'],[LineString([z(L_*.55,-60),z(L_*.53,60)])],group='gold')
    i.add(circ(*c,100),['gold','amber','amber','flame'],rays(*c,[20,80,140,200,260,320]),group='gold')
    i.add(circ(*c,74),['cream','cream','straw','straw'],[line((150,240),(222,246),(268,218),(360,232)),line((244,150),(268,218),(222,246)),line((222,246),(246,296),(226,360)),line((246,296),(298,306),(350,316))],group='cream')
    return i
def firering():
    """a pocket of safety in the middle of the evoker's fire"""
    i=Icon(focus=(256,250))
    for x,y,h,r,c in((150,330,330,-16,0),(362,330,330,16,0),(60,390,300,-22,1),(452,390,300,22,1)):
        i.put(flamelet((('flame','amber','straw'),('ruby','flame','gold'))[c]),x,y,h,r,flip=x<256,grip=True)
    i.add(circ(256,420,236,84),['gold','amber','flame','ruby'],rays(256,420,range(15,375,45)),group='amber'); i.add(circ(256,414,160,46),['cream','straw'],group='cream')
    i.put(figure('stand',tunic=('sky','azure','cobalt'),legs=('violet','purple'),skin=('peach','tan'),cloak=('violet','purple')),262,226,420,cuts=False)
    for x,h,r in((110,150,-8),(402,150,8)): i.put(flamelet(('ruby','amber','cream')),x,490,h,r,flip=x<256,grip=True)
    return i
def quillink():
    i=Icon(focus=(300,150))
    i.add(P("M208 330C196 230 260 130 350 70C400 38 450 16 504 6C500 70 480 100 452 120C466 122 474 122 484 118C464 170 430 196 392 206C404 212 414 212 426 208C390 268 300 330 208 330Z"),['ice','sky','azure','cobalt'],[line((190,380),(330,190),(510,0)),line((240,170),(290,200),(300,250)),line((320,86),(370,110),(380,146)),line((300,240),(340,270),(350,310)),line((390,130),(430,150),(470,150))],group='azure')
    i.add(tube([(150,404),(240,300),(360,176),(470,46)],[12,18,16,5]),'cream',group='cream')
    i.add(S([(74,344,1),(236,344,1),(240,376),(290,424),(278,500,1),(32,500,1),(20,424),(70,376)]),['lilac','violet','purple','purple'],[line((110,330),(96,420),(110,512)),line((200,330),(214,420),(200,512))],group='violet')
    i.add(S([(48,440,1),(110,428),(200,446),(262,436,1),(254,480,1),(56,480,1)]),['navy','indigo'],group='navy')
    i.add(S([(58,308,1),(252,308,1),(246,352,1),(64,352,1)]),['straw','gold','amber'],[L((120,300),(120,360)),L((190,300),(190,360))],group='gold')
    i.put(drop(('cream','violet','purple','indigo')),352,416,90,cuts=False); i.put(spark(),424,346,110,cuts=False); return i
def medal():
    i=Icon(focus=(220,150))
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(S([(170,250,1),(256,290,1),(230,506,1),(176,452,1),(104,476,1)])),['rose','ruby','ruby'] if not m else ['ruby','wine'],[f(line((214,260),(168,470))),f(line((110,380),(256,410)))],group='ruby')
    c=(256,200)
    g=unary_union([circ(c[0]+144*math.cos(math.radians(30*k-90)),c[1]+144*math.sin(math.radians(30*k-90)),45) for k in range(12)]+[circ(*c,140)])
    i.add(g,['sky','azure','azure','cobalt','cobalt'],rays(*c,range(-75,285,30)),group='azure')
    i.add(circ(*c,150),['aqua','teal','azure','cobalt','cobalt'],rays(*c,range(-54,306,72)),group='azure')
    i.put(star5(),256,194,270); return i
def ioun():
    """ioun stone: a pale green prism that circles the head"""
    i=Icon(focus=(230,190)); O=tilt(circ(256,270,236,84),-22); o=O.difference(tilt(circ(256,270,204,56),-22))
    i.add(o,['cream','straw','gold','amber'],rays(256,270,[-60,0,40,90,140,200,250]),group='gold')
    i.put(shard(('cream','mint','leaf','emerald','moss')),256,246,470,10)
    i.add(o.intersection(tilt(box(0,276,512,420),-22)),['gold','straw','gold','amber'],rays(256,270,[30,60,100,140,170]),group='gold')
    i.put(spark(),96,110,130,cuts=False); i.put(spark(),424,396,96,cuts=False); return i
def candle():
    i=Icon(focus=(262,150))
    i.behind(circ(262,160,158),['straw','gold','gold','amber','amber'],rays(262,170,range(-100,260,36)),group='amber')
    i.add(S([(150,290),(262,262),(374,290),(380,440,1),(262,470),(144,440,1)]),['cream','paper','straw','bone'],[line((210,250),(204,360),(210,480)),line((316,250),(322,360),(316,480))],group='cream')
    i.add(circ(262,294,106,26),'straw',group='cream')
    i.add(unary_union([tube([(166,300),(164,360),(166,392)],[34,36,44]),tube([(350,300),(354,340),(352,360)],[32,34,40])]),'cream',group='cream')
    i.put(flamelet(('flame','gold','cream')),262,292,290,grip=True)
    i.mark(tube([(262,300),(262,262),(268,240)],[12,11,8]))
    i.add(tube([(400,440),(470,396),(484,452),(420,486)],[24,26,26,24]),['gold','amber'],group='gold')
    i.add(S([(56,430,1),(130,446),(262,456),(394,446),(456,430,1),(420,494),(262,512),(104,494)]),['straw','gold','gold','amber'],[L((150,430),(170,512)),L((262,440),(262,520)),L((368,430),(350,512))],group='gold'); return i
def bigarrow(kind=None):
    """broad hunting head, thick shaft"""
    a=Part(); sl=kind=='slay'
    h=('cream','rose','ruby','wine') if sl else ('cream','ice','sky','azure'); f=('lilac','violet','purple') if sl else ('rose','ruby','wine')
    a.add(tube([(256,150),(256,560)],[34,34]),['wood','brown','wood','brown'] if not sl else ['bone','fur','bone'],across([(256,150),(256,560)],[.3,.5],60),group='wood')
    for m in(0,1):
        g=S([(250,410,1),(170,470),(160,600,1),(206,570),(250,590,1)]); q=(lambda z:AF.scale(z,-1,1,origin=(256,256))) if m else (lambda z:z); a.add(q(g),[f[m],f[m+1]],[q(L((150,540),(262,480)))],group=f[1])
        g=Polygon([(256,-20),(140,220),(166,226),(222,180),(256,190)]); a.add(q(g),[h[0],h[1]] if not m else [h[2],h[3]],[q(L((150,130),(262,90)))],group=h[1])
    a.add(tube([(224,206),(256,218),(288,206)],30),'gold')
    i=Icon(focus=(330,120)); i.put(a,256,256,600,45)
    if sl:
        i.put(skull(eyes='gold'),386,392,190,cuts=False); i.put(spark(('cream','rose','ruby','ruby')),130,130,130,cuts=False)
    else: i.put(spark(),150,120,120,cuts=False); i.put(spark(),410,330,84,cuts=False)
    return i
def glory(i,c=(256,250),R=(300,262),cols=('straw','gold','amber'),n=16,w=8.5,r0=80,ky=1.0):
    """broad pointed rays around whatever stands in front"""
    pt=lambda r,t:(c[0]+r*math.cos(math.radians(t)),c[1]+r*ky*math.sin(math.radians(t)))
    L_=[Polygon([pt(r0,t-w*2),pt(180,t-w),pt(R[k%2],t),pt(180,t+w),pt(r0,t+w*2)]) for k,t in enumerate([-90+360*k/n for k in range(n)])]
    g=unary_union(L_); i.behind(g,list(cols),rays(*c,[-90+360*(k+.5)/n for k in range(n)]),group=cols[1]); return i
# ============================================================ armour
PLATE=('cream','ice','steel','steel','slate','slate')
TORSO=[(256,112),(296,104),(330,62,1),(388,76,1),(384,140),(416,216,1),(402,300),(376,362,1),(256,384)]
def cuirass(i,cols=PLATE,trim=('gold','amber'),lines=None,neck=True):
    g=sym(TORSO); i.add(g,list(cols),lines or [line((256,90),(256,400)),line((90,230),(180,268),(256,250)),line((422,230),(332,268),(256,250)),line((110,320),(190,330),(256,318)),line((402,320),(322,330),(256,318))],group=cols[2])
    if neck: i.add(sym([(256,142),(306,130),(340,58,1),(316,52,1),(292,96),(256,108)]),list(trim),[L((256,90),(256,160))],group=trim[0])
    return g
def pauldron(i,cols=PLATE,trim='gold',n=3,out=0,cx=404,cy=120):
    """overlapping shoulder plates on both sides"""
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        for k in range(n)[::-1]:
            i.add(f(S([(cx-54+k*22,cy-46+k*30,1),(cx+10+k*20,cy-62+k*36),(cx+66+k*10+out,cy-6+k*44),(cx+74+k*6+out,cy+50+k*46,1),(cx+18+k*10,cy+40+k*42),(cx-46+k*24,cy+54+k*34,1)])),cols[min(len(cols)-1,k+(2 if m else 0))],group=cols[2])
        if trim: i.add(f(S([(cx-62,cy-50,1),(cx-34,cy-62,1),(cx-24,cy),(cx-34,cy+58,1),(cx-62,cy+54,1),(cx-52,cy)])),trim,group='gold')
def faulds(i,cols=PLATE,y=366,n=3,w=128,belt='gold'):
    for k in range(n)[::-1]:
        Y=y+k*40; W=w+k*14
        i.add(sym([(256,Y+10),(256+W-8,Y-6,1),(256+W+8,Y+48,1),(256,Y+66)]),[cols[min(k+1,len(cols)-1)],cols[min(k+3,len(cols)-1)]],[line((256+(26 if k%2 else -26),Y-20),(256+(30 if k%2 else -30),Y+80))],group=cols[2])
    if belt: i.add(sym([(256,y+2),(256+w-6,y-14,1),(256+w,y+16,1),(256,y+32)]),['gold','amber'],[L((200,y-20),(200,y+50)),L((312,y-20),(312,y+50))],group='gold')
def heavy(cols=PLATE,trim=('gold','amber'),gemc=None,plume=('rose','ruby','wine')):
    """the full knight: visored helm, breastplate, shoulders, skirt of lames"""
    i=Icon(focus=(190,20)); cuirass(i,cols,trim); faulds(i,cols,360,2); pauldron(i,cols,trim[0],3,14,398,124)
    if gemc: i.add(Polygon([(256,196),(292,240),(256,298),(220,240)]),gemc,[L((200,240),(312,240)),L((256,180),(256,310))],group=gemc[1])
    i.add(sym([(256,-128),(300,-150),(330,-110),(322,-30),(256,-10)]),list(plume),[line((256,-160),(256,20))],group=plume[1])
    i.add(sym([(256,-96),(318,-78),(352,-10),(350,70),(318,120),(256,146,1)]),['cream',cols[1],cols[2],cols[4]],[line((256,-100),(256,20)),line((130,60),(200,36),(256,30)),line((382,60),(312,36),(256,30))],group=cols[2])
    i.add(sym([(256,4),(346,-14,1),(346,32,1),(256,46)]),'night',group='night'); i.add(sym([(256,-104),(272,-96),(270,70),(256,128,1)]),trim[0],[L((230,20),(290,20))],group=trim[0])
    for x in(200,220,292,312): i.mark(circ(x,82 if x in(200,312) else 98,9))
    return i
def fine(cols,stones=0,ray=('straw','gold','amber'),trim=('gold','amber')):
    """a breastplate that shines by itself"""
    i=Icon(focus=(230,150)); g=cuirass(i,cols,trim,lines=[line((256,90),(256,400)),line((110,190),(190,300),(256,340)),line((402,190),(322,300),(256,340)),line((190,60),(200,180),(150,250)),line((322,60),(312,180),(362,250))]); faulds(i,cols,360,2,122)
    xs={0:[],1:[(256,214)],2:[(206,206),(306,206)],3:[(256,182),(200,252),(312,252)]}[stones]
    for x,y in xs: i.add(star(x,y,54 if stones<3 else 46,21 if stones<3 else 18,5),'straw' if x<300 else 'gold',group='gold')
    if not xs: i.add(star(256,218,74,26,4),['cream','gold'],rays(256,218,[0,90,180,270]),group='gold')
    glory(i,(256,240),(286,250),ray); return i
def splint(steel=PLATE,cloth=('copper','leather','brown'),glow=False):
    """long steel splints riveted on leather"""
    i=Icon(focus=(190,140)); G=sym([(256,96),(304,90),(330,50,1),(384,62,1),(388,130),(404,230),(396,330),(430,480,1),(256,500)])
    i.add(G,list(cloth),[line((256,80),(256,512)),line((90,330),(256,346),(420,330))],group=cloth[1])
    for k,x in enumerate((-116,-70,-23,23,70,116)):
        c=steel[min(len(steel)-1,(0,1,0,2,3,4)[k])]; top=150 if abs(x)<30 else 122 if abs(x)<80 else 160
        i.add(S([(256+x-19,top+8),(256+x,top),(256+x+19,top+8),(256+x+18,320,1),(256+x-18,320,1)]),c,group=steel[2])
        X=x*1.16; i.add(S([(256+x-19,362,1),(256+x+19,362,1),(256+X+22,466),(256+X,482),(256+X-22,466)]),steel[min(len(steel)-1,(1,0,1,3,4,5)[k])],group=steel[2])
        for y in(170 if abs(x)<100 else 186,296): i.mark(circ(256+x,y,7))
    i.add(sym([(256,322),(390,308,1),(396,348,1),(256,364)]),['gold','amber'],[L((206,300),(206,380)),L((306,300),(306,380))],group='gold')
    pauldron(i,steel,'gold',2)
    if glow:
        glory(i,(256,270),(330,300),('cream','straw','gold','amber'),14,9)
    return i
def weak():
    """cursed plate: cracked open over the heart, arrow in the hole"""
    i=Icon(focus=(170,130)); cuirass(i,('fog','stone','stone','rock','rock','storm'),('leather','brown'),[line((256,90),(270,200),(240,300),(262,400)),line((90,230),(200,250),(256,240)),line((422,230),(332,268),(256,250)),line((110,330),(190,300),(256,318)),line((402,310),(322,340),(256,318))])
    faulds(i,('stone','stone','rock','rock','storm'),366,2,124,None)
    i.add(Polygon([(280,130),(296,190),(350,170),(330,226),(388,250),(330,268),(348,330),(296,300),(262,380),(256,296),(196,310),(232,260),(190,214),(250,222)]),['rose','ruby','ruby','wine'],rays(286,250,[-80,0,70,150,215]),group='ruby')
    i.add(circ(288,250,40,36),'night',group='night')
    a=Icon(); i.put(arrow(('cream','ice','azure'),('wood','brown'),('violet','purple')),392,146,330,225)
    return i
def demon():
    """hell-forged plate: horned shoulders, a fanged face on the chest"""
    i=Icon(focus=(230,170)); R=('rose','ruby','ruby','wine','wine')
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        i.add(f(tube([(380,130),(452,110),(480,50),(456,-10)],[64,54,34,4])),['bone','cream'] if not m else ['bone','straw'],[f(l) for l in across([(380,130),(452,110),(480,50),(456,-10)],[.35,.66],90)],group='cream')
        i.add(f(tube([(400,220),(462,226),(500,190)],[50,36,4])),'bone',group='cream')
        for y in(330,404): i.add(f(tube([(350,y),(410,y+6),(450,y-26)],[44,30,4])),'bone' ,group='cream')
    cuirass(i,R,('amber','flame'),[line((256,90),(256,170)),line((60,210),(170,200),(256,160)),line((452,210),(342,200),(256,160)),line((90,330),(170,350),(200,400)),line((422,330),(342,350),(312,400))])
    for k in range(3)[::-1]:
        Y=366+k*42; i.add(sym([(256,Y+34),(330,Y+4),(388-k*14,Y-14,1),(384-k*20,Y+40,1),(330-k*6,Y+48),(256,Y+88-k*4,1)]),[('ruby','ruby','wine')[k],'wine'],[L((256,Y),(256,Y+100))],group='ruby')
    pauldron(i,('rose','ruby','wine','wine','wine'),'amber',2)
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        i.add(f(Polygon([(272,236),(350,190),(338,236),(296,256)])),'gold',group='gold'); i.mark(f(circ(314,228,9,13)))
    i.add(sym([(256,284),(300,276),(346,264,1),(330,322),(296,352),(256,360)]),'night',group='night')
    for x in(196,236,276,316): i.add(Polygon([(x-15,276 if 200<x<310 else 270),(x+15,276 if 200<x<310 else 270),(x,322)]),'cream',group='cream')
    return i
def dragonscale(c=('rose','ruby','ruby','wine'),trim=('straw','gold','amber'),eye_='gold'):
    i=Icon(focus=(180,140)); G=sym([(256,120),(306,108),(334,56,1),(394,74,1),(394,150),(410,250),(388,350),(420,474,1),(340,490),(256,512,1)])
    n=0; W=68
    i.add(G,c[-1],group=c[1])
    for r in range(8)[::-1]:
        y=66+r*52
        for k in range(-1,6):
            x=256+(k-2)*W+(W/2 if r%2 else 0); s=S([(x-W/2,y,1),(x+W/2,y,1),(x+W/2,y+40),(x,y+84,1),(x-W/2,y+40)]).intersection(G)
            if s.area<500: continue
            t=min(.999,max(0,(math.hypot(x-150,y-90)/430)+(.12 if (r+k)%3==0 else -.04))); i.add(s,c[int(t*len(c))],group=c[1])
    i.add(sym([(256,164),(310,150),(346,60,1),(320,50,1),(290,102),(256,118)]),list(trim[:2]),[L((256,100),(256,190))],group='gold')
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        i.add(f(S([(356,46,1),(420,36),(506,0,1),(484,70),(512,120,1),(474,140),(486,206,1),(436,190),(392,216,1),(388,120)])),[c[0],c[1]] if not m else [c[1],c[2]],[f(line((356,60),(430,100),(500,126))),f(line((360,120),(420,140),(480,200)))],group=c[1])
        i.add(f(S([(344,50,1),(376,46,1),(396,120),(398,222,1),(370,200),(368,120)])),trim[1] if m else trim[0],group='gold')
    i.add(circ(256,166,33),trim[1],group='gold'); i.add(circ(256,166,18),eye_,group=eye_)
    return i
def dwarf():
    """gold-ridged helm, braided copper beard, broad plates on the shoulders"""
    i=Icon(focus=(200,130))
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        for k in(2,1,0): i.add(f(S([(330+k*6,330+k*44,1),(420,318+k*40),(498,390+k*36),(508,446+k*22,1),(420,410+k*40),(330,404+k*40,1)])),PLATE[(1,2,3)[k]+m],group='steel')
        i.add(f(S([(338,326,1),(420,300),(500,372),(508,410,1),(420,350),(336,362,1)])),'gold' if not m else 'amber',group='gold')
    i.add(sym([(256,250),(370,250,1),(390,330),(368,410),(330,450),(310,506,1),(256,470)]),['amber','flame','flame','copper','leather'],[line((256,250),(256,520)),line((190,260),(200,380),(230,500)),line((322,260),(312,380),(282,500)),line((120,350),(170,370),(190,480)),line((392,350),(342,370),(322,480))],group='copper')
    i.add(sym([(256,214),(360,214),(356,290),(256,320)]),['peach','tan'],group='peach')
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        i.add(f(tube([(256,322),(300,318),(346,344),(372,330)],[34,46,30,4])),'gold' if not m else 'amber',group='amber'); i.mark(f(circ(306,264,14,12)))
        i.add(f(S([(334,216,1),(398,216,1),(404,300),(376,384,1),(350,330),(346,280)])),['ice','steel'] if not m else ['steel','slate'],[f(L((330,296),(420,290)))],group='steel')
        i.add(f(S([(206+100,424,1),(206+144,414,1),(352,446,1),(308,456,1)])),'gold',group='gold')
    i.add(sym([(256,18),(330,34),(394,110),(404,210,1),(256,196)]),['cream','ice','steel','slate'],[line((90,130),(180,120),(256,120)),line((422,130),(332,120),(256,120))],group='steel')
    i.add(sym([(256,164),(330,170),(412,186,1),(416,238,1),(330,226),(256,220)]),['straw','gold','gold','amber'],[L((180,150),(176,250)),L((332,150),(336,250))],group='gold')
    i.add(sym([(256,2),(284,12),(286,170),(280,310,1),(256,326,1)]),['straw','amber'],[L((220,90),(300,90)),L((256,180),(256,340)),L((220,194),(300,194))],group='gold')
    for x in(146,206,306,366): i.mark(circ(x,200,9))
    return i
def mailshirt(cols=('cream','ice','steel','steel','slate'),arc='slate',trim=('ruby','wine'),leafy=False):
    """short shirt of rings, short sleeves"""
    i=Icon(focus=(180,130)); G=sym([(256,112),(300,100),(330,44,1),(420,66),(478,140),(508,232,1),(414,262,1),(392,206),(392,330),(410,440,1),(256,458)])
    i.add(G,list(cols),[line((256,90),(256,480)),line((128,150),(130,210),(116,300)),line((384,150),(382,210),(396,300)),line((90,280),(256,300),(420,280))],group=cols[2])
    ringarcs(i,G,arc,48,38,9,120)
    i.add(sym([(256,150),(316,134),(352,48,1),(322,34,1),(290,92),(256,106)]),list(trim),[L((256,90),(256,170))],group=trim[0])
    for m in(0,1):
        f=(lambda g:g) if m else mirror; i.add(f(S([(408,236,1),(498,208,1),(512,250,1),(422,282,1)])),trim[m],group=trim[0])
    i.add(sym([(256,430),(330,428),(404,412,1),(424,470,1),(390,500,1),(356,474,1),(324,508,1),(290,480,1),(256,512,1)]),[trim[0],trim[0],trim[1]],[L((190,400),(196,520)),L((322,400),(318,520))],group=trim[0])
    if leafy: i.put(leaf(('cream','mint','leaf','emerald')),256,196,120,0); i.put(spark(),96,60,90,cuts=False); i.put(spark(),436,356,104,cuts=False)
    return i
def ringmail():
    """leather coat with big steel rings sewn on"""
    i=Icon(focus=(180,130)); G=sym([(256,112),(300,100),(330,44,1),(410,60),(470,130),(500,240,1),(410,264,1),(392,206),(388,330),(424,486,1),(256,506)])
    i.add(G,['copper','leather','leather','brown'],[line((256,90),(256,520)),line((128,150),(130,210),(116,300)),line((384,150),(382,210),(396,300))],group='leather')
    for r,(y,xs) in enumerate(((176,(-96,96)),(240,(-52,52)),(300,(-98,0,98)),(420,(-118,-40,40,118)))):
        for x in xs: i.add(circ(256+x,y,36).difference(circ(256+x,y,17)),'cream' if x<0 and y<310 else 'ice' if x<30 else 'steel',group='steel')
    for x in(-176,176): i.add(circ(256+x,176,34).difference(circ(256+x,176,16)),'cream' if x<0 else 'steel',group='steel')
    i.add(sym([(256,346),(390,332,1),(394,372,1),(256,388)]),['ruby','wine'],group='ruby'); i.add(box(226,340,286,394).difference(box(243,356,269,378)),'gold',group='gold')
    i.add(sym([(256,148),(312,134),(348,50,1),(322,36,1),(290,92),(256,106)]),['umber','brown'],[L((256,90),(256,160))],group='brown'); return i
def leather(stud=False):
    i=Icon(focus=(180,130)); c=('copper','copper','leather','leather','brown') if not stud else ('tan','leather','brown','brown','umber')
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        i.add(f(S([(372,56,1),(440,70),(488,140),(494,214,1),(404,196,1)])),c[m+1],[f(line((370,110),(440,130),(500,160)))],group=c[2])
    for k,x in enumerate((-126,-64,0,64,126)): i.add(S([(256+x-33,372,1),(256+x+33,372,1),(256+x*1.12+33,470),(256+x*1.12,502,1),(256+x*1.12-33,470)]),c[(1,2,1,3,4)[k]],group=c[2])
    G=sym([(256,124),(296,112),(326,48,1),(396,58,1),(388,130),(408,220,1),(396,300),(376,374,1),(256,388)])
    i.add(G,list(c),[line((160,40),(196,210),(190,400)),line((352,40),(316,210),(322,400)),line((90,260),(190,250),(256,262)),line((422,260),(322,250),(256,262)),L((256,250),(256,400))],group=c[2])
    i.add(S([(226,118,1),(286,118,1),(276,262,1),(236,262,1)]),'cream' if not stud else 'violet',group='cream' if not stud else 'violet')
    for y in(146,188,230): i.mark(tube([(222,y),(290,y+22)],9),'#643420' if not stud else '#ffc93c'); i.mark(tube([(290,y),(222,y+22)],9),'#643420' if not stud else '#ffc93c')
    i.add(sym([(256,348),(384,334,1),(388,382,1),(256,396)]),['umber','cocoa'] if not stud else ['purple','violet'],group='umber' if not stud else 'purple'); i.add(box(220,336,292,404).difference(box(240,354,272,386)),['straw','gold'],[L((256,320),(256,420))],group='gold')
    if stud:
        for x,y in((-70,150),(-110,214),(-52,306),(-120,310)): [i.add(circ(256+s*x,y,17),'cream' if s>0 else 'straw',group='gold') for s in(1,-1)]
        i.put(spark(),428,300,120,cuts=False); i.put(spark(),76,300,84,cuts=False)
    else:
        for m in(0,1):
            f=(lambda g:g) if m else mirror; i.add(f(S([(330,66,1),(366,60,1),(380,186,1),(344,192,1)])),'umber',group='umber'); i.add(f(circ(360,150,16)),'gold',group='gold')
    return i
def hauberk(cols=('cream','ice','steel','steel','slate'),arc='storm',cloth=('ruby','ruby','wine'),mith=False):
    """long mail coat with its hood"""
    i=Icon(focus=(190,110))
    G=sym([(256,120),(330,124),(410,150),(462,230),(498,344,1),(420,372,1),(384,280),(384,380),(420,496,1),(276,496,1),(256,420,1)])
    i.add(G,list(cols),[line((256,90),(256,480)),line((136,200),(136,270),(116,350)),line((376,200),(376,270),(396,350)),line((90,400),(256,390),(420,400))],group=cols[1]); ringarcs(i,G,arc,46,38,9,170,520)
    H=sym([(256,2),(320,26),(346,100),(352,160),(410,206,1),(330,238),(256,262,1)]); i.add(H,[cols[0],cols[1],cols[1],cols[3]],[line((256,0),(256,60)),line((100,190),(190,170),(210,120)),line((412,190),(322,170),(302,120))],group=cols[1]); ringarcs(i,H.difference(circ(256,116,70,80)),arc,42,34,9,20,250)
    i.add(circ(256,112,56,66),'night',group='night')
    if not mith: i.add(sym([(256,336),(306,336,1),(316,470,1),(256,452)]),list(cloth),[L((256,300),(256,500))],group='ruby'); i.add(sym([(256,318),(384,308,1),(386,350,1),(256,360)]),list(cloth[1:]),group='ruby'); i.add(box(226,308,286,370).difference(box(244,326,268,352)),'gold',group='gold')
    else: i.add(sym([(256,318),(384,308,1),(386,346,1),(256,356)]),['straw','gold'],[L((206,300),(206,370)),L((306,300),(306,370))],group='gold'); i.put(gem(),256,336,74,cuts=False); i.put(star5(),256,268,80,cuts=False); i.put(spark(),86,96,120,cuts=False); i.put(spark(),430,70,84,cuts=False)
    for m in(0,1):
        f=(lambda g:g) if m else mirror; i.add(f(S([(414,348,1),(494,322,1),(510,362,1),(426,392,1)])),'gold' if not m else 'amber',group='gold')
    return i
def etherplate():
    """a suit of plate whose lower half is only mist"""
    i=Icon(focus=(256,60)); p=[(262,300),(300,400),(220,470),(120,480),(70,420)]
    i.add(tube([(330,320),(400,400),(380,470),(300,508)],[90,70,44,4]),['sky','violet'],across([(330,320),(400,400),(380,470),(300,508)],[.5],160),group='violet')
    i.add(tube(p,[236,170,100,56,4]),['aqua','lilac','lilac','violet','purple'],across(p,[.3,.5,.72],260,.12)+[line((250,300),(290,400),(210,460))],group='lilac')
    g=sym([(256,112),(296,104),(330,62,1),(388,76,1),(388,140),(404,216),(376,300),(340,340),(300,330),(256,364,1)]); i.add(g,['cream','ice','ice','aqua','sky'],[line((256,90),(256,400)),line((90,230),(180,268),(256,250)),line((422,230),(332,268),(256,250))],group='ice')
    pauldron(i,('cream','ice','aqua','sky','azure'),'violet',3,10)
    i.add(sym([(256,-60),(316,-44),(352,24),(346,110),(306,158),(256,182,1)]),['cream','ice','aqua','sky'],[line((256,-60),(256,40)),line((256,90),(256,190)),line((130,120),(210,112),(256,120)),line((382,120),(302,112),(256,120))],group='ice')
    i.add(sym([(256,52),(342,34,1),(340,88),(256,100)]),'night',group='night')
    for x in(216,296): i.add(circ(x,68,19,14),'gold',group='gold')
    i.add(tube([(256,-30),(230,-90),(160,-120),(90,-90)],[50,60,48,4]),['lilac','violet','purple'],across([(256,-30),(230,-90),(160,-120),(90,-90)],[.35,.65],120),group='violet'); return i
# ============================================================ shields
def roundshield(field=('wood','copper','brown','leather','umber'),rim=('cream','steel','steel','slate'),stones=0,boss=('straw','gold','amber')):
    i=Icon(focus=(180,150)); c=(256,256); i.add(circ(*c,246),list(rim),rays(*c,range(0,360,45)),group='steel')
    i.add(circ(*c,196),list(field),[bow((x,40),(x,470),k) for x,k in((132,.03),(196,.015),(256,0),(316,-.015),(380,-.03))],group=field[1])
    for k in range(8):
        t=math.radians(45*k+22.5); i.mark(circ(256+221*math.cos(t),256+221*math.sin(t),10),'#fff3d2')
    if stones:
        for k in range(stones):
            t=math.radians(-90+360*k/stones); x,y=256+128*math.cos(t),256+128*math.sin(t); i.add(star(x,y,58,24,5),'straw' if k!=1 else 'gold',group='gold')
    else:
        i.add(box(58,226,454,286).intersection(circ(*c,196)),['steel','slate'],[L((160,200),(160,300)),L((352,200),(352,300))],group='steel'); [i.mark(circ(x,256,9)) for x in(96,134,378,416)]
    i.add(circ(*c,76),['gold','amber','gold','amber'],rays(*c,[45,135,225,315]),group='gold'); i.add(circ(*c,50),['cream','ice','steel'],[bow((190,270),(320,240),.15)],group='steel'); return i
def lure():
    """arrows bend toward this shield and cannot miss it"""
    i=Icon(focus=(190,290)); i.put(shield(('pink','magenta','magenta','purple'),('violet','purple','violet','indigo'),None),200,300,420,-8)
    f=(194,284)
    for r,c in((112,['cream','straw']),(74,['rose','ruby']),(38,['cream'])): i.add(circ(*f,r),c*2,rays(*f,[45,135,225,315]) if r>40 else (),group=c[-1])
    for p in([(196,280),(236,170),(200,20)],[(206,286),(330,210),(420,60)],[(204,296),(340,310),(500,240)]):
        i.add(tube(p,[20,22,20]),['wood','brown'],across(p,[.55],60),group='wood'); (x0,y0),(x1,y1)=p[1:]; r=math.degrees(math.atan2(y1-y0,x1-x0)); r+=12*(1 if p[0][0]==196 else -1 if p[0][0]==206 else -1)
        for m in(1,-1):
            g=Polygon([(-96,0),(-60,-40*m),(34,-46*m),(4,0)]); i.add(AF.translate(AF.rotate(g,r,origin=(0,0)),x1,y1),'lime' if m==1 else 'emerald',group='leaf')
    return i
# ============================================================ bottles
def bottle(B,neck,liquid,lq=(),level=None,glass=('ice','aqua','sky','azure'),gl=(),empty='navy',wall=30,cork=('wood','brown'),lip='gold',shine=None,group=None):
    """body shape B, neck (x0,x1,y0,y1); level: height of the liquid (None = full)"""
    a=Part(); x0,x1,y0,y1=neck; G=unary_union([B,box(x0,y0,x1,y1)]).buffer(9).buffer(-9); g=group or liquid[len(liquid)//2]
    if cork: a.add(S([(x0-2,y0-66,1),(x1+2,y0-66,1),(x1-8,y0+6,1),(x0+8,y0+6,1)]),list(cork),[L(((x0+x1)/2+8,y0-90),((x0+x1)/2+4,y0+20))],group='wood')
    c=B.centroid; a.add(G,list(glass),list(gl) or [L((x0-60,y1-14),(x1+60,y1-14)),*rays(c.x,c.y,[25,95,165,-30,-150])],group=glass[1])
    I=B.buffer(-wall-6).buffer(6); K=I
    if level: a.add(I,empty,group=empty); x=c.x; K=I.intersection(S([(x-300,level,1),(x-130,level-12),(x-60,level+8),(x+30,level-10),(x+110,level+8),(x+300,level-6,1),(x+300,900,1),(x-300,900,1)]))
    a.add(K,list(liquid),list(lq),group=g)
    if lip: a.add(tube([(x0-14,y0),(x1+14,y0)],34),[lip,'amber'] if lip=='gold' else lip,[L(((x0+x1)/2+10,y0-30),((x0+x1)/2+10,y0+30))],group='gold')
    a.inside=I
    if shine: a.add(tube(shine,[8,18,18,8] if len(shine)==4 else [8,18,8]),'cream',group=g)
    return a
def show(part,rot=0,focus=(190,190)): i=Icon(focus=focus); i.put(part,256,256,470,rot); return i
def sharpoil():
    """a flask of golden oil, a keen blade stands in it"""
    a=Part(); a.put(sword(('cream','ice','sky','azure'),('straw','gold'),'ruby'),256,196,520,180)
    B=S([(256,250),(384,280),(440,380),(396,490),(300,520),(212,520),(116,490),(72,380),(128,280)])
    b=bottle(B,(196,316,190,270),['gold','amber','amber','bronze'],[line((60,420),(180,400),(256,410),(330,400),(460,420))],glass=('cream','ice','aqua','sky'),cork=None); a.put(b,256,360,400)
    a.add(Polygon([(222,300),(290,300),(290,436),(256,492),(222,436)]),['ice','azure'],[L((256,280),(256,500))],group='sky')
    i=show(a,24,(200,300)); i.put(spark(),70,130,120,cuts=False); i.put(spark(),440,440,90,cuts=False) if 0 else None; return i
def square(liquid=('cream','ice','aqua','teal'),kind=None):
    B=S([(150,210,1),(362,210,1),(424,270,1),(424,470,1),(390,506,1),(122,506,1),(88,470,1),(88,270,1)])
    gl=[L((150,170),(362,170)),L((60,250),(190,330)),L((452,250),(322,330)),L((60,400),(200,390)),L((452,400),(312,390)),L((256,440),(256,520))]
    if kind=='oil': a=bottle(B,(196,316,110,220),('straw','gold','gold','amber','flame'),[line((240,250),(250,380),(236,520)),line((60,400),(250,380),(460,410))],320,gl=gl,empty='cocoa',glass=('cream','ice','aqua','sky'),shine=[(140,300),(132,360),(142,430)],cork=('ruby','wine')); a.put(flamelet(),256,410,150)
    elif kind=='inv':
        a=bottle(B,(196,316,110,220),('cream','ice','fog','lilac','violet'),[line((90,300),(256,330),(430,280)),line((240,230),(256,330),(240,520)),line((256,330),(430,440))],gl=gl,glass=('ice','lilac','lilac','violet'),lip='lilac',cork=('lilac','violet'))
        a.put(eye(('sky','azure'),'round',('lilac','violet'),'cream'),256,372,236); 
    else: a=bottle(B,(196,316,110,220),liquid,[line((60,350),(220,370),(460,300)),line((230,230),(220,370),(250,520)),line((220,370),(430,480))],gl=gl,glass=('cream','aqua','teal','petrol'),shine=[(140,290),(132,360),(142,440)])
    i=show(a,18 if kind!='inv' else 0)
    if kind=='inv': i.put(spark(),96,130,130,cuts=False); i.put(spark(),424,120,96,cuts=False)
    return i
def resist():
    """goblet-footed bottle, a shield floats in the draught"""
    B=S([(256,170),(376,200),(440,300),(392,410),(300,452),(212,452),(120,410),(72,300),(136,200)])
    a=Part(); a.add(S([(216,440,1),(296,440,1),(300,474),(392,500,1),(392,522,1),(120,522,1),(120,500,1),(212,474)]),['gold','amber'],[L((256,430),(256,530))],group='gold')
    b=bottle(B,(206,306,90,190),('lilac','violet','violet','purple','indigo'),rays(256,316,[-60,20,90,160,-120])); a.put(b,256,240,440); a.put(shield(('cream','straw','gold','amber'),('sky','azure','azure','cobalt'),None),256,312,210)
    a.put(spark(('cream',)*4),256,304,90); return show(a)
def fizz():
    """acid boils over"""
    B=S([(206,190,1),(306,190,1),(440,440),(420,500),(92,500),(72,440)])
    a=bottle(B,(204,308,110,240),('straw','lime','leaf','leaf','emerald'),[line((60,420),(230,400),(460,430)),line((240,290),(230,400),(250,520)),line((230,400),(400,300))],316,gl=[L((180,220),(330,220)),L((90,330),(200,360)),L((420,330),(312,360)),L((256,450),(256,520))],empty='moss',cork=None,lip='gold',shine=[(200,320),(160,390),(140,440)])
    for x,y,r in((306,370,16),(216,450,18),(330,452,14)): a.add(circ(x,y,r),'cream',group='leaf')
    i=Icon(focus=(250,120)); i.put(a,226,320,390,16)
    F=[(290,94,58),(236,60,50),(360,66,46),(214,122,40),(346,130,42),(300,36,46)]; g=unary_union([circ(*z) for z in F]).buffer(6).buffer(-6)
    i.add(g,['cream','straw','lime','lime'],[line((190,90),(262,96),(300,60),(300,-20)),line((262,96),(300,140),(300,190)),line((300,60),(350,100),(420,90))],group='lime')
    i.add(tube([(372,120),(404,170),(400,220)],[34,26,40]),['lime','leaf'],[L((370,176),(430,170))],group='lime')
    for x,y,r in((438,40,26),(452,110,18),(150,40,24),(130,96,16)): i.add(circ(x,y,r),'lime' if r<20 else 'cream',group='lime')
    return i
def snowbottle():
    a=bottle(circ(256,330,190),(206,306,86,190),('ice','sky','azure','cobalt','cobalt'),rays(256,330,[0,60,120,180,240,300]),glass=('cream','ice','sky','azure'),lip='ice',cork=('sky','cobalt'),wall=26)
    a.put(snowflake(('cream','ice','ice')),256,330,300); 
    i=show(a,-26); 
    return i
def firebottle():
    """alchemist's fire: a burning rag in the neck"""
    B=S([(256,196),(380,236),(440,340),(400,460),(300,510),(212,510),(112,460),(72,340),(132,236)])
    a=Part(); a.put(flame(('flame','flame','ruby','ruby'),('gold','amber','amber'),('cream','straw')),262,0,330)
    b=bottle(B,(204,308,150,230),('gold','amber','flame','ruby'),[line((60,400),(180,380),(330,400),(460,370)),line((210,220),(180,390),(220,520)),line((330,220),(330,400),(300,520))],glass=('cream','ice','aqua','sky'),cork=('bone','fur')); a.put(b,256,310,430); a.put(flamelet(('wine','flame','straw')),256,350,210); return show(a,-14,(220,240))
def forcebottle():
    """a ball of pure force held in a bottle with two ears"""
    a=Part()
    for m in(0,1):
        p=[(300,120),(380,110),(410,180),(360,230)]; f=(lambda g:g) if m else mirror; a.add(f(tube(p,[24,26,26,24])),'gold' if not m else 'amber',group='gold')
    b=bottle(Polygon([(256+196*math.cos(math.radians(60*k+30)),330+196*math.sin(math.radians(60*k+30))) for k in range(6)]).buffer(-20).buffer(20),(212,300,84,200),('lilac','violet','violet','purple','purple','indigo'),rays(256,330,[-90,-30,30,90,150,210]),gl=[L((150,170),(362,170)),*rays(256,330,[0,60,120,180])],glass=('cream','lilac','sky','azure'),cork=('violet','purple')); a.l+=b.l
    a.add(star(256,330,150,44,4),['cream','straw','gold','amber'],rays(256,330,[-90,0,90,180]),group='gold'); a.add(circ(256,330,30),'cream',group='gold'); return show(a)
def boltjar():
    B=S([(140,150,1),(372,150,1),(420,200),(420,470),(380,510,1),(132,510,1),(92,470),(92,200)])
    a=bottle(B,(150,362,110,190),('sky','azure','azure','cobalt','cobalt'),rays(256,330,[-130,-50,30,130,190]),gl=[L((60,300),(130,300)),L((452,340),(382,340)),L((60,440),(130,430)),L((256,470),(256,530))],cork=None,lip=None,wall=28)
    a.add(S([(118,60,1),(394,60,1),(400,132,1),(112,132,1)]),['straw','gold','amber','brown'],[L((180,40),(180,150)),L((256,40),(256,150)),L((332,40),(332,150))],group='gold')
    b=Part(); a.put(bolt(),256,330,330,8); return show(a,8)
def shadowjar():
    """death in a coffin-shaped phial"""
    B=Polygon([(186,160),(326,160),(436,270),(350,512),(162,512),(76,270)]).buffer(-8).buffer(8)
    a=bottle(B,(204,308,100,190),('lime','leaf','emerald','petrol','purple','indigo'),rays(256,300,[-150,-30,40,75,105,140]),gl=[L((160,160),(352,160)),L((60,350),(160,320)),L((452,350),(352,320)),L((256,470),(256,530)),L((80,220),(170,260)),L((432,220),(342,260))],glass=('cream','lilac','violet','purple'),cork=('umber','cocoa'))
    for m in(0,1):
        p=[(300,470),(350,400),(330,340)]; f=(lambda g:g) if m else mirror; a.add(f(tube(p,[40,34,6])),'violet' if m else 'lilac',group='violet')
    a.put(skull('lime'),256,316,214); return show(a)
def vial(kind=None):
    """slender phial on its side"""
    B=S([(200,150,1),(312,150,1),(322,300),(318,440),(256,512),(194,440),(190,300)]); c=('lime','leaf','leaf','emerald','moss') if kind else ('cream','ice','aqua','teal','petrol')
    a=bottle(B,(204,308,96,190),c,[bow((150,350),(360,330),.1),bow((150,430),(360,420),.1),line((262,230),(250,340),(262,520))],250,glass=('cream','ice','aqua','teal'),gl=[L((160,200),(352,200)),L((160,330),(232,330)),L((352,330),(280,330)),L((160,450),(226,430)),L((352,450),(286,430))],wall=22,empty='navy' if not kind else 'moss',cork=('wood','brown') if not kind else ('violet','purple'))
    i=Icon(focus=(200,200)); i.put(a,256,256,560,40)
    if kind: i.put(skull(),388,374,200,cuts=False); i.put(drop(('cream','lime','leaf','emerald')),120,130,120,cuts=False)
    else: i.put(spark(),130,130,130,cuts=False); i.put(spark(),390,390,130,cuts=False)
    return i
def madness():
    """the bottle looks back"""
    B=S([(256,180),(330,200),(440,300),(400,430),(330,500,1),(300,480),(256,512,1),(212,480),(182,500,1),(112,430),(72,300),(182,200)])
    a=bottle(B,(212,300,96,200),('rose','magenta','magenta','violet','purple'),rays(256,330,range(-60,300,60)),glass=('cream','pink','lilac','violet'),cork=('violet','purple'))
    for k in range(5):
        t=72*k-80; q=lambda r,o:(256+r*math.cos(math.radians(t+o)),334+r*math.sin(math.radians(t+o))); a.add(tube([q(50,0),q(96,26),q(134,70)],[40,40,4]),'pink' if k%2 else 'lilac',group='pink')
    a.add(circ(256,334,76),'cream',group='cream'); a.add(circ(256,334,50),['lime','leaf','emerald'],rays(256,334,[0,120,240]),group='leaf'); a.mark(circ(256,334,24)); a.add(circ(240,318,12),'cream',group='cream'); return show(a,-12)
def sunbottle():
    """liquid daylight in an amphora"""
    a=Part()
    for m in(0,1):
        p=[(300,110),(400,100),(440,190),(392,270)]; f=(lambda g:g) if m else mirror; a.add(f(tube(p,[26,32,32,24])),['gold','amber'] if m else ['straw','gold'],[f(l) for l in across(p,[.5],70)],group='gold')
    B=S([(256,170),(360,200),(420,300),(370,420),(296,500),(216,500),(142,420),(92,300),(152,200)]); b=bottle(B,(206,306,90,190),('sky','azure','azure','cobalt'),rays(256,316,range(0,360,60)),glass=('cream','ice','sky','azure'),cork=('ruby','wine')); a.l+=b.l
    a.put(sun(),256,318,282); a.add(S([(190,490,1),(322,490,1),(346,526,1),(166,526,1)]),['gold','amber'],[L((256,480),(256,540))],group='gold'); return show(a,0,(256,300))
def thunderbottle():
    """a bell-shaped bottle that rings the air"""
    B=S([(256,190),(320,200),(350,290),(366,380),(404,440,1),(404,490,1),(108,490,1),(108,440,1),(146,380),(162,290),(192,200)])
    a=bottle(B,(214,298,110,210),('cream','lilac','violet','violet','cobalt','indigo'),[line((90,400),(256,380),(420,400)),line((250,190),(256,520)),line((130,300),(256,290),(390,300))],glass=('cream','ice','sky','azure'),cork=('violet','purple')); 
    i=Icon(focus=(256,280)); i.put(a,256,256,400)
    for m in(0,1):
        f=(lambda g:g) if m else mirror
        for R,w,c in((178,34,('ice','sky')),(234,34,('lilac','violet'))):
            p=[(256+R*math.cos(math.radians(t)),270+R*math.sin(math.radians(t))) for t in(-46,-15,15,44)]; i.add(f(tube(p,[8,w,w,8])),c[m],[f(l) for l in across(p,[.5],90)],group=c[1])
    z=Polygon([(262,270),(214,352),(252,350),(230,424),(304,328),(264,328),(292,270)]); i.add(z,['cream','gold'],[L((210,340),(310,334))],group='gold'); return i
def fish(cols=('straw','gold','amber','flame'),fin=('flame','ruby')):
    a=Part(); a.add(S([(360,250),(430,170),(504,140,1),(470,256),(504,372,1),(430,340)]),list(fin),[L((340,256),(500,256))],group=fin[0])
    a.add(S([(160,170),(230,80),(330,110,1),(300,190)]),fin[0],group=fin[0]); a.add(S([(190,330),(230,410),(300,400,1),(290,310)]),fin[1],group=fin[0])
    a.add(S([(8,266),(80,180),(200,146),(320,190),(396,256),(320,322),(200,364),(80,340)]),list(cols),[bow((130,120),(130,390),-.14),bow((230,120),(230,390),-.12),bow((320,150),(320,370),-.1),L((118,256),(420,256))],group=cols[1])
    a.add(circ(80,236,24),'cream',group='cream'); a.mark(circ(78,238,13)); return a
def fishbottle():
    B=S([(200,190,1),(312,190,1),(400,270),(424,400),(400,500,1),(112,500,1),(88,400),(112,270)])
    a=bottle(B,(198,314,110,230),('aqua','sky','teal','teal','petrol'),[line((60,370),(250,330),(460,380)),line((240,230),(250,330),(230,520)),line((250,330),(420,470))],272,gl=[L((180,212),(332,212)),L((60,350),(150,340)),L((452,350),(362,340)),L((256,460),(256,520))],shine=None)
    a.put(fish(),262,382,250,-14)
    for x,y,r in((150,300,17),(196,262,14),(168,446,14)): a.add(circ(x,y,r),'cream',group='cream')
    i=show(a); 
    for x,y,r in((330,24,20),(376,60,14),(140,40,16)): i.add(circ(x,y,r),'aqua',group='aqua')
    return i
# ============================================================ rings
GOLD=('straw','gold','amber','gold','amber','brown'); SILVER=('cream','ice','steel','slate','slate')
def hoop(i,cols=GOLD,c=(256,336),R=168,r=112,n=9,off=10,ry=1,group=None):
    i.add(circ(*c,R,R*ry).difference(circ(*c,r,r*ry)),list(cols),rays(*c,[off+360*k/n for k in range(n)]),group=group or cols[1]); return i
def seat(i,col=('gold','amber'),y=190,w=100,h=54): i.add(S([(256-w,y-h/2,1),(256+w,y-h/2,1),(256+w*.62,y+h/2,1),(256-w*.62,y+h/2,1)]),list(col),[L((256,y-80),(256,y+80))],group=col[0])
def elements():
    """fire, air, water and earth in one stone"""
    i=Icon(focus=(200,90)); hoop(i,R=176,r=120,c=(256,348))
    for m in(0,1):
        f=(lambda g:g) if m else mirror; i.add(f(S([(330,150,1),(420,230),(410,290,1),(340,250)])),'gold' if not m else 'amber',group='gold')
    c=(256,150); i.add(circ(*c,150),['straw','gold','gold','amber'],rays(*c,range(22,382,45)),group='gold')
    for t,col in((180,['gold','flame','ruby']),(270,['cream','ice','aqua']),(0,['sky','azure','cobalt']),(90,['lime','leaf','emerald'])):
        w=Polygon([c]+[(c[0]+116*math.cos(math.radians(t+a)),c[1]+116*math.sin(math.radians(t+a))) for a in range(0,91,6)]); m=math.radians(t+45); i.add(w,col,[bow((c[0]+80*math.cos(m-.9),c[1]+80*math.sin(m-.9)),(c[0]+80*math.cos(m+.9),c[1]+80*math.sin(m+.9)),.1) if 0 else bow((c[0]+130*math.cos(m-.8),c[1]+130*math.sin(m-.8)),(c[0]+130*math.cos(m+.8),c[1]+130*math.sin(m+.8)),-.16)],group=col[1])
    i.add(star(*c,46,30,8),'cream',group='cream'); return i
def ringfire():
    i=Icon(focus=(256,140)); hoop(i,('straw','gold','amber','flame','ruby'),(256,356),R=160,r=106)
    k=Icon(); 
    for x,y,h,r in((140,220,190,-26),(372,220,190,26),(190,196,250,-10),(322,196,250,10),(256,190,290,0)): i.put(flamelet(('ruby','flame','gold')),x,y,h,r,flip=x<256,grip=True,cuts=False)
    seat(i,y=206); i.put(gem(('cream','rose','ruby','ruby','wine','wine')),256,142,186); return i
def ringearth():
    """a band of rough stone, a raw crystal grows from it"""
    i=Icon(focus=(200,120)); c=(256,346); r=random.Random(4)
    g=Polygon([(c[0]+(176+(12 if k%2 else -10))*math.cos(math.radians(24*k)),c[1]+(176+(12 if k%2 else -10))*math.sin(math.radians(24*k))) for k in range(15)]).difference(circ(*c,108))
    i.add(g,['stone','tan','copper','rock','brown','umber','brown'],rays(*c,[5,50,92,135,175,215,325]),group='brown')
    for x,y,s,t in((170,130,210,-34),(342,130,220,34),(256,96,300,0)): i.put(shard(('cream','lime','leaf','emerald','moss')),x,y,s,t,cuts=False)
    i.add(S([(120,216,1),(170,170),(220,190),(262,166),(310,192),(350,172),(396,220,1),(340,262),(256,252),(172,262)]),['tan','copper','brown','umber'],[line((210,150),(216,280)),line((306,150),(300,280))],group='brown'); return i
def ringwater():
    """a wave bent into a ring, one great drop on top"""
    i=Icon(focus=(220,130)); hoop(i,('aqua','sky','teal','azure','petrol','cobalt'),(256,356),R=164,r=106)
    for m in(0,1):
        f=(lambda g:g) if m else mirror; p=[(300,250),(390,220),(420,140),(370,110),(346,146)]; i.add(f(tube(p,[70,64,46,34,16])),['aqua','sky','teal'] if not m else ['sky','azure','cobalt'],[f(l) for l in across(p,[.3,.6],110)],group='sky'); i.add(f(circ(440,92,17)),'ice',group='sky')
    i.put(drop(),256,124,280); return i
def fading():
    """half of it is already gone"""
    i=Icon(focus=(190,120)); c=(236,336); f=lambda R,r,a,b:Polygon([(c[0]+R*math.cos(math.radians(a+(b-a)*k/10)),c[1]+R*math.sin(math.radians(a+(b-a)*k/10))) for k in range(11)]+[(c[0]+r*math.cos(math.radians(b-(b-a)*k/10)),c[1]+r*math.sin(math.radians(b-(b-a)*k/10))) for k in range(11)])
    i.add(f(172,112,80,284),['straw','gold','amber','amber'],rays(*c,[104,140,176,212,248]),group='gold')
    for a,b,w,col in((288,310,56,'cream'),(318,336,48,'ice'),(345,360,40,'lilac'),(9,22,32,'lilac'),(32,43,26,'violet'),(53,62,20,'violet')): i.add(f(142+w/2,142-w/2,a,b),col,group='lilac')
    seat(i,('gold','amber'),188); i.p=[x for x in i.p]; i.put(gem(('cream','ice','lilac','lilac','violet','purple')),256,112,230)
    for x,y,s in((440,170,130),(446,440,84),(80,70,90)): i.put(spark(),x,y,s,cuts=False)
    return i
def mindring():
    """a guarded mind: the stone is a cameo inside a shield"""
    i=Icon(focus=(230,110)); hoop(i,SILVER,(256,372),R=148,r=96,group='steel')
    G=P("M256 -20C320 14 370 22 420 20C430 170 390 270 256 336C122 270 82 170 92 20C142 22 192 14 256 -20Z"); i.add(G,['aqua','sky','azure','cobalt'],rays(256,150,[-130,-90,-50,0,40,140,180]),group='azure'); i.add(G.buffer(-32),['purple','indigo'],group='indigo')
    k=Icon(); k.put(profile(('peach','peach','tan'),mind='pink',cloth='gold'),252,152,240); S_=G.buffer(-32)
    i.put(profile(('peach','peach','tan'),mind='pink',cloth='gold'),250,152,226); return i
def ringresist():
    """one facet for each kind of harm"""
    i=Icon(focus=(200,90)); hoop(i,c=(256,360),R=160,r=106); seat(i,y=236,w=96)
    c=(256,138); O=lambda R,o:Polygon([(c[0]+R*math.cos(math.radians(45*k+o)),c[1]+R*math.sin(math.radians(45*k+o))) for k in range(8)])
    i.add(O(162,22.5),['straw','gold','amber','amber'],rays(*c,range(0,360,45)),group='gold')
    P_=O(134,22.5); cs=['azure','violet','magenta','ruby','flame','gold','leaf','teal']
    for k in range(8): i.add(P_.intersection(Polygon([c]+[(c[0]+300*math.cos(math.radians(45*k+o)),c[1]+300*math.sin(math.radians(45*k+o))) for o in(-22.5,22.5)])),cs[k],group=cs[k] if k%2 else cs[k])
    i.add(O(62,22.5),['cream','cream','ice','sky'],[L((190,120),(330,160)),L((230,210),(290,70))],group='cream'); return i
def ringice():
    """a crown of ice crystals on a frosted ring"""
    i=Icon(focus=(210,110)); c=(256,370)
    for x,h in((150,80),(214,64),(256,110),(298,70),(362,84)): y=370+math.sqrt(max(0,150**2-(x-256)**2))-26; i.add(Polygon([(x-25,y-6),(x+25,y-6),(x+3,y+h)]),'ice' if x<240 else 'sky',group='sky')
    hoop(i,('cream','ice','aqua','sky','azure','azure'),c,R=150,r=92,group='azure')
    for x,y,s,r in((130,180,250,-46),(382,180,250,46),(186,130,300,-20),(326,130,300,20),(256,100,350,0)): i.put(shard(('cream','ice','ice','sky','azure')),x,y,s,r,group='sky')
    return i
def impact():
    """a bolt of pure force strikes, rings of power run out"""
    i=Icon(focus=(256,360))
    for R,cs in((250,('lilac','violet','purple','indigo')),(180,('ice','sky','azure'))): i.add(circ(256,410,R,R*.38),list(cs),rays(256,410,range(12,372,45)),group=cs[1])
    g=[]
    for t,r in zip(range(-176,1,22),(200,250,250,240,60,240,250,250,200)):
        h=10; g.append(Polygon([(256,410),(256+110*math.cos(math.radians(t-h)),404+110*math.sin(math.radians(t-h))),(256+r*math.cos(math.radians(t)),404+r*math.sin(math.radians(t))),(256+110*math.cos(math.radians(t+h)),404+110*math.sin(math.radians(t+h)))]))
    i.add(unary_union(g+[circ(256,408,130,48)]),['cream','straw','gold','amber'],rays(256,408,[-165,-121,-59,-15]),group='gold')
    i.add(S([(256,420,1),(150,300),(130,190),(60,110),(-10,-10,1),(120,40),(110,-60,1),(220,20),(250,-90,1),(330,60),(376,190),(350,310)]),['lilac','violet','violet','purple','indigo'],[line((90,250),(256,200),(420,220)),line((-20,-30),(170,130),(256,440)),line((240,-100),(270,130),(256,440))],group='violet')
    i.add(S([(256,424,1),(190,310),(196,200),(140,80,1),(240,150),(258,50,1),(310,180),(318,300)]),['cream','ice','sky','azure'],[line((150,260),(256,240),(360,270)),line((256,240),(254,440))],group='sky'); return i
def ringforce():
    i=Icon(focus=(256,130)); hoop(i,SILVER,(256,360),R=160,r=106,group='steel'); seat(i,y=230)
    for t in(-155,-122,-58,-25): q=lambda r,o:(256+r*math.cos(math.radians(t+o)),140+r*math.sin(math.radians(t+o))); i.add(Polygon([q(100,-11),q(222,0),q(100,11)]),'lilac' if t<-90 else 'violet',group='violet')
    c=(256,140); i.add(Polygon([(c[0]+128*math.cos(math.radians(60*k+30)),c[1]+128*math.sin(math.radians(60*k+30))) for k in range(6)]),['lilac','violet','violet','purple','purple','indigo'],rays(*c,[-90,-30,30,90,150,210]),group='violet')
    i.add(star(*c,118,34,4),['cream','straw','gold','amber'],rays(*c,[-90,0,90,180]),group='gold'); return i
def ringskull():
    i=Icon(focus=(220,110)); hoop(i,('lilac','violet','violet','purple','purple','indigo'),(256,356),R=168,r=112)
    for t in(20,55,90,125,160): x,y=256+140*math.cos(math.radians(t)),356+140*math.sin(math.radians(t)); i.add(circ(x,y,31),'cream' if t>80 else 'bone',group='cream')
    i.put(skull('lime'),256,142,310); return i
def venom():
    """a drop of venom with death in it"""
    i=Icon(focus=(256,250)); g=P("M262 -10C304 100 432 214 432 344C432 448 356 512 256 512C156 512 80 448 80 344C80 214 220 100 262 -10Z")
    i.add(g,['lime','leaf','leaf','emerald','emerald','moss'],rays(256,330,[-120,-60,-8,50,100,150,200]),group='leaf'); i.put(skull(),256,336,232)
    i.add(tube([(196,190),(160,240),(134,296)],[8,20,8]),'cream',group='leaf')
    for x,y,s in((66,150,120),(452,130,150)): i.put(drop(('cream','lime','leaf','emerald')),x,y,s,cuts=False)
    return i
def ringvenom():
    """a snake bites its own tail around a green stone"""
    i=Icon(focus=(210,120)); c=(256,330); q=lambda r,t:(c[0]+r*math.cos(math.radians(t)),c[1]+r*math.sin(math.radians(t))); p=[q(144,t) for t in range(-62,245,38)]
    i.add(tube(p,[10,40,56,64,64,64,62,60,60]),['lime','leaf','leaf','emerald','emerald','moss'],across(p,[.2,.33,.46,.59,.72,.86],110),group='leaf')
    i.add(S([(120,250),(110,170),(170,110),(250,120),(330,170),(346,200,1),(280,222),(200,220),(170,270)]),['lime','leaf','emerald'],[line((100,190),(200,170),(350,196))],group='leaf'); i.add(circ(218,150,17),'gold',group='gold'); i.mark(tilt(box(213,136,222,164),20,(218,150))); i.add(tube([(330,196),(380,206),(420,190)],[14,12,5]).union(tube([(380,206),(416,226)],[12,5])),'ruby',group='ruby')
    i.put(gem(('cream','lime','leaf','emerald','emerald','moss')),250,50,190); return i
def basicpoison():
    """a small dose with a drop on the lip"""
    B=S([(216,200,1),(296,200,1),(410,420),(376,500),(136,500),(102,420)])
    a=bottle(B,(208,304,120,250),('lime','leaf','emerald','moss'),[line((60,400),(250,390),(450,420)),line((240,300),(250,390),(256,520))],330,glass=('cream','lilac','violet','purple'),gl=[L((180,230),(332,230)),L((110,350),(200,370)),L((402,350),(312,370)),L((256,460),(256,520))],empty='night',cork=('bone','fur'),lip='violet'); a.put(skull(),256,400,150)
    i=show(a,-16); i.put(drop(('cream','lime','leaf','emerald')),440,150,130,cuts=False); return i
def ringstar():
    """a star shoots out of the ring"""
    i=Icon(focus=(380,120)); c=(190,330); i.add(circ(*c,170).difference(circ(*c,114)),list(GOLD),rays(*c,range(5,365,40)),group='gold')
    p=[(380,130),(270,240),(150,330),(20,380)]; i.add(tube(p,[120,96,56,4]),['straw','gold','amber','flame','ruby'],across(p,[.28,.5,.72],200,.1)+[line((400,110),(270,240),(100,350))],group='flame')
    w=circ(*c,170).difference(circ(*c,114)).intersection(Polygon([c,(-100,300),(-100,700),(200,700)])); i.add(w,['gold','amber'],rays(*c,[125,165]),group='gold')
    i.put(star5(('cream','straw','gold')),386,124,250,14); i.put(spark(),430,330,96,cuts=False); i.put(spark(),150,70,110,cuts=False); return i
def ringstore():
    """a spell sleeps in the stone"""
    i=Icon(focus=(240,130)); hoop(i,c=(256,366),R=152,r=98)
    for m in(0,1):
        for a,b in(((330,250),(420,130)),((300,280),(440,60))): 
            f=(lambda g:g) if m else mirror
        i.add(f(tube([(300,270),(400,226),(424,130),(380,66)],[50,50,40,6])),['gold','amber'] if m else ['straw','gold'],[f(l) for l in across([(300,270),(400,226),(424,130),(380,66)],[.4,.7],80)],group='gold')
    i.put(portal(('cream','pink','lilac','violet','indigo'),None),256,142,276)
    for x,y,s in((60,70,120),(456,60,96),(440,300,84)): i.put(spark(),x,y,s,cuts=False)
    return i
def ringturn():
    """the spell comes in violet and goes back gold"""
    i=Icon(focus=(256,190)); hoop(i,SILVER,(256,376),R=142,r=90,group='steel'); seat(i,('ice','steel'),260,92)
    i.add(Polygon([(256,120),(354,170),(330,250),(256,284),(182,250),(158,170)]),['cream','ice','ice','sky','azure'],rays(256,196,[-90,-25,35,90,145,205]),group='ice')
    i.add(Polygon([(0,-30),(60,-40),(130,40),(120,-14),(232,150),(122,70),(136,122),(30,40)]),['purple','violet','lilac'],[L((20,60),(80,-50)),L((90,90),(150,0))],group='violet')
    i.add(Polygon([(280,150),(380,42),(352,16),(504,-40),(470,120),(440,92),(330,184)]),['cream','straw','gold','amber'],[L((300,90),(370,170)),L((350,20),(450,120))],group='gold')
    i.add(star(256,160,56,20,6),'cream',group='cream'); return i
def ringswim():
    """a fish leaps through the ring"""
    i=Icon(focus=(180,180)); c=(256,256); ann=circ(*c,214).difference(circ(*c,152)); i.add(ann,['aqua','sky','teal','azure','petrol'],rays(*c,range(12,372,40)),group='teal')
    i.put(fish(),250,250,430,28)
    i.add(ann.intersection(Polygon([c,(330,-100),(620,-100),(620,190)])),['sky','azure'],rays(*c,[-48]),group='teal')
    i.add(S([(20,470),(60,400),(120,430),(170,380),(230,430),(290,384),(350,430),(410,390),(470,420),(500,480),(400,506),(110,506)]),['ice','aqua','sky','azure','cobalt'],[line((130,400),(150,460),(140,520)),line((240,400),(256,460),(250,520)),line((356,400),(366,460),(360,520))],group='sky')
    for x,y,r in((60,350,20),(452,340,18),(30,120,16)): i.add(circ(x,y,r),'ice',group='sky')
    return i
def ringram():
    i=Icon(focus=(230,110)); hoop(i,c=(256,390),R=130,r=80)
    for m in(0,1):
        f=(lambda g:g) if m else mirror; p=[(290,70),(370,10),(462,60),(474,170),(400,230),(346,180),(380,126)]
        i.add(f(tube(p,[74,84,82,70,54,38,8])),['straw','bone','fur','amber','brown'] if m else ['cream','cream','straw','fur','brown'],[f(l) for l in across(p,[.14,.28,.42,.56,.72],130,.1)],group='straw')
        i.add(f(S([(316,140,1),(366,132),(384,164,1),(330,180)])),'fur' if not m else 'brown',group='fur')
    i.add(sym([(256,40),(310,50),(336,120),(316,220),(300,300),(256,326)]),['cream','fog','steel','slate'],[line((256,20),(256,140)),line((180,90),(220,170),(210,300)),line((332,90),(292,170),(302,300)),line((214,190),(256,140),(298,190))],group='steel')
    for m in(0,1):
        f=(lambda g:g) if m else mirror; i.add(f(P("M276 152C296 128 316 134 322 146C316 168 292 172 276 152Z")),'gold',group='gold'); i.mark(f(box(296,138,305,164)))
    i.add(sym([(256,262),(290,258),(284,296),(256,308)]),'night',group='night'); return i
def wishes():
    """three rubies, three wishes"""
    i=Icon(focus=(220,110)); hoop(i,c=(256,360),R=160,r=106); i.add(S([(96,170,1),(416,170,1),(330,264),(182,264)]),['straw','gold','amber'],[L((206,150),(216,280)),L((306,150),(296,280))],group='gold')
    R=('cream','pink','rose','ruby','wine','wine'); i.put(gem(R),104,142,190,-26); i.put(gem(R),408,142,190,26); i.put(gem(('cream','rose','ruby','ruby','wine','wine')),256,112,250)
    for x,y,s in((150,14,96),(376,18,76),(454,300,110),(56,310,84)): i.put(spark(),x,y,s,cuts=False)
    return i
DR=dict(red=(('rose','ruby','ruby','wine'),('straw','gold','amber'),'gold'),black=(('stone','rock','storm','night'),('lime','leaf','emerald'),'ruby'),blue=(('sky','azure','azure','cobalt'),('cream','straw','gold'),'straw'),
 brass=(('straw','gold','amber','brown'),('aqua','teal','petrol'),'ruby'),bronze=(('bronze','cocoa','petrol','cocoa'),('mint','aqua','teal'),'gold'),copper=(('peach','flame','copper','flame'),('mint','leaf','emerald'),'aqua'),
 gold=(('cream','straw','gold','amber'),('rose','ruby','wine'),'cream'),green=(('lime','leaf','emerald','moss'),('straw','gold','amber'),'ruby'),silver=(('cream','ice','steel','slate'),('sky','azure','cobalt'),'ruby'),white=(('cream','cream','ice','aqua'),('lilac','violet','purple'),'sky'))
USE={'item.arrow-of-slaying':'broadhead-arrow~slaying','item.ioun-stone-of-mastery':'star-medal~ioun','gear.ring-mail':'layered-armor~ring-mail','item.adamantine-armor':'layered-armor~adamantine',
 'item.armor-1':'armor-upgrade~1','item.armor-2':'armor-upgrade~2','item.armor-3':'armor-upgrade~3','item.shield-1':'round-shield~1','item.shield-2':'round-shield~2','item.shield-3':'round-shield~3',
 'item.armor-of-invulnerability':'lamellar~invulnerable','item.elven-chain':'mail-shirt~elven','item.mithral-armor':'chain-mail~mithral','item.glamoured-studded-leather-armor':'leather-armor~studded'}
USE.update({'item.dragon-scale-mail-'+k:'own-dragon-scale-mail~'+k for k in DR})
ICONS={'wizard-face':wizard,'fire-wave':firewave,'open-book':openbook,'overdrive':overdrive,'fire-ring':firering,'quill-ink':quillink,'star-medal':medal,'star-medal~ioun':ioun,'candle-flame':candle,'broadhead-arrow':bigarrow,'broadhead-arrow~slaying':lambda:bigarrow('slay'),
 'layered-armor':heavy,'layered-armor~ring-mail':ringmail,'layered-armor~adamantine':lambda:heavy(('aqua','aqua','teal','teal','petrol','petrol'),('straw','gold'),['cream','lime','leaf','emerald'],('lime','leaf','emerald')),
 'armor-upgrade':lambda:fine(('cream','ice','steel','slate')),'armor-upgrade~1':lambda:fine(('ice','sky','azure','cobalt'),1),'armor-upgrade~2':lambda:fine(('lilac','violet','purple','purple'),2),'armor-upgrade~3':lambda:fine(('rose','ruby','ruby','wine'),3),
 'lamellar':splint,'lamellar~invulnerable':lambda:splint(('cream','ice','sky','azure','cobalt','cobalt'),('violet','purple','indigo'),True),'armor-downgrade':weak,'spiked-armor':demon,'own-dragon-scale-mail':lambda:dragonscale(('lilac','violet','violet','purple'),('straw','gold','amber'),'ruby'),
 **{'own-dragon-scale-mail~'+k:(lambda k=k:dragonscale(*DR[k])) for k in DR},
 'dwarf-helmet':dwarf,'mail-shirt':mailshirt,'mail-shirt~elven':lambda:mailshirt(('cream','straw','straw','gold','amber'),'brown',('leaf','emerald'),True),'leather-armor':leather,'leather-armor~studded':lambda:leather(True),
 'chain-mail':hauberk,'chain-mail~mithral':lambda:hauberk(('cream','cream','ice','ice','sky'),'azure',mith=True),'ghost':etherplate,
 'round-shield':roundshield,'round-shield~1':lambda:roundshield(('sky','azure','azure','cobalt','cobalt'),stones=1),'round-shield~2':lambda:roundshield(('lilac','violet','violet','purple','purple'),('straw','gold','amber'),2),'round-shield~3':lambda:roundshield(('rose','ruby','ruby','wine','wine'),('cream','straw','gold','amber'),3),'shield-impact':lure,
 'oil-can':sharpoil,'square-bottle':square,'square-bottle~oil':lambda:square(kind='oil'),'square-bottle~invisible':lambda:square(kind='inv'),'standing-potion':resist,'fizzing-flask':fizz,'snow-bottle':snowbottle,'fire-bottle':firebottle,
 'round-potion':forcebottle,'bottled-bolt':boltjar,'bottled-shadow':shadowjar,'vial':vial,'vial~poison':lambda:vial('p'),'potion-of-madness':madness,'magic-potion':sunbottle,'drink-me':thunderbottle,'bubbling-flask':fishbottle,
 'power-ring':elements,'fire-ring~jewel':ringfire,'rock':ringearth,'water-drop':ringwater,'own-ring-of-invisibility':fading,'brain-freeze':mindring,'diamond-ring':ringresist,'frozen-ring':ringice,'impact-point':impact,'impact-point~ring':ringforce,
 'skull-ring':ringskull,'poison':venom,'poison~ring':ringvenom,'poison~vial':basicpoison,'falling-star':ringstar,'ring-box':ringstore,'shield-bounces':ringturn,'swimfins':ringswim,'bull-horns':ringram,'big-diamond-ring':wishes}
USE.update({'gear.oil-flask':'square-bottle~oil','item.potion-of-invisibility':'square-bottle~invisible','item.potion-of-resistance-poison':'vial~poison','item.ring-of-elemental-command-fire':'fire-ring~jewel','item.ring-of-resistance-force':'impact-point~ring','item.ring-of-resistance-poison':'poison~ring','gear.poison-basic-vial':'poison~vial'})
