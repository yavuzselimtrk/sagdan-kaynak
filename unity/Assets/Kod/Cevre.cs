using System;using System.Collections.Generic;using UnityEngine;using static SK.Insa;
namespace SK{
/// <summary>Gerçek harita verisinden 40 metrelik yol parçaları kurar: yol, karşı yön, metrobüs, binalar, yan yollar, üst geçitler, köprü ve tünel.</summary>
public class Cevre{
 readonly Insa b=new();readonly int c,i0;readonly float s0;System.Random r;readonly List<Bina> bn=new();readonly List<YanYol> yy=new();readonly List<Vector4> dolu=new();
 static readonly Color32 BEYAZ=R(0xe9e9e4),ASF=R(0x4b4c50),ASF2=R(0x505156),BET=R(0xa9a69c),BET2=R(0x8f8d86),CELIK=R(0xaab2b7),KOYU=R(0x3a3f45),SARI=R(0xe8b923),KIRMIZI=R(0xc4242b),SUR=R(0x2b6d86),CAM=R(0x7fa3b2),LAMB=R(0xfff0cc);
 float Rn()=>(float)r.NextDouble();float Rn(float a,float b_)=>a+(b_-a)*Rn();
 Cevre(int c){this.c=c;i0=c*4;s0=c*40f;r=new System.Random(c*7919+13);}
 public static HamMesh Kur(int c){c%=Harita.Tot;if(c<0)c+=Harita.Tot;var q=new Cevre(c);q.Hepsi();return q.b.Bitir();}
 float L(int j)=>Harita.Sol(s0+j*10);float G(int j)=>Harita.Sag(s0+j*10);int Tr(int j)=>Harita.TurI(i0+j);
 bool Karsi(int j)=>Harita.KarsiI(i0+j)<0&&Harita.KarsiI(i0+j+1)<0;float KX(int j)=>Harita.KarsiI(i0+j);bool Mb(int j)=>(Harita.Bayrak(i0+j)&1)!=0&&Karsi(j)&&Tr(j)<2;
 static float KarsiSerit(int t)=>t==Harita.K15?5.6f:7.4f;
 void Hepsi(){Harita.CevreOku(c,bn,yy);bool tum=true;for(int j=0;j<4;j++)tum&=Tr(j)==Harita.TUNEL;
  for(int j=0;j<4;j++){int t=Tr(j);if(t==Harita.TUNEL)Tunel(j);else{AnaYol(j);if(t<3)Zemin(j);else Kopru(j,t);}if(t!=Harita.TUNEL&&Tr(j-1)==Harita.TUNEL)Portal(j*10,1);if(t==Harita.TUNEL&&Tr(j-1)!=Harita.TUNEL)Portal(j*10,-1);}
  Cizgiler();if(tum)return;foreach(var y in yy)YanYolCiz(y);foreach(var q in bn)BinaCiz(q);Lambalar();foreach(var n in Harita.Noktalar){float d=n.s-s0;if(d<-60||d>100)continue;if(n.k==2)Istasyon(d,n.s);if(d<0||d>=40)continue;if(n.k==1)Durak(d);else if(n.k==3)UstGecit(d,n.a,n.b);}
  Agaclar();}
 /* ---------- ana yol ---------- */
 void AnaYol(int j){float z0=j*10,z1=z0+10,l0=L(j)-.35f,l1=L(j+1)-.35f,g0=G(j)+.35f,g1=G(j+1)+.35f;int t=Tr(j),bay=Harita.Bayrak(i0+j);bool vi=t==Harita.VIYADUK;
  b.Dort(new(l0,0,z0),new(g0,0,z0),new(g1,0,z1),new(l1,0,z1),Vector3.up,vi||t>2?ASF2:ASF,ASFALT);
  // karşı yön
  if(Karsi(j)){float x0=KX(j),x1=KX(j+1),h=KarsiSerit(t);b.Dort(new(x0-h-1.6f,0,z0),new(x0+h,0,z0),new(x1+h,0,z1),new(x1-h-1.6f,0,z1),Vector3.up,ASF2,ASFALT);
   float o0=x0+h,o1=x1+h;
   if(Mb(j)){// metrobüs yolu: iki yön, ortada ada
    b.Dort(new(o0,-.02f,z0),new(l0,-.02f,z0),new(l1,-.02f,z1),new(o1,-.02f,z1),Vector3.up,R(0x5a5450),ASFALT);b.Yatay(-7.78f,-7.6f,z0,z1,.02f,SARI);b.Yatay(-11.1f,-10.95f,z0,z1,.02f,BEYAZ);b.Yatay(-14.2f,-14.05f,z0,z1,.02f,BEYAZ);
    b.Kutu(-12.55f,0,z0+5,2.3f,.22f,10,BET);Bariyer(-7.35f,-7.35f,z0,z1,1);if(o0<-18.4f)Bariyer(-17.85f,-17.85f,z0,z1,1);
    if(!IstasyonVar(s0+z0+5)){for(int k=0;k<2;k++)b.Kutu(-12.55f,.22f,z0+2.5f+k*5,.07f,1.25f,.07f,KOYU);b.Kutu(-12.55f,1.4f,z0+5,.05f,.06f,10,KOYU);b.Kutu(-12.55f,.6f,z0+5,.03f,.7f,10,R(0x6d7a70));}}
   else if(t<3&&!vi||(o0<l0-5&&t<3)){float gen=l0-o0;if(!vi){var ce=Kar(R(0x9a9385),R(0x6f8f46),Mathf.Clamp01(gen/9));b.Dort(new(o0,.12f,z0),new(l0,.12f,z0),new(l1,.12f,z1),new(o1,.12f,z1),Vector3.up,ce,gen>4?CIM:BETON);b.Dort(new(l0,0,z0),new(l1,0,z1),new(l1,.12f,z1),new(l0,.12f,z0),Vector3.right,BET);
     if(gen>3.2f){float xm=(o0+l0)/2;if(gen>7){if(H(i0+j)<.7f)Agac(xm+Rn(-1,1),.1f,z0+5,H(i0*3+j)<.5f?1:0,.8f);}for(int k=0;k<3;k++)b.Tac(new(xm+Rn(-.6f,.6f),.55f,z0+1.6f+k*3.4f),.75f,1.1f,Ton(R(0x55773a),Rn(.8f,1.15f)),i0*9+j*3+k,5);}}
     Bariyer(l0-.25f,l1-.25f,z0,z1,vi?1:0);Bariyer(o0+.25f,o1+.25f,z0,z1,vi?1:0);}
   else{b.Dort(new(o0,0,z0),new(l0,0,z0),new(l1,0,z1),new(o1,0,z1),Vector3.up,ASF2,ASFALT);if(t==Harita.KYSS){Demiryolu((o0+l0)/2,(o1+l1)/2,z0,z1);Bariyer(l0-.2f,l1-.2f,z0,z1,1);Bariyer(o0+.2f,o1+.2f,z0,z1,1);}else Bariyer((o0+l0)/2,(o1+l1)/2,z0,z1,t>2?0:1);}
   if((bay&4)==0||vi||t>2)Bariyer(x0-h-1.85f,x1-h-1.85f,z0,z1,vi?2:t>2?3:0);}
  else if((bay&4)==0||vi)Bariyer(l0-.25f,l1-.25f,z0,z1,vi||t>2?2:0);
  if((bay&2)==0||t>2)Bariyer(g0+.25f,g1+.25f,z0,z1,vi?2:t>2?3:0);}
 /// <summary>0: çelik otokorkuluk, 1: beton (New Jersey), 2: viyadük korkuluğu, 3: köprü korkuluğu.</summary>
 void Bariyer(float x0,float x1,float z0,float z1,int tip){if(tip==0){foreach(float s in new[]{-1f,1f}){float o=.09f*s;b.Dort(new(x0+o,.5f,z0),new(x1+o,.5f,z1),new(x1+o*1.9f,.66f,z1),new(x0+o*1.9f,.66f,z0),new(s,-.3f,0),CELIK,PARLAK);b.Dort(new(x0+o*1.9f,.66f,z0),new(x1+o*1.9f,.66f,z1),new(x1+o,.84f,z1),new(x0+o,.84f,z0),new(s,.3f,0),CELIK,PARLAK);}
   for(int k=0;k<3;k++){float u=(k+.5f)/3;b.Kutu(Mathf.Lerp(x0,x1,u),0,Mathf.Lerp(z0,z1,u),.09f,.8f,.12f,Ton(CELIK,.8f));}}
  else{float h=tip==1?.86f:.72f;foreach(float s in new[]{-1f,1f}){b.Dort(new(x0+.3f*s,0,z0),new(x1+.3f*s,0,z1),new(x1+.14f*s,.34f,z1),new(x0+.14f*s,.34f,z0),new(s,.5f,0),BET,BETON);b.Dort(new(x0+.14f*s,.34f,z0),new(x1+.14f*s,.34f,z1),new(x1+.09f*s,h,z1),new(x0+.09f*s,h,z0),new(s,.1f,0),BET,BETON);}b.Dort(new(x0-.09f,h,z0),new(x0+.09f,h,z0),new(x1+.09f,h,z1),new(x1-.09f,h,z1),Vector3.up,Ton(BET,1.08f));
   if(tip>1){b.Cubuk(new(x0,1.15f,z0),new(x1,1.15f,z1),.06f,.06f,4,CELIK,PARLAK);if(tip==3)b.Cubuk(new(x0,1.5f,z0),new(x1,1.5f,z1),.05f,.05f,4,CELIK,PARLAK);for(int k=0;k<2;k++){float u=(k+.5f)/2;b.Kutu(Mathf.Lerp(x0,x1,u),h,Mathf.Lerp(z0,z1,u),.08f,tip==3?.82f:.45f,.08f,CELIK);}}}}
 void Demiryolu(float x0,float x1,float z0,float z1){b.Dort(new(x0-4.4f,.03f,z0),new(x0+4.4f,.03f,z0),new(x1+4.4f,.03f,z1),new(x1-4.4f,.03f,z1),Vector3.up,R(0x77736b),BETON);foreach(float o in new[]{-2.9f,-1.45f,1.45f,2.9f})b.Dort(new(x0+o-.05f,.14f,z0),new(x0+o+.05f,.14f,z0),new(x1+o+.05f,.14f,z1),new(x1+o-.05f,.14f,z1),Vector3.up,CELIK,PARLAK);}
 void Cizgiler(){void Serit(float x0,float x1,float z0,float z1,float w,Color32 k)=>b.Dort(new(x0-w/2,.012f,z0),new(x0+w/2,.012f,z0),new(x1+w/2,.012f,z1),new(x1-w/2,.012f,z1),Vector3.up,k);
  for(int j=0;j<4;j++){float z0=j*10,z1=z0+10,s=s0+z0;int sr=Harita.Serit(s);Serit(L(j)+.32f,L(j+1)+.32f,z0,z1,.18f,BEYAZ);if(sr==2)Serit(3.72f,3.72f,z0,z1,.18f,BEYAZ);else Serit(6.98f,6.98f,z0,z1,.2f,BEYAZ);
   for(int k=sr>=4?0:1;k<(sr==2?2:3);k++){float x=-3.4f+k*3.4f;Serit(x,x,z0+1,z0+5,.15f,BEYAZ);}
   if(Karsi(j)){float a=KX(j),d=KX(j+1);int t=Tr(j),n=t==Harita.K15?2:3;float h=KarsiSerit(t);Serit(a+h-.4f,d+h-.4f,z0,z1,.18f,BEYAZ);Serit(a-h+.3f,d-h+.3f,z0,z1,.18f,BEYAZ);for(int k=0;k<n;k++){float o=n==2?-1.75f+k*3.5f:-3.4f+k*3.4f;Serit(a+o,d+o,z0+1,z0+5,.15f,BEYAZ);}}
   // emniyet şeridi ayrılma alanı taraması
   if((Harita.Bayrak(i0+j)&2)!=0&&sr>=3&&Tr(j)<2)for(int k=0;k<4;k++)b.Dort(new(7.3f,.012f,z0+k*2.5f),new(7.3f,.012f,z0+k*2.5f+.5f),new(9.6f,.012f,z0+k*2.5f+2),new(9.6f,.012f,z0+k*2.5f+1.5f),Vector3.up,BEYAZ);}}
 /* ---------- arazi ve deniz ---------- */
 float SolKen(int j)=>Karsi(j)||Harita.KarsiI(i0+j)<0?Harita.KarsiI(i0+j)-KarsiSerit(Tr(j))-2:L(j)-.7f;
 float Yuk(int i,int k){float h=Harita.Arazi(i,k);return Harita.Su(i,k)?Mathf.Min(h,-Harita.KotI(i)-1.6f):h;}
 /// <summary>Verilen noktadaki zemin yüksekliği (yol kotuna göre).</summary>
 float Yer(float x,float z){float q=Mathf.Clamp(z,0,39.99f)/10;int j=(int)q;return Mathf.Lerp(Yer1(j,x),Yer1(j+1,x),q-j);}
 float Yer1(int j,float x){int i=i0+j,t=Tr(j);if(t==0){float l=SolKen(j),g=G(j)+.7f;if(x>l&&x<g)return 0;if(x<l){float px=l,ph=0;for(int k=4;k>=0;k--){if(Harita.XT[k]>l-4)continue;float h=Yuk(i,k);if(x>=Harita.XT[k])return Mathf.Lerp(h,ph,(x-Harita.XT[k])/(px-Harita.XT[k]));px=Harita.XT[k];ph=h;}return ph;}
   {float px=g,ph=0;for(int k=5;k<10;k++){float h=Yuk(i,k);if(x<=Harita.XT[k])return Mathf.Lerp(ph,h,(x-px)/(Harita.XT[k]-px));px=Harita.XT[k];ph=h;}return ph;}}
  if(x<=-180)return Yuk(i,0);for(int k=0;k<9;k++)if(x<=Harita.XT[k+1])return Mathf.Lerp(Yuk(i,k),Yuk(i,k+1),(x-Harita.XT[k])/(Harita.XT[k+1]-Harita.XT[k]));return Yuk(i,9);}
 static readonly float[] AX={-420,-180,-110,-65,-38,-16,16,38,65,110,180,420};
 void Zemin(int j){float z0=j*10,z1=z0+10;int i=i0+j;bool vi=Tr(j)==Harita.VIYADUK,duz0=Tr(j)==0,duz1=Tr(j+1)==0;float yl=Harita.Yesil(i,0),yr=Harita.Yesil(i,1);
  Color32 Renk(float x,int k){float y=x<0?yl:yr,h=H(i*13+k*7);var sehir=Kar(R(0x9b958a),R(0x8b9268),h*.55f);return Kar(sehir,Kar(R(0x6e8a45),R(0x5d7a3c),h),Mathf.Clamp01(y*1.5f+(Mathf.Abs(x)<26?.35f:0)));}
  int Cins(float x)=>(x<0?yl:yr)>.22f||Mathf.Abs(x)<26?CIM:BETON;
  if(vi){Viyaduk(j);}
  float sl0=duz0?SolKen(j):-16,sl1=duz1?SolKen(j+1):-16,sg0=duz0?G(j)+.7f:16,sg1=duz1?G(j+1)+.7f:16;
  void Hucre(Vector3 a,Vector3 d,Vector3 e,Vector3 f,int k,bool su){float xm=(a.x+d.x)/2;if(su){float y=-Harita.KotI(i)-.35f,y1=-Harita.KotI(i+1)-.35f;b.Dort(new(a.x,y,a.z),new(d.x,y,d.z),new(e.x,y1,e.z),new(f.x,y1,f.z),Vector3.up,SUR,SU);if(a.y<y&&d.y<y&&e.y<y1&&f.y<y1)return;}b.Dort(a,d,e,f,Vector3.up,su?R(0x9a917c):Renk(xm,k),su?TAS:Cins(xm));}
  // sol taraf, içten dışa
  {Vector3 p0=new(sl0,0,z0),p1=new(sl1,0,z1);if(!duz0)p0.y=Yer1(j,-16);if(!duz1)p1.y=Yer1(j+1,-16);for(int k=5;k>=0;k--){float x=AX[k];float a=Mathf.Min(x,p0.x-.05f),d=Mathf.Min(x,p1.x-.05f);if(p0.x-x<4&&p1.x-x<4&&k>1)continue;var q0=new Vector3(a,k==0?Yer1(j,-180):Yer1(j,a),z0);var q1=new Vector3(d,k==0?Yer1(j+1,-180):Yer1(j+1,d),z1);bool su=SuV(i,k-1)||SuV(i,k)||SuV(i+1,k-1)||SuV(i+1,k);Hucre(q0,p0,p1,q1,k,su);p0=q0;p1=q1;}}
  {Vector3 p0=new(sg0,0,z0),p1=new(sg1,0,z1);if(!duz0)p0.y=Yer1(j,16);if(!duz1)p1.y=Yer1(j+1,16);for(int k=6;k<12;k++){float x=AX[k];float a=Mathf.Max(x,p0.x+.05f),d=Mathf.Max(x,p1.x+.05f);if(x-p0.x<4&&x-p1.x<4&&k<11)continue;var q0=new Vector3(a,k==11?Yer1(j,180):Yer1(j,a),z0);var q1=new Vector3(d,k==11?Yer1(j+1,180):Yer1(j+1,d),z1);bool su=SuV(i,k-2)||SuV(i,k-1)||SuV(i+1,k-2)||SuV(i+1,k-1);Hucre(p0,q0,q1,p1,k,su);p0=q0;p1=q1;}}
  if(!duz0||!duz1){// viyadük altı
   bool su=SuV(i,4)&&SuV(i,5);if(!duz0&&!duz1)Hucre(new(-16,Yer1(j,-16),z0),new(16,Yer1(j,16),z0),new(16,Yer1(j+1,16),z1),new(-16,Yer1(j+1,-16),z1),5,su);
   else{float za=duz0?z0:z1;float zb=duz0?z1:z0;int jb=duz0?j+1:j;float l=duz0?sl0:sl1,g=duz0?sg0:sg1;b.Dort(new(l,-.05f,za),new(g,-.05f,za),new(16,Yer1(jb,16),zb),new(-16,Yer1(jb,-16),zb),Vector3.up,BET2,BETON);}}
  else if(duz0){// yol kenarı bankı
   }}
 bool SuV(int i,int k)=>k>=0&&k<10&&Harita.Su(i,k);
 void Viyaduk(int j){float z0=j*10,z1=z0+10;void Tabla(float a0,float d0,float a1,float d1){const float h=1.5f;b.Dort(new(a0,-h,z0),new(a1,-h,z1),new(a1,.3f,z1),new(a0,.3f,z0),Vector3.left,BET,BETON);b.Dort(new(d0,-h,z0),new(d1,-h,z1),new(d1,.3f,z1),new(d0,.3f,z0),Vector3.right,BET,BETON);b.Dort(new(a0,-h,z0),new(d0,-h,z0),new(d1,-h,z1),new(a1,-h,z1),Vector3.down,BET2,BETON);
   if((i0+j)%4==0){float x=(a0+d0)/2,w=d0-a0,y=Yer1(j,x)-1;if(y<-3){b.Kutu(x,-h-1.2f,z0+5,w*.86f,1.2f,1.9f,BET,BETON,true);for(int k=0;k<(w>13?2:1);k++){float px=w>13?x+(k==0?-1:1)*w*.24f:x;b.Cubuk(new(px,y,z0+5),new(px,-h-1.1f,z0+5),1.05f,1.05f,8,BET,BETON);}}}}
  float l0=L(j)-.65f,l1=L(j+1)-.65f,g0=G(j)+.65f,g1=G(j+1)+.65f;if(Karsi(j)){float h=KarsiSerit(1),x0=KX(j),x1=KX(j+1);if(Mb(j)||x0+h>l0-4)Tabla(x0-h-2.2f,g0,x1-h-2.2f,g1);else{Tabla(l0,g0,l1,g1);Tabla(x0-h-2.2f,x0+h+.6f,x1-h-2.2f,x1+h+.6f);}}else Tabla(l0,g0,l1,g1);}
 /* ---------- yan yollar, köprülü kavşaklar ---------- */
 void YanYolCiz(YanYol y){int n=y.p.Length;var p=y.p;float w=y.w/2;Vector3 Y(int i){var a=p[Mathf.Max(0,i-1)];var d=p[Mathf.Min(n-1,i+1)];var t=new Vector3(d.x-a.x,0,d.z-a.z);t=t.sqrMagnitude<1e-4f?Vector3.forward:t.normalized;return new Vector3(t.z,0,-t.x);}
  for(int i=0;i+1<n;i++){var a=p[i];var d=p[i+1];var na=Y(i);var nd=Y(i+1);bool k=y.kop[i]&&y.kop[i+1]&&(a.y>3||d.y>3||Tr(Mathf.Clamp((int)(a.z/10),0,3))==1);float e=.1f;if(!k){a.y=Mathf.Abs(a.x)<14&&Mathf.Abs(a.y)<1.5f?-.06f-e:a.y;d.y=Mathf.Abs(d.x)<14&&Mathf.Abs(d.y)<1.5f?-.06f-e:d.y;}var u=Vector3.up*e;var A=a-na*w+u;var B=a+na*w+u;var C=d+nd*w+u;var D=d-nd*w+u;
   Orta(a,d,w);b.Dort(A,B,C,D,Vector3.up,y.k<6?ASF2:R(0x5b5b5c),ASFALT);if(!y.tek&&w>3.2f&&y.k<6){var o=Vector3.up*.015f;var g=na*.07f;b.Dort((A+B)/2-g+o,(A+B)/2+g+o,(C+D)/2+g+o,(C+D)/2-g+o,Vector3.up,BEYAZ);}
   if(k){for(int s=-1;s<2;s+=2){var o0=a+na*(w*s)+u;var o1=d+nd*(w*s)+u;var ds=na*s;var dh=Vector3.down*1.25f;var uh=Vector3.up*.85f;b.Dort(o0+dh,o1+dh,o1+uh,o0+uh,ds,Kar(BET,BEYAZ,.25f),BETON);b.Dort(o0+uh-ds*.25f,o0+uh,o1+uh,o1+uh-ds*.25f,Vector3.up,BET);b.Dort(o0-ds*.25f,o1-ds*.25f,o1+uh-ds*.25f,o0+uh-ds*.25f,-ds,BET,BETON);}
    b.Dort(A+Vector3.down*1.25f,B+Vector3.down*1.25f,C+Vector3.down*1.25f,D+Vector3.down*1.25f,Vector3.down,BET2,BETON);
    var m=(a+d)/2;int ic=Mathf.Clamp((int)(m.z/10),0,3);float sk=SolKen(ic),gk=G(ic);bool bos=m.x>gk+1.7f||m.x<sk-1.2f||Karsi(ic)&&!Mb(ic)&&m.x<L(ic)-1.4f&&m.x>KX(ic)+KarsiSerit(Tr(ic))+1.2f;float yr=Yer(m.x,m.z);if(bos&&m.y-yr>3.5f&&i%2==0){float t=Mathf.Min(w*.5f,2.6f);for(int s=-1;s<2;s+=2){if(w<4&&s>0)break;var q=m+(w<4?Vector3.zero:na*t*s);b.Cubuk(new(q.x,yr-1,q.z),new(q.x,m.y-1.1f,q.z),.6f,.6f,8,BET,BETON);}}}
   else if(y.k>=2){for(int s=-1;s<2;s+=2){var g0=na*(w*s);var g1=nd*(w*s);var k0=na*((w+1.7f)*s);var k1=nd*((w+1.7f)*s);if(Mathf.Abs(a.x)<17||Mathf.Abs(d.x)<17)continue;var h=Vector3.up*.2f;b.Dort(a+g0+h,a+k0+h,d+k1+h,d+g1+h,Vector3.up,R(0xb3aea3),BETON);}}}}
 void Orta(Vector3 a,Vector3 d,float w){dolu.Add(new Vector4((a.x+d.x)/2,(a.z+d.z)/2,w+1.5f+(d-a).magnitude*.35f,0));}
 bool Bos(float x,float z,float m){foreach(var q in dolu){float dx=x-q.x,dz=z-q.y,t=q.z+m;if(dx*dx+dz*dz<t*t)return false;}return true;}
 /* ---------- binalar ---------- */
 static readonly Color32[] CB={R(0xe6d9bf),R(0xd9c7a4),R(0xe9e4d8),R(0xd8b79c),R(0xc9c4b8),R(0xe3cf9f),R(0xb9c2c4),R(0xd6a78f),R(0xf0ece2),R(0xc7b08e),R(0xa8b0a2),R(0xcfd6d8)},CK={R(0x5f8296),R(0x47667c),R(0x6d9099),R(0x3d5468),R(0x8199a5)},CD={R(0xb04a32),R(0xa3553d),R(0x94402c)};
 void BinaCiz(Bina q){int n=q.v.Length;float yo=0,mi=1e9f;Vector2 o=Vector2.zero;float x0=1e9f,x1=-1e9f,z0=1e9f,z1=-1e9f;foreach(var v in q.v){float y=Yer(v.x,v.y);yo+=y/n;mi=Mathf.Min(mi,y);o+=v/n;x0=Mathf.Min(x0,v.x);x1=Mathf.Max(x1,v.x);z0=Mathf.Min(z0,v.y);z1=Mathf.Max(z1,v.y);}
  float rad=Mathf.Max(x1-x0,z1-z0)*.5f;dolu.Add(new Vector4((x0+x1)/2,(z0+z1)/2,rad*1.02f+.8f,1));mi-=1.2f;float h=(q.t==0||q.t==4)&&q.h<60?Mathf.Max(1,Mathf.RoundToInt(q.h/3.05f))*3.05f:q.h,ust=yo+h;int se=q.se;var rk=Ton(q.t==1?CK[se%CK.Length]:q.t==2?Kar(R(0xb9bcbc),R(0x8fa0aa),H(se)):q.t==3?R(0xddd6c6):CB[se%CB.Length],.92f+.16f*H(se*3));int m=q.t==1?CAMKULE:q.t==2?SAC:q.t==3?TAS:APT;float bir=h>60?.45f:2;
  if(q.t==1&&h<60)bir=2;if(bir<1&&m==APT)m=CAMKULE;float alan=0;for(int i=0;i<n;i++){var a=q.v[i];var d=q.v[(i+1)%n];alan+=a.x*d.y-d.x*a.y;}float yon=alan>0?1:-1;alan=Mathf.Abs(alan)/2;
  bool cati=q.t==4&&n==4&&alan<260||q.t==0&&n==4&&h<13.5f&&alan<190&&H(se*7)<.45f;float pr=cati||q.t==3?0:q.t==2?.4f:.55f;
  if(m==CAMKULE){float b_=h>60?.45f:2f;bir=b_;}
  for(int i=0;i<n;i++){var a=q.v[i];var d=q.v[(i+1)%n];var e=d-a;if(e.sqrMagnitude<.01f)continue;var dis=new Vector2(e.y,-e.x)*yon;b.Cephe(a,d,mi,ust+pr,yo,dis,rk,m==CAMKULE&&h>60?CAMKULE+6:m,bir);}
  void Dam(float y,Color32 k,int t){for(int i=0;i<q.ix.Length;i+=3){Vector3 V(int f)=>new(q.v[q.ix[i+f]].x,y,q.v[q.ix[i+f]].y);b.Uc(V(0),V(1),V(2),Vector3.up,k,t);}}
  if(cati){var kr=CD[se%3];float ch=Mathf.Min(3.2f,Mathf.Sqrt(alan)*.24f);Vector3 K(int i,float t,float y){var v=Vector2.LerpUnclamped(o,q.v[i],t);return new(v.x,y,v.y);}bool uz=(q.v[1]-q.v[0]).sqrMagnitude>(q.v[2]-q.v[1]).sqrMagnitude;int s=uz?0:1;var m0=(q.v[s+1]+q.v[(s+2)%4])/2;var m1=(q.v[s]+q.v[(s+3)%4])/2;var t0=Vector2.Lerp(o,m0,.5f);var t1=Vector2.Lerp(o,m1,.5f);Vector3 T0=new(t0.x,ust+ch,t0.y),T1=new(t1.x,ust+ch,t1.y);Vector3 S(int i)=>K((s+i)%4,1.08f,ust-.05f);
   b.Dort(S(0),S(1),T0,T1,Vector3.up,kr,BETON);b.Dort(S(2),S(3),T1,T0,Vector3.up,Ton(kr,.9f),BETON);b.Uc(S(1),S(2),T0,Vector3.up,Ton(kr,1.06f),BETON);b.Uc(S(3),S(0),T1,Vector3.up,Ton(kr,1.06f),BETON);return;}
  if(q.t==3){Cami(o,yo,h,Mathf.Sqrt(alan),q);Dam(ust,R(0xb8b3a6),BETON);return;}
  Dam(ust,q.t==2?Ton(rk,.9f):R(0x8d8780),q.t==2?SAC:BETON);
  if(q.t==0||q.t==1){// çatı katı, su deposu, güneş kolektörü, anten
   if(alan>90&&Mathf.Abs(o.x)<110){float w=Mathf.Min(5,Mathf.Sqrt(alan)*.3f);b.Kutu(o.x,ust,o.y,w,2.6f,w,Ton(rk,.95f));if(q.t==0&&Mathf.Abs(o.x)<70){for(int k=0;k<3;k++){float a=k*2.1f+se,u=w*.95f;b.Kutu(o.x+Mathf.Cos(a)*u,ust+.3f,o.y+Mathf.Sin(a)*u,1.4f,.7f,.7f,k==0?R(0xdfe3e4):R(0x2f4d66),k==0?0:PARLAK);}}if(h>70)b.Cubuk(new(o.x,ust+2,o.y),new(o.x,ust+14,o.y),.25f,.08f,4,CELIK);}
   // zemin kat tentesi (yola yakın apartmanlar)
   if(q.t==0&&x0<75&&x1>-75&&h>8&&H(se*11)<.55f)for(int i=0;i<n;i++){var a=q.v[i];var d=q.v[(i+1)%n];var e=d-a;float u=e.magnitude;if(u<6)continue;var ds=new Vector2(e.y,-e.x)*yon/u;if(ds.x*(o.x>0?-1:1)<.5f)continue;var t=Ton(new[]{KIRMIZI,R(0x1f5fae),R(0x2c7a4b),SARI,R(0xd9d9d4)}[(se+i)%5],.78f);var f=ds*1.2f;Vector3 A=new(a.x,yo+3.5f,a.y),D=new(d.x,yo+3.5f,d.y),F=new(f.x,-.6f,f.y);b.Dort(A,D,D+F,A+F,Vector3.up,t);}}}
 void Cami(Vector2 o,float y,float h,float kn,Bina q){float R_=Mathf.Min(kn*.36f,13),u=y+h;var kur=R(0x7f9099);var tas=R(0xe3ddcf);b.Cubuk(new(o.x,u,o.y),new(o.x,u+R_*.32f,o.y),R_*1.05f,R_*1.05f,14,tas,TAS);
  Vector2[] kb=new Vector2[7];for(int i=0;i<7;i++){float a=i/6f*Mathf.PI/2;kb[i]=new Vector2(Mathf.Cos(a)*R_,Mathf.Sin(a)*R_*.8f);}b.Tornado(o.x,u+R_*.32f,o.y,kb,14,kur,PARLAK);b.Cubuk(new(o.x,u+R_*1.1f,o.y),new(o.x,u+R_*1.1f+2,o.y),.12f,.05f,4,SARI,PARLAK);
  for(int i=0;i<4;i++){float a=(i+.5f)*Mathf.PI/2,e=R_*1.12f;var k2=new Vector2[4];for(int k=0;k<4;k++){float t=k/3f*Mathf.PI/2;k2[k]=new Vector2(Mathf.Cos(t)*R_*.36f,Mathf.Sin(t)*R_*.3f);}b.Tornado(o.x+Mathf.Cos(a)*e,u,o.y+Mathf.Sin(a)*e,k2,8,kur,PARLAK);}
  int mn=kn>24?2:1;float mh=Mathf.Clamp(h*2.6f,26,58);for(int i=0;i<mn;i++){var v=q.v[(i*q.v.Length/2)%q.v.Length];float x=v.x,z=v.y;b.Tornado(x,y-1,z,new[]{new Vector2(1.7f,0),new(1.5f,h),new(1.05f,h+1.5f),new(.95f,mh*.68f),new(1.75f,mh*.7f),new(1.75f,mh*.725f),new(.8f,mh*.73f),new(.72f,mh*.86f)},9,tas,TAS);b.Tornado(x,y-1+mh*.86f,z,new[]{new Vector2(.95f,0),new(0,mh*.15f)},9,kur,PARLAK);}}
 /* ---------- aydınlatma, ağaç ---------- */
 void Lambalar(){if(Tr(1)==Harita.TUNEL||Tr(2)==Harita.TUNEL)return;const float z=15;int j=1,t=Tr(j);bool orta=Karsi(j)&&t<3;float x=orta?(Mb(j)?-7.35f:(KX(j)+KarsiSerit(t)+L(j)-.35f)/2):G(j)+1.1f,H_=11.5f;float yr=t==0||orta||t>2?0:0;b.Cubuk(new(x,yr,z),new(x,H_,z),.13f,.07f,5,CELIK);
  void Kol(float s,float u){b.Cubuk(new(x,H_-.1f,z),new(x+s*u,H_+.7f,z),.06f,.05f,4,CELIK);b.Kutu(x+s*(u+.35f),H_+.62f,z,1f,.14f,.34f,KOYU);b.Dort(new(x+s*(u+.35f)-.42f,H_+.61f,z-.14f),new(x+s*(u+.35f)+.42f,H_+.61f,z-.14f),new(x+s*(u+.35f)+.42f,H_+.61f,z+.14f),new(x+s*(u+.35f)-.42f,H_+.61f,z+.14f),Vector3.down,LAMB,LAMBA);b.Havuz(x+s*(u+2.5f),z,8,15,.03f,new Color32(70,55,30,0));}
  if(orta){Kol(1,3);Kol(-1,3);}else Kol(-1,3.2f);}
 void Agac(float x,float y,float z,int tur,float k){int t=(int)(x*31+z*17)+c*101;float e=Rn(.8f,1.25f)*k;if(tur==1){var g=Ton(R(0x3f6437),Rn(.8f,1.15f));b.Cubuk(new(x,y-.4f,z),new(x,y+2*e,z),.16f,.12f,4,R(0x6b5138));b.Tac(new(x,y+1.3f*e,z),1.9f*e,4.2f*e,g,t,6,true);b.Tac(new(x,y+3.6f*e,z),1.35f*e,3.6f*e,Ton(g,1.1f),t+5,6,true);}
  else if(tur==2){b.Tac(new(x,y+.2f,z),1.05f*e,8.5f*e,Ton(R(0x35552f),Rn(.85f,1.1f)),t,6,true);}
  else{var g=Ton(Kar(R(0x5d8140),R(0x7d9447),Rn()),Rn(.82f,1.12f));b.Cubuk(new(x,y-.4f,z),new(x,y+3*e,z),.19f,.13f,5,R(0x71583f));float a=H(t)*6.28f,ca=Mathf.Cos(a)*e,sa=Mathf.Sin(a)*e;b.Tac(new(x,y+5f*e,z),1.9f*e,3.6f*e,Ton(g,1.06f),t,7);b.Tac(new(x+1.3f*ca,y+4f*e,z+1.3f*sa),1.65f*e,2.8f*e,Ton(g,.94f),t+3,6);b.Tac(new(x-1.2f*ca,y+3.8f*e,z-1.1f*sa),1.7f*e,2.7f*e,Ton(g,.88f),t+6,6);b.Tac(new(x-.9f*sa,y+4.6f*e,z+1.1f*ca),1.45f*e,2.5f*e,g,t+9,6);}}
 void Agaclar(){float dg=0;for(int s=0;s<2;s++)for(int j=0;j<4;j++){if(Tr(j)>1)continue;float g=Harita.Yesil(i0+j,s);int n=Mathf.RoundToInt(2+g*11);for(int k=0;k<n;k++){float z=j*10+Rn()*10,ic=s==0?SolKen(j)-2.2f:G(j)+2.6f,u=Mathf.Pow(Rn(),1.35f)*(g>.6f?90:70);float x=s==0?ic-u:ic+u;if(!Bos(x,z,2))continue;bool su=false;for(int q=0;q<9;q++)if(x>=Harita.XT[q]&&x<=Harita.XT[q+1])su=Harita.Su(i0+j,q)||Harita.Su(i0+j,q+1);if(su)continue;float y=Yer(x,z);if(Tr(j)==1&&Mathf.Abs(x)<34)continue;Agac(x,y,z,g>.6f?(H(c*5+k)<.45f?1:0):(H(c*3+k*5+j)<.16f?2:H(c+k)<.2f?1:0),g>.6f?1.25f:1);dg++;}}}
 /* ---------- durak, metrobüs istasyonu, üst geçit ---------- */
 void Insan(float x,float y,float z,int t){var g=Ton(new[]{R(0x2c4a6b),R(0x7d1f26),R(0x22252c),R(0x5d6b46),R(0xb9b4a6),R(0x8a5a2c)}[(int)(H(t)*6)],1);var p=H(t*3)<.5f?R(0x23262d):R(0x3d4c66);float b_=.92f+.16f*H(t*7);b.Kutu(x-.09f,y,z,.14f,.8f*b_,.18f,p);b.Kutu(x+.09f,y,z,.14f,.8f*b_,.18f,p);b.Kutu(x,y+.8f*b_,z,.42f,.6f*b_,.24f,g);b.Tac(new(x,y+1.53f*b_,z),.13f,.27f,R(H(t*5)<.6f?0xc99a78u:0x4a3324u),t,5);}
 void Durak(float d){int j=Mathf.Clamp((int)(d/10),0,3);if(Tr(j)!=0)return;float x=G(j)+3.1f;if(d<4)d=4;if(d>36)d=36;dolu.Add(new Vector4(x,d,6,0));b.Kutu(x+.2f,0,d,3.6f,.16f,12,R(0xb8b3a8),BETON);
  // İETT kapalı durağı: antrasit çelik, cam arka duvar, ışıklı reklam panosu
  foreach(float z in new[]{-2.3f,0,2.3f})b.Kutu(x+1.2f,.16f,d+z,.09f,2.45f,.09f,KOYU);b.Kutu(x+.45f,2.6f,d,1.9f,.14f,5.2f,KOYU,0,true);b.Dort(new(x+1.22f,.5f,d-2.3f),new(x+1.22f,.5f,d+2.3f),new(x+1.22f,2.5f,d+2.3f),new(x+1.22f,2.5f,d-2.3f),Vector3.left,CAM,PARLAK);b.Dort(new(x+1.24f,.5f,d-2.3f),new(x+1.24f,.5f,d+2.3f),new(x+1.24f,2.5f,d+2.3f),new(x+1.24f,2.5f,d-2.3f),Vector3.right,CAM,PARLAK);
  b.Kutu(x+.85f,.6f,d-.4f,.45f,.08f,3,R(0x9a6a3c));b.Kutu(x+.5f,.16f,d+2.55f,1.35f,2.35f,.16f,KOYU);b.Dort(new(x-.1f,.45f,d+2.46f),new(x+1.1f,.45f,d+2.46f),new(x+1.1f,2.35f,d+2.46f),new(x-.1f,2.35f,d+2.46f),Vector3.back,H(c)<.5f?R(0xe9dcc0):R(0xbcd8e6),ISIK);b.Dort(new(x-.38f,2.63f,d-2.61f),new(x+1.3f,2.63f,d-2.61f),new(x+1.3f,2.85f,d-2.61f),new(x-.38f,2.85f,d-2.61f),Vector3.back,R(0x0b57a4),ISIK);
  b.Kutu(x-1,.16f,d-4,.07f,2.9f,.07f,CELIK);b.Kutu(x-1,2.5f,d-4,.7f,.7f,.05f,R(0x0b57a4));b.Dort(new(x-1.2f,2.62f,d-4.03f),new(x-.8f,2.62f,d-4.03f),new(x-.8f,3.05f,d-4.03f),new(x-1.2f,3.05f,d-4.03f),Vector3.back,BEYAZ);int n=2+(int)(Rn()*4);for(int k=0;k<n;k++)Insan(x+Rn(-.6f,.7f),.16f,d+Rn(-3.5f,2),c*17+k);}
 static bool IstasyonVar(float s){foreach(var n in Harita.Noktalar)if(n.k==2&&Mathf.Abs(n.s-s)<52)return true;return false;}
 // d: istasyon ortasının parçaya göre yeri. 90 m peron, dalgalı beyaz çatı, cam korkuluk, turnike
 void Istasyon(float d,float s){float a=Mathf.Max(0,d-45),e=Mathf.Min(40,d+45);if(a>=e||!Mb(Mathf.Clamp((int)((a+e)/20),0,3)))return;const float x=-12.55f,w=2.9f;b.Kutu(x,0,(a+e)/2,w,.95f,e-a,R(0xb7b3aa),BETON);foreach(int k in new[]{-1,1}){b.Yatay(x+k*w/2-.22f,x+k*w/2+.22f,a,e,.965f,SARI);}
  for(float z=Mathf.Ceil((a-d)/7.5f)*7.5f+d;z<e;z+=7.5f){b.Cubuk(new(x,.95f,z),new(x,4,z),.13f,.1f,6,BEYAZ);b.Cubuk(new(x,3.2f,z),new(x-1.9f,4.25f,z),.07f,.05f,4,BEYAZ);b.Cubuk(new(x,3.2f,z),new(x+1.9f,4.25f,z),.07f,.05f,4,BEYAZ);}
  if(true){const int ad=6;float[] px={-2.5f,-1.6f,-.5f,.5f,1.6f,2.5f},py={4.05f,4.35f,4.12f,4.12f,4.35f,4.05f};for(int k=0;k+1<ad;k++){b.Dort(new(x+px[k],py[k],a),new(x+px[k+1],py[k+1],a),new(x+px[k+1],py[k+1],e),new(x+px[k],py[k],e),Vector3.up,R(0xeef0ef),PARLAK);b.Dort(new(x+px[k],py[k]-.1f,a),new(x+px[k+1],py[k+1]-.1f,a),new(x+px[k+1],py[k+1]-.1f,e),new(x+px[k],py[k]-.1f,e),Vector3.down,R(0xdadcda));}
   foreach(int k in new[]{-1,1})b.Kutu(x+k*2.5f,3.88f,(a+e)/2,.08f,.3f,e-a,KIRMIZI);b.Yatay(x-.12f,x+.12f,a,e,3.96f,LAMB,LAMBA);b.Dort(new(x-.12f,3.95f,a),new(x+.12f,3.95f,a),new(x+.12f,3.95f,e),new(x-.12f,3.95f,e),Vector3.down,LAMB,LAMBA);}
  for(float z=Mathf.Ceil((a-d)/15)*15+d;z<e;z+=15){b.Kutu(x,.95f,z+3,.12f,1.9f,2.2f,KOYU);foreach(int k in new[]{-1,1})b.Dort(new(x+k*.07f,1.1f,z+2),new(x+k*.07f,1.1f,z+4),new(x+k*.07f,2.75f,z+4),new(x+k*.07f,2.75f,z+2),new(k,0,0),H((int)z+c)<.5f?R(0xd8e6ea):R(0xf0d9b0),ISIK);b.Kutu(x,1.4f,z+6.5f,.5f,.08f,2.4f,CELIK,PARLAK);}
  int n=(int)((e-a)/3.2f);for(int k=0;k<n;k++)Insan(x+Rn(-1.05f,1.05f),.95f,Rn(a,e),c*31+k);
  // peron adı levhası ve uç turnikeleri
  foreach(float z in new[]{d-41,d+41})if(z>=0&&z<40){for(int k=0;k<4;k++)b.Kutu(x-1.05f+k*.7f,.95f,z,.16f,1,1.2f,CELIK,PARLAK);b.Kutu(x,.95f,z+(z<d?-2.6f:2.6f),2.4f,2.6f,1.8f,R(0xdfe2e2));b.Kutu(x,3.05f,z+(z<d?-2.6f:2.6f),2.45f,.35f,1.85f,KIRMIZI);}}
 // gerçek yerindeki yaya üst geçidi: çelik makas gövde, saydam çatı, merdiven ve asansör kulesi
 void UstGecit(float d,float a,float e){int j=Mathf.Clamp((int)(d/10),0,3);if(Tr(j)>1)return;float sk=SolKen(j)-1.6f,gk=G(j)+2.6f;a=Mathf.Clamp(a,-58,sk-1.5f);e=Mathf.Clamp(e,gk+1.5f,40);d=Mathf.Clamp(d,3,37);const float y=6.1f,w=1.7f;int tp=(int)(H(c*3)*3);var g=new[]{R(0xdfe3e4),R(0x2f6f86),R(0xb5473a)}[tp];
  b.Kutu((a+e)/2,y-.35f,d,e-a,.35f,w*2,BET2,BETON,true);foreach(int s in new[]{-1,1}){float z=d+w*s;b.Kutu((a+e)/2,y-.35f,z,e-a,.42f,.16f,g,0,true);b.Kutu((a+e)/2,y+2.55f,z,e-a,.2f,.16f,g,0,true);b.Kutu((a+e)/2,y+1.12f,z,e-a,.08f,.08f,g);int n=Mathf.Max(3,Mathf.RoundToInt((e-a)/2.9f));for(int k=0;k<=n;k++){float x=Mathf.Lerp(a,e,(float)k/n);b.Kutu(x,y,z,.1f,2.6f,.1f,g);if(k<n){float x2=Mathf.Lerp(a,e,(k+1f)/n);b.Cubuk(k%2==0?new(x,y,z):new(x,y+2.6f,z),k%2==0?new(x2,y+2.6f,z):new(x2,y,z),.05f,.05f,4,g);}}
   b.Dort(new(a,y+.1f,z-.02f*s),new(e,y+.1f,z-.02f*s),new(e,y+1.1f,z-.02f*s),new(a,y+1.1f,z-.02f*s),new(0,0,s),CAM,PARLAK);b.Dort(new(a,y+.1f,z-.03f*s),new(e,y+.1f,z-.03f*s),new(e,y+1.1f,z-.03f*s),new(a,y+1.1f,z-.03f*s),new(0,0,-s),CAM,PARLAK);}
  // çatı
  b.Dort(new(a,y+2.75f,d-w-.2f),new(e,y+2.75f,d-w-.2f),new(e,y+3.35f,d),new(a,y+3.35f,d),Vector3.up,R(0xc9d3d6),PARLAK);b.Dort(new(a,y+2.75f,d+w+.2f),new(e,y+2.75f,d+w+.2f),new(e,y+3.35f,d),new(a,y+3.35f,d),Vector3.up,R(0xc9d3d6),PARLAK);b.Dort(new(a,y+2.74f,d-w),new(e,y+2.74f,d-w),new(e,y+2.74f,d+w),new(a,y+2.74f,d+w),Vector3.down,R(0xaab2b4));
  void Ayak(float x){float t=Yer(x,d);b.Cubuk(new(x,t-1,d),new(x,y-.3f,d),.42f,.42f,8,BET,BETON);b.Kutu(x,y-.75f,d,1,.4f,w*2,BET,BETON);}Ayak(sk-1);Ayak(gk);if(e-gk>16)Ayak((gk+e)/2);if(sk-a>16)Ayak((sk+a)/2);if(Karsi(j)&&L(j)-KX(j)-KarsiSerit(0)>4.5f&&!Mb(j))Ayak((L(j)+KX(j)+KarsiSerit(0))/2);if(Mb(j)&&IstasyonVar(s0+d))for(int k=0;k<14;k++){float z=d+2+k*.6f;if(z<40)b.Kutu(-12.55f,.95f+(13-k)*.37f,z,1.9f,.37f,.62f,BET2);}
  foreach(var (x,s) in new[]{(a,-1),(e,1)}){float t=Yer(x,d);b.Kutu(x+s*1.2f,t-.5f,d,2.6f,y+4-t,2.6f,R(0xc5cdd0),PARLAK);b.Kutu(x+s*1.2f,y+3.5f,d,2.8f,.3f,2.8f,KOYU);float yon=d<20?1:-1;int n=(int)((y-t)/.36f);for(int k=0;k<n;k++)b.Kutu(x,y-.36f*(k+1),d+yon*(w+.3f+k*.45f),2,.36f,.47f,BET2,BETON);foreach(int q in new[]{-1,1})b.Cubuk(new(x+q,y+.95f,d+yon*w),new(x+q,t+1.1f,d+yon*(w+.3f+n*.45f)),.05f,.05f,4,g);dolu.Add(new Vector4(x,d+yon*5,5,0));}}
 /* ---------- tünel ---------- */
 void Tunel(int j){float z0=j*10,z1=z0+10,s=s0+z0;bool av=s<8000||s>Harita.TUR-4000,alt=av&&Harita.Kot(s)<-30;float l0=L(j)-.35f,l1=L(j+1)-.35f,g0=G(j)+.35f,g1=G(j+1)+.35f;b.Dort(new(l0,0,z0),new(g0,0,z0),new(g1,0,z1),new(l1,0,z1),Vector3.up,R(0x55565a),ASFALT);
  float hy=av?5.3f:6.6f;var pan=av?R(0xe7e8e4):R(0xd9d7cd);var ust=R(0x4a4d53);var ser=alt?(((i0+j)/6&1)==0?R(0x2b7bff):R(0x19b6d8)):R(0xffe2a8);
  for(int k=-1;k<2;k+=2){float a0=k<0?l0:g0,a1=k<0?l1:g1;var ic=new Vector3(-k,0,0);// kaldırım, panel, kavis
   b.Dort(new(a0,.28f,z0),new(a1,.28f,z1),new(a1+k*.8f,.28f,z1),new(a0+k*.8f,.28f,z0),Vector3.up,BET,BETON);b.Dort(new(a0,0,z0),new(a1,0,z1),new(a1,.28f,z1),new(a0,.28f,z0),ic,((i0+j)&1)==0?SARI:KOYU);
   float[] o={.8f,1.05f,.95f,.35f,-.9f},y={.28f,1.5f,3.3f,hy-.75f,hy};for(int q=0;q<4;q++)b.Dort(new(a0+k*o[q],y[q],z0),new(a1+k*o[q],y[q],z1),new(a1+k*o[q+1],y[q+1],z1),new(a0+k*o[q+1],y[q+1],z0),ic+Vector3.down*(q>1?.6f:0),q<2?(q==0&&av?R(0x3f6e92):pan):q==2?Ton(pan,.62f):ust,q<2?PARLAK:0);
   b.Dort(new(a0+k*.9f,3.32f,z0),new(a1+k*.9f,3.32f,z1),new(a1+k*.86f,3.46f,z1),new(a0+k*.86f,3.46f,z0),ic,ser,ISIK);
   float xl=k<0?l0+2.1f:g0-2.1f;b.Kutu(xl,hy-.22f,z0+5,.42f,.1f,7.5f,KOYU);b.Dort(new(xl-.2f,hy-.23f,z0+1.3f),new(xl+.2f,hy-.23f,z0+1.3f),new(xl+.2f,hy-.23f,z0+8.7f),new(xl-.2f,hy-.23f,z0+8.7f),Vector3.down,R(0xfff6de),ISIK);}
  b.Dort(new(l0+.9f,hy,z0),new(g0-.9f,hy,z0),new(g1-.9f,hy,z1),new(l1+.9f,hy,z1),Vector3.down,ust);int e=i0+j;
  if(e%10==3){float x=(l0+g0)/2;foreach(float q in av?new[]{0f}:new[]{-2.2f,2.2f})b.Cubuk(new(x+q,hy-.62f,z0+2),new(x+q,hy-.62f,z0+5.5f),.42f,.42f,10,CELIK,PARLAK);}
  if(e%20==7){b.Kutu(g0+.93f,.28f,z0+5,.16f,2.3f,1.3f,R(0x1d8f4e),ISIK);b.Dort(new(g0+.6f,2.75f,z0+4.3f),new(g0+.6f,2.75f,z0+5.7f),new(g0+.6f,3.25f,z0+5.7f),new(g0+.6f,3.25f,z0+4.3f),Vector3.left,R(0x25c06a),ISIK);}
  if(e%16==11){float x=(l0+g0)/2;foreach(float q in new[]{-1.7f,1.7f}){b.Kutu(x+q,hy-.95f,z0+5,.75f,.75f,.1f,KOYU);b.Dort(new(x+q-.06f,hy-.85f,z0+4.94f),new(x+q+.06f,hy-.85f,z0+4.94f),new(x+q+.06f,hy-.3f,z0+4.94f),new(x+q-.06f,hy-.3f,z0+4.94f),Vector3.back,R(0x2fe07a),ISIK);b.Dort(new(x+q-.24f,hy-.62f,z0+4.94f),new(x+q+.24f,hy-.62f,z0+4.94f),new(x+q,hy-.88f,z0+4.94f),new(x+q,hy-.88f,z0+4.94f),Vector3.back,R(0x2fe07a),ISIK);}}}
 // y: +1 tünelden çıkış, -1 giriş. Giriş yüzü oyuncuya bakar
 void Portal(float z,int y){int j=Mathf.Clamp((int)(z/10),0,4);bool av=s0+z<8000||s0+z>Harita.TUR-4000;float l=L(j)-1.45f,g=G(j)+1.45f,h=av?5.35f:6.65f,u=h+3.4f;var k=R(0xb4aea0);var n=new Vector3(0,0,y);float zy=z+y*.02f;void Yz(float a,float e,float y0,float y1)=>b.Dort(new(a,y0,zy),new(e,y0,zy),new(e,y1,zy),new(a,y1,zy),n,k,TAS);
  Yz(l-34,l,-1,u+6);Yz(g,g+34,-1,u+6);Yz(l,g,h,u);b.Kutu((l+g)/2,u,z+y*.35f,g-l+6,.7f,.9f,av?R(0x1f6f9e):BET);b.Kutu((l+g)/2,h,z+y*.2f,g-l+1.2f,.35f,.5f,SARI);// toprak üstü
  b.Dort(new(l-90,u+7,z),new(g+90,u+7,z),new(g+90,u+16,z-y*40),new(l-90,u+16,z-y*40),Vector3.up,R(0x6e8a45),CIM);b.Dort(new(l,u,z),new(g,u,z),new(g,u+7,z-y*4),new(l,u+7,z-y*4),n+Vector3.up,R(0x6e8a45),CIM);b.Dort(new(l-90,-2,zy),new(l-34,-2,zy),new(l-34,u+7,zy),new(l-90,u+7,zy),n,R(0x7d8f56),CIM);b.Dort(new(g+34,-2,zy),new(g+90,-2,zy),new(g+90,u+7,zy),new(g+34,u+7,zy),n,R(0x7d8f56),CIM);}
 /* ---------- boğaz köprüleri: tabla ve deniz ---------- */
 public static (float sol,float sag) Tabla(int t){float k=t==Harita.K15?-10.9f:t==Harita.KFSM?-15.6f:-25.5f;return(k-KarsiSerit(t)-(t==Harita.KYSS?3.2f:2.6f),(t==Harita.K15?7.45f:9.95f)+(t==Harita.KYSS?2.6f:1.6f));}
 void Kopru(int j,int t){float z0=j*10,z1=z0+10;var (l,g)=Tabla(t);float kt=t==Harita.KYSS?5.2f:3;var k=t==Harita.KYSS?R(0xc9cdce):R(0x9aa4a9);// aerodinamik kutu kesit
  b.Dort(new(l,-.1f,z0),new(l,-.1f,z1),new(l+4.5f,-kt,z1),new(l+4.5f,-kt,z0),new(-1,-1,0),k,PARLAK);b.Dort(new(g,-.1f,z0),new(g,-.1f,z1),new(g-4.5f,-kt,z1),new(g-4.5f,-kt,z0),new(1,-1,0),k,PARLAK);b.Dort(new(l+4.5f,-kt,z0),new(g-4.5f,-kt,z0),new(g-4.5f,-kt,z1),new(l+4.5f,-kt,z1),Vector3.down,Ton(k,.8f));
  float a0=KX(j)-KarsiSerit(t)-1.6f,a1=G(j)+.35f;b.Yatay(l,a0,z0,z1,.12f,BET,BETON);b.Yatay(a1,g,z0,z1,.12f,BET,BETON);foreach(float x in new[]{l+.1f,g-.1f}){b.Kutu(x,.12f,z0+5,.06f,1.25f,.06f,CELIK);b.Kutu(x,1.3f,z0+5,.09f,.07f,10,CELIK,PARLAK);b.Kutu(x,.75f,z0+5,.05f,.05f,10,CELIK);}
  int i=i0+j;for(int q=0;q<11;q++){bool su=SuV(i,q-1)||SuV(i,q);float x0=AX[q],x1=AX[q+1];float y0=-Harita.KotI(i),y1=-Harita.KotI(i+1);if(su)b.Dort(new(x0,y0,z0),new(x1,y0,z0),new(x1,y1,z1),new(x0,y1,z1),Vector3.up,SUR,SU);if(!su||SuV(i,q-1)!=SuV(i,q))b.Dort(new(x0,Yer1(j,x0),z0),new(x1,Yer1(j,x1),z0),new(x1,Yer1(j+1,x1),z1),new(x0,Yer1(j+1,x0),z1),Vector3.up,Kar(R(0x6e8a45),R(0x8b9268),H(i+q)),CIM);}}
 /// <summary>Kule, ana kablo ve askılar; yol parçalarından ayrı, uzaktan da görünen tek parça.</summary>
 public static HamMesh AskiYapi(BuyukKopru kp){var b=new Insa();int t=kp.k;var (l,g)=Tabla(t);float y=kp.acik/2,xm=(l+g)/2;const float d=0;float Dn(float q)=>0;
  if(t!=Harita.KYSS){float ust=t==Harita.K15?101:47+44,sag=ust-6,yan=t==Harita.K15?243:215;var ce=t==Harita.K15?R(0xb4bdc2):R(0xc3c9cb);float xs=1.6f;foreach(int e in new[]{-1,1}){float z=e*y,dip=-Harita.Kot(kp.s+z)-4;foreach(float x in new[]{l-xs,g+xs}){float ey=x<xm?1:-1;Vector3 A(float q)=>new(x+ey*(q-dip)*.0085f,q+d,z);for(int k=0;k<8;k++){float a=Mathf.Lerp(dip,ust,k/8f),a2=Mathf.Lerp(dip,ust,(k+1)/8f),w0=Mathf.Lerp(3.5f,2.5f,k/8f),w1=Mathf.Lerp(3.5f,2.5f,(k+1)/8f);Kare(b,A(a),A(a2),w0,w1,Mathf.Lerp(5.4f,4.4f,k/8f),Mathf.Lerp(5.4f,4.4f,(k+1)/8f),k%2==0?ce:Ton(ce,.97f));}b.Kutu(A(dip).x,dip+d-2,z,9,8,12,BET,BETON);b.Kutu(A(ust).x,ust+d,z,3,2.2f,6,Ton(ce,.85f));b.Kutu(A(ust).x,ust+d+2.2f,z,.5f,1.2f,.5f,KIRMIZI,ISIK);}
     foreach(float q in t==Harita.K15?new[]{-9f,36,68,96}:new[]{-9f,42,86}){float in_=(q-dip)*.0085f;b.Kutu(xm,q+d,z,g-l+2*xs-2*in_,t==Harita.K15?4.2f:5,3.4f,Ton(ce,.96f),0,true);}}
    foreach(float x in new[]{l-xs+.9f,g+xs-.9f}){float ei=x<xm?.35f:-.35f;float C(float z)=>Mathf.Max(3.4f,0)+Mathf.Pow(z/y,2)*(sag-0)+Dn(z)*(1-0);// ana kablo parabolü
     const int n=60;Vector3 onc=default;for(int k=0;k<=n;k++){float z=Mathf.Lerp(-y,y,(float)k/n);var p=new Vector3(x+ei*Mathf.Pow(z/y,2),C(z),z);if(k>0){b.Cubuk(onc,p,.42f,.42f,6,R(0xd3d8da));if(k%3==0)b.Kutu(p.x,p.y+.45f,p.z,.5f,.5f,.5f,LAMB,LAMBA);}onc=p;}
     for(float z=-y+18;z<y-10;z+=17.9f){float u=C(z);if(u<4.2f)continue;foreach(float q in new[]{-.18f,.18f})Tel(b,new(x,Dn(z)-.2f,z+q),new(x+ei*Mathf.Pow(z/y,2),u,z+q),.07f);}
     foreach(int e in new[]{-1,1}){float ze=e*(y+yan);b.Cubuk(new(x+ei,sag+3.4f+Dn(e*y),e*y),new(x,Dn(ze)+1.5f,ze),.42f,.42f,6,R(0xd3d8da));b.Kutu(x,Dn(ze)-9,ze+e*5,7,11,16,BET,BETON);}}}
  else{// Yavuz Sultan Selim: A biçimli beton kuleler, ana kablo ve eğik askılar
   const float ust=250;var be=R(0xd6d5cf);foreach(int e in new[]{-1,1}){float z=e*y,dip=-Harita.Kot(kp.s+z)-6;Vector3 A(int s,float q){float u=Mathf.InverseLerp(dip,ust,q);return new(xm+s*Mathf.Lerp((g-l)/2+9,5.5f,u),q+d,z);}
     foreach(int s in new[]{-1,1}){for(int k=0;k<12;k++){float a=Mathf.Lerp(dip,ust,k/12f),a2=Mathf.Lerp(dip,ust,(k+1)/12f);Kare(b,A(s,a),A(s,a2),Mathf.Lerp(9.5f,6.2f,k/12f),Mathf.Lerp(9.5f,6.2f,(k+1)/12f),Mathf.Lerp(13,8,k/12f),Mathf.Lerp(13,8,(k+1)/12f),k%2==0?be:Ton(be,.98f));}b.Kutu(A(s,dip).x,dip+d-2,z,20,9,24,BET,BETON);b.Kutu(A(s,ust).x,ust+d,z,5,5,7,Ton(be,.92f));b.Kutu(A(s,ust).x,ust+d+5,z,.9f,1.6f,.9f,KIRMIZI,ISIK);}
     foreach(float q in new[]{-12f,168,236}){float w=A(1,q).x-A(-1,q).x;b.Kutu(xm,q+d,z,w,q<0?6:7,6,Ton(be,.94f),0,true);}
     for(int k=0;k<22;k++)foreach(int s in new[]{-1,1})foreach(int o in new[]{-1,1}){float u=32+k*(o*e<0?22.5f:15.2f),zt=z+o*u;var tp=A(s,172+k*2.9f);Tel(b,tp,new(s<0?l+1:g-1,Dn(zt)+.2f,zt),.14f);}}
    foreach(int s in new[]{-1,1}){float C(float z)=>7+Mathf.Pow(z/y,2)*(ust-7)+Dn(z);float X(float z)=>xm+s*Mathf.Lerp(8.6f,5.6f,Mathf.Pow(z/y,2));Vector3 onc=default;const int n=64;for(int k=0;k<=n;k++){float z=Mathf.Lerp(-y,y,(float)k/n);var p=new Vector3(X(z),C(z),z);if(k>0)b.Cubuk(onc,p,.55f,.55f,6,R(0xe2e5e6));onc=p;}
     for(float z=-396;z<=396;z+=24)Tel(b,new(X(0),Dn(z),z),new(X(z),C(z),z),.12f);foreach(int e in new[]{-1,1}){float ze=e*(y+378);b.Cubuk(new(X(y),ust+Dn(e*y),e*y),new(X(0),Dn(ze)+1,ze),.55f,.55f,6,R(0xe2e5e6));}}}
  return b.Bitir();}
 static void Tel(Insa b,Vector3 a,Vector3 c,float r){b.Cubuk(a,c,r,r,3,R(0xd9dddd));}
 static void Kare(Insa b,Vector3 a,Vector3 c,float w0,float w1,float d0,float d1,Color32 k){Vector3 P(Vector3 o,float w,float d,int i)=>o+new Vector3((i==0||i==3?-1:1)*w/2,0,(i<2?-1:1)*d/2);Vector3[] ds={Vector3.back,Vector3.right,Vector3.forward,Vector3.left};for(int i=0;i<4;i++)b.Dort(P(a,w0,d0,i),P(a,w0,d0,(i+1)%4),P(c,w1,d1,(i+1)%4),P(c,w1,d1,i),ds[i],k,BETON);}
}
}
