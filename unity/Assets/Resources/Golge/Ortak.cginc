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
// uzaklık pusu: yavaş artan hava perspektifi + sahne sonunda tam örtme
float skSisK(float3 w){float d=-mul(UNITY_MATRIX_V,float4(w,1.)).z;d=max(d*(_SisK>0.?_SisK:1.),0.);float h=1.-exp(-d*_SkSis.z);return max(h,smoothstep(_SkSis.x,_SkSis.y,d));}
float hh(float2 p){p=frac(p*float2(.1031,.1030));p+=dot(p,p.yx+33.33);return frac((p.x+p.y)*p.x*37.);}
float nn(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hh(i),hh(i+float2(1,0)),f.x),lerp(hh(i+float2(0,1)),hh(i+float2(1,1)),f.x),f.y);}
// ---- doğrusal ışık: renkler kareyle doğrusala çevrilir, sonuç film eğrisiyle ekrana iner ----
UNITY_DECLARE_TEX2DARRAY(_SkYuzey);sampler2D _SkBulut;float4 _SkU,_SkBulutA;float _SkTun,_SkDeniz;
float3 skTon(float3 x){x=max(x,0.);x=(x*(2.51*x+.03))/(x*(2.43*x+.59)+.14);return sqrt(saturate(x));}
#define SK_GUNES 2.15
#define SK_ORTAM .62
float3 skGunes(){return _SkGunesR.rgb*_SkGunesR.rgb*(_SkGunesG*SK_GUNES);}
float3 skOrtam(float y){float3 a=_SkYer.rgb*_SkYer.rgb*.8,b=_SkGok.rgb*_SkGok.rgb;return lerp(a,b,y*.5+.5)*(_SkHemiG*SK_ORTAM);}
// ekran renginde gök: ufuk parlak ve puslu, güneş yönü sıcak
float3 skPus(float3 p){float y=saturate(p.y),s=saturate(dot(p,_SkGunesY.xyz)*.5+.5);float3 u=lerp(_SkU.rgb,_SkB.rgb,s*s);float3 k=lerp(u,_SkA.rgb,saturate(1.04-1.04*exp(-y*3.4)));float s2=s*s;s2*=s2;s2*=s2;return k+_SkC.rgb*(s2*.13+s2*s2*s2*.12)*(1.-k);}
float4 skBulut(float3 p,float lod){float e=max(p.y,.001);float2 uv=float2(atan2(p.x,p.z)*.1591549,pow(asin(min(e,1.))*.6366198,.6));float4 t=tex2Dlod(_SkBulut,float4(uv,0.,lod));
 float l=dot(t.gba,_SkBulutA.xyz);l=1.-exp(-l*1.9);float3 golge=lerp(_SkA.rgb,_SkU.rgb,.55)*.74,isikli=lerp(_SkC.rgb,1.,.3)*lerp(1.,.42,_SkYildiz);float a=t.r*smoothstep(.045,.24,p.y);
 a=lerp(a,saturate(.72+.4*t.r),_SkBulutA.w*smoothstep(-.02,.2,p.y));return float4(lerp(golge,isikli,l*(1.-_SkBulutA.w*.55)),a);}
float3 skGokR(float3 p){return skPus(p);}
// yansıma ortamı (doğrusal): gök ve bulut, ufukta şehir, altta yol; tünelde lamba şeritleri
float3 skYansi(float3 r,float lod){float3 k=skPus(r);if(r.y>0.){float4 b=skBulut(r,lod);k=lerp(k,b.rgb,b.a);}k*=k*1.35;
 float az=atan2(r.x,r.z),ev=.05+.10*nn(float2(az*5.+3.,2.))+.05*hh(float2(floor(az*22.),7.));float3 sh=(skOrtam(.1)+skGunes()*.25)*float3(.2,.19,.17);k=lerp(k,sh,smoothstep(ev+.03,ev-.03,r.y)*.85);
 float3 yer=(skOrtam(1.)+skGunes()*.7)*lerp(.085,.05,_SkDeniz);k=lerp(k,yer,smoothstep(.02,-.05,r.y));
 if(_SkTun>.01){float q=abs(r.x)/max(r.y,.02);float3 t=.05+float3(1.6,1.45,1.15)*smoothstep(.12,.0,abs(q-.55))*step(.02,r.y);k=lerp(k,t,_SkTun);}return k;}
// gece yol lambaları: direkler her 40 metrede bir (Cevre.Lambalar, z=15), ışık yolda havuz havuz düşer
float3 skLamba(float3 w,float ny){float g=smoothstep(.3,1.,_SkGece)*(1.-_SkTun);if(g<.01)return float3(0.,0.,0.);float d=(frac((w.z+_SkS-15.)/40.+.5)-.5)*40.,x=w.x+2.;return float3(1.,.74,.42)*(g*(.10+.62*exp(-d*d/150.))*exp(-x*x/300.)*saturate((12.5-w.y)*.12)*(ny*.45+.55));}
float3 skSisR(float3 d){return lerp(skPus(d),_SkSisR.rgb,_SkTun);}
#endif
