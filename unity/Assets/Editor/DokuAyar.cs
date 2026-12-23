using UnityEditor;using UnityEngine;
namespace SK.Duzen{
/// <summary>Assets/Resources/Doku altındaki dokuların içe aktarma ayarları.</summary>
public class DokuAyar:AssetPostprocessor{
 void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Resources/Doku/"))return;var t=(TextureImporter)assetImporter;t.sRGBTexture=false;t.npotScale=TextureImporterNPOTScale.None;t.maxTextureSize=4096;t.mipmapEnabled=true;t.filterMode=FilterMode.Trilinear;t.wrapMode=TextureWrapMode.Repeat;t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=false;var b=TextureImporterFormat.ASTC_6x6;
  if(assetPath.EndsWith("yuzey.png")){var s=new TextureImporterSettings();t.ReadTextureSettings(s);s.textureShape=TextureImporterShape.Texture2DArray;s.flipbookColumns=2;s.flipbookRows=4;t.SetTextureSettings(s);t.anisoLevel=6;b=TextureImporterFormat.ASTC_5x5;}
  else if(assetPath.EndsWith("yaprak.png")){t.wrapMode=TextureWrapMode.Clamp;t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.42f;t.anisoLevel=2;b=TextureImporterFormat.ASTC_5x5;}
  t.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=4096,format=b,compressionQuality=50});}
}
}
