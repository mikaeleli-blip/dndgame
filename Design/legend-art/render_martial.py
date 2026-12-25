"""python render_martial.py <class> [scale=2] [what,what] [outdir]   what: scene object window round prime chip pip"""
import sys,os; sys.path[:0]=['/home/claude/design/art_src/classes','/home/claude/design/heroic/src']
from _martial import *
import importlib
MED={ # medallions: ring pair, core (dark, for pale numbers), prime pair, prime core, chip pair, pip facets
'fighter':(('#33505f','#6d8f9f'),'#1b2c39',('#a82a2a','#e2694a'),'#5a1a1c',('#4d6675','#33505f'),('#ffc2a8','#ea6a50','#cc3f34','#8d2222')),
'monk':(('#8a3a10','#d9791f'),'#4f1d0a',('#e58a25','#ffcb62'),'#6a270a',('#b9560f','#96400c'),('#ffe9ac','#f7ae45','#dd7a20','#9c430d')),
'paladin':(('#1d5796','#5aa5da'),'#0f2f5a',('#3f8fd0','#bfe2f2'),'#143f7a',('#2a6fb5','#1d5796'),('#ffffff','#8fcdf0','#4a9bd6','#1d5796')),
'ranger':(('#1d5a4c','#4f9f7e'),'#0f332f',('#3f9a68','#c5d96a'),'#184838',('#2a7a63','#1d5f4e'),('#e6f7c0','#86cf95','#3f9a78','#1d5a4c'))}
def roundel(out,r,c0,c1,c2,rimc,seed,S,prime=False):
    w=2*r+(60 if prime else 36); c=w/2; P=Panel(w,w,2.6)
    if prime:
        for i in range(16): a=i*22.5; P.add(Polygon([pol(c,c,r-6,a-8),pol(c,c,r+(16 if i%2==0 else 8),a),pol(c,c,r-6,a+8)]),BR1 if i%2==0 else '#fff0c4')
    P.add(disc(c,c,r),rimc[0])
    for i in range(24): P.add(wedge(c,c,r*.875,r*.965,i*15,i*15+15),rimc[1+i%2],1.6)
    for i in range(16): P.add(wedge(c,c,r*.66,r*.86,i*22.5,i*22.5+22.5),mix(c0,c1,.2+.6*(i%2)))
    P.add(disc(c,c,r*.70),c2)
    render(P,out,S=S,lights=[(c*.8,c*.7,r*.7,.3)],ambient=.9,bloom=.2,seed=seed,shadow=7,final=2)
def window(M,out,S,final):
    W,H=462,922; w,h,pad=430,890,16; P=Panel(W,H,3.4); cx=W/2; x0,x1,yb=pad,pad+w,pad+h; rise=250; q=M.PALETTE
    arch=lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.2,pad+rise*.12+k*.5),(cx,pad+k*1.25)),((cx+w*.2,pad+rise*.12+k*.5),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
    P.add(arch(0),BR2); P.add(arch(4),BR1); F=arch(9)
    for i in range(40):
        for s in(0,1): P.add(F.difference(arch(34)).intersection(box(x0+s*w/2,pad+i*23,x0+(s+1)*w/2,pad+i*23+23)),[BR1,q['main'],q['light'],q['accent']][i%4],2.6)
    P.add(arch(33),BR2); k=.80; cy=432; I=arch(39)
    M.scene(P,cx,cy,380*k,I); M.object_(P,cx,832,getattr(M,'WIN_OBJ',.63))
    P.add(arch(33).difference(arch(38)),BR2,2.4)
    render(P,out,S=S,lights=[(cx+(a-380)*k,cy+(b-380)*k,r*k,g) for a,b,r,g in M.LIGHTS]+[(cx,830,110,.22)],ambient=getattr(M,'AMB',.80),bloom=.5,seed=11,shadow=10,final=final)
def main(n,S=2.,what=None,out='/home/claude/design/art/',hi=True):
    M=importlib.import_module(n); r0,c2,r1,c3,ch,pp=MED[n]; what=what or 'scene object window round prime chip pip'.split()
    os.makedirs(out,exist_ok=True); f=lambda k,e='png':f'{out}/{k}_{n}.{e}'
    if 'scene' in what:
        P=Panel(760,760,3.8); M.scene(P,380,380,380,box(-5,-5,765,765)); t=f'/home/claude/design/tmp_b/_{n}_scene.png'
        render(P,t,S=S,lights=M.LIGHTS,ambient=getattr(M,'AMB',.80),bloom=.55,seed=4,final=1536/760 if hi else 1)
        Image.open(t).convert('RGB').save(f('scene','jpg'),quality=94,subsampling=0)
    if 'object' in what:
        P=Panel(600,200,3.2); M.object_(P,300,114,1.); render(P,f('object'),S=S,lights=[(300,100,170,.22)],ambient=.92,bloom=.16,seed=7,shadow=9,final=2 if hi else 1)
    if 'window' in what: window(M,f('window'),S,2 if hi else 1)
    if 'round' in what: roundel(f('round'),74,*r0,c2,(BR2,BR1,'#c98a35'),4,max(S,2),False)
    if 'prime' in what: roundel(f('prime'),98,*r1,c3,(BR2,BR3,BR1),6,max(S,2),True)
    if 'chip' in what:
        c=30; P=Panel(60,60,2); P.add(disc(c,c,24),BR1)
        for i in range(8): P.add(wedge(c,c,0,20,i*45,i*45+45),mix(ch[i%2],'#0b161c',.28),0)
        P.add(ring(c,c,21.5,20.5),BR2,1.2); render(P,f('chip'),S=4,lights=[(22,20,18,.3)],ambient=.9,bloom=.2,seed=2,final=2)
    if 'pip' in what:
        P=Panel(44,56,2.4); x,y=22,26; P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),BR1)
        for g,k in zip(([(x,5),(x-14,y),(x,y)],[(x,5),(x+14,y),(x,y)],[(x,47),(x-14,y),(x,y)],[(x,47),(x+14,y),(x,y)]),pp): P.add(Polygon(g),k,1.6)
        render(P,f('pip'),S=4,lights=[(16,16,14,.4)],ambient=1,bloom=.2,seed=2,final=2)
if __name__=='__main__':
    a=sys.argv; main(a[1],float(a[2]) if len(a)>2 else 3,a[3].split(',') if len(a)>3 and a[3]!='all' else None,a[4] if len(a)>4 else '/home/claude/design/art/',len(a)<5)
