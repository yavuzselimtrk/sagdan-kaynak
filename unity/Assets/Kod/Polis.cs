using System;using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>Takibin durumu. lv = yıldız (0: aranmıyorsun), h = suç birikimi, ara = izini kaybettirme çubuğu.</summary>
public class Pol{public float h,sp,b,calm,bl=10,sk=9,ag=6,ro,nr=1e3f,si,gs,ht,ara,kay,sure,dev,mega=5,pit,kutu,hel=4,yeni,yak,ln;public int lv,max,taban=1,kd,esc,g=-1,cr;public bool gp,arama,heli,kutuS,arS;}
/// <summary>
/// Polisten kaç: yıldızlı takip. Yıldızsızken yol kenarında ve trafikte devriyeler vardır; suç işleyeni gören peşine takılır.
/// 1: takip ve ihtar. 2: yandan ve arkadan vurma, kapan. 3: barikat, arkadan döndürme. 4: helikopter, önünü kesen ağır ekip, kıskaç. 5: bütün ekipler.
/// Görüş menzilinden çıkınca arama başlar; çubuk dolana kadar görünmezsen takip biter.
/// </summary>
public partial class Oyun{
 public const int EKIP_N=8;static readonly int[] EKIP={0,2,3,5,6,8};
 public const float DEVRIYE_HIZ=110;// km/sa; devriye bunun üstünü durdurmak ister
 static readonly string[] YILDIZ={"","","İki yıldız: vurmaya başladılar, kapan da kuruyorlar","Üç yıldız: barikat var, açık şeridi bul","Dört yıldız: helikopter ve ağır ekipler yolda!","Beş yıldız: bütün ekipler peşinde!"};
 static readonly string[] MEGA={"sağa çek ve dur!","motoru kapat, kenara yanaş!","kaçma, plakanı aldık!","son ihtar, dur!"};
 public float PolGorus=>80+pz.lv*7;public float PolAraSure=>6+pz.lv*1.6f;
 /* ---------- ekip çıkarma ve kaldırma ---------- */
 void PolOff(Arac u){u.on=false;u.bek=0;u.Gor(false);if(u.cu)ekipL(u.i,true).enabled=ekipL(u.i,false).enabled=false;}
 public void PolSifirla(){foreach(var u in POL)PolOff(u);foreach(var u in BLK)PolOff(u);spkOn=false;kapan.enabled=false;heli.GetComponent<MeshRenderer>().enabled=pervane.GetComponent<MeshRenderer>().enabled=projektor.enabled=false;helY=30;spk=0;pz=new Pol();}
 int PolSay(){int n=0;foreach(var u in POL)if(u.on)n++;return n;}
 Arac PolYeni(string k,float s,float x,float v){foreach(var u in POL)if(!u.on){Dress(u,k);u.on=true;u.hit=u.dm=u.rot=u.vx=u.off=u.sx=u.atk=u.rv=u.st=u.pit=u.ram=u.ak=u.gec=u.vurT=u.yav=0;u.ez=0;u.ro=0;u.bek=0;u.dead=u.ku=false;u.s=s;u.x=x;u.ln=Yol.Son(s);u.lc=99;u.go=-9;u.v=v;u.vt=50;u.pd=s-P.s;return u;}return null;}
 void PolSpawn(){float s=P.s-70-R()*25;int l=Yol.Rast(s);var u=PolYeni(pz.lv>2&&R()<.35f?"polis2":"polis",s,Yol.LN[l],P.v+5);if(u!=null)u.ln=l;}
 /// <summary>Emniyet şeridinde bekleyen ekip. tur 1: radar devriyesi, 2: takibe çağrılmış ya da arayan ekip.</summary>
 bool PolBekle(float a,int tur,bool agir=false){for(int n=0;n<14;n++,a+=20){if(!PolKenar(a))continue;var u=PolYeni(agir||tur==2&&pz.lv>2&&R()<.4f?"polis2":"polis",a,8.75f,0);if(u==null)return false;u.bek=tur;return true;}return false;}
 bool PolKenar(float a){if(!Yol.Omuz(a)||!Yol.Omuz(a-25)||!Yol.Omuz(a+25)||RmpVar(a-60,a+60)||spkOn&&Mathf.Abs(spkS-a)<60||BLK[0].on&&Mathf.Abs(BLK[0].s-a)<70)return false;foreach(var q in ARZ)if(Mathf.Abs(q.s-a)<45)return false;foreach(var q in POL)if(q.on&&Mathf.Abs(q.s-a)<30)return false;return true;}
 /// <summary>Trafikte normal hızla giden devriye.</summary>
 bool PolGez(float s){int l=Yol.Rast(s);foreach(var o in act)if(Mathf.Abs(o.s-s)<14&&Mathf.Abs(o.x-Yol.LN[l])<2.4f)return false;var u=PolYeni("polis",s,Yol.LN[l],21);if(u==null)return false;u.ln=l;u.bek=3;return true;}
 /// <summary>Ağır ekip: ileride kenardan aynı yöne katılır, öne geçip yolunu keser.</summary>
 void PolAgir(){if(PolBekle(P.s+230+R()*60,2,true)){Say("Ağır ekip ileriden katılıyor, önünü kesecek!",3);Ses.Ding(300,300,240);}}
 static int Yakin(float x,float s){int b=Yol.Ilk(s);for(int l=b;l<=Yol.Son(s);l++)if(Mathf.Abs(Yol.LN[l]-x)<Mathf.Abs(Yol.LN[b]-x))b=l;return b;}
 public void PolWreck(Arac u,string yazi,bool ben=true){if(u.ku||!u.on)return;var z=pz;int lv=Mathf.Max(1,z.lv);u.ku=true;u.bek=0;u.hit=1.5f;int k=(u.x!=P.x?u.x-P.x:R()-.5f)>0?1:-1;u.vx=k*(3+R()*3);u.rv=k*(1.5f+R()*2);SmashT(u,15,'F');z.kd++;z.h+=ben?.16f:.05f;z.sp=Mathf.Max(z.sp,4);int p=(ben?300:100)*lv,c=ben?150:50;Ses.Gurultu(.5f*Cl(1-Mathf.Abs(u.s-P.s)/170,0,1),700,.5f);if(!ben&&Mathf.Abs(u.s-P.s)>70)return;sc+=p;cash+=c;P.bo=Mathf.Min(1,P.bo+.2f);Pop(yazi,"+"+F(p)+"  ₺"+c);Ses.Ding(440,660,880);for(int i=0;i<8;i++)if(i%2>0)Puff(u.x,.8f,u.s,C_kiv,(R()-.5f)*2,3,u.v*.7f,.4f,.1f);else Puff(u.x,.8f,u.s,C_toz,(R()-.5f)*2,1.2f,u.v*.5f,1,.7f,1.8f);}
 float PolSpot(float a){int n=0;bool Kotu(){if(!Yol.Omuz(a)||Yol.Serit(a)<4||Yol.Serit(a+20)<4||Yol.Serit(a-20)<4||RmpVar(a-75,a+75))return true;foreach(var q in ARZ)if(Mathf.Abs(q.s-a)<45)return true;foreach(var q in POL)if(q.on&&q.bek is 1 or 2&&Mathf.Abs(q.s-a)<40)return true;return spkOn&&Mathf.Abs(spkS-a)<170||BLK[0].on&&Mathf.Abs(BLK[0].s-a)<190;}while(n++<30&&Kotu())a+=20;return a;}
 void PolBlock(){var z=pz;float s=PolSpot(P.s+430);int g=(int)(R()*4);if(s-P.s>475)return;z.g=g;z.gs=s;z.gp=false;foreach(var q in T)if(q.bag==null&&q.s>s-70&&q.s<s+45)q.s=P.s-500;int j=0;for(int l=0;l<5;l++){if(l==g)continue;var b=BLK[j++];Dress(b,j==2||z.lv>4&&j==3?"polis2":"polis");b.on=true;b.s=s+(l%2>0?1.5f:-1.5f);b.x=l<4?Yol.LN[l]:8.75f;b.ln=Mathf.Min(3,l);b.off=b.v=b.vt=b.vx=b.hit=b.ps=b.rv=0;b.dead=false;b.pd=b.s-P.s;b.lc=99;b.rot=(l%2>0?-1:1)*.42f;b.w=1.5f;b.tow=0;b.ch=null;}Say("Barikat! "+new[]{"En sol","Soldan ikinci","Sağdan ikinci","En sağ"}[g]+" şerit açık",3.2f);Ses.Ding(300,300);}
 void PolSpike(){float s=PolSpot(P.s+380);if(s-P.s>470)return;bool l=R()<.5f;spkOn=true;spkHit=false;spkS=s;spkX=l?-3.4f:3.4f;Say("Yolda kapan var, "+(l?"sağa":"sola")+" geç",2.8f);Ses.Ding(300,240);}
 /* ---------- Trafik() kancaları ---------- */
 /// <summary>Kenarda bekleyen ekibi çizer; olağan sürüşe geçecekse false.</summary>
 bool PolOzel(Arac t,float dt){if(t.ku||t.hit>0||t.dead||t.bek!=1&&t.bek!=2)return false;t.v=t.rot=0;
  float d=t.s-P.s;bool g=Gorunur(d);t.Gor(g);if(g){t.t.localPosition=new Vector3(t.x,0,d);t.t.localRotation=Depo.Y(t.rot);t.bk.enabled=false;t.Uzaklik(d,golge);t.Don(t.v,dt);}return true;}
 float PolHiz(Arac t){int l=pz.lv;if(st==Durum.Bitti)return Cl(P.v+Cl((P.s-t.s-8)*.5f,-10,8),0,25);if(t.bek==3)return 21;if(pz.arama)return 22+l*2;
  // hızları sürdüğün araca göre artar ama bir tavanı var: hızlı araba düşük yıldızda gerçekten kaçar
  float en=Mathf.Min(P.vm*(.93f+.035f*l)+2,62+l*5);if(t.yav>0)en*=.7f;if(t.ram>0)return Mathf.Min(P.v+8+l,en+5);if(t.ro==3&&t.s>P.s&&pz.kutu>.4f)return Mathf.Max(0,P.v-1-Mathf.Min(3.5f,pz.kutu*1.6f));return Cl(P.v+Cl((P.s-t.s+t.go)*.5f,-10,6.5f+l*1.4f),0,en);}
 float PolX(Arac t){float s=t.s;if(t.bek==3||pz.arama)return Yol.LN[Mathf.Clamp(t.ln,Yol.Ilk(s),Yol.Son(s))];if(BLK[0].on&&pz.gs-s>-4&&pz.gs-s<60)return Yol.LN[pz.g];if(spkOn&&t.i%3>0&&spkS-s>0&&spkS-s<45)return Yol.LN[spkX<0?2:1];
  if(Mathf.Abs(s-P.s)<26){float x=Cl(P.x+t.sx,Yol.Sol(s)+1,Yol.Sag(s)-1.05f);return PolBos(t,x)?x:t.sx!=0&&s<P.s-4&&PolBos(t,P.x)?P.x:t.x;}return Yol.LN[Mathf.Clamp(t.ln,Yol.Ilk(s),Yol.Son(s))];}
 /// <summary>O hizaya geçerken trafikteki bir araca çarpar mı? Ekipler boş yere trafiğe dalmasın.</summary>
 bool PolBos(Arac t,float x){float a=Mathf.Min(x,t.x),b=Mathf.Max(x,t.x);foreach(var o in act){if(o==t||o.cu)continue;float d=o.s-t.s,l=(o.L+t.L)/2;if(d<-l-1-Mathf.Max(0,o.v-t.v)*.5f||d>l+2+Mathf.Max(0,t.v-o.v)*1.1f)continue;float w=Ex(o)+t.w+.15f;if(o.x>a-w&&o.x<b+w&&Mathf.Abs(o.x-x)<Mathf.Abs(t.x-x)+w&&!(Mathf.Abs(o.x-t.x)<w&&Mathf.Abs(x-o.x)>w))return false;}return true;}
 /// <summary>Önü en açık ve oyuncuya en yakın şeridi seçer.</summary>
 void PolSerit(Arac u){float s=u.s;int a=Mathf.Max(Yol.Ilk(s),u.ln-1),b=Mathf.Min(Yol.Son(s),u.ln+1),iyi=Mathf.Clamp(u.ln,Yol.Ilk(s),Yol.Son(s));float en=-1e9f;for(int l=a;l<=b;l++){if(l!=u.ln&&!LaneFree(u,Yol.LN[l],7,4))continue;float bos=80;foreach(var o in act){float d=o.s-s;if(o!=u&&d>0&&d<bos&&Mathf.Abs(o.x-Yol.LN[l])<1.9f&&!(o.cu&&!o.ku&&o.bek==0))bos=d;}float p=bos-Mathf.Abs(Yol.LN[l]-P.x)*2-(l!=u.ln?6:0);if(p>en){en=p;iyi=l;}}u.ln=iyi;u.lc=99;}
 /* ---------- ekibin oyuncuya teması ---------- */
 /// <summary>Polisin kendi vuruşları: yandan itme, arkadan döndürme, arkadan dürtme. Kalan temaslar Temas()'ta.</summary>
 bool PolTemas(Arac o,float d,float dx,float ol,float ow){if(!o.cu||o.ku||o.hit>0||o.dead||o.bek is 1 or 2)return false;int l=Mathf.Max(1,pz.lv);float s=dx>0?1:-1;
  float px=ow-Mathf.Abs(dx),pz_=ol-Mathf.Abs(d);
  if(px<pz_&&px<.9f){bool ben=P.vx*s>1.2f;P.x-=s*px*(ben?.35f:.7f);o.x+=s*px*(ben?.75f:.4f);
   if(o.pit>0&&d<-.6f&&!pv.moto&&P.y<.05f){o.pit=0;pz.pit=9-l+R()*4;P.v*=.9f;P.vx=-s*1.6f;PolSavur(s*(1.5f+.18f*l));if(P.inv<=0){PolEz(o,5,s>0?'L':'R');PolVur(5,o,s>0?'R':'L',-pvL*.35f);P.inv=.6f;}Say("Arkandan döndürdü! Ters kır, gazı bırakma",1.8f);return true;}
   if(P.inv<=0){float q=ben?4+Mathf.Abs(P.vx)*1.2f:3+l*.5f;PolEz(o,q,s>0?'L':'R',-d*.5f);if(ben)Crash(q,o,s>0?'R':'L',-d*.5f);else PolVur(q,o,s>0?'R':'L',-d*.5f);P.inv=.5f;}
   P.vx=-s*(ben?1.4f:pv.moto?1.5f:2+.35f*l);o.atk=-.1f;return true;}
  if(d<0){float r=o.v-P.v;o.s=P.s-ol;if(r>1.2f){P.v+=r*.3f;if(P.inv<=0){PolEz(o,2+r*.6f,'F',-dx*.5f);PolVur(2+r*.7f,o,'B',dx*.5f);if(l>2&&!pv.moto&&Mathf.Abs(dx)>.5f)P.yr+=s*r*.07f;P.inv=.7f;}o.ram=0;o.atk=-.1f;}o.v=Mathf.Min(o.v,P.v);return true;}
  return false;}
 /// <summary>Arkaya vurulunca burnu döndürür (sağa artı). Kayma fiziği değişirse yalnız burası uyarlanır.</summary>
 void PolSavur(float donus)=>Savrul(donus,0);
 /// <summary>Ekip arabasının dayanıklılığı: oyuncunun arabasıyla aynı darbe toplamı (Crash'teki .0115 can payı); ağır ekip biraz daha dayanıklı.</summary>
 static float PolCan(Arac u)=>u.k=="polis2"?115:87;
 /// <summary>Görünen ezilme gerçek hasarı izler; her sürtmede parça dökülmez.</summary>
 void PolEz(Arac u,float d,char yan,float of=0){int hak=1+(int)(u.dm/PolCan(u)*6);if(u.ez>=hak)return;u.ez++;SmashT(u,Mathf.Min(d,3.5f+u.dm*.12f),yan,of);}
 // polisin kendi vurduğu darbe ekibe hasar vermez, kovalamaya devam eder
 void PolVur(float q,Arac o,char yan,float of){float d=o.dm;o.dm=-99;Crash(q,o,yan,of);o.dm=d;}
 /// <summary>Trafiğe ya da engele çarpan ekip hasar alır, savrulur, ayaktaysa takibe döner.</summary>
 void PolCarp(Arac u,float rv,float dx){if(u.vurT>t)return;u.vurT=t+.9f;float d=Mathf.Min(30,rv);u.dm+=d;if(u.dm>PolCan(u)){PolWreck(u,"Ekip trafiğe girdi",false);return;}PolEz(u,d,'F',dx*.5f);u.v*=.45f;u.hit=.6f;u.vx=(dx>0?-1:1)*2.4f;u.rv=(dx>0?-1:1)*.35f;}
 /* ---------- takip ---------- */
 void PolGoruldu(string neden,Arac u){var z=pz;z.lv=Mathf.Clamp(z.taban,1,5);z.max=Mathf.Max(z.max,z.lv);z.h=z.lv-1+.05f;z.sure=z.kay=z.ara=0;z.arama=false;z.yeni=1.2f;z.sp=2.5f;z.cr=cr;foreach(var q in POL)if(q.on&&!q.ku&&(q==u||Mathf.Abs(q.s-P.s)<130))PolKalk(q);Pop("Polis peşinde!",neden);Siren(.09f);}
 void PolKalk(Arac u){if(u.bek is 1 or 2)u.ln=Yol.Son(u.s);u.bek=0;u.lc=99;u.v=Mathf.Max(u.v,P.v*(u.s>P.s?.7f:.85f));}
 void PolKacti(){var z=pz;int p=800*z.lv,c=400*z.lv;sc+=p;cash+=c;z.esc++;z.taban=Mathf.Clamp(z.lv-1,1,3);z.lv=0;z.h=0;z.ara=z.kay=z.b=z.kutu=0;z.arama=z.heli=false;z.hel=4;z.calm=6;z.dev=3;z.cr=cr;foreach(var u in POL)if(u.on&&!u.ku){if(u.bek==2&&u.s>P.s)u.bek=1;else PolOff(u);}if(P.hp<1&&!pv.moto)P.hp=Mathf.Min(1,P.hp+.2f);Ev("polis");Pop("İzini kaybettirdin","+₺"+F(c));Ses.Ding(523,659,784,1046);}
 void PolDevriye(float dt){var z=pz;if(z.calm>0){z.calm-=dt;z.cr=cr;return;}int on_=0;foreach(var u in POL)if(u.on&&!u.ku&&u.s>P.s)on_++;if((z.dev-=dt)<0&&on_<1){bool ok=R()<.65f&&PolBekle(P.s+330+R()*60,1)||PolGez(P.s+330+R()*80);z.dev=ok?5+R()*6:1;}
  bool hz=P.v*3.6f>DEVRIYE_HIZ,em_=OnEm();foreach(var u in POL){if(!u.on||u.ku)continue;float d=u.s-P.s;if(d<-20||d>(u.bek==1?95:45))continue;string n=u.dm>0?"Ekip aracına çarptın":cr>z.cr?"Kaza yapıp kaçtın":hz?"Radar: "+Mathf.RoundToInt(P.v*3.6f)+" km/sa":em_?"Emniyet şeridi ihlali":null;if(n!=null){PolGoruldu(n,u);return;}}
  if(cr>=z.cr+3)PolGoruldu("Kaza ihbarı geldi",null);}
 void PolYildiz(float dt){var z=pz;z.sure+=dt;sc+=dt*12*z.lv;if(cr>z.cr){z.h+=.07f*(cr-z.cr);z.cr=cr;}if(!z.arama)z.h+=dt/30;int l=Mathf.Clamp(1+Mathf.FloorToInt(z.h),z.lv,5);if(l>z.lv){z.lv=l;z.max=Mathf.Max(z.max,l);z.yeni=1.2f;z.sp=Mathf.Min(z.sp,.6f);Say(YILDIZ[l],3);Siren(.09f);}}
 /// <summary>Görüş ve arama: kimse görmüyorsa çubuk dolar, biri görürse takip kaldığı yerden sürer.</summary>
 void PolArama(float dt,int kovalayan){var z=pz;bool tun=Tun(P.s),gor=z.heli&&helY<22&&!tun;foreach(var u in POL){if(gor)break;if(!u.on||u.ku)continue;float d=u.s-P.s;gor=u.bek==2?d>-15&&d<55&&(P.v*3.6f>100||Mathf.Abs(u.x-P.x)<7):Mathf.Abs(d)<(z.arama?PolGorus*.6f:PolGorus)*(tun?.7f:1);}
  if(z.sure<8)gor=true;
  if(gor){z.kay=0;if(z.arama){z.arama=false;z.ara=0;z.sp=.5f;Say("Yine görüldün, ekipler dönüyor!",2);Siren(.08f);foreach(var u in POL)if(u.on&&!u.ku&&Mathf.Abs(u.s-P.s)<130)PolKalk(u);}return;}
  z.kay+=dt;if(!z.arama&&z.kay>2){z.arama=true;z.arS=false;z.ara=0;z.sp=2;Say("Seni göremiyorlar! Yıldızlar sönene kadar görünme",3);Ses.Ding(520,660);}
  if(z.arama){z.ara+=dt/PolAraSure;if(z.ara>=1)PolKacti();}}
 void PolRol(){var z=pz;al.Sort(PolYakin);int sd=P.x>0?-1:1;for(int i=0;i<al.Count;i++){var u=al[i];u.ro=z.lv==1?(i==0&&R()<.5f?1:0):i==0?1:i==1?2:i==2&&z.lv>3?3:0;u.sd=u.ro==2?-sd:sd;}}
 static readonly Comparison<Arac> PolYakin=(a,b)=>Mathf.Abs(a.s-I.P.s).CompareTo(Mathf.Abs(b.s-I.P.s));
 readonly List<Arac> al=new();
 void TickPol(float dt){var z=pz;spk=Mathf.Max(0,spk-dt);if(spk>0){P.v-=P.v*.14f*dt;if(R()<dt*22)Puff(P.x+(R()<.5f?-1:1)*pvw*.8f,.1f,P.s-pvL*.3f,C_kiv,(R()-.5f)*2,1.4f,P.v*.6f,.25f,.08f);}
  z.yeni=Mathf.Max(0,z.yeni-dt);z.pit-=dt;if(z.lv==0)PolDevriye(dt);else PolYildiz(dt);bool tak=z.lv>0,vur=tak&&!z.arama;
  al.Clear();foreach(var u in POL)if(u.on&&!u.ku&&u.bek==0)al.Add(u);
  // takviye: kimi arkadan yetişir, kimi ileride kenarda bekler
  if(tak&&(z.sp-=dt)<0){int n=0;foreach(var u in POL)if(u.on&&!u.ku)n++;if(z.arama){z.sp=5.5f;if(n<7&&PolBekle(P.s+270+R()*60,2)&&!z.arS){z.arS=true;Say("İleride arama ekibi var: sola geç, 100’ün altına in",2.6f);}}else if(n<EKIP[z.lv]&&z.kay<=0){bool uzak=z.nr>45;z.sp=al.Count>0&&!uzak?3.2f:1.4f;if(!(n>0&&R()<(uzak?.8f:.45f)&&PolBekle(P.s+230+R()*60,2)))PolSpawn();}else z.sp=.5f;}
  if(vur&&(z.ro-=dt)<0){z.ro=2.6f+R()*2;PolRol();}
  float nr=1e3f;int close=0,yan=0;bool on3=false;
  foreach(var u in POL){if(!u.on)continue;float d=u.s-P.s,a=Mathf.Abs(d);if(u.ku){if(d<-90||d>300)PolOff(u);continue;}
   if(d<-(u.bek>0?120:260)||d>(u.bek>0?520:150)){PolOff(u);continue;}
   if(u.bek is 1 or 2){if(u.bek==2&&vur&&d<85)PolKalk(u);continue;}
   if(u.bek==0){nr=Mathf.Min(nr,a);if(a<13&&Mathf.Abs(u.x-P.x)<7)close++;u.atk-=dt;u.pit-=dt;u.ram-=dt;u.yav-=dt;bool by=vur&&u.ro is 1 or 2,pit=by&&u.ro==1&&z.lv>2&&!pv.moto;float ol=(u.L+pvL)/2,gp=pvw+u.w+(pv.moto?1.5f:.9f);
    if(vur){u.go=by?pit?-pvL*.5f:.6f:u.ro==3?10.5f-Mathf.Min(1,z.kutu*.5f)*(10.5f-ol-.8f):-(8.5f+u.i%2*5);float sk=z.lv<2?3.5f:1.9f-z.lv*.15f;
     if(by&&a<4&&P.v>5){yan++;if(u.atk<-sk-R()*1.5f){u.atk=.75f;if(pit&&z.pit<0&&P.v>14&&d<-.9f)u.pit=.75f;}}
     if(!by&&u.ro==0&&z.lv>1&&d>-26&&d<-ol-1&&P.v>12&&u.atk<-2.6f-R()*2&&Mathf.Abs(u.x-P.x)<1.6f){u.ram=1.3f;u.atk=0;}
     if(u.ro==3&&d>ol-.5f&&d<17)on3=true;u.sx=by?u.sd*(u.atk>0&&!pv.moto?gp-1.7f:gp):0;
     if(d<-55&&z.lv>1){if((u.gec+=dt)>5){PolOff(u);z.sp=Mathf.Min(z.sp,.2f);continue;}}else u.gec=0;float ist=PolHiz(u);if(u.v<ist-2&&d<-14)u.v=Mathf.Min(ist,u.v+4.5f*dt);if(d<-22&&(u.ak2-=dt)<0){u.ak2=.35f;PolSerit(u);}
     // siren yol açar; oyuncu yavaşken arkada takılan ekip boşluktan yetişir
     if(d<-32&&P.v<17){if((u.st+=dt)>3){u.st=0;float q=P.s-27;for(int l=Yol.Ilk(q);l<=Yol.Son(q);l++){bool bos=true;foreach(var o in act)if(o!=u&&!(Mathf.Abs(o.s-q)>(o.L+u.L)/2+2||Mathf.Abs(o.x-Yol.LN[l])>o.w+u.w+.2f)){bos=false;break;}if(bos){u.s=q;u.ln=l;u.x=Yol.LN[l];u.v=P.v+6;break;}}}}else if(d>=-32)u.st=0;}
    else if((u.ak2-=dt)<0){u.ak2=1.2f;PolSerit(u);}}
   if(u.bek!=3&&(u.ak-=dt)<0){u.ak=.5f;foreach(var o in T){float q=o.s-u.s;if(q>0&&q<45&&o.hit<=0&&!o.dead&&Mathf.Abs(o.x-u.x)<2&&Mathf.Abs(o.s-P.s)>12)o.ask=true;}}
   if(u.bek==0)foreach(var o in act){if(o==u)continue;float ds=o.s-u.s,dx=o.x-u.x;if(Mathf.Abs(ds)>(o.L+u.L)/2-.15f||Mathf.Abs(dx)>o.w+u.w-.12f)continue;if(o.cu){if(!o.ku)u.x-=(dx>0?1:-1)*dt*3;continue;}float rv=Mathf.Abs(u.v-o.v);if(rv>9||o.dead){if(!o.arz&&!o.dead){SmashT(o,rv,ds>0?'B':'F');o.hit=1.4f;o.vx=(dx>0?1:-1)*3;o.rv=(R()-.5f)*3;}else if(o.blk){o.hit=1;o.vx=2;o.rv=1;o.v=6;}PolCarp(u,rv,dx);break;}else u.x-=(dx>0?1:-1)*dt*3;}
   if(u.on&&!u.ku&&spkOn&&Mathf.Abs(u.s-spkS)<2.5f&&Mathf.Abs(u.x-spkX)<3.3f&&u.yav<=0){u.yav=4.5f;u.dm+=8;u.v*=.8f;if(Mathf.Abs(u.s-P.s)<70)Pop("Ekip kendi kapanına bastı","");}}
  z.nr=nr;
  // kıskaç: önde bir, yanda en az bir ekip varsa öndeki yavaşlayıp seni durdurur
  z.kutu=on3&&yan>0?z.kutu+dt:Mathf.Max(0,z.kutu-dt*1.5f);if(z.kutu>.5f&&!z.kutuS){z.kutuS=true;Say("Kıskaca alıyorlar! Yanındakini it ya da sert frenle",2.4f);}if(z.kutu<=0)z.kutuS=false;
  // yakalanma: yavaşken yanındaysalar dolar
  float ob=z.b;z.b=tak&&close>0&&P.v<9&&P.y<.3f?z.b+dt*(.14f+.045f*Mathf.Min(4,close)):Mathf.Max(0,z.b-dt*.6f);if((int)(ob*7)<(int)(z.b*7))Ses.Ding(960);
  if(z.b>=1){z.b=1;int c=250*z.lv;cash-=c;Over("Yakalandın",z.lv+" yıldızla durdun, ceza ₺"+F(c)+". "+Haciz.Isle(D.arac));return;}
  if(tak){PolArama(dt,al.Count);vur=z.lv>0&&!z.arama;}
  if(vur&&nr<30&&(z.mega-=dt)<0){z.mega=13+R()*9;Say("Megafon: "+D.plaka+", "+Sec(MEGA),2.4f);}
  // helikopter havada kaldığı sürece açık yolda seni hep görür; yakıtı bitince döner, tünel de kurtarır
  if(z.lv>3){if((z.hel-=dt)<0){z.heli=!z.heli;z.hel=z.heli?26+z.lv*2:24;Say(z.heli?"Helikopter tepende, tünelde göremez":"Helikopter yakıta gitti, şimdi kaç!",2.8f);}}else z.heli=false;
  // önünü kesen ağır ekip, barikat, kapan
  if(vur&&z.lv>3&&(z.ag-=dt)<0){z.ag=3;if(!BLK[0].on){int o=PolSay();PolAgir();if(PolSay()>o)z.ag=20-z.lv*2+R()*8;}}
  if(z.lv>2&&vur&&!BLK[0].on&&(z.bl-=dt)<0){z.bl=3;PolBlock();if(BLK[0].on)z.bl=25-z.lv*2+R()*8;}
  if(BLK[0].on){foreach(var q in T){float d=z.gs-q.s;if(q.bag==null&&d>0&&d<170&&q.ln!=z.g&&q.hit<=0&&!q.dead&&q.s>P.s+25){q.ln=z.g;q.off=0;q.lc=3;}}if(!z.gp&&P.s>z.gs+4){z.gp=true;z.h+=.08f;int p=500*Mathf.Max(1,z.lv);sc+=p;Pop("Barikatı geçtin","+"+F(p));Ses.Ding(660,880,990);}if(P.s>z.gs+75){foreach(var b in BLK)PolOff(b);z.gp=false;}}
  if(z.lv>1&&vur&&!spkOn&&(z.sk-=dt)<0){z.sk=3;PolSpike();if(spkOn)z.sk=21-z.lv*1.5f+R()*9;}
  if(spkOn){if(!spkHit&&Mathf.Abs(P.s-spkS)<1.6f+P.v*dt&&Mathf.Abs(P.x-spkX)<3.2f+pvw*.6f&&P.y<.25f){spkHit=true;spk=pv.moto?3:4.5f;P.v*=.82f;Pop("Kapana bastın","Lastikler iniyor");Ses.Gurultu(.6f,1400,.5f);shake=.6f;}if(spkS<P.s-50)spkOn=false;}
  if(tak&&(z.si-=dt)<0&&nr<200){z.si=.56f;Siren(.05f*Cl(1-nr/160,.12f,1)*(z.arama?.5f:1));}if(z.heli&&!Tun(P.s)&&(z.ht-=dt)<0){z.ht=.11f;Ses.Gurultu(.05f,180,.08f);}}
}
}
