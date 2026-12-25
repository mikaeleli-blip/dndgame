"""Barbarian: a great axe driven into a snowy crag before a storm-red sun, framed by a jagged pass, lightning and embers."""
from kit_a import *
PALETTE=dict(deep='#5a1512',main='#a82f1c',light='#d9552b',accent='#f2a03d',ink='#74201a')
LIGHTS=[(0,-85,115,.42),(0,-85,300,.20),(0,215,170,.30),(-185,-215,55,.35),(190,-190,50,.3)]
BEADS=['#f2a03d','#a82f1c','#d9552b','#5d7f98']
SKY=[(0,'#ffc255'),(.22,'#f58a34'),(.42,'#d44b28'),(.64,'#97261f'),(.82,'#5c1a2a'),(1,'#33162f')]

def axe_head(p):
    """double-bitted great axe, centre (0,0), 372 wide"""
    b=poly((14,-40),((52,-44),(92,-74),(118,-132)),((146,-120),(172,-92),(182,-60)),((194,-20),(194,30),(180,72)),((168,112),(142,142),(108,158)),((104,104),(66,58),(14,46)))
    edge=b.difference(af.translate(af.scale(b,.97,.93,origin=(0,0)),-25,0)).intersection(box(100,-200,300,200))
    body=b.difference(edge)
    for m in (1,-1):
        g=lambda q:q if m==1 else mirror(q,0)
        C=['#7f9fb4','#5f8099','#8db0c2','#4d6d88','#3f5c78'] if m<0 else ['#688aa2','#4c6c87','#7698ae','#3f5b77','#334c67']
        for i,(a0,a1) in enumerate(((-75,-38),(-38,-14),(-14,12),(12,38),(38,80))): p.add(g(body.intersection(wedge(-6,0,0,400,a0,a1))),C[i])
        E=['#fffdf2','#dcebee','#f4faf6','#c9dde4','#e6f0ee'] if m<0 else ['#eef6f4','#c3d8e0','#dde9ec','#aac4d0','#c7d9df']
        for i,(a0,a1) in enumerate(((-75,-34),(-34,-12),(-12,12),(12,34),(34,80))): p.add(g(edge.intersection(wedge(-6,0,0,400,a0,a1))),E[i])
        # brass inlay: a claw-shaped triple
        for y,L,w in ((-30,74,13),(1,92,15),(33,70,13)): p.add(g(poly((40,y-w*.5),((62,y-w*1.0),(40+L*.7,y-w*.4),(40+L,y+y*.42)),((40+L*.62,y+w*.9),(60,y+w*.9),(40,y+w*.6)))),'#ffc85a' if m<0 else '#e09a36',2.6)
    p.two(Polygon([(0,-176),(15,-112),(24,-58),(-24,-58),(-15,-112)]),'#eef6f4','#8fb0c0')
    s=Polygon([(-26,-58),(26,-58),(34,0),(26,62),(-26,62),(-34,0)]); p.two(s,'#ffd36b','#c9862c')
    p.add(box(-29,-60,29,-48),'#fff0c4'); p.add(box(-29,52,29,64),'#fff0c4')
    p.two(Polygon([(0,-34),(19,0),(0,34),(-19,0)]),'#ff7a4a','#b3221c'); p.add(Polygon([(0,-16),(9,0),(0,16),(-9,0)]),'#ffd9a0',2)

def fur(p,y,w,h,n,seed,cs):
    r=random.Random(seed)
    for row,(yy,ww,c) in enumerate(((y,w,cs[0]),(y-h*.34,w*.86,cs[1]),(y-h*.62,w*.7,cs[2]))):
        for i in range(n):
            u=(i+.5)/n*2-1; x=u*ww; L=h*(.75-.22*abs(u))*r.uniform(.9,1.12)
            p.add(poly((x-ww/n*1.15,yy-h*.12),((x-ww/n*.9,yy+L*.4),(x+u*8,yy+L*.7),(x+u*17,yy+L)),((x+ww/n*.9+u*10,yy+L*.5),(x+ww/n*1.2,yy+L*.2),(x+ww/n*1.15,yy-h*.12))),mix(c,'#ffffff' if u<0 else '#1a0c10',.16*abs(u)+(.07 if i%2 else 0)),2.4)

def bolt(p):
    """classic forked bolt, 100 high from (0,0)"""
    Z=Polygon([(-10,0),(4,0),(-1,30),(10,27),(2,58),(12,55),(-4,100),(0,68),(-9,71),(-5,41),(-15,45)]); p.add(Z,'#ffc94f',3)
    p.add(Polygon([(-7,3),(0,3),(-5,34),(6,31),(-2,62),(8,59),(-2,88),(3,63),(-6,66),(0,37),(-11,40)]),'#fff8d8',0)

def scene(P,cx,cy,R,clip):
    p=Pen(P,cx,cy,R/380,clip); sx,sy=0,-85
    def col(x,y,i,k):
        t=math.hypot(x-sx,(y-sy))/470; c=ramp(SKY,t); c=mix(c,'#3b3f6b',max(0,min(.55,(-y-200)/260))); return vary(c,i,k,'#ffd9a0','#2a1030',.17)
    polar(p,sx,sy,[132,176,222,272,332,410,520,680],[32,32,32,32,32,32,32],col)
    for i in range(24):
        L=[330,214,262][i%3] if i%2==0 else 200; a=i*15+7.5; p.add(Polygon([pol(sx,sy,130,a-3.6),pol(sx,sy,L,a),pol(sx,sy,130,a+3.6)]),['#ffb347','#f0702c'][i%2],3)
    # sun: brass rim, burning rings
    p.add(disc(sx,sy,146),'#ffd36b'); p.add(disc(sx,sy,135),'#c23a1e')
    polar(p,sx,sy,[0,84,112,135],[12,24,24],lambda x,y,i,k:[['#ffe08a','#ffd36b','#ffcb5c'],['#ffb440','#f89a34'],['#ee6a2a','#dc4c24','#f27c30']][i][k%(3 if i!=1 else 2)])
    # storm banks, lit from below by the sun
    for sg in (1,-1):
        bank(p,[(-60,-40,90),(40,-10,70),(120,-20,58),(175,-34,40)],sg*-330,-330,lambda i:['#33305c','#403a6c','#2b2850'][i%3],'#b04a4c',sg*-250,-520,9,20,160,7,sx=sg)
        bank(p,[(-70,-20,80),(20,10,54),(84,2,46),(138,-10,34),(176,-20,22)],sg*-322,-268,lambda i:['#544c80','#463f70','#615789'][i%3],'#ff9a5a',sg*-250,-470,11,20,160,8,sx=sg)
    bank(p,[(-120,-10,40),(-60,8,48),(10,14,54),(76,6,46),(130,-10,38)],0,-372,lambda i:['#4a4378','#3a3462','#564d84'][i%3],'#ff9a5a',0,-560,8,50,130,8)
    for m in (-1,1):
        for x,y,h_,r_ in ((206,-246,200,-6),(176,-122,104,8)): bolt(p.sub(m*x,y,h_/100,sx=m,rot=0))
    # far range
    for pk,l,r,s in (((-70,52),-190,40,3),((78,40),-30,180,5)):
        crag(p,pk,l,r,200,3,s,[(0,'#ffa868'),(1,'#d0605a')],[(0,'#b04a60'),(1,'#8a3a5c')],side=-1 if pk[0]<0 else 1)
    # the pass: two near walls of rock
    LIT=[(0,'#f08a5a'),(.5,'#c05a58'),(1,'#8a4668')]; SH=[(0,'#463564'),(.5,'#372a58'),(1,'#2a2148')]; CAP=('#ffe9cf','#a7a9d4')
    for pk,l,r,n,s,nc in (((-300,-170),-480,-130,5,11,2),((300,-190),130,480,5,6,2),((-186,4),-330,-60,4,4,1),((192,-10),64,340,4,9,1)):
        crag(p,pk,l,r,250,n,s,LIT,SH,CAP,nc,side=-1 if pk[0]<0 else 1)
    # snowfield, warm where the sun strikes it
    W=['#ffe0ba','#f7bf9c','#ffd0a4']; C=['#9d8cc4','#7f74b2','#b39ccb','#6a62a2']
    for X,Y,w,h,sd,k in ((-150,196,130,26,1,0),(170,204,140,30,2,.1),(0,236,170,24,3,.0),(-210,282,150,30,4,.25),(190,300,170,34,5,.35),(-40,352,190,30,6,.45),(210,410,170,34,7,.55),(-150,462,190,34,8,.65)):
        dune(p,X,Y,w,h,lambda x,i:mix(mix(W[i%3],C[i%4],min(1,abs(x)/210)),'#2a2450',k),mix('#fff3dc','#8f86bd',k*.9),6,sd)
    # boulder that holds the axe
    crag(p,(-58,164),-170,40,266,3,5,[(0,'#7c5a86'),(1,'#4a3764')],[(0,'#4a3764'),(1,'#2c2347')],('#ffe9d2','#c3a6bf'),1,side=-1)
    crag(p,(60,156),-44,176,266,3,8,[(0,'#7c5a86'),(1,'#4a3764')],[(0,'#4a3764'),(1,'#2c2347')],('#ffe9d2','#c3a6bf'),1)
    # haft, bound and laced
    h=lambda a,b,w=15:box(-w,a,w,b)
    p.two(h(-30,238),'#c98246','#7d4526')
    for i,y in enumerate(range(92,206,18)):
        p.add(Polygon([(-15,y),(15,y+13),(15,y+22),(-15,y+9)]),['#8d2a1c','#6e1d1a'][i%2],2.6)
    for y in (74,216): p.add(box(-19,y,19,y+11),'#ffd36b')
    # torn red streamers in the wind
    for pts,w0,c in ((path((8,70),((60,62),(92,104),(142,82)),((170,70),(186,84),(214,66))),17,('#e8432e','#b3261f')),(path((8,80),((40,92),(70,136),(112,124)),((142,116),(156,136),(180,128))),14,('#f2a03d','#d9552b'))):
        ribbon(p,pts,lambda t:w0*(1-.55*t)*.6+3,2,6,lambda b,c_:mix(c[b],'#2a0a12' if c_%2 else '#ffffff',.14),2.6)
    axe_=p.sub(0,sy,.88); axe_head(axe_)
    fur(p,62,40,64,5,3,('#7d5238','#a87850','#d9ae7c'))
    crag(p,(4,212),-92,96,270,2,3,[(0,'#6b4c78'),(1,'#3c2c56')],[(0,'#3c2c56'),(1,'#251d3e')],side=1); 
    # embers
    r=random.Random(4)
    for i in range(18):
        a=r.uniform(0,360); q=r.uniform(170,330); x,y=q*math.cos(math.radians(a))*.95,-40+q*math.sin(math.radians(a))*.8
        if y>190 or (abs(x)<165 and -190<y<40): continue
        s=r.uniform(4.5,7.5); p.add(af.rotate(Polygon([(x,y-s*1.9),(x+s,y),(x,y+s*1.9),(x-s,y)]),r.uniform(-30,30)),['#ffe08a','#ffb347','#ff7a3a'][i%3],2)

def object_(P,x,y,s):
    """crossed hafts under a wolf-grey pelt, a banded war horn on top"""
    p=Pen(P,x,y,s)
    for m in (1,-1):
        q=p.sub(0,4,rot=m*10)
        q.two(box(-272,-11,272,11),'#a8653a','#8a4d2c',x=0)
        for i in range(-5,6): q.add(Polygon([(i*30-8,-11),(i*30+4,-11),(i*30+14,11),(i*30+2,11)]),'#6e1d1a',2.2)
        for u in (-262,-206,196,252): q.add(box(u,-14,u+10,14),'#ffd36b')
        for sg in (1,-1): q.add(poly((sg*272,-14),((sg*290,-16),(sg*300,-6),(sg*300,0)),((sg*300,6),(sg*290,16),(sg*272,14))),'#e6f0ee')
    # pelt
    r=random.Random(2)
    for row,(yy,w,L,cs) in enumerate(((26,196,46,('#5a3528','#6e4433')),(6,176,44,('#8a5a40','#a06d4c')),(-14,150,42,('#bd8d62','#d0a376')))):
        n=17-row*2
        for i in range(n):
            u=(i+.5)/n*2-1; X=u*w; l=L*(1-.34*abs(u))*r.uniform(.85,1.15); k=w/n*1.25
            p.add(poly((X-k,yy-16+abs(u)*10),((X-k*.8,yy+l*.4),(X+u*12,yy+l*.7),(X+u*24,yy+l)),((X+k+u*14,yy+l*.5),(X+k*1.05,yy+l*.1),(X+k,yy-16+abs(u)*10))),cs[i%2],2.6)
    p.add(poly((-156,-14),((-120,-50),(-50,-44),(0,-46)),((50,-44),(120,-50),(156,-14)),((90,2),(-90,2),(-156,-14))),'#e8cfa4')
    # horn
    P0=path((-150,-66),((-120,-14),(-40,14),(40,-6)),((90,-18),(120,-34),(138,-52)),n=36); n=len(P0); W=lambda t:5+25*t**.9
    C=[offset_curve(P0,np.array([W(i/(n-1))*k for i in range(n)])) for k in (-1,-.15,1)]
    ed=[0,8,16,24,31,38,45,52,60,66,n-1]; lit=['#fff3d6','#f3d9a4','#fff0cc','#ffd36b','#f0d3a0','#fbe6bd','#ffd36b','#f0cf98','#fff0cc','#ffd36b']
    for i,(a,b) in enumerate(zip(ed,ed[1:])):
        for q,c in ((0,lit[i]),(1,mix(lit[i],'#8a4320',.52))): p.add(Polygon([tuple(z) for z in C[q][a:b+1]]+[tuple(z) for z in C[q+1][a:b+1]][::-1]).buffer(0),c)
    p.add(af.rotate(af.scale(disc(140,-54,31),.42,1,origin=(140,-54)),52,origin=(140,-54)),'#ffd36b'); p.add(af.rotate(af.scale(disc(141,-55,22),.40,1,origin=(141,-55)),52,origin=(141,-55)),'#3a1420')
    p.star(-150,-68,0.1,0.1,3,'#fff','#fff') if 0 else p.add(disc(-151,-68,8),'#ffd36b')
    # thong and gem
    p.add(Polygon([(0,-34),(17,-4),(0,30),(-17,-4)]),'#ffd36b'); p.two(Polygon([(0,-23),(10,-4),(0,18),(-10,-4)]),'#ff7a4a','#b3221c',lead=2)
