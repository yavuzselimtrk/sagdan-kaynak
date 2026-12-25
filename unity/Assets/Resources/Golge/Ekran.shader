// Sahne dokusunu ekrana büyütür; küçültülmüş sahnede hafif keskinleştirme ile ayrıntı geri kazanılır.
Shader "SK/Ekran"{
Properties{_MainTex("",2D)="black"{} [NoScaleOffset]_Kok("Araç içi",2D)="black"{} _Duz("Yalnız araç içi",Float)=0 _Kar("Karışım",Float)=0 _Fx("Kenar yumuşatma",Float)=0}
SubShader{Tags{"Queue"="Transparent"} ZTest Always ZWrite Off Cull Off Blend One [_Kar]
Pass{CGPROGRAM
#pragma target 3.0
#pragma vertex ver
#pragma fragment f
#pragma multi_compile_local_fragment _ _KOKPIT
#include "UnityCG.cginc"
sampler2D _MainTex,_Kok;float4 _SkRenk,_SkTon;float4 _MainTex_TexelSize;float _Duz,_Fx;
struct v{float4 p:SV_POSITION;float2 u:TEXCOORD0;float4 a:TEXCOORD1;float4 b:TEXCOORD2;};
v ver(appdata_img i){v o;o.p=UnityObjectToClipPos(i.vertex);o.u=i.texcoord;float2 e=_MainTex_TexelSize.xy*.75;o.a=o.u.xyxy+float4(e.x,0.,-e.x,0.);o.b=o.u.xyxy+float4(0.,e.y,0.,-e.y);return o;}
// araç içi görüntüsünün rengi saydamlığıyla çarpılmış gelir
half3 al(float2 u){half3 c=tex2Dlod(_MainTex,float4(u,0.,0.)).rgb;
#ifdef _KOKPIT
 half4 k=tex2Dlod(_Kok,float4(u,0.,0.));c=c*(1.-k.a)+k.rgb;
#endif
 return c;}
half par(half3 c){return dot(c,half3(.299,.587,.114));}
half4 f(v i):SV_Target{if(_Duz>.5)return tex2D(_Kok,i.u);/* güvenli görüntüde sahne zaten ekrandadır */
 half3 c=al(i.u),x=al(i.a.xy),y=al(i.a.zw),z=al(i.b.xy),w=al(i.b.zw);
 half3 k=min(c,min(min(x,y),min(z,w))),b=max(c,max(max(x,y),max(z,w)));half3 o=c;c=clamp(c+(c-(x+y+z+w)*.25)*_SkRenk.w,k,b);
 // kenar yumuşatma: parlaklık sınırı bulunur, renk sınır boyunca harmanlanır (FXAA); düz yerler keskin kalır
 if(_Fx>.5){float2 e=_MainTex_TexelSize.xy;half m=par(o),p=par(al(i.u-e*.5)),q=par(al(i.u+float2(e.x,-e.y)*.5)),r=par(al(i.u+float2(-e.x,e.y)*.5)),t=par(al(i.u+e*.5));
  half az=min(m,min(min(p,q),min(r,t))),cok=max(m,max(max(p,q),max(r,t)));
  if(cok-az>max(.035,cok*.11)){float2 d=float2(r+t-p-q,p+r-q-t);d=clamp(d/(min(abs(d.x),abs(d.y))+max((p+q+r+t)*.03125,.0078)),-8.,8.)*e;
   half3 A=.5*(al(i.u-d/6.)+al(i.u+d/6.)),B=A*.5+.25*(al(i.u-d*.5)+al(i.u+d*.5));half l=par(B);c=l<az||l>cok?A:B;}}
 // ayarlardaki parlaklık, kontrast, canlılık ve renk tonu
 c+=c*(1.-c)*_SkRenk.x;c=(c-.42)*_SkRenk.y+.42;c=lerp(dot(c,half3(.3,.59,.11)).xxx,c,_SkRenk.z)*_SkTon.rgb;return half4(saturate(c),1.);}
ENDCG}}}
