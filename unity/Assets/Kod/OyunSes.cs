using UnityEngine;
namespace SK{
/// <summary>Oyun durumunu ses katmanlarına bağlar.</summary>
public partial class Oyun{
 string sesK,sesMenu;Durum sesSt=Durum.Yukleniyor;float bosRp,dinleT=-1,yolT;bool frenOnce;
 static readonly float[] TRV={7,13,20,28,42,60};
 /// <summary>Aracın sesini garajda dinletir: marş, iki gaz, rölanti ve sönüş.</summary>
 public void Dinlet(string k){sesK=k;Ses.Arac(k).Mars();dinleT=0;}
 void SesKes(){if(Ses.Motor!=null)Ses.Motor.Seviye=0;CevreKes();}
 void CevreKes(){Ses.RuzgarG=Ses.KornaG=Ses.LastikG=Ses.YolG=Ses.IslakG=Ses.NosG=0;foreach(var g in Ses.Gecenler){g.sol=g.sag=g.his=0;g.arac=null;}}
 void SesTick(){Ses.RadyoAcik=true;Ses.Istasyon=D.istasyon;if(sesK==null)return;float dt=Mathf.Min(.05f,Time.unscaledDeltaTime);
  var m=Ses.Arac(sesK);var T_=m.T;bool run=st==Durum.Oyun,yeni=st!=sesSt&&run&&sesSt!=Durum.Mola;sesSt=st;
  if(st==Durum.Menu){MenuSes(m,T_,dt);return;}sesMenu=null;dinleT=-1;if(yeni){bosRp=0;m.Mars();}
  // bitişte sağlam araç boşta yavaşlar, pert araç susar
  bool calis=run&&P.fall<=0||st==Durum.Bitti&&P.hp>0;var u=D.Gel(D.arac);
  bool bo=run&&K.boost&&P.bo>0&&P.v>5,gas=run&&!ab&&P.fall<=0&&(K.up||D.otoGaz&&!K.down||bo)&&P.sh<=0,say=run&&cd>.2f;
  // geri sayımda gaza basınca motor boşta devir alır
  bosRp=Cl(bosRp+(say&&K.up?1.9f:-1.5f)*dt,0,1);float rp=run?Mathf.Max(Cl((P.rp-.14f)/.86f,0,1),bosRp):Cl(P.v/P.vm,0,.6f);
  m.Kesici=say&&K.up;m.Devir=T_.rolanti+(T_.kirmizi-T_.rolanti)*rp;m.Gaz=say?K.up?1:0:gas?1:0;m.Hiz=P.v;m.Perde=slow>0?.6f:1;m.Seviye=calis?.62f:0;
  m.Acik=.05f*u[0]+(vtOn&&run?.35f:0);m.TurboEk=T_.elektrik?0:.16f*u[3];
  float v=P.v/60;bool yas=HV==1,hava=P.y>.05f;Ses.RuzgarG=run?v*v*(pv.moto?.34f:sesK=="kabrio"?.28f:.16f)+v*.06f+(yas?.06f:0):0;Ses.YolG=run&&!hava?v*(pv.moto?.1f:.2f):0;Ses.IslakG=run&&yas&&!hava?Mathf.Min(1,v*1.2f):0;Ses.NosG=bo?1:0;
  bool yakma=TR_.bo>0&&run&&pv.moto;Ses.LastikG=run&&(sq&&P.v>(kayar?3:9)&&HV!=1&&HV!=3||yakma||yakar)?.55f+.45f*Mathf.Min(1,pv.moto?mus_*.6f:kayar?ky.arka:us):0;Ses.LastikF=(pv.moto?860:sesK=="otobus"?520:720)+(kayar?-90+Mathf.Min(1,Mathf.Abs(ky.Aci)*1.6f)*170:us*160);
  Ses.KornaG=run&&K.horn?.17f:0;Ses.Tunel=Le(Ses.Tunel,dark,M1(dt*4));
  // havalı fren: ağır araç freni bırakınca tıslar
  if(T_.havaliFren&&run&&frenOnce&&!K.down){Ses.Gurultu(.3f,5200,.55f);Ses.Gurultu(.14f,3100,.3f);}frenOnce=K.down;
  if(run)GecenSes(dt);else foreach(var g in Ses.Gecenler){g.sol=g.sag=g.his=0;g.arac=null;}}
 void MenuSes(MotorSes m,SesTanim T_,float dt){CevreKes();Ses.Tunel=0;if(sesMenu!=null&&sesMenu!=sesK)Dinlet(sesK);sesMenu=sesK;if(dinleT<0){m.Seviye=0;return;}dinleT+=dt;float z=dinleT,h=z<1.7f?0:z<2.15f?.55f:z<2.8f?0:z<3.5f?.88f:0;bosRp=Le(bosRp,h,M1(dt*(h>bosRp?7:2.6f)));
  m.Kesici=false;m.Acik=.05f*D.Gel(sesK)[0];m.TurboEk=0;m.Perde=1;m.Gaz=h>0?1:0;m.Hiz=T_.elektrik?bosRp*38:0;m.Devir=T_.rolanti+(T_.kirmizi-T_.rolanti)*bosRp;m.Seviye=.55f*Cl((6.2f-z)/1.4f,0,1);if(z>6.4f)dinleT=-1;}
 /// <summary>En yakın dört aracı sesli çalar: uzaklık, yön ve Doppler kayması.</summary>
 void GecenSes(float dt){var S=Ses.Gecenler;foreach(var g in S)if(g.birak>0&&(g.birak-=dt)<=0)g.arac=null;
  if((yolT-=dt)<0){yolT=.08f;foreach(var o in act)Aday(o);foreach(var o in OP)if(o.mr.enabled)Aday(o);foreach(var o in MB)if(o.mr.enabled)Aday(o);}
  foreach(var g in S){if(!(g.arac is Arac o))continue;float dz=o.s-P.s,dx=o.x-P.x,d=Mathf.Sqrt(dz*dz+dx*dx+4);bool son=g.birak>0||d>62||!o.mr.enabled;if(son&&g.birak<=0)g.birak=.2f;
   float yk=Cl(1-d/60,0,1),s=son?0:.5f*Mathf.Min(1,5/d)*yk,p=Cl(dx/d,-1,1)*.8f,rv=o.v-P.v,kap=-dz*rv/d;bool sus=o.dead||o.hit>0;var T_=g.m.T;
   int k=0;float av=Mathf.Abs(o.v);while(k<TRV.Length-1&&av>TRV[k])k++;g.rp=Le(g.rp,.12f+.6f*av/TRV[k]*(k==0?av/TRV[0]:1),M1(dt*6));
   g.m.Devir=T_.rolanti+(T_.kirmizi-T_.rolanti)*g.rp;g.m.Gaz=o.v<1?0:o.br?0:.45f;g.m.Hiz=av;g.m.Perde=Cl(1+kap/340,.8f,1.25f)*(slow>0?.6f:1);g.m.Seviye=sus?0:1;
   g.sol=s*(1-p);g.sag=s*(1+p);g.his=son?0:Mathf.Min(1,Mathf.Abs(rv)/45)*Mathf.Exp(-d*d/90)*Mathf.Min(1.5f,.5f+o.L*.09f);}}
 void Aday(Arac o){float d=Mathf.Abs(o.s-P.s)+Mathf.Abs(o.x-P.x)*.5f;if(d>52||o.dead||o.v_==null)return;Ses.Gecen bos=null,uzak=null;float ud=0;foreach(var g in Ses.Gecenler){if(g.arac==o)return;if(g.arac==null)bos=g;else if(g.birak<=0){var q=(Arac)g.arac;float e=Mathf.Abs(q.s-P.s)+Mathf.Abs(q.x-P.x)*.5f;if(e>ud){ud=e;uzak=g;}}}
  if(bos!=null){bos.arac=o;bos.birak=0;bos.sol=bos.sag=bos.his=0;bos.Sec(SesTablo.Bul(o.k));}else if(uzak!=null&&ud>d+14)uzak.birak=.2f;}
}
}
