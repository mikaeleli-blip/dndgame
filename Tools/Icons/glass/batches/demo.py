"""how a batch file looks; copy it to bNN.py"""
from glass import *
from parts import *
# 1) old drawing is good: colours by meaning, plus hints where needed
def lighthouse(): return auto('lighthouse',['cream','paper','fog'],['straw','gold'],focus=(256,80))
def owl():   # an outline drawing: fill its holes with `hole`, then add what is missing
    i=auto('owl',['fur','brown','umber'],['fur','brown'],ground=['cocoa','umber'],hole={0:'tan',1:'leather',2:'bronze',3:'bronze',4:'gold',5:'gold'},part={1:'cream',2:'cream',3:'cream',4:'cream',5:'cream'},focus=(256,120),panes=4)
    for x in(168,344): i.mark(circ(x,146,17))
    return i
def fairy_wand(): return auto('fairy-wand',['cream','straw','gold','amber'],['pink','magenta'],focus=(380,120))
def padlock(): return auto('padlock',['straw','gold','amber'],['cream','steel','slate'],['night'],panes=8)
# 2) old drawing is dull: build it from shared parts and your own shapes
def crossed_swords():
    i=Icon('crossed-swords'); i.put(sword(),256,250,520,-42); i.put(sword(blade=('cream','fog','steel','slate','storm'),hilt=('straw','gold'),grip='azure'),256,250,520,42); return i
def strike():
    i=Icon('axe-swing',focus=(200,120)); L,R=figure.hands('strike')
    i.add(S([(150,30,1),(330,10),(470,120),(500,280,1),(420,150),(310,80)]),['cream','straw','gold','amber'],[L_ for L_ in rays(200,240,[-75,-50,-25])],group='gold')
    i.put(figure('strike',tunic=('leaf','emerald','moss')),210,280,440); i.put(axe(),R[0]+60,R[1]+30,250,62); return i
ICONS={'lighthouse':lighthouse,'owl':owl,'fairy-wand':fairy_wand,'padlock':padlock,'crossed-swords':crossed_swords,'axe-swing':strike,
       'fairy-wand~blue':lambda:auto('fairy-wand',['cream','ice','sky','azure'],['aqua','teal'],focus=(380,120))}
