using System;using UnityEngine;
namespace SK{
/// <summary>
/// Ekibin sürücüsü. Saniyede yaklaşık on kez önündeki 4 saniyeyi canlandırır: yolun enini tarayan hizaların her birinde
/// trafiğin nerede olacağına bakar, en az fren isteyen ve hedefine en yakın olanı seçer. Emniyet şeridini de kullanır,
/// arkadan gelenin önüne kırmaz, geçecek yer yoksa çarpmak yerine frenler.
/// </summary>
public partial class Oyun{
 // o: 1 trafikteki araç ya da engel, 2 başka ekip, 3 oyuncu
 struct Engel{public float d,x,v,l,w;public int o;}
 readonly Engel[] eng=new Engel[64];int engN;const float UFUK=4.2f,YANHIZ=5.4f,FREN=11.5f;
 void EngelEkle(float d,float x,float v,float l,float w,int o){if(engN<eng.Length)eng[engN++]=new Engel{d=d,x=x,v=v,l=l,w=w,o=o};}
 void EngelTopla(Arac t){engN=0;float v=t.v,on=Mathf.Min(150,30+v*3.4f);foreach(var o in act){if(o==t)continue;float d=o.s-t.s;if(d>on||d<-16-Mathf.Max(0,o.v-v)*UFUK)continue;bool ez=o.dead||o.hit>0;var e=ez?Ext(o):new Vector2(o.w,o.L/2);float x=o.x,w=e.x;
   // şerit değiştiren araç iki şeridi de tutar
   if(!o.r&&!o.arz&&!ez&&o.bag==null){float h=Yol.LN[o.hl>=0&&o.sin<1?o.hl:o.ln]+o.off;w+=Mathf.Abs(h-x)/2;x=(x+h)/2;}EngelEkle(d,x,o.dead?0:o.br&&!o.r?Mathf.Max(0,o.v-3.5f):o.v,(e.y+t.L/2),w+t.w,o.cu&&!o.ku?2:1);}
  foreach(var r in RMP){float d=r.s-t.s;if(d>-8&&d<on)EngelEkle(d,8.35f,0,4+t.L/2,1.4f+t.w,1);}
  if(spkOn&&spkS-t.s>-3&&spkS-t.s<on)EngelEkle(spkS-t.s,spkX,0,1+t.L/2,3.2f+t.w*.8f,1);
  if(st==Durum.Oyun&&P.y<1.2f&&t.pit<=0&&t.ram<=0&&!(t.atk>0&&t.sx!=0)){float d=P.s-t.s;if(d<on&&d>-30)EngelEkle(d,P.x,P.v,(pvL+t.L)/2,pvw+t.w,3);}}
 // bir hizaya geçişin canlandırması: ilk 1,5 saniye sık, sonrası seyrek adımlı
 static readonly float[] ZM={0,.12f,.24f,.36f,.48f,.6f,.75f,.9f,1.05f,1.2f,1.4f,1.6f,1.9f,2.2f,2.6f,3,3.4f,3.8f,UFUK};readonly float[] yolX=new float[19],yolS=new float[19];
 static float YanHiz(float dx,float yv)=>Cl(dx*4.5f,-yv,yv);
 /// <summary>x hizasına geçilirse gereken fren (m/sn²) ve en yakın çakışma. 100 ve üstü: frenle de kurtarmaz.</summary>
 float YolDene(Arac t,float hx,float v1,float yv,out float gap,out float gv){gap=999;gv=0;float en=0,v=t.v,iv=Cl(v1-v,-4,9);
  {float x=t.x,w=t.yv;yolX[0]=x;yolS[0]=0;for(int k=1;k<ZM.Length;k++){float z=ZM[k],h=(z-ZM[k-1])/2;for(int n=0;n<2;n++){float vy=YanHiz(hx-x,yv);w=Mathf.MoveTowards(w,vy,26*h);if(h>.12f)w=vy;float a=hx-x;x+=w*h;if(a*(hx-x)<0){x=hx;w=0;}}yolX[k]=x;yolS[k]=v*z+.5f*iv*z*z*(z<1?1:.7f);}}
  for(int i=0;i<engN;i++){ref var e=ref eng[i];float pay=e.o==1?.34f:.2f,simdi=Mathf.Abs(e.x-t.x);bool yanda=Mathf.Abs(e.d)<e.l+.5f&&simdi>=e.w;
   for(int k=0;k<ZM.Length;k++){float z=ZM[k],d=e.d+e.v*z-yolS[k];if(Mathf.Abs(d)>e.l+.8f+z*.35f)continue;float y=Mathf.Abs(yolX[k]-e.x);if(y>=e.w+pay)continue;
    // zaten yan yanaysak ve uzaklaşıyorsak sorun değil
    if(y>=e.w&&y>=simdi-.02f)continue;
    float q;if(e.d>e.l*.8f){float g=e.d-e.l,c=v-e.v;q=c>0?c*c/(2*Mathf.Max(.4f,g-1.8f))+(g<4?(4-g)*1.5f:0):z<1?1:0;if(e.o==3)q*=.5f;q+=(UFUK-z)*.5f;if(g<gap){gap=g;gv=e.v;}}
    else q=yanda||Mathf.Abs(e.d)<=e.l?100+(UFUK-z)*6:26+(UFUK-z)*7;// yana ya da arkadan gelenin önüne kırma
    if(q>en)en=q;break;}}
  return en;}
 /// <summary>Yolun kenarı ileride daralıyorsa o hizada kalmak için gereken fren.</summary>
 float KenarFren(Arac t,float hx,float yv,out float gap){gap=999;float v=t.v;for(float z=.5f;z<=3.6f;z+=.6f){float s=t.s+v*z,x=t.x+Mathf.MoveTowards(0,hx-t.x,z*yv);if(x>Yol.Sag(s)-t.w-.02f&&hx>Yol.Sag(s)-t.w-.02f||x<Yol.Sol(s)+t.w+.02f&&hx<Yol.Sol(s)+t.w+.02f){gap=v*z;return v*v/(2*Mathf.Max(3,gap-4));}}return 0;}
 /// <summary>Ekibin gitmek istediği hiza; oraya nasıl gidileceğini sürücü bulur.</summary>
 float PolX(Arac t){float s=t.s;if(t.bek==3||pz.arama||pz.lv==0)return Yol.LN[Yakin(t.x,s)];if(BLK[0].on&&pz.gs-s>-4&&pz.gs-s<120)return Yol.LN[pz.g];float x=P.x;if(Mathf.Abs(s-P.s)<26)x+=t.sx;return Cl(x,Yol.Sol(s)+t.w+.1f,Yol.Sag(s)-t.w-.1f);}
 void PolSur(Arac t,float dt){float hx=PolX(t),vi=PolHiz(t);float fr=FREN*Mathf.Lerp(1,HVK[HV],.5f)*.7f,yv=YANHIZ*Mathf.Min(1,t.v/9+.12f);
  if((t.pl-=dt)<=0){t.pl=.09f+R()*.03f;EngelTopla(t);float lo=Yol.Sol(t.s)+t.w+.08f,hi=Yol.Sag(t.s)-t.w-.08f,en=1e9f,iyi=t.x,eq=0;
   for(int i=-3;i<=20;i++){float x=i==-3?t.hx:i==-2?hx:i==-1?t.x:lo+i*.72f;if(i>=0&&x>hi)break;x=Cl(x,lo,hi);float q=YolDene(t,x,vi,yv,out var g,out var gv),k=KenarFren(t,x,yv,out _);if(i==-3)eq=Mathf.Max(q,k);
    float c=Mathf.Max(0,q-.6f)*2.2f+Mathf.Max(0,q-fr)*5+Mathf.Max(0,k-1)*1.5f+Mathf.Abs(x-hx)*(Mathf.Abs(t.s-P.s)<26?1.1f:.3f)+Mathf.Abs(x-t.x)*.22f-(Mathf.Abs(x-t.hx)<.5f?2.6f:0)+(Mathf.Abs(t.yv)>.6f&&(x-t.x)*t.yv<0?1.6f:0)+(x>7&&hx<7?1.2f:0);if(c<en){en=c;iyi=x;}}
   // uzak bir hizaya ancak üç plan üst üste kazanırsa geçer, yoksa direksiyon titrer; eski hiza tehlikeliyse beklemez
   if(Mathf.Abs(iyi-t.hx)<=1||eq>7){t.hx=iyi;t.an=0;}else{t.an=t.an>0&&Mathf.Abs(iyi-t.ax)<1.5f?t.an+1:1;t.ax=iyi;if(t.an>2){t.hx=iyi;t.an=0;}else t.hx=Cl(t.hx,lo,hi);}}
  else EngelTopla(t);
  // seçilen hizada hız: serbestse bas, çakışma varsa öndekine göre ayarla
  YolDene(t,t.hx,vi,yv,out var gap,out var ov);KenarFren(t,t.hx,yv,out var kg);if(kg<gap&&kg<900){gap=Mathf.Max(.5f,kg-3);ov=0;}
  float a=Cl((vi-t.v)*1.8f,-9,t.v<22?13:8);if(gap<900){float c=t.v-ov,ist=1.8f+t.v*.22f;float f=c>0?-c*c/(2*Mathf.Max(.3f,gap-1.4f)):0;if(f<-3.5f||gap<ist+3)a=Mathf.Min(a,Mathf.Min(f*1.12f,(gap-ist)*1.6f-c*1.1f));a=Mathf.Max(a,-FREN*Mathf.Lerp(1,HVK[HV],.5f));}
  t.v=Mathf.Max(0,t.v+a*dt);t.br=a<-1.5f;
  float dx=t.hx-t.x,vy=YanHiz(dx,yv);
  // son denetim: yanında araç varken o yana kayma
  for(int i=0;i<engN;i++){ref var e=ref eng[i];if(e.o==3||e.d<-e.l-.5f||e.d>e.l+.6f+Mathf.Max(0,t.v-e.v)*.22f)continue;float y=e.x-t.x;if(y*vy>0&&Mathf.Abs(y)>=e.w-.1f&&Mathf.Abs(y)<e.w+.14f+Mathf.Abs(vy)*.03f+t.yv*t.yv*.011f)vy=0;}
  t.yv=Mathf.MoveTowards(t.yv,vy,(Mathf.Abs(vy)<Mathf.Abs(t.yv)||vy*t.yv<0?48:26)*dt);t.x=Cl(t.x+t.yv*dt,Yol.Sol(t.s)+t.w,Yol.Sag(t.s)-t.w);t.rot=Mathf.MoveTowards(t.rot,Le(t.rot,-t.yv/Mathf.Max(8,t.v)*.95f,M1(dt*8)),1.4f*dt);t.s+=t.v*dt;t.ln=Yakin(t.x,t.s);t.lc=99;t.ask=false;
  float q_=t.s-P.s;bool gr=Gorunur(q_);t.Gor(gr);if(gr){t.t.localPosition=new Vector3(t.x,0,q_);t.t.localRotation=Depo.Y(t.rot);t.bk.enabled=t.br||tmN;t.Uzaklik(q_,golge);t.Don(t.v,dt);}}
 /// <summary>Sirenli ekip arkadan yaklaşıyor ya da yanındaysa trafik şeridinde kalır, önüne kırmaz.</summary>
 bool SirenVar(Arac t){foreach(var u in POL)if(u.on&&!u.ku&&u.bek==0){float d=t.s-u.s;if(d>-9&&d<14+Mathf.Max(0,u.v-t.v)*2.4f)return true;}return false;}
 /// <summary>Ekibin doğacağı yerde trafik var mı?</summary>
 bool PolYer(float s,float x,float pay){foreach(var o in act)if(Mathf.Abs(o.x-x)<o.w+1.3f&&Mathf.Abs(o.s-s)<o.L/2+2.4f+pay)return false;return true;}
 /// <summary>Doğan ekip önündeki araca göre güvenli hızla girer; çarpmadan durabilecek hızdan fazlasıyla yola çıkmaz.</summary>
 float PolGiris(float s,float x,float v){foreach(var o in act){float g=o.s-s-o.L/2-6;if(g>-4&&g<160&&Mathf.Abs(o.x-x)<o.w+1.4f)v=Mathf.Min(v,(o.dead?0:o.v)+Mathf.Sqrt(12*Mathf.Max(0,g)));}return v;}
}
}
