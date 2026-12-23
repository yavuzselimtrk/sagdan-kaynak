// Arka cam yazısının köşelerini (alt sol, alt sağ, üst sol, üst sağ) araç başına yazar. Önce prep.py çalışmalı.
const {chromium}=require('playwright'),fs=require('fs');
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage();
await p.goto('file:///tmp/w/game.html');await p.waitForFunction('window.SX',{timeout:120000});
const s=await p.evaluate(()=>{const X=SX,o=[],lo=(a,b,t)=>a.map((v,i)=>v+(b[i]-v)*t);
 for(const k in X.CARS){const c=X.CARS[k];if(c.mt)continue;const v=X.carGeo(c.t,c.fc||'#808080',{...X.pOpt(k),player:1});let q;
  if(v.m&&v.RW)q=[v.RW(.14,.5),v.RW(.86,.5),v.RW(.14,.86),v.RW(.86,.86)].map(a=>[a[0],a[1],a[2]+.03]);
  else if(v.rear){const r=v.rear.map(a=>[a[0],a[1],a[2]+.02]).sort((a,b)=>a[1]-b[1]),d=r.slice(0,2).sort((a,b)=>a[0]-b[0]),t=r.slice(2).sort((a,b)=>a[0]-b[0]);q=[lo(d[0],t[0],.5),lo(d[1],t[1],.5),lo(d[0],t[0],.95),lo(d[1],t[1],.95)]}
  if(!q)continue;q.sort((a,b)=>a[1]-b[1]);q=[...q.slice(0,2).sort((a,b)=>a[0]-b[0]),...q.slice(2).sort((a,b)=>a[0]-b[0])];o.push(k+' '+q.map(a=>[a[0],a[1],-a[2]].map(n=>n.toFixed(4)).join(' ')).join(' '))}
 return o.join('\n')});fs.writeFileSync(process.argv[2],s);console.log(s);await b.close()})();
