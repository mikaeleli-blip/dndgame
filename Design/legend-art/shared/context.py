"""context check: python3 context.py out.png wreath.png|- [hp_fraction] ; composes the real pieces at 1920x1080"""
from base import *
from PIL import ImageDraw
H='/home/claude/design/heroic/assets/'; T=ART+'../tmp_d/'
def compose(wr,frac=.6,crop=None):
    o=lambda f,s,r=Image.LANCZOS:Image.open(f).convert('RGBA').resize(s,r)
    im=o(ART+'sheet_bg.jpg',(1920,1080))
    sc=Image.open(H+'sheet-scene.png').convert('RGBA').crop((580,24,1340,784)); m=Image.new('L',(760,760),0); ImageDraw.Draw(m).ellipse((4,4,756,756),fill=255); im.paste(sc,(580,24),m)
    def put(f,x,y,s=None):
        i=f if isinstance(f,Image.Image) else Image.open(f).convert('RGBA')
        if s: i=i.resize(s,Image.LANCZOS)
        L=Image.new('RGBA',im.size); L.paste(i,(x,y)); im.alpha_composite(L)
    put(ART+'wing_l.png',0,0,(780,900)); put(ART+'wing_r.png',1140,0,(780,900))
    if wr: put(wr,410,-36,(1100,960))
    put(ART+'ring.png',410,-36,(1100,960)); 
    if not os.path.exists(T+'book.png'):
        P=Panel(600,200,3.6); scene.book(P,300,104,1.06); render(P,T+'book.png',S=2,lights=[(300,100,160,.3)],ambient=.92,bloom=.16,seed=7,shadow=9)
    put(T+'book.png',660,670)
    for i,an in enumerate((214,180,146,-33,2,34)):
        x,y=pol(960,404,392,an); w=256 if i==3 else 184; put(H+('round-prime.png' if i==3 else 'round.png'),round(x-w/2),round(y-w/2),(w,w)); put(ART+('plaque.png' if i%2 else 'plaque_on.png'),round(x-58),round(y+(64 if i==3 else 46)),(116,42))
    put(ART+'rose_ring.png',26,822,(252,252)); L=Image.new('RGBA',(504,504)); ImageDraw.Draw(L).arc((60,60,444,444),-90,-90+360*frac,fill='#e8434b',width=54); put(L,26,822,(252,252)); put(ART+'rose_ring_glass.png',26,822,(252,252))
    put(ART+'shield.png',1654,832,(230,246))
    put(ART+'rose.png',300,860,(200,200)); put(ART+'plaque_btn.png',560,900); put(ART+'skill.png',560,960,(206,58)); put(ART+'skill_on.png',780,960,(206,58)); put(ART+'plaque_next.png',1000,960,(196,56)); put(ART+'pip_spent.png',1220,960,(44,56))
    a=Image.open(ART+'skill_on.png'); W=700; b=Image.new('RGBA',(W,116)); b.paste(a.crop((0,0,64,116)),(0,0)); b.paste(a.crop((64,0,348,116)).resize((W-128,116)),(64,0)); b.paste(a.crop((348,0,412,116)),(W-64,0)); put(b,1000,890,(350,58))
    return im.convert('RGB')
if __name__=='__main__':
    im=compose(None if sys.argv[2]=='-' else sys.argv[2]); im.save(sys.argv[1])
