Shader "SK/Yazi"{
Properties{_MainTex("Doku",2D)="white"{} _Renk("Renk",Color)=(1,1,1,1) _Isikli("Işıklı",Float)=0 _Harf("Yazı tipi dokusu",Float)=0}
SubShader{Tags{"Queue"="Transparent-10" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -2,-2
CGPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Ortak.cginc"
sampler2D _MainTex;float4 _Renk;float _Isikli,_Harf;
struct a{float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 l:TEXCOORD1;float3 f:TEXCOORD2;};
v2f vert(a v){v2f o;float3 b=skBuk(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz);o.pos=UnityWorldToClipPos(b);o.uv=v.uv;float3 n=UnityObjectToWorldNormal(v.normal);
 float3 l=lerp(_SkYer.rgb,_SkGok.rgb,n.y*.5+.5)*_SkHemiG+_SkGunesR.rgb*_SkGunesG*max(dot(n,_SkGunesY.xyz),0.);o.l=float4(_Isikli>.5?1.:l,skSisK(b));o.f=skSisR(normalize(b-_WorldSpaceCameraPos));return o;}
float4 frag(v2f i):SV_Target{float4 t=tex2D(_MainTex,i.uv);if(_Harf>.5)t.rgb=1.;t*=_Renk;t.rgb=lerp(t.rgb*i.l.rgb,i.f,i.l.w);return t;}
ENDCG}}}
