// Güneş gölgesi: ek derinlik geçişi olmadan doğrudan gölge haritasından okunur, yumuşatılır ve uzakta söner.
#ifndef SK_GOLGE_I
#define SK_GOLGE_I
float4 _SkGolU;// x: sönme başı, y: sönme sonu, z: bir harita noktasının genişliği, w: yumuşatma var mı
#if defined(SHADOWS_SCREEN)&&defined(UNITY_NO_SCREENSPACE_SHADOWS)
float skGolge(float4 k,float uz){if(uz>=_SkGolU.y)return 1.;float s;
 if(_SkGolU.w>.5&&uz<45.){// dört komşu örnek elle karıştırılır: harita noktasal okunsa da kenar basamaklanmaz
  float e=_SkGolU.z;float2 t=k.xy/e-.5,f=frac(t),c=(t-f+.5)*e;
  s=lerp(lerp(UNITY_SAMPLE_SHADOW(_ShadowMapTexture,float3(c,k.z)),UNITY_SAMPLE_SHADOW(_ShadowMapTexture,float3(c.x+e,c.y,k.z)),f.x),lerp(UNITY_SAMPLE_SHADOW(_ShadowMapTexture,float3(c.x,c.y+e,k.z)),UNITY_SAMPLE_SHADOW(_ShadowMapTexture,float3(c+e,k.z)),f.x),f.y);}
 else s=UNITY_SAMPLE_SHADOW(_ShadowMapTexture,k.xyz);
 return lerp(s,1.,smoothstep(_SkGolU.x,_SkGolU.y,uz));}
#define SK_GOLGE(i,uz) skGolge(i._ShadowCoord,uz)
#else
#define SK_GOLGE(i,uz) SHADOW_ATTENUATION(i)
#endif
#endif
