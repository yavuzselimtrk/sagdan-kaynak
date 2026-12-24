using System.Collections.Generic;using System.IO;using System.Text;using UnityEngine;using UnityEngine.Rendering;
namespace SK{
/// <summary>Köşe verisi: konum, normal (w = malzeme türü), renk (a = 255 ise boyanabilir).</summary>
public class HamMesh{
 public Vector3[] p;public uint[] n;public Color32[] c;public int[] op,tr,yp;public int opN,ypN;/// <summary>Teker köşelerinde (yarıçap, dingil z); yoksa null.</summary>
 public Vector2[] u;
 static uint[] U(BinaryReader r,int n){var b=r.ReadBytes(n*4);var u=new uint[n];System.Buffer.BlockCopy(b,0,u,0,b.Length);return u;}
 static int[] I(BinaryReader r,int n,bool genis){var o=new int[n];if(genis){var b=r.ReadBytes(n*4);System.Buffer.BlockCopy(b,0,o,0,b.Length);}else{var b=r.ReadBytes(n*2);for(int i=0;i<n;i++)o[i]=b[i*2]|b[i*2+1]<<8;}return o;}
 public static HamMesh Oku(BinaryReader r){int n=r.ReadInt32();var h=new HamMesh{p=new Vector3[n],c=new Color32[n]};var f=new float[n*3];System.Buffer.BlockCopy(r.ReadBytes(n*12),0,f,0,n*12);for(int i=0;i<n;i++)h.p[i]=new Vector3(f[i*3],f[i*3+1],f[i*3+2]);h.n=U(r,n);var c=r.ReadBytes(n*4);for(int i=0;i<n;i++)h.c[i]=new Color32(c[i*4],c[i*4+1],c[i*4+2],c[i*4+3]);int a=r.ReadInt32(),b=r.ReadInt32();h.op=I(r,a,n>65535);h.tr=I(r,b,n>65535);return h;}
 public HamMesh Kopya()=>new(){p=(Vector3[])p.Clone(),n=(uint[])n.Clone(),c=(Color32[])c.Clone(),op=op,tr=tr,u=u};
 public static HamMesh Birles(IList<HamMesh> l,bool[] var=null){int n=0,a=0,b=0;for(int i=0;i<l.Count;i++){if(var!=null&&!var[i])continue;n+=l[i].p.Length;a+=l[i].op.Length;b+=l[i].tr.Length;}
  var h=new HamMesh{p=new Vector3[n],n=new uint[n],c=new Color32[n],op=new int[a],tr=new int[b],u=new Vector2[n]};n=a=b=0;for(int i=0;i<l.Count;i++){if(var!=null&&!var[i])continue;var x=l[i];x.p.CopyTo(h.p,n);x.n.CopyTo(h.n,n);x.c.CopyTo(h.c,n);x.u?.CopyTo(h.u,n);for(int k=0;k<x.op.Length;k++)h.op[a+k]=x.op[k]+n;for(int k=0;k<x.tr.Length;k++)h.tr[b+k]=x.tr[k]+n;n+=x.p.Length;a+=x.op.Length;b+=x.tr.Length;}return h;}
 public static readonly VertexAttributeDescriptor[] VD={new(VertexAttribute.Position,VertexAttributeFormat.Float32,3,0),new(VertexAttribute.Normal,VertexAttributeFormat.SNorm8,4,1),new(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4,2)};
 static readonly VertexAttributeDescriptor[] VT={VD[0],VD[1],VD[2],new(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2,3)};
 public HamMesh Dingil(){if(p.Length==0)return this;Vector3 a=p[0],b=p[0];foreach(var q in p){a=Vector3.Min(a,q);b=Vector3.Max(b,q);}var d=new Vector2((a.y+b.y)/2,(a.z+b.z)/2);u=new Vector2[p.Length];System.Array.Fill(u,d);return this;}
 public const MeshUpdateFlags YOK=MeshUpdateFlags.DontValidateIndices|MeshUpdateFlags.DontRecalculateBounds;
 public Mesh Kur(Mesh m=null,bool sabit=false,bool sinir=true){m??=new Mesh();int v=p.Length;m.Clear();m.SetVertexBufferParams(v,u!=null?VT:VD);if(v>0){m.SetVertexBufferData(p,0,0,v,0,YOK);m.SetVertexBufferData(n,0,0,v,1,YOK);m.SetVertexBufferData(c,0,0,v,2,YOK);if(u!=null)m.SetVertexBufferData(u,0,0,v,3,YOK);}
  m.indexFormat=v>65535?IndexFormat.UInt32:IndexFormat.UInt16;m.subMeshCount=yp!=null?3:2;if(yp!=null)m.SetIndices(yp,MeshTopology.Triangles,2,false);m.SetIndices(op,MeshTopology.Triangles,0,false);m.SetIndices(tr,MeshTopology.Triangles,1,false);
  if(v>0&&sinir){Vector3 a=p[0],b=p[0];foreach(var q in p){a=Vector3.Min(a,q);b=Vector3.Max(b,q);}var bo=new Bounds();bo.SetMinMax(a,b);m.bounds=bo;}
  if(sabit)m.UploadMeshData(true);return m;}
 public HamMesh Ortala(out Vector3 o,out float h){if(p.Length==0){o=Vector3.zero;h=.1f;return this;}Vector3 a=p[0],b=p[0];foreach(var q in p){a=Vector3.Min(a,q);b=Vector3.Max(b,q);}o=(a+b)/2;var s=b-a;h=Mathf.Min(s.x,Mathf.Min(s.y,s.z))/2+.02f;var y=Kopya();y.u=null;for(int i=0;i<y.p.Length;i++)y.p[i]-=o;return y;}
 static uint Paket(Vector3 v,uint eski)=>(uint)(byte)(sbyte)Mathf.RoundToInt(v.x*127)|(uint)(byte)(sbyte)Mathf.RoundToInt(v.y*127)<<8|(uint)(byte)(sbyte)Mathf.RoundToInt(v.z*127)<<16|eski&0xff000000u;
 static float H3(float x,float y,float z){float s=Mathf.Sin(x*127.1f+y*311.7f+z*74.7f)*4375.85f;return(s-Mathf.Floor(s))*2-1;}
 /// <summary>Darbe noktasının çevresini içeri göçertir.</summary>
 public bool Ez(Vector3 pt,Vector3 dir,float rad,float amt){HashSet<int> et=null;for(int i=0;i<p.Length;i++){var q=p[i];if(q.y<.05f)continue;var e=q-pt;e.y*=.8f;float d=e.magnitude;if(d>=rad)continue;(et??=new()).Add(i);float f=Mathf.Pow(1-d/rad,1.4f)*amt;float kx=Mathf.Round(q.x*50),ky=Mathf.Round(q.y*50),kz=Mathf.Round(q.z*50);
   p[i]=q+new Vector3(dir.x*f+H3(kx,ky,kz)*f*.3f,dir.y*f+H3(ky,kz,kx)*f*.26f,dir.z*f+H3(kz,kx,ky)*f*.3f);float k=1-Mathf.Min(.5f,f*1.1f)*(.6f+.4f*H3(kz,ky,kx));var r=c[i];c[i]=new Color32((byte)(r.r*k),(byte)(r.g*k),(byte)(r.b*k),r.a);}
  if(et==null)return false;var top=new Dictionary<int,Vector3>();for(int i=0;i<op.Length;i+=3){int a=op[i],b=op[i+1],d=op[i+2];if(!et.Contains(a)&&!et.Contains(b)&&!et.Contains(d))continue;var fn=Vector3.Cross(p[b]-p[a],p[d]-p[a]);foreach(int x in new[]{a,b,d})if(et.Contains(x))top[x]=top.TryGetValue(x,out var o)?o+fn:fn;}
  foreach(var kv in top)if(kv.Value.sqrMagnitude>1e-12f)n[kv.Key]=Paket(kv.Value.normalized,n[kv.Key]);return true;}
}
public class AracModel{
 public string ad;public float L,w,r,wr,wz,H,plakaY,pz;public bool kasa,moto,boyali;public HamMesh[] par;public string[] parAd;public Mesh tam,fren,uzak;
 public float tr=.34f;public Mesh teker,tekerArka,surucu,altGolge;public HamMesh surucuH;public float lm=.8f,ag=1,tekX;public Vector3 egz;
 // özelleştirme (Montaj): kendine ait örgüler, gövde yüksekliği farkı ve dönmeyen kaliper
 public bool ozel,derin;public float dy;public Mesh kaliper;public HamMesh tekerH,tekerArkaH;
 /// <summary>Fabrika egzoz ağızları (x, y, uç z); borusu görünmeyen araçta boş.</summary>
 public Vector3[] egzY=new Vector3[0];
 /// <summary>Fabrika egzozunu arka tampondan ayrı "eg0" parçasına alır; egzoz değişince kaldırılabilsin. Yeni modellerde parça dosyada hazır gelir.</summary>
 public void EgzozAyir(){int i=Par("eg0");float ara=i<0?.03f:.1f;if(i<0){int rb=Par("rb");if(rb<0)return;var h=par[rb];float zs=-L/2+.21f;bool E(int k){var c=h.c[k];var p=h.p[k];return h.n[k]>>24==0&&p.z<zs&&p.y<.56f&&Mathf.Abs(p.x)>.25f&&(c.r==207&&c.g==212&&c.b==218||c.r==5&&c.g==5&&c.b==5||c.r==119&&c.g==125&&c.b==134);}
   var a=new List<int>();var b=new List<int>();for(int k=0;k<h.op.Length;k+=3)(E(h.op[k])&&E(h.op[k+1])&&E(h.op[k+2])?a:b).AddRange(new[]{h.op[k],h.op[k+1],h.op[k+2]});if(a.Count==0)return;
   HamMesh Al(List<int> op,int[] tr){var yeni=new Dictionary<int,int>();var s=new List<int>();int Y(int k){if(!yeni.TryGetValue(k,out int q)){yeni[k]=q=s.Count;s.Add(k);}return q;}var o=op.ConvertAll(Y).ToArray();var t=System.Array.ConvertAll(tr,Y);T[] S<T>(T[] d)=>d==null||d.Length==0?d:s.ConvertAll(k=>d[k]).ToArray();return new HamMesh{p=S(h.p),n=S(h.n),c=S(h.c),u=S(h.u),op=o,tr=t};}
   var pl=new List<HamMesh>(par);var al=new List<string>(parAd);pl[rb]=Al(b,h.tr);pl.Add(Al(a,new int[0]));al.Add("eg0");par=pl.ToArray();parAd=al.ToArray();i=par.Length-1;}
  // borular x eksenindeki boşluklardan ayrılır
  float uc=1e9f;foreach(var q in par[i].p)uc=Mathf.Min(uc,q.z);var v=new List<Vector3>();foreach(var q in par[i].p)if(q.z<uc+.05f)v.Add(q);/* yalnız ağız: parçada susturucu ve öne giden boru da olabilir */v.Sort((q,w)=>q.x.CompareTo(w.x));var y=new List<Vector3>();for(int k=0;k<v.Count;){Vector3 mn=v[k],mx=v[k];int j=k+1;for(;j<v.Count&&v[j].x-v[j-1].x<ara;j++){mn=Vector3.Min(mn,v[j]);mx=Vector3.Max(mx,v[j]);}y.Add(new Vector3((mn.x+mx.x)/2,(mn.y+mx.y)/2,mn.z));k=j;}egzY=y.ToArray();}
 public AracModel Esle(){var m=(AracModel)MemberwiseClone();m.kop=new();m.par=(HamMesh[])par.Clone();m.parAd=(string[])parAd.Clone();return m;}public void KopukSil(){foreach(var k in kop.Values)if(k.Item1)Object.Destroy(k.Item1);kop.Clear();}
 Dictionary<int,(Mesh,Vector3,float)> kop=new();
 public (Mesh m,Vector3 c,float h) Kopuk(int i){if(!kop.TryGetValue(i,out var k)){var h=par[i].Ortala(out var c,out var y);k=(h.Kur(),c,y);kop[i]=k;}return k;}
 public int Par(string a)=>System.Array.IndexOf(parAd,a);
 public static AracModel Oku(BinaryReader r,string ad){var m=new AracModel{ad=ad,L=r.ReadSingle(),w=r.ReadSingle(),r=r.ReadSingle(),wr=r.ReadSingle(),wz=r.ReadSingle(),H=r.ReadSingle(),plakaY=r.ReadSingle(),pz=r.ReadSingle(),kasa=r.ReadInt32()==1,moto=r.ReadInt32()==1};
  var g=HamMesh.Oku(r);int n=r.ReadInt32();m.par=new HamMesh[n+1];m.parAd=new string[n+1];m.par[0]=g;m.parAd[0]="";for(int i=1;i<=n;i++){m.parAd[i]=Depo.Yazi(r);m.par[i]=HamMesh.Oku(r);if(m.parAd[i][0]=='w')m.par[i].Dingil();if(m.parAd[i][0]=='w'&&m.par[i].u?.Length>0)m.tr=m.par[i].u[0].x;}
  m.fren=HamMesh.Oku(r).Kur(null,true);m.uzak=HamMesh.Oku(r).Kur(null,true);m.tam=HamMesh.Birles(m.par).Kur(null,true);return m;}
}
/// <summary>Bir aracın ezilebilen, parça kaybedebilen kendine ait gövdesi.</summary>
public class Govde{
 public readonly AracModel v;readonly HamMesh[] par;public readonly bool[] var;public Mesh m;
 public Govde(AracModel v){this.v=v;par=new HamMesh[v.par.Length];var=new bool[par.Length];for(int i=0;i<par.Length;i++){par[i]=v.par[i].Kopya();var[i]=true;}Kur();}
 public void Kur(){m=HamMesh.Birles(par,var).Kur(m);}
 public void Ez(Vector3 pt,Vector3 dir,float rad,float amt){for(int i=0;i<par.Length;i++)if(var[i])par[i].Ez(pt,dir,rad,amt);}
 bool siper;
 /// <summary>Sürücü gözünden bakarken motosikletin siperlik camı saydamlaşır (Saydam.shader, tür 8: arkasını karartır).</summary>
 public void Siper(bool a){int i=v.Par("gf");if(i<0||siper==a)return;siper=a;var h=par[i];if(a){h.tr=h.op;h.op=new int[0];for(int k=0;k<h.n.Length;k++){h.n[k]=h.n[k]&0xffffffu|8u<<24;h.c[k]=new Color32(176,176,176,0);}}else{h.op=h.tr;h.tr=new int[0];v.par[i].n.CopyTo(h.n,0);v.par[i].c.CopyTo(h.c,0);}Kur();}
 public void Sil(){if(m)Object.Destroy(m);m=null;}
}
public static class Depo{
 public static readonly Dictionary<string,AracModel> Oyuncu=new(),Trafik=new();public static readonly Dictionary<string,Mesh> Diger=new();
 public static Material Dunya,Arac,Saydam,Isik,Parca,Gok,Yaprak,Urun;public static Shader YaziS,DuzS,AlevS,SonS;
 public static string Yazi(BinaryReader r){int n=r.ReadInt32();return Encoding.UTF8.GetString(r.ReadBytes(n));}
 static BinaryReader Ac(string n){var t=Resources.Load<TextAsset>("Veri/"+n);var b=t.bytes;Resources.UnloadAsset(t);return new BinaryReader(new MemoryStream(b));}
 static Shader S(string n)=>Resources.Load<Shader>("Golge/"+n);
 public static void Malzeme(){Dunya=new Material(S("Dunya"));Arac=new Material(Dunya);Arac.SetFloat("_Arac",1);Arac.SetFloat("_Yuz",0);Saydam=new Material(S("Saydam"));Isik=new Material(Saydam);Isik.SetFloat("_Hep",1);Parca=new Material(S("Parca"));Gok=new Material(S("Gokyuzu"));YaziS=S("Yazi");Urun=new Material(S("Urun"));DuzS=S("Duz");AlevS=S("Alev");SonS=S("Son");Yaprak=new Material(S("Yaprak"));Shader.SetGlobalTexture("_SkYuzey",Resources.Load<Texture2DArray>("Doku/yuzey"));Shader.SetGlobalTexture("_SkBulut",Resources.Load<Texture2D>("Doku/bulut"));Shader.SetGlobalTexture("_SkYaprak",Resources.Load<Texture2D>("Doku/yaprak"));}
 /// <summary>Modelleri kare kare yükler; her adımda ilerleme döner.</summary>
 public static IEnumerable<float> Yukle(){Malzeme();yield return .02f;
  {var a=Resources.Load<TextAsset>("Veri/rota");var b=Resources.Load<TextAsset>("Veri/cevre");var g=Resources.Load<TextAsset>("Veri/baglanti");Harita.Yukle(a.bytes,b.bytes,g?g.bytes:null);Resources.UnloadAsset(a);if(g)Resources.UnloadAsset(g);Resources.UnloadAsset(b);}yield return .1f;
  using(var r=Ac("diger")){int n=r.ReadInt32();for(int i=0;i<n;i++){string a=Yazi(r);Diger[a]=HamMesh.Oku(r).Kur();}}yield return .16f;
  using(var r=Ac("trafik")){int n=r.ReadInt32();for(int i=0;i<n;i++){string a=Yazi(r);bool b=r.ReadInt32()==1;var m=AracModel.Oku(r,a);m.boyali=b;Trafik[a]=m;if(i%3==2)yield return .16f+.4f*i/n;}}
  using(var r=Ac("oyuncu")){int n=r.ReadInt32();for(int i=0;i<n;i++){string a=Yazi(r);var m=AracModel.Oku(r,a);m.boyali=true;m.tekerH=HamMesh.Oku(r);m.teker=m.tekerH.Kur();if(m.moto){m.tekerArkaH=HamMesh.Oku(r);m.tekerArka=m.tekerArkaH.Kur();m.surucuH=HamMesh.Oku(r);m.surucu=m.surucuH.Kur();m.lm=r.ReadSingle();m.ag=r.ReadSingle();float ex=r.ReadSingle(),ey=r.ReadSingle(),ez=r.ReadSingle();m.egz=new Vector3(ex,ey,-ez);m.altGolge=HamMesh.Oku(r).Kur();}else{m.tekX=r.ReadSingle();m.EgzozAyir();}Oyuncu[a]=m;if(i%3==2)yield return .56f+.4f*i/n;}}
  yield return 1;}
 public static void Aniso(int n){foreach(var(a,k)in new[]{("_SkYuzey",n),("_SkYaprak",Mathf.Min(n,2))}){var t=Shader.GetGlobalTexture(a);if(t)t.anisoLevel=k;}}
 static readonly Material[] mD=new Material[2],mA=new Material[2],mI=new Material[2];
 public static MeshRenderer Nesne(string ad,Mesh m,Transform ust,int tur=0){var g=new GameObject(ad);g.transform.SetParent(ust,false);g.AddComponent<MeshFilter>().sharedMesh=m;var r=g.AddComponent<MeshRenderer>();mD[0]=Dunya;mA[0]=Arac;mI[0]=Dunya;mD[1]=mA[1]=Saydam;mI[1]=Isik;r.sharedMaterials=tur==1?mA:tur==2?mI:mD;r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;return r;}
 /// <summary>Üç boyut dönüşü: orijinaldeki sağ el açıları, z ekseni ters.</summary>
 public static Quaternion X(float a)=>Quaternion.AngleAxis(-a*Mathf.Rad2Deg,Vector3.right);
 public static Quaternion Y(float a)=>Quaternion.AngleAxis(-a*Mathf.Rad2Deg,Vector3.up);
 public static Quaternion Z(float a)=>Quaternion.AngleAxis(a*Mathf.Rad2Deg,Vector3.forward);
}
}
