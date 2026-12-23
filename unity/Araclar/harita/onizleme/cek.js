const {chromium}=require('playwright'),fs=require('fs');const G='/home/user/sagdan-kaynak/unity/Assets/Resources/Golge/';
const ort=fs.readFileSync(G+'Ortak.cginc','utf8').replace(/^#.*$/gm,'').replace(/float4 _SkN.*?;float4 _SkZ.*?;/,'uniform vec4 _SkN[31];uniform vec4 _SkZ[31];uniform ').replace('float _SkBas','uniform float _SkBas').replace('float4 _SkSisR','uniform float4 _SkSisR').replace(/float d=-mul\(UNITY_MATRIX_V,float4\(w,1.\)\).z;/,'float d=-(VM*vec4(w,1.)).z;');
const d=fs.readFileSync(G+'Dunya.shader','utf8');let f=d.slice(d.indexOf('float4 frag(v2f i'),d.indexOf('ENDCG}\nPass{Tags{"LightMode"="ShadowCaster"}'));
f=f.replace('float4 frag(v2f i,fixed yuz:VFACE):SV_Target{','vec4 frag(V2 i,float yuz){').replace('SHADOW_ATTENUATION(i)','golgeAl()').replace(/_WorldSpaceCameraPos/g,'KP').replace(/_Sk(Islak|Kar)>0(?!\.)/g,'_Sk$1>0.').replace(/gk>0(?!\.)/g,'gk>0.').replace(/\?gk\*\.26\*\(nn\(gp\*22\.\)-\.5\):0\)/,'?gk*.26*(nn(gp*22.)-.5):0.)').replace(/\+tr\*\.1\):0;/,'+tr*.1):0.;').replace(/\*gk:0;/,'*gk:0.;');
const cv=t=>t.replace(/\(int\)bq/g,'int(bq)').replace(/\(int\)\(i\.n\.w\+\.5\)/,'int(i.n.w+.5)').replace(/float3 ([^;]*?)=0;/g,'float3 $1=vec3(0.);');
const H=`#version 300 es
precision highp float;precision highp int;
#define float2 vec2
#define float3 vec3
#define float4 vec4
#define lerp mix
#define frac fract
#define atan2 atan
#define fixed float
#define saturate(x) clamp(x,0.,1.)
uniform mat4 VM;uniform mat4 PM;uniform vec3 KP;const float _Arac=0.,_Parlak=.6;
`+cv(ort);
const VS=H+`layout(location=0)in vec3 p;layout(location=1)in vec4 nn_;layout(location=2)in vec4 co;uniform float Z;out vec4 vc,vw,vn;out vec3 vi,vb;
void main(){vec3 w=p+vec3(0,0,Z),b=skBuk(w);vec3 n=normalize(nn_.xyz);vw=vec4(w,skSisK(b));vn=vec4(n,nn_.w*127.);vc=vec4(co.rgb,co.a*255.);vi=lerp(_SkYer.rgb,_SkGok.rgb,n.y*.5+.5)*_SkHemiG;vb=b;gl_Position=PM*VM*vec4(b,1);}`;
const FS=H+`in vec4 vc,vw,vn;in vec3 vi,vb;out vec4 o;uniform mat4 SM;uniform highp sampler2D ST;struct V2{vec4 col,w,n;vec3 isik;};
float golgeAl(){vec4 q=SM*vec4(vb+normalize(vn.xyz)*.12,1);vec3 s=q.xyz*.5+.5;if(any(lessThan(s,vec3(0)))||any(greaterThan(s,vec3(1))))return 1.;float t=0.;for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)t+=step(s.z-.0012,texture(ST,s.xy+vec2(i,j)/4096.).r);return t/9.;}
`+cv(f)+`void main(){o=frag(V2(vc,vw,vn,vi),1.);}`;
const SVS=H+`layout(location=0)in vec3 p;uniform float Z;uniform mat4 SM;void main(){gl_Position=SM*vec4(skBuk(p+vec3(0,0,Z)),1);}`;const SFS=`#version 300 es
precision mediump float;void main(){}`;
const TVS=H+`layout(location=0)in vec3 p;layout(location=1)in vec4 nn_;layout(location=2)in vec4 co;uniform float Z;out vec4 c;void main(){vec3 b=skBuk(p+vec3(0,0,Z));gl_Position=PM*VM*vec4(b,1);float k=nn_.w*127.,sis=1.-skSisK(b);if(k>7.5)c=vec4(0,0,0,lerp(1.,co.r,sis));else c=vec4(co.rgb*sis*_SkGece,1);}`;const TFS=`#version 300 es
precision highp float;in vec4 c;out vec4 o;void main(){o=c;}`;
const GVS=`#version 300 es
in vec2 p;out vec2 q;void main(){q=p;gl_Position=vec4(p,.99999,1);}`;const GFS=H+`in vec2 q;out vec4 o;uniform mat4 IV;void main(){vec4 a=IV*vec4(q,1,1);vec3 r=normalize(a.xyz/a.w-KP);vec3 k=skGokR(r);k=lerp(k,_SkSisR.rgb,smoothstep(.06,-.02,r.y));k+=_SkC.rgb*pow(max(dot(r,_SkGunesY.xyz),0.),900.)*.9;o=vec4(k,1);}`;
module.exports={VS,FS};
(async()=>{const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist']});const pg=await b.newPage();pg.on('console',m=>console.log(m.text()));
await pg.exposeFunction('oku',n=>fs.readFileSync('/tmp/w/s_'+n+'.bin').toString('base64'));
for(const arg of process.argv.slice(2)){// ad[:gece|aksam][:kam=x,y,z,yaw,pitch,fov]
 const [ad,...ek]=arg.split(':');const an=ek.find(e=>e==='gece'||e==='aksam')||'sabah';const kam=(ek.find(e=>e.startsWith('kam='))||'kam=1.7,3.2,0,0,-3,60').slice(4).split(',').map(Number);
 const url=await pg.evaluate(async({ad,an,kam,S})=>{const W=1120,H=630;const cv=document.createElement('canvas');cv.width=W;cv.height=H;const g=cv.getContext('webgl2',{antialias:true,preserveDrawingBuffer:true});g.getExtension('EXT_color_buffer_float');
  const pr=(v,f)=>{const p=g.createProgram();for(const[t,s]of[[g.VERTEX_SHADER,v],[g.FRAGMENT_SHADER,f]]){const h=g.createShader(t);g.shaderSource(h,s);g.compileShader(h);if(!g.getShaderParameter(h,g.COMPILE_STATUS)){console.log(g.getShaderInfoLog(h),s.split('\n').map((x,i)=>(i+1)+': '+x.slice(0,150)).slice(12,24).join('\n'));throw 1}g.attachShader(p,h)}g.linkProgram(p);if(!g.getProgramParameter(p,g.LINK_STATUS))console.log(g.getProgramInfoLog(p));return p};
  const s=atob(await oku(ad)),u8=new Uint8Array(s.length);for(let i=0;i<s.length;i++)u8[i]=s.charCodeAt(i);const D=new DataView(u8.buffer);let o=0;const F=n=>{const a=new Float32Array(u8.buffer.slice(o,o+n*4));o+=n*4;return a};const I=()=>{o+=4;return D.getInt32(o-4,true)};
  const N=F(124),Zn=F(124),sk=F(1)[0],m=I(),M=[];for(let i=0;i<m;i++){const v=I(),va=g.createVertexArray();g.bindVertexArray(va);const vb=(l,n,t,nz,bytes)=>{g.bindBuffer(g.ARRAY_BUFFER,g.createBuffer());g.bufferData(g.ARRAY_BUFFER,u8.subarray(o,o+bytes),g.STATIC_DRAW);o+=bytes;g.enableVertexAttribArray(l);g.vertexAttribPointer(l,n,t,nz,0,0)};vb(0,3,g.FLOAT,false,v*12);vb(1,4,g.BYTE,true,v*4);vb(2,4,g.UNSIGNED_BYTE,true,v*4);const a=I(),t=I();g.bindBuffer(g.ELEMENT_ARRAY_BUFFER,g.createBuffer());g.bufferData(g.ELEMENT_ARRAY_BUFFER,u8.subarray(o,o+(a+t)*4),g.STATIC_DRAW);o+=(a+t)*4;M.push({va,a,t,z:F(1)[0]})}
  const mul=(a,b)=>{const r=new Float32Array(16);for(let i=0;i<4;i++)for(let j=0;j<4;j++)for(let k=0;k<4;k++)r[i*4+j]+=b[i*4+k]*a[k*4+j];return r};
  // sol el: x sağ, z ileri -> görüş uzayında -z
  const [kx,ky,kz,yaw,pit,fov]=kam;const cy=Math.cos(yaw*Math.PI/180),sy=Math.sin(yaw*Math.PI/180),cp=Math.cos(pit*Math.PI/180),sp=Math.sin(pit*Math.PI/180);const f=[sy*cp,sp,cy*cp],r=[cy,0,-sy],u=[-sy*sp,cp,-cy*sp];const dt=a=>-(a[0]*kx+a[1]*ky+a[2]*kz);
  const VM=new Float32Array([r[0],u[0],-f[0],0,r[1],u[1],-f[1],0,r[2],u[2],-f[2],0,dt(r),dt(u),-dt(f),1]);const t=1/Math.tan(fov*Math.PI/360),n=.25,fr=3000;const PM=new Float32Array([t*H/W,0,0,0,0,t,0,0,0,0,(fr+n)/(n-fr),-1,0,0,2*fr*n/(n-fr),0]);
  const hx=h=>[1,3,5].map(i=>parseInt(h.slice(i,i+2),16)/255);const A={sabah:['#3f9fdc','#cfeaf0','#fff1cf',[.45,.62,.5],.72,'#e2f2ff','#a8a08c',.72,'#fff0d2',0,0],aksam:['#3d4f9a','#ffb277','#ff9a4f',[-.5,.24,.75],.62,'#b9b6ea','#a87c6e',.8,'#ffb068',.55,0],gece:['#0a1230','#28406b','#aebfe8',[.35,.5,.7],.42,'#7f9be0','#4a4658',.22,'#9db6ff',.85,1]}[an];
  const tun=ad.includes('t');const L=Math.hypot(...A[3]),sd=A[3].map(v=>v/L);const sis=hx(A[1]);
  const set=p=>{g.useProgram(p);const U=(n,v)=>{const l=g.getUniformLocation(p,n);if(l==null)return;typeof v==='number'?g.uniform1f(l,v):v.length===16?g.uniformMatrix4fv(l,false,v):v.length===3?g.uniform4f(l,...v,1):g.uniform4fv(l,v)};U('_SkN',N);U('_SkZ',Zn);U('_SkBas',Math.max(0,kz));U('_SkS',sk);U('_SkT',3);U('_SkGun',A[10]?.35:1);U('_SkPencere',A[9]);U('_SkGece',A[10]?1:an==='aksam'?.18:0);U('_SkHemiG',A[4]);U('_SkGunesG',A[7]);U('_SkSisR',sis);U('_SkSis',new Float32Array([140,680,0,0]));U('_SkGok',hx(A[5]));U('_SkYer',hx(A[6]));U('_SkGunesR',hx(A[8]));U('_SkGunesY',sd);U('_SkA',hx(A[0]));U('_SkB',hx(A[1]));U('_SkC',hx(A[2]));U('VM',VM);U('PM',PM);const k=g.getUniformLocation(p,'KP');if(k)g.uniform3f(k,kx,ky,kz);return U};
  // gölge haritası
  const sy2=[sd[0],Math.max(.42,sd[1]),sd[2]],sl=Math.hypot(...sy2),zf=sy2.map(v=>v/sl);let xr=[zf[2],0,-zf[0]];const xl=Math.hypot(...xr);xr=xr.map(v=>v/xl);const yu=[zf[1]*xr[2]-zf[2]*xr[1],zf[2]*xr[0]-zf[0]*xr[2],zf[0]*xr[1]-zf[1]*xr[0]];const c=[kx,0,55],R=75,q=v=>-(v[0]*c[0]+v[1]*c[1]+v[2]*c[2]);const SM=new Float32Array([xr[0]/R,yu[0]/R,-zf[0]/300,0,xr[1]/R,yu[1]/R,-zf[1]/300,0,xr[2]/R,yu[2]/R,-zf[2]/300,0,q(xr)/R,q(yu)/R,-q(zf)/300,1]);
  const ST=g.createTexture();g.bindTexture(g.TEXTURE_2D,ST);g.texStorage2D(g.TEXTURE_2D,1,g.DEPTH_COMPONENT24,4096,4096);for(const e of[g.TEXTURE_MIN_FILTER,g.TEXTURE_MAG_FILTER])g.texParameteri(g.TEXTURE_2D,e,g.NEAREST);const fb=g.createFramebuffer();g.bindFramebuffer(g.FRAMEBUFFER,fb);g.framebufferTexture2D(g.FRAMEBUFFER,g.DEPTH_ATTACHMENT,g.TEXTURE_2D,ST,0);g.viewport(0,0,4096,4096);g.enable(g.DEPTH_TEST);g.clear(g.DEPTH_BUFFER_BIT);const sp_=pr(S.SVS,S.SFS);let U=set(sp_);U('SM',SM);for(const h of M){if(h.z>140)continue;U('Z',h.z);g.bindVertexArray(h.va);g.drawElements(g.TRIANGLES,h.a,g.UNSIGNED_INT,0)}
  g.bindFramebuffer(g.FRAMEBUFFER,null);g.viewport(0,0,W,H);g.clearColor(...sis,1);g.clear(g.COLOR_BUFFER_BIT|g.DEPTH_BUFFER_BIT);
  const P=pr(S.VS,S.FS);U=set(P);U('SM',SM);g.uniform1i(g.getUniformLocation(P,'ST'),0);g.enable(g.CULL_FACE);g.frontFace(g.CW);for(const h of M){U('Z',h.z);U('_SisK',h.a>0&&M.indexOf(h)>=18?.38:1);g.bindVertexArray(h.va);g.drawElements(g.TRIANGLES,h.a,g.UNSIGNED_INT,0)}
  g.disable(g.CULL_FACE);const gp=pr(S.GVS,S.GFS);U=set(gp);const inv=(m)=>{const M2=new DOMMatrix(Array.from(m)).inverse();return new Float32Array(M2.toFloat32Array())};U('IV',inv(mul(PM,VM)));const vq=g.createVertexArray();g.bindVertexArray(vq);g.bindBuffer(g.ARRAY_BUFFER,g.createBuffer());g.bufferData(g.ARRAY_BUFFER,new Float32Array([-1,-1,3,-1,-1,3]),g.STATIC_DRAW);const l=g.getAttribLocation(gp,'p');g.enableVertexAttribArray(l);g.vertexAttribPointer(l,2,g.FLOAT,false,0,0);g.depthFunc(g.LEQUAL);g.drawArrays(g.TRIANGLES,0,3);
  const tp=pr(S.TVS,S.TFS);U=set(tp);g.enable(g.BLEND);g.blendFunc(g.ONE,g.SRC_ALPHA);g.depthMask(false);for(const h of M){if(!h.t)continue;U('Z',h.z);g.bindVertexArray(h.va);g.drawElements(g.TRIANGLES,h.t,g.UNSIGNED_INT,h.a*4)}
  const e=g.getError();if(e)console.log('GL',e);return cv.toDataURL('image/png')},{ad,an,kam,S:{VS,FS,SVS,SFS,TVS,TFS,GVS,GFS}});
 fs.writeFileSync('/tmp/w/gor/'+arg.replace(/[^\w.-]/g,'_')+'.png',Buffer.from(url.split(',')[1],'base64'))}
await b.close()})();
