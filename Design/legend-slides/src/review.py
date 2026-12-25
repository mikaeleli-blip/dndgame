from ui import *
from abilities import N,ANG,RACE,sg,mod
import abilities
extra=abilities.extra+'''
.gr{display:flex;align-items:baseline}.gr b{font:800 25px/28px G;color:#2b2466;flex:1}.gr a{font:700 17px/24px A;color:#17606f;border-bottom:2px solid #17606f55}
.gt{font-size:17px;line-height:21.5px}.gt i{font-style:normal;font-weight:700;color:#17606f}
.gem{font:900 104px/104px G;color:#fff5d8;text-align:center}
.wr span{left:26px;right:auto;font:700 18px/41px A;color:#fff}.wr s{position:absolute;right:26px;top:0;font:700 16px/41px A;color:#ffe3c0;text-decoration:none}
'''
def slide(name,missing=()):
    ok=not missing; bg,bot,top=frame('Review',finish=ok,missing={'Background':1,'Bio':1} if missing else {},miss='' if ok else 'Two things are missing. See the list above.')
    o=bg+[I('parchment_side.png',1140,0,780)]+bot; s=.80; CX,CY=610,352; d=760*s
    o.append(f'<div class="a" style="left:{CX-d/2}px;top:{CY-d/2}px;width:{d}px;height:{d}px;border-radius:50%;overflow:hidden">{I("scene_wizard.jpg",0,0,d)}</div>')
    for f in ('wreath_elf.png','ring.png'): o.append(I(f,CX-550*s,CY-440*s,1100*s))
    o.append(I('object_wizard.png',CX-300*s,CY+256*s,600*s))
    for n,a,b,r in zip(N,ANG,[8,14,13,15,12,10],RACE):
        t=b+r; x=CX+392*s*math.cos(math.radians(a)); y=CY+392*s*math.sin(math.radians(a)); big=n=='Intelligence'; w=(256 if big else 184)*.88
        o.append(I('prime_wizard.png' if big else 'round_wizard.png',x-w/2,y-w/2,w)); o.append(A(round(x-90),round(y-(58 if big else 44)),180,f'<div class="abn">{n}</div><div class="abm" style="font-size:{68 if big else 52}px;line-height:{60 if big else 46}px">{sg(mod(t))}</div><div class="abs">{t}</div>',cls='pm' if big else ''))
    o+=[I('rose.png',40,598,236),A(40,650,236,'7','','gem'),A(58,828,200,'Hit points','','hi')]
    o+=[I('shield.png',966,604,212),A(966,648,212,'13','','gem'),A(972,828,200,'Armor Class','','hi')]
    o.append(f'<div class="a" data-fit="118" style="left:270px;top:706px;width:700px;font:900 118px/116px G;color:#fff0c8;text-align:center;letter-spacing:-2px;white-space:nowrap">{"Ilvarin Dusk" if ok else "<span style=color:#ffc9a0>No name yet</span>"}</div>')
    o.append(A(270,826,700,'High Elf Wizard, level 1 <span style="color:#6fd0cf">◆</span> Acolyte <span style="color:#6fd0cf">◆</span> Neutral Good','font:600 24px/30px G;color:#ffd98a;text-align:center'))
    m=[('+3','Initiative'),('30 ft','Speed'),('+2','Proficiency'),('13','Passive Perception'),('13','Spell save DC'),('+5','Spell attack')]
    o.append(A(60,908,1100,''.join(f'<span style="margin:0 17px"><b style="font:800 25px/30px G;color:#fff0c8">{a}</b> {b}</span>' for a,b in m),'text-align:center;font-size:18px;line-height:30px;color:#cfe0e0;white-space:nowrap'))
    X,W=1262,608; o.append(A(X,76,W,'Ready to play' if ok else 'Almost there','font:900 58px/60px G;color:#2b2466')); y=146
    if ok: o.append(I('tick.png',X-2,y,30)); o.append(A(X+36,y+3,W-40,'Everything is chosen. You can still edit it later from your characters.','','pr')); y+=48
    else:
        for t,g in missing: o.append(nine('plaque_warn.png',X-4,y,W+8,42,24,body=f'<span>{t}</span><s>{g} ›</s>',cls='btn wr')); y+=48
        y+=8
    G=[('Race','High Elf. Cantrip <i>Minor Illusion</i>, extra language <i>Gnomish</i>'),('Class','Wizard. Skills <i>Arcana, Investigation</i>'),('Abilities','Standard array. Str 8, Dex 14, Con 13, Int 15, Wis 12, Cha 10'),
     ('Background','Acolyte. Languages <i>Dwarvish, Giant</i>' if ok else 'Acolyte. Language <i>Dwarvish</i>, one more to choose'),('Equipment','Quarterstaff, component pouch, Scholar’s Pack, amulet, spellbook, common clothes, pouch, 15 gp'),
     ('Spells','Cantrips <i>Acid Splash, Mage Hand, Prestidigitation</i><br>Prepared <i>Burning Hands, Magic Missile, Shield, Thunderwave</i><br>In the book <i>Charm Person, Protection from Evil and Good</i>'),
     ('Bio','Neutral Good, 142 years old. Personality, looks and backstory written' if ok else 'Neutral Good. No name yet')]
    for i,(n,t) in enumerate(G):
        lines=3 if n=='Spells' else 2 if n=='Equipment' else 1; bad=not ok and n in('Background','Bio')
        if i: o.append(A(X,y-7,W,'','height:1.5px;background:#3f3357;opacity:.28'))
        o.append(I('step_now.png' if bad else 'step_done.png',X-2,y+2,32)); o.append(A(X+44,y,W-44,f'<div class="gr"><b>{n}</b><a>Edit</a></div><div class="gt">{t}</div>')); y+=36+22*lines+(23 if ok else 14)
    o+=top; write(name,o,extra); return name
if __name__=='__main__': shots([slide('review'),slide('review_missing',[('Give your character a name','Bio'),('Choose one more language','Background')])])
