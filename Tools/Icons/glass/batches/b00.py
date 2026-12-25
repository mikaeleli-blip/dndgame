"""The 16 test subjects. The ones marked `keep` are the approved drawings, unchanged. The others show how to work with parts."""
from glass import *
from parts import *
import sys; sys.path.insert(0,HERE)
def approved(old,traced):
    """the approved original, as it was"""
    def f():
        import approved_make as M
        i=next(x for x in M.IC if x.name==old); i.keep=True; i.tex=len(old)
        if traced: i.old=traced
        return i
    return f
def healing():
    """open hand full of healing light: warm hand, green light behind, a bright cross as the focal point"""
    i=Icon(focus=(256,250))
    i.put(hand(skin=('peach','peach','tan'),cuff='gold'),256,270,470)
    x,y=268,352; g=unary_union([box(x-24,y-64,x+24,y+64),box(x-64,y-24,x+64,y+24)])
    i.add(g.buffer(20,join_style=2),'emerald'); i.add(g,'cream',group='cream')
    a=[-172,-150,-128,-106,-84,-62,-40,-18,4]
    i.behind(circ(262,280,232).intersection(box(0,0,512,470)),['lime','leaf','leaf','emerald','emerald'],rays(262,330,a),group='leaf'); return i
def enrage():
    """roaring face, hair and beard are fire"""
    i=Part()
    H=S([(256,84),(350,110),(394,200),(380,310),(340,400),(256,440),(172,400),(132,310),(118,200),(162,110)])
    i.add(H,['peach','copper','copper','tan'],[line((256,70),(256,200),(250,250)),line((110,300),(180,310),(256,240)),line((402,300),(332,310),(256,240))],group='copper')
    for m in(0,1):
        f=mirror if m else (lambda g:g)
        i.add(f(Polygon([(116,176),(150,150),(246,226),(240,262)])),'umber'); i.add(f(P("M150 234L236 274C222 302 170 296 150 234Z")),'cream')
        i.mark(f(circ(204,270,11)))
    i.add(S([(160,392),(172,330,1),(256,312),(340,330,1),(352,392),(300,424),(212,424)]),'night'); 
    i.add(S([(184,340,1),(256,322),(328,340,1),(312,364,1),(256,352),(200,364,1)]),'cream'); 
    for x in(200,312): i.add(Polygon([(x-15,418),(x,372),(x+15,418)]),'cream')
    i.add(S([(120,380,1),(170,398),(210,424),(256,430),(302,424),(342,398),(392,380,1),(370,450),(330,470,1),(310,510,1),(280,486),(256,520,1),(232,486),(202,510,1),(182,470,1),(142,450)]),['gold','amber','flame'],[L((210,400),(200,520)),L((302,400),(312,520))],group='amber'); k=Icon(focus=(256,300)); k.put(flame(outer=('flame','ruby','ruby','wine'),mid=('gold','amber','flame'),core=('amber','amber')),256,250,490); return k.put(i,256,318,350)
def backstab():
    """a dagger driven into a man's back, seen from behind"""
    i=Icon(focus=(300,240))
    i.add(S([(20,506,1),(34,390),(110,310),(196,276,1),(310,276,1),(400,310),(476,390),(492,506,1)]),['sky','azure','cobalt','azure'],[line((256,260),(250,520)),line((116,300),(150,400),(140,520)),line((394,300),(362,400),(372,520))],group='azure')
    i.add(S([(200,200,1),(306,200,1),(322,290),(256,316),(184,290)]),'tan'); [i.add(circ(x,178,20,30),'peach') for x in(158,354)]; i.add(S([(160,150),(190,60),(260,34),(330,64),(352,156),(326,240,1),(256,256),(180,240,1)]),['brown','umber'],[line((250,20),(230,130),(250,270))],group='umber')
    i.add(star(262,400,96,42,7,-80),['rose','ruby','ruby'],rays(262,400,[-60,60,180]),group='ruby')
    a,b=(262,408),35; T=lambda g:AF.rotate(g,b,origin=a)
    i.add(T(Polygon([(238,404),(236,200),(262,200),(262,410)])),['cream','ice'],[T(L((220,300),(262,300)))],group='ice'); i.add(T(Polygon([(286,404),(288,200),(262,200),(262,410)])),'sky',group='ice')
    i.add(T(P("M176 190C200 214 230 200 262 200C294 200 324 214 348 190L344 160C320 176 300 170 262 170C224 170 204 176 180 160Z")),['gold','amber'],[T(L((262,150),(262,210)))],group='gold'); i.add(T(box(240,70,284,170)),['ruby','wine'],[T(bow((230,124),(296,110)))],group='ruby'); i.add(T(circ(262,50,30)),'gold',group='gold'); return i
def swapbag():
    """bag of holding: a leather sack whose mouth is a night sky"""
    i=Icon(focus=(256,170))
    i.add(S([(120,190),(256,220),(392,190),(440,300),(462,410),(400,492),(256,504),(112,492),(50,410),(72,300)]),['copper','leather','leather','brown'],[line((190,190),(150,330),(160,520)),line((256,190),(262,350),(256,520)),line((322,190),(362,330),(352,520))],group='leather')
    i.add(S([(56,130),(110,80),(256,58),(402,80),(456,130),(400,190),(256,212),(112,190)]),['copper','leather'],[L((256,40),(256,70)),L((40,130),(110,130)),L((400,130),(470,130)),L((256,190),(256,220))],group='leather')
    i.add(circ(256,134,158,50),['violet','purple','indigo'],rays(256,134,[-150,-90,-30,30,90,150]),group='purple')
    i.add(tube([(108,200),(256,236),(404,200)],34),['gold','amber','gold'],[L((180,180),(176,250)),L((332,180),(336,250))],group='gold')
    i.put(spark(),262,86,190,10); i.put(gem(),142,58,108,-18); i.put(spark(),396,48,96,cuts=False); return i
def wolfhowl():
    i=Icon(focus=(330,130)); i.add(circ(262,250,238),['cream','straw','straw','gold','gold'],rays(330,130,[-150,-100,-40,20,75,110,150,185]),group='straw')
    q=Icon(); q.put(wolf_howl(),222,298,420); w=circ(262,250,238).union(box(0,0,512,250)); i.p=[(d,c,g) for p,c,g in i.p for d in polys(p.difference(unary_union([a for a,_,_ in q.p]).buffer(.05))) if d.area>150]
    i.p+=[(d,c,g) for p,c,g in q.p for d in polys(p.intersection(w)) if d.area>150]; return i
def healthpotion():
    i=Icon(focus=(150,220)); return i.put(potion(shape='heart',liquid=('rose','ruby','ruby','wine')),256,256,480)
A=approved
ICONS={
 'own-fireball':A('spell.fireball',0),'own-magic-missile':A('spell.magic-missile',0),'magic-shield':A('spell.shield',0),'own-eldritch-blast':A('spell.eldritch-blast',0),
 'healing':healing,'spider-web':A('spell.web','spider-web'),'skeleton':A('spell.animate-dead',0),'enrage':enrage,'backstab':backstab,'wolf-howl':wolfhowl,
 'own-flame-tongue':A('item.flame-tongue',0),'ring':A('item.ring-of-protection',0),'health-potion':healthpotion,'swap-bag':swapbag,'hood':A('skill.stealth',0),'poison-bottle':A('condition.poisoned','poison-bottle')}
