from ui import *
extra='''.lb{font:700 17px/22px A;color:#17606f}.fld{position:absolute;overflow:hidden}.fld.e{color:#6a5f55}
.cl{font:800 23px/25px G;text-align:center;color:#fff8e0;text-shadow:0 2px 4px #000a}
'''
AL=['Neutral<br>Good','Chaotic<br>Good','Chaotic<br>Neutral','Chaotic<br>Evil','Neutral<br>Evil','Lawful<br>Evil','Lawful<br>Neutral','Lawful<br>Good']
def slide(name,nm='Ilvarin Dusk',al=0,full=True):
    bg,bot,top=frame('Bio',nxt='Review',missing={} if nm else {'Bio':1},miss='' if nm else 'Give your character a name.'); o=bg+[I('parchment_low.png',560,0,1360)]+bot
    o.append(A(48,88,700,'Name your character','','ct'))
    caret='<span style="display:inline-block;width:5px;height:.74em;background:#ffd36b;margin-left:12px;vertical-align:-.08em"></span>'
    o.append(f'<div class="a big" data-fit="196" style="left:44px;top:124px;width:1640px;font-size:196px;line-height:184px;{"" if nm else "color:#7d9fae"}">{nm+caret if nm else caret+"&nbsp;Write a name"}</div>')
    w=1640; o.append(A(48,312,1700,'','height:4px;background:linear-gradient(90deg,#ffd98a,#c98a24 60%,#c98a2400)'))
    # quill resting at the end of the line
    o.append(A(1700,172,150,ico('gear.ink-pen',150,'#ffe39a')))
    cx,cy,r=310,620,144; o.append(I('compass.png',cx-260,cy-260,520))
    if al is not None:
        o.append(I('compass_on_centre.png' if al==8 else 'compass_on.png',cx-260,cy-260,520,st='' if al==8 else f'transform:rotate({al*45}deg)'))
    for i,t in enumerate(AL):
        a=math.radians(-90+i*45); x,y=cx+r*math.cos(a),cy+r*math.sin(a); o.append(A(x-55,y-25,110,t,'color:#1c1540;text-shadow:none' if i in (0,1,7) else '','cl'))
    o.append(A(cx-50,cy-13,100,'Neutral','color:#2a2347;text-shadow:none;font-size:22px','cl'))
    o.append(A(48,350,300,'Alignment','font:800 30px/34px G;color:#fff0c8')); 
    X=684; W=456
    o.append(h2(X,366,W,'Looks','optional'))
    V=dict(Age='142',Height='5 ft 9 in',Weight='130 lb',Eyes='Violet',Skin='Pale',Hair='Silver, braided') if full else {}
    H=dict(Age='100 to 750 years',Height='5 to 6 feet')
    def f(l,x,y,w,h=40,v=None,ph=''):
        o.append(A(x,y,w,l,'','lb')); o.append(A(x,y+24,w,v or ph,f'height:{h}px'+(';font-size:17px;line-height:21px' if h>50 else ''),'fld'+('' if v else ' e')))
    for i,l in enumerate(('Age','Height','Weight','Eyes','Skin','Hair')): f(l,X+(i%3)*156,418+(i//3)*76,144,v=V.get(l),ph=H.get(l,'')[:16])
    f('Appearance',X,570,W,112,'Tall and thin, ink on the fingers, a grey travelling cloak with stars sewn into the hem.' if full else None,'What do people notice first?')
    f('Deity',X,718,W,v=None,ph='Who did you serve as an acolyte?')
    o.append(A(X,800,W,'Elves reach adulthood around 100 and can live to 750.','font-size:17px;line-height:22px'))
    X=1184; W=686; w=337
    o.append(h2(X,366,W,'Character','optional'))
    T=[('Personality','Nothing can shake my optimistic attitude. I’ve spent so long in the temple that I have little practical experience…'),('Ideals','Charity. I always try to help those in need, no matter what the personal cost.'),('Bonds',None),('Flaws',None)]
    for i,(l,v) in enumerate(T): f(l,X+(i%2)*(w+12),418+(i//2)*118,w,78,v,'Empty. Pick one on Background or write your own.')
    f('Backstory',X,656,W,196,'Ilvarin kept the lamps at a roadside temple for thirty years and read every book a traveller left behind. One of them answered back. The road since then has been long, and the spellbook heavier each month.' if full else None,'Where do you come from, and why did you leave?')
    o+=top; write(name,o,extra); return name
if __name__=='__main__': shots([slide('bio'),slide('bio_empty',None,None,False),slide('bio_long','Ilvarin Amastacia Dusk-of-the-Silver-Lanterns the Younger',7)])
