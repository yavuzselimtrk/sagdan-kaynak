Shader "SK/Duz"{
Properties{_Renk("Renk",Color)=(1,1,1,1)}
SubShader{Tags{"Queue"="Background+10"}
Pass{ZWrite On Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Renk;float4 vert(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
float4 frag():SV_Target{return _Renk;}
ENDCG}}}
