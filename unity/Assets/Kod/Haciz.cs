using System;using UnityEngine;using UnityEngine.UI;
namespace SK{
/// <summary>Bir arabanın polise yakalanma sayısı ve kilidi.</summary>
[Serializable]public class Yakalanma{public string k;public int n;}
/// <summary>
/// Her arabanın 3 yakalanma hakkı vardır; üçüncüde kilitlenir, ceza ödenince sayaç sıfırlanıp açılır.
/// Başlangıç arabası Emektar hiç kilitlenmez: para bitse de binilecek bir araba kalır.
/// </summary>
public static class Haciz{
 public const int HAK=3,CEZA=100000;public const string MUAF="emektar";
 static Yakalanma Bul(string k)=>Kayit.D.yakalanma.Find(q=>q!=null&&q.k==k);
 public static int Sayi(string k)=>k==MUAF?0:Mathf.Clamp(Bul(k)?.n??0,0,HAK);
 public static bool Kilitli(string k)=>Sayi(k)>=HAK;
 /// <summary>Yakalanmayı işler ve sonuç ekranının cümlesini verir.</summary>
 public static string Isle(string k){if(k==MUAF)return"";var y=Bul(k);if(y==null){y=new Yakalanma{k=k};Kayit.D.yakalanma.Add(y);}y.n=Mathf.Clamp(y.n+1,1,HAK);int kalan=HAK-y.n;return kalan>0?"Bu arabanın "+kalan+" hakkı kaldı.":HAK+". yakalanma: araba kilitlendi, garajda ₺"+Oyun.F(CEZA)+" ödeyince açılır.";}
 public static void Ac(string k){var y=Bul(k);if(y!=null)Kayit.D.yakalanma.Remove(y);}
}
public partial class Arayuz{
 static readonly Color DUR=Oyun.Hex("#ff5a50");
 /// <summary>Kilitli arabayla yola çıkılmaz; garajda cezası gösterilir.</summary>
 void YolaCik(string mod){if(!Haciz.Kilitli(D.arac)){G.Basla(mod);return;}if(G.st!=Durum.Menu)G.Menu();bolum="arac";Git("garaj");Bilgi("Bu araba kilitli. Cezasını öde ya da başka araba seç.");}
 /// <summary>Araç adının altındaki yakalanma hakkı göstergesi.</summary>
 void HakKur(float x,float y,float w,string k){bool m=k==Haciz.MUAF,kl=Haciz.Kilitli(k);int n=Haciz.Sayi(k);var z=Zem(sayfaK,x,y,w,28,kl?KIR:PAN2,null,8).transform;Cerceve(z,w,28,8,CIZ);float tx=10;
  if(!m)for(int i=0;i<Haciz.HAK;i++,tx+=17)Zem(z,tx,7.5f,13,13,i<n?kl?BEY:KIR:YES,sDaire);
  Sigdir(Yaz(z,m?10:tx+4,0,w-(m?20:tx+12),28,m?"Bu araba hiç kilitlenmez":kl?"Kilitli, ceza ₺"+Oyun.F(Haciz.CEZA):n==0?"3 yakalanma hakkı":"Polise "+n+" kez yakalandı, "+(Haciz.HAK-n)+" hak kaldı",12,kl?BEY:YZ),8);}
 void CezaDgm(Transform u,float x,float y,float w,float h,string k){bool yet=D.para>=Haciz.CEZA;Dgm(u,x,y,w,h,"Cezayı öde ₺"+Oyun.F(Haciz.CEZA),16,yet?KIR:KRT2,yet?BEY:YZ2,()=>Harca(Haciz.CEZA,0,AracBilgi.Bul(k).ad+" cezası","arac:"+k,()=>{Haciz.Ac(k);Bilgi(AracBilgi.Bul(k).ad+" açıldı, 3 hakkın yenilendi.");}));}
}
}
