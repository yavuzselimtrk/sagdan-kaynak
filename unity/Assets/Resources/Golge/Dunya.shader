Shader "SK/Dunya"{
Properties{_Boya("Boya",Color)=(1,1,1,1) _Arac("Araç",Float)=0 _Parlak("Parlaklık",Float)=.6 [Enum(UnityEngine.Rendering.CullMode)]_Yuz("Yüz",Float)=2}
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
struct v2f{float4 pos:SV_POSITION;float4 col:COLOR0;float4 w:TEXCOORD0;float4 n:TEXCOORD1;float3 isik:TEXCOORD2;SHADOW_COORDS(3)};
v2f vert(appdata v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz,b=skBuk(w);
 float3 n=normalize(mul((float3x3)unity_ObjectToWorld,v.normal.xyz));
 o.w=float4(w,skSisK(b));o.n=float4(n,v.normal.w*127.);
 // boyalı köşelerde renk çarpan olarak saklı: 0,5 = boyanın kendisi
 o.col=float4(v.color.a>.5?saturate(_Boya.rgb*v.color.r*2.):v.color.rgb,1.);
 o.isik=lerp(_SkYer.rgb,_SkGok.rgb,n.y*.5+.5)*_SkHemiG;
 v.vertex=mul(unity_WorldToObject,float4(b,1.));o.pos=UnityWorldToClipPos(b);TRANSFER_SHADOW(o);return o;}
float4 frag(v2f i,fixed yuz:VFACE):SV_Target{
 int k=(int)(i.n.w+.5);float3 n=normalize(i.n.xyz);if(_Arac>.5&&yuz<0)n=-n;
 float3 d=i.col.rgb,w=i.w.xyz,ek=0;float2 gp=float2(w.x,w.z+_SkS);float3 vd=normalize(w-_WorldSpaceCameraPos);
 float golge=SHADOW_ATTENUATION(i);
 if(k==3){return float4(lerp(d,_SkSisR.rgb,i.w.w),1);}
 float yk=0;float3 yr=0;float sp=0;
 if(k==5){
  float gd=length(w-_WorldSpaceCameraPos),gk=smoothstep(60.,8.,gd);float ln=abs(frac((gp.x+6.8)/3.4)-.5),tr=smoothstep(.1,.0,abs(ln-.24));
  float pa=step(.8,nn(floor(gp*float2(.3,.07))*7.3));d*=.9+.16*nn(gp*.5)-tr*.09-pa*.1+(gk>0?gk*.26*(nn(gp*22.)-.5):0);
  if(gk>0){float ck=abs(nn(gp*float2(.9,.35)+nn(gp*1.7)*.8)-.5);d*=1.-gk*.3*smoothstep(.014,.0,ck);}
  float pud=_SkIslak>0?smoothstep(.5,.66,nn(gp*float2(.42,.13)+9.)+tr*.1):0;d*=1.-_SkIslak*(.3+.2*pud);
  if(_SkKar>0)d=lerp(d,float3(.86,.89,.93),_SkKar*clamp(.2+.75*smoothstep(.3,.75,nn(gp*float2(.6,.11)+3.))-tr*.62,0.,.85));
  float rp=_SkIslak>0?_SkIslak*(nn(gp*9.+_SkT*3.)-.5)*.05*gk:0;yr=reflect(vd,normalize(float3(rp,1.,rp)));float fr=pow(1.-max(-vd.y,0.),4.);
  yk=lerp(.1*fr,(.16+.6*pud)*(.18+.82*fr),_SkIslak);sp=pow(max(dot(yr,_SkGunesY.xyz),0.),90.)*(.12+_SkIslak*.8);
 }else if(k==6){
  float w1=nn(gp*.09+_SkT*.25),w2=nn(gp*.31-_SkT*.4),w3=nn(gp*float2(1.1,.8)+_SkT*.9);d*=.72+.5*w1*w2+.12*w3;
  float3 nw=normalize(float3((w2-.5)*.22+(w3-.5)*.16,1.,(w1-.5)*.22+(w3-.5)*.14));yr=reflect(vd,nw);yr.y=abs(yr.y);
  yk=.06+.62*pow(1.-max(dot(-vd,nw),0.),4.);sp=pow(max(dot(yr,_SkGunesY.xyz),0.),160.)*1.2;ek=smoothstep(.8,.9,w2*.5+w3*.5)*.12*_SkGun;
 }else if(k==1){yr=reflect(vd,n);yk=.34;sp=pow(max(dot(yr,_SkGunesY.xyz),0.),60.)*.5;
 }else if(k==2){ek=float3(1.,.78,.4)*_SkPencere;
 }else if(_Arac>.5){yr=reflect(vd,n);float f=.04+.96*pow(1.-saturate(dot(-vd,n)),4.);yk=lerp(.05,1.,f)*_Parlak;sp=pow(max(dot(yr,_SkGunesY.xyz),0.),260.)*_Parlak*1.4+pow(max(dot(yr,_SkGunesY.xyz),0.),40.)*.25*_Parlak;
 }else{
  float up=step(.9,n.y);d*=lerp(1.,.82+.22*nn(gp*.35)+.16*nn(gp*2.1),up);
  if(_SkKar>0)d=lerp(d,float3(.9,.93,.97)*(.9+.1*nn(gp*1.3)),_SkKar*step(.4,n.y)*.94);
  float wn=1.-up;d*=1.-wn*.2*(1.-smoothstep(0.,6.,w.y));
 }
 float3 c=d*(i.isik+_SkGunesR.rgb*_SkGunesG*max(dot(n,_SkGunesY.xyz),0.)*golge)+ek;
 if(yk>0)c=lerp(c,skYansi(yr),yk);
 c+=_SkC.rgb*sp*_SkGun*golge;
 c=lerp(c,_SkSisR.rgb,i.w.w);return float4(c,1);}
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
