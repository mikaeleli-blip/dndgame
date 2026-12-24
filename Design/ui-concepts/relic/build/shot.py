import sys
from playwright.sync_api import sync_playwright
src,out,w,h=sys.argv[1],sys.argv[2],int(sys.argv[3]),int(sys.argv[4])
with sync_playwright() as p:
    b=p.chromium.launch();pg=b.new_page(viewport={'width':w,'height':h})
    pg.on('console',lambda m:print(m.text))
    pg.goto('file://'+src);pg.evaluate('document.fonts.ready');pg.wait_for_timeout(500);pg.screenshot(path=out);b.close()
