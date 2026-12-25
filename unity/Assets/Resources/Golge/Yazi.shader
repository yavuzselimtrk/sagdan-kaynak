Shader "SK/Yazi"{
Properties{_MainTex("Doku",2D)="white"{} _Renk("Renk",Color)=(1,1,1,1) _Isikli("Işıklı",Float)=0 _Harf("Yazı tipi dokusu",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -2,-2
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Renk;float _Isikli,_Harf;
CBUFFER_END
#include "Ortak.hlsl"
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
struct a{float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 l:TEXCOORD1;float3 f:TEXCOORD2;};
v2f vert(a v){v2f o;float3 b=skBuk(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz);o.pos=TransformWorldToHClip(b);o.uv=v.uv;float3 n=TransformObjectToWorldNormal(v.normal);
 float3 l=lerp(_SkYer.rgb,_SkGok.rgb,n.y*.5+.5)*_SkHemiG+_SkGunesR.rgb*_SkGunesG*max(dot(n,_SkGunesY.xyz),0.);o.l=float4(_Isikli>.5?1.:l,skSisK(b));o.f=skSisR(normalize(b-_WorldSpaceCameraPos));return o;}
float4 frag(v2f i):SV_Target{float4 t=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);if(_Harf>.5)t.rgb=1.;t*=_Renk;t.rgb=lerp(t.rgb*i.l.rgb,i.f,i.l.w);return t;}
ENDHLSL}}}
