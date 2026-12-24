const img=(n,x,y,w)=>`<img src="tex/${n}.png" style="left:${x}px;top:${y}px;width:${w}px">`;
const T=(s,x,y,c='',st='')=>`<div class="t ${c}" style="left:${x}px;top:${y}px;${st}">${s}</div>`;
const ic=(n,x,y,s,c)=>`<div class=ic style="left:${x}px;top:${y}px;width:${s}px;height:${s}px;background:${c};-webkit-mask-image:url(tex/ic_${n}.png)"></div>`;
const head=(v,r,x,y)=>T(r,x+61,y+3,'goth ink','font-size:50px;line-height:54px');
const cv=document.createElement('canvas').getContext('2d');
const W=(s,b)=>{cv.font=`${b?700:500} 20px Garamond`;return cv.measureText(s).width+8};

// text measured after fonts load, so every page renders inside go()
const go=f=>Promise.all(['700 20px Goth','500 20px Garamond','700 20px Garamond','italic 500 20px Garamond'].map(x=>document.fonts.load(x))).then(()=>{document.getElementById('root').innerHTML=f()});
