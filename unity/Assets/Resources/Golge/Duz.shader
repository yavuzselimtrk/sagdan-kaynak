// Uzaktaki şehir silueti: hafif hacimli, tabanda pusa karışır, gece ışıklı
Shader "SK/Duz"{
Properties{_Kat("Uzaklık katı",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Background+10"}
Pass{ZWrite On Cull Off
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Kat;
CBUFFER_END
#include "Ortak.hlsl"
struct v2f{float4 pos:SV_POSITION;float3 o:TEXCOORD0;float3 n:TEXCOORD1;float3 g:TEXCOORD2;};
v2f vert(float4 p:POSITION,float3 n:NORMAL){v2f o;o.o=p.xyz;o.n=n;o.g=mul(unity_ObjectToWorld,p).xyz-_WorldSpaceCameraPos;o.pos=TransformObjectToHClip(p.xyz);return o;}
float4 frag(v2f i):SV_Target{float3 p=normalize(i.g);float3 u=skPus(float3(p.x,max(p.y,0.),p.z));float bn=hh(floor(i.o.xx*.045)),kt=step(.42,frac(i.o.y*.30))*step(.35,frac(i.o.x*.21+bn));float3 y=skTon((skOrtam(.2)+skGunes()*(.18+.5*saturate(dot(normalize(i.n),_SkGunesY.xyz))))*(.16+.16*bn)*(1.-.35*kt));
 float pus=lerp(.86,.72,_Kat);pus=lerp(1.,pus,smoothstep(-25.,45.,i.o.y));float3 c=lerp(y,u,pus);c+=float3(1.,.72,.4)*_SkPencere*step(.82,hh(floor(i.o.xy*float2(.21,.30))+bn))*kt*.34*smoothstep(-5.,30.,i.o.y);return float4(c,1.);}
ENDHLSL}}}
