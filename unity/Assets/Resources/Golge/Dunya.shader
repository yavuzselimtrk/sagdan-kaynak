// Bütün dünya yüzeyleri. Malzeme türü normal.w içinde (Insa sabitleri), dokular tek dizide (_SkYuzey).
Shader "SK/Dunya"{
Properties{_Boya("Boya",Color)=(1,1,1,1) _Arac("Araç",Float)=0 _Parlak("Parlaklık",Float)=.6 _Teker("Teker (cos,sin,bulanıklık,yarıçap)",Vector)=(1,0,0,0) _SisK("Sis uzaklık çarpanı",Float)=1 _Cila("Cila: 1 mat, 2 metalik, 3 krom, 4 bukalemun",Float)=0 _Film("Cam filmi",Vector)=(0,0,0,0) _SusA("Süs: kaplama, dövme, çıkartma",Vector)=(0,0,0,0) _SusO("Süs ölçüsü: boy, yarı en, yükseklik, kayma",Vector)=(4,1,1.5,0) _DovR("Dövme rengi",Color)=(1,1,1,1) _CikY("Çıkartma: z, y, boy, kaput z",Vector)=(0,.6,.5,1.5) [NoScaleOffset]_Kap("Kaplama",2D)="black"{} [NoScaleOffset]_Dov("Dövme",2D)="black"{} [NoScaleOffset]_Cik("Çıkartma",2D)="black"{} [Enum(UnityEngine.Rendering.CullMode)]_Yuz("Yüz",Float)=2}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
HLSLINCLUDE
#pragma target 3.5
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Boya,_Teker,_Film,_SusA,_SusO,_DovR,_CikY;float _Arac,_Parlak,_Cila,_SisK;
CBUFFER_END
#define SK_SISK (_SisK>0.?_SisK:1.)
#include "Ortak.hlsl"
TEXTURE2D(_Kap);SAMPLER(sampler_Kap);TEXTURE2D(_Dov);SAMPLER(sampler_Dov);TEXTURE2D(_Cik);SAMPLER(sampler_Cik);
struct appdata{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;float2 dingil:TEXCOORD0;};
// Teker köşeleri: dingil = (yarıçap, z). Ayrı teker nesnesinde _Teker.w yarıçaptır ve dönüş nesneden gelir.
float tekerDon(inout float3 p,inout float3 n,float2 q){if(_Arac<.5)return 0.;if(_Teker.w>0.)return length(p.yz)/_Teker.w;if(q.x<.01)return 0.;float2 e=p.yz-q,c=_Teker.xy;if(dot(c,c)<.5)c=float2(1.,0.);p.yz=q+float2(e.x*c.x-e.y*c.y,e.x*c.y+e.y*c.x);n.yz=float2(n.y*c.x-n.z*c.y,n.y*c.y+n.z*c.x);return length(e)/q.x;}
// köşenin yol eğrisi üzerindeki yeri; bitkiler rüzgârla eğilir
float3 golYer(appdata v,out float3 w){w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;if(_Arac<.5&&v.color.a>.002&&abs(v.normal.w*127.-14.)<.5)w=skEg(w,v.color.a*31.875,0.);return skBuk(w);}
ENDHLSL
Pass{Tags{"LightMode"="UniversalForward"} Cull [_Yuz]
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Golge.hlsl"
float _SkDet;
struct v2f{float4 pos:SV_POSITION;float4 col:TEXCOORD4;float4 w:TEXCOORD0;float4 n:TEXCOORD1;float4 gor:TEXCOORD2;float3 yp:TEXCOORD5;float3 yb:TEXCOORD6;};
v2f vert(appdata v){v2f o;float tk=tekerDon(v.vertex.xyz,v.normal.xyz,v.dingil);float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;if(_Arac<.5&&v.color.a>.002&&abs(v.normal.w*127.-14.)<.5)w=skEg(w,v.color.a*31.875,0.);float3 b=skBuk(w);
 float3 n=normalize(mul((float3x3)unity_ObjectToWorld,v.normal.xyz));
 o.w=float4(w,skSisK(b));o.n=float4(n,v.normal.w*127.);
 // boyalı köşelerde renk çarpan olarak saklı: 0,5 = boyanın kendisi
 o.col=float4(v.color.a>.5?saturate(_Boya.rgb*v.color.r*2.):v.color.rgb,v.color.a*255.);
 o.gor=float4(b-_WorldSpaceCameraPos,tk);
 o.yp=v.vertex.xyz;o.yb=mul((float3x3)unity_WorldToObject,b-_WorldSpaceCameraPos);
 o.pos=TransformWorldToHClip(b);return o;}
// Pencere: q cam içi 0..1, boy metre, rs rastgele, vt bakışın duvar düzlemindeki eğimi. Söve derinliği ve perde ötelemeyle hesaplanır.
void pencere(float2 q,float2 boy,float rs,float2 vt,float2 fw,out float3 alb,out float cam,out float isikli){
 float2 p=q*boy,h=p+vt*.17,e=min(h,boy-h);float ic=min(e.x,e.y),aa=max(fw.x,fw.y)+.004;float rv=smoothstep(-aa,aa,ic);
 float3 yan=h.y>boy.y?float3(.10,.10,.10):h.y<0.?float3(.62,.60,.56):float3(.30,.29,.27);
 float orta=boy.x>2.6?min(abs(h.x-boy.x*.333),abs(h.x-boy.x*.667)):boy.x>1.1?abs(h.x-boy.x*.5):9.;float cr=1.-smoothstep(.055-aa,.055+aa,min(ic,orta+.02));
 float3 cerc=rs>.86?float3(.10,.08,.07):rs>.74?float3(.28,.17,.10):float3(.80,.80,.78);
 float2 z=(h+vt*.22)/boy;float ac=.12+.5*frac(rs*7.3),pr=abs(z.x-.5)*2.;float per=smoothstep(ac,ac+.05,pr)*step(.25,frac(rs*3.7));float kv=.82+.18*sin(z.x*boy.x*38.);
 float stor=step(.80,frac(rs*13.1))*step(frac(rs*29.)*.7+.2,z.y);float3 oda=lerp(float3(.030,.033,.038),float3(.05,.045,.038),frac(rs*5.))*(1.1-.6*z.y);
 oda=lerp(oda,float3(.42,.40,.35)*kv,per*.8);oda=lerp(oda,float3(.50,.49,.45)*(.9+.1*step(.5,frac(z.y*boy.y*9.))),stor);
 alb=lerp(yan,lerp(oda,cerc,cr),rv);alb=lerp(alb,lerp(float3(.12,.12,.12),cerc,.22),smoothstep(.10,.34,aa));cam=rv*(1.-cr);isikli=cam*(.35+.65*max(per,1.-z.y*.6));}
// Araç camı: içeri giren bakış ışını koltuk, sürücü ve karşı camı bulur; dışarısı renkli camdan görünür
void aracCam(float3 p,float3 r,float3 vd,out float3 d,out float3 ek){float3 o=skOrtam(.6);float kap=0.,z0=r.z>0.?1.:-1.;
 for(int j=0;j<2;j++){float zs=j==0?-.12:-1.02,t=(zs-p.z)/(abs(r.z)<.001?.001:r.z);if(t>0.){float3 h=p+r*t;float x=abs(abs(h.x)-.37);float2 b=max(float2(x-.07,abs(h.y-1.10)-.03),0.);float k=max(smoothstep(.075,.05,length(b)),smoothstep(.27,.24,x)*smoothstep(1.02,.99,h.y));if(j==0){float2 s=float2(h.x+.37,(h.y-1.17)*.85);k=max(k,smoothstep(.115,.095,length(s)));}kap=max(kap,k*step(abs(h.x),.75));}}
 float tz=(z0*1.25-p.z)/(abs(r.z)<.001?.001*z0:r.z),tx=((r.x>0.?.74:-.74)-p.x)/(abs(r.x)<.001?(r.x>0.?.001:-.001):r.x);tx=tx<0.?9.:tx;float3 e=p+r*min(tz,tx);float ac=smoothstep(.93,1.,e.y)*smoothstep(1.46,1.38,e.y)*(1.-kap);
 d=lerp(float3(.016,.017,.019),float3(.045,.042,.040),kap);ek=skYansi(vd,2.)*float3(.36,.41,.39)*ac+o*.012;}
// Kaplama ve dövme gövdeye yandan ve üstten yansıtılır (dokunun alt yarısı yan, üst yarısı üst; sağ uç aracın önü). Çıkartma kapıda ve kaputta düz okunur.
void susle(inout float3 c,float3 p,float3 n,float3 gx,float3 gy){p.y-=_SusO.w;bool u=n.y>.6||abs(n.z)>.8;float zb=1./_SusO.x,yb=.5/_SusO.z,xb=.25/_SusO.y;
 float2 q=float2(p.z*zb+.5,u?.75+clamp(p.x*xb,-.247,.247):clamp(p.y*yb,.003,.496)),a=u?float2(gx.z*zb,gx.x*xb):float2(gx.z*zb,gx.y*yb),b=u?float2(gy.z*zb,gy.x*xb):float2(gy.z*zb,gy.y*yb);
 if(_SusA.x>.5){float4 t=SAMPLE_TEXTURE2D_GRAD(_Kap,sampler_Kap,q,a,b);c=lerp(c,t.rgb,t.a);}
 if(_SusA.y>.5){float4 t=SAMPLE_TEXTURE2D_GRAD(_Dov,sampler_Dov,q,a,b);c=lerp(c,_DovR.rgb,t.r*t.a);}
 if(_SusA.z>.5){float s=1./_CikY.z,g=n.x<0.?-1.:1.;float2 e=u?float2(-p.x,_CikY.w-p.z)*s+.5:float2((p.z-_CikY.x)*g,p.y-_CikY.y)*s+.5;if(n.z>-.8&&all(e>0.)&&all(e<1.)){float2 k=u?float2(gx.x,gx.z)*s:float2(gx.z,gx.y)*s,l=u?float2(gy.x,gy.z)*s:float2(gy.z,gy.y)*s;float4 t=SAMPLE_TEXTURE2D_GRAD(_Cik,sampler_Cik,e,k,l);c=lerp(c,t.rgb,t.a);}}}
float4 frag(v2f i,FRONT_FACE_TYPE yuz:FRONT_FACE_SEMANTIC):SV_Target{
 int k=(int)(i.n.w+.5);float3 n=normalize(i.n.xyz);if(_Arac>.5&&!IS_FRONT_VFACE(yuz,true,false))n=-n;float3 n0=n;
 float3 w=i.w.xyz,ek=float3(0.,0.,0.);float2 gp=float2(w.x,w.z+_SkS);float uzk=length(i.gor.xyz);float3 vd=i.gor.xyz/uzk;
 float3 sisR=skSisR(vd);if(i.w.w>.992&&k!=3)return float4(sisR,1.);// pusun içinde kaybolan yüzey
 float golge=skGolge(_WorldSpaceCameraPos+i.gor.xyz,uzk);
 if(k==3)return float4(lerp(i.col.rgb,sisR,i.w.w*.85),1.);
 float3 sgx=ddx(i.yp),sgy=ddy(i.yp);if(_Arac>.5&&i.col.a>200.&&_SusA.x+_SusA.y+_SusA.z>.5)susle(i.col.rgb,i.yp,normalize(mul((float3x3)unity_WorldToObject,n0)),sgx,sgy);
 float3 d=i.col.rgb*i.col.rgb;
 // --- doku yatay yüzeyde yere, duvarda duvar boyunca serilir ---
 float ust=step(.75,abs(n.y));float2 T=normalize(float2(-n.z,n.x)+float2(1e-4,0.));float u=dot(gp,T);
 float2 duv=k==17?float2(u,-dot(gp,n.xz)/max(length(n.xz)*max(n.y,.2),.05)):lerp(float2(u,w.y),gp,ust);
 float ka=k==5?0.:k==12?2.:(k==9||k==18||k==0)?3.:k==15?4.:k==6?5.:k==17?6.:1.;float olc=k==6?.0625:.25;
 float2 du=ddx(duv),dv=ddy(duv);float4 t=skYuzey(float3(duv*olc+(k==6?_SkT*float2(.012,.02):float2(0.,0.)),ka));float4 m=skYuzey(float3(duv*(k==6?.015625:.03125)+(k==6?_SkT*float2(-.004,.003):float2(0.,0.)),k==5?1.:k==6?5.:ka));
 float2 fd=abs(du)+abs(dv);float2 tn=t.xy*2.-1.;float bz=t.b*2.,mz=m.b*2.;float pf=length(sgx)+length(sgy);// pf: pikselin yüzeydeki boyu (m)
 float yakinA=_SkDet*saturate(1.5-uzk*.065);UNITY_BRANCH if(yakinA>0.&&_Arac<.5&&k!=6&&k!=1&&k!=2&&k!=3){float4 a=SAMPLE_TEXTURE2D_ARRAY_GRAD(_SkYuzey,sampler_SkYuzey,duv.yx*(olc*3.7)+.37,ka,du.yx*(olc*3.7),dv.yx*(olc*3.7));bz*=lerp(1.,a.b*2.,.85*yakinA);tn+=(a.yx*2.-1.)*(.8*yakinA);}// yakında ikinci, ince doku
 float yk=0.,yl=2.,sp=0.,spk=0.,sg=60.,ao=1.;float3 f0=1.;// f0: yansımanın rengi
 #define EG(s) n=normalize(n+(ust>.5?float3(tn.x,0.,tn.y):float3(T.x*tn.x,tn.y,T.y*tn.x))*(s))
 if(_Arac>.5){
  if(i.gor.w>0.&&i.gor.w<.72){float q=i.gor.w;d=lerp(d,float3(1.,1.,1.)*(lerp(.28,.10,smoothstep(.12,.55,q))+.20*smoothstep(.62,.66,q)),_Teker.z);}// hızlı dönen jant
  float boyali=step(50.,i.col.a);float v0=saturate(dot(-vd,n)),fr=pow(1.-v0,5.);ao=saturate(.30+w.y*1.15);
  if(k==1){// cam ve far camı: koyu, keskin yansımalı
   float kir=max(d.r-max(d.g,d.b)*1.6,0.);bool far=(d.r+d.g+d.b)>.6;d=far?d*.5:kir>.01?d*float3(.45,.2,.2):d*.35;if(kir>.01)ek=float3(.12,.004,.005)*(1.+9.*_SkGece)*(.35+.9*lerp(step(.5,frac(i.yp.y*28.)),.5,saturate(pf*56.-.4)));yk=far?.5:.10+.90*fr;yl=0.;spk=3.;sg=420.;if(_Film.a>0.&&!far&&kir<=.01){d=_Film.rgb*_Film.rgb*.55;f0=lerp(float3(1.,1.,1.),saturate(_Film.rgb*2.6+.12),.75);}else if(!far&&kir<=.01&&i.yp.y>.78&&i.yp.y<1.8){aracCam(i.yp,normalize(i.yb),vd,d,ek);yk=.07+.93*fr;}
  }else if(boyali>.5){// boya: metalik pul, vernik, kenarlarda koyulaşma
   float pul=lerp(.5,hh(floor(i.yp.xy*420.+i.yp.z*310.)),saturate(1.6-pf*300.));d*=.80+.30*v0;d*=lerp(1.,.86+.28*pul,saturate(1.4-uzk*.12)*.6);yk=(.06+.90*fr)*_Parlak*1.25;yl=.6;spk=2.2*_Parlak;sg=380.;sp=.10*_Parlak;
   if(_Cila>.5&&i.col.a>200.){float3 rk=i.col.rgb;if(_Cila<1.5){yk=.015+.16*fr;yl=5.;spk=.20;sg=12.;sp=.05;}
    else if(_Cila<2.5){float ince=lerp(.5,hh(floor(i.yp.xy*900.+i.yp.z*700.)),saturate(1.6-pf*600.)),p2=saturate(1.6-uzk*.10);d*=1.12+.75*(ince-.45)*p2;d+=rk*rk*pow(v0,3.)*.35;yk*=1.15;sp=.45;}
    else if(_Cila<3.5){d*=.10;yk=.90;yl=.4;f0=saturate(.22+rk*.95);spk=4.;}
    else{float q=pow(1.-v0,1.3);float3 a=rk*rk,b=a.gbr*.9+.03,c=a.brg*.9+.05;d=(q<.5?lerp(a,b,q*2.):lerp(b,c,q*2.-1.))*(.75+.5*pul);yk*=1.2;f0=lerp(float3(1.,1.,1.),saturate(c*1.5+.35),.5);sp=.3;}}
  }else{float pr=max(d.r,max(d.g,d.b));float mt=smoothstep(.28,.5,pr)*(1.-step(.12,pr-min(d.r,min(d.g,d.b))));yk=lerp(.02+.18*fr,.42,mt);d*=1.-mt*.45;yl=lerp(4.5,3.,mt);spk=lerp(.10,1.,mt);sg=lerp(18.,90.,mt);}
  if(i.gor.w<=0.){float2 yu=abs(n0.y)>.6?i.yp.xz:float2(abs(n0.x)>.6?i.yp.z:i.yp.x,i.yp.y);
   if(_SkIslak>0.&&_SkTun<.6&&uzk<16.&&(boyali>.5||k==1)){float2 q=yu*46.,c=floor(q),v=frac(q)-.5;float h=hh(c+2.3);v-=(float2(hh(c+5.1),hh(c+9.4))-.5)*.5;float rr=.10+.26*h*h,l=length(v);float da=smoothstep(rr,rr*.55,l)*step(.45,h)*saturate(2.-uzk*.125);n=normalize(n+float3(v.x,v.y,v.y)*(da*2.2));yk=saturate(yk+da*.12);yk*=1.12;}
   if(_SkKar>0.){float ka2=_SkKar*smoothstep(.45,.85,n0.y)*smoothstep(.30,.52,nn(yu*float2(3.1,2.3)+4.)*.55+n0.y*.22)*(k==1?.55:.9);d=lerp(d,float3(.78,.83,.90),ka2);ek*=1.-ka2;yk*=1.-ka2;sp*=1.-ka2;spk*=1.-ka2;}}
 }else if(k==5){// asfalt: agrega, teker izi, yama, çatlak
  float yakin=saturate(1.3-uzk*.03);float ln=abs(frac((gp.x+6.8)/3.4)-.5),iz=smoothstep(.13,.0,abs(ln-.24));float mk=mz-1.;d*=lerp(1.,bz,.95)*(1.+mk*.42)*(1.-iz*.20)*float3(1.04,1.,.93);
  float2 yh=floor(gp*float2(.294,.0625));float ya=step(.86,hh(yh*7.3+3.));d*=1.-ya*.28;d*=1.-.30*smoothstep(.0,.35,mz-1.16)*step(abs(ln-.0),.18);
  float zift=0.;if(_SkDet>.5&&uzk<42.){float yk2=saturate((42.-uzk)*.06);// ziftle kapatılmış ek ve çatlaklar, yağ lekesi
   float sx=gp.x+6.8+(nn(float2(gp.y*.13,3.))-.5)*1.1+(nn(float2(gp.y*1.7,8.))-.5)*.16,sr=floor(sx/3.4);zift=skCizgi(abs(frac(sx/3.4)-.5)*3.4,.041,fd.x+fd.y*.12)*step(.66,hh(float2(sr+3.,floor(gp.y*.0390625))));
   float sy=gp.y+(nn(float2(gp.x*.55,21.))-.5)*2.2+(nn(float2(gp.x*2.9,5.))-.5)*.22;zift=max(zift,skCizgi(abs(frac(sy*.0546875)-.5)*18.29,.034,fd.y+fd.x*.5)*step(.55,hh(float2(floor(sy*.0546875),7.))));
   d*=1.-.62*zift*yk2;d*=1.-.26*yk2*smoothstep(.60,.86,nn(gp*float2(1.3,.45)+31.))*smoothstep(.30,.02,ln);zift*=yk2;}
  EG(.55*(1.-iz*.5)*(1.-zift*.8));float fr=pow(1.-saturate(-vd.y),5.);float pr=1.-t.a;
  yk=(.015+.20*fr)*(.5+iz*.4);yl=5.5;spk=.045+iz*.07+zift*.35;sg=26.+zift*40.;
  float isl=_SkIslak*(1.-.75*_SkTun),kr=_SkKar*(1.-_SkTun);
  if(isl>0.){float pud=smoothstep(.46,.62,nn(gp*float2(.42,.13)+9.)*.8+iz*.16+(1.-t.a)*.05);n=normalize(lerp(n,float3(0.,1.,0.),isl*.72));d*=1.-isl*(.42+.25*pud);n=normalize(lerp(n,float3(tn.x*.06+(nn(gp*9.+_SkT*3.)-.5)*.05,1.,tn.y*.06),pud*.9));if(uzk<34.&&_SkTun<.5){float2 hk=(skHalka(gp*2.7)+skHalka(gp*4.3+5.))*(.16*(.25+.75*pud)*saturate(1.5-uzk*.045)*saturate(1.4-fd.y*5.));n=normalize(n+float3(hk.x,0.,hk.y));}yk=lerp(yk,(.10+.80*pud)*(.10+.90*pow(1.-saturate(-vd.y),3.5)),isl);yl=lerp(3.,1.,pud);spk=.5+2.5*pud;sg=lerp(40.,300.,pud);}
  if(kr>0.)d=lerp(d,float3(.74,.79,.86)*(.8+.2*bz),kr*clamp(.2+.75*smoothstep(.3,.75,nn(gp*float2(.6,.11)+3.))-iz*.62,0.,.85));
  if(kr>0.){float2 sv=gp*float2(.9,.22)-_SkRuz.xy*_SkRuz.w*float2(.9,.22)*1.7;float sr=nn(sv+nn(gp*.35)*1.4)*nn(gp*float2(.13,.05)-_SkRuz.xy*_SkRuz.w*.11);d=lerp(d,float3(.80,.85,.92),kr*smoothstep(.30,.62,sr)*.55);}
 }else if(k==6){// deniz: iki ölçekli dalga, Fresnel, güneş pırıltısı
  float2 m2=m.xy*2.-1.;float zay=1./(1.+uzk*.006);float2 e=(tn*.55+m2*.55)*zay;float2 e2=(skYuzey(float3(gp.yx*.171-_SkT*.03,5.)).xy*2.-1.)*.35*saturate(1.2-uzk*.012);n=normalize(float3(e.x+e2.x,1.,e.y+e2.y));
  float c=saturate(dot(-vd,n));yk=.02+.98*pow(1.-c,5.)*.85;d=lerp(float3(.010,.052,.070),float3(.022,.110,.120),saturate(mz*.6+t.b*.5-.35));yl=2.5;spk=7.;sg=lerp(420.,90.,saturate(uzk*.004));
  float kop=smoothstep(1.50,1.85,bz*.62+mz*.62);d=lerp(d,.65,kop*.55);yk*=1.-kop*.6;
 }else if(k==1){// metal ve cam levha
  EG(.05);float fr=pow(1.-saturate(dot(-vd,n)),5.);d*=.75+.25*mz;yk=.22+.6*fr;yl=3.;spk=1.2;sg=80.;ao=lerp(1.,saturate(.55+w.y*.6),1.-ust);
 }else if(k==2){d*=.4;ek=float3(1.,.62,.26)*_SkPencere*2.6;
 }else if(k==9||k==10||k==16||k==11){// uzak ve orta mesafe cepheleri
  float yuk=k==16?i.col.a/.45:i.col.a*.5;float2 fw=float2(fd.x,fd.y)+1e-3;float uz=smoothstep(.62,.13,max(fw.x*.35,fw.y*.36)),th=hh(floor(i.col.rg*61.)+floor(i.col.b*37.));float c0=max(-dot(vd,n),.12);float2 vt=float2(dot(vd.xz,T),vd.y)/c0;vt=clamp(vt,-3.,3.);
  ao=.55+.45*saturate(yuk*.25);
  if(k==11){float o=abs(frac(u*2.2)-.5);d*=1.-.22*smoothstep(.2,.45,o)*uz;d*=.8+.2*mz;float kp=step(.62,hh(float2(floor(u/7.),3.)))*step(yuk,3.6)*step(.12,frac(u/7.))*step(frac(u/7.),.7);d=lerp(d,float3(.18,.20,.23)*(.85+.15*step(.5,frac(yuk*3.))),kp*uz);yk=.06;yl=4.;
  }else if(k==9){float kt=yuk/3.05,kn=floor(kt),ky=frac(kt),bw=2.7+th*1.1,bn=floor(u/bw),bx=frac(u/bw);float zm=step(yuk,3.05);float rs=hh(float2(bn,kn)+th*17.);float bl=step(.52,hh(float2(floor(bn*.5),th*91.)))*(1.-zm);
   d*=lerp(1.,bz,.7)*(.70+.30*mz);d*=1.-.20*smoothstep(.93,.97,ky)*uz;
   float2 r0=lerp(float2(.2,.28),float2(.10,.0),bl),r1=lerp(float2(.8,.80),float2(.90,.84),bl),bo=(r1-r0)*float2(bw,3.05),q=(float2(bx,ky)-r0)/(r1-r0);float2 kn2=min(q,1.-q)*bo/fw+.5;float ic=saturate(kn2.x)*saturate(kn2.y);float3 pa;float cm,isk;
   float2 q2=bl>.5?q+vt*1.0/bo:q;pa=float3(.05,.05,.05);cm=.5;isk=.4;if(uz>.02)pencere(saturate(q2),bo,rs,vt,fw,pa,cm,isk);
   if(bl>.5){float yan=step(0.,min(min(q2.x,1.-q2.x),min(q2.y,1.-q2.y)));pa=lerp(d*.35,pa*.55,yan);cm*=yan;isk*=yan;float kor=step(q.y,.36);pa=lerp(pa,frac(th*9.)>.5?d*1.05:lerp(pa,float3(.05,.055,.06),step(.8,frac(u*8.))+step(.33,q.y)),kor);cm*=1.-kor*step(.5,frac(th*9.));pa*=1.-.45*smoothstep(.6,1.,q.y);}
   float ort=lerp(.42,ic,uz);float3 ort3=lerp(d*.35+.02,pa,uz);d=lerp(d,ort3,ort*(1.-zm));cm=lerp(.5,cm,uz);
   d*=1.-(1.-ic)*uz*.22*smoothstep(.34,.0,ky)*saturate(min(bx-.2,.8-bx)*bw/fw.x+.5)*mz;
   float2 sq=float2(frac(u/5.5),yuk/3.05);float dh=hh(float2(floor(u/5.5),th*31.));float3 vt3=lerp(float3(.05,.055,.06),float3(.35,.30,.22),.5*hh(float2(floor(u*1.7),dh*9.)));float4 tb=skYuzeyL(float3(frac((floor(dh*16.)*float2(.5,.125)))+saturate(float2(sq.x,(sq.y-.78)/.18))*float2(.5,.125),7.),2.);vt3=lerp(vt3,tb.rgb*tb.rgb,step(.78,sq.y));d=lerp(d,lerp(d*.7,vt3,step(.04,sq.x)*step(sq.x,.96)*step(.06,sq.y)*step(sq.y,.96)),zm*max(uz,.35));
   float yn=step(1.-_SkPencere*.42,hh(float2(bn+7.,kn+th*53.)));ek=lerp(float3(1.,.58,.22),float3(.75,.88,1.),step(.8,rs))*(ort*yn*(1.-zm)*lerp(.4,isk,uz)+zm*step(.25,yuk)*.5*step(.3,dh))*_SkPencere*1.5;yk=ort*cm*(1.-zm)*(.06+.7*pow(1.-c0,4.));yl=0.;spk=yk*4.;sg=300.;
  }else{float kt=yuk/3.7,kn=floor(kt),ky=frac(kt),bn=floor(u/1.65),bx=frac(u/1.65);float cz=max(smoothstep(.06+fw.x/1.65,.03,min(bx,1.-bx)),smoothstep(.17,.13,ky))*uz;float rs=hh(float2(bn,kn));
   float2 z=frac(float2(bx,ky)+vt*float2(.3,.14));d*=.16+.20*rs*uz+.15*step(.55,z.y)*uz;d=lerp(d,th>.5?float3(.55,.57,.58):float3(.05,.055,.06),cz);n=normalize(n+float3(.014*(rs-.5),.010*(hh(float2(kn,bn))-.5),.014*(rs-.5)));yk=(1.-cz)*(.16+.75*pow(1.-c0,3.));yl=0.;spk=(1.-cz)*4.;sg=500.;
   ek=lerp(float3(1.,.70,.36),float3(.72,.86,1.),step(.5,th))*step(1.-_SkPencere*.38,rs)*(1.-cz)*_SkPencere*(.4+.8*step(.6,ky));}
 }else if(k==18){// yakın cephenin sıvası: kat silmesi, damlama lekesi
  float yuk=i.col.a*.5,ky=frac(yuk/3.05);d*=lerp(1.,bz,.9)*(.62+.38*mz);d*=1.-.16*smoothstep(.02,.0,abs(ky-.965));d*=1.-.16*smoothstep(1.02,.90,m.b*2.)*saturate(1.-yuk*.04);EG(.35);ao=.50+.50*saturate(yuk*.22);
 }else if(k==19||k==20){// yakın pencere (19) ve dükkân (20): renk = (u,v,rastgele), alfa = boy
  float2 q=i.col.rg;float rs=i.col.b;int bt=(int)(i.col.a+.5);float2 bo=k==20?float2(4.6,3.):bt==0?float2(1.5,1.45):bt==1?float2(2.3,2.25):bt==2?float2(.75,1.2):float2(2.9,1.55);float c0=max(-dot(vd,n),.12);float2 vt=clamp(float2(dot(vd.xz,T),vd.y)/c0,-3.,3.);float2 fw=(abs(ddx(q))+abs(ddy(q)))*bo;float cm,isk;
  if(k==19){pencere(q,bo,rs,vt,fw,d,cm,isk);float yn=step(1.-_SkPencere*.45,frac(rs*17.3));ek=lerp(float3(1.,.60,.25),float3(.75,.88,1.),step(.8,frac(rs*41.)))*isk*yn*_SkPencere*1.7;}
  else{float tb=step(.76,q.y);float2 h=q+vt*.35/bo;float2 rf=(q+vt*1.6/bo)*float2(7.,5.);float3 ic=lerp(float3(.03,.03,.03),float3(.45,.36,.25)*(.35+.65*hh(floor(rf)+rs*91.)),step(.18,frac(rf.y))*step(.1,frac(rf.x)))*.55;float cr=max(step(min(q.x,1.-q.x),.02),max(step(abs(q.x-.36),.012),step(q.y,.10)));cm=(1.-cr)*(1.-tb);d=lerp(ic,float3(.09,.09,.10),cr);
   float si=floor(rs*15.99);float2 uv=(float2(fmod(si,2.),floor(si*.5))+saturate(float2(q.x,(q.y-.76)/.24))*float2(.97,.94)+float2(.015,.03))*float2(.5,.125);float4 ts=skYuzeyL(float3(uv,7.),clamp(log2(max(fw.x,fw.y)*112.),0.,6.));d=lerp(d,ts.rgb*ts.rgb,tb);ek=(tb>.5?ts.rgb*ts.rgb*.9:ic*float3(2.6,2.2,1.6)*(1.-cr))*(.10+_SkPencere*1.2);isk=1.;}
  yk=cm*(.07+.85*pow(1.-c0,4.));yl=0.;spk=cm*3.;sg=500.;ao=k==20?.8:1.;
 }else if(k==12){// çim ve toprak
  float g2=nn(gp*.071+4.);d*=bz*(.55+.45*mz);float3 kuru=float3(.27,.225,.145)*bz;d=lerp(d,kuru,saturate(t.a*.75+smoothstep(.52,.85,g2)*.35-.05));d=lerp(dot(d,float3(.3,.6,.1)).xxx,d,.80)*float3(.76,.70,.64);EG(.6);if(_SkKar>0.)d=lerp(d,float3(.78,.83,.90)*(.8+.2*bz),_SkKar*step(.4,n0.y)*.94);
  else if(_SkDet>.5&&uzk<30.){float2 fp=gp*5.,fc=floor(fp);float fh=hh(fc+17.);float2 fv=frac(fp)-.5-(float2(hh(fc+1.9),hh(fc+6.3))-.5)*.6;d=lerp(d,fh>.985?float3(.62,.42,.03):float3(.62,.62,.58),step(.968,fh)*smoothstep(.16,.09,length(fv))*smoothstep(.45,.7,g2)*saturate(2.-uzk*.0667));}
 }else if(k==13){d*=lerp(1.,bz,.95)*(.58+.42*mz)*lerp(1.,.72,ust);if(_SkDet>.5&&ust<.5&&uzk<48.){// beton blok: 4 m'lik ek yerleri, akma lekesi, lastik sürtmesi, dipte toz
   float ya2=saturate((48.-uzk)*.06),ek4=abs(frac(u*.25)-.5)*4.;d*=1.-.60*ya2*skCizgi(ek4,.027,fd.x);d*=1.-.30*ya2*smoothstep(.50,.80,nn(float2(u*3.1,w.y*.55+2.)))*smoothstep(-.2,.7,w.y);
   float sur=smoothstep(.68,.80,nn(float2(u*.42+5.,w.y*11.)))*smoothstep(.12,.24,w.y)*smoothstep(.72,.55,w.y);d*=1.-.50*ya2*sur;d=lerp(d,float3(.115,.10,.08),ya2*.55*smoothstep(.20,.0,w.y)*step(-.3,w.y));}EG(.5);ao=lerp(saturate(.55+w.y*.55),1.,max(ust,step(w.y,-.3)));if(_SkKar>0.)d=lerp(d,float3(.78,.83,.90),_SkKar*step(.4,n0.y)*.94);
 }else if(k==14){d*=(.35+.5*nn(float2(gp.x*3.1+w.y*2.3,gp.y*3.1-w.y*1.7)));if(_SkKar>0.)d=lerp(d,float3(.80,.85,.92),_SkKar*smoothstep(.1,.7,n.y)*.8);
 }else if(k==15){d*=bz*bz*(.6+.4*mz);EG(1.);ao=lerp(saturate(.6+w.y*.2),1.,ust);
 }else if(k==17){d*=bz*(.62+.38*mz);float2 yn=normalize(n0.xz+1e-4);n=normalize(n+float3(T.x*tn.x-yn.x*tn.y,0.,T.y*tn.x-yn.y*tn.y)*.7);if(_SkKar>0.)d=lerp(d,float3(.80,.85,.92),_SkKar*.9);
 }else{// boyalı metal, yol çizgisi ve düz yüzeyler
  bool cz=ust>.5&&w.y<.03&&(d.r+d.g+d.b)>.9;if(cz){float4 a=skYuzey(float3(gp*.25,0.));float as=saturate((a.b*1.1+m.b*.9-.86)*3.2);d=lerp(d*.92*(.72+.5*a.b),float3(.085,.085,.09),saturate(1.-as)*.55);}else d*=lerp(1.,bz,.5)*(.72+.28*mz);
  if(_SkKar>0.)d=lerp(d,float3(.78,.83,.90),_SkKar*step(.4,n.y)*.94);ao=lerp(saturate(.62+w.y*.5),1.,ust);yk=.03*pow(1.-saturate(dot(-vd,n)),3.);yl=4.;}
 if(_SkKar>0.)yk*=.5;
 float3 L=_SkGunesY.xyz;float nl=dot(n,L);nl=k==14?saturate(nl*.65+.35):saturate(nl);float3 gun=skGunes()*golge;
 float3 c=d*(skOrtam(n.y)*ao+gun*nl+skLamba(w,n.y)*ao)+ek;
 float3 r=reflect(vd,n);if(yk>.004){if(k==5||k==6)r.y=abs(r.y);float3 ya=skYansi(r,yl);if(_Arac>.5||k==10||k==20)ya=skYanY(ya,w,r);if(_Arac>.5||k==5&&_SkIslak>0.)ya+=skLambaY(w,r);c=lerp(c,ya*f0*lerp(1.,ao,.6),saturate(yk));}
 {float3 a=ddx(n),b=ddy(n);float q=1./(1.+sg*min(.3*(dot(a,a)+dot(b,b)),.2));sg*=q;spk*=q;}// piksele sığmayan eğrilikte parlama genişler ve söner: uzakta kıvılcım gibi yanıp sönmez
 if(spk>0.){float3 h=normalize(L-vd);float nh=saturate(dot(n,h));c+=gun*(spk*pow(nh,sg)*(k==6?1.:nl)+sp*pow(nh,24.)*nl);}
 return float4(lerp(skTon(c),sisR,i.w.w),1.);}
ENDHLSL}
Pass{Tags{"LightMode"="ShadowCaster"} Cull Off
HLSLPROGRAM
#pragma vertex vg
#pragma fragment fg
#include "Golge.hlsl"
float4 vg(appdata v):SV_POSITION{float3 w;float3 b=golYer(v,w);return skGolgeYer(b,normalize(mul((float3x3)unity_ObjectToWorld,v.normal.xyz)));}
float4 fg():SV_Target{return 0.;}
ENDHLSL}
// Yalnız derinlik: ortam gölgesi (SSAO) açıkken kullanılabilir
Pass{Tags{"LightMode"="DepthOnly"} Cull [_Yuz] ColorMask R
HLSLPROGRAM
#pragma vertex vd
#pragma fragment fd
float4 vd(appdata v):SV_POSITION{tekerDon(v.vertex.xyz,v.normal.xyz,v.dingil);float3 w;return TransformWorldToHClip(golYer(v,w));}
float4 fd(float4 p:SV_POSITION):SV_Target{return p.z;}
ENDHLSL}
}}
