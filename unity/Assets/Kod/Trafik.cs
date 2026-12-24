using System;using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;
namespace SK{
public class Zincir{public int n,sh;public float t;public bool pl;public HashSet<Arac> m=new();}
/// <summary>Yoldaki bir araç: trafik, rakip, polis, arızalı araç ya da barikat.</summary>
public class Arac{
 public string k,n;public AracModel v_;public float s,x,v,vt,L=4,w=.9f,off,lc,hit,rot,vx,rv,ps,ay,vy,ra,rr,fs,dk,sv,svx,cdn,pd;public int ln,tow,dg,fin,i;public bool dead,fell,kz,ask,r,arz,cu,cop,blk,on,br;
 public Zincir ch;public Yama lt;public float go,sx,dm,atk,st,ak,sd=1;public int ro;public bool ku;/* takip ekibi: bekleme türü, döndürme ve dürtme süreleri */public int bek;public float pit,ram,ak2,gec,vurT,yav;public int ez;public bool cayan;
 // akış: bağlantı kolu ve kol üstündeki yol, hedef çıkış, yan yol; sürücü huyu (am ivme, T takip süresi, nz sabır), sinyal
 public Kol bag,cik;public Hat hat;public float u,yk,eg,am=2,T=1.2f,nz,fz,sin,yh;public int si,hl=-1,sy;public MeshRenderer sn;
 public Transform t;public MeshFilter mf;public MeshRenderer mr,bk;public Govde gov;public GameObject rb;public Vector4 iz1,iz2;MeshFilter bkf;int bolge=-1;bool uzakta;static MaterialPropertyBlock pb;float ta;static readonly int TEKER=Shader.PropertyToID("_Teker"),BOYA=Shader.PropertyToID("_Boya");
 public Color renk;public static float UZK=92,GOLZ=62;
 public Arac(Transform ust,string ad="Araç"){mr=Depo.Nesne(ad,null,ust,1);t=mr.transform;mf=mr.GetComponent<MeshFilter>();bk=Depo.Nesne("Fren",null,t,2);bkf=bk.GetComponent<MeshFilter>();Gor(false);bk.enabled=false;}
 public void Boya(MeshRenderer q,Color c){pb??=new MaterialPropertyBlock();pb.SetColor(BOYA,c);pb.SetVector(TEKER,new Vector4(1,0,0,0));q.SetPropertyBlock(pb);}
 /// <summary>Görünen dönüş hızı: yavaşken gerçek, hızlıyken doygun; yoksa kare hızı yüzünden jant duruyor ya da geri dönüyor gibi görünür.</summary>
 public static float Donus(float v,float r){float w=v/Mathf.Max(.1f,r);return 17*(float)System.Math.Tanh(w/17);}
 public static float Bulanik(float v)=>Mathf.SmoothStep(0,.82f,(Mathf.Abs(v)-5)/20);
 public void TekerBoya(MeshRenderer q,float r,float b){pb??=new MaterialPropertyBlock();pb.SetColor(BOYA,Color.white);pb.SetVector(TEKER,new Vector4(1,0,b,r));q.SetPropertyBlock(pb);}
 public void Don(float hiz,float dt){if(uzakta||hiz==0&&sonB==0)return;hiz=Mathf.Abs(hiz);ta=(ta+Donus(hiz,v_.tr)*dt)%(Mathf.PI*2);sonB=Bulanik(hiz);pb??=new MaterialPropertyBlock();pb.SetColor(BOYA,renk);pb.SetVector(TEKER,new Vector4(Mathf.Cos(ta),Mathf.Sin(ta),sonB,0));mr.SetPropertyBlock(pb);}float sonB;
 public void Model(AracModel m,Color c){Onar();v_=m;L=m.L;w=m.w;renk=c;mf.sharedMesh=m.tam;bkf.sharedMesh=m.fren;uzakta=false;bolge=-1;Boya(mr,c);}
 public void Onar(){if(gov==null)return;gov.Sil();gov=null;if(v_!=null)mf.sharedMesh=v_.tam;}
 public void Gor(bool g){if(mr.enabled!=g){mr.enabled=g;if(!g){bk.enabled=false;if(sn)sn.enabled=false;}}}
 /// <summary>Uzaklığa göre model ayrıntısı, gölge ve kırpma kutusu.</summary>
 public void Uzaklik(float q,bool golge){int b=q>-25&&q<GOLZ?0:1;if(b!=bolge){bolge=b;mr.shadowCastingMode=b==0&&golge?ShadowCastingMode.On:ShadowCastingMode.Off;Bounds bb;if(b==0){bb=v_.tam.bounds;bb.Expand(new Vector3(22,6,3));}else bb=new Bounds(Vector3.zero,Vector3.one*3000);mr.localBounds=bb;bk.localBounds=bb;}
  bool u=uzakta?q>UZK-9:q>UZK;if(gov==null&&u!=uzakta){uzakta=u;mf.sharedMesh=u?v_.uzak:v_.tam;bolge=-1;}}
 public void Parcala(){if(gov!=null)return;gov=new Govde(v_);mf.sharedMesh=gov.m;bolge=-1;}
}
public class Deb{public bool on;public Transform t;public MeshRenderer mr;public MeshFilter mf;public float l,h,x,y,s,vx,vy,vs,ax,ay,az,rx,ry,rz,kc,wt,gx;public bool rdr,wk,surucu;public void Kapat(){on=rdr=wk=surucu=false;if(mr)mr.enabled=false;}}
public partial class Oyun{
 public const int NT=46;public readonly Arac[] T=new Arac[NT],RV=new Arac[5],OP=new Arac[14],MB=new Arac[3],ARZ=new Arac[4];public readonly List<Arac> act=new();readonly Deb[] DB=new Deb[70];int di;float jamS=700,jamE=950,chT=40;Transform kok;public bool golge=true;
 static readonly (string k,float w)[] TY={("sedan",1),("hatch",2),("poyraz",1.6f),("devir",1.8f),("modern",2.2f),("suv",2),("cross",2.2f),("ev",1.4f),("perf",.7f),("ticari",2),("serce",.7f),("station",.6f),("mini",1.4f),("pikap",1),("panel",1.1f),("makam",.6f),("arazi",.7f),("klasik",.35f),("kupe",.5f),("kabrio",.6f),("kamyonet",1),("limo",.18f),("tir",.8f),("ambulans",.45f),("taksi",3),("minibus",2),("otobus",1),("kamyon",1.2f),("moto",1.6f)};
 static readonly Color[] TC=Array.ConvertAll(new[]{"#f1f2f2","#b9bec5","#24272d","#a81f27","#1f4a86","#6e7780","#e4e2dc","#3c5a4b","#8c96a3","#3b3f47"},Hex);
 static readonly Dictionary<string,List<AracModel>> cesit=new();
 public static Color Hex(string h){ColorUtility.TryParseHtmlString(h,out var c);return c;}
 static string Pick(){float tw=0;foreach(var q in TY)tw+=q.w;float r=R()*tw;foreach(var q in TY)if((r-=q.w)<0)return q.k;return"sedan";}
 static AracModel Cesit(string k){if(!cesit.TryGetValue(k,out var l)){l=new();if(Depo.Trafik.TryGetValue(k,out var m))l.Add(m);for(int i=0;i<12;i++)if(Depo.Trafik.TryGetValue(k+i,out m))l.Add(m);if(l.Count==0)l.Add(Depo.Trafik["sedan"]);cesit[k]=l;}return Sec(l);}
 void Dress(Arac q,string k){q.k=k;q.ra=q.rr=q.ay=q.vy=0;q.kz=q.fell=false;q.Model(Cesit(k),Sec(TC));Surucu(q);}
 void Sifir(Arac q){if(q.rb){Destroy(q.rb);q.rb=null;}q.dg=0;q.ch=null;q.dk=q.sv=q.cdn=0;q.tow=0;q.lc=1+R()*4;q.hit=q.rot=q.vx=q.ps=q.rv=0;q.dead=q.ask=false;}
 void TrafikKur(){kok=new GameObject("Trafik").transform;for(int i=0;i<NT;i++){T[i]=new Arac(kok);Dress(T[i],"sedan");}string[] ad={"Ekspres Nuri","Kurye Kaan","Taksici Selami","Dolmuşçu Hasan","Şahbaz Abla"};for(int i=0;i<5;i++){RV[i]=new Arac(kok,ad[i]){n=ad[i],r=true,i=i};Dress(RV[i],"hatch");}
  for(int i=0;i<14;i++){string k=Pick();if(k=="moto")k="sedan";var o=OP[i]=new Arac(kok,"Karşı yön");Dress(o,k);o.s=i*38;o.ln=i%4;o.vt=17+R()*8;o.v=-o.vt;o.t.localRotation=Depo.Y(Mathf.PI);}
  for(int i=0;i<3;i++){var o=MB[i]=new Arac(kok,"Metrobüs");Dress(o,"metrobus");o.s=i*190+60;int d=i%2>0?-1:1;o.x=d>0?-15.6f:-9.4f;o.v=d*21;if(d<0)o.t.localRotation=Depo.Y(Mathf.PI);}
  YanKur();for(int i=0;i<4;i++){ARZ[i]=new Arac(kok,"Arızalı"){arz=true};Dress(ARZ[i],"sedan");ARZ[i].s=-999;}
  var pk=new GameObject("Parçalar").transform;for(int i=0;i<DB.Length;i++){var r=Depo.Nesne("Parça",null,pk,1);r.enabled=false;DB[i]=new Deb{mr=r,t=r.transform,mf=r.GetComponent<MeshFilter>()};}}
 float Spd(string k,int l)=>(k switch{"tir"=>17,"ambulans"=>27,"kamyon"=>17,"otobus"=>18,"minibus"=>21,"moto"=>27,_=>l==0?26:l==1?24:l==2?21:19})*(.9f+R()*.2f);
 bool Place(Arac q,float s){Sifir(q);Dress(q,Pick());bool mn=st==Durum.Menu;int e_=mn?1:0;q.ln=Yol.Rast(s,e_);if(q.k=="kamyon"||q.k=="tir"||q.k=="otobus")q.ln=Mathf.Max(q.ln,Yol.Son(s)-e_-(R()<.35f?1:0));q.s=s;q.off=0;if(q.k=="moto"){q.ln=Yol.Rast(s,e_+1);q.off=1.7f;}
  q.x=Yol.LN[q.ln]+q.off;q.vt=Spd(q.k,q.ln);q.v=q.vt;q.pd=s-P.s;if(!mn&&R()<.32f)q.cik=KolBul(1,s-P.s+180,s-P.s+1100);foreach(var o in act)if(o!=q&&Mathf.Abs(o.x-q.x)<2.4f&&Mathf.Abs(o.s-s)<(o.L+q.L)/2+9)return false;return true;}
 void Dogur(Arac q,float a,float b){if(a>=200&&st==Durum.Oyun&&R()<.4f&&KolDogur(q))return;for(int i=0;i<9;i++)if(Place(q,P.s+a+R()*(b-a)))return;q.s=P.s-500;}
 void TrafikSifirla(){act.Clear();foreach(var q in T){Dogur(q,st==Durum.Menu?-60:35,430);act.Add(q);}foreach(var r in RV){r.on=false;r.Gor(false);}for(int i=0;i<IT.Length;i++){IT[i].s=P.s+150+i*160;IT[i].x=Yol.LN[Yol.Rast(IT[i].s)];IT[i].k=i%2;}jamS=P.s+1300;jamE=P.s+1480;foreach(var o in YY)YanDogur(o,true);}
 void YarisKur(){string[] k={"hatch","hatch","taksi","minibus","suv"};float[] vt={45,43,41,39,42};for(int i=0;i<5;i++){var r=RV[i];r.on=true;Dress(r,k[i]);r.s=P.s+8+i*7;r.ln=Mathf.Clamp(i%4,Yol.Ilk(r.s),Yol.Son(r.s));r.x=Yol.LN[r.ln];r.v=0;r.vt=vt[i]*(1+.02f*D.Gel(D.arac)[0]);r.lc=1;r.rot=r.hit=r.vx=r.rv=0;r.dead=false;r.off=0;r.fin=0;r.pd=r.s-P.s;}}
 float Ex(Arac o)=>o.dead||o.hit>0?Ext(o).x:o.w;static Vector2 Ext(Arac t){float c=Mathf.Abs(Mathf.Cos(t.rot)),s=Mathf.Abs(Mathf.Sin(t.rot)),l=t.L/2;return new Vector2(t.w*c+l*s,l*c+t.w*s);}
 bool LaneFree(Arac t,float x,float ah,float bh){foreach(var o in act)if(o!=t&&Mathf.Abs(o.x-x)<Ex(o)+t.w+.3f){float d=o.s-t.s,l=(o.L+t.L)/2;if(d>-(bh+l)&&d<(o.dead||o.hit>0?ah+26:ah)+l)return false;}
  if(st==Durum.Oyun&&Mathf.Abs(P.x-x)<pvw+t.w+.3f){float d=P.s-t.s;if(d>-(bh+6)&&d<ah+6)return false;}return true;}
 static float RollY(float a,float w,float r){float c=Mathf.Cos(a),s=Mathf.Sin(a);return Mathf.Max(0,-Mathf.Min(Mathf.Min(-w*s,w*s),Mathf.Min(-w*s+r*c,w*s+r*c)));}
 static readonly float[] HVK={1,.88f,.8f,.72f};bool Bak=>K.back;
 bool Gorunur(float q)=>Bak?q>-120&&q<120:q>(ayna?-120:-14)&&q<480;
 // karşı yöndeki aracı gerçek karşı yola oturt; orada yol yoksa gösterme
 bool KarsiX(Arac o){float x=Yol.Karsi(o.s);if(x==0||Yol.Karsi(o.s+20)==0||Yol.Karsi(o.s-20)==0)return false;o.x=x+(Yol.Tur(o.s)==Yol.K15?(o.ln%3-1)*3.5f:Yol.LN[o.ln]);return true;}
 void Trafik(float dt){var z=Yol.At(P.s).z;bool mn=st==Durum.Menu,oy=st==Durum.Oyun;int n=Mathf.RoundToInt(NT*Mathf.Min(1,.62f*z.d*(mode=="yaris"?.7f:mode=="kaos"?1.5f:1))*(seyrek?.75f:Ga(A_TRA)>1?1.25f:1));if(mode=="polis"&&!mn)n=Mathf.Max(12,n-PolSay());act.Clear();for(int i=0;i<NT;i++)if(i<n)act.Add(T[i]);else T[i].Gor(false);
  foreach(var r in RV)if(r.on)act.Add(r);if(COP.on)act.Add(COP);foreach(var u in POL)if(u.on)act.Add(u);foreach(var u in BLK)if(u.on)act.Add(u);if(!mn)foreach(var a in ARZ)act.Add(a);
  if(P.s>jamE+200){jamS=P.s+1400+R()*2200;jamE=jamS+120+R()*130;}bool gece=tmN;int hv=HV;
  sr.Clear();katilan.Clear();foreach(var o in act){int i=sr.Count;sr.Add(o);while(i>0&&sr[i-1].s>o.s){sr[i]=sr[i-1];i--;}sr[i]=o;if(o.bag!=null&&o.bag.tip==0&&o.u>o.bag.len-25&&o.hit<=0&&!o.dead)katilan.Add(o);}for(int i=0;i<sr.Count;i++)sr[i].si=i;
  for(int ai=0;ai<act.Count;ai++){var t=act[ai];float d=t.s-P.s;if(t.arz&&t.hit<=0&&!t.dead){t.v=0;bool g=Gorunur(d);t.Gor(g);if(g){t.t.localPosition=new Vector3(t.x,0,d);t.t.localRotation=Depo.Y(t.rot);t.bk.enabled=(int)(this.t*2.4f)%2==0;t.Uzaklik(d,golge);}continue;}
   if(t.cu&&PolOzel(t,dt))continue;
   if(!t.r&&!t.arz&&(d<-95||d>460||t.s<P.s-400)){if(P.v>19||R()<.25f)Dogur(t,d<-95&&P.v>12?300:200,440);else Dogur(t,-90,-55);}
   if(t.hit>0){t.hit-=dt;t.x+=t.vx*dt;t.vx*=1-2*dt;t.rot+=t.rv*dt;t.v=Mathf.Max(0,t.v-(t.ay>0?3:9)*dt);Tumble(t,dt);t.s+=t.v*dt;float e=Mathf.Min(1.6f,Ext(t).x),lo=Yol.Sol(t.s)+e,hi=Yol.Sag(t.s)-e;if(t.bag!=null&&t.x>hi+1){lo=t.x-.4f;hi=t.x+.4f;}if(t.x<lo||t.x>hi){t.vx*=-.4f;t.rv*=.7f;}t.x=Cl(t.x,lo,hi);if(t.hit<=0&&t.ay>0)t.hit=.1f;if(t.hit<=0){t.hit=0;if(t.r&&!t.ku){if(!t.cu)t.rot=0;t.ln=Mathf.Clamp(Mathf.RoundToInt((t.x+5.1f)/3.4f),Yol.Ilk(t.s),Yol.Son(t.s));}else t.dead=true;}}
   else if(t.dead){t.v=0;Tumble(t,dt);}
   else if(!t.r){int e0=mn?1:0,m0=t.k=="moto"?1:0;Sur(t,dt,Mathf.Max(Yol.Ilk(t.s),Yol.Ilk(t.s+190)),Mathf.Min(Yol.Son(t.s),Yol.Son(t.s+190))-m0-e0);}
   else{float gap=99,lv=0;bool mo=t.k=="moto";for(int i=0;i<=act.Count;i++){float os,ox,ov,oL,ow;if(i<act.Count){var o=act[i];if(o==t)continue;os=o.s;if(os-t.s<=0||os-t.s>=90)continue;ox=o.x;ov=o.v;oL=o.L;ow=Ex(o);}else{if(!oy||t.cop||P.y>=1.2f)continue;os=P.s;ox=P.x;ov=P.v;oL=pvL;ow=pvw;}
     float g=os-t.s;if(g>0&&g<90&&Mathf.Abs(ox-t.x)<ow+t.w+(mo?.05f:.25f)){float q=g-(oL+t.L)/2;if(q<gap){gap=q;lv=ov;}}}
    float vt=t.vt*(t.r?1:HVK[hv]);if(Mathf.Abs(t.s-P.s)<260){float k_=Mathf.Abs(Yol.KX(t.s))*2*vt*vt/9.8f;if(k_>.08f)vt*=1-Mathf.Min(.28f,(k_-.08f)*.9f);}bool J=t.s>jamS&&t.s<jamE;if(J&&!t.r)vt=mo?18:10+t.ln;if(t.ps>0){t.ps-=dt;vt=2;}
    if(t.cu)vt=PolHiz(t);else if(t.cop)vt=Cl(P.v+Cl((P.s-t.s)*.28f,-9,15),6,72);else if(t.r){float df=t.s-P.s;vt=t.vt*(df>120?.86f:df<-120?1.14f:1)*(J?.75f:1);}
    // biten şeridi önceden boşalt
    int ilk_=Mathf.Max(Yol.Ilk(t.s),Yol.Ilk(t.s+150)),son_=Mathf.Min(Yol.Son(t.s),Yol.Son(t.s+150))-(mo?1:0)-(mn?1:0);if(t.off==0||mo)if(t.ln<ilk_||t.ln>son_){int l=t.ln<ilk_?t.ln+1:t.ln-1;if(LaneFree(t,Yol.LN[l]+t.off,4,2)||l==(t.ln<ilk_?Yol.Ilk(t.s):Yol.Son(t.s)-(mo?1:0))){t.ln=l;t.lc=Mathf.Max(t.lc,2);}else vt*=.7f;}
    if(t.sv>0){t.x+=t.svx*dt;t.rot=-t.svx*.05f;}float a=Cl((vt-t.v)*.9f,-5,t.r?7:2.6f),sf=2.5f+t.v*(t.r?.5f:.85f);if(gap<sf+Mathf.Max(0,(t.v-lv)*1.3f))a=Mathf.Min(a,Cl((lv-t.v)*1.6f-(sf-gap)*.7f,t.cu?-10.5f:t.r?-13:t.dk>this.t?0:hv==3||hv==1?-7:-10.5f,1));t.v=Mathf.Max(0,t.v+a*dt);t.br=a<-1.2f;
    t.lc-=dt*(gap<25?2.2f:1);if(t.lc<0||t.ask){int q0=R()<.5f?-1:1;bool ok=false;for(int j=0;j<2;j++){int l=t.ln+(j==0?q0:-q0);if(l<ilk_||l>son_)continue;if(LaneFree(t,Yol.LN[l]+t.off,t.r?9:12,t.r?5:t.k=="minibus"?3:9)){t.ln=l;ok=true;break;}}t.lc=t.r?.35f+R()*.5f:ok?5+R()*9:1.5f;if(t.r&&gap>40)t.lc=1;if(t.k=="minibus"&&!J&&R()<.18f&&t.ln==son_)t.ps=1.6f;t.ask=false;}
    if(FX(deli)&&!t.r&&R()<dt*.5f)t.lc=-1;float tx=t.sv>0?t.x:t.cu?PolX(t):t.cop&&Mathf.Abs(t.s-P.s)<26?P.x:Yol.LN[t.ln]+t.off,dx=tx-t.x,lv2=Cl(dx*1.6f,-1,1)*(t.r?4.6f:mo?2.6f:1.9f)*Mathf.Min(1,t.v/6);t.x=Cl(t.x+lv2*dt,Yol.Sol(t.s)+t.w,Yol.Sag(t.s)-t.w);t.rot=Le(t.rot,-lv2/Mathf.Max(8,t.v)*.9f,M1(dt*8));t.s+=t.v*dt;}
   {float q=t.s-P.s;bool g=Gorunur(q);t.Gor(g);if(g){t.t.localPosition=new Vector3(t.x,t.ay+t.yk+RollY(t.ra,t.fell?.2f:t.w,t.v_.r),q);t.t.localRotation=t.eg!=0?Depo.Y(t.rot)*Depo.X(t.eg)*Depo.Z(t.ra):Depo.Y(t.rot)*Depo.Z(t.ra);SinyalGor(t);t.bk.enabled=t.br||t.dead||gece||t.hit>0;t.Uzaklik(q,golge);t.Don(t.fell?0:t.v,dt);}if(t.dead&&R()<dt*3&&q<150)Puff(t.x,1,t.s-t.L*.4f,C_duman,(R()-.5f)*2,1.2f,0,1.3f,.7f,1.5f);}}
  ChainTick(dt);
  KolBesle(dt);KarsiSur(dt);YanTrafik(dt);
  foreach(var o in MB){o.s+=o.v*dt;float k=o.s-P.s;if(k<-120)o.s=P.s+430+R()*150;if(k>620)o.s=P.s-110;k=o.s-P.s;bool g=Gorunur(k-10)&&Yol.Metrobus(o.s-14)&&Yol.Metrobus(o.s)&&Yol.Metrobus(o.s+14);o.Gor(g);if(g){o.t.localPosition=new Vector3(o.x,0,k);o.Uzaklik(k,false);o.Don(o.v,dt);}}}
 /* ---------- hasar ---------- */
 Deb Debris(Mesh g,Color? boya,float h,float x,float y,float s,float yaw,float vx,float vy,float vs){Deb d=DB[di++%DB.Length];for(int i=0;i<8&&d.on&&(d.rdr||d.surucu);i++)d=DB[di++%DB.Length];d.on=true;d.rdr=d.wk=d.surucu=false;d.l=14;d.h=h;d.x=x;d.y=Mathf.Max(h,y);d.s=s;d.vx=vx;d.vy=vy;d.vs=vs;d.ax=(R()-.5f)*14;d.ay=(R()-.5f)*9;d.az=(R()-.5f)*14;d.kc=.35f;d.rx=d.rz=0;d.ry=yaw;d.mf.sharedMesh=g;d.mr.enabled=true;T[0].Boya(d.mr,boya??Color.white);return d;}
 void Fly(AracModel v,int i,Color c,float x,float y,float s,float yaw,float hiz,float dx,float dz){var(m,o,h)=v.Kopuk(i);float cs=Mathf.Cos(yaw),sn=Mathf.Sin(yaw),oz=-o.z,px=o.x*cs+oz*sn,pz_=oz*cs-o.x*sn;Debris(m,c,h,x+px,y+o.y,s-pz_,yaw,dx*(2+R()*4)+(R()-.5f)*3,2.5f+R()*4.5f,hiz*(.75f+R()*.35f)-dz*(1+R()*3));}
 static readonly Dictionary<char,(string k,float t)[]> ORD=new(){
  {'F',new[]{("kf",3f),("fb",4f),("gf",9f),("hood",7f),("mL",12f),("mR",12f),("dL",19f),("dR",19f),("ust",15f),("rack",16f)}},{'B',new[]{("kr",3f),("rb",3.5f),("gr",7f),("boot",7f),("sp",6f),("bL",6f),("bR",8f),("kutu",3f),("ust",14f),("w1r",15f),("w-1r",17f),("rack",15f)}},
  {'L',new[]{("kL",3f),("mL",2.5f),("dL",5.5f),("fb",11f),("w-1f",15f),("ust",13f)}},{'R',new[]{("kR",3f),("mR",2.5f),("dR",5.5f),("rb",11f),("w1r",15f),("ust",13f)}}};
 // darbe yönü (Unity ekseninde)
 static Vector3 Yon(char c)=>c=='F'?new Vector3(0,0,-1):c=='B'?new Vector3(0,0,1):c=='L'?Vector3.right:Vector3.left;
 static Vector3 HitPt(char c,float w,float H,float off,float ht=.62f)=>c=='F'?new Vector3(Cl(off,-w*.8f,w*.8f),ht,H):c=='B'?new Vector3(Cl(off,-w*.8f,w*.8f),ht,-H):new Vector3(c=='L'?-w:w,ht+.1f,-Cl(off,-H*.7f,H*.7f));
 void Glassy(float x,float y,float s,float v,int n){for(int i=0;i<n;i++)Puff(x+(R()-.5f),y,s+(R()-.5f),i%3>0?C_cam:C_cam2,(R()-.5f)*7,1+R()*4,v*(.7f+R()*.4f),.9f,.05f+R()*.05f);}
 public Govde pGov;
 void PParcala(){if(pGov==null){pGov=new Govde(pv);pCore.sharedMesh=pGov.m;}}
 void LoseP(string k){int i=pv.Par(k);if(i<0||pGov!=null&&!pGov.var[i])return;PParcala();pGov.var[i]=false;pGov.Kur();float dx=k.EndsWith("L")?-1:k.EndsWith("R")?1:0,dz=k is"fb"or"hood"or"gf"?-.4f:dx!=0?0:.6f;if(k is"gf"or"gr"){Glassy(P.x,1.1f,P.s+(k=="gf"?1:-1),P.v,16);Ses.Gurultu(.3f,5200,.35f);}else Fly(pv,i,pRenk,P.x,0,P.s,P.yaw,P.v,dx,dz);}
 void SmashP(float d,char side,float off){if(!D.hasar)return;PParcala();pGov.Ez(HitPt(side,pvw/pvk,pvL/2/pvk,off),Yon(side)+new Vector3(0,-.12f,0),.75f+Mathf.Min(1.1f,d*.05f),Mathf.Min(.55f,.05f+d*.021f));pGov.Kur();foreach(var(k,t)in ORD[side])if(d>t*(P.hp<.5f?.75f:1)&&R()<.8f)LoseP(k);}
 public void SmashT(Arac t,float d,char side,float off=0){if(mode=="kaos"&&st==Durum.Oyun&&d>=3&&t.s-P.s<200){int v=Mathf.RoundToInt(d*(t.L>7?64:t.L>5?44:30)*(t.ay>0?1.6f:1)*(1+.2f*(t.ch!=null?t.ch.n:0)));sc+=v;hur++;Ev("hurda");if(v>480)Pop("Hurda!","₺"+F(v));}
  if(t.v_.moto&&d>1.2f&&!t.r)MotoDrop(t,d);if(!D.hasar||d<3||Mathf.Abs(t.s-P.s)>230)return;t.Parcala();var m=t.v_;var dv=Yon(side);t.gov.Ez(HitPt(side,t.w,t.L/2,off,m.r>2?.9f:.62f),dv+new Vector3(0,-.1f,0),(m.r>2?1.1f:.8f)+Mathf.Min(1.2f,d*.05f),Mathf.Min(.6f,.06f+d*.024f));
  foreach(var(k,q)in ORD[side]){int i=m.Par(k);if(i<0||!t.gov.var[i]||d<q||R()>.85f)continue;t.gov.var[i]=false;if(k is"gr"or"gf")Glassy(t.x,1.1f,t.s,t.v,10);else Fly(m,i,t.renk,t.x,0,t.s,t.rot,t.v+d*.3f,-dv.x,dv.z*.5f);}t.gov.Kur();
  if(m.kasa&&side=='B'&&d>7&&!t.kz){t.kz=true;Say("Karpuzlar yola döküldü!",2);for(int i=0;i<9;i++)Debris(Depo.Diger["karpuz"],null,.2f,t.x+(R()-.5f)*1.6f,1.4f+R(),t.s-t.L/2,0,(R()-.5f)*5,1+R()*3,t.v*.8f+R()*5);}}
 void DebTick(float dt){foreach(var d in DB){if(!d.on)continue;if(d.rdr&&RiderWalk(d,dt))continue;d.l-=dt;d.vy-=13*GR*dt;d.x+=d.vx*dt;d.y+=d.vy*dt;d.s+=d.vs*dt;d.rx+=d.ax*dt;d.ry+=d.ay*dt;d.rz+=d.az*dt;
   if(d.y<d.h){d.y=d.h;if(d.vy<-1.6f){if(Mathf.Abs(d.vs)>6&&R()<.8f)Puff(d.x,.08f,d.s,C_kiv,(R()-.5f)*2,1.6f,d.vs*.6f,.28f,.07f);d.vy*=-.4f;d.ax*=.6f;d.az*=.6f;d.vx*=.75f;d.vs*=.8f;}else{d.vy=0;float k=Mathf.Max(0,1-2.2f*dt),q=Mathf.Max(0,1-7*dt);d.vs*=k;d.vx*=k;d.ax*=q;d.ay*=k;d.az*=q;if(d.h<.2f){d.rx=Le(d.rx,Mathf.Round(d.rx/Mathf.PI)*Mathf.PI,1-q);d.rz=Le(d.rz,Mathf.Round(d.rz/Mathf.PI)*Mathf.PI,1-q);}}}
   if((d.x<Yol.Sol(d.s)&&d.vx<0||d.x>Yol.Sag(d.s)&&d.vx>0)&&d.y<1)d.vx*=-.5f;d.kc-=dt;if(d.kc<0&&!d.rdr&&!d.surucu&&st==Durum.Oyun&&d.y<.9f&&Mathf.Abs(d.x-P.x)<pvw+.25f&&Mathf.Abs(d.s-P.s)<pvL/2+.3f&&P.v>4){d.kc=.5f;d.vs=P.v*1.15f;d.vy=2+R()*4;d.vx=(d.x-P.x)*5+(R()-.5f)*4;d.ax=(R()-.5f)*16;d.az=(R()-.5f)*16;Ses.Gurultu(.16f,1500,.12f);}
   float z=d.s-P.s;if(d.l<0||z<-70||z>400){d.Kapat();continue;}d.t.localPosition=new Vector3(d.x,d.y,z);d.t.localRotation=Depo.X(d.rx)*Depo.Y(d.ry)*Depo.Z(d.rz);}}
 void Launch(Arac t,float d){if(t.fell||d<12||t.r||t.L>7||!D.hasar)return;t.vy=2.2f+d*.13f;t.rr=(R()<.5f?-1:1)*(2.2f+R()*d*.14f);}
 void Tumble(Arac t,float dt){if(t.fell){t.vy-=14*GR*dt;t.ay=Mathf.Max(0,t.ay+t.vy*dt);if(t.ay<=0)t.vy=0;t.ra=Le(t.ra,t.fs*1.42f,M1(dt*6));if(t.v>4&&R()<dt*30)Puff(t.x,.08f,t.s,C_kiv,(R()-.5f)*2,1.6f,t.v*.6f,.28f,.07f);return;}
  if(t.vy!=0||t.ay>0){t.vy-=14*GR*dt;t.ay+=t.vy*dt;if(t.ay<=0){t.ay=0;if(t.vy<-3){t.vy*=-.3f;t.rr*=.7f;Ses.Gurultu(.3f,700,.25f);for(int i=0;i<4;i++)Puff(t.x,.2f,t.s,C_kiv,(R()-.5f)*2,2,t.v,.3f,.09f);}else t.vy=0;}}if(t.ay>0)t.ra+=t.rr*dt;else t.ra=Le(t.ra,Mathf.Round(t.ra/Mathf.PI)*Mathf.PI,M1(dt*5));}
 /* trafikteki motorcu düşer, sonra kalkıp kenara yürür */
 void MotoDrop(Arac t,float d){var v=t.v_;if(t.fell||!v.moto)return;t.fell=true;t.fs=(t.vx!=0?t.vx:R()-.5f)>0?-1:1;t.dead=false;t.hit=Mathf.Max(t.hit,1.5f+d*.04f);t.rv=Cl(t.rv,-1.6f,1.6f)+(R()-.5f);int i=v.Par("rd");if(i<0||t.gov!=null&&!t.gov.var[i])return;t.Parcala();t.gov.var[i]=false;t.gov.Kur();var(m,o,_)=v.Kopuk(i);var q=Debris(m,t.renk,.24f,t.x,o.y,t.s+.1f,t.rot,t.vx*.6f+(R()-.5f)*2.5f-t.fs*1.2f,2+Mathf.Min(4.5f,d*.2f),t.v+Mathf.Min(8,d*.3f));q.ax=-4-R()*5;q.ay=(R()-.5f)*3;q.az=(R()-.5f)*2;q.rdr=true;q.l=17;if(t.s-P.s<120&&t.s>P.s-30&&R()<.6f)Say(Sec(new[]{"Motorcu düştü!","Kaskı varmış, kalkıyor.","Motorcu yerde, dikkat!"}),1.6f);}
 bool RiderWalk(Deb d,float dt){if(!d.wk){if(d.l<13.4f&&Mathf.Abs(d.vs)<1.2f&&d.y<=d.h+.02f){d.wk=true;d.mf.sharedMesh=Depo.Diger["yuruyen"];d.wt=0;d.gx=d.x>0?Yol.Sag(d.s)-.2f:Yol.Sol(d.s)+.35f;}else return false;}d.wt+=dt;d.l-=dt;float u=M1(d.wt/.7f),dx=d.gx-d.x;bool go=d.wt>1.1f&&Mathf.Abs(dx)>.08f;if(go)d.x+=Sg(dx)*1.9f*dt;d.ry=go?(dx>0?-1.57f:1.57f):Le(d.ry,Mathf.PI*.85f,dt*3);d.t.localRotation=Depo.Y(d.ry)*Depo.X(Le(-1.45f,0,u*u*(3-2*u)))*Depo.Z(go?Mathf.Sin(d.wt*9)*.05f:0);float q=d.s-P.s;if(d.l<0||q<-60){d.Kapat();return true;}d.t.localPosition=new Vector3(d.x,go?Mathf.Abs(Mathf.Sin(d.wt*9))*.045f:0,q);return true;}
 /* ---------- zincirleme kaza ---------- */
 static float Kg(Arac t)=>Tablo.Kutle.TryGetValue(t.k??"",out var v)?v:1.3f;float PlKG()=>(P.b.Moto?.3f:Tablo.Kutle.TryGetValue(P.b.tip,out var v)?v:1.4f)*(FX(dev)?6:1);
 Zincir Link(Arac a,Arac b,bool pl_=false){var c=a?.ch??b?.ch;if(c==null||t-c.t>7)c=new Zincir{n=pl_?1:0,t=t,pl=pl_};if(pl_)c.pl=true;for(int i=0;i<2;i++){var q=i==0?a:b;if(q!=null&&c.m.Add(q)){c.n++;q.ch=c;}}c.t=t;if(c.pl)chMax=Mathf.Max(chMax,c.n);
  float d=(a??b).s-P.s;if(c.n>2&&c.n>c.sh&&d>-60&&d<260){c.sh=c.n;if(c.pl){int p=70*c.n;sc+=p;Pop("Zincirleme ×"+c.n,"+"+F(p));Ses.Ding(360+c.n*60,540+c.n*60);Ev("zincir",c.n,true);if(c.n==4&&D.yavas)slow=Mathf.Max(slow,.7f);}else if(st==Durum.Oyun)Say(d>70?$"İleride {c.n} araçlık zincirleme kaza! Yavaşla":$"{c.n} araç birbirine girdi!",2);}return c;}
 void Bump2(Arac a,Arac b){if(a.ay>1.3f||b.ay>1.3f)return;Vector2 ea=Ext(a),eb=Ext(b);float dx=b.x-a.x,ds=b.s-a.s,px=ea.x+eb.x-Mathf.Abs(dx),pz_=ea.y+eb.y-Mathf.Abs(ds);if(px<=.04f||pz_<=.04f)return;
  float ma=a.arz&&a.hit<=0&&!a.dead?Kg(a)*1.3f:Kg(a),mb=b.arz&&b.hit<=0&&!b.dead?Kg(b)*1.3f:Kg(b),M=ma+mb;bool side=px<pz_*.55f;float sg=side?(dx>0?1:-1):ds>0?1:-1;
  if(side){a.x-=sg*px*mb/M;b.x+=sg*px*ma/M;}else{a.s-=sg*pz_*mb/M;b.s+=sg*pz_*ma/M;}
  float rel=side?(a.vx-b.vx)*sg:(a.v-b.v)*sg;if(rel<1)return;float j=1.18f*rel/(1/ma+1/mb);if(side){a.vx-=sg*j/ma;b.vx+=sg*j/mb;}else{a.v=Mathf.Max(0,a.v-sg*j/ma);b.v=Mathf.Max(0,b.v+sg*j/mb);}
  float d=rel+Mathf.Abs(a.v-b.v)*(side?.25f:0);if(d<2.2f||(a.cdn>t&&b.cdn>t))return;a.cdn=b.cdn=t+.22f;float da=d*mb/M*1.5f,db=d*ma/M*1.5f;
  if(Mathf.Abs(a.s-P.s)<260){SmashT(a,Mathf.Min(26,da),side?(sg>0?'R':'L'):sg>0?'F':'B',side?-ds*.5f:dx*.5f);SmashT(b,Mathf.Min(26,db),side?(sg>0?'L':'R'):sg>0?'B':'F',side?ds*.5f:-dx*.5f);float X=(a.x+b.x)/2,S=(a.s+b.s)/2;for(int i=0;i<6+d*.4f;i++)Puff(X+(R()-.5f),.5f,S,i%2>0?C_sari:Color.white,(R()-.5f)*8,1.5f+R()*3.5f,(a.v+b.v)/2+(R()-.5f)*6,.45f,.1f);Puff(X,.6f,S,C_toz,(R()-.5f)*2,1.2f,a.v*.6f,.9f,.7f,1.8f);float q=Cl(1-Mathf.Abs(a.s-P.s)/170,0,1);if(q>.05f){Ses.Gurultu(.5f*q*M1(d/9),800,.4f);Ses.Gurultu(.2f*q,4300,.25f);}}
  for(int i=0;i<2;i++){Arac c=i==0?a:b,o=i==0?b:a;float e=i==0?da:db;if(c.r){if(e>4){c.hit=.7f;c.rv=0;}continue;}if(e<3.2f&&c.hit<=0&&!c.dead&&!c.v_.moto){c.ps=2+R()*2.5f;c.lc=4;continue;}c.dead=false;c.hit=Mathf.Max(c.hit,Mathf.Min(2.6f,.7f+e*.11f));float of=side?-(o.s-c.s)*sg*(i==0?1:-1):o.x-c.x;c.rv=Cl(c.rv+Cl(of,-1.6f,1.6f)*e*.11f*(side?.5f:sg*(i==0?-1:1))+(R()-.5f)*e*.09f,-5,5)/Mathf.Max(1,Kg(c)/2.2f);if(!side&&c.vx==0)c.vx=(R()-.5f)*e*.3f;if(e>12&&Kg(c)<3&&R()<.6f)Launch(c,e);}
  Link(a,b);float us_=Mathf.Max(a.s,b.s);foreach(var q in act)if(!q.r&&!q.arz&&q.hit<=0&&!q.dead&&q.dk==0&&q.s<us_&&us_-q.s<85&&R()<.2f)q.dk=t+.7f+R()*.9f;}
 void ChainTick(float dt){int n=act.Count;for(int i=0;i<n;i++){var a=act[i];bool fa=a.hit>0||a.dead;for(int k=i+1;k<n;k++){var b=act[k];if(!fa&&!(b.hit>0||b.dead)&&a.dk==0&&b.dk==0&&a.sv==0&&b.sv==0)continue;float ds=b.s-a.s;if(ds>14||ds<-14)continue;Bump2(a,b);}}
  foreach(var q in act){if(q.dk!=0&&q.dk<t-1.5f)q.dk=0;if(q.sv>0)q.sv=Mathf.Max(0,q.sv-dt);if(q.dead&&q.ch!=null&&q.ch.n>3&&Mathf.Abs(q.s-P.s)<180&&q.s%7<2&&R()<dt*9)Puff(q.x,1.1f,q.s+q.L*.3f,R()<.5f?C_alev:C_kara,(R()-.5f)*2,2.4f,0,.9f,.7f,1.6f);}
  if(st!=Durum.Oyun||cd>0)return;
  if(mode!="yaris"&&(chT-=dt*(HV>0?1.5f:1))<0){var c=act.FindAll(q=>!q.r&&!q.arz&&q.bag==null&&q.hit<=0&&!q.dead&&q.dg==0&&q.s-P.s>95&&q.s-P.s<260&&q.v>11&&q.k!="moto");var h=c.Find(q=>c.Exists(o=>o!=q&&q.s-o.s>4&&q.s-o.s<42&&Mathf.Abs(o.ln-q.ln)<2));if(h!=null){chT=50+R()*60;var y=c.Find(o=>o!=h&&Mathf.Abs(o.ln-h.ln)==1&&Mathf.Abs(o.s-h.s)<9);if(y!=null){h.sv=1.6f;h.svx=Sg(y.x-h.x)*4.2f;}else{h.ps=2.6f;h.br=true;}foreach(var o in c)if(o!=h&&h.s-o.s>0&&h.s-o.s<60&&R()<.75f)o.dk=t+1.1f+R()*.8f;}else chT=3;}
  // dört şerit birden kapanırsa çekici birini kenara alsın
  if((lg-=dt)<0){lg=.5f;var w=act.FindAll(q=>q.dead&&(q.bag==null||q.x<Yol.Sag(q.s))&&q.s-P.s>-5&&q.s-P.s<420);foreach(var q in w){var nr=w.FindAll(o=>Mathf.Abs(o.s-q.s)<17);if(Array.TrueForAll(Yol.LN,x=>x<Yol.LN[Yol.Ilk(q.s)]-.1f||x>Yol.LN[Yol.Son(q.s)]+.1f||nr.Exists(o=>Mathf.Abs(o.x-x)<Ext(o).x+1.05f))){nr.RemoveAll(o=>o.tow>0);if(nr.Count>0){nr.Sort((a,b)=>Kg(a).CompareTo(Kg(b)));nr[0].tow=1;break;}}}}
  foreach(var q in act)if(q.tow>0&&q.dead){float g=q.x>0?Yol.Sag(q.s)-1.05f:Yol.Sol(q.s)+.9f;q.x+=Cl(g-q.x,-1,1)*3.2f*dt;q.rot=Le(q.rot,Mathf.Round(q.rot/Mathf.PI)*Mathf.PI,dt);}}
 float lg;
}
}
