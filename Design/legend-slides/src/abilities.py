from ui import *
N=['Strength','Dexterity','Constitution','Intelligence','Wisdom','Charisma']; ANG=[214,180,146,-33,2,34]; RACE=[0,2,0,1,0,0]
sg=lambda v:('+' if v>=0 else '−')+str(abs(v))
mod=lambda s:(s-10)//2
extra='''
.abn{font:600 18px/22px G;color:#ffe3a0;text-align:center}.abm{font:900 58px/52px G;color:#fff5d8;text-align:center}.abs{font:500 18px/20px A;color:#e3e6ff;text-align:center}
.pm .abn{font-size:20px}.pm .abm{font-size:78px;line-height:70px;color:#ffe39a}.pm .abs{font-size:20px;line-height:24px}
.tk{font:900 44px/112px G;color:#2a1f4b;text-align:center}.tk.sp0{color:#7d98a6}
.pq span{font:700 16px/41px A;color:#fff3d2}.pq.r span{color:#2a1f4b}
.hi{font:600 22px/27px G;color:#fff0c8;text-align:center}
.st2{font:700 30px/44px A;color:#fff3d2;text-align:center}
table{border-collapse:collapse;font:500 18px/30px A}td{padding:0 8px;text-align:center}
'''
def token(x,y,v,used,s=1.,pick=False):
    w=112*s; return (I('gear_on.png',x-86*s,y-86*s,172*s,st='opacity:.55') if pick else '')+I('token_spent.png' if used else 'token.png',x-w/2,y-w/2,w)+A(x-w/2,y-w/2,w,str(v),f'font-size:{44*s:.0f}px;line-height:{w-4*s:.0f}px','tk'+(' sp0' if used else ''))
def slide(name,method,base,free,rolls=None,pick=None,done=False):
    tot=[None if b is None else b+r for b,r in zip(base,RACE)]; ab=['–' if t is None else sg(mod(t)) for t in tot]
    con=mod(tot[2]) if tot[2] else 0; mis=sum(b is None for b in base)
    bg,bot,top=frame('Abilities',status=dict(HP=str(6+con) if tot[2] else '–',AC=str(10+mod(tot[1])),Speed='30 ft',ab=ab),missing={'Abilities':mis} if mis else {},miss=f'Give a value to {mis} more abilities.' if mis else '')
    CX,CY=610,404; o=bg+[I('parchment_side.png',1140,0,780)]+bot
    o.append(f'<div class="a" style="left:{CX-380}px;top:{CY-380}px;width:760px;height:760px;border-radius:50%;overflow:hidden">{I("scene_wizard.jpg",0,0,760)}{"" if done else I("ring_dim.png",0,0,760)}</div>')
    for f in ('wreath_elf.png','ring.png'): o.append(I(f,CX-550,CY-440,1100))
    o.append(I('object_wizard.png',CX-300,660,600))
    for n,a,b,r,t in zip(N,ANG,base,RACE,tot):
        x=CX+392*math.cos(math.radians(a)); y=CY+392*math.sin(math.radians(a)); big=n=='Intelligence'; w=256 if big else 184
        if t is None: o.append(I('gear_on.png',x-118,y-118,236,st='opacity:.7'))
        o.append(I('prime_wizard.png' if big else 'round_wizard.png',x-w/2,y-w/2,w)); e=t is None
        o.append(A(round(x-90),round(y-(66 if big else 48)),180,f'<div class="abn">{n}</div><div class="abm">{"–" if e else sg(mod(t))}</div><div class="abs">{"no value yet" if e else "score "+str(t)}</div>',cls='pm' if big else ''))
        py=round(y+(64 if big else 46)); 
        if method in('Point buy','Custom'):
            o.append(nine('plaque_on.png' if r else 'plaque.png',round(x-58),py,116,42,24,body=f'<span>{b}{f" + {r} race" if r else ""}</span>',cls='btn pq'+(' r' if r else '')))
            for dx,c,off in ((-84,'−',b<=8),(84,'+',True)):
                o.append(I('btn_round_off.png' if off else 'btn_round.png',round(x+dx-24),py-3,48)); o.append(A(round(x+dx-24),py-1,48,c,'color:#8fa4ae' if off else '','st2'))
        else: o.append(nine('plaque_on.png' if r and not e else 'plaque.png',round(x-(66 if e else 58)),py,132 if e else 116,42,24,body=f'<span>{"Place here" if e and pick else f"+ {r} race" if e and r else "empty" if e else f"{b} + {r} race" if r else f"{b} placed"}</span>',cls='btn pq'+(' r' if r and not e else '')))
    # heart of the ring
    if not done:
        if method=='Point buy':
            o+=[A(CX-200,250,400,'0','font:900 170px/160px G;color:#ffe39a;text-align:center'),A(CX-200,410,400,'of 27 points left','','hi'),A(CX-150,452,300,'Lower a score to free points for another.','font-size:18px;line-height:23px;color:#d3e2e2;text-align:center')]
        else:
            left=sum(not u for v,u in free); o.append(A(CX-200,196,400,f'{left} values left to place' if left else 'All values placed','','hi'))
            for k,(v,u) in enumerate(free): o.append(token(CX+(k%3-1)*128,306+(k//3)*128,v,u,1.05,pick==k))
            o.append(A(CX-170,508,340,f'Now click the ability that gets the {free[pick][0]}.' if pick is not None else 'Drag a value to an ability, or click it and then the ability.','font-size:18px;line-height:23px;color:#d3e2e2;text-align:center'))
    X,W=1262,608
    o.append(A(X,80,W,'Set your abilities','font:900 62px/64px G;color:#2b2466'))
    ms=['Standard array','Point buy','Roll','Custom']; ws=[212,162,112,140]; x=X-4
    for m,w in zip(ms,ws): o.append(plate(x,158,w+(22 if m==method and m!='Standard array' else 0),m,'',m==method)); x+=w+(22 if m==method and m!='Standard array' else 0)-4
    T={'Standard array':'Six fixed values: 15, 14, 13, 12, 10 and 8. Give each one to an ability. Placing a value on a filled ability swaps the two.','Point buy':'Every score starts at 8. Raise them up to 15 with 27 points. High scores cost more.','Roll':'Each value is the best three of four six-sided dice. The dark die is dropped.'}
    o.append(A(X,226,W,T[method],'','pr')); y=300
    if method=='Point buy':
        o.append(h2(X,y,W,'What a score costs')); o.append(A(X-8,y+50,W,'<table><tr><td style="text-align:left"><b>Score</b>'+''.join(f'<td style="width:58px"><b style="font:800 24px/30px G;color:#2b2466">{s}</b>' for s in range(8,16))+'<tr><td style="text-align:left"><b>Points</b>'+''.join(f'<td>{c}' for c in(0,1,2,3,4,5,7,9))+'</table>')); y+=136
    if rolls:
        o.append(h2(X,y,W,'Your rolls')); 
        for k,d in enumerate(rolls):
            xx=X+(k%2)*312; yy=y+54+(k//2)*66; lo=d.index(min(d)); 
            for j,v in enumerate(d): o.append(I(f'die_{"spent_" if j==lo else ""}{v}.png',xx-6+j*52,yy,58))
            o.append(A(xx+206,yy,70,str(sum(d)-min(d)),'font:900 40px/56px G;color:#a3372f;text-align:center'))
        o.append(btn('plaque_btn.png',X-4,y+258,130,'Roll again')); o.append(A(X+140,y+267,440,'This throws these six values away.','font-size:17px')); y+=322
    o.append(h2(X,y,W,'What a wizard needs')); y+=54
    L=[('prime_wizard.png','skill.arcana','Intelligence',f'Your spells: save DC {10+mod(tot[3])}, {sg(2+mod(tot[3]))} to hit. Also a saving throw you are proficient in.'),('','gear.shield','Dexterity','Armor Class and Initiative. You wear no armor.'),('','skill.athletics','Constitution','Hit points, and keeping a spell going when you are hurt.')]
    if not rolls: L.append(('','skill.insight','Wisdom','The other saving throw you are proficient in.'))
    for _,ic,n,t in L[:4]:
        o.append(A(X,y,W,f'<div class="ft">{chip(ic,46)}<div><b>{n}</b>{t}</div></div>')); y+=62 if rolls or method=='Point buy' else 74
    y+=14
    if y<770:
        o.append(h2(X,y,W,'Added by your race')); o.append(A(X,y+50,W,'<div class="he"><div><span class="n">+2</span><i>Dexterity<br>from Elf</i></div><div><span class="n">+1</span><i>Intelligence<br>from High Elf</i></div></div>'))
    o+=top; write(name,o,extra); return name
A15=[(15,1),(14,1),(13,1),(12,0),(10,0),(8,1)]
if __name__=='__main__':
    n=[slide('abilities','Standard array',[8,14,13,15,None,None],A15,pick=3),
     slide('abilities_done','Standard array',[8,14,13,15,12,10],[],done=True),
     slide('abilities_pointbuy','Point buy',[8,14,13,15,12,10],[]),
     slide('abilities_roll','Roll',[None,14,13,16,12,None],[(16,1),(14,1),(13,1),(12,1),(11,0),(9,0)],rolls=[[6,5,5,3],[6,4,4,1],[5,5,3,3],[4,4,4,2],[5,4,2,2],[4,3,2,1]])]
    shots(n)
