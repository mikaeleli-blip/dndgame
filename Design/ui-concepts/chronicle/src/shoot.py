"""Render sheet.html and class.html to PNG (served over http so CSS masks load)."""
import http.server,threading,functools,os,sys
from playwright.sync_api import sync_playwright
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')
class Q(http.server.SimpleHTTPRequestHandler):
    def log_message(s,*a):pass
s=http.server.ThreadingHTTPServer(('127.0.0.1',0),functools.partial(Q,directory=R));threading.Thread(target=s.serve_forever,daemon=True).start()
CHK='''()=>{const t=[...document.querySelectorAll('.t')].filter(e=>e.innerText.trim()).map(e=>{const r=document.createRange();r.selectNodeContents(e);const b=r.getBoundingClientRect();return{s:e.innerText,x:b.left,y:b.top,r:b.right,b:b.bottom,f:parseFloat(getComputedStyle(e).fontSize)}});
const o=[];t.forEach((a,i)=>{if(a.f<15)o.push('small '+a.s);if(a.r>1905||a.b>1078||a.x<4||a.y<0)o.push('out '+a.s);t.slice(i+1).forEach(c=>{const w=Math.min(a.r,c.r)-Math.max(a.x,c.x),h=Math.min(a.b,c.b)-Math.max(a.y,c.y);if(w>1&&h>Math.min(a.f,c.f)*.45)o.push('overlap '+a.s+' | '+c.s)})});return o}'''
with sync_playwright() as p:
    b=p.chromium.launch();g=b.new_page(viewport={'width':1920,'height':1080})
    for n in sys.argv[1:] or ('sheet','class'):
        g.goto(f'http://127.0.0.1:{s.server_port}/{n}.html');g.evaluate('document.fonts.ready');g.wait_for_timeout(700);g.screenshot(path=f'{R}/{n}.png');print(n,g.evaluate(CHK))
