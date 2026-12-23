// Duman, kıvılcım, yağmur, kar: köşe rengi, uv.x+uv.y ile yumuşak daire
Shader "SK/Parca"{
SubShader{Tags{"Queue"="Transparent+10" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
CGPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Ortak.cginc"
struct a{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR0;};
v2f vert(a v){v2f o;float3 b=skBuk(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz);o.pos=UnityWorldToClipPos(b);o.uv=v.uv;o.c=v.color;return o;}
float4 frag(v2f i):SV_Target{float r=dot(i.uv,i.uv);return float4(i.c.rgb,i.c.a*(1.-smoothstep(.1,1.,r)));}
ENDCG}}}
