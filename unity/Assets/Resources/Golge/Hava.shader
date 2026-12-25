// Yağmur, kar, uçuşan yaprak, yere vuran damla ve camdaki su. Taneler kameranın çevresindeki kutuda ekran kartında hareket eder.
// Köşe = kutu içi yer (0..1), uv = köşe (-1..1), renk = tanenin rastgele sayıları.
Shader "SK/Hava"{
Properties{_Tur("0 yağmur, 1 kar, 2 yaprak, 3 sıçrama, 4 cam",Float)=0 _Kay("Alınan yol / kutu",Vector)=(0,0,0,0) _Kutu("Kutu",Vector)=(40,16,50,0) _Hiz("Kameraya göre hız",Vector)=(0,-9,0,0) _Yol("Yol sol, sağ",Vector)=(-10,10,0,0) _Cati("Tavan: yarı en, arka, ön, yükseklik",Vector)=(0,0,0,0) _Guc("Güç",Float)=1 [Enum(UnityEngine.Rendering.CompareFunction)]_Der("Derinlik",Float)=4}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest [_Der] Cull Off
HLSLPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Kay,_Kutu,_Hiz,_Yol,_Cati;float _Tur,_Guc;
CBUFFER_END
#include "Ortak.hlsl"
struct a{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
struct v2f{float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float4 c:TEXCOORD1;float4 r:TEXCOORD2;};
float3 don(float3 v,float a,float b){float s=sin(a),c=cos(a);v.xy=float2(v.x*c-v.y*s,v.x*s+v.y*c);s=sin(b);c=cos(b);v.yz=float2(v.y*c-v.z*s,v.y*s+v.z*c);return v;}
v2f vert(a v){v2f o;float3 K=_WorldSpaceCameraPos;float4 r=v.color;o.r=r;o.uv=float4(v.uv,1.,0.);float2 as=float2(_ScreenParams.x/_ScreenParams.y,1.);o.c=float4(1.,1.,1.,0.);o.pos=float4(0.,0.,-2.,1.);
 if(_Tur>3.5){// cama düşen damla: büyür, tutunur, ağırlaşınca süzülür, kurur
  float sr=3.+5.*r.x,z=_SkT/sr+r.y*9.,f=frac(z),id=floor(z);float2 p=float2(hh(float2(id,r.x*91.)),hh(float2(id+3.,r.y*77.)))*2.-1.;float R=lerp(.006,.034,r.z*r.z*r.z)*(.7+.3*smoothstep(0.,.04,f));float kay=max(f-.45,0.);p.y-=kay*kay*2.4*smoothstep(.55,.9,r.z);
  o.uv.z=1.+kay*1.4*smoothstep(.55,.9,r.z);o.pos=float4(p.x+v.uv.x*R/as.x,(p.y+v.uv.y*R*o.uv.z)*(UNITY_MATRIX_P._m11<0.?-1.:1.),UNITY_NEAR_CLIP_VALUE,1.);
  o.c.a=_Guc*smoothstep(0.,.015,f)*smoothstep(1.,.8,f)*step(r.w,_Kutu.x);return o;}
 if(_Tur>2.5){// damlanın yolda ya da araç tavanında açtığı taç
  float z=_SkT*(2.6+r.x)+r.y*9.,f=frac(z),id=fmod(floor(z),97.);float2 s=v.vertex.xz+float2(hh(float2(id,r.x*51.)),hh(float2(r.y*63.,id)));float3 p;float ca=step(r.w,_Cati.w>.1?.10:-1.);
  p.x=K.x+(frac(s.x-K.x/_Kutu.x)-.5)*_Kutu.x;p.z=(frac(s.y+_Kay.z)-.12)*_Kutu.z;p.y=.015;if(ca>.5)p=float3(_Yol.z+(frac(s.x)*2.-1.)*_Cati.x,_Cati.w,lerp(_Cati.y,_Cati.z,frac(s.y)));
  float b=(.022+.075*f)*(.6+.8*r.z)*(ca>.5?.6:1.);float3 S=UNITY_MATRIX_V[0].xyz;float3 g=skBuk(p);float u=length(g-K);o.pos=TransformWorldToHClip(g+S*v.uv.x*b*1.25+float3(0.,(v.uv.y*.5+.38)*b,0.));o.uv.z=f;o.uv.w=3.;
  o.c.rgb=skTon((skOrtam(.8)+skGunes()*.25+skLamba(p,1.))*.95);o.c.a=_Guc*.62*(1.-f*f)*step(_Yol.x-1.2,p.x)*step(p.x,_Yol.y+1.6)*smoothstep(_Kutu.z*.8,_Kutu.z*.35,u);return o;}
 float3 q=frac(v.vertex.xyz+_Kay.xyz-K/_Kutu.xyz*float3(1.,_Tur>1.5?0.:1.,1.)),w=K+(q-float3(.5,.42,.30))*_Kutu.xyz;
 if(_Tur>1.5){// rüzgârın kopardığı yapraklar
  w.y=.06+q.y*_Kutu.y+.35*sin(_SkT*(1.3+r.x)+r.y*6.3);w.x+=.8*sin(_SkT*.9+r.z*6.3);float b=.035+.045*r.x;float3 g=skBuk(w);float u=length(g-K);o.pos=TransformWorldToHClip(g+don(float3(v.uv.x*b,v.uv.y*b*1.7,0.),_SkT*(1.7+3.*r.y)+r.z*6.3,_SkT*(2.3+4.*r.z)));
  float3 d=lerp(lerp(float3(.20,.27,.07),float3(.42,.30,.06),r.z),float3(.26,.12,.04),step(.72,r.w));o.c.rgb=lerp(skTon(d*(skOrtam(.4)*1.2+skGunes()*.6+skLamba(w,.6))),skSisR(normalize(g-K)),skSisK(g));o.c.a=_Guc*smoothstep(1.2,2.6,u)*smoothstep(_Kutu.z*.62,_Kutu.z*.4,u)*smoothstep(0.,.08,q.y)*smoothstep(1.,.85,q.y);o.uv.w=2.;return o;}
 bool k=_Tur>.5;float3 hz=_Hiz.xyz;if(k){float t=_SkT*(.6+.9*r.x)+r.y*6.2832;w+=float3(sin(t)*.42,sin(t*1.7)*.10,cos(t*.8)*.30);}
 float bo=k?.008:.021*(.7+.6*r.x);float3 iz=hz*bo;float4 A=TransformWorldToHClip(skBuk(w)),B=TransformWorldToHClip(skBuk(w-iz));float u=length(w-K);if(A.w<.35||B.w<.35)return o;
 float2 a1=A.xy/A.w*as,b1=B.xy/B.w*as,y=b1-a1;float L=length(y);y=L>1e-5?y/L:float2(0.,1.);float2 s=float2(-y.y,y.x);
 float kal=(k?lerp(.007,.026,r.z*r.z):.0028+.0016*r.z)*UNITY_MATRIX_P._m11/A.w,en=max(abs(kal),(k?1.3:.75)*2./_ScreenParams.y),uc=k?en:0.;float t2=v.uv.y*.5+.5;float4 P=lerp(A,B,t2);
 P.xy+=(s*v.uv.x*en+y*v.uv.y*uc)/as*P.w;o.pos=P;o.uv=float4(v.uv.x,v.uv.y*(L*.5+uc)/en,(L*.5)/en,k?1.:0.);
 float kap=max(saturate(abs(kal)/en),k?0.:.5);float zf=w.z,far=smoothstep(.45,1.,_SkGece+_SkYildiz)*step(1.,zf)*smoothstep(38.,8.,zf)*smoothstep(3.4+zf*.22,1.2+zf*.12,abs(w.x-_Yol.z))*smoothstep(3.6,1.6,w.y);
 float3 l=k?(skOrtam(.7)*1.15+skGunes()*.55+skLamba(w,.7)+far*.8)*.92:skYansi(normalize(w-K+float3(0.,u*.35,0.)),4.)*1.25+skOrtam(.8)*.45+skLamba(w,.6)*.8+far*.7;
 float sis=skSisK(w);o.c.rgb=lerp(skTon(l),skSisR(normalize(w-K)),sis*.6);o.c.a=_Guc*kap*(k?.95*smoothstep(.5,1.5,u):.72*smoothstep(.7,2.6,u))*smoothstep(_Kutu.z*.70,_Kutu.z*.42,u);return o;}
float4 frag(v2f i):SV_Target{float2 u=i.uv.xy;float a=i.c.a;clip(a-.004);
 if(_Tur>3.5){float ac=atan2(u.y,u.x),r=length(u)*(1.+.10*sin(ac*2.+i.r.x*9.)+.06*sin(ac*3.+i.r.y*17.));clip(1.-r);float3 F=-UNITY_MATRIX_V[2].xyz,S=UNITY_MATRIX_V[0].xyz,Y=UNITY_MATRIX_V[1].xyz;float3 d=normalize(F-S*u.x*1.1-Y*u.y*1.1);float3 k=skYansi(d,1.5)*1.05+skLambaY(_WorldSpaceCameraPos,d)*.3;float r2=r*r;k*=lerp(1.,.66,r2*r2*r);{float3 or=skPus(F);k=lerp(k,or*or*1.2,.35);}float2 p=u-float2(-.32,.42);k+=(skGunes()*.35+skOrtam(1.)*.8)*.7*smoothstep(.05,0.,dot(p,p));return float4(skTon(k),a*.82*smoothstep(1.,.70,r));}
 if(i.uv.w>2.5){float f=i.uv.z,r=length(u*float2(1.,1.15)+float2(0.,.35));float t=smoothstep(.20,.02,abs(r-(.35+.45*f)))*smoothstep(-.75,-.35,u.y)*(.45+.55*sin(atan2(u.y+.35,u.x)*9.+i.r.x*20.));float o=smoothstep(.16,.04,abs(u.x))*smoothstep(-.8,-.5,u.y)*smoothstep(.9-f,.3-f,u.y)*step(f,.6);return float4(i.c.rgb,a*saturate(t+o*.8));}
 if(i.uv.w>1.5){float e=abs(u.x)-.80*(1.-u.y*u.y);float d=smoothstep(.03,-.06,e);return float4(i.c.rgb*(1.-.35*smoothstep(.10,.0,abs(u.x))),a*d);}
 float2 q=float2(u.x,max(abs(u.y)-i.uv.z,0.));float r=dot(q,q);return float4(i.c.rgb,a*(i.uv.w>.5?smoothstep(1.,.25,r):(1.-u.x*u.x)*smoothstep(1.,.55,abs(u.y)/max(i.uv.z,.01))));}
ENDHLSL}}}
