using UnityEditor;using UnityEngine;
namespace SK.Duzen{
/// <summary>Assets/Resources/Doku altındaki dokuların içe aktarma ayarları.</summary>
public class DokuAyar:AssetPostprocessor{
 void OnPreprocessTexture(){if(assetPath.StartsWith("Assets/Resources/Kaplama/")||assetPath.StartsWith("Assets/Resources/Vitrin/")){var k=(TextureImporter)assetImporter;bool v=assetPath.Contains("/Vitrin/");k.sRGBTexture=true;k.npotScale=TextureImporterNPOTScale.None;k.mipmapEnabled=!v;k.filterMode=v?FilterMode.Bilinear:FilterMode.Trilinear;k.anisoLevel=v?1:4;k.wrapMode=TextureWrapMode.Clamp;k.alphaIsTransparency=true;k.maxTextureSize=1024;k.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=1024,format=v?TextureImporterFormat.ASTC_4x4:TextureImporterFormat.ASTC_6x6,compressionQuality=50});return;}
  if(!assetPath.StartsWith("Assets/Resources/Doku/"))return;var t=(TextureImporter)assetImporter;t.sRGBTexture=false;t.npotScale=TextureImporterNPOTScale.None;t.maxTextureSize=4096;t.mipmapEnabled=true;t.filterMode=FilterMode.Trilinear;t.wrapMode=TextureWrapMode.Repeat;t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=false;var b=TextureImporterFormat.ASTC_6x6;
  if(assetPath.EndsWith("yuzey.png")){var s=new TextureImporterSettings();t.ReadTextureSettings(s);s.textureShape=TextureImporterShape.Texture2DArray;s.flipbookColumns=2;s.flipbookRows=4;t.SetTextureSettings(s);t.anisoLevel=6;b=TextureImporterFormat.ASTC_5x5;}
  else if(assetPath.EndsWith("yaprak.png")){t.wrapMode=TextureWrapMode.Clamp;t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.42f;t.anisoLevel=2;b=TextureImporterFormat.ASTC_5x5;}
  t.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=4096,format=b,compressionQuality=50});}
}
}
