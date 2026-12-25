// Motosiklet sürücüsünü sürüş duruşunda (iki ayak basamakta) dışa aktarır: node surucu.js <çıktı.bin>. Önce prep.py çalışır. Araçlara surucu.py ile yerleştirilir.
const {chromium}=require('playwright'),fs=require('fs'),path=require('path');
const kaynak=fs.readFileSync(path.join(__dirname,'export.js'),'utf8'),al=(a,b)=>kaynak.slice(kaynak.indexOf(a),kaynak.indexOf(b));
const ortak=al('class W{','const save=')+al('function geoData(','function lod(')+al('function wMesh(','/* --- yol parcalari');
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage({viewport:{width:480,height:270}});p.on('pageerror',e=>console.log('ERR',e.message));
await p.goto('file:///tmp/w/game.html');await p.waitForFunction('window.SX',{timeout:120000});
const s=await p.evaluate(new Function('ortak',`return eval('(()=>{const X=SX,{B,T3}=X;'+ortak+";const w=new W(),L=['naked','kurye','cross','chopper','sport','tur'];w.i(L.length);for(const t of L){const R=X.makeRig(t,X.D.ch,true),P=X.P;X.G.st='play';const v=P.v;P.v=16;if(X.pWheels[0])X.pWheels[0].h.rotation.y=0;/* sahnedeki arabanın ters duran tekeri gidonu 180 derece çevirip elleri öne atıyordu */for(let i=0;i<120;i++)X.rigPose(R,.03);P.v=v;X.G.st='menu';w.s(t);wMesh(w,g1(X.bakeRig(R)))}return b64(w.out())})()")`),ortak);
fs.writeFileSync(process.argv[2],Buffer.from(s,'base64'));await b.close()})();
