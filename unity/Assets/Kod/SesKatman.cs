using System.Collections.Concurrent;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;
namespace SK{
/// <summary>Ses karışımının sürüş katmanları: oyuncunun motoru, yanından geçilen araçlar, lastik, yol, korna, tünel yankısı.</summary>
public partial class Ses{
 /// <summary>Yakındaki bir trafik aracının sesi; ana iş parçacığı doldurur.</summary>
 public class Gecen{public volatile MotorSes m;public volatile float sol,sag,his;public float l,r,h,p1,p2;readonly Dictionary<SesTanim,MotorSes> hazir=new();
  public object arac;public float rp=.3f,birak;public void Sec(SesTanim t){if(!hazir.TryGetValue(t,out var q))hazir[t]=q=new MotorSes(t,hz,Kaz(t));m=q;}}
 public static readonly Gecen[] Gecenler={new(),new(),new(),new()};
 /// <summary>Lastik cıyaklaması, yol uğultusu, ıslak zemin hışırtısı, nitro (0-1), tünel ve kabin (0 dışarıda, 1 içeride).</summary>
 public static volatile float LastikG,LastikF=800,YolG,IslakG,NosG,Tunel,Kabin;
 static volatile MotorSes motor;public static MotorSes Motor=>motor;static readonly Dictionary<SesTanim,MotorSes> motorlar=new();
 static readonly ConcurrentDictionary<SesTanim,float> kaz=new();
 static float Kaz(SesTanim t)=>kaz.GetOrAdd(t,q=>new MotorSes(q,hz).Kazanc);
 /// <summary>Oyuncunun aracını değiştirir: motor sesi ve korna.</summary>
 public static MotorSes Arac(string k){var t=SesTablo.Bul(k);if(!motorlar.TryGetValue(t,out var m))motorlar[t]=m=new MotorSes(t,hz,Kaz(t));if(m!=motor){m.Seviye=0;motor=m;}arac=t;KornaKur();return m;}
 static SesTanim arac;static string kornaTur="std";
 /// <summary>Garajda takılan korna; "std" aracın kendi kornasıdır.</summary>
 public static void KornaTuru(string t){kornaTur=t;KornaKur();}
 static void KornaKur(){if(kornaTur=="kamyon"){KF1=147;KF2=185;KK=1.2f;}else if(arac!=null){KF1=arac.korna1;KF2=arac.korna2;KK=arac.kornaKalin;}}
 void KatmanKur(){kaz.Clear();motorlar.Clear();motor=null;foreach(var g in Gecenler){g.m=null;g.arac=null;}LastikG=YolG=IslakG=NosG=Tunel=Kabin=0;
  // seviye ölçümü ilk karşılaşmada takılmasın diye arka planda önceden yapılır
  Task.Run(()=>{foreach(var t in SesTablo.D.Values)Kaz(t);});int[] ms={31,37,43,53};for(int i=0;i<4;i++)yanki[i]=new float[hz*ms[i]/1000];}
 float[] mb=new float[0];float[][] gb={new float[0],new float[0],new float[0],new float[0]};MotorSes calanM;
 readonly float[][] yanki=new float[4][];readonly int[] yi=new int[4];readonly float[] yl=new float[4];
 float lg,ls1,ls2,lf,lp,yo1,yo2,yg_,isg,hp1,nsg,tn,kb,kl,kr,kh,khp;
 static float Yum(float x)=>x/(1+Mathf.Abs(x)*.35f);
 void KatmanHazirla(int n){if(mb.Length<n){mb=new float[n];for(int i=0;i<4;i++)gb[i]=new float[n];}
  System.Array.Clear(mb,0,n);var h=motor;
  // araç değişince eski motor bir tampon boyunca söner, yenisi açılır
  if(h!=calanM){if(calanM!=null){calanM.Isle(mb,n);for(int i=0;i<n;i++)mb[i]*=1-(float)i/n;}calanM=h;}else h?.Isle(mb,n);
  for(int q=0;q<4;q++){var g=Gecenler[q];System.Array.Clear(gb[q],0,n);if(g.sol+g.sag+g.l+g.r>.0008f)g.m?.Isle(gb[q],n);}
  kab=Mathf.Exp(-2*Mathf.PI*Mathf.Lerp(16000,750,Mathf.Sqrt(Mathf.Clamp01(Kabin)))/hz);}
 float kab;
 /// <summary>Çift tonlu elektrikli korna; kalınlık arttıkça havalı kornaya döner.</summary>
 float Korna(float dt){if(kg<1e-4f)return 0;float b=.965f+.035f*Mathf.Min(1,kg/.12f);q1+=KF1*b*dt;if(q1>=1)q1-=1;q2+=KF2*b*dt;if(q2>=1)q2-=1;
  float x=Diyafram(q1)+Diyafram(q2);kh+=(x-kh)*Mathf.Min(1,(5200-3000*Mathf.Min(1,KK))*6.2832f*dt*.8f);khp+=(kh-khp)*.02f;return(kh-khp)*1.25f;}
 static float Diyafram(float p){float s=Mathf.Sin(p*6.2831853f),x=s+.55f*Mathf.Sin(p*12.5663706f+.6f)+.35f*s*s*s;x*=2.2f;return x/(1+Mathf.Abs(x));}
 void Katman(int i,float g,float ruzgar,float korna,out float sol,out float sag){
  lg+=(LastikG-lg)*.0009f;yg_+=(YolG-yg_)*.0004f;isg+=(IslakG-isg)*.0004f;nsg+=(NosG-nsg)*.0015f;tn+=(Tunel-tn)*.00006f;
  float ic=mb[i],o=ruzgar;
  // asfalt uğultusu ve ıslak lastik hışırtısı
  yo1+=(g-yo1)*.05f;yo2+=(yo1-yo2)*.05f;hp1+=(g-hp1)*.3f;float tiz=g-hp1;o+=yo2*2.2f*yg_+tiz*(isg*.16f+nsg*.13f)+(yo1-yo2)*nsg*.5f;
  if(lg>.002f){// tutunup bırakan lastik: titreyen iki yakın ton ve sürtünme hışırtısı
   lf+=(g-lf)*.004f;float f=LastikF*(1+lf*1.6f)/hz;ls1+=f;if(ls1>=1)ls1-=1;ls2+=f*1.034f;if(ls2>=1)ls2-=1;float x=(ls1<.38f?1:-.6f)+(ls2*2-1)*.7f;lp+=(x-lp)*.22f;o+=(lp*(.55f+lf*3)+(yo1-yo2)*2.4f)*lg*.16f;}
  float L=ic+o,R=ic+o;
  for(int q=0;q<4;q++){var c=Gecenler[q];c.l+=(c.sol-c.l)*.0012f;c.r+=(c.sag-c.r)*.0012f;c.h+=(c.his-c.h)*.0016f;if(c.l+c.r+c.h<.0008f)continue;float s=gb[q][i];
   c.p1+=(Rn()-c.p1)*.11f;c.p2+=(c.p1-c.p2)*.11f;float w=c.p2*2.6f*c.h,t=c.l+c.r+1e-6f;L+=s*c.l+w*(.25f+.75f*c.l/t);R+=s*c.r+w*(.25f+.75f*c.r/t);}
  kb+=(Kabin-kb)*.0005f;kl=L+(kl-L)*kab;kr=R+(kr-R)*kab;float kk=1+.25f*kb;L=kl*kk+korna*(1-.35f*kb);R=kr*kk+korna*(1-.35f*kb);
  if(tn>.004f){float gi=(L+R)*.5f*tn;for(int q=0;q<4;q++){var b=yanki[q];ref int w=ref yi[q];float e=b[w];yl[q]+=(e-yl[q])*.42f;b[w]=gi+yl[q]*.8f;if(++w>=b.Length)w=0;if(q%2==0)L+=e*.2f;else R+=e*.2f;}}
  sol=L;sag=R;}
}
}
