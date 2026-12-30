using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Repaired.RunState;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Repaired.Tests
{
    public sealed class ChapterWorldTests
    {
        private Scene scene;
        private Component world;
        private Rigidbody2D walker;
        private Component interaction;
        private Camera camera;
        private ChapterRunState run;

        private GameObject Find(string name) => scene.GetRootGameObjects().Single(o => o.name == name);
        private Component Door(GameObject room, string name) =>
            room.transform.Find(name).GetComponent("ChapterDoor");
        private bool Available(Component door) =>
            (bool)door.GetType().GetProperty("IsAvailable").GetValue(door);
        private void Enter(Component door) =>
            door.GetType().GetMethod("Interact").Invoke(door, new object[] { interaction });
        private void Follow() => world.GetType().GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(world, null);

        [SetUp]
        public void Load()
        {
            scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Chapter.unity");
            world = Find("Chapter").GetComponent("ChapterWorld");
            walker = Find("Celestia").GetComponent<Rigidbody2D>();
            interaction = walker.GetComponent("PlayerInteraction");
            camera = Find("Camera").GetComponent<Camera>();
            run = (ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
        }

        [TearDown]
        public void Cleanup()
        {
            if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
        }

        private void LeaveRepair()
        {
            var exit = Door(Find("Repair Shop"), "Return to street");
            Assert.IsFalse(Available(exit));
            Enter(exit);
            Assert.IsTrue(Find("Repair Shop").activeSelf);
            Assert.IsTrue(run.TryFinishMaraIntroduction());
            Assert.IsFalse(Available(exit));
            Assert.IsTrue(run.TryCompleteBirdInspection());
            Assert.IsTrue(Available(exit));
            Enter(exit);
            Assert.IsTrue(Find("Street").activeSelf);
        }

        [TestCase("Ivo's Workshop", -18)]
        [TestCase("Bakery", -6)]
        [TestCase("Repair Shop", 6)]
        [TestCase("Elin's Flowers", 18)]
        public void PairedDoorsPreserveDraftAndReturnClearOfTrigger(string name, float x)
        {
            LeaveRepair();
            Assert.IsTrue(run.TryFinishIvoIntroduction());
            const ChapterRunState.Puzzle gear = ChapterRunState.Puzzle.GearTest;
            Assert.IsTrue(run.TryRecordDraft(gear, null, new[] { 1, 2 }));
            var draft = run.GetDraft(gear);
            var door = Door(Find("Street"), "Enter " + name);
            Assert.AreEqual(x, door.transform.position.x);
            Enter(door);
            Assert.IsTrue(Find(name).activeSelf);
            Assert.IsFalse(Find("Street").activeSelf);
            Assert.AreEqual(-4.5f, walker.position.x);
            Assert.AreEqual(0, camera.transform.position.x);
            var exit = Door(Find(name), "Return to street");
            Assert.AreEqual(-6, exit.transform.position.x);
            Enter(exit);
            Assert.AreEqual(x + 1.5f, walker.position.x);
            Assert.IsTrue(Find("Street").activeSelf);
            Assert.IsFalse(Find(name).activeSelf);
            Assert.AreSame(draft, run.GetDraft(gear));
            Assert.AreEqual(ChapterRunState.ObjectiveId.TestGearTrain, run.CurrentObjective);
        }

        [Test]
        public void BakeryGateRejectsAnAttemptUntilHandoff()
        {
            LeaveRepair();
            Enter(Door(Find("Street"), "Enter Bakery"));
            var exit = Door(Find("Bakery"), "Return to street");
            Assert.IsTrue(Available(exit));
            Assert.IsTrue(run.TryFinishIvoIntroduction() && run.TryCompleteGearTest() &&
                run.TryBeginBakeryRetrieval());
            Assert.IsFalse(Available(exit));
            Enter(exit);
            Assert.IsTrue(Find("Bakery").activeSelf);
            Assert.IsTrue(run.TryFinishBakeryHandoff());
            Assert.IsTrue(Available(exit));
        }

        [Test]
        public void InvalidMappingCannotMoveThePlayer()
        {
            LeaveRepair();
            var door = Door(Find("Street"), "Enter Bakery");
            var serialized = new SerializedObject(door);
            serialized.FindProperty("spawn").objectReferenceValue = Find("Repair Shop").transform.Find("Arrival");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.IsFalse(Available(door));
            Enter(door);
            Assert.IsTrue(Find("Street").activeSelf);
        }

        [TestCase(1.7777778f)]
        [TestCase(1.3333333f)]
        [TestCase(6f)]
        public void CameraClampsAtBothEndsForCurrentAspect(float aspect)
        {
            LeaveRepair();
            camera.aspect = aspect;
            foreach (int side in new[] { -1, 1 })
            {
                walker.position = new Vector2(side * 25, .8f);
                Follow();
                Assert.AreEqual(side * Mathf.Max(0, 26 - aspect * 5), camera.transform.position.x, .001f);
                Assert.AreEqual(4f, camera.transform.position.y);
            }
        }

        [Test]
        public void StreetClockHandsAreCorrectAndNonInteractive()
        {
            var clock = Find("Street").transform.Find("Clock");
            Assert.AreEqual(102.5f, clock.Find("Hour").localEulerAngles.z, .001f);
            Assert.AreEqual(150f, clock.Find("Minute").localEulerAngles.z, .001f);
            Assert.IsEmpty(clock.GetComponentsInChildren<Collider2D>(true));
        }
        [Test]
        public void FloristLabelsAndDecorMatchPublicIdentity()
        {
            var florist = Find("Elin's Flowers");
            Assert.IsNull(florist.transform.Find("Clock"));
            Assert.AreEqual(4, florist.GetComponentsInChildren<Transform>(true).Count(t => t.name == "Flower pot"));
            var sign = Find("Street").transform.Find("Elin's Flowers").GetComponentsInChildren<TextMesh>(true);
            Assert.IsTrue(sign.Any(t => t.text == "Elin's Flowers"));
            Assert.AreEqual("Enter Elin's Flowers", new SerializedObject(Door(Find("Street"), "Enter Elin's Flowers")).FindProperty("prompt").stringValue);
            Assert.IsFalse(scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TextMesh>(true)).Any(t => t.text.Contains("Elin's Clocks")));
        }

        [TestCase("Ivo's Workshop", false)]
        [TestCase("Bakery", false)]
        [TestCase("Repair Shop", true)]
        [TestCase("Elin's Flowers", false)]
        public void SideWallsAndForegroundPreserveClearLaneAndOccludeLowerBodies(string name, bool repair)
        {
            var room = Find(name).transform;
            var art = room.Find("Art Reconciliation");
            Assert.IsNotNull(art);
            var left = art.Find("Left Side Wall").GetComponent<MeshFilter>().sharedMesh.bounds;
            var right = art.Find("Right Side Wall").GetComponent<MeshFilter>().sharedMesh.bounds;
            Assert.AreEqual(-8, left.min.x, .001f);
            Assert.AreEqual(-5.5f, left.max.x, .001f);
            Assert.AreEqual(5.5f, right.min.x, .001f);
            Assert.AreEqual(8, right.max.x, .001f);
            Assert.Greater(left.size.y, 6);
            Assert.Greater(right.size.y, 6);
            var exit = room.Find("Return to street");
            var door = exit.Find("Side Wall Door").GetComponent<MeshFilter>().sharedMesh.bounds;
            Assert.GreaterOrEqual(exit.localPosition.x + door.min.x, left.min.x);
            Assert.LessOrEqual(exit.localPosition.x + door.max.x, left.max.x);
            Assert.AreEqual(-6, exit.localPosition.x);
            Assert.AreEqual(-4.5f, room.Find("Arrival").localPosition.x);
            // Functional NPC targets may have triggers; artwork must not block the walking lane.
            foreach(var collider in art.GetComponentsInChildren<Collider2D>(true))
            {
                Assert.IsTrue(collider.isTrigger);
                Assert.AreEqual("Shopkeeper Visual Anchor",collider.name);
                Assert.IsTrue(collider.GetComponents<MonoBehaviour>().Any(c=>c.GetType().GetInterfaces().Any(i=>i.Name=="IInteractable")));
            }
            var prefix = repair ? "Workbench" : "Counter";
            var front = art.Find(prefix + " Foreground").GetComponent<MeshRenderer>();
            var top = art.Find(prefix + " Top").GetComponent<MeshRenderer>();
            foreach (var renderer in walker.GetComponentsInChildren<Renderer>(true))
                Assert.Greater(front.sortingOrder, renderer.sortingOrder);
            Assert.Greater(top.sortingOrder, front.sortingOrder);
            var npc = art.Find("Shopkeeper Visual Anchor");
            if (repair || name == "Bakery") { Assert.IsNull(npc); return; }
            Assert.IsNotNull(npc);
            Assert.AreEqual(.2f, npc.localPosition.y, .001f);
            Assert.Less(npc.localScale.x, 0);
            Assert.Less(npc.TransformPoint(npc.Find("Facing").localPosition).x, npc.position.x);
            foreach (var renderer in npc.GetComponentsInChildren<Renderer>(true))
                Assert.Greater(front.sortingOrder, renderer.sortingOrder);
            var frontBounds = front.GetComponent<MeshFilter>().sharedMesh.bounds;
            var clothes = npc.Find("Clothing");
            Assert.GreaterOrEqual(npc.localPosition.x, frontBounds.min.x);
            Assert.LessOrEqual(npc.localPosition.x, frontBounds.max.x);
            Assert.Less(npc.localPosition.y + clothes.localPosition.y, frontBounds.max.y);
            var face = npc.Find("Face");
            Assert.Greater(npc.localPosition.y + face.localPosition.y + face.localScale.y / 2, top.GetComponent<MeshFilter>().sharedMesh.bounds.max.y);
        }
    }
}
