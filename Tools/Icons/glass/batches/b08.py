"""Batch 08: monk, paladin, ranger and rogue features"""
from glass import *
from parts import *
# ================================================= pieces of this batch
def arc(x,y,r,a0,a1,w=34,tip=6,ry=None):
    """curved stroke with thin ends: sound, shock, speed"""
    ry=ry or r; p=[(x+r*math.cos(math.radians(a0+(a1-a0)*t/6)),y+ry*math.sin(math.radians(a0+(a1-a0)*t/6))) for t in range(7)]
    return tube(p,[tip,w*.7,w,w,w,w*.7,tip])
def aura(i,d,cols,at,angs,group=None):
    """glow that follows the outline"""
    U=unary_union([p.buffer(2) for p,_,_ in i.p]); i.behind(U.buffer(d+30).buffer(-30),cols,rays(*at,angs),group=group); return i
def petal(i,x,y,w,h,rot,cols,group=None,mid=True):
    T=lambda g:AF.translate(AF.rotate(g,rot,origin=(0,0)),x,y)
    i.add(T(S([(0,-h,1),(w*.42,-h*.62),(w*.44,-h*.3),(w*.16,0),(-w*.16,0),(-w*.44,-h*.3),(-w*.42,-h*.62)])),cols,[T(bow((0,-h*1.1),(0,h*.1),.04))] if mid else (),group=group); return i
def squash(part,kx,ky=1):
    q=Part(); q.l=[(AF.scale(s,kx,ky,origin=(256,256)),c,[AF.scale(l,kx,ky,origin=(256,256)) for l in cu],g) for s,c,cu,g in part.l]; q.marks=[(AF.scale(s,kx,ky,origin=(256,256)),c) for s,c in part.marks]; return q
def feather(cols=('rose','ruby','wine'),quill='straw'):
    a=Part(); p=[(250,508),(236,380),(262,220),(330,20)]
    a.add(S([(330,4,1),(360,90),(352,200),(322,300),(276,390),(244,430,1),(226,370),(196,300,1),(206,250),(222,150),(270,70)]),list(cols),[line((240,440),(250,330),(270,200),(336,-6)),L((262,250),(376,170)),L((250,350),(340,290)),L((272,190),(200,130)),L((254,310),(170,250))],group=cols[1])
    return a.add(tube([(238,508),(236,470),(244,410)],[16,18,22]),quill)
def mini(i,x,y,s,rot=0,cols=None): return i.put(spark(cols) if cols else spark(),x,y,s,rot,cuts=s>90)
def bare(i,skin=('peach','tan'),cuff=('amber','flame'),T=lambda g:g):
    """bare foot from the side, toes right"""
    i.add(T(S([(196,60,1),(326,60,1),(316,170),(340,250),(410,310),(480,352),(494,400),(440,430),(330,424),(262,432),(196,424),(168,370),(190,270)])),[skin[0],skin[0],skin[1]],[T(line((160,270),(250,280),(360,230))),T(line((250,280),(270,370),(240,450))),T(line((270,370),(350,340),(420,300)))],group=skin[0])
    for x,y,r in((338,424,21),(374,424,23),(412,418,26),(458,402,34)): i.add(T(circ(x,y,r,r*.9)),skin[0] if r>25 else skin[1],group=skin[0])
    i.add(T(S([(170,14,1),(352,14,1),(338,112,1),(296,94),(246,118),(182,102,1)])),list(cuff),[T(L((262,0),(260,130)))],group=cuff[0]); return i
MONK=dict(tunic=('gold','amber','flame'),legs=('flame','copper'),boots='tan',belt='ruby')
# ================================================= monk
def deflect():
    i=Icon(focus=(262,300)); i.put(hand(cuff='flame'),340,262,480,10,flip=True)
    i.add(star(236,318,128,50,8,-70),['cream','straw','gold','amber'],rays(236,318,[-160,-100,-40,20,80,140]),group='gold')
    i.put(squash(arrow(shaft=('wood','brown'),feather=('ruby','rose')),1.25),112,190,340,136); return i
def diamond():
    i=Icon(focus=(170,140)); i.put(gem(('cream','ice','sky','azure','cobalt','navy')),244,290,440,-10)
    i.behind(burst(244,270,120,250,('straw','gold','amber'),12,.7).l[0][0],'gold')
    mini(i,400,96,190,8); mini(i,72,110,100); return i
def flurry():
    i=Icon(focus=(330,280))
    i.put(fist(),112,118,210,-30,col={'peach':'lilac','tan':'violet','ruby':'indigo'}); i.put(fist(),232,206,270,-26,col={'peach':'ice','tan':'sky','ruby':'cobalt'}); i.put(fist(cuff='flame'),352,336,340,-22); return i
def yinyang():
    i=Icon(focus=(170,150)); c=(256,256); R=196; D=circ(*c,R)
    half=box(0,0,256,512).union(circ(256,158,98)).difference(circ(256,354,98)); W=D.intersection(half); B=D.difference(half)
    T=lambda g:AF.rotate(g,24,origin=c)
    i.add(circ(*c,244),['straw','gold','amber','gold','amber','brown'],rays(*c,range(10,370,36)),group='gold')
    i.add(T(W),['cream','cream','ice','sky'],[T(line((30,200),(140,230),(262,250))),T(line((60,360),(150,330),(190,300))),T(line((180,60),(196,130),(160,240)))],group='ice')
    i.add(T(B),['violet','purple','indigo'],[T(line((480,312),(370,282),(250,262))),T(line((452,150),(362,180),(322,212))),T(line((332,460),(316,382),(352,270)))],group='purple')
    i.add(T(circ(256,158,34)),'purple',group='purple'); i.add(T(circ(256,354,34)),'cream',group='ice'); return i
def kifist():
    i=Icon(focus=(256,300)); i.put(flame(outer=('azure','cobalt','violet','purple'),mid=('sky','sky','azure'),core=('ice','cream')),256,240,500)
    i.put(fist(cuff='flame'),256,326,330); mini(i,256,300,120,0) if 0 else None; return i
KICK=[(150,110),(176,170),(226,300),(236,236),(300,184),(118,232),(70,150),(222,400),(196,492),(336,226),(452,120)]
def highkick():
    i=Icon(focus=(440,130))
    i.add(S([(470,90,1),(500,220),(450,360),(330,450,1),(400,340),(420,240)]),['cream','straw','gold','amber'],rays(240,260,[-10,15,35]),group='gold')
    i.put(figure(KICK,**MONK,hair=('night','indigo')),250,290,450); mini(i,440,80,130,10); return i
def pagoda():
    i=Icon(focus=(330,110)); i.add(circ(356,130,112),['cream','straw','gold'],rays(330,110,[60,150,200,280]),group='straw')
    i.add(S([(40,506,1),(70,456,1),(442,456,1),(472,506,1)]),['fog','stone','rock'],[L((180,440),(176,520)),L((332,440),(336,520))],group='stone')
    def wall(y0,y1,w,n):
        i.add(box(256-w,y0,256+w,y1),['cream','paper','straw'],[L((256+w*k,y0-9),(256+w*k,y1+9)) for k in n],group='cream')
    def roof(y,w,h,t):
        g=S([(256-t,y-h,1),(256+t,y-h,1),(256+w*.62,y-h*.3),(256+w,y-h*.52,1),(256+w*.93,y,1),(256,y+6),(256-w*.93,y,1),(256-w,y-h*.52,1),(256-w*.62,y-h*.3)])
        i.add(g,['rose','ruby','ruby','wine'],[bow((256-t*.4,y-h-9),(256-w*.4,y+20),.06),bow((256+t*.4,y-h-9),(256+w*.4,y+20),-.06)],group='ruby')
        i.add(tube([(256-w*.95,y-2),(256,y+8),(256+w*.95,y-2)],24),['gold','amber'],[L((256,y-30),(256,y+30))],group='gold')
    wall(372,460,140,(-.45,.45)); i.add(P("M224 462L224 412Q256 380 288 412L288 462Z"),'wine'); roof(370,226,84,110)
    wall(240,290,104,(-.4,.4)); roof(240,180,78,80); wall(122,166,70,(0,)); roof(120,132,78,14)
    i.add(tube([(256,60),(256,6)],[26,8]),'gold',group='gold'); return i
def evasion():
    i=Icon(focus=(170,400)); i.put(flame(),170,350,330,-14)
    i.put(figure([(362,82),(326,136),(250,232),(412,168),(486,120),(250,120),(176,72),(356,280),(420,372),(180,284),(84,232)],tunic=('sky','azure','cobalt'),legs=('violet','purple')),300,190,400); return i
def meditation():
    i=Icon(focus=(256,120)); f=lambda k,g:mirror(g) if k else g
    i.add(S([(206,150,1),(306,150,1),(312,210,1),(200,210,1)]),'tan')
    i.add(S([(196,184,1),(256,204),(316,184,1),(364,210),(348,300),(330,400,1),(182,400,1),(164,300),(148,210)]),['gold','amber','amber','flame'],[line((180,170),(256,270),(330,410)),line((330,170),(280,240),(256,270))],group='amber')
    for k in(0,1):
        i.add(f(k,tube([(250,470),(130,470),(60,436)],[60,76,60])),['flame','ruby'][k],group='flame')
        i.add(f(k,tube([(210,400),(120,396),(54,434)],[74,86,64])),['amber','copper'][k],[f(k,L((140,330),(130,460)))],group='flame')
        i.add(f(k,tube([(172,226),(112,300),(96,372)],[66,58,44])),['gold','amber'][k],[f(k,L((70,280),(170,320)))],group='amber'); i.add(f(k,circ(94,388,28)),'peach')
    i.add(S([(206,452),(256,430),(306,452),(300,486),(212,486)]),['peach','tan'],[L((256,420),(256,500))])
    i.add(S([(256,40),(310,64),(318,120),(296,166),(256,186),(216,166),(194,120),(202,64)]),['peach','tan'],[line((330,70),(290,90),(296,190))],group='peach'); i.add(circ(256,34,24),'umber'); 
    for x in(230,282): i.mark(tube([(x-14,112),(x,120),(x+14,112)],9))
    i.mark(tube([(240,152),(256,157),(272,152)],8)); return aura(i,44,['ice','aqua','sky','azure','azure'],(256,250),range(-90,270,40),'sky')
def openpalm():
    i=Icon(focus=(330,190))
    for r,c in((236,('violet','purple')),(172,('sky','azure')),(108,('cream','ice'))): i.add(arc(286,204,r,-62,62,50,8),c,[bow((286,204),(560,204))],group=c[0])
    i.add(tube([(20,476),(120,410),(210,344)],[120,110,96]),['amber','flame'],across([(20,476),(120,410),(210,344)],[.5],160),group='flame')
    i.put(squash(hand(cuff='gold'),.62),246,206,400,12,flip=True); return i
def mantis():
    """praying mantis on guard, forearms folded"""
    i=Icon(focus=(230,120)); f=lambda k,g:mirror(g) if k else g
    for k in(0,1): i.add(f(k,S([(250,250,1),(190,280),(130,380),(110,500,1),(200,470),(250,400,1)])),['emerald','teal'][k],[f(k,line((240,270),(180,380),(140,510)))],group='emerald')
    i.add(S([(224,190,1),(288,190,1),(292,300),(300,420),(256,510,1),(212,420),(220,300)]),['lime','leaf','emerald','emerald'],[L((190,270),(320,270)),L((190,340),(320,340)),L((190,410),(320,410))],group='leaf')
    for k in(0,1):
        i.add(f(k,tube([(226,236),(150,330),(70,300)],[38,48,40])),['leaf','emerald'][k],[f(k,L((150,280),(150,380)))],group='leaf')
        for x,y in((82,232),(98,180),(114,128)): i.add(f(k,Polygon([(x,y-18),(x+44,y+10),(x+4,y+20)])),'straw')
        i.add(f(k,S([(44,310),(48,220),(84,110),(130,36,1),(122,120),(110,230),(98,312),(70,334)])),['lime','leaf'] if not k else ['leaf','emerald'],[f(k,L((20,200),(140,214)))],group='leaf')
        i.add(f(k,tube([(240,66),(214,26),(160,6)],[16,14,9])),'emerald',group='leaf')
    i.add(S([(180,84,1),(256,56),(332,84,1),(300,150),(256,212,1),(212,150)]),['lime','lime','leaf'],[L((256,130),(256,230)),line((190,130),(256,130),(322,130))],group='leaf')
    for k in(0,1): i.add(f(k,S([(168,64),(204,62),(226,96),(212,132),(180,120)])),['gold','amber'][k],group='gold'); i.mark(f(k,circ(200,100,9,12)))
    return i
def perfect():
    i=Icon(focus=(250,170)); b=burst(256,180,150,256,('straw','gold','amber'),18,.62)
    for s,c,_,g in b.l: i.add(s,c,group='gold')
    i.put(profile(skin=('tan','tan','bronze'),mind='violet',cloth='amber'),262,280,440); mini(i,250,170,130); return i
def quiver():
    i=Icon(focus=(262,330))
    for r,c in((118,'pink'),(176,'magenta'),(234,'violet')):
        for a in(0,180): i.add(arc(262,280,r+18,a-(48),a+(48),40,8),[c,{'pink':'rose','magenta':'purple','violet':'indigo'}[c]],[bow((0,280),(520,280))],group='magenta')
    i.put(hand(skin=('peach','tan','tan'),cuff='purple'),262,256,480); i.add(circ(262,356,60),'magenta',group='magenta'); i.add(circ(262,356,38),'cream'); return i
PRONE=[(396,262),(346,296),(200,352),(420,350),(486,404),(300,392),(372,440),(100,330),(20,268),(108,410),(20,424)]
def prone():
    i=Icon(focus=(380,200)); i.add(S([(10,506,1),(30,440),(256,428),(490,436),(504,506,1)]),['stone','rock','slate'],[L((150,420),(170,520)),L((340,420),(320,520))],group='rock')
    i.put(figure(PRONE,tunic=('leaf','emerald','moss'),legs=('copper','brown')),256,330,480)
    i.add(arc(396,170,96,150,390,24,8,36),['lilac','violet'],[L((396,60),(396,260))],group='violet')
    for x,y,s in((290,150,90),(396,96,110),(484,160,90)): i.put(star5(),x,y,s,10,cuts=False)
    return i
def slowfall():
    i=Icon(focus=(180,120)); i.put(feather(('cream','ice','sky','azure')),250,390,540,66); i.put(figure('fall',**MONK,hair=('umber','cocoa')),262,190,360,-8); return i
def lotus():
    i=Icon(focus=(256,200))
    i.add(S([(10,430),(130,392),(256,384),(382,392),(502,430),(400,480),(256,492),(112,480)]),['leaf','emerald','teal','moss'],[L((256,440),(60,380)),L((256,440),(452,380)),L((256,440),(170,510)),L((256,440),(342,510))],group='emerald')
    for r,h in((-72,240),(72,240),(-48,290),(48,290)): petal(i,256,430,130,h,r,['rose','magenta'],'magenta')
    for r,h in((-24,350),(24,350)): petal(i,256,430,140,h,r,['pink','rose'],'pink')
    petal(i,256,430,150,400,0,['cream','pink'],'pink')
    for r,h in((-58,190),(58,190),(-32,220),(32,220)): petal(i,256,440,120,h,r,['pink','rose'],'pink')
    petal(i,256,446,140,220,0,['cream','straw'],'straw'); return i
def stunned():
    i=Icon(focus=(230,240)); R=(256,120); 
    i.add(arc(*R,236,180,360,40,40,86),['violet','purple'],[L((256,0),(256,80))],group='violet')
    i.put(bust(eyes=False,skin=('tan','bronze'),hair=('umber','cocoa'),cloth=('leaf','emerald','moss')),256,300,420)
    for x in(218,302):
        for s in(1,-1): i.mark(tube([(x-16,264-16*s),(x+16,264+16*s)],10))
    i.mark(circ(262,344,15,11))
    i.add(arc(*R,236,0,180,40,40,70),['lilac','violet','violet','purple'],[L((150,100),(140,220)),L((360,100),(370,220))],group='violet')
    for x,y,s in((40,100,130),(164,186,120),(330,190,130),(470,110,120),(262,40,110)): i.put(star5(),x,y,s,x%17-8,cuts=False)
    return i
def lily():
    i=Icon(focus=(200,190)); c=(256,256)
    for k in range(4): petal(i,*c,190,250,45+90*k,['leaf','emerald','moss'],'emerald')
    for k in range(8): petal(i,*c,120,236,45*k,['ice','lilac','violet'] if k%2 else ['lilac','violet'],'lilac')
    for k in range(8): petal(i,*c,92,150,22.5+45*k,['cream','pink'],'cream',mid=False)
    i.add(circ(*c,52),['straw','gold','amber'],rays(*c,[0,72,144,216,288]),group='gold'); i.add(circ(*c,22),'cream',group='gold'); return i
def barefoot():
    """a bare foot with the wind at its heel"""
    i=Icon(focus=(230,140)); i.put(wing(),128,170,270,-14)
    for p,w,c in(([(200,400),(90,402),(-30,372)],[60,50,6],('aqua','teal')),([(260,456),(120,478),(0,470)],[50,40,6],('sky','azure'))): i.add(tube(p,w),c,across(p,[.5],100),group='sky')
    i.add(S([(196,60,1),(326,60,1),(316,170),(340,250),(410,310),(480,352),(494,400),(440,430),(330,424),(262,432),(196,424),(168,370),(190,270)]),['peach','peach','tan'],[line((160,270),(250,280),(360,230)),line((250,280),(270,370),(240,450)),line((270,370),(350,340),(420,300))],group='peach')
    for x,y,r in((338,424,21),(374,424,23),(412,418,26),(458,402,34)): i.add(circ(x,y,r,r*.9),'peach' if r>25 else 'tan',group='peach')
    i.add(S([(170,14,1),(352,14,1),(338,112,1),(296,94),(246,118),(182,102,1)]),['amber','flame'],[L((262,0),(260,130))],group='amber'); return i
def wholebody():
    """strong body that knits itself together: green healing light, a glowing heart"""
    i=Icon(focus=(230,200)); f=lambda k,g:mirror(g) if k else g
    i.add(S([(216,130,1),(296,130,1),(306,180),(372,214),(140,214),(206,180)]),'tan')
    for k in(0,1):
        i.add(f(k,tube([(150,236),(76,262),(20,232)],[92,96,64])),['tan','bronze'][k],[f(k,L((104,190),(110,330)))],group='tan')
        i.add(f(k,tube([(12,236),(24,160),(66,96)],[70,62,46])),['peach','tan'][k],group='tan'); i.add(f(k,S([(44,96),(40,52),(76,34),(112,50),(110,92),(78,112)])),['peach','peach'][k],[f(k,L((30,74),(120,70)))],group='tan')
        i.add(f(k,S([(256,320,1),(150,300),(150,390),(166,440),(158,506,1),(256,506,1)])),['tan','bronze'],[f(k,line((212,320),(200,400),(206,520))),f(k,L((110,400),(206,410)))],group='tan')
        i.cut([f(k,L((190,y),(256,y+6))) for y in(400,452)],where=box(198,310,314,512))
        i.add(f(k,S([(256,200,1),(180,190),(126,220),(124,290),(160,342),(218,346),(256,330,1)])),['peach','tan'][k],group='tan')
    i.add(S([(256,24),(300,42),(308,96),(290,142),(256,160),(222,142),(204,96),(212,42)]),'peach',group='tan'); i.add(S([(200,96,1),(202,40),(256,8),(310,40),(312,96,1),(290,66),(222,66)]),'umber')
    for x in(236,276): i.mark(circ(x,98,7,9))
    i.mark(tube([(240,128),(256,133),(272,128)],8))
    i.put(heart(('cream','mint','leaf','leaf','emerald'),shine=False),256,276,150); return aura(i,30,['mint','leaf','leaf','emerald'],(256,250),range(-90,270,36),'leaf')
GOLDKNIGHT=dict(tunic=('ice','steel','slate'),legs=('steel','slate'),boots='slate',belt='gold')
def auragrow():
    """a paladin whose aura spreads over the ground in rings"""
    i=Icon(focus=(256,380)); c=(256,392)
    for s,_,_,g in burst(0,0,215,320,('gold','amber'),10,.75).l: i.add(AF.translate(AF.scale(s,1,.44,origin=(0,0)),*c),'amber',group='amber')
    for r,co,n in((236,('gold','amber'),45),(136,('cream','straw'),90)): i.add(circ(*c,r,r*.46),list(co),[AF.scale(q,1,.46,origin=c) for q in rays(*c,range(n//2,360,n))],group='gold')
    i.put(figure('stand',**GOLDKNIGHT,cloak=('rose','ruby','wine')),262,180,460); return i
def aurashield():
    """rose shield whose guard spreads outward, layer on layer"""
    i=Icon(focus=(256,210)); G=P("M256 60C310 92 360 98 420 92C430 250 390 380 256 462C122 380 82 250 92 92C152 98 202 92 256 60Z"); Z=lambda k:AF.scale(G,k,k,origin=(256,250)); a=range(-90,270,30)
    i.add(Z(1.42),['aqua','sky','azure','azure'],rays(256,240,range(-75,285,30)),group='sky'); i.add(Z(1.2),['cream','ice','aqua','sky'],rays(256,240,a),group='ice')
    i.add(Z(.98),['straw','gold','amber','gold','amber'],rays(256,230,[-120,-60,-10,35,90,145,190]),group='gold'); i.add(Z(.8),['azure','cobalt','indigo'],rays(256,230,range(-54,290,72)),group='cobalt')
    for k in range(5): petal(i,256,236,104,128,72*k,['rose','ruby'],'ruby',mid=False)
    for k in range(5): petal(i,256,236,72,72,36+72*k,['pink'],'ruby',mid=False)
    i.add(circ(256,236,30),'cream',group='gold'); return i
def priest():
    """arms raised, the holy light answers"""
    i=Icon(focus=(256,110)); f=lambda k,g:mirror(g) if k else g
    for s,c,_,g in burst(256,136,120,250,('straw','gold','amber'),16,.62).l:
        if s.centroid.y<250: i.add(s,c,group='gold')
    i.add(circ(256,136,122),['cream','straw','gold'],rays(256,136,range(-80,280,40)),group='gold')
    for k in(0,1):
        p=[(196,262),(112,214),(70,96)]; i.add(f(k,S([(214,232,1),(150,214),(102,120,1),(40,140,1),(60,230),(30,290,1),(110,310),(180,330,1)])),['ice','sky'] if not k else ['sky','azure'],[f(k,line((90,120),(110,220),(160,340)))],group='sky'); i.add(f(k,circ(70,104,32,36)),['peach','tan'][k],group='peach')
    i.add(S([(200,216),(312,216),(340,300),(360,420),(396,504,1),(256,496),(116,504,1),(152,420),(172,300)]),['cream','ice','sky','azure'],[line((206,220),(196,360),(180,520)),line((306,220),(316,360),(332,520))],group='ice')
    i.add(S([(228,220,1),(284,220,1),(290,470,1),(256,498,1),(222,470,1)]),['gold','amber'],[L((200,330),(310,330))],group='gold'); i.put(sun(),256,274,64,cuts=False) if 0 else i.add(star(256,276,40,16),'cream')
    i.add(S([(256,72),(308,96),(320,160),(296,222),(256,242),(216,222),(192,160),(204,96)]),['umber','brown'],[L((256,50),(256,100))],group='umber'); i.add(S([(256,110),(294,124),(296,176),(256,222),(216,176),(218,124)]),'peach')
    for x in(236,276): i.mark(circ(x,158,8,10))
    i.mark(tube([(242,188),(256,194),(270,188)],8)); return i
def sacredsword():
    """a plain sword that shines like the sun"""
    i=Icon(focus=(330,170)); c=(300,200)
    i.add(AF.rotate(star(*c,290,64,4,0),-8,origin=c),['straw','gold','amber'],rays(*c,[37,127,217,307]),group='gold')
    i.add(circ(*c,150),['cream','straw','gold','amber'],rays(*c,range(15,375,45)),group='gold')
    i.put(sword(hilt=('gold','amber'),grip='azure'),240,268,600,38); return i
def layhands():
    i=Icon(focus=(256,180)); c=(256,200)
    i.add(circ(*c,190).difference(box(0,300,512,600)),['straw','gold','amber','gold','amber'],rays(*c,range(-180,1,20)),group='gold'); i.add(circ(*c,104),['cream','straw'],rays(*c,range(-90,270,60)),group='gold')
    for k in(0,1): i.put(squash(hand(skin=('peach','tan'),cuff='azure'),.86),[128,384][k],330,370,[-24,24][k],flip=bool(k))
    x,y=c; g=unary_union([box(x-22,y-62,x+22,y+62),box(x-62,y-22,x+62,y+22)]); i.add(g.buffer(14,join_style=2),'emerald'); i.add(g,'mint'); return i
def divinehealth():
    i=Icon(focus=(190,150)); i.put(shield(rim=('cream','straw','gold','amber','gold','amber'),field=('mint','leaf','emerald','emerald','moss'),charge=None)); i.put(heart(),256,232,220); return i
def nimbus():
    i=Icon(focus=(256,170)); c=(256,206)
    for s,co,_,g in burst(*c,170,262,('gold','amber'),20,.75).l: i.add(s,co,group='gold')
    i.add(circ(*c,184),['straw','gold','gold','amber'],rays(*c,range(-81,279,18)),group='gold'); i.add(circ(*c,136),['cream','cream','straw'],rays(*c,range(-90,270,45)),group='cream')
    i.put(bust(cloth=('steel','slate','azure'),skin=('peach','tan'),hair=('leather','copper')),256,318,372); return i
def grail():
    i=Icon(focus=(230,130)); 
    for k in(0,1): i.put(wing(('cream','ice','sky','azure')),[112,400][k],210,280,[-8,8][k],flip=bool(k))
    i.add(S([(226,300,1),(286,300,1),(282,400),(350,470),(362,500,1),(150,500,1),(162,470),(230,400)]),['gold','amber','brown'],[bow((150,462),(362,462),.05),L((210,390),(300,390))],group='gold')
    i.add(S([(120,90,1),(392,90,1),(384,200),(330,290),(256,316),(182,290),(128,200)]),['straw','gold','amber','amber'],[line((196,60),(204,200),(236,330)),line((316,60),(308,200),(276,330))],group='gold')
    i.add(circ(256,92,138,40),['wine','ruby'],[L((256,40),(256,140))],group='ruby'); i.add(circ(256,92,138,40).difference(circ(256,92,108,24)),['straw','gold','amber'],rays(256,92,[-160,-20,60,120]),group='gold')
    i.put(gem(('cream','rose','ruby','ruby','wine','wine')),256,214,92,cuts=False); mini(i,256,36,140); return i
def templar():
    """a burning heart that carries the templar's cross"""
    i=Icon(focus=(180,130)); i.put(flame(outer=('gold','amber','flame','flame'),mid=('straw','gold','amber'),core=('cream','cream')),256,150,330)
    i.put(heart(('rose','ruby','ruby','wine'),shine=False),256,310,390)
    arm=S([(256,236,1),(232,200),(206,130,1),(256,142),(306,130,1),(280,200)]); c=(256,240)
    for k in range(4): i.add(AF.translate(AF.scale(AF.rotate(arm,90*k,origin=c),.92,.92,origin=c),0,50),['cream','straw','gold','amber'][(0,1,3,2)[k]],group='gold')
    i.add(circ(256,290,27),'cream',group='gold'); return i
def goblin(skin=('lime','leaf','emerald'),eyes='gold'):
    """snarling goblin or orc face, front"""
    a=Part(); f=lambda k,g:mirror(g) if k else g
    for k in(0,1): a.add(f(k,S([(130,190,1),(70,150),(4,120,1),(40,220),(140,290,1)])),[skin[1],skin[2]][k],[f(k,L((20,130),(150,250)))],group=skin[1])
    a.add(S([(256,40),(350,64),(398,150),(396,270),(360,380),(300,452),(256,464),(212,452),(152,380),(116,270),(114,150),(162,64)]),[skin[0],skin[1],skin[1],skin[2]],[line((256,30),(250,140),(256,210)),line((100,300),(180,300),(256,210)),line((412,300),(332,300),(256,210))],group=skin[1])
    for k in(0,1):
        a.add(f(k,S([(140,170,1),(236,220,1),(216,256),(170,250)])),eyes); a.mark(f(k,circ(198,228,11))); a.mark(f(k,tube([(128,158),(190,176),(244,214)],[8,16,10])))
    a.mark(circ(238,300,8)); a.mark(circ(274,300,8))
    a.add(S([(160,350),(256,332),(352,350),(320,404),(256,416),(192,404)]),'night'); 
    for x in(196,316): a.add(Polygon([(x-20,402),(x,320),(x+20,402)]),'cream')
    return a
def pine(i,x,y,h,cols=('lime','leaf','emerald','moss')):
    """fir tree standing at x,y"""
    w=h*.3; i.add(box(x-h*.055,y-h*.2,x+h*.055,y),'brown')
    for a,b,k in((.16,.6,1),(.4,.8,.78),(.62,1,.55)):
        i.add(S([(x,y-h*b,1),(x+w*k*.45,y-h*(a+b*.7)/1.7),(x+w*k,y-h*a,1),(x,y-h*(a-.05)),(x-w*k,y-h*a,1),(x-w*k*.45,y-h*(a+b*.7)/1.7)]),[cols[1],cols[2]] if k==1 else [cols[0],cols[1]] ,[bow((x+3,y-h*b-9),(x+w*.12,y),.04)],group=cols[1])
    return i
def hooded(pose,cloth=('violet','purple','indigo'),mask=None,**kw):
    """figure with a hood instead of hair"""
    a=figure(pose,**kw); j=POSES[pose] if isinstance(pose,str) else pose; (hx_,hy),(nx,ny),(px,py)=j[0],j[1],j[2]; ux,uy=px-nx,py-ny; d=math.hypot(ux,uy); ux/=d;uy/=d; vx,vy=uy,-ux
    q=lambda u,v:(hx_+ux*u+vx*v,hy+uy*u+vy*v)
    H=S([(*q(-104,-52),1),q(-66,20),q(-30,62),q(24,60),q(74,34),q(80,-30),q(50,-66),q(-10,-74)]); F=S([q(-34,30),q(-20,56),q(20,54),q(42,34),q(40,2),(*q(6,-10),1),q(-24,6)])
    a.add(H.difference(F),list(cloth),[bow(q(-110,-10),q(120,-20),.1)],group=cloth[0])
    if mask: a.add(F.intersection(Polygon([q(14,-100),q(14,100),q(120,100),q(120,-100)])),mask,group=cloth[0])
    return a
def stuck(head=False,feather=('ruby','rose')):
    a=Part(grip=(256,130)); p=[(256,130),(256,470)]; a.add(tube(p,[30,30]),['wood','brown'],across(p,[.4],60),group='wood')
    for m in(0,1):
        g=Polygon([(250,330),(184,384),(184,508),(250,452)]); a.add(mirror(g) if m else g,feather[m],[L((170,470),(262,400))],group=feather[0])
    return a
def shields():
    i=Icon(focus=(190,140)); i.put(shield(rim=('lilac','violet','purple'),field=('violet','purple','indigo'),charge=None),140,160,300,-10); i.put(shield(rim=('ice','aqua','teal'),field=('sky','azure','cobalt'),charge=None),250,246,310,-3); i.put(shield(rim=('straw','gold','amber','gold','amber'),field=('rose','ruby','ruby','wine')),366,340,330,6); return i
def horde():
    """over the ring of spears and away"""
    i=Icon(focus=(320,130))
    for x,y,r in((60,372,-24),(178,410,-8),(302,410,8),(420,372,24)):
        F=lambda g:AF.translate(AF.rotate(g,r,origin=(0,0)),x,y)
        i.add(F(box(-15,30,15,130)),['wood','brown'],[F(L((-30,80),(30,80)))],group='brown'); i.add(F(box(-24,18,24,40)),'gold',group='gold')
        i.add(F(Polygon([(0,-104),(-38,-22),(-20,20),(0,20)])),['cream','ice'],group='ice'); i.add(F(Polygon([(0,-104),(38,-22),(20,20),(0,20)])),['sky','azure'],group='ice')
    i.put(figure('leap',tunic=('lime','leaf','emerald'),legs=('copper','brown'),cloak=('rose','ruby'),hair=('leather','copper')),244,120,400,-6); return i
def arrowshield():
    i=Icon(focus=(300,200)); i.put(round_shield(rim=('straw','gold','amber'),field=('sky','azure'),boss='gold'),320,300,390)
    for x,y,r in((290,170,106),(300,330,80)):
        i.add(star(x,y,58,28,8,20),['cream','straw'],group='gold'); i.put(stuck(),x,y,300,r,grip=True)
    return i
def mountain():
    """steel will: a heart forged of steel, riveted and banded in gold"""
    i=Icon(focus=(170,130)); H=S([(256,120,1),(200,50),(110,34),(26,100),(24,210),(90,330),(180,420),(256,494,1),(332,420),(422,330),(488,210),(486,100),(402,34),(312,50)])
    i.add(H,['ice','ice','steel','steel','slate','slate','storm'],[line((-10,170),(130,190),(256,300)),line((522,170),(382,190),(256,300)),line((60,400),(170,350),(256,300)),line((452,400),(342,350),(256,300))],group='steel')
    B=tube([(256,90),(256,300),(256,520)],[62,58,50]).intersection(H).union(tube([(0,262),(120,238),(256,232),(392,238),(512,262)],[60]*5).intersection(H))
    i.add(B,['straw','gold','gold','amber','amber'],[L((200,170),(312,170)),L((200,340),(312,340)),L((130,190),(130,290)),L((382,190),(382,290))],group='gold')
    i.add(Polygon([(256,158),(330,234),(256,310),(182,234)]),['rose','ruby','ruby','wine'],[L((256,150),(256,320)),L((170,234),(340,234))],group='ruby')
    for x,y in((104,108),(408,108),(150,336),(362,336)): i.add(circ(x,y,20),'straw',group='gold')
    return i
def favored():
    """the hunter's chosen prey: a bounty sheet nailed up with a dagger"""
    i=Icon(focus=(180,130)); T=lambda g:AF.rotate(g,-5,origin=(256,256))
    i.add(T(S([(84,66,1),(180,74),(300,60),(430,70,1),(424,260),(440,400),(420,500,1),(350,480),(300,506,1),(200,488),(80,502,1),(92,300)])),['cream','paper','straw','straw','bone'],[T(line((70,170),(130,190),(256,120))),T(line((450,180),(380,190),(256,120))),T(L((70,420),(180,400))),T(L((340,400),(450,420)))],group='cream')
    i.put(goblin(),250,310,330,-5); i.put(dagger(grip='ruby'),296,96,250,206); return i
def beasteye():
    """a hunting cat's eye in its fur"""
    i=Icon(focus=(230,230)); T=lambda g:AF.rotate(g,8,origin=(256,256))
    i.add(T(Polygon([(4,300),(30,190),(90,160),(100,96),(170,110),(210,44),(270,92),(340,50),(380,110),(460,90),(470,160),(510,190),(470,250),(490,310),(430,330),(420,400),(350,390),(300,450),(240,410),(170,430),(140,370),(70,370),(70,320)]).buffer(6).buffer(-6)),['fur','copper','brown','brown','umber','cocoa'],[T(q) for q in rays(256,250,[-160,-132,-104,-76,-48,-22,20,50,85,118,150])],group='brown')
    E=P("M40 300C110 170 230 130 330 150C400 164 450 200 480 226C440 320 340 372 240 366C150 360 90 330 40 300Z"); i.add(T(E.buffer(12)),'night'); i.add(T(E),['cream','straw'],[T(q) for q in rays(256,252,[-120,-60,60,120])],group='straw')
    I=circ(262,250,112).intersection(E); i.add(T(I),['straw','gold','amber','flame'],[T(q) for q in rays(262,250,range(-90,270,45))],group='gold'); i.mark(T(P("M262 148Q296 250 262 356Q228 250 262 148Z"))); i.add(T(circ(214,206,20)),'cream'); return i
def foeslayer():
    """crossed arrows under a horned skull"""
    i=Icon(focus=(230,200))
    for m in(0,1): i.put(squash(arrow(feather=('rose','ruby'),shaft=('wood','brown')),1.5),256,256,660,[45,-45][m])
    f=lambda k,g:mirror(g) if k else g
    for k in(0,1): p=[(200,190),(130,200),(84,140),(110,70)]; i.add(f(k,tube(p,[70,60,42,8])),['straw','amber','brown'] if not k else ['gold','amber','brown'],[f(k,q) for q in across(p,[.45],110)],group='amber')
    i.put(skull(eyes='flame'),256,276,270); return i
def chameleon():
    i=auto('chameleon-glyph',['lime','leaf','aqua','teal','violet'],['leaf','teal'],focus=(400,130),panes=13)
    x,y=holes(silhouette('chameleon-glyph'))[0].centroid.coords[0]; i.add(circ(x,y,34),['straw','gold'],group='gold'); i.mark(circ(x+4,y,13)); return i
def target():
    """arrow in the gold of a straw target"""
    i=Icon(focus=(200,190))
    for k in(0,1): g=tube([(190,330),(120,504)],[44,40]); i.add(mirror(g) if k else g,['wood','brown'][k],group='wood')
    c=(246,250)
    for r,co,n in((206,('straw','gold','amber'),45),(158,('rose','ruby','wine'),60),(104,('cream','ice'),90),(56,('straw','gold'),180)): i.add(circ(*c,r),list(co),rays(*c,range(20+r%7*4,380,n)),group=co[1])
    i.add(star(*c,42,20,7),'night'); i.put(stuck(feather=('sky','azure')),*c,330,225,grip=True); return i
def heel():
    """one arrow in the heel of a colossus"""
    i=Icon(focus=(190,330)); bare(i,('tan','bronze'),('fur','brown'))
    x,y=196,370; i.add(star(x,y,84,38,8,10),['rose','ruby','ruby'],rays(x,y,[-60,60,180]),group='ruby'); i.put(stuck(feather=('sky','azure')),x,y,300,118,grip=True); return i
def giantman():
    """a giant wades through the forest, club on his shoulder"""
    i=Icon(focus=(230,130)); p=[(120,300),(90,170),(60,40)]; i.add(tube(p,[40,64,104]),['wood','brown','umber'],across(p,[.4,.7],150),group='wood')
    i.add(S([(60,512,1),(56,330),(110,240),(200,210),(312,210),(400,240),(460,330),(470,512,1)]),['peach','tan','bronze','bronze'],[line((256,200),(262,330),(256,520)),line((40,350),(150,330),(256,350),(370,330),(480,350)),line((130,220),(160,330),(140,520)),line((390,220),(356,330),(380,520))],group='tan')
    i.add(S([(330,200,1),(410,236,1),(250,470),(130,520,1),(90,440,1),(230,380)]),['fur','brown'],[L((250,300),(330,420))],group='brown')
    i.add(S([(76,250),(116,234),(160,250),(164,300),(120,322),(78,304)]),'peach',[L((60,280),(180,276))],group='tan')
    i.add(S([(256,24),(330,50),(352,120),(340,200),(256,250),(172,200),(160,120),(182,50)]),['peach','peach','tan'],[line((256,10),(250,60),(256,96)),line((140,100),(210,90),(256,96),(302,90),(372,100))],group='tan')
    i.add(S([(160,140,1),(196,196),(256,176),(316,196),(352,140,1),(356,240),(310,310),(256,350,1),(202,310),(156,240)]),['copper','flame','leather'],[L((256,170),(256,360)),line((150,220),(210,250),(200,330)),line((362,220),(302,250),(312,330))],group='flame')
    i.add(S([(226,216),(256,206),(286,216),(256,232)]),'night'); i.add(S([(256,120),(280,176),(256,190),(232,176)]),'peach',group='tan')
    for s in(-1,1): i.mark(circ(256+48*s,136,10)); i.mark(tube([(256+22*s,118),(256+74*s,106)],11))
    for x,h in((60,170),(170,130),(300,150),(440,190)): pine(i,x,512,h)
    return i
def giantaxe():
    """axe over a giant's foot"""
    i=Icon(focus=(330,120)); bare(i,('tan','bronze'),('fur','brown'),lambda g:AF.translate(g,-60,40)); i.put(axe(double=True,blade=('cream','ice','sky','azure')),320,190,480,40); return i
def growpotion():
    """a giant fills the whole flask, the firs reach to his chest"""
    i=Icon(focus=(190,220)); i.put(potion(liquid=('straw','amber','flame')),256,256,490); I=circ(256,331,150)
    i.add(I,['straw','gold','amber','flame'],rays(256,331,[-160,-110,-70,-20]),group='gold')
    q=giantman(); x0,y0,x1,y1=q.bounds(); F=lambda g:AF.translate(AF.scale(g,.98,.98,origin=(256,150)),0,170)
    keep=[(F(p),c,g) for p,c,g in q.p if g!='wood']; 
    for p,c,g in keep: 
        for d in polys(p.intersection(I)):
            if d.area>260: i.add(d,c,group=g)
    i.marks+=[(F(p),c) for p,c in q.marks if p.centroid.x>200]; return i
def hordebreak():
    """one sweep, two foes"""
    i=Icon(focus=(300,250)); i.put(goblin(('copper','flame','ruby')),370,190,280,8); i.put(goblin(),160,300,320,-8)
    i.add(S([(10,430,1),(150,440),(310,360),(420,230),(500,20,1),(500,220),(410,380),(260,480),(110,490)]),['cream','straw','gold','amber'],[L((180,400),(230,510)),L((320,320),(400,430)),L((400,220),(510,270))],group='gold'); return i
def twoarrows():
    """bow that looses two arrows at once"""
    i=Icon(focus=(400,150)); i.put(bow_arms(string='ice'),190,256,480)
    for a,y in((68,196),(112,316)): i.put(squash(arrow(feather=[('rose','ruby'),('sky','azure')][a>90]),1.5),290,y,400,a)
    return i
def ammo(head=('cream','ice','azure'),fe=(('ruby','rose'),('azure','sky')),spark_=None):
    """a tied sheaf of arrows"""
    i=Icon(focus=(230,100))
    for r,k in((-34,0),(34,1),(-17,1),(17,0),(0,1)): i.put(squash(arrow(head=head,feather=fe[k]),1.45),256+3.0*r,256,480-abs(r)*1.2,r)
    i.add(S([(196,276,1),(256,290),(316,276,1),(312,326,1),(256,340),(200,326,1)]),['straw','gold','amber'],[L((232,260),(236,350)),L((280,260),(276,350))],group='gold')
    if spark_: mini(i,96,300,130,0,spark_); mini(i,420,320,110,10,spark_)
    return i
def tornado():
    """funnel of wind: bright bands race round a deep core"""
    a=Part(); E=[(270,500,8,6),(250,440,40,16),(284,370,82,24),(238,290,130,34),(270,196,184,46),(256,100,240,58)]; T=lambda g:AF.rotate(g,-5,origin=(256,256))
    for (x0,y0,w0,h0),(x1,y1,w1,h1) in zip(E,E[1:]): a.add(T(unary_union([circ(x0,y0,w0*.86,h0),circ(x1,y1,w1*.86,h1)]).convex_hull),'cobalt',group='azure')
    for k,(x,y,w,h) in enumerate(E[1:]):
        n=48+k*3 if k else 36; c=[('sky','azure'),('ice','sky'),('aqua','teal','azure'),('cream','ice','sky'),('cream','ice','aqua','sky')][k]
        if k<4: a.add(T(arc(x,y-10,w,-22,200,n,8,h+8)),list(c),[T(L((x+w*q,y-60),(x+w*q*.8,y+110))) for q in((-.35,.45) if k>1 else (.1,))],group='sky')
    x,y,w,h=E[-1]; O=circ(x,y,w,h); a.add(T(O),['cream','ice','aqua','sky','azure'],[T(q) for q in rays(x,y,[-150,-60,20,75,140])],group='sky'); a.add(T(circ(x+4,y-2,w-48,h-24)),['azure','cobalt'],[T(L((x+20,0),(x+40,200)))],group='azure'); return a
def whirl():
    """two blades fly round in the spin"""
    i=Icon(focus=(180,100)); i.put(tornado(),256,256,480)
    i.put(sword(),390,370,270,118); i.put(sword(grip='violet'),110,330,250,-62); return i
def airring():
    i=Icon(focus=(200,120)); i.put(ring(stone=('cream','ice','aqua','aqua','teal','teal')),256,330,360); i.put(tornado(),256,140,290); return i
def woods():
    i=Icon(focus=(320,130)); i.add(circ(300,170,130),['cream','straw','gold'],rays(300,170,[-130,-70,-10]),group='straw')
    i.add(S([(6,506,1),(20,430),(256,410),(492,430),(506,506,1)]),['leaf','emerald','moss'],[L((130,400),(110,520)),L((390,400),(410,520))],group='emerald')
    pine(i,330,440,300,('aqua','teal','petrol','petrol')); pine(i,112,466,410); pine(i,424,476,360,('leaf','emerald','moss','moss'))
    i.add(S([(256,424,1),(296,424,1),(270,456),(300,506,1),(180,506,1),(220,456)]),['cream','straw'],group='straw'); return i
def aware():
    """a ranger listens to the land: rings run out from the hood"""
    i=Icon(focus=(256,190))
    for r,c in((150,('cream','ice')),(204,('aqua','sky')),(256,('teal','azure'))):
        for a in(180,0): i.add(arc(256,220,r,a-46,a+46,42,8),list(c),[L((0,220),(512,220))],group='aqua')
    i.add(S([(256,10,1),(340,70),(372,190),(352,310),(440,370),(470,506,1),(42,506,1),(72,370),(160,310),(140,190),(172,70)]),['lime','leaf','emerald','emerald','moss'],[line((256,0),(256,80)),line((120,190),(170,190),(200,120)),line((392,190),(342,190),(312,120)),line((150,310),(210,350),(200,520)),line((362,310),(302,350),(312,520))],group='emerald')
    i.add(S([(256,82,1),(316,140),(326,230),(300,310),(256,346),(212,310),(186,230),(196,140)]),['tan','bronze'],[line((180,150),(256,136),(332,150))],group='tan')
    for s in(-1,1): i.mark(tube([(256+16*s,226),(256+34*s,234),(256+54*s,224)],10))
    i.mark(tube([(238,300),(256,304),(276,298)],9)); i.add(circ(256,366,30),'gold',group='gold'); i.add(star(256,174,28,11),'cream') if 0 else None; return i
def iounaware():
    """dark blue stone circling on its own"""
    i=Icon(focus=(200,160)); R=lambda a0,a1:AF.rotate(arc(256,256,246,a0,a1,34,20,84),-22,origin=(256,256))
    i.add(R(180,360),['amber','brown'],group='gold'); i.put(shard(('cream','sky','azure','cobalt','indigo')),256,256,470,14); i.add(R(0,180),['straw','gold','amber'],[AF.rotate(L((x,250),(x+8,380)),-22,origin=(256,256)) for x in(170,340)],group='gold'); mini(i,440,80,130); mini(i,70,420,100); return i
def hat():
    i=Icon(focus=(190,180)); i.put(feather(('rose','ruby','ruby','wine')),372,176,330,24)
    i.add(S([(140,330,1),(170,200),(250,90),(330,60,1),(350,130),(400,250),(410,320,1),(270,372)]),['lime','leaf','leaf','emerald'],[line((330,50),(270,190),(270,390)),line((150,250),(260,230),(390,230))],group='leaf')
    i.add(S([(140,300,1),(270,340),(408,290,1),(414,340,1),(280,396),(130,350,1)]),['gold','amber'],[L((230,300),(220,400)),L((330,300),(340,400))],group='gold')
    i.add(S([(10,450,1),(80,350),(140,330),(270,386),(400,330),(456,300),(500,270,1),(480,370),(400,430),(250,460),(110,440)]),['leaf','emerald','emerald','moss'],[line((130,320),(150,390),(120,460)),L((262,370),(256,480)),L((384,320),(400,450))],group='emerald'); return i
def tide():
    """alone against the breaking wave"""
    i=Icon(focus=(230,80))
    i.add(S([(6,506,1),(16,290),(80,130),(210,40),(350,40),(440,110),(462,190),(440,250,1),(390,190),(320,166),(258,200),(236,280),(262,370),(340,430),(500,450),(506,506,1)]),['ice','aqua','teal','azure','cobalt'],[line((250,30),(140,200),(120,520)),line((330,30),(200,180),(190,350),(250,520)),line((0,400),(120,390),(260,360)),line((40,160),(130,200),(240,280))],group='teal')
    for x,y,r in((200,52,40),(270,36,42),(344,42,44),(410,86,42),(452,144,38),(458,206,32)): i.add(circ(x,y,r),['cream','ice'][x%4//2],group='cream')
    i.put(figure('stand',tunic=('amber','flame','ruby'),legs=('brown','umber')),392,340,290,flip=True); i.put(round_shield(field=('ruby','wine')),318,330,130,cuts=False); return i
def sidestep():
    """the blow meets only an after-image"""
    i=Icon(focus=(330,120)); J=[(250,92),(240,154),(270,290),(330,190),(390,140),(150,190),(90,250),(330,376),(350,480),(220,390),(180,484)]
    q=S([(120,60),(170,40),(210,80),(204,130),(250,190),(240,290),(230,400),(250,490,1),(170,480),(150,390),(110,490,1),(50,480),(80,360),(70,250),(60,180),(116,130),(98,90)])
    i.add(q,['lilac','violet','purple','indigo'],[line((80,150),(160,130),(240,150)),line((40,270),(150,280),(260,260)),line((150,280),(160,400),(160,500))],group='violet')
    i.put(figure(J,tunic=('lime','leaf','emerald'),legs=('copper','brown')),350,262,470,16)
    i.put(sword(),104,190,370,108); return i
def evadering():
    i=Icon(focus=(200,120))
    for p,w,c in(([(210,220),(110,190),(-20,230)],[60,54,6],('aqua','teal')),([(190,330),(90,320),(-40,370)],[70,60,6],('ice','sky')),([(240,430),(130,450),(10,490)],[56,50,6],('sky','azure'))): i.add(tube(p,w),c,across(p,[.55],110),group='sky')
    i.put(ring(stone=('cream','mint','leaf','leaf','emerald','moss')),330,256,480,12); return i
def ear():
    i=Icon(focus=(300,170))
    for r,c in((120,('cream','straw')),(180,('lilac','violet')),(240,('violet','purple'))): i.add(arc(270,270,r,128,232,46,8),list(c),[L((0,262),(270,270))],group=c[0])
    i.add(S([(270,60),(350,14),(440,40),(492,130),(480,240),(420,320),(396,400),(350,480),(286,490),(256,430),(270,360),(250,260),(240,150)]),['peach','peach','tan','tan'],[line((360,0),(350,60),(346,100)),line((510,190),(440,200),(410,190)),line((410,340),(360,330),(330,320)),line((230,250),(290,240),(310,220))],group='tan')
    i.add(S([(310,150),(356,90),(420,110),(430,190),(390,260),(350,320),(330,390),(296,400),(300,330),(292,240)]),['bronze','cocoa'],[L((290,250),(420,230))],group='bronze')
    i.add(tube([(330,210),(350,150),(392,160),(386,220),(340,270)],[20,34,34,32,22]),'peach',group='tan'); return i
def dash():
    i=Icon(focus=(330,120))
    for p,w in(([(230,150),(100,150),(-40,120)],[44,40,6]),([(220,250),(70,270),(-60,250)],[50,46,6]),([(170,400),(60,430),(-50,430)],[44,38,6])): i.add(tube(p,w),['ice','sky','azure'],across(p,[.4,.7],90),group='sky')
    i.put(hooded('run',('violet','purple','indigo'),mask='ruby',tunic=('violet','purple','indigo'),legs=('slate','storm'),belt='ruby',cloak=('rose','ruby','wine')),280,256,480); i.put(dagger(),440,150,190,60); return i
def elusive():
    """a hooded shape that comes apart in smoke as you reach for it"""
    i=Icon(focus=(256,170))
    for p,w in(([(300,330),(300,440),(200,480),(90,440),(30,470)],[190,130,80,46,6]),([(220,340),(150,390),(70,350),(10,370)],[120,80,46,6]),([(340,350),(400,420),(360,490),(440,500),(500,450)],[120,90,56,36,6])): i.add(tube(p,w),['lilac','violet','violet','purple'],across(p,[.3,.52,.76],220),group='violet')
    i.put(hood(cloth=('lilac','lilac','violet','purple','violet')),270,206,390); mini(i,70,150,90,0,('cream','lilac','lilac','violet')); mini(i,470,120,80,0,('cream','lilac','lilac','violet')); return i
def laurel():
    i=Icon(focus=(180,130)); f=lambda k,g:mirror(g) if k else g
    for k in(0,1):
        i.add(f(k,arc(256,250,196,96,240,22,10)),'brown',group='gold')
        for n,a in enumerate((108,134,160,186,212,238)):
            x,y=256+196*math.cos(math.radians(a)),250+196*math.sin(math.radians(a))
            for d,co in((46,('gold','amber')),(-38,('lime','leaf'))):
                q=Icon(); petal(q,x,y,70,122,a+d,['lime','leaf','emerald'][k+n//3] if d<0 else ['straw','gold','amber'][k+n//3],mid=False); 
                for s,c,_ in q.p: i.add(f(k,s),c,group='leaf' if d<0 else 'gold')
    i.add(S([(256,440),(330,400),(350,450),(256,466),(162,450),(182,400)]),['rose','ruby'],group='ruby'); 
    for k in(0,1): i.add(f(k,S([(250,440,1),(180,506,1),(214,500),(232,512,1),(276,450,1)])),['ruby','wine'][k],group='ruby')
    i.put(star5(),256,238,230); return i
def assassin():
    i=auto('hooded-assassin',['lilac','violet','purple','purple','indigo'],focus=(330,90),drop=(1,2),panes=9)
    i.add(S([(344,166,1),(352,136),(404,106,1),(398,160),(368,186)]),'tan',group='tan'); i.mark(circ(380,140,8,10))
    i.add(S([(270,290),(362,284),(378,300),(380,360),(372,418),(412,430,1),(412,444,1),(340,444,1),(340,400),(330,340),(260,350)]).buffer(6),['slate','storm'],[L((320,270),(340,350)),L((330,400),(390,400))],group='slate')
    i.add(circ(466,254,30),'tan',group='tan'); i.put(dagger(),440,316,230,200,grip=False); i.add(tube([(300,196),(350,176)],26),'gold',group='gold'); return i
ICONS={'own-deflect-missiles':deflect,'cut-diamond':diamond,'high-punch':flurry,'yin-yang':yinyang,'fire-punch':kifist,'high-kick':highkick,'pagoda':pagoda,'dodging':evasion,'meditation':meditation,
 'open-palm':openpalm,'praying-mantis':mantis,'enlightenment':perfect,'vibrating-ball':quiver,'falling':prone,'falling~slow':slowfall,'lotus':lotus,'knocked-out-stars':stunned,'lotus-flower':lily,'barefoot':barefoot,'muscular-torso':wholebody,
 'expanded-rays':auragrow,'rosa-shield':aurashield,'sun-priest':priest,'sword-altar':sacredsword,'glowing-hands':layhands,'heart-shield':divinehealth,'spiked-halo':nimbus,'holy-grail':grail,'templar-heart':templar,
 'shield-echoes':shields,'encirclement':horde,'arrows-shield':arrowshield,'mountaintop':mountain,'human-target':favored,'beast-eye':beasteye,'target-arrows':foeslayer,'chameleon-glyph':chameleon,
 'archery-target':target,'achilles-heel':heel,'giant':giantman,'giant~slayer':giantaxe,'giant~growth':growpotion,'multiple-targets':hordebreak,'split-arrows':twoarrows,
 'arrow-cluster':ammo,'arrow-cluster~1':lambda:ammo(('ice','sky','cobalt'),spark_=('cream','ice','sky','azure')),'arrow-cluster~2':lambda:ammo(('lilac','violet','purple'),(('purple','violet'),('magenta','pink')),('cream','lilac','lilac','violet')),
 'arrow-cluster~3':lambda:ammo(('straw','gold','amber'),(('ruby','flame'),('flame','amber')),('cream','straw','gold','amber')),
 'whirlwind':whirl,'whirlwind~ring':airring,'forest':woods,'awareness':aware,'awareness~stone':iounaware,'robin-hood-hat':hat,'wave-strike':tide,'dodge':sidestep,'dodge~ring':evadering,'human-ear':ear,
 'running-ninja':dash,'own-elusive':elusive,'laurels':laurel,'hooded-assassin':assassin}
USE={'feature.slow-fall':'falling~slow','item.giant-slayer':'giant~slayer','item.potion-of-growth':'giant~growth','item.ammunition-1':'arrow-cluster~1','item.ammunition-2':'arrow-cluster~2','item.ammunition-3':'arrow-cluster~3',
 'item.ring-of-elemental-command-air':'whirlwind~ring','item.ioun-stone-of-awareness':'awareness~stone','item.ring-of-evasion':'dodge~ring'}
