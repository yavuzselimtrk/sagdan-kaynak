Shader "SK/Gokyuzu"{
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background"}
Pass{ZWrite Off Cull Off
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Ortak.hlsl"
struct v2f{float4 pos:SV_POSITION;float3 v:TEXCOORD0;};
v2f vert(float4 p:POSITION){v2f o;o.v=p.xyz;o.pos=TransformObjectToHClip(p.xyz);return o;}
float4 frag(v2f i):SV_Target{float3 p=normalize(i.v);float3 k=skPus(p);float s=max(dot(p,_SkGunesY.xyz),0.),ac=1.-_SkBulutA.w;
 if(p.y>0.){if(_SkYildiz>.5)k+=step(.9975,hh(floor(p.xz/(p.y+.3)*130.)+500.))*.6*smoothstep(.03,.3,p.y)*ac;
  float dk=lerp(2600.,5200.,_SkYildiz);float3 gn=_SkC.rgb*(pow(s,dk)*4.+pow(s,260.)*.38*(1.-_SkYildiz*.6)+pow(s,36.)*.16);k+=gn*ac;
  float4 b=skBulut(p,0.);k=lerp(k,b.rgb+gn*ac*.35,b.a);}
 else{// sahnenin bittiği yerden ufka kadar deniz ya da arazi
  float t=(_WorldSpaceCameraPos.y+lerp(4.,55.,_SkDeniz))/max(-p.y,.0005);float3 y=lerp(float3(.30,.33,.24),float3(.13,.27,.33),_SkDeniz)*lerp(1.,.3,_SkYildiz);y=lerp(y,k,.35);k=lerp(y,k,1.-exp(-t*.0045));}
 float gr=(hh(p.xy*911.+p.z*73.)-.5)/255.;return float4(lerp(lerp(saturate(k),clamp(k,0.,3.),_SkHdr),_SkSisR.rgb,_SkTun)+gr,1);}
ENDHLSL}}}
