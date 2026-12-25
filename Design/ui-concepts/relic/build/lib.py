"""Relic material renderer: height map -> normal -> shaded, one key light (upper left). All sizes are in 2x pixels."""
import numpy as np, cv2, math
from scipy import ndimage as ndi
rng=np.random.default_rng(7)
L=np.array([-0.50,-0.66,0.56]); L/=np.linalg.norm(L)
F=np.float32
def blur(a,s): return cv2.GaussianBlur(a.astype(F),(0,0),s) if s>0 else a
def noise(h,w,s,seed=0):
    """band-limited noise ~N(0,1), generated small then upscaled for wide scales"""
    r=np.random.default_rng(seed); k=max(1,int(s/3))
    a=r.standard_normal((h//k+8,w//k+8)).astype(F); a=blur(a,s/k); a/=a.std()
    return cv2.resize(a,(w+8*k,h+8*k),interpolation=cv2.INTER_CUBIC)[4*k:4*k+h,4*k:4*k+w] if k>1 else a[4:4+h,4:4+w]
def ss(a,b,x):
    t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def edt(m): return cv2.distanceTransform((m>0.5).astype(np.uint8),cv2.DIST_L2,cv2.DIST_MASK_PRECISE)
def normals(h):
    gx=cv2.Sobel(h.astype(F),cv2.CV_32F,1,0,ksize=3)/8; gy=cv2.Sobel(h.astype(F),cv2.CV_32F,0,1,ksize=3)/8
    n=1/np.sqrt(gx*gx+gy*gy+1); return -gx*n,-gy*n,n
def ramp(l,stops):
    xs=[s[0] for s in stops]; return np.stack([np.interp(l,xs,[s[1][c] for s in stops]) for c in range(3)],-1).astype(F)
def hx(s): s=s.lstrip('#'); return tuple(int(s[i:i+2],16) for i in (0,2,4))
GOLD=[(0,hx('0d0603')),(.16,hx('26150b')),(.34,hx('5a3a1b')),(.50,hx('9a692c')),(.66,hx('d0a252')),(.82,hx('f3d897')),(1,hx('fffbe6'))]
BRONZE=[(0,hx('080504')),(.18,hx('1f130b')),(.38,hx('4a3019')),(.58,hx('7b5630')),(.76,hx('a98050')),(.9,hx('d6b483')),(1,hx('f6e4bd'))]
IRON=[(0,hx('050607')),(.2,hx('14171a')),(.42,hx('2c3237')),(.62,hx('535c62')),(.8,hx('8b959a')),(1,hx('dfe6e6'))]
def metal(h,ramp_=GOLD,seed=1,wear=1.0,hammer=.35,ao=1.0,gain=1.0):
    H,W=h.shape
    hh=h+hammer*noise(H,W,9,seed)*1.2+0.05*noise(H,W,1.2,seed+1)
    nx,ny,nz=normals(hh)
    nl=np.clip(nx*L[0]+ny*L[1]+nz*L[2],0,1)
    rx,ry,rz=2*nz*nx,2*nz*ny,2*nz*nz-1
    rl=np.clip(rx*L[0]+ry*L[1]+rz*L[2],0,1)
    # fake environment: warm key softbox, dark horizon, dim cool bounce from lower right
    lum=.05+.44*nl**1.6+.72*rl**16+.24*rl**4
    lum+=.13*np.clip(-(rx*L[0]+ry*L[1]),0,1)**2
    lum-=.10*np.exp(-((rz-.35)/.16)**2)
    cav=np.clip((blur(h,5)-h)/3.2,-1,1); cav2=np.clip((blur(h,14)-h)/9,-1,1)
    lum*=1-ao*(.62*np.clip(cav,0,1)+.35*np.clip(cav2,0,1))
    lum+=wear*.16*np.clip(-cav,0,1)
    lum*=(1+.07*noise(H,W,26,seed+2)+.05*noise(H,W,3,seed+3))
    c=ramp(np.clip(lum*gain,0,1),ramp_)
    p=np.clip(cav*1.3,0,1)[...,None]*.35      # verdigris-dark patina sits in the recesses
    return c*(1-p)+np.array([16,22,18],F)*p
def dome(d,w,hgt): t=np.clip(d/w,0,1); return hgt*np.sqrt(np.clip(1-(1-t)**2,0,1))
def rod(dist,r): return np.sqrt(np.clip(r*r-dist*dist,0,None))
def puff(mask,k=1.0,it=0):
    """inflate a silhouette (screened Poisson) -> smooth pillowed relief"""
    m=(mask>.5).astype(F); H,W=m.shape; s=4
    sm=cv2.resize(m,(W//s,H//s),interpolation=cv2.INTER_AREA); u=np.zeros_like(sm); 
    K=np.array([[0,1,0],[1,0,1],[0,1,0]],F)/4
    for _ in range(700): u=(cv2.filter2D(u,-1,K)+.25)*(sm>.5)
    u=cv2.resize(np.sqrt(u),(W,H),interpolation=cv2.INTER_CUBIC)
    d=edt(m)
    return (np.minimum(u*k*s*.55,1e9)+dome(d,7,5))*m*1.0
SILVER=[(0,hx('07080b')),(.18,hx('1b1e25')),(.36,hx('4a505b')),(.55,hx('8a919b')),(.72,hx('bcc2c6')),(.87,hx('e8ebe8')),(1,hx('ffffff'))]
def carve(mask,cap,slope=.62,soft=1.2):
    """chip-carved relief: planes rise from every edge and meet in crisp ridges, flattened at cap"""
    d=edt(mask); d=blur(d,soft)
    return np.where(d<cap,d,cap+(d-cap)*.18)*slope*(mask>.5)
def rgba(c,a): return np.dstack([np.clip(c,0,255),np.clip(a,0,1)*255]).astype(np.uint8)
def over(dst,c,a):
    a=np.clip(a,0,1)[...,None]; dst[...]=dst*(1-a)+c*a; return dst
def aa(d,soft=1.0): return np.clip(d/soft+.5,0,1)
class Sprite:
    def __init__(s,h,w): s.c=np.zeros((h,w,3),F); s.a=np.zeros((h,w),F)
    def put(s,c,a):
        a=np.clip(a,0,1).astype(F); na=a+s.a*(1-a); q=np.where(na>1e-4,na,1)
        s.c=(c*a[...,None]+s.c*(s.a*(1-a))[...,None])/q[...,None]; s.a=na; return s
    def shadow(s,mask,dx=8,dy=12,sg=10,op=.7,col=(4,2,2)):
        m=np.roll(np.roll(mask.astype(F),dy,0),dx,1); m=blur(m,sg)*op
        return s.put(np.broadcast_to(np.array(col,F),s.c.shape),m)
    def light(s,c,a): # additive, only where opaque
        s.c=np.clip(s.c+np.array(c,F)*a[...,None],0,255); return s
    def save(s,path,scale=1):
        im=rgba(s.c,s.a)
        cv2.imwrite(path,cv2.cvtColor(im,cv2.COLOR_RGBA2BGRA),[cv2.IMWRITE_PNG_COMPRESSION,4])
def grid(h,w,cx=None,cy=None):
    y,x=np.mgrid[0:h,0:w].astype(F); return x-(w/2 if cx is None else cx),y-(h/2 if cy is None else cy)
def plait(t,v,A,r,n=3,groove=True):
    """height of an n-strand over/under plait. t phase, v offset across the band"""
    best=np.zeros_like(v)
    for k in range(n):
        p=t+2*math.pi*k/n; y=A*np.sin(p); z=np.sin(2*p)
        d=np.abs(v-y); hh=rod(d*.93,r)
        if groove: hh=hh-.38*r*np.exp(-(d/(r*.28))**2)*(hh>0)
        hh=np.where(hh>0,hh+z*r*.55+r*.6,0); best=np.maximum(best,hh)
    return best
def beads(h,pts,r,k=1.0):
    R=int(r)+2; 
    for x,y in pts:
        xi,yi=int(x),int(y); 
        if xi<R or yi<R or xi>=h.shape[1]-R or yi>=h.shape[0]-R: continue
        yy,xx=np.mgrid[-R:R+1,-R:R+1]; s=np.sqrt(np.clip(r*r-(xx-(x-xi))**2-(yy-(y-yi))**2,0,None))*k
        p=h[yi-R:yi+R+1,xi-R:xi+R+1]; np.maximum(p,s,out=p)
def resample(P,step):
    P=np.asarray(P,float); s=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))]; t=np.arange(0,s[-1],step)
    return np.c_[np.interp(t,s,P[:,0]),np.interp(t,s,P[:,1])]
def spiral(x,y,ang,r0,turns,hand=1,n=90):
    """a scroll that starts at x,y heading ang and curls in. returns polyline (ends at the eye)"""
    P=[(x,y)];tot=turns*2*math.pi; 
    ds=None
    a=ang
    for i in range(n):
        t=i/n; R=r0*(1-t)**1.0+r0*.16; da=tot/n; st=R*da; a+=hand*da; x+=math.cos(a)*st; y+=math.sin(a)*st; P.append((x,y))
    return P
def gem(R,col,seed=0,facets=True,H=None):
    """lit gemstone in an R-radius disc: returns rgb, alpha (canvas 2R+4)"""
    N=int(2*R+6); x,y=grid(N,N); r=np.hypot(x,y)/R; th=np.arctan2(y,x); col=np.array(col,F)
    base=np.clip(col,0,255)
    if facets:
        nf=8; k=np.floor((th/(2*math.pi)+.5)*nf); thc=(k+.5)/nf*2*math.pi-math.pi
        k2=np.floor((th/(2*math.pi)+.5)*nf+.5); thc2=k2/nf*2*math.pi-math.pi
        ra=np.hypot(x,y)*np.cos(th-thc)/R; rb=np.hypot(x,y)*np.cos(th-thc2)/R
        table=ra<.48; ring=(~table)&(rb<.80)
        fx=np.where(table,0,np.where(ring,np.cos(thc2)*.55,np.cos(thc)*.8)); fy=np.where(table,0,np.where(ring,np.sin(thc2)*.55,np.sin(thc)*.8))
        nz=np.sqrt(1-fx**2-fy**2); d=fx*L[0]+fy*L[1]+nz*L[2]
        tr=-(x*L[0]+y*L[1])/R                       # light gathers on the far side inside the stone
        lum=.20+.55*np.clip(d,0,1)**2+.45*np.clip(tr,0,1)*(1+ .5*np.cos(th*8))
        lum=np.where(table,.32+.55*np.clip(tr*1.1+.25,0,1),lum)
        lum=blur(lum,.8)
    else:
        nz=np.sqrt(np.clip(1-r*r,0,1)); tr=-(x*L[0]+y*L[1])/R
        lum=.14+.35*np.clip(x/R*L[0]+y/R*L[1]+nz*L[2],0,1)**2+.75*ss(-.2,.95,tr)*ss(1.02,.7,r)
    c=ramp(np.clip(lum,0,1),[(0,base*.08),(.35,base*.42),(.65,base),(.85,np.minimum(base*1.15+45,255)),(1,np.minimum(base*.4+170,255))])
    sx,sy=L[0]*.52*R,L[1]*.52*R
    sp=np.exp(-(((x-sx)*.8+(y-sy)*-.6)**2/(R*.20)**2+((x-sx)*.6+(y-sy)*.8)**2/(R*.09)**2))
    c=c+255*(.85*ss(.25,.8,sp))[...,None]
    c*=(1-.55*ss(.78,1,r))[...,None]
    return np.clip(c,0,255).astype(F),aa(R-np.hypot(x,y),1.5)
def leather(h,w,base,seed=3,grain=1.0):
    g=noise(h,w,1.9,seed); g2=noise(h,w,4,seed+1); 
    cell=np.abs(noise(h,w,3.4,seed+2)); crease=-.8*np.exp(-(cell/.2)**2)      # zero crossings read as skin creases
    return (.22*g+.34*g2+crease*.9)*grain
def leather_shade(ht,base,seed=3,pool=None):
    H,W=ht.shape; nx,ny,nz=normals(ht); nl=np.clip(nx*L[0]+ny*L[1]+nz*L[2],0,1)
    r=np.clip(2*nz*(nx*L[0]+ny*L[1]+nz*L[2])-L[2],0,1)
    lum=.30+1.15*(nl-.56)*1.6+.55; sp=r**10
    cav=np.clip((blur(ht,6)-ht)/3,0,1)
    c=np.array(base,F)*(lum*(1+.10*noise(H,W,60,seed+5)+.06*noise(H,W,14,seed+6))*(1-.55*cav))[...,None]
    c+=np.array([255,214,170],F)*(.085*sp)[...,None]
    return c
