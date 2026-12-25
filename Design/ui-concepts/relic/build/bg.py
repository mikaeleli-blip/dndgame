from lib import *
def bg(path,cx,cy,col,seed=5):
    W,H=1920,1080
    m=cv2.cvtColor(cv2.imread('../../map.jpg'),cv2.COLOR_BGR2RGB); m=cv2.resize(m[40:984,150:1830],(W,H),interpolation=cv2.INTER_AREA).astype(F)
    m=blur(m,3); lum=m.mean(-1,keepdims=True); m=lum+(m-lum)*.8
    x,y=grid(H,W,0,0); v=np.exp(-(((x-cx)/1050)**2+((y-cy)/640)**2)); c=m*(.24+.46*v)[...,None]*np.array([1.0,.86,.76])
    fog=np.clip(noise(H,W,150,seed)*.35+noise(H,W,60,seed+1)*.18+.5,0,1); r=np.hypot(x-cx,(y-cy)*1.1); g=np.exp(-(r/520)**2)
    c+=np.array(col,F)*(g*.38*fog)[...,None]+np.array([255,170,90],F)*(np.exp(-(((x-420)/700)**2+((y+80)/520)**2))*.16*fog)[...,None]
    r=np.random.default_rng(3)          # motes, soft and out of focus
    M=np.zeros((H,W),F)
    for _ in range(170):
        px,py,s=r.integers(0,W),r.integers(0,H),r.choice([1,1,2,3,5,8]); cv2.circle(M,(int(px),int(py)),int(s),float(r.uniform(.15,.7)/(s**.8)),-1,cv2.LINE_AA)
    M=blur(M,1.1); c+=np.array([255,205,140],F)*(M*.55)[...,None]
    vg=1-.55*ss(.6,1.2,np.hypot((x-W/2)/(W/2),(y-H/2)/(H/2))); c*=vg[...,None]; c+=rng.random((H,W,1))-.5
    cv2.imwrite(path,cv2.cvtColor(np.clip(c,0,255).astype(np.uint8),cv2.COLOR_RGB2BGR))
if __name__=='__main__':
    bg('../assets/bg_sheet.png',960,400,(50,120,230)); bg('../assets/bg_class.png',560,520,(50,120,230),9)
