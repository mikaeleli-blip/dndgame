"""python3 run.py bNN [names...]    draws and bakes a batch -> sheet_bNN.png (20 per page: _2, _3); with names only those -> sheet_bNN_some.png
python3 run.py look name [k=v ..]  numbered parts and grid of the old silhouette -> look_<name>.png (k=v: tilt=20 bold=6 bridge=8 invert=1)
python3 run.py parts              every shared piece with its name -> sheet_parts.png"""
import sys,os,importlib.util,traceback,time
H=os.path.dirname(os.path.abspath(__file__))+'/'; sys.path.insert(0,H); sys.dont_write_bytecode=True
import glass
from sheet import bake,sheet,shots
def load(b):
    s=importlib.util.spec_from_file_location(b,f'{H}batches/{b}.py'); m=importlib.util.module_from_spec(s); s.loader.exec_module(m); return m
def draw(items,tag,per=20):
    B=H+'test/' if tag.split('_')[0] in('parts','examples','demo') else H   # trials never touch the real icons
    os.makedirs(B+'svg',exist_ok=True); ok=[];note={};old=[]
    for n,f in items:
        try:
            glass.TRACED.clear(); ic=f() if callable(f) else f; old+=[n+' '+x for x in sorted(glass.TRACED|({ic.old} if hasattr(ic,'old') else set()))]
            ic.name=n
            ic.keep=getattr(ic,'keep',False)
            if not ic.keep: ic.fit()
            w=[] if ic.keep else ic.lint(); sys.modules[type(ic).__module__].render(ic,B+'svg'); ok.append(n)
            if w and not ic.keep: note[n]=w; print(f'  {n}: '+'; '.join(w))
        except Exception: print('FAILED',n); traceback.print_exc(limit=-3)
    if not tag.endswith('_some'): open(f'{H}traced_{tag}.txt','w').write('\n'.join(old)+'\n')
    if ok: bake(ok,B+'svg/',B+'big/',B+'small/'); print(len(ok),'of',len(items),'icons ->',*sheet(ok,f'{H}sheet_{tag}.png',per,note,B))
def look(n,kv):
    from PIL import Image,ImageDraw
    from sheet import F
    kv={k:float(v) for k,v in(x.split('=') for x in kv)}; kv['invert']=bool(kv.get('invert',0)); ps=glass.silhouette(n,**kv)
    im=Image.new('RGB',(1024,1024),(12,30,46)); d=ImageDraw.Draw(im); col=['#58b6f4','#ffc93c','#a4ee48','#ff6d78','#9258f0','#22a9b0','#ff9d1c','#cdb0ff']
    for i,p in enumerate(ps):
        d.polygon([(x*2,y*2) for x,y in p.exterior.coords],fill=col[i%8])
        for r in p.interiors: d.polygon([(x*2,y*2) for x,y in r.coords],fill=(12,30,46))
    for v in range(0,512,50): d.line([(v*2,0),(v*2,1024)],fill='#5a6a80'); d.line([(0,v*2),(1024,v*2)],fill='#5a6a80'); d.text((v*2+3,2),str(v),font=F(16),fill='white'); d.text((2,v*2+3),str(v),font=F(16),fill='white')
    for i,p in enumerate(ps[:40]):
        x,y=p.representative_point().coords[0]; t=str(i); d.rectangle([x*2-4,y*2-2,x*2+12*len(t)+4,y*2+24],fill='black'); d.text((x*2,y*2),t,font=F(20),fill='white')
    for i,p in enumerate(glass.holes(ps)[:30]): x,y=p.representative_point().coords[0]; t='h%d'%i; d.rectangle([x*2-3,y*2-2,x*2+12*len(t)+4,y*2+22],fill='white'); d.text((x*2,y*2),t,font=F(18),fill='black')
    im.save(f'{H}look_{n}.png'); print(len(ps),'parts ->',f'{H}look_{n}.png')
if __name__=='__main__':
    t=time.time(); a=sys.argv[1:]
    if not a: sys.exit(__doc__)
    if a[0]=='look': look(a[1],a[2:])
    elif a[0]=='parts':
        import parts; from glass import Icon
        def one(n): i=Icon(n); i.put(getattr(parts,n)()); return i
        draw([(n,lambda n=n:one(n)) for n in parts.ALL if len(a)<2 or n in a[1:]],'parts')
    else:
        m=load(a[0]); bad=[n for n in a[1:] if n not in m.ICONS]
        if bad: print('not in the batch:',*bad)
        draw([(n,f) for n,f in m.ICONS.items() if len(a)==1 or n in a[1:]],a[0]+('_some' if len(a)>1 else ''))
    print(f'{time.time()-t:.1f} s')
