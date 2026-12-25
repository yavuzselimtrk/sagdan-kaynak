Shader "SK/Alev"{
Properties{_Guc("Güç",Float)=1 _Renk("Renk (a: açık)",Color)=(0,0,0,0)}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20"}
Pass{Blend One One ZWrite Off Cull Off
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Renk;float _Guc;
CBUFFER_END
#include "Ortak.hlsl"
struct v2f{float4 pos:SV_POSITION;float2 v:TEXCOORD0;};
v2f vert(float4 p:POSITION,float2 uv:TEXCOORD0){v2f o;o.pos=TransformObjectToHClip(p.xyz);o.v=uv;return o;}
float4 frag(v2f i):SV_Target{float t=fmod(_SkT,100.);float u=i.v.x,x=(i.v.y-.5)*2.;float q=nn(float2(u*3.5-t*13.+2000.,x*2.2+t*1.7+9.))*.6+nn(float2(u*9.-t*24.+3000.,x*4.+9.))*.4;x+=(q-.5)*u*.9;
 float L=.55+.45*nn(float2(t*17.,3.)),w=lerp(.34,.5,smoothstep(0.,.22,u))*(1.-smoothstep(.1,L,u)),b=smoothstep(w,w*.15,abs(x))*(1.-smoothstep(L*.45,L,u))*(.65+.7*q),core=smoothstep(w*.5,0.,abs(x))*(1.-smoothstep(0.,.32,u));
 float3 c=lerp(float3(.16,.36,1.),float3(.62,.3,.95),smoothstep(.12,.4,u));c=lerp(c,float3(1.,.5,.16),smoothstep(.34,.8,u+q*.18));if(_Renk.a>0.)c=lerp(_Renk.rgb*1.25,saturate(_Renk.rgb*.8+.16),smoothstep(.3,0.,u))*(.55+.55*max(c.r,max(c.g,c.b)));c+=(_Renk.a>0.?_Renk.rgb*.35+.18:float3(.9,.95,1.))*core*(.8+.4*(.5+.5*sin(u*46.-t*9.)));return float4(max(c*b*_Guc*2.4,0.),1);}
ENDHLSL}}}
