using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Repaired.RunState;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Repaired.RunState.ChapterRunState;

namespace Repaired.Tests
{
    public sealed class ChapterDialogueHandoffTests
    {
        private Scene scene;
        private Component presenter, movement, interaction, receiver;
        private Transform speaker;
        private Camera view;
        private GameObject next;
        private Mouse mouse;
        private ChapterRunState run;
        private Draft received;
        private int opens, finishes;
        private bool fail;

        private static Type Runtime(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        private static object Call(Component c, string method, params object[] args) =>
            c.GetType().GetMethod(method).Invoke(c, args);
        private static T Read<T>(Component c, string name) =>
            (T)c.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(c);
        private static HashSet<UnityEngine.Object> Locks(Component c) =>
            Read<HashSet<UnityEngine.Object>>(c, "inputBlockers");

        private GameObject Create(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go;
        }

        [SetUp]
        public void SetUp()
        {
            run = new ChapterRunState();
            opens = finishes = 0;
            fail = false;
            received = null;
            scene = EditorSceneManager.NewPreviewScene();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Dialogue/ChapterDialogue.prefab");
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            root.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            ((RectTransform)root.transform).sizeDelta = new Vector2(1280, 720);
            presenter = root.GetComponent(Runtime("ChapterDialogue"));
            next = root.transform.Find("Continue").gameObject;
            speaker = Create("NPC").transform;
            var player = Create("Celestia");
            movement = player.AddComponent(Runtime("HorizontalMovement"));
            interaction = player.AddComponent(Runtime("PlayerInteraction"));
            view = Create("Camera").AddComponent<Camera>();
            view.orthographic = true;
            view.transform.position = Vector3.back * 10;
            view.pixelRect = new Rect(0, 0, 1280, 720);
            mouse = InputSystem.AddDevice<Mouse>();
            Bind(Puzzle.GearTest);
        }

        private void Bind(Puzzle puzzle)
        {
            receiver = Create("Panel").AddComponent(Runtime("ChapterPuzzleReceiver"));
            Call(receiver, "Bind", puzzle, (Func<Draft, bool>)(draft =>
            {
                opens++;
                received = draft;
                foreach (var control in new[] { movement, interaction })
                {
                    Assert.Contains(presenter, new List<UnityEngine.Object>(Locks(control)));
                    Assert.Contains(receiver, new List<UnityEngine.Object>(Locks(control)));
                }
                Assert.IsFalse((bool)receiver.GetType().GetProperty("CanAcceptInput").GetValue(receiver));
                return !fail;
            }));
        }

        [TearDown]
        public void TearDown()
        {
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
        }

        private void StartIvo()
        {
            Assert.IsTrue(run.TryFinishMaraIntroduction());
            Assert.IsTrue(run.TryCompleteBirdInspection());
        }

        private bool FinishIvo()
        {
            finishes++;
            return run.TryFinishIvoIntroduction();
        }

        private bool Begin(Puzzle puzzle, Func<bool> finish = null)
        {
            var request = Activator.CreateInstance(Runtime("ChapterPuzzleHandoff"),
                (Func<ChapterRunState>)(() => run), puzzle, receiver, finish);
            return (bool)Call(presenter, "TryOpenForPuzzle", Lines(), movement, interaction, view, request);
        }

        private Array Lines()
        {
            Type type = Runtime("ChapterLine");
            var lines = Array.CreateInstance(type, 1);
            lines.SetValue(Activator.CreateInstance(type, speaker, "Begin"), 0);
            return lines;
        }

        private void Click()
        {
            var click = new ExtendedPointerEventData(null) { device = mouse };
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
        }

        private void Continue()
        {
            Click();
            Click();
        }

        private void AssertOwners(params UnityEngine.Object[] expected)
        {
            foreach (var control in new[] { movement, interaction })
                CollectionAssert.AreEquivalent(expected, Locks(control));
        }

        [Test]
        public void MaraWithoutDestinationOnlyEnablesInspection()
        {
            Assert.IsTrue((bool)Call(presenter, "TryOpen", Lines(), movement, interaction, view,
                (Action)(() => run.TryFinishMaraIntroduction())));
            Continue();
            Assert.IsTrue(run.IsPuzzleEligible(Puzzle.BirdInspection));
            Assert.IsFalse(run.IsRepairShopExitUnlocked);
            Assert.AreEqual(0, opens);
            AssertOwners();
        }

        [Test]
        public void FreshClickTransfersOnceWhileOtherOwnersStayBlocked()
        {
            StartIvo();
            foreach (var control in new[] { movement, interaction })
                control.GetType().GetMethod("SetInputBlocked", new[] { typeof(UnityEngine.Object), typeof(bool) })
                    .Invoke(control, new object[] { speaker, true });
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            var old = Read<Action<bool>>(next.GetComponent(Runtime("ChapterContinue")), "advance");
            Click();
            Assert.AreEqual(0, finishes + opens);
            AssertOwners(speaker, presenter);
            Click();
            old(true);
            Assert.AreEqual(1, finishes);
            Assert.AreEqual(1, opens);
            Assert.AreEqual(ObjectiveId.TestGearTrain, run.CurrentObjective);
            Assert.AreEqual(ComponentStatus.Unavailable, run.GetComponentStatus(RepairComponent.GearAssembly));
            AssertOwners(speaker, receiver);
            Call(receiver, "Close");
            AssertOwners(speaker);
        }

        [Test]
        public void ClockSuccessThenElinOpensOnlyCircuitWithConnectors()
        {
            StartIvo();
            Assert.IsTrue(run.TryFinishIvoIntroduction() && run.TryCompleteGearTest() &&
                run.TryBeginBakeryRetrieval() && run.TryFinishBakeryHandoff() &&
                run.TryInstallGearAssembly() && run.TryFinishElinIntroduction() && run.TryCompleteClockLock());
            Bind(Puzzle.CircuitRepair);
            Assert.IsTrue(Begin(Puzzle.CircuitRepair, run.TryFinishElinConnectorHandoff));
            Continue();
            Assert.AreEqual(1, opens);
            Assert.AreEqual(ObjectiveId.RepairCircuit, run.CurrentObjective);
            Assert.AreEqual(ComponentStatus.Available, run.GetComponentStatus(RepairComponent.SpareConnectors));
            Call(receiver, "Close");
            Bind(Puzzle.ClockLock);
            Assert.IsTrue(Begin(Puzzle.ClockLock));
            Continue();
            Assert.AreEqual(1, opens);
            AssertOwners();
        }

        [Test]
        public void OnlyLinkedUnfinishedRevisitRestoresLatestSnapshot()
        {
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.AreEqual(0, opens);
            StartIvo();
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            Continue();
            Call(receiver, "Close");
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.IsNull(received);
            Call(receiver, "Close");
            Assert.IsTrue(run.TryRecordDraft(Puzzle.GearTest, null, new[] { 1 }));
            Assert.IsTrue(run.TryRecordDraft(Puzzle.GearTest, run.GetDraft(Puzzle.GearTest), new[] { 1, 2 }));
            var saved = run.GetDraft(Puzzle.GearTest);
            Bind(Puzzle.ClockLock);
            Assert.IsTrue(Begin(Puzzle.ClockLock));
            Continue();
            Assert.AreEqual(2, opens);
            Bind(Puzzle.GearTest);
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.AreSame(saved, received);
            CollectionAssert.AreEqual(new[] { 1, 2 }, received.CopyValues());
            Call(receiver, "Close");
            Assert.IsTrue(run.TryCompleteGearTest(received));
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.AreEqual(3, opens);
            Assert.AreEqual(1, finishes);
            AssertOwners();
        }

        [TestCase(true)]
        [TestCase(false)]
        public void InterruptedCallbackCannotAffectAnotherOpening(bool replaceRun)
        {
            StartIvo();
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            Click();
            var old = Read<Action<bool>>(next.GetComponent(Runtime("ChapterContinue")), "advance");
            if (replaceRun)
            {
                run = new ChapterRunState();
                StartIvo();
                Click();
            }
            else presenter.GetType().GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(presenter, null);
            AssertOwners();
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            old(true);
            Assert.AreEqual(0, finishes + opens);
            AssertOwners(presenter);
            Continue();
            Assert.AreEqual(1, finishes);
            Assert.AreEqual(1, opens);
        }

        [Test]
        public void WrongReceiverAndWrongMilestoneCannotAdvance()
        {
            StartIvo();
            Assert.IsFalse(Begin(Puzzle.CircuitRepair, FinishIvo));
            Bind(Puzzle.CircuitRepair);
            Assert.IsTrue(Begin(Puzzle.CircuitRepair, FinishIvo));
            Continue();
            Assert.AreEqual(0, finishes + opens);
            Assert.AreEqual(Milestone.AwaitingIvoIntroduction, run.CurrentMilestone);
            AssertOwners();
        }

        [Test]
        public void MissingReceiverAbortsBeforeFinish()
        {
            StartIvo();
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            UnityEngine.Object.DestroyImmediate(receiver);
            Continue();
            Assert.AreEqual(0, finishes + opens);
            Assert.AreEqual(Milestone.AwaitingIvoIntroduction, run.CurrentMilestone);
            AssertOwners();
        }

        [Test]
        public void InteractionLostDuringFinishUnwindsPartialMovementOwnership()
        {
            StartIvo();
            Assert.IsTrue(Begin(Puzzle.GearTest, () =>
            {
                ((Behaviour)interaction).enabled = false;
                return FinishIvo();
            }));
            LogAssert.Expect(LogType.Error, "Chapter dialogue: unable to open GearTest after handoff.");
            Continue();
            AssertOwners();
            Assert.AreEqual(0, opens);
            Assert.IsTrue(run.IsPuzzleEligible(Puzzle.GearTest));
            ((Behaviour)interaction).enabled = true;
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.AreEqual(1, finishes);
            Assert.AreEqual(1, opens);
        }

        [Test]
        public void FailedOpenReleasesLocksAndAllowsRetryWithoutRepeatingFinish()
        {
            StartIvo();
            Assert.IsTrue(Begin(Puzzle.GearTest, () => false));
            Continue();
            Assert.AreEqual(0, opens);
            Assert.AreEqual(Milestone.AwaitingIvoIntroduction, run.CurrentMilestone);
            fail = true;
            Assert.IsTrue(Begin(Puzzle.GearTest, FinishIvo));
            LogAssert.Expect(LogType.Error, "Chapter dialogue: unable to open GearTest after handoff.");
            Continue();
            AssertOwners();
            Assert.IsTrue(run.IsPuzzleEligible(Puzzle.GearTest));
            fail = false;
            Assert.IsTrue(Begin(Puzzle.GearTest));
            Continue();
            Assert.AreEqual(1, finishes);
            Assert.AreEqual(2, opens);
            AssertOwners(receiver);
        }
    }
}
