"""Shared sheet pieces. python3 shared.py [name ...]"""
from base import *
T=os.path.abspath(ART+'../tmp_d')+'/'
def sheet_bg():
    w,h=1920,1080; cx,cy,R=960,404,372; P=Panel(w,h,4.2)
    def outer(x,y,i,k):
        t=min(1,math.hypot(x-cx,y-cy)/900); return mix(ramp([(0,'#2d6f95'),(.45,'#1d4f73'),(1,'#12324a')],t),['#2a4a86','#1f7f93','#233f6b'][(k*7+i*3)%3],.38)
    polar_sky(P,cx,cy,[0,120,250,R-4,452,560,700,880,1130],[8,16,32,32,32,24,24,16],lambda x,y,i,k:mix('#143a55',['#1d5570','#12304c'][(i+k)%2],.6) if i<3 else outer(x,y,i-3,k))
    for i in range(6):
        y0=826+i*44; pts=[(j*48-48,y0+math.sin(j*.55+i*1.3)*9) for j in range(44)]
        band=Polygon(pts+[(w+90,y0+72),(-48,y0+72)])
        for k in range(-1,10):
            xx=k*232-((i%2)*116); cut=Polygon([(xx,y0-20),(xx+232,y0-20),(xx+232+40,y0+90),(xx+40,y0+90)])
            P.add(band.intersection(cut),mix(['#1c5a72','#184d66','#143f57','#11354a','#0f2c40','#0d2536'][i],'#1c4a72' if (k+i)%3==0 else '#0e2a3c',.28))
    render(P,T+'bg.png',S=2,lights=[(cx,cy,320,.25),(cx,960,800,-.3)],ambient=.80,bloom=.5,seed=4,final=1.5)
    im=np.asarray(Image.open(T+'bg.png').convert('RGB')).astype(np.float32); H,W=im.shape[:2]
    y,x=np.mgrid[0:H,0:W].astype(np.float32)/1.5; a=(.70/(1+np.exp(-(y-845-((x-960)/960)**2*30)/26)))[...,None]
    Image.fromarray((im*(1-a)+np.array([7,22,34],np.float32)*a).astype(np.uint8)).save(ART+'sheet_bg.jpg',quality=93,subsampling=0)
def ring_():
    P=Panel(1100,960,3.6); cx,cy,R=CX,CY,372
    astro_ring(P,cx,cy,R+27,R-8,72)
    for a in (-90-52,-90+52,-90-27,-90+27,-90):
        h1,h2=leaf(cx,cy-R-6,70 if a!=-90 else 66,26,a,0); P.add(h1,'#ffe9b0'); P.add(h2,'#d3923a')
    P.add(disc(cx,cy-R-6,13),'#7fe0df')
    render(P,ART+'ring.png',S=3,lights=[(cx,cy,900,.15),(cx,cy+R,160,.3)],ambient=.92,bloom=.16,seed=7,shadow=9,final=2)
def wings():
    base=box(-60,-60,690,900).difference(disc(960,404,452)).difference(Point(960,6790).buffer(6000,quad_segs=2000)).difference(Polygon([(600,-60),(700,-60),(700,60)]))
    rh=[]; cx,cy=960,404
    for i in range(48): rh.append((LineString([pol(cx,cy,452,i*7.5+3.75),pol(cx,cy,1500,i*7.5+3.75)]),1.6 if i%4==0 else .8))
    for r in (560,700,706,880): rh.append((LineString(arc(cx,cy,r,90,270,160)),1.0))
    fl=lambda g:af.translate(af.scale(g,-1,1,origin=(960,0)),-1140,0)
    parch('wing_l.png',780,900,base,3,rh); parch('wing_r.png',780,900,fl(base),8,[(fl(g),w) for g,w in rh])
def parch(name,w,h,shape,seed,lines,S=2,off=12,ink='#3f3357'):
    """scene.parchment, resolution independent (that one is written for 1x)"""
    def sv(body): return np.asarray(raster(f'<svg width="{w}" height="{h}" style="display:block">{body}</svg>',w,h,S*2,'#000').convert('L').resize((w*S,h*S),Image.LANCZOS)).astype(np.float32)/255
    def d_(g): return ''.join('M'+'L'.join('%.2f %.2f'%p[:2] for p in r.coords)+'Z' for q in getattr(g,'geoms',[g]) for r in [q.exterior,*q.interiors])
    st=lambda g,lw:sv(f'<path d="{d_(g)}" fill="none" stroke="#fff" stroke-width="{lw}"/>')
    m=sv(f'<path d="{d_(shape)}" fill="#fff"/>'); rs=np.random.RandomState(seed); H,W=m.shape
    t=1+.014*noise(H,W,120*S,120*S,rs)+.006*noise(H,W,26*S,30*S,rs)+.014*noise(H,W,5*S,5*S,rs)+.012*noise(H,W,1.5*S,1.5*S,rs)
    d=nd.distance_transform_edt(m>.5).astype(np.float32)/S; e=np.exp(-d/14)*.16+np.exp(-d/90)*.05
    c=(np.array([241,228,192],np.float32)/255)*(t*(1-e))[...,None]*np.array([1,.97,.90],np.float32)**(e*4)[...,None]
    k=np.maximum(st(shape.buffer(-off,join_style=2),2.6),st(shape.buffer(-off-6,join_style=2),1)*.8)[...,None]
    c=c*(1-k*.72)+rgb(ink)/255*k*.72
    ln=sv(''.join('<polyline fill="none" stroke="#fff" stroke-width="%s" points="%s"/>'%(lw,' '.join('%.1f,%.1f'%q for q in g.coords)) for g,lw in lines))[...,None]
    c=c*(1-ln*.15)+rgb('#1f6f80')/255*ln*.15
    do=nd.distance_transform_edt(m<=.5).astype(np.float32)/S; g=(np.exp(-do/7)*.8+np.exp(-do/16)*.3)*(m<=.5); dk=np.clip(np.exp(-do/2.2),0,1)
    gc=np.array([92,196,204])/255*(1-dk)[...,None]+np.array([10,34,44])/255*dk[...,None]
    a=np.clip(m+(1-m)*np.maximum(g,dk*.9*(m<.99)),0,1); a0=np.maximum(a,1e-4)[...,None]
    img=(c*m[...,None]+gc*(1-m)[...,None])
    Image.fromarray((np.clip(np.dstack([img,a]),0,1)*255).astype(np.uint8),'RGBA').save(ART+name); print(name,W,H)
def rose():
    w=252; c=w/2
    def rim(P):
        for i in range(14):
            a=-90+i*360/14; P.add(Polygon([pol(c,c,104,a-9),pol(c,c,118,a),pol(c,c,104,a+9)]),GOLD if i%2 else GOLD2)
        P.add(disc(c,c,109),GOLD2); P.add(ring(c,c,106,101),'#ffe3a0',1.8)
    def hub(P): P.add(disc(c,c,66),GOLD); P.add(disc(c,c,59),'#7d1230')
    R=lambda P,n:render(P,ART+n,S=4,lights=[(90,80,80,.35)],ambient=.95,bloom=.3,seed=3,shadow=8,final=2)
    for nm,cols in (('rose',['#e8434b','#c42a42']),('rose_spent',['#4a2030','#3d1a2a'])):
        P=Panel(w,w,3.2); rim(P)
        for i in range(7):
            a=-90+i*360/7; st=360/7; P.add(wedge(c,c,0,99,a-st/2,a+st/2),'#2b0d22')
            pet=poly(pol(c,c,58,a),(pol(c,c,70,a-19),pol(c,c,102,a-22),pol(c,c,97,a)),(pol(c,c,102,a+22),pol(c,c,70,a+19),pol(c,c,58,a)))
            P.add(pet.intersection(wedge(c,c,0,120,a-60,a)),cols[0]); P.add(pet.intersection(wedge(c,c,0,120,a,a+60)),cols[1])
            P.add(disc(*pol(c,c,88,a+st/2),6),'#ffc874')
        hub(P); R(P,nm+'.png')
    # rose_ring: same rim and hub around a plain dark channel; the code draws an arc of radius 82.5, width 27 (69..96)
    P=Panel(w,w,3.2); rim(P); P.add(disc(c,c,99),'#2b0d22'); hub(P); R(P,'rose_ring.png')
    # rose_ring_glass: drawn OVER the arc; leads, bevel and glass grain as black/white alpha so a flat colour looks like glass
    P=Panel(w,w,3.2); n=28
    for i in range(n): P.add(wedge(c,c,69,96,-90+i*360/n,-90+(i+1)*360/n),'#c0c0c0',2.2)
    render(P,T+'rg.png',S=4,lights=[(90,80,80,.35)],ambient=.95,bloom=0,seed=5,jit=.16,final=2,tex=1.5)
    a=np.asarray(Image.open(T+'rg.png')).astype(np.float32)/255; L=a[...,:3].mean(-1); ref=.72
    dark=np.clip((ref-L)/ref,0,1); lite=np.clip((L-ref)/(1-ref),0,1)*.22
    o=np.zeros(a.shape,np.float32); o[...,:3]=(lite>dark)[...,None]; o[...,3]=np.maximum(dark,lite)*a[...,3]; o[...,:3]=np.where((lite>dark)[...,None],1,np.array([11,12,20])/255)
    Image.fromarray((o*255).astype(np.uint8),'RGBA').save(ART+'rose_ring_glass.png')
def flat_mid(fn,cut,fade=16):
    """make the columns between the two slices identical, so the middle can stretch without smearing"""
    a=np.asarray(Image.open(fn)).astype(np.float32); W=a.shape[1]; m=a[:,cut:W-cut].mean(1,keepdims=True); k=np.zeros(W,np.float32)
    x=np.arange(W); k=np.clip((np.minimum(x,W-1-x)-(cut-fade))/fade,0,1)[None,:,None]
    Image.fromarray((a*(1-k)+m*k+.5).clip(0,255).astype(np.uint8),'RGBA').save(fn)
def plaques():
    for nm,w,h,f1,rm,fc,cut in [('plaque',116,42,'#143d50',GOLD2,None,24),('plaque_btn',164,42,'#2b3a8a',GOLD2,None,24),('plaque_on',116,42,'#f7cd6a',PALE,None,24),
        ('plaque_next',196,56,'#f7cd6a',PALE,None,28),('skill',206,58,'#efe3c2','#8f7f63',None,32),('skill_on',206,58,'#3a35a0',GOLD,'#7a55c8',32)]:
        big=h>50; e=18 if big else 16
        P=Panel(w,h,2.4 if big else 2.2); H=lambda k:Polygon([(4+k*1.6,h/2),(e+k*.4,5+k),(w-e-k*.4,5+k),(w-4-k*1.6,h/2),(w-e-k*.4,h-5-k),(e+k*.4,h-5-k)])
        I=H(3.4 if big else 3); P.add(H(0),rm); P.add(I,f1,None if big else 1.6)
        if fc:
            for a in (0,w): b=abs(a-22); P.add(Polygon([(a,h/2),(b,0),(b,h)]).intersection(I),fc)
        render(P,ART+nm+'.png',S=4,ambient=1,bloom=.12,seed=2,final=2,jit=0,tex=.5); flat_mid(ART+nm+'.png',cut*2)
def shield():
    scene.OUT=ART; scene.gem_shield()
def pip():
    P=Panel(44,56,2.4); x,y=22,26; P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),'#8a7a5a')
    for q,k in zip(([(x,5),(x-14,y),(x,y)],[(x,5),(x+14,y),(x,y)],[(x,47),(x-14,y),(x,y)],[(x,47),(x+14,y),(x,y)]),['#4a4760','#3a3850','#2f2d43','#242236']): P.add(Polygon(q),k,1.6)
    render(P,ART+'pip_spent.png',S=4,lights=[(16,16,14,.3)],ambient=1,bloom=.2,seed=2,final=2)
if __name__=='__main__':
    for f in sys.argv[1:] or ['plaques','rose','shield','pip','ring_','wings','sheet_bg']: globals()[f]()
