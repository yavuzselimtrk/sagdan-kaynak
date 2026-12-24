using System.Collections.Generic;using UnityEngine;
namespace SK{
/// <summary>Garajdan takılan sürüş efektleri: renkli lastik dumanı, egzoz alevi ve arka lambaların bıraktığı ışık izi.</summary>
public partial class Oyun{
 string dumK="",aleK="",izK="";bool alevDene;const int IS=14;readonly Vector3[] isG=new Vector3[IS*2];int isN;Mesh isM;MeshRenderer isR;Vector3[] isV;Color[] isC;
 /// <summary>Seçilen rengin o anki değeri; "gok" zamanla döner.</summary>
 static Color EfRenk(string k)=>k=="gok"?Color.HSVToRGB(Time.unscaledTime*.35f%1,.80f,1):Hex(k);
 void EfektKur(Gorunum g){dumK=g.Al("duman");aleK=g.Al("alev");izK=g.Al("iz");Color a=aleK==""?new Color(0,0,0,0):EfRenk(aleK);if(aleK!="")a.a=1;alevM.SetColor("_Renk",a);isN=0;if(izK!=""&&!isR)IzikKur();if(isR)isR.enabled=false;}
 void IzikKur(){isV=new Vector3[IS*4];isC=new Color[IS*4];isM=new Mesh{name="Işık izi"};isM.MarkDynamic();var ix=new int[(IS-1)*12];int n=0;for(int s=0;s<2;s++)for(int i=0;i<IS-1;i++){int b=(s*IS+i)*2;ix[n++]=b;ix[n++]=b+2;ix[n++]=b+1;ix[n++]=b+1;ix[n++]=b+2;ix[n++]=b+3;}isM.vertices=isV;isM.colors=isC;isM.SetTriangles(ix,0,false);isM.bounds=DEV;isR=Basit("Işık izi",isM,new Material(Depo.Isik),dunya);isR.localBounds=DEV;}
 // Her 0,7 metrede bir nokta bırakılır; en yenisi hep lambanın üstündedir
 void IsikIzi(bool oyun){if(izK==""||!isR)return;bool ac=oyun&&P.v>7&&P.y<.6f&&!pv.moto||oyun&&pv.moto&&P.v>7&&P.fall<=0;if(!ac){isN=0;isR.enabled=false;return;}
  float en=pv.moto?.06f:pvw*.74f,y=(pv.moto?.72f:pv.r*.56f)*pvk+P.y,s0=P.s-pvL*.5f-.02f;Vector3 A(int s)=>new(P.x+(s==0?-en:en),y,s0);
  if(isN==0||s0-isG[1].z>.7f){int k=Mathf.Min(isN,IS-1);for(int s=0;s<2;s++)for(int i=k;i>0;i--)isG[s*IS+i]=isG[s*IS+i-1];isN=k+1;if(isN==1)for(int s=0;s<2;s++)isG[s*IS+1]=A(s);isN=Mathf.Max(2,isN);}
  for(int s=0;s<2;s++)isG[s*IS]=A(s);float gc=Mathf.Clamp01((P.v-7)/12)*1.15f;bool gk=izK=="gok";var r=EfRenk(izK)*gc;for(int s=0;s<2;s++)for(int i=0;i<IS;i++){var p=isG[s*IS+Mathf.Min(i,isN-1)];float t=1-i/(float)(IS-1),h=.03f+.05f*t;int b=(s*IS+i)*2;if(gk)r=Color.HSVToRGB(Mathf.Repeat(i*.075f-Time.unscaledTime*.35f,1),.85f,1)*gc;p.z-=P.s;isV[b]=p-Vector3.right*h;isV[b+1]=p+Vector3.right*h;isC[b]=isC[b+1]=r*(t*t);}
  isM.vertices=isV;isM.colors=isC;isR.enabled=true;}
}
}
