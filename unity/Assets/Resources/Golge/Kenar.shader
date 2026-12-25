// Çoklu örnekleme olmadan kenar yumuşatma (FXAA): sahne, kendi çözünürlüğünde, ekrana büyütülmeden önce işlenir.
// Basamaklı kenarın iki ucu aranır ve renk kenara olan uzaklığa göre karıştırılır. Yazılar dokudan zaten yumuşak geldiği için korunur.
Shader "SK/Kenar"{
Properties{_MainTex("",2D)="black"{} [NoScaleOffset]_Kok("Araç içi",2D)="black"{}}
SubShader{ZTest Always ZWrite Off Cull Off
Pass{CGPROGRAM
#pragma target 3.0
#pragma vertex vert_img
#pragma fragment f
#pragma multi_compile_local_fragment _ _KOKPIT
#include "UnityCG.cginc"
sampler2D _MainTex,_Kok;float4 _MainTex_TexelSize;
// araç içi görüntüsünün rengi saydamlığıyla çarpılmış gelir
float3 al(float2 u){float3 c=tex2Dlod(_MainTex,float4(u,0.,0.)).rgb;
#ifdef _KOKPIT
 float4 k=tex2Dlod(_Kok,float4(u,0.,0.));c=c*(1.-k.a)+k.rgb;
#endif
 return c;}
float par(float3 c){return dot(c,float3(.299,.587,.114));}
float pa(float2 u){return par(al(u));}
half4 f(v2f_img v):SV_Target{float2 e=_MainTex_TexelSize.xy,u=v.uv;float3 c=al(u);
 float m=par(c),n=pa(u+float2(0.,-e.y)),s=pa(u+float2(0.,e.y)),b=pa(u+float2(-e.x,0.)),d=pa(u+float2(e.x,0.));
 float az=min(m,min(min(n,s),min(b,d))),cok=max(m,max(max(n,s),max(b,d))),fark=cok-az;
 if(fark<=max(.04,cok*.125))return half4(c,1.);
 float p=pa(u-e),q=pa(u+float2(e.x,-e.y)),r=pa(u+float2(-e.x,e.y)),t=pa(u+e);
 // kenarın yönü ve hangi yanda olduğu
 bool yatay=abs(p+r-2.*b)+2.*abs(n+s-2.*m)+abs(q+t-2.*d)>=abs(p+q-2.*n)+2.*abs(b+d-2.*m)+abs(r+t-2.*s);
 float a1=yatay?n:b,a2=yatay?s:d,g1=abs(a1-m),g2=abs(a2-m),yon=(yatay?e.y:e.x)*(g1>=g2?-1.:1.),orta=.5*((g1>=g2?a1:a2)+m),esik=.25*max(g1,g2);
 float2 dik=yatay?float2(0.,yon):float2(yon,0.),k=yatay?float2(e.x,0.):float2(0.,e.y),A=u+dik*.5,B=A;
 // kenar iki yana doğru, bitene kadar izlenir
 float la=0.,lb=0.,ha=0.,hb=0.,w=1.;bool ta=false,tb=false;
 [loop]for(int i=0;i<8;i++){
  if(!ta){A-=k*w;ha+=w;la=pa(A)-orta;ta=abs(la)>=esik;}
  if(!tb){B+=k*w;hb+=w;lb=pa(B)-orta;tb=abs(lb)>=esik;}
  if(ta&&tb)break;w=i<2?1.:i<4?2.:4.;}
 float son=ha<hb?la:lb,kay=(son<0.)!=(m-orta<0.)?.5-min(ha,hb)/(ha+hb):0.;
 float ince=smoothstep(0.,1.,saturate(abs((2.*(n+s+b+d)+p+q+r+t)/12.-m)/fark));kay=max(kay,ince*ince*.75);
 // geçişi zaten yumuşak olan kenar (yazı, doku) olduğu gibi kalır
 kay*=smoothstep(.6,.9,max(g1,g2)/max(fark,abs(pa(u+dik*2.)-m)));
 return half4(al(u+dik*kay),1.);}
ENDCG}}}
