"""Ranger: a drawn bow whose arc frames the moon, deep in a forest; a path runs between the trunks to a far mountain."""
from _martial import *
PALETTE=dict(deep='#16423d',main='#2a7a63',light='#66b08a',accent='#e3c36b',ink='#16423d')
SY=-84
LIGHTS=[(380,380+SY,95,.16),(380,380+SY,270,.24),(380,570,130,.34)]
def trunk(P,x,by,ty,w,lean,c1,c2,c3,bough=(),far=False):
    m=1 if x<0 else -1
    L=path((x,by),((x+lean*.2,by-(by-ty)*.33),(x+lean*.9,by-(by-ty)*.66),(x+lean,ty)),n=16)
    def side(k0,k1,top=.70,flare=.55): # strip between fractions of the width
        a=[];b=[]
        for i,(p,q) in enumerate(L):
            t=i/16; ww=w*(1-(1-top)*t)*(1+flare*max(0,1-t*7)**2); a.append((p+ww*(k0-.5),q)); b.append((p+ww*(k1-.5),q))
        return a+b[::-1]
    for br,ln,an in bough:
        p=L[int(br*16)]; q=pol(*p,ln,an); g=taper(bez(p,(p[0]+(q[0]-p[0])*.4,p[1]+6),(p[0]+(q[0]-p[0])*.7,q[1]+14),q),w*.30,w*.09); P.add(g,c1)
    P.add(Polygon(side(0,1)).buffer(0),c2)
    if far:
        P.add(Polygon(side(0,.5)).buffer(0),c1 if m<0 else c3,2.4); P.add(Polygon(side(.5,1)).buffer(0),c3 if m<0 else c1,2.4); return
    for k0,k1,c in ((0,.36,c1 if m<0 else c3),(.36,.70,c2),(.70,1,c3 if m<0 else c1)):
        g=Polygon(side(k0,k1)).buffer(0); ys=[by+20]+[by-(by-ty)*(f+(.05 if k0 else 0)+(.06 if k0>.5 else 0)) for f in (.18,.40,.62,.84)]+[ty-20]
        for i,(a,b) in enumerate(zip(ys,ys[1:])): P.add(g.intersection(P4((x-400,a),(x+400,a+(80 if k0 else -60)),(x+400,b+(80 if k0 else -60)),(x-400,b))),mix(c,'#ffffff' if i%2 else '#06201d',.07),2.6)
def canopy(P,seed,n,ring_,L,cols,lead=2.8,ang=(-172,-8)):
    r=random.Random(seed)
    for i in range(n):
        a=ang[0]+(ang[1]-ang[0])*(i+r.uniform(-.3,.3))/(n-1); p=pol(0,0,ring_*r.uniform(.96,1.06),a); c=r.choice(cols)
        for d in (-34,2,36):
            g,h=leaf(*p,L*r.uniform(.8,1.1)*(1.12 if d==2 else .9),L*.46,a+180+d+r.uniform(-14,14),r.uniform(-.1,.1)); P.add(g,c[0],lead); P.add(h,c[1],lead)
def bow(P):
    h=path((0,-262),((62,-256),(96,-262),(150,-214)),((206,-160),(218,-92),(214,-34)),((211,-4),(226,20),(250,22)),n=20); N=len(h); half=[]
    A=np.array(h,float); T=np.gradient(A,axis=0); T/=np.linalg.norm(T,axis=1)[:,None]; Q=np.c_[-T[:,1],T[:,0]]; w=np.interp(np.arange(N),[0,12,30,N-8,N-1],[23,30,26,14,9])[:,None]/2
    out,mid,inn=A-Q*w,A,A+Q*w
    P.add(LineString([(232,22),(0,176),(-232,22)]).buffer(2.5),'#fffbe6',2.6)
    cuts=[0,14,26,38,50,N-1]
    for s in(1,-1):
        for i,(a,b) in enumerate(zip(cuts,cuts[1:])):
            f=lambda g:g if s==1 else mx(g)
            P.add(f(Polygon(np.r_[out[a:b+1],mid[a:b+1][::-1]]).buffer(0)),['#f0b45e','#e09a48'][i%2]); P.add(f(Polygon(np.r_[mid[a:b+1],inn[a:b+1][::-1]]).buffer(0)),['#a8602c','#8a4a22'][i%2])
        for k in (14,38,51):
            g=Polygon([tuple(out[k-1]-Q[k]*2.5),tuple(out[k+2]-Q[k]*2.5),tuple(inn[k+2]+Q[k]*2.5),tuple(inn[k-1]+Q[k]*2.5)]).buffer(0); P.add(f(g),'#fff0c4',2)
        P.add(f(disc(*A[-1],6.5)),BR1,2.2)
    for i in range(6): P.add(box(-27+i*9,-276,-18+i*9,-248),['#2f8a6c','#1d5a4c'][i%2],2)
    # arrow
    two(P,box(-5.5,-306,5.5,170),'#c9803f','#7d4526')
    for y in (-216,-120,-20): P.add(box(-7,y,7,y+7),BR1,1.8)
    P.add(P4((0,-362),(-19,-296),(0,-308)),'#ffffff'); P.add(P4((0,-362),(19,-296),(0,-308)),'#9fc4c4')
    for k in range(4):
        y=66+k*20; g=P4((5,y),(31,y+17),(31,y+37),(5,y+20)); P.add(g,['#e08a3a','#d8693a'][k%2],2.6); P.add(mx(g),['#ffcf7a','#f2a04e'][k%2],2.6)
    P.add(box(-8,146,8,154),BR1,2); P.add(P4((-7,164),(7,164),(6,180),(-6,180)),CR,2.2)
def scene(P,cx,cy,R,clip):
    P=Loc(P,cx,cy,R/380,clip)
    def col(x,y,i,k):
        d=math.hypot(x,y-SY); return mix(ramp([(120,'#a8dcae'),(190,'#5fb592'),(270,'#2f8a72'),(370,'#1b5e55'),(520,'#0f3b3a')],d+max(0,-y-200)*.2-max(0,y)*.55),['#d8efb0','#0f3b3a','#4aa59a'][(k*5+i)%3],.13)
    sky(P,0,SY,[0,134,176,222,274,336,410,520,680,900],32,col)
    for i in range(24): P.add(P4(pol(0,SY,136,i*15-2.4),pol(0,SY,206 if i%2 else 178,i*15),pol(0,SY,136,i*15+2.4)),'#f3eeb0',2.2)
    P.add(disc(0,SY,139),BR2)
    for i in range(36): P.add(wedge(0,SY,129,137,i*10,i*10+10),BR1 if i%2 else BR3,1.8)
    r=random.Random(5)
    for r0,r1,n in ((0,44,8),(44,88,16),(88,127,20)):
        for i in range(n): P.add(wedge(0,SY,r0,r1,(i+(r0>44)*.4)*360/n,(i+1+(r0>44)*.4)*360/n),r.choice(['#f7f4d0','#e6efc2','#f3e6ac','#d5e8bd']),2.4)
    for x,y,q in ((-52,-128,17),(38,-52,22),(60,-140,11),(-46,-34,12)): P.add(af.scale(disc(x,y,q),1.2,.85),'#b4d6a6',2)
    # far range and lake of mist
    for a in ((-150,190,130,112),(160,190,130,124)): peak(P,*a,'#5aa79a','#347f7b')
    peak(P,-4,192,150,176,'#7fc3b4','#3d8c8a','#fbfbe8')
    # receding wood
    for x,w,c in ((-150,15,0),(-196,20,1),(-238,26,0),(154,15,1),(200,20,0),(244,26,1)): trunk(P,x,206,-330,w,-x*.05,*[('#8fd0ac','#55a288','#2f7467'),('#7cc09c','#4c967f','#28665b')][c],(),True)
    for i in range(15): # far undergrowth
        x=-330+i*47; 
        if abs(x)<62: continue
        q=27+(i*7)%13; P.add(poly((x-q*1.5,216),((x-q*1.4,190-q*.4),(x-q*.4,176-q*.5),(x,184-q*.3)),((x+q*.6,172-q*.4),(x+q*1.5,192-q*.3),(x+q*1.5,216)),(x-q*1.5,216)),['#4a9a78','#3a8468','#5fae7e'][i%3])
    band(P,192,232,['#8fcf9a','#74bd8c','#a8dba4'],4,0,seed=1); band(P,228,272,['#4f9f6a','#3f8a5e','#66b272'],5,1,seed=2); band(P,268,322,['#2f7550','#276647','#3a835a'],6,2,seed=3); band(P,318,384,['#1f5a45','#1a4e3f'],6,3,seed=4); band(P,380,460,['#174639','#143d35'],6,4,seed=5); band(P,456,900,['#0f3330','#12392f'],6,5,seed=6)
    e=[(194,-9,7),(206,-2,20),(220,10,42),(238,4,48),(260,-26,34),(290,-62,16),(328,-76,22),(376,-60,60),(430,-40,110),(500,-50,150)]
    for i,((a,l,q),(b,l2,q2)) in enumerate(zip(e,e[1:])):
        n=1 if i<2 else 2
        for k in range(n): u=lambda L_,R_,t:L_+(R_-L_)*t/n; P.add(P4((u(l,q,k),a),(u(l,q,k+1),a),(u(l2,q2,k+1),b),(u(l2,q2,k),b)),mix(['#fff0c4','#ecd193','#f7e0a8'][(i+k)%3],'#174639',max(0,i-4)*.13))
    # near trunks and leaves frame the view
    trunk(P,-272,330,-420,50,26,'#9a6a42','#6b4630','#3f2f2a',[(.70,110,-28)]); trunk(P,282,330,-420,54,-28,'#9a6a42','#6b4630','#3f2f2a',[(.66,110,208)])
    canopy(P,3,17,396,80,[('#3f9a68','#1f6a50'),('#2f8a5e','#1a5a48')]); canopy(P,8,15,418,78,[('#a6d96a','#4f9a4a'),('#7fc466','#3a8a50'),('#d6dc72','#8aa83e')])
    bow(P)
    for m in(1,-1):
        for x,y,L,a in ((226,316,104,-150),(238,318,112,-108),(250,316,100,-70),(196,322,84,-166)): 
            g=[x*m,y,L,a if m==1 else 180-a]; fern(P,*g,'#9ad66a','#4f9a4a',n=8,bend=-.5*m)
        for x,y,L,a in ((168,470,110,-140),(200,474,120,-96)): fern(P,x*m,y,L,a if m==1 else 180-a,'#5fae66','#2f7a4e',n=8,bend=-.5*m)
WIN_OBJ=.62
def arrow_(P,x,y,a,L,c1,c2,m=1):
    f=lambda g:(lambda q:q if m==1 else mx(q))(place(g,x,y,a)); P.add(f(box(0,-3.6,L,3.6)),'#e8c88a',2.6)
    P.add(f(P4((L+30,0),(L-6,-13),(L+3,0))),'#ffffff',2.6); P.add(f(P4((L+30,0),(L-6,13),(L+3,0))),'#8fb9bd',2.6)
    for k in range(3): u=6+k*15; P.add(f(P4((u,-3.6),(u-12,-17),(u+4,-17),(u+15,-3.6))),c1[k%2],2.2); P.add(f(P4((u,3.6),(u-12,17),(u+4,17),(u+15,3.6))),c2[k%2],2.2)
def object_(P,x,y,s):
    P=Loc(P,x,y,s)
    for m in(1,-1):
        for X,Y,L,a,cc in ((60,26,215,-2,1),(74,14,150,-46,0)): fern(P,X*m,Y,L,a if m==1 else 180-a,*[('#9ad66a','#4f9a4a'),('#66b56a','#2f7f56')][cc],n=11,W=.30,bend=-.12*m,lead=2.4)
    arrow_(P,-236,30,-9,300,('#ffcf7a','#f2a04e'),('#e08a3a','#d8693a')); arrow_(P,-236,30,-9,300,('#ffcf7a','#f2a04e'),('#e08a3a','#d8693a'),-1)
    # quiver, mouth to the upper right
    Q=lambda g:place(g,0,-30,-17)
    for i,(yy,l,c) in enumerate(((-21,64,0),(-7,80,1),(8,70,0),(21,58,1))):
        P.add(Q(box(60,yy-2.6,60+l,yy+2.6)),'#e8c88a',2.2)
        for t in (0,1): P.add(Q(P4((78+l*.25,yy),(88+l*.25,yy-12+24*t),(74+l,yy-12+24*t),(66+l,yy))),[('#ffcf7a','#f2a04e'),('#e8694a','#c23a32')][c][t],2.2)
    P.add(Q(poly((-104,-24),((-116,-10),(-116,10),(-104,24)),(72,34),(72,0),(-112,0))),'#7d4526'); P.add(Q(poly((-104,-24),(72,-34),(72,2),(-113,2),((-114,-10),(-110,-18),(-104,-24)))),'#c98246')
    for a,b in ((-108,-84),(52,76),(-22,-8)): k=lambda u:24+10*(u+104)/176+3; P.add(Q(P4((a,-k(a)),(b,-k(b)),(b,0),(a,0))),BR3,2.4); P.add(Q(P4((a,k(a)),(b,k(b)),(b,0),(a,0))),'#d3923a',2.4)
    for u in (20,-52):
        for t in (90,-90,0,180): g,h=leaf(0,0,19 if t in(0,180) else 21,10,t,0); P.add(Q(af.translate(g,u,0)),'#a6d96a',1.8); P.add(Q(af.translate(h,u,0)),'#3f9a68',1.8)
        P.add(Q(disc(u,0,4.5)),BR1,1.8)
