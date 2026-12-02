using UnityEditor; using UnityEngine;
public class CityImport : AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Art")) return;
        var t=(TextureImporter)assetImporter;
        t.maxTextureSize = assetPath.Contains("/Tex/")?1024: assetPath.Contains("/Gen/")?2048:512;
        t.mipmapEnabled=true; t.anisoLevel = assetPath.Contains("/Tex/")?4:2;
        if(assetPath.EndsWith("_n.jpg")){ t.textureType=TextureImporterType.NormalMap; t.maxTextureSize=512; }
        if(assetPath.Contains("Leaves")){ t.alphaIsTransparency=true; t.mipMapsPreserveCoverage=true; t.alphaTestReferenceValue=.4f; }
        if(assetPath.Contains("_alpha_")) t.isReadable=false;
    }
    void OnPreprocessModel(){
        if(!assetPath.StartsWith("Assets/Art")) return;
        var m=(ModelImporter)assetImporter;
        m.importCameras=false; m.importLights=false; m.importVisibility=false;
        m.meshCompression=ModelImporterMeshCompression.Medium;
        m.isReadable=false;
        if(assetPath.Contains("/People/")&&!assetPath.Contains("/Posed/")){ m.animationType=ModelImporterAnimationType.Generic; m.meshCompression=ModelImporterMeshCompression.Off; }
        else { m.animationType=ModelImporterAnimationType.None; m.importAnimation=false; }
        m.importTangents=ModelImporterTangents.None;
        if(assetPath.Contains("/Posed/")||assetPath.Contains("/Food/")) m.isReadable=true;
    }
    void OnPreprocessAudio(){ var a=(AudioImporter)assetImporter; a.forceToMono=true; }
}
