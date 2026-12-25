from ui import *
import sys
R=['Dwarf','Elf','Halfling','Human','Dragonborn','Gnome','Half-Elf','Half-Orc','Tiefling']
def race(sel='Elf',picker=False):
    k=sel.lower().replace('-','_'); bg,bot,top=frame('Race',missing={'Race':1} if picker else {},status=None if not picker else dict(HP='–',AC='–',Speed='30 ft',ab=['–']*6),miss='Choose one cantrip.' if picker else '')
    o=bg+[I('parchment_side.png',1140,0,780)]
    o+=[A(48,88,560,'Choose your race','','ct'),f'<div class="a big" data-fit="226" style="left:40px;top:112px;width:560px;overflow:visible">{sel}</div>']
    o.append(A(52,352,440,'Long-lived and graceful, at home between silver trees and starlight. High elves study magic as others learn to walk.','','ds'))
    s=.82; cx,cy=1000,361; d=760*s
    o+=bot[:1]
    for i,r in enumerate(R):
        on=r==sel; x=24+i*122; o.append(I(f'racewin_{r.lower().replace("-","_")}.png',x-(6 if on else 0),692-(22 if on else 0),124+(12 if on else 0),st='' if on else 'filter:brightness(.80)')); o.append(A(x-4,912,132,r,'','ln'+(' on' if on else '')))
    o.append(f'<div class="a" style="left:{cx-d/2}px;top:{cy-d/2}px;width:{d}px;height:{d}px;border-radius:50%;overflow:hidden">{I(f"race_scene_{k}.jpg",0,0,d)}</div>')
    for f in (f'wreath_{k}.png','ring.png'): o.append(I(f,cx-550*s,cy-440*s,1100*s))
    X,W=1462,410
    o.append(A(X,76,W,'<div class="he"><div><span class="n">+2</span><i>Dexterity</i></div><div><span class="n">+1</span><i>Intelligence<br>from High Elf</i></div></div>'))
    o.append(A(X,154,W,'<b>Speed</b> 30 feet &nbsp; <b>Size</b> Medium<br><b>Languages</b> Common, Elvish, one of your choice','','pr'))
    o.append(h2(X,216,W,'Subrace','1 of 1 chosen')); o.append(plate(X-4,260,206,'High Elf','Int +1',True))
    o.append(h2(X,330,W,'Traits'))
    T=[('darkvision','Darkvision','See 60 feet in the dark, in shades of gray.'),('fey-ancestry','Fey Ancestry','Advantage against being charmed, and magic can’t put you to sleep.'),('trance','Trance','Four hours of meditation replace a night’s sleep.'),('keen-senses','Keen Senses','You are proficient in Perception.'),('elf-weapon-training','Elf Weapon Training','Longsword, shortsword, shortbow and longbow.')]
    o.append(A(X,380,W+6,''.join(f'<div class="ft">{chip("trait."+i,42)}<div><b>{n}</b>{t}</div></div>' for i,n,t in T)))
    o.append(h2(X,738,W,'Your choices','1 of 2 chosen' if picker else '2 of 2 chosen','r' if picker else ''))
    o.append(plate(X-4,786,206,'Choose' if picker else 'Minor Illusion','',not picker,'')); o.append(plate(X+208,786,206,'Gnomish','',True))
    o.append(A(X+4,846,200,'High elf cantrip','','cap')); o.append(A(X+216,846,200,'Extra language','','cap'))
    if picker:
        S=[('Acid Splash','conjuration','60 feet · acid'),('Chill Touch','necromancy','120 feet · necrotic'),('Dancing Lights','evocation','120 feet · concentration'),('Fire Bolt','evocation','120 feet · fire'),('Light','evocation','Touch'),('Mage Hand','conjuration','30 feet'),('Mending','transmutation','Touch · 1 minute'),('Message','transmutation','120 feet'),('Minor Illusion','illusion','30 feet')]
        o.append(nine('card_dark.png',988,250,462,640,(24,24)))
        o.append(A(1018,270,400,'High elf cantrip','','ct')); o.append(A(1018,312,410,'Choose one wizard cantrip. You cast it with Intelligence.','font-size:17px;color:#d3e2e2'))
        o.append(A(1018,346,402,'Search 14 cantrips','color:#6a5f55','fld'))
        for i,(n,sc,t) in enumerate(S[:8]):
            y=402+i*58; hov=i==3
            if hov: o.append(A(1008,y-3,414,'','height:56px;background:#1d4a62;border-radius:6px'))
            o.append(I(f'school_{sc}.png',1014,y-4,58)); o.append(A(1028,y+10,30,ico('spell.'+n.lower().replace(' ','-'),30))); o.append(A(1082,y+2,330,f'<b style="font:800 21px/24px G;color:#fff0c8">{n}</b><br>{sc.capitalize()} · {t}','font-size:17px;line-height:21px;color:#d3e2e2'))
        o.append(A(1428,402,6,'','height:440px;background:#1d4658;border-radius:3px')); o.append(A(1428,402,6,'','height:250px;background:#c9a765;border-radius:3px'))
    o+=top; n='race_picker' if picker else 'race' if sel=='Elf' else 'race_'+k
    write(n,o); return n
if __name__=='__main__': shots([race(),race(picker=True)])
