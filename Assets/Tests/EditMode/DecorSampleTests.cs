using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class DecorSampleTests
{
    [TestCase("CodePlanterClay", 96, 72)]
    [TestCase("CodePlanterTeal", 96, 72)]
    [TestCase("CodeBorder", 16, 100)]
    public void ImportedSampleRetainsSpriteSizeAndRenderingSettings(string name, int size, int ppu)
    {
        var path = $"Assets/Art/Decor/{name}.png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        Assert.That(sprite, Is.Not.Null, path);
        Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(size, size)));
        Assert.That(sprite.pixelsPerUnit, Is.EqualTo((float)ppu));
        Assert.That(sprite.texture.width, Is.EqualTo(size));
        Assert.That(sprite.texture.height, Is.EqualTo(size));
        Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Bilinear));
        Assert.That(sprite.texture.wrapMode, Is.EqualTo(TextureWrapMode.Clamp));

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        Assert.That(settings.spriteMeshType, Is.EqualTo(SpriteMeshType.FullRect));
        Assert.That(settings.spriteGenerateFallbackPhysicsShape, Is.False);
        Assert.That(importer.sRGBTexture, Is.True);
        Assert.That(importer.alphaIsTransparency, Is.True);
        Assert.That(importer.mipmapEnabled, Is.False);
        Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
    }
}

