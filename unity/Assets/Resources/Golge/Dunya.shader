Shader "SK/Dunya"{
Properties{_Boya("Boya",Color)=(1,1,1,1) _Arac("Araç",Float)=0 _Parlak("Parlaklık",Float)=.6 _SisK("Sis uzaklık çarpanı",Float)=1 [Enum(UnityEngine.Rendering.CullMode)]_Yuz("Yüz",Float)=2}
SubShader{Tags{"RenderType"="Opaque" "Queue"="Geometry"}
CGINCLUDE
#pragma target 3.0
#include "Ortak.cginc"
float4 _Boya;float _Arac,_Parlak;
struct appdata{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;};
ENDCG
Pass{Tags{"LightMode"="ForwardBase"} Cull [_Yuz]
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
#include "AutoLight.cginc"
struct v2f{float4 pos:SV_POSITION;float4 col:TEXCOORD4;float4 w:TEXCOORD0;float4 n:TEXCOORD1;float3 isik:TEXCOORD2;SHADOW_COORDS(3)};
v2f vert(appdata v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz,b=skBuk(w);
 float3 n=normalize(mul((float3x3)unity_ObjectToWorld,v.normal.xyz));
 o.w=float4(w,skSisK(b));o.n=float4(n,v.normal.w*127.);
 // boyalı köşelerde renk çarpan olarak saklı: 0,5 = boyanın kendisi
 o.col=float4(v.color.a>.5?saturate(_Boya.rgb*v.color.r*2.):v.color.rgb,v.color.a*255.);
 o.isik=lerp(_SkYer.rgb,_SkGok.rgb,n.y*.5+.5)*_SkHemiG;
 v.vertex=mul(unity_WorldToObject,float4(b,1.));o.pos=UnityWorldToClipPos(b);TRANSFER_SHADOW(o);return o;}
float4 frag(v2f i,fixed yuz:VFACE):SV_Target{
 int k=(int)(i.n.w+.5);float3 n=normalize(i.n.xyz);if(_Arac>.5&&yuz<0.)n=-n;
 float3 d=i.col.rgb,w=i.w.xyz,ek=float3(0.,0.,0.);float2 gp=float2(w.x,w.z+_SkS);float3 vd=normalize(w-_WorldSpaceCameraPos);
 float golge=SHADOW_ATTENUATION(i);
 if(k==3){return float4(lerp(d,_SkSisR.rgb,i.w.w),1.);}
 float yk=0.;float3 yr=float3(0.,1.,0.);float sp=0.;
 if(k==5){
  float gd=length(w-_WorldSpaceCameraPos),gk=smoothstep(60.,8.,gd);float ln=abs(frac((gp.x+6.8)/3.4)-.5),tr=smoothstep(.1,.0,abs(ln-.24));
  float pa=step(.8,nn(floor(gp*float2(.3,.07))*7.3));d*=.9+.16*nn(gp*.5)-tr*.09-pa*.1+(gk>0?gk*.26*(nn(gp*22.)-.5):0);
  if(gk>0){float ck=abs(nn(gp*float2(.9,.35)+nn(gp*1.7)*.8)-.5);d*=1.-gk*.16*smoothstep(.009,.0,ck)*step(.45,nn(gp*.11+7.));}
  float pud=_SkIslak>0?smoothstep(.5,.66,nn(gp*float2(.42,.13)+9.)+tr*.1):0;d*=1.-_SkIslak*(.3+.2*pud);
  if(_SkKar>0)d=lerp(d,float3(.86,.89,.93),_SkKar*clamp(.2+.75*smoothstep(.3,.75,nn(gp*float2(.6,.11)+3.))-tr*.62,0.,.85));
  float rp=_SkIslak>0?_SkIslak*(nn(gp*9.+_SkT*3.)-.5)*.05*gk:0;yr=reflect(vd,normalize(float3(rp,1.,rp)));float fr=pow(1.-max(-vd.y,0.),4.);
  yk=lerp(.1*fr,(.16+.6*pud)*(.18+.82*fr),_SkIslak);sp=pow(max(dot(yr,_SkGunesY.xyz),0.),90.)*(.12+_SkIslak*.8);
 }else if(k==6){
  float w1=nn(gp*.09+_SkT*.25),w2=nn(gp*.31-_SkT*.4),w3=nn(gp*float2(1.1,.8)+_SkT*.9);d*=.72+.5*w1*w2+.12*w3;
  float3 nw=normalize(float3((w2-.5)*.22+(w3-.5)*.16,1.,(w1-.5)*.22+(w3-.5)*.14));yr=reflect(vd,nw);yr.y=abs(yr.y);
  yk=.06+.62*pow(1.-max(dot(-vd,nw),0.),4.);sp=pow(max(dot(yr,_SkGunesY.xyz),0.),160.)*1.2;ek=float3(1.,1.,1.)*smoothstep(.8,.9,w2*.5+w3*.5)*.12*_SkGun;
 }else if(k==1){yr=reflect(vd,n);yk=.34;sp=pow(max(dot(yr,_SkGunesY.xyz),0.),60.)*.5;
 }else if(k==2){ek=float3(1.,.78,.4)*_SkPencere;
 }else if(k==9||k==10||k==16||k==11){// gerçek bina cepheleri: kat ve pencere deseni
  float yuk=k==16?i.col.a/.45:i.col.a*.5,u=dot(gp,float2(-n.z,n.x));float2 fw=float2(fwidth(u),fwidth(yuk))+1e-4;float uz=smoothstep(.75,.12,max(fw.x*.3,fw.y*.33));float th=hh(floor(d.rg*61.)+floor(d.b*37.));
  if(k==11){float o=abs(frac(u*2.2)-.5);d*=1.-.13*smoothstep(.2,.45,o)*uz;d*=.92+.08*step(.5,yuk);float kp=step(.62,hh(float2(floor(u/7.),3.)))*step(yuk,3.6)*step(.12,frac(u/7.))*step(frac(u/7.),.7);d=lerp(d,float3(.42,.45,.48)*(.9+.1*step(.5,frac(yuk*3.))),kp*uz);
  }else if(k==9){float kt=yuk/3.05,kn=floor(kt),ky=frac(kt),bw=2.7+th*1.1,bn=floor(u/bw),bx=frac(u/bw);
   float zm=step(yuk,3.2);float2 ay=fw/float2(bw,3.05);float2 mm=smoothstep(float2(.2,.27)-ay,float2(.2,.27)+ay,float2(bx,ky))*smoothstep(float2(.8,.8)+ay,float2(.8,.8)-ay,float2(bx,ky));float pc=mm.x*mm.y;
   float bl=step(.52,hh(float2(floor(bn*.5),th*91.)))*(1.-zm);// balkonlu sütunlar
   float rs=hh(float2(bn,kn)+th*17.);float3 cam=lerp(float3(.16,.21,.26),skGokR(float3(n.x,.35,n.z))*.55,.45+.3*rs);cam=lerp(cam,float3(.72,.69,.62),step(.72,rs)*.6);
   d*=.93+.1*nn(float2(u,yuk)*.6);d*=1.-.1*smoothstep(.93,.97,ky)*uz;float cc=smoothstep(.13,.16,bx)*smoothstep(.87,.84,bx)*smoothstep(.2,.23,ky)*smoothstep(.86,.83,ky);d=lerp(d,min(d*1.16,1.),cc*(1.-pc)*uz*(1.-bl));
   float ort=lerp(.32,pc,uz);d=lerp(d,cam,ort*(1.-zm));
   d=lerp(d,d*.62,bl*step(.36,ky)*uz*(1.-pc)*.8);d=lerp(d,d*1.1+.03,bl*step(ky,.34)*uz);d*=1.-bl*.35*smoothstep(.3,.36,ky)*smoothstep(.46,.36,ky)*uz;
   // zemin kat: vitrin ve tabela bandı
   float dn=floor(u/5.5),dh=hh(float2(dn,th*31.));float3 tb=lerp(lerp(float3(.72,.13,.13),float3(.1,.3,.62),step(.35,dh)),lerp(float3(.13,.45,.28),float3(.72,.66,.5),step(.8,dh)),step(.6,dh))*.85;float dx=frac(u/5.5);
   float3 vit=lerp(float3(.13,.16,.19),float3(.5,.47,.4),.25*hh(float2(floor(u*1.4),dn)));vit=lerp(vit,tb,step(2.45,yuk));d=lerp(d,lerp(d*.8,vit,step(.05,dx)*step(dx,.95)*step(.25,yuk)),zm*max(uz,.3));
   float yn=step(1.-_SkPencere*.42,hh(float2(bn+7.,kn+th*53.)));ek=lerp(float3(1.,.76,.42),float3(.85,.92,1.),step(.8,rs))*(ort*yn*(1.-zm)*(.55+.45*rs)+zm*_SkPencere*step(.25,yuk)*.55*step(.3,dh))*_SkPencere*.95;
   yr=reflect(vd,n);yk=ort*(1.-zm)*.16*uz;
  }else{float kt=yuk/3.7,kn=floor(kt),ky=frac(kt),bn=floor(u/1.65),bx=frac(u/1.65);float cz=max(smoothstep(.06+fw.x/1.65,.03,min(bx,1.-bx)),smoothstep(.17,.13,ky))*uz;float rs=hh(float2(bn,kn));
   d*=.8+.28*rs*uz+.12*nn(float2(u,yuk)*.12);d=lerp(d,th>.5?float3(.78,.8,.8):d*.55,cz);yr=reflect(vd,normalize(n+float3(.012*(rs-.5),0.,.012*(rs-.5))));yk=(1.-cz)*(.3+.35*pow(1.-abs(dot(vd,n)),3.));sp=pow(max(dot(yr,_SkGunesY.xyz),0.),120.)*.7*(1.-cz);
   ek=lerp(float3(1.,.84,.58),float3(.8,.9,1.),step(.5,th))*step(1.-_SkPencere*.38,rs)*(1.-cz)*_SkPencere*.7;}
 }else if(k==12){float g1=nn(gp*.23),g2=nn(gp*2.7);d*=.78+.3*g1+.18*g2;d=lerp(d,float3(.56,.5,.36),smoothstep(.62,.85,nn(gp*.071+4.))*.45);if(_SkKar>0.)d=lerp(d,float3(.9,.93,.97)*(.9+.1*g2),_SkKar*step(.4,n.y)*.94);
 }else if(k==13){d*=.86+.16*nn(gp*.5+w.y)+.1*nn(float2(gp.x+gp.y,w.y*4.)*1.7);d*=1.-.12*smoothstep(.55,.9,nn(float2((gp.x+gp.y)*1.3,w.y*.25)))*(1.-step(.8,n.y));if(_SkKar>0.)d=lerp(d,float3(.9,.93,.97),_SkKar*step(.4,n.y)*.94);
 }else if(k==14){d*=.8+.42*nn(float2(gp.x*3.1+w.y*2.3,gp.y*3.1-w.y*1.7));if(_SkKar>0.)d=lerp(d,float3(.92,.95,.98),_SkKar*smoothstep(.1,.7,n.y)*.8);
 }else if(k==15){float2 tq=float2(dot(gp,float2(-n.z,n.x))+w.x*step(.8,n.y),w.y)*float2(1.05,2.1);float sr=floor(tq.y);float2 tf=frac(float2(tq.x+.5*frac(sr*.5)*2.,tq.y));d*=.86+.2*hh(float2(floor(tq.x+.5*frac(sr*.5)*2.),sr));d*=1.-.16*step(min(tf.x,tf.y),.06);
 }else if(_Arac>.5){yr=reflect(vd,n);float f=.04+.96*pow(1.-saturate(dot(-vd,n)),4.);yk=lerp(.05,1.,f)*_Parlak;sp=pow(max(dot(yr,_SkGunesY.xyz),0.),260.)*_Parlak*1.4+pow(max(dot(yr,_SkGunesY.xyz),0.),40.)*.25*_Parlak;
 }else{
  float up=step(.9,n.y);d*=lerp(1.,.82+.22*nn(gp*.35)+.16*nn(gp*2.1),up);
  if(_SkKar>0)d=lerp(d,float3(.9,.93,.97)*(.9+.1*nn(gp*1.3)),_SkKar*step(.4,n.y)*.94);
  float wn=1.-up;d*=1.-wn*.2*(1.-smoothstep(0.,6.,w.y));
 }
 float gd2=dot(n,_SkGunesY.xyz);gd2=k==14?max(gd2*.65+.35,0.):max(gd2,0.);
 float3 c=d*(i.isik+_SkGunesR.rgb*_SkGunesG*gd2*golge)+ek;
 if(yk>0.)c=lerp(c,skYansi(yr),yk);
 c+=_SkC.rgb*sp*_SkGun*golge;
 c=lerp(c,_SkSisR.rgb,i.w.w);return float4(c,1.);}
ENDCG}
Pass{Tags{"LightMode"="ShadowCaster"} Cull Off
CGPROGRAM
#pragma vertex vg
#pragma fragment fg
#pragma multi_compile_shadowcaster
struct vs{V2F_SHADOW_CASTER;};
struct ag{float4 vertex:POSITION;float3 normal:NORMAL;};
vs vg(ag v){vs o;float3 b=skBuk(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz);v.vertex=mul(unity_WorldToObject,float4(b,1.));TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)return o;}
float4 fg(vs i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
ENDCG}
}}
