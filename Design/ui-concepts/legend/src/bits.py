"""small slide parts: skill plates, step gems, sill, next plaque"""
from glasslib import *
A='../assets/'; G1,G2='#ffd36b','#b9782a'
def plate(nm,w,h,rim,f,seed=2,facet=None):
    P=Panel(w,h,2.4); H=lambda k:Polygon([(4+k*1.6,h/2),(18+k*.4,5+k),(w-18-k*.4,5+k),(w-4-k*1.6,h/2),(w-18-k*.4,h-5-k),(18+k*.4,h-5-k)])
    P.add(H(0),rim); I=H(3.4)
    if facet:
        P.add(I,f)
        for m in (0,1):
            P.add(Polygon([(0,h/2),(22,0),(22,h)]) .intersection(I) if m==0 else Polygon([(w,h/2),(w-22,0),(w-22,h)]).intersection(I),facet)
    else: P.add(I,f)
    render(P,A+nm+'.png',S=4,ambient=1,bloom=.12,seed=seed,final=2,jit=0,tex=.5)
plate('skill',206,58,'#8f7f63','#efe3c2'); plate('skill-on',206,58,'#f2bd4e','#3a35a0',facet='#7a55c8'); plate('plaque-next',196,56,'#fff0c4','#f7cd6a')
for nm,c in (('done',['#c8f2ea','#6fd0cf','#2f8798','#1d5f73']),('now',['#fff6d8','#ffd36b','#e59a3a','#b9702a']),('todo',['#27475a','#1d3a4c','#18303f','#122734'])):
    P=Panel(44,56,2.4); x,y=22,26; P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),'#ffe3a0' if nm=='now' else '#a8843f' if nm=='done' else '#5a6d70')
    for q,k in zip(([(x,5),(x-14,y),(x,y)],[(x,5),(x+14,y),(x,y)],[(x,47),(x-14,y),(x,y)],[(x,47),(x+14,y),(x,y)]),c): P.add(Polygon(q),k,1.6)
    render(P,A+f'pip-{nm}.png',S=4,lights=[(16,16,14,.3)],ambient=1,bloom=.2,seed=2,final=2)
P=Panel(1920,44,2.6); P.add(box(-5,3,1925,41),'#0f3042'); P.add(box(-5,2,1925,7),G2); P.add(box(-5,38,1925,41.5),G2)
render(P,A+'sill.png',S=2,ambient=1,bloom=.1,seed=2,jit=0)
