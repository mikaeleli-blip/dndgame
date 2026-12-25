"""python3 build_a.py <class>[,<class>] [scene,object,window,bits] [draft]   renders art/ (draft: tmp_a/ at low scale)"""
import sys; sys.path[:0]=['/home/claude/design/art_src','/home/claude/design/art_src/classes']
from kit_a import *
import importlib
ART='/home/claude/design/art/'; TMP='/home/claude/design/tmp_a/'
G0,GG,GP='#b9782a','#f2bd4e','#fff0c4'
def jpg(path_png,out,size):
    im=Image.open(path_png).convert('RGB')
    if size: im=im.resize((size,size),Image.LANCZOS)
    im.save(out,quality=93,subsampling=0)
def scene(m,n,D):
    P=Panel(760,760,4.2); m.scene(P,380,380,380,box(-5,-5,765,765))
    L=[(380+x,380+y,r,g) for x,y,r,g in m.LIGHTS]
    render(P,TMP+f'scene_{n}.png',S=1.5 if D else 3,lights=L,ambient=getattr(m,'AMB',.80),bloom=getattr(m,'BLOOM',.55),seed=4,final=1 if D else 1536/760)
    if not D: jpg(TMP+f'scene_{n}.png',ART+f'scene_{n}.jpg',None)
def obj(m,n,D):
    P=Panel(600,200,3.4); m.object_(P,300,112,1.)
    render(P,(TMP if D else ART)+f'object_{n}.png',S=2 if D else 4,lights=[(300,90,190,.22)],ambient=.94,bloom=.18,seed=7,shadow=8,final=1 if D else 2)
    f=(TMP if D else ART)+f'object_{n}.png'; a=np.asarray(Image.open(f)).astype(np.float32).copy(); H,W=a.shape[:2]; e=lambda q:np.clip(np.minimum(np.arange(q),q-1-np.arange(q))/(q*.05*(1 if q==H else .33)),0,1)
    a[...,3]*=e(H)[:,None]*e(W)[None]; Image.fromarray(a.astype(np.uint8),'RGBA').save(f)  # shadow must not end in a hard edge
def window(m,n,D):
    w,h=430,890; pad=16; W,H=w+2*pad,h+2*pad; P=Panel(W,H,3.6); cx=W/2; x0,x1,yb=pad,pad+w,pad+h; rise=250; p=m.PALETTE
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.2,pad+rise*.12+k*.5),(cx,pad+k*1.25)),((cx+w*.2,pad+rise*.12+k*.5),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),G0); P.add(arch(4),'#ffd36b'); F=arch(9); B=F.difference(arch(34)); bead=getattr(m,'BEADS',[GG,p['main'],p['light'],p['accent']])
    for i in range(40):
        for s in(0,1): P.add(B.intersection(box(x0+s*w/2,pad+i*23,x0+(s+1)*w/2,pad+i*23+23)),bead[i%4],2.6)
    P.add(arch(33),G0); I=arch(39); k=.74; cy=getattr(m,'WIN_CY',385)
    m.scene(P,cx,cy,380*k,I)
    P.add(box(0,772,W,H),p['deep'],clip=I); sill=getattr(m,'SILL',[p['deep'],mix(p['deep'],p['main'],.6),mix(p['deep'],'#143a52',.55)])
    for i in range(12): P.add(wedge(cx,850,0,330,180+i*15,195+i*15).intersection(box(0,772,W,H)),sill[i%3],clip=I)
    P.add(box(0,768,W,775),GG,2.4,clip=I)
    Q=Panel(W,H,2.8); m.object_(Q,cx,828,.63)
    for g,c,l in Q.it: P.add(g,c,l,clip=arch(34))
    L=[(cx+x*k,cy+y*k,r*k,g) for x,y,r,g in m.LIGHTS]+[(cx,830,120,.25)]
    render(P,(TMP if D else ART)+f'window_{n}.png',S=1.5 if D else 3,lights=L,ambient=getattr(m,'AMB',.80),bloom=getattr(m,'BLOOM',.55)*.85,seed=11,shadow=10,final=1 if D else 2)
def roundel(out,r,c0,c1,c2,rimc,seed,prime,w):
    c=w/2; P=Panel(w,w,2.6)
    if prime:
        for i in range(16):
            a=i*22.5; P.add(Polygon([pol(c,c,r-6,a-8),pol(c,c,r+(16 if i%2==0 else 8),a),pol(c,c,r-6,a+8)]),GG if i%2==0 else GP)
    P.add(disc(c,c,r),rimc[0]); n=24
    for i in range(n): P.add(wedge(c,c,r*.875,r*.965,i*360/n,(i+1)*360/n),rimc[1+i%2],1.6)
    for i in range(16): P.add(wedge(c,c,r*.66,r*.86,i*22.5,i*22.5+22.5),mix(c0,c1,.25+.5*(i%2)))
    P.add(disc(c,c,r*.70),c2)
    render(P,out,S=3,lights=[(c*.8,c*.7,r*.7,.3)],ambient=.9,bloom=.2,seed=seed,shadow=7,final=2)
def bits(m,n,D):
    p=m.PALETTE; o=TMP if D else ART; r=getattr(m,'ROUND',(p['main'],p['deep'],mix(p['deep'],'#0a0810',.35))); q=getattr(m,'PRIME',(p['main'],p['light'],p['deep']))
    roundel(o+f'round_{n}.png',74,*r,(G0,GG,'#c98a35'),4,False,184); roundel(o+f'prime_{n}.png',98,*q,(G0,'#ffe3a0',GG),6,True,256)
    w=60;c=30;P=Panel(w,w,2);P.add(disc(c,c,24),GG);a,b=getattr(m,'CHIP',(mix(p['main'],p['deep'],.25),mix(p['main'],p['deep'],.5)))
    for i in range(8): P.add(wedge(c,c,0,20,i*45,i*45+45),a if i%2 else b,0)
    P.add(ring(c,c,21.5,20.5),G0,1.2); render(P,o+f'chip_{n}.png',S=4,lights=[(22,20,18,.3)],ambient=.9,bloom=.2,seed=2,final=2)
    P=Panel(44,56,2.4);x,y=22,26; P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),GG)
    g=getattr(m,'PIP',(mix(p['light'],'#ffffff',.65),mix(p['light'],'#ffffff',.12),p['main'],mix(p['main'],p['deep'],.7)))
    for t,k in (([(x,5),(x-14,y),(x,y)],g[0]),([(x,5),(x+14,y),(x,y)],g[1]),([(x,47),(x-14,y),(x,y)],g[2]),([(x,47),(x+14,y),(x,y)],g[3])): P.add(Polygon(t),k,1.6)
    render(P,o+f'pip_{n}.png',S=4,lights=[(16,16,14,.4)],ambient=1,bloom=.2,seed=2,final=2)
def ctx(n):
    """scene + ring (no book) + object + medallions on the real sheet position"""
    import os
    if not os.path.exists(TMP+'ring.png'):
        import scene as S; S.book=lambda *a:None; S.OUT=TMP; S.sheet_ring(); os.rename(TMP+'sheet-ring.png',TMP+'ring.png')
    C=Image.new('RGBA',(1100,960),'#143a50'); sc=Image.open(TMP+f'scene_{n}.png').convert('RGBA').resize((760,760),Image.LANCZOS)
    M=Image.new('L',(1520,1520),0); from PIL import ImageDraw; ImageDraw.Draw(M).ellipse((0,0,1520,1520),fill=255); C.paste(sc,(170,60),M.resize((760,760)))
    q=Image.open(TMP+'ring.png'); C.alpha_composite(q)
    f=lambda k:next((z for z in (TMP+k,ART+k) if os.path.exists(z)),None)
    pr=dict(barbarian=214,bard=34,cleric=2,druid=2)[n]
    for a in (214,180,146,-33,2,34):
        z=f(('prime' if a==pr else 'round')+f'_{n}.png')
        if z: im=Image.open(z); im=im.resize((im.width//2,)*2,Image.LANCZOS); im=im if a!=pr else im.resize((256,256)); im=im if a==pr else im.resize((184,184)); X,Y=pol(550,440,392,a); C.alpha_composite(im,(int(X-im.width/2),int(Y-im.height/2)))
    z=f(f'object_{n}.png')
    if z: C.alpha_composite(Image.open(z).resize((600,200),Image.LANCZOS),(250,696))
    C.convert('RGB').save(TMP+f'ctx_{n}.png'); C.convert('RGB').resize((500,436),Image.LANCZOS).save(TMP+f'ctx_{n}_s.png')
if __name__=='__main__':
    D='draft' in sys.argv; what=(sys.argv[2] if len(sys.argv)>2 and sys.argv[2]!='draft' else 'scene,object,window,bits').split(',')
    for n in sys.argv[1].split(','):
        m=importlib.import_module(n)
        for w in what:
            if w!='ctx': dict(scene=scene,object=obj,window=window,bits=bits)[w](m,n,D)
        if D or 'ctx' in what: ctx(n)
