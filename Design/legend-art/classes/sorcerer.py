"""Sorcerer: a scaled ember egg hangs in a wheel of dragonfire above the crater that threw it out."""
from glasslib import *
from kit_c import *
PALETTE=dict(deep='#5b1030',main='#c22a3a',light='#f0603a',accent='#ffd35e',ink='#7d1230')
LIGHTS=[(0,0,46,.34),(0,-60,150,.24),(0,-60,300,.12),(0,170,80,.4)]
LIGHTS_TALL=[(0,0,46,.34),(0,-60,150,.24),(0,-60,300,.12),(0,380,90,.4)]
RENDER=dict(ambient=.84,bloom=.42)
BEADS=['#ffd35e','#c22a3a','#f0803a','#5b1030']
GEMS=dict(r0='#8a1a34',r1='#e0502e',core='#4a0e2a',p0='#e8641e',p1='#ffc04a',pcore='#6e1028',pip='#ff7a2e',chip=('#c22a3a','#8f1c36'))
EY=-60
def egg(k): return poly((0,-122*k),((46*k,-122*k),(92*k,-44*k),(92*k,18*k)),((92*k,72*k),(50*k,106*k),(0,106*k)),((-50*k,106*k),(-92*k,72*k),(-92*k,18*k)),((-92*k,-44*k),(-46*k,-122*k),(0,-122*k)))
def scene(P0,cx,cy,R,clip):
    P=Local(P0,cx,cy,R/380,clip); D=215 if P.tall else 0
    def sky(x,y,i,q):
        r=math.hypot(x,y-EY); c=ramp([(100,'#b3283a'),(190,'#7a1a44'),(270,'#4a1650'),(360,'#2a1650'),(520,'#1b1440')],r); return mix(c,['#ff8a4a','#120a30','#6a3aa0'][(q*5+i)%3],[.06,.2,.16][(q+i)%3])
    tiles(P,0,EY,[0,120,180,240,300,365,440,540,680],[8,24,24,24,24,24,24,24],sky)
    for a,r,s in ((-120,318,9),(-65,305,7),(-20,330,8),(-165,300,7),(12,338,8),(38,318,6),(152,325,7),(-96,345,6),(-40,352,5),(-142,350,6)):
        x,y=pol(0,EY+0,r,a); P.add(Polygon([(x,y-s*2),(x+s,y),(x,y+s*2),(x-s,y)]),'#ffd35e',2)
    # wheel of fire
    n=7
    for lay,(wk,c0,c1,r1,ds) in enumerate(((1.0,'#d8362e','#c22a3a',338,0),(.60,'#ff8a2e','#d8362e',300,5),(.28,'#ffe48a','#ff9a34',255,9))):
        for i in range(n):
            a=-100+i*360/n+ds; pts=spiral(0,EY,96,r1*(1 if i%2==0 else .88),a,a+118,p=1.15)
            wf=lambda t:wk*(24+96*math.sin(math.pi*min(1,t*.95+.06)))*(1-t)**.62
            ribbon(P,pts,wf,[-1,0,1] if lay==0 else [-1,1],5 if lay==0 else 3,lambda k_,j,t:mix(mix(c0,c1,t),'#2a0a28' if j else '#ffb04a',.16),3.2 if lay==0 else 2.6,skew=0)
    # halo round the egg
    for i in range(24): P.add(wedge(0,EY-6,60,134,i*15,i*15+15),['#ffe07a','#ffb540'][i%2],2.6)
    for i in range(24): P.add(wedge(0,EY-6,126,136,i*15,i*15+15),['#ff8a2e','#c9862c'][i%2],2.2)
    # ember egg: scales, heat showing from below
    E=af.translate(egg(1.),0,EY); P.add(E,'#8f1730'); I=af.translate(egg(.955),0,EY); rh,sw=33,50
    for r in range(8,-2,-1):
        y=EY-128+r*rh
        for i in range(-4,5):
            x=i*sw+(sw/2 if r%2 else 0); q=max(.45,math.sqrt(max(0,1-(x/100)**2))); t=(y-EY+122)/228; lit=max(0,1-math.hypot(x+34,(y-EY+52)*.8)/120)
            c=ramp([(0,'#7a1034'),(.28,'#c22436'),(.52,'#f25a2a'),(.74,'#ffa636'),(.92,'#ffe68a')],t); c=mix(c,'#ff8a3a',lit*.40)
            S=poly((x-sw*.5,y-8),(x+sw*.5,y-8),(x+sw*.5,y+rh*.42),((x+sw*.42,y+rh*.95),(x+sw*.16,y+rh*1.2),(x,y+rh*1.42)),((x-sw*.16,y+rh*1.2),(x-sw*.42,y+rh*.95),(x-sw*.5,y+rh*.42)))
            half(P,S,mix(c,'#ffd060',.26),mix(c,'#5a0a2a',.26),x,2.2,clip=I)
    # volcano
    Y=196+D
    for x,w,h,c in ((-290,150,230,0),(292,160,250,0),(-205,110,150,1),(212,120,165,1)):
        a,b=[('#7a58b4','#34286e'),('#8a4090','#46205e')][c]; P.add(Polygon([(x-w,Y+130),(x-w*.1,Y+130-h),(x+w*.2,Y+130)]),a); P.add(Polygon([(x+w*.2,Y+130),(x-w*.1,Y+130-h),(x+w,Y+130)]),b)
    cone=poly((-72,Y),((-96,Y+50),(-170,Y+100),(-420,Y+190)),(-420,Y+420),(420,Y+420),(420,Y+190),((170,Y+100),(96,Y+50),(72,Y)))
    P.add(cone,'#2a1440')
    for i in range(14):
        a0,a1=-1+i/7,-1+(i+1)/7
        for j in range(4):
            y0,y1=Y+j*52-10,Y+(j+1)*52-10; sh=.12*(j%2)/7*7
            g=Polygon([(a0*(74+j*75)+sh*30,y0),(a1*(74+j*75)+sh*30,y0),(a1*(90+(j+1)*75)-sh*30,y1),(a0*(90+(j+1)*75)-sh*30,y1)])
            c=mix(['#5a2a62','#3a1a52','#2c1548','#472058'][(i*3+j)%4],'#f0603a',max(0,.5-abs(a0+.07)*.5-j*.10)); P.add(g.intersection(cone),c)
    for x0,x1,x2,x3,w in ((-40,-30,-150,-170,17),(2,46,-34,22,30),(46,30,120,160,17)):
        L=path((x0,Y+2),((x1,Y+50),(x2,Y+70),(x3,Y+190)),(x3*1.05,Y+300)); ribbon(P,L,lambda t:w*(.8+.9*t),[-1,1],6,lambda i,j,t:mix('#ffd95e','#f0602a',t*1.1),2.8); ribbon(P,L[:-1],lambda t:w*.34*(.8+.5*t),[-1,1],3,lambda i,j,t:'#fff3b0',0)
    # the mouth of the crater and the fire that lifts the egg
    P.add(af.scale(disc(0,Y,76),1,.22,origin=(0,Y)),'#ffb540'); P.add(af.scale(disc(0,Y,60),1,.18,origin=(0,Y)),'#fff0a0',2.4)
    for x,L,w,a,c in ((-52,84,30,-112,0),(52,84,30,-68,0),(-28,104,36,-102,1),(28,104,36,-78,1),(-9,74,30,-94,2),(11,82,28,-84,2)):
        L=L*(1+D/260); u,v=flame(x,Y+4,L,w,a,.32 if x>0 else -.32); C=[('#e8432e','#a81f36'),('#ff8a2e','#e2522a'),('#ffe48a','#ffbe44')][c]; P.add(u,C[0],2.8); P.add(v,C[1],2.8)
    for a,b in ((-78,1),(78,-1)): P.add(poly((a,Y-6),(a+b*26,Y+4),(a+b*20,Y+18),(a-b*8,Y+20)),'#7a3a68')
    P.add(poly((-68,Y+5),((-36,Y+22),(36,Y+22),(68,Y+5)),(66,Y+18),((36,Y+34),(-36,Y+34),(-66,Y+18))),'#6a2c5a')

def object_(P0,x,y,s):
    """ember orb in a brass claw, fire running out to both sides"""
    P=Local(P0,x,y,s); B1,B2='#f2c25a','#a8702c'
    for m in (1,-1):
        for x0,y0,L,w,a,c in ((40,34,226,66,-8,0),(60,44,196,54,6,0),(30,10,196,58,-20,0),(40,34,176,48,-10,1),(56,44,140,40,4,1),(30,14,140,40,-24,1),(40,34,120,30,-9,2),(50,12,84,24,-34,2)):
            u,v=flame(0,0,L,w,a,.32); C=[('#e8432e','#a01c38'),('#ff8a2e','#e2522a'),('#ffe48a','#ffbe44')][c]
            for g,k in ((u,C[0]),(v,C[1])): P.add(af.translate(af.scale(g,m,1,origin=(0,0)),m*x0,y0),k)
    # stand
    P.add(poly((-104,64),((-80,40),(80,40),(104,64)),(96,76),(-96,76)),B2); P.add(poly((-88,56),((-60,40),(60,40),(88,56)),(80,62),(-80,62)),B1,2.6)
    for i in range(7): P.add(disc(-72+i*24,69,4),'#ffe9a8' if i%2 else '#e8432e',1.8)
    O=disc(0,-12,72); P.add(O,'#8f1730')
    for i in range(16): P.add(wedge(0,-12,38,72,i*22.5+8,i*22.5+30.5),ramp([(0,'#c92f34'),(1,'#ff9a34')],(math.sin(math.radians(i*22.5+8))+1)/2) if i%2 else ramp([(0,'#9a1c38'),(1,'#f0702c')],(math.sin(math.radians(i*22.5+8))+1)/2),2.8)
    for i in range(8): P.add(wedge(0,-12,0,40,i*45,i*45+45),['#ffd35e','#ffb03e'][i%2],2.6)
    half(P,poly((0,-50),((14,-26),(14,2),(0,26)),((-14,2),(-14,-26),(0,-50))),'#fff6c8','#ffe07a',0,2.6)
    P.add(poly((-52,-40),((-44,-62),(-24,-74),(-6,-76)),((-22,-66),(-38,-52),(-44,-34))),'#ffd9b0',0)
    # claws
    for m in (1,-1):
        g=poly((m*20,60),((m*70,56),(m*104,10),(m*84,-46)),((m*82,-60),(m*68,-72),(m*48,-78)),((m*62,-62),(m*66,-50),(m*64,-38)),((m*78,6),(m*50,34),(m*10,42)))
        P.add(g,B1 if m<0 else B2); 
        for t in (.0,.5): 
            xx,yy=[(m*78,18),(m*82,-14)][int(t*2)]; P.add(tw(box(-13,-3.4,13,3.4),xx,yy,1,m*(-24 if t else -52)),'#ffe9a8',2)
    c=poly((-15,62),((-20,40),(-16,20),(0,-6)),((16,20),(20,40),(15,62))); half(P,c,'#ffe08a',B2)
