"""python3 bake_c.py <class|all> [scene object window gems] [--draft]   --draft writes small files to tmp_c/ with the ring on top"""
import sys, os, importlib, time
D='/home/claude/design/'; sys.path[:0]=[D+'art_src',D+'art_src/classes',D+'heroic/src']
from glasslib import *
from PIL import Image
DR='--draft' in sys.argv; T=D+'tmp_c/'; A=T if DR else D+'art/'
G1,G2='#ffd98a','#b9782a'
def lights(M,tall,cx,cy,k):
    L=(getattr(M,'LIGHTS_TALL',None) or M.LIGHTS) if tall else M.LIGHTS
    return [(cx+x*k,cy+y*k,r*k,g) for x,y,r,g in L]
def opts(M): return dict(dict(ambient=.80,bloom=.5,seed=4),**getattr(M,'RENDER',{}))
def scene(c,M):
    P=Panel(760,760,4.0); clip=disc(380,380,386)
    P.add(clip,M.PALETTE['deep'],0); M.scene(P,380,380,380,clip)
    out=T+c+'_scene.png'; render(P,out,S=1.3 if DR else 3,lights=lights(M,0,380,380,1),final=1 if DR else 1536/760,**opts(M))
    im=Image.open(out).convert('RGB')
    if DR:
        r=Image.open(D+'heroic/assets/sheet-ring.png').convert('RGBA').resize((1100,960)); bg=Image.new('RGB',(1100,960),'#1d4f73'); m=Image.new('L',(1520,1520)); 
        from PIL import ImageDraw; ImageDraw.Draw(m).ellipse((8,8,1512,1512),fill=255); bg.paste(im,(170,60),m.resize((760,760)))
        r.paste((0,0,0,0),(280,735,820,870)) if 0 else None
        bg.paste(r,(0,0),r)
        o=T+c+'_object.png'
        if os.path.exists(o): q=Image.open(o).convert('RGBA').resize((600,200)); bg.paste(q,(250,696),q)
        bg.save(T+c+'_ctx.png'); bg.resize((500,436),Image.LANCZOS).save(T+c+'_small.png')
    else: im.save(A+f'scene_{c}.jpg',quality=93,subsampling=0)
def object_(c,M):
    P=Panel(600,200,3.6); M.object_(P,300,114 if c=='wizard' else 104,1.0 if c=='wizard' else .97)
    render(P,T+c+'_object.png' if DR else A+f'object_{c}.png',S=1.5 if DR else 3,lights=getattr(M,'OBJ_LIGHTS',[(300,114,160,.25)]),ambient=.95,bloom=.18,seed=7,shadow=9 if c=='wizard' else 5,final=1 if DR else 2)
def arch_(w,h,pad):
    cx=w/2+pad; x0,x1,yb=pad,pad+w,pad+h; rise=250
    return lambda k:poly((x0+k,yb-k),(x0+k,pad+rise),((x0+k,pad+rise*.45),(cx-w*.2,pad+rise*.12+k*.5),(cx,pad+k*1.25)),((cx+w*.2,pad+rise*.12+k*.5),(x1-k,pad+rise*.45),(x1-k,pad+rise)),(x1-k,yb-k))
def window(c,M):
    w,h,pad=430,890,16; W,H=462,922; P=Panel(W,H,3.6); arch=arch_(w,h,pad); cx=231; p=M.PALETTE
    P.add(arch(0),G2); P.add(arch(4),'#ffd36b'); F=arch(9); bead=getattr(M,'BEADS',[p['accent'],p['main'],p['light'],p['deep']])
    for i in range(40):
        for s in(0,1): P.add(F.difference(arch(34)).intersection(box(pad+s*w/2,pad+i*23,pad+(s+1)*w/2,pad+i*23+23)),bead[i%4],2.6)
    P.add(arch(33),G2); I=arch(39); P.add(I,p['deep'],0); cy,R=getattr(M,'WINDOW',(340,285)); M.scene(P,cx,cy,R,I)
    if hasattr(M,'foot'): M.foot(P,cx,I,arch)
    else:
        P.add(box(0,762,W,H),p['deep'],clip=I)
        for i in range(12): P.add(wedge(cx,846,0,330,180+i*15,195+i*15).intersection(box(0,766,W,H)),mix(p['deep'],[p['main'],p['light'],p['deep']][i%3],.55),clip=I)
        P.add(box(0,758,W,767),G2,clip=I); M.object_(P,cx,824,.62)
    render(P,(T+c+'_window.png') if DR else A+f'window_{c}.png',S=1.2 if DR else 3,lights=lights(M,1,cx,cy,R/380)+[(cx,830,120,.25)],seed=11,shadow=10,final=1 if DR else 2,**{k:v for k,v in opts(M).items() if k!='seed'})
def gems(c,M):
    g=dict(dict(r0=M.PALETTE['deep'],r1=M.PALETTE['main'],core=mix(M.PALETTE['deep'],'#000000',.15),p0=M.PALETTE['main'],p1=M.PALETTE['light'],pcore=M.PALETTE['deep'],pip=M.PALETTE['light'],rim=(G2,'#f2bd4e','#c98a35')),**getattr(M,'GEMS',{}))
    def roundel(name,r,c0,c1,c2,rimc,seed,prime):
        w=2*r+(60 if prime else 36); C=w/2; P=Panel(w,w,2.6)
        if prime:
            for i in range(16): a=i*22.5; P.add(Polygon([pol(C,C,r-6,a-8),pol(C,C,r+(16 if i%2==0 else 8),a),pol(C,C,r-6,a+8)]),'#f2bd4e' if i%2==0 else '#fff0c4')
        P.add(disc(C,C,r),rimc[0])
        for i in range(24): P.add(wedge(C,C,r*.875,r*.965,i*15,i*15+15),rimc[1+i%2],1.6)
        for i in range(16): P.add(wedge(C,C,r*.66,r*.86,i*22.5,i*22.5+22.5),mix(c0,c1,.25+.5*(i%2)))
        P.add(disc(C,C,r*.70),c2); render(P,A+name,S=3,lights=[(C*.8,C*.7,r*.7,.3)],ambient=.9,bloom=.2,seed=seed,shadow=7,final=2)
    roundel(f'round_{c}.png',74,g['r0'],g['r1'],g['core'],g['rim'],4,False); roundel(f'prime_{c}.png',98,g['p0'],g['p1'],g['pcore'],(G2,'#ffe3a0','#f2bd4e'),6,True)
    P=Panel(60,60,2); P.add(disc(30,30,24),'#f2bd4e')
    a,b=g.get('chip',(M.PALETTE['main'],mix(M.PALETTE['main'],M.PALETTE['deep'],.5)))
    for i in range(8): P.add(wedge(30,30,0,20,i*45,i*45+45),a if i%2 else b,0)
    P.add(ring(30,30,21.5,20.5),G2,1.2); render(P,A+f'chip_{c}.png',S=4,lights=[(22,20,18,.3)],ambient=.9,bloom=.2,seed=2,final=2)
    P=Panel(44,56,2.4); x,y=22,26; q=g['pip']
    P.add(Polygon([(x,2),(x+17,y),(x,50),(x-17,y)]).buffer(1.5),'#f2bd4e')
    for d,yy,col in ((-14,5,mix(q,'#ffffff',.6)),(14,5,q),(-14,47,mix(q,'#000000',.22)),(14,47,mix(q,'#000000',.48))): P.add(Polygon([(x,yy),(x+d,y),(x,y)]),col,1.6)
    render(P,A+f'pip_{c}.png',S=4,lights=[(16,16,14,.4)],ambient=1,bloom=.2,seed=2,final=2)
if __name__=='__main__':
    a=[x for x in sys.argv[1:] if x[:2]!='--']; cs=['rogue','sorcerer','warlock','wizard'] if a[0]=='all' else a[0].split(',')
    for c in cs:
        M=importlib.import_module(c); t=time.time()
        for w in a[1:] or ['object_','scene','window','gems']: globals()[{'object':'object_'}.get(w,w)](c,M)
        print(c,round(time.time()-t,1),'s')
