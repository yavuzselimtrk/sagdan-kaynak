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
/// <summary>Bir seferde alınan ve seçili araca takılan hazır görünüm.</summary>
public class PremiumSet{public readonly string k,ad,ac;public readonly int elmas;public readonly (string y,string v)[] p;public PremiumSet(string k,string ad,string ac,int elmas,params (string,string)[] p){this.k=k;this.ad=ad;this.ac=ac;this.elmas=elmas;this.p=p;}
 public void Uygula(AracBilgi b,Gorunum g){var u=Montaj.Uygun(b);foreach(var q in p)if(u.Exists(y=>y.k==q.y))g.Koy(q.y,q.v);}
 public bool Sahip{get{foreach(var q in p)if(!Montaj.Var(q.y,q.v))return false;return true;}}
 public bool Takili(AracBilgi b){var g=Kayit.D.Gor(b.k);foreach(var y in Montaj.Uygun(b))foreach(var q in p)if(q.y==y.k&&g.Al(q.y)!=q.v)return false;return true;}}
public static class Magaza{
 /// <summary>DENEME: elmas paketleri ücretsiz verilir. Google Play sürümünde kapanır: Player Settings > Scripting Define Symbols alanına SK_PLAY yazmak yeterli.</summary>
#if SK_PLAY
 public static readonly bool Ucretsiz=false;
#else
 public static readonly bool Ucretsiz=true;
#endif
 public static readonly PremiumSet[] Setler={
  new("cehennem","Cehennem","Alev kaplama, turuncu neon, kırmızı duman",140,("renk","#1f2228"),("kap","alev"),("jant","yildiz"),("jantr","#c9262c"),("neon","#ff7a1a"),("duman","#ff2f3a"),("alev","#ff2f3a")),
  new("siber","Siber Gece","Siber kaplama, mavi neon, buz mavisi ışık izi",220,("kap","siber"),("jant","dovme"),("jantr","#7de0ff"),("neon","#1f8bff"),("far","#58c8ff"),("duman","#1f8bff"),("iz","#1fd8ff")),
  new("saray","Altın Saray","Altın damarlı kaplama, altın jant ve alev",240,("kap","mermer"),("jant","dovme"),("jantr","#c8952a"),("kal","#ffc61a"),("film","#5a4413"),("alev","#ffb52a"),("iz","#ffb52a")),
  new("cini","Çini Ustası","İznik çinisi kaplama, telli mavi jant",150,("kap","cini"),("jant","tel"),("jantr","#2460b8"),("kal","#2460b8"),("neon","#1f8bff"),("duman","#1f8bff")),
  new("galaksi","Galaksi","Yıldızlı kaplama, gökkuşağı neon ve duman",290,("kap","galaksi"),("jant","dovme"),("jantr","#f2f2f2"),("neon","gok"),("duman","gok"),("iz","#a24bff"),("film","#4a1440")),
  new("pist","Pist Günü","Yarış kaplaması, pist kanadı ve body kit",170,("renk","#d8d4c6"),("kap","pist"),("cik","n34"),("kit","2"),("sp","3"),("jant","on"),("jantr","#1c1e22"),("kal","#c9262c"),("duman",""))};
 public static PremiumSet Set(string k)=>Array.Find(Setler,s=>s.k==k);
 /// <summary>Setlerin gösterileceği ve takılacağı araç: kullanılan araba; motorda ya da boyası değişmeyen araçta Boğaz GT gösterilir.</summary>
 public static string SetAraci=>SetTakilir?Kayit.D.arac:"gt";public static bool SetTakilir{get{var b=AracBilgi.Bul(Kayit.D.arac);return!b.Moto&&!b.sabit&&Depo.Oyuncu[b.k].L<9;}}
 // bir kez alınan, kalıcı ayrıcalıklar
 public static readonly (string k,string ad,string ac,string resim,int elmas)[] Kartlar={("vip:para","Usta Şoför Kartı","Her sürüşte kazandığın para kalıcı olarak %50 artar","urun:kartpara",300),("vip:elmas","Elmas Kart","Günlük hediyedeki elmaslar kalıcı olarak ikiye katlanır","urun:kartelmas",250)};
 public static int HediyeElmas(int i)=>Hediye[i].elmas*(Kayit.D.parca.Contains("vip:elmas")?2:1);
 public static IOdeme Odeme;
 // k: Play Console'da açılacak ürün kimliği
 public static readonly Paket[] Elmas={new("elmas_60","Bir avuç","urun:elmas1",60,0),new("elmas_160","Yığın","urun:elmas2",160,0),new("elmas_360","Kese","urun:elmas3",360,0),new("elmas_800","Sandık","urun:elmas4",800,0),new("elmas_2000","Hazine","urun:elmas5",2000,0,"En büyük")};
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
 public static (int para,int elmas) HediyeAl(){if(!HediyeVar)return(0,0);var d=Kayit.D;int i=HediyeSira;var h=(para:Hediye[i].para,elmas:HediyeElmas(i));d.para+=h.para;d.elmas+=h.elmas;d.hediyeGun=Bugun;d.hediyeSira=i+1;Kayit.Yaz();return h;}
}
public partial class Arayuz{
 void MagazaS(){var k=Panel(null,out float w,out float h,false);float e,y=0;bool acik=Magaza.Odeme!=null&&Magaza.Odeme.Hazir;int ns=dik?3:5;float iw=w-20;e=(iw-(ns-1)*8)/ns;float c=e/1.6f+66;int es=(Magaza.Elmas.Length+ns-1)/ns;int np=dik?2:4;float ep=(iw-(np-1)*8)/np,cp=ep/1.6f+66;int ps=(Magaza.Para.Length+np-1)/np;bool bed=Magaza.Ucretsiz&&!acik;int nt=dik?2:3;float et=(iw-(nt-1)*8)/nt,ct=et/1.6f+88;int ts=(Magaza.Setler.Length+nt-1)/nt;int nk=dik?1:2;float ek=(iw-(nk-1)*8)/nk;const float ck=92;int ks=(Magaza.Kartlar.Length+nk-1)/nk;float boy=30+92+14+30+22+ts*(ct+8)+10+30+ks*(ck+8)+10+30+es*(c+8)+(acik?0:26)+10+30+ps*(cp+8);var l=Liste(k,10,8,iw,h-16,boy);
  // günlük hediye
  Yaz(l,2,y,220,26,"Günlük hediye",17,YZ);Yaz(l,iw-220,y,218,26,Magaza.HediyeVar?"Bugünkü hediyen hazır":"Yarın yeniden gel",12,YZ2,TextAnchor.MiddleRight,false);y+=30;float g=(iw-6*6)/7;int hs=Magaza.HediyeVar?Magaza.HediyeSira:(D.hediyeSira+6)%7;for(int i=0;i<7;i++){var q=(para:Magaza.Hediye[i].para,elmas:Magaza.HediyeElmas(i));bool bu=i==hs&&Magaza.HediyeVar,al=i<hs||i==hs&&!Magaza.HediyeVar;var z=Kart(l,i*(g+6),y,g,86,bu,bu?()=>{var v=Magaza.HediyeAl();Ses.Ding(523,659,784,1046);Yenile();Sor("Günlük hediye",(v.para>0?"₺"+Oyun.F(v.para):"")+(v.para>0&&v.elmas>0?" ve ":"")+(v.elmas>0?v.elmas+" elmas":"")+" hesabına eklendi.","urun:hediye",("Tamam",OTO,null));}:null);Sigdir(Yaz(z,2,4,g-4,14,"Gün "+(i+1),11,bu?SAR:YZ2,TextAnchor.MiddleCenter));float r=Mathf.Min(g-6,46);Resim(z,(g-r)/2,20,r,r,q.elmas>0?"ikon:elmas":"ikon:altin",al?.30f:1);bool iki=!al&&g<64&&q.elmas>0&&q.para>0;Sigdir(Yaz(z,2,iki?55:66,g-4,iki?29:16,al?"Alındı":q.elmas>0?(q.para>0?"₺"+Oyun.F(q.para)+(iki?"\n+":"+")+q.elmas:q.elmas.ToString()):"₺"+Oyun.F(q.para),12,al?YZ2:YZ,TextAnchor.MiddleCenter),7);}y+=92+14;
  // premium setler: seçili araca takılmış hâliyle
  var sb=AracBilgi.Bul(D.arac);bool st=Magaza.SetTakilir;Yaz(l,2,y,220,26,"Premium setler",17,YZ);y+=26;Sigdir(Yaz(l,2,y,iw-4,20,st?sb.ad+" üstünde gösteriliyor. Alınca parçalar senin olur ve bu araca takılır.":"Setler arabalara takılır. Takmak için garajdan bir araba seç; aldığın parçalar sende kalır.",12,YZ2,TextAnchor.MiddleLeft,false),8);y+=26;for(int i=0;i<Magaza.Setler.Length;i++){var s=Magaza.Setler[i];bool sa=s.Sahip,tk=sa&&st&&s.Takili(sb);var z=Kart(l,i%nt*(et+8),y+i/nt*(ct+8),et,ct,tk,null);Resim(z,3,3,et-6,(et-6)/1.6f,"set:"+s.k);Sigdir(Yaz(z,8,ct-84,et-16,18,s.ad,14,YZ),9);Sigdir(Yaz(z,8,ct-66,et-16,28,s.ac,11,YZ2,TextAnchor.UpperLeft,false,true),8);
   void Tk(){if(Magaza.SetTakilir){s.Uygula(sb,D.Gor(sb.k));G.AracKur(D.arac);}Kayit.Yaz();}var d=Dgm(z,6,ct-34,et-12,28,!sa?"":tk?"Takılı":st?"Tak":"Senin",13,sa?KRT2:GEMK,sa?tk?SAR:YZ:BEY,()=>{if(sa){if(st&&!tk){Tk();Yenile();}}else Harca(0,s.elmas,s.ad+" seti","set:"+s.k,()=>{foreach(var q in s.p)Montaj.Ekle(q.y,q.v);Tk();});});if(!sa)Bedel(d.transform,4,0,et-20,28,0,s.elmas,14,BEY,true);d.interactable=!sa||st&&!tk;}y+=ts*(ct+8)+10;
  Yaz(l,2,y,220,26,"Kalıcı ayrıcalıklar",17,YZ);y+=30;for(int i=0;i<Magaza.Kartlar.Length;i++){var s=Magaza.Kartlar[i];bool sa=D.parca.Contains(s.k);var z=Kart(l,i%nk*(ek+8),y+i/nk*(ck+8),ek,ck,sa,null);float rw=(ck-6)*1.6f;Resim(z,3,3,rw,ck-6,s.resim);Sigdir(Yaz(z,rw+12,8,ek-rw-20,18,s.ad,14,YZ),9);Sigdir(Yaz(z,rw+12,27,ek-rw-20,30,s.ac,11,YZ2,TextAnchor.UpperLeft,false,true),8);if(sa)Yaz(z,rw+12,ck-32,ek-rw-20,24,"Senin",13,YES);else{var d=Dgm(z,rw+12,ck-34,Mathf.Min(120,ek-rw-20),26,"",13,GEMK,BEY,()=>Harca(0,s.elmas,s.ad,s.resim,()=>D.parca.Add(s.k)));Bedel(d.transform,4,0,Mathf.Min(120,ek-rw-20)-8,26,0,s.elmas,14,BEY,true);}}y+=ks*(ck+8)+10;
  Yaz(l,2,y,220,26,"Elmas",17,YZ);y+=30;for(int i=0;i<Magaza.Elmas.Length;i++){var p=Magaza.Elmas[i];float x=i%ns*(e+8),yy=y+i/ns*(c+8);var z=Kart(l,x,yy,e,c,false,null);Resim(z,3,3,e-6,(e-6)/1.6f,p.resim);if(p.etiket!=""){var t=Zem(z,6,6,Mathf.Min(e-12,p.etiket.Length*5.6f+12),16,SAR,null,4);Sigdir(Yaz(t.transform,3,0,Mathf.Min(e-12,p.etiket.Length*5.6f+12)-6,16,p.etiket,10,INK,TextAnchor.MiddleCenter),7);}Sigdir(Yaz(z,8,c-62,e-16,14,p.ad,11,YZ2,TextAnchor.MiddleLeft,false));Bedel(z,8,c-50,e-16,18,0,p.elmas,16,YZ);var d=Dgm(z,6,c-32,e-12,26,acik?Magaza.Odeme.Fiyat(p.k):bed?"Ücretsiz al":"Yakında",13,acik||bed?OTO:KRT2,acik||bed?BEY:YZ2,()=>{if(bed){D.elmas+=p.elmas;Kayit.Yaz();Ses.Ding(523,659,784,1046);Yenile();Bilgi(p.elmas+" elmas hesabına eklendi.");return;}if(!acik)return;Magaza.Odeme.Al(p.k,o=>{if(sayfa=="magaza")Yenile();Bilgi(o?p.elmas+" elmas hesabına eklendi.":"Satın alma tamamlanmadı, ücret alınmadı.");});});d.interactable=acik||bed;}y+=es*(c+8);
  if(!acik){Sigdir(Yaz(l,2,y,iw-4,22,bed?"Deneme sürümünde elmaslar ücretsiz.":"Elmas satışı oyun Google Play’de yayınlanınca açılacak. Şimdilik elması seviye atlayarak, görevlerden ve günlük hediyeden kazanırsın.",11,YZ2,TextAnchor.MiddleLeft,false,true),8);y+=26;}y+=10;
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
