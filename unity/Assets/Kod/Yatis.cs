using UnityEngine;
namespace SK{
/// <summary>
/// Motosikletin yatarak dönüşü. Gidon girdisi yana gitme isteğine, istek yatış açısına, yatış açısı da yanal ivmeye dönüşür.
/// Yatış bir gövde ağırlığıyla kurulur (birden devrilmez), ama ilk tepki hemen gelir. Hızlar yola göredir; açılar sağa artıdır.
/// </summary>
public struct Yatis{
 public float la,lr,vx,ax,kol,pay;// yatış açısı, yatış hızı, yanal hız, yanal ivme, yumuşatılmış gidon (-1..1), ivmenin yatışı beklemeyen payı
 public struct Girdi{
  public float st,v,viraj,cevik,sinir,lm,ag,sol,sag;// gidon, ileri hız, virajın istediği ivme, tutuş çarpanı, lastiğin taşıdığı ivme, en çok yatış, gövde çevikliği, bariyere kalan yol
  public bool tek,hava;// tek tekerde, havada
 }
 const float G=9.8f;
 public void Adim(float dt,in Girdi g){int n=Mathf.Clamp(Mathf.CeilToInt(dt/.0085f),1,8);float h=dt/n;for(int i=0;i<n;i++)Ufak(h,g);}
 void Ufak(float h,in Girdi g){
  float v5=Mathf.Clamp01(g.v/55),yol=Mathf.Clamp01((g.v-2)/5);
  // kısa dokunuş küçük düzeltme, basılı tutmak tam yatış: basınca biraz atlar, sonra dolar; bırakınca hızla toplanır
  if(g.st!=0&&kol*g.st<=0)kol=Mathf.Sign(g.st)*Mathf.Min(.30f,Mathf.Abs(g.st));
  kol=Mathf.MoveTowards(kol,g.st,h*(g.st==0?14:4.6f));
  float en=Mathf.Min(g.v*.36f,7f)*Mathf.Min(1.12f,g.cevik)*(g.tek?.6f:1);
  float hedef=Mathf.Clamp(kol*en,-Mathf.Sqrt(6.5f*g.sol),Mathf.Sqrt(6.5f*g.sag));// kenara yaklaştıkça yumuşar
  // şerit değiştirirken gövde az yatar (aS), yana gidişin kalanını lastik taşır (pay); böylece motor çabuk ama sakin döner
  float w=Mathf.Lerp(13f,10.5f,v5)*Mathf.Sqrt(g.ag),tL=Mathf.Min(g.lm,Mathf.Atan(g.sinir*.95f/G)),aL=G*Mathf.Tan(tL),aD=G*Mathf.Tan(g.lm*.82f),aS=G*Mathf.Tan(g.lm*.52f);
  // gövdenin gecikmesi önceden hesaba katılır: motor bırakınca karşıya savrulmadan doğrulur
  float on=vx+(ax-g.viraj)*1.25f/w,ist=(hedef-on)*Mathf.Lerp(6.4f,5.4f,v5);if(ist*vx>=0)ist=Mathf.Clamp(ist,-aD,aD);// en derin yatış viraja kalır
  float bos=vx>0?g.sag:g.sol,V=Mathf.Abs(vx);if(V>.6f&&bos<V*.35f+V*V/11)ist=-Mathf.Sign(vx)*V*V/(2*Mathf.Max(.2f,bos-V*.12f));
  // toparlanma: karşı yöne tam yatmak yerine motor dikilir, yanal hızı lastik keser; bırakınca gittiği yerde kalır
  bool topla=ist*vx<0&&V>.15f;float top=Mathf.Clamp(ist+g.viraj,-aL,aL),yatTop=Mathf.Clamp((topla?Mathf.Clamp(ist*.3f,-aS*.4f,aS*.4f):Mathf.Clamp(ist,-aS,aS))+g.viraj,-aL,aL),dogTop=topla?Mathf.Clamp(ist*1.9f+g.viraj,-aL*1.6f,aL*1.6f):top;
  lr+=((Mathf.Atan(yatTop/G)*yol-la)*w*w-lr*w*2f)*h;lr=Mathf.Clamp(lr,-3.4f*g.ag,3.4f*g.ag);la+=lr*h;
  if(Mathf.Abs(la)>g.lm){la=Mathf.Clamp(la,-g.lm,g.lm);lr=0;}
  pay=Mathf.MoveTowards(pay,topla?.95f:.62f,h*14);
  float yat=G*Mathf.Tan(la);ax=(yat+(dogTop-yat)*pay)*(g.hava?.1f:1);
  vx+=((ax-g.viraj)*yol+(hedef-vx)*8*(1-yol))*h;
 }
}
}
