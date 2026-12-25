// Mağaza ve garaj önizlemeleri: stüdyo ışığında ürün çekimi. Malzeme normal.w içinde:
// 0 lastik/plastik 1 cilalı metal 2 döküm 3 parlak boya 4 karbon 5 elmas 6 ışıklı 7 altın 8 kumaş/deri 9 zemin 10 kâğıt
Shader "SK/Urun"{
Properties{_Kart("Kart rengi",Color)=(.11,.14,.17,1) _Golge("Zemin gölgesi (x,z,genişlik,derinlik)",Vector)=(0,0,1,1) _Olcek("Ürün boyu",Float)=1}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass{Cull Back
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Kart,_Golge;float _Olcek;
CBUFFER_END
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float4 n:TEXCOORD1;float3 c:TEXCOORD2;float3 o:TEXCOORD3;};
v2f vert(a v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;o.pos=TransformWorldToHClip(w);o.w=w;o.o=v.vertex.xyz/_Olcek;o.n=float4(mul((float3x3)unity_ObjectToWorld,v.normal.xyz),v.normal.w*127.);o.c=v.color.rgb;return o;}
float kutuI(float2 p,float2 o,float2 b,float y){float2 d=abs(p-o)-b;return smoothstep(y,-y,max(d.x,d.y));}
// stüdyo: sol üstte büyük, sağda ince, tepede geniş ışık; koyu oda ve hafif aydınlık zemin
float3 oda(float3 r,float yum){float az=atan2(r.x,-r.z),el=asin(clamp(r.y,-1.,1.));float y=.05+yum*.55;float3 k=lerp(float3(.035,.042,.052),float3(.12,.14,.17),smoothstep(-.2,1.2,el));
 k+=float3(1.,.97,.92)*3.4*kutuI(float2(az,el),float2(-.85,.62),float2(.42,.34),y)*(1.-yum*.45);k+=float3(.80,.90,1.)*2.2*kutuI(float2(az,el),float2(1.25,.38),float2(.13,.62),y)*(1.-yum*.4);
 k+=float3(1.,1.,1.)*1.3*smoothstep(1.15-y,1.25+y,el);k+=float3(.9,.95,1.)*1.2*kutuI(float2(abs(az),el),float2(2.75,.35),float2(.5,.12),y);
 return lerp(k,float3(.10,.11,.13)*(1.2+r.y),smoothstep(.03+yum*.3,-.10-yum*.3,r.y));}
float4 frag(v2f i):SV_Target{int k=(int)(i.n.w+.5);float3 n=normalize(i.n.xyz),v=normalize(i.w-_WorldSpaceCameraPos),d=i.c*i.c;
 if(k==9){float2 p=(i.w.xz-_Golge.xy)/_Golge.zw;float q=dot(p,p),g=exp(-q*1.35)*.86+exp(-q*.35)*.10;float2 e=i.w.xz/_Olcek;float is=exp(-dot(e,e)*.55);float3 z=_Kart.rgb+float3(.150,.165,.185)*is;float2 u=abs(i.pos.xy/_ScreenParams.xy-.5)*2.;return float4(lerp(_Kart.rgb,z*(1.-g),smoothstep(1.,.66,max(u.x,u.y))),1.);}
 if(k==6)return float4(skTon(d*2.2),1.);
 float gr=hh(floor(i.o.xy*340.)+floor(i.o.z*290.)),nz=nn(i.o.xz*34.+i.o.y*27.);float yum=.5,met=0.,f0=.04;float3 al=d;
 if(k==0){yum=.72;al*=.80+.3*nz;}
 else if(k==1){yum=.06;met=1.;al=lerp(al,al*(.92+.16*nz),.6);}
 else if(k==2){yum=.55;met=.75;al*=.72+.5*gr*.6+.2*nz;n=normalize(n+(float3(gr,nz,hh(floor(i.o.zy*310.)))-.5)*.22);}
 else if(k==3){yum=.03;f0=.05;}
 else if(k==4){float2 q=abs(n.y)>.6?i.o.xz:abs(n.x)>.6?i.o.zy:i.o.xy;q*=46.;float2 h=floor(q);float t=fmod(abs(h.x+h.y),2.);float2 f=frac(q)-.5;al=lerp(float3(.010,.011,.013),float3(.055,.060,.068),t)*(1.-.5*dot(f,f));yum=.02;f0=.05;n=normalize(n+(t>.5?float3(.06,0.,.02):float3(-.02,.04,-.06)));}
 else if(k==5){float3 r=reflect(v,n),q=refract(v,n,.62);float3 ic=0.;for(int j=0;j<3;j++){float3 e=normalize(float3(hh(float2(j*3.1,floor(dot(n,float3(7.,13.,5.))*3.))),hh(float2(j*5.7,2.)),hh(float2(j,9.)))-.5);q=reflect(q,e);ic+=oda(normalize(q),.06)*(j==0?float3(.55,1.,1.):j==1?float3(.35,.75,1.):float3(.65,.65,1.));}
  float fr=.10+.90*pow(1.-saturate(dot(-v,n)),4.);float3 c=d*(.42+.55*ic)+oda(r,.02)*fr;return float4(skTon(c),1.);}
 else if(k==7){yum=.22;met=.72;al=saturate(al*1.35+float3(.05,.03,0.))*(.92+.16*nz);}
 else if(k==8){yum=.80;al*=.72+.35*gr+.12*nz;}
 else if(k==10){yum=.85;al*=.92+.12*nz;}
 float c0=saturate(dot(-v,n)),fr=pow(1.-c0,5.);float3 L=normalize(float3(-.62,.72,-.62)),L2=normalize(float3(.85,.35,-.25));
 float3 isik=float3(1.,.97,.92)*1.15*saturate(dot(n,L)*.85+.15)+float3(.75,.88,1.)*.42*saturate(dot(n,L2))+lerp(float3(.10,.11,.13),float3(.34,.38,.43),n.y*.5+.5);
 float ao=saturate(.45+i.w.y/_Olcek*2.2);float3 r=reflect(v,n),y=oda(r,yum);
 float3 c=al*isik*(1.-met)*ao+y*lerp(f0+(1.-f0)*fr*(1.-yum),al*1.15,met)*lerp(1.,ao,.5);
 float nh=saturate(dot(n,normalize(L-v)));c+=(1.-met)*pow(nh,lerp(900.,14.,yum))*(yum<.1?1.6:.12*(1.-yum));
 return float4(skTon(c),1.);}
ENDHLSL}}}
