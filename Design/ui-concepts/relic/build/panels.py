from lib import *
from roundel import setstone,beadring,seal
import sys
FW=54; PAD=60
def arc_pts(cx,cy,rx,ry,a0,a1,n=60):
    t=np.radians(np.linspace(a0,a1,n)); return np.c_[cx+rx*np.cos(t),cy+ry*np.sin(t)]
def poly_center(w,h,pad=PAD):
    x0,x1,y1=pad,w-pad,h-pad; sh=pad+196; f=96; st=56; crown=pad+10
    L_=[(x0,y1),(x0,sh),(x0+f,sh)]
    q=arc_pts(x0+f,sh-st,st,st,90,0,16)          # concave shoulder step
    a=arc_pts(w/2,sh-st,w/2-x0-f-st,sh-st-crown,180,270,90)
    half=np.r_[np.array(L_),q,a]; m=half[::-1].copy(); m[:,0]=w-m[:,0]; return np.r_[half,m]
def poly_wing(w,h,pad=PAD,flip=False):
    """hinge on the right when flip=False: tall outer edge, low at the hinge, like a triptych door"""
    x0,x1,y1=pad,w-pad,h-pad; sh=pad+124; f=62; st=46
    q=arc_pts(x1-f,sh-st,st,st,180,90,16); a=arc_pts(x0,sh-st,x1-f-st-x0,sh-st-pad,270,360,90)
    P=np.r_[np.array([(x0,y1)]),a,q,np.array([(x1,sh),(x1,y1)])]
    if flip: P=P[::-1].copy(); P[:,0]=w-P[:,0]
    return P
def raster(P,h,w):
    m=np.zeros((h,w),np.uint8); cv2.fillPoly(m,[np.round(P*16).astype(np.int32)],255,cv2.LINE_AA,4); return m.astype(F)/255
def contour_param(P,h,w,inset):
    """arclength of nearest point on the contour"""
    Q=resample(np.r_[P,P[:1]],1.0); m=np.ones((h,w),np.uint8); idx=np.zeros((h,w),np.int32)
    xi=np.clip(Q[:,0].round().astype(int),0,w-1); yi=np.clip(Q[:,1].round().astype(int),0,h-1); m[yi,xi]=0; idx[yi,xi]=np.arange(len(Q))
    _,(iy,ix)=ndi.distance_transform_edt(m,return_indices=True); k=idx[iy,ix]
    # refine to sub-pixel: project on the local tangent so ornament flows smoothly round curves
    T=np.roll(Q,-1,0)-np.roll(Q,1,0); T/=np.maximum(np.hypot(*T.T),1e-6)[:,None]; y,x=np.mgrid[0:h,0:w]
    dx,dy=x-Q[k,0],y-Q[k,1]; al=np.clip(dx*T[k,0]+dy*T[k,1],-3,3); u=k+al; d=np.sqrt(np.maximum(dx*dx+dy*dy-al*al,0))
    return d.astype(F),u.astype(F),len(Q)
def wires(h,w,paths,r=4.2,bead=True):
    """filigree: soldered wire scrolls, flattened rod + beaded crest, ball terminals"""
    ln=np.zeros((h,w),np.uint8)
    for P in paths: cv2.polylines(ln,[np.round(np.asarray(P)*16).astype(np.int32)],False,255,1,cv2.LINE_8,4)
    d=cv2.distanceTransform(255-ln,cv2.DIST_L2,cv2.DIST_MASK_PRECISE); H=rod(d,r)*1.2
    if bead:
        for P in paths: beads(H,resample(P,r*1.55),r*.92,1.55)
    for P in paths: beads(H,[P[-1]],r*2.1,1.1)
    return H,aa(r*1.0-d,1.2)
def scroll_corner(S=300,r=4.2):
    """corner spray symmetric about the diagonal; origin at top-left"""
    A=[]
    def add(P): P=np.asarray(P); A.append(P); A.append(P[:,::-1].copy())
    k=S/300
    add(spiral(14*k,14*k,math.radians(14),74*k,1.5,1)); add(spiral(120*k,30*k,math.radians(-4),50*k,1.5,1)); add(spiral(196*k,30*k,math.radians(20),30*k,1.4,-1)); add(spiral(196*k,30*k,math.radians(-14),30*k,1.35,1))
    A.append(np.array([(14*k,14*k),(150*k,150*k)])); 
    return A
def panel(P,h,w,path,base,lattice=False,seed=3,light=(.5,.25),corners=(),glow=None,edge_dark=.75,braid=False,tool=None):
    FW=70 if braid else 54
    M=raster(P,h,w); d,u,n=contour_param(P,h,w,0); d=np.where(M>.5,d,0); S=Sprite(h,w); S.shadow(M,10,18,14,.8)
    # leather
    ht=leather(h,w,base,seed,.75)
    x,y=grid(h,w,0,0)
    if lattice:
        a=74; p=(x-w/2)/a; q=(y-h*.36)/(a*1.55); s1=np.abs(((p+q)%1)-.5); s2=np.abs(((p-q)%1)-.5); ln=np.minimum(s1,s2)*a*1.05
        ht-=2.6*np.exp(-(ln/2.2)**2); ht-=1.1*np.exp(-((ln-7)/1.6)**2)
        cu=((p+q+.5)%1)-.5; cv=((p-q+.5)%1)-.5; ex=a*(cu+cv)/2; ey=a*1.55*(cu-cv)/2; rr=np.hypot(ex,ey); ph=np.cos(4*np.arctan2(ey,ex))
        ht-=2.6*aa(5.6+2.0*ph-rr,1.6); ht+=1.6*aa(1.8-rr,1.2)      # small quatrefoil punch in each lozenge
    gt=np.zeros((h,w),F)
    if tool is not None: dh,gt=tool(x,y); ht-=dh
    line=lambda c,s:np.exp(-((d-c)/s)**2)*(M>.5)
    ht-=3*line(FW+20,2.2)+2.4*line(FW+30,1.4)
    c=leather_shade(ht,base,seed)
    ux,uy=x/w,y/h; pool=np.exp(-(((ux-light[0])/.62)**2+((uy-light[1])/.60)**2)); c*=(.42+.86*pool)[...,None]
    c*=(1-edge_dark*np.exp(-np.maximum(d-FW,0)/42)*.8)[...,None]     # burnished edge + occlusion under the frame
    g=(line(FW+20,1.5)*.8+line(FW+30,.9)*.6)*(.5+.5*np.clip(noise(h,w,7,seed+9)*.5+.8,0,1)); over(c,np.array([190,138,70],F)*(.55+.6*pool)[...,None],np.maximum(g,gt)*.8)
    S.put(c,M)
    # frame mouldings
    fr=(d<FW)&(M>.5); H=np.zeros((h,w),F)
    H+=dome(np.minimum(d,17-d),8.5,11)*(d<17); per=n/round(n/10.4); uu=((u/per)%1-.5)*per; H+=np.sqrt(np.clip(4.9**2-uu*uu-(d-23)**2,0,None))*1.5
    e=FW-8; H+=4*((d>29)&(d<e))
    if braid:
        n2=round(n/118); bd=plait(u/n*n2*2*math.pi,d-(29+e)/2,9.2,5.6)*((d>29)&(d<e)); H=np.where((d>29)&(d<e),bd,H)
    else:
        per2=n/round(n/22); t=((u/per2)%1-.5)*2; zz=np.abs((d-37.5)-(6.0*(1-2*np.abs(t)))); H-=3.0*np.exp(-(zz/1.7)**2)*((d>29)&(d<e))
    H+=dome(np.minimum(d-e,FW-d),4,6)*((d>e)&(d<FW))
    lit=(.50+.62*np.exp(-(((ux-light[0])/.7)**2+((uy-light[1]*.4)/.75)**2)))
    fm=(aa(FW-d,1.2)*M)
    S.c*= (1-.55*blur(np.roll(fm,(8,5),(0,1)),7)*(M))[...,None]
    S.put(metal(H,GOLD,seed=seed+20,hammer=.22)*lit[...,None],fm)
    if braid:
        g=((d>29)&(d<e)&(H<=.5)).astype(F); over(S.c,np.array([14,8,6],F),blur(g,.8)*.8)
    for (cx,cy,fx,fy,sz) in corners:
        W_,Am=wires(sz+20,sz+20,scroll_corner(sz),r=4.4*sz/300+.9); 
        if fx<0: W_,Am=W_[:,::-1],Am[:,::-1]
        if fy<0: W_,Am=W_[::-1],Am[::-1]
        x0=cx if fx>0 else cx-sz-20; y0=cy if fy>0 else cy-sz-20
        T=np.zeros((h,w),F); A=np.zeros((h,w),F); T[y0:y0+sz+20,x0:x0+sz+20]=W_; A[y0:y0+sz+20,x0:x0+sz+20]=(W_>.4)
        A=blur(A,.6); S.shadow(A*(M),5,8,4,.75); S.put(metal(T,GOLD,seed=31,hammer=.05,gain=1.1)*np.clip(lit*1.05,0,1.15)[...,None],A)
    return S
if __name__=='__main__':
    which=sys.argv[1:] or ['center','wingl','wingr']
    W,Hh=2020,2200
    if 'center' in which:
        P=poly_center(W,Hh); i=PAD+70+36
        S=panel(P,Hh,W,None,(66,29,22),True,3,(.5,.24),corners=[],braid=True)
        for sx in(1,-1):
            for yy in (PAD+196+35,Hh-PAD-35): setstone(S,W/2+sx*(W/2-PAD-35),yy,27,hx('b3202a'))
        S.save('../assets/panel_center.png')
    ww,wh=960,2040
    for nme,fl in (('wingl',False),('wingr',True)):
        if nme not in which: continue
        P=poly_wing(ww,wh,PAD,fl); i=PAD+FW+34
        S=panel(P,wh,ww,None,(23,32,50),False,8,(.45 if fl else .75,.22),corners=[])
        for sx in(0,1):
            top=PAD+124 if (sx==1)!=fl else PAD
            for yy in(top+27,wh-PAD-27): setstone(S,PAD+27 if sx==0 else ww-PAD-27,yy,19,hx('2f7fe8'))
        S.save(f'../assets/panel_{nme}.png')
    if 'wheel' in which:
        R=905; N=2*(R+PAD); C=N/2; t=np.linspace(0,2*math.pi,720,endpoint=False); P=np.c_[C+R*np.cos(t),C+R*np.sin(t)]
        def tool(x,y):
            dx,dy=x-C,y-C; r=np.hypot(dx,dy); th=np.arctan2(dy,dx); q=((th/(2*math.pi)*12+.5)%1-.5)*2*math.pi*r/12   # q=0 on a seal axis
            e=2*math.pi*r/24-np.abs(q); ins=(r>470)&(r<800)
            dh=(3*np.exp(-(e/2.2)**2)+1.6*np.exp(-((e-9)/1.6)**2))*ins; dh+=3*np.exp(-((r-470)/2.4)**2)+3*np.exp(-((r-800)/2.4)**2)
            g=(np.exp(-(e/1.4)**2))*ins*.7+np.exp(-((r-470)/1.6)**2)*.8+np.exp(-((r-800)/1.6)**2)*.8
            ray=np.abs(((th/(2*math.pi)*96)%1)-.5)*2*math.pi*r/96; dh+=1.8*np.exp(-(ray/2)**2)*(r>380)*(r<466)
            return dh,g
        S=panel(P,N,N,None,(66,29,22),False,3,(.42,.30),braid=True,tool=tool)
        for k in range(12):
            a=(k+.5)*math.pi/6; setstone(S,C+math.cos(a)*(R-35),C+math.sin(a)*(R-35),20,hx('b3202a'))
        S.save('../assets/wheel.png')
    if 'tablet' in which:
        w_,h_=1960,1960; P=poly_wing(w_,h_,PAD,True)
        S=panel(P,h_,w_,None,(23,32,50),False,8,(.62,.22),corners=[])
        for yy in(PAD+27,h_-PAD-27): setstone(S,w_-PAD-27,yy,19,hx('2f7fe8'))
        S.save('../assets/panel_tablet.png')
