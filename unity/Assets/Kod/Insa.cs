using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>Köşe köşe geometri kurucu. Yüz yönü verilen dış doğrultuya göre düzeltilir. İş parçacığında çalışabilir.</summary>
public class Insa{
 // malzeme türleri (gölgelendiricideki k ile aynı)
 public const int DUZ=0,PARLAK=1,LAMBA=2,ISIK=3,ASFALT=5,SU=6,GOLGE=8,APT=9,CAMKULE=10,SAC=11,CIM=12,BETON=13,YAPRAK=14,TAS=15,KIREMIT=17,SIVA=18,PENCERE=19,DUKKAN=20,YAZIK=3;
 readonly List<Vector3> P=new(4096);readonly List<uint> N=new(4096);readonly List<Color32> C=new(4096);readonly List<int> O=new(8192),T=new(256),Y=new(1024),O2=new(4096),Y2=new(1024);bool ince;int kartS;
 public int Adet=>P.Count;
 public static Color32 R(uint h)=>new((byte)(h>>16),(byte)(h>>8),(byte)h,0);
 public static Color32 Ton(Color32 c,float k)=>new(B(c.r*k),B(c.g*k),B(c.b*k),c.a);static byte B(float v)=>(byte)(v<0?0:v>255?255:v);
 public static Color32 Kar(Color32 a,Color32 b,float t)=>new(B(a.r+(b.r-a.r)*t),B(a.g+(b.g-a.g)*t),B(a.b+(b.b-a.b)*t),a.a);
 static uint Pk(Vector3 v,int m)=>(uint)(byte)(sbyte)Mathf.RoundToInt(v.x*127)|(uint)(byte)(sbyte)Mathf.RoundToInt(v.y*127)<<8|(uint)(byte)(sbyte)Mathf.RoundToInt(v.z*127)<<16|(uint)m<<24;
 /// <summary>Bitki kurarken kökün yüksekliği; YAPRAK türündeki köşelere kökten yükseklik yazılır (rüzgâr için). NaN = sallanmaz.</summary>
 public float Zemin=float.NaN;int Yuk(float y)=>float.IsNaN(Zemin)?0:Mathf.Clamp(Mathf.RoundToInt((y-Zemin)*8),0,127);
 int K(Vector3 p,uint n,Color32 c){if(n>>24==YAPRAK)c.a=(byte)Yuk(p.y);P.Add(p);N.Add(n);C.Add(c);return P.Count-1;}
 /// <summary>Dörtgen; dis ile aynı tarafa bakacak şekilde çevrilir.</summary>
 public void Dort(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 dis,Color32 r,int m=0,bool say=false){var n=Vector3.Cross(b-a,c-a);if(n.sqrMagnitude<1e-9f)n=Vector3.Cross(c-a,d-a);if(n.sqrMagnitude<1e-12f)return;n=n.normalized;bool t=Vector3.Dot(n,dis)<0;if(t)n=-n;uint q=Pk(n,m);int i=K(a,q,r);K(b,q,r);K(c,q,r);K(d,q,r);var L=say?T:ince?O2:O;if(t){L.Add(i);L.Add(i+2);L.Add(i+1);L.Add(i);L.Add(i+3);L.Add(i+2);}else{L.Add(i);L.Add(i+1);L.Add(i+2);L.Add(i);L.Add(i+2);L.Add(i+3);}}
 public void Uc(Vector3 a,Vector3 b,Vector3 c,Vector3 dis,Color32 r,int m=0){var n=Vector3.Cross(b-a,c-a);if(n.sqrMagnitude<1e-12f)return;n=n.normalized;bool t=Vector3.Dot(n,dis)<0;if(t)n=-n;uint q=Pk(n,m);int i=K(a,q,r);K(b,q,r);K(c,q,r);O.Add(i);O.Add(t?i+2:i+1);O.Add(t?i+1:i+2);}
 /// <summary>Köşe başına yükseklik taşıyan cephe: alfa = yükseklik / birim.</summary>
 public void Cephe(Vector2 a,Vector2 b,float y0,float y1,float zemin,Vector2 dis,Color32 r,int m,float birim){var n=new Vector3(dis.x,0,dis.y).normalized;uint q=Pk(n,m);byte A(float y)=>(byte)Mathf.Clamp(Mathf.RoundToInt((y-zemin)*birim),0,127);
  Color32 d=r,u=r;d.a=A(y0);u.a=A(y1);int i=K(new Vector3(a.x,y0,a.y),q,d);K(new Vector3(b.x,y0,b.y),q,d);K(new Vector3(b.x,y1,b.y),q,u);K(new Vector3(a.x,y1,a.y),q,u);bool t=Vector3.Dot(Vector3.Cross(P[i+1]-P[i],P[i+2]-P[i]),n)<0;if(t){O.Add(i);O.Add(i+2);O.Add(i+1);O.Add(i);O.Add(i+3);O.Add(i+2);}else{O.Add(i);O.Add(i+1);O.Add(i+2);O.Add(i);O.Add(i+2);O.Add(i+3);}}
 public void Yatay(float x0,float x1,float z0,float z1,float y,Color32 r,int m=0)=>Dort(new(x0,y,z0),new(x1,y,z0),new(x1,y,z1),new(x0,y,z1),Vector3.up,r,m);
 /// <summary>Kutu: merkez x,z ve taban y. alt=false ise alt yüz çizilmez.</summary>
 public void Kutu(float x,float y,float z,float w,float h,float d,Color32 r,int m=0,bool alt=false){float a=x-w/2,b=x+w/2,c=z-d/2,e=z+d/2,t=y+h;
  Dort(new(a,t,c),new(b,t,c),new(b,t,e),new(a,t,e),Vector3.up,r,m);Dort(new(a,y,c),new(b,y,c),new(b,t,c),new(a,t,c),Vector3.back,r,m);Dort(new(a,y,e),new(b,y,e),new(b,t,e),new(a,t,e),Vector3.forward,r,m);
  Dort(new(a,y,c),new(a,y,e),new(a,t,e),new(a,t,c),Vector3.left,r,m);Dort(new(b,y,c),new(b,y,e),new(b,t,e),new(b,t,c),Vector3.right,r,m);if(alt)Dort(new(a,y,c),new(b,y,c),new(b,y,e),new(a,y,e),Vector3.down,r,m);}
 /// <summary>İki nokta arasında kare ya da çokgen kesitli çubuk.</summary>
 public void Cubuk(Vector3 a,Vector3 b,float r0,float r1,int n,Color32 c,int m=0){var f=(b-a).normalized;var u=Mathf.Abs(f.y)>.95f?Vector3.right:Vector3.up;var s=Vector3.Cross(u,f).normalized;u=Vector3.Cross(f,s);
  ince=m==YAPRAK&&r0<.135f;Vector3 E(int i){float q=(i+.5f)*Mathf.PI*2/n;return s*Mathf.Cos(q)+u*Mathf.Sin(q);}for(int i=0;i<n;i++){var p=E(i);var q=E(i+1);Dort(a+p*r0,a+q*r0,b+q*r1,b+p*r1,p+q,c,m);}ince=false;}
 /// <summary>Çevresinde döndürülmüş profil (kubbe, minare, varil).</summary>
 public void Tornado(float x,float y,float z,Vector2[] pr,int n,Color32 c,int m=0){for(int k=0;k+1<pr.Length;k++)for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;Vector3 V(float q,Vector2 p)=>new(x+Mathf.Cos(q)*p.x,y+p.y,z+Mathf.Sin(q)*p.x);var d=new Vector3(Mathf.Cos((a+b)/2),0,Mathf.Sin((a+b)/2));var e=pr[k+1]-pr[k];d=d*e.y+Vector3.down*-1*(-e.x);if(d.sqrMagnitude<1e-9f)d=Vector3.up;
   var A=V(a,pr[k]);var B_=V(b,pr[k]);var C_=V(b,pr[k+1]);var D_=V(a,pr[k+1]);if(pr[k+1].x<.01f)Uc(A,B_,D_,d,c,m);else if(pr[k].x<.01f)Uc(A,C_,D_,d,c,m);else Dort(A,B_,C_,D_,d,c,m);}}
 /// <summary>Yaprak kartı: s ve u yarım kenarlar, kare 0 geniş yaprak, 1 iğne, 2 ot, 3 çalı. Normaller mer noktasından dışarı.</summary>
 public void Kart(Vector3 o,Vector3 s,Vector3 u,int kare,Color32 c,Vector3 mer){int i=P.Count;for(int k=0;k<4;k++){var p=o+s*(k==1||k==2?1:-1)+u*(k>=2?1:-1);c.a=(byte)(kare*4+k);var n=p-mer;n=n.sqrMagnitude<1e-4f?Vector3.up:n.normalized;P.Add(p);N.Add(Pk((n+Vector3.up*.35f).normalized,Yuk(p.y)));C.Add(c);}var L=kare==2||(kartS++&1)>0?Y2:Y;L.Add(i);L.Add(i+2);L.Add(i+1);L.Add(i);L.Add(i+3);L.Add(i+2);}
 /// <summary>Duvar üstünde pencere ya da dükkân: renk = (u,v,rastgele), alfa = boy türü.</summary>
 public void Pencere(Vector3 o,Vector3 sag,Vector3 dis,float w,float h,int tur,float rs,int m=PENCERE){uint q=Pk(dis,m);byte r=(byte)(rs*255),t=(byte)tur;var s=sag*(w/2);var u=Vector3.up*h;int i=K(o-s,q,new Color32(0,0,r,t));K(o+s,q,new Color32(255,0,r,t));K(o+s+u,q,new Color32(255,255,r,t));K(o-s+u,q,new Color32(0,255,r,t));O.Add(i);O.Add(i+2);O.Add(i+1);O.Add(i);O.Add(i+3);O.Add(i+2);}
 /// <summary>Duvara dayalı yönlü kutu: o alt orta nokta (duvarda), d dışa taşma. Arka yüz çizilmez.</summary>
 public void Cikma(Vector3 o,Vector3 sag,Vector3 dis,float w,float h,float d,Color32 r,int m=0,bool alt=true){var s=sag*(w/2);var u=Vector3.up*h;var f=dis*d;Vector3 a=o-s,b=o+s;Dort(a+f,b+f,b+f+u,a+f+u,dis,r,m);Dort(a+u,b+u,b+f+u,a+f+u,Vector3.up,r,m);if(alt)Dort(a,b,b+f,a+f,Vector3.down,Ton(r,.8f),m);Dort(a,a+f,a+f+u,a+u,-sag,r,m);Dort(b,b+f,b+f+u,b+u,sag,r,m);}
 /// <summary>Kenarı yumuşak ağaç tacı: normaller merkezden dışarı, gövde altı koyu.</summary>
 public void Tac(Vector3 o,float r,float h,Color32 c,int tohum,int n=6,bool sivri=false){int[] hal=new int[(sivri?2:3)*n];int kat=sivri?2:3;
  for(int k=0;k<kat;k++){float v=sivri?k*.45f:(k+.55f)/kat,q=sivri?(k==0?1f:.62f):Mathf.Sin(v*Mathf.PI*.94f+.12f);for(int i=0;i<n;i++){float a=(i+(k&1)*.5f)*Mathf.PI*2/n,e=.7f+.5f*H(tohum+k*31+i*7);var d=new Vector3(Mathf.Cos(a)*q*r*e,(sivri?v:v-.5f)*h,Mathf.Sin(a)*q*r*e);var nn=new Vector3(d.x/r,sivri?.45f:(v-.42f)*1.7f,d.z/r).normalized;hal[k*n+i]=K(o+d,Pk(nn,YAPRAK),Ton(c,(sivri?.72f+.3f*k:.58f+.29f*k)*(.82f+.36f*H(tohum+i*13+k))));}}
  int t=K(o+Vector3.up*(sivri?h:h*.52f),Pk(Vector3.up,YAPRAK),Ton(c,1.18f));void U(int a,int b,int d){var m_=(P[a]+P[b]+P[d])/3-o;if(Vector3.Dot(Vector3.Cross(P[b]-P[a],P[d]-P[a]),m_)<0)(b,d)=(d,b);O.Add(a);O.Add(b);O.Add(d);}
  for(int i=0;i<n;i++){int j=(i+1)%n;for(int k=0;k+1<kat;k++){U(hal[k*n+i],hal[k*n+j],hal[(k+1)*n+i]);U(hal[k*n+j],hal[(k+1)*n+j],hal[(k+1)*n+i]);}U(hal[(kat-1)*n+i],hal[(kat-1)*n+j],t);}}
 public static float H(int i){uint x=(uint)i*2654435761u;x^=x>>15;x*=2246822519u;x^=x>>13;x*=3266489917u;x^=x>>16;return(x&0xffffff)/16777216f;}
 /// <summary>Yere yumuşak temas gölgesi.</summary>
 public void Golge(float x0,float x1,float z0,float z1,float y,byte k)=>Dort(new(x0,y,z0),new(x1,y,z0),new(x1,y,z1),new(x0,y,z1),Vector3.up,new Color32(k,k,k,0),GOLGE,true);
 /// <summary>Gece yere düşen lamba ışığı.</summary>
 public void Havuz(float x,float z,float rx,float rz,float y,Color32 c){int o=K(new(x,y,z),Pk(Vector3.up,4),c);var s=new Color32(0,0,0,0);const int n=10;for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;K(new(x+Mathf.Cos(a)*rx,y,z+Mathf.Sin(a)*rz),Pk(Vector3.up,4),s);}for(int i=0;i<n;i++){T.Add(o);T.Add(o+1+(i+1)%n);T.Add(o+1+i);}}
 /// <summary>Ufak yüzler, ince dallar, ot ve yaprağın yarısı dizinin sonuna yazılır; uzak parçada yalnız baş kısmı (opN, ypN) çizilir.</summary>
 public HamMesh Bitir(){var o=new int[O.Count+O2.Count];int a=0,z=O.Count;for(int i=0;i<O.Count;i+=3){Vector3 p=P[O[i]],q=P[O[i+1]],r=P[O[i+2]];bool k=(p-q).sqrMagnitude<.81f&&(q-r).sqrMagnitude<.81f&&(p-r).sqrMagnitude<.81f;if(k)z-=3;int h=k?z:a;o[h]=O[i];o[h+1]=O[i+1];o[h+2]=O[i+2];if(!k)a+=3;}O2.CopyTo(o,O.Count);int yn=Y.Count;Y.AddRange(Y2);
  return new(){p=P.ToArray(),n=N.ToArray(),c=C.ToArray(),op=o,tr=T.ToArray(),yp=Y.Count>0?Y.ToArray():null,opN=a,ypN=yn};}
}
}
