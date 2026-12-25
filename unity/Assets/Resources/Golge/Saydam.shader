// Eklemeli ışık (4, 7) ve çarpmalı temas gölgesi (8) tek geçişte: sonuç = kaynak + hedef * alfa
Shader "SK/Saydam"{
Properties{_Guc("Güç",Color)=(1,1,1,1) _Hep("Her zaman",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
Pass{Blend One SrcAlpha ZWrite Off Cull Off Offset -1,-1
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Guc;float _Hep;
CBUFFER_END
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float4 c:COLOR0;};
v2f vert(a v){v2f o;float3 b=skBuk(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz);o.pos=TransformWorldToHClip(b);float k=v.normal.w*127.;float sis=1.-skSisK(b);
 if(k>7.5)o.c=float4(0,0,0,lerp(1.,v.color.r,sis));else o.c=float4(v.color.rgb*_Guc.rgb*sis*(_Hep>.5?1.:k>6.5?_SkIslakIz:_SkGece),1);return o;}
float4 frag(v2f i):SV_Target{return i.c;}
ENDHLSL}}}
