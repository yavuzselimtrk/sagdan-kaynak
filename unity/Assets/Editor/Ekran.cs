using System.Collections;using System.Collections.Generic;using System.IO;using System.Reflection;using UnityEditor;using UnityEngine;
namespace SK.Duzen{
/// <summary>Oynatma kipinde menü sayfalarının ekran görüntülerini Yapim/ekran içine çeker. Kaydı sonunda geri koyar; APK'ya girmez.</summary>
public static class Ekran{
 const BindingFlags BF=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;public static string Durumu="bekliyor";
 static void Alan(string ad,object d)=>typeof(Arayuz).GetField(ad,BF).SetValue(Oyun.I.ui,d);
 /// <summary>İstek biçimi: "ad|sayfa|sekme|araç|yuva|seçim|takılı", ör. "garaj2|garaj|oz|poyraz|jant".</summary>
 public static void Cek(int en,int boy,params string[] istek){Application.runInBackground=true;PlayModeWindow.SetCustomRenderingResolution((uint)en,(uint)boy,"Ekran "+en+"x"+boy);Durumu="çekiliyor";Oyun.I.StartCoroutine(Is(istek));}
 /// <summary>Mağaza ürünlerini ve simgeleri oyunun içine konacak hazır resimlere çevirir (Resources/Vitrin). Oynatma kipinde çalışır.</summary>
 public static string Pisir(){Directory.CreateDirectory("Assets/Resources/Vitrin");string bos="";int n=0;void Yaz(string k,string ad){var t=Vitrin.Cek(k,8,true);if(!t){bos+=k+" ";return;}bool i=k.StartsWith("ikon");File.WriteAllBytes("Assets/Resources/Vitrin/"+ad+(i?".png":".jpg"),i?t.EncodeToPNG():t.EncodeToJPG(93));Object.Destroy(t);n++;}
  foreach(var k in Urunler.Hepsi)if(k is not("elmas"or"altin"))Yaz("urun:"+k,"urun_"+k);foreach(var k in new[]{"elmas","altin"})Yaz("ikon:"+k,"ikon_"+k);return n+" resim; boş: "+bos;}
 /// <summary>Bir aracın satılan her parçasının küçük resmini tek yaprakta toplar; boş kalanların listesini döner.</summary>
 public static string Yaprak(string ad,string arac,params string[] yuvalar){Directory.CreateDirectory("Yapim/ekran");var l=new List<string>();var g=Kayit.D.Gor(arac);if(yuvalar.Length==1&&yuvalar[0]=="set")foreach(var s in Magaza.Setler)l.Add("set:"+s.k+"~x");else foreach(var y in Montaj.Uygun(AracBilgi.Bul(arac)))if(yuvalar.Length==0||System.Array.IndexOf(yuvalar,y.k)>=0)foreach(var s in y.s)l.Add("ozel:"+arac+":"+y.k+":"+s.v+"~x");
  const int W=256,H=160,N=6;int sat=(l.Count+N-1)/N;var c=new Texture2D(W*N,H*sat,TextureFormat.RGB24,false);string bos="";for(int i=0;i<l.Count;i++){Texture2D t=null;try{t=Vitrin.Cek(l[i],4,true);}catch(System.Exception e){Debug.LogException(e);}if(!t){bos+=l[i]+" ";continue;}for(int y=0;y<H;y++)for(int x=0;x<W;x++)c.SetPixel(i%N*W+x,(sat-1-i/N)*H+y,t.GetPixelBilinear((x+.5f)/W,(y+.5f)/H));Object.Destroy(t);}File.WriteAllBytes("Yapim/ekran/"+ad+".jpg",c.EncodeToJPG(84));Object.Destroy(c);return l.Count+" resim; boş: "+bos;}
 static IEnumerator Is(string[] istek){Directory.CreateDirectory("Yapim/ekran");var eski=Kayit.D;string a=PlayerPrefs.GetString("sagdan-kaynak",""),b=PlayerPrefs.GetString("sagdan-kaynak-yedek","");AudioListener.pause=true;
  var d=JsonUtility.FromJson<Kayit>(JsonUtility.ToJson(eski));d.para=48250;d.elmas=340;d.xp=5200;d.saat="aksam";d.hava=0;Kayit.D=d;yield return null;yield return null;
  foreach(var s in istek){var q=(s+"|||||").Split('|');var g=Oyun.I;g.onizle=null;g.gBasla();if(g.st!=Durum.Menu&&q[1]!="mola"&&q[1]!="bitti")g.Menu();if(q[2]!=""&&q[1]!="hud")Alan("bolum",q[2]);if(q[3]!=""){d.arac=q[3];if(!d.garaj.Contains(q[3]))d.garaj.Add(q[3]);Alan("bak",q[3]);g.AracKur(q[3]);}if(q[4]!="")Alan("yuva",q[4]);if(q.Length>6&&q[6]!=""){foreach(var e in q[6].Split(',')){var ay=e.Split(':');d.Gor(d.arac).Koy(ay[0],ay[1]);}g.AracKur(d.arac);}Alan("sec",null);
   bool hiz=q[2]=="hiz";if(q[1]=="hud"){g.Basla("mesai");}else g.ui.Goster(q[1]);if(q[1]=="garaj"&&q[2]=="oz")g.GarajBak(q[4]);
   if(q[5]!=""){typeof(Arayuz).GetMethod("Dene",BF).Invoke(g.ui,new object[]{q[5]});g.ui.Goster(q[1]);}
   float t=Time.realtimeSinceStartup;int k=0;float bekle=hiz?11:q[1]=="hud"?6:3.5f;while(Time.realtimeSinceStartup-t<bekle||k<50){k++;if(hiz&&Time.realtimeSinceStartup-t>6)g.P.v=Mathf.Max(g.P.v,38);yield return null;}
   yield return new WaitForEndOfFrame();var r=ScreenCapture.CaptureScreenshotAsTexture();var c=new Texture2D(r.width,r.height,TextureFormat.RGB24,false);c.SetPixels32(r.GetPixels32());File.WriteAllBytes("Yapim/ekran/"+q[0]+".jpg",c.EncodeToJPG(88));Object.Destroy(r);Object.Destroy(c);Durumu="çekildi: "+q[0];}
  Kayit.D=eski;PlayerPrefs.SetString("sagdan-kaynak",a);PlayerPrefs.SetString("sagdan-kaynak-yedek",b);PlayerPrefs.Save();Durumu="bitti";}
}
}
