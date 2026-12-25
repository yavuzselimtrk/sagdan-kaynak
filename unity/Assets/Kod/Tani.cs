using System;using System.Collections.Generic;using System.Text;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.UI;
namespace SK{
/// <summary>Tanı bilgisi: sahne çizilemediğinde ya da hata oluştuğunda nedenini ekranın altına yazar; tek ekran görüntüsü yeter.</summary>
public class Tani:MonoBehaviour{
 class Hata{public string s;public int n;}
 static readonly List<Hata> hatalar=new();static readonly object kilit=new();
 static Tani I;int cizilen=-1,karanlik,cizilmeyen;float t;bool bekliyor;string ozet="";RenderTexture kucuk;Text yazi;GameObject kutu;
 /// <summary>Kayıtlar oyun yüklenmeden dinlenmeye başlar; başka iş parçacığından da gelebilir.</summary>
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Dinle(){hatalar.Clear();OrnekHatasi=false;Application.logMessageReceivedThreaded-=Al;Application.logMessageReceivedThreaded+=Al;}
 static void Al(string m,string iz,LogType tur){if(tur==LogType.Log||tur==LogType.Warning)return;if(m.Contains("samples were requested"))OrnekHatasi=true;int j=(iz??"").IndexOf('\n');var s=Kes(m.Replace('\n',' '),150)+(string.IsNullOrEmpty(iz)?"":" @ "+Kes(j>0?iz[..j]:iz,110));
  lock(kilit){var h=hatalar.Find(q=>q.s==s);if(h!=null){h.n++;return;}hatalar.Add(new Hata{s=s,n=1});if(hatalar.Count>3)hatalar.RemoveAt(1);/* ilk hata asıl nedendir, hep durur */}}
 /// <summary>Ekran kartı istenen kenar yumuşatmayı kuramadı; sahne bundan sonra yumuşatmasız çizilir (bkz. Oyun.KenarSay).</summary>
 public static volatile bool OrnekHatasi;
 static string Kes(string s,int n)=>s.Length>n?s[..n]:s;
 void OnEnable(){I=this;RenderPipelineManager.endCameraRendering+=Bitti;}
 void OnDisable(){RenderPipelineManager.endCameraRendering-=Bitti;if(kucuk){kucuk.Release();Destroy(kucuk);}}
 void Bitti(ScriptableRenderContext c,Camera k){var o=Oyun.I;if(o&&k==o.AnaKamera)cizilen=Time.frameCount;}
 void Update(){var o=Oyun.I;if(!o||!o.AnaKamera)return;bool surus=o.st==Durum.Oyun;cizilmeyen=surus?Time.frameCount-cizilen:0;if(!surus)karanlik=0;
  if((t-=Time.unscaledDeltaTime)>0)return;t=1;if(surus)Olc(o.SonDoku);
  bool cok;lock(kilit)cok=hatalar.Exists(h=>h.n>60);/* zararsız tek hatalar oyuncuyu rahatsız etmesin */bool ac=Kayit.D.tani||surus&&cok||karanlik>1||cizilmeyen>20;if(ac&&!kutu)Kur();if(kutu&&kutu.activeSelf!=ac)kutu.SetActive(ac);if(ac){yazi.text=Metin(o);Yerlestir();}}
 /// <summary>Sahne dokusunun küçük bir kopyasını okur: tamamen siyahsa ya da hiç yazılmamışsa anlaşılır.</summary>
 void Olc(RenderTexture r){if(!r||bekliyor||!SystemInfo.supportsAsyncGPUReadback){if(!r){ozet="";karanlik=0;}return;}if(!kucuk)kucuk=new RenderTexture(32,18,0,RenderTextureFormat.ARGB32){name="Tanı"};Graphics.Blit(r,kucuk);bekliyor=true;
  AsyncGPUReadback.Request(kucuk,0,TextureFormat.RGBA32,q=>{bekliyor=false;if(!this)return;if(q.hasError){ozet="okunamadı";return;}int az=255,cok=0,top=0;var d=q.GetData<Color32>();for(int i=0;i<d.Length;i++){int v=Mathf.Max(d[i].r,Mathf.Max(d[i].g,d[i].b));az=Mathf.Min(az,v);cok=Mathf.Max(cok,v);top+=v;}ozet=az+"/"+top/d.Length+"/"+cok;karanlik=cok<4?karanlik+1:0;});}
 static string B(bool b)=>b?"var":"yok";
 string Metin(Oyun o){var s=new StringBuilder(900);var k=o.AnaKamera;var r=o.SahneDoku;var p=k.transform.position;var h=Cizim.Ayar;
  s.Append("TANI  ").Append(Application.version).Append("  Unity ").Append(Application.unityVersion).Append("  ").Append(SystemInfo.deviceModel).Append('\n');
  s.Append(SystemInfo.graphicsDeviceName).Append("  ").Append(Kes(SystemInfo.graphicsDeviceVersion,90)).Append("  bellek ").Append(SystemInfo.systemMemorySize).Append('/').Append(SystemInfo.graphicsMemorySize).Append('\n');
  s.Append("ekran ").Append(Screen.width).Append('x').Append(Screen.height).Append("  doku ").Append(r?r.width+"x"+r.height+" "+r.antiAliasing+"x "+r.graphicsFormat+(r.IsCreated()?"":" KAYIP"):"yok").Append(o.SonDoku!=r?" kenar":"").Append("  HDR ").Append(B(k.allowHDR)).Append("  gölge ").Append(h?h.mainLightShadowmapResolution+"/"+h.shadowDistance.ToString("0"):"-").Append("  ").Append(o.fps).Append(" kare/sn\n");
  s.Append("çizilmeyen kare ").Append(cizilmeyen).Append("  ışık ").Append(ozet).Append("  kamera ").Append(p.ToString("0.0")).Append(" açı ").Append(k.fieldOfView.ToString("0.0")).Append("  ayar ").Append(o.AkiciDurum()).Append('\n');
  lock(kilit)foreach(var e in hatalar)s.Append(e.n).Append("× ").Append(e.s).Append('\n');return s.ToString();}
 void Kur(){kutu=new GameObject("Tanı");var c=kutu.AddComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=900;var z=new GameObject("Zemin",typeof(RectTransform)).AddComponent<Image>();z.transform.SetParent(kutu.transform,false);z.color=new Color(0,0,0,.72f);z.raycastTarget=false;
  yazi=new GameObject("Yazı",typeof(RectTransform)).AddComponent<Text>();yazi.transform.SetParent(z.transform,false);yazi.font=Resources.Load<Font>("Yazi/Overpass-Kalin");yazi.color=Color.white;yazi.raycastTarget=false;yazi.alignment=TextAnchor.UpperLeft;yazi.horizontalOverflow=HorizontalWrapMode.Wrap;yazi.verticalOverflow=VerticalWrapMode.Truncate;var w=yazi.rectTransform;w.anchorMin=Vector2.zero;w.anchorMax=Vector2.one;w.offsetMin=new Vector2(8,4);w.offsetMax=new Vector2(-8,-4);}
 /// <summary>Ekran dönünce yazı yeniden sığdırılır: kutu yazı kadar yükselir, en çok ekranın yarısını kaplar.</summary>
 void Yerlestir(){var a=Screen.safeArea;var q=(RectTransform)yazi.transform.parent;q.anchorMin=q.anchorMax=q.pivot=Vector2.zero;q.anchoredPosition=a.position;q.sizeDelta=new Vector2(a.width,a.height*.5f);int b=Mathf.RoundToInt(Mathf.Min(a.width,a.height)/(a.width>a.height?46:52));for(;;b--){yazi.fontSize=b;if(b<=10||yazi.preferredHeight<a.height*.5f-8)break;}q.sizeDelta=new Vector2(a.width,Mathf.Min(a.height*.5f,yazi.preferredHeight+8));}
}
public partial class Oyun{
 public Camera AnaKamera=>cam;public RenderTexture SahneDoku=>sahneR;/// <summary>Kenarları yumuşatılmış, ekrana büyütülen görüntü.</summary>
 public RenderTexture SonDoku=>kesR?kesR:sahneR;
 public string AkiciDurum()=>D.grafik+"/"+string.Join("",D.ga)+" ölçek "+olcek.ToString("0.00")+" kademe "+kademe+(D.otoHiz?" oto":"")+(D.duz?" güvenli":"");
}
}
