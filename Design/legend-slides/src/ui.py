import base64,math,os,html
D='/home/claude/design/'; ART='../art/'
css=open(D+'heroic/src/common.css').read().replace('url(fonts/','url(../heroic/fonts/')
def ico(n,size,col='#fff3d2',st='',cls=''):
    f=D+f'art/Icons/{n}.png'
    if not os.path.exists(f): print('missing icon',n); f=D+'art/Icons/gear.png'
    b=base64.b64encode(open(f,'rb').read()).decode(); u=f'url(data:image/png;base64,{b})'
    return f'<i class="ic {cls}" style="width:{size}px;height:{size}px;background:{col};-webkit-mask:{u} center/contain no-repeat;{st}"></i>'
def A(x,y,w,h,st='',cls=''): return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;{st}">{h}</div>'
def I(n,x,y,w,h=None,st=''): return f'<img src="{ART}{n}" style="left:{x}px;top:{y}px;width:{w}px;{f"height:{h}px;" if h else ""}{st}">'
def nine(n,x,y,w,h,cut,scale=.5,body='',st='',cls=''):
    """9-slice plate; cut in units"""
    v=isinstance(cut,tuple); cx,cy=cut if v else (cut,0); s=f'{cy*2 if cy else 0} {cx*2}'
    return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;{st}"><div class="a" style="inset:0;border-style:solid;border-width:{cy}px {cx}px;border-image:url({ART}{n}) {s} fill stretch"></div>{body}</div>'
def btn(n,x,y,w,t,cls='btn'): return nine(n,x,y,w,42,24,body=f'<span>{t}</span>',cls=cls)
def plate(x,y,w,t,sub='',on=False,cls=''): 
    return nine('skill_on.png' if on else 'skill.png',x,y,w,58,32,body=(f'<img src="{ART}tick.png" style="left:18px;top:15px;width:27px">' if on else '')+f'<span class="t" style="left:{50 if on else 29}px">{t}</span><span class="ab">{sub}</span>',cls='so '+('on ' if on else '')+cls)
def h2(x,y,w,t,ch='',cls='',st=''): return A(x,y,w,f'<h2 style="{st}">{t}<u></u>{f"<span class=ch {cls}>{ch}</span>" if ch else ""}</h2>')
def chip(ic,s=46,c='chip_wizard.png'): return f'<div class="chip" style="width:{s}px;height:{s}px"><img src="{ART}{c}" style="width:{s*1.22:.0f}px;left:{-s*.11:.0f}px;top:{-s*.11:.0f}px">{ico(ic,round(s*.6),st=f"position:absolute;left:{s*.2:.0f}px;top:{s*.2:.0f}px")}</div>'
STEPS=['Race','Class','Abilities','Background','Equipment','Spells','Bio','Review']
def frame(cur,nxt=None,miss='',missing={},status=None,visited=None,finish=None,saved='Saved',done_to=None):
    o=[I('slide_bg.jpg',0,0,1920,1080)]; i=STEPS.index(cur); visited=i if visited is None else visited
    top=[btn('plaque_btn.png',40,22,164,'‹ Characters'),btn('plaque_btn.png',1754,22,116,'Close')]
    bot=[I('sill.png',0,902,1920)]; b=[]
    if i: b.append(btn('plaque_btn.png',40,1016,max(116,44+11*len(STEPS[i-1])),'‹ '+STEPS[i-1]))
    for k,s in enumerate(STEPS):
        x=330+k*150; now=k==i; dn=k<=visited and not now
        b.append(I(f'step_{"now" if now else "done" if dn else "todo"}.png',x,1008 if now else 1012,36 if now else 30)); b.append(A(x+(42 if now else 36),1016,110,s,'','st'+(' on' if now else ' dn' if dn else '')))
        if missing.get(s): b.append(A(x+17,1004,22,str(missing[s]),'','bad'))
    if finish is None:
        n=nxt or STEPS[i+1]; w=max(196,96+11*(len(n)+6)); w=196 if n=='Abilities' else min(w,226); b.append(nine('plaque_next.png',1872-w,1008,w,56,28,body=f'<span>Next: {n} ›</span>',cls='btn nx'))
    else: b.append(nine('finish.png',1548,984,330,84,48,body='<span>Finish character</span>',cls='btn fin'+('' if finish else ' off')))
    if miss: b.append(A(1500,1058 if finish is None else 1061,372,miss,'text-align:right','ms'))
    s=status or dict(HP='7',AC='13',Speed='30 ft',ab=['−1','+3','+1','+3','+1','+0'])
    b.append(A(330,953,1240,''.join(f'<span>{k} <b>{s[k]}</b></span>' for k in('HP','AC','Speed'))+'<em></em>'+''.join(f'<span>{n} <b>{v}</b></span>' for n,v in zip(['Str','Dex','Con','Int','Wis','Cha'],s['ab'])),'','sp'))
    return o,bot,top+b
css+='''
u{text-decoration:none}
.ic{display:inline-block;flex:none}
.btn span{position:absolute;left:0;right:0;top:0;font:700 17px/41px A;color:#fff3d2;text-align:center;white-space:nowrap}
.btn.d span{color:#2a1f4b}
.nx span{font:800 21px/55px G;color:#2a1f4b}
.fin span{font:800 31px/80px G;color:#2a1f4b}.fin.off{filter:grayscale(.75) brightness(.62)}.fin.off span{color:#101020}
.ms{font:500 16px/18px A;color:#ffc9a0}
.st{font:600 20px/30px G;color:#b9cdd0}.st.on{font:800 21px/30px G;color:#ffd36b}.st.dn{color:#efe3c2}
.bad{width:22px;height:22px;border-radius:11px;background:#b3242f;border:1.5px solid #ffd9b0;color:#fff;font:700 15px/18px A;text-align:center}
.sp{display:flex;justify-content:center;font:500 18px/30px A;color:#cfe0e0}.sp span{margin:0 13px}.sp b{font:800 20px/30px G;color:#fff0c8}.sp em{width:2px;height:18px;margin:7px 12px 0;background:#3f6a7c}
.ct{font:600 34px/40px G;color:#ffd98a}.big{font:900 226px/220px G;color:#fff0c8;letter-spacing:-4px;white-space:nowrap}.ds{font-size:20px;line-height:26px;color:#e3ecea}
.ln{font:600 18px/26px G;color:#efe3c2;text-align:center;white-space:nowrap}.ln.on{color:#ffd36b;font-weight:800;font-size:20px}
h2{font-size:38px;display:flex;align-items:center;white-space:nowrap}h2 u{flex:1;height:2px;background:#3f3357;opacity:.35;margin:8px 0 0 16px}
.pr{font-size:18px;line-height:25px}.nt{font-size:17px;line-height:22px}
.he{display:flex}.he>div{display:flex;align-items:center;margin-right:26px}.he .n{font:900 70px/70px G;color:#a3372f;margin-right:10px}.he i{font:500 18px/20px A;font-style:normal}
.ft{display:flex;margin-bottom:11px;font-size:17px;line-height:21px}.ft b{display:block;font:800 22px/24px G;color:#2b2466}
.chip{position:relative;flex:none;margin-right:12px}.chip img{position:absolute}
.ch{font:700 18px/30px A;color:#17606f;margin:8px 0 0 14px}
.ch.r{color:#a3222c}
.so span{position:absolute;line-height:57px;white-space:nowrap}.so .t{font:800 21.5px/56px G;color:#2b2466}.so .ab{right:28px;font-size:16.5px;color:#3c3560}.so.on .t{color:#fff3d2}.so.on .ab{color:#ffd98a}
.cap{font:700 17px/22px A;color:#17606f}
.gn{font:800 25px/28px G;color:#fff0c8;text-align:center}.gs{font:500 17px/21px A;color:#d3e2e2;text-align:center}
.fld{background:#fbf3dc;border:2px solid #8f7f63;border-radius:5px;font:500 18px/24px A;color:#2a2347;padding:7px 12px}
'''
def write(name,parts,extra=''):
    open(D+f'slides/{name}.html','w').write(f'<!doctype html><meta charset=utf-8><style>{css}{extra}</style><body>'+''.join(parts))
def shots(names):
    from playwright.sync_api import sync_playwright
    from PIL import Image
    with sync_playwright() as p:
        b=p.chromium.launch(); pg=b.new_page(viewport={'width':1920,'height':1080}); pg.on('requestfailed',lambda r:print('FAIL',r.url[:120]))
        for n in names:
            pg.goto(f'file://{D}slides/{n}.html'); pg.evaluate('document.fonts.ready'); pg.wait_for_timeout(300)
            pg.evaluate("document.querySelectorAll('[data-fit]').forEach(e=>{let s=+e.dataset.fit;while(e.scrollWidth>e.clientWidth+1&&s>30){s-=2;e.style.fontSize=s+'px'}})")
            for t in pg.evaluate("""[...document.querySelectorAll('body *')].filter(e=>[...e.childNodes].some(n=>n.nodeType==3&&n.data.trim())&&(parseFloat(getComputedStyle(e).fontSize)<15||e.scrollWidth>e.clientWidth+2&&getComputedStyle(e).display!='inline')).map(e=>e.textContent.slice(0,50)+' '+getComputedStyle(e).fontSize+' '+e.scrollWidth+'>'+e.clientWidth)"""): print(n,'CHECK',t)
            pg.screenshot(path=f'{D}slides/{n}.png'); Image.open(f'{D}slides/{n}.png').convert('RGB').resize((1280,720),Image.LANCZOS).save(f'/tmp/{n}.jpg',quality=90)
        b.close()
