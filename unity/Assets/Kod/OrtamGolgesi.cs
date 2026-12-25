using UnityEngine.Rendering.Universal;
namespace SK{
/// <summary>Ortam gölgesi yalnız ana kamerada çalışır. Araç içi kamera kendi derinliğiyle çizildiği için orada bütün kokpiti karartırdı.</summary>
public class OrtamGolgesi:ScreenSpaceAmbientOcclusion{
 public override void AddRenderPasses(ScriptableRenderer c,ref RenderingData v){if(v.cameraData.renderType==CameraRenderType.Base)base.AddRenderPasses(c,ref v);}
}
}
