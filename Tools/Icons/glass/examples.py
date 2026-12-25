"""draws examples.png from batches/examples.py (run `python3 run.py examples` first)"""
from sheet import F,disc,H
from PIL import Image,ImageDraw
T=[('Fill the box, tilt long things','straight, small','tilted, fills 92%'),('Light and deep panes, a hot spot','one flat colour','3-6 tones, light upper left'),('People move','pictogram doll','figure() in a pose'),('Pale rim on dark subjects','sinks into the disc','lilac rim, gold eyes'),('Leads follow the form','random cracks','few calm leads'),('No disc or frame behind','frame steals the size','the thing itself')]
im=Image.new('RGBA',(1200,640),(12,30,46,255));d=ImageDraw.Draw(im)
for i,(t,b,g) in enumerate(T):
    x,y=i%3*400,i//3*320; d.text((x+12,y+8),f'{i+1}. {t}',font=F(16),fill=(255,243,210))
    for j,(k,c,l) in enumerate((('bad',(255,110,110),b),('good',(140,230,120),g))):
        a=Image.open(f'{H}test/big/{k}{i+1}.png'); X=x+10+j*195; im.alpha_composite(a.resize((176,176)),(X,y+36)); disc(im,X+40,y+262,34); im.alpha_composite(a.resize((54,54),Image.LANCZOS),(X+13,y+235)); d.text((X+82,y+232),"DON'T" if j==0 else 'DO',font=F(17),fill=c); d.text((X+4,y+298),l,font=F(12),fill=c)
im.convert('RGB').save(H+'examples.png')
