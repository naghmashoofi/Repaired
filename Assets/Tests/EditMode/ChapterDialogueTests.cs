using System;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Repaired.Tests
{
    public sealed class ChapterDialogueTests
    {
        private Scene scene;
        private Component presenter, movement, interaction;
        private Camera view;
        private Transform npc, player;
        private Text text;
        private GameObject next;
        private ExtendedPointerEventData click;
        private Mouse mouse;
        private int finishes;

        private static Type Runtime(string name) => Type.GetType(name + ", Assembly-CSharp", true);

        [SetUp]
        public void SetUp()
        {
            finishes = 0;
            scene = EditorSceneManager.NewPreviewScene();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Dialogue/ChapterDialogue.prefab");
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            // Preview scenes have no Game view to size their overlay.
            root.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var canvas = (RectTransform)root.transform;
            canvas.pivot = Vector2.one * 0.5f;
            canvas.sizeDelta = new Vector2(1280, 720);
            canvas.position = new Vector3(640, 360);
            canvas.localScale = Vector3.one;
            presenter = root.GetComponent(Runtime("ChapterDialogue"));
            next = root.transform.Find("Continue").gameObject;
            text = root.transform.Find("Bubble/Line").GetComponent<Text>();
            player = Create("Celestia");
            npc = Create("NPC");
            movement = player.gameObject.AddComponent(Runtime("HorizontalMovement"));
            interaction = player.gameObject.AddComponent(Runtime("PlayerInteraction"));
            view = Create("Camera").gameObject.AddComponent<Camera>();
            view.transform.position = Vector3.back * 10;
            view.orthographic = true;
            view.pixelRect = new Rect(0, 0, 1280, 720);
            mouse = InputSystem.AddDevice<Mouse>();
            click = new ExtendedPointerEventData(null) { device = mouse };
        }

        private Transform Create(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go.transform;
        }

        [TearDown]
        public void TearDown()
        {
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
        }

        private bool Open(params (Transform speaker, string words)[] sequence)
        {
            Type type = Runtime("ChapterLine");
            var lines = Array.CreateInstance(type, sequence.Length);
            for (int i = 0; i < sequence.Length; i++)
                lines.SetValue(Activator.CreateInstance(type, sequence[i].speaker, sequence[i].words), i);

            return (bool)presenter.GetType().GetMethod("TryOpen").Invoke(presenter,
                new object[] { lines, movement, interaction, view, (Action)(() => finishes++) });
        }

        private void Click()
        {
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
        }

        private void Tick() => presenter.GetType().GetMethod("LateUpdate",
            BindingFlags.NonPublic | BindingFlags.Instance).Invoke(presenter, null);

        [TestCase("missing point", "Point")]
        [TestCase("missing click", "Left Click")]
        [TestCase("disabled point", "Point")]
        [TestCase("disabled click", "Left Click")]
        [TestCase("wrong point", "same enabled mouse")]
        [TestCase("wrong click", "same enabled mouse")]
        public void ContinueRequiresUsableMouseActions(string fault, string reason)
        {
            using var point = new InputAction(type: InputActionType.PassThrough, binding: "<Mouse>/position");
            using var left = new InputAction(type: InputActionType.PassThrough, binding: "<Mouse>/leftButton");
            using var other = new InputAction(type: InputActionType.PassThrough, binding: "<Mouse>/rightButton");
            point.Enable();
            left.Enable();
            other.Enable();
            Assert.IsNull(Fault(point, left));
            if (fault == "disabled point") point.Disable();
            if (fault == "disabled click") left.Disable();
            var position = fault == "missing point" ? null : fault == "wrong point" ? other : point;
            var button = fault == "missing click" ? null : fault == "wrong click" ? other : left;
            StringAssert.Contains(reason, Fault(position, button));
            point.Enable();
            left.Enable();
            Assert.IsNull(Fault(point, left));
        }

        private string Fault(InputAction position, InputAction button)
        {
            var validate = presenter.GetType().GetMethod("MouseActionFault",
                BindingFlags.NonPublic | BindingFlags.Static);
            return (string)validate.Invoke(null, new object[] { position, button });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void DefaultAndProjectUiMapsSupportContinue(bool unityDefault)
        {
            var asset = unityDefault ? new DefaultInputActions().asset :
                UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                    "Assets/Settings/InputSystem_Actions.inputactions"));
            try
            {
                var point = asset.FindAction("UI/Point", true);
                var clickAction = asset.FindAction("UI/Click", true);
                point.Enable();
                clickAction.Enable();
                Assert.IsNull(Fault(point, clickAction));
            }
            finally
            {
                asset.Disable();
                UnityEngine.Object.DestroyImmediate(asset);
            }
        }

        [Test]
        public void ProcessingIsRejectedAtEitherLevel([Values] bool onPoint, [Values] bool onAction,
            [Values] bool processor)
        {
            string path = onPoint ? "<Mouse>/position" : "<Mouse>/leftButton";
            string transform = processor ? (onPoint ? "scaleVector2(x=0,y=0)" : "scale(factor=0)") : null;
            string interaction = processor ? null : "hold";
            // Passing a path to the constructor puts processing on the binding instead of the action.
            using var changed = new InputAction(type: InputActionType.PassThrough,
                binding: onAction ? null : path, processors: transform, interactions: interaction);
            if (onAction) changed.AddBinding(path);
            using var other = new InputAction(type: InputActionType.PassThrough,
                binding: onPoint ? "<Mouse>/leftButton" : "<Mouse>/position");
            changed.Enable();
            other.Enable();
            string Validate() => onPoint ? Fault(changed, other) : Fault(other, changed);

            string reason = (onAction ? "action " : "binding ") + (processor ? "processors" : "interactions");
            StringAssert.Contains(reason, Validate());
            changed.ApplyBindingOverride(0, new InputBinding { overrideProcessors = "", overrideInteractions = "" });
            if (onAction) StringAssert.Contains(reason, Validate());
            else Assert.IsNull(Validate(), "An empty override clears binding processing.");
        }

        [Test]
        public void LiveOverridesAndRecovery([Values] bool onPoint)
        {
            using var point = new InputAction(type: InputActionType.PassThrough, binding: "<Mouse>/position");
            using var left = new InputAction(type: InputActionType.PassThrough, binding: "<Mouse>/leftButton");
            point.Enable();
            left.Enable();
            var action = onPoint ? point : left;
            string path = action.bindings[0].path;
            action.ApplyBindingOverride(0, path);
            Assert.IsNull(Fault(point, left));
            action.ApplyBindingOverride(0, new InputBinding
            {
                overrideProcessors = onPoint ? "scaleVector2(x=2,y=1)" : "scale(factor=0)"
            });
            StringAssert.Contains("binding processors", Fault(point, left));
            action.ApplyBindingOverride(0, new InputBinding { overrideInteractions = "tap" });
            StringAssert.Contains("binding interactions", Fault(point, left));
            action.ApplyBindingOverride(0, onPoint ? "<Mouse>/delta" : "<Mouse>/rightButton");
            Assert.IsNotNull(Fault(point, left));
            action.RemoveBindingOverride(0);
            Assert.IsNull(Fault(point, left));
        }

        [Test]
        public void UnsupportedShapeFailsEvenWithMouseBound([Values] bool onPoint,
            [Values("type", "layout", "duplicate", "extra", "composite")] string fault)
        {
            var type = fault == "type" ? InputActionType.Value : InputActionType.PassThrough;
            using var point = new InputAction(type: onPoint ? type : InputActionType.PassThrough, binding: "<Mouse>/position");
            using var left = new InputAction(type: onPoint ? InputActionType.PassThrough : type, binding: "<Mouse>/leftButton");
            var changed = onPoint ? point : left;
            switch (fault)
            {
                case "layout": changed.expectedControlType = onPoint ? "Button" : "Vector2"; break;
                case "duplicate": changed.AddBinding(changed.bindings[0].path); break;
                case "extra": changed.AddBinding(onPoint ? "<Mouse>/delta" : "<Keyboard>/space"); break;
                case "composite":
                    changed.AddCompositeBinding("OneModifier")
                        .With("Modifier", "<Keyboard>/shift")
                        .With("Binding", changed.bindings[0].path);
                    break;
            }
            point.Enable();
            left.Enable();
            StringAssert.Contains(onPoint ? "UI Point" : "UI Left Click", Fault(point, left));
        }

        [Test]
        public void BothActionsRequireTheSameEnabledMouse()
        {
            var second = InputSystem.AddDevice<Mouse>();
            try
            {
                using var positions = new InputActionMap("Positions");
                using var buttons = new InputActionMap("Buttons");
                var point = positions.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position");
                var left = buttons.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton");
                positions.devices = new InputDevice[] { mouse };
                buttons.devices = new InputDevice[] { second };
                positions.Enable();
                buttons.Enable();
                Assert.IsNotNull(Fault(point, left));
                buttons.devices = positions.devices;
                Assert.IsNull(Fault(point, left));
                InputSystem.DisableDevice(mouse);
                Assert.IsNotNull(Fault(point, left));
                InputSystem.EnableDevice(mouse);
                Assert.IsNull(Fault(point, left));
            }
            finally
            {
                InputSystem.RemoveDevice(second);
            }
        }

        [Test]
        public void PressDeliveredOnOpeningFrameCannotAdvanceOnLaterRelease()
        {
            Assert.IsTrue(Open((npc, "First"), (player, "Second")));
            var control = next.GetComponent(Runtime("ChapterContinue"));
            // Preview scenes have no player loop. Model delivery either side of the frame boundary.
            var opened = control.GetType().GetField("openedFrame", BindingFlags.NonPublic | BindingFlags.Instance);
            opened.SetValue(control, Time.frameCount);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
            opened.SetValue(control, Time.frameCount - 1);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("First", text.text);
            Click();
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("Second", text.text);
            Assert.Zero(finishes);
        }

        [Test]
        public void FullLinesFollowSuppliedOrderAndSpeaker()
        {
            npc.position = Vector3.left;
            player.position = Vector3.right;
            Assert.IsTrue(Open((npc, "Listen."), (npc, "It's quiet."), (player, "Yes."), (npc, "I'll help.")));
            Assert.AreEqual("Listen.", text.text);
            var bubble = (RectTransform)text.transform.parent;
            float left = bubble.anchoredPosition.x;
            Click();
            Assert.AreEqual("It's quiet.", text.text);
            Assert.AreEqual(left, bubble.anchoredPosition.x);
            Click();
            Assert.AreEqual("Yes.", text.text);
            Assert.Greater(bubble.anchoredPosition.x, left);
            Click();
            Assert.AreEqual("I'll help.", text.text);
            Assert.AreEqual(left, bubble.anchoredPosition.x);
            Assert.Zero(finishes);
            Click();
            Assert.AreEqual(1, finishes);
            Assert.IsFalse(next.activeSelf);
        }

        [Test]
        public void OnlyFreshMouseClicksAdvanceOnceAndOldCallbackCannotFinishReopening()
        {
            Assert.IsTrue(Open((npc, "First"), (player, "Second")));
            Assert.IsFalse(Open((player, "Replacement")));
            ExecuteEvents.Execute(next, click, ExecuteEvents.submitHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("First", text.text);
            Click();
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("Second", text.text);
            Assert.Zero(finishes);
            var control = next.GetComponent(Runtime("ChapterContinue"));
            var old = (Action)control.GetType().GetField("advance",
                BindingFlags.NonPublic | BindingFlags.Instance).GetValue(control);
            Click();
            Assert.IsTrue(Open((npc, "New")));
            old();
            Assert.AreEqual(1, finishes);
            Assert.IsTrue(next.activeSelf);
            Click();
            Assert.AreEqual(2, finishes);
        }

        [TestCase("empty", "no lines")]
        [TestCase("blank", "empty text on line 2")]
        [TestCase("anchor", "speaker on line 1")]
        [TestCase("camera", "camera")]
        [TestCase("movement", "movement")]
        [TestCase("interaction", "interaction")]
        [TestCase("control", "Continue")]
        [TestCase("overflow", "does not fit")]
        public void InvalidOpeningLeavesNoPendingFinish(string fault, string reason)
        {
            LogAssert.Expect(LogType.Error, new Regex("Chapter dialogue: .*" + reason));
            var saved = view;
            var walker = movement;
            var playerInput = interaction;
            if (fault == "camera") view = null;
            if (fault == "movement") movement = null;
            if (fault == "interaction") interaction = null;
            if (fault == "control") next.GetComponent<Image>().raycastTarget = false;
            string second = fault == "blank" ? "  " : fault == "overflow" ? new string('M', 500) : "Reply";
            Assert.IsFalse(fault == "empty" ? Open() : Open((fault == "anchor" ? null : npc, "Hi"), (player, second)));
            Assert.IsFalse(next.activeSelf);
            view = saved;
            movement = walker;
            interaction = playerInput;
            next.GetComponent<Image>().raycastTarget = true;
            Assert.IsTrue(Open((npc, "Retry")));
            Click();
            Assert.AreEqual(1, finishes);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LostAnchorCancelsEvenBeforeFinalClickAndDiscardsPress(bool destroy)
        {
            Assert.IsTrue(Open((player, "First"), (npc, "Last")));
            Click();
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
            if (destroy) UnityEngine.Object.DestroyImmediate(npc.gameObject);
            else npc.gameObject.SetActive(false);
            if (destroy) Tick();
            else ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.IsFalse(next.activeSelf);
            Assert.IsTrue(Open((player, "First")));
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.Zero(finishes);
            Assert.AreEqual("First", text.text);
            Click();
            Assert.AreEqual(1, finishes);
        }
    }
}
