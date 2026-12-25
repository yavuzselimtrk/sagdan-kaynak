using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;using UnityEngine.Rendering.Universal;
namespace SK{
/// <summary>URP çizim hattının oyundan yönetilen kısmı: kameralar, gölge haritası, ışık parlaması ve ortam gölgesi. Hat ayar dosyalarını Kurulum üretir (Assets/Ayar).</summary>
public static class Cizim{
 /// <summary>Çizici sıraları: ana çizicide ortam gölgesi vardır, yalın olan ayna, küçük resim ve ekran kamerasında kullanılır.</summary>
 public const int ANA=0,YALIN=1;
 public static UniversalRenderPipelineAsset Ayar=>GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
 /// <summary>Yardımcı kamera: gölgesiz, son görüntü işlemi olmadan.</summary>
 public static void Yalin(Camera k){var d=k.GetUniversalAdditionalCameraData();d.SetRenderer(YALIN);d.renderShadows=false;d.renderPostProcessing=false;d.volumeLayerMask=0;d.requiresColorOption=d.requiresDepthOption=CameraOverrideOption.Off;}
 /// <summary>Ortam gölgesini (köşe ve araç altı koyulaşması) açar, kapatır.</summary>
 public static void Ortam(bool a){var h=Ayar;if(!h)return;foreach(var c in h.rendererDataList)if(c)foreach(var f in c.rendererFeatures)if(f is ScreenSpaceAmbientOcclusion&&f.isActive!=a)f.SetActive(a);}
}
public partial class Oyun{
 static readonly int H_GOLB=Shader.PropertyToID("_SkGolB"),H_HDR=Shader.PropertyToID("_SkHdr");Camera ekranK;VolumeProfile sonP;
 void UrpKur(){if(!Cizim.Ayar)Debug.LogError("SK: URP ayarı yok. Menüden Sağdan Kaynak > Projeyi hazırla çalıştırılmalı.");
  var d=cam.GetUniversalAdditionalCameraData();d.renderShadows=true;d.volumeLayerMask=1;d.requiresColorOption=d.requiresDepthOption=CameraOverrideOption.Off;
  // sahne dokuya çizildiği için ekrana çizen bir kamera kalmaz; URP arayüzü ancak böyle bir kamerayla çizer
  ekranK=new GameObject("Ekran kamerası").AddComponent<Camera>();ekranK.cullingMask=0;ekranK.clearFlags=CameraClearFlags.SolidColor;ekranK.backgroundColor=Color.black;ekranK.depth=50;ekranK.allowHDR=ekranK.allowMSAA=ekranK.useOcclusionCulling=false;Cizim.Yalin(ekranK);
  sonP=ScriptableObject.CreateInstance<VolumeProfile>();var b=sonP.Add<Bloom>();b.threshold.Override(1);b.intensity.Override(.55f);b.scatter.Override(.62f);b.downscale.Override(BloomDownscaleMode.Quarter);b.maxIterations.Override(4);
  var v=sonP.Add<Vignette>();v.intensity.Override(.22f);v.smoothness.Override(.45f);sonP.Add<ColorAdjustments>().saturation.Override(3);
  var o=new GameObject("Son görüntü").AddComponent<Volume>();o.isGlobal=true;o.sharedProfile=sonP;}
 /// <summary>Işık parlaması: sahne geniş aralıklı dokuya çizilir, yalnız beyazı aşan ışıklar hâle yapar.</summary>
 void Parilti(bool a){cam.GetUniversalAdditionalCameraData().renderPostProcessing=a;cam.allowHDR=a;Shader.SetGlobalFloat(H_HDR,a?1:0);}
 /// <summary>Gölge haritası. İki kademede harita ikiye bölünür: yakın yarı çok daha keskindir.</summary>
 void GolgeHat(float uz,int boy,int kademeN,int yumusak){bool v=uz>0;gunes.shadows=v?LightShadows.Hard:LightShadows.None;Shader.SetGlobalVector(H_GOLU,v?new Vector4(uz*.78f,uz*.97f,yumusak,kademeN):Vector4.zero);Shader.SetGlobalVector(H_GOLB,new Vector4(1f/boy,(kademeN==2?2f:1f)/boy,(kademeN==2?4f:2f)/boy,0));
  var h=Cizim.Ayar;if(!h)return;h.shadowDistance=Mathf.Max(1,uz);h.mainLightShadowmapResolution=boy;h.shadowCascadeCount=kademeN;h.cascade2Split=.22f;}
 /// <summary>Araç içi kamerası ana kameranın üstüne çizilir.</summary>
 void KokpitBagla(){var d=koK.GetUniversalAdditionalCameraData();d.renderType=CameraRenderType.Overlay;d.renderShadows=d.renderPostProcessing=false;d.volumeLayerMask=0;cam.GetUniversalAdditionalCameraData().cameraStack.Add(koK);}
}
}
