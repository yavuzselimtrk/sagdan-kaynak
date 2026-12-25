// Aracın ıslak yoldaki yansıması: yola göre ters çevrilmiş model, yalnız yolun arkasında kalan yerde çizilir
Shader "SK/Yansi"{
Properties{_Boya("Boya",Color)=(1,1,1,1)}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Geometry-10" "RenderType"="Opaque"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Greater Cull Off
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Boya;
CBUFFER_END
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float4 c:TEXCOORD0;float4 w:TEXCOORD1;float3 g:TEXCOORD2;float3 n:TEXCOORD3;};
v2f vert(a v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;w.y=min(w.y,-.01);float3 b=skBuk(w);o.pos=TransformWorldToHClip(b);o.c=float4(v.color.a>.5?saturate(_Boya.rgb*v.color.r*2.):v.color.rgb,v.normal.w*127.);o.w=float4(w,skSisK(b));o.g=b-_WorldSpaceCameraPos;o.n=mul((float3x3)unity_ObjectToWorld,v.normal.xyz);return o;}
float4 frag(v2f i):SV_Target{float3 d=i.c.rgb*i.c.rgb,n=normalize(i.n);n.y=-n.y;float3 vd=normalize(i.g);clip(-dot(normalize(i.n),vd));
 float3 k=d*(skOrtam(n.y)+skGunes()*saturate(dot(n,_SkGunesY.xyz)));if(abs(i.c.w-1.)<.5){float kir=max(d.r-max(d.g,d.b)*1.6,0.);k=kir>.01?float3(.5,.02,.02)*(.4+5.*_SkGece):(d.r+d.g+d.b)>.6?float3(1.,.95,.85)*(.3+3.*_SkGece):d*.4+skYansi(float3(vd.x,-vd.y,vd.z),2.)*.15;}
 float Y=max(_WorldSpaceCameraPos.y,.3),t=saturate(Y/(Y-i.w.y));float2 gp=lerp(float2(_WorldSpaceCameraPos.x,0.),i.w.xz,t);gp.y+=_SkS;float pud=smoothstep(.40,.62,nn(gp*float2(.42,.13)+9.)*.8+.06),fr=pow(1.-saturate(-vd.y),2.5);
 float a=(.16+.62*pud)*(.30+.70*fr)*exp(i.w.y*.55)*(.86+.28*nn(gp*float2(17.,5.)+_SkT*2.))*(1.-i.w.w)*_SkIslak*(1.-_SkTun);return float4(skTon(k),saturate(a));}
ENDHLSL}}}
