from glass import *
from parts import *
L=lambda *p:LineString(p)
def ell(x,y,a,b): return circ(x,y,a,b)
def one(part,rot=0,size=500,name='',focus=(190,140),**k):
    i=Icon(name,focus=focus); i.put(part,256,256,size,rot,cuts=True,**k); return i
def buckle(a,x,y,w=44,h=52,col='gold',inn='umber'):
    a.add(box(x-w/2,y-h/2,x+w/2,y+h/2).buffer(5),col,group='gold'); a.mark(box(x-w/2+13,y-h/2+14,x+w/2-13,y+h/2-14),'#3a1c12')
def wheel(a,x,y,r,rim=('straw','gold','amber','wood'),n=8,hub='gold',inside='cocoa',spoke='wood',t=.24,ry=None):
    k=(ry or r)/r; E=lambda q:circ(x,y,q,q*k)
    a.add(E(r),list(rim),[AF.scale(l,1,k,origin=(x,y)) for l in rays(x,y,range(10,370,60))],group=rim[1]); a.add(E(r*(1-t)),inside,group=inside)
    sp=unary_union([LineString([(x,y),(x+r*(1-t)*math.cos(math.radians(g)),y+r*k*(1-t)*math.sin(math.radians(g)))]).buffer(r*.06+4) for g in [i*360/n+12 for i in range(n)]]).intersection(E(r*(1-t)))
    a.add(sp,spoke,group=rim[1]); a.add(E(r*.24),hub,group=rim[1])
# ------------------------------------------------------------------ group 1
def knapsack():
    a=Part()
    a.add(tube([(70,220),(110,70),(256,14),(402,70),(442,220)],40),['wood','leather','brown'],across([(70,220),(110,70),(256,14),(402,70),(442,220)],[.25,.5,.75],90),group='leather')
    a.add(tube([(196,250),(166,84)],74),['cream','paper','straw'],[bow((120,150),(240,130),.06)],group='cream'); a.add(ell(165,78,37,22),'gold',group='cream'); a.mark(ell(165,78,17,9),'#6e3b26')
    a.add(S([(300,240,1),(300,110),(322,96),(322,66,1),(358,66,1),(358,96),(384,110),(384,240,1)]),['aqua','teal'],[bow((280,150),(400,150))],group='teal'); a.add(box(320,44,360,74),'wood')
    a.add(S([(62,190,1),(450,190,1),(480,420),(430,494),(82,494),(32,420)]),['copper','leather','leather','brown','umber'],[line((120,180),(110,360),(120,510)),line((392,180),(402,360),(392,510)),L((256,180),(256,510))],group='leather')
    F=S([(44,176,1),(100,140),(412,140),(468,176,1),(456,310),(370,372),(256,392),(142,372),(56,310)])
    a.add(F,['gold','amber'],rays(256,200,[20,60,90,120,160]),group='gold'); a.add(F.buffer(-26),['tan','copper','copper','leather'],[bow((200,130),(180,400),.05),bow((312,130),(332,400),-.05),bow((30,250),(480,250),-.06)],group='copper')
    for x in(150,362): a.add(tube([(x,150),(x,452)],40),['umber','cocoa'],group='umber'); buckle(a,x,380,56,54)
    return one(a,-5)
def backpack():
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g); a.add(f(S([(110,300,1),(60,290),(24,330),(22,450),(60,484),(120,480,1)])),['leaf','emerald'] if not m else ['emerald','moss'],[f(bow((10,356),(130,346)))],group='emerald')
    a.add(S([(120,130,1),(392,130,1),(424,260),(430,440),(396,500),(116,500),(82,440),(88,260)]),['lime','leaf','emerald','moss'],[L((256,120),(256,510)),bow((60,310),(450,310),.03)],group='emerald')
    a.add(S([(146,372,1),(366,372,1),(376,470),(340,496),(172,496),(136,470)]),['copper','leather'],[L((256,360),(256,510))],group='leather'); a.add(S([(134,350,1),(378,350,1),(366,400),(256,430),(146,400)]),['tan','copper'],[L((256,340),(256,440))],group='leather'); buckle(a,256,422,44,42)
    a.add(S([(92,140,1),(420,140,1),(430,250),(370,300),(256,316),(142,300),(82,250)]),['tan','copper','leather','brown'],[line((190,130),(180,320)),line((322,130),(332,320))],group='leather')
    for x in(182,330): a.add(tube([(x,30),(x,300)],34),['cocoa'],group='umber'); buckle(a,x,276,48,48)
    p=[(78,96),(434,96)]; B=tube(p,124); a.add(B.difference(box(165,0,199,300)).difference(box(313,0,347,300)),['sky','azure','cobalt'],[L((256,0),(256,200)),L((60,112),(460,112))],group='azure')
    a.add(ell(436,96,54,62),'azure',group='azure'); a.add(ell(436,96,34,40),'cream'); a.add(ell(436,96,16,20),'azure',group='azure')
    return one(a,-4)
def cash():   # alms box
    a=Part(); T=Polygon([(40,232),(170,160),(470,180),(350,262)]); 
    a.add(T,['tan','wood'],[L((40,232),(470,180))],group='wood'); a.add(Polygon([(166,216),(196,198),(356,210),(330,230)]),'night')
    a.add(circ(262,140,80).intersection(Polygon([(0,0),(512,0),(512,232),(330,224),(166,208),(0,200)])),['cream','straw','gold'],[bow((160,150),(360,110),.1)],group='gold'); a.mark(star(262,130,40,16),'#a0592c')
    a.add(Polygon([(40,232),(350,262),(350,504),(56,462)]),['copper','wood','leather','brown'],[bow((30,310),(360,342)),bow((30,388),(360,424)),L((200,230),(204,510))],group='wood')
    a.add(Polygon([(350,262),(470,180),(456,410),(350,504)]),['brown','umber'],[L((350,342),(470,256)),L((350,424),(470,330))],group='brown')
    for q in(Polygon([(36,228),(82,232),(94,470),(52,466)]),Polygon([(320,258),(352,262),(352,508),(320,502)])): a.add(q,['ice','slate'],[bow((20,350),(400,372))],group='slate')
    a.add(AF.translate(AF.scale(P("M256 480C150 394 34 300 34 180C34 96 96 40 164 40C212 40 242 72 256 112C270 72 300 40 348 40C416 40 478 96 478 180C478 300 362 394 256 480Z"),.29,.29,origin=(256,256)),-50,106),['rose','ruby'],[L((206,250),(206,500))],group='ruby')
    a.add(ell(414,66,48,52),['straw','gold'],[bow((360,80),(470,50),.1)],group='gold'); a.add(ell(100,74,50,44),['straw','amber'],[bow((40,90),(160,60),.1)],group='gold')
    return one(a)
def ear(a,x,y,r,s=1,cols=('cream','straw','gold','amber')):
    g=[AF.rotate(circ(sx*24,-30-k*48,19,40),sx*24,origin=(sx*24,-30-k*48)) for k in range(4) for sx in(-1,1)]+[circ(0,-232,17,44),box(-16,-210,16,0)]
    T=lambda q:AF.translate(AF.rotate(AF.scale(q,s,s,origin=(0,0)),r,origin=(0,0)),x,y)
    a.add(T(unary_union(g).buffer(3).buffer(-3)),list(cols),[T(L((0,-300),(0,20))),T(L((-70,-150),(0,-108),(70,-150))),T(L((-70,-64),(0,-24),(70,-64)))],group='gold')
def grain_bundle():
    i=Icon('',focus=(200,120))
    for x,r in((60,-34),(150,-16),(256,0),(362,16),(452,34)): i.add(tube([(256+(x-256)*.55,190),(256+(x-256)*.18,360),(256-(x-256)*.5,506)],[17,26,30]),['wood','amber'] if x%4 else ['gold','amber'],group='amber')
    for x,y,r in((118,226,-34),(394,226,34),(182,216,-15),(330,216,15),(256,250,0)): ear(i,x,y,r,.98)
    i.add(S([(196,336,1),(256,350),(316,336,1),(322,392,1),(256,406),(190,392,1)]),['rose','ruby','wine'],[L((236,320),(232,420)),L((284,320),(284,420))],group='ruby')
    i.add(S([(290,372,1),(360,380),(400,440,1),(366,436),(350,470,1),(310,420)]),'ruby',group='ruby'); return i
def potion_ball():  # antitoxin
    i=Icon('')
    for x,y,r,f in((112,356,-58,0),(404,350,58,1)): i.put(leaf(('lime','leaf','emerald','moss')),x,y,290,r,flip=bool(f))
    a=Part(); a.add(box(212,8,300,90),['wood','brown'],[L((256,0),(256,100))]); a.add(unary_union([box(206,90,306,190),box(146,200,366,440).buffer(40)]).buffer(16).buffer(-16),['cream','ice','aqua','sky','teal'],[L((100,196),(420,196)),L((90,330),(150,330)),L((360,330),(420,330)),L((256,440),(256,500))],group='aqua')
    I=box(168,222,344,422).buffer(28); a.add(I,'navy'); a.add(I.intersection(S([(0,262,1),(150,262),(230,244),(300,268),(400,250,1),(512,250,1),(512,600,1),(0,600,1)])),['mint','leaf','leaf','emerald','moss'],rays(256,344,[-140,-40,40,140]),group='leaf')
    a.add(tube([(196,100),(316,100)],38),['straw','gold'],[L((256,60),(256,130))],group='gold'); a.add(unary_union([box(232,278,280,410),box(190,320,322,368)]),'cream')
    i.put(a,256,256,500,0,cuts=True); return i
def bagpipes():
    a=Part()
    def pipe(p,w,cols,tip='cream',m=.55):
        a.add(tube(p,w),list(cols),across(p,[m-.2],120),group='wood'); l=LineString(curve(p))
        q=l.interpolate(1,True); q2=l.interpolate(.87,True); a.add(LineString([(q2.x,q2.y),(q.x,q.y)]).buffer(w*.8,cap_style=2),tip,group='cream')
        r=[l.interpolate(t,True) for t in(m,m+.09)]; a.add(LineString([(r[0].x,r[0].y),(r[1].x,r[1].y)]).buffer(w*.85,cap_style=2),'gold',group='gold')
    pipe([(200,330),(110,240),(20,190)],34,('wood','brown')); pipe([(300,250),(400,100),(456,10)],44,('copper','brown'),m=.5); pipe([(350,280),(450,170),(500,110)],40,('leather','umber'),m=.36); pipe([(260,250),(284,150),(300,76)],40,('wood','leather'),m=.3)
    p=[(230,400),(170,470),(100,560)]; a.add(tube(p,[40,40,74]),['wood','copper','brown'],across(p,[.4,.8],100),group='wood'); 
    for t in(.45,.58,.7): q=LineString(curve(p)).interpolate(t,True); a.mark(circ(q.x,q.y,8))
    B=S([(176,390),(190,310),(280,240),(400,230),(490,300),(500,400),(430,480),(320,490),(220,450)])
    cu=[line((250,200),(280,350),(250,510)),line((350,200),(380,350),(350,520)),line((160,350),(320,330),(520,320)),line((160,430),(320,412),(520,420))]
    for q in cutby(B,cu):
        x,y=q.centroid.coords[0]; k=(x>262)+(x>366); r=(y>332)+(y>418); a.add(q,('azure','cobalt','cobalt')[r] if (k+r)%2 else ('rose','ruby','wine')[r],group='ruby')
    a.add(tube([(196,300),(196,360),(236,430)],46),['straw','gold'],[L((160,370),(260,350))],group='gold')
    return one(a)
# horse in armour: barding by material
def horse(metal=('cream','ice','steel','slate','slate'),trim='gold',pat='plate',plume=('rose','ruby','wine'),coat=('fur','brown','umber'),mane=('umber','cocoa'),armour=True,gem='ruby'):
    def f():
        i=Icon('',focus=(250,150)); f1,f2,f3=coat
        for k,(p,w) in enumerate((([(216,80),(120,80),(60,170),(24,250)],[30,70,60,6]),([(130,130),(70,220),(40,330),(2,400)],[60,80,60,6]))): i.add(tube(p,w),plume if (armour and k==0) else list(mane),across(p,[.4,.7],120),group=plume[1] if armour and k==0 else mane[0])
        N=S([(230,84),(150,110),(84,220),(44,370),(30,506,1),(350,506,1),(330,430),(290,350),(310,200)])
        if armour:
            i.add(N,list(metal),dict(plate=[line((130,90),(220,150),(320,240)),line((70,190),(190,220),(340,330)),line((30,280),(180,305),(340,420)),line((10,370),(170,390),(350,480))],splint=[line((250,60),(150,280),(120,520)),line((250,150),(210,340),(210,520)),line((270,200),(280,380),(300,520)),bow((20,330),(360,440),-.1)],
                pad=[L((60,170),(360,420)),L((10,260),(300,520)),L((240,60),(20,380)),L((320,160),(80,520)),L((350,300),(210,520))],scale=[],ring=[line((130,90),(220,150),(320,240)),line((40,260),(180,285),(340,400))],chain=[bow((40,230),(320,380),-.1),bow((10,360),(360,480),-.1)],hide=[line((120,120),(200,300),(170,520)),line((20,360),(180,340),(340,420))],stud=[bow((60,170),(320,330),-.12),bow((20,330),(340,460),-.12)],half=[line((130,90),(220,150),(320,240)),line((70,190),(190,220),(340,330)),line((20,325),(180,350),(340,440))])[pat],group=metal[2])
            if pat=='scale':
                for r in range(5,-1,-1):
                    for c in range(5):
                        x,y=30+c*76+(r%2)*38,90+r*76; q=P(f"M{x-40} {y-30}L{x+40} {y-30}L{x+40} {y+16}C{x+34} {y+46} {x+12} {y+58} {x} {y+64}C{x-12} {y+58} {x-34} {y+46} {x-40} {y+16}Z").intersection(N)
                        if q.area>900: i.add(q,metal[min(4,max(0,(r+c)//2))],group=metal[2])
            if pat in('chain','half'):
                HD=S([(190,90),(300,80),(420,250),(500,400),(440,470),(340,412),(280,385),(210,345),(180,220)]); M=N.difference(HD) if pat=='chain' else N.intersection(Polygon([(0,330),(180,356),(400,470),(400,512),(0,512)]))
                for r in range(9):
                    for c in range(8):
                        x,y=40+c*46+(r%2)*23,130+r*44; q=circ(x,y,16).difference(circ(x,y,8))
                        if M.buffer(-20).contains(Point(x,y)): i.mark(q,'#2b3a66')
            if pat=='ring':
                for x,y in((165,170),(120,245),(176,262),(75,320),(140,330),(215,372),(80,420),(155,430),(235,445),(300,470)): i.mark(circ(x,y,25).difference(circ(x,y,5)),'#1a1020'); i.mark(circ(x,y,20).difference(circ(x,y,10)),'#c4d8ee')
            if pat=='hide':   # shaggy pelt: overlapping rows of tufts
                for k,(y,cc) in enumerate(((410,'umber'),(320,'fur'),(230,'bone'))):
                    T=[(-60,y-110)]+[q for n in range(8) for q in((-40+n*62,y-26+n*7),(-22+n*62,y+44+n*7))]+[(480,y-110)]
                    i.add(Polygon(T).intersection(N).buffer(-2).buffer(2),['cream','bone','fur','brown'][k*0:][{'umber':3,'fur':2,'bone':1}[cc]],[L((150+k*20,y-130),(140+k*20,y+100))],group='fur')
            if pat=='stud':
                for x,y in((170,190),(100,290),(180,320),(250,330),(76,400),(160,430),(250,440),(240,230)): i.add(circ(x,y,17),'gold',group='gold')
            b=N.intersection(S([(0,440,1),(180,452),(330,430),(400,420,1),(400,520,1),(0,520,1)])) 
            i.add(N.difference(AF.translate(N,-26,0)).intersection(box(0,330,512,512)).buffer(-3).buffer(3),trim,group='gold')
        else:
            i.add(N,[f1,f1,f2,f3],[line((150,90),(200,280),(180,520)),line((40,330),(190,300),(320,380))],group=f1)
        i.add(S([(254,110,1),(262,50),(300,10,1),(312,60),(300,120,1)]),f3,group=f1)
        H=S([(214,120),(270,84),(346,140),(412,260),(486,372),(486,426),(446,456),(392,440),(346,398),(286,372),(224,330),(196,220)])
        i.add(H,[f1,f1,f2,f3],[line((200,250),(300,270),(380,340),(500,330)),line((340,300),(330,420))],group=f1)
        i.add(S([(206,120,1),(196,56),(222,2,1),(256,54),(262,110,1)]),[f1],group=f1); i.add(S([(218,100,1),(214,62),(224,34,1),(242,64),(244,100,1)]),'rose',group=f1)
        if armour:
            C_=S([(222,128,1),(270,92),(338,134),(408,254),(470,346,1),(446,384),(400,360),(356,290),(330,240),(290,232),(262,250),(236,220)])
            i.add(C_,list(metal[:4]),[line((216,170),(300,170),(350,130)),L((340,270),(410,220)),L((390,350),(460,300))],group=metal[2])
            i.add(tube([(228,150),(262,108),(330,136)],20).intersection(C_),trim,group='gold')
        i.add(S([(248,196),(286,176),(322,206),(296,232),(262,226)]),'cream' if armour else f3,group='night'); i.mark(circ(290,205,17)); 
        for t in([(216,330),(240,260),(222,190)] if not armour else [],[(340,392),(376,330),(430,290)]):
            if t: i.add(tube(t,24).intersection(H),'ruby' if not armour else trim,group='ruby')
        if not armour: i.add(circ(362,350,20),'gold'); i.add(S([(276,96,1),(318,120),(340,200,1),(312,176),(280,150)]),'cream',group='cream')
        i.mark(ell(456,392,11,14)); i.mark(tube([(470,436),(430,424),(404,414)],[9,9,6])); return i
    return f
cavalry=horse()
def barrel():
    a=Part(); B=P("M112 76C46 200 46 330 112 446C190 506 322 506 400 446C466 330 466 200 400 76Z")
    a.add(B,['tan','copper','wood','leather','brown','umber'],[line((176,60),(140,256),(176,520)),line((230,60),(212,256),(230,520)),line((290,60),(304,256),(290,520)),line((346,60),(376,256),(346,520))],group='wood')
    for y,w,x0 in((160,46,60),(366,46,58)): a.add(tube([(x0,y),(160,y+40),(256,y+50),(352,y+40),(512-x0,y)],w).intersection(B.buffer(8)),['cream','steel','slate','storm'],[L((170,0),(170,512)),L((262,0),(262,512)),L((356,0),(356,512))],group='slate')
    a.add(ell(256,82,150,56),['straw','gold','amber'],rays(256,82,[0,70,120,180,250,300]),group='gold'); a.add(ell(256,84,118,38),['wood','leather','brown'],[L((206,0),(206,200)),L((306,0),(306,200))],group='brown')
    a.add(circ(256,306,30),'gold'); a.mark(circ(256,306,12)); return one(a,8)
def basket():
    a=Part()
    p=[(70,270),(100,90),(256,20),(412,90),(442,270)]; a.add(tube(p,40),['straw','wood','leather'],across(p,[.1,.22,.34,.46,.58,.7,.82,.92],90,.3),group='wood')
    a.add(S([(300,290,1),(290,170),(330,110),(380,120),(410,190),(390,290,1)]),['gold','amber','wood'],[bow((280,200),(420,170),.1),bow((280,250),(420,220),.1)],group='amber')
    a.add(circ(180,216,66),['rose','ruby','wine'],[bow((120,180),(230,270),.2)],group='ruby'); a.add(circ(276,214,62),['lime','leaf'],[bow((250,130),(300,290),.15)],group='leaf'); a.add(S([(180,160,1),(190,112),(236,104,1),(222,146)]),'emerald',group='leaf')
    B=S([(56,276,1),(456,276,1),(412,470),(360,500),(152,500),(100,470)]); R=[330,392,450]
    vs=[line((256+(x-256)*1.12,250),(256+(x-256)*.86,520)) for x in(126,196,256,316,386)]; hs=[bow((30,y),(480,y),.05) for y in(348,404,456)]
    for q in cutby(B,vs+hs):
        x,y=q.centroid.coords[0]; c=sum(x>256+(v-256)*(1.12-.26*(y-250)/270) for v in(126,196,256,316,386)); r=(y>355)+(y>416)+(y>468); a.add(q,(('straw','gold','wood') if (c+r)%2==0 else ('leather','brown','umber'))[min(2,c//2)],group='wood')
    a.add(tube([(50,284),(256,300),(462,284)],50),['cream','straw','gold','wood'],[bow((x-10,240),(x+16,340)) for x in range(90,460,62)],group='gold'); return one(a,-4)
def battle_axe():
    a=Part(); p=[(214,16),(210,260),(218,512)]; a.add(tube(p,[40,40,48]),['wood','leather','brown'],across(p,[.45,.6],90),group='wood')
    B=S([(230,74,1),(330,84),(418,4,1),(486,120),(490,250),(420,382,1),(392,300),(330,226),(230,220,1)]); E=B.difference(AF.translate(B,-46,4)).intersection(box(380,0,512,512)).buffer(-4).buffer(4)
    a.add(B,['ice','steel','sky','azure','slate'],[bow((230,150),(500,170),.04),L((330,60),(330,240))],group='ice'); a.add(S([(418,4,1),(486,120),(490,250),(420,382,1),(440,230),(430,110)]),['cream','ice'],[L((400,186),(512,186))],group='cream')
    a.add(S([(200,86,1),(120,104),(70,160,1),(130,176),(200,206,1)]),['ice','slate'],group='ice')
    a.add(S([(180,60,1),(250,60,1),(250,234,1),(180,234,1)]),['straw','gold','amber'],[L((160,118),(270,118)),L((160,178),(270,178))],group='gold')
    for y in(390,440): a.add(tube([(190,y),(240,y-14)],26),'ruby',group='ruby')
    a.add(circ(219,506,34),'gold',group='gold'); return one(a,38)
def sleeping_bag():
    a=Part(); a.add(S([(150,120,1),(420,120),(470,180),(482,260),(470,340),(420,400,1),(150,400,1)]),['sky','azure','azure','cobalt','indigo'],[L((100,190),(520,190)),L((100,270),(520,270)),L((100,340),(520,340))],group='azure')
    a.add(S([(130,380,1),(300,400),(450,380),(500,430,1),(420,446),(200,446),(120,430)]),['ice','cream'],[L((310,360),(310,470))],group='cream')
    for x in(270,400): a.add(tube([(x,108),(x+26,250),(x,430)],38),['copper','leather','umber'],[L((x-60,200),(x+90,200)),L((x-60,330),(x+90,330))],group='leather'); buckle(a,x+22,258,54,56)
    c=(140,262); 
    for r,co in((1,['sky','azure','cobalt']),(.78,['cream','ice']),(.56,['azure','cobalt']),(.32,'cream')): a.add(ell(*c,104*r,146*r),co,rays(*c,[-120,-20,70,150]) if r>.5 else (),group='azure' if co[0]!='cream' and co!='cream' else 'cream')
    a.add(ell(*c,14,18),'cobalt',group='cream'); return one(a,-22)
def hook():   # block and tackle
    a=Part()
    for p in([(120,-10),(176,130)],[(400,-10),(336,130)]): a.add(tube(p,38),['cream','straw','gold'],across(p,[.3,.62],80,.25),group='gold')
    h=[(256,280),(256,330),(340,356),(384,420),(350,500),(250,530),(156,490),(124,410),(150,350)]
    a.add(tube(h,[50,54,62,70,76,78,70,44,8]),['cream','ice','steel','slate','storm'],across(h,[.24,.42,.58,.74],120),group='steel')
    B=S([(256,50),(366,86),(402,180),(350,276),(256,306),(162,276),(110,180),(146,86)]); a.add(B,['tan','copper','wood','leather','brown'],rays(256,178,[-150,-90,-30,30,90,150]),group='wood')
    a.add(circ(256,178,84),['straw','gold','amber'],rays(256,178,[-120,-60,0,60,120,180]),group='gold'); a.add(circ(256,178,36),'steel'); a.mark(circ(256,178,12))
    a.add(S([(216,268,1),(296,268,1),(302,326,1),(210,326,1)]),['ice','slate'],[L((256,250),(256,340))],group='steel'); return one(a,10)
def straight_pipe():   # blowgun
    a=Part(); p=[(30,482),(388,124)]; a.add(tube(p,62),['cream','straw','gold','wood','leather'],across(p,[.2,.4,.6,.8],110,.12),group='gold')
    for t in(.3,.72): x,y=30+358*t,482-358*t; a.add(LineString([(x-20,y+20),(x+20,y-20)]).buffer(40,cap_style=2),['rose','ruby'],[L((x-50,y-50),(x+50,y+50))],group='ruby')
    a.add(AF.rotate(ell(400,112,24,44),45,origin=(400,112)),'cocoa'); a.add(AF.rotate(ell(34,478,30,50),45,origin=(34,478)),'amber')
    for x,y,s in((330,400,1),(150,190,1)):
        q=lambda u,v:(x+(u+v)*.707*s,y+(-u+v)*.707*s)
        a.add(Polygon([q(-10,-9),q(130,0),q(-10,9)]),'ice',group='ice'); a.add(Polygon([q(-14,-13),q(-14,13),q(-50,10),q(-124,50),q(-96,0),q(-124,-50),q(-50,-10)]),['aqua','teal'],[L(q(-150,0),q(0,0))],group='teal')
    return one(a)
def book_cover():
    a=Part(); a.put(tome(('sky','azure','cobalt')),256,256,500); a.add(star(262,216,128,52,8,-90),['cream','straw','gold','gold'],rays(262,216,[-67,-22,22,67,112,157,202,247]),group='gold'); a.add(circ(262,216,34),'ruby')
    a.add(S([(300,470,1),(340,464,1),(350,540,1),(326,520,1),(306,546,1)]),'ruby'); return one(a,-7)
def breastplate():
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g); a.add(f(S([(118,376,1),(256,404,1),(248,500),(180,512),(84,470,1)])),['steel','slate','storm'] if not m else ['slate','storm'],[f(bow((90,430),(270,456),.03)),f(L((190,380),(170,520)))],group='slate')
    B=S([(136,30,1),(184,96),(256,120),(328,96),(376,30,1),(440,60,1),(414,140),(452,240),(424,330),(398,392,1),(256,424),(114,392,1),(88,330),(60,240),(98,140),(72,60,1)])
    a.add(B,['cream','ice','ice','steel','sky','slate','azure'],[line((256,100),(256,440)),line((40,250),(150,276),(256,230)),line((472,250),(362,276),(256,230)),line((80,340),(170,340),(256,310)),line((432,340),(342,340),(256,310))],group='ice')
    N=S([(130,22,1),(176,104),(256,132),(336,104),(382,22,1),(346,18,1),(312,66),(256,84),(200,66),(166,18,1)]); a.add(N,['straw','gold','amber'],[L((200,50),(170,130)),L((312,50),(342,130))],group='gold')
    for m in(0,1): f=mirror if m else (lambda g:g); a.add(f(S([(62,52,1),(140,20,1),(156,56),(120,100),(84,110,1)])),['rose','ruby'][m],group='ruby'); a.add(f(circ(110,68,15)),'gold',group='gold')
    a.add(tube([(108,386),(256,414),(404,386)],38).intersection(box(90,300,422,512)),['straw','gold','amber'],[L((180,360),(176,450)),L((332,360),(336,450))],group='gold')
    a.add(star(256,206,60,24,8),['gold','amber'],group='gold'); a.add(circ(256,206,25),'cream',group='gold'); return one(a)
def cellar_barrels():   # brewer's supplies
    a=Part(); c=(196,186); a.add(circ(*c,184),['cream','steel','slate','storm'],rays(*c,range(15,375,60)),group='slate')
    a.add(circ(*c,150),['tan','copper','wood','leather','brown'],[bow((100,0),(100,400)),L((160,0),(160,400)),L((226,0),(226,400)),L((290,0),(290,400))],group='wood')
    a.put(leaf(('lime','leaf','emerald','moss')),136,150,130,-30)
    a.add(tube([(360,250),(364,370)],30),['straw','gold'],group='gold'); a.add(tube([(236,216),(336,222),(362,268)],[44,40,38]),['gold','amber'],[L((300,170),(290,270))],group='amber'); a.add(tube([(300,190),(300,140)],24).union(tube([(262,132),(338,132)],30)),'gold',group='amber')
    a.add(S([(440,340,1),(500,350),(504,440),(440,470,1),(440,436,1),(468,420),(466,384),(440,376,1)]),['steel','slate'],group='slate')
    a.add(S([(262,340,1),(450,340,1),(438,506,1),(274,506,1)]),['straw','gold','amber','amber','leather'],[L((322,330),(326,520)),L((390,330),(386,520))],group='gold')
    a.add(tube([(268,472),(444,472)],30),['ice','slate'],[L((356,440),(356,500))],group='slate')
    a.add(unary_union([circ(284,346,36),circ(334,326,40),circ(392,324,42),circ(436,350,32),circ(300,384,26)]).buffer(5).buffer(-5),['cream','paper','fog'],[bow((310,280),(330,420),.2),bow((400,280),(400,400),-.2)],group='cream'); return one(a)
def bucket():
    a=Part(); p=[(76,190),(110,60),(256,6),(402,60),(436,190)]; a.add(tube(p,30),['cream','straw','gold','wood'],across(p,[.12,.26,.4,.54,.68,.82],70,.25),group='gold')
    B=P("M72 176C110 220 402 220 440 176L388 478C330 512 182 512 124 478Z"); a.add(B,['tan','copper','wood','leather','brown','umber'],[L((140,170),(172,520)),L((212,170),(226,520)),L((296,170),(284,520)),L((370,170),(338,520))],group='wood')
    for y,k in((270,20),(420,46)): a.add(tube([(72+k-20,y-18),(256,y+22),(460-k,y-18)],36).intersection(B.buffer(7)),['ice','steel','slate','storm'],[L((180,0),(180,512)),L((330,0),(330,512))],group='slate')
    a.add(ell(256,180,188,62),['straw','wood','leather'],rays(256,180,[20,75,120,160,230,300]),group='wood'); a.add(ell(256,182,156,42),['cream','aqua','sky','azure'],[bow((100,190),(410,168),.12),bow((220,130),(300,230),.2)],group='aqua')
    for x in(76,436): a.add(circ(x,190,26),'steel',group='slate')
    return one(a,9)
# ------------------------------------------------------------------ group 2
def abacus():
    a=Part(); O=box(20,50,492,462).buffer(8); a.add(O,['tan','copper','wood','leather','brown'],[L((0,30),(70,100)),L((512,30),(442,100)),L((0,482),(70,412)),L((512,482),(442,412)),L((256,30),(256,482))],group='wood'); a.add(box(66,96,446,416),'indigo',group='night')
    for y,col,xs in((150,('rose','ruby'),(98,166,400)),(256,('straw','gold'),(98,300,360,414)),(362,('mint','leaf'),(98,158,218,414))):
        a.add(box(66,y-9,446,y+9),'amber',group='gold')
        for k,x in enumerate(xs): a.add(ell(x,y,31,44),col[k%2],group=col[1])
    for x,y in((42,72),(470,72),(42,440),(470,440)): a.add(circ(x,y,26),'gold',group='gold')
    return one(a,-7)
def caltrop(a,x,y,s,r,cols=('cream','ice','steel','slate','storm')):
    for g,l,w in((26,210,96),(156,210,96),(88,130,92),(-92,230,96)):
        t=math.radians(g+r); u,v=math.cos(t),math.sin(t); q=lambda p,o:(x+(u*p-v*o)*s,y+(v*p+u*o)*s)
        k=1 if g in(30,84) else 0; a.add(Polygon([q(0,-w/2),q(l,0),q(0,0)]),cols[2+k],group='steel'); a.add(Polygon([q(0,w/2),q(l,0),q(0,0)]),cols[3 if k else 0],group='steel')
    a.add(circ(x,y,40*s),cols[1],group='steel')
def caltrops():
    a=Part(); caltrop(a,410,140,.72,20,('ice','aqua','teal','petrol','storm')); caltrop(a,196,300,1.1,-10); caltrop(a,440,420,.6,8,('straw','gold','amber','wood','brown'))
    return one(a)
def camel():
    i=auto('camel',['tan','fur','fur','brown','umber'],focus=(200,60),hole={1:'night'},panes=13)
    U=unary_union([p for p,_,_ in i.p]).buffer(1).buffer(-1); Z=S([(118,80,1),(172,96),(238,70,1),(262,180),(268,296,1),(100,296,1),(104,180)]).intersection(U.buffer(6))
    i.add(Z,['straw','gold','amber'],[L((60,190),(300,190))],group='gold'); i.add(Z.buffer(-20),['rose','ruby','wine'],[L((184,60),(184,320)),L((60,200),(300,200))],group='ruby')
    i.add(S([(120,40,1),(140,90),(214,86),(232,30,1),(250,50),(230,112),(180,126),(126,112),(104,60)]),['copper','leather'],[L((180,60),(180,140))],group='leather')
    i.add(tube([(374,82),(410,104),(430,104)],15).union(tube([(442,56),(434,104)],15)),'ruby',group='ruby')
    return i
def candle():
    i=Icon('',focus=(256,110)); i.add(burst(256,130,150,212,('gold','amber'),12,.55).l and unary_union([q for q,_,_,_ in burst(256,130,146,206,('gold',),12,.55).l if q.centroid.y<230]),'gold',group='gold')
    r=ell(430,430,58,46); i.add(r.difference(ell(430,430,30,20)),['gold','amber'],[L((430,430),(520,400))],group='gold')
    i.add(S([(70,420,1),(442,420,1),(420,480),(330,506),(182,506),(92,480)]),['gold','amber','wood','brown'],[L((170,400),(200,520)),L((342,400),(312,520))],group='gold'); i.add(ell(256,420,190,42),['straw','gold','amber'],rays(256,420,[30,150,-150,-30]),group='gold')
    i.add(S([(186,250,1),(220,238),(256,250),(300,236),(326,252,1),(330,420),(256,436),(182,420)]),['cream','paper','straw','amber'],[line((180,330),(260,350),(340,330)),line((270,230),(262,340),(270,440))],group='cream')
    i.add(tube([(318,250),(338,290),(336,336)],[30,32,38]),'cream',group='cream'); i.add(tube([(196,250),(180,276),(180,384)],[26,30,34]),'cream',group='cream')
    i.add(box(249,196,263,250),'umber'); i.put(flamelet(('flame','gold','cream')),256,120,230); return i
def hand_saw():
    i=Icon(''); a=Part(); p=[(256,60),(256,560)]; a.add(tube(p,[50,60]),['wood','brown','umber'],across(p,[.45,.66,.85],90),group='wood')
    a.add(S([(210,30,1),(330,20,1),(420,60),(480,130,1),(380,126),(320,140,1),(210,140,1)]),['ice','steel','slate'],[L((320,0),(320,160))],group='steel'); a.add(S([(120,16,1),(214,30,1),(214,140,1),(120,154,1)]),['cream','steel'],[L((168,0),(168,200))],group='steel'); a.add(box(208,10,304,150),'gold')
    i.put(a,262,250,560,-45,cuts=True)
    b=Part(); n=11; B=[(130,190,1),(590,236,1),(590,272,1)]+[(590-(k+.5*z)*460/n,272+(k+.5*z)*50/n+(24 if z else 0),1) for k in range(n) for z in(0,1)]+[(130,322,1)]
    b.add(S(B),['cream','ice','steel','sky','azure'],[L((250,100),(244,400)),L((360,100),(354,400)),L((470,100),(466,400))],group='ice')
    b.add(S([(160,164,1),(166,256),(156,350,1),(90,372),(10,356,1),(0,310),(30,280),(20,210),(-10,164),(20,130),(90,144)]).difference(S([(66,196),(116,204),(120,290),(80,304),(62,260)])),['copper','wood','leather','brown'],[L((-40,240),(76,240)),L((110,250),(200,250)),L((92,100),(92,210)),L((92,300),(92,400))],group='wood')
    i.put(b,256,262,600,-45,cuts=True); return i
def old_wagon():
    a=Part()
    a.add(tube([(440,356),(512,382),(560,350)],22),['wood','brown'],group='wood')
    a.add(S([(40,262,1),(20,150),(36,60,1),(120,40),(200,64),(290,58),(380,38),(466,20,1),(476,150),(446,262,1)]),['cream','paper','fog','cream','straw','fog','steel'],[line((130,20),(116,150),(130,290)),line((222,30),(222,150),(222,290)),line((318,30),(324,150),(312,290)),line((400,10),(412,150),(390,290))],group='cream')
    a.add(S([(466,20,1),(500,60),(500,200),(446,262,1),(462,150)]),'umber',group='wood')
    a.add(Polygon([(26,250),(476,250),(452,372),(50,372)]),['tan','copper','wood','leather','brown','umber'],[L((20,310),(490,310)),L((170,240),(174,390)),L((330,240),(326,390))],group='wood'); a.add(tube([(22,256),(480,256)],30),['gold','amber'],[L((250,200),(250,300))],group='gold')
    for x in(130,378): wheel(a,x,400,94,rim=('straw','gold','amber'),inside='umber')
    return one(a)
def wheelbarrow():   # cart
    a=Part(); a.add(tube([(400,130),(450,-20)],22),'wood',group='wood')
    a.add(S([(414,-30,1),(424,-110),(462,-150,1),(494,-104),(486,-22,1)]),['cream','steel','slate'],[L((456,-160),(450,0))],group='steel')   # spade
    a.add(S([(80,200,1),(60,130),(120,80),(170,30),(240,40),(300,-10),(380,40),(430,100),(470,130),(450,200,1)]),['cream','straw','gold','gold','amber','wood'],[line((170,10),(190,120),(150,220)),line((260,10),(250,110),(270,220)),line((350,0),(330,120),(370,220)),line((40,150),(150,130),(250,110)),line((250,110),(380,130),(490,170))],group='gold')
    a.add(tube([(420,300),(520,320),(600,372)],[34,30,26]),['wood','brown'],across([(420,300),(520,320),(600,372)],[.5],70),group='wood')
    a.add(Polygon([(30,180),(480,180),(446,320),(76,320)]),['tan','copper','wood','leather','brown','umber'],[L((20,250),(500,250)),L((160,170),(172,330)),L((350,170),(340,330))],group='wood'); a.add(tube([(24,184),(486,184)],28),['copper','brown'],[L((256,150),(256,220))],group='wood')
    wheel(a,256,330,136,rim=('cream','steel','slate','storm'),n=8,inside='umber'); return one(a)
def treasure_map():
    a=Part(); M=S([(30,110,1),(130,84),(240,112),(360,80),(478,104,1),(462,200),(484,300),(466,440,1),(350,424),(236,456),(120,430),(24,456,1),(44,340),(22,230)])
    a.add(M,['cream','paper','straw','cream','straw','gold','amber'],[line((172,60),(166,260),(178,480)),line((328,60),(334,260),(324,480)),line((0,270),(166,260),(334,280),(512,270))],group='cream')
    a.add(M.intersection(S([(0,60,1),(150,60),(130,150),(70,190),(100,280),(0,330,1)])).buffer(-14),['aqua','teal'],[line((0,190),(80,180),(150,120))],group='teal'); a.add(S([(210,190),(250,130,1),(290,190)]).union(S([(260,196),(306,150,1),(340,196)])),['leaf','emerald'],group='emerald')
    for t in range(6): x,y=LineString(curve([(120,390),(170,310),(250,300),(300,350)])).interpolate((t+.5)/6,True).coords[0]; a.mark(circ(x,y,10),'#8e1236')
    a.add(unary_union([tube([(180-60,300-90+20),(180-20,300-50+20)],20),tube([(180-20,300-90+20),(180-60,300-50+20)],20)]),'ruby')
    for tx,cs in((452,('gold','amber')),(300,('straw','gold'))):
        s=(400,60); d=(tx,400); m=(s[0]+(d[0]-s[0])*.62,s[1]+(d[1]-s[1])*.62); a.add(tube([s,m],[44,28]),list(cs),across([s,m],[.6],70),group='gold'); a.add(tube([m,d],[24,3]),'slate' if tx>400 else 'steel',group='slate')
    a.add(tube([(326,240),(442,240)],18),'amber',group='gold'); a.add(circ(400,56,44),['cream','gold'],[L((370,90),(440,30))],group='gold'); a.add(circ(400,56,16),'ruby'); a.add(tube([(400,14),(400,-26)],24),'gold',group='gold')
    return one(a,-6)
def tied_scroll():
    a=Part()
    a.add(tube([(300,240),(500,240)],126),['cream','paper','straw','gold'],[L((300,214),(570,214)),L((300,276),(570,276))],group='cream'); a.add(ell(540,240,34,64),['cream','straw'],group='cream'); a.mark(ell(542,240,19,42).difference(ell(544,240,8,28)),'#8a5a34')
    a.add(S([(420,170,1),(452,170,1),(460,240),(452,312,1),(420,312,1),(428,240)]),['rose','ruby'],group='ruby'); a.add(S([(430,300,1),(470,310),(500,390,1),(464,376),(440,410,1),(420,340)]),'ruby',group='ruby'); a.add(circ(440,250,34),'wine',group='ruby')
    a.add(box(30,146,370,334),['copper','copper','leather','brown','umber'],[L((0,206),(400,206)),L((0,274),(400,274)),L((200,100),(200,400))],group='leather')
    for x in(90,310): a.add(tube([(x,140),(x+14,240),(x,340)],40),['straw','gold','amber'],[L((x-40,200),(x+60,200)),L((x-40,280),(x+60,280))],group='gold')
    a.add(ell(372,240,34,100),['gold','amber'],rays(372,240,[-60,60,180]),group='gold'); a.add(ell(376,240,20,74).difference(box(376,100,500,400)),'cocoa'); a.add(tube([(376,240),(420,240)],120).intersection(box(378,100,428,400)),'straw',group='cream')
    a.add(ell(30,240,34,98),['straw','gold','amber'],rays(30,240,[-90,30,150]),group='gold'); return one(a,-36)
def pencil():   # chalk
    a=Part(); O=S([(40,60,1),(440,30,1),(470,430,1),(60,466,1)]); a.add(O,['tan','copper','wood','leather','brown'],[L((20,40),(100,120)),L((460,10),(390,90)),L((490,450),(410,380)),L((40,490),(120,410))],group='wood')
    I=S([(84,104,1),(402,80,1),(426,390,1),(102,418,1)]); a.add(I,['slate','storm','cobalt','navy'],[line((60,250),(250,240),(460,230)),line((240,60),(250,240),(260,440))],group='storm')
    a.add(tube([(150,330),(120,220),(180,146),(280,146),(326,220),(290,290),(220,280),(212,226),(256,214)],[24,26,28,28,28,26,24,20,14]),['cream','ice'],across([(150,330),(120,220),(180,146),(280,146),(326,220),(290,290),(220,280),(212,226),(256,214)],[.3,.55,.78],60),group='cream')
    a.add(tube([(180,360),(420,520)],78),['cream','ice','fog','steel'],across([(180,360),(420,520)],[.4,.72],110),group='ice'); a.add(AF.rotate(ell(176,357,24,38),34,origin=(176,357)),'cream',group='ice')
    for x,y in((132,392),(150,440),(110,440)): a.add(circ(x,y,14),'cream',group='ice')
    return one(a)
def chariot():
    i=Icon(''); 
    i.add(tube([(300,400),(420,396),(520,320)],[30,28,24]),['wood','brown'],across([(300,400),(420,396),(520,320)],[.5],60),group='wood'); i.add(tube([(500,270),(524,322),(516,370)],26),'gold',group='gold')
    f=[(226,40),(208,106),(196,260),(300,190),(376,196),(270,176),(350,150),(230,340),(250,440),(170,340),(150,440)]
    i.put(figure(f,tunic=('cream','ice','steel'),cloak=('violet','purple'),skin=('tan','bronze'),hair=('gold','amber')),170,190,430)
    for p in([(300,150),(400,190),(516,290)],[(310,184),(400,230),(512,320)]): i.add(tube(p,13),'leather',group='leather')
    C_=S([(20,250,1),(120,320),(220,300),(270,220),(300,150,1),(372,168,1),(384,270),(360,400,1),(60,420,1),(30,340)])
    i.add(C_,['straw','gold','amber'],rays(200,330,[-150,-60,-30,10,120]),group='gold'); i.add(C_.buffer(-26),['rose','ruby','ruby','wine'],rays(310,300,[-110,-70,160,100,20]),group='ruby'); i.put(sun(('cream','gold'),('gold','amber')),316,300,96,cuts=False)
    a=Part(); wheel(a,170,390,130,inside='cocoa',spoke='amber'); i.put(a,170,390,260,cuts=True); return i
def chest():
    a=Part(); a.add(S([(70,250,1),(56,120),(110,40),(256,16),(402,40),(456,120),(442,250,1)]),['wood','copper','leather','brown'],[line((180,0),(170,120),(170,260)),line((332,0),(342,120),(342,260))],group='wood')
    a.add(S([(70,250,1),(56,120),(110,40),(256,16),(402,40),(456,120),(442,250,1)]).difference(S([(100,260,1),(92,130),(136,76),(256,56),(376,76),(420,130),(412,260,1)])),['straw','gold','amber'],rays(256,200,[-140,-110,-70,-40]),group='gold'); a.add(S([(100,260,1),(92,130),(136,76),(256,56),(376,76),(420,130),(412,260,1)]),['purple','indigo'],rays(256,250,[-140,-115,-90,-65,-40]),group='night')
    a.add(S([(64,270,1),(100,210),(160,180),(210,140),(270,124),(330,150),(370,190),(420,220),(450,270,1)]),['cream','straw','gold','amber'],[line((120,160),(170,230),(160,300)),line((230,100),(230,200),(256,300)),line((320,100),(320,210),(360,300)),line((40,240),(170,230),(230,200),(320,210),(480,250))],group='gold')
    a.add(S([(136,150,1),(176,118,1),(216,150,1),(180,214,1)]),['pink','ruby'],[L((176,100),(180,230))],group='ruby'); a.add(S([(300,150,1),(340,112,1),(382,154,1),(340,214,1)]),['sky','azure'],[L((340,100),(340,230))],group='azure')
    a.add(Polygon([(40,254),(472,254),(456,480),(56,480)]),['tan','copper','wood','leather','brown','umber'],[L((20,330),(490,330)),L((20,404),(490,404)),L((186,250),(190,500)),L((326,250),(322,500))],group='wood')
    a.add(tube([(38,262),(474,262)],42),['straw','gold','amber'],[L((150,230),(150,300)),L((362,230),(362,300))],group='gold')
    for x in(66,446): a.add(tube([(x,262),(x+(8 if x<256 else -8),486)],46),['gold','amber'],[L((x-40,370),(x+40,370))],group='gold')
    a.add(tube([(60,484),(452,484)],34),['amber','brown'],[L((256,450),(256,510))],group='gold'); a.add(S([(206,250,1),(306,250,1),(306,340),(256,392),(206,340)]),['cream','steel','slate'],[L((256,200),(256,270)),L((190,290),(320,290))],group='steel'); a.mark(circ(256,316,15).union(box(249,316,263,350))); return one(a,-3)
def shirt():
    a=Part()
    for m in(0,1):
        f=mirror if m else (lambda g:g); p=[f(Point(150,110)),f(Point(80,210)),f(Point(56,330))]; p=[(q.x,q.y) for q in p]
        a.add(tube(p,[110,112,104]),['lime','leaf','emerald'] if not m else ['emerald','moss'],across(p,[.5],160),group='emerald'); e=p[2]; a.add(tube([(e[0]-48,e[1]+6),(e[0]+48,e[1]+20 if not m else e[1]-0)],40),['cream','straw'][m],group='cream'); 
    a.add(S([(150,50,1),(206,40),(306,40),(362,50,1),(396,120),(380,300),(420,470,1),(330,490),(256,476),(180,494),(92,470,1),(132,300),(116,120)]),['lime','leaf','leaf','emerald','moss'],[line((180,60),(196,300),(170,520)),line((332,60),(320,300),(342,520)),line((256,60),(256,300),(256,520))],group='emerald')
    a.add(S([(190,36,1),(256,70),(322,36,1),(312,110),(262,214,1),(250,214,1),(200,110)]),'cream',group='cream'); a.add(tube([(180,40),(206,120),(256,218)],26).union(tube([(332,40),(306,120),(256,218)],26)),['gold','amber'],[L((256,150),(256,260))],group='gold')
    for y in(96,130,162): a.mark(tube([(256-(200-y)*.26,y),(256+(200-y)*.26,y+10)],9),'#8a4a24')
    a.add(tube([(126,312),(256,334),(388,312)],46),['copper','leather','brown'],[L((196,280),(196,370)),L((330,280),(330,370))],group='leather'); buckle(a,256,334,52,50); a.add(tube([(290,350),(312,410),(300,452)],[24,22,14]),'leather',group='leather'); a.add(tube([(94,462),(180,484),(256,466),(330,482),(418,462)],28),['straw','gold','amber'],[L((180,440),(180,520)),L((330,440),(330,520))],group='gold'); return one(a,4)
def jester_hat():
    a=Part()
    for p,w,c in(([(250,350),(240,180),(300,60),(400,40),(430,110)],[190,170,120,70,26],('straw','gold','amber','amber')),([(330,370),(390,230),(470,220),(494,340)],[190,150,96,26],('azure','cobalt','indigo')),([(180,370),(120,200),(40,190),(20,320)],[200,170,100,26],('pink','rose','ruby','wine'))):
        a.add(tube(p,w),list(c),across(p,[.3,.52,.74],220,.12),group=c[1])
    for x,y in((430,132),(494,356),(20,340)): a.add(circ(x,y,36),['cream','gold'],[L((x-50,y+4),(x+50,y+4))],group='cream'); a.mark(box(x-5,y+8,x+5,y+30))
    z=[(70,392,1)]+[(70+i*46.5,(500 if i%2 else 440),1) for i in range(9)]+[(442,392,1),(256,416)]
    a.add(S(z),['mint','leaf','emerald','leaf','emerald'],[L((70+i*46.5,360),(70+i*46.5,520)) for i in(2,4,6)],group='emerald'); a.add(tube([(74,392),(256,418),(438,392)],52),['straw','gold','amber'],[L((160,350),(160,450)),L((256,350),(256,450)),L((352,350),(352,450))],group='gold')
    return one(a)
def ample_dress():
    a=Part(); a.add(S([(190,220,1),(322,220,1),(400,330),(490,470,1),(420,496),(330,480),(250,506),(160,484),(80,500),(10,464,1),(110,330)]),['pink','magenta','violet','magenta','purple','indigo'],[line((206,220),(120,360),(80,520)),line((232,220),(196,360),(170,520)),line((280,220),(310,360),(330,520)),line((306,220),(390,360),(430,520))],group='violet')
    a.add(S([(222,230,1),(290,230,1),(316,360),(336,486,1),(250,508),(164,488,1),(196,360)]),['cream','ice','lilac'],[L((190,330),(330,330)),L((170,410),(340,410))],group='cream')
    for p in([(222,232),(196,360),(166,482)],[(290,232),(316,360),(338,482)]): a.add(tube(p,18),'gold',group='gold')
    for x,s in((146,1),(366,-1)): a.add(S([(x-46*s,40),(x+10*s,14),(x+60*s,60,1),(x+44*s,120),(x-10*s,134),(x-56*s,96)]),['pink','magenta','violet'] if s>0 else ['violet','purple'],[L((x-8*s,0),(x,150))],group='violet'); a.add(tube([(x-44*s,116),(x+30*s,132)],24),'gold',group='gold')
    a.add(S([(180,30,1),(206,70),(256,86),(306,70),(332,30,1),(344,110),(322,220,1),(190,220,1),(168,110)]),['pink','magenta','purple'],[line((226,60),(236,240)),line((286,60),(276,240))],group='violet'); a.add(tube([(180,34),(208,74),(256,90),(304,74),(332,34)],24),['straw','gold','amber'],[L((256,60),(256,110))],group='gold')
    a.add(tube([(188,216),(256,238),(324,216)],32),['gold','amber'],group='gold'); a.add(tilt(box(238,218,274,254),45,(256,236)),'aqua'); return one(a,3)
def cooking_pot():
    i=Icon('',focus=(200,250))
    for x,h,w in((130,150,0),(256,190,1),(382,150,0)): i.put(flamelet(('ruby','amber','cream')),x,470,h)
    a=Part(); a.add(tube([(330,220),(420,60),(470,10)],[30,28,26]),['wood','leather','brown'],across([(330,220),(420,60),(470,10)],[.55],70),group='wood'); 
    for p in([(180,150),(140,90),(190,40),(160,-30)],[(270,140),(310,80),(260,20),(290,-50)]): a.add(tube(p,[34,40,32,5]),['ice','cream'],across(p,[.5],80),group='ice')
    for x in(36,476): a.add(circ(x,250,40).difference(circ(x,250,17)),['gold','amber'][x>99],group='gold')
    a.add(S([(56,200,1),(456,200,1),(470,310),(410,420),(330,450),(182,450),(102,420),(42,310)]),['cream','copper','copper','leather','brown','umber'],[line((160,190),(140,320),(190,470)),line((350,190),(376,320),(320,470)),line((30,320),(256,350),(490,320))],group='copper')
    a.add(ell(256,200,212,62),['straw','gold','amber'],rays(256,200,[20,70,110,160,220,320]),group='gold'); T=ell(256,204,172,40); a.add(T,['gold','flame','ruby'],[bow((90,210),(420,190),.1),L((256,160),(270,250))],group='flame')
    a.add(ell(180,200,34,18),'lime',group='leaf'); a.add(ell(250,214,30,16),'cream',group='cream'); a.add(tube([(338,214),(346,196)],[60,34]).intersection(T.buffer(10)),'steel',group='steel'); i.put(a,256,206,470,0,cuts=True); return i
def bolt_(head=('cream','ice','azure','slate'),shaft=('tan','wood','brown'),f=('rose','ruby')):
    a=Part(); p=[(256,110),(256,500)]; a.add(tube(p,40),list(shaft),across(p,[.3,.5],70),group='wood')
    a.add(Polygon([(256,-20),(196,90),(222,170),(256,170)]),list(head[:2]),[L((180,90),(256,90))],group='ice'); a.add(Polygon([(256,-20),(316,90),(290,170),(256,170)]),list(head[2:]),[L((256,90),(330,90))],group='ice'); a.add(box(226,160,286,190),'gold')
    for m in(0,1): g=Polygon([(250,330),(178,390),(178,510),(250,480)]); a.add(mirror(g) if m else g,f[m],[L((170,440),(256,400)),],group=f[1])
    return a.add(box(238,470,274,520),'gold',group='gold')
def barbed_arrow():
    i=Icon(''); i.put(bolt_(('ice','steel','slate','storm'),('leather','brown','umber'),('aqua','teal')),256,256,520,-44,cuts=True); i.put(bolt_(),256,256,520,44,cuts=True); return i
def crossbow(kind='light'):
    def f():
        a=Part(); hv=kind=='heavy'; hd=kind=='hand'; W=dict(light=('tan','wood','leather','brown'),heavy=('copper','leather','brown','umber'),hand=('rose','ruby','wine','wine'))[kind]
        prod=[(18,250),(80,140),(180,104),(256,98),(332,104),(432,140),(494,250)] if not hd else [(56,220),(110,140),(190,110),(256,104),(322,110),(402,140),(456,220)]; w=[20,46,58,60,58,46,20] if hv else [18,38,48,50,48,38,18]
        n=(256,300 if not hd else 262); 
        for e in(prod[0],prod[-1]): a.add(tube([e,n],14),'cream',group='ice')
        if hv or kind=='light': a.add(tube([(226,66),(222,10),(256,-10),(290,10),(286,66)],20),'steel',group='steel')
        B=(330,) if hd else (520,); 
        a.add(S([(222,60,1),(290,60,1),(294,300),(290,420),(312,520,1),(200,520,1),(222,420),(218,300)]) if not hd else S([(220,60,1),(292,60,1),(294,300),(330,360),(392,420,1),(336,480,1),(262,430),(222,350)]),list(W),[L((180,340),(340,336)),L((180,426),(350,420))],group='wood')
        a.add(tube(prod,w),['cream','ice','steel','slate','storm'] if hv else (['straw','gold','amber','wood'] if not hd else ['cream','straw','gold','amber']),across(prod,[.14,.3,.7,.86],110),group='steel' if hv else 'gold')
        a.add(box(212,76,300,128),['gold' if hv else 'ruby' if not hd else 'steel'],group='gold' if hv else 'ruby')
        a.add(box(243,30,269,300),'wood' if not hd else 'umber',group='wood'); a.add(Polygon([(256,-70),(220,20),(256,40)]),'cream',group='ice'); a.add(Polygon([(256,-70),(292,20),(256,40)]),'sky',group='ice')
        a.add(Polygon([(246,210),(222,240),(222,296),(246,280)]).union(Polygon([(266,210),(290,240),(290,296),(266,280)])),'azure' if not hd else 'aqua',group='azure'); a.add(tube([(236,306),(276,306)],26),'gold',group='gold')
        if hv:
            a.add(tube([(140,440),(372,440)],30),['steel','slate'],group='steel')
            for x in(126,386): a.add(circ(x,440,42).difference(circ(x,440,18)),['gold','amber'][x>200],group='gold')
        return one(a,42 if not hd else 34)
    return f
def crowbar():
    a=Part(); a.add(Polygon([(200,330),(470,250),(530,300),(512,390),(540,430),(250,512),(206,470),(230,420)]),['tan','wood','leather','brown'],[bow((180,420),(560,320),.03),L((350,250),(380,520))],group='wood')
    a.add(tube([(434,350),(440,230)],[18,22]),'ice',group='steel'); a.add(ell(441,224,30,14),'cream',group='steel')
    p=[(20,500),(180,270),(270,100),(360,40),(450,80),(466,190)]; a.add(tube(p,[50,48,50,54,56,64]),['cream','ice','steel','steel','slate','storm'],across(p,[.16,.34,.5,.64,.78,.9],100),group='steel'); 
    a.add(S([(436,170,1),(502,164,1),(512,250),(500,296,1),(480,240),(462,222,1),(440,240),(410,290,1),(414,220)]),['ice','slate'],[L((466,150),(464,240))],group='steel'); 
    q=[(56,448),(136,334)]; a.add(tube(q,60),['rose','ruby','wine'],across(q,[.35,.68],90),group='ruby'); return one(a)
def crystal():
    i=Icon('',focus=(230,150)); i.put(crystals(('cream','lilac','violet','purple','magenta'),ground=['slate','storm']),256,270,500,0,cuts=True); i.put(spark(),92,90,120); i.put(spark(('cream','straw')),440,120,80); return i
# ------------------------------------------------------------------ group 3
def plain_dagger():
    i=Icon('',focus=(330,120)); a=Part()
    a.add(P("M256 -40C188 70 176 210 196 330L256 330Z"),['cream','ice','steel'],[bow((160,90),(270,110)),bow((160,220),(270,236))],group='ice'); a.add(P("M256 -40C324 70 336 210 316 330L256 330Z"),['sky','azure','cobalt'],[bow((240,60),(350,40)),bow((240,190),(350,170))],group='azure')
    a.add(S([(110,300,1),(180,326),(256,316),(332,326),(402,300,1),(390,366),(300,380),(212,380),(122,366)]),['straw','gold','amber'],[L((204,300),(204,400)),L((308,300),(308,400))],group='gold')
    p=[(256,370),(256,500)]; a.add(tube(p,[56,50]),['rose','ruby','wine'],across(p,[.4,.75],90),group='ruby'); a.add(circ(256,520,42),['straw','gold'],[bow((200,520),(310,520),.1)],group='gold'); a.add(tilt(box(236,330,276,370),45,(256,350)),'ruby')
    i.put(a,256,256,540,45,cuts=True); i.put(spark(),120,110,130); i.put(spark(('cream','straw')),420,390,86); return i
def dart():
    i=Icon('')
    def d(f1,f2):
        a=Part(); a.add(tube([(256,150),(256,430)],[34,24]),['wood','leather','brown'],across([(256,150),(256,430)],[.4,.7],60),group='wood')
        a.add(P("M256 -50C206 20 204 90 236 150L256 150Z"),['cream','ice'],[L((190,60),(256,60))],group='ice'); a.add(P("M256 -50C306 20 308 90 276 150L256 150Z"),['sky','slate'],[L((250,60),(330,60))],group='ice')
        a.add(tube([(256,140),(256,216)],66),['straw','amber'],[L((200,178),(310,178))],group='gold')
        for m in(0,1): g=S([(250,300,1),(190,350),(172,440),(180,520,1),(220,480),(250,466,1)]); a.add(mirror(g) if m else g,f1 if not m else f2,[L((160,440),(256,380)) if not m else L((352,440),(256,380))],group=f1[1])
        return a
    i.put(d(('steel','slate'),('slate','storm')),390,372,300,45,cuts=True); i.put(d(('steel','slate'),('slate','storm')),132,120,300,45,cuts=True); i.put(d(('aqua','teal'),('teal','petrol')),256,256,560,45,cuts=True); return i
def carnival_mask():
    i=Icon('',focus=(200,240))
    for p,w,c in(([(330,230),(420,140),(420,10)],[40,90,10],('straw','gold','amber')),([(380,250),(480,180),(506,60)],[40,84,10],('pink','rose','ruby')),([(280,220),(330,110),(300,-10)],[40,84,10],('mint','aqua','teal'))): i.add(tube(p,w),list(c),across(p,[.4,.68],160,.2),group=c[1])
    M=S([(20,170,1),(130,196),(256,226),(382,196),(492,170,1),(476,270),(400,344),(310,330),(256,286,1),(202,330),(112,344),(36,270)]); 
    for m in(0,1):
        e=S([(100,262),(150,230),(214,262,1),(170,290),(120,288)]); M=M.difference(mirror(e) if m else e)
    i.add(M,['straw','gold','amber'],rays(256,250,[-160,-20,20,60,120,160,-90]),group='gold'); i.add(M.buffer(-20),['lilac','violet','violet','purple','indigo'],[L((256,100),(256,400)),line((160,150),(150,230),(150,400)),line((352,150),(362,230),(362,400))],group='violet')
    i.add(tilt(box(236,206,276,246),45,(256,226)),'aqua')
    for m in(0,1):
        g=S([(256,370,1),(200,356),(140,396),(80,400),(50,360,1),(40,420),(90,470),(170,466),(256,410,1)]); i.add(mirror(g) if m else g,['copper','leather','brown'] if not m else ['leather','brown','umber'],[L((150,340),(170,490)) if not m else L((362,340),(342,490))],group='brown')
    return i
def donkey(c=('steel','stone','rock','storm'),mu=0):
    def f():
        i=Icon('',focus=(330,200)); q=(lambda x,y:(330+(x-330)*(1),200+(y-200)*(.55 if mu else 1)))
        E=lambda pts:S([(*q(z[0],z[1]),*z[2:]) for z in pts]); d=-60 if mu else 0
        i.add(E([(350,200,1),(392,90),(456,20,1),(448,120),(400,220,1)]),c[2],group=c[1])
        N=S([(320,160),(220,196),(110,280),(40,350),(20,500,1),(250,500,1),(290,420),(320,300)]); i.add(N,[c[0],c[1],c[2],c[3]],[line((200,180),(230,320),(180,520)),line((40,400),(180,380),(300,400))],group=c[1])
        z=[(320,168),(216,192),(110,276),(26,370)]; i.add(tube(z,[40,64,60,40]),['brown','umber','cocoa'],across(z,[.25,.45,.65,.85],110,.2),group='umber')
        i.add(S([(300,170),(360,170),(410,240),(436,310),(488,370),(490,430),(456,458),(410,440),(360,410),(300,396),(256,340),(256,240)]),[c[0],c[1],c[1],c[2]],[line((240,300),(340,310),(400,250)),line((330,420),(350,360),(400,330),(460,320))],group=c[1])
        i.add(S([(418,312),(452,322),(492,372),(494,432),(456,462),(406,440),(386,390)]),['cream','fog'],[line((380,420),(430,400),(510,410))],group='cream')
        i.add(E([(290,190,1),(294,90),(350,-10,1),(382,60),(376,130),(350,200,1)]),c[1],[],group=c[1]); i.add(E([(312,176,1),(318,100),(348,34,1),(360,90),(340,180,1)]),['pink','rose'],group='rose')
        i.add(circ(360,262,32),'cream' if not mu else 'straw',group='cream'); i.mark(circ(366,264,17)); i.mark(ell(464,384,9,14)); i.mark(tube([(480,436),(440,428),(416,414)],[9,9,6]))
        i.add(tube([(330,414),(376,350),(420,300)],24),['rose','ruby'],[L((360,340),(400,380))],group='ruby'); i.add(tube([(290,190),(290,300),(330,400)],22),['rose','ruby','wine'],[L((260,300),(330,290))],group='ruby'); i.add(circ(334,404,20),'gold'); return i
    return f
def drum():
    a=Part(); B=P("M36 190L50 430C120 510 392 510 462 430L476 190Z"); a.add(B,['rose','ruby','ruby','wine'],[L((x,150),(x,520)) for x in(120,212,300,392)],group='ruby')
    z=[(48,240),(100,424),(156,270),(206,452),(256,286),(306,452),(356,270),(412,424),(464,240)]; a.add(unary_union([L(p,q).buffer(8) for p,q in zip(z,z[1:])]).intersection(B),'cream',group='cream')
    for y in(210,434): a.add(tube([(36,y),(140,y+44),(256,y+54),(372,y+44),(476,y)],46),['cream','straw','gold','amber','wood'],[L((x,100),(x,520)) for x in(120,212,300,392)],group='gold')
    a.add(ell(256,180,222,78),['gold','amber','wood'],rays(256,180,[20,70,110,160,220,270,320]),group='gold'); a.add(ell(256,176,188,56),['cream','paper','straw'],[bow((60,200),(450,160),.1)],group='cream')
    for p in([(20,30),(320,176)],[(492,10),(210,184)]): a.add(tube(p,[28,20]),['wood','brown'],across(p,[.4,.7],60),group='wood'); a.add(circ(*p[1],26),'copper' if p[0][0]<99 else 'leather',group='wood')
    return one(a,-3)
def heraldic_sun():
    i=Icon('',focus=(230,230)); c=(256,256)
    for k in range(8):
        t=k*45; i.add(spin(S([(222,140,1),(226,80),(270,46),(250,2,1),(300,50),(284,90),(292,140,1)]),t,c),['straw','amber'],[spin(L((256,-10),(258,150)),t,c)],group='gold'); i.add(spin(Polygon([(222,130),(256,52),(290,130)]),t+22.5,c),'flame' if k%2 else 'ruby',group='flame')
    i.add(circ(*c,142),['gold','amber'],rays(*c,range(0,360,45)),group='gold'); i.add(circ(*c,112),['cream','straw','gold'],[line((256,100),(262,200),(250,290),(272,300),(256,400))],group='cream')
    for x in(212,304): i.add(S([(x-34,240),(x,222),(x+34,240),(x,258)]),'azure',group='azure'); i.mark(circ(x,240,10)); i.mark(tube([(x-36,212),(x,198),(x+36,212)],[6,11,6]))
    i.mark(tube([(222,318),(256,330),(292,318)],[8,14,8])); return i
def fishing_pole():
    i=Icon('',focus=(330,300)); 
    i.add(tube([(478,40),(484,150),(400,150),(326,196)],10),'cream',group='ice'); p=[(24,494),(170,290),(320,110),(478,36)]; i.add(tube(p,[46,34,26,12]),['tan','wood','leather','brown'],across(p,[.24,.45,.68],80),group='wood'); i.add(tube([(24,494),(96,390)],52),['straw','gold','amber'],across([(24,494),(96,390)],[.35,.7],90),group='gold')
    i.add(circ(176,330,48),['gold','amber'],rays(176,330,[0,120,240]),group='gold'); i.add(circ(176,330,18),'cream',group='gold')
    a=Part(); a.add(S([(400,196,1),(470,130,1),(480,256),(470,380,1),(396,300,1)]),['aqua','teal'],[L((380,250),(500,250))],group='teal'); a.add(S([(180,140,1),(250,90),(320,150,1)]),'teal'); a.add(S([(210,340,1),(250,400),(310,330,1)]),'teal')
    a.add(S([(20,250),(110,150),(230,130),(340,180),(420,250),(340,320),(230,360),(110,340)]),['cream','ice','sky','azure','cobalt'],[line((160,90),(190,250),(160,400)),line((180,250),(300,240),(450,250)),line((290,110),(270,250),(290,390))],group='azure'); a.add(circ(90,226,26),'gold'); a.mark(circ(88,226,11)); a.mark(tube([(20,270),(50,280),(74,276)],[9,9,6]))
    i.put(a,376,336,290,66,cuts=True); i.put(drop(),214,452,70,-20); i.put(drop(),272,398,50,-20); return i
def flail():
    i=Icon(''); 
    p=[(496,496),(290,170)]; i.add(tube(p,[50,42]),['wood','leather','brown'],across(p,[.3,.5,.7],90),group='wood'); i.add(tube([(496,496),(420,376)],58),['rose','ruby','wine'],across([(496,496),(420,376)],[.33,.66],90),group='ruby'); i.add(circ(496,496,34),'gold'); i.add(tube([(304,192),(270,140)],62),['straw','gold'],across([(304,192),(270,140)],[.5],90),group='gold')
    ch=chain([(262,120),(210,40),(120,60),(112,170)],96,('steel','slate')); 
    for sh,cs,cu,g in ch.l: i.add(sh,cs,(),group='steel')
    c=(136,316)
    for k in range(8): i.add(spin(Polygon([(c[0]-34,c[1]-90),(c[0],c[1]-172),(c[0]+34,c[1]-90)]),k*45+22,c),['cream','ice','steel','slate','slate','storm','steel','ice'][k],group='ice')
    i.add(circ(*c,108),['cream','ice','steel','slate','storm'],[bow((20,280),(260,280),.12),bow((20,350),(260,350),.12),bow((110,200),(110,440),-.1),bow((180,200),(180,440),.1)],group='steel'); i.add(circ(*c,30),'gold'); return i
def notes(i):
    for p,w,c in(([(60,250),(120,190),(100,120),(170,60)],[8,34,34,6],('lilac','violet')),([(250,130),(290,90),(270,40),(320,6)],[6,24,24,5],('aqua','teal'))): i.add(tube(p,w),list(c),across(p,[.5],70),group=c[1])
def flute(sh=0):
    def f():
        i=Icon('',focus=(200,200)); a=Part(); p=[(40,256),(560,256)]
        W=('gold','amber','wood','leather','brown') if not sh else ('copper','leather','brown','umber')
        if sh: a.add(S([(90,232,1),(400,214),(500,190),(600,110,1),(616,256),(600,402,1),(500,322),(400,298),(90,280,1)]),list(W),[L((x,0),(x,500)) for x in(220,350,470)],group='wood'); a.add(ell(604,256,34,148),['straw','gold','amber'],rays(604,256,[-60,60,180]),group='gold'); a.add(ell(606,256,18,108),'cocoa'); a.add(tube([(10,256),(100,256)],26),'straw',group='cream'); a.add(ell(92,256,14,44),'gold',group='gold')
        else: a.add(tube(p,76),list(W),[L((x,0),(x,500)) for x in(190,310,430)],group='wood'); a.add(S([(-20,226,1),(40,214),(100,214,1),(100,298,1),(40,298),(-20,276,1)]),['cream','straw'],[L((40,200),(40,310))],group='cream')
        for x in(((130,),(148,))[0] if not sh else (190,)): a.add(box(x-16,206,x+16,306),'ruby',group='ruby')
        a.add(box(516,206,548,306) if not sh else box(470,176,498,336),'ruby' if not sh else 'gold',group='ruby')
        for x in((200,262,324,386,448) if not sh else (240,290,340,390,440)): a.mark(circ(x,250,13 if not sh else 12))
        i.put(a,256,256,590,-42 if not sh else -42,cuts=True); 
        for p,w,c in(([(40,230),(120,180),(100,110),(190,40)],[8,40,40,6],('lilac','violet','purple')),([(330,480),(400,430),(390,370),(480,320)],[6,36,36,5],('mint','aqua','teal'))): i.add(tube(p,w).difference(unary_union([q for q,_,_ in i.p]).buffer(18)),list(c),across(p,[.35,.62],90),group=c[1])
        return i
    return f
def stamper():   # forgery kit
    a=Part(); M=S([(30,150,1),(330,110,1),(400,480,1),(90,512,1)]); a.add(M,['cream','paper','straw','gold'],[bow((20,270),(420,230),.03),bow((40,390),(430,350),.03)],group='cream')
    for y,x1 in((190,250),(224,280),(300,230),(334,200)): a.mark(tube([(84+(y-150)*.17,y),(x1,y-22)],10),'#7a3f2c')
    p=[(210,360),(120,190),(30,-10)]; 
    a.add(S([(318,392),(370,372),(424,392),(446,440),(420,490),(366,506),(316,484),(300,436)]),['rose','ruby','wine'],rays(372,440,[-90,0,90,180]),group='ruby'); a.add(star(372,440,38,17,5),'gold')
    q=lambda x,y:(x,y)
    a.add(S([(300,250,1),(460,216,1),(476,290,1),(316,324,1)]),['cream','gold','amber'],[L((350,200),(370,340)),L((406,200),(426,340))],group='gold'); a.add(S([(350,240,1),(336,160),(300,90),(318,20),(376,0),(426,26),(430,96),(410,160),(412,226,1)]),['tan','copper','leather','brown'],[bow((300,60),(440,60),.12),bow((310,150),(430,130),.1)],group='wood'); a.add(tube([(346,216),(414,202)],34),'gold',group='gold')
    f=S([(216,372,1),(150,300),(60,190),(20,60),(24,-20,1),(100,40),(170,150),(200,250)]); a.add(f,['ice','sky','azure','cobalt'],[line((24,-30),(100,150),(230,390)),L((40,160),(140,60)),L((90,250),(190,170))],group='azure'); a.add(tube([(196,330),(236,420)],[18,5]),'gold',group='gold')
    return one(a,-4)
def galley():
    a=Part(); a.add(tube([(256,-10),(256,360)],26),['wood','brown'],[L((200,200),(300,200))],group='wood'); a.add(S([(262,-50,1),(340,-36),(400,-46,1),(380,-10),(400,20,1),(320,24),(262,10,1)]),['gold','amber'],[L((330,-60),(330,40))],group='gold')
    s=S([(90,40,1),(256,54),(422,40,1),(446,130),(424,270,1),(256,240),(88,270,1),(118,150)]); a.add(s,['cream','ruby','paper','ruby','cream','wine'],[line((150,20),(172,150),(150,290)),line((206,20),(222,150),(206,290)),line((304,20),(320,150),(304,290)),line((364,20),(386,150),(360,290))],order=None,group='ruby') if 0 else None
    for k,q in enumerate(sorted(cutby(s,[line((150,20),(172,150),(146,300)),line((206,20),(226,150),(206,300)),line((304,20),(326,150),(306,300)),line((364,20),(390,150),(364,300))]),key=lambda q:q.centroid.x)): a.add(q,('cream','ruby')[k%2] if k<4 else 'paper',group='ruby')
    a.add(tube([(76,40),(256,54),(436,40)],24),'wood',group='wood')
    for x in range(90,440,62): a.add(tube([(x+20,390),(x-40,510)],[17,28]),'straw',group='gold')
    H=S([(-10,250,1),(40,310),(120,340),(400,340),(460,290),(480,200),(530,170,1),(520,300),(560,350,1),(450,430),(120,430),(20,370)]); a.add(H,['tan','copper','wood','leather','brown','umber'],[line((-20,340),(120,385),(420,385),(540,310)),L((130,320),(130,450)),L((250,320),(250,450)),L((370,320),(370,450))],group='wood')
    a.add(tube([(-6,256),(50,318),(130,344),(400,344),(456,300)],24),['straw','gold','amber'],[L((130,320),(130,370)),L((330,320),(330,370))],group='gold'); a.add(S([(470,250),(500,240),(520,256),(496,274)]),'cream'); a.mark(circ(498,256,9))
    a.add(S([(-20,470,1),(60,440),(130,476),(210,442),(290,476),(370,442),(450,474),(560,440,1),(540,530),(270,560),(10,530)]),['aqua','teal','azure','petrol'],[line((100,430),(130,560)),line((260,430),(260,570)),line((420,430),(400,570))],group='teal'); return one(a)
def glaive():
    i=Icon('',focus=(300,130)); a=Part(); p=[(256,330),(256,560)]; a.add(tube(p,48),['wood','leather','brown'],across(p,[.4,.7],80),group='wood')
    B=S([(224,330,1),(196,200),(210,60),(330,-70,1),(300,20),(330,120),(338,230),(300,330,1)]); a.add(B,['ice','steel','sky','azure','cobalt'],[bow((180,90),(350,110),.05),bow((180,220),(350,220),.05)],group='azure')
    a.add(S([(224,330,1),(196,200),(210,60),(330,-70,1),(262,60),(244,200),(256,330,1)]),['cream','cream','ice'],[bow((180,130),(280,140),.04)],group='cream'); a.add(S([(328,150,1),(392,120,1),(376,190),(330,230,1)]),'steel',group='azure')
    a.add(S([(206,324,1),(306,324,1),(298,390,1),(214,390,1)]),['straw','amber'],[L((190,358),(320,358))],group='gold'); a.add(S([(270,390,1),(330,400),(380,480,1),(346,470),(330,520,1),(290,450)]),['rose','ruby'],[L((270,440),(370,430))],group='ruby')
    i.put(a,256,256,620,42,cuts=True); return i
def grapple():
    i=Icon(''); r=[(300,250),(210,300),(120,250),(50,320),(120,420),(260,410),(330,460),(250,506),(130,494)]; i.add(tube(r,38),['cream','straw','gold','wood'],across(r,[.08,.17,.26,.35,.44,.53,.62,.71,.8,.9],80,.25),group='gold')
    a=Part()
    for m in(0,1): p=[(256,330),(300,390),(400,380),(440,280),(420,200)]; g=tube(p,[50,50,54,50,40]); f=mirror if m else (lambda q:q); a.add(f(g),['ice','steel','slate'] if m else ['steel','slate','storm'],[f(l) for l in across(p,[.3,.6],90)],group='steel'); a.add(f(Polygon([(466,226),(410,120),(376,232)])),'cream' if m else 'ice',group='ice')
    p=[(256,360),(262,300),(300,240)]; a.add(tube([(256,390),(250,310),(256,220)],[60,56,44]),['cream','steel'],[L((200,300),(310,300))],group='steel'); a.add(Polygon([(222,240),(256,120),(290,240)]),'cream',group='ice')
    a.add(tube([(256,370),(256,520)],54),['ice','steel','slate'],[L((200,440),(310,440))],group='steel'); a.add(circ(256,540,46).difference(circ(256,540,20)),'gold')
    i.put(a,330,180,400,38,cuts=True); return i
def grappler():
    i=Icon(''); A=[(196,110),(150,150),(80,300),(230,200),(330,176),(190,240),(310,270),(180,370),(130,480),(60,390),(0,490)]
    f=figure(A,tunic=('rose','ruby','wine'),skin=('tan','bronze'),hair=('cocoa','cocoa'),legs=('fur','brown')); g=figure(A,tunic=('sky','azure','cobalt'),skin=('peach','tan'),hair=('amber','amber'),legs=('slate','storm'))
    k=1.12; i.put(g,330,262,430,flip=True); i.put(f,176,262,430); return i
def sharp_axe():
    a=Part(); p=[(256,0),(256,560)]; a.add(tube(p,[44,50]),['wood','leather','brown'],across(p,[.55,.72],90),group='wood'); a.add(S([(226,20,1),(256,-70,1),(286,20,1)]),['cream','ice'],[L((256,-100),(256,50))],group='ice')
    for m in(0,1):
        f=mirror if m else (lambda q:q); B=S([(270,70,1),(340,90),(410,-10,1),(500,60),(530,150),(500,250),(410,320,1),(340,220),(270,240,1)]); E=S([(410,-10,1),(500,60),(530,150),(500,250),(410,320,1),(456,230),(470,150),(452,70)])
        a.add(f(B),['steel','sky','azure'] if m else ['azure','cobalt','slate'],[f(L((240,154),(480,152)))],group='azure'); a.add(f(E),['cream','ice'],[f(L((440,150),(560,150)))],group='cream'); a.add(f(S([(318,150),(350,110),(384,150),(350,190)])),'gold',group='gold')
    a.add(S([(214,50,1),(298,50,1),(306,150),(298,262,1),(214,262,1),(206,150)]),['straw','gold','amber'],[L((190,110),(320,110)),L((190,204),(320,204))],group='gold'); a.add(circ(256,156,28),'ruby')
    q=[(256,380),(256,520)]; a.add(tube(q,60),['rose','ruby','wine'],across(q,[.33,.66],90),group='ruby'); a.add(circ(256,566,40),'gold',group='gold'); return one(a,36)
def spiked_bat():   # greatclub
    a=Part(); a.add(S([(228,560,1),(224,430),(196,300),(160,170),(150,50),(190,-40),(262,-66),(330,-30),(362,60),(350,180),(312,300),(286,430),(282,560,1)]),['tan','copper','wood','leather','brown','umber'],[line((230,-90),(216,60),(240,220),(250,460)),line((300,-80),(306,80),(280,250),(262,460)),bow((130,250),(400,230),.05)],group='wood')
    for y,x0,x1 in((10,140,360),(140,140,372)): a.add(tube([(x0,y-8),(256,y+20),(x1,y-8)],44),['cream','steel','slate','storm'],[L((x,y-60),(x,y+80)) for x in(220,300)],group='steel')
    for x,y,r in((150,66,-80),(362,70,80),(166,206,-76),(352,200,76)): a.add(tilt(Polygon([(x-26,y+14),(x,y-60),(x+26,y+14)]),r,(x,y)),'cream',group='steel')
    q=[(254,400),(254,560)]; a.add(tube(q,70),['rose','ruby','ruby','wine'],across(q,[.25,.5,.75],100,.2),group='ruby'); a.add(ell(254,580,50,32),['straw','amber'],[L((254,520),(254,640))],group='gold'); return one(a,40)
def halberd():
    i=Icon('',focus=(330,120)); a=Part(); p=[(256,100),(256,520)]; a.add(tube(p,46),['wood','leather','brown'],across(p,[.55,.75],80),group='wood')
    a.add(P("M256 -110C214 -20 220 40 232 90L256 90Z"),['cream','ice'],group='ice'); a.add(P("M256 -110C298 -20 292 40 280 90L256 90Z"),['sky','azure'],group='ice')
    B=S([(270,100,1),(340,110),(440,0,1),(480,170),(450,370,1),(340,262),(270,250,1)]); a.add(B,['ice','steel','slate','azure'],[L((250,176),(480,186)),L((336,60),(336,300))],group='steel'); a.add(S([(440,0,1),(480,170),(450,370,1),(410,250),(412,110)]),['cream','ice'],[L((370,184),(480,186))],group='cream')
    a.add(S([(244,110,1),(190,120),(110,190),(90,270,1),(150,230),(200,230),(244,240,1)]),['ice','slate','storm'],[L((180,90),(200,260))],group='steel')
    a.add(box(220,86,292,262),['straw','gold','amber'],[L((200,146),(310,146)),L((200,204),(310,204))],group='gold'); a.add(S([(236,262,1),(280,262,1),(320,370,1),(286,350),(262,400,1),(236,350),(200,372,1)]),['aqua','teal','petrol'],[L((246,250),(240,400)),L((270,250),(276,400))],group='teal'); i.put(a,256,256,620,38,cuts=True); return i
ICONS={'abacus':abacus,'caltrops':caltrops,'camel':camel,'candle-light':candle,'hand-saw':hand_saw,'old-wagon':old_wagon,'wheelbarrow':wheelbarrow,'treasure-map':treasure_map,'tied-scroll':tied_scroll,'pencil':pencil,'chariot':chariot,'chest':chest,'shirt':shirt,'jester-hat':jester_hat,'ample-dress':ample_dress,'cooking-pot':cooking_pot,
 'barbed-arrow':barbed_arrow,'crossbow':crossbow(),'crossbow~heavy':crossbow('heavy'),'crossbow~hand':crossbow('hand'),'crowbar':crowbar,'crystal-growth':crystal,
 'knapsack':knapsack,'backpack':backpack,'cash':cash,'grain-bundle':grain_bundle,'potion-ball':potion_ball,'bagpipes':bagpipes,'cavalry':cavalry,'barrel':barrel,'basket':basket,'battle-axe':battle_axe,
 'sleeping-bag':sleeping_bag,'hook':hook,'straight-pipe':straight_pipe,'book-cover':book_cover,'breastplate':breastplate,'cellar-barrels':cellar_barrels,'empty-metal-bucket-handle':bucket,
 'cavalry~horse':horse(armour=False),
 'plain-dagger':plain_dagger,'dart':dart,'carnival-mask':carnival_mask,'donkey':donkey(),'donkey~mule':donkey(('tan','brown','brown','umber'),1),'drum':drum,'heraldic-sun':heraldic_sun,'fishing-pole':fishing_pole,'flail':flail,'flute':flute(),'flute~shawm':flute(1),'stamper':stamper,'galley':galley,'glaive':glaive,
 'grapple':grapple,'grapple~grappler':grappler,'sharp-axe':sharp_axe,'spiked-bat':spiked_bat,'halberd':halberd,
 'cavalry~breastplate':horse(('cream','straw','gold','amber','wood'),'ruby','plate',('aqua','teal','petrol')),'cavalry~half-plate':horse(('ice','steel','slate','storm'),'gold','half',('mint','leaf','moss')),'cavalry~splint':horse(('ice','slate','storm','cobalt'),'gold','splint',('straw','amber','brown')),
 'cavalry~chain':horse(('ice','steel','steel','slate'),'ruby','chain',('sky','azure','cobalt')),'cavalry~chain-shirt':horse(('cream','fog','steel','steel'),'emerald','chain',('mint','leaf','emerald')),'cavalry~ring':horse(('copper','leather','leather','brown'),'steel','ring',('sky','azure','cobalt')),
 'cavalry~scale':horse(('mint','aqua','teal','teal','petrol'),'gold','scale',('rose','ruby','wine')),'cavalry~padded':horse(('pink','lilac','violet','purple','purple'),'gold','pad',('straw','gold','amber')),'cavalry~leather':horse(('tan','copper','leather','leather'),'gold','plate',('mint','leaf','emerald'),coat=('fog','stone','rock')),
 'cavalry~studded':horse(('copper','leather','brown','umber'),'steel','stud',('rose','ruby','wine'),coat=('fog','stone','rock')),'cavalry~hide':horse(('bone','fur','fur','brown'),'cream','hide',('rose','flame','wine'),coat=('stone','rock','storm'))}
USE={'gear.warhorse':'cavalry~horse','gear.crossbow-heavy':'crossbow~heavy','gear.crossbow-hand':'crossbow~hand','gear.mule':'donkey~mule','gear.shawm':'flute~shawm','feat.grappler':'grapple~grappler',
 **{'gear.barding-'+k:'cavalry~'+v for k,v in {'breastplate':'breastplate','half-plate':'half-plate','splint':'splint','chain-mail':'chain','chain-shirt':'chain-shirt','ring-mail':'ring','scale-mail':'scale','padded':'padded','leather':'leather','studded-leather':'studded','hide':'hide'}.items()}}
