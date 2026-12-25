using System;using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>
/// "Mesaiye yetiş": süre bitmeden yol kenarındaki iş yerine varılır. Sağdaki girişe giren araç kendi yavaşlar,
/// binanın önündeki boş cebe yanaşır ve durur.
/// </summary>
public partial class Oyun{
 /// <summary>0 yok, 1 yolda, 2 girişe girdi ve yanaşıyor, 3 binanın önünde durdu.</summary>
 int vrs;float vrS,vrP,vrH,vrA,vrE,vrTop;int vrMs;bool vrHiz;
 public bool VarisSuruyor=>vrs==1;public (string,string) VarisSonuc=>vrs==3?("Kalan süre",F1(time)+" sn"):("İş yerine kalan",Yakl(Mathf.Max(0,vrS-P.s)));
 public string VarisYazi{get{if(vrs>1)return"Yetiştin!";float d=vrS-P.s;return d>=1000?"İş yeri "+F1(d/1000)+" km":d>260?"İş yeri "+Mathf.RoundToInt(d/10)*10+" m":d>40?"Sağa gir "+Mathf.RoundToInt(Mathf.Max(0,d)/10)*10+" m":"Sağa gir";}}
 static string Yakl(float d)=>d<1000?Mathf.RoundToInt(d/50)*50+" metre":F1(d/1000)+" kilometre";
 /// <summary>Yolun sağ kenarı; varış yerinde şerit ve avlu kadar geniştir.</summary>
 float SagK(float s)=>Yol.Sag(s)+Varis.Ek(s+Yol.Ds);
 bool VarisYakin(float s)=>vrs>0&&s>vrS-340&&s<vrS+100;
 void VarisSil(){vrs=0;if(!Varis.Var)return;int c=Varis.C;Varis.C=-1;ParcaTazele(c);VarisGor();}
 /// <summary>2,5 ile 7 km arasında uygun bir yer seçer; yoksa ileriye doğru ilk uygun yer.</summary>
 void MesaiKur(){int c0=Harita.Parca(P.s+Yol.Ds),sec=-1;var l=new List<int>();for(int i=62;i<175;i++)if(Varis.Uygun(c0+i))l.Add(c0+i);if(l.Count>0)sec=Sec(l);else for(int i=175;i<1200&&sec<0;i++)if(Varis.Uygun(c0+i))sec=c0+i;if(sec<0)sec=c0+100;
  Varis.C=sec%Harita.Tot;vrS=P.s+Yol.Fark(Varis.S,P.s);vrs=1;vrMs=0;vrHiz=false;vrE=0;ParcaTazele(Varis.C);VarisCiz();}
 /// <summary>Araca göre süre: yavaş araca biraz daha pay.</summary>
 float MesaiSure()=>vrTop=Mathf.Round((vrS-P.s)/Mathf.Min(23,P.vm*.52f)+12);
 void MesaiTick(float dt){float d=P.s-vrS;time-=dt;if(time<=0){time=0;Over("Mesaiye geç kaldın","İş yerine "+Yakl(Mathf.Max(50,-d))+" kalmıştı. Patron kapıda saatine bakıyor.");return;}
  for(int i=0;i<3;i++){float q=i==0?1000:i==1?500:260;if(-d<q&&(vrMs&1<<i)==0){vrMs|=1<<i;Say(i==0?"İş yerine 1 kilometre kaldı":i==1?"500 metre sonra sağda, sağ şeride geç":"Giriş sağda, yavaşla ve şeride gir!",2.4f);Ses.Ding(i==2?880:660);}}
  if(d>Varis.BAS+8&&d<8&&P.x>Yol.Sag(P.s)+.35f&&P.y<.05f&&P.fall<=0){float g=P.v*P.v/60+d;if(g<=16){ParkBasla(Mathf.Max(0,g));return;}if(!vrHiz){vrHiz=true;Say("Çok hızlısın, frene bas!",1.2f);}}
  if(d>18)Over("İş yerini geçtin","Giriş sağdaydı. Son 500 metrede sağ şeride geç, bina görününce yavaşla.");}
 /* ---------- yanaşma ---------- */
 // P: durulacak yer (varış noktasından ileri), H: giriş hızı, A: yavaşlama, E: yolun sağa eğimi
 void ParkBasla(float ileri){vrs=2;vrP=ileri;vrH=P.v;vrA=Mathf.Max(3.5f,P.v*P.v/(2*Mathf.Max(1,vrS+vrP-P.s)));CopKapat();float vx=P.vx;KaymaSil();P.sl=P.sy=P.yr=P.st=P.y=P.vy=P.pi=0;P.wh=P.whv=P.fw=0;TR_=new Akro();yt=default;combo=0;vrE=Cl(vx/Mathf.Max(5,P.v),-.4f,.4f);slow=0;Pop("Yetiştin!",F1(time)+" saniye kala");Ses.Ding(523,659,784);}
 float ParkX(float d){float g=Yol.Sag(vrS),q=Cl((d-(Varis.A0-6))/36,0,1);return Le(g+Varis.SERIT*.5f,g+Varis.AVLU-pvw-.35f,q*q*(3-2*q));}
 void ParkAdim(float dt){float kal=vrS+vrP-P.s;float hiz=Mathf.Min(Mathf.Max(vrH,13),Mathf.Sqrt(2*vrA*Mathf.Max(0,kal))+.12f);P.v=P.v>hiz?hiz:Mathf.Min(hiz,P.v+5*dt);float yol=Mathf.Min(P.v*dt,Mathf.Max(0,kal)),e0=vrE;ab=hiz<vrH-.3f||kal<12;
  for(float u=yol;u>1e-5f;u-=.4f){float h=Mathf.Min(u,.4f);const float k=.17f;vrE+=(k*k*(ParkX(P.s-vrS)-P.x)-2*k*vrE)*h;vrE=Cl(vrE,-.5f,.5f);P.x+=vrE*h;P.s+=h;}
  P.vx=vrE*P.v;float eg=yol>1e-4f?(vrE-e0)/yol:0;P.st=Le(P.st,Cl(eg*22,-1,1),M1(dt*8));P.ax=Le(P.ax,eg*P.v*P.v,M1(dt*8));if(pv.moto)P.la=P.lr=0;P.gr=P.v>14?1:0;P.rp=Le(P.rp,Cl(.13f+P.v*.02f,.13f,.6f),M1(dt*6));P.nd=Le(P.nd,0,M1(dt*3));
  if(kal>.06f)return;P.v=P.vx=P.st=vrE=0;vrs=3;int od=1500+Mathf.RoundToInt(time)*60;cash+=od;sc+=2000+Mathf.RoundToInt(time)*50;Pop("Mesaiye yetiştin!","+₺"+F(od),2.6f);Ses.Ding(523,659,784,1046);Over("Mesaiye yetiştin",F1(time)+" saniye kala kapının önündeydin. Patron saatine baktı, diyecek bir şey bulamadı.");}
}
}
