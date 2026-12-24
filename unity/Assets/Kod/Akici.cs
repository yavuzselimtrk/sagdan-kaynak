using System.Collections;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.UI;
namespace SK{
/// <summary>Akıcılık: sahne ayrı bir dokuya, telefonun gücüne göre değişen çözünürlükte çizilir; arayüz hep tam çözünürlükte kalır.</summary>
public partial class Oyun{
 static readonly float[] OL_COK={.62f,.88f,1},OL_AZ={.42f,.52f,.62f};
 /// <summary>Sahnenin ekran boyuna oranı.</summary>
 public float olcek=.88f;public bool akiciDene;RenderTexture sahneR;RawImage sahneI;float akT,onceMs,tavan=1,tavanT;int akN,kotu,iyi,bekle,sahneAA=2;bool cozYok;
 static readonly int H_GOLU=Shader.PropertyToID("_SkGolU"),H_DET=Shader.PropertyToID("_SkDet");
 /// <summary>Sahne dokusunu hazır tutar; ekran döndüğünde ve ölçek değiştiğinde yeniden kurar.</summary>
 public void EkranTick(){if(!cam)return;if(!sahneI){var g=new GameObject("Sahne görüntüsü");var c=g.AddComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=-100;var q=new GameObject("Görüntü",typeof(RectTransform));q.transform.SetParent(g.transform,false);sahneI=q.AddComponent<RawImage>();sahneI.raycastTarget=false;var r=sahneI.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;sahneI.material=new Material(Resources.Load<Shader>("Golge/Ekran"));}
  // garajda araç yakından incelenir ve sahne hafiftir: sürüşte bulunan düşük düzey burada geçmez
  int aa=odaAcik?D.grafik>0?4:2:sahneAA;float ol=odaAcik?Mathf.Max(olcek,D.grafik>0?1:.8f):olcek;int w=Mathf.Max(64,Mathf.RoundToInt(Screen.width*ol/8)*8),h=Mathf.Max(64,Mathf.RoundToInt(w*(float)Screen.height/Screen.width/2)*2);
  if(!sahneR||sahneR.width!=w||sahneR.height!=h||sahneR.antiAliasing!=aa){var y=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){antiAliasing=aa,filterMode=FilterMode.Bilinear,name="Sahne",useMipMap=false};y.Create();sahneI.texture=y;if(sahneR){sahneR.Release();Destroy(sahneR);}sahneR=y;}
  else if(!sahneR.IsCreated())sahneR.Create();
  if(cam.targetTexture!=sahneR){cam.targetTexture=sahneR;if(koK)koK.targetTexture=sahneR;}}
 /// <summary>Kalite ayarı değişince baştan başlar; önceki oturumda bulunan düzeyi hatırlar.</summary>
 void AkiciKur(){int g=D.grafik;kademe=kotu=iyi=0;akT=akN=0;bekle=2;cozYok=false;onceMs=0;olcek=tavan=OL_COK[g];sahneAA=g==0?1:g==1?2:4;var q=PlayerPrefs.GetString("sk-akici","").Split('|');
  if(q.Length==3&&q[0]==g.ToString()&&float.TryParse(q[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float o)&&int.TryParse(q[2],out int k)){olcek=Mathf.Clamp(o,OL_AZ[g],OL_COK[g]);/* her açılışta bir basamak yukarıdan denenir: ısınmış telefonda bulunan düzey kalıcı olmasın */for(int i=0;i<Mathf.Clamp(k-1,0,3);i++)Hafiflet(++kademe);}}
 void AkiciYaz()=>PlayerPrefs.SetString("sk-akici",D.grafik+"|"+olcek.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture)+"|"+kademe);
 void AkiciTick(){float u=Time.unscaledDeltaTime;if(st!=Durum.Oyun||Application.isEditor&&!akiciDene){akT=akN=0;return;}if(u<.12f){akT+=u;akN++;}if(akT<1||akN==0)return;float ms=akT/akN*1000;akT=akN=0;AkiciOlc(ms);}
 /// <summary>Bir saniyelik ortalama kare süresine göre çözünürlüğü, yetmezse ayrıntıyı düşürür; uzun süre rahatsa geri yükseltir.</summary>
 public void AkiciOlc(float ms){int g=D.grafik;if((tavanT-=1)<0)tavan=OL_COK[g];if(bekle>0){bekle--;return;}
  if(ms>18.6f){iyi=0;if(++kotu<2)return;kotu=0;
   if(onceMs>0&&ms>onceMs*.955f)cozYok=true;// çözünürlük düşürmek işe yaramadı: yük işlemcide
   if(!cozYok&&olcek>OL_AZ[g]+.01f){onceMs=ms;tavan=olcek;tavanT=90;olcek=Mathf.Max(OL_AZ[g],olcek*(ms>26?.76f:.87f));}
   else if(kademe<3){onceMs=0;cozYok=false;Hafiflet(++kademe);}else return;bekle=1;AkiciYaz();}
  else{kotu=0;onceMs=0;cozYok=false;if(ms>17.3f){iyi=0;return;}if(++iyi<10)return;iyi=0;float y=Mathf.Min(OL_COK[g],olcek*1.07f);if(y<tavan*.985f||tavan>=OL_COK[g]&&y>olcek+.004f){olcek=y;bekle=1;AkiciYaz();}}}
 /// <summary>Yükleme ekranı açıkken her hava türünü bir kez çizer; gölgelendiriciler ilk yağmurda ya da ilk dumanda oyunu duraklatmaz.</summary>
 IEnumerator Isit(){int hv=D.hava;MenuYer();for(int i=0;i<4;i++){D.hava=i;SetTime();for(int k=0;k<2;k++){EkranTick();st=Durum.Menu;for(int j=0;j<4;j++)Duman(P.x+j-2,1,P.s+4+j,Color.white,.3f,0,.2f,0,1,.3f,.4f);foreach(var a in alev)a.gameObject.SetActive(true);camSu=i==1?1:0;Kare(.016f);if(i==1){Ac(hCam,.9f,Vector3.zero,.016f);Yansimalar();}foreach(var a in alev)a.gameObject.SetActive(k==0);PTC[0].m.sharedMaterial=yamaM[2];PTC[0].m.transform.localPosition=new Vector3(P.x,.026f,5);PTC[0].m.enabled=true;st=Durum.Yukleniyor;yield return null;}}
  camSu=0;hCam.r.enabled=false;foreach(var a in alev)a.gameObject.SetActive(false);D.hava=hv;SetTime();}
}
}
