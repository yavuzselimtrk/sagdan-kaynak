// Ön cam: hafif yansıma, yağmur damlaları, kar taneleri ve sileceğin süpürdüğü alan. uv metre cinsindendir (x yanal, y cam boyunca).
Shader "SK/OnCam"{
Properties{_T("Süre",Float)=0 _Yag("Yağmur",Float)=0 _Kar("Kar",Float)=0 _Sil("Silecek (x1,x2,boy,faz)",Vector)=(-.27,.1,.5,0) _Hiz("Hız",Float)=0 _Boy("Cam boyu",Float)=.7}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha,One OneMinusSrcAlpha ZWrite Off Cull Off
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Sil;float _T,_Yag,_Kar,_Hiz,_Boy;
CBUFFER_END
#include "Ortak.hlsl"
struct v2f{float4 pos:SV_POSITION;float2 v:TEXCOORD0;float3 g:TEXCOORD1;float3 n:TEXCOORD2;};
v2f vert(float4 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){v2f o;float3 w=mul(unity_ObjectToWorld,p).xyz;o.pos=TransformWorldToHClip(w);o.v=uv;o.g=w-_WorldSpaceCameraPos;o.n=n;return o;}
// silecek geçtikten sonra geçen süre (0 yeni silindi, 1 bir tur dolu)
float sil(float2 v,float x){float2 q=v-float2(x,-.02);float r=length(q),an=atan2(q.y,-q.x)/2.75,p=_Sil.w;if(r>_Sil.z||r<.07||an<0.||an>1.)return 1.;return p<.5?(an<2.*p?p-an*.5:p+an*.5):(an>2.-2.*p?p-1.+an*.5:p-an*.5);}
float4 frag(v2f i):SV_Target{float3 vd=normalize(i.g),n=normalize(i.n);if(dot(n,vd)>0.)n=-n;float fr=pow(1.-saturate(dot(-vd,n)),4.);
 float3 gk=skPus(float3(vd.x,.35,vd.z));float al=.03+.16*fr+.07*smoothstep(_Boy*.80,_Boy,i.v.y);float3 c=gk;
 float serit=smoothstep(_Boy*.86,_Boy*.98,i.v.y);c=lerp(c,gk*float3(.35,.5,.6),serit);al=lerp(al,.45,serit);
 if(_Yag>.5||_Kar>.5){float s=min(sil(i.v,_Sil.x),sil(i.v,_Sil.y));
  [unroll]for(int j=0;j<3;j++){float f=_Kar>.5?46.+j*26.:52.+j*36.;float ak=j==2?_T*(.5+_Hiz*.06):_T*_Hiz*.004;float2 g=i.v*float2(f,f*(j==2?.55:1.))-float2(0.,ak);float2 h=floor(g);float e=hh(h+j*9.+floor(_T*.35+hh(h)*5.)*3.);float2 q=frac(g)-.5-(float2(hh(h+3.),hh(h+7.))-.5)*.5;float r=.10+.22*hh(h+1.);
   float m=step(e,s*(_Kar>.5?.34:.46))*smoothstep(r,r*.55,length(q));if(m>0.){float ust=smoothstep(-.14,.16,q.y);float3 dc=_Kar>.5?gk*.3+.65:lerp(gk*1.15+.06,gk*.35,ust);c=lerp(c,dc,m);al=max(al,m*(_Kar>.5?.85:.30+.42*abs(ust-.4)));}}
  al=max(al,.05*s);}
 return float4(saturate(c)*(1.-_SkTun*.6),al);}
ENDHLSL}}}
