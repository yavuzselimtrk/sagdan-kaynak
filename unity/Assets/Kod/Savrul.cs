using UnityEngine;
namespace SK{
/// <summary>
/// Kayan arabanın fiziği: iki dingilli (tek izli) model. Hız ve açılar yola göredir: vx sağa, v ileri, psi burnun sağa açısı, r dönüş hızı.
/// Lastik kuvveti kayma açısıyla önce artar, tepe noktasından sonra düşer; yük aktarımı ve tutuş çemberi hesaba katılır.
/// El freni arka tekeri kilitler: kilitli teker yön tutamaz, yalnız kayış yönünün tersine sürtünür.
/// </summary>
public struct Kayma{
 public float vx,v,psi,r,delta,yan,boy,arka;// son üçü: gövdeye göre yanal ve boyuna ivme, arka lastiğin kayma oranı (0..1)
 public struct Girdi{public float st,motor,fren,mu,dingil,ceviklik,yardim,sol,sag;public bool el;}// ivmeler m/sn², dingil: ağırlık merkezi ile dingil arası m, sol ve sag: bariyere kalan yol
 /// <summary>Gövdenin gittiği yöne göre açısı; sağa savrulan burun artıdır.</summary>
 public float Aci=>v*v+vx*vx<.5f?0:Sar(psi-Mathf.Atan2(vx,v));
 static float Sar(float a)=>Mathf.Repeat(a+Mathf.PI,Mathf.PI*2)-Mathf.PI;
 static float Lastik(float a)=>-Mathf.Sin(1.5f*Mathf.Atan(8.5f*a));
 public void Adim(float dt,in Girdi g){int n=Mathf.Clamp(Mathf.CeilToInt(dt/.006f),1,12);float h=dt/n;for(int i=0;i<n;i++)Ufak(h,g);}
 void Ufak(float h,in Girdi g){float s=Mathf.Sin(psi),c=Mathf.Cos(psi),f=vx*s+v*c,y=vx*c-v*s,l=g.dingil,af=Mathf.Max(1.2f,Mathf.Abs(f)),G=9.8f*g.mu,hiz=Mathf.Sqrt(f*f+y*y);
  float nf=Mathf.Clamp(.5f-boy*.021f,.28f,.72f),nr=1-nf,yo=y+l*r,ya=y-l*r;
  // ön tekerler kendiliğinden gidiş yönüne döner (kaster), direksiyon bunun üstüne eklenir; el serbestken burun yola çevrilir
  float acf=Mathf.Atan2(yo,af),hed=Mathf.Clamp(g.st*Mathf.Lerp(.52f,.24f,Mathf.InverseLerp(6,45,hiz))+acf*g.yardim-(1-Mathf.Min(1,Mathf.Abs(g.st)*2))*psi*.30f,-.68f,.68f);delta=Mathf.MoveTowards(delta,hed,h*5.5f);
  float ff=Lastik(acf-delta)*G*nf,fr,fb=0,fo=0,motor=g.motor;
  if(g.fren>0){float k=Mathf.Min(g.fren,G*.92f);fo=-Mathf.Sign(f)*k*.62f*Mathf.Min(1,Mathf.Abs(f));fb=-Mathf.Sign(f)*k*.38f*Mathf.Min(1,Mathf.Abs(f));ff*=Mathf.Sqrt(Mathf.Max(.12f,1-Sq(fo/(G*nf))));}
  float N=G*nr;
  if(g.el){float q=Mathf.Sqrt(f*f+ya*ya)+.3f;fb=-.80f*N*f/q;fr=-.80f*N*ya/q;arka=1;}
  else{float x=Mathf.Clamp((motor+fb)/N,-.9f,1.25f),a=Mathf.Atan2(ya,af),t=Mathf.Min(Mathf.Abs(x),.80f);fr=Lastik(a)*N*Mathf.Sqrt(1-t*t);fb=Mathf.Clamp(motor+fb,-N,N);arka=Mathf.Clamp01(Mathf.Max(Mathf.Abs(a)*3.2f-.3f,Mathf.Abs(x)-.9f));}
  float cd=Mathf.Cos(delta),sd=Mathf.Sin(delta),ax=fb+fo*cd-ff*sd-.0009f*f*Mathf.Abs(f),ay=fr+ff*cd+fo*sd;boy=Mathf.Lerp(boy,ax,Mathf.Min(1,h*14));yan=ay;
  float I=l*l*1.25f/g.ceviklik,ivme=(l*(ff*cd+fo*sd)-l*fr)/I-r*.9f;float b=Aci,sn=g.el?1.05f:.72f;if(Mathf.Abs(b)>sn)ivme-=(b-Mathf.Sign(b)*sn)*(g.el?18:13)+(r*b>0?r*5:0);// tam tur dönmeye karşı yumuşak sınır; el freni bırakılınca daralır
  r+=ivme*h;psi=Sar(psi+r*h);vx+=(ax*s+ay*c)*h;v+=(ax*c-ay*s)*h;
  // bariyere savrulurken lastikler biraz fazladan tutar
  float D=vx>0?g.sag:g.sol,V=Mathf.Abs(vx);if(V>.8f&&V*V/11>D)vx-=Mathf.Sign(vx)*Mathf.Min(V,Mathf.Min(9,V*V/(2*Mathf.Max(.25f,D)))*h);if(v<0)v=0;}
 static float Sq(float x)=>x*x;
}
/// <summary>El freni ve kayma: olağan şerit sürüşünden kayma fiziğine geçiş, dönüş, puan, duman ve ses.</summary>
public partial class Oyun{
 public Kayma ky;public bool kayar;float kyDur,kySure,kyPuan,kyBos,kyX,kyPop,kyDuman,elSes;bool elOnce,yakar;
 /// <summary>Oyuncunun çarpışma yarı eni ve yarı boyu: araç yan döndükçe büyür.</summary>
 float yEn,yBoy;void YanOlcu(){float a=Mathf.Abs(kayar?ky.psi:pv.moto?0:P.sy),s=Mathf.Sin(a),c=Mathf.Abs(Mathf.Cos(a));yEn=Mathf.Min(pvw+1.9f,pvw*c+pvL*.5f*s);yBoy=pvL*.5f*c+pvw*s;}
 void KaymaSil(){kayar=false;ky=default;kyDur=kySure=kyPuan=kyBos=kyPop=0;elOnce=yakar=false;K.el=false;}
 void KaymaBasla(){if(kayar)return;kayar=true;ky=new Kayma{vx=P.vx,v=P.v,psi=-(P.yaw*(1-.6f*P.sl)+P.sy),r=P.yr*P.sl,delta=P.st*.2f,boy=acc};P.yaw=0;P.sy=-ky.psi;kyDur=kySure=0;kyX=P.x;}
 /// <summary>Arabayı dışarıdan savurur (arkadan yan vurma gibi). donus: burnun sağa dönüş hızı rad/sn, yan: sağa itme m/sn.</summary>
 public void Savrul(float donus,float yan){if(pv==null||pv.moto||st!=Durum.Oyun||P.y>.05f)return;KaymaBasla();ky.r=Cl(ky.r+donus,-4,4);P.vx+=yan;}
 void KaymaBitir(){kayar=false;if(P.v<3.5f){P.yaw=0;P.sy=-ky.psi;}else{P.yaw=-ky.psi;P.sy=0;}P.yr=0;P.sl=0;
  if(kySure<1.9f&&P.v>18&&Mathf.Abs(P.x-kyX)>2.3f&&P.hp>0){sc+=150;P.bo=Mathf.Min(1,P.bo+.06f);Pop("El freniyle makas!","+150");Ses.Ding(620,830);}}
 /// <summary>Kayma sürüyorsa hızı ve yönü bu adım belirler; olağan sürüşe geçildiyse false döner. eskiV: motor ve fren uygulanmadan önceki hız.</summary>
 bool KaymaAdim(float dt,float eskiV,float motor,float fren,bool air,float ac){bool el=K.el&&P.fall<=0;
  if(el&&!elOnce){Ses.Gurultu(.16f,2600,.05f);Ses.Gurultu(.13f,2100,.05f,.05f);Ses.Gurultu(.12f,1700,.06f,.1f);}elOnce=el;
  yakar=el&&P.v<3&&(K.up||K.boost)&&!P.b.ev;if(yakar){P.rp=Le(P.rp,.86f,M1(dt*6));P.v=eskiV;}
  if(el&&P.v<=4&&!kayar)P.v=Mathf.Max(0,Mathf.Min(P.v,eskiV)-7*dt);
  if(!kayar&&!air&&P.v>4&&(el||Mathf.Abs(P.sy)>.22f&&P.sl>.3f))KaymaBasla();if(!kayar)return false;
  ky.vx=P.vx;ky.v=eskiV;if(air){ky.psi+=ky.r*dt;P.sy=-ky.psi;P.v=eskiV;P.x+=P.vx*dt;return true;}
  float l=Mathf.Max(1.05f,pv.wz*pvk);ky.Adim(dt,new Kayma.Girdi{st=P.st,el=el,motor=el?0:motor,fren=fren,mu=Cl(P.g,.7f,1.45f)*.95f*mu,dingil=l,ceviklik=Cl(1.9f/l,1,1.6f),yardim=.86f+.012f*P.el,sol=P.x-Yol.Sol(P.s)-yEn,sag=Yol.Sag(P.s)-yEn-P.x});
  P.vx=ky.vx;P.v=ky.v;P.sy=-ky.psi;P.yaw=0;P.ax=Le(P.ax,ky.yan,M1(dt*18));P.x+=(P.vx-ac*.27f*(1+1.7f*us))*dt;if(motor>0&&!el&&ky.arka>.6f)P.rp=Le(P.rp,Mathf.Max(P.rp,.84f),M1(dt*8));
  float b=Mathf.Abs(ky.Aci);kySure+=dt;kyDur=!el&&b<.075f&&Mathf.Abs(ky.r)<.3f?kyDur+dt:0;if(kyDur>.06f||P.v<2.2f&&!el)KaymaBitir();return true;}
 /// <summary>Teker yerleri kayan gövdeyle birlikte döner: yan sağa, boy ileri.</summary>
 void TekerYer(float yan,float boy,out float x,out float s){float a=kayar?ky.psi:0,c=Mathf.Cos(a),n=Mathf.Sin(a);x=P.x+yan*c+boy*n;s=P.s+boy*c-yan*n;}
 void KaymaFx(float dt,int hv){float b=kayar?Mathf.Abs(ky.Aci):0,q=kayar?M1(Mathf.Max(ky.arka*.8f,b*1.8f))*M1(P.v/7):yakar?1:0;if(kayar)P.sl=Le(P.sl,M1(b*2.4f),M1(dt*9));
  if(q>.15f&&P.y<.05f){kyDuman+=dt*(hv==1||hv==3?34:22+46*q);while(kyDuman>1){kyDuman--;TekerYer((R()<.5f?-1:1)*pvw*.82f,-pv.wz*pvk+(R()-.5f)*.4f,out float x,out float s);if(hv==1||hv==3)Puff(x,.15f,s,hv==1?C_su:Color.white,(R()-.5f)*3+P.vx*.4f,1+R()*1.4f,P.v*.45f,.55f,.2f,1.8f);else Puff(x,.16f,s,C_acik,(R()-.5f)*1.6f+P.vx*.35f,.5f+R()*.6f,P.v*.30f,.8f+R()*.7f,.24f,1.5f+q*1.5f);}}
  // puan: açı, hız ve süreyle büyür; kısa bir toparlanma zinciri bozmaz
  if(kayar&&b>.2f&&P.v>8){kyBos=0;kyPuan+=dt*P.v*(b*26+4);if((kyPop-=dt)<0&&kyPuan>60){kyPop=.1f;Pop("Drift "+Mathf.RoundToInt(b*Mathf.Rad2Deg)+"°","+"+F(kyPuan),.5f);}P.bo=Mathf.Min(1,P.bo+dt*.07f);}
  else if(kyPuan>0&&(kyBos+=dt)>.7f){if(kyPuan>60){int p=Mathf.RoundToInt(kyPuan);sc+=p;Pop(p>900?"Efsane drift!":p>350?"Temiz drift!":"Drift!","+"+F(p));Ses.Ding(620,830);Ev("topla");}kyPuan=0;}}
}
}
