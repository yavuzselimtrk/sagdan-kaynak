using UnityEngine;
namespace SK{
/// <summary>Yüksek grafikte son görüntü: parlak yüzeylerde hâle, kenar karartma, renk ayarı.</summary>
public class Son:MonoBehaviour{
 Material m;
 void OnRenderImage(RenderTexture a,RenderTexture b){if(!m)m=new Material(Depo.SonS);int w=Mathf.Max(8,a.width/4),h=Mathf.Max(8,a.height/4);RenderTexture Y(int k)=>RenderTexture.GetTemporary(w/k,h/k,0,RenderTextureFormat.Default);
  var p=Y(1);var q=Y(2);var r=Y(2);p.filterMode=q.filterMode=r.filterMode=FilterMode.Bilinear;Graphics.Blit(a,p,m,0);Graphics.Blit(p,q);m.SetVector("_Yon",new Vector4(1.6f,0));Graphics.Blit(q,r,m,1);m.SetVector("_Yon",new Vector4(0,1.6f));Graphics.Blit(r,q,m,1);m.SetVector("_Yon",new Vector4(3.4f,0));Graphics.Blit(q,r,m,1);m.SetVector("_Yon",new Vector4(0,3.4f));Graphics.Blit(r,q,m,1);
  m.SetTexture("_Hale",q);Graphics.Blit(a,b,m,2);RenderTexture.ReleaseTemporary(p);RenderTexture.ReleaseTemporary(q);RenderTexture.ReleaseTemporary(r);}
 void OnDestroy(){if(m)Destroy(m);}
}
}
