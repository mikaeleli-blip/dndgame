from lib import *
import sys,os
CLASSES={'barbarian':('battle-axe','c4301c'),'bard':('lyre','c23a86'),'cleric':('holy-grail','e8b428'),'druid':('oak-leaf','3f9a3a'),'fighter':('crossed-swords','a4561f'),
'monk':('lotus','1fa58e'),'paladin':('winged-sword','9fb4d6'),'ranger':('wolf-head','8a9a2c'),'rogue':('hood','67648a'),'sorcerer':('flame-spin','f05a1e'),'warlock':('warlock-eye','8a3fd0'),'wizard':('WIZ','2f7fe8')}
SILV={'cleric','sorcerer','rogue','fighter'}
def bez(p0,p1,p2,p3,n=24):
    t=np.linspace(0,1,n)[:,None]; p=[np.array(q,float) for q in(p0,p1,p2,p3)]
    return (1-t)**3*p[0]+3*(1-t)**2*t*p[1]+3*(1-t)*t*t*p[2]+t**3*p[3]
def wizard_mask(S=1000):
    """own drawing: open book under an eight-pointed star"""
    m=np.zeros((S,S),np.uint8)
    def poly(P,v=255): cv2.fillPoly(m,[np.round(np.asarray(P)*S/100*16).astype(np.int32)],v,cv2.LINE_AA,4)
    for s in (1,-1):
        X=lambda P: np.c_[50+s*(np.asarray(P)[:,0]),np.asarray(P)[:,1]]
        top=bez((1.6,66),(12,54),(28,54),(41,60)); bot=bez((41,85),(28,79),(12,79),(1.6,90)); poly(X(np.r_[top,bot]))
        # cover edge
        a=bez((44.5,63),(44.5,72),(44.5,80),(44.5,89.5)); b2=bez((44.5,89.5),(28,83),(12,83.5),(1.6,95)); c2=bez((1.6,98.5),(13,88),(30,88),(48,94)); poly(X(np.r_[a,b2,c2,[(48,63)]]))
    c=(50,29)
    P=[]
    for i in range(16):
        a=i*math.pi/8-math.pi/2; R=(29 if i%4==0 else 18) if i%2==0 else 6.6; P.append((c[0]+R*math.cos(a),c[1]+R*math.sin(a)))
    poly(P)
    for x,y,R in((19,38,6.5),(81,38,6.5),(27,14,4.4),(73,14,4.4)):
        poly([(x+(R if i%2==0 else R*.26)*math.cos(i*math.pi/4),y+(R if i%2==0 else R*.26)*math.sin(i*math.pi/4)) for i in range(8)])
    return m.astype(F)/255
def guilloche(x,y,R,col,seed=0,petals=24):
    """basse-taille enamel: engine-turned metal seen through translucent glass"""
    r=np.hypot(x,y)/R; th=np.arctan2(y,x); r=np.maximum(r,1e-3)
    # engine-turned rosette: two counter-wound families of fine ridges, amplitude tied to local pitch so it stays crisp
    p1=petals*(th+1.15*r); p2=petals*(th-1.15*r); pitch=np.maximum(r*R/petals,1.2)
    tri=lambda p: np.abs(((p/math.pi)%2)-1)
    h=np.maximum(tri(p1),tri(p2))*pitch*1.15
    nx,ny,nz=normals(h); nl=np.clip(nx*L[0]+ny*L[1]+nz*L[2],0,1)
    col=np.array(col,F); sweep=.5+.5*np.cos(2*(th-math.atan2(L[1],L[0])))
    lum=.09+.60*nl**1.6+.24*sweep*np.minimum(r*1.6,1); lum*=1-.55*ss(.5,1.0,r); lum+=.20*np.exp(-(r/.45)**2)
    c=ramp(np.clip(lum,0,1),[(0,col*.03),(.3,col*.30),(.55,col*.72),(.8,np.minimum(col*1.05+25,255)),(1,np.minimum(col*.5+150,255))])
    return c
def wizard_engrave(S=1000):
    m=np.zeros((S,S),np.uint8)
    for s in(1,-1):
        for i in range(4):
            y=63.5+i*5; u=bez((7,y+.9),(15,y-4.0),(27,y-4.2),(35.5,y-.9)); cv2.polylines(m,[np.round(np.c_[50+s*u[:,0],u[:,1]]*S/100*16).astype(np.int32)],False,255,max(1,int(S*.007)),cv2.LINE_AA,4)
    return m.astype(F)/255
def elf_mask(S=1000):
    m=np.zeros((S,S),np.uint8); cv2.circle(m,(470,520),430,255,-1,cv2.LINE_AA); cv2.circle(m,(620,430),375,0,-1,cv2.LINE_AA)
    P=[(660+(300 if i%2==0 else 70)*math.sin(i*math.pi/4),400-(300 if i%2==0 else 70)*math.cos(i*math.pi/4)*(1 if i%4==0 or i%2 else .8)) for i in range(8)]
    cv2.fillPoly(m,[np.array(P,np.int32)],255,cv2.LINE_AA); return m.astype(F)/255
def emblem_relief(name,size,k=1.0):
    m=wizard_mask() if name=='WIZ' else elf_mask() if name=='ELF' else cv2.imread(f'masks/{name}.png',cv2.IMREAD_UNCHANGED)[...,3].astype(F)/255
    ys,xs=np.where(m>.5); m=m[ys.min():ys.max()+1,xs.min():xs.max()+1]; s=size/max(m.shape)
    m=cv2.resize(m,None,fx=s,fy=s,interpolation=cv2.INTER_AREA if s<1 else cv2.INTER_CUBIC); 
    return m
def hero(cls,path,R=390,emb=True,scale=1.0):
    """large class roundel. canvas 2R+100"""
    ic,col=CLASSES[cls]; col=np.array(hx(col),F); N=2*R+110; x,y=grid(N,N); r=np.hypot(x,y); th=np.arctan2(y,x); S=Sprite(N,N)
    k=R/390
    lobes=12; # outer edge gently cusped
    edge=R
    disc=aa(edge-r,1.5); S.shadow(disc,12,20,18,.75)
    b0,b1=R-26*k,R-92*k             # plait band
    h=dome(np.minimum(edge-r,r-(edge-9*k)),4.5*k,6*k)*(r>edge-9*k)*(r<edge)+dome(np.minimum(edge-9*k-r,r-b0),8.5*k,11*k)*((r>b0)&(r<edge-9*k))
    h+=beadring(r,th,b0-5*k,4.6*k)
    mid=(b0+b1)/2-4*k; A=17*k; n=int(18); band=(r<b0-9*k)&(r>b1)
    hb=plait(th*n,(r-mid),A,8.2*k)*band
    h=np.maximum(h,hb)
    h+=beadring(r,th,b1-2*k,4.6*k)
    i0=b1-7*k; h+=dome(np.minimum(i0-r,r-(i0-26*k)),13*k,11*k)*((r<i0)&(r>i0-26*k))
    # engraved ticks on the inner bezel (72 = degrees of a dial)
    tk=(np.abs(((th/(2*math.pi)*72)%1)-.5)<.09)&(r<i0-6*k)&(r>i0-20*k); h=h-3*k*blur(tk.astype(F),1)
    c=metal(h,GOLD,seed=11,gain=1.14); S.put(c,disc)
    # dark niello ground under the plait
    g=band&(hb<=.5); S.put(np.array([14,9,8],F)*np.ones((N,N,1),F),blur(g.astype(F),.8)*.80)
    ri=i0-26*k; e=guilloche(x,y,ri,col,petals=30)
    ao=1-.75*ss(ri-26*k,ri,r+np.where(True,(x*L[0]+y*L[1])/np.maximum(r,1)*10*k,0))
    S.put(e*ao[...,None],aa(ri-r,1.5))
    if emb:
        m=emblem_relief(ic,ri*1.40); mm=np.zeros((N,N),F); hh,ww=m.shape; oy,ox=(N-hh)//2,(N-ww)//2; mm[oy:oy+hh,ox:ox+ww]=m
        S.shadow(mm*(r<ri),int(9*k)+1,int(14*k)+1,8*k+1,.8,(2,3,8))
        ph=carve(mm,17*k,.8); c=metal(ph,SILVER if cls in SILV else GOLD,seed=21,hammer=.06,gain=1.32,ao=.5); S.put(c,mm*(r<ri))
    # four cardinal + four small cabochons set over the plait
    for i in range(8):
        a=i*math.pi/4+math.pi/8*0; big=i%2==0; Rg=(21 if big else 12)*k; setstone(S,N/2+math.cos(a)*mid,N/2+math.sin(a)*mid,Rg,col if big else np.array(hx('b3202a'),F),k)
    S.save(path); return S
def emblem(cls,path,size=520,pad=40):
    ic,col=CLASSES[cls]; m=emblem_relief(ic,size); ys,xs=np.where(m>.5); far=np.hypot(ys-m.shape[0]/2,xs-m.shape[1]/2).max()
    if far>285: m=emblem_relief(ic,size*285/far)      # keep every silhouette inside the enamel
    h,w=m.shape; mm=np.zeros((h+2*pad,w+2*pad),F); mm[pad:pad+h,pad:pad+w]=m; S=Sprite(*mm.shape)
    S.shadow(mm,10,15,9,.8,(2,3,8)); rel=carve(mm,17,.8)
    if ic=='WIZ':
        ms=wizard_mask(); ys,xs=np.where(ms>.5); en=wizard_engrave()[ys.min():ys.max()+1,xs.min():xs.max()+1]; e2=np.zeros_like(mm); e2[pad:pad+h,pad:pad+w]=cv2.resize(en,(w,h),interpolation=cv2.INTER_AREA); rel=rel-3.2*e2
    S.put(metal(rel,SILVER if cls in SILV else GOLD,seed=21,hammer=.04,gain=1.72,ao=.45),mm)
    N=max(S.a.shape); N=max(N,600); T=Sprite(N,N); oy,ox=(N-S.a.shape[0])//2,(N-S.a.shape[1])//2; T.c[oy:oy+S.a.shape[0],ox:ox+S.a.shape[1]]=S.c; T.a[oy:oy+S.a.shape[0],ox:ox+S.a.shape[1]]=S.a; T.save(path)
def beadring(r,th,R0,rb):
    n=max(8,int(2*math.pi*R0/(rb*2.05))); u=((th/(2*math.pi)*n)%1-.5)*2*math.pi*R0/n; return np.sqrt(np.clip(rb*rb-u*u-(r-R0)**2,0,None))*1.5
def setstone(S,cx,cy,Rg,col,k=1.0,facets=False,claws=True):
    """collet + stone + granulated collar dropped on sprite S"""
    Rg=float(Rg); P=int(Rg*1.75)+6; cx,cy=int(cx),int(cy); H,W=S.a.shape
    x,y=grid(2*P,2*P); r=np.hypot(x,y); th=np.arctan2(y,x); R1=Rg*1.34
    h=dome(np.minimum(R1-r,r-Rg*.98),Rg*.17,Rg*.24)*((r<R1)&(r>Rg*.98)); 
    h=h+beadring(r,th,R1+Rg*.10,max(2.2,Rg*.11))*1.0
    T=Sprite(2*P,2*P); m=((r<R1+Rg*.22)).astype(F); T.shadow(m,int(Rg*.18)+1,int(Rg*.28)+1,Rg*.22+1,.7); 
    T.put(metal(h,GOLD,seed=5,hammer=.1),aa(R1+Rg*.2-r,1.2)); T.put(np.zeros((2*P,2*P,3),F)+8,aa(Rg*1.0-r,1.2))
    gc,ga=gem(Rg*.96,col,facets=facets); g=gc.shape[0]; o=P-g//2; C=np.zeros((2*P,2*P,3),F);Am=np.zeros((2*P,2*P),F); C[o:o+g,o:o+g]=gc;Am[o:o+g,o:o+g]=ga; T.put(C,Am)
    y0,y1,x0,x1=max(cy-P,0),min(cy+P,H),max(cx-P,0),min(cx+P,W); sl=(slice(y0,y1),slice(x0,x1)); tl=(slice(y0-cy+P,y1-cy+P),slice(x0-cx+P,x1-cx+P))
    a=T.a[tl]; na=a+S.a[sl]*(1-a); q=np.where(na>1e-4,na,1)
    S.c[sl]=(T.c[tl]*a[...,None]+S.c[sl]*(S.a[sl]*(1-a))[...,None])/q[...,None]; S.a[sl]=na
def seal(cls,path,R=130):
    """small class medallion: lighter construction than hero (one moulding, one bead ring, enamel, emblem)"""
    ic,col=CLASSES[cls]; col=np.array(hx(col),F); N=2*R+50; x,y=grid(N,N); r=np.hypot(x,y); th=np.arctan2(y,x); S=Sprite(N,N)
    edge=R; disc=aa(edge-r,1.5); S.shadow(disc,8,12,10,.8)
    h=dome(np.minimum(edge-r,r-(R-24)),12,12)*((r>R-24)&(r<edge)); h+=beadring(r,th,R-29,4.2); h+=dome(np.minimum(R-34-r,r-(R-42)),4,5)*((r<R-34)&(r>R-42))
    S.put(metal(h,GOLD,seed=13),disc); ri=R-42
    e=guilloche(x,y,ri,col*.60,petals=12); ao=1-.7*ss(ri-14,ri,r+(x*L[0]+y*L[1])/np.maximum(r,1)*6); S.put(e*ao[...,None],aa(ri-r,1.5))
    m=emblem_relief(ic,ri*1.52); mm=np.zeros((N,N),F); hh,ww=m.shape; oy,ox=(N-hh)//2,(N-ww)//2; mm[oy:oy+hh,ox:ox+ww]=m; mm*=r<ri
    S.shadow(mm,4,6,4,.85,(2,2,4)); S.put(metal(carve(mm,9,.8,.7),SILVER if cls in SILV else GOLD,seed=22,hammer=.03,gain=1.7,ao=.35),mm); S.save(path); return S
if __name__=='__main__':
    [(hero(c,f'../assets/hero_{c}.png',emb=False),emblem(c,f'../assets/emblem_{c}.png')) for c in CLASSES]
    CLASSES['elf']=('ELF','4f8fd0'); SILV.add('elf'); seal('elf','../assets/race_elf.png',96); del CLASSES['elf']
    for c in CLASSES: seal(c,f'../assets/seal_{c}.png')
    W=Image=None
    a=cv2.imread('../assets/hero_wizard.png',-1); cv=np.zeros((900,1900,3),F)+np.array([20,22,34]); 
    def pst(im,x,y):
        s=cv[y:y+im.shape[0],x:x+im.shape[1]]; al=im[...,3:]/255.; s[:]=s*(1-al)+im[...,:3]*al
    pst(a,0,0)
    for i,c in enumerate(CLASSES): pst(cv2.resize(cv2.imread(f'../assets/seal_{c}.png',-1),(240,240),interpolation=cv2.INTER_AREA),900+(i%4)*245,(i//4)*260+30)
    cv2.imwrite('/tmp/r.png',cv)
