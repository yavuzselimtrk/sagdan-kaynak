// Yaprak, dal ve ot kartları. Renk = ton, alfa = pafta karesi*4 + köşe. Normal taç merkezinden dışarı bakar.
Shader "SK/Yaprak"{
Properties{_Cutoff("Kesme",Float)=.42}
SubShader{Tags{"RenderType"="TransparentCutout" "Queue"="AlphaTest"}
CGINCLUDE
#pragma target 3.5
#include "Ortak.cginc"
sampler2D _SkYaprak;float _Cutoff;
struct appdata{float4 vertex:POSITION;float4 normal:NORMAL;float4 color:COLOR;};
float2 kose(float a){int q=(int)(a*255.+.5),c=q&3,h=q>>2;float2 u=float2(c==1||c==2?1.:0.,c>=2?1.:0.);return (float2(h&1,1-(h>>1))+.01+u*.98)*.5;}
// normal.w: kökten yükseklik (8 = 1 m). Dönen e: esintinin o andaki gücü
float3 yer(appdata v,out float2 uv,out float e){uv=kose(v.color.a);float3 w=mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz;int q=(int)(v.color.a*255.+.5),t=q>>2;float h=max(v.normal.w*127.-.5,0.)*.125;float2 p=float2(w.x,w.z+_SkS);e=skEsinti(p)*_SkRuz.z;
 w=skEg(w,h,t==2?.30:t==3?.07:0.);if(t!=2){float a=(t==1?.018:.030)+(t==1?.045:.095)*e,f=p.y*3.1+p.x*3.7+float(q&3)*1.9;w+=float3(sin(_SkT*6.3+f),.7*sin(_SkT*7.9+f*1.31),cos(_SkT*5.7+f*.83))*a*((q&3)>=2?1.:.45);}return skBuk(w);}
ENDCG
Pass{Tags{"LightMode"="ForwardBase"} Cull Off AlphaToMask On
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
#include "AutoLight.cginc"
#include "Golge.cginc"
struct v2f{float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float3 c:TEXCOORD1;float3 n:TEXCOORD2;float3 g:TEXCOORD4;float3 l:TEXCOORD5;SHADOW_COORDS(3)};
v2f vert(appdata v){v2f o;float2 uv;float e;float3 b=yer(v,uv,e);o.uv=float4(uv,skSisK(b),e);o.c=v.color.rgb*v.color.rgb;o.n=normalize(v.normal.xyz);o.g=b-_WorldSpaceCameraPos;o.l=skLamba(mul(unity_ObjectToWorld,float4(v.vertex.xyz,1.)).xyz,o.n.y);v.vertex=mul(unity_WorldToObject,float4(b,1.));o.pos=UnityWorldToClipPos(b);TRANSFER_SHADOW(o);return o;}
float4 frag(v2f i):SV_Target{float4 t=tex2D(_SkYaprak,i.uv.xy);float a=saturate((t.a-_Cutoff)/max(fwidth(t.a),.0001)+.5);clip(a-.1);
 float3 vd=normalize(i.g),n=normalize(i.n+(t.g-.6)*.5);float3 d=t.rgb*t.rgb*i.c*1.15;{float gr=dot(d,float3(.3,.6,.1));d=lerp(float3(gr,gr,gr),d,.82);}d*=.93+.26*i.uv.w;float3 L=_SkGunesY.xyz;float nl=saturate(dot(n,L)*.72+.28),ge=pow(saturate(dot(vd,L)),3.);float3 gun=skGunes()*SK_GOLGE(i,length(i.g));
 if(_SkKar>0.)d=lerp(d,float3(.80,.85,.92),_SkKar*smoothstep(-.1,.45,n.y+(t.g-.5)*.9)*.78);
 float3 c=d*(skOrtam(n.y)*(.55+.45*saturate(n.y+.6))+gun*nl+i.l)+d*float3(1.15,1.2,.55)*gun*(ge*.75+.06);float3 h=normalize(L-vd);c+=gun*.05*pow(saturate(dot(n,h)),14.);
 return float4(lerp(skTon(c),skSisR(vd),i.uv.z),a);}
ENDCG}
Pass{Tags{"LightMode"="ShadowCaster"} Cull Off
CGPROGRAM
#pragma vertex vg
#pragma fragment fg
#pragma multi_compile_shadowcaster
struct vs{V2F_SHADOW_CASTER;float2 uv:TEXCOORD1;};
vs vg(appdata v){vs o;float2 uv;float e;float3 b=yer(v,uv,e);v.vertex=mul(unity_WorldToObject,float4(b,1.));TRANSFER_SHADOW_CASTER(o)o.uv=uv;return o;}
float4 fg(vs i):SV_Target{clip(tex2Dbias(_SkYaprak,float4(i.uv,0.,-1.)).a-.4);SHADOW_CASTER_FRAGMENT(i)}
ENDCG}
}}
