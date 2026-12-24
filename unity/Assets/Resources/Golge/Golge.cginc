// Güneş gölgesi: ek derinlik geçişi olmadan doğrudan gölge haritasından okunur, yumuşatılır ve uzakta söner.
#ifndef SK_GOLGE_I
#define SK_GOLGE_I
float4 _SkGolU;// x: sönme başı, y: sönme sonu, z: örnek genişliği (harita oranı), w: yumuşatma var mı
#if defined(SHADOWS_SCREEN)&&defined(UNITY_NO_SCREENSPACE_SHADOWS)
float skGolge(float4 k,float uz){if(uz>=_SkGolU.y)return 1.;float s;
 if(_SkGolU.w>.5&&uz<45.){float e=_SkGolU.z;s=UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz+float3(-.4*e,-e,0.))+UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz+float3(e,-.4*e,0.))+UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz+float3(.4*e,e,0.))+UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz+float3(-e,.4*e,0.));s*=.25;}
 else s=UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz);
 return lerp(s,1.,smoothstep(_SkGolU.x,_SkGolU.y,uz));}
#define SK_GOLGE(i,uz) skGolge(i._ShadowCoord,uz)
#else
#define SK_GOLGE(i,uz) SHADOW_ATTENUATION(i)
#endif
#endif
