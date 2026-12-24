using UnityEngine;using UnityEngine.UI;
namespace SK{
/// <summary>Polisten kaç modunun yol göstergesi: beş yıldız, tek satır durum, yakalanma ya da arama çubuğu.</summary>
public partial class Arayuz{
 Sprite yldS;readonly Image[] yld=new Image[5];static readonly Color YK=new(1,1,1,.2f),YS=Oyun.Hex("#ffc800"),YM=Oyun.Hex("#3f8cff"),YT=Oyun.Hex("#ff4b42"),YA=Oyun.Hex("#5ad29b");float yBar;
 // beş köşeli yıldızın kenara uzaklığı
 static float YildizD(float x,float y){x=Mathf.Abs(x-64);y=62-y;float a=Mathf.Atan2(x,-y),k=Mathf.PI/5;a=Mathf.Abs(Mathf.Repeat(a+k,2*k)-k);float r=Mathf.Sqrt(x*x+y*y);Vector2 p=new(r*Mathf.Sin(a),r*Mathf.Cos(a)),u=new(0,60),v=new(27*Mathf.Sin(k),27*Mathf.Cos(k)),e=(v-u).normalized;return(p.x-u.x)*-e.y+(p.y-u.y)*e.x>0?Mathf.Abs((p.x-u.x)*e.y-(p.y-u.y)*e.x):-Mathf.Abs((p.x-u.x)*e.y-(p.y-u.y)*e.x);}
 void YildizKur(float tw){yldS??=Ciz(128,YildizD,Vector4.zero);const float b=20;float ar=(tw-16-5*b)/4,x=8;for(int i=0;i<5;i++){yld[i]=Zem(hTm.transform,x+b/2,5+b/2,b,b,YK,yldS);yld[i].rectTransform.pivot=Vector2.one/2;x+=b+ar;}
  hT.fontSize=hT.resizeTextMaxSize=14;hT.rectTransform.anchoredPosition=new Vector2(4,-28);hT.rectTransform.sizeDelta=new Vector2(tw-8,18);yBar=tw-20;Zem(hTm.transform,10,48,yBar,3,CZ);hY=Zem(hTm.transform,10,48,0,3,KIR);}
 bool YildizYaz(out string a,out string b){var p=G.pz;b="";float t=Time.unscaledTime;bool yak=p.b>.04f,son=(int)(t*4)%2==0;
  if(yak)a="Yakalanıyorsun!";else if(p.lv==0){a=p.calm>0?"İz kaybettirildi":"Temiz";float en=1e9f;foreach(var u in G.POL)if(u.on&&!u.ku&&u.bek>0&&u.s>G.P.s)en=Mathf.Min(en,u.s-G.P.s);if(en<1e8f)a="Devriye "+Mathf.RoundToInt(en/10)*10+" m";}else a=p.arama?"Aranıyorsun":p.nr<900?"Polis "+Mathf.RoundToInt(p.nr)+" m":"Ekipler yolda";
  for(int i=0;i<5;i++){if(!yld[i])return yak;bool v=i<p.lv;var c=!v?YK:p.arama?son?YS:YK:p.yeni>0&&i==p.lv-1?son?YT:YM:YS;if(yld[i].color!=c)yld[i].color=c;float o=v&&p.yeni>0&&i==p.lv-1?1+p.yeni*.35f:1;yld[i].rectTransform.localScale=new Vector3(o,o,1);}
  bool ar=p.arama&&!yak;hY.color=yak?BEY:ar?YA:KIR;En(hY,yBar*Mathf.Clamp01(ar?p.ara:p.b));return yak;}
}
}
