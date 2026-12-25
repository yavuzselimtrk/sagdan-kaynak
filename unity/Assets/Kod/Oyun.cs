using System;using System.Collections;using System.Collections.Generic;using System.Globalization;using UnityEngine;
namespace SK{
public enum Durum{Yukleniyor,Menu,Oyun,Mola,Bitti}
public class Oyuncu{public float y,vy,at,pi,s,x=1.7f,v,vx,st,hp=1,bo=.35f,inv,yaw,roll,rv,nd,nv,ax,wt,rp=.14f,sh,sl,sy,yr;public int gr;
 public float wh,whv,ln,lv,dv,dvv,la,lr,fw,fall,fs;
 public AracBilgi b;public float a,vm,br,g,hpk;public int tb,el;}
public class Tus{public bool left,right,up,down,boost,horn,back,wh,trick,el;public float dir;public void Sil(){left=right=up=down=boost=horn=back=wh=trick=el=false;dir=0;}}
/// <summary>Oyunun ana döngüsü. Mantık, tarayıcı sürümündeki frame/play işlevlerinin karşılığıdır.</summary>
public partial class Oyun:MonoBehaviour{
 public static Oyun I;public static Kayit D=>Kayit.D;public readonly Oyuncu P=new();public readonly Tus K=new();
 public Durum st=Durum.Yukleniyor;public string mode="mesai";
 public float t,sc,cash,ct,km,time,cd,shake,slow,s0,eds,horn,mu=1,us,cln,evt,wtMax,oc;public int combo,nm,kay,zi,fin,edsOk=1,cr,emn,hur,tas,chMax;int cn;float uwT;bool uw;int uwn;bool sq,ab;float em;
 public AracModel pv;public float pvw,pvL,pvk=1;public bool vr;
 public static readonly CultureInfo TR=MakeTR();static CultureInfo MakeTR(){var c=(CultureInfo)CultureInfo.InvariantCulture.Clone();c.NumberFormat.NumberGroupSeparator=".";c.NumberFormat.NumberDecimalSeparator=",";return c;}
 public static readonly CultureInfo TRK=new("tr-TR");public static string F(float n)=>Mathf.RoundToInt(n).ToString("N0",TR);public static string F1(float n)=>n.ToString("0.0",TR);
 public static float R()=>UnityEngine.Random.Range(0f,.99999f);public static T Sec<T>(IList<T> a)=>a[(int)(R()*a.Count)];
 public static float Cl(float v,float a,float b)=>v<a?a:v>b?b:v;public static float Le(float a,float b,float t)=>a+(b-a)*t;static float M1(float x)=>x<1?x:1;static float Sg(float x)=>x>0?1:x<0?-1:0;
 public bool FX(int i)=>D.fx[i];public const int polisF=0,korna=1,moon=2,dev=3,karpuz=4,deli=5,buz=6,turbo=7,olmez=8;
 public int HV=>D.hava==4?hvn:D.hava;public int hvn;float GR=1;
 public Arayuz ui;public float popT,sayT,yuk;
 public void Pop(string a,string b="",float s=1.1f){ui.Pop(a,b);popT=s;}public void Say(string a,float s=2.6f){ui.Soyle(a);sayT=s;}
 IEnumerator Start(){I=this;QualitySettings.maxQueuedFrames=2;Titresim.KenarSerbest();Screen.sleepTimeout=SleepTimeout.NeverSleep;Kayit.Yukle();gameObject.AddComponent<Ses>();gameObject.AddComponent<Tani>();ui=gameObject.AddComponent<Arayuz>();ui.Hazirla();ui.Yukleniyor(0);yield return null;
  foreach(var q in Depo.Yukle()){yuk=q;ui.Yukleniyor(q);yield return null;}
  GorselKur();TrafikKur();ModKur();GorevDoldur();Grafik();SetTime();SetCar();AracKur(D.arac);yield return Isit();Menu();SesAyar();ui.IadeBildir();}
 public void SesAyar(){Ses.Ana=D.ses;Ses.Muzik=D.muzik*.5f;Ses.Istasyon=D.istasyon;}
 public void SetCar(){var c=AracBilgi.Bul(D.arac);var u=D.Gel(D.arac);P.b=c;P.a=c.a*(1+.09f*u[0]+.035f*u[5]);P.vm=c.v*(1+.045f*u[0]);P.br=17*(1+.12f*u[1]+.03f*u[5]);P.g=c.g*(1+.06f*u[2]+.035f*u[4]);P.hpk=c.hp*(1-.13f*u[7]);P.tb=u[3];P.el=u[6];Ses.KornaTuru(D.korna==""?"std":D.korna);}
 void Sifirla(float s,float x){P.s=s;P.x=x;P.v=P.vx=P.st=P.yaw=P.sl=P.sy=P.yr=P.ax=P.wt=P.rv=P.nd=P.nv=P.rp=P.sh=P.inv=P.y=P.vy=P.at=P.pi=P.roll=0;P.gr=0;P.hp=1;P.bo=.35f;KaymaSil();TrafikSifirla();}
 public void Menu(){st=Durum.Menu;K.Sil();foreach(var d in DB)d.Kapat();VarisSil();CopKapat();PolSifirla();pvk=1;slow=0;SetCar();AracKur(D.arac);MotoSifirla();MenuYer();D.hava=Mathf.Clamp(D.hava,0,4);hvn=0;SetTime();popT=sayT=0;ui.Goster("oyna");Kayit.Yaz();}
 public void MenuYer(){Yol.Ds=Yol.ZN[D.semt].s*40.0;float s=360;for(int i=0;i<16&&!Yol.Omuz(s);i++)s-=20;Sifirla(s,Mathf.Min(8.25f,Yol.Sag(s)-pvw-.2f));}
 public void Basla(string m){mode=m;st=Durum.Oyun;K.Sil();SetCar();AracKur(D.arac);GR=FX(moon)?.2f:1;pvk=FX(dev)?1.7f:1;pvw=pv.w*pvk;pvL=pv.L*pvk;pl.localScale=Vector3.one*pvk;var z=Yol.ZN[D.semt];
  t=sc=cash=ct=km=shake=slow=horn=us=cln=evt=wtMax=oc=0;combo=nm=kay=fin=cr=emn=hur=tas=chMax=0;em=0;ab=false;uw=false;uwn=0;mu=1;pt="";slw=false;slh=0;cnt=0;wnd=false;dyn=22;hvn=0;arm=false;bomb=0;fareVar=false;wed=20+R()*25;mel=0;lg=0;sq=false;vr=false;cn=0;ptT=12;chT=25+R()*25;
  Yol.Ds=z.s*40.0;Sifirla(45,1.7f);VarisSil();if(m=="mesai")MesaiKur();foreach(var d in DB)d.Kapat();CopKapat();PolSifirla();MotoSifirla();if(D.hava==4)SetTime();YamaSifirla();IzSil();YolSifirla();zi=Yol.At(P.s).i;s0=P.s;time=m=="mesai"?MesaiSure():Mathf.Max(58,Mathf.Round(Yol.Kalan(P.s)/26)+8);cd=3.2f;P.v=0;eds=P.s+700;edsOk=1;if(m=="kaos")time=90;
  if(m=="yaris")YarisKur();foreach(var q in T)if(Mathf.Abs(q.s-P.s)<60)Dogur(q,120,430);ui.Goster("hud");
  Say(m switch{"mesai"=>"Patron saatine bakıyor! İş yeri "+Yakl(vrS-P.s)+" ileride, sağda.","sonsuz"=>"Yol senin. Kaportaya dikkat.","polis"=>"İleride devriye var. 110’u geçersen peşine takılır.","kaos"=>"90 saniye! Ne kadar hurda, o kadar para.","bomba"=>"Arabada hız bombası var. 80’in altına düşme!","yolcu"=>"Işıklı halkada bekleyen yolcuyu al.",_=>"5 kilometre. İlk üçe ödül var."},3.5f);}
 public void MolaVer(){if(st!=Durum.Oyun)return;st=Durum.Mola;K.Sil();SesKes();ui.Goster("mola");}
 public void Devam(){if(st!=Durum.Mola)return;st=Durum.Oyun;Kayit.Yaz();ui.Goster("hud");}
 void OnApplicationPause(bool p){if(p&&st!=Durum.Yukleniyor){MolaVer();Kayit.Yaz();}}
 void OnApplicationFocus(bool f){if(!f&&!Application.isEditor)MolaVer();}
 public string bitB,bitA;public bool bitRekor;public int bitKazanc,bitSira;Coroutine bitC;
 public void Over(string h,string p,int win=0){if(st!=Durum.Oyun)return;st=Durum.Bitti;int[] od={0,6000,3500,2000,600,300,100};int prize=mode=="yaris"&&win>0?od[Mathf.Min(win,6)]:0,s=Mathf.RoundToInt(sc);bitKazanc=Mathf.Max(0,Mathf.RoundToInt((s/9f+cash+prize)*(FX(turbo)||FX(olmez)||FX(dev)?.5f:1)*(D.parca.Contains("vip:para")?1.5f:1)));D.para+=bitKazanc;if(mode=="yaris"&&win>0&&win<4)Ev("yaris");XpEkle(Mathf.RoundToInt(s/25f)+Mathf.RoundToInt(km/40));bitRekor=s>D.Rek(mode);if(bitRekor)D.RekYaz(mode,s);Kayit.Yaz();bitB=h;bitA=p;bitSira=win;K.Sil();if(bitC!=null)StopCoroutine(bitC);bitC=StartCoroutine(BitGoster(P.hp<=0?3.2f:vrs==3?3.4f:.9f));CopKapat();}
 IEnumerator BitGoster(float s){yield return new WaitForSecondsRealtime(s);if(st==Durum.Bitti)ui.Goster("bitti");}
 public void Titret(){if(D.titresim)Titresim.Kisa(70);}
 /* ---------- çarpışma ---------- */
 public void Crash(float d,Arac o,char side='F',float off=0){if(pv.moto&&P.fall>0&&P.hp>0)return;/* yerdeki sürücü yeniden çarpmaz */combo=0;kyPuan=0;cln=0;shake=Mathf.Min(1.2f,d/16);if(d>9)cr++;bool cu=o!=null&&o.cu;
  if(mode!="kaos"&&!FX(olmez))P.hp-=Mathf.Min(.4f,d*.0115f)*P.hpk*(FX(dev)?.4f:1)*(cu?.4f:1);else P.hp=Mathf.Max(.2f,P.hp-d*.002f);bool pt_=cu&&d<12;if(cu){o.dm+=d;if(o.dm>PolCan(o))PolWreck(o,"Ekibi yoldan çıkardın");}
  bool dus=pv.moto&&!(cu&&d<12&&P.hp>0)&&(d>(side is'L'or'R'&&o!=null?10.5f:8.5f)||Mathf.Abs(P.wh)>.45f||P.hp<=0);if(dus&&!FX(olmez)&&mode!="kaos")P.hp=d>19?0:P.hp-.14f;if(pv.moto&&!dus)salla=1;/* hafif sürtme düşürmez, gidonu sallar */if(FX(polisF)&&P.hp>0&&cr>=3&&mode!="kaos")CopGo();if(fareVar&&fare.ph&&d>7)Say(Sec(new[]{"Aman evladım yavaş!","Ben burada ineyim!","Çoluk çocuğum var benim!"}),1.8f);
  Ses.Gurultu(.7f,900,.5f);Ses.Gurultu(.3f,4000,.3f);if(d>9)Ses.Gurultu(.5f,300,.8f);float X=P.x+(side=='L'?-pvw:side=='R'?pvw:off),S=P.s+(side=='F'?pvL/2:side=='B'?-pvL/2:0);
  for(int i=0;i<16;i++)Puff(X,.7f,S,i%2>0?C_sari:Color.white,(R()-.5f)*9,2+R()*4,P.v+(R()-.5f)*8,.5f,.12f);for(int i=0;i<3;i++)Puff(X,.6f,S,C_toz,(R()-.5f)*2,1.2f,P.v*.7f,.9f,.7f,1.6f);SmashP(d,side,off);if(d>15&&D.yavas)slow=.55f;Titret();
  if(pv.moto&&(dus||P.hp<=0))MotoFall(d,side);
  if(P.hp<=0){P.hp=0;if(D.hasar){foreach(var k in new[]{"hood","fb","dL","dR","gf","gr","mL","mR","ust","rack","boot","sp"})if(R()<.8f)LoseP(k);if(!pv.moto)foreach(var w in pWheels)if(R()<.55f){w.lost=true;Debris(pv.teker,null,pv.wr,P.x+w.s*pvw,pv.wr,P.s+w.z,0,w.s*(2+R()*4),3+R()*4,P.v*(.8f+R()*.5f));}}
   for(int i=0;i<12;i++)Puff(P.x,1,P.s+1,i%2>0?C_alev:C_kara,(R()-.5f)*2,2.5f,P.v*.5f,1,.7f,2.4f);if(D.yavas)slow=1.5f;Over(pv.moto?"Kaza yaptın":"Araba pert",pv.moto?"Motorda sert çarpma bölümü bitirir. Sürücü iyi, kask işini yaptı.":"Çekici yolda, parçaları toplayan toplayana.");}}
 static readonly string[] YEL={"Uçsam uçacağım abi!","Nereye geçeyim kardeşim?","Acelen varsa dün çıksaydın!","Basma şu kornaya!","Önüm dolu, görmüyor musun?"},YOK={"Geç abicim geç.","Tamam tamam, yol senin.","Buyur geç, hayırlı işler."};
 static readonly float[] GT={.19f,.33f,.49f,.66f,.84f,1.04f},GE={1.05f};bool vtOn;
 /* ---------- bir sürüş adımı ---------- */
 void Oyna(float dt){var c=P.b;t+=dt;if(cd>0){cd-=dt;int n=Mathf.CeilToInt(cd-.2f);if(n!=cn&&n>0){Pop(n.ToString());Ses.Ding(440);}if(n<=0&&cn>0){Pop("Bas gaza!");Ses.Ding(880);}cn=n;if(n>0){foreach(var r in RV)r.v=0;P.v=0;return;}}if(vrs==2){ParkAdim(dt);return;}
  bool dur=ab||P.fall>0,oto=D.otoGaz&&!K.down,gas=(K.up||oto)&&!dur,bo=K.boost&&P.bo>0&&P.v>5;if(bo){if(!FX(turbo))P.bo=Mathf.Max(0,P.bo-dt*.26f*(1-.1f*P.tb));if(R()<dt*40)Puff(P.x+(R()-.5f)*pvw,.3f,P.s-pvL/2-.8f,C_gri,(R()-.5f)*2,.4f,P.v-5,.4f,.1f,1.1f);}
  float vm=P.vm*(bo?1.22f:1);var G=c.ev?GE:GT;P.gr=Mathf.Clamp(P.gr,0,G.Length-1);P.sh=Mathf.Max(0,P.sh-dt);float Rq(int g)=>P.v/(P.vm*G[g]);
  void Vites(int d){int g=P.gr+d;if(g<0||g>=G.Length||P.sh>.04f||d<0&&Rq(g)>1.08f)return;P.gr=g;P.sh=d>0?.16f:.1f;if(d>0&&(gas||bo)){if(P.rp>.8f){Ses.Gurultu(.3f,500,.12f);flB=1.15f;}}}
  if(Rq(P.gr)>(gas||bo?.97f:.72f))Vites(1);else if(P.gr>0&&Rq(P.gr-1)<(gas?.8f:.55f))Vites(-1);
  float q=Rq(P.gr);P.rp=Le(P.rp,Cl(.13f+q*.85f+(P.v<3&&gas?.25f:0),.13f,1.03f),M1(dt*(P.sh>0?16:9)));float pw=1-Mathf.Pow(P.v/vm,1.6f);
  if(c.vt){bool on=P.rp>.72f&&(gas||bo)&&P.sh<=0;if(on){pw=Mathf.Max(pw,.08f)*1.34f;if(!vtOn){Ses.Gurultu(.1f,2600,.18f);shake=Mathf.Max(shake,.1f);}}vtOn=on;}if(!c.ev&&q>1.04f)pw=-.25f;
  float eskiV=P.v,ky_m=(gas||bo?P.a*(bo?1.7f:1)*pw:-1.6f)-(P.y<.05f?9.8f*Yol.Egim(P.s)*.75f:0),ky_f=K.down||dur?P.br*Le(1,mu,.85f):0;P.v+=(gas||bo?P.a*(bo?1.7f:1)*pw:pv.moto?-2.6f:-1.6f)*dt;if(K.down||dur)P.v-=P.br*(pv.moto?mbr:1)*Le(1,mu,.85f)*(1-.45f*P.sl)*dt;if(P.v>1&&P.y<.05f)P.v-=9.8f*Yol.Egim(P.s)*.75f*dt;P.v=Mathf.Max(0,P.v);
  float hedef=K.dir!=0?K.dir:(K.right?1:0)-(K.left?1:0);{float dg=slow>0?dt/.3f:dt;if(hedef*P.st<0)P.st=0;P.st=Le(P.st,hedef,M1(dg*(hedef!=0?22:18)));}bool air=P.y>.05f;float v_=P.v,kp=Yol.KX(P.s)*2,ac=air?0:kp*v_*v_,gr=P.g*Le(1,mu,.62f)*(1-.5f*P.sl)*(air?.45f:1),hv=Mathf.Pow(4.6f/Mathf.Max(4.6f,pvL),.6f);
  // ağırlık aktarımı: fren önü bastırır, gaz önü hafifletir
  P.wt=Le(P.wt,K.down?1:gas||bo?-.7f:.4f,M1(dt*4));float cap=9.8f*Cl(P.g,.7f,1.5f)*Le(1,mu,.8f)*(1+.16f*P.wt)*(air?.15f:1),z_=Cl((Mathf.Abs(ac)/cap-.5f)/.6f,0,1);us=z_*z_*(3-2*z_);
  if(pv.moto){if(P.fall<=0&&!MotoYatis(dt,gas,bo,air,v_,ac,gr,cap))return;}
  else if(KaymaAdim(dt,eskiV,ky_m,ky_f,air,ac))sq=!air&&ky.arka>.45f;
  else{float sd=Mathf.Sin(-P.sy)*v_*.42f*P.sl,ky=1-.7f*P.sl,tv=P.st*Mathf.Min(v_*.42f,8.8f)*gr*(1-.5f*us)+sd,fark=tv-P.vx,snr=cap*(fark*P.vx<0?2.8f:2f),axT=Cl(fark*10*hv*Mathf.Min(1.2f,gr)*ky,-snr,snr);P.ax=Le(P.ax,axT,M1(dt*36*hv));/* telefonda anında tepki: tutuş hesabı eski sınıra göre ölçeklenir */float axG=P.ax*1.3f*cap/snr;P.vx+=P.ax*dt;
   P.x+=(P.vx-ac*.27f*(1+1.7f*us))*dt;if(v_>8&&!air)P.v-=(us*2+Mathf.Pow(M1(Mathf.Abs(axG)/cap),2)*.9f)*dt;
   sq=!air&&(us>.3f||Mathf.Abs(axG)>cap*1.05f);if(sq&&v_>9&&HV!=1&&HV!=3){if(R()<dt*(16+us*20))Puff(P.x+(kp>0||kp==0&&P.ax>0?-1:1)*pvw*.8f,.15f,P.s+(us>.3f?pvL*.3f:-pvL*.3f),C_acik,(R()-.5f)*2,.6f,v_*.3f,.6f,.3f,1.3f);}}
  if(us>.45f&&v_>14&&!uw&&++uwn<4){uw=true;Say(pv.moto?"Viraja hızlı girdin, dik tut ve frenle":"Viraja hızlı girdin, gazı kes",1.5f);}if(us<.1f)uw=false;
  if((uwT-=dt)<0){uwT=.12f;float m=0;for(int i=1;i<8;i++)m=Mathf.Max(m,Mathf.Abs(Yol.KX(P.s+v_*i*.4f)));vr=v_>13&&m*2*v_*v_>(pv.moto?Mathf.Min(cap,9.8f*Mathf.Tan(pv.lm))*.82f:cap*.62f);}
  Tutus(dt,gas,bo);if(st!=Durum.Oyun)return;if(pv.moto){MotoPlay(dt,gas||bo);if(st!=Durum.Oyun)return;}
  YanOlcu();float lo=Yol.Sol(P.s)+yEn,hi=(Varis.Ek(P.s+Yol.Ds)>0?SagK(P.s):Yol.SagO(P.s))-yEn;if(P.x>hi&&P.x<Yol.Sag(P.s)-yEn+.3f&&Yol.CikisAgzi(P.s)){float n=Mathf.Max(hi,P.x-7*dt);P.vx=Mathf.Min(P.vx,0);P.x=n;hi=n;}if((P.x<lo||P.x>hi)&&P.y>1.1f)P.x=Cl(P.x,lo,hi);else if(P.x<lo||P.x>hi){float s=P.x<lo?-1:1;P.x=s<0?lo:hi;if(Mathf.Abs(P.vx)>(pv.moto?6.8f:3.5f)&&P.inv<=0){Crash(Mathf.Abs(P.vx)*1.1f,null,s<0?'L':'R');P.inv=.5f;}P.vx*=-.35f;P.v*=1-dt*.9f;if(kayar)ky.r=Le(ky.r,-Sg(ky.psi)*1.4f,.5f);if(P.v>8&&R()<dt*60)Puff(P.x+s*yEn,.5f,P.s+R()*2,C_kiv,(R()-.5f)*2,2,P.v*.7f,.3f,.1f);}
  P.s+=P.v*dt;km+=P.v*dt;cln+=P.v*dt;if((evt+=P.v*dt)>100){Ev("km",evt/1000);evt=0;Ev("temiz",cln/1000,true);Ev("hiz",Mathf.Round(P.v*3.6f),true);}P.inv-=dt;if(!OnEm())sc+=P.v*dt*(1+Mathf.Max(0,P.v-25)*.04f);
  TickFun(dt);TickRoad(dt);Temas();if(st!=Durum.Oyun)return;if((ct-=dt)<0)combo=0;
  horn-=dt;if(K.horn&&horn<=0){horn=1.1f;HornFx();Arac b=null;float bd=38;foreach(var o in act){float d=o.s-P.s;if(d>0&&d<bd&&Mathf.Abs(o.x-P.x)<1.8f&&!o.dead&&o.hit<=0){b=o;bd=d;}}if(b!=null){if(R()<.68f){b.ask=true;b.vt*=1.1f;if(R()<.4f)Say(Sec(YOK));}else Say(Sec(YEL));}}
  if(mode=="polis")eds=P.s+900;float ed=eds-P.s;if(ed<300&&edsOk==1){edsOk=2;Say("300 m sonra EDS: 130’u geçme, emniyet şeridine girme");}
  if(ed<0){bool sh=OnEm();int f=sh?400:P.v*3.6f>130?250:0;if(f>0){ui.Flas(.85f);cash-=f;if(FX(polisF)&&R()<.6f)CopGo();Say((sh?"Emniyet şeridi":"Hız")+" cezası: ₺"+f);Ses.Ding(300,220);}else if(edsOk==2){cash+=60;Say("EDS temiz geçildi: +₺60",1.5f);}eds=P.s+900+R()*900;while(Yol.K(eds)=="tunel"||VarisYakin(eds))eds+=400;edsOk=1;}
  Topla(dt);
  var z=Yol.At(P.s);if(z.i!=zi){zi=z.i;Ev("semt");if(mode=="mesai"){sc+=500;Pop(z.z.n,"+500");}else Pop(z.z.n);Ses.Ding(523,659,784);}
  ModTick(dt);if(st!=Durum.Oyun)return;
  if(mode=="yaris"){float L=s0+5000;foreach(var r in RV)if(r.fin==0&&r.s>=L)r.fin=++fin;if(P.s>=L){int p=fin+1;Over(p==1?"Birinci geldin":p+". bitirdin",p<4?"Ödül cebinde, çaylar senden.":"Trafik vardı dersin.",p);}}}
 /* oyuncunun trafikle teması ve kıl payı geçişler */
 void Temas(){for(int n=0;n<act.Count;n++){var o=act[n];if(st!=Durum.Oyun)return;if(P.y>o.v_.r*.7f+o.ay){o.pd=o.s-P.s;continue;}float d=o.s-P.s,dx=o.x-P.x,ol=o.L/2+yBoy,ow=o.w+yEn;
   if(Mathf.Abs(d)<ol-.1f&&Mathf.Abs(dx)<ow-.06f){float px=ow-Mathf.Abs(dx),pz=ol-Mathf.Abs(d),rv=P.v-o.v;if(PolTemas(o,d,dx,ol,ow)){o.pd=o.s-P.s;continue;}
    if(px<pz&&px<.9f){float s=dx>0?1:-1;P.x-=s*px*.6f;o.x+=s*px*.5f;if(P.inv<=0){Link(o,null,true);float q=4+Mathf.Abs(P.vx)*1.2f;SmashT(o,q,s>0?'L':'R',-d*.5f);Crash(q,o,s>0?'R':'L',-d*.5f);P.inv=.6f;}P.vx=-s*2.5f;if(!o.r){o.hit=1;o.vx=s*3;o.rv=s*.4f*(R()-.2f);}}
    else if(d>0){P.s=o.s-ol;if(P.inv<=0&&rv>2){Link(o,null,true);if(o.cu)PolEz(o,rv,'B',-dx*.5f);else SmashT(o,rv,'B',-dx*.5f);if(rv>9&&R()<.3f)Launch(o,rv);Crash(rv,o,'F',dx*.5f);P.inv=1;}if(rv>9){o.dead=false;o.hit=o.cu?.7f:2;o.vx=(dx!=0?dx:R()-.5f)>0?3:-3;o.rv=o.r?0:(R()-.5f)*3.4f;}float mp=PlKG(),mt=Kg(o),nv=o.v+rv*Mathf.Max(.12f,(mp-.15f*mt)/(mp+mt));if(rv>1)o.v=Mathf.Max(o.v,o.v+rv*1.15f*mp/(mp+mt));if(rv>6&&rv<=9&&!o.r)o.ps=3;P.v=Mathf.Max(0,Mathf.Min(P.v,nv));}
    else if(d<0){o.s=P.s-ol;if(P.inv<=0&&o.v-P.v>5){float q=o.v-P.v;SmashT(o,q,'F',-dx*.5f);Crash(q*.8f,o,'B',dx*.5f);P.inv=1;}o.v=Mathf.Min(o.v,P.v*.9f);}}
   float pd=o.pd;o.pd=d;if(pd>0&&d<=0&&P.v-o.v>5&&o.hit<=0&&!o.arz&&pd<10&&!OnEm()){float g=Mathf.Abs(dx)-ow;bool rt=dx<0;if(g<1.25f){combo++;ct=4.5f;bool kl=g<.45f;nm++;Ev("nm");if(rt){kay++;Ev("kay");}float pts=(kl?90:50)*(rt?1.5f:1)*Mathf.Min(8,combo);sc+=pts;P.bo=Mathf.Min(1,P.bo+(kl?.12f:.07f));Pop(kl?"Kıl payı!":rt?"Sağdan kaynak!":"Sıyırdın!","+"+F(pts)+(combo>1?"  ×"+Mathf.Min(8,combo):""));Ses.Ding(520+combo*45);Ses.Gurultu(.14f,600,.25f);}}}}
 /* ---------- görevler ve rütbe ---------- */
 public static readonly string[] RUT={"Çaylak","Stajyer şoför","Mahalle şoförü","E-5 müdavimi","Makas ustası","Uzun yolcu","Kaptan","Direksiyon profesörü","Yol efsanesi"};
 public int LV=>1+Mathf.FloorToInt(Mathf.Sqrt(D.xp/450f));public string RN=>RUT[Mathf.Min(RUT.Length-1,(LV-1)/2)];
 public static GorevTanim MT(string k)=>Array.Find(Tablo.Gorevler,m=>m.k==k);public static string GYazi(Gorev m)=>MT(m.k).m.Replace("{n}",F(m.n));
 Gorev YeniGorev(){var c=new List<GorevTanim>();foreach(var m in Tablo.Gorevler)if(m.k!=D.sonGorev&&!D.gorev.Exists(q=>q.k==m.k))c.Add(m);var s=Sec(c);int i=Mathf.Min(2,Mathf.FloorToInt(R()*(1+LV/3f)));return new Gorev{k=s.k,n=s.n[i],r=Mathf.RoundToInt(s.o*(1+i*.8f)/50)*50};}
 public void GorevDoldur(){D.gorev.RemoveAll(g=>MT(g.k)==null);while(D.gorev.Count<3)D.gorev.Add(YeniGorev());}
 public void GorevDegis(int i){if(D.para<200)return;D.para-=200;D.sonGorev=D.gorev[i].k;D.gorev.RemoveAt(i);GorevDoldur();Kayit.Yaz();}
 void XpEkle(int n){int a=LV;D.xp+=n;int b=LV;if(b>a){int o=500*b;D.para+=o;D.elmas+=5*(b-a);StartCoroutine(Sonra(1.3f,()=>{Pop("Seviye "+b,RN+"  +₺"+F(o)+"  +"+5*(b-a)+" elmas",2.2f);Ses.Ding(523,659,784,1046,1318);}));}}
 IEnumerator Sonra(float s,Action a){yield return new WaitForSecondsRealtime(s);a();}
 public void Ev(string k,float n=1,bool abs=false){if(st==Durum.Menu)return;for(int i=0;i<D.gorev.Count;i++){var m=D.gorev[i];if(m.k!=k||m.ok)continue;m.p=abs?Mathf.Max(m.p,n):m.p+n;if(m.p>=m.n){m.ok=true;D.para+=m.r;D.elmas++;D.sonGorev=k;Say("Görev tamam: "+GYazi(m)+"  +₺"+F(m.r),3.2f);Ses.Ding(784,988,1175,1568);D.gorev.Remove(m);GorevDoldur();XpEkle(250);Kayit.Yaz();return;}}}
 /* ---------- kare ---------- */
 float fpsT;int fpsN,kademe;public int fps=60;
 void Update(){if(st==Durum.Yukleniyor)return;float dt=Mathf.Min(.05f,Time.unscaledDeltaTime);fpsN++;fpsT+=Time.unscaledDeltaTime;if(fpsT>1){fps=Mathf.RoundToInt(fpsN/fpsT);fpsT=0;fpsN=0;}EkranTick();AkiciTick();
  ui.Girdi();if(st!=Durum.Oyun&&Vitrin.Isle())SetTime();if(st==Durum.Mola){Ses.RadyoAcik=true;return;}Kare(dt);}
 public void Kare(float dt){if(slow>0&&st!=Durum.Menu){slow-=dt;dt*=.3f;}
  if(st==Durum.Oyun)Oyna(dt);else if(st==Durum.Bitti){P.v=Mathf.Max(0,P.v-14*dt);P.s+=P.v*dt;if(P.hp<=0&&R()<dt*14)Puff(P.x,1,P.s+1.2f,C_kara,(R()-.5f)*2,2,0,1.5f,.7f,2);}
  Trafik(dt);DebTick(dt);ModGor(dt);YolGor();Gorsel(dt);if(st!=Durum.Menu){ui.Hud();if((popT-=dt)<0)ui.PopKapat();if((sayT-=dt)<0)ui.SoyleKapat();}SesTick();}
}
public static class Titresim{
#if UNITY_ANDROID && !UNITY_EDITOR
 static AndroidJavaObject v;public static void Kisa(long ms){try{if(v==null){using var p=new AndroidJavaClass("com.unity3d.player.UnityPlayer");using var a=p.GetStatic<AndroidJavaObject>("currentActivity");v=a.Call<AndroidJavaObject>("getSystemService","vibrator");}v?.Call("vibrate",ms);}catch(Exception){}}
 // Ekran kenarındaki geri kaydırma hareketi, sol tuşa basışı bekletmesin
 public static void KenarSerbest(){try{using var s=new AndroidJavaClass("android.os.Build$VERSION");if(s.GetStatic<int>("SDK_INT")<29)return;using var p=new AndroidJavaClass("com.unity3d.player.UnityPlayer");var a=p.GetStatic<AndroidJavaObject>("currentActivity");int n=Mathf.Max(Display.main.systemWidth,Display.main.systemHeight);a.Call("runOnUiThread",new AndroidJavaRunnable(()=>{try{using var w=a.Call<AndroidJavaObject>("getWindow");using var d=w.Call<AndroidJavaObject>("getDecorView");using var l=new AndroidJavaObject("java.util.ArrayList");using var r=new AndroidJavaObject("android.graphics.Rect",0,0,n,n);l.Call<bool>("add",r);d.Call("setSystemGestureExclusionRects",l);}catch(Exception){}}));}catch(Exception){}}
#else
 public static void Kisa(long ms){}public static void KenarSerbest(){}
#endif
 // Unity'nin titreşim iznini bildirime eklemesi için
#if UNITY_ANDROID
 static void Izin()=>Handheld.Vibrate();
#endif
}
}
