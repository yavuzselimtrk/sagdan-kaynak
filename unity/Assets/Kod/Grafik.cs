using System;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.UI;
namespace SK{
/// <summary>Grafik ayarları: hazır kalite seçimleri ve tek tek değiştirilebilen ayrıntılar.</summary>
public partial class Oyun{
 // Kayit.ga dizisindeki sıralar; kayıtlı ayarlar bozulmasın diye yenisi yalnız sona eklenir
 public const int A_COZ=0,A_KEN=1,A_GOL=2,A_GUZ=3,A_GOR=4,A_AYR=5,A_YUZ=6,A_YAN=7,A_AYN=8,A_EFK=9,A_PAR=10,A_TRA=11,A_ORT=12,A_N=13,OZEL=4;
 public static readonly string[] HAZIR={"Düşük","Orta","Yüksek","Ultra"};
 static readonly int[][] HAZ={new[]{2,1,0,1,1,0,0,0,0,0,0,0,0},new[]{4,2,2,1,2,1,2,1,1,1,0,1,0},new[]{4,2,3,2,2,2,2,2,2,1,1,1,0},new[]{4,2,3,3,2,3,3,2,2,2,1,1,0}};
 /// <summary>Her ayarın seçenek sayısı.</summary>
 static readonly int[] GA_S={5,4,4,4,3,4,4,3,3,3,2,3,2};
 static readonly float[] GA_COZ={.5f,.62f,.75f,.88f,1};static readonly int[] GA_AA={1,2,4,8},GA_ANI={1,4,6,12},GA_HIZ={30,60,90,120};static readonly float[] GA_UZ={45,72,95,130},GA_GOR={.62f,.8f,1},GA_UZK={46,64,92,130};
 static readonly Color[] GA_TON={new(1,1,1),new(1.05f,1,.91f),new(.93f,1,1.06f)};
 static readonly int H_YAND=Shader.PropertyToID("_SkYanD"),H_RENK=Shader.PropertyToID("_SkRenk"),H_TON=Shader.PropertyToID("_SkTon");
 public static int Ga(int i)=>D.ga[i];
 static string AyarIzi()=>string.Join(",",D.ga)+","+D.kareSinir;
 /// <summary>Eski kayıtlarda yalnız kalite seçimi vardır: ayrıntılar ondan doldurulur.</summary>
 public static void AyarOnar(Kayit d){d.grafik=Mathf.Clamp(d.grafik,0,OZEL);int n=d.ga?.Length??0;if(n!=A_N){var y=(int[])HAZ[Mathf.Min(d.grafik,3)].Clone();/* hazır seçimler yeniden düzenlendi: yalnız özel ayar korunur */if(d.grafik==OZEL){y[A_ORT]=0;for(int i=0;i<Mathf.Min(n,A_N);i++)y[i]=d.ga[i];}d.ga=y;}for(int i=0;i<A_N;i++)d.ga[i]=Mathf.Clamp(d.ga[i],0,GA_S[i]-1);d.kareSinir=Mathf.Clamp(d.kareSinir,0,GA_HIZ.Length-1);d.renkTon=Mathf.Clamp(d.renkTon,0,GA_TON.Length-1);d.parlak=Mathf.Clamp01(d.parlak);d.kontrast=Mathf.Clamp01(d.kontrast);d.canli=Mathf.Clamp01(d.canli);d.keskin=Mathf.Clamp01(d.keskin);d.aci=Mathf.Clamp01(d.aci);}
 public void HazirSec(int i){D.grafik=i;D.ga=(int[])HAZ[i].Clone();Grafik();}
 /// <summary>Tek ayarı değiştirir; sonuç hazır seçimlerden birine denk geliyorsa onu, gelmiyorsa "Özel"i işaretler.</summary>
 public void AyarSec(int a,int v){D.ga[a]=v;D.grafik=OZEL;for(int i=0;i<HAZ.Length;i++)if(string.Join(",",HAZ[i])==string.Join(",",D.ga))D.grafik=i;Grafik();}
 public void GrafikSifirla(){D.kareSinir=1;D.otoHiz=true;D.renkTon=0;D.parlak=D.kontrast=D.canli=D.keskin=D.aci=.5f;HazirSec(1);}
 /// <summary>Bütün grafik ayarlarını uygular.</summary>
 public void Grafik(){int gl=Ga(A_GOL);seyrek=Ga(A_TRA)==0;gorus=GA_GOR[Ga(A_GOR)];golge=gl>0;kademe=0;Application.targetFrameRate=GA_HIZ[D.kareSinir];QualitySettings.vSyncCount=0;GolgeAyar(golge?GA_UZ[Ga(A_GUZ)]:0);QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;Depo.Aniso(GA_ANI[Ga(A_YUZ)]);Shader.SetGlobalFloat(H_DET,Ga(A_YUZ)>0?1:0);Shader.SetGlobalFloat(H_YAND,Ga(A_YAN)>0?0:4);
  Parilti(Ga(A_PAR)>0);Cizim.Ortam(Ga(A_ORT)>0);QualitySettings.resolutionScalingFixedDPIFactor=8;/* ekran hep kendi çözünürlüğünde: arayüz ve yazılar net; sahnenin boyunu EkranTick sınırlar */cam.allowMSAA=true;Arac.UZK=GA_UZK[Ga(A_AYR)];Arac.GOLZ=golgeUz>100?110:62;if(pMr)pMr.shadowCastingMode=golge?ShadowCastingMode.On:ShadowCastingMode.Off;RenkUygula();AkiciKur();SetTime();if(st==Durum.Mola)Yerles();}
 public void RenkUygula(){Shader.SetGlobalVector(H_RENK,new Vector4((D.parlak-.5f)*1.3f,.80f+D.kontrast*.5f,.4f+D.canli*1.2f,D.keskin*1.1f));Shader.SetGlobalVector(H_TON,GA_TON[D.renkTon]);AciUygula(st==Durum.Menu);}
 /// <summary>Sürüşte kameranın görüş açısını ayara göre genişletir ya da daraltır; araç içi kamera hep aynı açıyı kullanır.</summary>
 void AciUygula(bool menu){if(fovT<=0)return;cam.fieldOfView=Cl(fovT*(menu?1:.85f+D.aci*.3f),20,110);if(koK)koK.fieldOfView=cam.fieldOfView;}
 static double Tazeleme(){double r=Screen.currentResolution.refreshRateRatio.value;return r>20?r:60;}
 /// <summary>Ekranın destekleyebildiği kare hızı seçenekleri; 30 ve 60 her zaman vardır.</summary>
 public static int HizSay(){double m=Tazeleme();foreach(var r in Screen.resolutions)m=Math.Max(m,r.refreshRateRatio.value);return m>115?4:m>85?3:2;}
 /// <summary>Seçilen kare hızında bir karenin sürmesi beklenen süre; ekranın tazeleme hızının tam bölenine yuvarlanır.</summary>
 static float HedefMs(){double r=Tazeleme();return(float)(1000/r*Math.Max(1,Math.Ceiling(r/GA_HIZ[D.kareSinir]-.1)));}
 /// <summary>Ayar sayfasındaki canlı bilgi satırı.</summary>
 public string GrafikDurum()=>fps+" kare/sn   ·   "+(D.duz?"güvenli görüntü":sahneR?sahneR.width+"×"+sahneR.height:"")+(D.otoHiz&&(kademe>0||olcek<OL_COK-.01f)?"   ·   akıcılık için kısıldı":"");
}
public partial class Arayuz{
 string grafDon="ayar";Text grafT;float grafN;public void GrafikAc(string don){grafDon=don;Goster("grafik");}
 void GrafikS(){var k=Panel("Grafik ayarları",out float w,out float h,true);float lw=w-16,e=lw-14;Dgm(k,w-98,8,84,34,"Tamam",14,OTO,BEY,()=>Goster(grafDon));
  grafT=Yaz(k,16,42,w-32,18,G.GrafikDurum(),11,YZ2,TextAnchor.MiddleLeft,false);Sigdir(grafT,8);
  var l=Liste(k,8,64,lw,h-72,5*34+16*66+5*58+56);float y=0;
  void Bas_(string n){Yaz(l,8,y+6,e-8,24,n,15,SAR);y+=34;}
  void Se(string n,string ac,string[] s,int v,Action<int> f){Yaz(l,8,y,e*.42f,20,n,13,YZ);Sigdir(Yaz(l,8+e*.42f,y,e*.58f-8,20,ac,11,YZ2,TextAnchor.MiddleRight,false),8);Sec(l,6,y+21,e-4,36,s,v,i=>{f(i);Kayit.Yaz();Yenile();},13);y+=66;}
  void Ay(int a,string n,string ac,params string[] s)=>Se(n,ac,s,Oyun.Ga(a),i=>G.AyarSec(a,i));
  void Su(string n,float v,Action<float> f){Yaz(l,8,y+8,100,36,n,13,YZ);Surgu(l,112,y+8,e-124,v,q=>{f(q);G.RenkUygula();});y+=58;}
  Bas_("Hazır seçim");Se("Kalite",D.grafik==Oyun.OZEL?"Şu an: özel ayar":"Hepsini birden değiştirir",Oyun.HAZIR,D.grafik,i=>G.HazirSec(i));
  Se("Kendini ayarlama","Oyun kasarsa ayrıntıyı kısar",new[]{"Kapalı","Açık"},D.otoHiz?1:0,i=>{D.otoHiz=i==1;G.Grafik();});
  Se("Güvenli görüntü","Ekran bozulur ya da kararırsa aç",new[]{"Kapalı","Açık"},D.duz?1:0,i=>D.duz=i==1);
  Se("Tanı bilgisi","Ekran bozulursa bunu açıp ekran görüntüsü al",new[]{"Kapalı","Açık"},D.tani?1:0,i=>D.tani=i==1);
  Bas_("Görüntü");Ay(Oyun.A_COZ,"Çözünürlük","Hıza etkisi en büyük ayar","%50","%62","%75","%88","%100");
  int hn=Oyun.HizSay();Se("Kare hızı sınırı","30 pili az tüketir",new[]{"30","60","90","120"}[..hn],Mathf.Min(D.kareSinir,hn-1),i=>{D.kareSinir=i;G.Grafik();});
  Se("Kare hızını göster","Sürüşte ekranda yazar",new[]{"Kapalı","Açık"},D.fps?1:0,i=>D.fps=i==1);
  if(Oyun.MsaaYok)Se("Kenar yumuşatma","Tırtıklı kenarları giderir",new[]{"Kapalı","Açık"},Mathf.Min(Oyun.Ga(Oyun.A_KEN),1),i=>G.AyarSec(Oyun.A_KEN,i));else Ay(Oyun.A_KEN,"Kenar yumuşatma","Tırtıklı kenarları giderir","Kapalı","2×","4×","8×");
  Ay(Oyun.A_PAR,"Işık parlaması","Farlarda ve güneşte hâle","Kapalı","Açık");
  Bas_("Gölge ve yansıma");Ay(Oyun.A_GOL,"Gölge","","Kapalı","Düşük","Orta","Yüksek");Ay(Oyun.A_GUZ,"Gölge uzaklığı","","Yakın","Orta","Uzak","Çok uzak");Ay(Oyun.A_ORT,"Ortam gölgesi","Köşeleri koyultur; ince kenarlar titreyebilir","Kapalı","Açık");Ay(Oyun.A_YAN,"Yansıma","Gövde, cam ve ıslak yol","Basit","Orta","Yüksek");Ay(Oyun.A_AYN,"Dikiz aynası","Araç içi görüşte","Kapalı","Açık","Akıcı");
  Bas_("Çevre");Ay(Oyun.A_GOR,"Görüş uzaklığı","","Yakın","Orta","Uzak");Ay(Oyun.A_AYR,"Çevre ayrıntısı","Ağaç, ot ve uzak araçlar","Az","Orta","Çok","En çok");Ay(Oyun.A_YUZ,"Yol dokusu","","Düşük","Orta","Yüksek","En yüksek");Ay(Oyun.A_EFK,"Duman ve yağış","","Az","Orta","Yoğun");Ay(Oyun.A_TRA,"Trafik","","Az","Normal","Yoğun");
  Bas_("Renk ve kamera");Se("Renk tonu","",new[]{"Doğal","Sıcak","Soğuk"},D.renkTon,i=>{D.renkTon=i;G.RenkUygula();});Su("Parlaklık",D.parlak,v=>D.parlak=v);Su("Kontrast",D.kontrast,v=>D.kontrast=v);Su("Canlılık",D.canli,v=>D.canli=v);Su("Keskinlik",D.keskin,v=>D.keskin=v);Su("Görüş açısı",D.aci,v=>D.aci=v);
  Dgm(l,6,y+4,e-4,40,"Varsayılana dön",14,ZEM,INK,()=>{G.GrafikSifirla();Kayit.Yaz();Yenile();});y+=56;l.sizeDelta=new Vector2(l.sizeDelta.x,Mathf.Max(y,h-72));if(grafDon!="mola")Iskelet("ayar");}
 void GrafikTick(){if(sayfa!="grafik"||!grafT||(grafN-=Time.unscaledDeltaTime)>0)return;grafN=.5f;Yz(grafT,G.GrafikDurum());}
}
}
