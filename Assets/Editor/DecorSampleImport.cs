using System;
using UnityEditor;
using UnityEngine;

public static class DecorSampleImport
{
    // Explicit invocation only. Never reimport unrelated chapter artwork.
    public static void Configure()
    {
        ConfigureSprite("CodePlanterClay", 72);
        ConfigureSprite("CodePlanterTeal", 72);
        ConfigureSprite("CodeBorder", 100);
    }

    private static void ConfigureSprite(string name, int pixelsPerUnit)
    {
        var path = $"Assets/Art/Decor/{name}.png";
        if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            throw new InvalidOperationException($"Missing procedural art sample: {path}");

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.sRGBTexture = true;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.npotScale = TextureImporterNPOTScale.None;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }
}

