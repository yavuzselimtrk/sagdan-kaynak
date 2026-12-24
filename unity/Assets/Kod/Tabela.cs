using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEngine.Rendering;
namespace SK{
/// <summary>Harita parçalarının akışı, boğaz köprülerinin askı yapısı, yön tabelaları, durak adları ve reklam panoları.</summary>
public partial class Oyun{
 /* ---------- yol parçaları: arka planda kurulur, sırası gelince ekrana alınır ---------- */
 const int ARKA=7,PARCA=25;
 class Yolluk{public int opN,ypN,opT,ypT;public bool sade;public MeshRenderer r;public Mesh m;public int istek=-1;public Task<HamMesh> gorev;public bool hazir;}
 readonly Yolluk[] yolP=new Yolluk[PARCA];MeshRenderer[] kopru;bool geriSis;
 void YolKur(){for(int i=0;i<PARCA;i++){var m=new Mesh();m.MarkDynamic();var r=Depo.Nesne("Yol "+i,m,dunya);r.sharedMaterials=new[]{Depo.Dunya,Depo.Saydam,Depo.Yaprak};r.localBounds=DEV;yolP[i]=new Yolluk{r=r,m=m};}
  // köprü kuleleri sisin ötesinden de seçilsin
  var km=new Material(Depo.Dunya);km.SetFloat("_SisK",.38f);kopru=new MeshRenderer[Harita.Kopruler.Length];for(int i=0;i<kopru.Length;i++){var r=Depo.Nesne("Boğaz köprüsü",Cevre.AskiYapi(Harita.Kopruler[i]).Kur(null,true),dunya);r.sharedMaterials=new[]{km,Depo.Saydam};r.localBounds=DEV;kopru[i]=r;}}
 /// <summary>Bundan uzaktaki yol parçalarında ufak ayrıntılar çizilmez.</summary>
 float SADE{get{int a=Ga(A_AYR);return a>2&&kademe<1?520:a>1&&kademe<2?300:a>0?kademe>1?110:185:100;}}
 static void AltKur(Mesh m,int i,int n){var a=m.GetSubMesh(i);a.indexCount=n;m.SetSubMesh(i,a,HamMesh.YOK|MeshUpdateFlags.DontNotifyMeshUsers|MeshUpdateFlags.DontResetBoneBounds);}
 void Yerles(){int c0=Mathf.FloorToInt(P.s/40)-ARKA,o=(int)System.Math.Round(Yol.Ds/40),n=gorus<.7f?PARCA-6:gorus<.9f?PARCA-4:PARCA,hak=1;bool genis=st==Durum.Menu||D.kamera==4||st==Durum.Bitti;
  for(int i=0;i<PARCA;i++){int c=c0+i;var y=yolP[((c%PARCA)+PARCA)%PARCA];int g=((c+o)%Harita.Tot+Harita.Tot)%Harita.Tot;float z=c*40-P.s;
   if(y.istek!=g){y.istek=g;y.hazir=false;y.gorev=Task.Run(()=>Cevre.Kur(g));}
   if(!y.hazir&&(z<280||hak>0&&y.gorev.IsCompleted)){var hm=y.gorev.Result;hm.Kur(y.m,false,false);y.opN=hm.opN;y.ypN=hm.ypN;y.opT=hm.op.Length;y.ypT=hm.yp?.Length??0;y.sade=false;y.r.localBounds=DEV;y.gorev=null;y.hazir=true;hak--;}
   if(y.hazir&&y.gorev==null){bool sd=z>(y.sade?SADE-12:SADE);if(sd!=y.sade){y.sade=sd;AltKur(y.m,0,sd?y.opN:y.opT);if(y.ypT>0)AltKur(y.m,2,sd?y.ypN:y.ypT);}}
   y.r.enabled=y.hazir&&(K.back?i<ARKA+3:i>(ayna?0:genis?1:ARKA-2)&&i<n);{int kt=i<=ARKA-2?Kokpit.ARKA:i>ARKA?Kokpit.ON:0;if(y.r.gameObject.layer!=kt)y.r.gameObject.layer=kt;}y.r.transform.localPosition=new Vector3(0,0,z);/* çevre gölgesi: yalnız yakındaki parçalar */bool gl=golge&&dark<.5f&&z>-90&&z<(golgeUz>90?golgeUz+15:70);var sm=gl?ShadowCastingMode.On:ShadowCastingMode.Off;if(y.r.shadowCastingMode!=sm)y.r.shadowCastingMode=sm;}
  for(int i=0;i<kopru.Length;i++){var k=Harita.Kopruler[i];float d=Yol.Fark(k.s,P.s),a=k.acik/2+420;kopru[i].enabled=d<1500+k.acik/2&&d>-a;kopru[i].transform.localPosition=new Vector3(0,0,d);}
  if(geriSis!=K.back){geriSis=K.back;SetTime();}}
 bool SolDeniz(float s){int i=(int)System.Math.Floor((s+Yol.Ds)/10);return Harita.Su(i,0)&&Harita.Su(i,1)&&Harita.TurI(i)<Yol.TUNEL;}
 /* ---------- tabelalar ---------- */
 class Levha{public double s;public string a,b;public Color z;public int k;}
 class Direk{public Transform t;public Material zemin;public TextMesh a,b;public Levha l;public MeshRenderer r;}
 readonly List<Levha> yon=new(),ad=new(),rek=new();readonly Direk[] tabela=new Direk[5],isim=new Direk[4],reklam=new Direk[2];readonly Texture2D[] rekD=new Texture2D[4];Material harfM;
 static readonly Color OTOYOL=Hex("#0b6b3a"),SEHIR=Hex("#0b4da2");
 static string Uzak(double m)=>m<950?Mathf.Max(1,Mathf.RoundToInt((float)m/100))*100+" m":Mathf.RoundToInt((float)m/1000)+" km";
 TextMesh Harf(Transform ust,Vector3 yer,TextAnchor yasla){var g=new GameObject("Harf");g.transform.SetParent(ust,false);g.transform.localPosition=yer;var t=g.AddComponent<TextMesh>();t.font=font;t.fontSize=64;t.anchor=yasla;t.alignment=yasla==TextAnchor.MiddleRight?TextAlignment.Right:yasla==TextAnchor.MiddleLeft?TextAlignment.Left:TextAlignment.Center;t.characterSize=.1f;t.lineSpacing=.92f;var r=g.GetComponent<MeshRenderer>();r.sharedMaterial=harfM;r.shadowCastingMode=ShadowCastingMode.Off;return t;}
 float En(string s){font.RequestCharactersInTexture(s,64);float en=0;foreach(var q in s.Split('\n')){float e=0;foreach(char c in q)if(font.GetCharacterInfo(c,out var ci,64))e+=ci.advance;en=Mathf.Max(en,e);}return en*.01f;}
 // yazıyı verilen genişliğe ve harf boyuna sığdırır
 void Sigdir(TextMesh t,string s,float en,float boy){t.text=s;float o=boy/.64f,e=En(s)*o;if(e>en){float k=Mathf.Max(en/e,.68f);o*=k;e*=k;}t.transform.localScale=new Vector3(e>en?o*en/e:o,o,1);t.GetComponent<MeshRenderer>().localBounds=DEV;}
 bool Dikilir(double s){int i=(int)(s/10);for(int j=-2;j<3;j++)if(Harita.TurI(i+j)>Yol.VIYADUK||(Harita.Bayrak(i+j)&2)!=0)return false;return true;}
 void TabelaKur(){harfM=new Material(Depo.YaziS){mainTexture=font.material.mainTexture,renderQueue=2453};harfM.SetFloat("_Harf",1);harfM.SetFloat("_Isikli",1);Font.textureRebuilt+=f=>{if(f==font&&harfM)harfM.mainTexture=f.material.mainTexture;};
  Color Zemin(double s)=>s<36400||s>170000?SEHIR:OTOYOL;
  foreach(var q in Harita.Noktalar){if(q.k==1||q.k==2)ad.Add(new Levha{s=q.s,a=q.n,k=q.k});else if(q.k==4&&q.n!="")foreach(int u in new[]{300,200,100}){double s=q.s-u;if(s<0||!Dikilir(s)||yon.Exists(x=>System.Math.Abs(x.s-s)<180))continue;yon.Add(new Levha{s=s,a=q.n+"\nÇıkış",b=u+" m",z=Zemin(s)});break;}}
  // büyük duraklara kalan yol: yaklaşık iki kilometrede bir
  for(double b=900;b<Harita.TUR-500;b+=2000)for(double s=b;s<b+900;s+=60){if(!Dikilir(s)||yon.Exists(x=>System.Math.Abs(x.s-s)<420))continue;var h=new List<(double u,string n)>();foreach(var z in Yol.ZN){double u=(z.s*40.0+(z.k=="kopru"?480:z.k=="tunel"?400:600)-s+2*Harita.TUR)%Harita.TUR;if(u>150)h.Add((u,z.n));}h.Sort((x,y)=>x.u.CompareTo(y.u));yon.Add(new Levha{s=s,a=h[0].n+"\n"+h[1].n,b=Uzak(h[0].u)+"\n"+Uzak(h[1].u),z=Zemin(s)});break;}
  Material Duz(Color c,int q){var m=new Material(Depo.YaziS){mainTexture=Texture2D.whiteTexture,renderQueue=q};m.SetColor("_Renk",c);m.SetFloat("_Isikli",1);return m;}
  var beyaz=Duz(new Color(.93f,.94f,.93f),2450);
  for(int i=0;i<tabela.Length;i++){var r=Depo.Nesne("Tabela",Depo.Diger["tabela"],dunya);r.localBounds=DEV;var t=r.transform;Basit("Çerçeve",Dort(11.4f,2.9f),beyaz,t).transform.localPosition=new Vector3(1.7f,7.9f,-.3f);var zm=Duz(OTOYOL,2451);Basit("Zemin",Dort(11.2f,2.7f),zm,t).transform.localPosition=new Vector3(1.7f,7.9f,-.32f);
   tabela[i]=new Direk{t=t,zemin=zm,a=Harf(t,new Vector3(-3.55f,7.9f,-.35f),TextAnchor.MiddleLeft),b=Harf(t,new Vector3(6.95f,7.9f,-.35f),TextAnchor.MiddleRight)};t.gameObject.SetActive(false);}
  for(int i=0;i<isim.Length;i++){var t=new GameObject("Durak adı").transform;t.SetParent(dunya,false);isim[i]=new Direk{t=t,a=Harf(t,Vector3.zero,TextAnchor.MiddleCenter)};t.gameObject.SetActive(false);}
  // reklam panoları: yalnız binaların ve yan yolların boş bıraktığı yerlere
  var bn=new List<Bina>();var yy=new List<YanYol>();int rn=0;for(int c=60;c<Harita.Tot-40;c+=4){double s=c*40.0+20;if(rek.Count>0&&s-rek[^1].s<1600||!Dikilir(s)||Harita.TurI((int)(s/10))!=0||Harita.K(s)!="sehir"||!Harita.Omuz(s)||yon.Exists(x=>System.Math.Abs(x.s-s)<90)||Mathf.Abs(Harita.Arazi((int)(s/10),5))>2.5f)continue;bn.Clear();yy.Clear();Harita.CevreOku(c,bn,yy);bool bos=true;
   foreach(var q in bn){float x0=1e9f,x1=-1e9f,z0=1e9f,z1=-1e9f;foreach(var v in q.v){x0=Mathf.Min(x0,v.x);x1=Mathf.Max(x1,v.x);z0=Mathf.Min(z0,v.y);z1=Mathf.Max(z1,v.y);}if(x0<24&&x1>11&&z0<40&&z1>-10){bos=false;break;}}
   if(bos)foreach(var q in yy)for(int k=0;k+1<q.p.Length&&bos;k++)for(int e=0;e<=4;e++){var p=Vector3.Lerp(q.p[k],q.p[k+1],e/4f);if(p.x>10&&p.x<25&&p.z>-15&&p.z<50){bos=false;break;}}
   if(bos)rek.Add(new Levha{s=s,k=rn++%4});}
  for(int i=0;i<4;i++)rekD[i]=Resources.Load<Texture2D>("Yazi/reklam"+i);
  for(int i=0;i<reklam.Length;i++){var r=Depo.Nesne("Reklam",Depo.Diger["pano"],dunya);r.localBounds=DEV;var m=new Material(Depo.YaziS){renderQueue=2450};m.SetFloat("_Isikli",1);var q=Basit("Yazı",Dort(9,4),m,r.transform);q.transform.localPosition=new Vector3(17.5f,7.5f,-.3f);q.transform.localRotation=Depo.Y(-.25f);reklam[i]=new Direk{t=r.transform,zemin=m};r.gameObject.SetActive(false);}}
 void Dagit(List<Levha> l,Direk[] d,float son,System.Action<Direk,Levha> yaz){int n=0;foreach(var q in l){float u=Yol.Fark(q.s,P.s);if(u<-60||u>son)continue;if(n>=d.Length)break;var e=System.Array.Find(d,x=>x.l==q);if(e==null){e=System.Array.Find(d,x=>x.l==null||Yol.Fark(x.l.s,P.s)is<-60||Yol.Fark(x.l.s,P.s)>son);if(e==null)continue;e.l=q;yaz(e,q);}n++;}
  foreach(var e in d){bool g=e.l!=null;float u=0;if(g){u=Yol.Fark(e.l.s,P.s);g=u>-60&&u<son;}if(e.t.gameObject.activeSelf!=g)e.t.gameObject.SetActive(g);if(g)e.t.localPosition=new Vector3(e.t.localPosition.x,e.t.localPosition.y,u+(e.zemin==null?e.l.k==2?-44.56f:-2.66f:0));}}
 void TabelaTick(){Dagit(yon,tabela,630,(e,q)=>{e.zemin.SetColor("_Renk",q.z);Sigdir(e.b,q.b,3.4f,1.02f);float en=En(q.b)*1.02f/.64f;Sigdir(e.a,q.a,10.1f-Mathf.Min(en,3.4f),1.02f);});
  Dagit(ad,isim,260,(e,q)=>{float s=P.s+Yol.Fark(q.s,P.s);e.t.localPosition=q.k==2?new Vector3(-12.55f,3.225f,0):new Vector3(Yol.Sag(s)+3.56f,2.74f,0);if(q.k==2)Sigdir(e.a,q.a,2.3f,.34f);else Sigdir(e.a,q.a,1.6f,.24f);});
  Dagit(rek,reklam,560,(e,q)=>e.zemin.mainTexture=rekD[q.k]);}
}
}
