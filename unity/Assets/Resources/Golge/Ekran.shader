// Sahne dokusunu ekrana büyütür; küçültülmüş sahnede hafif keskinleştirme ile ayrıntı geri kazanılır.
Shader "SK/Ekran"{
Properties{_MainTex("",2D)="black"{}}
SubShader{Tags{"Queue"="Transparent"} ZTest Always ZWrite Off Cull Off Blend Off
Pass{CGPROGRAM
#pragma target 3.0
#pragma vertex ver
#pragma fragment f
#include "UnityCG.cginc"
sampler2D _MainTex;float4 _SkRenk,_SkTon;float4 _MainTex_TexelSize;
struct v{float4 p:SV_POSITION;float2 u:TEXCOORD0;float4 a:TEXCOORD1;float4 b:TEXCOORD2;};
v ver(appdata_img i){v o;o.p=UnityObjectToClipPos(i.vertex);o.u=i.texcoord;float2 e=_MainTex_TexelSize.xy*.75;o.a=o.u.xyxy+float4(e.x,0.,-e.x,0.);o.b=o.u.xyxy+float4(0.,e.y,0.,-e.y);return o;}
half4 f(v i):SV_Target{half3 c=tex2D(_MainTex,i.u).rgb,x=tex2D(_MainTex,i.a.xy).rgb,y=tex2D(_MainTex,i.a.zw).rgb,z=tex2D(_MainTex,i.b.xy).rgb,w=tex2D(_MainTex,i.b.zw).rgb;
 half3 k=min(c,min(min(x,y),min(z,w))),b=max(c,max(max(x,y),max(z,w)));c=clamp(c+(c-(x+y+z+w)*.25)*_SkRenk.w,k,b);
 // ayarlardaki parlaklık, kontrast, canlılık ve renk tonu
 c+=c*(1.-c)*_SkRenk.x;c=(c-.42)*_SkRenk.y+.42;c=lerp(dot(c,half3(.3,.59,.11)).xxx,c,_SkRenk.z)*_SkTon.rgb;return half4(saturate(c),1.);}
ENDCG}}}
