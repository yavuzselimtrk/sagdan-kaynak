using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>Bütün sesler (motor, rüzgâr, korna, çarpma, radyo) çalışma anında üretilir.</summary>
public class Ses:MonoBehaviour{
 public enum Dalga{Sinus,Ucgen,Kare,Testere}
 class S{public bool gur,yuk,muzik;public Dalga d;public float f0,f1,vol,faz,x1,x2,y1,y2,b0,b1,b2,a1,a2;public int bas,uz,t;}
 static readonly List<S> bekle=new(),calan=new();static readonly object kilit=new();
 public static float Ana=.7f,Muzik=.25f,MotorF=38,Kesim=250,MotorG,RuzgarG,KornaG;public static int Istasyon;public static bool RadyoAcik;
 static float KF1=392,KF2=494;static int hz=48000;static bool acik;
 float mf=38,mk=250,mg,rg,kg,p1,p2,q1,q2,mz=.25f,an=.7f,ly1,ly2,lx1,lx2,wy1,wy2;uint rn=2463534242;long saat;double sonraki;int adim;
 void Awake(){hz=AudioSettings.outputSampleRate;for(int i=0;i<ST.Length;i++)mel[i]=Ezgi(i);var a=GetComponent<AudioSource>();if(!a)a=gameObject.AddComponent<AudioSource>();a.spatialBlend=0;a.loop=true;a.Play();acik=true;}
 void OnDestroy(){acik=false;}
 float Rn(){rn^=rn<<13;rn^=rn>>17;rn^=rn<<5;return rn/2147483648f-1f;}
 static void Ekle(S s){if(!acik)return;lock(kilit){if(bekle.Count<48)bekle.Add(s);}}
 public static void Ton(float f,float gec,float sure,float v,Dalga d,float f2=0,bool muzik=false)=>Ekle(TonS(f,(int)(gec*hz),sure,v,d,f2,muzik));
 static S TonS(float f,int bas,float sure,float v,Dalga d,float f2,bool m)=>new(){d=d,f0=f,f1=f2>0?f2:f,bas=bas,uz=(int)(sure*hz),vol=v,muzik=m};
 public static void Gurultu(float v,float f,float sure,float gec=0,bool muzik=false)=>Ekle(GurS(v,f,(int)(gec*hz),sure,muzik));
 static S GurS(float v,float f,int bas,float sure,bool m){var s=new S{gur=true,vol=v,bas=bas,uz=(int)(sure*hz),yuk=f>3000,muzik=m};float w=2*Mathf.PI*Mathf.Min(f,hz*.45f)/hz,c=Mathf.Cos(w),al=Mathf.Sin(w)/2.24f,a0=1+al;if(s.yuk){s.b0=(1+c)/2/a0;s.b1=-(1+c)/a0;}else{s.b0=(1-c)/2/a0;s.b1=(1-c)/a0;}s.b2=s.b0;s.a1=-2*c/a0;s.a2=(1-al)/a0;return s;}
 public static void Ding(params float[] f){for(int i=0;i<f.Length;i++)Ton(f[i],i*.07f,.2f,.12f,Dalga.Ucgen);}
 public static void KornaTuru(string t){if(t=="kamyon"){KF1=147;KF2=185;}else{KF1=392;KF2=494;}}
 public class Ist{public string n,k="",s="",h="";public float b,r;public int l,e;public int[] sc;public Dalga w;public bool off;}
 public static readonly Ist[] ST={
  new(){n="Köprü FM 100.7",b=.127f,l=16,sc=new[]{0,1,4,5,7,8,10,12},k="1000100010001000",s="0000100000001001",h="0010001000100010",w=Dalga.Testere,r=146.8f,e=2},
  new(){n="Dokuz Sekiz 98.9",b=.14f,l=18,sc=new[]{0,2,3,5,7,8,10,12},k="100010001000100000",s="000000001000101010",h="101010101010101010",w=Dalga.Kare,r=164.8f,e=2},
  new(){n="Gece Vapuru 91.4",b=.2f,l=16,sc=new[]{0,1,3,5,7,8,10,12},k="1000000010000000",s="0000000000001000",h="0000100000001000",w=Dalga.Ucgen,r=130.8f,e=3},
  new(){n="Radyo kapalı",off=true}};
 readonly int[][][] mel=new int[4][][];
 static int[][] Ezgi(int i){var s=ST[i];if(s.off)return null;var r=new System.Random(40+i*9);var m=new int[2][];for(int q=0;q<2;q++){var p=new int[s.l*2];int n=4;for(int k=0;k<p.Length;k++)p[k]=k%s.e==0&&r.NextDouble()<.72?(n=Mathf.Clamp(n+r.Next(5)-2,0,7)):-1;p[0]=4;p[s.l]=3;m[q]=p;}return new[]{m[0],m[0],m[1],m[0]};}
 static readonly int[] KOK={0,0,5,0,-2,-2,1,0};
 void Radyo(int uz){var s=ST[((Istasyon%4)+4)%4];if(s.off||!RadyoAcik){sonraki=saat+hz*.1;return;}if(sonraki<saat-hz*.3)sonraki=saat;
  while(sonraki<saat+uz){int b=(int)(sonraki-saat);if(b<0)b=0;int k=adim%s.l,bar=adim/s.l;var ms=mel[Istasyon%4][(bar>>1)%4];int n=ms[bar%2*s.l+k];float ro=KOK[bar%8];
   if(s.k[k]=='1')calan.Add(TonS(130,b,.2f,.5f,Dalga.Sinus,42,true));if(s.s[k]=='1')calan.Add(GurS(.22f,3200,b,.12f,true));if(s.h[k]=='1')calan.Add(GurS(.07f,7500,b,.04f,true));
   if(k%4==0||k%4==3&&s.b<.15f)calan.Add(TonS(s.r/2*Mathf.Pow(2,ro/12),b,s.b*2.2f,.28f,Dalga.Ucgen,0,true));if(n>=0)calan.Add(TonS(s.r*2*Mathf.Pow(2,s.sc[n]/12f),b,s.b*3,s.w==Dalga.Ucgen?.2f:.075f,s.w,0,true));adim++;sonraki+=s.b*hz;}}
 static float Os(Dalga d,float p)=>d==Dalga.Sinus?Mathf.Sin(p*6.2831853f):d==Dalga.Kare?(p<.5f?1:-1):d==Dalga.Testere?p*2-1:(p<.5f?p*4-1:3-p*4);
 void OnAudioFilterRead(float[] v,int kan){if(!acik)return;int n=v.Length/kan;lock(kilit){calan.AddRange(bekle);bekle.Clear();}Radyo(n);
  float dt=1f/hz,k1=1-Mathf.Exp(-dt/.04f),k2=1-Mathf.Exp(-dt/.08f),k3=1-Mathf.Exp(-dt/.01f);
  float kw=2*Mathf.PI*mk/hz,kc=Mathf.Cos(kw),ka=Mathf.Sin(kw)/2.24f,a0=1+ka,lb0=(1-kc)/2/a0,la1=-2*kc/a0,la2=(1-ka)/a0;mk=Mathf.Lerp(mk,Mathf.Clamp(Kesim,60,8000),.25f);
  for(int i=0;i<n;i++){mf+=(MotorF-mf)*k1;mg+=(MotorG-mg)*k2;rg+=(RuzgarG-rg)*k2;kg+=(KornaG-kg)*k3;mz+=(Muzik-mz)*k2;an+=(Ana-an)*k2;
   p1+=mf*dt;if(p1>=1)p1-=1;p2+=mf*.5f*dt;if(p2>=1)p2-=1;q1+=KF1*dt;if(q1>=1)q1-=1;q2+=KF2*dt;if(q2>=1)q2-=1;
   float x=p1*2-1+(p2<.5f?1:-1),y=lb0*(x+2*lx1+lx2)-la1*ly1-la2*ly2;lx2=lx1;lx1=x;ly2=ly1;ly1=y;
   float g=Rn();wy1+=(g-wy1)*.09f;wy2+=(wy1-wy2)*.09f;float o=y*mg+wy2*1.6f*rg+((q1<.5f?1:-1)+(q2<.5f?1:-1))*kg,mu=0;
   for(int j=calan.Count-1;j>=0;j--){var s=calan[j];if(s.bas>0){s.bas--;continue;}if(s.t>=s.uz){calan[j]=calan[calan.Count-1];calan.RemoveAt(calan.Count-1);continue;}
    float u=(float)s.t/s.uz,e;if(s.gur){float w=Rn(),z=s.b0*w+s.b1*s.x1+s.b2*s.x2-s.a1*s.y1-s.a2*s.y2;s.x2=s.x1;s.x1=w;s.y2=s.y1;s.y1=z;e=z*s.vol*Mathf.Exp(-u*5.5f);}
    else{float at=s.t*dt/.012f;s.faz+=(s.f0==s.f1?s.f0:s.f0*Mathf.Pow(s.f1/s.f0,u))*dt;if(s.faz>=1)s.faz-=(int)s.faz;e=Os(s.d,s.faz)*s.vol*(at<1?at:Mathf.Exp(-u*5));}
    s.t++;if(s.muzik)mu+=e;else o+=e;}
   o=(o+mu*mz)*an;o=o/(1+Mathf.Abs(o)*.35f);for(int c=0;c<kan;c++)v[i*kan+c]=o;}
  saat+=n;}
}
}
