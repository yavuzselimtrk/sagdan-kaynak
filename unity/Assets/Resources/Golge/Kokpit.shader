// Araç içi: kendi katmanında, ayrı kamerayla çizilir. Renk alfası = malzeme * 8. Güneş yalnız cam açıklıklarından girer.
Shader "SK/Kokpit"{
Properties{_Boya("Kaporta",Color)=(1,1,1,1) _Olcu("Tavan y, bel y, ön cam üst z, yarım en",Vector)=(1.4,1,.2,.9) _Goz("Gösterge yeri, ışığı",Vector)=(0,1,0,0) _Isik("Gösterge rengi",Color)=(1,.6,.3,1) _Acik("Üstü açık",Float)=0 _AynaVar("Ayna",Float)=0 _Px("Aracın yanal yeri",Float)=0 _Ayna("Ayna görüntüsü",2D)="black"{}}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass{Cull Off
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Boya,_Olcu,_Goz,_Isik;float _Acik,_AynaVar,_Px;
CBUFFER_END
#include "Ortak.hlsl"
TEXTURE2D(_Ayna);SAMPLER(sampler_Ayna);
struct a{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;};
struct v2f{float4 pos:SV_POSITION;float4 c:TEXCOORD0;float3 p:TEXCOORD1;float3 n:TEXCOORD2;float3 g:TEXCOORD3;float2 uv:TEXCOORD4;};
v2f vert(a v){v2f o;float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;o.pos=TransformWorldToHClip(w);o.p=w;o.n=mul((float3x3)unity_ObjectToWorld,v.normal);o.g=w-_WorldSpaceCameraPos;o.c=float4(v.color.rgb,v.color.a*255.);o.uv=v.uv;return o;}
// noktadan güneşe giden ışın ön camdan ya da yan camdan mı çıkıyor
float pencereden(float3 p,float3 L){if(_Acik>.5)return 1.;float t=(_Olcu.x-p.y)/max(L.y,.05);float3 q=p+L*t;float on=smoothstep(-.03,.03,q.z-_Olcu.z);
 float s=L.x<0.?-1.:1.,ty=(_Olcu.w-p.x*s)/max(L.x*s,.001),y=p.y+L.y*ty;float yan=smoothstep(_Olcu.y,_Olcu.y+.03,y)*smoothstep(_Olcu.x-.03,_Olcu.x-.06,y)*step(0.,ty);return saturate(max(on,yan));}
float4 frag(v2f i):SV_Target{
 int k=(int)(i.c.a/8.+.5);float3 vd=normalize(i.g),n=normalize(i.n);if(dot(n,vd)>0.)n=-n;
 if(k==8){if(_AynaVar>.5)return float4(SAMPLE_TEXTURE2D(_Ayna,sampler_Ayna,i.uv).rgb*.93,1.);return float4(skTon(skYansi(reflect(vd,n),2.)),1.);}
 float3 d=(k==7?_Boya.rgb*i.c.rgb:i.c.rgb);d*=d;if(k==5)return float4(skTon(d*(.5+1.6*max(_SkGece,_SkTun))),1.);
 float v0=saturate(dot(-vd,n)),fr=pow(1.-v0,5.);float2 u=float2(i.p.x+i.p.y*.71,i.p.z-i.p.y*.71);
 float yk=0.,yl=5.,spk=.12,sg=14.;
 if(k==0){d*=.86+.28*nn(u*420.);yk=.02+.10*fr;}
 else if(k==1){float g=nn(u*260.);d*=.80+.36*g;yk=.015+.07*fr;yl=6.;spk=.22;sg=16.;}
 else if(k==2){d*=.55+.10*nn(float2(u.x*30.,u.y*900.));yk=.42+.4*fr;yl=3.;spk=1.3;sg=70.;}
 else if(k==3){yk=.05+.85*fr;yl=1.;spk=2.2;sg=300.;}
 else if(k==4){d*=.90+.18*nn(u*300.);spk=0.;}
 else if(k==7){yk=.07+.85*fr;yl=.8;spk=2.;sg=360.;}
 bool dis=k==7;float3 L=_SkGunesY.xyz;float pen=dis?1.:pencereden(i.p,L),nl=saturate(dot(n,L));float3 gun=skGunes()*pen;
 float ao=dis?1.:lerp(.20,1.,smoothstep(_Olcu.y-.62,_Olcu.y+.06,i.p.y))*lerp(1.,.72,smoothstep(_Olcu.x-.35,_Olcu.x,i.p.y));if(_Acik>.5&&!dis)ao=min(1.,ao*1.3);
 float3 gp=i.p-_Goz.xyz;float3 lamba=skLamba(float3(i.p.x+_Px,i.p.y,i.p.z),n.y)*(dis?1.:.55);
 float3 c=d*(skOrtam(n.y*.6+.25)*ao+gun*nl+lamba);if(!dis)c+=d*_Isik.rgb*(_Goz.w*max(_SkGece,_SkTun)*.05/(.02+dot(gp,gp)));
 if(yk>.004)c=lerp(c,skYansi(reflect(vd,n),yl)*(dis?1.:ao*.55),saturate(yk));
 float3 h=normalize(L-vd);c+=gun*spk*pow(saturate(dot(n,h)),sg)*nl;
 return float4(skTon(c),1.);}
ENDHLSL}}}
