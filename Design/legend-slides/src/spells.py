from ui import *
S={'Alarm':('abjuration','1 minute · 30 feet · ritual'),'Burning Hands':('evocation','15-foot cone · fire'),'Charm Person':('enchantment','30 feet'),'Color Spray':('illusion','15-foot cone'),'Comprehend Languages':('divination','Self · ritual'),'Detect Magic':('divination','Self · concentration · ritual'),'Disguise Self':('illusion','Self'),'Expeditious Retreat':('transmutation','Bonus action · concentration'),
'Magic Missile':('evocation','120 feet · force'),'Protection from Evil and Good':('abjuration','Touch · concentration'),'Shield':('abjuration','Reaction · self'),'Thunderwave':('evocation','15-foot cube · thunder'),
'Acid Splash':('conjuration','60 feet · acid'),'Chill Touch':('necromancy','120 feet · necrotic'),'Mage Hand':('conjuration','30 feet'),'Prestidigitation':('transmutation','10 feet'),'Minor Illusion':('illusion','30 feet')}
sl=lambda n:n.lower().replace(' ','-')
SCH='abjuration conjuration divination enchantment evocation illusion necromancy transmutation'.split()
def orb(n,cx,cy,d,dim=False):
    k=d*1.153; return I(f'school_{S[n][0]}.png',cx-k/2,cy-k/2,k,st='filter:brightness(.8)' if dim else '')+A(cx-d*.29,cy-d*.29,d*.6,ico('spell.'+sl(n),round(d*.58)))
extra='''
.tb b{font:900 78px/70px G;color:#ffe39a}.tb i{font:600 25px/28px G;color:#fff0c8;font-style:normal;display:block}.tb small{font:500 17px/21px A;color:#cfe0e0;display:block}
.sn{font:800 21px/23px G;color:#2b2466;text-align:center}.rw b{font:800 22px/25px G;color:#2b2466}.rw{font-size:17px;line-height:21px}
.pq span{font:700 16px/41px A;color:#fff3d2}.pq.r span{color:#2a1f4b}
.em{font:600 18px/22px G;color:#5d5270;text-align:center}
'''
def slide(name,book,prep,cant,search='',miss=''):
    left={'Spells':(6-len(book))+(4-len(prep))+(3-len(cant))}
    bg,bot,top=frame('Spells',missing=left if left['Spells'] else {},miss=miss); o=bg+bot
    o+=[A(48,88,340,'Choose your spells','','ct')]
    T=[(len(cant),3,'Cantrips','Known by heart, cast at will'),(len(book),6,'Spellbook','Level 1 spells you own'),(len(prep),4,'Prepared','Ready to cast today: 1 + Intelligence 3')]
    for i,(a,b,t,d) in enumerate(T):
        y=150+i*150; on=i==1
        if on: o.append(nine('card_on.png',30,y-10,372,140,(24,24)))
        o.append(A(52,y,334,f'<div class="f" style="align-items:center"><b>{a}</b><span style="font:600 26px/60px G;color:#fff0c8;margin:14px 14px 0 6px">of {b}</span></div>','','tb')); o.append(A(196,y+20,196,f'<i>{t}</i><small>{d}</small>','','tb'))
        if a==b: o.append(I('tick.png',52,y+76,30)); o.append(A(88,y+80,110,'done','font:700 17px/22px A;color:#a9e8dc'))
        else: o.append(A(52,y+80,140,f'{b-a} to go','font:700 17px/22px A;color:#ffc9a0'))
    o.append(A(48,626,340,'How you cast','font:600 28px/32px G;color:#ffd98a'))
    o.append(A(48,668,350,'<div class="f" style="align-items:center"><span style="font:900 46px/50px G;color:#fff0c8;margin-right:9px">13</span>save DC<span style="font:900 46px/50px G;color:#fff0c8;margin:0 9px 0 24px">+5</span>to hit</div>','color:#d3e2e2;font-size:18px'))
    for i in (0,1): o.append(I('pip_wizard.png',46+i*42,732,42))
    o.append(A(140,744,250,'two level 1 spell slots','color:#d3e2e2'))
    o.append(I('book_spread.png',414,78,1484,834))
    # left page: the list
    X,W=488,612
    o.append(h2(X,118,W,'Wizard spells, level 1','27 spells')); o.append(A(X,170,300,search or 'Search by name or damage','color:#6a5f55' if not search else '','fld'))
    for i,s in enumerate(SCH): o.append(I(f'school_{s}.png',X+304+i*38.5,170,41)) 
    o.append(A(X+306,212,330,'Show one school','font-size:16px;color:#4a3f60'))
    rows=[n for n in S if n in('Alarm','Burning Hands','Charm Person','Color Spray','Comprehend Languages','Detect Magic','Disguise Self','Expeditious Retreat')]
    for i,n in enumerate(rows):
        y=240+i*70; inb=n in book
        if inb: o.append(A(X-6,y,W-14,'','height:66px;background:#d9cfe6;border-radius:8px'))
        elif i: o.append(A(X+60,y-1,W-90,'','height:1px;background:#3f3357;opacity:.22'))
        o.append(orb(n,X+28,y+33,54)); o.append(A(X+68,y+9,380,f'<b>{n}</b><br>{S[n][0].capitalize()} · {S[n][1]}','','rw'))
        if inb: o.append(I('tick.png',X+452,y+18,30)); o.append(A(X+486,y+22,120,'In your book','font:700 17px/22px A;color:#17606f'))
        elif len(book)<6: o.append(btn('plaque_btn.png',X+470,y+12,116,'Add'))
        else: o.append(A(X+470,y+22,140,'Book is full','font-size:17px;color:#5d5270'))
    o.append(A(X+W-6,240,7,'','height:560px;background:#cbbb93;border-radius:4px')); o.append(A(X+W-6,240,7,'','height:170px;background:#7a5a2a;border-radius:4px'))
    # right page
    X=1204; W=626
    o.append(h2(X,118,W,'Cantrips',f'{len(cant)} of 3','' if len(cant)==3 else 'r'))
    for i in range(4):
        cx=X+78+i*157; n=(cant+['']*3)[i] if i<3 else 'Minor Illusion'
        if n: o.append(orb(n,cx,208,82)); o.append(A(cx-78,254,156,n,'','sn'))
        else: o.append(I('gear_off.png',cx-54,154,108)); o.append(A(cx-78,254,156,'Empty','','em'))
        if i==3: o.append(A(cx-78,278,156,'from High Elf','font-size:16px;text-align:center;color:#17606f;font-weight:700'))
    o.append(h2(X,304,W,'Your spellbook',f'{len(prep)} of 4 prepared','' if len(prep)==4 else 'r'))
    for i in range(6):
        cx=X+104+(i%3)*209; y=370+(i//3)*230; n=(book+['']*6)[i]
        if not n: o.append(I('gear_off.png',cx-69,y-13,138)); o.append(A(cx-100,y+112,200,'Empty page','','em')); continue
        p=n in prep
        if p: o.append(I('gear_on.png',cx-76,y-18,152))
        o.append(orb(n,cx,y+58,104)); o.append(A(cx-100,y+128,200,n,'','sn'))
        two=len(n)>18; o.append(nine('plaque_on.png' if p else 'plaque.png',cx-60,y+(174 if two else 154),120,42,24,body=f'<span>{"✓ Prepared" if p else "Prepare"}</span>',cls='btn pq'+(' r' if p else '')))
    o+=top; write(name,o,extra); return name
if __name__=='__main__':
    B=['Burning Hands','Charm Person','Magic Missile','Shield','Thunderwave','Protection from Evil and Good']
    shots([slide('spells',B,['Burning Hands','Magic Missile','Shield','Thunderwave'],['Acid Splash','Mage Hand','Prestidigitation']),
     slide('spells_partial',B[:3],['Burning Hands'],['Acid Splash','Mage Hand'],miss='1 cantrip, 3 book spells and 3 to prepare.')])
