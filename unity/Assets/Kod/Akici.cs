using System.Collections;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.UI;
namespace SK{
/// <summary>Akıcılık: sahne ayrı bir dokuya, telefonun gücüne göre değişen çözünürlükte çizilir; arayüz hep tam çözünürlükte kalır.</summary>
public partial class Oyun{
 /// <summary>Ayarlarda seçilen en yüksek çözünürlük ve otomatik ayarın inebileceği en düşük değer.</summary>
 static float OL_COK=>GA_COZ[Ga(A_COZ)];static float OL_AZ=>Mathf.Max(.42f,OL_COK*.6f);/// <summary>Önce görüntü net kalır: ayrıntı kısılmadan çözünürlük yalnız biraz iner.</summary>
 float OlTaban=>kademe<2?Mathf.Max(OL_AZ,OL_COK*.82f):OL_AZ;
 /// <summary>Sahnenin kısa kenarı en çok bu kadar piksel çizilir; 1440p ekranlarda fark görünmez, yük yarıya iner.</summary>
 const float EN_COK=1080;
 /// <summary>Sahnenin ekran boyuna oranı.</summary>
 public float olcek=.88f;public bool akiciDene;RenderTexture sahneR;RawImage sahneI;float akT,onceMs,tavan=1,tavanT;int akN,kotu,iyi,bekle,sahneAA=2,sW,sH,sAA;bool cozYok;
 static readonly int H_GOLU=Shader.PropertyToID("_SkGolU"),H_DET=Shader.PropertyToID("_SkDet"),H_DUZ=Shader.PropertyToID("_Duz"),H_KAR=Shader.PropertyToID("_Kar");
 static int aaCok;/// <summary>Telefonda çoklu örnekleme (MSAA) kullanılmaz: Mali ekran kartında Unity dokuyu 1× kurup çok örnekli sanıyor, URP'nin çizim geçişi açılmıyor ve ekran kararıyor, bozuluyor ya da iz bırakıyor. Kenarları bunun yerine Kenar gölgelendiricisi yumuşatır (bkz. KenarKur).</summary>
 public static bool MsaaYok=>Application.isMobilePlatform||Tani.OrnekHatasi;
 /// <summary>Dokunun sahiden kurulabileceği örnek sayısı. Yeni kurulan her çizim dokusunda kullanılmalı.</summary>
 public static int KenarSay(int a){if(MsaaYok)return 1;if(aaCok==0)aaCok=Mathf.Max(1,SystemInfo.GetRenderTextureSupportedMSAASampleCount(new RenderTextureDescriptor(256,256,RenderTextureFormat.ARGB32,24){msaaSamples=8}));return Mathf.Clamp(a,1,aaCok);}
 /// <summary>Sahne dokusunu hazır tutar; ekran döndüğünde ve ölçek değiştiğinde yeniden kurar.</summary>
 public void EkranTick(){if(!cam)return;if(!sahneI){var g=new GameObject("Sahne görüntüsü");var c=g.AddComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=-100;var q=new GameObject("Görüntü",typeof(RectTransform));q.transform.SetParent(g.transform,false);sahneI=q.AddComponent<RawImage>();sahneI.raycastTarget=false;var r=sahneI.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;sahneI.material=new Material(Resources.Load<Shader>("Golge/Ekran"));}
  // garajda araç yakından incelenir ve sahne hafiftir: sürüşte bulunan düşük düzey burada geçmez
  int aa=odaAcik?Mathf.Max(Ga(A_KEN)>0?4:2,GA_AA[Ga(A_KEN)]):sahneAA;aa=KenarSay(aa);float ol=odaAcik?Mathf.Max(olcek,OL_COK>.7f?1:.8f):olcek;ol*=Mathf.Min(1,EN_COK/Mathf.Min(Screen.width,Screen.height));int w=Mathf.Max(64,Mathf.RoundToInt(Screen.width*ol/8)*8),h=Mathf.Max(64,Mathf.RoundToInt(w*(float)Screen.height/Screen.width/2)*2);
  if(D.duz)aa=1;sW=w;sH=h;sAA=aa;if(ekranK&&ekranK.enabled==D.duz)ekranK.enabled=!D.duz;bool gor=!D.duz||kokR;if(sahneI.enabled!=gor)sahneI.enabled=gor;var hat=Cizim.Ayar;int ha=D.duz?1:8;if(hat&&hat.msaaSampleCount!=ha)hat.msaaSampleCount=ha;sahneI.material.SetFloat(H_DUZ,D.duz?1:0);sahneI.material.SetFloat(H_KAR,D.duz?(float)BlendMode.OneMinusSrcAlpha:0);
  if(D.duz){if(cam.targetTexture)cam.targetTexture=null;KenarKur(false);if(sahneR){sahneI.texture=null;StartCoroutine(DokuBirak(sahneR));sahneR=null;}if(koK&&koK.enabled)KokpitDoku();return;}
  if(!sahneR||sahneR.width!=w||sahneR.height!=h||sahneR.antiAliasing!=aa){var y=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){antiAliasing=aa,filterMode=FilterMode.Bilinear,name="Sahne",useMipMap=false};y.Create();if(sahneR)StartCoroutine(DokuBirak(sahneR));sahneR=y;}
  else if(!sahneR.IsCreated())sahneR.Create();
  if(cam.targetTexture!=sahneR)cam.targetTexture=sahneR;if(koK&&koK.enabled)KokpitDoku();KenarKur(MsaaYok&&Ga(A_KEN)>0);Texture gt=kesR?kesR:sahneR;if(sahneI.texture!=gt)sahneI.texture=gt;}
 /// <summary>Eski doku, ekran kartı son kareleri bitirene kadar bekletilir; çizim sürerken silinen doku bazı telefonlarda görüntüyü bozar.</summary>
 static IEnumerator DokuBirak(RenderTexture r){for(int i=0;i<4;i++)yield return null;if(r){r.Release();Destroy(r);}}
 /// <summary>Kalite ayarı değişince baştan başlar; önceki oturumda bulunan düzeyi hatırlar.</summary>
 void AkiciKur(){kademe=kotu=iyi=0;akT=akN=0;bekle=2;cozYok=false;onceMs=0;olcek=tavan=OL_COK;sahneAA=GA_AA[Ga(A_KEN)];if(!D.otoHiz)return;var q=PlayerPrefs.GetString("sk-akici","").Split('|');
  if(q.Length==3&&q[0]==AyarIzi()&&float.TryParse(q[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float o)&&int.TryParse(q[2],out int k)){olcek=Mathf.Clamp(o,OL_AZ,OL_COK);/* her açılışta bir basamak yukarıdan denenir: ısınmış telefonda bulunan düzey kalıcı olmasın */for(int i=0;i<Mathf.Clamp(k-1,0,3);i++)Hafiflet(++kademe);}}
 void AkiciYaz()=>PlayerPrefs.SetString("sk-akici",AyarIzi()+"|"+olcek.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture)+"|"+kademe);
 void AkiciTick(){float u=Time.unscaledDeltaTime;if(st!=Durum.Oyun||!D.otoHiz||Application.isEditor&&!akiciDene){akT=akN=0;return;}if(u<.16f){akT+=u;akN++;}if(akT<1||akN==0)return;float ms=akT/akN*1000;akT=akN=0;AkiciOlc(ms);}
 /// <summary>Bir saniyelik ortalama kare süresine göre çözünürlüğü, yetmezse ayrıntıyı düşürür; uzun süre rahatsa geri yükseltir.</summary>
 public void AkiciOlc(float ms){float hz=HedefMs();if((tavanT-=1)<0)tavan=OL_COK;if(bekle>0){bekle--;return;}
  if(ms>hz*1.116f){iyi=0;if(++kotu<2)return;kotu=0;
   if(onceMs>0&&ms>onceMs*.955f)cozYok=true;// çözünürlük düşürmek işe yaramadı: yük işlemcide
   if(!cozYok&&!D.duz&&olcek>OlTaban+.01f){onceMs=ms;tavan=olcek;tavanT=600;/* bulunan düzey korunur: çözünürlük gidip gelirse görüntü dalgalanır */olcek=Mathf.Max(OlTaban,olcek*(ms>hz*1.56f?.76f:.87f));}
   else if(kademe<3){onceMs=0;cozYok=false;Hafiflet(++kademe);}else return;bekle=1;AkiciYaz();}
  else{kotu=0;onceMs=0;cozYok=false;if(ms>hz*1.038f){iyi=0;return;}if(++iyi<20)return;iyi=0;float y=Mathf.Min(OL_COK,olcek*1.07f);if(y<tavan*.985f||tavan>=OL_COK&&y>olcek+.004f){olcek=y;bekle=1;AkiciYaz();}}}
 /// <summary>Yükleme ekranı açıkken her hava türünü bir kez çizer; gölgelendiriciler ilk yağmurda ya da ilk dumanda oyunu duraklatmaz.</summary>
 IEnumerator Isit(){int hv=D.hava;MenuYer();for(int i=0;i<4;i++){D.hava=i;SetTime();for(int k=0;k<2;k++){EkranTick();st=Durum.Menu;for(int j=0;j<4;j++)Duman(P.x+j-2,1,P.s+4+j,Color.white,.3f,0,.2f,0,1,.3f,.4f);foreach(var a in alev)a.gameObject.SetActive(true);camSu=i==1?1:0;Kare(.016f);if(i==1){Ac(hCam,.9f,Vector3.zero,.016f);Yansimalar();}foreach(var a in alev)a.gameObject.SetActive(k==0);PTC[0].m.sharedMaterial=yamaM[2];PTC[0].m.transform.localPosition=new Vector3(P.x,.026f,5);PTC[0].m.enabled=true;st=Durum.Yukleniyor;yield return null;}}
  camSu=0;hCam.r.enabled=false;foreach(var a in alev)a.gameObject.SetActive(false);D.hava=hv;SetTime();}
}
}
