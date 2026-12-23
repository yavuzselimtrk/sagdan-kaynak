// Yolun virajı ve tepeleri köşe gölgelendiricide bükülür; gökyüzü yansıması hesapla bulunur.
#ifndef SK_ORTAK
#define SK_ORTAK
#include "UnityCG.cginc"
float4 _SkN[21];
float _SkBas,_SkS,_SkT,_SkIslak,_SkKar,_SkGun,_SkPencere,_SkGece,_SkIslakIz,_SkHemiG,_SkGunesG,_SkYildiz;
float4 _SkSisR,_SkSis,_SkGok,_SkYer,_SkGunesR,_SkGunesY,_SkA,_SkB,_SkC;
float3 skBuk(float3 w){
 float bd=max(0.,w.z-_SkBas),bq=min(bd,599.)/30.;int bi=(int)bq;float t=bq-bi,t2=t*t,t3=t2*t;
 float4 a=_SkN[bi],b=_SkN[bi+1];
 w.xy+=(2.*t3-3.*t2+1.)*a.xz+(t3-2.*t2+t)*30.*a.yw+(3.*t2-2.*t3)*b.xz+(t3-t2)*30.*b.yw;
 return w;}
float skSisK(float3 w){float d=-mul(UNITY_MATRIX_V,float4(w,1.)).z;return smoothstep(_SkSis.x,_SkSis.y,d);}
float hh(float2 p){p=frac(p*float2(.1031,.1030));p+=dot(p,p.yx+33.33);return frac((p.x+p.y)*p.x*37.);}
float nn(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hh(i),hh(i+float2(1,0)),f.x),lerp(hh(i+float2(0,1)),hh(i+float2(1,1)),f.x),f.y);}
float3 skGokR(float3 p){float y=max(p.y,0.);float3 k=lerp(_SkB.rgb,_SkA.rgb,smoothstep(0.,.5,y));float s=max(dot(p,_SkGunesY.xyz),0.);k+=_SkC.rgb*pow(s,24.)*.35;return k;}
float3 skYansi(float3 r){float3 k=skGokR(r);k*=lerp(1.,.38,smoothstep(.02,-.12,r.y));float ev=.07+.07*hh(floor(atan2(r.x,r.z)*14.)+float2(3.,7.));if(r.y>0.&&r.y<ev)k*=.6;return k;}
#endif
