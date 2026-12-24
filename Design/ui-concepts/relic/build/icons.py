# rasterise game-icons glyphs (CC BY 3.0) to alpha masks + export flat white PNG glyphs
import json,sys,base64
from playwright.sync_api import sync_playwright
D=json.load(open('node_modules/@iconify-json/game-icons/icons.json'))['icons']
names=open('iconlist.txt').read().split()
miss=[n for n in names if n not in D]
print('missing',miss)
with sync_playwright() as p:
    b=p.chromium.launch();pg=b.new_page(viewport={'width':1024,'height':1024})
    for n in names:
        if n in miss: continue
        body=D[n]['body'].replace('currentColor','#fff')
        pg.set_content(f'<body style="margin:0;background:transparent"><svg width=1024 height=1024 viewBox="0 0 512 512">{body}</svg>')
        pg.screenshot(path=f'masks/{n}.png',omit_background=True)
    b.close()
