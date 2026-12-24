"""Ornament baker: SVG built in Python, rendered to transparent PNG by Chromium. Output ../tex/*.png"""
import json,math,os,random,sys
from playwright.sync_api import sync_playwright
H=os.path.dirname(os.path.abspath(__file__));T=os.path.join(H,'..','tex')
IC=json.load(open(os.environ.get('GAMEICONS','/tmp/npmx/node_modules/@iconify-json/game-icons/icons.json')))['icons']
INK='#2a1a10';RED='#a3241a';BLUE='#1f3f86';IV='#fbf3dc'
R=random.Random(3)
PIGS='barbarian bard cleric druid fighter monk paladin ranger rogue sorcerer warlock wizard vermilion verdigris rose'.split()
DEFS='<defs><pattern id="gold" patternUnits="userSpaceOnUse" width="512" height="512"><image href="../tex/gold.jpg" width="512" height="512"/></pattern>'+''.join(f'<pattern id="p_{p}" patternUnits="userSpaceOnUse" width="384" height="384"><image href="../tex/pig_{p}.jpg" width="384" height="384"/></pattern>' for p in PIGS)+'''
<filter id="gesso" x="-10%" y="-10%" width="120%" height="120%" color-interpolation-filters="sRGB">
 <feGaussianBlur in="SourceAlpha" stdDeviation="1.7" result="b"/>
 <feSpecularLighting in="b" surfaceScale="4.2" specularConstant="1.15" specularExponent="22" lighting-color="#fff6cf" result="s"><feDistantLight azimuth="232" elevation="46"/></feSpecularLighting>
 <feDiffuseLighting in="b" surfaceScale="3.6" diffuseConstant="1.22" lighting-color="#ffffff" result="d"><feDistantLight azimuth="232" elevation="54"/></feDiffuseLighting>
 <feComposite in="SourceGraphic" in2="d" operator="arithmetic" k1="1" result="l"/>
 <feComposite in="s" in2="SourceAlpha" operator="in" result="s2"/>
 <feComposite in="l" in2="s2" operator="arithmetic" k2="1" k3=".75" result="m"/><feComposite in="m" in2="SourceAlpha" operator="in"/></filter>
<filter id="gilt" x="-10%" y="-10%" width="120%" height="120%" color-interpolation-filters="sRGB">
 <feGaussianBlur in="SourceAlpha" stdDeviation="1.1" result="b"/>
 <feSpecularLighting in="b" surfaceScale="2.6" specularConstant=".9" specularExponent="20" lighting-color="#fff6cf" result="s"><feDistantLight azimuth="235" elevation="48"/></feSpecularLighting>
 <feDiffuseLighting in="b" surfaceScale="1.7" diffuseConstant="1.34" lighting-color="#fff" result="d"><feDistantLight azimuth="235" elevation="60"/></feDiffuseLighting>
 <feColorMatrix in="SourceGraphic" values="1.08 0 0 0 .10  0 1.10 0 0 .09  0 0 1 0 .06  0 0 0 1 0" result="g"/>
 <feComposite in="g" in2="d" operator="arithmetic" k1="1" result="l"/><feComposite in="s" in2="SourceAlpha" operator="in" result="s2"/>
 <feComposite in="l" in2="s2" operator="arithmetic" k2="1" k3=".5" result="m"/><feComposite in="m" in2="SourceAlpha" operator="in"/></filter>
<filter id="rough" x="-5%" y="-5%" width="110%" height="110%"><feTurbulence type="fractalNoise" baseFrequency=".09" numOctaves="2" seed="4" result="n"/><feDisplacementMap in="SourceGraphic" in2="n" scale="1.5"/></filter>
<filter id="sh" x="-20%" y="-20%" width="140%" height="150%"><feDropShadow dx="1.5" dy="3" stdDeviation="2.6" flood-color="#1a0d04" flood-opacity=".55"/></filter>
<radialGradient id="glow"><stop offset="0" stop-color="#fff3c0" stop-opacity=".85"/><stop offset=".35" stop-color="#ffe08a" stop-opacity=".32"/><stop offset="1" stop-color="#ffe08a" stop-opacity="0"/></radialGradient>
<linearGradient id="dusk" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#050b22" stop-opacity=".62"/><stop offset=".6" stop-color="#0a1a44" stop-opacity="0"/></linearGradient></defs>'''
f1=lambda v:f'{v:.2f}'
def leaf(x,y,a,s,fill,vein=IV):
    d='M0,0 C-.12,-.18 -.08,-.45 .1,-.66 C.2,-.5 .34,-.42 .44,-.27 C.62,-.36 .85,-.2 1.22,0 C.85,.2 .62,.36 .44,.27 C.34,.42 .2,.5 .1,.66 C-.08,.45 -.12,.18 0,0Z'
    return f'<g transform="translate({f1(x)},{f1(y)}) rotate({f1(math.degrees(a))}) scale({s})"><path d="{d}" fill="{fill}" stroke="{INK}" stroke-width="{1.0/s}" stroke-linejoin="round"/><path d="M.08,0 L.9,0 M.3,-.03 L.16,-.4 M.3,.03 L.16,.4" stroke="{vein}" stroke-width="{.8/s}" fill="none" opacity=".85" stroke-linecap="round"/></g>'
def ball(x,y,a,r):
    o=''
    for k in (-.55,0,.55):
        l=r*(3.1 if k==0 else 2.5);o+=f'<path d="M{f1(x)},{f1(y)} q{f1(math.cos(a+k*1.5)*l*.6)},{f1(math.sin(a+k*1.5)*l*.6)} {f1(math.cos(a+k)*l)},{f1(math.sin(a+k)*l)}" stroke="{INK}" stroke-width=".7" fill="none"/>'
    return o+f'<circle cx="{f1(x)}" cy="{f1(y)}" r="{r}" fill="url(#gold)" stroke="{INK}" stroke-width=".9"/><circle cx="{f1(x-r*.3)}" cy="{f1(y-r*.35)}" r="{f1(r*.28)}" fill="#fff7d2" opacity=".9"/>'
def flower(x,y,r,c1,c2='url(#gold)'):
    o='';a0=R.random()*6
    for i in range(5):
        a=a0+i*2*math.pi/5;px,py=x+math.cos(a)*r*.62,y+math.sin(a)*r*.62
        o+=f'<circle cx="{f1(px)}" cy="{f1(py)}" r="{f1(r*.46)}" fill="{c1}" stroke="{INK}" stroke-width=".9"/><circle cx="{f1(px+math.cos(a)*r*.12)}" cy="{f1(py+math.sin(a)*r*.12)}" r="{f1(r*.17)}" fill="{IV}" opacity=".75"/>'
    return o+f'<circle cx="{f1(x)}" cy="{f1(y)}" r="{f1(r*.36)}" fill="{c2}" stroke="{INK}" stroke-width=".9"/>'
def stem(pts,col,w=2.4):
    d='M'+' L'.join(f'{f1(x)},{f1(y)}' for x,y in pts)
    return f'<path d="{d}" fill="none" stroke="{INK}" stroke-width="{w+1.5}" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{col}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{IV}" stroke-width="{w*.26}" opacity=".7" stroke-linecap="round"/>'
def curl(x,y,a,L,r0,side,cols,s=8,end='flower',every=17):
    """spiral branch: heading a, length L, start radius r0, turning side(+1/-1)"""
    pts=[(x,y)];o='';t=0;step=1.2;n=0;nxt=every*.9
    while t<L:
        k=side/(r0*(1-.80*t/L)+1.5);a+=k*step;x+=math.cos(a)*step;y+=math.sin(a)*step;pts.append((x,y));t+=step
        if t>nxt and t<L*.80:
            nxt+=every*(1-.35*t/L);n+=1;sd=-side if n%3 else side
            la=a+sd*1.15;q=s*(1-.4*t/L);px,py=x+math.cos(la)*q*.45,y+math.sin(la)*q*.45
            o+=ball(px+math.cos(la)*q*.35,py+math.sin(la)*q*.35,la,q*.33) if n%4==3 else leaf(px,py,la,q,cols[(n)%len(cols)])
    e=flower(x,y,s*.95,cols[1]) if end=='flower' else leaf(x,y,a,s*1.25,cols[0])
    return stem(pts,cols[-1],2.0)+o+e
def rinceau(L,h,P,cols,s=8.5,amp=.20,x0=0):
    """horizontal vine strip of length L, height h, period P. Every half period throws one volute, a gold leaf and a pair of ivy leaves."""
    y0=h/2;w=2*math.pi/P;Y=lambda x:y0+math.sin(x*w)*h*amp;o='';top=''
    pts=[(x0+i*2,Y(i*2)) for i in range(int(L/2)+1)];n=int(L/(P/2))
    for i in range(n):
        x=(i+.02)*P/2;sd=1 if i%2==0 else -1
        if x+P*.5>L:break
        c=[cols[(i+k)%len(cols)] for k in range(3)]
        o+=curl(x0+x,y0,-.75*sd,h*2.15,h*.40,sd,[c[1],'url(#gold)',c[2]] if i%2 else [c[1],c[2],c[0]],s,'flower' if i%3 else 'leaf',13)
        for u,q,f in((.30,1.25,'url(#gold)'),(.43,1.0,c[0])):
            X=x+P*u;a=math.atan(math.cos(X*w)*h*amp*w);la=a+sd*1.0
            if X<L-6: top+=leaf(x0+X,Y(X),la,s*q,f)
        X=x+P*.37;top+=ball(x0+X,Y(X)-sd*9,-sd*math.pi/2,2.9)
    return o+stem(pts,cols[0],3.0)+top+leaf(pts[-1][0],pts[-1][1],math.atan(math.cos(L*w)*h*amp*w),s*1.8,'url(#gold)')
def icon(n,x,y,s,fill,extra=''):
    b=IC[n]['body'].replace('fill="currentColor"','')
    return f'<g transform="translate({x},{y}) scale({s/512})" fill="{fill}" {extra}>{b}</g>'
def gilt(n,x,y,s,halo=INK):
    return icon(n,x,y,s,halo,f'stroke="{halo}" stroke-width="22" stroke-linejoin="round"')+f'<g filter="url(#gilt)">{icon(n,x,y,s,"url(#gold)")}</g>'
def star(x,y,r,n=8,fill='url(#gold)',inner=.34):
    p=' '.join(f'{f1(x+math.sin(i*math.pi/n)*(r if i%2==0 else r*inner))},{f1(y-math.cos(i*math.pi/n)*(r if i%2==0 else r*inner))}' for i in range(2*n))
    return f'<polygon points="{p}" fill="{fill}"/>'
def ridge(y,amp,seed,w=320,step=8):
    q=random.Random(seed);a=[(q.uniform(.6,1),q.uniform(30,110),q.random()*6) for _ in range(4)]
    return [(x,y-sum(k*math.sin(x/l*2+f) for k,l,f in a)*amp/3) for x in range(-4,w+8,step)]
def poly(pts,fill,base=330):
    d='M'+' L'.join(f'{f1(x)},{f1(y)}' for x,y in pts)
    return f'<path d="{d} L{pts[-1][0]},{base} L{pts[0][0]},{base}Z" fill="{fill}"/><path d="{d}" fill="none" stroke="{INK}" stroke-width="1.6"/>'
def mts(cx,cy,n,seed,spread=60,c='#f1e4bd'):
    q=random.Random(seed);o=''
    for (x,y) in sorted([(cx+q.uniform(-spread,spread),cy+q.uniform(-9,9)) for _ in range(n)],key=lambda p:p[1]):
        s=q.uniform(8,13);o+=f'<path d="M{f1(x-s*.7)},{f1(y+s*.5)} L{f1(x)},{f1(y-s*.7)} L{f1(x+s*.7)},{f1(y+s*.5)}" fill="#2a6b5c" stroke="{c}" stroke-width="1.5" stroke-linejoin="round" stroke-linecap="round"/><path d="M{f1(x+s*.14)},{f1(y-s*.2)} l{f1(s*.22)},{f1(s*.55)}" stroke="{c}" stroke-width="1"/>'
    return o

def frame(w,h,b=18,cols=('wizard','rose')):
    """illuminated bar frame, w x h, bar thickness b"""
    o=f'<rect x="1" y="1" width="{w-2}" height="{h-2}" fill="{INK}"/><g filter="url(#gesso)"><path fill-rule="evenodd" d="M2.4,2.4H{w-2.4}V{h-2.4}H2.4Z M{b},{b}V{h-b}H{w-b}V{b}Z" fill="url(#gold)"/></g>'
    q=4.6;g=''
    def seg(x,y,l,hz,c):
        t=b-2*q
        W,HH=(l,t) if hz else (t,l)
        s=f'<rect x="{f1(x)}" y="{f1(y)}" width="{f1(W)}" height="{f1(HH)}" fill="url(#p_{c})" stroke="{INK}" stroke-width="1"/>'
        n=max(2,int(l/11));d='';m='';
        for i in range(n):
            u=(i+.5)*l/n;cx,cy=(x+u,y+t/2) if hz else (x+t/2,y+u);r=t*.27
            sg=1 if i%2 else -1
            d+=(f'M{f1(cx-l/n/2)},{f1(cy)} q{f1(l/n/4)},{f1(sg*t*.75)} {f1(l/n/2)},0 t{f1(l/n/2)},0 ' if hz else f'M{f1(cx)},{f1(cy-l/n/2)} q{f1(sg*t*.75)},{f1(l/n/4)} 0,{f1(l/n/2)} t0,{f1(l/n/2)} ')
        return s+f'<path d="{d}" fill="none" stroke="{IV}" stroke-width="1.05" opacity=".92"/>'
    for hz,L in((True,w),(False,h)):
        n=3;gap=16;st=b+5;l=(L-2*st-gap*(n-1))/n
        for i in range(n):
            a=st+i*(l+gap)
            for k,e in enumerate((q,(h if hz else w)-b+q)):
                g+=seg(a,e,l,hz,cols[(i+k)%2]) if hz else seg(e,a,l,hz,cols[(i+k+1)%2])
            if i<n-1:
                for e in(b/2,(h if hz else w)-b/2):
                    x,y=(a+l+gap/2,e) if hz else (e,a+l+gap/2);g+=f'<circle cx="{f1(x)}" cy="{f1(y)}" r="4.1" fill="url(#p_vermilion)" stroke="{INK}" stroke-width=".9"/><circle cx="{f1(x-1)}" cy="{f1(y-1.2)}" r="1.1" fill="{IV}"/>'
    for x in(b/2,w-b/2):
        for y in(b/2,h-b/2):
            z=b*.78;g+=f'<rect x="{x-z}" y="{y-z}" width="{2*z}" height="{2*z}" fill="{INK}"/><g filter="url(#gesso)"><rect x="{x-z+1.3}" y="{y-z+1.3}" width="{2*z-2.6}" height="{2*z-2.6}" fill="url(#gold)"/></g>'+flower(x,y,b*.60,f'url(#p_{cols[0]})')
    return o+g
def initial(letter,cls,emblem,race='elf',w=330,h=330,lx=26,ls=290,ly=None,ex=134,ey=150,es=150,seed=2):
    q=random.Random(seed);b=18;i=''
    i+=f'<rect x="{b}" y="{b}" width="{w-2*b}" height="{h-2*b}" fill="url(#p_{cls})"/><rect x="{b}" y="{b}" width="{w-2*b}" height="{h-2*b}" fill="url(#dusk)"/>'
    mx,my=w*.70,h*.25
    i+=f'<circle cx="{mx}" cy="{my}" r="105" fill="url(#glow)" opacity=".5"/>'
    for r in(58,82,108,136): i+=f'<circle cx="{mx}" cy="{my}" r="{r}" fill="none" stroke="#f3d98a" stroke-width=".8" stroke-dasharray="1 5" stroke-linecap="round" opacity=".7"/>'
    for _ in range(26):
        x,y=q.uniform(24,w-24),q.uniform(24,h*.60)
        if math.hypot(x-mx,y-my)<46: continue
        i+=star(x,y,q.choice([2.2,2.6,3.4,5.6]),4,'#ffe9a4',.26)
    i+=f'<g filter="url(#gesso)"><path d="M{mx+4},{my-34} a34,34 0 1 0 30,46 a27,27 0 1 1 -30,-46Z" fill="url(#gold)"/></g>'
    # race scene
    i+=poly(ridge(h*.64,14,seed+4,w),'#3a6f86',h);i+=mts(w*.36,h*.655,7,5,46,'#cfe0dc')
    if race=='elf': i+=icon('elven-castle',w*.70,h*.40,86,INK,f'stroke="{INK}" stroke-width="26"')+icon('elven-castle',w*.70,h*.40,86,'#f3e8c8')
    if race=='dwarf': i+=mts(w*.8,h*.60,9,8,44,'#e9dcb4')
    if race=='halfling': i+=icon('hobbit-dwelling',w*.66,h*.50,72,INK,f'stroke="{INK}" stroke-width="26"')+icon('hobbit-dwelling',w*.66,h*.50,72,'#e9dcb4')
    if race=='human': i+=icon('castle',w*.68,h*.44,78,INK,f'stroke="{INK}" stroke-width="26"')+icon('castle',w*.68,h*.44,78,'#e9dcb4')
    i+=poly(ridge(h*.73,11,seed+9,w),'url(#p_verdigris)',h);i+=poly(ridge(h*.86,8,seed+13,w),'#173f3a',h)
    for _ in range(46):
        x=q.uniform(20,w-20);y=q.uniform(h*.80,h*.93);i+=f'<path d="M{f1(x)},{f1(y)} q-1,-4 -3,-6 M{f1(x)},{f1(y)} q0,-5 1,-8 M{f1(x)},{f1(y)} q1,-4 4,-5" stroke="#8fc0a0" stroke-width=".9" fill="none" opacity=".75"/>'
    # rays behind the emblem
    cx,cy=ex+es/2,ey+es*.45
    i+=f'<circle cx="{cx}" cy="{cy}" r="{es*.78}" fill="url(#glow)"/>'
    ly=ly or h*.5+ls*.36
    lt=lambda e:f'<text x="{lx}" y="{ly}" font-family="Uncial" font-size="{ls}" {e}>{letter}</text>'
    L=lt(f'fill="{INK}" stroke="{INK}" stroke-width="17" stroke-linejoin="round" filter="url(#sh)"')+f'<g filter="url(#gesso)">'+lt('fill="url(#gold)" stroke="url(#gold)" stroke-width="11" stroke-linejoin="round"')+'</g>'
    L+=lt(f'fill="url(#p_vermilion)" stroke="{INK}" stroke-width="1.1"')+lt(f'fill="none" stroke="#f6c9a0" stroke-width=".9" stroke-dasharray=".1 4.6" stroke-linecap="round" transform="translate(0,0)"')
    i+=L
    i+=gilt(emblem,ex,ey,es)
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{DEFS}{frame(w,h,b,(cls if cls!="sorcerer" else "wizard","rose" if cls not in("bard","sorcerer") else "verdigris"))}<svg x="{b}" y="{b}" width="{w-2*b}" height="{h-2*b}" viewBox="{b} {b} {w-2*b} {h-2*b}">{i}</svg><rect x="{b}" y="{b}" width="{w-2*b}" height="{h-2*b}" fill="none" stroke="{INK}" stroke-width="1.6"/></svg>'
def svg(w,h,b):return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{DEFS}{b}</svg>'
VC=['url(#p_wizard)','url(#p_rose)','url(#p_verdigris)','url(#gold)']
def bar(h,cls='wizard'):
    """bar border that drops from the initial and turns into a vine at its foot. bar centre x=70"""
    x=70;o='';w=17;bh=h-62
    o+=f'<path d="M{x-w/2-3},0 V{bh} l{w/2+3},16 l{w/2+3},-16 V0Z" fill="{INK}"/><g filter="url(#gesso)"><path d="M{x-w/2-1.6},0 V{bh-1} l{w/2+1.6},14 l{w/2+1.6},-14 V0Z" fill="url(#gold)"/></g>'
    y=4;i=0
    while y<bh-20:
        l=min(58,bh-14-y);c=(cls,'rose')[i%2]
        o+=f'<rect x="{x-5}" y="{y}" width="10" height="{l-7}" fill="url(#p_{c})" stroke="{INK}" stroke-width="1"/>'
        d=''.join(f'M{x},{f1(y+k*10+1)} q{(4 if k%2 else -4)*1.6},5 0,10 ' for k in range(int((l-8)/10)))
        o+=f'<path d="{d}" stroke="{IV}" stroke-width="1" fill="none"/>';y+=l;i+=1
    return o,bh
def leftbar(h=660):
    o,bh=bar(h);s=''
    for i,y in enumerate((276,404,534)):     # sprays into the outer margin
        c=[VC[i%3],VC[(i+1)%3],VC[(i+2)%3]];d=-1 if i%2 else 1
        s+=curl(62,y,math.pi-d*.8,104,21,d,c,10,'flower' if i%2 else 'leaf',14)
    return svg(420,h,s+o)
def foot(L=1130,h=50):
    q=rinceau(L-70,h,176,VC[:3],9.5)
    return svg(L,h+14,f'<g transform="translate(6,7)">{q}</g>')
def topvine(L=850,h=50):return svg(L,h+14,f'<g transform="translate(4,6)">{rinceau(L-36,h,176,VC[:3],9.5)}</g>')
def versal(ch,col='wizard',pen=RED,tail=150):
    s=58;p='';q=random.Random(ord(ch))
    def spir(cx,cy,r,t0,dr):
        pts=[(cx+math.cos(t0+dr*k*.24)*r*(1-k/34),cy+math.sin(t0+dr*k*.24)*r*(1-k/34)) for k in range(33)]
        return 'M'+' L'.join(f'{f1(a)},{f1(b)}' for a,b in pts)
    ox,oy=26,8
    for gx in range(4):
        for gy in range(4):
            cx,cy=ox+7.5+gx*14.4,oy+7.5+gy*14.4;p+=spir(cx,cy,7.0,q.random()*6,1 if (gx+gy)%2 else -1)
    o=f'<path d="{p}" stroke="{pen}" stroke-width=".75" fill="none" opacity=".8"/>'
    o+=f'<path d="M{ox-2},{oy-3} H{ox+s+2} M{ox-5},{oy-6} H{ox+s*.8} M{ox-2},{oy-3} V{oy+s+3} M{ox-5},{oy-6} V{oy+s+tail*.72} M{ox-2},{oy+s+3} H{ox+s+2} M{ox+s+2},{oy-3} V{oy+s+3}" stroke="{pen}" stroke-width=".95" fill="none"/>'
    yb=oy+s+tail*.72
    o+=f'<path d="M{ox-2},{oy+s+3} q-1,{tail*.3} -7,{tail*.5} M{ox-5},{yb} q-1,16 -10,18 q-8,0 -7,-8 q1,-6 7,-4 M{ox-5},{oy+s+16} q-11,-3 -12,7 q0,8 9,5 M{ox-5},{oy+s+42} q-11,-3 -12,7 q0,8 9,5 M{ox+s*.8},{oy-6} q14,-1 22,3 q6,4 1,6 q-5,0 -3,-5" stroke="{pen}" stroke-width=".95" fill="none" stroke-linecap="round"/>'
    for k in range(3): o+=f'<circle cx="{ox-8.5}" cy="{oy+8+k*9}" r="1.9" fill="{pen}"/>'
    t=lambda e:f'<text x="{ox+s/2}" y="{oy+s*.86}" text-anchor="middle" font-family="Uncial" font-size="61" {e}>{ch}</text>'
    return svg(112,oy+s+tail,o+t(f'fill="#eee4ca" stroke="#eee4ca" stroke-width="6"')+t(f'fill="url(#p_{col})" stroke="url(#p_{col})" stroke-width="1.8" filter="url(#rough)"'))
def roundel(kind):
    c=52;o=''
    if kind=='key':
        o=f'<g filter="url(#sh)"><circle cx="{c}" cy="{c}" r="47" fill="{INK}"/></g><g filter="url(#gesso)"><path fill-rule="evenodd" d="M{c-46},{c} a46,46 0 1 0 92,0 a46,46 0 1 0 -92,0Z M{c-35},{c} a35,35 0 1 0 70,0 a35,35 0 1 0 -70,0Z" fill="url(#gold)"/></g><circle cx="{c}" cy="{c}" r="35" fill="url(#p_wizard)" stroke="{INK}" stroke-width="1.3"/><circle cx="{c}" cy="{c}" r="31.5" fill="none" stroke="#f3d98a" stroke-width="1" stroke-dasharray=".1 4.4" stroke-linecap="round"/>'
        for i in range(12):
            a=i*math.pi/6;o+=f'<circle cx="{f1(c+math.cos(a)*40.6)}" cy="{f1(c+math.sin(a)*40.6)}" r="2.6" fill="url(#p_{"vermilion" if i%2 else "wizard"})" stroke="{INK}" stroke-width=".7"/>'
    else:
        o=f'<g filter="url(#sh)"><circle cx="{c}" cy="{c}" r="40" fill="{INK}"/></g><circle cx="{c}" cy="{c}" r="38.6" fill="#f3ead2"/><circle cx="{c}" cy="{c}" r="35.6" fill="none" stroke="url(#gold)" stroke-width="4"/><circle cx="{c}" cy="{c}" r="33" fill="none" stroke="{INK}" stroke-width="1"/>'
    return svg(104,104,o)
def shield(cls='wizard'):
    S='M75,6 C52,16 30,17 12,14 C8,70 14,128 75,170 C136,128 142,70 138,14 C120,17 98,16 75,6Z'
    dia=''.join(f'<path d="M{x},0 l90,180 M{x+90},0 l-90,180" />' for x in range(-60,200,18))
    o=f'<g filter="url(#sh)"><path d="{S}" fill="{INK}" stroke="{INK}" stroke-width="5"/></g><g filter="url(#gesso)"><path d="{S}" fill="url(#gold)" stroke="url(#gold)" stroke-width="2"/></g>'
    I='<g transform="translate(9.4,10.8) scale(.875)">'
    o+=I+f'<clipPath id="k"><path d="{S}"/></clipPath><path d="{S}" fill="url(#p_{cls})" stroke="{INK}" stroke-width="2"/><g clip-path="url(#k)"><g stroke="#6f90cf" stroke-width=".9" opacity=".5" fill="none">{dia}</g><path d="M0,0H150V42H0Z" fill="url(#p_vermilion)" stroke="{INK}" stroke-width="1.6"/></g></g>'
    for x in(48,75,102): o+=star(x,33,8.5,6,'url(#gold)',.5)
    return svg(150,182,o)
def slot(full):
    c=26
    if full:o=star(c,c,25,8,INK,.62)+f'<g filter="url(#gesso)">{star(c,c,22.6,8,"url(#gold)",.60)}</g><circle cx="{c}" cy="{c}" r="8" fill="url(#p_wizard)" stroke="{INK}" stroke-width="1.2"/><circle cx="{c-2.4}" cy="{c-2.6}" r="2.1" fill="#dfe8ff"/>'
    else:o=star(c,c,22,8,'none',.60).replace('/>',f' stroke="{INK}" stroke-width="1.6"/>')
    return svg(52,52,o)
def mini(cls,ic,seed):
    q=random.Random(seed);d='';w=112
    for a in range(0,8):
        for b_ in range(0,8):
            x,y=a*14+7,b_*14+7;d+=f'<path d="M{x-7},{y} L{x},{y-7} L{x+7},{y} L{x},{y+7}Z" fill="none"/>'
    o=f'<g filter="url(#sh)"><rect x="4" y="4" width="{w-8}" height="{w-8}" fill="{INK}"/></g><g filter="url(#gesso)"><rect x="5.4" y="5.4" width="{w-10.8}" height="{w-10.8}" fill="url(#gold)"/></g><rect x="11" y="11" width="{w-22}" height="{w-22}" fill="url(#p_{cls})" stroke="{INK}" stroke-width="1.4"/><svg x="11.7" y="11.7" width="{w-23.4}" height="{w-23.4}"><g stroke="#ffe9b0" stroke-width=".8" opacity=".30">{d}</g></svg>'
    return svg(w,w,o+gilt(ic,24,24,64))
def filler(k):
    o='';L=240;h=14
    c=('vermilion','wizard')[k%2];d=''.join(f'M{x},7 q5,-9 10,0 t10,0 ' for x in range(4,L-40,20))
    o+=f'<path d="{d}" fill="none" stroke="url(#p_{c})" stroke-width="2.1"/>'
    for x in range(9,L-44,10): o+=f'<circle cx="{x}" cy="7" r="1.5" fill="url(#p_{"wizard" if k%2==0 else "vermilion"})"/>'
    return svg(L,h,o+ball(L-26,7,0,4.6))
def tab(cls,w=78,h=88):
    d=f'M0,3 H{w-20} Q{w-6},3 {w-6},17 V{h-20} Q{w-6},{h-8} {w-20},{h-8} H0Z'
    return svg(w,h,f'<g filter="url(#sh)"><path d="{d}" fill="{INK}"/></g><path d="{d}" fill="url(#p_{cls})"/><path d="{d}" fill="none" stroke="#000" stroke-opacity=".45" stroke-width="2"/><path d="M0,9 H{w-21} Q{w-12},9 {w-12},18 V{h-22} Q{w-12},{h-14} {w-21},{h-14} H0" fill="none" stroke="#f3d9a0" stroke-width="1.2" stroke-dasharray="5 4" opacity=".75"/>')
def plaque(w=300,h=70,cls='vermilion'):
    d=lambda i:f'M{i+12},{i} H{w-12-i} Q{w-12-i},{i+12} {w-i},{i+12} V{h-12-i} Q{w-12-i},{h-12-i} {w-12-i},{h-i} H{12+i} Q{12+i},{h-12-i} {i},{h-12-i} V{i+12} Q{i+12},{i+12} {i+12},{i}Z'
    return svg(w,h+6,f'<g filter="url(#sh)"><path d="{d(3)}" fill="{INK}"/></g><g filter="url(#gesso)"><path d="{d(4)}" fill="url(#gold)"/></g><path d="{d(9)}" fill="url(#p_{cls})" stroke="{INK}" stroke-width="1.3"/>')
def pt(r,a,c):return c+math.cos(a)*r,c+math.sin(a)*r
def wedge(r0,r1,a0,a1,c):
    (x0,y0),(x1,y1),(x2,y2),(x3,y3)=pt(r0,a0,c),pt(r1,a0,c),pt(r1,a1,c),pt(r0,a1,c)
    return f'M{f1(x0)},{f1(y0)} L{f1(x1)},{f1(y1)} A{r1},{r1} 0 0 1 {f1(x2)},{f1(y2)} L{f1(x3)},{f1(y3)} A{r0},{r0} 0 0 0 {f1(x0)},{f1(y0)}Z'
CLS=[('wizard','spell-book'),('barbarian','battle-axe'),('bard','lyre'),('cleric','candle-light'),('druid','deer-head'),('fighter','crossed-swords'),('monk','meditation'),('paladin','winged-sword'),('ranger','high-shot'),('rogue','hood'),('sorcerer','spiked-dragon-head'),('warlock','warlock-eye')]
RO=dict(o=452,t=436,s1=418,s0=226,i=214)
def diaper(a0,a1,c):
    d='';r0,r1=RO['s0']+12,RO['s1']-17;b0,b1=a0+.03,a1-.03;n=5;m=5
    for i in range(n):
        for j in range(m):
            f=lambda u,v:pt(r0+(r1-r0)*u/m,b0+(b1-b0)*v/n,c)
            p=[f(j,i+.5),f(j+.5,i+1),f(j+1,i+.5),f(j+.5,i)]
            d+='M'+' L'.join(f'{f1(x)},{f1(y)}' for x,y in p)+'Z'
    return f'<path d="{d}" fill="none" stroke="#fff0c4" stroke-width=".8" opacity=".17"/>'
def volvelle():
    c=480;o=f'<g filter="url(#sh)"><circle cx="{c}" cy="{c+3}" r="{RO["o"]+1}" fill="#241509"/></g><clipPath id="dc"><circle cx="{c}" cy="{c}" r="{RO["o"]}"/></clipPath><image href="../tex/vellum_disc_src.png" x="{c-560}" y="{c-560}" width="1120" height="1120" clip-path="url(#dc)"/><circle cx="{c}" cy="{c}" r="{RO["o"]-1}" fill="none" stroke="#8d6d43" stroke-width="1.5" opacity=".6"/>'
    for i in range(360):
        a=math.radians(i);l=14 if i%30==0 else 10 if i%10==0 else 6
        (x,y),(X,Y)=pt(RO['t'],a,c),pt(RO['t']-l if 0 else RO['t']+l*.75,a,c);o+=f'<path d="M{f1(x)},{f1(y)} L{f1(X)},{f1(Y)}" stroke="{INK}" stroke-width="{1.5 if i%10==0 else .8}"/>'
    o+=f'<circle cx="{c}" cy="{c}" r="{RO["t"]}" fill="none" stroke="{INK}" stroke-width="1.6"/><circle cx="{c}" cy="{c}" r="{(RO["t"]+RO["s1"])/2}" fill="none" stroke="url(#p_vermilion)" stroke-width="6"/>'
    for i in range(72):
        x,y=pt((RO['t']+RO['s1'])/2,math.radians(i*5+2.5),c);o+=f'<circle cx="{f1(x)}" cy="{f1(y)}" r="1.5" fill="{IV}"/>'
    o+=f'<circle cx="{c}" cy="{c}" r="{RO["s1"]+1}" fill="{INK}"/><g filter="url(#gesso)"><path fill-rule="evenodd" d="M{c-RO["s1"]},{c} a{RO["s1"]},{RO["s1"]} 0 1 0 {2*RO["s1"]},0 a{RO["s1"]},{RO["s1"]} 0 1 0 {-2*RO["s1"]},0Z M{c-RO["i"]},{c} a{RO["i"]},{RO["i"]} 0 1 0 {2*RO["i"]},0 a{RO["i"]},{RO["i"]} 0 1 0 {-2*RO["i"]},0Z" fill="url(#gold)"/></g>'
    o+=f'<radialGradient id="sink" gradientUnits="userSpaceOnUse" cx="{c}" cy="{c}" r="{RO["s1"]}"><stop offset=".53" stop-color="#150a04" stop-opacity=".42"/><stop offset=".75" stop-color="#150a04" stop-opacity=".22"/><stop offset="1" stop-color="#150a04" stop-opacity=".34"/></radialGradient>'
    for i,(k,ic) in enumerate(CLS):
        m=math.radians(i*30);a0,a1=m-math.radians(14.2),m+math.radians(14.2)
        o+=f'<path d="{wedge(RO["s0"]+3,RO["s1"]-8,a0,a1,c)}" fill="url(#p_{k})" stroke="{INK}" stroke-width="1.6"/><path d="{wedge(RO["s0"]+3,RO["s1"]-8,a0,a1,c)}" fill="url(#sink)"/>{diaper(a0,a1,c)}<path d="{wedge(RO["s0"]+9,RO["s1"]-14,a0+.022,a1-.022,c)}" fill="none" stroke="#fff0c4" stroke-width="1" stroke-dasharray=".1 5" stroke-linecap="round" opacity=".75"/>'
    o+=f'<clipPath id="hb"><circle cx="{c}" cy="{c}" r="{RO["i"]}"/></clipPath><image href="../tex/vellum_disc_src.png" x="{c-460}" y="{c-460}" width="980" height="980" clip-path="url(#hb)"/>'
    o+=f'<circle cx="{c}" cy="{c}" r="{RO["i"]}" fill="none" stroke="{INK}" stroke-width="2"/><circle cx="{c}" cy="{c}" r="{RO["i"]-8}" fill="none" stroke="url(#p_wizard)" stroke-width="3"/>'
    for i in range(48):                       # sun rays round the hub
        a=math.radians(i*7.5);r=RO['i']-13;l=22 if i%2==0 else 13;(x0,y0),(x1,y1),(x2,y2)=pt(r,a-.035,c),pt(r-l,a,c),pt(r,a+.035,c)
        o+=f'<path d="M{f1(x0)},{f1(y0)} Q{f1((x0+x1)/2+2)},{f1((y0+y1)/2)} {f1(x1)},{f1(y1)} L{f1(x2)},{f1(y2)}Z" fill="{"url(#gold)" if i%2==0 else "url(#p_vermilion)"}" stroke="{INK}" stroke-width=".7"/>'
    return svg(960,960,o)
def pick():
    """selected sector: larger, gilt, sits at 3 o'clock above the wheel"""
    c=620;a=math.radians(16.6);d=wedge(208,532,-a,a,c);W=360;HH=360;X=c+190;Y=c-180
    o=f'<g filter="url(#sh)"><path d="{d}" fill="{INK}" stroke="{INK}" stroke-width="7" stroke-linejoin="round"/></g><g filter="url(#gesso)"><path d="{d}" fill="url(#gold)" stroke="url(#gold)" stroke-width="3" stroke-linejoin="round"/></g><path d="{wedge(224,516,-a+.034,a-.034,c)}" fill="url(#p_wizard)" stroke="{INK}" stroke-width="1.8"/><path d="{wedge(231,509,-a+.056,a-.056,c)}" fill="none" stroke="#ffeeb8" stroke-width="1.5" stroke-dasharray=".1 6" stroke-linecap="round"/>'
    q=random.Random(5)
    for _ in range(26):
        r,t=q.uniform(245,495),q.uniform(-a+.09,a-.09);x,y=pt(r,t,c);o+=star(x,y,q.choice([2,2.6,4]),4,'#ffe9a4',.28)
    o+=f'<circle cx="{c+392}" cy="{c-34}" r="100" fill="url(#glow)"/>'+gilt('spell-book',c+322,c-100,128)
    tip=f'M{c+534},{c-15} L{c+552},{c} L{c+534},{c+15}Z';o+=f'<path d="{tip}" fill="{INK}" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="{tip}" fill="url(#gold)"/>'
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="{W+30}" height="{HH}" viewBox="{X} {Y} {W+30} {HH}">{DEFS}{o}</svg>'
ICONS='acid magic-swirl sparkles invisible burning-embers missile-swarm sonic-shout magic-shield charm checked-shield bo fist spell-book shirt swap-bag pouch-with-beads knapsack gem-pendant two-coins semi-closed-eye heart-inside night-sky owl pocket-bow star-swirl moon church pointing snail rabbit run feather hearts perspective-dice-six-faces-six shield raven scroll-quill quill crossed-swords book-cover broadsword all-seeing-eye pointy-hat polar-star robe sleepy eyeball burning-eye'.split()
def ribbon():
    def tail(x,dx,c):
        d=f'M{x},0 q{dx*.2},50 {dx},112 l14,-7 l10,12 q{-dx*.6},-52 {-dx*.5+6},-117Z'
        return f'<g filter="url(#sh)"><path d="{d}" fill="{INK}" stroke="{INK}" stroke-width="2"/></g><path d="{d}" fill="url(#p_{c})"/><path d="M{x+6},0 q{dx*.2},50 {dx},106 M{x+17},0 q{dx*.16},50 {dx*.86},104" stroke="#f3d98a" stroke-width="1.2" fill="none" opacity=".8"/>'
    return svg(170,140,tail(52,-34,'wizard')+tail(92,26,'verdigris'))
def jobs():
    J={'ribbon':(170,140,ribbon()),'initial_sheet':(330,330,initial('I','wizard','spell-book',lx=36,ls=292,ex=138,ey=146,es=152)),
       'initial_class':(300,300,initial('W','wizard','crystal-ball','none',w=300,h=300,lx=30,ls=196,ly=192,ex=164,ey=152,es=122,seed=6)),
       'bar':(420,660,leftbar()),'foot':(1130,64,foot()),'topvine':(850,64,topvine()),'roundel':(104,104,roundel('p')),'roundel_key':(104,104,roundel('key')),
       'shield':(150,182,shield()),'slot_full':(52,52,slot(1)),'slot_empty':(52,52,slot(0)),'filler0':(240,14,filler(0)),'filler1':(240,14,filler(1)),
       'snail':(80,60,svg(80,60,icon('snail',8,-4,62,INK,f'stroke="{INK}" stroke-width="34" stroke-linejoin="round"')+icon('snail',8,-4,62,'url(#p_rose)'))),'step_done':(40,40,svg(40,40,'<circle cx="20" cy="20" r="9" fill="url(#gold)" stroke="#0c2230" stroke-width="1"/><path d="M15.5,20.5 l3.4,3.6 l6,-7.6" fill="none" stroke="#2a1a10" stroke-width="2.4"/>')),'step_on':(40,40,svg(40,40,star(20,20,19.5,8,INK,.62)+f'<g filter="url(#gesso)">{star(20,20,17.4,8,"url(#gold)",.6)}</g><circle cx="20" cy="20" r="5.6" fill="url(#p_vermilion)" stroke="{INK}"/>')),'step_off':(40,40,svg(40,40,'<circle cx="20" cy="20" r="8" fill="#0c2230" stroke="#d8c690" stroke-width="2.4"/>')),
       'filler_gold':(120,10,svg(120,10,'<path d="'+''.join(f'M{x},5 q5,-7 10,0 t10,0 ' for x in range(0,120,20))+'" fill="none" stroke="#e9bd4e" stroke-width="2.2"/>')),'scrim':(1920,110,svg(1920,110,'<linearGradient id="q" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#04121a" stop-opacity=".85"/><stop offset=".6" stop-color="#04121a" stop-opacity=".6"/><stop offset="1" stop-color="#04121a" stop-opacity="0"/></linearGradient><rect width="1920" height="110" fill="url(#q)"/>')),
       'stud':(24,24,svg(24,24,f'<circle cx="12" cy="12" r="9.6" fill="#3a0b06"/><g filter="url(#gesso)"><circle cx="12" cy="12" r="8.2" fill="url(#gold)"/></g>')),'mark':(20,20,svg(20,20,f'<path d="M10,0 L19,10 L10,20 L1,10Z" fill="{INK}"/><path d="M10,3.2 L16.2,10 L10,16.8 L3.8,10Z" fill="#e3b23a"/>')),'plaque':(300,76,plaque()),'plaque_blue':(200,76,plaque(200,70,'wizard')),'volvelle':(960,960,volvelle()),'pick':(390,360,pick())}
    for c,i,s in(('barbarian','burning-embers',1),('wizard','missile-swarm',2),('bard','sonic-shout',3),('verdigris','magic-shield',4)):J['mini_'+i]=(112,112,mini(c,i,s))
    for ch,c,p in(('S','wizard',RED),('A','vermilion',BLUE),('F','vermilion',BLUE),('G','wizard',RED),('T','wizard',RED),('C','vermilion',BLUE)):J['versal_'+ch]=(112,216,versal(ch,c,p,90 if ch=='A' else 150))
    for c in('vermilion','wizard','verdigris'):J['tab_'+c]=(78,88,tab(c))
    for n in ICONS:J['ic_'+n]=(80,80,svg(80,80,f'<g filter="url(#rough)">{icon(n,2,2,76,"#fff")}</g>'))
    for c,n in CLS:J['em_'+c]=(110,110,svg(110,110,gilt(n,11,11,88)))
    for l,c,n,r,kw in(('B','barbarian','battle-axe','dwarf',{}),('M','cleric','candle-light','human',{'ls':186,'ly':206}),('T','ranger','high-shot','halfling',{}),('Q','warlock','warlock-eye','elf',{}),('E','druid','deer-head','human',{}),('S','rogue','hood','halfling',{})):
        J['proof_'+l]=(330,330,initial(l,c,n,r,**{**dict(lx=34,ls=230,ly=226,ex=172,ey=168,es=128,seed=ord(l)),**kw}))
    return J
if __name__=='__main__':
    want=sys.argv[1:]
    with sync_playwright() as p:
        b=p.chromium.launch();c=b.new_context(viewport={'width':1920,'height':1000},device_scale_factor=2);g=c.new_page();tmp=os.path.join(H,'_bake.html')
        for k,(w,h,s) in jobs().items():
            if want and not any(k.startswith(x) for x in want):continue
            open(tmp,'w').write(f'<link rel=stylesheet href="../fonts/fonts.css"><style>body{{margin:0;background:transparent}}svg{{display:block}}</style><span style="font-family:Uncial;position:absolute;top:-99px">x</span>{s}')
            g.goto('file://'+tmp);g.evaluate('document.fonts.ready');g.wait_for_timeout(60)
            g.screenshot(path=f'{T}/{k}.png',omit_background=True,clip=dict(x=0,y=0,width=w,height=h))
        os.remove(tmp);b.close()
