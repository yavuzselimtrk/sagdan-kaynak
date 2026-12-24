using System.Reflection;using UnityEditor;using UnityEngine;
namespace SK.Duzen{
/// <summary>Oynatma kipinde otomatik sürüş denemesi ve ekran görüntüsü. APK'ya girmez.</summary>
public static class Dene{
 const BindingFlags BF=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
 public static string Hazir(){var g=Oyun.I;return g==null?"yok":g.st+" "+g.yuk;}
 static void Basla(string mod,double m){var g=Oyun.I;g.enabled=false;AudioListener.pause=true;g.GetComponent<Ses>().enabled=false;int z=Yol.ZN[0].s,e=Kayit.D.semt;Kayit.D.semt=0;Yol.ZN[0].s=(int)(m/40);g.Basla(mod);Yol.ZN[0].s=z;Kayit.D.semt=e;g.cd=0;}
 /// <summary>Çizim yapmadan hızlı sürüş: şerit dışına çıkan, duran araçları ve hataları sayar.</summary>
 public static string Sur(string mod,int km,int son,float sure){var g=Oyun.I;var oy=typeof(Oyun).GetMethod("Oyna",BF);var tr=typeof(Oyun).GetMethod("Trafik",BF);Basla(mod,km*1000);var sw=System.Diagnostics.Stopwatch.StartNew();int kare=0,dis=0,dur=0,cars=0,sem=0,zz=-1,emn=0,arz=0,tas=0;var a=new object[]{.1f};
  while(g.P.s<(son-km)*1000&&sw.Elapsed.TotalSeconds<sure&&g.st==Durum.Oyun){g.P.hp=1;g.P.inv=1;g.P.v=60;g.pz.b=0;g.time=Mathf.Max(g.time,5);float s=g.P.s;int l=Mathf.Clamp(2,Yol.Ilk(s),Yol.Son(s));g.P.x=Yol.LN[l];g.P.vx=0;oy.Invoke(g,a);tr.Invoke(g,a);kare++;if(g.zi!=zz){zz=g.zi;sem++;}
   foreach(var q in g.act){float d=q.s-g.P.s;if(d<-90||d>440)continue;if(q.arz){if(!q.blk&&q.hit<=0&&!q.dead){arz++;if(!Yol.Omuz(q.s))emn++;}continue;}cars++;if(q.v<1&&!q.dead)dur++;if(q.x<Yol.Sol(q.s)-.1f||q.x>Yol.Sag(q.s)+.1f)dis++;}}
  tas=g.tas;return $"{mod} km{km} s={g.P.s} kare={kare} arac={(float)cars/Mathf.Max(1,kare):0.0} disari={dis} duran={dur} ariza={arz}/{emn} semt={sem} yolcu={tas} st={g.st} {g.bitB} {sw.Elapsed.TotalSeconds:0.0}sn\n";}
 public static void Cek(string ad,double m,string saat,int kamera,bool geri,float hiz,int en,int boy,string mod="sonsuz",bool arayuz=false){var g=Oyun.I;var D=Kayit.D;D.saat=saat;D.kamera=kamera;g.SetTime();Basla(mod,m);g.P.v=hiz;for(int k=0;k<40;k++){g.P.hp=1;g.P.v=hiz;g.K.up=false;g.K.back=geri;g.Kare(.03f);}
  var rt=new RenderTexture(en,boy,24){antiAliasing=8};g.cam.targetTexture=rt;g.Kare(.001f);g.cam.Render();RenderTexture.active=rt;var t=new Texture2D(en,boy,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,en,boy),0,0);System.IO.Directory.CreateDirectory("Yapim/g");System.IO.File.WriteAllBytes("Yapim/g/"+ad+".jpg",t.EncodeToJPG(90));g.cam.targetTexture=null;RenderTexture.active=null;g.K.back=false;rt.Release();Object.Destroy(t);}
 /// <summary>Oyun penceresini arayüzüyle birlikte çeker. Satır: ad|en|boy|araç|mod|metre|saat|hava|kamera|hız|direksiyon(-1..1)|sayfa(hud,mola,duzen,ayar)|dön(1: önce ters yönde başlar)</summary>
 public static string Seri(string s){if(Oyun.I==null)return"yok";Application.runInBackground=true;System.IO.Directory.CreateDirectory("Yapim/g");bitti="";Oyun.I.StartCoroutine(Kos(s.Split('\n')));return"başladı";}
 public static string bitti="";
 static System.Collections.IEnumerator Kos(string[] l){var g=Oyun.I;var D=Kayit.D;var kay=JsonUtility.ToJson(D);foreach(var q in l){var a=q.Trim().Split('|');if(a.Length<13)continue;int w=int.Parse(a[1]),h=int.Parse(a[2]);bool don=a[12]=="1";PlayModeWindow.SetCustomRenderingResolution((uint)(don?h:w),(uint)(don?w:h),"deneme");yield return null;yield return null;
   D.arac=a[3];D.saat=a[6];D.hava=int.Parse(a[7]);D.kamera=int.Parse(a[8]);D.semt=0;int z=Yol.ZN[0].s;Yol.ZN[0].s=int.Parse(a[5])/40;g.Basla(a[4]);Yol.ZN[0].s=z;g.cd=0;float hz=float.Parse(a[9],System.Globalization.CultureInfo.InvariantCulture),dr=float.Parse(a[10],System.Globalization.CultureInfo.InvariantCulture);g.P.v=hz;
   for(int i=0;i<(don?60:45);i++){if(don&&i==30){PlayModeWindow.SetCustomRenderingResolution((uint)w,(uint)h,"deneme");}g.P.hp=1;g.P.inv=1;g.P.v=hz;g.pz.b=0;g.time=60;if(i>25)g.P.st=dr;yield return null;}
   if(a[11]=="mola"){g.MolaVer();yield return null;}else if(a[11]=="duzen"){g.MolaVer();g.ui.DuzenAc("mola");yield return null;}else if(a[11]=="ayar"){g.Menu();g.ui.Goster("ayar");yield return null;}
   yield return null;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();var o=new Texture2D(t.width,t.height,TextureFormat.RGB24,false);o.SetPixels32(t.GetPixels32());System.IO.File.WriteAllBytes("Yapim/g/"+a[0]+".jpg",o.EncodeToJPG(88));Object.Destroy(t);Object.Destroy(o);bitti+=a[0]+" "+g.fps+"fps; ";}
  JsonUtility.FromJsonOverwrite(kay,D);g.Menu();bitti+="TAMAM";}
}
}
