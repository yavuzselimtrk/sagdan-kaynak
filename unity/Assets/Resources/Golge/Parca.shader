// Duman, buğu, su tozu (uv.w=1: gürültülü, sahne ışığıyla aydınlanan küme) ve kıvılcım (uv.w=0: ışıyan yumuşak nokta)
Shader "SK/Parca"{
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float4 uv:TEXCOORD0;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float4 c:COLOR0;float4 w:TEXCOORD1;float3 g:TEXCOORD2;float3 l:TEXCOORD3;};
v2f vert(a v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz,b=skBuk(w);o.pos=TransformWorldToHClip(b);o.uv=v.uv;o.c=v.color;o.w=float4(w,skSisK(b));o.g=b-_WorldSpaceCameraPos;o.l=skOrtam(.35)*1.25+skGunes()*.42+skLamba(w,.6)*.8;return o;}
float4 frag(v2f i):SV_Target{float r=dot(i.uv.xy,i.uv.xy);if(i.uv.w<.5)return float4(i.c.rgb,i.c.a*(1.-smoothstep(.1,1.,r)));
 float s=i.uv.z*6.2832,c=cos(s),q=sin(s);float2 u=float2(i.uv.x*c-i.uv.y*q,i.uv.x*q+i.uv.y*c);float n=nn(u*1.6+s*7.)*.62+nn(u*3.9-s*5.)*.38;float a=i.c.a*smoothstep(1.,.12,r+(n-.5)*1.15)*(.45+n)*smoothstep(1.,.75,r);
 a*=smoothstep(-.02,.22,i.w.y)*smoothstep(.7,2.6,length(i.g));float3 k=i.c.rgb*i.c.rgb*i.l*(.62+.38*n+.26*i.uv.y);return float4(lerp(skTon(k),skSisR(normalize(i.g)),i.w.w),saturate(a));}
ENDHLSL}}}
