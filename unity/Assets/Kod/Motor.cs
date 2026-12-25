using UnityEngine;
namespace SK{
public class Akro{public float f,fv,su,w,hf,sd,top,su_t,w_t,hs,ss,lt=-9,bo,dn=-9,n_,sq;public int fd,md;public bool air,pk,wn;public string lb="";}
/// <summary>Motosiklet: yatış, tek teker, akrobasi ve düşme.</summary>
public partial class Oyun{
 public Akro TR_=new();float mbr=1,mus_,kt,ks,wt,wtT,wp_;bool fww,kd;int ws=1;Deb rdD;public MeshRenderer pSurucu;
 void MotoSifirla(){TR_=new Akro();P.wh=P.whv=P.ln=P.lv=P.dv=P.dvv=P.la=P.lr=P.fw=P.fall=0;yt=default;salla=0;mbr=1;mus_=kt=0;kd=false;wt=wtMax=0;if(pSurucu)pSurucu.enabled=pv!=null&&pv.moto;if(rdD!=null){rdD.Kapat();rdD=null;}}
 void TrFail(string s){Pop(s);TR_=new Akro();Crash(12,null,P.vx>0?'R':'L');}
 Yatis yt;float salla;
 bool MotoYatis(float dt,bool gas,bool bo,bool air,float v_,float ac,float gr,float cap){float Lm=pv.lm,wet=Le(1,mu,.8f),lw=Cl((v_-2)/5,0,1);
  yt.la=P.la;yt.lr=P.lr;yt.vx=P.vx;yt.Adim(dt,new Yatis.Girdi{st=K.dir!=0?K.dir:(K.right?1:0)-(K.left?1:0),v=v_,viraj=ac,cevik=gr*(1-.4f*TR_.hf),sinir=cap,lm=Lm,ag=pv.ag,sol=Mathf.Max(0,P.x-Yol.Sol(P.s)-pvw-.3f),sag=Mathf.Max(0,Yol.Sag(P.s)-pvw-.3f-P.x),tek=P.wh>.25f,hava=air});
  P.la=yt.la;P.lr=yt.lr;P.vx=yt.vx;P.ax=yt.ax;float al_=Mathf.Abs(P.la),aL=9.8f*Mathf.Tan(P.la)*(air?.1f:1);
  // arka kayarken motor burnunun gösterdiği yana da sürüklenir
  if(P.sl>.02f)P.vx+=(Mathf.Sin(-P.sy)*v_*.3f*P.sl-P.vx)*1.6f*P.sl*lw*dt;P.x+=P.vx*dt;mbr=1-.35f*al_/Lm;
  float lat=Mathf.Abs(aL)/cap;if(lat>.84f)lat=.84f+(lat-.84f)*.3f;float lon=(K.down?.42f*M1(v_/6):gas||bo?(P.gr<2?.30f:.10f)*Mathf.Min(1.3f,P.a/12)+(bo?.10f:0):0)/wet;mus_=air?0:Mathf.Sqrt(lat*lat+lon*lon);if(v_>8&&!air){float q=M1(lat);P.v-=q*q*1.1f*dt;}
  if(K.down&&mus_>1.1f&&al_>.26f&&v_>7&&!air){P.fw+=dt;if(!fww){fww=true;Say("Ön teker kayıyor, freni bırak!",1.2f);}if(P.fw>.95f&&!FX(olmez)){P.fw=0;Pop("Ön teker kaydı!");Crash(9,null,P.la>0?'R':'L');if(st!=Durum.Oyun)return false;}}else{P.fw=Mathf.Max(0,P.fw-dt*2);if(!K.down)fww=false;}
  if(al_>Lm*.93f&&v_>9&&!air){float sg=Sg(P.la);if(R()<dt*55)Puff(P.x+sg*.42f,.08f,P.s-.1f,C_kiv,sg*(1+R()*2),1+R()*1.6f,v_*.65f,.28f,.07f);kt+=dt;string m=P.b.mt;if((ks-=dt)<0){ks=.11f;Ses.Gurultu(.09f,m=="chopper"?900:1500,.13f);}if(kt>.45f&&!kd){kd=true;int q=Mathf.RoundToInt(150+v_*6);sc+=q;Pop(m is"sport"or"naked"?"Dizini sürttün!":m=="chopper"?"Basamak sürtüyor!":"Pedal sürtüyor!","+"+q);P.bo=Mathf.Min(1,P.bo+.08f);}}else if(al_<Lm*.5f){kt=0;kd=false;}
  sq=!air&&mus_>1.02f&&HV!=1&&HV!=3;if(sq&&v_>9){if(R()<dt*18)Puff(P.x,.12f,P.s+(K.down?.6f:-.6f),C_acik,(R()-.5f)*2,.5f,v_*.3f,.5f,.22f,1.2f);}return true;}
 void MotoFall(float d,char side){if(!pv.moto||P.fall>0)return;P.fall=P.hp<=0?9:1.9f;yt=default;salla=0;P.fs=side=='L'?1:side=='R'?-1:R()<.5f?-1:1;P.wh=P.whv=wt=0;if(pSurucu.enabled){pSurucu.enabled=false;surucuOrta??=OrtaMesh(pv);var q=Debris(surucuOrta,Montaj.KaskRenk(P.b,Gorunus(P.b.k)),.24f,P.x,1.15f+P.y,P.s-.1f,P.yaw,(R()-.5f)*3-P.fs*1.5f,2.5f+Mathf.Min(4,d*.16f),P.v+Mathf.Min(9,d*.35f));q.surucu=true;q.ax=-5-R()*5;q.ay=(R()-.5f)*3;q.az=(R()-.5f)*2;rdD=q;}
  for(int i=0;i<10;i++)Puff(P.x,.2f,P.s,C_sari,(R()-.5f)*6,1+R()*3,P.v*.7f,.6f,.1f);Ses.Gurultu(.5f,1800,.6f);if(P.hp>0)Pop("Düştün!","Kaskın sağ olsun");}
 Mesh surucuOrta;static Mesh OrtaMesh(AracModel v)=>v.surucuH.Ortala(out _,out _).Kur();
 void TrTick(float dt){var R_=TR_;bool air=P.y>.05f,k_=K.trick,up=k_&&!R_.pk;R_.pk=k_;if(up){R_.md=t-R_.lt<.4f&&!air?2:1;R_.lt=t;}float Go(float a,float b,float w)=>Le(a,b,M1(dt*w));
  if(air){if(!R_.air){R_.air=true;R_.f=R_.fv=0;R_.fd=0;R_.su_t=R_.w_t=0;R_.wn=false;}float g=15*GR,left=(P.vy+Mathf.Sqrt(Mathf.Max(0,P.vy*P.vy+2*g*P.y)))/g;
   if(K.wh&&R_.fd==0){if(left>6.2832f/9.2f)R_.fd=K.down?-1:1;else if(!R_.wn){R_.wn=true;Say("Takla için daha hızlı gir",1.1f);}}
   if(R_.fd!=0){float a=Mathf.Abs(R_.f),turn=Mathf.Floor((a+.02f)/6.2832f),rem=6.2832f*(turn+1)-a;if(a>6.2f&&(!K.wh||left<.75f)){R_.fv=0;R_.f=R_.fd*Mathf.Round(a/6.2832f)*6.2832f;}else R_.fv=Le(R_.fv,Cl(rem/Mathf.Max(.12f,left-.1f),5.8f,9.6f),M1(dt*12));R_.f+=R_.fd*R_.fv*dt;}
   bool bk=left<.32f;R_.su=Go(R_.su,k_&&!bk?1:0,bk?14:8);R_.w=Go(R_.w,!k_&&!bk&&R_.fd==0?P.st*1.05f:0,bk?13:6);if(R_.su>.6f)R_.su_t+=dt;if(Mathf.Abs(R_.w)>.5f)R_.w_t+=dt;R_.hf=Go(R_.hf,0,8);R_.sd=Go(R_.sd,0,8);}
  else{if(R_.air){R_.air=false;float a=Mathf.Abs(R_.f),er;int n=Mathf.RoundToInt(a/6.2832f),d=R_.fd;er=Mathf.Abs(a-n*6.2832f);R_.f=R_.fv=0;R_.fd=0;if(!FX(olmez)&&er>1.5f){TrFail("Takla tamamlanmadı!");return;}
    string L="";int c=0,p=0;void Ekle(string s){L+=(c++>0?" + ":"")+s;}if(n>0){Ekle((n>1?n+"x ":"")+(d>0?"Geri takla":"Öne takla"));p+=(d>0?1200:1500)*n*n;}if(R_.su_t>.18f){Ekle("Süpermen");p+=Mathf.RoundToInt(500+R_.su_t*900);}if(R_.w_t>.18f){Ekle("Savurma");p+=Mathf.RoundToInt(300+R_.w_t*700);}
    if(c>0){p*=c;sc+=p;P.bo=Mathf.Min(1,P.bo+.3f);Pop(L,"+"+F(p),1.7f);R_.dn=t;Ses.Ding(660,880,1100);Ev("akro",c);shake=Mathf.Max(shake,.3f);}R_.w=0;}
   bool ok=k_&&P.v>6&&!K.down&&Mathf.Abs(P.la)<.62f;R_.su=Go(R_.su,0,10);R_.w=Go(R_.w,0,10);R_.hf=Go(R_.hf,ok?1:0,7);R_.sd=Go(R_.sd,ok&&R_.md==2?1:0,5);
   if(ok&&R_.hf>.6f){R_.hs+=dt;float q=(R_.sd>.5f?85:48)*(P.wh>.24f?2.2f:1)*(1+Mathf.Min(2,R_.hs*.15f));R_.ss+=q*dt;R_.lb=R_.sd>.5f?"Ayakta sürüş":P.wh>.24f?"Tek teker, eller serbest":"Eller serbest";if(R_.hs>.8f&&(R_.n_+=dt)>.1f){R_.n_=0;Pop(R_.lb,F1(R_.hs)+" sn",.5f);}}
   else if(R_.hs>0&&R_.hf<.5f){if(R_.hs>1){int p=Mathf.RoundToInt(R_.ss);sc+=p;Pop(R_.lb,"+"+F(p));Ses.Ding(620,830);Ev("akro");}R_.hs=R_.ss=0;}
   if(P.v<2.5f&&K.down&&(K.up||K.boost)){R_.bo+=dt;foreach(var w in pWheels)if(!w.f)w.a+=dt*42;if(R()<dt*20){int s_=R()<.5f?-1:1;Puff(P.x+s_*.25f,.12f,P.s-pv.wz,C_acik,s_*(1.4f+R()*2.2f),.35f+R()*.5f,-.4f,.9f,.2f,1.1f);}P.vx*=.8f;if(R_.bo>.8f){R_.n_+=dt;sc+=dt*60;if(R_.n_>.1f){R_.n_=0;Pop("Lastik yakma",F1(R_.bo)+" sn",.5f);}}}else if(R_.bo>0){if(R_.bo>1.5f)Ev("akro");R_.bo=0;}}}
 void MotoPlay(float dt,bool gas){if(P.fall>0){P.fall-=dt;P.vx*=Mathf.Max(0,1-3*dt);P.v=Mathf.Max(0,P.v-5*dt);if(P.v>3&&R()<dt*45)Puff(P.x-P.fs*.4f,.1f,P.s-.2f,C_kiv,(R()-.5f)*2,1.8f,P.v*.6f,.3f,.08f);if(P.fall<=0&&P.hp>0){P.fall=0;P.la=P.lr=P.sl=P.sy=P.yr=0;P.inv=2.2f;pSurucu.enabled=true;if(rdD!=null){rdD.Kapat();rdD=null;}Say("Hadi devam, motor sağlam!",1.5f);}return;}
  TrTick(dt);if(st!=Durum.Oyun||P.fall>0)return;float T_=P.wh,a;bool air=P.y>.05f,lift=K.wh&&!air&&P.v>2.5f,stop=lift&&K.down&&P.v>5;
  if(stop||T_<-.01f){a=stop&&T_>-.78f?-9*(1-Mathf.Max(0,-T_)/.95f):6.5f;P.whv+=a*dt;P.whv*=1-2.2f*dt;P.wh+=P.whv*dt;if(!stop&&P.wh>=0){P.wh=P.whv=0;Ses.Gurultu(.2f,300,.15f);}}
  else{float G_=4.6f*Mathf.Cos(Mathf.Min(1.5f,T_*1.2f));a=lift&&!K.down?((gas?.74f:.52f)+Mathf.Sin(t*2.3f)*.03f-T_)*24-P.whv*5.5f:-G_*(T_>0||lift?1:0)-(K.down&&T_>0?11:0);if(!lift&&gas&&P.gr==0&&P.v>4&&P.v<14&&!air)a+=T_<.13f?5.2f:0;P.whv+=a*dt;P.whv*=1-1.9f*dt;P.wh+=P.whv*dt;if(P.wh<=0){if(P.whv<-1.1f&&!air){Ses.Gurultu(.28f,260,.2f);shake=Mathf.Max(shake,.22f);}P.wh=0;P.whv=Mathf.Max(0,P.whv);}if(P.wh>.98f){P.wh=.98f;P.whv=Mathf.Min(0,P.whv);}}
  bool on=Mathf.Abs(P.wh)>.24f&&!air&&P.v>3;if(on){wt+=dt;wtT=.35f;ws=P.wh>0?1:-1;sc+=dt*(40+P.v*3)*(1+wt*.12f);P.bo=Mathf.Min(1,P.bo+dt*.05f);if(wt>1&&(wp_+=dt)>.1f){wp_=0;Pop(ws>0?"Tek teker":"Arka kaldırma",F1(wt)+" sn",.5f);}}
  else if(wt>0&&(wtT-=dt)<0){if(wt>1){int p=Mathf.RoundToInt(wt*wt*45);sc+=p;Pop(wt>6?"Sirk mi burası!":ws>0?"Temiz indi":"Arka indi",F1(wt)+" sn  +"+F(p));if(ws>0)Ev("teker",Mathf.Round(wt*10)/10,true);Ses.Ding(660,880);wtMax=Mathf.Max(wtMax,wt);}wt=0;}}
 float egil;AracModel gidM;Vector3 gidY,gidE;static Vector3 GidonYeri(AracModel m){float xm=0;foreach(var q in m.par[0].p)if(q.y>.8f)xm=Mathf.Max(xm,q.x);Vector3 u=default;int n=0;foreach(var q in m.par[0].p)if(q.y>.8f&&q.x>xm-.025f){u+=q;n++;}return n==0?new Vector3(0,1,.4f):new Vector3(0,u.y/n,u.z/n);}
 static Vector3 AyakYeri(AracModel m){var p=m.surucuH.p;float y=9,z=0;int n=0;foreach(var q in p)y=Mathf.Min(y,q.y);foreach(var q in p)if(q.y<y+.08f){z+=q.z;n++;}return new Vector3(0,y,n>0?z/n:0);}
 void MotoPoz(float dt){if(!pv.moto)return;bool f=P.fall>0,run=st==Durum.Oyun;salla=Mathf.Max(0,salla-dt*1.5f);float sal=run?salla*salla:0;float tg=st==Durum.Menu?.055f:run&&P.v<1.3f&&!f?.06f:f?P.fs*1.42f:run?-P.la-yt.kol*.09f*M1(P.v/12)+Mathf.Sin(t*21)*.07f*sal:0,h=Mathf.Min(dt,.034f),w=f?9:run?26:6.6f;P.lv+=((tg-P.ln)*w*w-P.lv*w*1.7f)*h;P.ln=Cl(P.ln+P.lv*h,-1.5f,1.5f);float d_=run&&P.wh==0&&P.y<.05f?Cl(acc*.0042f,-.068f,.036f):0;P.dvv+=((d_-P.dv)*130-P.dvv*14)*h;P.dv+=P.dvv*h;
  float a=P.wh+(P.y>.05f?P.pi:0),s=Mathf.Sin(a),c=Mathf.Cos(a),z=a>=0?pv.wz:-pv.wz,F_=TR_.f,W=TR_.w;plB.localRotation=Depo.Z(P.ln-W*.6f)*Depo.X(a+F_+P.dv)*Depo.Y(-W*.95f);float up=z*s,bk=z-z*c-.72f*Mathf.Sin(F_),L=P.ln;plB.localPosition=new Vector3(-Mathf.Sin(L)*up,Mathf.Cos(L)*up+.72f*(1-Mathf.Cos(F_))+(f?.2f:0)+(P.v>3&&!f?Mathf.Sin(P.s*1.3f)*.004f:0),-bk);
  foreach(var q in pWheels){float z3=-q.z;q.h.localPosition=new Vector3(0,pv.wr+z3*P.dv,q.z);if(q.f){/* yatmak için gidon önce ters yöne itilir */float T_=-P.st*Le(.32f,.035f,M1(P.v/12))+(run&&!f?P.lr*.030f*M1(P.v/12)+Mathf.Sin(t*42)*.16f*sal:0)+P.ln*.05f*(P.v<25?1:.4f);q.yon=Le(q.yon,T_,M1(dt*16));q.h.localRotation=Depo.Y(q.yon);}}
  // sürücü yatışa ve hareketlere göre konum değiştirir
  if(pSurucu){float ins=run&&!f?Cl(-P.ln*1.2f,-1,1):0,su=run?TR_.su:0,sd=run?TR_.sd:0;bool gz=run&&!f&&(K.up||K.boost||D.otoGaz)&&!K.down;
   // hızlanınca siperin arkasına eğilir, frende doğrulur; virajda kalça içeri sarkar. Eller gidonda, ayaklar basamakta kalsın diye gövde bu ikisinden geçen eksende döner
   egil=Le(egil,gz?M1(Mathf.Max(0,P.v-16)/26):run&&K.down&&P.v>5?-.8f:0,M1(dt*4.5f));if(gidM!=pv){gidM=pv;gidY=GidonYeri(pv);gidE=(gidY-AyakYeri(pv)).normalized;}float ser=1-su;var don=Quaternion.AngleAxis(-ins*9f*ser,gidE)*Depo.X(-.045f*egil*ser);
   pSurucu.transform.localPosition=gidY-don*gidY+don*new Vector3(ins*.03f,su*.36f+sd*.34f-.018f*Mathf.Max(0,egil)*ser,su*-.55f);pSurucu.transform.localRotation=don*Depo.X(su*-1.05f-Mathf.Max(0,P.wh)*.1f);}
  if(altGolge){altGolge.localScale=new Vector3(1+Mathf.Abs(P.ln)*1.2f,1,1);altGolge.localPosition=new Vector3(-P.ln*.5f,0,0);}}
}
}
