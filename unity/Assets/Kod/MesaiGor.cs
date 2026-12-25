using System;using UnityEngine;using UnityEngine.Rendering;
namespace SK{
/// <summary>Varış yerinin görüntüsü: bina, yazılar, haber levhaları, dönen ok, kapıdaki patron ve bitiş kamerası.</summary>
public partial class Oyun{
 MeshRenderer vrB,vrO;readonly MeshRenderer[] vrC=new MeshRenderer[2],vrL=new MeshRenderer[3];readonly float[] vrLs=new float[3];Transform vrY;TextMesh[] vrLy;
 const string FIRMA="SAĞDAN HOLDİNG";
 /// <summary>Varış yerinin yol parçaları yeniden kurulsun.</summary>
 void ParcaTazele(int c){if(c<0)return;foreach(var y in yolP){if(y==null||y.istek<0)continue;int d=((y.istek-c)%Harita.Tot+Harita.Tot)%Harita.Tot;if(d<=4||d>=Harita.Tot-5)y.istek=-1;}}
 /// <summary>Araç durunca kamera yana açılır; araç ve bina birlikte görünür.</summary>
 float VarisKam(float dt,bool nar){oc+=dt;var tr=kamT;float a=oc*.05f,r=nar?1.25f:1;var y=new Vector3(P.x-(8.6f+pvL*.35f)*r,2.5f+a,(-7.5f-pvL*.5f)*r+a*8);var b=new Vector3(P.x+3.2f,nar?3.4f:2.9f,2.5f);float q=1-Mathf.Exp(-2.4f*dt);tr.position=Vector3.Lerp(tr.position,y,q);tr.rotation=Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(b-tr.position),1-Mathf.Exp(-4*dt));return Le(cam.fieldOfView,nar?74:58,q);}
 /* ---------- görüntü ---------- */
 TextMesh VarisYazisi(Transform u,Vector3 yer,string s,float en,float boy,bool yola=false){var t=Harf(u,yer,TextAnchor.MiddleCenter);if(yola)t.transform.localRotation=Depo.Y(-Mathf.PI/2);Sigdir(t,s,en,boy);return t;}
 void VarisCiz(){float g=Varis.Sag0;if(!vrB){vrB=Depo.Nesne("İş yeri",new Mesh(),dunya);vrB.receiveShadows=true;vrY=new GameObject("Yazılar").transform;vrY.SetParent(vrB.transform,false);
   vrO=Depo.Nesne("Varış oku",Varis.Isaret().Kur(null,true),dunya);vrO.localBounds=DEV;
   string[] m={"modern","hatch"};for(int i=0;i<2;i++){var v=Cesit(m[i]);vrC[i]=Depo.Nesne("Park etmiş araç",v.tam,vrB.transform,1);vrC[i].localBounds=DEV;T[0].Boya(vrC[i],TC[i==0?0:4]);}
   var lm=Varis.Levha().Kur(null,true);vrLy=new TextMesh[3];for(int i=0;i<3;i++){vrL[i]=Depo.Nesne("İş yeri levhası",lm,dunya);vrL[i].localBounds=DEV;vrLy[i]=Harf(vrL[i].transform,new Vector3(0,3.47f,-.2f),TextAnchor.MiddleCenter);}}
  Varis.Kur().Kur(vrB.GetComponent<MeshFilter>().sharedMesh);vrB.localBounds=DEV;for(int i=0;i<2;i++)vrC[i].transform.localPosition=new Vector3(g+Varis.AVLU-1.35f,0,i==0?27.5f:34);
  // yazılar yol kenarının yerine göre yeniden dizilir
  for(int i=vrY.childCount-1;i>=0;i--)Destroy(vrY.GetChild(i).gameObject);float x0=g+Varis.BX,y0=.16f+Varis.KAT*Varis.KATN;
  VarisYazisi(vrY,new Vector3(x0-1.4f-.25f,y0-.17f,0),FIRMA,9.2f,1.15f,true);VarisYazisi(vrY,new Vector3(x0+Varis.BD/2,y0-.2f,-Varis.BB-.54f),FIRMA,12.2f,1.6f);VarisYazisi(vrY,new Vector3(x0-4.14f,.16f+3.6f,0),"GİRİŞ",5,.26f,true);VarisYazisi(vrY,new Vector3(g+7.6f,4.1f,-49.24f),"SAĞDAN\nHOLDİNG",3.3f,.62f);VarisYazisi(vrY,new Vector3(g+7.6f,2.55f,-49.24f),"GİRİŞ",3,.5f);
  // haber levhaları: yaklaşık 1000, 500 ve 250 metre önce, boş bir kenarda
  float[] uz={1000,500,250};for(int i=0;i<3;i++){vrLs[i]=float.NaN;for(int k=0;k<9;k++){float s=vrS-uz[i]+(k%2==0?1:-1)*(k+1)/2*20;double h=s+Yol.Ds;if(s<P.s+80||!Dikilir(h)||!Yol.Omuz(s)||Baglanti.Dolu(h,Yol.Sag(s)+3.4f,3)||yon.Exists(q=>Math.Abs(Harita.Uzak(q.s,h))<45))continue;vrLs[i]=s;Sigdir(vrLy[i],FIRMA+"\n"+Mathf.RoundToInt((vrS-s)/50)*50+" m",4.1f,.62f);vrL[i].transform.localPosition=new Vector3(Yol.Sag(s)+3.4f,Mathf.Max(-1,Harita.Yer(h,Yol.Sag(s)+3.4f)),0);break;}}}
 void VarisGor(){if(!vrB)return;float d=vrS-P.s;bool v=vrs>0&&st!=Durum.Menu,b=v&&d<720&&d>-130;if(vrB.gameObject.activeSelf!=b)vrB.gameObject.SetActive(b);
  if(b){vrB.transform.localPosition=new Vector3(0,0,d);var g=golge&&dark<.5f&&d<golgeUz+45?ShadowCastingMode.On:ShadowCastingMode.Off;if(vrB.shadowCastingMode!=g){vrB.shadowCastingMode=g;foreach(var c in vrC)c.shadowCastingMode=g;}}
  float cx=Varis.Var?Varis.Sag0+Varis.AVLU-1.4f:0;bool o=b&&vrs<3&&d<480;vrO.enabled=o;if(o){vrO.transform.localPosition=new Vector3(cx,2.6f+Mathf.Sin(t*3.4f)*.35f,d);vrO.transform.localRotation=Depo.Y(t*1.6f);vrO.transform.localScale=Vector3.one*Cl(d/70,1.1f,3.2f);}
  if(b&&d<480){mus.enabled=true;mus.transform.localPosition=new Vector3(cx+3.3f,.16f,d+.8f);mus.transform.localRotation=Depo.Z(Mathf.Sin(t*8)*.05f);}
  for(int i=0;i<3;i++){float u=vrLs[i]-P.s;bool a=v&&u>-20&&u<520;var q=vrL[i].gameObject;if(q.activeSelf!=a)q.SetActive(a);if(a){var y=q.transform.localPosition;y.z=u;q.transform.localPosition=y;}}}
}
}
