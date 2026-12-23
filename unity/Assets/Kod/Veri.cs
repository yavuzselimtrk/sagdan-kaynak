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
 public float ses=.7f,muzik=.5f;public int grafik=1,kontrol=0;public bool otoGaz,titresim=true,hasar=true,yavas=true,sarsinti=true,fps;
 public static Kayit D;
 public static void Yukle(){try{D=JsonUtility.FromJson<Kayit>(PlayerPrefs.GetString("sagdan-kaynak",""));}catch(Exception){D=null;}D??=new Kayit();if(D.fx==null||D.fx.Length!=9)D.fx=new bool[9];if(!D.garaj.Contains(D.arac))D.arac="poyraz";}
 public static void Yaz(){PlayerPrefs.SetString("sagdan-kaynak",JsonUtility.ToJson(D));PlayerPrefs.Save();}
 public int[] Gel(string k){var y=gel.Find(x=>x.k==k);if(y==null){y=new Yukseltme{k=k};gel.Add(y);}return y.u;}
 public int Rek(string m){var r=rekor.Find(x=>x.k==m);return r==null?0:r.v;}
 public void RekYaz(string m,int v){var r=rekor.Find(x=>x.k==m);if(r==null)rekor.Add(new Rekor{k=m,v=v});else r.v=v;}
}
public class Semt{public string n,k;public int len,s;public bool m;public float d;public Semt(string n,string k,int len,bool m,float d){this.n=n;this.k=k;this.len=len;this.m=m;this.d=d;}}
public struct Konum{public Semt z;public int i,c;}
public static class Yol{
 public static readonly Semt[] ZN={new("Avcılar","apt",30,true,1),new("Cevizlibağ","sur",26,true,1.15f),new("Mecidiyeköy","plaza",30,true,1.3f),new("Boğaz Köprüsü","kopru",25,false,1.15f),new("Altunizade","yesil",24,true,.9f),new("Göztepe","apt2",28,true,1.15f),new("Avrasya Tüneli","tunel",22,false,.8f),new("Sahil Yolu","sahil",30,false,.85f)};
 public static readonly int Tot;public static readonly float TUR;public static readonly float[] LN={-5.1f,-1.7f,1.7f,5.1f};
 static readonly int[] ix;static readonly float[] ex,ey;
 static Yol(){int t=0;foreach(var z in ZN){z.s=t;t+=z.len;}Tot=t;TUR=t*40f;ix=new int[t];for(int i=0;i<8;i++)for(int c=0;c<ZN[i].len;c++)ix[ZN[i].s+c]=i;
  ex=Ort(k=>k=="kopru"?.05f:k=="tunel"?.45f:k=="sahil"?1.1f:k=="yesil"?1.2f:1);ey=Ort(k=>k=="kopru"?.12f:k=="tunel"?.25f:k=="sahil"?.1f:k=="yesil"?1.35f:k=="plaza"?1.1f:1);}
 static float[] Ort(Func<string,float> f){int n=Tot*4;var v=new float[n];for(int i=0;i<n;i++)v[i]=f(ZN[ix[i/4]].k);for(int k=0;k<2;k++){var w=new float[n];for(int i=0;i<n;i++){float t=0;for(int j=-7;j<8;j++)t+=v[(i+j+n)%n];w[i]=t/15;}v=w;}return v;}
 public static int Parca(float s){int c=Mathf.FloorToInt(s/40f)%Tot;return c<0?c+Tot:c;}
 public static Konum At(float s){int c=Parca(s),i=ix[c];return new Konum{z=ZN[i],i=i,c=c-ZN[i].s};}
 public static string K(float s)=>ZN[ix[Parca(s)]].k;
 static float Env(float[] e,float s){int n=e.Length;float q=(s/10f)%n;if(q<0)q+=n;int i=Mathf.Min((int)q,n-1);return Mathf.Lerp(e[i],e[(i+1)%n],q-i);}
 public static float KX(float s)=>(.00105f*Mathf.Sin(.0068f*s)+.00055f*Mathf.Sin(.0127f*s+1.3f)+.0003f*Mathf.Sin(.0031f*s+2.2f))*Env(ex,s);
 public static float KY(float s)=>-(6.5f*.0112f*.0112f*Mathf.Sin(.0112f*s+.4f)+2.6f*.0237f*.0237f*Mathf.Sin(.0237f*s+2f))*.5f*Env(ey,s);
 public static float Egim(float s)=>(6.5f*.0112f*Mathf.Cos(.0112f*s+.4f)+2.6f*.0237f*Mathf.Cos(.0237f*s+2f))*Env(ey,s);
 // görüş boyunca 21 düğüm: x, x eğimi, y, y eğimi
 public static readonly Vector4[] N=new Vector4[21];
 public static void Bukum(float s0,bool duz){float x=0,sx=0,y=0,sy=0;for(int i=0;i<21;i++){if(duz){N[i]=Vector4.zero;continue;}N[i]=new Vector4(x,sx,y,sy);for(int j=0;j<5;j++){float q=s0+i*30+j*6+3,a=KX(q)*2,b=KY(q)*2;x+=sx*6+a*18;sx+=a*6;y+=sy*6+b*18;sy+=b*6;}}}
 static float Dugum(float d,int a,int b){float q=Mathf.Clamp(d,0,599)/30f;int i=(int)q;float t=q-i,t2=t*t,t3=t2*t;return(2*t3-3*t2+1)*N[i][a]+(t3-2*t2+t)*30*N[i][b]+(3*t2-2*t3)*N[i+1][a]+(t3-t2)*30*N[i+1][b];}
 public static float X(float d)=>Dugum(d,0,1);public static float Y(float d)=>Dugum(d,2,3);
}
}
