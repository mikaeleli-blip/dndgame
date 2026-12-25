"""Shared pieces for the builder slides. python3 parts.py [name ...]"""
import sys,os; sys.path[:0]=['/home/claude/design/art_src/shared','/home/claude/design/heroic/src']
from shared import *
from scene import polar_sky, GOLD, GOLD2, PALE
ART='/home/claude/design/art/'; TMP='/home/claude/design/slides/build/'
G0,GG,GP=GOLD2,GOLD,PALE
def rr(w,h,c,k): 
    """chamfered rectangle, inset k"""
    c=max(1,c-k*.42); return Polygon([(k,k+c),(k+c,k),(w-k-c,k),(w-k,k+c),(w-k,h-k-c),(w-k-c,h-k),(k+c,h-k),(k,h-k-c)])
def slide_bg():
    P=Panel(1920,1080,4); cx,cy=960,390
    def col(x,y,i,k):
        t=min(1,math.hypot(x-cx,y-cy)/1100); return mix(ramp([(0,'#2a6a92'),(.35,'#1f4d78'),(1,'#0f2c42')],t),['#2a4a86','#17647a','#1b2f5c'][(k*7+i*3)%3],.36)
    polar_sky(P,cx,cy,[0,120,230,330,450,600,790,1020,1300],[8,16,24,32,32,32,24,24],col); P.add(box(-10,914,1930,1090),'#0b1f2d')
    render(P,TMP+'bg0.png',S=2,lights=[(cx,cy,460,.35)],ambient=.50,bloom=.35,seed=5,final=1.5)
    im=np.asarray(Image.open(TMP+'bg0.png').convert('RGB')).astype(np.float32)/255; H,W=im.shape[:2]
    y,x=np.mgrid[0:H,0:W].astype(np.float32)/1.5; v=1-.5*np.exp(-((x-280)/430)**2-((y-240)/230)**2); im*=v[...,None]
    s=int(914*1.5); im[s:]=np.array([.035,.10,.15]); fl=nd.gaussian_filter(im[s-420:s][::-1],(8,20,0)); k=H-s; f=np.stack([np.asarray(Image.fromarray(fl[...,c]).resize((W,k),Image.BILINEAR)) for c in range(3)],-1)
    im[s:]+=f*np.linspace(.45,.03,k)[:,None,None]; im+=np.random.RandomState(1).randn(H,W,1)*.005
    Image.fromarray((np.clip(im,0,1)*255).astype(np.uint8)).save(ART+'slide_bg.jpg',quality=93,subsampling=0)
def sill():
    P=Panel(1920,44,2.6); P.add(box(-5,3,1925,41),'#0f3042'); P.add(box(-5,2,1925,7),G0); P.add(box(-5,38,1925,41.5),G0); render(P,ART+'sill.png',S=2,ambient=1,bloom=.1,seed=2,jit=0,final=2)
def rh(cx,cy): return [(LineString([pol(cx,cy,100,i*7.5+3.75),pol(cx,cy,2200,i*7.5+3.75)]),1.6 if i%4==0 else .8) for i in range(48)]+[(LineString(arc(cx,cy,r,-180,180,300)),1.) for r in (330,470,476,640,900)]
def low():
    parch('parchment_low.png',1360,960,box(60,336,1500,924),16,rh(60,500))
def parchments():
    parch('parchment_side.png',780,960,box(60,-60,900,924),12,rh(60,330)); parch('parchment_wide.png',1360,960,box(60,-60,1500,924),14,rh(60,330))
def steps():
    for nm,c in (('done',['#c8f2ea','#6fd0cf','#2f8798','#1d5f73']),('now',['#fff6d8','#ffd36b','#e59a3a','#b9702a']),('todo',['#27475a','#1d3a4c','#18303f','#122734'])):
        P=Panel(44,56,2.4); x,y=22,26; P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),'#ffe3a0' if nm=='now' else '#a8843f' if nm=='done' else '#5a6d70')
        for q,k in zip(([(x,5),(x-14,y),(x,y)],[(x,5),(x+14,y),(x,y)],[(x,47),(x-14,y),(x,y)],[(x,47),(x+14,y),(x,y)]),c): P.add(Polygon(q),k,1.6)
        render(P,ART+f'step_{nm}.png',S=4,lights=[(16,16,14,.3)],ambient=1,bloom=.2,seed=2,final=2)
SCH=dict(abjuration=('#6fb4e8','#2a6fb5','#123a6b'),conjuration=('#ffd36b','#c98a24','#6b430c'),divination=('#bfe9ee','#4a9aae','#1b4d60'),enchantment=('#f2a0c8','#c04a8c','#651a48'),
 evocation=('#ff9a6a','#d1482e','#6b1a1a'),illusion=('#c9a8ff','#7c4ad0','#371a70'),necromancy=('#a8d08a','#4f8a46','#1d4224'),transmutation=('#8fe3b8','#2a9a78','#0f4a40'))
def lens(P,c,r,cols,n=16,rim=(G0,GG,'#ffe3a0'),beads=24):
    l,m,d=cols; P.add(disc(c,c,r),rim[0]); P.add(ring(c,c,r*.965,r*.90),rim[1],1.4)
    if beads:
        for i in range(beads): P.add(wedge(c,c,r*.80,r*.895,i*360/beads,(i+1)*360/beads),[l,m][i%2],1.4)
    q=.80 if beads else .885
    for i in range(n): P.add(wedge(c,c,r*q*.80,r*q,i*360/n,(i+1)*360/n),mix(m,l,.35*(i%2)),1.4)
    P.add(disc(c,c,r*q*.81),mix(d,m,.12))
def schools():
    for n,c in SCH.items():
        P=Panel(120,120,2.4); lens(P,60,52,c,12,beads=0); render(P,ART+f'school_{n}.png',S=4,lights=[(44,38,34,.4)],ambient=.96,bloom=.25,seed=3,shadow=2.5,final=2)
def gear():
    for nm,c,rim,am in (('on',('#8fe3e6','#2f93a6','#0f4258'),(G0,GG,'#ffe3a0'),1),('off',('#4d6f80','#2c4a5c','#142c3a'),('#4a5a60','#6d7f84','#8a9a9c'),.8)):
        w=240; P=Panel(w,w,3)
        if nm=='on':
            for i in range(16): a=i*22.5; P.add(Polygon([pol(120,120,92,a-7),pol(120,120,113 if i%2==0 else 105,a),pol(120,120,92,a+7)]),GG if i%2==0 else GP)
        lens(P,120,96,c,16,rim,28); render(P,ART+f'gear_{nm}.png',S=4,lights=[(92,80,60,.4 if nm=='on' else .15)],ambient=am,bloom=.25,seed=5,shadow=8,final=2)
def token():
    for nm,cols,rim in (('token',['#fff6d8','#ffdf8f','#f7c65a','#e5a03c','#c97f2a','#f0b54a'],GP),('token_spent',['#24435a','#1d394e','#183043','#142838','#122434','#1a3448'],'#5a6d70')):
        w=112; c=56; P=Panel(w,w,2.6); H=lambda r:[pol(c,c,r,-90+i*60) for i in range(6)]
        P.add(Polygon(H(49)),G0 if nm=='token' else '#3f5058'); P.add(Polygon(H(46)),rim,1.4); o,i_=H(42),H(28)
        for k in range(6): P.add(Polygon([o[k],o[(k+1)%6],i_[(k+1)%6],i_[k]]),cols[[1,3,4,5,2,0][k]],1.8)
        P.add(Polygon(i_),'#ffe9ae' if nm=='token' else '#10222f',1.8); render(P,ART+nm+'.png',S=4,lights=[(42,38,30,.2)] if nm=='token' else [],ambient=1,bloom=.15,seed=2,shadow=5,final=2,jit=.03)
def dice():
    pip={1:[(0,0)],2:[(-1,-1),(1,1)],3:[(-1,-1),(0,0),(1,1)],4:[(-1,-1),(1,-1),(-1,1),(1,1)],5:[(-1,-1),(1,-1),(0,0),(-1,1),(1,1)],6:[(-1,-1),(1,-1),(-1,0),(1,0),(-1,1),(1,1)]}
    for sp in ('','spent_'):
        for n,pp in pip.items():
            w=64; c=32; P=Panel(w,w,2.4); O=rr(w,w,13,4); I=rr(w,w,11,12); a=list(O.exterior.coords)[:-1]; b=list(I.exterior.coords)[:-1]
            C=['#ff9a8a','#ff8272','#f26a5c','#d8453e','#a8283a','#8f1f34','#b8303e','#e25a50'] if not sp else ['#4a5f6c','#435866','#3a4e5c','#2c3f4d','#22333f','#1c2b36','#26394a','#36495a']
            for k in range(8): P.add(Polygon([a[k],a[(k+1)%8],b[(k+1)%8],b[k]]),C[k],1.8)
            P.add(I,'#c4283a' if not sp else '#1d303c')
            for x,y in pp: P.add(disc(c+x*11,c+y*11,4.6),'#fff6dc' if not sp else '#7d929c',1.2)
            render(P,ART+f'die_{sp}{n}.png',S=5,lights=[(24,20,18,.3)] if not sp else [],ambient=1,bloom=.15,seed=2,shadow=4,final=2,jit=.02)
def compass():
    w=520; c=w/2; cols=dict(zip([-90,-45,0,45,90,135,180,-135],[('#ffe08a','#f2b84a'),('#ffc46b','#e58a3a'),('#f0904a','#c85a30'),('#c04a4a','#8a2438'),('#7a3a8a','#4a2068'),('#4a3f98','#2c2468'),('#3f7fc4','#24508f'),('#8fd0d8','#3f98ac')]))
    P=Panel(w,w,3.4)
    for i in range(16): a=i*22.5; P.add(Polygon([pol(c,c,226,a-4),pol(c,c,250 if i%4==0 else 238,a),pol(c,c,226,a+4)]),GG if i%2==0 else GP)
    P.add(disc(c,c,232),G0); P.add(ring(c,c,229,220),GG,1.8)
    for a,(l,d) in cols.items():
        P.add(wedge(c,c,196,218,a-22.5,a+22.5),d); P.add(wedge(c,c,78,196,a-22.5,a),mix(l,d,.55)); P.add(wedge(c,c,78,196,a,a+22.5),mix(l,d,.8))
    P.add(disc(c,c,80),G0); P.add(disc(c,c,74),'#c9d6d2'); 
    for i in range(8): P.add(wedge(c,c,48,74,i*45,i*45+45),'#dfe8e2' if i%2 else '#b5c8c8',2)
    P.add(disc(c,c,50),'#e8ece4'); render(P,ART+'compass.png',S=3,lights=[(c,c-60,170,.12)],ambient=.80,bloom=.2,seed=8,shadow=8,final=2)
    # chosen: a gold framed clear pane; the wedge points up, turn it in steps of 45 degrees
    P=Panel(w,w,3.4); O=wedge(c,c,72,224,-90-23.5,-90+23.5).buffer(4,join_style=2); I=wedge(c,c,82,212,-90-20.5,-90+20.5); P.add(O.difference(I),GG); P.add(I.difference(I.buffer(-5)),GP,1.4)
    render(P,ART+'compass_on.png',S=3,ambient=1,bloom=.3,seed=2,shadow=6,final=2)
    P=Panel(w,w,3.4); P.add(ring(c,c,86,70),GG); P.add(ring(c,c,76,70),GP,1.4); render(P,ART+'compass_on_centre.png',S=3,ambient=1,bloom=.3,seed=2,shadow=6,final=2)
def coin():
    w=170; c=w/2; P=Panel(w,w,3); P.add(disc(c,c,76),G0)
    for i in range(30): P.add(wedge(c,c,64,74,i*12,i*12+12),GG if i%2 else '#ffe3a0',1.4)
    for i in range(12): P.add(wedge(c,c,0,62,i*30,i*30+30),['#ffd36b','#f2bd4e','#e9ab3e'][i%3],2)
    P.add(disc(c,c,46),G0); P.add(disc(c,c,43),'#ffcf62'); P.star2(c,c,38,14,8,'#fff3c4','#d99a3a',lead=1.8); render(P,ART+'coin.png',S=4,lights=[(62,56,50,.3)],ambient=1,bloom=.25,seed=4,shadow=7,final=2)
def small():
    w=48
    for nm,f,r in (('btn_round','#2b3a8a',GG),('btn_round_off','#22333f','#5a6d70')):
        P=Panel(w,w,2.2); P.add(disc(24,24,20),r); P.add(disc(24,24,16.5),f,1.6); render(P,ART+nm+'.png',S=5,lights=[(18,16,12,.35)],ambient=1,bloom=.1,seed=2,final=2,jit=0,tex=.5)
    P=Panel(36,36,2); P.add(disc(18,18,15),'#fff0c4'); P.add(disc(18,18,12.5),'#1f8f86',1.4); P.add(LineString([(12,18.5),(16.5,23),(24.5,13.5)]).buffer(2,cap_style=1),'#ffffff',0); render(P,ART+'tick.png',S=5,ambient=1,bloom=.1,seed=2,final=2,jit=0,tex=.4)
def nine(nm,w,h,ch,rim,f,cut,inner=None,k=3.6,shadow=0):
    """panel that stretches both ways: flat fill, chamfered corners"""
    P=Panel(w,h,2.4); P.add(rr(w,h,ch,3),rim); P.add(rr(w,h,ch,3+k),f)
    if inner: P.add(rr(w,h,ch,3+k+4).difference(rr(w,h,ch,3+k+5.2)),inner,0)
    render(P,ART+nm,S=4,ambient=1,bloom=.05,seed=2,final=2,jit=0,tex=0)
    a=np.asarray(Image.open(ART+nm)).astype(np.float32).copy(); q=cut*2; H,W=a.shape[:2]; a[:,q:W-q]=a[:,W//2:W//2+1]; a[q:H-q]=a[H//2:H//2+1]; i=int((3+k+(7 if inner else 4))*2); mk=Panel(w,h); mk.add(rr(w,h,ch,i/2),'#fff'); m=np.asarray(raster(mk.svg('a'),w,h,2,'transparent'))[...,3:].astype(np.float32)/255; a=a*(1-m)+np.r_[rgb(f),255]*m; Image.fromarray(a.astype(np.uint8),'RGBA').save(ART+nm)
def panels():
    nine('card.png',160,100,14,'#8f7f63','#efe3c2',24,'#cdbb92'); nine('card_on.png',160,100,14,GG,'#3a35a0',24,'#7a68d8'); nine('card_dark.png',160,100,14,'#3f6a7c','#0e2b3c',24,'#1d4658')
    for nm,w,h,f1,rm,fc,cut in [('plaque_warn',164,42,'#a32a38','#ffc27a',None,24),('finish',340,84,'#f7cd6a',GP,'#e08a34',48)]:
        e=16 if h<50 else 30; P=Panel(w,h,2.4); H=lambda k:Polygon([(4+k*1.6,h/2),(e+k*.4,5+k),(w-e-k*.4,5+k),(w-4-k*1.6,h/2),(w-e-k*.4,h-5-k),(e+k*.4,h-5-k)]); I=H(3.4); P.add(H(0),rm); P.add(I,f1)
        if fc:
            for a in (0,w): b=abs(a-38); P.add(Polygon([(a,h/2),(b,0),(b,h)]).intersection(I),fc)
        render(P,ART+nm+'.png',S=4,ambient=1,bloom=.12,seed=2,final=2,jit=0,tex=.5); flat_mid(ART+nm+'.png',cut*2)
    # soft dark disc for the middle of the abilities ring, and a glow
    y,x=np.mgrid[0:760,0:760].astype(np.float32); d=np.hypot(x-380,y-380); a=np.clip((352-d)/40,0,1)*.80; o=np.zeros((760,760,4),np.uint8); o[...,:3]=(9,24,48); o[...,3]=a*255; Image.fromarray(o).save(ART+'ring_dim.png')
def book():
    w,h=1530,860; cx=w/2; P=Panel(w,h,4)
    C=rr(w-20,h-40,34,0); C=af.translate(C,10,30); P.add(C,G0); I=C.buffer(-6,join_style=2)
    for i in range(24): P.add(I.intersection(wedge(cx,h/2+10,0,1400,i*15,i*15+15)),['#1d6f80','#17596c','#236f8c'][i%3])
    for sx in (0,1):
        for sy in (0,1):
            x=10 if sx==0 else w-10; y=30 if sy==0 else h-10; g=disc(x,y,96).intersection(C); P.add(g,GG); g=disc(x,y,84).intersection(I); P.add(g,'#d99a3c',2.4)
            X=x+(40 if sx==0 else -40); Y=y+(40 if sy==0 else -40); P.star2(X,Y,24,9,4,'#fff3cc','#8fe3e6',lead=1.6)
    render(P,TMP+'cover.png',S=3,lights=[(cx,h/2,500,.2)],ambient=.86,bloom=.25,seed=5,shadow=10,final=2)
    top=lambda s:bez((cx,60),(cx+s*110,16),(cx+s*300,14),(cx+s*(w/2-46),34),40); bot=lambda s,d=0:bez((cx,826+d),(cx+s*110,784+d),(cx+s*300,782+d),(cx+s*(w/2-46),802+d),40)
    L=Polygon(top(1)+bot(1)[::-1]).union(Polygon(top(-1)+bot(-1)[::-1])).buffer(0)
    lines=[]
    parch('../slides/build/pages.png',w,h,L,21,lines,off=14)
    cov=Image.open(TMP+'cover.png'); pg=np.asarray(Image.open(TMP+'pages.png')).astype(np.float32)/255; H,W=pg.shape[:2]
    x=np.abs(np.arange(W)/2-cx); sh=1-.42*np.exp(-x/16)-.16*np.exp(-x/70)+.03*np.exp(-((x-190)/90)**2); pg[...,:3]*=sh[None,:,None]
    # page stack under the pages
    Q=Panel(w,h,2)
    for k in (14,9,4): Q.add(Polygon(top(1)+bot(1,k)[::-1]).union(Polygon(top(-1)+bot(-1,k)[::-1])).buffer(0),['#c9a96a','#e9d7a8','#d9bf86'][k%3])
    render(Q,TMP+'stack.png',S=2,ambient=1,bloom=0,seed=2,final=2,jit=0,tex=.4,shadow=8); cov.alpha_composite(Image.open(TMP+'stack.png'))
    m=Panel(w,h); m.add(L,'#fff'); mk=np.asarray(raster(m.svg('a'),w,h,2,'transparent'))[...,3].astype(np.float32)/255; pg[...,3]=mk
    cov.alpha_composite(Image.fromarray((np.clip(pg,0,1)*255).astype(np.uint8),'RGBA')); cov.save(ART+'book_spread.png'); print('book',cov.size)
if __name__=='__main__':
    for f in sys.argv[1:] or ['slide_bg','sill','parchments','low','steps','schools','gear','token','dice','compass','coin','small','panels','book']: globals()[f]()
