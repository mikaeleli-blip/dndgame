import sys
from playwright.sync_api import sync_playwright
with sync_playwright() as p:
    b=p.chromium.launch(); 
    for f,o in zip(sys.argv[1::2],sys.argv[2::2]):
        pg=b.new_page(viewport={'width':1920,'height':1080}); pg.on('pageerror',lambda e:print('ERR',e))
        pg.goto('file:///home/claude/design/heroic/'+f); pg.evaluate('document.fonts.ready'); pg.wait_for_timeout(500); pg.screenshot(path='/home/claude/design/heroic/'+o)
    b.close()
