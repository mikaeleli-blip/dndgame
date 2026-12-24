from playwright.sync_api import sync_playwright
import cv2,numpy as np
from audit import J
def lum(c): c=np.asarray(c)/255.; c=np.where(c<=.03928,c/12.92,((c+.055)/1.055)**2.4); return c@np.array([.2126,.7152,.0722])
import re
J2=J.replace("parseFloat(getComputedStyle(t.parentElement).fontSize)","getComputedStyle(t.parentElement).color")
with sync_playwright() as p:
    b=p.chromium.launch();pg=b.new_page(viewport={'width':1920,'height':1080})
    for n in('sheet','class'):
        pg.goto(f'file:///home/claude/design/relic/{n}.html');pg.wait_for_timeout(500);T=pg.evaluate(J2)
        pg.add_style_tag(content='*{color:transparent!important;text-shadow:none!important}');pg.screenshot(path='/tmp/bg.png');im=cv2.cvtColor(cv2.imread('/tmp/bg.png'),cv2.COLOR_BGR2RGB);R=[]
        for t,x,y,r,d,c in T:
            v=[float(q) for q in re.findall(r'[\d.]+',c)]
            if len(v)>3 and v[3]==0: continue
            q=im[int(y)+3:int(d)-3,int(x):int(r)].reshape(-1,3); L=np.percentile(lum(q),90); f=lum(v[:3]); R.append(((max(f,L)+.05)/(min(f,L)+.05),t))
        R.sort(); print(n,[(round(a,1),t) for a,t in R[:7]])
