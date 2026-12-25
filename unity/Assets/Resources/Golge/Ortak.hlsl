// Yolun gerçek virajı ve eğimi köşe gölgelendiricide uygulanır; gökyüzü yansıması hesapla bulunur.
#ifndef SK_ORTAK
#define SK_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
// Uzaklık çarpanı yalnız _SisK özelliği olan malzemede vardır; gölgelendirici kendi SK_SISK değerini önceden tanımlar
#ifndef SK_SISK
#define SK_SISK 1.
#endif
float4 _SkN[31];float4 _SkZ[31];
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
float skSisK(float3 w){float d=-mul(UNITY_MATRIX_V,float4(w,1.)).z;d=max(d*SK_SISK,0.);float h=1.-exp(-d*_SkSis.z);return max(h,smoothstep(_SkSis.x,_SkSis.y,d));}
// ince çizgi: piksele düşen genişlik (f) çizgiden büyükse çizgi incelmez, solar; uzakta titremez. x: çizgi ortasına uzaklık, y: yarı genişlik
float skCizgi(float x,float y,float f){f=max(f,.008);return saturate((y-x)/f+.5)*min(1.,2.*y/f);}
float hh(float2 p){p=frac(p*float2(.1031,.1030));p+=dot(p,p.yx+33.33);return frac((p.x+p.y)*p.x*37.);}
float nn(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hh(i),hh(i+float2(1,0)),f.x),lerp(hh(i+float2(0,1)),hh(i+float2(1,1)),f.x),f.y);}
// ---- doğrusal ışık: renkler kareyle doğrusala çevrilir, sonuç film eğrisiyle ekrana iner ----
TEXTURE2D_ARRAY(_SkYuzey);SAMPLER(sampler_SkYuzey);TEXTURE2D(_SkBulut);SAMPLER(sampler_SkBulut);
float4 skYuzey(float3 u){return SAMPLE_TEXTURE2D_ARRAY(_SkYuzey,sampler_SkYuzey,u.xy,u.z);}
float4 skYuzeyL(float3 u,float l){return SAMPLE_TEXTURE2D_ARRAY_LOD(_SkYuzey,sampler_SkYuzey,u.xy,u.z,l);}
float4 _SkU,_SkBulutA;float _SkTun,_SkDeniz,_SkYanD;
// _SkHdr: ışık parlaması açıkken 1. Beyazı aşan ışık (far, güneş yansıması, lamba) 1'in üstünde kalır ve yalnız o parlar
float _SkHdr;
float3 skTon(float3 x){x=max(x,0.);float3 f=min(max(x-3.,0.)*.22,2.)*_SkHdr;x=(x*(2.51*x+.03))/(x*(2.43*x+.59)+.14);return sqrt(saturate(x))+f;}
#define SK_GUNES 2.15
#define SK_ORTAM .62
float3 skGunes(){return _SkGunesR.rgb*_SkGunesR.rgb*(_SkGunesG*SK_GUNES);}
// alt yarı: yerden seken güneş ışığı gölgede kalan yüzleri ısıtır
float3 skOrtam(float y){float3 a=_SkYer.rgb*_SkYer.rgb*.8,b=_SkGok.rgb*_SkGok.rgb;b=lerp(dot(b,float3(.3,.59,.11)).xxx,b,.68);/* gölge masmavi kalmasın */return lerp(a,b,y*.5+.5)*(_SkHemiG*SK_ORTAM)+skGunes()*float3(.100,.090,.072)*(saturate(_SkGunesY.y)*(.5-.5*y));}
// ekran renginde gök: ufuk parlak ve puslu, güneş yönü sıcak
float3 skPus(float3 p){float y=saturate(p.y),s=saturate(dot(p,_SkGunesY.xyz)*.5+.5);float3 u=lerp(_SkU.rgb,_SkB.rgb,s*s);float3 k=lerp(u,_SkA.rgb,saturate(1.04-1.04*exp(-y*3.4)));float s2=s*s;s2*=s2;s2*=s2;return k+_SkC.rgb*(s2*.13+s2*s2*s2*.12)*(1.-k);}
float4 skBulut(float3 p,float lod){float e=max(p.y,.001);float2 uv=float2(atan2(p.x,p.z)*.1591549,pow(asin(min(e,1.))*.6366198,.6));float4 t=SAMPLE_TEXTURE2D_LOD(_SkBulut,sampler_SkBulut,uv,lod);
 float l=dot(t.gba,_SkBulutA.xyz);l=1.-exp(-l*1.9);float3 golge=lerp(_SkA.rgb,_SkU.rgb,.55)*.74,isikli=lerp(_SkC.rgb,1.,.3)*lerp(1.,.42,_SkYildiz);float a=t.r*smoothstep(.045,.24,p.y);
 a=lerp(a,saturate(.72+.4*t.r),_SkBulutA.w*smoothstep(-.02,.2,p.y));return float4(lerp(golge,isikli,l*(1.-_SkBulutA.w*.55)),a);}
float3 skGokR(float3 p){return skPus(p);}
// yansıma ortamı (doğrusal): gök ve bulut, ufukta şehir, altta yol; tünelde lamba şeritleri
float3 skYansi(float3 r,float lod){lod=max(lod,_SkYanD);if(lod>=3.9&&_SkTun<.01){// pürüzlü yüzey: yumuşak gök yeter, bulut ve şehir hesaplanmaz
  float3 k=lerp(skPus(r),lerp(_SkA.rgb,_SkU.rgb,.55)*.92,_SkBulutA.w*.55);k*=k*1.3;return k*lerp(1.,.42,smoothstep(.16,-.02,r.y)*.75*(1.-_SkDeniz));}
 float3 k=skPus(r);if(r.y>0.){float4 b=skBulut(r,lod);k=lerp(k,b.rgb,b.a);}k*=k*1.35;
 float az=atan2(r.x,r.z),ev=.05+.10*nn(float2(az*5.+3.,2.))+.05*hh(float2(floor(az*22.),7.));float3 sh=(skOrtam(.1)+skGunes()*.25)*float3(.2,.19,.17);k=lerp(k,sh,smoothstep(ev+.03,ev-.03,r.y)*.85);
 float3 yer=(skOrtam(1.)+skGunes()*.7)*lerp(.085,.05,_SkDeniz);k=lerp(k,yer,smoothstep(.02,-.05,r.y));
 if(_SkTun>.01){float q=abs(r.x)/max(r.y,.02);float3 t=.05+float3(1.6,1.45,1.15)*smoothstep(.12,.0,abs(q-.55))*step(.02,r.y);k=lerp(k,t,_SkTun);}return k;}
// gece yol lambaları: direkler her 40 metrede bir (Cevre.Lambalar, z=15), ışık yolda havuz havuz düşer
float3 skLamba(float3 w,float ny){float g=smoothstep(.3,1.,_SkGece)*(1.-_SkTun);if(g<.01)return float3(0.,0.,0.);float d=(frac((w.z+_SkS-15.)/40.+.5)-.5)*40.,x=w.x+2.;return float3(1.,.74,.42)*(g*(.10+.62*exp(-d*d/150.))*exp(-x*x/300.)*saturate((12.5-w.y)*.12)*(ny*.45+.55));}
// gece yansımada geçip giden yol lambaları (araç, cam ve ıslak yol)
float3 skLambaY(float3 w,float3 r){float g=smoothstep(.3,1.,_SkGece)*(1.-_SkTun);if(g<.01||r.y<.04)return float3(0.,0.,0.);float t=(11.5-w.y)/r.y,x=w.x+r.x*t,z=w.z+_SkS+r.z*t;float dz=(frac((z-15.)/40.+.5)-.5)*40.,dx=min(abs(x+5.),abs(x-8.));return float3(1.,.72,.40)*(g*7.*exp(-dz*dz/(1.5+t*.10))*exp(-dx*dx/(1.2+t*.05))*saturate(1.6-t*.014));}
// yansımada yol kenarındaki yapılar: yolla birlikte akar
float3 skYanY(float3 k,float3 w,float3 r){float ax=abs(r.x)+.002,sg=r.x>0.?1.:-1.,t=(27.-w.x*sg)/ax,h=w.y+r.y*t,u=(w.z+_SkS+r.z*t)/13.,b=floor(u),f=frac(u),rs=hh(float2(b,sg*3.+9.));float H=3.+15.*rs*rs+step(.92,f)*-9.;float ko=smoothstep(H+.7,H-.7,h)*smoothstep(-.4,.2,h)*saturate(2.-t*.012)*(1.-_SkDeniz)*(1.-_SkTun);
 float3 s=(skOrtam(.2)+skGunes()*(sg*_SkGunesY.x<0.?.55:.12))*lerp(float3(.30,.27,.23),float3(.10,.13,.08),step(.72,frac(rs*7.)));float pn=step(.35,frac(f*4.))*step(.4,frac(h/3.));s*=1.-.45*pn;s+=float3(1.,.6,.25)*(pn*step(.62,hh(float2(b*4.+floor(f*4.),floor(h/3.))))*_SkPencere*.7);return lerp(k,s,ko);}
// ---- rüzgâr: _SkRuz = yön x, yön z, güç, alınan yol. Esinti yol boyunca dalga dalga ilerler ----
float4 _SkRuz,_SkRuzP;
float skEsinti(float2 p){float F=_SkRuz.w;return saturate(.42+.30*sin(p.y*.0736311+p.x*.11-F*.9)+.24*sin(p.y*.0282252-p.x*.06-F*.52+1.7)+.12*sin(p.y*.2098447+p.x*.31-F*2.1));}
// h: bitkinin kökünden yükseklik (m), yum: dal yumuşaklığı (ot ve çalı)
float3 skEg(float3 w,float h,float yum){float2 p=float2(w.x,w.z+_SkS),y=_SkRuz.xy;float s=_SkRuz.z,g=skEsinti(p),f=p.x*.23+p.y*.2098447;float b=(h*sqrt(h)*.017+min(h,1.6)*yum)*s,q=b*(.20+1.05*g+.24*sin(_SkT*2.1+f)*(.35+g)),l=b*.20*sin(_SkT*1.43+f*1.3);
 float2 e=y*q+float2(-y.y,y.x)*l;if(yum>.05){float dz=w.z+4.;e.x+=sign(w.x-_SkRuzP.x)*min(h,.8)*.55*_SkRuzP.y*exp(-dz*dz*.012)*saturate(1.6-abs(w.x-_SkRuzP.x)*.12)*(.6+.4*sin(_SkT*17.+f*9.));}
 w.xz+=e;w.y-=dot(e,e)/(h*2.+.8);return w;}
// su birikintisinde yağmur halkaları
float2 skHalka(float2 p){float2 c=floor(p),f=frac(p)-.5;float h=hh(c+.7),t=frac(_SkT*1.15+h*7.);float2 v=f-(float2(hh(c+3.1),hh(c+7.7))-.5)*.5;float l=length(v),r=t*.42;return v/(l+.01)*(sin((l-r)*46.)*smoothstep(.085,0.,abs(l-r))*(1.-t));}
float3 skSisR(float3 d){return lerp(skPus(d),_SkSisR.rgb,_SkTun);}
#endif
