using System;using System.Collections.Generic;using UnityEngine;
namespace SK{
public class AracBilgi{
 public readonly string k,ad,ac,tip,mt,sinif;public readonly int p;public readonly float a,v,g,hp;public readonly bool tb,vt,ev,sabit;public bool Moto=>mt!="";
 public AracBilgi(string k,string ad,string ac,string tip,string mt,int p,float a,float v,float g,float hp,bool tb,bool vt,bool ev,bool sabit,string sinif=""){this.sinif=sinif!=""?sinif:p<=6000?"D":p<=20000?"C":p<=40000?"B":p<=70000?"A":"S";this.k=k;this.ad=ad;this.ac=ac;this.tip=tip;this.mt=mt;this.p=p;this.a=a;this.v=v;this.g=g;this.hp=hp;this.tb=tb;this.vt=vt;this.ev=ev;this.sabit=sabit;}
 static Dictionary<string,AracBilgi> d;
 /// <summary>Veri/araclar.txt varsa satırları tabloya işler: aynı anahtar değişir, yeni anahtar eklenir. Yeni model dosyalarıyla birlikte kurulur.</summary>
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Ek(){var t=Resources.Load<TextAsset>("Veri/araclar");if(!t)return;var l=new List<AracBilgi>(Tablo.Araclar);float S(string x)=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture);
  foreach(var satir in t.text.Split('\n')){var q=satir.Trim().Split('|');if(q.Length<15)continue;var y=new AracBilgi(q[0],q[1],q[2],q[3],q[4],int.Parse(q[5]),S(q[6]),S(q[7]),S(q[8]),S(q[9]),q[10]=="1",q[11]=="1",q[12]=="1",q[13]=="1",q[14]);int i=l.FindIndex(a=>a.k==y.k);if(i>=0){l[i]=y;continue;}i=l.FindIndex(a=>!a.Moto&&a.p>y.p);if(i<0)i=l.Count;l.Insert(i,y);}
  // önce arabalar, sonra motorlar; ikisi de ucuzdan pahalıya
  var sira=new List<AracBilgi>(l);sira.Sort((a,b)=>a.Moto!=b.Moto?a.Moto.CompareTo(b.Moto):a.p!=b.p?a.p.CompareTo(b.p):l.IndexOf(a).CompareTo(l.IndexOf(b)));Tablo.Araclar=sira.ToArray();d=null;}
 public static AracBilgi Bul(string k){if(d==null){d=new();foreach(var a in Tablo.Araclar)d[a.k]=a;}return d.TryGetValue(k,out var r)?r:Tablo.Araclar[0];}
}
public class GorevTanim{public readonly string k,m;public readonly int[] n;public readonly int o;public GorevTanim(string k,string m,int a,int b,int c,int o){this.k=k;this.m=m;n=new[]{a,b,c};this.o=o;}}
[Serializable]public class Gorev{public string k;public float n,p;public int r;public bool ok;}
[Serializable]public class Yukseltme{public string k;public int[] u=new int[8];}
[Serializable]public class Rekor{public string k;public int v;}
[Serializable]public class Kayit{
 public int para,xp,semt,hava,kamera,istasyon,yazi;public List<string> garaj=new(){"poyraz","sehir","emektar","naked"};public string arac="poyraz",renk="#c9262c",saat="sabah",mod="mesai",sonGorev="",neon="",plaka="34 SK 034",camYazi="MAŞALLAH";
 public List<string> parca=new();
 public List<Yukseltme> gel=new();public List<Gorev> gorev=new();public List<Rekor> rekor=new();public bool[] fx=new bool[9];
 public float ses=.7f,muzik=.5f;public int grafik=1,kontrol=0;/* grafik ayarları: bkz. Grafik.cs */public int[] ga;public int kareSinir=1,renkTon;public bool otoHiz=true;public float parlak=.5f,kontrast=.5f,canli=.5f,keskin=.5f,aci=.5f;public bool otoGaz,titresim=true,hasar=true,yavas=true,sarsinti=true,fps,duz/* güvenli görüntü: sahne doğrudan ekrana çizilir */,tani;public List<TusYer> tuslar=new();public float tusSaydam=.95f;
  // elmas, araç başına görünüm, günlük hediye ve teslim edilmiş gerçek satın almalar
 public int elmas=20,hediyeGun,hediyeSira;public string korna="";public List<Gorunum> gor=new();public List<string> islem=new();public List<Yakalanma> yakalanma=new();
 public static Kayit D;const string AD="sagdan-kaynak",YEDEK="sagdan-kaynak-yedek";
 static Kayit Oku(string ad){try{var s=PlayerPrefs.GetString(ad,"");return s.Length<2?null:JsonUtility.FromJson<Kayit>(s);}catch(Exception){return null;}}
 /// <summary>Kayıt bozuksa bir önceki açılıştaki yedeğe döner; eksik ya da geçersiz alanları onarır.</summary>
 public static void Yukle(){D=Oku(AD);if(D!=null){PlayerPrefs.SetString(YEDEK,PlayerPrefs.GetString(AD));}else D=Oku(YEDEK)??new Kayit();D.Onar();}
 /// <summary>Oyundan kaldırılan araçlar için bu açılışta geri verilen para ve elmas; menüde bir kez söylenir.</summary>
 public static int IadePara,IadeElmas,IadeArac;
 /// <summary>Kaldırılan araçları kayıttan siler; satın alınmışsa aracın ve geliştirmelerinin bedelini geri verir. Alınan parçalar bütün araçlarda geçerli olduğu için kalır.</summary>
 void EskiAraclar(){IadePara=IadeElmas=IadeArac=0;foreach(var e in Tablo.Kalkan){if(garaj.RemoveAll(k=>k==e.Key)==0)continue;IadeArac++;IadePara+=e.Value;var y=gel.Find(x=>x.k==e.Key);if(y!=null)for(int i=0;i<8;i++)for(int s=0;s<y.u[i];s++)if(s<4)IadePara+=Arayuz.UFiyat(s);else IadeElmas+=Arayuz.UELM[i];}
  para=(int)Math.Min(int.MaxValue,(long)para+IadePara);elmas+=IadeElmas;
  gel.RemoveAll(x=>Tablo.Kalkan.ContainsKey(x.k));gor.RemoveAll(x=>Tablo.Kalkan.ContainsKey(x.k));yakalanma.RemoveAll(x=>x==null||x.k==null||Tablo.Kalkan.ContainsKey(x.k));
  if(arac is"chop"or"kasir")arac="naked";}
 void Onar(){Oyun.AyarOnar(this);tuslar??=new();if(fx==null||fx.Length!=9)fx=new bool[9];garaj??=new();parca??=new();gel??=new();gorev??=new();rekor??=new();gor??=new();islem??=new();yakalanma??=new();korna??="";foreach(var k in new[]{"poyraz","sehir","emektar","naked"})if(!garaj.Contains(k))garaj.Add(k);para=Mathf.Max(0,para);elmas=Mathf.Max(0,elmas);gel.RemoveAll(y=>y==null||y.k==null);foreach(var y in gel){if(y.u==null||y.u.Length!=8)Array.Resize(ref y.u,8);for(int i=0;i<8;i++)y.u[i]=Mathf.Clamp(y.u[i],0,5);}gor.RemoveAll(g=>g==null||g.k==null||g.d==null);EskiAraclar();if(!garaj.Contains(arac))arac="poyraz";if(!ColorUtility.TryParseHtmlString(renk??"",out _))renk="#c9262c";}
 public static void Yaz(){PlayerPrefs.SetString(AD,JsonUtility.ToJson(D));PlayerPrefs.Save();}
 public Gorunum Gor(string k){var g=gor.Find(x=>x.k==k);if(g==null){g=new Gorunum{k=k};gor.Add(g);}return g;}
 public int[] Gel(string k){var y=gel.Find(x=>x.k==k);if(y==null){y=new Yukseltme{k=k};gel.Add(y);}return y.u;}
 public int Rek(string m){var r=rekor.Find(x=>x.k==m);return r==null?0:r.v;}
 public void RekYaz(string m,int v){var r=rekor.Find(x=>x.k==m);if(r==null)rekor.Add(new Rekor{k=m,v=v});else r.v=v;}
}
}
