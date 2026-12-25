using UnityEngine;using static SK.Insa;
namespace SK{
/// <summary>Varış yerinin örgüleri: şerit ve avlu, iş yeri binası, haber levhası, dönen ok.</summary>
public static partial class Varis{
 /* ---------- görüntü: x yolun gerçek x'i, z varış noktasına göre ---------- */
 public const float BX=17.6f,BD=14,BB=24,KAT=3.5f;public const int KATN=6;// binanın yola uzaklığı, derinliği, yarı boyu
 static readonly Color32 ASF=R(0x46474b),BEYAZ=R(0xe9e9e4),BET=R(0xb3afa5),TASI=R(0xc4beb0),DUVAR=R(0xe2ddd1),KOYU=R(0x34393f),YESIL=R(0x0b5d45),SARI=R(0xf2c21a),CELIK=R(0xaab2b7),MAVI=R(0x0b4da2);
 static void Cizgi(Insa b,float x0,float x1,float z0,float z1,Color32 k)=>b.Yatay(x0,x1,z0,z1,.014f,k);
 public static float Sag0=>Harita.Sag(S);
 /// <summary>Şerit, avlu, kaldırım ve iş yeri binası.</summary>
 public static HamMesh Kur(){var b=new Insa();float g=Sag0;float G(float z)=>Harita.Sag(S+z)+.35f;float E(float z)=>Harita.Sag(S+z)+Mathf.Max(.35f,Genis(z));
  for(float z=BAS;z<SON;z+=2){float a=z,d=z+2;b.Dort(new(G(a),0,a),new(E(a),0,a),new(E(d),0,d),new(G(d),0,d),Vector3.up,ASF,ASFALT);
   // bordür ve arkasındaki yaya yolu; bina önünde geniş kaldırım
   Vector3 A=new(E(a),0,a),D=new(E(d),0,d),u=Vector3.up*.16f,k=Vector3.right*.28f,w=Vector3.right*(Mathf.Abs(z+1)<33?BX-AVLU+.4f:1.9f);bool sari=(Mathf.FloorToInt(z/2)&1)==0&&z<A1;
   b.Dort(A,D,D+u,A+u,Vector3.left,sari?SARI:BET,BETON);b.Dort(A+u,A+k+u,D+k+u,D+u,Vector3.up,sari?SARI:BET,BETON);b.Dort(A+k+u,A+w+u,D+w+u,D+k+u,Vector3.up,TASI,BETON);b.Dort(A+w+u,A+w-u*3,D+w-u*3,D+w+u,Vector3.right,BET,BETON);}
  // şerit çizgisi, oklar, taralı ada
  for(float z=BAS+26;z<A0;z+=2)b.Dort(new(E(z)-.32f,.014f,z),new(E(z)-.18f,.014f,z),new(E(z+2)-.18f,.014f,z+2),new(E(z+2)-.32f,.014f,z+2),Vector3.up,BEYAZ);
  void Ok(float x,float z,float yan){const float y=.015f;b.Dort(new(x-.1f,y,z),new(x+.1f,y,z),new(x+.1f+yan*.8f,y,z+3),new(x-.1f+yan*.8f,y,z+3),Vector3.up,BEYAZ);var f=new Vector3(yan*.4f,0,1).normalized;var q=new Vector3(f.z,0,-f.x);var o=new Vector3(x+yan*.8f,y,z+2.9f);b.Uc(o-q*.45f,o+q*.45f,o+f*1.7f,Vector3.up,BEYAZ);}
  Ok(g+1.9f,-72,0);Ok(g+1.9f,-54,1);Ok(g+2.6f,30,0);
  for(float z=-22;z<24;z+=2.4f)b.Dort(new(g+.5f,.014f,z),new(g+.5f,.014f,z+.5f),new(g+1.7f,.014f,z+1.5f),new(g+1.7f,.014f,z+1),Vector3.up,BEYAZ);Cizgi(b,g+.42f,g+.54f,-24,26,BEYAZ);Cizgi(b,g+1.66f,g+1.78f,-24,26,BEYAZ);
  // park cepleri: ortadaki boş ve sarı, yolcuya ayrılmış
  float p0=g+AVLU-2.75f,p1=g+AVLU-.08f;void Cep(float z,float boy,Color32 k){Cizgi(b,p0,p0+.14f,z-boy/2,z+boy/2,k);Cizgi(b,p0,p1,z-boy/2,z-boy/2+.14f,k);Cizgi(b,p0,p1,z+boy/2-.14f,z+boy/2,k);}Cep(0,7.6f,SARI);Cep(27.5f,6,BEYAZ);Cep(34,6,BEYAZ);
  Bina(b,g);Cevre_(b,g);return b.Bitir();}
 static void Bina(Insa b,float g){float x0=g+BX,x1=x0+BD,y0=.16f,h=KATN*KAT+.8f;const float at=5.2f;// at: ortadaki cam girişin yarı boyu
  void Duvar(Vector2 a,Vector2 d,Vector2 n,bool cam=false)=>b.Cephe(a,d,-1.4f,y0+h+.9f,y0,n,cam?R(0x5d7f8c):DUVAR,cam?CAMKULE:SIVA,2);Duvar(new(x0,-BB),new(x0,BB),new(-1,0),true);Duvar(new(x0,-BB),new(x1,-BB),new(0,-1),true);Duvar(new(x0,BB),new(x1,BB),new(0,1));Duvar(new(x1,-BB),new(x1,BB),new(1,0));
  b.Yatay(x0,x1,-BB,BB,y0+h,R(0x8d8780),BETON);// çatı ve korkuluk duvarının iç yüzü
  b.Kutu(x0+.15f,y0+h+.9f,0,.5f,.14f,BB*2+.3f,KOYU);b.Kutu((x0+x1)/2,y0+h+.9f,-BB+.15f,BD,.14f,.5f,KOYU);b.Kutu((x0+x1)/2,y0+h+.9f,BB-.15f,BD,.14f,.5f,KOYU);b.Kutu(x0+BD*.6f,y0+h,6,6,2.6f,8,R(0xc9c4b8),SIVA);for(int i=0;i<3;i++)b.Kutu(x0+BD*.55f,y0+h,-15+i*4,2.2f,1.3f,2.6f,R(0xc8ced2),SAC);
  Vector3 yo=Vector3.left,sy=Vector3.back;// yola bakan yüz: sağı -z
  // cam cephe önünde kat kuşakları ve düşey kanatlar
  void Yuz(Vector3 o,Vector3 sag,Vector3 dis,float boy,bool giris){int n=Mathf.RoundToInt(boy/3.7f);float bw=boy/n;   for(int f=1;f<=KATN;f++)b.Cikma(o+Vector3.up*(y0+f*KAT-.35f),sag,dis,boy,f==1?.6f:f==KATN?1.9f:1.15f,f==1?.42f:.22f,f==1?YESIL:DUVAR,SIVA);b.Cikma(o+Vector3.up*(y0-.1f),sag,dis,boy,.45f,.12f,KOYU);for(int k=0;k<=n;k++){float u=k*bw-boy/2;if(giris&&Mathf.Abs(u)<at-.2f)continue;b.Cikma(o+sag*Mathf.Clamp(u,-boy/2+.2f,boy/2-.2f)+Vector3.up*y0,sag,dis,.3f,h,.34f,k==0||k==n?R(0xcfc9bb):KOYU,0,false);}}
  Yuz(new(x0,0,0),sy,yo,BB*2,true);Yuz(new(x0+BD/2,0,-BB),Vector3.right,Vector3.back,BD,false);
  foreach(float z in new[]{-BB-.08f,BB+.08f})b.Kutu(x0-.08f,-1.4f,z,.72f,h+2.4f,.72f,DUVAR,SIVA);b.Kutu(x1+.05f,-1.4f,-BB-.08f,.6f,h+2.4f,.72f,DUVAR,SIVA);
  // cam giriş kulesi: öne çıkar, çatıyı aşar
  float c0=x0-1.4f,ust=y0+h+2.6f;b.Cephe(new(c0,-at),new(c0,at),y0+3.6f,ust,y0,new(-1,0),R(0x47707f),CAMKULE,2);b.Cephe(new(c0,-at),new(x0+3,-at),y0+3.6f,ust,y0,new(0,-1),R(0x3f6573),CAMKULE,2);b.Cephe(new(c0,at),new(x0+3,at),y0+3.6f,ust,y0,new(0,1),R(0x3f6573),CAMKULE,2);b.Cephe(new(x0+3,-at),new(x0+3,at),y0+h,ust,y0,new(1,0),DUVAR,SIVA,2);b.Yatay(c0,x0+3,-at,at,ust,KOYU,BETON);b.Dort(new(c0,y0+3.6f,-at),new(x0,y0+3.6f,-at),new(x0,y0+3.6f,at),new(c0,y0+3.6f,at),Vector3.down,BEYAZ,LAMBA);b.Kutu(c0,ust-.05f,0,.3f,.3f,at*2+.3f,KOYU);
  // döner kapı yerine geniş cam kapılar, basamak ve saçak
  for(int k=-1;k<2;k++){b.Dort(new(x0-.18f,y0+.05f,k*3.3f-1.5f),new(x0-.18f,y0+.05f,k*3.3f+1.5f),new(x0-.18f,y0+3.2f,k*3.3f+1.5f),new(x0-.18f,y0+3.2f,k*3.3f-1.5f),yo,R(0x4d6670),PARLAK);foreach(float q in new[]{-1.56f,0,1.56f})b.Kutu(x0-.2f,y0,k*3.3f+q,.12f,3.3f,.1f,KOYU);b.Kutu(x0-.2f,y0+3.2f,k*3.3f,.12f,.14f,3.2f,KOYU);foreach(float q in new[]{-.22f,.22f})b.Kutu(x0-.3f,y0+.9f,k*3.3f+q,.05f,.9f,.05f,CELIK,PARLAK);}for(int k=-1;k<2;k+=2)b.Cubuk(new(c0+.25f,y0,k*(at-.3f)),new(c0+.25f,y0+3.7f,k*(at-.3f)),.24f,.24f,10,CELIK,PARLAK);
  b.Kutu(x0-2.3f,y0+3.45f,0,3.6f,.3f,at*2+1.4f,YESIL,0,true);b.Dort(new(x0-3.9f,y0+3.44f,-at),new(x0-1.6f,y0+3.44f,-at),new(x0-1.6f,y0+3.44f,at),new(x0-3.9f,y0+3.44f,at),Vector3.down,R(0xfff0cc),ISIK);b.Havuz(x0-2.6f,0,7,8,.2f,new Color32(112,96,60,0));
  b.Yatay(x0-3.6f,x0-.1f,-1.6f,1.6f,y0+.015f,R(0x7a1f26));// kırmızı yolluk
  // tabela kuşağı (yazıyı oyun ekler): yola bakan ve gelene bakan
  b.Kutu(c0-.12f,y0+KAT*KATN-1.1f,0,.2f,1.9f,at*2-.6f,YESIL,0,true);b.Kutu(x0+BD/2,y0+KAT*KATN-1.35f,-BB-.42f,BD-1,2.3f,.16f,YESIL,0,true);}
 static void Cevre_(Insa b,float g){float kx=g+AVLU,x0=g+BX;const float y=.16f;
  // bayrak direkleri, saksılar, bank, aydınlatma
  for(int i=0;i<3;i++){float z=-9.5f-i*1.8f;b.Cubuk(new(kx+1.3f,y,z),new(kx+1.3f,8.6f,z),.06f,.035f,6,CELIK,PARLAK);var r=i==1?YESIL:R(0xc4142b);foreach(float s in new[]{-1f,1f})b.Dort(new(kx+1.3f,7.1f,z+.01f*s),new(kx-.75f,7.0f,z+.25f+.01f*s),new(kx-.75f,8.3f,z+.25f+.01f*s),new(kx+1.3f,8.45f,z+.01f*s),new(0,0,s),r);}
  foreach(float z in new[]{-6.6f,6.6f,12.5f,-16.5f,19f}){b.Kutu(x0-1.15f,y,z,1.1f,.62f,2.2f,R(0x8c8578),BETON);b.Tac(new(x0-1.15f,y+1.0f,z),.75f,1.1f,R(0x47703a),(int)(z*7)+300,7);}
  b.Kutu(x0-1.3f,y+.42f,15.8f,.5f,.07f,2,R(0x9a6a3c));foreach(float z in new[]{15.1f,16.5f})b.Kutu(x0-1.3f,y,z,.42f,.42f,.08f,KOYU);
  foreach(float z in new[]{-24f,4.8f,26f}){b.Cubuk(new(kx+.75f,y,z),new(kx+.75f,5.2f,z),.075f,.05f,6,KOYU);b.Kutu(kx+.2f,5.15f,z,1.5f,.12f,.3f,KOYU);b.Dort(new(kx-.5f,5.14f,z-.12f),new(kx+.4f,5.14f,z-.12f),new(kx+.4f,5.14f,z+.12f),new(kx-.5f,5.14f,z+.12f),Vector3.down,R(0xfff0cc),LAMBA);b.Havuz(kx-1.5f,z,6,8,.03f,new Color32(112,92,56,0));}
  for(float z=-3.6f;z<4;z+=1.8f)if(Mathf.Abs(z)>1.7f)b.Cubuk(new(kx+.62f,y,z),new(kx+.62f,.95f,z),.075f,.075f,7,KOYU);
  // girişteki totem: gelene bakan yüzüne yazı gelir
  b.Kutu(g+7.6f,-.3f,-49,3.7f,5.9f,.4f,YESIL);b.Kutu(g+7.6f,5.6f,-49,3.9f,.16f,.5f,CELIK,PARLAK);float oy=1.55f,oz=-49.23f;b.Dort(new(g+6.5f,oy-.14f,oz),new(g+8.1f,oy-.14f,oz),new(g+8.1f,oy+.14f,oz),new(g+6.5f,oy+.14f,oz),Vector3.back,BEYAZ,ISIK);b.Uc(new(g+8,oy-.46f,oz),new(g+8,oy+.46f,oz),new(g+8.9f,oy,oz),Vector3.back,BEYAZ,ISIK);}
 /// <summary>Yol kenarındaki haber levhası (yazısız). Taban noktası direklerin dibi.</summary>
 public static HamMesh Levha(){var b=new Insa();foreach(float x in new[]{-1.5f,1.5f})b.Cubuk(new(x,-1.5f,0),new(x,4.5f,0),.07f,.07f,6,CELIK);b.Kutu(0,2.4f,-.12f,4.7f,2.15f,.08f,BEYAZ,0,true);b.Dort(new(-2.27f,2.48f,-.17f),new(2.27f,2.48f,-.17f),new(2.27f,4.47f,-.17f),new(-2.27f,4.47f,-.17f),Vector3.back,MAVI,ISIK);return b.Bitir();}
 /// <summary>Park yerinin üstünde dönen sarı ok.</summary>
 public static HamMesh Isaret(){var b=new Insa();foreach(float s in new[]{-1f,1f}){var n=new Vector3(0,0,s);float z=.16f*s;b.Dort(new(-.42f,1.1f,z),new(.42f,1.1f,z),new(.42f,2.5f,z),new(-.42f,2.5f,z),n,SARI,ISIK);b.Uc(new(-1.05f,1.2f,z),new(1.05f,1.2f,z),new(0,0,z),n,SARI,ISIK);}
  void K(Vector2 p,Vector2 q,Vector3 n)=>b.Dort(new(p.x,p.y,-.16f),new(q.x,q.y,-.16f),new(q.x,q.y,.16f),new(p.x,p.y,.16f),n,R(0xc9950c),ISIK);K(new(0,0),new(-1.05f,1.2f),new(-1,-1,0));K(new(0,0),new(1.05f,1.2f),new(1,-1,0));K(new(-1.05f,1.2f),new(1.05f,1.2f),Vector3.up);K(new(-.42f,1.2f),new(-.42f,2.5f),Vector3.left);K(new(.42f,1.2f),new(.42f,2.5f),Vector3.right);K(new(-.42f,2.5f),new(.42f,2.5f),Vector3.up);return b.Bitir();}
}
}
