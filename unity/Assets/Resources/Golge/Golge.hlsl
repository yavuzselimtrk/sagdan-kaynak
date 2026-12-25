// Güneş gölgesi: URP'nin gölge haritası doğrudan okunur, yumuşatılır ve uzakta söner. Anahtar kelime (varyant) kullanılmaz: ayar değişince gölgelendirici derlenmez.
#ifndef SK_GOLGE_I
#define SK_GOLGE_I
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
#include "Ortak.hlsl"
SAMPLER_CMP(sk_Linear_Clamp_Compare_sampler);
float4 _SkGolU;// x: sönme başı, y: sönme sonu (0: gölge kapalı), z: yumuşatma (0 tek, 1 dört, 2 dokuz örnek), w: kademe sayısı
float4 _SkGolB;// xy: harita noktasının boyu, z: kademe karesinde bir noktanın kırpma uzayındaki boyu
// Dünya oyuncunun altından aktığı için harita ızgarası da yolla birlikte kaydırılır; yoksa duran gölgelerin kenarı sürekli kıpırdar. e: yol boyunca 1 metrenin haritadaki karşılığı, n: noktanın boyu
float2 skGolKay(float2 e,float2 n){float2 q=fmod(_SkS,512.)*e/n;return (q-round(q))*n;}
float skGolO(float3 k){return SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture,sk_Linear_Clamp_Compare_sampler,k);}
// b: bükülmüş dünya yeri (gerçek çizim yeri), uz: kameraya uzaklık
float skGolge(float3 b,float uz){
 float s=1.;UNITY_BRANCH if(uz<_SkGolU.y){int kd=_SkGolU.w>1.5?(int)ComputeCascadeIndex(b):0;float4x4 gm=_MainLightWorldToShadow[min(kd,3)];float3 k=mul(gm,float4(b,1.)).xyz;k.xy+=skGolKay(gm._m02_m12,_SkGolB.xy);if(kd<4&&k.z>0.&&k.z<1.){float2 e=_SkGolB.xy;
 UNITY_BRANCH if(_SkGolU.z>1.5&&uz<60.){s=0.;UNITY_UNROLL for(int i=0;i<9;i++){int x=i%3-1,y=i/3-1;s+=(2-abs(x))*(2-abs(y))*.0625*skGolO(float3(k.xy+e*float2(x,y),k.z));}}
 else if(_SkGolU.z>.5&&uz<45.)s=.25*(skGolO(float3(k.xy+e*float2(-.5,-.5),k.z))+skGolO(float3(k.xy+e*float2(.5,-.5),k.z))+skGolO(float3(k.xy+e*float2(-.5,.5),k.z))+skGolO(float3(k.xy+e*float2(.5,.5),k.z)));
 else s=skGolO(k);
 s=lerp(s,1.,smoothstep(_SkGolU.x,_SkGolU.y,uz));}}return s;}
// gölge haritasına yazılan köşe: eğim payı uygulanır, ışığın yakın düzleminin önünde kalan düzleme yapışır
float3 _LightDirection;
float4 skGolgeYer(float3 b,float3 n){float4 p=TransformWorldToHClip(ApplyShadowBias(b,n,_LightDirection));p.xy+=skGolKay(UNITY_MATRIX_VP._m02_m12,_SkGolB.zz);
 #if UNITY_REVERSED_Z
 p.z=min(p.z,p.w*UNITY_NEAR_CLIP_VALUE);
 #else
 p.z=max(p.z,p.w*UNITY_NEAR_CLIP_VALUE);
 #endif
 return p;}
#endif
