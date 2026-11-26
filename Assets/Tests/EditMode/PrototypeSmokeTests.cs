using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Repaired.Tests
{
    public sealed class PrototypeSmokeTests
    {
        [Test]
        public void PrototypeSceneIsImported()
        {
            var sceneNames = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(Path.GetFileNameWithoutExtension);

            Assert.That(sceneNames, Does.Contain("Prototype"));
        }
    }
}
