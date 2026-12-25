from icons import ic
from classes import C,HEIGHTS,XS,W_
css=open('common.css').read()
def A(x,y,w,html,st='',cls=''): return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;{st}">{html}</div>'
o=['<img src="assets/class-bg.png" style="left:0;top:0">','<img src="assets/class-parchment.png" style="left:1140px;top:0">']
for i,(n,h) in enumerate(zip(C,HEIGHTS)):
    sel=n=='Wizard'
    o.append(f'<img src="assets/lancet-{n.lower()}.png" style="left:{XS[i]-8}px;top:{898-h}px;width:{W_+16}px;{"" if sel else "opacity:.9"}">')
o.append('<img src="assets/sill.png" style="left:0;top:902px;width:1920px">')
for i,n in enumerate(C): o.append(A(XS[i]-6,912,W_+12,n,'','ln'+(' on' if n=='Wizard' else '')))
o.append('<img src="assets/window-wizard.png" style="left:969px;top:0;width:462px">')
o.append(A(40,22,164,'<img src="assets/plaque-btn.png"><span>‹ Characters</span>','','btn'))
o.append(A(48,88,600,'Choose your class','','ct'))
o.append(A(40,112,760,'Wizard','','big'))
o.append(A(52,352,420,'Magic as a science. You bend the world with formulas you copied into your own spellbook, and every page you add makes you stronger.','','ds'))
X=1462;W=414
o.append(A(1754,22,116,'<img src="assets/plaque-btn.png" style="width:116px;height:42px"><span>Close</span>','','btn'))
o.append(A(X,64,W,'<div class="f he"><div><span class="n">d6</span><i>hit die</i></div><div><span class="n">6</span><i>+ Con modifier<br>hit points at level 1</i></div></div>'))
o.append(A(X,152,W,'<b>Casts with</b> Intelligence<br><b>Saves</b> Intelligence, Wisdom<br><b>Weapons</b> daggers, darts, slings, quarterstaffs, light crossbows<br><b>Armor</b> none','','pr'))
o.append(A(X,284,W,'<h2>At level 1<u></u></h2>'))
o.append(A(X,340,W,f'<div class="ft"><div class="chip"><img src="assets/chip.png">{ic("fire-spell-cast")}</div><div><b>Spellcasting</b>Your spellbook starts with six level 1 spells. You choose them, and three cantrips, in the Spells step.</div></div><div class="ft"><div class="chip"><img src="assets/chip.png">{ic("hourglass")}</div><div><b>Arcane Recovery</b>Once per day, when you finish a short rest, you regain spell slots worth half your wizard level, rounded up.</div></div>'))
o.append(A(X,562,W,'<h2>Skills<u></u><span class="ch">2 of 2 chosen</span></h2>'))
sk=[('Arcana','Int',1),('History','Int',0),('Insight','Wis',0),('Investigation','Int',1),('Medicine','Wis',0),('Religion','Int',0)]
for k,(n,a,on) in enumerate(sk):
    o.append(A(X+(k%2)*212-4,626+(k//2)*66,206,f'<img src="assets/skill{"-on" if on else ""}.png"><span class="t">{n}</span><span class="ab">{a}</span>','','so'+(' on' if on else '')))
o.append(A(X,834,W,'Choose two. As a wizard you add your proficiency bonus of +2 to checks with these skills.','','pr nt'))
st=['Race','Class','Abilities','Background','Equipment','Spells','Bio','Review']
o.append(A(40,1016,116,'<img src="assets/plaque-btn.png" style="width:116px;height:42px"><span>‹ Race</span>','','btn'))
for i,s in enumerate(st):
    x=330+i*150; o.append(f'<img src="assets/pip-{"done" if i==0 else "now" if i==1 else "todo"}.png" style="left:{x}px;top:{1008 if i==1 else 1012}px;width:{36 if i==1 else 30}px">')
    o.append(A(x+(42 if i==1 else 36),1016,110,s,'','st'+(' on' if i==1 else ' dn' if i==0 else '')))
o.append(A(1676,1008,196,'<img src="assets/plaque-next.png"><span>Next: Abilities ›</span>','','btn nx'))
css+='''
.btn{font:700 17px/41px A;color:#fff3d2;text-align:center;height:42px}.btn img{left:0;top:0;width:100%}.btn span{position:relative}
.nx{font:800 21px/55px G;color:#2a1f4b;height:56px}
.ct{font:600 34px/40px G;color:#ffd98a}.big{font:900 226px/220px G;color:#fff0c8;letter-spacing:-4px}.ds{font-size:20px;line-height:26px;color:#e3ecea}
.ln{font:600 18px/26px G;color:#efe3c2;text-align:center}.ln.on{color:#ffd36b;font-weight:800;font-size:20px}
h2{font-size:42px;display:flex;align-items:center}h2 u{flex:1;height:2px;background:#3f3357;opacity:.35;margin:8px 0 0 16px}
.pr{font-size:18px;line-height:25px}.nt{font-size:17px;line-height:22px}
.he>div{display:flex;align-items:center;margin-right:34px}.he .n{font:900 84px/84px G;color:#a3372f;margin-right:10px}.he i{font:500 18px/20px A}
.ft{display:flex;margin-bottom:12px;font-size:18px;line-height:23px}.ft b{display:block;font:800 25px/27px G;color:#2b2466}
.chip{position:relative;width:46px;height:46px;margin:2px 14px 0 -4px;flex:none}.chip img{width:56px;left:-5px;top:-5px}.chip .i{position:absolute;left:9px;top:9px;font-size:28px;color:#fff3d2}
.ch{font:700 18px/30px A;color:#17606f;margin:8px 0 0 14px}
.so{height:58px}.so img{left:0;top:0;width:206px}.so span{position:absolute;line-height:57px}.so .t{left:29px;font:800 21.5px/56px G;color:#2b2466}.so .ab{right:28px;font-size:16.5px;color:#3c3560}.so.on .t{color:#fff3d2}.so.on .ab{color:#ffd98a}
.st{font:600 20px/30px G;color:#b9cdd0}.st.on{font:800 25px/30px G;color:#ffd36b}.st.dn{color:#efe3c2}
'''
open('../class.html','w').write(f'<!doctype html><meta charset=utf-8><style>{css}</style><body>'+''.join(o))
