"""python3 builder.py [out folder] [part,...]   the art of the character builder's frame, class slide and list.
parts: lancets bg parchment sill steps none glow cards   (glow needs lancets; none, glow and cards read art/window_* and art/scene_*)"""
import sys,os; sys.path[:0]=['/home/claude/design/art_src','/home/claude/design/heroic/src']
ART='/home/claude/design/art/'; OUT=(sys.argv[1] if len(sys.argv)>1 else ART).rstrip('/')+'/'
PARTS=sys.argv[2].split(',') if len(sys.argv)>2 else 'lancets bg parchment sill steps none glow cards'.split()
TMP='/tmp/builder_art/'; os.makedirs(TMP,exist_ok=True)
import lancets as L
from glasslib import *
import scene as SC
XS=[24+i*80 for i in range(12)]; NAMES=list(L.C)
HEIGHTS=[int(322+510*(i/11)**2.1)//2*2 for i in range(12)]   # keep in step with ClassSlide.LancetHeight
f32=lambda im:np.asarray(im).astype(np.float32)/255
def premul(im): a=f32(im.convert('RGBA')); return a[...,:3]*a[...,3:]
def glowpng(g,out,size):
    """light that adds to what is behind it, as colour + alpha"""
    a=np.clip(g.max(-1,keepdims=True),0,1); im=Image.fromarray((np.clip(np.dstack([g/np.maximum(a,1e-3),a]),0,1)*255).astype(np.uint8),'RGBA')
    im.resize(size,Image.LANCZOS).save(out); print(out,size)
if 'lancets' in PARTS:
    L.OUTF=OUT+'lancet_%s.png'
    for n,h in zip(NAMES,HEIGHTS): L.lancet(n,78,h)
if 'bg' in PARTS:
    P=Panel(1920,1080,4); cx,cy=1200,330
    def col(x,y,i,k):
        t=min(1,math.hypot(x-cx,y-cy)/1100); return mix(ramp([(0,'#22609a'),(.3,'#1c5674'),(1,'#0f2c42')],t),['#24557e','#17647a','#1b3c5c'][(k*7+i*3)%3],.34)
    SC.polar_sky(P,cx,cy,[0,230,330,450,600,790,1020,1420],[24,32,32,32,24,24,24],col)
    P.add(box(-10,914,1930,1090),'#0b1f2d')
    render(P,TMP+'bg.png',S=2,lights=[(cx,cy,420,.35)],ambient=.46,bloom=.35,seed=5,final=1.5)
    im=f32(Image.open(TMP+'bg.png').convert('RGB')); H,W=im.shape[:2]
    yy,xx=np.mgrid[0:H,0:W].astype(np.float32)/1.5; im*=(1-.55*np.exp(-((xx-280)/430)**2-((yy-260)/230)**2))[...,None]
    y0=int(914*1.5); fl=im[y0-330:y0][::-1]; fl=nd.gaussian_filter(fl,(9,22,0)); k=H-y0; base=np.array([.035,.10,.15],np.float32)
    im[y0:]=base; im[y0:]+=np.stack([np.asarray(Image.fromarray(fl[...,c]).resize((W,k),Image.BILINEAR)) for c in range(3)],-1)*np.linspace(.35,0,k)[:,None,None]
    im+=np.random.RandomState(1).randn(H,W,1)*.006; im[-3:]=base
    Image.fromarray((np.clip(im,0,1)*255).astype(np.uint8)).save(OUT+'builder_bg.jpg',quality=93,subsampling=0); print('bg')
if 'parchment' in PARTS:
    SC.OUT=TMP
    def parch(name,x,edge):
        w=1920-x; g=af.translate(box(edge,-60,2000,1100),-x,0); cx,cy=edge-x,330   # the lower end is behind the sill
        rh=[(LineString([pol(cx,cy,100,i*7.5+3.75),pol(cx,cy,1700,i*7.5+3.75)]),1.6 if i%4==0 else .8) for i in range(48)]+[(LineString(arc(cx,cy,r,-90,90,160)),1.) for r in (330,470,476,640,900,906)]
        SC.parchment(name+'.png',w,928,g,seed=12,lines=rh,S=2)
        im=Image.open(TMP+name+'.png'); im=im.resize((int(w*1.5),1392),Image.LANCZOS); im.save(OUT+name+'.png'); print(im.size)
    parch('parchment',1136,1200); parch('parchment_wide',560,620)
if 'sill' in PARTS:
    P=Panel(960,44,2.6); P.add(box(-5,3,965,41),'#0f3042'); P.add(box(-5,2,965,7),'#b9782a'); P.add(box(-5,38,965,41.5),'#b9782a')
    render(P,OUT+'sill.png',S=2,ambient=1,bloom=.1,seed=2,jit=0,final=2)
if 'steps' in PARTS:
    for a,b in (('done','done'),('now','now'),('todo','todo')): Image.open(f'/home/claude/design/heroic/assets/pip-{a}.png').save(OUT+f'step_{b}.png')
if 'none' in PARTS:
    # the window before a class is chosen: plain quarry glass in teal
    w,h=430,890; pad=16; W,H=w+2*pad,h+2*pad; P=Panel(W,H,3.6); cx=W/2; x0,x1,yb=pad,pad+w,pad+h; rise=250
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.2,pad+rise*.12+k*.5),(cx,pad+k*1.25)),((cx+w*.2,pad+rise*.12+k*.5),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),'#b9782a'); P.add(arch(4),'#ffd36b'); F=arch(9)
    for i in range(40):
        for s in(0,1): P.add(F.difference(arch(34)).intersection(box(x0+s*w/2,pad+i*23,x0+(s+1)*w/2,pad+i*23+23)),['#2f8798','#1d5f73','#6fd0cf','#24557e'][i%4],2.6)
    P.add(arch(33),'#b9782a'); I=arch(39); qw=(w-78)/8; qh=qw*1.5
    for r in range(-1,int(h/qh*2)+3):
        for c in range(-1,10):
            x=x0+39+c*qw+(qw/2 if r%2 else 0); y=pad+r*qh/2; t=min(1,math.hypot(x-cx,y-400)/520)
            P.add(Polygon([(x,y-qh/2),(x+qw/2,y),(x,y+qh/2),(x-qw/2,y)]),mix(ramp([(0,'#8fdcd8'),(.35,'#2f8798'),(1,'#153f58')],t),['#1f6f80','#24557e','#3aa0a6'][(r*2+c)%3],.3),2,clip=I)
    render(P,OUT+'window_none.png',S=3,lights=[(cx,400,200,.3)],ambient=.8,bloom=.5,seed=11,shadow=10,final=2)
    a=np.asarray(Image.open(ART+'chip_wizard.png').convert('RGBA')); hsv=np.asarray(Image.fromarray(a[...,:3]).convert('HSV')).copy()
    m=(hsv[...,0]>140)&(hsv[...,0]<200); hsv[...,0][m]=136
    Image.fromarray(np.dstack([np.asarray(Image.fromarray(hsv,'HSV').convert('RGB')),a[...,3]]),'RGBA').save(OUT+'chip_none.png')
if 'glow' in PARTS:
    def spill(put):
        G=np.zeros((1080,1920,3),np.float32); put(G); g=blur(G,26)*.75; g[902:]*=0
        fl=nd.gaussian_filter(G[584:914][::-1],(5,13,0)); k=166; f=np.stack([np.asarray(Image.fromarray(fl[...,c]).resize((1920,k),Image.BILINEAR)) for c in range(3)],-1)
        g[914:914+k]=f*np.linspace(.62,.05,k)[:,None,None]; return g
    def row(G):
        for x,n,h in zip(XS,NAMES,HEIGHTS):
            a=premul(Image.open(OUT+f'lancet_{n.lower()}.png').resize((94,h+16))); G[898-h:898-h+a.shape[0],x-8:x+86]=np.maximum(G[898-h:898-h+a.shape[0],x-8:x+86],a)
    glowpng(spill(row),OUT+'lancet_light.png',(960,540))
    for n in NAMES+['None']:
        p=(OUT if n=='None' else ART)+f'window_{n.lower()}.png'
        def one(G): G[0:922,969:1431]=premul(Image.open(p).resize((462,922)))
        g=spill(one)[:,860:1540]; fade=np.clip(np.minimum(np.arange(680),679-np.arange(680))/60,0,1)[None,:,None]
        glowpng(g*fade,OUT+f'window_light_{n.lower()}.png',(170,270))
if 'cards' in PARTS:
    for n in NAMES:
        im=Image.open(ART+f'scene_{n.lower()}.jpg'); w=im.width; h=int(w*.9*176/436); y=int(w*.24)
        im.crop((int(w*.05),y,int(w*.95),y+h)).resize((872,352),Image.LANCZOS).save(OUT+f'card_{n.lower()}.jpg',quality=88)
    im=Image.open(OUT+'window_none.png').convert('RGB'); im.crop((110,600,814,600+284)).resize((872,352),Image.LANCZOS).save(OUT+'card_none.jpg',quality=88)
