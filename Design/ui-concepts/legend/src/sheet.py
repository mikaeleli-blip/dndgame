from icons import ic
import math
css=open('common.css').read()
def A(x,y,w,html,st='',cls=''): return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;{st}">{html}</div>'
o=[]
o.append('<img src="assets/sheet-scene.png" style="left:0;top:0;width:1920px;height:1080px">')
o.append('<img src="assets/sheet-shade.png" style="left:0;top:0;width:1920px;height:1080px">')
o.append('<img src="assets/wing-l.png" style="left:0;top:0"><img src="assets/wing-r.png" style="left:1140px;top:0">')
o.append('<img src="assets/sheet-ring.png" style="left:410px;top:-36px">')
# abilities as planets on the ring
CX,CY,R=960,404,392
ab=[('Strength','−1','8','−1',0,214),('Dexterity','+3','16','+3',0,180),('Constitution','+1','13','+1',0,146),
    ('Intelligence','+3','16','+5',1,-33),('Wisdom','+1','12','+3',1,2),('Charisma','+0','10','+0',0,34)]
for n,m,s,sv,pr,an in ab:
    x=CX+R*math.cos(math.radians(an)); y=CY+R*math.sin(math.radians(an)); big=n=='Intelligence'
    im,w=('round-prime.png',256) if big else ('round.png',184)
    o.append(f'<img src="assets/{im}" style="left:{x-w/2:.0f}px;top:{y-w/2:.0f}px;width:{w}px">')
    o.append(A(round(x-90),round(y-(66 if big else 48)),180,f'<div class="abn">{n}</div><div class="abm">{m}</div><div class="abs">{s}</div>',cls='ab'+(' big' if big else '')))
    o.append(A(round(x-58),round(y+(64 if big else 46)),116,f'<div class="sv{" on" if pr else ""}"><img src="assets/plaque{"-on" if pr else ""}.png"><span>Save <b>{sv}</b></span></div>'))
# LEFT WING
L=58
o.append(A(40,22,164,'<img src="assets/plaque-btn.png"><span>‹ Characters</span>','','btn'))
o.append(A(L,78,422,'<h2>Skills<u></u></h2>'))
tr=[('+5','Arcana','Int'),('+5','Investigation','Int'),('+5','Religion','Int'),('+3','Insight','Wis'),('+3','Perception','Wis')]
o.append(A(L,150,260,''.join(f'<div class="tr"><span class="n">{a}</span><span class="t">{b}</span></div>' for a,b,c in tr)))
o.append(A(L,130,200,'Proficient','','cap')); o.append(A(318,130,200,'Not proficient','','cap'))
rest=[('+3','Acrobatics'),('+1','Animal Handling'),('−1','Athletics'),('+0','Deception'),('+3','History'),('+0','Intimidation'),('+1','Medicine'),('+3','Nature'),('+0','Performance'),('+0','Persuasion'),('+3','Sleight of Hand'),('+3','Stealth'),('+1','Survival')]
o.append(A(318,152,175,''.join(f'<div class="sk"><b>{a}</b>{b}</div>' for a,b in rest)))
o.append(A(L,526,420,'<h2>Features<u></u></h2>'))
fe=[('eyeball','Darkvision'),('fairy-wings','Fey Ancestry'),('moon','Trance'),('hunter-eyes','Keen Senses'),('pocket-bow','Elf Weapon Training'),('fire-spell-cast','Spellcasting'),('hourglass','Arcane Recovery'),('candle-flame','Shelter of the Faithful')]
for c in (0,1): o.append(A(L+c*212,582,216,''.join(f'<div class="fe">{ic(i)}{t}</div>' for i,t in fe[c*4:c*4+4])))
o.append(A(L,714,520,'<b>Languages</b> Common, Elvish, Gnomish, Dwarvish, Giant<br><b>Weapons</b> longsword, shortsword, shortbow, longbow, dagger, dart, sling, quarterstaff, light crossbow','','pr'))
# RIGHT WING (mirrored edge)
Rr=1862
o.append(A(1754,22,116,'<img src="assets/plaque-on.png"><span>Edit</span>','','btn e'))
o.append(A(1450,78,412,'<h2>Spells<u></u></h2>'))
o.append(A(1450,138,422,'<div class="f sp"><div><span class="n">13</span><i>save DC</i></div><div><span class="n">+5</span><i>to hit</i></div><div class="f sl"><img src="assets/pip-slot.png"><img src="assets/pip-slot.png"><i>level 1<br>slots</i></div></div>'))
pre=[('burning-embers' ,'Burning Hands'),('missile-swarm','Magic Missile'),('sonic-boom','Thunderwave'),('magic-shield','Shield')]
o.append(A(1450,222,422,'<div class="cap">Prepared</div>'))
for k,(i,t) in enumerate(pre): o.append(A(1450+(k%2)*206,246+(k//2)*51,210,f'<div class="chip"><img src="assets/chip.png">{ic(i)}</div><span>{t}</span>','','ps'))
o.append(A(1450,356,422,'<div class="cap">Cantrips, at will</div>'))
can=[('acid-blob','Acid Splash'),('hand','Mage Hand'),('sparkles','Prestidigitation'),('mirror-mirror','Minor Illusion')]
for k,(i,t) in enumerate(can): o.append(A(1450+(k%2)*206,379+(k//2)*30,210,f'{ic(i)}{t}','','fe'))
o.append(A(1450,447,422,'<span class="cap">Also in the spellbook</span><br>Charm Person, Protection from Evil and Good'))
o.append(A(1450,508,422,'<h2>Attacks<u></u></h2>'))
o.append(A(1450,560,422,'<div class="at"><span class="n">+1</span><div><b>Quarterstaff</b><br>1d6−1 bludgeoning, or 1d8−1 two-handed</div></div><div class="at s"><span class="n">+1</span><div><b>Unarmed strike</b> 0 bludgeoning</div></div>'))
o.append(A(1450,664,422,'<h2>Gear<u></u><span class="gp"><b class="n">15</b> gp &nbsp;<b class="n">24</b> lb</span></h2>'))
o.append(A(1450,714,412,'Spellbook, Quarterstaff, Component pouch, Scholar’s Pack, Amulet, Common clothes, Pouch','','pr'))
# BOTTOM
o.append('<img src="assets/rose.png" style="left:26px;top:822px;width:252px">')
o.append(A(26,866,252,'7','','gem hpn'))
o.append(A(290,900,240,'<div class="bh">Hit points</div><div class="bs">7 of 7 left<br>Hit die 1d6</div>'))
o.append('<img src="assets/shield.png" style="left:1654px;top:832px;width:230px">')
o.append(A(1654,868,230,'13','','gem'))
o.append(A(1394,900,240,'<div class="bh">Armor Class</div><div class="bs">Unarmored 10<br>+ Dexterity 3</div>','text-align:right'))
o.append(A(460,808,1000,'Ilvarin Dusk','','name'))
o.append(A(460,948,1000,'High Elf Wizard, level 1 <s>◆</s> Acolyte <s>◆</s> Neutral Good','','sub'))
mi=[('+3','Initiative'),('30 ft','Speed'),('+2','Proficiency'),('13','Passive Perception'),('Medium','Size')]
o.append(A(460,992,1000,''.join(f'<div><span class="n">{a}</span>{b}</div>' for a,b in mi),'','mi'))
css+='''
.btn{font:700 17px/41px A;color:#fff3d2;text-align:center;height:42px}.btn img{left:0;top:0;width:100%}.btn span{position:relative}.btn.e{color:#2a1f4b}
.ab{text-align:center;color:#fff3d2}.abn{font:700 15.5px/16px A;color:#ffdf9c}.abm{font:900 62px/56px G}.abs{font:700 18px/18px A;color:#cfe9ea;margin-top:-1px}
.big .abn{font-size:18px;line-height:20px}.big .abm{font-size:92px;line-height:80px;color:#ffe08f}.big .abs{font-size:21px;line-height:20px}
.sv{position:relative;height:42px;color:#f0e6ca;font:500 16.5px/41px A;text-align:center}.sv img{left:0;top:0;width:116px}.sv span{position:relative}.sv.on{color:#2a1f4b;font-weight:700}
h2{font-size:46px;display:flex;align-items:center}h2 u{flex:1;height:2px;background:#3f3357;opacity:.35;margin:8px 0 0 16px}
.hpn{font-size:120px}
.tr{display:flex;align-items:center;height:71px}.tr .n{font:900 62px/70px G;width:86px;color:#a3372f}.tr .t{font:800 28px/70px G;color:#2b2466;padding-top:4px}
.sk{height:27px;font-size:18.5px;line-height:27px;white-space:nowrap}.sk b{display:inline-block;width:34px}
.fe{display:flex;align-items:center;height:29px;font-size:18.5px;white-space:nowrap}.fe .i{font-size:21px;margin-right:8px;color:#2f7f8f}
.pr{font-size:17.5px;line-height:23px}
.cap{font:700 16px/20px A;color:#17606f}
.sp{align-items:center}.sp>div{margin-right:22px;display:flex;align-items:center}.sp .n{font:900 62px/70px G;color:#a3372f;margin-right:8px}.sp i{font:500 17px/18px A}.sl img{position:static;width:36px;margin-right:4px}
.ps{display:flex;align-items:center;font:800 23px/46px G;color:#2b2466;white-space:nowrap}.chip{position:relative;width:46px;height:46px;margin:0 8px 0 -4px}.chip img{width:56px;left:-5px;top:-5px}.chip .i{position:absolute;left:9px;top:9px;font-size:28px;color:#fff3d2}
.at{display:flex;align-items:center;font-size:17.5px;line-height:21px;margin-bottom:6px}.at .n{font:900 50px/50px G;color:#a3372f;width:72px}.at.s .n{font-size:36px;line-height:36px}.at b{font:800 23px/23px G;color:#2b2466}.at.s b{margin-right:6px}
.gp{font:500 18px/30px A;color:#2a2347;margin-left:14px}.gp .n{font-size:28px;color:#a3372f}
.gem{text-align:center;font:900 128px/140px G;color:#fff3d2}
.bh{font:800 32px/34px G;color:#fff0c8}.bs{font-size:19px;color:#d6e6e2}.hp{margin:6px 0 4px}.hp img{position:static;width:28px;margin-right:4px}
.name{text-align:center;font:900 158px/150px G;color:#fff0c8;white-space:nowrap}
.sub{text-align:center;font:600 30px/36px G;color:#ffd98a}.sub s{text-decoration:none;font-size:14px;vertical-align:5px;margin:0 10px;color:#6fd0cf}
.mi{display:flex;justify-content:center}.mi div{margin:0 20px;text-align:center;font-size:17px;line-height:18px;color:#d6e6e2}.mi .n{display:block;font:800 38px/36px G;color:#fff0c8}
'''
open('../sheet.html','w').write(f'<!doctype html><meta charset=utf-8><style>{css}</style><body>'+''.join(o))
