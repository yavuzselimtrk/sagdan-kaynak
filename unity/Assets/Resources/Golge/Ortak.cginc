// Yolun gerçek virajı ve eğimi köşe gölgelendiricide uygulanır; gökyüzü yansıması hesapla bulunur.
#ifndef SK_ORTAK
#define SK_ORTAK
#include "UnityCG.cginc"
float4 _SkN[31];float4 _SkZ[31];float _SisK;
float _SkBas,_SkS,_SkT,_SkIslak,_SkKar,_SkGun,_SkPencere,_SkGece,_SkIslakIz,_SkHemiG,_SkGunesG,_SkYildiz;
float4 _SkSisR,_SkSis,_SkGok,_SkYer,_SkGunesR,_SkGunesY,_SkA,_SkB,_SkC;
// w: yol boyunca düz uzay (z ileri, x yanal). Sonuç: gerçek yol eğrisi üzerindeki yer
float3 skBuk(float3 w){
 float hd=w.z-_SkBas,bd=max(0.,hd),bq=min(bd,899.)/30.;int bi=(int)bq;float t=bq-float(bi),t2=t*t,t3=t2*t;
 float4 a=_SkN[bi],b=_SkN[bi+1],c=_SkZ[bi],d=_SkZ[bi+1];
 float h0=2.*t3-3.*t2+1.,h1=(t3-2.*t2+t)*30.,h2=3.*t2-2.*t3,h3=(t3-t2)*30.;
 float2 yn=normalize(float2(lerp(a.y,b.y,t),lerp(c.y,d.y,t))+1e-5);float px=h0*a.x+h1*a.y+h2*b.x+h3*b.y,pz=h0*c.x+h1*c.y+h2*d.x+h3*d.y,tasma=max(0.,bd-899.);
 float y=w.y+h0*a.z+h1*a.w+h2*b.z+h3*b.w+tasma*b.w;
 return float3(px+w.x*yn.y+tasma*yn.x,y,_SkBas+min(hd,0.)+pz-w.x*yn.x+tasma*yn.y);}
float skSisK(float3 w){float d=-mul(UNITY_MATRIX_V,float4(w,1.)).z;d*=_SisK>0.?_SisK:1.;return smoothstep(_SkSis.x,_SkSis.y,d);}
float hh(float2 p){p=frac(p*float2(.1031,.1030));p+=dot(p,p.yx+33.33);return frac((p.x+p.y)*p.x*37.);}
float nn(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hh(i),hh(i+float2(1,0)),f.x),lerp(hh(i+float2(0,1)),hh(i+float2(1,1)),f.x),f.y);}
float3 skGokR(float3 p){float y=max(p.y,0.);float3 k=lerp(_SkB.rgb,_SkA.rgb,smoothstep(0.,.5,y));float s=max(dot(p,_SkGunesY.xyz),0.);k+=_SkC.rgb*pow(s,24.)*.35;return k;}
float3 skYansi(float3 r){float3 k=skGokR(r);k*=lerp(1.,.38,smoothstep(.02,-.12,r.y));float ev=.07+.07*hh(floor(atan2(r.x,r.z)*14.)+float2(3.,7.));if(r.y>0.&&r.y<ev)k*=.6;return k;}
#endif
