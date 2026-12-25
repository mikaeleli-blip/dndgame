from glasslib import *
import sys
OUT='/home/claude/design/heroic/assets/'
GOLD,GOLD2,PALE,NIGHT='#f2bd4e','#b9782a','#fff0c4','#1a1f52'
SKY=[(0,'#22307f'),(.35,'#39399a'),(.6,'#6b4aa8'),(.78,'#c0639a'),(.92,'#f2995e'),(1,'#ffd07a')]

def book(P,x,y,s):
    f=lambda g:af.translate(af.scale(g,s,s,origin=(0,0)),x,y)
    for m in (1,-1):
        k=lambda g:f(af.scale(g,m,1,origin=(0,0)))
        P.add(k(poly((0,34),((40,14),(120,10),(212,30)),(222,-34),((130,-52),(50,-44),(0,-22)))),'#1d6f80')
        P.add(k(poly((0,22),((40,2),(120,-2),(204,16)),(210,-40),((130,-58),(50,-50),(0,-28)))),'#e7c98a')
        P.add(k(poly((0,12),((40,-10),(120,-14),(200,4)),(206,-46),((130,-66),(50,-60),(0,-34)))),PALE)
        yb=lambda u:-34*(1-u/200)-(1-abs(u/100-1)**2)*26*.9+ -2
        if m==1:
            for i in range(5):
                x0=62 if i<3 else 22; P.add(k(taper([(u,yb(u)+17+i*7.4) for u in np.linspace(x0,165-(i==4)*60,20)],1.9,1.9)),'#8a6a4a',0)
            P.add(k(Polygon([(u,yb(u)+13) for u in np.linspace(24,54,8)]+[(u,yb(u)+34) for u in np.linspace(54,24,8)])),'#c23a4a',1.6)
            P.add(k(star(39,yb(39)+24,9,3,4)),'#ffe08f',0)
        else:
            P.add(k(af.scale(ring(100,-28,25,23),1.25,.8,origin=(100,-28))),'#5b47b0',0); P.add(k(af.scale(ring(100,-28,15,13.6),1.25,.8,origin=(100,-28))),'#5b47b0',0)
            P.add(k(star(100,-28,19,5,8)),'#d08a2a',0)
            for u in (30,42): P.add(k(star(u,yb(u)+24,6,2,4)),'#5b47b0',0)
    P.add(f(box(-5,-36,5,34)),GOLD)

def spire(P,x,by,w,h,rh,c1,c2,roof1,roof2,win=1):
    t=w*.36
    P.add(Polygon([(x-w/2,by),(x-t,by-h),(x,by-h),(x,by)]),c1); P.add(Polygon([(x+w/2,by),(x+t,by-h),(x,by-h),(x,by)]),c2)
    top=by-h
    L=poly((x,top-rh),((x-w*.10,top-rh*.55),(x-w*.62,top-rh*.42),(x-w*.62,top-rh*.12)),((x-w*.62,top-rh*.04),(x-w*.5,top+2),(x-t,top+4)),(x,top+4))
    P.add(L,roof1); P.add(mirror(L,x),roof2)
    P.add(Polygon([(x-1.6,top-rh+4),(x,top-rh-w*.7),(x+1.6,top-rh+4)]),GOLD,1.5)
    n=max(1,int(h/(w*1.7))) if win else 0
    for i in range(n):
        yy=top+w*.55+i*w*1.55; ww=w*.13
        if yy+w*.8>by: break
        P.add(poly((x,yy),((x+ww*1.6,yy+w*.3),(x+ww,yy+w*.5),(x+ww,yy+w*.8)),(x-ww,yy+w*.8),((x-ww,yy+w*.5),(x-ww*1.6,yy+w*.3),(x,yy))),'#ffd772',2)

def mountains(P,xs,by,clip,c1,c2,snow):
    for x,w,h in xs:
        P.add(Polygon([(x-w,by),(x-w*.12,by-h),(x+w*.18,by)]),c1,clip=clip); P.add(Polygon([(x+w*.18,by),(x-w*.12,by-h),(x+w,by)]),c2,clip=clip)
        P.add(Polygon([(x-w*.12,by-h),(x-w*.40,by-h*.70),(x-w*.2,by-h*.76),(x-w*.04,by-h*.62),(x+w*.06,by-h*.78),(x+w*.2,by-h*.72)]),snow,clip=clip)

def world(P,cx,hy,W,clip,s=1.,spread=1.):
    """sea, facetted mountains and elven spires with the waterline at hy"""
    mountains(P,[(cx-W*.62,W*.24,95*s),(cx+W*.62,W*.24,105*s),(cx-W*.40,W*.2,140*s),(cx+W*.42,W*.2,125*s)],hy,clip,'#7a63b8','#3d3a8c','#ffe3b8')
    for i in range(7):
        y0=hy+i*18*s; pts=[(cx-W+j*W/20,y0+math.sin(j*.9+i*1.7)*4*s) for j in range(41)]
        P.add(Polygon(pts+[(cx+W,y0+22*s),(cx-W,y0+22*s)]),['#6fd0cf','#3fa9b4','#2b8a9c','#1f7288','#1a5d77','#174c66','#123f58'][i],clip=clip)
        for k in range(3):
            g=cx+(k-1)*W*.28+(i%2)*W*.12; 
            if i<4: P.add(poly((g-26*s,y0+11*s),((g-8*s,y0+4*s),(g+8*s,y0+4*s),(g+26*s,y0+11*s)),((g+8*s,y0+14*s),(g-8*s,y0+14*s),(g-26*s,y0+11*s))),'#ffdf97' if k==1 else '#8fdcd6',2,clip=clip)
    # island
    P.add(poly((cx-150*s*spread,hy+16*s),((cx-90*s*spread,hy-34*s),(cx-50*s,hy-40*s),(cx,hy-42*s)),((cx+50*s,hy-40*s),(cx+90*s*spread,hy-34*s),(cx+150*s*spread,hy+16*s))),'#24544f',clip=clip)
    P.add(poly((cx-150*s*spread,hy+16*s),((cx-60*s,hy-2*s),(cx+60*s,hy-2*s),(cx+150*s*spread,hy+16*s)),((cx+60*s,hy+30*s),(cx-60*s,hy+30*s),(cx-150*s*spread,hy+16*s))),'#3a7a63',clip=clip)
    B=hy-14*s
    for dx,w,h,r in [(-88,24,44,58),(88,24,52,62),(-52,30,96,82),(54,30,82,78),(0,44,168,124)]:
        spire(P,cx+dx*s*spread,B+(6*s if abs(dx)>60 else 0),w*s,h*s,r*s,'#4b4aa6','#23235f','#8fd8d2','#2f8798')

def polar_sky(P,cx,cy,radii,ndiv,colf,clip=None,off=0):
    for i,(a,b) in enumerate(zip(radii,radii[1:])):
        n=ndiv[i]
        for k in range(n):
            a0=off+360/n*(k+(.5 if i%2 else 0)); g=wedge(cx,cy,a,b,a0,a0+360/n)
            x,y=g.centroid.x,g.centroid.y; P.add(g,colf(x,y,i,k),clip=clip)

def moonstar(P,x,y,r):
    # long rays
    for i in range(16):
        L=r*(2.05 if i%2==0 else 1.62); a=i*22.5
        P.add(Polygon([pol(x,y,r*.9,a-4.6),pol(x,y,L,a),pol(x,y,r*.9,a+4.6)]),'#ffd982' if i%2==0 else '#f1a765')
    P.add(disc(x,y,r*1.06),GOLD)
    P.add(disc(x,y,r*.95),'#27307f')
    # crescent, facetted
    cr=disc(x,y,r*.95).difference(disc(x+r*.34,y-r*.10,r*.74))
    for i in range(9):
        a=20+i*36; P.add(cr.intersection(wedge(x,y,0,r*1.2,a,a+36)),mix('#fffbe6','#fbe0a4',(i%3)/3))
    P.star2(x+r*.34,y-r*.10,r*.60,r*.17,8,'#fff8dc','#f7c65a',lead=2.4)
    P.star2(x+r*.34,y-r*.10,r*.30,r*.12,4,'#8fe3e6','#3aa5bd',rot=-45,lead=2)
    P.add(disc(x+r*.34,y-r*.10,r*.08),'#fffdf0')

def astro_ring(P,cx,cy,R,r,n=48):
    """graduated brass limb"""
    P.add(ring(cx,cy,R,r),GOLD2)
    k=(R-r)
    for i in range(n):
        a=360/n*i; P.add(wedge(cx,cy,r+k*.30,R-k*.18,a+.35,a+360/n-.35),[GOLD,'#d99a3c'][i%2] if i%4 else '#2c3f9c',2)
    P.add(ring(cx,cy,r+k*.26,r),'#ffd98a',2)

def wreath(P,cx,cy,R,side,a0,a1,gaps,seed,c=('#7fd6c4','#2a8d86','#d6f0c0','#5fae88'),n=21,L=92):
    """high elf race motif: a birch bough that climbs the ring"""
    rnd=random.Random(seed); pts=[]
    N=80
    for i in range(N+1):
        t=i/N; a=a0+(a1-a0)*t; rr=R+9*math.sin(t*9)+(1-t)**6*120*0
        pts.append(pol(cx,cy,rr,a))
    if side<0: pts=[(2*cx-x,y) for x,y in pts]
    B=taper(pts,17,3)
    for i in range(2,n):
        t=i/n; k=int(t*N); x,y=pts[k]; x2,y2=pts[min(N,k+2)]; an=math.degrees(math.atan2(y2-y,x2-x))
        for sg in (1,-1):
            if any(abs((a0+(a1-a0)*t)-g)<w for g,w in gaps) and sg*side<0: pass
            ln=L*(1.05-.45*t)*rnd.uniform(.85,1.12); aa=an+sg*(38+rnd.uniform(-9,10))
            h1,h2=leaf(x,y,ln,ln*.42,aa,bend=.16*sg)
            pal=c if rnd.random()<.8 else ('#ffe3a0','#d99a3c')*2
            P.add(h1,pal[0] if i%2 else pal[2]); P.add(h2,pal[1] if i%2 else pal[3])
    P.add(B,'#f3ead0')
    for i in range(3,N-8,4):
        x,y=pts[i]; w=9*(1-i/N)+2; P.add(af.rotate(box(x-w*.45,y-1.1,x+w*.45,y+1.1),rnd.uniform(-20,20)),'#4a3b3f',0)

def sheet_bg():
    w,h=1920,1080; cx,cy,R=960,404,372
    P=Panel(w,h,4.2)
    def outer(x,y,i,k):
        t=min(1,math.hypot(x-cx,y-cy)/900); base=ramp([(0,'#2d6f95'),(.45,'#1d4f73'),(1,'#12324a')],t); return mix(base,['#2f3f8e','#1f7f93','#26356f'][(k*7+i*3)%3],.38)
    polar_sky(P,cx,cy,[R-4,452,560,700,880,1130],[32,32,24,24,16],outer)
    disk=disc(cx,cy,R)
    def inner(x,y,i,k):
        t=(y-(cy-R))/(2*R)*1.42; return mix(ramp(SKY,t),'#ffffff' if (k*5+i)%7==0 else '#1b2272',.16 if (k+i)%2 else .05)
    mx,my=cx,cy-78
    polar_sky(P,mx,my,[0,150,205,262,325,400,520],[16,32,32,32,32,32],inner,clip=disk)
    moonstar(P,mx,my,150)
    # eccentric zodiac ring + alidade
    er=ring(cx,cy-20,298,280).intersection(disk)
    for i in range(36): P.add(er.intersection(wedge(cx,cy-20,0,400,i*10,i*10+10)),GOLD if i%2 else '#3f86b5',3,clip=disk)
    for a,s_ in ((-158,17),(-22,14),(-118,10),(-62,12)): 
        x,y=pol(cx,cy-20,289,a); P.add(disc(x,y,s_*1.5),'#1f2a78'); P.star2(x,y,s_*1.4,s_*.55,4,'#fff3cc','#f0b54a',lead=1.6)
    world(P,cx,cy+218,R,disk,1.12)
    P.add(ring(cx,cy,R+2,R-6),GOLD2)
    # below the ring: dark sea of the map
    sea=box(0,836,w,h)
    for i in range(6):
        y0=826+i*44; pts=[(j*48-48,y0+math.sin(j*.55+i*1.3)*9) for j in range(44)]
        band=Polygon(pts+[(w+90,y0+72),(-48,y0+72)])
        for k in range(-1,10):
            xx=k*232-((i%2)*116); cut=Polygon([(xx,y0-20),(xx+232,y0-20),(xx+232+40,y0+90),(xx+40,y0+90)])
            P.add(band.intersection(cut),mix(['#1c5a72','#184d66','#143f57','#11354a','#0f2c40','#0d2536'][i],'#24407c' if (k+i)%3==0 else '#0e2a3c',.28))
    render(P,OUT+'sheet-scene.png',S=2,lights=[(mx,my,105,.62),(mx,my,320,.22),(cx,cy+200,180,.42),(cx,960,800,-.3)],ambient=.80,bloom=.62,seed=4)

def sheet_ring():
    w,h=1100,960; cx,cy,R=550,440,372  # offset -410,-36 on the sheet
    P=Panel(w,h,3.6)
    wreath(P,cx,cy,R+38,1,66,-84,[],5); wreath(P,cx,cy,R+38,-1,66,-84,[],9)
    astro_ring(P,cx,cy,R+27,R-8,72)
    # apex: the elven leaf-star
    for a in (-90-52,-90+52,-90-27,-90+27,-90):
        h1,h2=leaf(cx,cy-R-6,70 if a!=-90 else 66,26,a,0); P.add(h1,'#ffe9b0'); P.add(h2,'#d3923a')
    P.add(disc(cx,cy-R-6,13),'#7fe0df')
    book(P,cx,cy+R-2,1.06)
    render(P,OUT+'sheet-ring.png',S=2,lights=[(cx,cy,900,.15),(cx,cy+R,160,.3)],ambient=.92,bloom=.16,seed=7,shadow=9)

def roundel(name,r,c0,c1,c2,rimc,seed,prime=False):
    w=2*r+(60 if prime else 36); c=w/2; P=Panel(w,w,2.6)
    if prime:
        for i in range(16):
            a=i*22.5; P.add(Polygon([pol(c,c,r-6,a-8),pol(c,c,r+(16 if i%2==0 else 8),a),pol(c,c,r-6,a+8)]),GOLD if i%2==0 else '#fff0c4')
    P.add(disc(c,c,r),rimc[0]); 
    n=24
    for i in range(n): P.add(wedge(c,c,r*.875,r*.965,i*360/n,(i+1)*360/n),rimc[1+i%2],1.6)
    for i in range(16): P.add(wedge(c,c,r*.66,r*.86,i*22.5,i*22.5+22.5),mix(c0,c1,.25+.5*(i%2)))
    P.add(disc(c,c,r*.70),c2)
    render(P,OUT+name,S=3,lights=[(c*.8,c*.7,r*.7,.3)],ambient=.9,bloom=.2,seed=seed,shadow=7,final=2)

def rose():
    """hit points as a ruby rose window: base + 7 lit petals are separate so the count can change"""
    w=252; c=w/2
    for nm,cols in (('rose',['#e8434b','#c42a42']),('rose-spent',['#4a2030','#3d1a2a'])):
        P=Panel(w,w,3.2)
        for i in range(14): 
            a=-90+i*360/14; P.add(Polygon([pol(c,c,104,a-9),pol(c,c,118,a),pol(c,c,104,a+9)]),GOLD if i%2 else GOLD2)
        P.add(disc(c,c,109),GOLD2); P.add(ring(c,c,106,101),'#ffe3a0',1.8)
        for i in range(7):
            a=-90+i*360/7; st=360/7
            P.add(wedge(c,c,0,99,a-st/2,a+st/2),'#2b0d22')
            pet=poly(pol(c,c,58,a),(pol(c,c,70,a-19),pol(c,c,102,a-22),pol(c,c,97,a)),(pol(c,c,102,a+22),pol(c,c,70,a+19),pol(c,c,58,a)))
            P.add(pet.intersection(wedge(c,c,0,120,a-60,a)),cols[0]); P.add(pet.intersection(wedge(c,c,0,120,a,a+60)),cols[1])
            P.add(disc(*pol(c,c,88,a+st/2),6),'#ffc874')
        P.add(disc(c,c,66),GOLD); P.add(disc(c,c,59),'#7d1230')
        render(P,OUT+nm+'.png',S=3,lights=[(90,80,80,.35)],ambient=.95,bloom=.3,seed=3,shadow=8,final=2)
def plaques():
    for nm,w,f1,f2,rm in [('plaque',116,'#143d50','#102f40','#b9782a'),('plaque-btn',164,'#2b3a8a','#102f40','#b9782a'),('plaque-on',116,'#f7cd6a','#e5a940','#fff0c4')]:
        P=Panel(w,42,2.2); H=lambda k:Polygon([(4+k*1.6,21),(16+k*.4,5+k),(w-16-k*.4,5+k),(w-4-k*1.6,21),(w-16-k*.4,37-k),(16+k*.4,37-k)])
        P.add(H(0),rm); P.add(H(3),f1,1.6)
        render(P,OUT+nm+'.png',S=4,ambient=1,bloom=.1,seed=2,shadow=0,final=2,jit=0,tex=.5)

def gem_shield():
    w,h=230,246; P=Panel(w,h,3.4); c=115
    H=poly((c,12),((140,28),(180,34),(212,28)),((220,110),(210,180),(c,230)),((20,180),(10,110),(18,28)),((50,34),(90,28),(c,12)))
    P.add(H.buffer(6),GOLD2); P.add(H,GOLD); I=H.buffer(-9)
    for i in range(16):
        a=i*22.5; P.add(I.intersection(wedge(c,112,0,260,a,a+22.5)),['#4fc0c9','#237f95','#36a0b0','#1a6480'][i%4])
    P.add(H.buffer(-32).buffer(4),'#11435a')
    render(P,OUT+'shield.png',S=3,lights=[(80,60,60,.4)],ambient=.92,bloom=.3,seed=3,shadow=8,final=2)
def chip():
    w=60; c=30; P=Panel(w,w,2); P.add(disc(c,c,24),GOLD); 
    for i in range(8): P.add(wedge(c,c,0,20,i*45,i*45+45),'#4a45b0' if i%2 else '#3a3596',0)
    P.add(ring(c,c,21.5,20.5),GOLD2,1.2)
    render(P,OUT+'chip.png',S=4,lights=[(22,20,18,.3)],ambient=.9,bloom=.2,seed=2,shadow=0,final=2)
def pips():
    for nm,a,b,c,d in [('pip-hp','#ff8d7f','#e8434b','#c42a42','#8f1737'),('pip-slot','#d9d3ff','#8f7bf0','#6a55d8','#4333a3')]:
        P=Panel(44,56,2.4); x,y=22,26
        o=Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]); P.add(o.buffer(1.5),GOLD)
        for q,k in (([(x,5),(x-14,y),(x,y)],a),([(x,5),(x+14,y),(x,y)],b),([(x,47),(x-14,y),(x,y)],c),([(x,47),(x+14,y),(x,y)],d)): P.add(Polygon(q),k,1.6)
        render(P,OUT+nm+'.png',S=4,lights=[(16,16,14,.4)],ambient=1,bloom=.2,seed=2,shadow=0,final=2)

def parchment(name,w,h,shape,line=None,seed=3,glow=True,ink='#3f3357',off=12,S=1,lines=()):
    """parchment cut to `shape`, with the map's coast glow around it and a double ink rule"""
    from shapely.geometry import mapping
    def ras(g,lw=None):
        P=Panel(w,h); P.add(g,'#fff'); s=P.svg('col') if lw is None else P.svg('col').replace('fill="#fff"',f'fill="none" stroke="#fff" stroke-width="{lw}"')
        return np.asarray(raster(s,w,h,S*2,'#000').convert('L').resize((w*S,h*S),Image.LANCZOS)).astype(np.float32)/255
    m=ras(shape); rs=np.random.RandomState(seed); H,W=m.shape
    t=1+.014*noise(H,W,120,120,rs)+.006*noise(H,W,26,30,rs)+.014*noise(H,W,5,5,rs)+.012*noise(H,W,1.5,1.5,rs)
    d=nd.distance_transform_edt(m>.5).astype(np.float32); e=np.exp(-d/14)*.16+np.exp(-d/90)*.05
    base=np.array([241,228,192],np.float32)/255
    c=base*(t*(1-e))[...,None]*np.array([1,1-.03,1-.10])**(e*4)[...,None]
    k=np.maximum(ras(shape.buffer(-off,join_style=2),2.6),ras(shape.buffer(-off-6,join_style=2),1)*.8)[...,None]
    c=c*(1-k*.72)+rgb(ink)/255*k*.72
    if lines:
        sv=''.join('<polyline fill="none" stroke="#fff" stroke-width="%s" points="%s"/>'%(lw,' '.join('%.1f,%.1f'%q for q in g.coords)) for g,lw in lines)
        ln=np.asarray(raster(f'<svg width="{w}" height="{h}" style="display:block">{sv}</svg>',w,h,S*2,'#000').convert('L').resize((w*S,h*S),Image.LANCZOS)).astype(np.float32)[...,None]/255*np.exp(-0*d)[...,None]
        c=c*(1-ln*.15)+rgb('#1f6f80')/255*ln*.15
    do=nd.distance_transform_edt(m<=.5).astype(np.float32)
    g=(np.exp(-do/7)*.8+np.exp(-do/16)*.3)*(m<=.5) if glow else np.zeros_like(m)
    dk=np.clip(np.exp(-do/2.2),0,1)
    gc=np.array([92,196,204])/255*(1-dk)[...,None]+np.array([10,34,44])/255*dk[...,None]
    a=np.clip(m+(1-m)*np.maximum(g,dk*.9*(m<.99)),0,1); img=c*m[...,None]+gc*(1-m)[...,None]
    Image.fromarray((np.clip(np.dstack([img,a]),0,1)*255).astype(np.uint8),'RGBA').save(OUT+name); print(name)

def wings():
    hor=disc(960,6790,6000)
    base=box(-60,-60,690,900).difference(disc(960,404,452)).difference(Point(960,6790).buffer(6000,quad_segs=2000))
    base=base.difference(Polygon([(600,-60),(700,-60),(700,60)]))
    rh=[]; cx,cy=960,404
    for i in range(48): rh.append((LineString([pol(cx,cy,452,i*7.5+3.75),pol(cx,cy,1500,i*7.5+3.75)]),1.6 if i%4==0 else .8))
    for r in (560,700,706,880): rh.append((LineString(arc(cx,cy,r,90,270,160)),1.0))
    parchment('wing-l.png',780,900,base,seed=3,lines=rh)
    fl=lambda g:af.translate(af.scale(g,-1,1,origin=(960,0)),-1140,0)
    parchment('wing-r.png',780,900,fl(base),seed=8,lines=[(fl(g),w) for g,w in rh])
def shade():
    y,x=np.mgrid[0:1080,0:1920].astype(np.float32); a=.70/(1+np.exp(-(y-845-((x-960)/960)**2*30)/26))
    im=np.zeros((1080,1920,4),np.uint8); im[...,:3]=(7,22,34); im[...,3]=a*255; Image.fromarray(im).save(OUT+'sheet-shade.png')
if __name__=='__main__':
    todo=sys.argv[1:] or ['sheet_bg','sheet_ring','rounds','rose','plaques','gem_shield','pips','chip','shade','wings']
    def rounds():
        roundel('round.png',74,'#2b3aa0','#5a3f9c','#171d4e',(GOLD2,GOLD,'#c98a35'),4)
        roundel('round-prime.png',98,'#6d49c9','#c0639a','#2a1f6b',(GOLD2,'#ffe3a0',GOLD),6,True)
    for f in todo: globals()[f]()
