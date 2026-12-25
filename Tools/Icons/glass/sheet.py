"""python3 sheet.py <file with icon names | batch name> <out.png>   (pictures must be baked first, run.py does it)
bake(names): Chromium turns svg/<name>.svg into big/<name>.png (192) and small/<name>.png (64), all in one browser page"""
import sys,os,io,glob,base64,math
from PIL import Image,ImageDraw,ImageFont
H=os.path.dirname(os.path.abspath(__file__))+'/'; OLD=H+'yardstick/'
def shots(files,px):
    from playwright.sync_api import sync_playwright
    out=[];N=10
    with sync_playwright() as p:
        b=p.chromium.launch(); g=b.new_page(viewport={'width':N*px,'height':600})
        for k in range(0,len(files),60):
            fs=files[k:k+60]; h=''.join(f'<img width={px} height={px} style="float:left" src="data:image/svg+xml;base64,{base64.b64encode(open(f,"rb").read()).decode()}">' for f in fs)
            g.set_content(f'<body style="margin:0;background:transparent">{h}</body>'); g.wait_for_function('[...document.images].every(i=>i.complete)')
            im=Image.open(io.BytesIO(g.screenshot(full_page=True,omit_background=True))).convert('RGBA')
            out+=[im.crop((i%N*px,i//N*px,i%N*px+px,i//N*px+px)) for i in range(len(fs))]
        b.close()
    return out
def bake(names,src=H+'svg/',big=H+'big/',small=H+'small/'):
    if isinstance(names,str): names=[names]
    for d in(big,small): os.makedirs(d,exist_ok=True)
    ims=shots([f'{src}{n}.svg' for n in names],192); sm=shots([f'{src}{n}.small.svg' for n in names],64)
    for n,a,b in zip(names,ims,sm): a.save(f'{big}{n}.png',compress_level=3); b.save(f'{small}{n}.png')
def yard():
    d=H+'approved/'
    if not glob.glob(d+'big/*.png'): bake([os.path.basename(f)[:-4] for f in sorted(glob.glob(OLD+'*.svg')) if '.small' not in f],OLD,d+'big/',d+'small/')
    return sorted(glob.glob(d+'big/*.png'))
F=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s) if os.path.exists('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf') else ImageFont.load_default(s)
def disc(im,x,y,r):
    k=4; d=Image.new('RGBA',(2*r*k,2*r*k)); q=ImageDraw.Draw(d)
    for i in range(30): t=i/29; q.ellipse([i*r*k/40,i*r*k/40,2*r*k-i*r*k/40,2*r*k-i*r*k/40],fill=tuple(int(a+(b-a)*t) for a,b in zip((24,14,70),(62,32,140)))+(255,))
    im.alpha_composite(d.resize((2*r,2*r),Image.LANCZOS),(x-r,y-r))
def sheet(names,out,per=20,note=None,base=H):
    Y=yard(); f=F(13); outs=[]
    for pg in range(0,len(names),per):
        ns=names[pg:pg+per]; W=5*250; im=Image.new('RGBA',(W,100+math.ceil(len(ns)/5)*236),(12,30,46,255)); d=ImageDraw.Draw(im)
        for i,p in enumerate(Y): im.alpha_composite(Image.open(p).resize((74,74),Image.LANCZOS),(4+i*78,6))
        d.text((6,82),'^ approved: the yardstick',font=F(11),fill=(255,243,210))
        for i,n in enumerate(ns):
            x,y=i%5*250,100+i//5*236; b=Image.open(f'{base}big/{n}.png').convert('RGBA'); s=Image.open(f'{base}small/{n}.png').convert('RGBA')
            im.alpha_composite(b.resize((150,150),Image.LANCZOS),(x+8,y)); disc(im,x+206,y+44,37); im.alpha_composite(b.resize((54,54),Image.LANCZOS),(x+179,y+17))
            d.rectangle([x+164,y+92,x+246,y+146],fill=(236,224,190)); im.alpha_composite(s.resize((26,26),Image.LANCZOS),(x+172,y+106)); im.alpha_composite(s.resize((21,21),Image.LANCZOS),(x+212,y+109))
            d.text((x+8,y+154),n,font=f,fill=(255,243,210))
            for j,w in enumerate((note or {}).get(n,[])[:3]): d.text((x+8,y+172+j*15),'! '+w,font=F(11),fill=(255,150,110))
        o=out if pg==0 else out[:-4]+f'_{pg//per+1}.png'; im.convert('RGB').save(o,compress_level=3); outs.append(o)
    return outs
if __name__=='__main__':
    a=sys.argv[1]
    if os.path.exists(a): ns=[l.split('|')[0].strip() for l in open(a) if l.strip()]
    else:
        import run; ns=list(run.load(a).ICONS)
    miss=[n for n in ns if not os.path.exists(f'{H}big/{n}.png')]
    if miss: print('not baked yet:',*miss)
    print(*sheet([n for n in ns if n not in miss],sys.argv[2]))
