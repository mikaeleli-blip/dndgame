"""Race motifs around the ring. python3 wreaths.py [--fast] race ...
Only these stretches per side show between the ability circles (0 = level, + = down): foot 46..64, low 14..22, high -20..-10, top -46..-66."""
from base import *
FOOT,LOW,HIGH,TOP=50,18,-15.5,-54
class Q(Panel):
    def __init__(s): s.lead=3.4; s.it=[]
def at(P,side,a,r,fn,rot=0,s=1.,*args,**kw):
    """run fn(q) in local coordinates (up = away from the ring; rot -90 = climbing along the ring) and set it on the ring"""
    q=Q(); fn(q,*args,**kw); x,y=pol(CX,CY,r,a)
    for g,c,l in q.it:
        g=af.translate(af.rotate(af.scale(g,s,s,origin=(0,0)),a+90+rot,origin=(0,0)),x,y)
        P.it.append((af.scale(g,-1,1,origin=(CX,0)) if side<0 else g,c,l))
def along(a0,a1,r,wob=0,k=9,n=90):
    return [pol(CX,CY,r+wob*math.sin(i/n*k),a0+(a1-a0)*i/n) for i in range(n+1)]
def sd(g,side): return af.scale(g,-1,1,origin=(CX,0)) if side<0 else g
def ribbed(P,pts,w0,w1,n,A,B,lead=None,side=1,power=1.,bulge=0):
    """tapering curved solid cut in n rings, light and dark half: horns, tusks, pipes, ribbons"""
    V=np.array(pts,float); T=np.gradient(V,axis=0); T/=np.linalg.norm(T,axis=1)[:,None]+1e-9; N=np.c_[-T[:,1],T[:,0]]
    u=np.linspace(0,1,len(V)); w=((w0+(w1-w0)*u**power)/2+bulge*np.sin(u*n*math.pi)**2)[:,None]
    e=np.linspace(0,len(V)-1,n+1).round().astype(int)
    for i,(a,b) in enumerate(zip(e,e[1:])):
        for f0,f1,c in ((-1,-.05,A),(-.05,1,B)):
            g=Polygon(np.r_[(V+N*w*f0)[a:b+1],(V+N*w*f1)[a:b+1][::-1]]).buffer(0); P.add(sd(g,side),c[i%len(c)],lead)
def curve(p0,*s): return path(p0,*s,n=30)
# ---- plants
def oakleaf(q,L=100,c=('#8fbf4a','#4f8a36'),lobes=4):
    r=[]; 
    for i in range(41):
        t=i/40; env=L*.30*math.sin(math.pi*min(1,t*.93+.05))**.65*(.62+.5*t); r.append((env*(.74+.36*abs(math.sin(t*lobes*math.pi+.25))),-t*L))
    P0=[(0,0)]+r+[(0,-L*1.02)]
    for m,c_ in ((-1,c[0]),(1,c[1])): q.add(Polygon([(x*m,y) for x,y in P0]).buffer(0),c_)
    q.add(taper([(0,-2),(0,-L*.9)],4,1.5),'#e9d08a',0)
def birch(q,L=90,c=('#7fd6c4','#2a8d86')):
    a,b=leaf(0,0,L,L*.42,-90,.14); q.add(a,c[0]); q.add(b,c[1])
def laurel(q,L=80,c=('#a9c77a','#5b8f4e')):
    a,b=leaf(0,0,L,L*.40,-90,.10); q.add(a,c[0]); q.add(b,c[1])
def acorn(q):
    b=poly((0,-52),((-3,-46),(-19,-40),(-19,-18)),(19,-18),((19,-40),(3,-46),(0,-52))); q.add(b.intersection(box(-30,-60,-2,0)),'#ffcf66'); q.add(b.intersection(box(-2,-60,30,0)),'#c9812e')
    q.add(poly((-23,-16),((-22,0),(-10,4),(0,4)),((10,4),(22,0),(23,-16)),((10,-24),(-10,-24),(-23,-16))),'#8a5a30')
def barley(q,L=120,c=('#ffe08a','#e9a93a')):
    q.add(taper([(0,34),(0,-L*.8)],8,4),'#d9a63c',2)
    for i in range(-2,3): q.add(taper([(i*5,-L*.8),(i*17,-L*1.36)],5.5,2.5),'#ffe7a0',1.6)
    n=5
    for i in range(n):
        y=-L*.02-i*L*.165; g=L*.31*(1-.05*i)
        for m in (-1,1):
            a,b=leaf(0,y,g,g*.62,-90+m*31,0); q.add(a.union(b).buffer(.1),c[0] if m<0 else c[1],2.8)
    a,b=leaf(0,-L*.82,L*.3,L*.18,-90,0); q.add(a,c[0],2.8); q.add(b,c[1],2.8)
def heart(x,y,s,a):
    g=poly((0,0),((-s*.25,-s*.35),(-s*.62,-s*.55),(-s*.52,-s*.88)),((-s*.42,-s*1.12),(-s*.08,-s*1.08),(0,-s*.80)),((s*.08,-s*1.08),(s*.42,-s*1.12),(s*.52,-s*.88)),((s*.62,-s*.55),(s*.25,-s*.35),(0,0)))
    return af.translate(af.rotate(g,a,origin=(0,0)),x,y)
def clover(q,s=44,n=3,c=('#7cc957','#3c8f45'),stem=40):
    q.add(taper([(0,stem),(6,stem*.4),(0,0)],6,5),'#5d9a45',2)
    for i in range(n):
        a=i*360/n; h=heart(0,0,s,0)
        for m,c_ in ((0,c[0]),(1,c[1])):
            g=af.rotate(h.intersection(box(-s*2*(1-m),-s*2,s*2*m,s)),a,origin=(0,0)); q.add(g,c_)
        q.add(af.rotate(taper(bez((-s*.26,-s*.55),(-s*.1,-s*.74),(s*.1,-s*.74),(s*.26,-s*.55)),3.5,3.5),a,origin=(0,0)),'#e6f7b8',0)
def hop(q,s=1.):
    """cone hanging from its stem (points up locally)"""
    q.add(taper([(0,14),(0,-6)],6,5),'#5d8a3a',2)
    rows=[(1,-86,15),(2,-70,17),(3,-52,18),(4,-34,17.5),(3,-16,18)]
    for i,(n,y,w) in enumerate(rows):
        for k in range(n):
            x=(k-(n-1)/2)*w*1.12; sc=poly((x-w*.62,y+10),((x-w*.8,y-10),(x-w*.35,y-17),(x,y-25)),((x+w*.35,y-17),(x+w*.8,y-10),(x+w*.62,y+10)),((x+w*.3,y+17),(x-w*.3,y+17),(x-w*.62,y+10)))
            q.add(sc,['#d7e88a','#a9cf5e','#c3de74'][(i+k)%3],2.6)
def bough(P,side,a0,a1,r,w,c,wob=8,k=9,marks=None):
    g=taper(along(a0,a1,r,wob,k),w,w*.35); P.add(sd(g,side),c)
def sprigs(P,side,items,r=412):
    """items: (angle, tilt from climbing direction, scale, fn, kwargs)"""
    for a,t,s,fn,kw in items: at(P,side,a,r,fn,-90+t,s,**kw)
def visible(a): return a>44 or 11<a<25 or -22<a<-8 or a<-43
# ---- races
def elf(P): 
    wreath(P,CX,CY,410,1,66,-84,[],5); wreath(P,CX,CY,410,-1,66,-84,[],9)
RUNES=[ # mason's marks, original forms kept away from the historic rune rows
 [[(-14,-8),(0,-24),(14,-8)],[(-14,9),(0,-7),(14,9)],[(-13,25),(13,25)]],
 [[(3,5),(-5,5),(-5,-8),(12,-8),(12,19),(-15,19),(-15,-26),(12,-26)]],
 [[(-15,25),(-15,8),(0,8),(0,-9),(15,-9),(15,-26)],[(-13,-20),(-8,-20)],[(8,20),(13,20)]],
 [[(-6,-28),(6,-28),(14,-20),(14,-8),(6,0),(-6,0),(-14,-8),(-14,-20),(-6,-28)],[(-14,13),(14,13)],[(-8,25),(8,25)]]]
def rune(q,k,s=1.,c='#ffd670',w=7):
    q.add(unary_union([LineString([(x*s,y*s) for x,y in st]).buffer(w/2,cap_style=3,join_style=2) for st in RUNES[k%4]]),c,2.2)
def stele(q,k=0,w=70,h=120):
    o=[(-w*.55,14),(-w*.5,-h*.55),(-w*.36,-h*.9),(-w*.02,-h*1.04),(w*.38,-h*.86),(w*.52,-h*.5),(w*.56,14)]
    O=Polygon(o); I=Polygon([(x*.72,(y+h*.45)*.76-h*.45) for x,y in o]); cols=['#93a5b8','#b9c7d2','#dbe4e6','#a9b8c4','#7e90a5','#5f7088','#53637c']
    for i in range(7):
        a,b=o[i],o[(i+1)%7]; f=lambda p:(p[0]*.72,(p[1]+h*.45)*.76-h*.45); q.add(Polygon([a,b,f(b),f(a)]),cols[i])
    q.add(I,'#41557a'); q2=Q(); rune(q2,k,h/92,w=9)
    for g,c,l in q2.it: q.add(af.translate(g,0,-h*.46),c,l)
def link(q,w=72,h=50,t=14,c=('#ffd36b','#b9782a')):
    o=af.scale(disc(0,0,1),w/2,h/2,origin=(0,0)); i=af.scale(disc(0,0,1),w/2-t,h/2-t,origin=(0,0)); r=o.difference(i)
    q.add(r.intersection(box(-99,-99,99,0)),c[0]); q.add(r.intersection(box(-99,0,99,99)),c[1])
    for x in (-w*.2,w*.2): q.add(r.intersection(box(x-3,-99,x+3,0)),'#fff0c4',1.6)
def linkside(q,w=38,c='#d99a3c'): q.add(box(-w/2,-7,w/2,7).buffer(4),c); q.add(box(-w/2+4,-6,w/2-4,-2),'#ffe8a8',0)
def dwarf(P):
    rnd=random.Random(4)
    for sd_ in (1,-1):
        a=62; i=0
        while a>-86:
            st=rnd.choice((6.2,7.4,8.6)); r1=452+rnd.choice((-5,2,8)); a1=a-st; f=lambda r,x:pol(CX,CY,r,x)
            C=['#a3b6c8','#c2ced8','#8a9db5'][i%3]
            P.add(sd(Polygon([f(398,a),f(r1,a),f(r1+4,(a+a1)/2),f(r1-3,a1),f(398,a1)]),sd_),mix(C,'#4a5f80',.35))
            P.add(sd(Polygon([f(414,a-1.1),f(r1-11,a-1.3),f(r1-8,(a+a1)/2),f(r1-13,a1+1.2),f(414,a1+1)]),sd_),C,2.4); a=a1; i+=1
        # hammered chain riding the outer edge
        n=0; a=61
        while a>-78:
            if n%2==0: at(P,sd_,a,452,link)
            n+=1; a-=4.6
        n=1; a=61-4.6
        while a>-78: at(P,sd_,a,452,linkside); a-=9.2
        for a,k,s in ((FOOT,0,1.12),(LOW,1,.74),(HIGH,2,.74),(TOP,3,1.0)): at(P,sd_,a,408,stele,-16 if a==FOOT else 0,s,k=k)
def halfling(P):
    for sd_ in (1,-1):
        bough(P,sd_,68,-84,414,13,'#8a9a3c',7)
        L=[]
        for i,a in enumerate(range(66,-80,-6)): L.append((a,(-1)**i*34-(14 if i%2 else -8),.62,laurel,dict(L=96,c=('#a8d06a','#4f9a48'))))
        sprigs(P,sd_,L)
        for a,r,s,t in ((60,452,.8,20),(14,462,.62,10),(-20,458,.62,-10),(-47,470,.8,10),(-66,428,.8,0),(47,478,.8,-10)): at(P,sd_,a,r,clover,t,s)
        for a,r,s,t in ((56,434,1.0,130),(13.5,434,.78,60),(-21,436,.78,110),(-63,430,.9,120),(-44,432,.8,40)): at(P,sd_,a,r,hop,t,s)
        for a,r,t,s in ((57,424,-52,.66),(51.5,420,-62,.95),(20,414,-46,.62),(-10.5,414,-50,.62),(-50,416,-8,.72),(-57,416,-34,.84)): at(P,sd_,a,r,barley,t,s)
def tail(q,m=1,c=('#e2504a','#a32a3a'),L=120):
    p=curve((0,0),((-6*m,-30),(34*m,-46),(20*m,-78)),((8*m,-104),(40*m,-112),(46*m,-L-14))); ribbed(q,p,34,38,4,[c[0]],[c[1]])
    x,y=p[-1]; q.add(Polygon([(x-19,y+6),(x-24,y-20),(x-2,y-6),(x+22,y-22),(x+19,y+4)]),c[0])
def wrap(P,sd_,a,c=('#ef6a58','#a32a3a'),r=414):
    f=lambda r_,x:pol(CX,CY,r_,x)
    P.add(sd(Polygon([f(r-24,a+3.4),f(r+28,a+.4),f(r+28,a-4.4),f(r-24,a-1.4)]),sd_),c[0]); P.add(sd(Polygon([f(r+4,a+1.9),f(r+28,a+.4),f(r+28,a-4.4),f(r+4,a-2.9)]),sd_),c[1],0)
def human(P):
    for sd_ in (1,-1):
        bough(P,sd_,68,-84,412,15,'#8a5a30',6)
        for a in ((TOP,FOOT) ): 
            at(P,sd_,a+(3 if a>0 else -2),424,tail,-34 if a>0 else 40,.66,m=1); at(P,sd_,a-2,424,tail,-62 if a>0 else -6,.74,m=-1)
        o=dict(c=('#a6c94e','#4d8a3a')); o2=dict(c=('#f0b84a','#b9672a')); l=dict(c=('#c9e08c','#5f9a5a')); L=[]
        for a,t,s,k in ((66,-30,.9,o),(63,34,.8,o),(60,44,.95,o2),(57,-30,.9,o),(48,66,1.05,o),(45,30,1.0,o),(23,56,.95,o),(17,50,.9,o2),(12,40,.9,o),(18,-34,.8,o)): L.append((a,t,s,oakleaf,k))
        for i,a in enumerate(range(-5,-82,-3)): L.append((a,40 if i%2 else -34,1.06,laurel,l))
        sprigs(P,sd_,L)
        for a,r,t in ((57,440,120),(52.5,452,95),(13.5,446,80)): at(P,sd_,a,r,acorn,t-60,.98)
        for a in (51.5,-55,-14.5): wrap(P,sd_,a)
        for a,r in ((-19,446),(-10,440),(-47,436),(-66,432),(-62,440)): at(P,sd_,a,r,lambda q:q.add(disc(0,0,9),'#d8414a'))
def scales(P,sd_,rows,step,size,cols,a0=61,a1=-88):
    i=0; a=a1
    while a<a0:
        for j,r in enumerate(rows):
            if (i+j)%2: continue
            def sc(q):
                w,h=size,size*1.3; g=poly((-w*.5,h*.3),((-w*.62,-h*.2),(-w*.42,-h*.55),(0,-h*.74)),((w*.42,-h*.55),(w*.62,-h*.2),(w*.5,h*.3)))
                k=(i*5+j*3)%len(cols[j][0]); q.add(g.intersection(box(-99,-99,0,99)),cols[j][0][k]); q.add(g.intersection(box(0,-99,99,99)),cols[j][1][k])
                q.add(af.translate(af.scale(g,.45,.38,origin=(0,0)),0,-h*.34),cols[j][2],1.6)
            at(P,sd_,a,r,sc,-90)
        a+=step; i+=1
def horn(q,L=130,bend=70,w=40,n=7,A=('#fff3d0','#f2d79a'),B=('#c98f4a','#a8703a'),curl=0):
    p=curve((0,16),((0,-L*.35),(bend*.15,-L*.7),(bend,-L))) if not curl else curve((0,16),((-10,-L*.6),(bend*.4,-L*1.1),(bend,-L*.72)),((bend*1.3,-L*.45),(bend*.95,-L*.2),(bend*.66,-L*.38)))
    ribbed(q,p,w,2,n,A,B,2.6,power=1.25,bulge=1.2)
def dragonborn(P):
    red=(['#e2574a','#ea6a4a','#d1453f'],['#a62a3a','#b03a34','#96203a'],'#ff9a6a'); br=(['#f7b955','#ffd27a','#e89a3c'],['#b5662a','#c67a30','#a35526'],'#fff0b8'); gr=(['#8f2a48','#a53650'],['#6b1d3c','#7a2444'],'#c9566a')
    for sd_ in (1,-1):
        scales(P,sd_,[402,420,438,456],3.0,40,[br,red,red,gr])
        for a,r,s,t in ((59,428,1.12,-64),(24.5,424,.86,-62),(-6,424,.86,-62),(-43,424,1.1,-58)): at(P,sd_,a,r,horn,t,s,bend=36,L=112,w=46,n=6,A=('#ffe9b4','#ffd482'),B=('#c98530','#a8642c'))
def gear(q,R=52,n=10,c=('#ffcf66','#c98530'),hub='#8fd8d2',sp=5):
    t=[]; 
    for i in range(n):
        a=i*360/n; w=360/n
        t+=[pol(0,0,R*.82,a-w*.30),pol(0,0,R,a-w*.18),pol(0,0,R,a+w*.18),pol(0,0,R*.82,a+w*.30)]
    G=Polygon(t); q.add(G.intersection(Polygon([(-200,-200),(200,-200),(-200,200)])),c[0]); q.add(G.intersection(Polygon([(200,200),(200,-200),(-200,200)])),c[1])
    for i in range(sp): q.add(wedge(0,0,R*.30,R*.62,i*360/sp+7,(i+1)*360/sp-7),'#1f4f6b' if i%2 else '#28657f',2.4)
    q.add(disc(0,0,R*.24),GOLD2); q.add(disc(0,0,R*.13),hub,2)
def toadstool(q,s=1.,c=('#f0625a','#b52a48')):
    st=poly((-11*s,12),((-8*s,-20*s),(-9*s,-34*s),(-7*s,-48*s)),(7*s,-48*s),((9*s,-34*s),(8*s,-20*s),(12*s,12))); q.add(st,'#fff0cc'); 
    q.add(poly((-40*s,-46*s),((-20*s,-34*s),(20*s,-34*s),(40*s,-46*s)),(-40*s,-46*s)),'#d9b98a')
    cap=poly((-46*s,-46*s),((-44*s,-84*s),(-20*s,-100*s),(0,-102*s)),((20*s,-100*s),(44*s,-84*s),(46*s,-46*s)),((20*s,-54*s),(-20*s,-54*s),(-46*s,-46*s)))
    q.add(cap.intersection(box(-99,-199,4,0)),c[0]); q.add(cap.intersection(box(4,-199,99,0)),c[1])
    for x,y,r in ((-22,-70,8),(2,-86,7),(22,-68,8.5),(-2,-64,5.5)): q.add(af.scale(disc(x*s,y*s,r*s),1.1,.85),'#fff6dc',2)
def gemstone(q,L=74,w=30,c=('#e6b8ff','#a45ce0','#7a3ac0','#4d2596')):
    a=[(0,-L),(-w/2,-L*.72),(-w*.42,-L*.12),(0,0),(w*.42,-L*.12),(w/2,-L*.72)]; m=(-w*.05,-L*.62)
    q.add(Polygon([a[0],a[1],m]),c[0]); q.add(Polygon([a[0],a[5],m]),c[1]); q.add(Polygon([a[1],a[2],a[3],m]),c[1]); q.add(Polygon([a[5],a[4],a[3],m]),c[2])
def gemsprig(q,c1=('#c8fff2','#5fd6cc','#2f9aa8','#1d6f8a'),c2=('#e6b8ff','#a45ce0','#7a3ac0','#4d2596')):
    for a,L,c in ((-46,58,c2),(44,56,c2),(-20,76,c1),(22,74,c1),(0,96,c2)):
        r=Q(); gemstone(r,L,L*.36,c)
        for g,k,l in r.it: q.add(af.rotate(g,a,origin=(0,0)),k,l)
def gnome(P):
    for sd_ in (1,-1):
        ribbed(P,along(68,-84,414,0),20,16,38,['#e59a5a','#d07f42'],['#a4542c','#8f4526'],side=sd_)
        for a,r,R,n,t in ((47,470,50,11,8),(21,456,36,9,0),(-11,452,32,8,9),(-20,458,30,8,0),(-47.5,456,46,10,0),(-64,428,38,9,5)): at(P,sd_,a,r,gear,t,1,R=R,n=n,c=('#ffcf66','#c98530') if R!=40 and R!=32 else ('#f0a878','#b0613a'))
        at(P,sd_,57,430,gemsprig,-20,.86)
        at(P,sd_,15,424,gemsprig,-10,.78); at(P,sd_,-15.5,424,toadstool,14,.74); at(P,sd_,-55,424,gemsprig,-6,1.0); at(P,sd_,-60,424,toadstool,14,.62)
        at(P,sd_,57,428,toadstool,-34,.72); at(P,sd_,52.5,428,toadstool,-40,1.16); at(P,sd_,46.5,430,toadstool,-30,.66,c=('#ffb45a','#c9662c'))
def half_elf(P):
    wreath(P,CX,CY,412,-1,66,-84,[],9,L=106)
    bough(P,1,68,-84,412,18,'#8a5a30',8); L=[]; rnd=random.Random(3)
    for i,a in enumerate(range(66,-82,-5)):
        L.append((a,(42 if i%2 else -40)+rnd.uniform(-6,6),(1.0 if abs(a)>40 else .86),oakleaf,dict(c=('#f0b84a','#b9672a') if i%5==2 else ('#a6c94e','#4d8a3a') if i%2 else ('#86b84a','#3c7a3e'))))
    sprigs(P,1,L)
    for a,r,t in ((56,440,-10),(48,462,10),(17,448,20),(-14,446,20),(-50,446,40)): at(P,1,a,r,acorn,t,.98)
    # each bough carries a sprig of the other
    for s_,fn,kw in ((1,birch,{}),(-1,oakleaf,{})):
        for a in (60,50): 
            for t in (-34,34): at(P,s_,a,418,fn,-90+t,.95,**kw)
        for t in (-30,30): at(P,s_,-52,416,fn,-90+t,.9,**kw)
        at(P,s_,52,416,lambda q:q.add(disc(0,0,15),GOLD))
def thorn(q,L=44,m=1): 
    p=curve((0,6),((0,-L*.5),(m*4,-L*.8),(m*L*.4,-L))); V=taper(p,17,1); q.add(V,'#e05a5a')
def half_orc(P):
    f=lambda r_,x:pol(CX,CY,r_,x)
    for sd_ in (1,-1):
        a=62; i=0
        while a>-86:
            w=9 if i%2==0 else 5; r1=446 if i%2==0 else 456; C=('#7d93a3','#4d6072') if i%2==0 else ('#b4c4ca','#74889a')
            P.add(sd(wedge(CX,CY,398,r1,a-w,a),sd_),C[1]); P.add(sd(wedge(CX,CY,424,r1-6,a-w+.5,a-.5),sd_),C[0],1.8)
            if i%2: 
                for r in (412,440): P.add(sd(disc(*f(r,a-w/2),6.5),sd_),'#e6c07a',2)
            a-=w; i+=1
        # thorn vine lashed round the iron
        v=[f(430+26*math.sin(k/9),68-k*.6) for k in range(12,252)]
        for k in range(15,250,9):
            x=68-k*.6; m=1 if math.cos(k/9)>0 else -1
            at(P,sd_,x,430+26*math.sin(k/9),thorn,(-34 if (k//9)%2 else 150),.82)
        P.add(sd(taper(v,12,7),sd_),'#8c2f3c')
        for a,r,s,t in ((59,428,1.12,-64),(24.5,424,.86,-62),(-6,424,.86,-62),(-43,424,1.1,-58)): at(P,sd_,a,r,horn,t,s*1.08,L=106,bend=34,w=56,n=3,A=('#fff8e2','#fff0cf'),B=('#e0b87a','#c9995c'))
def nightflower(q,s=48,n=5,c=('#f4e9ff','#b79af0')):
    for i in range(n):
        a=i*360/n; g=poly((0,0),((-s*.5,-s*.35),(-s*.62,-s*.8),(0,-s*1.08)),((s*.62,-s*.8),(s*.5,-s*.35),(0,0)))
        for m,k in ((0,c[0]),(1,c[1])): q.add(af.rotate(g.intersection(box(-99*(1-m),-199,99*m,99)),a,origin=(0,0)),k)
    q.star2(0,0,s*.52,s*.16,n,'#7a3ac0','#4d2070',rot=-90,lead=2); q.add(disc(0,0,s*.15),'#ffd36b',2)
def smoke(q,L=130,m=1,c=('#c7b2ec','#8a6ac4')):
    p=curve((0,10),((m*34,-L*.25),(-m*40,-L*.5),(-m*4,-L*.78)),((m*22,-L*.98),(m*50,-L*.78),(m*30,-L*.64)),((m*18,-L*.58),(m*8,-L*.68),(m*16,-L*.74))); ribbed(q,p,26,7,6,[c[0],mix(c[0],'#ffffff',.18)],[c[1]],lead=2.8)
def curled(q,s=1.):
    """ram-like curl, ribbed"""
    p=[]; 
    for i in range(81):
        t=i/80; a=170+t*400; r=(66-46*t)*s; p.append((r*math.cos(math.radians(a))+30*s,r*math.sin(math.radians(a))-62*s))
    p=[(-30*s,20*s),(-36*s,-20*s)]+p; p=bez(p[0],p[1],(-37*s,-40*s),p[2],8)+p[3:]
    ribbed(q,p,44*s,5*s,15,['#d8506a','#b93858'],['#7a1f4a','#611840'],power=.9,bulge=1.4)
def tiefling(P):
    for sd_ in (1,-1):
        for a,s,m,t in ((60,.7,1,-60),(47,.8,-1,-30),(23,.6,1,-10),(-9,.56,-1,0),(-21,.56,1,-10),(-46,.8,-1,10),(-68,.7,1,-10)): at(P,sd_,a,416,smoke,t,s,m=m)
        ribbed(P,along(68,-84,412,8),20,9,24,['#7a4aa0','#8c58b0'],['#432060','#381a54'],side=sd_)
        L=[]
        for i,a in enumerate(range(66,-80,-7)): L.append((a,(-1)**i*44,.62,birch,dict(L=100,c=('#6a8fb8','#2f4a80'))))
        sprigs(P,sd_,L)
        at(P,sd_,51.5,424,curled,-62,.90); at(P,sd_,-53,420,curled,-8,.94)
        for a,r,s in ((56,446,.84),(43.5,476,.7),(LOW+.5,444,.86),(13.5,424,.5),(HIGH,442,.8),(-45,434,.62),(-63,424,.72)): at(P,sd_,a,r,nightflower,10,s)
RACES=dict(elf=elf,dwarf=dwarf,halfling=halfling,human=human,dragonborn=dragonborn,gnome=gnome,half_elf=half_elf,half_orc=half_orc,tiefling=tiefling)
CLS=dict(elf='wizard',dwarf='cleric',halfling='rogue',human='paladin',dragonborn='sorcerer',gnome='bard',half_elf='ranger',half_orc='barbarian',tiefling='warlock')
def test(names,out):
    """contact sheet in context, cropped to the ring"""
    T=ART+'../tmp_d/'; o=lambda f,s:Image.open(f).convert('RGBA').resize(s,Image.LANCZOS)
    S=Image.new('RGB',(700*len(names),611))
    for k,n in enumerate(names):
        c=CLS[n]; im=o(ART+'sheet_bg.jpg',(1920,1080))
        def put(f,x,y,s): L=Image.new('RGBA',im.size); L.paste(o(f,s),(round(x),round(y))); im.alpha_composite(L)
        sc=o(ART+f'scene_{c}.jpg',(760,760)); m=Image.fromarray(((np.hypot(*np.mgrid[-380:380,-380:380])<378)*255).astype(np.uint8)); im.paste(sc,(580,24),m)
        put(ART+'wing_l.png',0,0,(780,900)); put(ART+'wing_r.png',1140,0,(780,900)); w=T+f'wreath_{n}.png'; put(w if os.path.exists(w) else ART+f'wreath_{n}.png',410,-36,(1100,960)); put(ART+'ring.png',410,-36,(1100,960)); put(ART+f'object_{c}.png',660,660,(600,200))
        for i,an in enumerate((214,180,146,-33,2,34)):
            x,y=pol(960,404,392,an); w=256 if i==3 else 184; put(ART+f'{"prime" if i==3 else "round"}_{c}.png',x-w/2,y-w/2,(w,w)); put(ART+f'plaque{"_on" if i%2 else ""}.png',x-58,y+(64 if i==3 else 46),(116,42))
        S.paste(im.crop((410,0,1510,960)).convert('RGB').resize((700,611),Image.LANCZOS),(700*k,0))
    S.save(out)
def check(n,k):
    """solid pixels over the sheet's text columns, under the skills/spells edges or in the name"""
    a=np.asarray(Image.open(ART+f'../tmp_d/wreath_{n}.png').getchannel('A'))>235; y,x=np.nonzero(a); m=np.minimum(x,1100-x); vis=y>36
    print(n,'edge x',m[vis].min(),'side',(m[vis&(y>120)]<80).sum(),'foot',((m<165)&(y>745)).sum(),'name',(y>836).sum(),'maxy',y.max())
if __name__=='__main__':
    a=sys.argv[1:]; fast='--fast' in a; a=[x for x in a if x[0]!='-'] or list(RACES)
    for n in a:
        P=Panel(1100,960,3.6); RACES[n](P)
        P.it=[t for t in P.it if t[0].is_empty or t[0].bounds[3]<846]   # nothing may hang into the character's name
        if fast: render(P,ART+f'../tmp_d/wreath_{n}.png',S=1,lights=[(CX,CY,900,.15),(CX,CY+372,160,.3)],ambient=.92,bloom=.16,seed=7,shadow=9)
        else:
            t=ART+f'../tmp_d/wreath_{n}.png'; os.path.exists(t) and os.remove(t)
            render(P,ART+f'wreath_{n}.png',S=3,lights=[(CX,CY,900,.15),(CX,CY+372,160,.3)],ambient=.92,bloom=.16,seed=7,shadow=9,final=2)
    if fast: 
        for n in a: check(n,0)
        for i in range(0,len(a),2): test(a[i:i+2],ART+f'../tmp_d/t{i//2}.png')
