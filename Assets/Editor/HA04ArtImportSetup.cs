using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Explicit scoped importer only. No scene/prefab/controller or automatic import hook.
public static class HA04ArtImportSetup
{
    public const string ManifestPath="Assets/Art/HA04ArtIntakeManifest.json";
    [Serializable] public sealed class Manifest { public Entry[] assets; }
    [Serializable] public sealed class Entry { public string role,path,status;public float ppu,pivotX,pivotY;public int maxSize;public Size derivedStats; }
    [Serializable] public sealed class Size { public int width,height; }
    [Serializable] public sealed class ImportRow { public string path,guid,filter,compression,wrap,mesh;public int width,height,maxSize;public float ppu,pivotX,pivotY;public bool sRGB,alphaIsTransparency,mipmaps; }
    [Serializable] public sealed class Report { public string verifiedUtc;public int selected;public ImportRow[] imports; }
    public static Entry[] Selected()
    {
        var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
        var rows=manifest.assets.Where(e=>!string.IsNullOrEmpty(e.path)).ToArray();
        if(rows.Length!=22)throw new InvalidOperationException("Expected exactly22 approved selected images.");
        if(rows.Any(e=>!e.path.StartsWith("Assets/Art/",StringComparison.Ordinal) || !e.path.EndsWith(".png",StringComparison.Ordinal)))throw new InvalidOperationException("Unexpected import path.");
        return rows;
    }
    [MenuItem("Repaired/HA04/Configure Approved Art Intake Only")]
    public static void Configure()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode only.");
        foreach(var entry in Selected())
        {
            if(!File.Exists(entry.path))throw new FileNotFoundException(entry.path);
            if(AssetImporter.GetAtPath(entry.path) is not TextureImporter importer)throw new InvalidOperationException("Import approved file first: "+entry.path);
            // Celestia image and GUID reused; correct settings only in this isolated copied meta.
            importer.textureType=TextureImporterType.Sprite;importer.textureShape=TextureImporterShape.Texture2D;importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=entry.ppu;importer.sRGBTexture=true;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
            importer.mipmapEnabled=false;importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=entry.maxSize;importer.npotScale=TextureImporterNPOTScale.None;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
            settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(entry.pivotX,entry.pivotY);settings.spriteGenerateFallbackPhysicsShape=false;
            importer.SetTextureSettings(settings);importer.SaveAndReimport();Validate(entry);
        }
        WriteReport();Debug.Log("HA04_ART_IMPORTS_PASS:22 approved sprites configured/validated; no scene changes.");
    }
    public static void Validate(Entry entry)
    {
        var importer=AssetImporter.GetAtPath(entry.path) as TextureImporter;
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(entry.path);
        if(!importer || !sprite)throw new InvalidOperationException("Missing sprite/importer: "+entry.path);
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
        bool valid=importer.textureType==TextureImporterType.Sprite && importer.textureShape==TextureImporterShape.Texture2D && importer.spriteImportMode==SpriteImportMode.Single &&
            Mathf.Approximately(importer.spritePixelsPerUnit,entry.ppu) && importer.sRGBTexture && importer.alphaIsTransparency &&
            !importer.mipmapEnabled && importer.filterMode==FilterMode.Bilinear && importer.wrapMode==TextureWrapMode.Clamp &&
            importer.textureCompression==TextureImporterCompression.Uncompressed && importer.maxTextureSize>=entry.maxSize &&
            settings.spriteMeshType==SpriteMeshType.FullRect && !settings.spriteGenerateFallbackPhysicsShape &&
            sprite.texture.width==entry.derivedStats.width && sprite.texture.height==entry.derivedStats.height &&
            Vector2.Distance(sprite.pivot,new Vector2(entry.pivotX*sprite.rect.width,entry.pivotY*sprite.rect.height))<.01f;
        if(!valid)throw new InvalidOperationException("Approved sprite import mismatch: "+entry.path);
    }
    public static void WriteReport()
    {
        var rows=Selected().Select(entry=>{
            Validate(entry);var importer=(TextureImporter)AssetImporter.GetAtPath(entry.path);var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(entry.path);
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
            return new ImportRow {path=entry.path,guid=AssetDatabase.AssetPathToGUID(entry.path),width=sprite.texture.width,height=sprite.texture.height,maxSize=importer.maxTextureSize,ppu=importer.spritePixelsPerUnit,pivotX=sprite.pivot.x/sprite.rect.width,pivotY=sprite.pivot.y/sprite.rect.height,filter=importer.filterMode.ToString(),compression=importer.textureCompression.ToString(),wrap=importer.wrapMode.ToString(),mesh=settings.spriteMeshType.ToString(),sRGB=importer.sRGBTexture,alphaIsTransparency=importer.alphaIsTransparency,mipmaps=importer.mipmapEnabled};
        }).ToArray();
        const string output="Docs/Verification/HA04-Art-ImportSettings.json";Directory.CreateDirectory(Path.GetDirectoryName(output));
        File.WriteAllText(output,JsonUtility.ToJson(new Report {verifiedUtc=DateTime.UtcNow.ToString("O"),selected=rows.Length,imports=rows},true));
    }
}