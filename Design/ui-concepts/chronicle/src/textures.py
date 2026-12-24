"""Procedural base textures (numpy only). Output: ../tex/*.png|jpg"""
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as G, zoom, map_coordinates
import os
O=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','tex')
R=np.random.default_rng(7)
def fbm(h,w,base=256,oct=6,p=.5,stretch=(1,1)):
    a=np.zeros((h,w),np.float32);amp=1;t=0
    for i in range(oct):
        s=max(1.5,base/2**i);gh=int(h/s*stretch[0])+4;gw=int(w/s*stretch[1])+4
        n=R.standard_normal((gh,gw)).astype(np.float32)
        z=zoom(n,(h/(gh-3)+.02,w/(gw-3)+.02),order=3)[:h,:w];a+=z*amp;t+=amp;amp*=p
    a-=a.mean();return a/a.std()
def lerp(a,b,t):return a+(b-a)*t
def save(n,rgb,a=None,q=93):
    rgb=np.clip(rgb,0,255).astype(np.uint8)
    im=Image.fromarray(rgb if a is None else np.dstack([rgb,np.clip(a,0,255).astype(np.uint8)]))
    im.save(f'{O}/{n}',**({'quality':q} if n.endswith('jpg') else {}))
C=lambda s:np.array([int(s[i:i+2],16) for i in (0,2,4)],np.float32)

def vellum(w,h,name,rule=None,pad=40,radius=26):
    H,W=h+2*pad,w+2*pad
    big=fbm(H,W,620,4);mid=fbm(H,W,120,5);fine=fbm(H,W,6,2)
    base=C('ece2c8')[None,None]*np.ones((H,W,1),np.float32)
    # warm/cool blotches: hair side and flesh side
    base+=big[...,None]*np.array([2.6,3.0,4.4])+mid[...,None]*np.array([1.5,1.7,2.3])+fine[...,None]*1.3
    # cockling: low-frequency relief lit from upper left
    ht=fbm(H,W,430,3,.45);gy,gx=np.gradient(G(ht,24));base+=np.clip((gx+gy)*-900,-7,7)[...,None]
    # follicles, clustered
    m=np.zeros((H,W),np.float32);n=int(W*H/420);y=R.integers(0,H,n);x=R.integers(0,W,n)
    k=mid[y,x]+big[y,x]>.5;m[y[k],x[k]]=R.random(k.sum());base-=(G(m,.8)*62)[...,None]*np.array([.8,1,1.25])
    # veins
    v=np.abs(fbm(H,W,300,4,.55));v=np.exp(-(v/.022)**2)*np.clip(big-.2,0,1);base-=G(v,1.1)[...,None]*np.array([7,9,11])
    # edge of the skin
    yy,xx=np.mgrid[0:H,0:W].astype(np.float32)
    wob=fbm(H,W,260,5,.42)*2.3
    qx=np.abs(xx-W/2)-(w/2-radius);qy=np.abs(yy-H/2)-(h/2-radius)
    d=np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-radius+wob+3
    al=np.clip(.5-d,0,1)
    e=np.exp(d/34)*(d<0);base-=e[...,None]*np.array([20,27,38])
    lip=np.exp(-((d+2.2)/1.4)**2);base+=lip[...,None]*16
    if rule:
        x0,x1,y0,y1,st,verts=[*rule]
        jit=G(R.standard_normal((H,W)).astype(np.float32),(60,60));jit=jit/jit.std()
        ln=np.zeros((H,W),np.float32)
        for yl in np.arange(y0,y1+1,st):
            c=yl+pad+jit[int(min(H-1,yl+pad))]*.35;ln+=np.exp(-((yy-c[None])/.62)**2)*((xx>x0+pad)&(xx<x1+pad))
        for xl in verts: ln+=np.exp(-((xx-xl-pad)/.62)**2)*1.2
        ln=np.minimum(ln,1.2)*(.55+.45*np.clip(fbm(H,W,60,4)*.6+.5,0,1))
        base-=ln[...,None]*np.array([20,34,38])
        for yl in np.arange(y0,y1+1,st):   # prick marks, outer margin
            r=np.hypot(yy[:, -pad-20:]-yl-pad,xx[:, -pad-20:]-(W-pad-13));base[:, -pad-20:]-=(np.exp(-(r/1.5)**2)*95)[...,None]
    # baked drop shadow
    sh=np.zeros((H,W),np.float32);sh[al>.5]=1
    s1=np.roll(G(sh,13),(9,4),(0,1))*.62;s2=np.roll(G(sh,3),(3,1),(0,1))*.5
    sa=1-(1-s1)*(1-s2);A=al+(1-al)*sa
    rgb=(base*al[...,None]+C('04101a')*((1-al)*sa)[...,None])/np.maximum(A,1e-4)[...,None]
    save(name,rgb,A*255)

def gold(n=512):
    a=fbm(n,n,340,4);b=fbm(n,n,70,5,.6);c=fbm(n,n,5,2)
    t=np.clip(.52+a*.17+b*.09,0,1)[...,None]
    rgb=np.where(t<.5,lerp(C('8f6215'),C('d9a634'),t*2),lerp(C('d9a634'),C('ffeeb0'),(t-.5)*2))
    cr=np.abs(fbm(n,n,110,5,.6));cr=np.exp(-(cr/.016)**2);rgb-=(G(cr,.6)*42)[...,None]     # leaf creases
    ov=np.zeros((n,n));ov[:, ::256]=1;ov[128::256]=1;rgb+=(G(ov,1.1)*36)[...,None]             # overlapping leaf seams
    ab=np.clip(b*1.2-2.1,0,1);rgb=lerp(rgb,C('8c4a2a'),(ab*.55)[...,None])                    # bole showing through
    rgb=rgb+c[...,None]*3;rgb=np.concatenate([rgb,rgb[:,::-1]],1);save('gold.jpg',np.concatenate([rgb,rgb[::-1]],0))

def paint(name,lo,mid_,hi,n=384):
    a=fbm(n,n,240,5);b=fbm(n,n,26,4,.6);c=fbm(n,n,3,2);g=R.random((n,n))
    t=np.clip(.5+a*.13+b*.08,0,1)[...,None]
    rgb=np.where(t<.5,lerp(C(lo),C(mid_),t*2),lerp(C(mid_),C(hi),(t-.5)*2))+c[...,None]*2.2
    sp=(g>.9985).astype(np.float32);rgb+=(G(sp,.7)*60)[...,None]                                # unground crystals
    rgb=np.concatenate([rgb,rgb[:,::-1]],1);rgb=np.concatenate([rgb,rgb[::-1]],0)          # mirror = seamless tile
    save(name,rgb)

PIG=dict(barbarian=('5c1409','8e2414','b3452c'),bard=('6d2447','97406a','b8648a'),cleric=('6e460c','94650f','b88428'),
 druid=('16432e','28654a','4b8867'),fighter=('4e2a16','74452a','956546'),monk=('7c330c','a34d16','c26a2c'),
 paladin=('1f4d72','316d94','5a93b5'),ranger=('35470f','50661c','6f8234'),rogue=('1f1c22','37323c','564f5c'),
 sorcerer=('8a1734','b72c49','d1566c'),warlock=('311a48','4f2f6e','70508f'),wizard=('10265c','1f3f86','3f67ad'))

def seal(n=560):
    yy,xx=np.mgrid[0:n,0:n].astype(np.float32);c=n/2;dx,dy=xx-c,yy-c;r=np.hypot(dx,dy);th=np.arctan2(dy,dx)
    wob=7*np.sin(3*th+1)+6*np.sin(5*th+2.2)+4*np.sin(8*th+.5)+2*np.sin(13*th)
    Re=n*.425+wob;d=r-Re
    al=np.clip(.5-d,0,1)
    h=np.sqrt(np.clip(1-np.clip((d+34)/34,0,1)**2,0,1))*26              # pillowed lip
    ri=n*.335
    h-=22/(1+np.exp(np.clip((r-ri)/2.2,-40,40)))                                            # pressed matrix
    h+=5*np.exp(-((r-ri+15)/2.6)**2)+4*np.exp(-((r-n*.232)/2.4)**2)        # two rims
    k=36;tb=(th%(2*np.pi/k))-np.pi/k;h+=7*np.sqrt(np.clip(1-((r-n*.272)**2+(tb*n*.272)**2)/49,0,1)) # beads
    h=G(h,1.5)+fbm(n,n,60,4)*.55+fbm(n,n,9,2)*.10
    gy,gx=np.gradient(h);nz=1/np.sqrt(gx**2+gy**2+1);nx,ny=-gx*nz,-gy*nz
    L=np.array([-.5,-.62,.6]);L/=np.linalg.norm(L);dif=np.clip(nx*L[0]+ny*L[1]+nz*L[2],0,1)
    Hh=L+np.array([0,0,1]);Hh/=np.linalg.norm(Hh);sp=np.clip(nx*Hh[0]+ny*Hh[1]+nz*Hh[2],0,1)
    rgb=C('8f1512')*(.28+1.02*dif[...,None])+C('ffd0b4')*(sp**46*.62)[...,None]+C('ff5a3a')*((1-nz)**2*.10)[...,None]
    rgb*=(1-.18*(r<ri))[...,None]
    sh=np.roll(G((al>.5).astype(np.float32),11),(11,6),(0,1))*.62;A=al+(1-al)*sh
    save('seal.png',(rgb*al[...,None]+C('2a1408')*((1-al)*sh)[...,None])/np.maximum(A,1e-4)[...,None],A*255)

def sea():
    m=Image.open(os.path.join(O,'..','..','map.jpg')).convert('RGB')
    im=m.crop((640,60,1500,544)).resize((1920,1080),Image.LANCZOS)
    a=np.asarray(im).astype(np.float32);yy,xx=np.mgrid[0:1080,0:1920]
    vg=1-.55*np.clip(np.hypot((xx-960)/1150,(yy-540)/700),0,1)**2
    a=a*vg[...,None]*.74+fbm(1080,1920,4,2)[...,None]*1.6
    save('sea.jpg',a)
if __name__=='__main__':
    sea();gold()
    for k,v in PIG.items():paint(f'pig_{k}.jpg',*v)
    paint('pig_vermilion.jpg','7d150b','ab2716','cd4a2c');paint('pig_verdigris.jpg','15473f','2a6b5c','57958a');paint('pig_rose.jpg','8d3a4c','b95f6b','d8949a')
    seal()
    vellum(1812,1034,'vellum_sheet.png',rule=(616,1790,372,372+26*24,26,[]))
    vellum(850,972,'vellum_class.png')
    vellum(900,900,'vellum_disc_src.png')
