using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Repaired.Tests
{
    public sealed class NotebookProgressTests
    {
        // Editor test asmdefs cannot reference the predefined gameplay assembly.
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private GameObject session;
        private Component progress;
        private Component inventory;
        private Scene testScene;

        [SetUp]
        public void SetUp()
        {
            testScene = EditorSceneManager.NewPreviewScene();
            CreateSession();
        }

        private void CreateSession()
        {
            session = CreateObject("Temporary chapter session");
            inventory = AddRuntimeComponent("Inventory");
            progress = AddRuntimeComponent("PrototypeProgress");
            SetField(progress, "inventory", inventory);
            Call(progress, "Awake");
        }

        [TearDown]
        public void TearDown()
        {
            if (testScene.IsValid()) EditorSceneManager.ClosePreviewScene(testScene);
        }

        [Test]
        public void SuccessfulMeasurementAddsOneClueAndLinkage()
        {
            BeginMeasurement();
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(true));
            AssertState("ReturnToMara", "Return to Mara", true, true);
        }

        [Test]
        public void EarlyAndRepeatedAwardsPreserveChapterState()
        {
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(false));
            AssertState("AwaitingRequest", "Talk to Mara", false, false);

            BeginMeasurement();
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(true));
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(false));
            AssertState("ReturnToMara", "Return to Mara", true, true);
        }

        [Test]
        public void RejectedInventoryGrantDoesNotAddEvidence()
        {
            BeginMeasurement();
            Assert.That(Call(inventory, "TryAdd", Linkage), Is.EqualTo(true));
            LogAssert.Expect(LogType.Error, "Measurement requires a configured inventory without a replacement linkage.");
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(false));
            AssertState("MeasureLinkage", "Measure the reference linkage", false, true);
        }

        [Test]
        public void ActivatingLocationsPreservesEarnedClueAndObjective()
        {
            BeginMeasurement();
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(true));
            var manager = AddRuntimeComponent("LocationManager");
            var locationType = manager.GetType().GetNestedType("LocationDefinition", BindingFlags.NonPublic);
            string[] ids = { "IvoWorkshop", "VillageStreet", "RepairShop" };
            var roots = new GameObject[ids.Length];
            Array definitions = Array.CreateInstance(locationType, ids.Length);
            for (int index = 0; index < ids.Length; index++)
            {
                var definition = Activator.CreateInstance(locationType, true);
                roots[index] = CreateObject(ids[index]);
                roots[index].transform.SetParent(session.transform);
                var idField = locationType.GetField("id");
                idField.SetValue(definition, Enum.Parse(idField.FieldType, ids[index]));
                locationType.GetField("root").SetValue(definition, roots[index]);
                definitions.SetValue(definition, index);
            }
            SetField(manager, "locations", definitions);
            foreach (int index in new[] { 0, 1, 2, 1, 0 })
            {
                Call(manager, "ActivateLocation", Enum.Parse(RuntimeType("LocationId"), ids[index]), null);
                for (int root = 0; root < roots.Length; root++)
                    Assert.That(roots[root].activeSelf, Is.EqualTo(root == index));
                AssertState("ReturnToMara", "Return to Mara", true, true);
            }
        }

        [Test]
        public void FreshSessionAfterSuccessfulReportStartsWithNoEvidence()
        {
            BeginMeasurement();
            Assert.That(Call(progress, "TryAwardReplacementLinkage"), Is.EqualTo(true));
            Assert.That(Call(progress, "TryReportBack"), Is.EqualTo(true));
            AssertState("Complete", string.Empty, true, true);
            Object.DestroyImmediate(session);
            CreateSession();
            AssertState("AwaitingRequest", "Talk to Mara", false, false);
        }

        private object Linkage => Enum.Parse(inventory.GetType().GetNestedType("Item"), "ReplacementLinkage");

        private void BeginMeasurement()
        {
            Assert.That(Call(progress, "TryAcceptRequest"), Is.EqualTo(true));
            Assert.That(Call(progress, "TryCompleteBirdDiagnosis"), Is.EqualTo(true));
            Call(progress, "EnableMeasurement");
        }

        private void AssertState(string stage, string objective, bool hasClue, bool hasLinkage)
        {
            var clue = Enum.Parse(progress.GetType().GetNestedType("Clue"), "LinasEarlierRepairs");
            Assert.That(progress.GetType().GetProperty("CurrentStage").GetValue(progress).ToString(), Is.EqualTo(stage));
            Assert.That(progress.GetType().GetProperty("CurrentObjective").GetValue(progress), Is.EqualTo(objective));
            Assert.That(Call(progress, "HasClue", clue), Is.EqualTo(hasClue));
            Assert.That((IEnumerable)progress.GetType().GetField("clues", Members).GetValue(progress),
                hasClue ? Is.EquivalentTo(new[] { clue }) : Is.Empty);
            Assert.That(Call(inventory, "Contains", Linkage), Is.EqualTo(hasLinkage));
        }

        private Component AddRuntimeComponent(string name) => session.AddComponent(RuntimeType(name));
        private GameObject CreateObject(string name)
        {
            var instance = new GameObject(name) { hideFlags = HideFlags.DontSaveInEditor };
            SceneManager.MoveGameObjectToScene(instance, testScene);
            return instance;
        }
        private static Type RuntimeType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        private static object Call(Component target, string method, params object[] arguments) =>
            target.GetType().GetMethod(method, Members).Invoke(target, arguments);
        private static void SetField(Component target, string field, object value) =>
            target.GetType().GetField(field, Members).SetValue(target, value);
    }
}
