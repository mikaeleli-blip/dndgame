"""Monk: a tiered mountain hall against an amber sun with rings of calm; stairs descend its terraces to a still lake."""
from _martial import *
PALETTE=dict(deep='#7a3208',main='#cf6a17',light='#f09a3a',accent='#3f9a86',ink='#702d08')
SY=-104
LIGHTS=[(380,380+SY,95,.30),(380,380+SY,290,.20),(380,650,200,.22)]
def roof(P,x,y,w,h,ridge,c1,c2,n=3):
    """sweeping roof, eaves turned up; panes run down the slope"""
    H=w/2; r=ridge/2
    edge=lambda u:(x+H*u, y-abs(u)**5*h*.42+2*(1-u*u))
    top=lambda u:(x+r*u, y-h)
    def mid(u,v): # concave slope
        a,b=top(u),edge(u); k=v**.62; q=v**1.0; return (a[0]+(b[0]-a[0])*(v**1.7),a[1]+(b[1]-a[1])*k)
    for s,c in ((-1,c1),(1,c2)):
        for i in range(n):
            u0,u1=s*i/n,s*(i+1)/n; A=[mid(u0,v/8) for v in range(9)]; B=[mid(u1,v/8) for v in range(9)]; E=[edge(u0+(u1-u0)*j/6) for j in range(7)]
            P.add(Polygon(A+E+B[::-1]).buffer(0),mix(c,'#ffffff' if i%2 else '#0d3a3a',.10),2.4)
    lip=[edge(-1+j/20) for j in range(41)]; P.add(LineString(lip).buffer(2.6),BR1,2)
    P.add(box(x-r-3,y-h-4,x+r+3,y-h+2),BR1,2)
def hall(P,x,by,w,h,rw,rh,ridge,door=True,c=('#fff0c8','#e0b074')):
    P.add(box(x-w/2,by-h,x+w*.1,by),c[0]); P.add(box(x+w*.1,by-h,x+w/2,by),c[1]); n=max(2,int(w/26))
    for i in range(n+1): a=x-w/2+i*w/n; P.add(box(a-2.6,by-h,a+2.6,by),'#a8321f' if i<n*.6 else '#7d2219',1.8)
    if door: P.add(box(x-9,by-h*.78,x+9,by),'#ffd05e',2); P.add(box(x-.7,by-h*.78,x+.7,by),'#a8321f',0)
    roof(P,x,by-h+3,rw,rh,ridge,'#4fb39c','#1f6f6c')
def pine(P,x,by,s,flip=1):
    P.add(taper(path((x,by),((x+4*flip*s,by-14*s),(x-7*flip*s,by-26*s),(x+2*flip*s,by-52*s))),6*s,2.5*s),'#5b2c2a',1.8)
    for dx,dy,w in ((9,-24,30),(-9,-37,28),(3,-53,24)):
        c=x+dx*flip*s; y=by+dy*s; P.add(poly((c-w*.62*s,y+3*s),((c-w*.6*s,y-9*s),(c-w*.2*s,y-13*s),(c,y-13*s)),((c+w*.2*s,y-13*s),(c+w*.6*s,y-9*s),(c+w*.62*s,y+3*s)),((c+w*.2*s,y+7*s),(c-w*.2*s,y+7*s),(c-w*.62*s,y+3*s))),'#3f8a5a',2); P.add(poly((c-w*.4*s,y-3*s),((c-w*.3*s,y-10*s),(c,y-12*s),(c+w*.2*s,y-9*s)),((c,y-3*s),(c-w*.2*s,y-1*s),(c-w*.4*s,y-3*s))),'#7fbf6a',1.4)
def cloud(P,x,y,w,c1,c2):
    a=lambda k,dy:poly((x-w*k,y+dy),((x-w*k*.6,y-11+dy),(x-w*k*.2,y-13+dy),(x,y-8+dy)),((x+w*k*.3,y-14+dy),(x+w*k*.7,y-8+dy),(x+w*k,y+dy)),((x+w*k*.5,y+6+dy),(x-w*k*.5,y+6+dy),(x-w*k,y+dy)))
    P.add(a(1,0),c1,2.6); P.add(a(.62,12),c2,2.6)
def scene(P,cx,cy,R,clip):
    P=Loc(P,cx,cy,R/380,clip)
    def col(x,y,i,k):
        d=math.hypot(x,y-SY); c=ramp([(130,'#ffc653'),(210,'#f59a36'),(300,'#d8641f'),(400,'#a83e18'),(560,'#74260f')],d+max(0,-y-150)*.25-max(0,y)*.5); return mix(c,['#ffe19a','#7a2410','#ffb84a'][(k*5+i)%3],.12)
    sky(P,0,SY,[0,128,184,238,292,350,430,560,720,900],[12,24,24,32,32,32,32,32,32],col,off=5)
    # rings of calm
    for r,w,n,cs in ((184,11,24,('#fff0b8','#ffd77a')),(243,9,36,('#ffe19a','#f7b24a')),(300,8,36,('#ffcf6a','#e88f34'))):
        for i in range(n): P.add(wedge(0,SY,r,r+w,i*360/n,(i+1)*360/n),cs[i%2],2)
    P.add(disc(0,SY,134),BR2)
    for i in range(24): P.add(wedge(0,SY,122,131,i*15,i*15+15),BR1 if i%2 else BR3,2)
    for r0,r1,n in ((0,60,12),(60,120,24)):
        for i in range(n): P.add(wedge(0,SY,r0,r1,i*360/n,(i+1)*360/n),['#fff6d6','#ffeaae','#fff0c4','#ffe297'][(i+(r0>0))%4],2.4)
    for a in ((-285,216,140,205),(290,216,140,185),(-190,216,120,128),(195,216,120,140)): peak(P,*a,'#b5627a','#74365f','#ffe0b0')
    cloud(P,-250,92,92,'#fff0cc','#f9c98a'); cloud(P,256,66,88,'#fff0cc','#f9c98a')
    # crag in three terraces
    ro=['#8a4560','#6b3055','#a3566a','#5b2850']; r=random.Random(3)
    def tier(y0,y1,w0,w1,n):
        for s in(-1,1):
            for i in range(n):
                a,b=w0*i/n,w0*(i+1)/n; c,d=w1*(i+r.uniform(-.12,.12))/n if i else 0,w1*(i+1)/n
                q=(a+b)/2; m=(c+d)/2; f=lambda *p:P4(*[(s*x,y) for x,y in p]); k=0 if s<0 else 1
                P.add(f((a,y0),(b,y0),(m,y1),(c,y1)),ro[(i+k)%4]); P.add(f((b,y0),(d,y1),(m,y1)),ro[(i+k+1)%4] if s>0 else '#c07a78')
    def parapet(y,w,n):
        for i in range(n): a=-w+2*w*i/n; P.add(box(a,y-3,a+2*w/n,y+13),['#f3d9a8','#dcb884','#e8c894'][i%3] if a<w*.2 else ['#c09a78','#a98268'][i%2],2.2)
        P.add(box(-w-5,y-8,w+5,y-2),CR,2)
    tier(180,250,262,322,5); tier(104,180,176,232,4); tier(30,104,104,160,3)
    parapet(180,262,18); parapet(104,176,12); parapet(30,106,8)
    pine(P,-232,174,1.2); pine(P,238,174,1.1,-1); hall(P,-178,172,54,30,88,24,34); hall(P,184,172,54,30,88,24,34)
    hall(P,-128,96,44,26,74,24,26); hall(P,130,96,44,26,74,24,26); pine(P,-86,98,.8); pine(P,86,98,.8,-1)
    # the great hall
    hall(P,0,23,138,44,226,40,120); hall(P,0,-56,96,30,164,34,84,False); hall(P,0,-114,58,26,112,52,8,False)
    for x in (-24,0,24): slit(P,x,-80,9,16)
    slit(P,0,-134,10,15)
    P.add(P4((-3,-184),(0,-226),(3,-184)),BR1,2); P.add(disc(0,-196,7),'#e2552a',2); P.add(disc(0,-210,4),BR1,1.6)
    # lake
    band(P,236,268,['#8fd6c0','#63bcae','#a9e0c4'],4,0,seed=1); band(P,264,306,['#4aa8a2','#3b958f','#63bcae'],5,1,seed=2); band(P,302,360,['#2a7f80','#328d8a'],5,2,seed=3); band(P,356,440,['#1f6a70','#246f74','#1b5f68'],5,3,seed=4); band(P,436,900,['#15505c','#194a58'],5,4,seed=5)
    for rx,w,c in ((250,7,'#cdeed0'),(330,7,'#8fd6c0'),(150,6,'#ffe9a8'),(420,8,'#63bcae')):
        e=af.scale(ring(0,0,rx,rx-w*2.2),1,.26).intersection(box(-900,-200,900,200)); P.add(af.translate(e,0,372),c,1.8)
    # stairs
    ys=[24+i*13.4 for i in range(20)]; wd=lambda y:15+(y-24)*.115
    P.add(P4((-wd(24)-7,24),(wd(24)+7,24),(wd(292)+13,292),(-wd(292)-13,292)),'#b05a3a')
    for i,y in enumerate(ys[:-1]): P.add(P4((-wd(y),y),(wd(y),y),(wd(ys[i+1]),ys[i+1]),(-wd(ys[i+1]),ys[i+1])),['#fff3cc','#e9c78e'][i%2],1.8)
    for s in (-1,1): # lanterns by the landing
        x=s*76; P.add(box(x-4,246,x+4,286),'#8a4560',2); P.add(P4((x-13,246),(x-10,224),(x+10,224),(x+13,246)),'#ffd05e',2.2); P.add(P4((x-20,226),(x,208),(x+20,226)),'#1f6f6c' if s>0 else '#4fb39c',2.2); P.add(box(x-14,284,x+14,292),'#c09a78',2)
WIN_OBJ=.62
def petals(P,x,y,L,W,sets):
    for a,k,c1,c2 in sets:
        g,h=leaf(x,y,L*k,W*k,a,0); P.add(g,c1); P.add(h,c2)
def object_(P,x,y,s):
    P=Loc(P,x,y,s)
    # pads and water
    for px,py,w,c1,c2 in ((-172,24,82,'#5fae78','#2f7a5e'),(172,24,82,'#4f9f70','#266a58'),(0,28,150,'#3f8a5a','#2a6f58')):
        e=af.translate(af.scale(disc(0,0,w),1,.23),px,py)
        for i in range(12): P.add(e.intersection(wedge(px,py,0,300,i*30,i*30+30)),c1 if i%2 else c2,2.2)
        P.add(e.difference(af.translate(af.scale(disc(0,0,w-6),1,.20),px,py)),'#a9d88a',2)
    # beads looped over the pads
    b=path((-262,14),((-236,58),(-120,52),(-60,36)),((0,22),(60,50),(130,46)),((200,42),(262,34),(256,0)),n=30); L=af.translate(LineString(b),0,-8); n=int(L.length/15.5)
    for i in range(n+1):
        q=L.interpolate(i*L.length/n); big=i%9==4; P.add(disc(q.x,q.y,10 if big else 7.2),['#e2552a','#a8321f'][i%2] if not big else BR1,2.2); P.add(disc(q.x-2,q.y-2.4,2.3),'#ffc9a0',0)
    petals(P,0,26,122,58,[(-171,1.1,'#c9406f','#96285a'),(-9,1.1,'#c9406f','#96285a'),(-152,1.08,'#e2628c','#b83c6c'),(-28,1.08,'#e2628c','#b83c6c'),(-132,1.06,'#f28bab','#cf5a86'),(-48,1.06,'#f28bab','#cf5a86')])
    petals(P,0,26,122,60,[(-111,1.05,'#ffb8cb','#e883a5'),(-69,1.05,'#ffb8cb','#e883a5'),(-90,1.06,'#fff0f3','#ffc6d5')])
    petals(P,0,30,64,38,[(-160,1.1,'#f28bab','#cf5a86'),(-20,1.1,'#f28bab','#cf5a86'),(-128,1,'#ffb8cb','#e883a5'),(-52,1,'#ffb8cb','#e883a5'),(-90,.95,'#ffe3ea','#f5a5bd')])
