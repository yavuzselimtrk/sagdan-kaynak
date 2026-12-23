// Son görüntü: parlak yerlerde yumuşak hâle, hafif kenar karartma ve renk ayarı (yüksek grafikte)
Shader "SK/Son"{
Properties{_MainTex("",2D)=""{}}
SubShader{ZTest Always ZWrite Off Cull Off
CGINCLUDE
#pragma target 3.0
#include "UnityCG.cginc"
sampler2D _MainTex,_Hale;float4 _MainTex_TexelSize;float2 _Yon;
struct v{float4 p:SV_POSITION;float2 u:TEXCOORD0;};v ver(appdata_img i){v o;o.p=UnityObjectToClipPos(i.vertex);o.u=i.texcoord;return o;}
ENDCG
Pass{CGPROGRAM
#pragma vertex ver
#pragma fragment f
float4 f(v i):SV_Target{float2 e=_MainTex_TexelSize.xy;float3 c=0;for(int k=0;k<4;k++){float3 t=tex2D(_MainTex,i.u+e*float2(k&1?1.:-1.,k&2?1.:-1.)).rgb;float l=max(t.r,max(t.g,t.b));c+=t*smoothstep(.80,1.,l)*l;}return float4(c*.25,1.);}
ENDCG}
Pass{CGPROGRAM
#pragma vertex ver
#pragma fragment f
float4 f(v i):SV_Target{float2 e=_MainTex_TexelSize.xy*_Yon;float3 c=tex2D(_MainTex,i.u).rgb*.227;c+=(tex2D(_MainTex,i.u+e*1.385).rgb+tex2D(_MainTex,i.u-e*1.385).rgb)*.316;c+=(tex2D(_MainTex,i.u+e*3.231).rgb+tex2D(_MainTex,i.u-e*3.231).rgb)*.070;return float4(c,1.);}
ENDCG}
Pass{CGPROGRAM
#pragma vertex ver
#pragma fragment f
float4 f(v i):SV_Target{float3 c=tex2D(_MainTex,i.u).rgb,h=tex2D(_Hale,i.u).rgb;c=1.-(1.-c)*(1.-h*.42);float2 q=i.u-.5;c*=1.-dot(q,q)*.34;float l=dot(c,float3(.3,.59,.11));c=lerp(l,c,1.07);return float4(c,1.);}
ENDCG}
}}
