using System.Collections;using System.Collections.Generic;using System.IO;using System.Reflection;using UnityEditor;using UnityEngine;
namespace SK.Duzen{
/// <summary>Oynatma kipinde menü sayfalarının ekran görüntülerini Yapim/ekran içine çeker. Kaydı sonunda geri koyar; APK'ya girmez.</summary>
public static class Ekran{
 const BindingFlags BF=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;public static string Durumu="bekliyor";
 static void Alan(string ad,object d)=>typeof(Arayuz).GetField(ad,BF).SetValue(Oyun.I.ui,d);
 /// <summary>İstek biçimi: "ad|sayfa|sekme|araç|yuva|seçim|takılı", ör. "garaj2|garaj|oz|poyraz|jant".</summary>
 public static void Cek(int en,int boy,params string[] istek){Application.runInBackground=true;PlayModeWindow.SetCustomRenderingResolution((uint)en,(uint)boy,"Ekran "+en+"x"+boy);Durumu="çekiliyor";Oyun.I.StartCoroutine(Is(istek));}
 static IEnumerator Is(string[] istek){Directory.CreateDirectory("Yapim/ekran");var eski=Kayit.D;string a=PlayerPrefs.GetString("sagdan-kaynak",""),b=PlayerPrefs.GetString("sagdan-kaynak-yedek","");AudioListener.pause=true;
  var d=JsonUtility.FromJson<Kayit>(JsonUtility.ToJson(eski));d.para=48250;d.elmas=340;d.xp=5200;d.saat="aksam";d.hava=0;Kayit.D=d;yield return null;yield return null;
  foreach(var s in istek){var q=(s+"|||||").Split('|');var g=Oyun.I;g.onizle=null;g.gBasla();if(g.st!=Durum.Menu&&q[1]!="mola"&&q[1]!="bitti")g.Menu();if(q[2]!="")Alan("bolum",q[2]);if(q[3]!=""){d.arac=q[3];if(!d.garaj.Contains(q[3]))d.garaj.Add(q[3]);Alan("bak",q[3]);g.AracKur(q[3]);}if(q[4]!="")Alan("yuva",q[4]);if(q.Length>6&&q[6]!=""){foreach(var e in q[6].Split(',')){var ay=e.Split(':');d.Gor(d.arac).Koy(ay[0],ay[1]);}g.AracKur(d.arac);}Alan("sec",null);
   if(q[1]=="hud"){g.Basla("mesai");}else g.ui.Goster(q[1]);if(q[1]=="garaj"&&q[2]=="oz")g.GarajBak(q[4]);
   if(q[5]!=""){typeof(Arayuz).GetMethod("Dene",BF).Invoke(g.ui,new object[]{q[5]});g.ui.Goster(q[1]);}
   float t=Time.realtimeSinceStartup;int k=0;float bekle=q[1]=="hud"?6:3.5f;while(Time.realtimeSinceStartup-t<bekle||k<50){k++;yield return null;}
   yield return new WaitForEndOfFrame();var r=ScreenCapture.CaptureScreenshotAsTexture();var c=new Texture2D(r.width,r.height,TextureFormat.RGB24,false);c.SetPixels32(r.GetPixels32());File.WriteAllBytes("Yapim/ekran/"+q[0]+".jpg",c.EncodeToJPG(88));Object.Destroy(r);Object.Destroy(c);Durumu="çekildi: "+q[0];}
  Kayit.D=eski;PlayerPrefs.SetString("sagdan-kaynak",a);PlayerPrefs.SetString("sagdan-kaynak-yedek",b);PlayerPrefs.Save();Durumu="bitti";}
}
}
