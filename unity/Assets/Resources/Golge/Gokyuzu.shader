Shader "SK/Gokyuzu"{
SubShader{Tags{"Queue"="Background" "RenderType"="Background"}
Pass{ZWrite Off Cull Off
CGPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Ortak.cginc"
struct v2f{float4 pos:SV_POSITION;float3 v:TEXCOORD0;};
v2f vert(float4 p:POSITION){v2f o;o.v=p.xyz;o.pos=UnityObjectToClipPos(p);return o;}
float4 frag(v2f i):SV_Target{float3 p=normalize(i.v);float y=max(p.y,0.);float3 k=skGokR(p);float s=max(dot(p,_SkGunesY.xyz),0.);
 k=lerp(k,lerp(_SkC.rgb,1.,.5),smoothstep(.9985,.999,s));
 if(p.y>.01){float2 u=p.xz/(p.y+.12)*1.3+float2(_SkT*.01,0.);float f=nn(u+40.)*.55+nn(u*2.3+70.)*.3+nn(u*5.+90.)*.15;
 k=lerp(k,lerp(1.,_SkC.rgb,.35)*(1.-_SkYildiz*.82),smoothstep(.52,.68,f)*smoothstep(.03,.2,p.y)*.75);
 if(_SkYildiz>.5&&y>.05)k+=step(.9975,hh(floor(p.xz/(p.y+.3)*130.)+500.))*.7;}
 return float4(k,1);}
ENDCG}}}
