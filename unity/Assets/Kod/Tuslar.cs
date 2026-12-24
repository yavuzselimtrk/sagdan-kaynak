using System;using System.Collections.Generic;using UnityEngine;using UnityEngine.EventSystems;using UnityEngine.UI;
namespace SK{
/// <summary>Oyuncunun kendi yerleştirdiği tuş: yer güvenli alanın oranı, dikey ve yatay ekran ayrı.</summary>
[Serializable]public class TusYer{public string k;public bool d;public float x,y,o=1;}
/// <summary>Sürüş butonları: çizimleri, dokunma, direksiyon simidi ve buton düzenleme sayfası.</summary>
public partial class Arayuz{
 public Sprite SDaire=>sDaire;public Sprite SHalka=>sHalka;
 /* ---------- buton çizimleri: ışığı sol üstten alan, kabartmalı küçük resimler ---------- */
 readonly Dictionary<string,Sprite> cizim=new();
 delegate Color Boya(float x,float y);
 Sprite Resim(string ad,int w,int h,Func<Boya> f){if(cizim.TryGetValue(ad,out var s))return s;var b=f();var t=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=2};var p=new Color32[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)p[y*w+x]=b(x+.5f-w/2f,y+.5f-h/2f);t.SetPixels32(p);t.Apply(true,true);return cizim[ad]=Sprite.Create(t,new Rect(0,0,w,h),Vector2.one/2,100);}
 static float Kt(float x,float y,float a,float b,float r){float qx=Mathf.Abs(x)-a+r,qy=Mathf.Abs(y)-b+r;return Mathf.Sqrt(Mathf.Max(qx,0)*Mathf.Max(qx,0)+Mathf.Max(qy,0)*Mathf.Max(qy,0))+Mathf.Min(Mathf.Max(qx,qy),0)-r;}
 static float Ad(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
 static Color Ust(Color a,Color b,float k){k*=b.a;float o=k+a.a*(1-k);if(o<=0)return Color.clear;var c=(b*k+a*(a.a*(1-k)))/o;c.a=o;return c;}
 static float Gr(float x,float y){float s=Mathf.Sin(x*127.1f+y*311.7f)*43758.5f;return s-Mathf.Floor(s);}
 /// <summary>Yuvarlak düğme: fırçalanmış metal çerçeve, içe çukur koyu yüz.</summary>
 Sprite Yuvarlak(string ad,Color yuz,float saydam)=>Resim(ad,256,256,()=>(x,y)=>{float r=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x),isk=(y-x*.55f)/(r+.01f)/1.14f;var c=new Color(0,0,0,.42f*Ad(127,112,r));/* gölge */
  if(r<119){float m=.52f+.26f*Mathf.Cos(a*2-1.9f)+.10f*Mathf.Cos(a*5+.6f)+(Gr(Mathf.Floor(r),3)-.5f)*.05f;float kab=Mathf.Cos(Mathf.InverseLerp(119,104,r)*Mathf.PI);m+=kab*isk*.26f;c=Ust(c,new Color(m,m*1.01f,m*1.03f),Ad(119.5f,117.5f,r));}
  if(r<105){float q=r/104,cuk=-isk*q*q*.20f,l=.78f+cuk+.10f*(1-q);var f=yuz*l;f.a=saydam+(1-saydam)*Ad(.78f,1,q);c=Ust(c,new Color(.03f,.03f,.035f),Ad(105,103.5f,r));c=Color.Lerp(c,f,Ad(102.5f,100.5f,r));float pr=Ad(98,60,Mathf.Sqrt(x*x+(y-58)*(y-58)*3.4f))*.16f;c+=new Color(pr,pr,pr,pr*.3f);}return c;});
 /// <summary>Pedal: delikli fırçalanmış alüminyum gövde, üstünde kauçuk tırtıllar.</summary>
 Sprite Pedal(string ad,int w,int h,Color iz)=>Resim(ad,w,h,()=>{float A=w/2f-9,B=h/2f-9;return(x,y)=>{float d=Kt(x,y,A*(1-.05f*y/B),B,26);var c=new Color(0,0,0,.45f*Ad(9,-6,Kt(x+1,y+4,A,B,28)));if(d>1)return c;
  float m=.60f+.10f*Mathf.Sin(y*.011f+1)+(Gr(Mathf.Floor(y),7)-.5f)*.07f+(Gr(Mathf.Floor(y*.5f),Mathf.Floor(x*.03f))-.5f)*.04f,kn=Ad(-9,0,d);m+=kn*Mathf.Clamp(y/B*.35f-x/A*.12f,-.34f,.34f);var g=new Color(m,m*1.01f,m*1.03f);c=Ust(c,g,Ad(1,-1,d));
  // kauçuk tırtıl satırları
  float ad_=34,yy=y+ad_/2*(Mathf.FloorToInt(2*B/ad_)%2),n=Mathf.Round(yy/ad_),sy=yy-n*ad_;bool ic=Mathf.Abs(y-sy)<B-26;if(ic){float k=Kt(x,sy,A-20,10.5f,10);if(k<4){c=Color.Lerp(c,new Color(.16f,.16f,.17f),Ad(4,1,k)*.75f);float ku=.13f+Mathf.Clamp(sy/10.5f,-1,1)*.075f+(Gr(x,y)-.5f)*.03f+.05f*Ad(-2,-5,Mathf.Abs(Mathf.Repeat(x,22)-11)-11+6);c=Color.Lerp(c,new Color(ku+iz.r*.10f,ku+iz.g*.10f,ku+iz.b*.10f),Ad(.8f,-.8f,k));}}
  // alt kenarda renkli şerit: gaz yeşil, fren kırmızı
  float al=Kt(x,y+B-11,A-22,5f,4);c=Color.Lerp(c,iz,Ad(1,-1,al));c.a=Mathf.Max(c.a,Ad(1,-1,d));return c;};});
 Sprite SimitS()=>Resim("simit",384,384,()=>(x,y)=>{float r=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x);var c=new Color(0,0,0,.35f*Ad(17,6,Mathf.Abs(r-164)));float isk=(y-x*.4f)/(r+.01f)/1.08f;
  float kol=Mathf.Min(Kt(Mathf.Abs(x)-90,y+2-Mathf.Abs(x)*.03f,76,17,10),Kt(x,y+92,19,72,10));if(kol<1){float m=.22f+Mathf.Clamp(y/20f,-.6f,.6f)*.03f;c=Ust(c,new Color(m,m,m*1.04f),Ad(1,-1,kol));}
  float g=Kt(x,y+4,66,52,30);if(g<1){float m=.15f+.10f*Ad(-12,0,g)*isk+.03f*(y/50f);c=Ust(c,new Color(m,m,m*1.05f),Ad(1,-1,g));float l=Mathf.Sqrt(x*x+(y+4)*(y+4));c=Color.Lerp(c,new Color(.74f,.76f,.79f),Ad(17,15,l)*Ad(11,13,l));}
  float t=Mathf.Abs(r-164);if(t<20){float q=(r-164)/19f,m=.13f+.13f*Mathf.Sqrt(Mathf.Max(0,1-q*q))*(.55f+.45f*isk)+.05f*Mathf.Clamp(q*isk,-1,1)+(Gr(x,y)-.5f)*.02f;float dik_=Ad(1.6f,.3f,Mathf.Abs(r-151))*Ad(.2f,.6f,Mathf.Sin(a*150));var rk=new Color(m,m,m*1.03f)+new Color(.35f,.08f,.08f)*dik_;c=Ust(c,rk,Ad(19.5f,17.8f,t));if(y>0&&Mathf.Abs(x)<8)c=Color.Lerp(c,new Color(.8f,.14f,.16f),Ad(18,16,t)*.9f);}return c;});
 Sprite Simge(string s)=>Resim("s_"+s,128,128,()=>(x,y)=>{float d=99;switch(s){
   case"ok":{float e=Mathf.Abs(y);d=Mathf.Max(Mathf.Abs(x+e*.62f-22)*.85f-11,e-46);break;}
   case"kamera":d=Mathf.Min(Mathf.Max(Kt(x+6,y,46,31,9),-(Mathf.Abs(Mathf.Sqrt((x+6)*(x+6)+y*y)-17)-4.5f)),Mathf.Max(Kt(x-48,y,14,20,3),Mathf.Abs(y)-(x-32)*.55f-6));d=Mathf.Min(d,Kt(x+22,y-34,15,7,4));break;
   case"korna":d=Mathf.Min(Mathf.Max(Mathf.Abs(y)-(8+Mathf.Max(0,x+16)*.62f),Mathf.Max(-46-x,x-16)),Kt(x+38,y,11,15,5));for(int i=0;i<2;i++){float r=Mathf.Sqrt((x-8)*(x-8)+y*y);d=Mathf.Min(d,Mathf.Max(Mathf.Abs(r-28-i*17)-4.2f,Mathf.Abs(y)-(x-8)*.9f));}break;
   case"teker":{float r=Mathf.Sqrt((x+22)*(x+22)+(y+24)*(y+24));d=Mathf.Min(Mathf.Abs(r-24)-6,r-6);float r2=Mathf.Sqrt((x-26)*(x-26)+(y-16)*(y-16));d=Mathf.Min(d,Mathf.Min(Mathf.Abs(r2-24)-6,r2-6));d=Mathf.Min(d,Kt((x*.77f+y*.64f),(-x*.64f+y*.77f)-2,34,5,4));break;}
   case"elfreni":{float r=Mathf.Sqrt(x*x+y*y);d=Mathf.Abs(r-33)-4.2f;d=Mathf.Min(d,Mathf.Max(Mathf.Abs(r-51)-4.2f,26-Mathf.Abs(x)));/* ((P)) */d=Mathf.Min(d,Kt(x+8,y,3.8f,19,1));float q=Mathf.Sqrt((x-1)*(x-1)+(y-9)*(y-9));d=Mathf.Min(d,x>1?Mathf.Abs(q-7.5f)-3.6f:Mathf.Max(Mathf.Min(Mathf.Abs(y-16.5f),Mathf.Abs(y-1.5f))-3.6f,Mathf.Abs(x+4)-6));break;}
   case"yildiz":{float a=Mathf.Atan2(x,y),r=Mathf.Sqrt(x*x+y*y),q=Mathf.Abs(Mathf.Repeat(a+Mathf.PI/5,Mathf.PI*.4f)-Mathf.PI/5);d=(r*Mathf.Cos(q)-26)*.6f+r*Mathf.Sin(q)*.82f-6;break;}}
  return new Color(1,1,1,Ad(1.2f,-1.2f,d));});
 /* ---------- yerleşim ---------- */
 class TusT{public string k,ad;public float x,y,w,h;public Action<bool> f;public bool tek;}
 class Ts{public string k;public Rect r;public Vector2 o;public Action<bool> f;public RectTransform t;public Image i;public bool on,tek,simit,pedal;}
 readonly List<Ts> tus=new();const int KAM_N=6;static readonly int[] KSIRA={0,1,5,2,3,4};
 public static string KamAd(int i,bool moto)=>i==5&&moto?"Sürücü gözü":Oyun.KAM[Mathf.Clamp(i,0,KAM_N-1)];
 // araç içinde hız ve turbo zaten gösterge panelinde: ekrandaki kopyaları gizlenir, iç ayna açıkta kalır
 readonly List<GameObject> icG=new();bool icV;void IcTopla(int a){icG.Clear();icV=false;for(int i=a;i<hudK.childCount;i++)icG.Add(hudK.GetChild(i).gameObject);}public void IcGoster(bool ic){if(ic==icV||!hudK)return;icV=ic;foreach(var g in icG)if(g)g.SetActive(!ic);}
 void KamDegis(){int i=Array.IndexOf(KSIRA,D.kamera);D.kamera=KSIRA[(i+1)%KAM_N];Soyle(KamAd(D.kamera,G.pv!=null&&G.pv.moto)+" görüşü");if(G)G.sayT=1.2f;}
 /// <summary>Varsayılan yerler. x,y sol üst köşe. Kamera, parmakların durduğu yerden uzakta, ekranın üst kısmındadır.</summary>
 List<TusT> Tuslar(bool moto){var K=G.K;var l=new List<TusT>();float d=dik?86:82,a=10,sx=dik?12:24,yb=H-d-10;void E(string k,string ad,float x,float y,float w,float h,Action<bool> f,bool tek=false)=>l.Add(new TusT{k=k,ad=ad,x=x,y=y,w=w,h=h,f=f,tek=tek});
  float ky=yb;if(D.kontrol==0){E("sol","Sola",sx,yb,d,d,v=>K.left=v);E("sag","Sağa",sx+d+a,yb,d,d,v=>K.right=v);}else if(D.kontrol==2){float s=dik?164:158;E("simit","Direksiyon",sx-4,H-s-8,s,s,null);ky=H-s-8;}else ky=H-10+a;
  E("korna","Korna",sx,ky-a-56,56,56,v=>K.horn=v);
  if(dik)E("kamera","Kamera",W-60,162,50,50,v=>{if(v)KamDegis();},true);else E("kamera","Kamera",160,8,50,50,v=>{if(v)KamDegis();},true);
  float gw=dik?76:80,gh=dik?124:112,gx=W-10-gw;E("gaz","Gaz",gx,H-gh-8,gw,gh,v=>K.up=v);float fw=dik?84:92,fh=dik?84:80;E("fren","Fren",gx-a-fw,H-fh-8,fw,fh,v=>K.down=v);E("turbo","Turbo",gx+gw/2-32,H-gh-8-a-64,64,64,v=>K.boost=v);
  if(moto){E("teker","Ön kaldır",gx-a-fw/2-27,H-fh-8-a-54,54,54,v=>K.wh=v);E("yildiz","Hareket",gx-a-fw/2-27,H-fh-8-2*a-108,54,54,v=>K.trick=v);}else E("elfreni","El freni",gx-a-fw/2-33,H-fh-8-a-66,66,66,v=>K.el=v);
  foreach(var t in l){var y=D.tuslar.Find(q=>q.k==t.k&&q.d==dik);if(y==null)continue;float w=t.w*y.o,h=t.h*y.o;t.x=Mathf.Clamp(y.x*W-w/2,0,Mathf.Max(0,W-w));t.y=Mathf.Clamp(y.y*H-h/2,0,Mathf.Max(0,H-h));t.w=w;t.h=h;}return l;}
 Ts TusCiz(Transform u,TusT t){var c=Kutu(u,t.x+t.w/2,t.y+t.h/2,t.w,t.h,"Tuş "+t.k);c.pivot=Vector2.one/2;bool pd=t.k is"gaz"or"fren",sm=t.k=="simit";var i=c.gameObject.AddComponent<Image>();i.raycastTarget=false;Color beyaz=new(.95f,.96f,.98f);
  if(pd){i.sprite=t.k=="gaz"?Pedal("gaz"+(dik?1:0),240,Mathf.RoundToInt(240*t.h/t.w),Oyun.Hex("#22b573")):Pedal("fren"+(dik?1:0),276,Mathf.RoundToInt(276*t.h/t.w),Oyun.Hex("#e0302f"));}
  else if(sm)i.sprite=SimitS();else if(t.k=="turbo"){i.sprite=Yuvarlak("turbo",Oyun.Hex("#ff9d14"),1);var y=Yaz(c,t.w*.16f,t.h*.3f,t.w*.68f,t.h*.4f,"TURBO",Mathf.RoundToInt(t.w*.22f),INK_T,TextAnchor.MiddleCenter);Sigdir(y,6);}
  else{i.sprite=t.k=="elfreni"?Yuvarlak("kirmizi",Oyun.Hex("#b3231f"),.94f):Yuvarlak("koyu",Oyun.Hex("#2b3038"),.80f);float q=t.w*(t.k is"sol"or"sag"?.46f:t.k=="elfreni"?.62f:.48f);var s=Kutu(c,t.w/2,t.h/2,q,q,"simge");s.pivot=Vector2.one/2;var g=s.gameObject.AddComponent<Image>();g.raycastTarget=false;g.sprite=Simge(t.k is"sol"or"sag"?"ok":t.k);g.color=beyaz;if(t.k=="sol")s.localScale=new Vector3(-1,1,1);var gl=s.gameObject.AddComponent<Shadow>();gl.effectColor=new Color(0,0,0,.7f);gl.effectDistance=new Vector2(0,-1.5f);}
  c.gameObject.AddComponent<CanvasGroup>().alpha=Mathf.Clamp(D.tusSaydam,.25f,1);
  float p=sm?14:t.tek?0:7;return new Ts{k=t.k,f=t.f,t=c,i=i,tek=t.tek,simit=sm,pedal=pd,o=new Vector2(t.x+t.w/2,t.y+t.h/2),r=new Rect(t.x-p,t.y-p,t.w+2*p,t.h+2*p)};}
 static readonly Color INK_T=Oyun.Hex("#2a1600");
 void TusKur(){bool m=G.pv.moto;foreach(var t in Tuslar(m)){var s=TusCiz(hudK,t);
   // ekran kenarına yakın butonun dokunma alanı kenara kadar uzar
   if(!s.tek){float x0=s.r.xMin<34?-kSol-4:s.r.xMin,x1=s.r.xMax>W-20?W+kSag+4:s.r.xMax,y1=s.r.yMax>H-20?H+kAlt+4:s.r.yMax;s.r=Rect.MinMaxRect(x0,s.r.yMin,x1,y1);}tus.Add(s);}}
 void TusGor(Ts q){q.i.color=q.on?new Color(.72f,.72f,.74f):BEY;q.t.localScale=!q.on||q.simit?Vector3.one:q.pedal?new Vector3(.97f,.90f,1):Vector3.one*.92f;}
 /* ---------- çoklu dokunma ---------- */
 readonly Dictionary<int,Ts> parmak=new();readonly List<int> eskiP=new();float simA,simO;int simP=-1;
 Vector2 Yerel(Vector2 p)=>new(p.x/ol-gu.x/ol,(ek.y-p.y)/ol-(ek.y-gu.yMax)/ol);
 /// <summary>Kaydırılan parmak komşu butona geçebilir; "tek" butonlar (kamera) yalnız üstüne yeni basılınca çalışır.</summary>
 void Dokun(int id,Vector2 p,bool basla,bool bitti){if(bitti){parmak.Remove(id);if(simP==id)simP=-1;return;}var l=Yerel(p);parmak.TryGetValue(id,out var o);if(o!=null&&(o.simit||o.r.Contains(l))){if(o.simit)Cevir(l-o.o);return;}
  Ts b=null;float en=1e9f;foreach(var q in tus){if(!q.r.Contains(l)||q.tek&&!basla||q.simit&&!basla&&o!=null)continue;float u=(l-q.o).sqrMagnitude/(q.r.width*q.r.height);if(u<en){en=u;b=q;}}
  if(b!=null){parmak[id]=b;if(b.simit&&simP<0){simP=id;simO=Aci(l-b.o);}}else if(o!=null&&(o.tek||o.k is not("sol"or"sag")))parmak.Remove(id);}
 static float Aci(Vector2 v)=>Mathf.Atan2(v.x,-v.y)*Mathf.Rad2Deg;
 void Cevir(Vector2 v){if(v.sqrMagnitude<120)return;float a=Aci(v);simA=Mathf.Clamp(simA+Mathf.DeltaAngle(simO,a),-130,130);simO=a;}
 void Birak(){parmak.Clear();simP=-1;foreach(var q in tus)if(q.on){q.on=false;TusGor(q);q.f?.Invoke(false);}}
 static readonly (KeyCode,int)[] TS={(KeyCode.LeftArrow,0),(KeyCode.A,0),(KeyCode.RightArrow,1),(KeyCode.D,1),(KeyCode.UpArrow,2),(KeyCode.W,2),(KeyCode.DownArrow,3),(KeyCode.S,3),(KeyCode.Space,9),(KeyCode.LeftShift,4),(KeyCode.H,5),(KeyCode.F,6),(KeyCode.T,7),(KeyCode.B,8)};bool kl;
 public void Girdi(){var K=G.K;if(G.st!=Durum.Oyun||sayfa!="hud"){parmak.Clear();simA=0;simP=-1;return;}
  if(Input.touchCount>0||Input.touchSupported&&!Application.isEditor){for(int i=0;i<Input.touchCount;i++){var q=Input.GetTouch(i);Dokun(q.fingerId,q.position,q.phase==TouchPhase.Began,q.phase is TouchPhase.Ended or TouchPhase.Canceled);}
   // bitiş olayı kaçan parmak basılı kalmasın
   eskiP.Clear();foreach(int id in parmak.Keys){bool var_=false;for(int i=0;i<Input.touchCount;i++)if(Input.GetTouch(i).fingerId==id)var_=true;if(!var_)eskiP.Add(id);}foreach(int id in eskiP){parmak.Remove(id);if(simP==id)simP=-1;}}
  else if(Input.GetMouseButton(0))Dokun(99,Input.mousePosition,Input.GetMouseButtonDown(0),false);else Dokun(99,default,false,true);
  foreach(var q in tus){bool on=false;foreach(var v in parmak.Values)if(v==q){on=true;break;}if(on!=q.on){q.on=on;TusGor(q);q.f?.Invoke(on);if(sayfa!="hud"||tus.Count==0)return;}if(q.simit){if(!on)simA=Mathf.MoveTowards(simA,0,Time.unscaledDeltaTime*520);q.t.localRotation=Quaternion.Euler(0,0,-simA);}}
  if(D.kontrol==1&&!Application.isEditor){float e=Input.acceleration.x;K.dir=Mathf.Abs(e)<.035f?0:Mathf.Clamp((e-Mathf.Sign(e)*.035f)*2.6f,-1,1);}else if(D.kontrol==2){float e=simA/85;K.dir=Mathf.Abs(e)<.03f?0:Mathf.Clamp(e,-1,1);}else K.dir=0;
  if(Input.anyKey||kl){bool[] b=new bool[10];bool h=false;foreach(var(k,n)in TS)if(Input.GetKey(k)){b[n]=true;h=true;}if(h||kl){K.left=b[0];K.right=b[1];K.up=b[2];K.down=b[3];K.boost=b[4];K.horn=b[5];K.wh=b[6];K.trick=b[7];K.back=b[8];K.el=b[9];}kl=h;if(Input.GetKeyDown(KeyCode.C))KamDegis();}}
 /* ---------- butonları düzenle ---------- */
 string duzDon="ayar",duzS="gaz";public void DuzenAc(string don){duzDon=don;Goster("duzen");}
 public void DuzenKapat(){Kayit.Yaz();Goster(duzDon);}
 TusYer Yer(TusT t){var y=D.tuslar.Find(q=>q.k==t.k&&q.d==dik);if(y==null){y=new TusYer{k=t.k,d=dik,x=(t.x+t.w/2)/W,y=(t.y+t.h/2)/H};D.tuslar.Add(y);}return y;}
 void DuzenS(){bool m=G.pv!=null&&G.pv.moto;var p=Zem(sayfaK,-kSol,-kUst,W+kSol+kSag,H+kUst+kAlt,new Color(.04f,.06f,.08f,.62f),null,0,true);var l=Tuslar(m);if(!l.Exists(t=>t.k==duzS))duzS=l[0].k;var cer=new Dictionary<string,Image>();var grup=new List<CanvasGroup>();Text uy=null,ad=null;RectTransform kart=null;
  // oyundaki sabit göstergelerin yeri soluk kutularla görünür
  var sabit=new List<Rect>{new(10,8,dik?150:140,dik?72:58),new(W-150,8,140,50),new(W-84,66,74,88)};foreach(var r in sabit)Zem(sayfaK,r.x,r.y,r.width,r.height,new Color(1,1,1,.10f),null,8);
  string Cakis(){var r=l.ConvertAll(t=>(t,new Rect(t.x+4,t.y+4,t.w-8,t.h-8)));foreach(var c in cer)c.Value.color=c.Key==duzS?SAR:new Color(1,1,1,.35f);string s=null;for(int i=0;i<r.Count;i++){for(int j=i+1;j<r.Count;j++)if(r[i].Item2.Overlaps(r[j].Item2)){cer[r[i].t.k].color=cer[r[j].t.k].color=KIR;s??=r[i].t.ad+" ile "+r[j].t.ad+" üst üste geliyor.";}foreach(var q in sabit)if(r[i].Item2.Overlaps(q)){cer[r[i].t.k].color=KIR;s??=r[i].t.ad+" göstergenin üstüne geliyor.";}}return s;}
  void Tazele(){string s=Cakis();if(uy){uy.text=s??(dik?"Dikey":"Yatay")+" ekran için sürükle. Diğer yön ayrı kaydedilir.";uy.color=s!=null?KIR:SO;}if(ad)ad.text=l.Find(t=>t.k==duzS).ad+" boyu";}
  float w=Mathf.Min(300,W-24),h=dik?206:176;/* kart ortada durur, butonlar üstünden sürüklenebilir */kart=Zem(sayfaK,(W-w)/2,dik?H*.30f:Mathf.Max(62,(H-h)*.36f),w,h,PAN,null,12,true).rectTransform;var k=kart.transform;Yaz(k,14,6,w-28,28,"Butonları düzenle",17,YZ);uy=Yaz(k,14,32,w-28,20,"",12,SO,TextAnchor.MiddleLeft,false);Sigdir(uy,8);
  var sc=l.Find(t=>t.k==duzS);float so=D.tuslar.Find(q=>q.k==duzS&&q.d==dik)?.o??1;ad=Yaz(k,14,54,84,36,sc.ad+" boyu",14,YZ);Sigdir(ad);Surgu(k,104,54,w-120,Mathf.InverseLerp(.7f,1.6f,so),v=>{var t=l.Find(q=>q.k==duzS);var y=Yer(t);float o=Mathf.Lerp(.7f,1.6f,v),q_=o/y.o;y.o=o;float cx=t.x+t.w/2,cy=t.y+t.h/2;t.w*=q_;t.h*=q_;t.x=Mathf.Clamp(cx-t.w/2,0,W-t.w);t.y=Mathf.Clamp(cy-t.h/2,0,H-t.h);y.x=(t.x+t.w/2)/W;y.y=(t.y+t.h/2)/H;var c=cer[t.k].rectTransform.parent as RectTransform;c.localScale=Vector3.one*(o/tabanO[t.k]);c.anchoredPosition=new Vector2(t.x+t.w/2,-(t.y+t.h/2));Tazele();});
  Yaz(k,14,90,84,36,"Görünürlük",14,YZ);Surgu(k,104,90,w-120,Mathf.InverseLerp(.25f,1,D.tusSaydam),v=>{D.tusSaydam=Mathf.Lerp(.25f,1,v);foreach(var g in grup)g.alpha=D.tusSaydam;});
  float by=h-46,bw=(w-36)/2;Dgm(k,12,by,bw,36,"Sıfırla",14,ZEM,INK,()=>{D.tuslar.RemoveAll(q=>q.d==dik);D.tusSaydam=.95f;Kayit.Yaz();Yenile();});Dgm(k,24+bw,by,bw,36,"Tamam",14,OTO,BEY,DuzenKapat);
  tabanO.Clear();foreach(var t0 in l){var t=t0;var s=TusCiz(sayfaK,t);tabanO[t.k]=D.tuslar.Find(q=>q.k==t.k&&q.d==dik)?.o??1;grup.Add(s.t.GetComponent<CanvasGroup>());s.i.raycastTarget=true;var c=Zem(s.t,-4,-4,t.w+8,t.h+8,BEY,sCer);cer[t.k]=c;var e=s.t.gameObject.AddComponent<TusTasi>();
   e.basla=()=>{bool dg=duzS!=t.k;duzS=t.k;Tazele();return dg;};e.tasi=d=>{var y=Yer(t);t.x=Mathf.Clamp(t.x+d.x/ol,0,W-t.w);t.y=Mathf.Clamp(t.y-d.y/ol,0,H-t.h);y.x=(t.x+t.w/2)/W;y.y=(t.y+t.h/2)/H;s.t.anchoredPosition=new Vector2(t.x+t.w/2,-(t.y+t.h/2));Tazele();};e.bitti=dg=>{Kayit.Yaz();if(dg)Yenile();};}
  Tazele();}
 readonly Dictionary<string,float> tabanO=new();
}
public class TusTasi:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler{public Func<bool> basla;public Action<Vector2> tasi;public Action<bool> bitti;bool dg;public void OnPointerDown(PointerEventData e){dg=basla();transform.SetAsLastSibling();}public void OnDrag(PointerEventData e)=>tasi(e.delta);public void OnPointerUp(PointerEventData e)=>bitti(dg);}
}
