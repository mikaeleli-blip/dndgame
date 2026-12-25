"""the approved originals; do not edit"""
#!/usr/bin/env python3
import os,math
from approved_glass import *
IC=[]
# ===== AUTOMATIC ONLY (theme = 1 line each) =====
IC.append(auto('condition.poisoned',(['aqua','mint','mint','aqua'],['cream','cream','straw'],['emerald','emerald','moss','emerald']),panes=9,whole=4))
# ===== REDRAWN =====
def fireball():
    i=Icon('spell.fireball',(190,322)); f=i.f
    i.add(P("M196 492C92 492 24 412 24 318C24 236 66 184 104 126C112 158 122 176 144 188C158 118 214 58 300 20C290 60 292 86 308 106C346 62 412 32 490 24C450 64 432 100 430 134C450 130 470 120 490 102C480 176 444 220 410 250C426 254 442 252 460 242C440 300 400 322 374 342C362 428 290 492 196 492Z"),['flame','ruby','ruby','ruby','wine'],rays(*f,[-128,-97,-66,-42,-20,30,85,140,195]))
    i.add(P("M194 454C112 454 62 392 62 322C62 268 84 232 112 204C122 226 136 238 158 240C174 184 208 138 254 106C252 136 260 156 276 166C306 130 342 106 392 88C366 124 358 152 364 178C356 206 350 214 334 234C344 238 352 238 364 236C352 268 338 280 328 300C330 392 276 454 194 454Z"),['amber','amber','flame'],rays(*f,[-104,-72,-46,-20,40,130,190]))
    K=P("M172 416C112 406 88 360 98 312C108 266 146 240 196 232C236 224 262 204 290 172C290 212 300 232 296 270C308 268 316 262 324 254C322 300 304 330 288 356C264 404 224 424 172 416Z"); i.add(K,['gold','gold','amber'],[bow((60,250),f,-.18),bow(f,(330,330),-.12),bow(f,(150,460),-.16)],group='gold')
    i.add(AF.scale(K,.5,.5,origin=(178,372)),'cream',group='cream'); return i
IC.append(fireball())
def flametongue():
    i=Icon('item.flame-tongue',(256,170)); T=lambda g:AF.rotate(AF.translate(AF.scale(g,1.13,1.13,origin=(256,256)),0,0),38,origin=(256,256))
    i.f=T(Point(256,150)).coords[0]
    i.add(T(P("M256 366C176 372 128 322 138 250C142 216 160 196 154 152C178 168 188 184 192 206C204 162 184 118 210 66C216 94 226 108 238 116L276 116C288 92 290 60 280 16C324 54 336 104 328 154C340 148 348 138 352 120C386 164 390 214 380 256C366 320 326 366 256 366Z")),['amber','flame','flame','ruby','ruby'],[T(l) for l in [bow((100,268),(256,236),.1),bow((256,236),(420,220),.1),bow((120,176),(256,150),.1),bow((256,150),(400,120),.1),bow((180,330),(256,300),0),bow((256,300),(360,330),0)]])
    i.add(T(P("M256 352C206 352 172 316 180 270C186 292 196 298 206 300C204 256 212 212 222 180L290 170C306 210 314 250 306 292C320 288 328 278 334 260C340 310 312 352 256 352Z")),['gold','gold','amber'],[T(bow((150,250),(256,262),0)),T(bow((256,250),(360,230),0))])
    i.add(T(Polygon([(222,364),(222,60),(256,-20),(256,364)])),['cream','ice','steel'],[T(bow((200,130),(270,130))),T(bow((200,250),(270,250)))])
    i.add(T(Polygon([(290,364),(290,60),(256,-20),(256,364)])),['ice','sky','azure'],[T(bow((240,170),(310,170))),T(bow((240,290),(310,290)))])
    i.add(T(P("M150 340C176 356 200 352 256 352C312 352 336 356 362 340L352 382C330 396 300 392 256 392C212 392 182 396 160 382Z")),['gold','amber'],[T(bow((222,330),(222,400))),T(bow((290,330),(290,400)))])
    i.add(T(box(236,392,276,470)),['ruby','wine'],[T(bow((230,436),(282,424)))]); i.add(T(circ(256,490,28)),'gold'); return i
IC.append(flametongue())
def eldritch():
    i=Icon('spell.eldritch-blast',(172,340)); c=i.f
    def bolt(a,s,w,cols):
        g=Polygon([(80,-w),(208,-w*1.35),(226,-4),(345,-w*.8),(478,0),(322,w*.75),(298,14),(205,w*1.45),(184,20),(80,w)])
        T=lambda q:AF.translate(AF.rotate(AF.scale(q,s,1,origin=(0,0)),a,origin=(0,0)),*c)
        i.add(T(g),cols,[T(LineString([(392,-80),(260,60)]))],group='leaf')
    bolt(-10,.72,40,['lime','leaf']); bolt(-80,.68,40,['lime','leaf']); bolt(-45,.98,54,['straw','lime'])
    for a in (28,68,108,150,192,234): 
        T=lambda q:AF.translate(AF.rotate(q,a,origin=(0,0)),*c)
        i.add(T(Polygon([(100,-24),(168,4),(100,24)])),'magenta',group='purple')
    i.add(circ(*c,128),['violet','purple','violet','purple','indigo'],rays(*c,[-110,-60,-20,25,65,115,160,205]),group='purple')
    i.add(P("M58 340Q172 214 286 340Q172 466 58 340Z"),['lime','straw','lime','leaf'],rays(*c,[-130,-90,-50,50,90,130]),group='lime')
    i.add(circ(*c,46),'gold',group='lime')
    i.paint=['<path d="M172 288Q199 340 172 392Q145 340 172 288Z" fill="#0b0720"/>']; return i
IC.append(eldritch())
def missile():
    i=Icon('spell.magic-missile',(400,110))
    def dart(p0,p1,p2,w,h,cols):
        B=lambda t:((1-t)**2*p0[0]+2*t*(1-t)*p1[0]+t*t*p2[0],(1-t)**2*p0[1]+2*t*(1-t)*p1[1]+t*t*p2[1])
        n=30;up=[];dn=[]
        N=lambda t:(lambda dx,dy:(-dy/math.hypot(dx,dy),dx/math.hypot(dx,dy)))(B(t+.01)[0]-B(t-.01)[0],B(t+.01)[1]-B(t-.01)[1])
        for k in range(n+1):
            t=k/n;x,y=B(t);nx,ny=N(t);q=w*t**.8+1; up.append((x+nx*q,y+ny*q));dn.append((x-nx*q,y-ny*q))
        cuts=[]
        for t in(.45,.75):
            x,y=B(t);nx,ny=N(t); cuts.append(LineString([(x+nx*60-ny*-14,y+ny*60-nx*14),(x-nx*60,y-ny*60)]))
        i.add(Polygon(up+dn[::-1]),cols,cuts,group='azure')
        x,y=p2; nx,ny=N(.99); dx,dy=ny,-nx
        L=lambda a,b:(x+dx*a+nx*b,y+dy*a+ny*b)
        for s in(1,-1):
            i.add(Polygon([L(h*1.0,0),L(0,s*h*.44),L(-h*.36,0)]),'cream' if s==-1 else 'sky',group='ice')
    dart((22,330),(60,130),(214,86),30,108,['aqua','sky','azure'])
    dart((30,484),(180,350),(376,140),40,150,['pink','violet','purple'])
    dart((190,490),(350,470),(418,318),32,116,['aqua','sky','azure'])
    for x,y,r in((62,72,44),(456,446,42)): i.add(star(x,y,r,r*.3),'gold')
    return i
IC.append(missile())
def web():
    i=Icon('spell.web',(236,248)); cx,cy=i.f; A=[-88,-46,-4,38,82,126,170,218]; R=[236,226,254,244,228,240,214,240]
    def ring(k):
        s=''
        q=[(cx+k*r*math.cos(math.radians(a)),cy+k*r*math.sin(math.radians(a))) for a,r in zip(A,R)]
        s=f'M{q[0][0]} {q[0][1]}'
        for j in range(8):
            a,b=q[j],q[(j+1)%8]; mx,my=(a[0]+b[0])/2,(a[1]+b[1])/2; s+=f'Q{mx+(cx-mx)*.36} {my+(cy-my)*.36} {b[0]} {b[1]}'
        return P(s+'Z')
    for k,cols in((1,['azure','cobalt','purple','indigo']),(.70,['teal','azure','purple','cobalt']),(.42,['aqua','sky','violet','teal'])):
        i.add(ring(k),'navy'); 
    i.p=[]
    pal={0:['cobalt','indigo','petrol','indigo','cobalt','purple','petrol','indigo'],1:['purple','petrol','cobalt','purple','petrol','cobalt','purple','petrol'],2:['azure','violet','teal','azure','violet','teal','azure','violet']}
    for n,(k,k2) in enumerate(((1,.70),(.70,.42),(.42,0))):
        g=ring(k); g=g.difference(ring(k2)) if k2 else g
        ps=cutby(g,rays(cx,cy,A)); ps.sort(key=lambda q:math.atan2(q.centroid.y-cy,q.centroid.x-cx))
        for q,c in zip(ps,pal[n]): i.p.append((q,c,'petrol'))
    i.small=[(unary_union(trace(i.name)).buffer(3),'purple')]; i.lead='#eef2ff'; i.wi=13; return i
IC.append(web())
def shield():
    i=Icon('spell.shield',(256,214)); f=i.f
    S=P("M256 14C322 52 390 66 458 64C470 240 424 402 256 498C88 402 42 240 54 64C122 66 190 52 256 14Z")
    i.add(S,['aqua','sky','aqua','teal'],rays(*f,[-125,-90,-55,-20,18,52,90,128,162,200]))
    i.add(S.buffer(-46),['azure','cobalt','azure','cobalt','indigo'],rays(*f,[-112,-67,-22,22,67,112,157,202]))
    i.add(star(*f,150,46,4,-90),['straw','gold'],rays(*f,[0,90,180,270]),group='gold'); i.add(circ(*f,34),'cream',group='gold'); return i
IC.append(shield())
def stealth():
    i=Icon('skill.stealth',(256,300))
    H=P("M262 14C372 74 470 232 498 392C440 392 398 414 366 462L256 498L146 462C114 414 72 392 14 392C40 246 146 76 262 14Z")
    F=P("M256 140C330 184 392 280 392 356C360 390 330 420 318 470L256 500L194 470C182 420 152 390 120 356C120 280 182 184 256 140Z")
    i.add(H.difference(F),['violet','lilac','violet','purple','lilac'],[bow((256,0),(256,180)),bow((20,215),(190,262),.1),bow((492,215),(322,262),-.1),bow((0,330),(150,350),.05),bow((512,330),(362,350),-.05),bow((90,90),(226,196),.1),bow((422,90),(286,196),-.1),bow((90,470),(170,400)),bow((422,470),(342,400))],group='purple')
    i.add(P("M256 140C330 184 392 280 392 356C360 390 330 420 318 470L256 500L194 470C182 420 152 390 120 356C120 280 182 184 256 140Z"),['night','navy','night'],[bow((256,120),(256,300)),bow((100,330),(256,300),.05),bow((256,300),(412,330),.05),bow((256,300),(256,520))],group='night')
    i.add(P("M140 296C182 284 224 300 240 340C204 358 158 342 140 296Z"),'gold'); i.add(P("M372 296C330 284 288 300 272 340C308 358 354 342 372 296Z"),'gold'); return i
IC.append(stealth())
def ring():
    i=Icon('item.ring-of-protection',(256,120)); c=(256,326)
    i.add(circ(*c,172).difference(circ(*c,112)),['straw','gold','amber','gold','amber','amber','brown'],rays(*c,[-35,-5,28,60,90,120,152,185,215]),group='gold')
    G=P("M256 14C296 36 334 42 372 40C378 128 346 202 256 246C166 202 134 128 140 40C178 42 216 36 256 14Z")
    i.add(G.buffer(16),'gold',rays(256,120,[90]),group='gold')
    f=star(256,122,62,44,4,-90)
    i.add(G,['ice','sky','azure','sky','cobalt','azure','cobalt'],rays(256,122,[-90,-45,0,45,90,135,180,225]),group='azure')
    i.add(Polygon([(256,66),(310,96),(296,150),(256,182),(216,150),(202,96)]),'ice',group='azure'); return i
IC.append(ring())
def dead():
    i=Icon('spell.animate-dead',(256,270)); 
    i.add(P("M60 420C20 300 60 150 110 60C130 100 140 110 160 120C170 80 200 40 236 10C246 50 262 66 286 74C300 50 320 40 350 26C352 70 366 90 390 104C404 100 416 90 424 74C480 180 492 320 452 420Z"),['leaf','teal','emerald','petrol','emerald','moss','petrol'],rays(256,300,[-160,-128,-105,-80,-55,-28]),group='emerald')
    def fing(pts,w):
        for a,b in zip(pts,pts[1:]):
            d=math.hypot(b[0]-a[0],b[1]-a[1]); 
            i.add(unary_union([cap(*a,*b,w*.72),circ(*a,w*.5),circ(*b,w*.5)]).buffer(6).buffer(-6),'cream',group='cream'); w*=.93
    fing([(196,300),(150,214),(136,136),(150,72)],50); fing([(240,284),(226,186),(230,104),(248,42)],52)
    fing([(288,288),(304,196),(318,120),(344,64)],50); fing([(326,316),(372,246),(396,186),(416,136)],44)
    fing([(190,366),(120,330),(76,274)],48)
    i.add(P("M176 300C200 270 310 270 336 304C346 340 322 380 306 404L206 404C190 380 166 340 176 300Z"),['cream','straw','cream'],[bow((220,260),(232,420)),bow((278,260),(276,420))],group='cream')
    i.add(P("M20 492C40 430 110 396 170 402C200 380 310 376 344 404C420 392 474 436 492 492Z"),['violet','purple','indigo','purple'],rays(256,560,[-150,-120,-100,-78,-55,-30]),group='purple'); return i
IC.append(dead())
