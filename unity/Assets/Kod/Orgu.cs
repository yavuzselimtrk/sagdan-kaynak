using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>
/// Yumuşak normalli, pahlı parça modelleyici. Araç eklentileri (jant, kanat, tampon) ve mağaza ürünleri bununla örülür.
/// mal: normal.w içindeki malzeme numarası. Araç eklentilerinde Dunya.shader, ürünlerde Urun.shader sözleşmesi geçerlidir.
/// </summary>
public class Orgu{
 readonly List<Vector3> P=new();readonly List<uint> N=new();readonly List<Color32> C=new();readonly List<int> O=new();
 public Matrix4x4 M=Matrix4x4.identity;public Color32 renk=new(200,200,200,0);public int mal;
 public Orgu Mal(Color32 c,int m=0){renk=c;mal=m;return this;}
 public Orgu Yer(Vector3 p,Quaternion q,float s=1){M=Matrix4x4.TRS(p,q,Vector3.one*s);return this;}
 public Orgu Yer(Vector3 p)=>Yer(p,Quaternion.identity);
 public static Color32 R(uint h,byte a=0)=>new((byte)(h>>16),(byte)(h>>8),(byte)h,a);
 int K(Vector3 p,Vector3 n){n=M.MultiplyVector(n).normalized;P.Add(M.MultiplyPoint3x4(p));N.Add((uint)(byte)(sbyte)Mathf.RoundToInt(n.x*127)|(uint)(byte)(sbyte)Mathf.RoundToInt(n.y*127)<<8|(uint)(byte)(sbyte)Mathf.RoundToInt(n.z*127)<<16|(uint)mal<<24);C.Add(renk);return P.Count-1;}
 static readonly Vector3[] tn=new Vector3[3];
 public void Uc(Vector3 a,Vector3 b,Vector3 c,Vector3 na,Vector3 nb,Vector3 nc){var f=Vector3.Cross(b-a,c-a);if(f.sqrMagnitude<1e-14f)return;bool t=Vector3.Dot(f,na+nb+nc)<0;if(M.determinant<0)t=!t;int i=K(a,na),j=K(b,nb),k=K(c,nc);O.Add(i);O.Add(t?k:j);O.Add(t?j:k);}
 public void Dort(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 na,Vector3 nb,Vector3 nc,Vector3 nd){Uc(a,b,c,na,nb,nc);Uc(a,c,d,na,nc,nd);}
 public void Dort(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n)=>Dort(a,b,c,d,n,n,n,n);
 /// <summary>Y ekseni çevresinde döndürülmüş profil: (yarıçap, yükseklik). 38 dereceden keskin köşeler keskin kalır.</summary>
 public void Torna(int n,params Vector2[] pr)=>Torna(n,0,Mathf.PI*2,pr);
 public void Torna(int n,float a0,float a1,params Vector2[] pr){int s=pr.Length-1;var sn=new Vector2[s];for(int i=0;i<s;i++){var e=pr[i+1]-pr[i];sn[i]=new Vector2(e.y,-e.x).normalized;}
  for(int i=0;i<s;i++){Vector2 u=sn[i],v=sn[i];if(i>0&&Vector2.Dot(sn[i-1],sn[i])>.78f)u=(sn[i-1]+sn[i]).normalized;if(i<s-1&&Vector2.Dot(sn[i+1],sn[i])>.78f)v=(sn[i+1]+sn[i]).normalized;
   for(int k=0;k<n;k++){float p=Mathf.Lerp(a0,a1,(float)k/n),q=Mathf.Lerp(a0,a1,(k+1f)/n);Vector3 V(Vector2 w,float a)=>new(w.x*Mathf.Cos(a),w.y,w.x*Mathf.Sin(a));Dort(V(pr[i],p),V(pr[i],q),V(pr[i+1],q),V(pr[i+1],p),V(u,p),V(u,q),V(v,q),V(v,p));}}}
 /// <summary>Kenarları pahlı kutu; o merkezdir.</summary>
 public void Kutu(Vector3 o,Vector3 b,float pah=.01f){var h=b/2;pah=Mathf.Min(pah,Mathf.Min(h.x,Mathf.Min(h.y,h.z))*.95f);var i=h-Vector3.one*pah;
  for(int e=0;e<3;e++)for(int s=-1;s<2;s+=2){int u=(e+1)%3,v=(e+2)%3;Vector3 n=Vector3.zero;n[e]=s;Vector3 V(int a,int c){Vector3 p=o;p[e]+=s*h[e];p[u]+=a*i[u];p[v]+=c*i[v];return p;}Dort(V(-1,-1),V(1,-1),V(1,1),V(-1,1),n);
   // e yüzü ile u yüzü arasındaki pah
   for(int t=-1;t<2;t+=2){Vector3 m=Vector3.zero;m[u]=t;Vector3 A(int c){Vector3 p=o;p[e]+=s*h[e];p[u]+=t*i[u];p[v]+=c*i[v];return p;}Vector3 B(int c){Vector3 p=o;p[e]+=s*i[e];p[u]+=t*h[u];p[v]+=c*i[v];return p;}Dort(A(-1),A(1),B(1),B(-1),n,n,m,m);}}
  for(int k=0;k<8;k++){var s=new Vector3((k&1)*2-1,(k>>1&1)*2-1,(k>>2&1)*2-1);Vector3 V(int e){var p=i;p[e]=h[e];return o+Vector3.Scale(p,s);}Uc(V(0),V(1),V(2),new Vector3(s.x,0,0),new Vector3(0,s.y,0),new Vector3(0,0,s.z));}}
 /// <summary>Yol boyunca yuvarlak boru.</summary>
 public void Boru(float r,int n,params Vector3[] y)=>Boru(_=>r,n,y);
 public void Boru(System.Func<float,float> r,int n,params Vector3[] y){int s=y.Length;var f=new Vector3[s];for(int i=0;i<s;i++)f[i]=((i<s-1?y[i+1]-y[i]:Vector3.zero).normalized+(i>0?y[i]-y[i-1]:Vector3.zero).normalized).normalized;var u=Mathf.Abs(f[0].y)>.9f?Vector3.right:Vector3.up;u=Vector3.Cross(f[0],Vector3.Cross(u,f[0])).normalized;var us=new Vector3[s];var vs=new Vector3[s];for(int i=0;i<s;i++){u=(u-f[i]*Vector3.Dot(u,f[i])).normalized;us[i]=u;vs[i]=Vector3.Cross(f[i],u);}
  Vector3 E(int i,int k){float a=k*Mathf.PI*2/n;return us[i]*Mathf.Cos(a)+vs[i]*Mathf.Sin(a);}for(int i=0;i<s-1;i++){float r0=r(i/(s-1f)),r1=r((i+1)/(s-1f));for(int k=0;k<n;k++){Vector3 a=E(i,k),b=E(i,k+1),c=E(i+1,k+1),d=E(i+1,k);Dort(y[i]+a*r0,y[i]+b*r0,y[i+1]+c*r1,y[i+1]+d*r1,a,b,c,d);}}
  for(int k=0;k<n;k++){float r0=r(0),r1=r(1);Uc(y[0],y[0]+E(0,k)*r0,y[0]+E(0,k+1)*r0,-f[0],-f[0],-f[0]);int z=s-1;Uc(y[z],y[z]+E(z,k)*r1,y[z]+E(z,k+1)*r1,f[z],f[z],f[z]);}}
 /// <summary>Merkezden görülebilen çokgeni (xy düzlemi) z boyunca kalınlaştırır; kenarı pahlıdır.</summary>
 public void Levha(Vector2[] p,float z0,float z1,float pah=.004f){var o=Vector2.zero;foreach(var q in p)o+=q;o/=p.Length;int n=p.Length;Vector3 V(Vector2 q,float z)=>new(q.x,q.y,z);Vector2 I(Vector2 q){var d=o-q;float m=d.magnitude;return m<1e-5f?q:q+d/m*Mathf.Min(pah,m);}
  for(int i=0;i<n;i++){Vector2 a=p[i],b=p[(i+1)%n],e=b-a;Vector3 d=new Vector3(e.y,-e.x,0).normalized;if(Vector2.Dot(d,(a+b)/2-o)<0)d=-d;Vector2 a1=I(a),b1=I(b);
   Uc(V(o,z1),V(a1,z1),V(b1,z1),Vector3.forward,Vector3.forward,Vector3.forward);Uc(V(o,z0),V(a1,z0),V(b1,z0),Vector3.back,Vector3.back,Vector3.back);Dort(V(a,z0+pah),V(b,z0+pah),V(b,z1-pah),V(a,z1-pah),d);Dort(V(a,z1-pah),V(b,z1-pah),V(b1,z1),V(a1,z1),d,d,Vector3.forward,Vector3.forward);Dort(V(a,z0+pah),V(b,z0+pah),V(b1,z0),V(a1,z0),d,d,Vector3.back,Vector3.back);}}
 public static Vector2[] Yildiz(int dis,float r0,float r1,float oran=.5f){var l=new Vector2[dis*4];for(int i=0;i<dis;i++)for(int k=0;k<4;k++){float a=(i+(k<2?k*oran:oran+.06f+(k-2)*(1-oran-.12f)))*Mathf.PI*2/dis;float r=k<2?r1:r0;l[i*4+k]=new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r);}return l;}
 public static Vector2[] Daire(int n,float r,float e=1){var l=new Vector2[n];for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;l[i]=new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r*e);}return l;}
 public void Kure(Vector3 o,float r,int n=16){var m=M;M=m*Matrix4x4.Translate(o);var p=new Vector2[n/2+1];for(int i=0;i<p.Length;i++){float a=-Mathf.PI/2+Mathf.PI*i/(p.Length-1);p[i]=new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r);}Torna(n,p);M=m;}
 public int Adet=>P.Count;
 public HamMesh Bitir()=>new(){p=P.ToArray(),n=N.ToArray(),c=C.ToArray(),op=O.ToArray(),tr=new int[0]};
}
}
