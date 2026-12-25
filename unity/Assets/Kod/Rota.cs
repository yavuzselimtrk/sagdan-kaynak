using System;using System.Collections.Generic;using System.IO;using System.Text;using UnityEngine;
namespace SK{
/// <summary>Bir yer adı bölgesi (mahalle, köprü, tünel) ya da menüdeki başlangıç noktası.</summary>
public class Semt{public string n,k,kisa;public int len,s;public float d;public Semt(string n,string k,int s,int len,float d){this.n=n;this.k=k;this.s=s;this.len=len;this.d=d;}}
public struct Konum{public Semt z;public int i,c;}
public struct Nokta{public float s,a,b;public int k;public string n;}
public struct BuyukKopru{public float s,acik;public int k;}
public class Bina{public int t,se;public float h;public Vector2[] v;public byte[] ix;}
public class YanYol{public int k;public float w;public bool tek,on,son,kapB,kapS;public Vector3[] p;public bool[] kop;public Kol kol;}
/// <summary>
/// Gerçek İstanbul döngüsü: OpenStreetMap yol ekseni ve arazi yüksekliği, 10 metrede bir örnek.
/// Yol boyunca (s) ve yanal (x) koordinatla çalışır; gerçek viraj görüntüde bükülür.
/// </summary>
public static class Harita{
 public const int DUZ=0,VIYADUK=1,TUNEL=2,K15=3,KFSM=4,KYSS=5;
 public static readonly float[] LN={-5.1f,-1.7f,1.7f,5.1f};
 public static readonly float[] XT={-180,-110,-65,-38,-16,16,38,65,110,180};
 public static int Tot,NS;public static float TUR;
 static float[] kap,kot,karsi,sol,sag;static short[] ter,suM;static byte[] tur,ser,bay,yes;
 public static Semt[] MH;public static Semt[] ZN;static int[] ix;public static Nokta[] Noktalar;public static BuyukKopru[] Kopruler;
 static byte[] cev;static int[] cevYer;
 static int M(int i){i%=NS;return i<0?i+NS:i;}
 public static void Yukle(byte[] rota,byte[] cevre,byte[] bag=null){
  using var r=new BinaryReader(new MemoryStream(rota));Tot=r.ReadInt32();NS=r.ReadInt32();r.ReadSingle();TUR=Tot*40f;
  float[] F(){var o=new float[NS];Buffer.BlockCopy(r.ReadBytes(NS*4),0,o,0,NS*4);return o;}short[] S(int n){var o=new short[n];Buffer.BlockCopy(r.ReadBytes(n*2),0,o,0,n*2);return o;}
  kap=F();kot=F();var ko=S(NS);ter=S(NS*10);suM=S(NS);tur=r.ReadBytes(NS);ser=r.ReadBytes(NS);bay=r.ReadBytes(NS);yes=r.ReadBytes(NS*2);
  for(int i=0;i<NS;i++)kap[i]/=10;
  int n=r.ReadUInt16();var ham=new (float s,int k,float a,float b,int n)[n];for(int i=0;i<n;i++)ham[i]=(r.ReadSingle(),r.ReadByte(),r.ReadSingle(),r.ReadSingle(),r.ReadUInt16());
  Kopruler=new BuyukKopru[r.ReadUInt16()];for(int i=0;i<Kopruler.Length;i++)Kopruler[i]=new BuyukKopru{s=r.ReadSingle(),acik=r.ReadSingle(),k=r.ReadByte()};
  int m=r.ReadUInt16();var hz=new (int n,int c,int l)[m];for(int i=0;i<m;i++)hz[i]=(r.ReadUInt16(),r.ReadUInt16(),r.ReadUInt16());
  var ad=new string[r.ReadUInt16()];for(int i=0;i<ad.Length;i++)ad[i]=Encoding.UTF8.GetString(r.ReadBytes(r.ReadUInt16()));
  float olc=TUR/(NS*10f);Noktalar=new Nokta[n];for(int i=0;i<n;i++)Noktalar[i]=new Nokta{s=ham[i].s*olc,k=ham[i].k,a=ham[i].a,b=ham[i].b,n=ad[ham[i].n]};
  // yol kenarları ve karşı yön ekseni
  var hs=new float[NS];var hg=new float[NS];karsi=new float[NS];
  for(int i=0;i<NS;i++){int t=tur[i],e=ser[i];bool mb=(bay[i]&1)!=0;hs[i]=e>=4?-7.1f:-3.75f;hg[i]=e==2?(t==TUNEL?4.35f:6.2f):t==K15?7.45f:t==TUNEL?8.2f:9.95f;
   float q=ko[i]/10f;if(t==K15)q=10.9f;else if(t==KFSM)q=15.6f;else if(t==KYSS)q=25.5f;else if(t==TUNEL)q=0;else if(q>0)q=Mathf.Max(q,mb?25.8f:e>=4?17.2f:14.2f);karsi[i]=q;}
  sol=Yumusat(hs,7);sag=Yumusat(hg,7);Baglanti.Kur(bag,sol,sag,ser,bay);
  var ks=(float[])karsi.Clone();for(int i=0;i<NS;i++)if(ks[i]==0){float a=0;for(int j=1;j<16&&a==0;j++)a=Mathf.Max(karsi[M(i-j)],karsi[M(i+j)]);ks[i]=a;}ks=Yumusat(ks,7);for(int i=0;i<NS;i++)if(karsi[i]>0)karsi[i]=ks[i];
  Baglanti.Oturt();Noktalar=Array.FindAll(Noktalar,q=>q.k!=1||(Bayrak(Orn(q.s)-3)&2)==0&&(Bayrak(Orn(q.s)+3)&2)==0&&!Baglanti.Dolu(q.s,Sag(q.s)+3,6));
  // yer adları
  MH=new Semt[m];ix=new int[Tot];for(int i=0;i<m;i++){string a=ad[hz[i].n];int c=hz[i].c,l=hz[i].l;int o=M((c+l/2)*4);float d=tur[o]==TUNEL?.7f:tur[o]>=K15?1.15f:l>0&&(yes[o*2]+yes[o*2+1])/510f>.7f?.72f:1.15f;MH[i]=new Semt(a,Kt(o),c,l,d);for(int j=0;j<l;j++)ix[Mathf.Min(c+j,Tot-1)]=i;}
  int P(string a,int once=0){foreach(var z in MH)if(z.n==a)return Mathf.Max(0,z.s-once);return 0;}
  int av=(int)((TUR-400)/40);
  ZN=new[]{new Semt("Avrasya Tüneli","tunel",av,30,.8f),new Semt("Cevizlibağ","sehir",580,30,1.2f),new Semt("Mecidiyeköy","plaza",812,30,1.3f),new Semt("15 Temmuz Köprüsü","kopru",P("15 Temmuz Şehitler Köprüsü",12),30,1.15f),new Semt("Kavacık","sehir",1462,30,1.1f),new Semt("Fatih Sultan Mehmet Köprüsü","kopru",P("Fatih Sultan Mehmet Köprüsü",12),30,1.1f),new Semt("Yavuz Sultan Selim Köprüsü","kopru",P("Yavuz Sultan Selim Köprüsü",12),30,.9f),new Semt("Göztepe","sehir",4378,30,1.2f)};string[] kis={"Avrasya","Cevizlibağ","Mecidiyeköy","15 Temmuz","Kavacık","FSM","YSS","Göztepe"};for(int i=0;i<8;i++)ZN[i].kisa=kis[i];
  cev=cevre;cevYer=new int[Tot+1];int y=0;for(int c=0;c<Tot;c++){cevYer[c]=y;y=Atla(y);}cevYer[Tot]=y;}
 static float[] Yumusat(float[] a,int k){var o=new float[NS];for(int i=0;i<NS;i++){float t=0;for(int j=-k;j<=k;j++)t+=a[M(i+j)];o[i]=t/(2*k+1);}return o;}
 static int U2(int y)=>cev[y]|cev[y+1]<<8;static int I2(int y)=>(short)(cev[y]|cev[y+1]<<8);
 static int Atla(int y){int n=U2(y);y+=2;for(int i=0;i<n;i++){int v=cev[y+1];y+=5+v*4;y+=1+cev[y]*3;}n=U2(y);y+=2;for(int i=0;i<n;i++)y+=4+cev[y+3]*7;return y;}
 /// <summary>Bir yol parçasının gerçek binaları ve yan yolları.</summary>
 public static void CevreOku(int c,List<Bina> bn,List<YanYol> yy){int y=cevYer[c],n=U2(y);y+=2;for(int i=0;i<n;i++){var b=new Bina{t=cev[y],se=cev[y+2],h=U2(y+3)/10f};int v=cev[y+1];y+=5;b.v=new Vector2[v];for(int k=0;k<v;k++,y+=4)b.v[k]=new Vector2(I2(y+2)/10f,I2(y)/10f);int t=cev[y++]*3;b.ix=new byte[t];Buffer.BlockCopy(cev,y,b.ix,0,t);y+=t;bn.Add(b);}
  n=U2(y);y+=2;for(int i=0;i<n;i++){int v=cev[y+3];var q=new YanYol{k=cev[y],w=cev[y+1]/10f,tek=(cev[y+2]&1)!=0,on=(cev[y+2]&2)!=0,son=(cev[y+2]&4)!=0,kapB=(cev[y+2]&8)!=0,kapS=(cev[y+2]&16)!=0,p=new Vector3[v],kop=new bool[v]};y+=4;for(int k=0;k<v;k++,y+=7){q.p[k]=new Vector3(I2(y+2)/10f,I2(y+4)/10f,I2(y)/10f);q.kop[k]=cev[y+6]!=0;}yy.Add(q);}}
 /* ---------- örnekler ---------- */
 /// <summary>a'nın b'ye göre uzaklığı, döngünün kısa yönünden.</summary>
 public static double Uzak(double a,double b){double d=(a-b)%TUR,y=TUR*.5;return d>y?d-TUR:d<-y?d+TUR:d;}
 static int Orn(double s)=>M((int)Math.Floor(s/10));
 static float Ara(float[] a,double s){double q=s/10;int i=(int)Math.Floor(q);return Mathf.Lerp(a[M(i)],a[M(i+1)],(float)(q-i));}
 public static int Tur(double s)=>tur[Orn(s)];public static int TurI(int i)=>tur[M(i)];
 public static bool Metrobus(double s)=>(bay[Orn(s)]&1)!=0&&Tur(s)<TUNEL&&karsi[Orn(s)]>0;public static int Bayrak(int i)=>bay[M(i)];
 public static float Sol(double s)=>Ara(sol,s);public static float Sag(double s)=>Ara(sag,s);
 /// <summary>Karşı yön ekseninin x konumu; karşı yön yoksa 0.</summary>
 public static float Karsi(double s){float a=karsi[Orn(s)],b=karsi[M((int)Math.Floor(s/10)+1)];return a<=0||b<=0?0:-Ara(karsi,s);}public static float KarsiI(int i)=>-karsi[M(i)];
 public static float Kot(double s)=>Ara(kot,s);public static float KotI(int i)=>kot[M(i)];
 public static float Yesil(int i,int yan)=>yes[M(i)*2+yan]/255f;public static bool Su(int i,int k)=>(suM[M(i)]>>k&1)!=0;
 public static float Arazi(int i,int k)=>ter[M(i)*10+k]/10f;
 public static int Ilk(double s)=>ser[Orn(s)]>=4?0:1;public static int Son(double s)=>ser[Orn(s)]==2?2:3;public static int Serit(double s)=>ser[Orn(s)];
 /* ---------- arazi: Cevre çizer, yan yollar ve üstündeki araçlar aynı yüzeye oturur ---------- */
 public static float KarsiSerit(int t)=>t==K15?5.6f:7.4f;
 public static float SolKen(int i)=>KarsiI(i)<0?KarsiI(i)-KarsiSerit(TurI(i))-2:sol[M(i)]-.7f;
 static float Yuk(int i,int k){float h=Arazi(i,k);return Su(i,k)?Mathf.Min(h,-KotI(i)-1.6f):h;}
 /// <summary>Noktanın yol kotuna göre zemin yüksekliği.</summary>
 public static float Yer(double s,float x){double q=s/10;int i=(int)Math.Floor(q);return Mathf.Lerp(YerI(i,x),YerI(i+1,x),(float)(q-i));}
 public static float YerI(int i,float x){int t=TurI(i);if(t==0){float l=SolKen(i),g=sag[M(i)]+.7f;if(x>l&&x<g)return 0;if(x<l){float px=l,ph=0;for(int k=4;k>=0;k--){if(XT[k]>l-4)continue;float h=Yuk(i,k);if(x>=XT[k])return Mathf.Lerp(h,ph,(x-XT[k])/(px-XT[k]));px=XT[k];ph=h;}return ph;}
   {float px=g,ph=Varis.Duz(i,g,0);for(int k=5;k<10;k++){if(XT[k]<g+4)continue;float h=Varis.Duz(i,XT[k],Yuk(i,k));if(x<=XT[k])return Mathf.Lerp(ph,h,(x-px)/(XT[k]-px));px=XT[k];ph=h;}return ph;}}
  if(x<=-180)return Yuk(i,0);for(int k=0;k<9;k++)if(x<=XT[k+1])return Mathf.Lerp(Yuk(i,k),Yuk(i,k+1),(x-XT[k])/(XT[k+1]-XT[k]));return Yuk(i,9);}
 /// <summary>Emniyet şeridi bu noktada tam genişlikte mi?</summary>
 public static bool Omuz(double s){for(int j=-6;j<=6;j++){int i=M(Orn(s)+j);if(sag[i]<9.8f||(bay[i]&2)!=0&&j is>-3 and <3)return false;}return true;}
 static string Kt(int i){i=M(i);int t=tur[i];if(t==TUNEL)return"tunel";if(t>=K15)return"kopru";float s=i*10f;if(s>5400&&s<15300)return"sahil";return(yes[i*2]+yes[i*2+1])/510f>.6f?"yesil":"sehir";}
 public static string K(double s)=>Kt(Orn(s));
 public static int Parca(double s){int c=(int)Math.Floor(s/40)%Tot;return c<0?c+Tot:c;}
 public static Konum At(double s){int c=Parca(s),i=ix[c];return new Konum{z=MH[i],i=i,c=c-MH[i].s};}
 /// <summary>Gerçek eğrilik (1/m, sağa artı).</summary>
 public static float Egri(double s)=>Ara(kap,s);
 // sürüş için yarım eğrilik; bağlantı kollarındaki çok sert dönüşler yumuşatılır
 public static float KX(double s)=>Mathf.Clamp(Ara(kap,s)*.5f,-.0031f,.0031f);
 public static float Egim(double s){double q=s/10-.5;int i=(int)Math.Floor(q);float a=kot[M(i+1)]-kot[M(i)],b=kot[M(i+2)]-kot[M(i+1)];return Mathf.Lerp(a,b,(float)(q-i))/10f;}
 // görüş boyunca 31 düğüm: N = x, x eğimi, y, y eğimi; Z = ileri, ileri eğimi
 public const int DN=31;public static readonly Vector4[] N=new Vector4[DN],Z=new Vector4[DN];
 public static void Bukum(double s0,bool duz){double x=0,z=0;float f=0,y0=duz?0:Kot(s0),e0=duz?0:Egim(s0);for(int i=0;i<DN;i++){float d=i*30;if(duz){N[i]=Vector4.zero;Z[i]=new Vector4(d,1,0,0);continue;}double s=s0+d;
   N[i]=new Vector4((float)x,Mathf.Sin(f),Kot(s)-y0-e0*d,Egim(s)-e0);Z[i]=new Vector4((float)z,Mathf.Cos(f),0,0);
   for(int j=0;j<6;j++){float k=Egri(s+j*5+2.5f)*5,g=f+k*.5f;x+=Mathf.Sin(g)*5;z+=Mathf.Cos(g)*5;f+=k;}}}
 static float Dugum(float d,Vector4[] n,int a,int b){float q=Mathf.Clamp(d,0,(DN-1)*30-1)/30f;int i=(int)q;float t=q-i,t2=t*t,t3=t2*t;return(2*t3-3*t2+1)*n[i][a]+(t3-2*t2+t)*30*n[i][b]+(3*t2-2*t3)*n[i+1][a]+(t3-t2)*30*n[i+1][b];}
 public static float X(float d)=>Dugum(d,N,0,1);public static float Y(float d)=>Dugum(d,N,2,3);
}
/// <summary>
/// Oyunun gördüğü yol. Oyundaki s, sürüşün başladığı yerden (Ds) ölçülür; böylece 180 km'lik
/// döngünün sonunda da konumlar santim altı hassas kalır.
/// </summary>
public static class Yol{
 public static double Ds;public const int DUZ=0,VIYADUK=1,TUNEL=2,K15=3,KFSM=4,KYSS=5;
 public static float[] LN=>Harita.LN;public static Semt[] ZN=>Harita.ZN;public static Vector4[] N=>Harita.N;public static Vector4[] Z=>Harita.Z;
 static double G(float s)=>s+Ds;
 /// <summary>Haritadaki bir noktanın s'ye göre uzaklığı (döngünün kısa yönünden).</summary>
 public static float Fark(double harita,float s){double d=(harita-G(s))%Harita.TUR,y=Harita.TUR*.5;if(d>y)d-=Harita.TUR;else if(d<-y)d+=Harita.TUR;return(float)d;}
 public static int Tur(float s)=>Harita.Tur(G(s));public static bool Metrobus(float s)=>Harita.Metrobus(G(s));public static bool Omuz(float s)=>Harita.Omuz(G(s));
 public static float Sol(float s)=>Harita.Sol(G(s));public static float Sag(float s)=>Harita.Sag(G(s));/// <summary>Oyuncunun sağ sınırı (çıkış ağzında ana yola yönlendirir).</summary>
 public static bool CikisAgzi(float s){var q=Baglanti.Bolge((int)Math.Floor(G(s)/10));return q!=null&&q.tip==1;}
 public static float SagO(float s)=>Baglanti.Sinir(G(s),Harita.Sag(G(s)));public static float Karsi(float s)=>Harita.Karsi(G(s));public static float Kot(float s)=>Harita.Kot(G(s));
 public static int Ilk(float s)=>Harita.Ilk(G(s));public static int Son(float s)=>Harita.Son(G(s));public static int Serit(float s)=>Harita.Serit(G(s));
 /// <summary>Bu noktada açık olan rastgele bir şerit.</summary>
 public static int Rast(float s,int eksik=0){int a=Ilk(s),b=Son(s)-eksik;return b<=a?a:UnityEngine.Random.Range(a,b+1);}
 public static string K(float s)=>Harita.K(G(s));public static Konum At(float s)=>Harita.At(G(s));public static float Egri(float s)=>Harita.Egri(G(s));public static float KX(float s)=>Harita.KX(G(s));public static float Egim(float s)=>Harita.Egim(G(s));
 /// <summary>Bulunulan bölgenin bitimine kalan metre.</summary>
 public static float Kalan(float s){var k=At(s);double d=(k.z.s+k.z.len)*40.0-G(s);d%=Harita.TUR;return(float)(d<0?d+Harita.TUR:d);}
 public static void Bukum(float s,bool duz)=>Harita.Bukum(G(s),duz);public static float X(float d)=>Harita.X(d);public static float Y(float d)=>Harita.Y(d);
}
}
