from ui import *
import json
B=json.load(open('/home/claude/dndgame/Compendium/characters/backgrounds.json'))[0]
P=[o['string'].replace("'",'’') for o in B['personalityTraits']['from']['options']]; F=[t.replace("'",'’') for t in B['feature']['description']]
extra='''.fe{font-size:17.5px;line-height:22.5px}.fe p{margin-bottom:9px}
.pk{font-size:17px;line-height:21px;display:flex;align-items:center}.pk.on{color:#fff3d2}
.tabs{font:600 21px/30px G;color:#4a3f60}.tabs span{margin-right:30px;padding-bottom:5px;display:inline-block}.tabs .on{color:#2b2466;font-weight:800;border-bottom:4px solid #c98a24}.tabs small{font:700 16px/20px A;color:#17606f;margin-left:7px}
'''
def slide(name,many=False,langs=('Dwarvish','Giant'),picks=(3,7),miss=''):
    bg,bot,top=frame('Background',missing={'Background':2-len(langs)} if len(langs)<2 else {},miss=miss); o=bg+[I('parchment_wide.png',560,0,1360)]+bot
    o+=[A(48,88,560,'Choose your background','','ct'),'<div class="a big" data-fit="150" style="left:42px;top:120px;width:560px;font-size:150px;line-height:150px">Acolyte</div>']
    s=.60 if many else .72; cx,cy=(344,532) if many else (344,598); d=760*s
    o.append(f'<div class="a" style="left:{cx-d/2}px;top:{cy-d/2}px;width:{d}px;height:{d}px;border-radius:50%;overflow:hidden">{I("bg_acolyte.jpg",0,0,d)}</div>'); o.append(I('ring.png',cx-550*s,cy-440*s,1100*s))
    if many:
        for i in range(5):
            x=98+i*112; o.append(I('gear_on.png' if i==0 else 'gear_off.png',x-62,846-62+4,124)); 
            if i==0: o.append(f'<div class="a" style="left:{x-33}px;top:{850-33}px;width:66px;height:66px;border-radius:50%;overflow:hidden">{I("bg_acolyte.jpg",0,0,66)}</div>')
            else: o.append(A(x-22,850-22,46,ico('background',44,'#b9cdd0')))
            o.append(A(x-52,912,104,'Acolyte' if i==0 else f'Homebrew {i}','' if i==0 else 'font-size:17px','ln'+(' on' if i==0 else '')))
    else: o.append(A(188,912,312,'Acolyte','','ln on'))
    X,W=794,470
    o.append(h2(X,76,W,'What you get'))
    for i,(ic,t,u) in enumerate((('skill.insight','Insight','Wis +3'),('skill.religion','Religion','Int +5'))): o.append(A(X+i*230,130,226,f'<div class="ft">{chip(ic,46)}<div><b>{t}</b>{u}, proficient</div></div>'))
    o.append(A(X,190,W,'<b>Gear</b> a holy symbol, common clothes, a pouch and 15 gp','','pr'))
    o.append(h2(X,236,W,'Languages',f'{len(langs)} of 2 chosen','' if len(langs)==2 else 'r'))
    for i in range(2):
        t=langs[i] if i<len(langs) else 'Choose'; o.append(plate(X-4+i*236,284,232,t,'Standard' if i<len(langs) else '12 left',i<len(langs)))
    o.append(A(X,346,W,'You already know Common, Elvish and Gnomish.','','nt'))
    o.append(h2(X,392,W,'Shelter of the Faithful',st='font-size:34px')); o.append(A(X,442,W,'<p>'+'</p><p>'.join(F)+'</p>','','fe'))
    X,W=1322,548
    o.append(h2(X,76,W,'Personality','optional'))
    o.append(A(X,126,W,f'<span class="on">Traits<small>{len(picks)} of 2</small></span><span>Ideal<small>1 of 1</small></span><span>Bond<small>0 of 1</small></span><span>Flaw<small>0 of 1</small></span>','white-space:nowrap','tabs'))
    y=178
    for i,t in enumerate(P):
        on=i in picks; h=72 if len(t)>(56 if on else 64) else 52
        o.append(nine('card_on.png' if on else 'card.png',X-4,y,W+8,h,(24,24),body=(I('tick.png',16,h/2-15,30) if on else '')+f'<div class="a pk{" on" if on else ""}" style="left:{58 if on else 24}px;right:20px;top:0;bottom:2px">{t}</div>')); y+=h+5
    o.append(A(X,y+8,W,'None of these fits? Write your own on the Bio slide.','','nt'))
    o+=top; write(name,o,extra); return name
if __name__=='__main__': shots([slide('background'),slide('background_many',True,('Dwarvish',),(3,),'Choose one more language.')])
