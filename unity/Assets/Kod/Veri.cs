using System;using System.Collections.Generic;using UnityEngine;
namespace SK{
public class AracBilgi{
 public readonly string k,ad,ac,tip,mt;public readonly int p;public readonly float a,v,g,hp;public readonly bool tb,vt,ev,sabit;public bool Moto=>mt!="";
 public AracBilgi(string k,string ad,string ac,string tip,string mt,int p,float a,float v,float g,float hp,bool tb,bool vt,bool ev,bool sabit){this.k=k;this.ad=ad;this.ac=ac;this.tip=tip;this.mt=mt;this.p=p;this.a=a;this.v=v;this.g=g;this.hp=hp;this.tb=tb;this.vt=vt;this.ev=ev;this.sabit=sabit;}
 static Dictionary<string,AracBilgi> d;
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
 public float ses=.7f,muzik=.5f;public int grafik=1,kontrol=0;public bool otoGaz,titresim=true,hasar=true,yavas=true,sarsinti=true,fps;public List<TusYer> tuslar=new();public float tusSaydam=.95f;
 public static Kayit D;
 public static void Yukle(){try{D=JsonUtility.FromJson<Kayit>(PlayerPrefs.GetString("sagdan-kaynak",""));}catch(Exception){D=null;}D??=new Kayit();D.tuslar??=new();if(D.fx==null||D.fx.Length!=9)D.fx=new bool[9];if(!D.garaj.Contains(D.arac))D.arac="poyraz";}
 public static void Yaz(){PlayerPrefs.SetString("sagdan-kaynak",JsonUtility.ToJson(D));PlayerPrefs.Save();}
 public int[] Gel(string k){var y=gel.Find(x=>x.k==k);if(y==null){y=new Yukseltme{k=k};gel.Add(y);}return y.u;}
 public int Rek(string m){var r=rekor.Find(x=>x.k==m);return r==null?0:r.v;}
 public void RekYaz(string m,int v){var r=rekor.Find(x=>x.k==m);if(r==null)rekor.Add(new Rekor{k=m,v=v});else r.v=v;}
}
}
