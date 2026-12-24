using System;using System.Collections.Generic;using System.IO;using UnityEngine;
namespace SK{
/// <summary>
/// Ana yola katılan (tip 0) ya da ondan ayrılan (tip 1) bağlantı kolu. Kolun ucu (burun) s noktasındadır;
/// p noktaları gidiş yönünde sıralıdır: x yanal, y yükseklik, z yol boyunca konum (burna göre).
/// </summary>
public class Kol{
 public const float L1=60,LA=110,LT=50,E1=50,EA=80,ET=40;
 public float s,xn,eg,xa,kenar,len,ad;public int tip;public Vector3[] p;public bool[] kop;
 /// <summary>Burundan ana yol yönüne uzaklık (m) → kol ekseninin x konumu.</summary>
 public float X(float d){float l=tip==0?L1:E1;if(d>=l)return xa;if(d<0)d=0;float t=d/l,t2=t*t,t3=t2*t;return(2*t3-3*t2+1)*xn-(t3-2*t2+t)*l*eg+(3*t2-2*t3)*xa;}
 /// <summary>Burundan d metre içeride genişletilmiş yolun sağ kenarı.</summary>
 public float Kenar(float d,float sag){float l=tip==0?L1:E1,a=tip==0?LA:EA,t=tip==0?LT:ET;if(d<0||d>l+a+t)return sag;return Mathf.Max(sag,d<=l+a?X(d)+2.15f:Mathf.Lerp(xa+2.15f,sag,(d-l-a)/t));}
 public float Boy=>tip==0?L1+LA+LT:E1+EA+ET;
 /// <summary>Kol üstünde u metredeki yer ve yön.</summary>
 public Vector3 Yer(float u,out Vector3 yon)=>Baglanti.Cizgi(p,ad,u,out yon);
}
/// <summary>Üstünde çevre trafiği yürüyen yan yol. p.z yolun başına (s) göredir.</summary>
public class Hat{public float s,w,ad,len;public int k;public bool tek;public Vector3[] p;bool hazir;
 /// <summary>Yükseklikler ilk kullanımda araziye oturtulur (çizimle aynı kural).</summary>
 public void Hazirla(){if(hazir)return;hazir=true;for(int i=0;i<p.Length;i++)p[i].y=Baglanti.Otur(p,i,s,w/2,p[i].y)+.1f;}}
/// <summary>Bağlantı kolları ve araçlı yan yollar: veriyi okur, ana yolu kolların katıldığı yerde genişletir.</summary>
public static class Baglanti{
 public static Kol[] K=new Kol[0];public static Hat[] H=new Hat[0];static short[] bol,agiz;static List<int>[] hatC;
 static int M(int i)=>((i%Harita.NS)+Harita.NS)%Harita.NS;
 public static Vector3 Cizgi(Vector3[] p,float ad,float u,out Vector3 yon){float q=Mathf.Clamp(u/ad,0,p.Length-1.001f);int i=(int)q;var d=p[i+1]-p[i];var a=i>0?p[i]-p[i-1]:d;var c=i+2<p.Length?p[i+2]-p[i+1]:d;float t=q-i;yon=t<.5f?Vector3.Lerp(a,d,.5f+t):Vector3.Lerp(d,c,t-.5f);return p[i]+d*t;}
 public static void Kur(byte[] v,float[] sol,float[] sag,byte[] ser,byte[] bay){
  int n=Harita.NS;bol=new short[n];agiz=new short[n];for(int i=0;i<n;i++){bol[i]=-1;bay[i]&=0xF9;}hatC=new List<int>[Harita.Tot];if(v==null){K=new Kol[0];H=new Hat[0];return;}
  using var r=new BinaryReader(new MemoryStream(v));K=new Kol[r.ReadUInt16()];
  Vector3[] Noktalar(int m,bool[] kp){var p=new Vector3[m];for(int j=0;j<m;j++){float z=r.ReadInt16()/10f,x=r.ReadInt16()/10f,y=r.ReadInt16()/10f;p[j]=new Vector3(x,y,z);bool e=r.ReadByte()!=0;if(kp!=null)kp[j]=e;}return p;}
  for(int k=0;k<K.Length;k++){var q=K[k]=new Kol{s=r.ReadSingle(),xn=r.ReadSingle(),eg=r.ReadSingle(),tip=r.ReadByte()};int m=r.ReadByte();q.kop=new bool[m];q.p=Noktalar(m,q.kop);int i0=M((int)(q.s/10));bool iki=ser[i0]==2;q.xa=iki?5.45f:8.7f;q.kenar=iki?3.72f:6.98f;
   for(int j=1;j<m;j++)q.len+=(q.p[j]-q.p[j-1]).magnitude;q.ad=q.len/(m-1);}
  H=new Hat[r.ReadUInt16()];for(int k=0;k<H.Length;k++){var h=H[k]=new Hat{s=r.ReadSingle(),k=r.ReadByte(),w=r.ReadByte()/10f,tek=(r.ReadByte()&1)!=0};int m=r.ReadByte();h.p=Noktalar(m,null);for(int j=1;j<m;j++)h.len+=(h.p[j]-h.p[j-1]).magnitude;h.ad=h.len/(m-1);int o=-1;foreach(var p in h.p){int c=Harita.Parca(h.s+p.z);if(c!=o&&!(hatC[c]??=new()).Contains(k))hatC[c].Add(k);o=c;}}
  for(int k=0;k<K.Length;k++){var q=K[k];int a=(int)Math.Floor((q.tip==0?q.s-30:q.s-q.Boy)/10),b=(int)Math.Ceiling((q.tip==0?q.s+q.Boy:q.s+30)/10);for(int i=a;i<=b;i++){int j=M(i);bol[j]=(short)k;bay[j]|=2;float d=(i*10f-q.s)*(q.tip==0?1:-1);if(d>=0)sag[j]=q.Kenar(d,sag[j]);}agiz[M((int)Math.Floor(q.s/10))]=(short)(k+1);}}
 /// <summary>Yol yüzeyleri çizilmeden ve araç yürümeden önce kolları araziye oturtur.</summary>
 public static void Oturt(){foreach(var q in K)for(int j=0;j<q.p.Length;j++){float u=q.tip==0?q.len-j*q.ad:j*q.ad,y=Otur(q.p,j,q.s,2.4f,q.p[j].y);q.p[j].y=Mathf.Lerp(.02f,y+.06f,Mathf.Clamp01((u-6)/26));if(q.p[j].y-Harita.Yer(q.s+q.p[j].z,q.p[j].x)>1.7f)q.kop[j]=true;}}
 /// <summary>Yan yol noktasının araziden aşağıda kalmayan yüksekliği.</summary>
 public static float Otur(Vector3[] p,int i,double s,float w,float y){var a=p[Math.Max(0,i-1)];var b=p[Math.Min(p.Length-1,i+1)];float dx=b.x-a.x,dz=b.z-a.z,l=Mathf.Sqrt(dx*dx+dz*dz)+1e-4f,nx=dz/l*w,nz=-dx/l*w;float t=Harita.Yer(s+p[i].z,p[i].x);if(y-t>3)return y;return Mathf.Max(Mathf.Max(y,t),Mathf.Max(Harita.Yer(s+p[i].z+nz,p[i].x+nx),Harita.Yer(s+p[i].z-nz,p[i].x-nx)));}
 /// <summary>Örnekteki (10 m) bağlantı bölgesi; yoksa null.</summary>
 public static Kol Bolge(int i){int k=bol[M(i)];return k<0?null:K[k];}
 /// <summary>Burnu bu 10 metrelik dilimde olan kol; yoksa null.</summary>
 public static Kol Agiz(int i){int k=agiz[M(i)];return k==0?null:K[k-1];}
 /// <summary>Haritadaki aralıkta kalan hatlar.</summary>
 public static List<int> HatC(int c)=>hatC[((c%Harita.Tot)+Harita.Tot)%Harita.Tot];
 /// <summary>Kaldırımdaki bir nesne kolun üstüne düşüyor mu?</summary>
 public static bool Dolu(double s,float x,float m){foreach(var q in K){double d=s-q.s;if(d>340||d<-340)continue;foreach(var p in q.p)if(Mathf.Abs(p.z-(float)d)<m+4&&Mathf.Abs(p.x-x)<m+2.6f)return true;}return false;}
 /// <summary>Oyuncunun sağ sınırı: çıkış ağzında yol burna gelmeden yumuşakça ana yola daralır.</summary>
 public static float Sinir(double s,float sag){var q=Bolge((int)Math.Floor(s/10));if(q==null||q.tip==0)return sag;float d=(float)(q.s-s);if(d>75)return sag;float dar=q.xn-3.1f;return Mathf.Min(sag,d<12?dar:Mathf.Lerp(dar,q.xa+2.15f,(d-12)/63));}
}
}
