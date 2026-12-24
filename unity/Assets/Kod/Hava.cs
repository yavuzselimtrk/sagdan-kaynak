using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;
namespace SK{
/// <summary>Rüzgâr, yağmur, kar, uçuşan yaprak, egzoz dumanı, su tozu ve ıslak yolda araç yansıması.</summary>
public partial class Oyun{
 static readonly int H_KAY=Shader.PropertyToID("_Kay"),H_HIZ=Shader.PropertyToID("_Hiz"),H_GUC=Shader.PropertyToID("_Guc"),H_YOL=Shader.PropertyToID("_Yol"),H_CATI=Shader.PropertyToID("_Cati"),H_KUTU=Shader.PropertyToID("_Kutu"),H_RUZ=Shader.PropertyToID("_SkRuz"),H_RUZP=Shader.PropertyToID("_SkRuzP");
 // hava türüne göre rüzgâr: açık, yağmur, sis, kar
 static readonly float[] RUZG={.50f,1.0f,.16f,.80f};static readonly Vector2 RUZY=new(.86f,-.51f);float ruzG=.5f,ruzF,camSu,motorS;Vector2 ruzH;Material yansiM;MaterialPropertyBlock yansiB;
 class Kat{public MeshRenderer r,r2;public Material m;public Vector3 k,kutu;}Kat hYag,hKar,hYap,hSic,hCam;
 void HavaKur(){var sh=Resources.Load<Shader>("Golge/Hava");var rn=new System.Random(5);float Q()=>(float)rn.NextDouble();
  Mesh Ag(int n){var v=new Vector3[n*4];var u=new Vector2[n*4];var c=new Color32[n*4];var ix=new int[n*6];for(int i=0;i<n;i++){var p=new Vector3(Q(),Q(),Q());var r=new Color32((byte)rn.Next(256),(byte)rn.Next(256),(byte)rn.Next(256),(byte)rn.Next(256));for(int j=0;j<4;j++){v[i*4+j]=p;u[i*4+j]=new Vector2(j==0||j==3?-1:1,j<2?-1:1);c[i*4+j]=r;}int a=i*6,b=i*4;ix[a]=b;ix[a+1]=b+2;ix[a+2]=b+1;ix[a+3]=b;ix[a+4]=b+3;ix[a+5]=b+2;}return new Mesh{vertices=v,uv=u,colors32=c,triangles=ix,bounds=DEV};}
  Kat Yeni(string ad,int tur,int n,int n2,Vector3 kutu){var m=new Material(sh);m.SetFloat("_Tur",tur);m.SetVector(H_KUTU,kutu);if(tur==4){m.SetFloat("_Der",(float)CompareFunction.Always);m.renderQueue=3900;}var k=new Kat{m=m,kutu=kutu,r=Basit(ad,Ag(n),m,dunya)};k.r.localBounds=DEV;k.r.enabled=false;if(n2>0){k.r2=Basit(ad+" (yoğun)",Ag(n2),m,dunya);k.r2.localBounds=DEV;k.r2.enabled=false;}return k;}
  hYag=Yeni("Yağmur",0,1100,1700,new(34,15,46));hKar=Yeni("Kar",1,1500,2500,new(34,15,44));hYap=Yeni("Uçuşan yaprak",2,46,46,new(46,7,56));hSic=Yeni("Sıçrama",3,420,420,new(24,1,30));hCam=Yeni("Camdaki damla",4,70,0,Vector3.one);
  yansiM=new Material(Resources.Load<Shader>("Golge/Yansi"));yansiB=new MaterialPropertyBlock();Depo.Dunya.renderQueue=1980;}
 void Ac(Kat k,float guc,Vector3 hiz,float dt,bool yogun=true){bool v=guc>.01f;if(k.r.enabled!=v)k.r.enabled=v;if(k.r2){bool y=v&&yogun&&Ga(A_EFK)>0&&kademe<2;if(k.r2.enabled!=y)k.r2.enabled=y;}if(!v)return;var d=k.k+new Vector3(hiz.x/k.kutu.x,hiz.y/k.kutu.y,hiz.z/k.kutu.z)*dt;k.k=new Vector3(Mathf.Repeat(d.x,1),Mathf.Repeat(d.y,1),Mathf.Repeat(d.z,1));k.m.SetVector(H_KAY,k.k);k.m.SetVector(H_HIZ,hiz);k.m.SetFloat(H_GUC,guc);}
 void HavaTick(float dt){int hv=HV;float t=Time.time,ac=1-dark;float hedef=RUZG[hv]*(.78f+.30f*Mathf.Sin(t*.23f)+.16f*Mathf.Sin(t*.61f+1.3f));ruzG=Le(ruzG,hedef,M1(dt*.8f));ruzF=(ruzF+dt*(.55f+ruzG*1.5f))%628.31853f;ruzH=RUZY*(ruzG*4.6f*ac);
  Shader.SetGlobalVector(H_RUZ,new Vector4(RUZY.x,RUZY.y,ruzG,ruzF));Shader.SetGlobalVector(H_RUZP,new Vector4(P.x,Mathf.Clamp01(P.v/45),0,0));
  float h=st==Durum.Oyun||st==Durum.Bitti?P.v:0;bool y=hv==1,k=hv==3;var es=new Vector3(ruzH.x,0,ruzH.y-h);
  Ac(hYag,y?ac:0,es+new Vector3(0,-9.5f,0),dt);Ac(hKar,k?ac:0,es*.92f+new Vector3(0,-1.35f,0),dt);Ac(hYap,!k&&hv!=2?Mathf.Clamp01((ruzG-.22f)*2)*ac*(1-deniz):0,es*.8f+new Vector3(0,-.55f,0),dt);
  Ac(hSic,y?ac:0,Vector3.zero,dt);if(y){hSic.m.SetVector(H_KAY,new Vector4(0,0,Mathf.Repeat(-P.s/hSic.kutu.z,1),0));var yo=new Vector4(Yol.Sol(P.s),Yol.Sag(P.s),P.x,0);hSic.m.SetVector(H_YOL,yo);bool tv=plB.gameObject.activeSelf&&!pv.moto&&pv.H>1;hSic.m.SetVector(H_CATI,new Vector4(pvw*.55f,-pvL*.20f,pvL*.02f,tv?pv.H*pvk+.005f:0));}
  if(y||k){var yo=new Vector4(0,0,P.x,0);hYag.m.SetVector(H_YOL,yo);hKar.m.SetVector(H_YOL,yo);}
  camSu=Le(camSu,y&&st!=Durum.Menu?ac:0,M1(dt*(y&&ac>.5f?.8f:.35f)));bool ic=!plB.gameObject.activeSelf;hCam.m.SetVector(H_KUTU,new Vector4(ic?1:.40f,0,0,0));Ac(hCam,camSu*(ic?.9f:.62f),Vector3.zero,dt);
  Egzoz(dt,hv);if(y&&Ga(A_YAN)>0&&dark<.8f)Yansimalar();}
 /* ---------- duman ---------- */
 static readonly Color E_ACIK=Hex("#b4b6ba"),E_KOYU=Hex("#4b4742"),E_BUHAR=Hex("#eef1f5"),E_SU=Hex("#d3dde4");static readonly HashSet<string> DIZEL=new(){"tir","kamyon","otobus","minibus","kamyonet","panel","pikap","metrobus"},ESKI=new(){"serce","klasik","station"},ESKIO=new(){"emektar","serce","klasik","dolmus","otobus","kargo","kamyonet","pikap"};
 /// <summary>Rüzgârla sürüklenen duman kümesi: a en yüksek örtücülük, z başlangıç yarıçapı, gr saniyede büyüme.</summary>
 public void Duman(float x,float y,float s,Color c,float a,float vx,float vy,float vs,float l,float z,float gr,float sv=2.4f){float d=s-P.s;if(d<-15||d>120)return;PT_[SPK+pi_++%DMN]=new Pt{x=x,y=y,s=s,vx=vx,vy=vy,vs=vs,l=l,L=l,z=z,gr=gr,c=c,a=a,sv=sv,dn=R()};}
 void Egzoz(float dt,int hv){float kal=Ga(A_EFK)==0||kademe>1?.45f:Ga(A_EFK)>1&&kademe<1?1.5f:1;bool so=hv==3,ya=hv==1;float R2()=>R()*2-1;bool oy=st==Durum.Oyun,gz=plB.gameObject.activeSelf;motorS=oy?motorS+dt:0;
  if(gz&&!P.b.ev&&P.y<.05f&&(oy||st==Durum.Menu&&!kapali)){bool gas=oy&&(K.up||K.boost||D.otoGaz)&&!K.down&&acc>.6f,es=ESKIO.Contains(D.arac);float sg=Mathf.Clamp01(1-motorS/14),w=(gas?26:11)*kal*(P.v>22?.7f:1),a=(gas?.26f:.13f)+(es?gas?.20f:.10f:0)+(so?.24f:ya?.08f:0)+sg*.12f;
   int n=Egz();for(int i=0;i<n;i++)if(R()<dt*w){var c=so||sg>.4f&&!es?E_BUHAR:gas&&es?E_KOYU:E_ACIK;Duman(P.x+ez[i].x*pvk,ez[i].y*pvk,P.s+ez[i].z*pvk,c,a,R2()*.25f,.12f+R()*.25f,P.v-2.2f-R()*1.6f,(so?1.5f:1.05f)*(.8f+R()*.5f),.07f,(so?.85f:.62f)*(gas?1.25f:1));}}
  void Arka(Arac q,float yon,bool gor){float d=q.s-P.s;if(!gor||d<-9||d>85||q.dead||q.fell)return;string k=q.k;bool m=k=="moto",dz=DIZEL.Contains(k),es=ESKI.Contains(k);float v=Mathf.Abs(q.v),ar=q.s-yon*q.L*.5f;if(k!="ev"&&(dz||es||so||d<40)){bool gas=q.vt-q.v>1.2f&&yon>0;float w=(dz?gas?15:7:so?8:es?8:3)*kal,a=dz?gas?.42f:.17f:es?.24f:.07f;if(so)a+=.17f;if(R()<dt*w)Duman(q.x+(dz?-.5f:.55f)*q.w*yon,dz?.55f:.32f,ar,so?E_BUHAR:gas&&dz?E_KOYU:E_ACIK,a,R2()*.3f,dz?.5f:.2f,q.v-yon*2.4f,dz?1.7f:1.1f,dz?.13f:.07f,dz?1.05f:.6f);}
   if((ya||so)&&v>9&&dark<.5f&&!m&&d<62){bool b=q.L>6.5f;if(R()<dt*(b?17:9)*kal)Duman(q.x+R2()*q.w,.22f,ar+yon*.3f,so?E_BUHAR:E_SU,(so?.26f:.20f)*(b?1.35f:1),R2()*.7f,.55f+R()*.5f,q.v*.55f,b?1.05f:.7f,b?.32f:.2f,b?2.4f:1.6f,1.8f);}}
  foreach(var q in act)Arka(q,1,q.mr.enabled);foreach(var o in OP)Arka(o,-1,o.mr.enabled);foreach(var o in MB)Arka(o,o.v<0?-1:1,o.mr.enabled);
  if((ya||so)&&oy&&gz&&P.v>8&&P.y<.05f&&dark<.5f){float w=(12+P.v*.55f)*kal;for(int i=-1;i<2;i+=2)if(R()<dt*w)Duman(P.x+i*pvw*.82f,.12f,P.s-pvL*.36f,so?E_BUHAR:E_SU,(so?.30f:.22f)*Mathf.Clamp01(P.v/28),i*.5f+R2()*.5f,.6f+R()*.7f,P.v*.62f,.5f+R()*.25f,.13f,1.7f,1.6f);}}
 /* ---------- ıslak yolda araç yansıması ---------- */
 static readonly Matrix4x4 AYNA=Matrix4x4.Scale(new Vector3(1,-1,1));static readonly int Y_BOYA=Shader.PropertyToID("_Boya");
 void Yansimalar(){void Ciz(Mesh m,Transform t,Color c){if(!m)return;yansiB.SetColor(Y_BOYA,c);Graphics.DrawMesh(m,AYNA*t.localToWorldMatrix,yansiM,0,cam,0,yansiB,ShadowCastingMode.Off,false);}
  if(plB.gameObject.activeSelf&&P.y<.3f){Ciz(pv.uzak,plB,pRenk);}
  int n=0;foreach(var q in act){float d=q.s-P.s;if(!q.mr.enabled||d<-8||d>(Ga(A_YAN)>1?95:58)||q.fell||++n>(Ga(A_YAN)>1&&kademe<1?18:10))continue;Ciz(q.v_.uzak,q.t,q.renk);}}
}
}
