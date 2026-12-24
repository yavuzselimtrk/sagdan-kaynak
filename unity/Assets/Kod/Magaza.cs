using System;using System.Collections.Generic;using UnityEngine;using UnityEngine.UI;
namespace SK{
/// <summary>
/// Gerçek ödeme sağlayıcısı. Google Play Faturalandırma bağlanınca bu arayüzü uygulayan sınıf Magaza.Odeme'ye atanır;
/// sağlayıcı yokken elmas paketleri "Yakında" görünür ve satın alınamaz.
/// </summary>
public interface IOdeme{bool Hazir{get;}/// <summary>Mağazadan gelen, para birimiyle yazılmış fiyat.</summary>
 string Fiyat(string urun);/// <summary>Ödeme onaylanınca Magaza.Teslim çağrılmalı; son yalnız ekranı bilgilendirir.</summary>
 void Al(string urun,Action<bool> son);}
public class Paket{public readonly string k,ad,resim;public readonly int elmas,para;public readonly string etiket;public Paket(string k,string ad,string resim,int elmas,int para,string etiket=""){this.k=k;this.ad=ad;this.resim=resim;this.elmas=elmas;this.para=para;this.etiket=etiket;}}
public static class Magaza{
 public static IOdeme Odeme;
 // k: Play Console'da açılacak ürün kimliği
 public static readonly Paket[] Elmas={new("elmas_60","Bir avuç","urun:elmas1",60,0),new("elmas_160","Yığın","urun:elmas2",160,0),new("elmas_360","Kese","urun:elmas3",360,0,"Çok seçilen"),new("elmas_800","Sandık","urun:elmas4",800,0),new("elmas_2000","Hazine","urun:elmas5",2000,0,"En avantajlı")};
 // elmasla alınan oyun parası
 public static readonly Paket[] Para={new("para_1","Harçlık","urun:para1",10,5000),new("para_2","Maaş","urun:para2",40,22000),new("para_3","İkramiye","urun:para3",100,60000),new("para_4","Çanta","urun:para4",250,165000)};
 public static readonly (int para,int elmas)[] Hediye={(500,0),(0,3),(1000,0),(0,5),(2000,0),(0,8),(3000,15)};
 static readonly object kilit=new();
 /// <summary>Onaylanmış ödemenin elmasını verir. Aynı işlem numarası ikinci kez gelirse bir şey yapmaz.</summary>
 public static bool Teslim(string urun,string islemNo){var p=Array.Find(Elmas,x=>x.k==urun);if(p==null||string.IsNullOrEmpty(islemNo))return false;lock(kilit){var d=Kayit.D;if(d.islem.Contains(islemNo))return false;d.islem.Add(islemNo);d.elmas+=p.elmas;Kayit.Yaz();return true;}}
 public static int Bugun=>(int)(DateTime.Now.Date-new DateTime(2024,1,1)).TotalDays;
 public static bool HediyeVar=>Bugun>Kayit.D.hediyeGun;
 /// <summary>Bugün alınacak günün sırası; bir gün atlanırsa baştan başlar.</summary>
 public static int HediyeSira=>Kayit.D.hediyeGun>0&&Bugun-Kayit.D.hediyeGun>1?0:Kayit.D.hediyeSira%7;
 public static (int para,int elmas) HediyeAl(){if(!HediyeVar)return(0,0);var d=Kayit.D;int i=HediyeSira;var h=Hediye[i];d.para+=h.para;d.elmas+=h.elmas;d.hediyeGun=Bugun;d.hediyeSira=i+1;Kayit.Yaz();return h;}
}
public partial class Arayuz{
 void MagazaS(){var k=Panel(null,out float w,out float h,false);float e,y=0;bool acik=Magaza.Odeme!=null&&Magaza.Odeme.Hazir;int ns=dik?3:5;float iw=w-20;e=(iw-(ns-1)*8)/ns;float c=e/1.6f+66;int es=(Magaza.Elmas.Length+ns-1)/ns;int np=dik?2:4;float ep=(iw-(np-1)*8)/np,cp=ep/1.6f+66;int ps=(Magaza.Para.Length+np-1)/np;float boy=30+92+14+30+es*(c+8)+(acik?0:26)+10+30+ps*(cp+8);var l=Liste(k,10,8,iw,h-16,boy);
  // günlük hediye
  Yaz(l,2,y,220,26,"Günlük hediye",17,YZ);Yaz(l,iw-220,y,218,26,Magaza.HediyeVar?"Bugünkü hediyen hazır":"Yarın yeniden gel",12,YZ2,TextAnchor.MiddleRight,false);y+=30;float g=(iw-6*6)/7;int hs=Magaza.HediyeVar?Magaza.HediyeSira:(D.hediyeSira+6)%7;for(int i=0;i<7;i++){var q=Magaza.Hediye[i];bool bu=i==hs&&Magaza.HediyeVar,al=i<hs||i==hs&&!Magaza.HediyeVar;var z=Kart(l,i*(g+6),y,g,86,bu,bu?()=>{var v=Magaza.HediyeAl();Ses.Ding(523,659,784,1046);Yenile();Sor("Günlük hediye",(v.para>0?"₺"+Oyun.F(v.para):"")+(v.para>0&&v.elmas>0?" ve ":"")+(v.elmas>0?v.elmas+" elmas":"")+" hesabına eklendi.","urun:hediye",("Tamam",OTO,null));}:null);Sigdir(Yaz(z,2,4,g-4,14,"Gün "+(i+1),11,bu?SAR:YZ2,TextAnchor.MiddleCenter));float r=Mathf.Min(g-6,46);Resim(z,(g-r)/2,20,r,r,q.elmas>0?"ikon:elmas":"ikon:altin",al?.30f:1);Sigdir(Yaz(z,2,66,g-4,16,al?"Alındı":q.elmas>0?(q.para>0?"₺"+Oyun.F(q.para)+"+"+q.elmas:q.elmas.ToString()):"₺"+Oyun.F(q.para),12,al?YZ2:YZ,TextAnchor.MiddleCenter),7);}y+=92+14;
  Yaz(l,2,y,220,26,"Elmas",17,YZ);y+=30;for(int i=0;i<Magaza.Elmas.Length;i++){var p=Magaza.Elmas[i];float x=i%ns*(e+8),yy=y+i/ns*(c+8);var z=Kart(l,x,yy,e,c,false,null);Resim(z,3,3,e-6,(e-6)/1.6f,p.resim);if(p.etiket!=""){var t=Zem(z,6,6,Mathf.Min(e-12,p.etiket.Length*5.6f+12),16,SAR,null,4);Sigdir(Yaz(t.transform,3,0,Mathf.Min(e-12,p.etiket.Length*5.6f+12)-6,16,p.etiket,10,INK,TextAnchor.MiddleCenter),7);}Sigdir(Yaz(z,8,c-62,e-16,14,p.ad,11,YZ2,TextAnchor.MiddleLeft,false));Bedel(z,8,c-50,e-16,18,0,p.elmas,16,YZ);var d=Dgm(z,6,c-32,e-12,26,acik?Magaza.Odeme.Fiyat(p.k):"Yakında",13,acik?OTO:KRT2,acik?BEY:YZ2,()=>{if(!acik)return;Magaza.Odeme.Al(p.k,o=>{if(sayfa=="magaza")Yenile();Bilgi(o?p.elmas+" elmas hesabına eklendi.":"Satın alma tamamlanmadı, ücret alınmadı.");});});d.interactable=acik;}y+=es*(c+8);
  if(!acik){Sigdir(Yaz(l,2,y,iw-4,22,"Elmas satışı oyun Google Play’de yayınlanınca açılacak. Şimdilik elması seviye atlayarak, görevlerden ve günlük hediyeden kazanırsın.",11,YZ2,TextAnchor.MiddleLeft,false,true),8);y+=26;}y+=10;
  Yaz(l,2,y,220,26,"Oyun parası",17,YZ);y+=30;for(int i=0;i<Magaza.Para.Length;i++){var p=Magaza.Para[i];var z=Kart(l,i%np*(ep+8),y+i/np*(cp+8),ep,cp,false,null);Resim(z,3,3,ep-6,(ep-6)/1.6f,p.resim);Yaz(z,8,cp-62,ep-16,14,p.ad,11,YZ2,TextAnchor.MiddleLeft,false);Sigdir(Yaz(z,8,cp-50,ep-16,18,"₺"+Oyun.F(p.para),16,YZ));var d=Dgm(z,6,cp-32,ep-12,26,"",13,GEMK,BEY,()=>Harca(0,p.elmas,"₺"+Oyun.F(p.para),p.resim,()=>D.para+=p.para));Bedel(d.transform,4,0,ep-20,26,0,p.elmas,14,BEY,true);}
  Iskelet("magaza");}
 /* ---------- harcama ---------- */
 /// <summary>Bedeli düşer ve işi yapar. Yetmezse yol gösterir; elmas harcanmadan önce onay ister.</summary>
 void Harca(int para,int elmas,string ad,string resim,Action al){void Ode(){if(D.para<para||D.elmas<elmas)return;D.para-=para;D.elmas-=elmas;al();Kayit.Yaz();Ses.Ding(523,659,784,1046);Yenile();}
  if(D.para<para){int ek=para-D.para;Sor("Paran yetmiyor","₺"+Oyun.F(ek)+" eksik. Sürerek kazanabilir ya da elmasını paraya çevirebilirsin.",resim,("Kapat",KRT2,null),("Elmasla para al",GEMK,()=>Git("magaza")));}
  else if(D.elmas<elmas)Sor("Elmasın yetmiyor",elmas-D.elmas+" elmas eksik. Seviye atladıkça, görev bitirdikçe ve her gün hediyeni aldıkça elmas kazanırsın.",resim,("Kapat",KRT2,null),("Mağazaya git",GEMK,()=>Git("magaza")));
  else if(elmas>0)Sor(ad,elmas+" elmas harcanacak. Kalan: "+(D.elmas-elmas)+".",resim,("Vazgeç",KRT2,null),("Onayla",GEMK,Ode));else Ode();}
 /// <summary>Resimli onay penceresi.</summary>
 void Sor(string bas,string metin,string resim,params (string ad,Color renk,Action f)[] d){var p=Zem(sayfaK,-kSol,-kUst,W+kSol+kSag,H+kUst+kAlt,new Color(.02f,.03f,.04f,.72f),null,0,true);float w=Mathf.Min(360,W-32),rh=dik?150:118,h=rh+124,x=(W-w)/2+kSol,y=(H-h)/2+kUst;var k=Zem(p.transform,x,y,w,h,PAN,null,14,true).transform;Cerceve(k,w,h,14,CIZ);float rw=rh*1.6f;Resim(k,(w-rw)/2,10,rw,rh-8,resim);Sigdir(Yaz(k,16,rh+2,w-32,24,bas,18,YZ,TextAnchor.MiddleCenter));Sigdir(Yaz(k,18,rh+27,w-36,38,metin,13,YZ2,TextAnchor.UpperCenter,false,true),9);float e=(w-20-(d.Length-1)*8)/d.Length;for(int i=0;i<d.Length;i++){var q=d[i];Dgm(k,10+i*(e+8),h-52,e,42,q.ad,15,q.renk,BEY,()=>{Destroy(p.gameObject);q.f?.Invoke();});}}
}
}
