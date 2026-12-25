from lib import *
from roundel import setstone,beadring,guilloche
from panels import wires,spiral,raster,resample,arc_pts,contour_param
O='../assets/'
AZ=hx('2f7fe8'); RUBY=hx('b3202a')
def niello(h,w,seed=2,base=(20,20,26)):
    n=noise(h,w,5,seed)*.5; nx,ny,nz=normals(n); nl=nx*L[0]+ny*L[1]+nz*L[2]
    return np.array(base,F)*(1+1.0*(nl-.56)*2+.10*noise(h,w,40,seed+1))[...,None]
def socket(path,R=128,col=None,bossR=0):
    """ability medallion. col=None -> niello well, else class enamel"""
    N=2*R+90; x,y=grid(N,N); r=np.hypot(x,y); th=np.arctan2(y,x); S=Sprite(N,N); pr=col is not None
    disc=aa(R-r,1.5); S.shadow(disc,9,14,12,.8); fw=30 if pr else 24
    h=dome(np.minimum(R-r,r-(R-13)),6.5,8)*((r<R)&(r>R-13)); h+=beadring(r,th,R-18,4.4)
    if pr: h+=beadring(r,th,R-26,3.2)
    h+=dome(np.minimum(R-fw+2-r,r-(R-fw-6)),4,5)*((r<R-fw+2)&(r>R-fw-6))
    S.put(metal(h,GOLD if pr else BRONZE,seed=41,gain=1.1 if pr else 1.02),disc); ri=R-fw-6
    if pr: e=guilloche(x,y,ri,np.array(col,F)*.62,petals=20)
    else: e=guilloche(x,y,ri,np.array((74,66,72),F),petals=20)*.55
    ao=1-.72*ss(ri-24,ri,r+(x*L[0]+y*L[1])/np.maximum(r,1)*9); S.put(e*ao[...,None],aa(ri-r,1.5))
    gl=ss(ri*.80,ri*.92,r)*ss(ri*.99,ri*.93,r)*np.clip((x*L[0]+y*L[1])/np.maximum(r,1),0,1)**4; S.light((190,205,225),gl*.32)   # glass edge
    for a in ([-90,0,90,180] if pr else [0,180]): setstone(S,N/2+math.cos(math.radians(a))*(R-8),N/2+math.sin(math.radians(a))*(R-8),8.5,col if pr else (120,96,60))
    if bossR: # score boss riveted over the lower rim
        cy=N/2+R-8; x2,y2=grid(N,N,N/2,cy); r2=np.hypot(x2,y2); t2=np.arctan2(y2,x2); m=aa(bossR-r2,1.5); S.shadow(m,4,7,6,.8)
        h=dome(np.minimum(bossR-r2,r2-(bossR-9)),4.5,6)*((r2<bossR)&(r2>bossR-9)); S.put(metal(h,GOLD if pr else BRONZE,seed=44,gain=1.1),m)
        q=bossR-9; S.put(niello(N,N,5,(24,20,22))*(1-.5*ss(q-9,q,r2-(-(x2*L[0]+y2*L[1]))/np.maximum(r2,1)*4))[...,None],aa(q-r2,1.5))
    S.save(path)
def orb(path,R=124):
    """hit points: garnet cabochon in a claw collet. fill level is an arc drawn in code around it"""
    N=2*R+80; x,y=grid(N,N); r=np.hypot(x,y); th=np.arctan2(y,x); S=Sprite(N,N); disc=aa(R-r,1.5); S.shadow(disc,9,14,12,.85)
    h=dome(np.minimum(R-r,r-(R-12)),6,8)*(r>R-12)*(r<R)+dome(np.minimum(R-26-r,r-(R-36)),5,7)*((r<R-26)&(r>R-36))
    S.put(metal(h,GOLD,seed=51,gain=1.1),disc); ch=(r<R-12)&(r>R-26); S.put(np.zeros((N,N,3),F)+np.array([16,8,8]),blur(ch.astype(F),.7))
    g,a=gem(R-36,(150,20,28),facets=False); G=np.zeros((N,N,3),F);A=np.zeros((N,N),F); o=N//2-g.shape[0]//2; G[o:o+g.shape[0],o:o+g.shape[0]]=g; A[o:o+g.shape[0],o:o+g.shape[0]]=a
    S.put(G*.92,A)
    S.save(path)
def shield(path,w=240,hh=240):
    N,Mh=w+80,hh+80; t=np.linspace(0,1,40); c=N/2; 
    R_=[(c,40),(c+w*.26,52),(c+w*.5,46)]; 
    from roundel import bez
    side=bez((c+w*.5,46),(c+w*.52,40+hh*.55),(c+w*.32,40+hh*.84),(c,40+hh)); P=np.r_[np.array([(c,40)]),bez((c,40),(c+w*.15,60),(c+w*.35,58),(c+w*.5,44)),side]
    m2=P[::-1].copy(); m2[:,0]=2*c-m2[:,0]; P=np.r_[P,m2]; M=raster(P,Mh,N); d,u,n=contour_param(P,Mh,N,0); d=np.where(M>.5,d,0); S=Sprite(Mh,N); S.shadow(M,9,14,12,.85)
    h=dome(np.minimum(d,12-d),6,8)*(d<12); per=n/round(n/9.2); uu=((u/per)%1-.5)*per; h+=np.sqrt(np.clip(4.3**2-uu*uu-(d-17)**2,0,None))*1.5; h+=dome(np.minimum(d-21,29-d),4,5)*((d>21)&(d<29))
    x,y=grid(Mh,N,c,40+hh*.42); f=(d>=29)
    st=np.minimum(d-29,40)*.42; c1=metal(st+0*x,IRON,seed=61,hammer=.4,gain=.9)*.62; S.put(c1,M)
    r=np.abs(x); S.put(metal(h,GOLD,seed=62,gain=1.1),aa(29-d,1.2)*M); S.c*=(1-.5*np.exp(-np.maximum(d-29,0)/7)*(d>29))[...,None]
    setstone(S,c,50,11,AZ); S.save(path)
def plate(path,w,h,cut=26,rim='gold',base=(22,20,25),pad=30,alpha=.93):
    """9-slice inset plate with scooped corners"""
    W,H_=w+2*pad,h+2*pad; q=lambda cx,cy,a0,a1: arc_pts(cx,cy,cut,cut,a0,a1,14)
    x0,y0,x1,y1=pad,pad,pad+w,pad+h; P=np.r_[q(x0,y0,90,0),q(x1,y0,180,90),q(x1,y1,270,180),q(x0,y1,360,270)]
    M=raster(P,H_,W); d,u,n=contour_param(P,H_,W,0); d=np.where(M>.5,d,0); S=Sprite(H_,W); S.shadow(M,5,8,7,.7)
    c=niello(H_,W,7,base); x,y=grid(H_,W); c*=(1.12-.5*ss(0,h/2,np.abs(y))*.6)[...,None]; S.put(c,M*alpha)
    S.c*=(1-.55*np.exp(-np.maximum(d-10,0)/12))[...,None]
    hh=dome(np.minimum(d,8-d),4,5.5)*(d<8)+dome(np.minimum(d-13,16-d),1.5,2)*((d>13)&(d<16)); a=(aa(8-d,1.2)+((d>13)&(d<16))*.75)*M
    S.put(metal(hh,GOLD if rim=='gold' else BRONZE,seed=71,hammer=.2,gain=1.05),a); S.save(path)
def button(path,w,h,col=None,pad=26):
    W,H_=w+2*pad,h+2*pad; k=h*.5; x0,y0,x1,y1=pad,pad,pad+w,pad+h; m=h/2
    P=np.array([(x0,y0+m),(x0+m*.62,y0),(x1-m*.62,y0),(x1,y0+m),(x1-m*.62,y1),(x0+m*.62,y1)]); M=raster(P,H_,W); d,u,n=contour_param(P,H_,W,0); d=np.where(M>.5,d,0)
    S=Sprite(H_,W); S.shadow(M,6,10,8,.8); x,y=grid(H_,W)
    if col: c=guilloche(x,y*1.0,w*.5,np.array(col,F)*.55,petals=36); c*=(1.0-.35*ss(0,m,y))[...,None]
    else: c=leather_shade(leather(H_,W,None,12,.6),(62,30,22),12)*(1.05-.4*ss(-m,m,y))[...,None]
    S.put(c,M); S.c*=(1-.6*np.exp(-np.maximum(d-12,0)/8))[...,None]
    hh=dome(np.minimum(d,11-d),5.5,7.5)*(d<11); per=n/round(n/7.6); uu=((u/per)%1-.5)*per; hh+=np.sqrt(np.clip(3.5**2-uu*uu-(d-15)**2,0,None))*1.4
    S.put(metal(hh,GOLD,seed=81,gain=1.08),aa(18.5-d,1.2)*M); S.save(path)
def iconsock(path,R=38,col=None):
    N=2*R+36; x,y=grid(N,N); r=np.hypot(x,y); th=np.arctan2(y,x); S=Sprite(N,N); disc=aa(R-r,1.4); S.shadow(disc,4,7,6,.75)
    h=dome(np.minimum(R-r,r-(R-9)),4.5,6)*((r<R)&(r>R-9)); S.put(metal(h,GOLD if col else BRONZE,seed=91,hammer=.1,gain=1.12),disc); ri=R-9
    c=guilloche(x,y,ri,np.array(col,F)*.5,petals=10) if col else niello(N,N,9,(26,23,28)); S.put(c*(1-.6*ss(ri-10,ri,r+(x*L[0]+y*L[1])/np.maximum(r,1)*4))[...,None],aa(ri-r,1.4)); S.save(path)
def pip(path,R,col,on=True,facets=False):
    N=int(R*4); S=Sprite(N,N)
    if on: setstone(S,N/2,N/2,R,col,facets=facets)
    else:
        x,y=grid(N,N); r=np.hypot(x,y); R1=R*1.12; m=aa(R1-r,1.3); h=dome(np.minimum(R1-r,r-R*.70),R*.2,R*.36)*((r<R1)&(r>R*.78)); S.shadow(m,1,2,2,.6)
        S.put(metal(h,BRONZE,seed=5,hammer=0,gain=1.25),m); S.put(np.zeros((N,N,3),F)+np.array([9,8,10]),aa(R*.72-r,1.2))
    S.save(path)
def hinge(path,w=92,h=150):
    N,M_=w+50,h+50; x,y=grid(M_,N); S=Sprite(M_,N); H=np.zeros((M_,N),F); A=np.zeros((M_,N),F)
    d=np.abs(x); seg=((y+h/2)/(h/5)); gap=np.minimum(seg%1,1-seg%1)*(h/5); body=(np.abs(y)<h/2); kr=15; k=body*(d<kr); H=np.maximum(H,rod(d,kr)*(np.clip(gap/3,0,1))*k); A=np.maximum(A,k*1.0)
    for sx in(-1,1):   # leaf plates with fleur ends
        X=x*sx; t=np.clip((X-10)/(w/2-10),0,1); half=h/2*.62*(1-.55*t)+4; q=(X>8)&(X<w/2)&(np.abs(y)<half); dd=np.minimum(np.minimum(half-np.abs(y),w/2-X),20)*q; H=np.where(k,H,np.maximum(H,dome(dd,6,5))); A=np.maximum(A,q*1.0)
    A=blur(A.astype(F),.8); S.shadow(A,6,10,8,.85); S.put(metal(H,BRONZE,seed=95,hammer=.4,gain=1.12),A)
    for sx in(-1,1):
        for sy in(-1,1): setstone(S,N/2+sx*28,M_/2+sy*20,4.5,(150,110,60))
    S.save(path)
def divider(path,w=760,col=AZ):
    h=60; S=Sprite(h,w); c=w/2; P=[]
    for s in(1,-1):
        P+= [np.c_[c+s*(np.asarray(q)[:,0]),np.asarray(q)[:,1]] for q in (spiral(20,h/2,math.radians(-48),13,1.3,1),spiral(20,h/2,math.radians(48),13,1.3,-1))]
    Hh,A=wires(h,w,P,r=2.4,bead=False); x,y=grid(h,w); t=np.clip((np.abs(x)-44)/(w/2-50),0,1); th=3.4*(1-t)**.8; m=(np.abs(x)>44)&(np.abs(x)<w/2-6)&(np.abs(y)<th); Hh=np.maximum(Hh,np.where(m,(th-np.abs(y))*1.3,0)); A=np.maximum(A,aa(th-np.abs(y),1.2)*(np.abs(x)>44)*(np.abs(x)<w/2-6))
    S.shadow(A,2,4,2,.8); S.put(metal(Hh,GOLD,seed=97,hammer=0,gain=1.2),A); setstone(S,c,h/2,9,col,facets=True); S.save(path)
def aureole(path,W=1720,H_=1100,Rm=390,spots=()):
    """cast openwork: cusped tracery around the roundel, collared arms out to the ability medallions, scrolls springing from each arm"""
    S=Sprite(H_,W); cx,cy=W/2,H_/2; x,y=grid(H_,W); r=np.hypot(x,y); th=np.arctan2(y,x); Hh=np.zeros((H_,W),F); A=np.zeros((H_,W),F)
    P=[]; n=72                                                      # monstrance rays: long / short / long, each a two-plane blade
    k=np.round(th/(2*math.pi)*n); da=(th-k/n*2*math.pi)*r; kk=np.mod(k,4).astype(int); ln=np.choose(kk,[56,24,40,24]); t=np.clip((r-(Rm-6))/(ln+6),0,1)
    wd=np.choose(kk,[14,9,12,9])*(1-t)**.7; in_=(r>Rm-8)&(r<Rm+ln); Hh=np.where(in_,np.clip(wd-np.abs(da),0,None)*1.0,0); A=np.where(in_,aa(wd-np.abs(da),1.2),0)
    for (sx,sy,sr) in spots:
        dx,dy=sx-cx,sy-cy; a=math.atan2(dy,dx); D=math.hypot(dx,dy); g0=Rm-4; g1=D-sr+10; g=g1-g0; t=x*math.cos(a)+y*math.sin(a); v=-x*math.sin(a)+y*math.cos(a)
        u=(t-g0)/g; wd=8+7*np.abs(2*u-1)**2; m=(u>0)&(u<1)&(np.abs(v)<wd); hh=np.where(m,np.minimum((wd-np.abs(v))*1.15,8),0); Hh=np.maximum(Hh,hh); A=np.maximum(A,aa(wd-np.abs(v),1.2)*((u>0)&(u<1)))
        for s in(1,-1):
            for f,ang,rad in((.30,1.0,24),(.72,2.1,20)):
                bx,by=cx+math.cos(a)*(g0+g*f),cy+math.sin(a)*(g0+g*f); P.append(spiral(bx,by,a+s*ang,rad*min(1.15,g/130),1.35,s if ang<1.5 else -s))
    W1,A1=wires(H_,W,P,r=5.6,bead=False); Hh=np.maximum(Hh,W1); A=np.maximum(A,A1)
    pr=[(cx+math.cos((i+.5)/36*2*math.pi)*(Rm+30),cy+math.sin((i+.5)/36*2*math.pi)*(Rm+30)) for i in range(36)]
    B=np.zeros((H_,W),F); beads(B,pr,5.5,1.2); Hh=np.maximum(Hh,B); A=np.maximum(A,aa(B-1.0,1.5)*(B>.2))
    S.shadow(A,7,12,6,.85); S.put(metal(Hh,GOLD,seed=99,hammer=.05,gain=1.25),A)
    for (sx,sy,sr) in spots:
        a=math.atan2(sy-cy,sx-cx); D=math.hypot(sx-cx,sy-cy); q=(Rm-4+D-sr+10)/2; setstone(S,cx+math.cos(a)*q,cy+math.sin(a)*q,10,RUBY,facets=True)
    S.save(path)
def glow(path,col,N=700,p=2.2,core=0):
    x,y=grid(N,N); r=np.clip(np.hypot(x,y)/(N/2),0,1); a=(1-r)**p; c=np.array(col,F)[None,None]*(1-core*a[...,None])+255*core*a[...,None]; im=rgba(np.broadcast_to(c,(N,N,3)),a+0*x)
    # dither the 8-bit alpha so big soft glows do not band
    aa_=a*255+rng.random((N,N))-.5; im[...,3]=np.clip(aa_,0,255); cv2.imwrite(path,cv2.cvtColor(im,cv2.COLOR_RGBA2BGRA))
def shade(path,cx=900,cy=300):
    """baked light falloff laid over the whole sheet: bright under the lamp at top centre-left, sinking to dark at the foot and outer edges"""
    W,H_=1920,1080; x,y=grid(H_,W,0,0); d=np.hypot((x-cx)/1020,(y-cy)/800); a=.56*ss(.30,1.18,d); im=np.zeros((H_,W,4),np.uint8); im[...,:3]=(8,4,5); im[...,3]=np.clip(a*255+rng.random((H_,W))-.5,0,255); cv2.imwrite(path,im)
if __name__=='__main__':
    shade(O+'shade.png'); shade(O+'shade_class.png',820,420); aureole(O+'rays.png',1720,1140,392,[]); plate(O+'steps.png',2508,104,28)
    socket(O+'skill_off.png',84); socket(O+'skill_on.png',100,AZ)
    socket(O+'socket.png',128,None,34); socket(O+'socket_wizard.png',146,AZ,38)
    orb(O+'hp.png'); shield(O+'ac.png'); hinge(O+'hinge.png')
    iconsock(O+'sock.png'); iconsock(O+'sock_wizard.png',38,AZ)
    pip(O+'pip_on.png',9,AZ); pip(O+'pip_off.png',9,None,False); pip(O+'slot_on.png',17,AZ)
    plate(O+'plate.png',400,200); plate(O+'bar.png',1500,116,30); button(O+'btn.png',330,84); button(O+'btn_go.png',420,100,AZ)
    divider(O+'divider.png'); glow(O+'glow_wizard.png',(60,140,255)); glow(O+'glow_warm.png',(255,190,110),p=2)
    aureole(O+'aureole.png',1720,1140,392,[(860+s*x,570+y,(148 if s==1 and y<0 else 130)) for s in(1,-1) for x,y in((660,-300),(690,40),(660,380))])
    glow(O+'dark.png',(6,4,6),p=1.3)
    x,y=grid(260,260); r=np.hypot(x,y); a=np.exp(-((r-100)/3.2)**2)+.55*np.exp(-((r-100)/13)**2); im=rgba(np.array(hx('8fc6ff'),F)*np.ones((260,260,1),F),a); cv2.imwrite(O+'halo.png',cv2.cvtColor(im,cv2.COLOR_RGBA2BGRA))
