using System;
namespace SK{
/// <summary>Bir motorun ses kimliği. Uzunluklar metre, süreler milisaniye, frekanslar Hz.</summary>
public class SesTanim{
 public string ad="";
 /// <summary>Ateşleme anları (720 derecelik çevrim) ve her silindirin bağlı olduğu egzoz kolu.</summary>
 public float[] atesleme={0,180,360,540};public int[] kol={0,0,0,0};
 /// <summary>Egzoz manifoldu boru boyları; eşit değilse ritim topallar (boxer, çapraz krank V8).</summary>
 public float[] manifold={.4f,.4f,.4f,.4f};
 public float rolanti=800,kirmizi=6200,hacim=.45f,boru=2.6f,yansima=.45f,susturucu=900,aciklik=.4f,hisirti=.35f,duzensiz=.05f;
 /// <summary>Gövde/susturucu tınıları: frekans, keskinlik, seviye üçlüleri.</summary>
 public float[] tini={110,2,.8f,260,2.5f,.5f,620,3,.3f};
 public float emme=.3f,emmeHz=260,supap=.1f,supapHz=4200,dizel,disli,disliHz=30,turbo,turboHz=7000,patlama,seviye=1;
 /// <summary>0 yok, 1 tıslama, 2 kesik kesik (flutter).</summary>
 public int bosaltma;
 public bool elektrik,havaliFren;public float korna1=400,korna2=500,kornaKalin=.5f;
}
/// <summary>
/// Motor sesini gerçek zamanlı üretir: her ateşlemede bir egzoz darbesi doğar, manifold ve egzoz borusunda
/// yankılanır, susturucudan geçer. Emme, supap, dizel vuruntusu, turbo ve dişli sesi ayrı katmanlardır.
/// Unity'ye bağlı değildir; Isle ses iş parçacığında, alan yazmaları ana iş parçacığında çalışır.
/// </summary>
public class MotorSes{
 public readonly SesTanim T;
 /// <summary>Hedefler: devir (dev/dk), gaz (0-1), seviye, tekerlek hızı (m/sn), perde çarpanı (Doppler), egzoz açıklığı eki.</summary>
 public volatile float Devir,Gaz,Seviye,Hiz,Perde=1,Acik,TurboEk;
 /// <summary>Boşta gaz verilirken devir kesici çalışsın.</summary>
 public volatile bool Kesici;volatile bool marsIste;
 readonly float hz,dt;readonly int n;readonly float[] an,mg,sg;readonly float[] bek;readonly int kolN;
 readonly Kol[] kollar;readonly Suz[] tini;readonly Suz emS=new Suz(),supS=new Suz(),diz1=new Suz(),diz2=new Suz(),bosS=new Suz();
 uint rn=2463534242;float dev,gaz,sev,faz,gezin,gezHedef,al1,al2,pr,yg,kazanc=1;int sira;
 float em1,em2,tk,dk,tur,turF,turF2,disF,bosE,bosF,kesF,oncekiGaz,kEm1,kEm2,kTk,kDk;int marsT=-1,marsUz;float marsF,parla,ev1,ev2,ev3,hiz,pat;int patN;
 class Kol{public float h1,h2,s1,s2,lp,g;public float[] t;public int w,d;}
 /// <summary>Bant geçiren rezonatör.</summary>
 class Suz{float b,a1,a2,x1,x2,y1,y2;public float G;public void Ayar(float f,float q,float hz){f=Math.Min(f,hz*.42f);double w=2*Math.PI*f/hz,al=Math.Sin(w)/(2*q),a0=1+al;b=(float)(al/a0);a1=(float)(-2*Math.Cos(w)/a0);a2=(float)((1-al)/a0);}
  public float Gec(float x){float y=b*(x-x2)-a1*y1-a2*y2+1e-20f;x2=x1;x1=x;y2=y1;y1=y;return y;}}
 float Rn(){rn^=rn<<13;rn^=rn>>17;rn^=rn<<5;return rn*4.656613e-10f-1f;}
 static float Us(double ms,float hz)=>(float)Math.Exp(-1000.0/(ms*hz));
 readonly float kh1,kh2,ks1,ks2;
 public MotorSes(SesTanim t,int ornekleme,float kazanc=0){T=t;hz=ornekleme;dt=1f/hz;n=t.atesleme.Length;an=new float[n];mg=new float[n];sg=new float[n];bek=new float[n];
  for(int i=0;i<n;i++){an[i]=t.atesleme[i]/720f;mg[i]=t.manifold[i%t.manifold.Length]/480f*hz;bek[i]=-1;sg[i]=1+Rn()*t.duzensiz*1.4f;kolN=Math.Max(kolN,t.kol[i%t.kol.Length]+1);}
  kollar=new Kol[kolN];for(int i=0;i<kolN;i++){float b=t.boru*(i==0?1:1.17f);int d=Math.Max(8,(int)(2*b/520f*hz));kollar[i]=new Kol{d=d,t=new float[d+1],g=i==0?1:.62f};}
  // büyük silindir daha uzun ve tok darbe verir
  float bh=(float)Math.Pow(t.hacim/.45,.45);kh1=Us(1.5*bh,hz);kh2=Us(.22*bh*(1.25-.5*t.aciklik),hz);ks1=Us(5.5*bh,hz);ks2=Us(1.6*bh,hz);
  tini=new Suz[t.tini.Length/3];for(int i=0;i<tini.Length;i++){tini[i]=new Suz{G=t.tini[i*3+2]};tini[i].Ayar(t.tini[i*3],t.tini[i*3+1],hz);}
  emS.Ayar(t.emmeHz,1.8f,hz);supS.Ayar(t.supapHz,1.4f,hz);diz1.Ayar(1150/bh,2.2f,hz);diz2.Ayar(2700/bh,2.6f,hz);kEm1=Us(3.2*bh,hz);kEm2=Us(.8*bh,hz);kTk=Us(.9,hz);kDk=Us(1.1*bh,hz);
  dev=Devir=t.rolanti;this.kazanc=kazanc>0?kazanc:Olc(t,ornekleme);}
 /// <summary>Araçlar farklı tınlasın ama biri ötekini bastırmasın diye üç devirde ölçülen ortalama seviye eşitlenir.</summary>
 static float Olc(SesTanim t,int hz){double e=0;int m=0;var b=new float[hz/5];for(int k=0;k<3;k++){var s=new MotorSes(t,hz,1){Gaz=1,Seviye=1,Hiz=10+k*15};s.dev=s.Devir=t.rolanti+(t.kirmizi-t.rolanti)*(.25f+k*.25f);s.gaz=s.sev=1;Array.Clear(b,0,b.Length);s.Isle(b,b.Length);for(int i=b.Length/4;i<b.Length;i++){e+=b[i]*b[i];m++;}}return .2f*t.seviye/(float)Math.Sqrt(e/m+1e-9);}
 public float Kazanc=>kazanc;
 /// <summary>Marş: çalıştırıcı döner, motor tutunca devir bir an yükselir.</summary>
 public void Mars()=>marsIste=true;
 void Atesle(int c,float kes){float g=gaz,o=(dev-T.rolanti)/(T.kirmizi-T.rolanti);o=o<0?0:o>1?1:o;
  // kesicide ya da marşta silindir ateşlemez, yalnız hava basar
  bool don=marsT>=0,bos=Kesici&&kesF<.5f&&dev>T.kirmizi*.97f;float a=don?.16f:bos?.05f:(.34f+.66f*g+.3f*(1-g)*(1-Math.Min(1,o*3)))*(.62f+.38f*o)*sg[c]*(1+Rn()*(T.duzensiz*(1.6f-o)+(g<.1f&&o>.2f?.16f:0)));
  if(g<.12f&&!don&&T.patlama>0&&o>.32f&&patN<=0&&Rn()*.5f+.5f<T.patlama*(.05f+.3f*pat))patN=1+(int)((Rn()*.5f+.5f)*3);
  var k=kollar[T.kol[c%T.kol.Length]];if(patN>0&&g<.12f){patN--;a+=(1.1f+Rn()*.8f)*T.patlama*(1-.4f*o);}
  k.h1+=a*(float)Math.Pow(kh1,kes);k.h2+=a*(float)Math.Pow(kh2,kes);k.s1+=a*.42f;k.s2+=a*.42f;}
 /// <summary>n örneği hedefe ekler (tek kanal).</summary>
 public void Isle(float[] o,int adet){if(marsIste){marsIste=false;marsUz=(int)(hz*(T.dizel>0?.95f:.65f));parla=0;marsT=0;dev=0;}if(T.elektrik){Elektrik(o,adet);return;}
  float r=(dev-T.rolanti)/(T.kirmizi-T.rolanti);r=r<0?0:r>1.1f?1.1f:r;float ac=Math.Min(1,T.aciklik+Acik);
  // gaz açıldıkça ve egzoz serbestleştikçe tiz geçer
  float fc=T.susturucu*(1+Acik*1.6f)*(.5f+.55f*gaz+.45f*r),kl=1-(float)Math.Exp(-2*Math.PI*Math.Min(fc,hz*.4f)/hz),kr=1-(float)Math.Exp(-2*Math.PI*(1400+3600*ac)/hz),kd=1-(float)Math.Exp(-dt/.022f),kg=1-(float)Math.Exp(-dt/.03f),ks=1-(float)Math.Exp(-dt/.04f),kp=1-(float)Math.Exp(-2*Math.PI*650/hz);
  float hisir=T.hisirti*(.35f+.65f*gaz)*(.5f+.7f*r),sur=1+2.4f*ac*(.3f+.7f*gaz),emG=T.emme*(.06f+.94f*gaz*gaz)*(.5f+.8f*r)*3.2f,supG=T.supap*(.5f+.7f*r)*1.7f,dzG=T.dizel*(1.05f-.35f*r)*(.75f+.35f*gaz)*1.5f,disG=T.disli*.05f*Math.Min(1,Hiz/12)*(.45f+.55f*gaz);
  float tb=T.turbo+TurboEk,tH=gaz*Math.Min(1,.12f+r*1.25f);if(oncekiGaz>.6f&&Gaz<.3f){if(tur>.4f&&T.bosaltma>0){bosE=tur;bosF=0;}pat=1;}oncekiGaz=gaz;pat*=(float)Math.Exp(-adet*dt/1.1f);
  float tk1=1-(float)Math.Exp(-dt/(tH>tur?.38f:.22f));if(bosE>.01f)bosS.Ayar(T.bosaltma==2?1700+900*bosE:2300+2600*bosE,1.1f,hz);
  // rölantide devir hafifçe gezinir
  gezHedef=Rn()*T.duzensiz*.45f*(1-Math.Min(1,r*4));
  float supP=0;int yol=n;
  for(int i=0;i<adet;i++){
   gezin+=(gezHedef-gezin)*.0004f;float h=Devir;if(marsT>=0){h=(T.dizel>0?190:230)*(1+.12f*(float)Math.Sin(faz*yol*6.2832f));if(++marsT>marsUz){marsT=-1;parla=1;}}
   dev+=(h*(1+gezin)-dev)*(marsT>=0?kd*3:kd);gaz+=(Gaz-gaz)*kg;sev+=(Seviye-sev)*ks;if(parla>0.001f)parla*=1-dt/.32f;kesF+=17*dt;if(kesF>=1)kesF-=1;
   float d=(dev+parla*T.rolanti*.95f)*Perde*dt/120f;faz+=d;
   while(true){if(sira>=n){if(faz<1)break;faz-=1;sira=0;}if(faz<an[sira])break;float g=(faz-an[sira])/d;bek[sira]=mg[sira]+1-g;em1+=1;em2+=1;tk=1;if(T.dizel>0)dk+=(marsT>=0?.1f:1)*(1+Rn()*.35f);sira++;}
   for(int c=0;c<n;c++)if(bek[c]>=0&&(bek[c]-=1)<0)Atesle(c,-bek[c]);
   float eg=0;for(int c=0;c<kolN;c++){var k=kollar[c];k.h1*=kh1;k.h2*=kh2;k.s1*=ks1;k.s2*=ks2;float p=k.h1-k.h2+k.s1-k.s2,x=p*(1+Rn()*hisir);
     // açık uçtan ters işaretle dönen dalga
     float geri=k.t[k.w];k.lp+=(geri-k.lp)*kr;float y=x-k.lp*T.yansima;k.t[k.w]=y;if(++k.w>=k.d)k.w=0;eg+=y*k.g;}
   // yavaş basınç kayması atılır, susturucu iki kademe süzer
   yg+=(eg-yg)*.0045f;float e=eg-yg;al1+=(e-al1)*kl;al2+=(al1-al2)*kl;float s=al2*.75f+al1*.25f*ac+e*.05f*ac;for(int c=0;c<tini.Length;c++)s+=tini[c].Gec(e)*tini[c].G;
   s*=sur;s=s/(1+Math.Abs(s)*(.25f+.5f*ac))/(.6f+.4f*sur);
   pr+=(s-pr)*kp;s+=(s-pr)*1.5f; // telefon hoparlöründe duyulan orta-tiz bölge öne çıkar
   em1*=kEm1;em2*=kEm2;s+=emS.Gec((em1-em2)*(1+Rn()*.3f))*emG;
   tk*=kTk;supP=supS.Gec(tk*Rn());s+=supP*supG;
   if(dk>1e-4f){dk*=kDk;float z=dk*(.55f+Rn());s+=(diz1.Gec(z)*1.1f+diz2.Gec(z)*.8f)*dzG;}
   if(marsT>=0){marsF+=(dev*1.9f+40)*dt;if(marsF>=1)marsF-=1;s=s*.6f+(marsF*2-1)*.05f+Rn()*.02f;}
   if(disG>0){hiz+=(Hiz-hiz)*.0005f;disF+=hiz*T.disliHz*Perde*dt;if(disF>=1)disF-=(int)disF;s+=((float)Math.Sin(disF*6.2832f)+.3f*(float)Math.Sin(disF*12.5664f))*disG;}
   if(tb>0){tur+=(tH-tur)*tk1;turF+=T.turboHz*(.22f+.78f*tur)*Perde*dt;if(turF>=1)turF-=1;s+=((float)Math.Sin(turF*6.2832f)*.02f+Rn()*.012f)*tb*tur*tur;
    if(bosE>.01f){bosE*=1-dt/(T.bosaltma==2?.2f:.13f);bosF+=(20+16*bosE)*dt;if(bosF>=1)bosF-=1;s+=bosS.Gec(Rn())*bosE*(T.bosaltma==2?1.5f*(1-bosF)*(1-bosF):.8f)*tb;}}
   o[i]+=s*sev*kazanc;}}
 /// <summary>Elektrikli: motor sargı tonları, evirici vızıltısı ve dişli; gaz kesince geri kazanım tonu.</summary>
 void Elektrik(float[] o,int adet){float ks=1-(float)Math.Exp(-dt/.04f),kg=1-(float)Math.Exp(-dt/.05f);
  for(int i=0;i<adet;i++){hiz+=(Hiz*Perde-hiz)*.0006f;gaz+=(Gaz-gaz)*kg;sev+=(Seviye-sev)*ks;float f=hiz*4.6f,y=.25f+.75f*gaz,v=Math.Min(1,hiz/4),yk=Math.Min(1,hiz/50);
   ev1+=f*4*dt;if(ev1>=1)ev1-=(int)ev1;ev2+=f*8.93f*dt;if(ev2>=1)ev2-=(int)ev2;ev3+=(5200+f*2)*dt;if(ev3>=1)ev3-=1;turF2+=f*24*dt;if(turF2>=1)turF2-=(int)turF2;
   float a=(float)Math.Sin(ev1*6.2832f),b=(float)Math.Sin(ev2*6.2832f+a*.6f*gaz),c=(float)Math.Sin(ev3*6.2832f),d=(float)Math.Sin(turF2*6.2832f);
   al1+=(Rn()-al1)*.05f;o[i]+=(a*.5f+b*.34f*(1-.4f*yk)+d*.1f*(1-yk)+c*.05f*(1-.7f*yk)*gaz+al1*.5f*yk)*y*v*sev*kazanc;}}
}
}
