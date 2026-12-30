using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class HA04ArtIntakeTests
{
    private static Type Setup=>Type.GetType("HA04ArtImportSetup, Assembly-CSharp-Editor",true);
    [Test]
    public void All22SelectedImagesRetainExpectedUnityImportSettings()
    {
        var entries=(Array)Setup.GetMethod("Selected").Invoke(null,null);Assert.AreEqual(22,entries.Length);
        foreach(var entry in entries)Setup.GetMethod("Validate").Invoke(null,new[]{entry});
    }
    [Test]
    public void ApprovedCelestiaGuidAndBaselineAreReused()
    {
        const string path="Assets/Art/Characters/Celestia/Celestia-idle-v04.png";
        Assert.AreEqual("7c95f8e7ecf151543a63f62041ca171d",AssetDatabase.AssetPathToGUID(path));
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);Assert.IsNotNull(sprite);
        Assert.AreEqual(new Vector2(256,256),sprite.rect.size);Assert.AreEqual(new Vector2(128,16),sprite.pivot);Assert.AreEqual(128,sprite.pixelsPerUnit);
    }
    [Test]
    public void NativeThreeToOneStreetLayersAreNotClampedTo2048()
    {
        foreach(var name in new[]{"StreetSky","StreetDistantTown","StreetPavement"}){
            var path="Assets/Art/World/Street/"+name+".png";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.IsNotNull(sprite);Assert.AreEqual(2172,sprite.texture.width);Assert.AreEqual(724,sprite.texture.height);
            Assert.GreaterOrEqual(((TextureImporter)AssetImporter.GetAtPath(path)).maxTextureSize,4096);
        }
    }
    [Test]
    public void ExcludedCountersStayOutsideUnityAssets()
    {
        foreach(var file in Directory.GetFiles("Assets/Art","*.png",SearchOption.AllDirectories)){
            Assert.IsFalse(file.Contains("Bakery-display-counter"));Assert.IsFalse(file.Contains("MechanicShop-counter"));
        }
        Assert.IsTrue(File.Exists("Assets/Art/World/Props/UniversalShopCounter.png"));
        Assert.AreEqual(22,Directory.GetFiles("Assets/Art","*.png",SearchOption.AllDirectories).Length);
    }
}