"""Bard: a lute on the stage of a rose-and-gold theatre; its strings leave the pegbox as a ribbon of music."""
from kit_a import *
PALETTE=dict(deep='#5c1440',main='#a52a63',light='#da5a87',accent='#ffc46b',ink='#6e1548')
AMB=.90; BLOOM=.5
LIGHTS=[(0,-60,95,.42),(0,-30,260,.12),(0,240,150,.20),(-205,60,40,.35),(205,60,40,.35)]
BEADS=['#ffc46b','#a52a63','#da5a87','#2f8f98']
SX,SY=0,-45

def note(p,x,y,s,c,c2,double=False,rot=0):
    q=p.sub(x,y,s,rot=rot); hd=lambda u,v:af.translate(af.rotate(af.scale(disc(0,0,9),1.25,.9,origin=(0,0)),-24,origin=(0,0)),u,v)
    if double:
        q.add(Polygon([(-7,-44),(33,-54),(33,-40),(-7,-30)]),c2,2.6)
        for u,v in((-16,0),(24,-10)): q.add(box(u+7,v-40,u+12,v),c,2.2); q.add(hd(u,v),c,2.6)
    else:
        q.add(poly((9,-46),((12,-30),(34,-28),(24,-6)),((26,-20),(16,-24),(9,-26))),c2,2.6); q.add(box(6,-46,11,0),c,2.2); q.add(hd(0,0),c,2.6)

def lute(p,small=False):
    """centre of the bowl (0,0); neck goes up to y=-250"""
    b=poly((0,-104),((16,-84),(84,-52),(88,16)),((88,70),(44,100),(0,100)),((-44,100),(-88,70),(-88,16)),((-84,-52),(-16,-84),(0,-104)))
    p.two(b.buffer(7),'#8a3f1e','#5a2216')
    st=['#f5b55c','#ec9f48','#f0aa50','#e39240','#d98438','#cf7732','#c86f30','#a95526']
    for i in range(8): p.add(b.intersection(box(-88+i*22,-200,-66+i*22,200)),st[i])
    # neck, frets, pegbox
    N=Polygon([(-11,-72),(-9,-214),(9,-214),(11,-72)]); p.two(N,'#7a3423','#4a1a18')
    for y in (-94,-114,-135,-157,-180,-200): p.add(box(-11.5,y,11.5,y+3.4),'#ffd98a',1.6)
    p.two(poly((-10,-212),(-13,-222),(-17,-280),((-15,-298),(15,-298),(17,-280)),(13,-222),(10,-212)),'#ffd36b','#b9702a')
    for i,y in enumerate((-234,-252,-270)):
        for m in (1,-1): p.add(poly((m*15,y-3),((m*24,y-10),(m*36,y-9),(m*38,y)),((m*36,y+9),(m*24,y+10),(m*15,y+3))),'#fff0cc' if m<0 else '#e7b9a0',2.4)
    # rose
    p.add(ring(0,-14,33,26),'#8f2450'); p.add(disc(0,-14,26),'#3a0f2c'); p.star(0,-14,25,9,8,'#ffc46b','#d07f38',lead=1.8); p.add(disc(0,-14,6),'#ff8fb0',1.8)
    # bridge
    p.add(poly((-40,58),((-30,50),(30,50),(40,58)),(36,68),(-36,68)),'#5a2216'); p.add(box(-26,55,26,60),'#ffd98a',1.4)
    for x in (-7.5,-2.5,2.5,7.5): p.add(Polygon([(x*1.6-.9,58),(x-.8,-222),(x+.8,-222),(x*1.6+.9,58)]),'#fff6dc',0)

def swag(p,x0,x1,y,h,n,cols,fr='#ffc46b'):
    """a curtain swag hung between two points, cut in curved folds"""
    m=(x0+x1)/2; low=lambda k:path((x0,y),((x0+(m-x0)*.35,y+h*k*1.25),(x1-(x1-m)*.35,y+h*k*1.25),(x1,y)))
    ks=[0]+[(i+1)/n for i in range(n)]
    for i,(a,b) in enumerate(zip(ks,ks[1:])): p.add(band(low(a),low(b)),cols[i%len(cols)])
    p.add(band(low(1),low(1+9/h)),fr,2.4)

def scene(P,cx,cy,R,clip):
    p=Pen(P,cx,cy,R/380,clip)
    p.add(FRAME,'#3a0f30',0)
    # nested proscenium arches, darker toward us
    r=[430,372,318,268,222,182]; ft=[318,292,266,244,226]
    C=[('#3a0f3a','#4a1548','#310d33'),('#561650','#6a1c58','#4a1249'),('#7e1f58','#922a60','#6e1a52'),('#b0345f','#c2436a','#9c2b5a'),('#e0705a','#ee8a5c','#d25f5c')]
    for i in range(5):
        a,b,y=r[i],r[i+1],ft[i]; n=[26,24,22,20,18][i]
        for k in range(n): p.add(wedge(SX,SY,b,a,180+k*180/n,180+(k+1)*180/n),C[i][(k*2+i)%3])
        rows=[SY+j*(y-SY)/(5-(i>2)) for j in range(6-(i>2))]
        for m in (1,-1):
            for j,(u,v) in enumerate(zip(rows,rows[1:])): p.add(box(min(m*b,m*a),u,max(m*b,m*a),v),mix(C[i][(j+i)%3],'#2a0a28',.10*j))
        w=6 if i else 9; g=ring(SX,SY,b+w,b).intersection(box(-900,-900,900,SY))
        p.fan(g,SX,SY,180,360,12,lambda q:'#ffd36b' if q%2 else '#e0a044',2.6)
        for m in (1,-1):
            p.add(box(min(m*b,m*(b+w)),SY,max(m*b,m*(b+w)),y),'#e0a044' if m>0 else '#ffd36b',2.6); q=(a+b)/2; hw=(a-b)/2+2
            p.add(Polygon([(m*q-hw,SY-7),(m*q+hw,SY-7),(m*q+hw-5,SY+9),(m*q-hw+5,SY+9)]),'#ffd98a'); p.add(box(m*q-hw,y-13,m*q+hw,y),'#c9862c')
    # lit backdrop: the disc behind the lute
    op=unary_union([disc(SX,SY,182),box(-182,SY,182,232)])
    def glow(x,y,i,k): c=ramp([(0,'#ffe9b4'),(.28,'#ffcf7c'),(.5,'#f79a66'),(.72,'#df6472'),(1,'#a8386a')],math.hypot(x-SX,y-SY)/235); return vary(c,i,k,'#fff6dc','#c23a6a',.16)
    polar(p,SX,SY,[0,62,104,143,182,240,300],[12,24,24,24,24,24],glow,clip=op)
    for i in range(24):
        a=i*15+7.5; p.add(Polygon([pol(SX,SY,60,a-3),pol(SX,SY,176 if i%2 else 140,a),pol(SX,SY,60,a+3)]),'#ffc46b' if i%2 else '#ff9fa8',2.6,clip=op)
    p.add(disc(SX,SY,24),'#ffd36b'); p.star(SX,SY,20,9,8,'#fff0cc','#f0a040',lead=2)
    # theatre boxes glowing in the second arch
    for m in (1,-1):
        for y in (14,112):
            x=m*245; p.add(poly((x-17,y+46),(x-17,y+8),((x-17,y-14),(x+17,y-14),(x+17,y+8)),(x+17,y+46)),'#ffdf9a'); p.add(poly((x-17,y-6),((x-14,y+18),(x-10,y+30),(x-17,y+42))) if m>0 else poly((x+17,y-6),((x+14,y+18),(x+10,y+30),(x+17,y+42))),'#a52a63',2.4)
            for k in range(3): p.add(box(x-24+k*16,y+42,x-8+k*16,y+60),'#2f8f98' if k==1 else '#1f6f80',2.6)
            p.add(box(x-27,y+37,x+27,y+43),'#ffd36b',2.6)
    # stage: boards running to the vanishing point
    fl=box(-460,222,460,560); vp=(0,60); xs=[-1500,-1040,-760,-560,-420,-310,-215,-130,-45,45,130,215,310,420,560,760,1040,1500]
    for j,(a,b) in enumerate(((222,252),(252,300),(300,370),(370,560))):
        for i,(u,v) in enumerate(zip(xs,xs[1:])):
            e=lambda X,y:(X*(y-60)/440,y); g=Polygon([e(u,a),e(v,a),e(v,b),e(u,b)]).intersection(fl); X=(e(u,a)[0]+e(v,b)[0])/2
            c=ramp([(0,'#f5b070'),(.3,'#d8745a'),(.65,'#86305a'),(1,'#451744')],min(1,abs(X)/330+max(0,(a-250)/420))); p.add(g,vary(c,i,j,'#fff0cc','#5c1440',.16))
    p.add(box(-460,216,460,223),'#ffd36b',2.6)
    # round dais with a teal carpet edge
    el=lambda y,a,b:af.translate(af.scale(disc(0,0,100),a/100,b/100,origin=(0,0)),0,y)
    p.fan(el(246,176,30),0,246,0,360,20,lambda i:['#1f6f80','#2f8f98'][i%2]); p.add(el(238,176,30),'#ffd36b'); p.fan(el(237,166,26),0,237,0,360,18,lambda i:['#f0a07c','#e08272','#f7b888'][i%3]); p.fan(el(237,84,13),0,237,0,360,8,lambda i:['#2f8f98','#1f6f80'][i%2]); p.add(el(237,40,6.5),'#ffd98a')
    # house curtains and valance
    CV=['#c23a6a','#8f2050','#a52a63','#d4557c','#7a1a48']
    for m in (1,-1):
        for k in range(5):
            f=lambda u:[(m*(u-14*math.sin(t*3.1)*(1.5-k*.1)-26*max(0,math.sin((t-.1)*3.4))),-420+t*760) for t in np.linspace(0,1,30)]
            p.add(Polygon(f(300+k*30)+f(330+k*30)[::-1]).buffer(0),CV[(k*2)%5])
        p.add(poly((m*268,128),((m*300,150),(m*350,150),(m*400,132)),(m*400,150),((m*350,168),(m*300,168),(m*268,144))),'#ffc46b')
    p.add(box(-460,-480,460,-392),'#5c1440')
    for x0,x1,h,c in ((-330,-170,66,0),(170,330,66,0),(-185,-55,66,1),(55,185,66,1),(-70,70,74,2)): swag(p,x0,x1,-388,h+16,5,CV[c%2:]+CV[:c%2])
    for x in (-178,-62,62,178): p.add(poly((x-9,-392),((x-10,-350),(x-14,-330),(x-13,-316)),(x+13,-316),((x+14,-330),(x+10,-350),(x+9,-392))),'#ffc46b'); p.add(disc(x,-392,12),'#ffe3a0')
    # the music: strings leave the pegbox and sweep round the disc
    a=math.radians(20); f=lambda x,y:(x*math.cos(a)-y*math.sin(a)-6,x*math.sin(a)+y*math.cos(a)+92)
    hx_,hy_=f(0,-292); TL=[('#2f9aa6','#2482904'[:7]),('#ffe3a0','#ffc46b'),('#52bcc0','#3aa5ad'),('#ffe3a0','#ffc46b'),('#1f7a8c','#196a7c')]
    A=path((hx_,hy_),((132,-262),(60,-268),(-10,-238)),((-90,-204),(-196,-190),(-196,-86)),((-196,0),(-110,20),(-122,96)),((-132,150),(-190,150),(-236,120)),n=22)
    ribbon(p,A,lambda t:4+22*math.sin(min(1,t*2.2)*1.57)*(1-.55*max(0,t-.6)/.4),5,19,lambda b,c:TL[b][c%2],2.6)
    lute(p.sub(-6,92,1.0,rot=20))
    B=path((150,150),((120,196),(60,196),(20,176)),((-20,158),(-60,176),(-84,204)),n=16) if 0 else None
    for x,y,s,d,r,c in ((-112,-216,1.15,1,-8,0),(-196,-96,1.2,0,6,0),(-150,34,1.0,1,8,0),(20,-262,1.0,0,-10,0),(128,-52,1.15,1,12,1),(146,52,.95,0,-8,1)): note(p,x,y+14,s,'#3a0f3a','#ffd36b' if not c else '#52bcc0',d,r)

def object_(P,x,y,s):
    """a small lute laid on its side over an unrolled music ribbon, with roses"""
    p=Pen(P,x,y,s); TL=[('#8fd8d2','#6fc8c6'),('#fff0cc','#ffe2b0'),('#fff6dc','#ffeac4'),('#fff0cc','#ffe2b0'),('#2f8f98','#1f7a88')]
    for m in (1,-1):
        A=path((0,22),((m*70,66),(m*130,54),(m*180,24)),((m*212,4),(m*262,6),(m*276,36)),n=20); ribbon(p,A,lambda t:27-9*t,5,9,lambda b,c:TL[b][c%2],2.4)
        p.add(Polygon([(m*258,38),(m*292,34),(m*284,60),(m*270,50)]),'#1f7a88')
    for x_,y_,d,r in ((-214,20,0,-6),(-160,46,1,6),(196,24,0,8),(232,18,0,-4)): note(p,x_,y_+6,.62,'#5c1440','#a52a63',d,r)
    lute(p.sub(-52,-2,.72,rot=82))
    def rose(x,y,r,cs):
        for i in range(6): a=i*60+15; p.add(disc(*pol(x,y,r*.55,a),r*.52),cs[i%3])
        for i in range(5): a=i*72; p.add(disc(*pol(x,y,r*.28,a),r*.36),cs[(i+1)%3],2.4)
        p.add(disc(x,y,r*.24),'#ffe3a0',2)
    for x_,y_,L,a in ((-150,-6,48,200),(-140,20,44,160),(-128,-28,42,235),(170,-8,44,-20),(150,-24,38,-60),(166,16,40,28)): p.leaf(x_,y_,L,L*.5,a,'#6fc3a6','#2a8d86')
    rose(-142,-2,30,('#f28aa6','#da5a87','#ffb3c0')); rose(-112,30,20,('#ffcf9a','#ffb36b','#ffe2b8'))
