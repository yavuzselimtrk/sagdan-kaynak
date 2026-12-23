// Orijinal oyunun modellerini Unity icin ikili dosyalara yazar
const {chromium}=require('playwright'),fs=require('fs'),path=require('path');
const OUT=process.argv[2];fs.mkdirSync(OUT,{recursive:true});
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage({viewport:{width:480,height:270}});p.on('pageerror',e=>console.log('ERR',e.message));
await p.goto('file:///tmp/w/game.html');await p.waitForFunction('window.SX',{timeout:120000});
await p.exposeFunction('saveB64',(n,s)=>fs.writeFileSync(path.join(OUT,n),Buffer.from(s,'base64')));
const info=await p.evaluate(async()=>{const X=SX,{B,T3,CARS,BODY}=X;
const PA='#808080',PB='#406080';
// ikili yazici
class W{constructor(){this.a=[];this.n=0}u8(v){this.a.push(new Uint8Array([v&255]))}raw(t){this.a.push(new Uint8Array(t.buffer,t.byteOffset,t.byteLength))}i(v){this.raw(new Int32Array([v]))}f(v){this.raw(new Float32Array([v]))}s(t){const e=new TextEncoder().encode(t);this.i(e.length);this.a.push(e)}out(){let n=0;for(const x of this.a)n+=x.length;const o=new Uint8Array(n);let k=0;for(const x of this.a){o.set(x,k);k+=x.length}return o}}
const b64=u=>{let s='';for(let i=0;i<u.length;i+=32768)s+=String.fromCharCode.apply(null,u.subarray(i,i+32768));return btoa(s)};
const save=(n,w)=>saveB64(n,b64(w.out()));
let stats={};
// geometri -> {opaque idx, trans idx}; z isareti cevrilir (Unity sol el)
function geoData(gA,gB){const P=gA.attributes.position.array,N=gA.attributes.normal.array,C=gA.attributes.color?gA.attributes.color.array:null,C2=gB?gB.attributes.color.array:null;
 const groups=gA.groups.length?gA.groups:[{start:0,count:P.length/3,materialIndex:0}];const map=new Map(),V=[],op=[],tr=[];
 for(const g of groups){const m=g.materialIndex,I=(m===4||m===7||m===8)?tr:op;for(let i=g.start;i+2<g.start+g.count;i+=3){const t=[0,0,0];for(let k=0;k<3;k++){const j=(i+k)*3;let r=C?C[j]:1,gg=C?C[j+1]:1,bb=C?C[j+2]:1,a=0;
   if(C2&&(Math.abs(C2[j]-r)>.004||Math.abs(C2[j+1]-gg)>.004||Math.abs(C2[j+2]-bb)>.004)){a=255;const f=Math.min(1,r/.50196/2);r=gg=bb=f}
   const q=v=>Math.max(0,Math.min(255,Math.round(v*255))),ns=v=>Math.max(-127,Math.min(127,Math.round(v*127)));
   const px=Math.fround(Math.round(P[j]*2000)/2000),py=Math.fround(Math.round(P[j+1]*2000)/2000),pz=Math.fround(Math.round(-P[j+2]*2000)/2000)+0;
   const nx=ns(N[j]),ny=ns(N[j+1]),nz=ns(-N[j+2]);const c=[q(r),q(gg),q(bb),a];const key=px+','+py+','+pz+','+nx+','+ny+','+nz+','+m+','+c.join(',');
   let x=map.get(key);if(x===undefined){x=V.length;map.set(key,x);V.push([px,py,pz,nx,ny,nz,m,c])}t[k]=x}
   if(t[0]===t[1]||t[1]===t[2]||t[0]===t[2])continue;I.push(t[0],t[2],t[1])}}
 return{V,op,tr}}
function lod(d,cell,min){// kose kumeleme
 const rep=new Map(),id=d.V.map(v=>{const k=Math.round(v[0]/cell)+','+Math.round(v[1]/cell)+','+Math.round(v[2]/cell);let r=rep.get(k);if(!r){r=v;rep.set(k,r)}return r});
 const V=[],map=new Map(),op=[];const put=(v,r)=>{const key=r[0]+','+r[1]+','+r[2]+','+v.slice(3,7).map((q,i)=>i<3?Math.round(q/42)*42:q).join(',')+','+v[7].map((q,i)=>i<3?q>>4:q).join(',');let x=map.get(key);if(x===undefined){x=V.length;map.set(key,x);V.push([r[0],r[1],r[2],v[3],v[4],v[5],v[6],v[7]])}return x};
 const seen=new Set();for(let i=0;i<d.op.length;i+=3){const a=d.op[i],b=d.op[i+1],c=d.op[i+2];const A=id[a],B_=id[b],C=id[c];if(A===B_||B_===C||A===C)continue;const s=[a,b,c].map(x=>{const r=id[x];return r[0]+'|'+r[1]+'|'+r[2]}).sort().join('/')+d.V[a][3]+(d.V[a][3]>0);const k2=s;if(seen.has(k2))continue;seen.add(k2);op.push(put(d.V[a],A),put(d.V[b],B_),put(d.V[c],C))}
 const base=V.length,tm=new Map(),tr=d.tr.map(x=>{if(!tm.has(x)){tm.set(x,V.length);V.push(d.V[x])}return tm.get(x)});return{V,op,tr}}
function wMesh(w,d){const n=d.V.length;w.i(n);const pos=new Float32Array(n*3),nr=new Int8Array(n*4),co=new Uint8Array(n*4);d.V.forEach((v,i)=>{pos.set([v[0],v[1],v[2]],i*3);nr.set([v[3],v[4],v[5],v[6]],i*4);co.set(v[7],i*4)});w.raw(pos);w.raw(nr);w.raw(co);w.i(d.op.length);w.i(d.tr.length);const wide=n>65535;const T=wide?Uint32Array:Uint16Array;w.raw(new T(d.op));w.raw(new T(d.tr))}
const g1=b=>geoData(b.geo?b.geo():b);
/* --- yol parcalari --- */
const tot=X.ZN.reduce((a,z)=>a+z.len,0);const keys=[];for(let c=0;c<tot;c++){const z=X.zoneAt(c*40),u=['kopru','tunel','sahil'].includes(z.z.k),v=u?z.c:z.c===0?5:z.c===z.z.len-1?6:z.c%5;keys.push(z.i+'_'+v);X.chunkGeo(c*40)}
{const u=[...new Set(keys)];let big=0;for(let zi=0;zi<8;zi++){const w=new W(),ks=u.filter(k=>k.startsWith(zi+'_'));w.i(ks.length);for(const k of ks){w.s(k);let d=g1(X.chG[k]);
  if(zi===0||zi===5){/* park halindeki araclar sadelestirilir */const pk={V:d.V,op:[],tr:[]},ot={V:d.V,op:[],tr:d.tr};for(let i=0;i<d.op.length;i+=3){const q=d.V[d.op[i]];(Math.abs(q[0]-13.9)<1.25&&q[1]>.02&&q[1]<2.1&&q[0]>12.5?pk:ot).op.push(d.op[i],d.op[i+1],d.op[i+2])}const L=lod(pk,.085),o=ot.V.length;const used=new Map(),V=[];const mv=x=>{let q=used.get(x);if(q===undefined){q=V.length;used.set(x,q);V.push(d.V[x])}return q};const op=ot.op.map(mv),tr=ot.tr.map(mv),bs=V.length;L.V.forEach(v=>V.push(v));L.op.forEach(x=>op.push(x+bs));d={V,op,tr}}
  big=Math.max(big,d.op.length/3);wMesh(w,d)}await save('bolge'+zi+'.bytes',w)}stats.chunk=[u.length,big]}
/* --- araclar --- */
const TYPES=[];
function wCar(w,vA,vB,opt){const names=Object.keys(vA.pt).filter(k=>!(opt.skip||[]).includes(k));w.f(vA.L);w.f(vA.w);w.f(vA.r||1.45);w.f(vA.wr||.34);w.f(vA.wz||1.3);w.f(vA.H||vA.L/2);w.f(vA.plateY||.6);w.f(vA.pz||0);w.i(vA.kasa?1:0);w.i(vA.moto?1:0);
 const d=geoData(vA.b.geo(),vB&&vB.b.geo());wMesh(w,d);w.i(names.length);const all={V:[],op:[],tr:[]};const ap=d=>{const o=all.V.length;d.V.forEach(v=>all.V.push(v));d.op.forEach(x=>all.op.push(x+o));d.tr.forEach(x=>all.tr.push(x+o))};ap(d);
 for(const k of names){const e=geoData(vA.pt[k].geo(),vB&&vB.pt[k].geo());w.s(k);wMesh(w,e);ap(e)}
 wMesh(w,g1(vA.bk));wMesh(w,lod(all,opt.cell||.13));return all.op.length/3}
{const w=new W(),ks=Object.keys(CARS);w.i(ks.length);stats.player={};const D=X.D;D.rim='#b9bec6';D.neon='';D.txt='MAŞALLAH';
 for(const k of ks){const c=CARS[k];w.s(k);const mk=q=>c.mt?X.motoCar(c.mt,q,{player:1,kutu:c.mt==='kurye'?1:0}):X.carGeo(c.t,c.fc||q,{...X.pOpt(k),player:1});const a=mk(PA),z=mk(PB);
  stats.player[k]=wCar(w,a,z,{skip:['rd'],cell:.13});
  // tekerlekler
  if(c.mt){const f=X.motoWheel(a.wr,a.mb.wf,{sp:c.mt==='cross'||c.mt==='chopper',knob:c.mt==='cross'}).geo(),r=X.motoWheel(a.wr,a.mb.wb,{sp:c.mt==='cross'||c.mt==='chopper',knob:c.mt==='cross'}).geo();wMesh(w,g1(f));wMesh(w,g1(r));
   X.buildPlayer?0:0;const R=X.makeRig(c.mt,X.D.ch,true);const sv=X.P;X.G.st='play';for(let i=0;i<120;i++)X.rigPose(R,.03);X.G.st='menu';const g=X.bakeRig(R);wMesh(w,g1(g));w.f(a.mb.lm);w.f(a.mb.ag);(a.ez||[.1,.5,.8]).forEach(v=>w.f(v));wMesh(w,geoData(new B().shade(.3,a.wz+.2).pool(0,-6,1.5,5,'#4a4028').geo()))}
  else{const g=new B().wheel(.0001,0,0,a.wr,.22,18,'#b9bec6',BODY[c.t].jd===undefined?1:BODY[c.t].jd).geo();wMesh(w,g1(g));w.f(a.w-(a.m?BODY[c.t].tam?.05:.1:.06))}}
 await save('oyuncu.bytes',w)}
{const w=new W();const L=[],o0={jd:'1',rim:'#b9bec6'};const add=(k,f,tint,col)=>L.push([k,f,tint,col]);
 for(const k of['sedan','hatch','poyraz','devir','modern','suv','cross','ev','perf','ticari','serce','station','mini','pikap','arazi','kupe','kabrio','kamyonet'])add(k,q=>X.veh(k,q,k==='hatch'?{...o0,sp:'1'}:k==='sedan'?{...o0,tv:'bagaj'}:k==='pikap'||k==='kamyonet'?{...o0,load:1}:o0),1);
 add('panel0',q=>X.veh('panel','#24272d',{panelvan:1,kargo:0}));add('panel1',q=>X.veh('panel','#f1f2f2',{panelvan:1,kargo:1}));
 add('klasik0',q=>X.veh('klasik',q,{roof:'#f3efe2'}),1);add('makam0',q=>X.veh('makam','#16181d'));add('limo0',q=>X.veh('limo','#f4f4f2'));
 add('taksi0',q=>X.veh('modern','#ffc61a',{taxi:1,dama:1}));add('taksi1',q=>X.veh('ev','#ffc61a',{taxi:1,dama:1}));
 add('minibus0',q=>X.veh('minibus','#eef0ee',{stripe:'#19a3a8'}));add('minibus1',q=>X.veh('minibus','#eef0ee',{stripe:'#1769c2'}));
 add('otobus0',q=>X.veh('otobus','#e7b416'));add('otobus1',q=>X.veh('otobus','#d33a2c'));
 ['kasa','beton','tanker','cop','cekici','kum','itfaiye'].forEach((t,i)=>add('kamyon'+i,q=>X.veh('kamyon',{cop:'#f1f2f2',itfaiye:'#d0202a',cekici:'#ffc61a',tanker:'#f1f2f2',kasa:'#c9262c',beton:'#1f5fae',kum:'#e08a1e'}[t],{tip:t,yk:'mini'})));
 add('tir0',q=>X.veh('tir','#c9262c',{c2:'#f1f2f2'}));add('tir1',q=>X.veh('tir','#1f5fae',{c2:'#dfe6ee'}));add('ambulans0',q=>X.veh('panel','#f7f8f8',{panelvan:1,amb:1}));
 ['kurye','naked','sport','chopper','cross'].forEach((t,i)=>add('moto'+i,q=>X.veh('moto',q,{mt:t,kask:['#f1f2f4','#c9262c','#1b1c20','#ffc61a','#f1f2f4'][i],mont:['#7d1f26','#22252c','#2c4a6b','#22252c','#2c4a6b'][i]}),1));
 add('polis',q=>X.veh('perf','#f4f6f8',{polis:1}));add('polis2',q=>X.veh('suv','#f4f6f8',{polis:1}));add('metrobus',q=>X.veh('metrobus','#c9ced2',{stripe:'#c9262c'}));
 w.i(L.length);stats.traf={};for(const[k,f,t]of L){w.s(k);w.i(t?1:0);const a=f(PA),z=t?f(PB):null;stats.traf[k]=wCar(w,a,z,{cell:.14})}
 await save('trafik.bytes',w)}
/* --- digerleri --- */
{const w=new W(),M={};const S=(n,g)=>M[n]=g1(g);
 S('rampa',X.rmG);S('cay',X.cayG);S('simit',X.simG);S('anahtar',X.wrG);S('halka',X.ringG);S('musteri',X.mus.geometry);S('levha',X.chG2);S('ucgen',X.triG);S('marti',X.guG);S('vapur',X.vpG);S('karpuz',X.KAR);S('kapan',X.SPK.m.geometry);S('eds',X.eds[0].geometry);S('ufuk0',X.hor.children[0].geometry);S('ufuk1',X.hor.children[1].geometry);S('tabela',X.gant[0].children[0].geometry);
 const hb=X.HEL.g.children.find(c=>c.geometry&&c!==X.HEL.r)||X.HEL.g;S('heli',hb.geometry);S('pervane',X.HEL.r.geometry);if(X.HEL.l&&X.HEL.l.geometry)S('projektor',X.HEL.l.geometry);
 S('polisL',new B().pool(-1.1,0,2.4,3,'#1a4dff').geo());S('polisR',new B().pool(1.1,0,2.4,3,'#ff2030').geo());S('yuruyen',X.walkG('#22252c','#f1f2f4'));S('neon',new B().pool(0,0,1,1,'#ffffff').geo());
 {const g=X.ads[0].children.find(c=>c.geometry.attributes.color);if(g)S('pano',g.geometry)}
 const k=Object.keys(M);w.i(k.length);for(const n of k){w.s(n);wMesh(w,M[n])}await save('diger.bytes',w);stats.misc=k;
 stats.hel=X.HEL.r.position.toArray();stats.ads=X.ads.map(a=>a.children.map(c=>[!!c.geometry.attributes.color,c.position.toArray(),c.rotation.toArray(),c.geometry.parameters||0]))}
/* --- yazili dokular --- */
const png=(n,t)=>saveB64(n,t.image.toDataURL('image/png').split(',')[1]);
for(let i=0;i<8;i++)await png('tab'+i+'.png',X.gant[i].children[1].material.map);
for(let i=0;i<4;i++){const m=X.ads[i].children.find(c=>c.material&&c.material.map);await png('reklam'+i+'.png',m.material.map)}
stats.cars=Object.fromEntries(Object.entries(CARS).map(([k,c])=>[k,{n:c.n,d:c.d,t:c.t,mt:c.mt||'',p:c.p,a:c.a,v:c.v,g:c.g,hp:c.hp||1,tb:c.tb?1:0,vt:c.vt?1:0,ev:c.ev?1:0,fc:c.fc?1:0,m:c.mt?0:+!!BODY[c.t].m,moto:c.mt?1:0}]));stats.UPN=X.UPN;stats.COLS=X.COLS;stats.MIS=X.MIS;stats.TM=X.TM;stats.KG=X.KG;return stats});
fs.writeFileSync('/tmp/w/stats.json',JSON.stringify(info,null,1));const {cars,TM,MIS,...r}=info;console.log(JSON.stringify(r));await b.close()})()
