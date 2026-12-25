using System;using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>
/// Trafik akışı. Takip mesafesi ve hız IDM (akıllı sürücü modeli), şerit seçimi MOBIL kuralıyla bulunur;
/// bağlantı kollarından gelen araçlar hızlanma şeridinde boşluk kollar, ana yoldakiler yer açar ya da yavaşlar,
/// bir bölümü de sinyal verip çıkışlardan ayrılır. Çevredeki yan yollarda ve üst geçitlerde de araç yürür.
/// </summary>
public partial class Oyun{
 readonly List<Arac> sr=new();readonly List<Arac> katilan=new();readonly Arac[] YY=new Arac[12];float yyT;static Mesh sinyalM;
 /* ---------- sinyal lambaları: iki yanda birer ışık, tek örgü; sol için aynalanır ---------- */
 static Mesh SinyalMesh(){if(sinyalM)return sinyalM;var h=new HamMesh{p=new Vector3[8],n=new uint[8],c=new Color32[8],op=new int[0]};Vector3[] v={new(.66f,.60f,-1.02f),new(.98f,.60f,-1.02f),new(.98f,.76f,-1.02f),new(.66f,.76f,-1.02f),new(1.03f,.58f,.80f),new(1.03f,.58f,.94f),new(1.03f,.72f,.94f),new(1.03f,.72f,.80f)};for(int i=0;i<8;i++){h.p[i]=v[i];h.c[i]=new Color32(255,128,16,255);h.n[i]=127u<<8;}h.tr=new[]{0,2,1,0,3,2,0,1,2,0,2,3,4,6,5,4,7,6,4,5,6,4,6,7};sinyalM=h.Kur();return sinyalM;}
 void SinyalKur(Arac t){t.sn=Depo.Nesne("Sinyal",SinyalMesh(),t.t,2);t.sn.enabled=false;}
 void SinyalGor(Arac t){bool y=t.sy!=0&&t.mr.enabled&&t.hit<=0&&!t.dead&&(this.t*1.5f+t.fz)%1<.55f;if(!t.sn){if(!y)return;SinyalKur(t);}if(t.sn.enabled==y)return;t.sn.enabled=y;if(y){float h=Mathf.Clamp(t.v_.r,.9f,2.2f)/1.4f;t.sn.transform.localScale=new Vector3(t.sy*t.w,h,t.L/2);t.sn.localBounds=new Bounds(Vector3.zero,Vector3.one*400);}}
 /* ---------- sürücü ---------- */
 void Surucu(Arac t){float a=t.k switch{"tir"or"kamyon"=>1.1f,"otobus"=>1.3f,"moto"=>3.4f,"perf"or"kupe"or"ambulans"=>2.9f,"minibus"or"taksi"=>2.4f,_=>1.9f};t.am=a*(.85f+R()*.3f);t.T=(t.L>7?1.15f:t.k is"taksi"or"minibus"or"moto"?.5f:.62f)+R()*.5f;t.nz=R();t.fz=R();t.sy=0;t.sin=0;t.yh=0;t.hl=-1;t.bag=null;t.cik=null;t.yk=t.eg=0;}
 /// <summary>IDM ivmesi: v0 istenen hız, gap öndeki araca boşluk, lv onun hızı.</summary>
 static float Idm(Arac t,float v0,float gap,float lv){float v=t.v,s=2.1f+Mathf.Max(0,v*t.T+v*(v-lv)/(2*Mathf.Sqrt(t.am*2.4f))),q=v/Mathf.Max(v0,.5f),z=s/Mathf.Max(gap,.4f);q*=q;q=Mathf.Min(q*q,4);return Mathf.Max(-10.5f,t.am*(1-q-z*z));}
 /// <summary>x çizgisindeki en yakın ön ve arka araç. Boşluklar tampondan tampona.</summary>
 // şerit değiştiren araç hem çıktığı hem gireceği şeritte sayılır
 static float Yanal(Arac o,float x){float a=Mathf.Abs(o.x-x);return o.bag!=null||o.r||o.arz||o.dead||o.hit>0?a:Mathf.Min(a,Mathf.Abs(Yol.LN[o.ln]+o.off-x));}
 void Komsu(Arac t,float x,float pay,out float og,out float ov,out float ag,out float av){og=ag=99;ov=av=0;int i0=t.si;for(int i=i0+1;i<sr.Count;i++){var o=sr[i];float g=o.s-t.s;if(g>100)break;if(g<0||Yanal(o,x)>=Ex(o)+t.w+pay)continue;g-=(o.L+t.L)/2;if(g<og){og=g;ov=o.dead?0:o.v;}break;}
  for(int i=i0-1;i>=0;i--){var o=sr[i];float g=t.s-o.s;if(g>100)break;if(g<0||Yanal(o,x)>=Ex(o)+t.w+pay)continue;g-=(o.L+t.L)/2;if(g<ag){ag=g;av=o.v;}break;}
  if(st==Durum.Oyun&&P.y<1.2f&&Mathf.Abs(P.x-x)<pvw+t.w+pay){float g=P.s-t.s,b=(pvL+t.L)/2;if(g>0){if(g-b<og){og=g-b;ov=P.v;}}else if(-g-b<ag){ag=-g-b;av=P.v;}}}
 // boşluk güvenli mi? sab: 1 sakin, 0 sıkışık
 static bool Sigar(Arac t,float og,float ov,float ag,float av,float sab){return og>1.6f+t.v*.28f*sab+Mathf.Max(0,t.v-ov)*(.7f+.9f*sab)&&ag>1.6f+av*.30f*sab+Mathf.Max(0,av-t.v)*(.7f+1.1f*sab);}
 /// <summary>Şerit değiştirmeye değer mi? Kazanç pozitifse l şeridi daha iyi.</summary>
 bool SeritBak(Arac t,int l,float v0,float a0,float esik,float sab){float x=Yol.LN[l]+t.off;Komsu(t,x,.3f,out var og,out var ov,out var ag,out var av);if(!Sigar(t,og,ov,ag,av,sab))return false;float a1=Idm(t,v0,og,ov);return a1-a0>esik;}
 void Sinyal(Arac t,int l,float bekle){t.hl=l;t.sy=l>t.ln?1:-1;t.sin=bekle;}
 /* ---------- normal bir aracın bir adımı ---------- */
 void Sur(Arac t,float dt,int ilk_,int son_){bool mo=t.k=="moto";float vt=t.vt*HVK[HV];if(t.ps>0){t.ps-=dt;vt=2;}
  if(t.bag!=null&&KolSur(t,dt,vt))return;
  float k_=Mathf.Abs(Yol.KX(t.s))*2*vt*vt/9.8f;if(k_>.08f)vt*=1-Mathf.Min(.28f,(k_-.08f)*.9f);bool J=t.s>jamS&&t.s<jamE;
  if(J)vt=Mathf.Min(vt,mo?18:7+t.ln*1.2f+5*Mathf.Sin(t.s*.021f+this.t*.35f));
  Komsu(t,t.x,mo?.05f:.22f,out var gap,out var lv,out _,out _);float a=Idm(t,vt,gap,lv);
  // şerit değiştirirken geçilen şeritteki araç da gözetilir
  float hx=Yol.LN[t.ln]+t.off;if(Mathf.Abs(hx-t.x)>1){Komsu(t,hx,.2f,out var g2,out var v2,out _,out _);a=Mathf.Min(a,Idm(t,vt,g2,v2));}
  // hızlanma şeridinden gelen: önce yer aç, olmuyorsa arkasına geç (fermuar)
  bool yer=false;if(t.ln==Yol.Son(t.s))foreach(var m in katilan){float d=m.s-t.s;if(d<-3||d>52||m==t)continue;yer=true;if(d>3)a=Mathf.Min(a,Mathf.Max(-2.2f,Idm(t,vt,Mathf.Max(1.5f,d-(m.L+t.L)/2),Mathf.Max(m.v,8))));break;}
  if(t.dk>this.t)a=Mathf.Max(a,0);a=Cl(a,HV==3||HV==1?-7:-10.5f,t.am);
  t.v=Mathf.Max(0,t.v+a*dt);if(t.v<.12f&&a<=0)t.v=0;t.br=a<-1.1f||t.br&&a<-.5f;
  // --- şerit kararı ---
  t.lc-=dt;float seri=1/Mathf.Max(.3f,t.v/12);
  bool zor=t.ln<ilk_||t.ln>son_;int hedef=-1;if(t.cik!=null){float ds=(float)Harita.Uzak(t.cik.s,t.s+Yol.Ds);if(ds<Kol.E1*.6f||ds>900)t.cik=null;else if(ds<420){if(t.ln<son_)hedef=t.ln+1;else if(ds<t.cik.Boy-12&&ds>Kol.E1+6&&Mathf.Abs(t.x-hx)<.9f){Komsu(t,t.cik.xa,.1f,out var g,out var gv,out var ar_,out var av);if(Sigar(t,g,gv,ar_,av,.4f)){t.bag=t.cik;t.cik=null;t.hl=-1;t.sy=1;katilan.Remove(t);return;}}if(ds<t.cik.Boy+70&&t.ln==son_)t.sy=1;}}
  if(t.hl>=0){t.sin-=dt;if(t.sin<=0){int l=t.hl;t.hl=-1;Komsu(t,Yol.LN[l]+t.off,.25f,out var g,out var gv,out var ar_,out var av);if(l>=ilk_&&l<=son_&&Mathf.Abs(l-t.ln)==1&&(zor||!SirenVar(t))&&Sigar(t,g,gv,ar_,av,zor||hedef>=0||t.ask?.25f:.75f)){t.ln=l;t.lc=zor||hedef>=0?.8f:3.5f+R()*6;t.ask=false;}else{t.sy=0;t.lc=.5f;}}}
  else if(zor){int l=t.ln<ilk_?t.ln+1:t.ln-1;if(l>=0&&l<4&&t.sin<=0){t.sy=l>t.ln?1:-1;Komsu(t,Yol.LN[l]+t.off,.2f,out var g,out var gv,out var ar_,out var av);if(Sigar(t,g,gv,ar_,av,.15f)){t.ln=l;t.lc=1;}else{t.v=Mathf.Max(3,t.v-2.2f*dt);if(t.ln<Yol.Ilk(t.s)||t.ln>Yol.Son(t.s)-(mo?1:0)){t.ln=l;t.lc=1;}}}}
  else if(t.lc<=0||t.ask){t.lc=.35f+R()*.4f;int q0=R()<.5f?1:-1;for(int j=0;j<2&&t.hl<0;j++){int l=t.ln+(j==0?q0:-q0);if(l<ilk_||l>son_)continue;bool sola=l<t.ln;
     float esik=.32f+(t.L>7?.5f:0)+(sola&&t.vt<20?.6f:0)-(!sola&&t.vt<22?.28f:0)-(yer&&sola?1.1f:0)-(hedef==l?3:0)+(hedef>=0&&hedef!=l?9:0)-(t.ask?6:0)-(FX(deli)?.4f:0);if(t.L>7&&l<son_-1)esik+=2;
     if(SeritBak(t,l,vt,a,esik,t.ask||hedef==l?.35f:.55f+.45f*t.nz))Sinyal(t,l,t.ask?.15f:t.nz<.12f?.05f:.6f+R()*.7f);}
   if(t.hl<0&&t.ask&&t.lc<.4f)t.ask=false;if(t.k=="minibus"&&!J&&t.ln==son_&&P.v>0&&R()<.006f)t.ps=1.6f;}
  // --- yanal hareket: yumuşak S eğrisi, şerit içinde hafif salınım ---
  if(t.sv>0){t.x+=t.svx*dt;t.rot=-t.svx*.05f;t.yh=t.svx;}else{float dx=Yol.LN[t.ln]+t.off+.11f*Mathf.Sin(t.s*.024f+t.nz*40)-t.x,hy=Cl(dx*.95f,-1,1)*(mo?2.5f:t.L>7?1.15f:1.65f)*Mathf.Min(1,t.v/7);t.yh=Le(t.yh,hy,M1(dt*3.6f));t.x+=t.yh*dt;t.rot=Le(t.rot,-t.yh/Mathf.Max(8,t.v),M1(dt*9));if(t.sy!=0&&t.hl<0&&t.sin<=0&&Mathf.Abs(dx)<.45f&&(t.cik==null||t.ln!=son_))t.sy=0;}
  t.x=Cl(t.x,Yol.Sol(t.s)+t.w,Yol.Sag(t.s)-t.w);t.s+=t.v*dt;}
 /* ---------- bağlantı kolu ---------- */
 Kol KolBul(int tip,float a,float b){double s0=Yol.Ds;Kol e=null;int n=0;foreach(var q in Baglanti.K){if(q.tip!=tip)continue;double d=Harita.Uzak(q.s,s0+P.s);if(d<a||d>b)continue;if(R()*++n<1)e=q;}return e;}
 /// <summary>Aracı bir katılım koluna, oyuncuyla aynı sıralarda burna varacak yere koyar.</summary>
 bool KolDogur(Arac q){var k=KolBul(0,90,470);if(k==null)return false;float d=(float)Harita.Uzak(k.s,Yol.Ds+P.s),u=k.len-Cl(d/Mathf.Max(P.v,18)*14+(R()-.35f)*90,24,k.len-2);int n=0;foreach(var o in act)if(o!=q&&o.bag==k){n++;if(Mathf.Abs(o.u-u)<(o.L+q.L)/2+9)return false;}if(n>4)return false;
  Dress(q,Pick());Sifir(q);q.vt=Spd(q.k,3);q.bag=k;q.u=u;q.v=Mathf.Min(q.vt,13);q.ln=3;q.off=0;KolYer(q);q.pd=q.s-P.s;return true;}
 // önümüzdeki kol boş kalmasın: geride ya da çok uzakta kalan araçlardan birini oraya al
 float kolT;void KolBesle(float dt){if(st!=Durum.Oyun||(kolT-=dt)>0)return;kolT=1.1f+R()*1.3f;Arac e=null;float b=0;foreach(var o in act){if(o.r||o.arz||o.bag!=null||o.hit>0||o.dead||o.dg>0||o.sv>0||o.ps>0)continue;float d=o.s-P.s,q=d<-38?-d:d>395?d-340:0;if(q>b){b=q;e=o;}}if(e==null)return;var k=KolBul(0,110,400);if(k==null)return;int n=0;foreach(var o in act)if(o.bag==k)n++;if(n<3)KolDogur(e);}
 void KolYer(Arac t){var k=t.bag;var p=k.Yer(k.tip==0?t.u:Mathf.Max(0,t.u),out var y);t.s=P.s+(float)Harita.Uzak(k.s+p.z,Yol.Ds+P.s);t.x=p.x;t.yk=p.y;t.rot=-Mathf.Atan2(y.x,y.z);t.eg=Mathf.Atan2(y.y,Mathf.Sqrt(y.x*y.x+y.z*y.z));}
 // kolda sürüş; araç ana yol şeridine geçince false
 bool KolSur(Arac t,float dt,float vt){var k=t.bag;float d=(float)Harita.Uzak(t.s+Yol.Ds,k.s),gap=99,lv=0;bool yolda=k.tip==0?t.u<k.len:t.u>0;
  if(!yolda){// hızlanma ya da yavaşlama şeridi
   float ds=k.tip==0?d:-d;if(k.tip==1&&ds<=0){t.u=.01f;return true;}Komsu(t,t.x,.1f,out gap,out lv,out _,out _);float hx,v0;
   if(k.tip==0){float son=Kol.L1+Kol.LA+22-ds-t.L/2,ac=Cl(ds/(Kol.L1+Kol.LA),0,1);v0=Mathf.Min(vt,Mathf.Lerp(16,27,ac));int l=Yol.Son(t.s);float x=Yol.LN[l];Komsu(t,x,.2f,out var g,out var gv,out var ag,out var av);t.sy=-1;
     if(ds>Kol.L1*.6f&&Sigar(t,g,gv,ag,av,Mathf.Lerp(.7f,.12f,ac))){t.bag=null;t.u=0;t.yk=t.eg=0;t.ln=l;t.hl=-1;t.sin=0;t.lc=4+R()*5;t.vt=Mathf.Max(t.vt,18);katilan.Remove(t);return false;}
     // boşluğa göre hız: öndekinin arkasına ya da arkadakinin önüne
     if(g<12&&gv>4)v0=Mathf.Min(v0,Mathf.Max(6,gv-1.5f));else if(ag<14&&av<t.v+4)v0+=2;hx=k.X(ds);if(ds>Kol.L1*.5f&&son<gap){gap=Mathf.Max(.4f,son);lv=0;}}
   else{hx=k.X(ds);v0=Mathf.Min(vt,Mathf.Lerp(14,24,Cl((ds-20)/110,0,1)));}
   float a=Cl(Idm(t,v0,gap,lv),-8,t.am);t.v=Mathf.Max(0,t.v+a*dt);t.br=a<-1.1f;float once=t.x;
   if(k.tip==0?ds<Kol.L1:ds<Kol.E1)t.x=Le(t.x,hx,M1(dt*4));else{t.yh=Le(t.yh,Cl((hx-t.x)*.95f,-1,1)*1.7f*Mathf.Min(1,t.v/7),M1(dt*3.6f));t.x+=t.yh*dt;}
   t.rot=Le(t.rot,-Cl((t.x-once)/Mathf.Max(.05f,t.v*dt),-.3f,.3f),M1(dt*7));t.yk=Le(t.yk,0,M1(dt*5));t.eg=Le(t.eg,0,M1(dt*5));t.s+=t.v*dt;return true;}
  // dışarıdaki kol: dönüşte yavaşlar, aynı koldaki aracı izler
  foreach(var o in act)if(o!=t&&o.bag==k){float u=o.u;if(k.tip==0&&o.u>=k.len)u=k.len+(float)Harita.Uzak(o.s+Yol.Ds,k.s);float g=u-t.u-(o.L+t.L)/2;if(u>t.u&&g<gap){gap=Mathf.Max(.3f,g);lv=o.v;}}
  float kal=k.tip==0?k.len-t.u:t.u;k.Yer(t.u,out var y0);k.Yer(Mathf.Min(k.len,t.u+12),out var y1);float don=Vector3.Angle(y0,y1)*Mathf.Deg2Rad/12,vk=Mathf.Min(vt,k.tip==0?Mathf.Lerp(17,12,kal/170):14);if(don>.004f)vk=Mathf.Min(vk,Mathf.Max(4.5f,Mathf.Sqrt(2.6f/don)));
  float iv=Cl(Idm(t,vk,gap,lv),-7,t.am);t.v=Mathf.Max(0,t.v+iv*dt);t.br=iv<-1.1f;t.u+=t.v*dt;if(k.tip==0&&t.u>=k.len){t.u=k.len;KolYer(t);t.yh=0;return true;}if(k.tip==1&&t.u>=k.len-1){t.s=P.s-900;return true;}if(k.tip==0&&kal<70)t.sy=-1;else if(k.tip==1&&t.u>25)t.sy=0;KolYer(t);return true;}
 /* ---------- yan yollarda ve üst geçitlerde çevre trafiği ---------- */
 void YanKur(){for(int i=0;i<YY.Length;i++){string k=Pick();if(k=="moto"||k=="tir")k="hatch";YY[i]=new Arac(kok,"Yan yol");Dress(YY[i],k);YY[i].i=i;}}
 void YanDogur(Arac o,bool ilk){o.hat=null;for(int d=0;d<5;d++){int c=Harita.Parca(Yol.Ds+P.s+(ilk?20:190)+R()*(ilk?400:260));var l=Baglanti.HatC(c);if(l==null)continue;var h=Baglanti.H[l[(int)(R()*l.Count)]];h.Hazirla();
   // yolun bu parçaya en yakın noktası
   int e=0;float b=1e9f;for(int i=0;i<h.p.Length;i++){float q=Mathf.Abs((float)Harita.Uzak(h.s+h.p[i].z,c*40.0+20));if(q<b){b=q;e=i;}}float u=Cl(e*h.ad+(R()-.5f)*30,4,h.len-4);int yon=h.tek||R()<.5f?1:-1;bool dolu=false;foreach(var q in YY)if(q!=o&&q.hat==h&&q.ro==yon&&Mathf.Abs(q.u-u)<16){dolu=true;break;}if(dolu)continue;
   o.hat=h;o.u=u;o.ro=yon;o.vt=(h.k switch{0=>23,1=>20,2=>15,3=>13,_=>11})*(.85f+R()*.3f);o.v=o.vt;return;}}
 void YanTrafik(float dt){int n=seyrek?6:YY.Length;for(int i=0;i<YY.Length;i++){var o=YY[i];if(i>=n){o.Gor(false);continue;}if(o.hat==null){o.Gor(false);if((yyT-=dt)<0){yyT=.15f;YanDogur(o,false);}continue;}var h=o.hat;
   float kal=o.ro>0?h.len-o.u:o.u,gap=99,lv=0;foreach(var q in YY)if(q!=o&&q.hat==h&&q.ro==o.ro){float g=(q.u-o.u)*o.ro;if(g>0&&g-(q.L+o.L)/2<gap){gap=Mathf.Max(.4f,g-(q.L+o.L)/2);lv=q.v;}}var uc=h.p[o.ro>0?h.p.Length-1:0];
   // yola yakın biten sokakta araç sırada bekler; uzakta biten yolda sürüp gözden çıkar
   if(Mathf.Abs(uc.x)<70&&kal-3<gap){gap=Mathf.Max(.4f,kal-3);lv=0;}float a=Cl(Idm(o,o.vt,gap,lv),-6,o.am);o.v=Mathf.Max(0,o.v+a*dt);o.br=a<-1.1f||o.v<.3f;o.u+=o.v*o.ro*dt;
   var p=Baglanti.Cizgi(h.p,h.ad,o.u,out var y);y*=o.ro;float l=Mathf.Sqrt(y.x*y.x+y.z*y.z)+1e-4f,yan=h.tek?(h.w>9?(i%2==0?1.8f:-1.8f):0):h.w*.25f;p.x+=y.z/l*yan;float z=(float)Harita.Uzak(h.s+p.z,Yol.Ds+P.s)-y.x/l*yan;
   if(z<-110||z>500||o.u<=0||o.u>=h.len){o.hat=null;o.Gor(false);continue;}bool g_=Gorunur(z);o.Gor(g_);if(!g_)continue;o.s=P.s+z;o.x=p.x;o.t.localPosition=new Vector3(p.x,p.y,z);o.t.localRotation=Depo.Y(-Mathf.Atan2(y.x,y.z))*Depo.X(Mathf.Atan2(y.y,l));o.bk.enabled=o.br||tmN;o.Uzaklik(Mathf.Max(z,Mathf.Abs(p.x)),golge&&p.x<40&&p.x>-20);o.Don(o.v,dt);}}
 /* ---------- karşı yön: kendi şeridinde takip ---------- */
 void KarsiSur(float dt){for(int i=0;i<OP.Length;i++){var o=OP[i];float gap=99,lv=0;foreach(var q in OP)if(q!=o&&q.ln==o.ln){float g=o.s-q.s;if(g>0&&g<90){g-=(o.L+q.L)/2;if(g<gap){gap=Mathf.Max(.4f,g);lv=-q.v;}}}float v=-o.v;o.v=v;v=Mathf.Max(3,v+Cl(Idm(o,o.vt,gap,lv),-5,o.am)*dt);o.v=-v;o.s+=o.v*dt;
   float k=o.s-P.s;if(k<-115||k>530){o.s=k<0?P.s+430+R()*60:P.s+R()*400;o.ln=(int)(R()*4);k=o.s-P.s;foreach(var q in OP)if(q!=o&&q.ln==o.ln&&Mathf.Abs(q.s-o.s)<(q.L+o.L)/2+8){o.s=P.s+440+i*7;o.ln=i%4;k=o.s-P.s;break;}}bool g_=Gorunur(k)&&KarsiX(o)&&!(seyrek&&i%2>0);o.Gor(g_);if(g_){o.t.localPosition=new Vector3(o.x,0,k);o.Uzaklik(k,false);o.Don(o.v,dt);}}}
}
}
