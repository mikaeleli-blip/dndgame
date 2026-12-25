"""Wizard: the approved moon, star, elven spires, sea and open book (ported from heroic/src/scene.py and classes.py)."""
from glasslib import *
from kit_c import Local
import scene as S
PALETTE=dict(deep='#1a2268',main='#3440a8',light='#5f58cf',accent='#f2bd4e',ink='#2a2358')
LIGHTS=[(0,-78,105,.40),(0,-78,320,.22),(0,200,180,.42)]
LIGHTS_TALL=[(0,-78,129,.38),(0,-78,364,.25)]
RENDER=dict(ambient=.80,bloom=.55)
WINDOW=(357.5,251)
BEADS=['#f2bd4e','#3440a8','#5f58cf','#2f8798']
GEMS=dict(r0='#2b3aa0',r1='#5a3f9c',core='#171d4e',p0='#6d49c9',p1='#c0639a',pcore='#2a1f6b',pip='#8f7bf0',chip=('#4a45b0','#3a3596'))

def moon(P,x,y,r):
    """approved moon; the crescent keeps its warm and cool panes instead of burning out"""
    for i in range(16):
        L=r*(2.05 if i%2==0 else 1.62); a=i*22.5
        P.add(Polygon([pol(x,y,r*.9,a-4.6),pol(x,y,L,a),pol(x,y,r*.9,a+4.6)]),'#ffd982' if i%2==0 else '#f1a765')
    P.add(disc(x,y,r*1.06),S.GOLD); P.add(disc(x,y,r*.95),'#27307f'); X,Y=x+r*.34,y-r*.10
    for i in range(12): P.add(disc(x,y,r*.95).intersection(wedge(X,Y,0,r*.74,i*30,i*30+30)),['#27307f','#2e3a92','#232a72'][i%3],2.2)
    cr=disc(x,y,r*.95).difference(disc(X,Y,r*.74)); o=ring(x,y,r,r*.66)
    for i in range(9):
        a=20+i*36; w=cr.intersection(wedge(x,y,0,r*1.2,a,a+36)); c=['#ecdcae','#e2c98f','#e6dfcb'][i%3]
        P.add(w.intersection(o),c); P.add(w.difference(o),mix(c,'#d9b06a',.45))
    for a,q,s in ((150,.79,.075),(196,.80,.10),(236,.80,.06),(118,.80,.06),(172,.52,.06)): P.add(disc(*pol(x,y,r*q,a),r*s).intersection(cr),'#cfae74',0)
    P.star2(X,Y,r*.60,r*.17,8,'#fff3cc','#f0b850',lead=2.4); P.star2(X,Y,r*.30,r*.12,4,'#8fe3e6','#3aa5bd',rot=-45,lead=2); P.add(disc(X,Y,r*.08),'#fffdf0')

def scene(P,cx,cy,R,clip):
    b=clip.bounds; tall=(b[3]-b[1])>1.4*(b[2]-b[0]); my=cy-78*R/380
    if tall:
        col=lambda x,y,i,k:mix(ramp(S.SKY,(y-60)/560),'#ffffff' if (k*5+i)%7==0 else '#1b2272',.16 if (k+i)%2 else .05)
        S.polar_sky(P,cx,my,[0,112,160,212,270,340,430,540,700],[16]+[24]*7,col,clip=clip); moon(P,cx,my,99)
        for a,r in ((-90,216),(-128,212),(-52,212),(-160,196),(-20,196)): P.star2(*pol(cx,my,r,a),17,6,4,'#fff3cc','#f0b54a',lead=1.6)
        S.world(P,cx,644,310,clip,1.0,.92); return
    def inner(x,y,i,k): t=(y-(cy-372))/744*1.42; return mix(ramp(S.SKY,t),'#ffffff' if (k*5+i)%7==0 else '#1b2272',.16 if (k+i)%2 else .05)
    S.polar_sky(P,cx,my,[0,150,205,262,325,400,520],[16]+[32]*5,inner,clip=clip); moon(P,cx,my,150)
    er=ring(cx,cy-20,298,280).intersection(clip)
    for i in range(36): P.add(er.intersection(wedge(cx,cy-20,0,400,i*10,i*10+10)),S.GOLD if i%2 else '#3f86b5',3)
    for a,s in ((-158,17),(-22,14),(-118,10),(-62,12)):
        x,y=pol(cx,cy-20,289,a); P.add(disc(x,y,s*1.5),'#1f2a78'); P.star2(x,y,s*1.4,s*.55,4,'#fff3cc','#f0b54a',lead=1.6)
    S.world(P,cx,cy+218,376,clip,1.12)

def object_(P,x,y,s): S.book(P,x,y-0,1.06*s)

def foot(P,cx,I,arch):
    P.add(box(0,762,500,930),'#1a2f6a',clip=I)
    for i in range(12): P.add(wedge(cx,840,0,330,180+i*15,195+i*15).intersection(box(0,762,500,930)),['#22407f','#2b3a96','#1f5a80'][i%3],clip=I)
    for m in (1,-1):
        pts=bez((cx+m*20,890),(cx+m*150,880),(cx+m*165,840),(cx+m*158,770))
        for t,L,an in ((.45,56,-20),(.6,60,-70),(.6,46,10),(.78,54,-100),(.8,46,-30),(.97,54,-86)):
            x,y=pts[int(t*24)]; a=an if m==1 else 180-an; g,q=leaf(x,y,L,L*.42,a,.1*m); P.add(g,'#9be0c8',clip=arch(12)); P.add(q,'#2f938c',clip=arch(12))
        P.add(taper(pts,8,3),'#f3ead0',clip=I)
    S.book(P,cx,838,.80)
