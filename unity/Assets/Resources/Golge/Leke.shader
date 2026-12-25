// Yoldaki su, buz, yağ, kum ve çamur lekesi. Kenar gürültüyle dağılır; yağda gökkuşağı zar, suda gök yansır.
Shader "SK/Leke"{
Properties{_Renk("Renk",Color)=(.2,.2,.2,1) _Tur("0 su 1 buz 2 yağ 3 kum 4 çamur",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-110" "RenderType"="Transparent" "DisableBatching"="True"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -1,-1
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Renk;float _Tur;
CBUFFER_END
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float2 uv:TEXCOORD0;};
struct v2f{float4 pos:SV_POSITION;float4 p:TEXCOORD0;float3 g:TEXCOORD1;float4 w:TEXCOORD2;};
v2f vert(a v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz,b=skBuk(w);o.pos=TransformWorldToHClip(b);o.g=b-_WorldSpaceCameraPos;
 // desen leke merkezine bağlı: yol akarken kaymaz
 float3 m=float3(unity_ObjectToWorld._m03,0.,unity_ObjectToWorld._m23);o.p=float4(v.vertex.xz,w.xz-m.xz);o.w=float4(w.x,w.z,v.uv.x,skSisK(b));return o;}
float4 frag(v2f i):SV_Target{float2 p=i.p.xy,q=i.p.zw,t=i.w.zz*float2(1.,1.7);float uz=length(i.g);float3 vd=i.g/uz;
 float bu=nn(p*2.1+t),ku=nn(p*5.7+t*2.3),d=.94-length(p)+(bu-.5)*.62+(ku-.5)*.22;
 bool su=_Tur<.5,buz=abs(_Tur-1.)<.5,yag=abs(_Tur-2.)<.5;
 float a=smoothstep(0.,yag||su?.07:.30,d),kal=smoothstep(.02,.45,d);
 if(yag){// sıçrayan damlalar
  float2 c=q*3.4+t,h=floor(c);float r=hh(h),l=length(frac(c)-.5-(float2(hh(h+3.1),hh(h+7.7))-.5)*.5);a=max(a,smoothstep(.05+.17*r,.02+.13*r,l)*step(.62,r)*smoothstep(-.42,-.05,d)*.85);}
 if(a<.01)discard;
 float3 n=float3(0.,1.,0.);float2 eg=float2(nn(q*3.1+t)-.5,nn(q*3.1+t+17.)-.5);n.xz+=eg*(su?.02:buz?.10:yag?.035:.5);if(su&&_SkIslak>.5&&uz<30.)n.xz+=skHalka(q*2.2)*.12;n=normalize(n);
 float ndv=saturate(-dot(n,vd)),fr=1.-ndv;fr*=fr;fr=fr*fr*(1.-ndv);float3 ort=skOrtam(1.),gun=skGunes()*saturate(dot(n,_SkGunesY.xyz)),alb=_Renk.rgb*_Renk.rgb,k;
 if(su||buz||yag){float3 r=reflect(vd,n);r.y=abs(r.y);float F=yag?.03+.20*fr:.03+.9*fr;float3 ya=skYansi(r,buz?3.:1.);
  if(yag){// ince zar: kenarda belirgin, ortada koyu
   float z=nn(q*1.7+t)*1.6+nn(q*4.3+t)*.5+kal*1.3;float3 zar=.5+.5*cos(6.2832*(z*float3(1.,1.22,1.5)+float3(0.,.33,.62)));k=float3(.010,.009,.009)*(ort+gun)+ya*F+zar*zar*(ort*.16+gun*.05+.006)*(1.-kal*.60)*saturate(1.-uz*.018);a*=lerp(.62,.93,kal);}
  else if(buz){float c=smoothstep(.06,.0,abs(nn(q*2.6+t)-.5))*.5+nn(q*9.)*.3;k=float3(.40,.52,.60)*(.55+c)*(ort+gun*.6)+ya*F;a*=.34+.30*kal+.3*fr;}
  else{k=alb*.10*(ort+gun)+ya*F;a*=saturate(.46+.18*kal+.5*fr);}
  float3 hv=normalize(_SkGunesY.xyz-vd);k+=skGunes()*pow(saturate(dot(n,hv)),buz?120.:420.)*(buz?.5:1.6);}
 else{float tn=uz<26.?nn(q*38.)*.5+nn(q*85.)*.3:.4;k=alb*(.62+.75*tn)*(.8+.4*ku)*(ort+gun);a*=.90*saturate(.35+kal+tn*.5);if(_Tur>3.5)k+=skYansi(reflect(vd,normalize(n+float3(0.,2.,0.))),4.)*.035*bu;}
 return float4(lerp(skTon(k),skSisR(vd),i.w.w),a);}
ENDHLSL}}}
