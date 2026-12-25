using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>
/// "Mesaiye yetiş" modunun varış yeri: yolun sağında yavaşlama şeridi, ön avlu ve iş yeri binası.
/// Aynı anda tek varış açıktır. Yol parçaları arka planda kurulurken de okunur; bu yüzden yer tek bir tam sayıda (parça numarası) tutulur.
/// d: varış noktasına göre yol boyunca uzaklık (eksi: henüz varılmadı).
/// </summary>
public static partial class Varis{
 public const float BAS=-100,SON=60,SERIT=3.9f,AVLU=12.5f,A0=-46,A1=-28,A2=40;// giriş ağzı, çıkış sonu, şerit ve avlu genişliği, avlunun açıldığı ve kapandığı yer
 static volatile int c_=-1;public static bool Var=>c_>=0;public static int C{get=>c_;set=>c_=value;}public static double S=>c_*40.0;
 public static float D(double s)=>(float)Harita.Uzak(s,S);
 /// <summary>Bu noktada yolun sağına eklenen asfaltın genişliği.</summary>
 public static float Genis(float d){static float Y(float a,float b,float d)=>Mathf.Lerp(0,1,(d-a)/(b-a));static float Yu(float t)=>t*t*(3-2*t);
  if(d<=BAS||d>=SON)return 0;if(d<A0)return SERIT*Yu(Y(BAS,BAS+26,d));if(d<A1)return SERIT+(AVLU-SERIT)*Yu(Y(A0,A1,d));if(d<=A2)return AVLU;return AVLU*(1-Yu(Y(A2,SON,d)));}
 public static float Ek(double s)=>c_<0?0:Genis(D(s));
 /// <summary>Örnekten (10 m) sonraki dilim açıklığın içinde mi? Korkuluk ve kenar taşı çizilmez.</summary>
 public static bool Acik(int i){if(c_<0)return false;float d=D(i*10.0);return d>BAS-1&&d<SON-1;}
 /// <summary>Avlunun kapladığı yer: ağaç, lamba, levha ve ot konmaz.</summary>
 public static bool Alan(double s,float x,float m=0){if(c_<0||x<0)return false;float d=D(s);if(d<BAS-6||d>SON+6)return false;float g=x-Harita.Sag(s);return g<Genis(d)+2.2f+m||d>-34-m&&d<34+m&&g<34+m;}
 /// <summary>Avlunun altındaki arazi düzlenir.</summary>
 public static float Duz(int i,float x,float h){if(c_<0)return h;float d=D(i*10.0);return d<BAS-1||d>SON+1?h:Mathf.Lerp(h,-.25f,(65-x)/27);}
 /// <summary>Avlunun ve iş yerinin üstüne düşen harita binaları kurulmaz. v: parça içi konumlar (x yanal, y ileri).</summary>
 public static bool Kaplar(double s0,Vector2[] v){if(c_<0)return false;float f=D(s0);if(f>SON+120||f<BAS-160)return false;float x0=1e9f,x1=-1e9f,z0=1e9f,z1=-1e9f;foreach(var q in v){x0=Mathf.Min(x0,q.x);x1=Mathf.Max(x1,q.x);z0=Mathf.Min(z0,q.y+f);z1=Mathf.Max(z1,q.y+f);}return x1>8&&(x0<19&&z1>BAS-8&&z0<SON+8||x0<46&&z1>-38&&z0<40);}
 /// <summary>Parça başı düz, yan yolsuz ve kavşaksız bir kenara denk geliyor mu?</summary>
 public static bool Uygun(int c){c=((c%Harita.Tot)+Harita.Tot)%Harita.Tot;double s=c*40.0;int i0=c*4;
  for(int j=-13;j<=7;j++){int i=i0+j;if(Harita.TurI(i)!=0||(Harita.Bayrak(i)&2)!=0||Mathf.Abs(Harita.Egri(s+j*10))>.0035f)return false;for(int k=5;k<8;k++)if(Harita.Su(i,k)||Mathf.Abs(Harita.Arazi(i,k))>(k==7?10:6))return false;}
  for(int j=-12;j<=7;j+=2)if(!Harita.Omuz(s+j*10))return false;
  foreach(var n in Harita.Noktalar)if(n.k is 1 or 3){float d=(float)Harita.Uzak(n.s,s);if(d>-125&&d<75)return false;}
  bool Ic(float x,float d,float m)=>d>-108-m&&d<70+m&&x>8&&(x<17+m||d>-38-m&&d<38+m&&x<44+m);
  foreach(var q in Baglanti.K){float f=(float)Harita.Uzak(q.s,s);if(f>520||f<-520)continue;foreach(var p in q.p)if(Ic(p.x,f+p.z,6))return false;}
  var bn=new List<Bina>();var yy=new List<YanYol>();
  for(int e=-5;e<=3;e++){int k=((c+e)%Harita.Tot+Harita.Tot)%Harita.Tot;bn.Clear();yy.Clear();Harita.CevreOku(k,bn,yy);float o=e*40;
   foreach(var y in yy)for(int q=0;q+1<y.p.Length;q++){int n=Mathf.Max(1,(int)((y.p[q+1]-y.p[q]).magnitude/5)+1);for(int t=0;t<=n;t++){var p=Vector3.Lerp(y.p[q],y.p[q+1],(float)t/n);if(Ic(p.x,p.z+o,y.w/2+3))return false;}}
   var hl=Baglanti.HatC(k);if(hl!=null)foreach(int h in hl){var H=Baglanti.H[h];float f=(float)Harita.Uzak(H.s,s);foreach(var p in H.p)if(Ic(p.x,f+p.z,H.w/2+4))return false;}}
  return true;}
}
}
