using UnityEngine;
namespace SK{
/// <summary>Motosiklet kameraları. Kural: motor yatar, ufuk yatmaz. Kamera motoru ani hareketsiz, yumuşak bir yayla izler.</summary>
public partial class Oyun{
 float mkX,mkHiz,kafaY,kafaH;
 void MotoTakip(Transform tr,Vector3 p,bool yakin,bool otur,float dt,float jx,float jy){float h=yakin?1.7f:2.35f,z=yakin?3.6f:5.4f,kd=otur?9:dt,hx=P.x*.93f;
  if(otur){mkX=hx;mkHiz=0;}else if(dt>0)mkX=Mathf.SmoothDamp(mkX,hx,ref mkHiz,yakin?.13f:.16f,99,dt);
  tr.position=new Vector3(mkX+jx,Le(p.y,h*(pvk>1?1.35f:1)+P.y*.9f,M1(kd*(P.y>0?7:4)))+jy,Le(p.z,-(z+P.v*.018f),M1(kd*4)));
  // bakış motora az döner: şerit değişince görüntü sağa sola savrulmaz, motor ekranda hafifçe kayar
  tr.LookAt(new Vector3(mkX+(P.x-mkX)*.35f+jx+Cl(Yol.X(38)*.21f,-1.6f,1.6f),(yakin?1.35f:1.5f)+P.y*.75f,9));}
 /// <summary>Sürücü gözü: baş gövdeyle birlikte kayar (gidon kadrajda kalır), bakış ise dik durur.</summary>
 void MotoGoz(Transform tr,Vector3 goz,Vector3 sar,Quaternion bak,bool nar,bool otur,float dt){if(otur){kafaY=P.ln;kafaH=0;}else if(dt>0)kafaY=Mathf.SmoothDamp(kafaY,P.ln,ref kafaH,.08f,99,dt);
  var v=Depo.Z(kafaY*.88f-P.ln)*(plB.localPosition+plB.localRotation*goz);tr.position=pl.TransformPoint(v)+sar;
  tr.rotation=Depo.Y(P.yaw*.45f)*bak*Depo.Z(Cl(kafaY*.14f,-.09f,.09f))*Depo.X(Cl(P.wh*.45f+(P.y>.05f?P.pi*.5f:0),-.5f,.5f)-(nar?.30f:.27f));}
}
}
