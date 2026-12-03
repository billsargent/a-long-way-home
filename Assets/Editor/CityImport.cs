using UnityEditor; using UnityEngine;
public class CityImport : AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Art")) return;
        var t=(TextureImporter)assetImporter;
        t.maxTextureSize = assetPath.Contains("/Tex/")?1024: assetPath.Contains("/Gen/")?2048:assetPath.Contains("/Vehicles/")||assetPath.EndsWith("_body.png")?1024:512; if(assetPath.Contains("_opacity")){ t.alphaIsTransparency=true; t.mipMapsPreserveCoverage=true; t.alphaTestReferenceValue=.4f; }
        t.mipmapEnabled=true; t.anisoLevel = assetPath.Contains("/Tex/")?4:2;
        if(assetPath.EndsWith("_n.jpg")){ t.textureType=TextureImporterType.NormalMap; t.maxTextureSize=512; }
        if(assetPath.Contains("Leaves")){ t.alphaIsTransparency=true; t.mipMapsPreserveCoverage=true; t.alphaTestReferenceValue=.4f; }
        if(assetPath.Contains("_alpha_")) t.isReadable=false;
    }
    void OnPreprocessModel(){
        if(!assetPath.StartsWith("Assets/Art")) return;
        var m=(ModelImporter)assetImporter;
        if(assetPath.Contains("/Humans/")||assetPath.Contains("/HumanAnim/")){ m.importCameras=false; m.importLights=false; m.animationType=ModelImporterAnimationType.Human; m.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel; m.materialImportMode=assetPath.Contains("/HumanAnim/")?ModelImporterMaterialImportMode.None:ModelImporterMaterialImportMode.ImportStandard; m.importAnimation=assetPath.Contains("/HumanAnim/"); m.animationCompression=ModelImporterAnimationCompression.Optimal; m.importTangents=ModelImporterTangents.None; return; }
        m.importCameras=false; m.importLights=false; m.importVisibility=false;
        m.meshCompression=ModelImporterMeshCompression.Medium;
        m.isReadable=false;
        if(assetPath.Contains("/People/")&&!assetPath.Contains("/Posed/")){ m.animationType=ModelImporterAnimationType.Generic; m.meshCompression=ModelImporterMeshCompression.Off; }
        else { m.animationType=ModelImporterAnimationType.None; m.importAnimation=false; }
        m.importTangents=ModelImporterTangents.None;
        if(assetPath.Contains("/Vehicles/")||assetPath.Contains("/Food/")) m.isReadable=true;
    }
    void OnPreprocessAudio(){ var a=(AudioImporter)assetImporter; a.forceToMono=true; }
}
