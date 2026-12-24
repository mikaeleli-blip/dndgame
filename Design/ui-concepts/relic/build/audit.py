from playwright.sync_api import sync_playwright
J='''()=>{const o=[];const w=document.createTreeWalker(document.body,NodeFilter.SHOW_TEXT);while(w.nextNode()){const t=w.currentNode;if(!t.data.trim()||t.parentElement.closest('script,style'))continue;const r=document.createRange();r.selectNodeContents(t);for(const b of r.getClientRects())o.push([t.data.trim(),b.x,b.y,b.right,b.bottom,parseFloat(getComputedStyle(t.parentElement).fontSize)])}return o}'''
def main():
  with sync_playwright() as p:
      b=p.chromium.launch();pg=b.new_page(viewport={'width':1920,'height':1080})
      for n in('sheet','class'):
          pg.goto(f'file:///home/claude/design/relic/{n}.html');pg.wait_for_timeout(500);T=pg.evaluate(J)
          print(n,len(T),'min font',min(t[5] for t in T),'offscreen',[t[0] for t in T if t[1]<0 or t[3]>1920 or t[4]>1080])
          for i,a in enumerate(T):
              for c in T[i+1:]:
                  ox=min(a[3],c[3])-max(a[1],c[1]);oy=min(a[4],c[4])-max(a[2],c[2])
                  if ox>1 and oy>.30*min(a[4]-a[2],c[4]-c[2]): print('overlap',a[0],'|',c[0],round(oy))

if __name__=='__main__': main()
