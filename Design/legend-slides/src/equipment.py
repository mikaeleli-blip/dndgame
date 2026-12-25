from ui import *
import json
C={}
for f in ('weapons','armor','supplies','foci','packs','tools','kits','ammunition','mounts'):
    for x in json.load(open(f'/home/claude/dndgame/Compendium/equipment/{f}.json')): C[x['id'][5:]]=x
extra='''
.or{font:600 26px/34px G;color:#ffd98a;text-align:center}.src{font:700 16px/20px A;color:#9fd9d2;text-align:center}
.gn.off{color:#c3d2d4;font-weight:600}
.lst{font-size:18px;line-height:27px}.lst div{display:flex}.lst b{flex:1}
.rw b{font:800 22px/25px G;color:#2b2466}.rw{font-size:17px;line-height:21px}
.pc{font:800 23px/30px G;color:#a3372f;text-align:right}.st2{font:700 30px/44px A;color:#fff3d2;text-align:center}
.bk{font-size:18px;line-height:22px;color:#e3ecea}.bk b{font:800 20px/24px G;color:#fff0c8}
'''
def orb(ic,cx,cy,on,s=1.):
    w=240*s; return I('gear_on.png' if on else 'gear_off.png',cx-w/2,cy-w/2,w)+A(cx-46*s,cy-46*s,92*s,ico('gear.'+ic,round(92*s),'#fff6dc' if on else '#a9bcc2'))+(I('tick.png',cx+48*s,cy+42*s,40*max(s,.8)) if on else '')
def package(name,sel=(0,0,0,0),miss=''):
    bg,bot,top=frame('Equipment',nxt='Spells',missing={'Equipment':sel.count(None)} if None in sel else {},miss=miss); o=bg+[I('parchment_side.png',1140,0,780)]+bot
    o+=[A(48,88,600,'Choose your gear','','ct')]
    G=[[('quarterstaff','Quarterstaff','1d6 bludgeoning,<br>1d8 in two hands'),('dagger','Dagger','1d4 piercing, light,<br>thrown 20/60 ft')],
       [('component-pouch','Component pouch','Small things for<br>every spell'),('crystal','Arcane focus','Crystal, orb, rod,<br>staff or wand')],
       [('scholars-pack','Scholar’s Pack','Book, ink, pen and<br>ten sheets'),('explorers-pack','Explorer’s Pack','Bedroll, rope, torches,<br>ten rations')]]
    pos=[(300,250),(840,250),(300,575)]
    for g,(cx,cy),s in zip(G,pos,sel):
        for k,(i,n,t) in enumerate(g):
            x=cx+(-130 if k==0 else 130); on=s==k; o.append(orb(i,x,cy,on,.92)); o.append(A(x-125,cy+98,250,n,'','gn'+('' if on else ' off'))); o.append(A(x-125,cy+126,250,t,'','gs'))
        o.append(A(cx-24,cy-20,48,'or','','or'))
    # holy symbol: three to choose from
    cx,cy=840,575
    for k,(i,n) in enumerate((('amulet','Amulet'),('emblem','Emblem'),('reliquary','Reliquary'))):
        x=cx+(k-1)*182; on=sel[3]==k; o.append(orb(i,x,cy,on,.68)); o.append(A(x-86,cy+98,172,n,'','gn'+('' if on else ' off')))
    for k in (0,1): o.append(A(cx-111+k*182,cy-20,48,'or','','or'))
    o.append(A(cx-200,cy+126,400,'A holy symbol, from Acolyte','','gs'))
    # shelf
    o.append(A(48,812,180,'You always<br>get','font:600 27px/30px G;color:#ffd98a'))
    for k,(i,n,c) in enumerate((('spellbook','Spellbook','chip_wizard.png'),('clothes-common','Common clothes','chip_paladin.png'),('pouch','Pouch','chip_paladin.png'))):
        x=330+k*200; o.append(I(c,x-58,792,116)); o.append(A(x-29,821,58,ico('gear.'+i,58))); o.append(A(x-95,912,190,n,'','ln'))
    o.append(I('coin.png',940-62,788,124)); o.append(A(840,912,200,'15 gold pieces','','ln'))
    X,W=1262,608
    x=X-4; o.append(plate(x,70,322,'Class and background gear','',True)); o.append(plate(x+326,70,226,'Buy with 100 gp','',False))
    o.append(A(X,136,W,'You can switch at any time. Both are kept until you finish.','','nt'))
    o.append(h2(X,178,W,'In a fight'))
    q=sel[0]==0; w=sel[0]
    if w is None: o.append(A(X,238,W,'Choose a weapon to see your attack.','','pr'))
    else: o.append(A(X,232,W,f'<div class="he"><div><span class="n">{"+1" if q else "+5"}</span><i><b style="font:800 24px/26px G;color:#2b2466">{"Quarterstaff" if q else "Dagger"}</b><br>{"1d6−1 bludgeoning, or 1d8−1 in two hands" if q else "1d4+3 piercing"}</i></div></div>'))
    o.append(A(X,308,W,'<div class="he"><div><span class="n">13</span><i><b style="font:800 24px/26px G;color:#2b2466">Armor Class</b><br>no armor: 10 + Dexterity 3</i></div></div>'))
    o.append(h2(X,398,W,'What you carry','24 lb of 120' if sel[2] is not None else '10 lb of 120'))
    L=[('scholars-pack','Scholar’s Pack','Backpack, book, bottle of ink, ink pen, 10 sheets of parchment, little bag of sand, small knife'),('component-pouch','Component pouch','Stands in for every material component without a price.'),('amulet','Amulet','Your holy symbol. A cleric could cast through it; a wizard cannot.'),('spellbook','Spellbook','100 blank pages. Your six level 1 spells go in here.')]
    if sel[2] is None: L=L[1:]
    o.append(A(X,452,W,''.join(f'<div class="ft" style="margin-bottom:16px">{chip("gear."+i,46)}<div><b>{n}</b>{t}</div></div>' for i,n,t in L)))
    o.append(A(X,768,W,'Also '+('a quarterstaff, ' if q else '')+'common clothes, a pouch and 15 gp.' ,'','pr'))
    o+=top; write(name,o,extra); return name
def summ(x):
    if x['category']=='weapon':
        P=[p[9:].replace('-',' ') for p in x['propertyIds'] if p not in('property.monk',)]
        return ', '.join([x['damage']['dice']+' '+x['damage']['typeId'][7:]]+P)
    if x['category']=='armor': a=x['armorClass']; return f"{x['armorCategory']} armor, AC {a['base']}"+(' + Dex' if a['addDexterity'] else '')
    return (x.get('gearCategory') or x.get('toolCategory') or '')
def shop(name):
    bg,bot,top=frame('Equipment',nxt='Spells'); o=bg+[I('parchment_wide.png',560,0,1360)]+bot
    o+=[A(48,88,500,'Gold left to spend','','ct')]
    B=[('spellbook',1),('component-pouch',1),('dagger',1),('quarterstaff',1),('clothes-common',1),('backpack',1),('bedroll',1)]
    U=dict(gp=100,sp=10,cp=1); cost=sum(C[i]['cost']['quantity']*U[C[i]['cost']['unit']]*n for i,n in B); left=10000-cost; print('left cp',left)
    o.append(I('coin.png',36,142,176)); g,s=left//100,left%100//10
    o.append(A(216,140,380,f'{g}<span style="font:800 44px/60px G"> gp</span>','font:900 130px/120px G;color:#ffe39a;letter-spacing:-2px')); o.append(A(222,258,360,f'and {s} silver, of 100 gp','color:#e3ecea;font-size:20px'))
    o.append(A(48,346,300,'Basket','font:800 34px/40px G;color:#fff0c8')); o.append(A(300,356,270,'7 things, 80 gp 7 sp','font-size:18px;color:#cfe0e0;text-align:right'))
    for k,(i,n) in enumerate(B):
        y=398+k*62; o.append(A(48,y-4,522,'','height:1px;background:#4a7d90;opacity:.6')); o.append(A(46,y+2,60,chip('gear.'+i,46))); c=C[i]['cost']
        o.append(A(106,y+3,300,f'<b>{C[i]["name"]}</b><br>{c["quantity"]*n} {c["unit"]}','','bk')); o.append(btn('plaque_btn.png',456,y+6,116,'Return'))
    o.append(A(48,846,522,'This replaces the gear from your class and background.','color:#d3e2e2;font-size:17px'))
    X,W=684,1186; o.append(plate(X-4,70,300,'Class and background gear')); o.append(plate(X+300,70,250,'Buy with 100 gp','',True))
    o.append(A(X,144,330,'Search the shop','color:#6a5f55','fld')); x=X+346
    for t,w,on in (('All',96,0),('Weapon',150,1),('Armor',126,0),('Adventuring gear',208,0),('Tools',118,0),('Mounts',134,0)): o.append(plate(x,136,w+(16 if on else 0),t,'',on)); x+=w+(16 if on else 0)+2
    R=['club','dagger','greatclub','handaxe','javelin','light-hammer','mace','quarterstaff','sickle','spear']; own=dict(B)
    for k,i in enumerate(R):
        g=C[i]; y=206+k*67; n=own.get(i,0); c=g['cost']; can=c['quantity']*U[c['unit']]<=left
        if n: o.append(A(X-8,y,W-8,'','height:64px;background:#d9cfe6;border-radius:8px'))
        elif k and not own.get(R[k-1]): o.append(A(X+60,y-2,W-90,'','height:1px;background:#3f3357;opacity:.22'))
        o.append(A(X,y+6,60,chip('gear.'+i,48))); o.append(A(X+66,y+8,640,f'<b>{g["name"]}</b><br>{summ(g)}{"" if i in ("dagger","quarterstaff") else " · <span style=color:#a3222c>not proficient</span>"}','','rw'))
        o.append(A(X+720,y+17,90,f'{g["weightLb"]} lb','font-size:18px;line-height:30px;text-align:right')); o.append(A(X+830,y+17,110,f'{c["quantity"]} {c["unit"]}','','pc'))
        o.append(I('btn_round.png' if n else 'btn_round_off.png',X+974,y+8,48)); o.append(A(X+974,y+10,48,'−','' if n else 'color:#8fa4ae','st2')); o.append(A(X+1022,y+16,56,str(n),'font:800 26px/32px G;color:#2b2466;text-align:center')); o.append(I('btn_round.png' if can else 'btn_round_off.png',X+1078,y+8,48)); o.append(A(X+1078,y+10,48,'+','','st2'))
    o.append(A(X+W-4,206,7,'','height:668px;background:#cbbb93;border-radius:4px')); o.append(A(X+W-4,206,7,'','height:190px;background:#7a5a2a;border-radius:4px'))
    o+=top; write(name,o,extra); return name
if __name__=='__main__': shots([package('equipment'),package('equipment_partial',(None,0,None,0),'Two choices left.'),shop('equipment_shop')])
