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

        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private Component Reveal => text.GetComponent(Runtime("ChapterCharacterReveal"));
        private bool Complete => (bool)Reveal.GetType().GetProperty("Complete", Private).GetValue(Reveal);
        private bool Elapse(double seconds) =>
            (bool)Reveal.GetType().GetMethod("Tick", Private).Invoke(Reveal, new object[] { seconds });

        private void Advance()
        {
            Elapse(60);
            Assert.IsTrue(Complete);
            Click();
        }

        [TestCase(22f, 22)]
        [TestCase(23f, 23)]
        [TestCase(24f, 24)]
        [TestCase(25f, 25)]
        [TestCase(0f, 24)]
        [TestCase(-1f, 24)]
        [TestCase(21.9f, 24)]
        [TestCase(25.1f, 24)]
        [TestCase(float.NaN, 24)]
        [TestCase(float.PositiveInfinity, 24)]
        [TestCase(float.NegativeInfinity, 24)]
        public void ImmediateFirstCharacterAndUnscaledDeadlines(float configured, int rate)
        {
            Reveal.GetType().GetField("charactersPerSecond", Private).SetValue(Reveal, configured);
            Assert.IsTrue(Open((npc, new string('a', 25))));
            Assert.AreEqual(4, VisibleVertices());
            Elapse(0.012);
            Elapse(0.318);
            Assert.AreEqual(4 * (1 + (int)(0.33 * rate)), VisibleVertices());
            Elapse(24.0 / rate - 0.331);
            Assert.IsFalse(Complete);
            Elapse(0.001);
            Assert.IsTrue(Complete);
            Assert.IsFalse(Elapse(3600));
            Assert.Zero(finishes);
        }

        [TestCase("A,B", 2, 100)]
        [TestCase("A.B", 2, 180)]
        [TestCase("A!B", 2, 180)]
        [TestCase("A?B", 2, 180)]
        [TestCase("A...B", 4, 300)]
        [TestCase("A…B", 2, 300)]
        [TestCase("A?!B", 3, 360)]
        [TestCase("I'm", 2, 0)]
        [TestCase("A  B\nC", 5, 0)]
        [TestCase("  A.  ", 1, 0)]
        [TestCase("A...", 3, 0)]
        [TestCase("e\u0301B", 1, 0)]
        public void ExactFinalDeadline(string line, int intervals, int extraMs)
        {
            Assert.IsTrue(Open((npc, line)));
            Elapse(intervals / 24.0 + extraMs / 1000.0 - 0.0001);
            Assert.IsFalse(Complete);
            Elapse(0.0001);
            Assert.IsTrue(Complete);
            Assert.AreEqual(line, text.text);
            Click();
            Assert.AreEqual(1, finishes);
        }

        private int VisibleVertices()
        {
            using var mesh = new VertexHelper();
            typeof(Text).GetMethod("OnPopulateMesh", Private, null, new[] { typeof(VertexHelper) }, null)
                .Invoke(text, new object[] { mesh });
            ((BaseMeshEffect)Reveal).ModifyMesh(mesh);
            var vertex = new UIVertex();
            int count = 0;
            for (int i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                if (vertex.color.a > 0) count++;
            }
            return count;
        }

        [Test]
        public void VisibleGeometryPreservesSpacesAndCombinedCharacters()
        {
            Assert.IsTrue(Open((npc, "  A  e\u0301\nB  ")));
            int initial = VisibleVertices();
            Assert.AreEqual(4, initial);
            Elapse(2.0 / 24);
            Assert.AreEqual(initial, VisibleVertices());
            Elapse(1.0 / 24);
            int accent = VisibleVertices();
            Assert.Greater(accent, initial);
            Elapse(1.0 / 24);
            Assert.AreEqual(accent, VisibleVertices());
            Elapse(1.0 / 24);
            Assert.AreEqual(accent + 4, VisibleVertices());
            Assert.IsTrue(Complete);
        }

        [Test]
        public void SpeechCountsOnlyLettersAndDiscardsCatchUpDebt()
        {
            Assert.IsTrue(Open((npc, "A 1'b,c!defghij"), (player, "abcdefghij")));
            int letters = 1;
            for (int i = 1; i < text.text.Length; i++)
            {
                bool expected = char.IsLetter(text.text[i]) && ++letters % 5 is 2 or 0;
                double pause = text.text[i - 1] switch { ',' => 0.10, '!' => 0.18, _ => 0 };
                Assert.AreEqual(expected, Elapse(1.0 / 24 + pause), "Index " + i);
            }
            Assert.IsTrue(Complete);
            Click();
            Assert.IsTrue(Elapse(2));
            Assert.IsTrue(Complete);
            Assert.IsFalse(Elapse(1));
        }

        [TestCase(0)]
        [TestCase(0.10)]
        [TestCase(0.44)]
        public void RevealPressCannotAdvanceEvenWhenReleasedAfterCompletion(double pressTime)
        {
            Assert.IsTrue(Open((npc, "A...B"), (npc, "A...B"), (player, "A...B")));
            for (int i = 0; i < 3; i++)
            {
                Elapse(pressTime);
                Assert.IsFalse(Complete);
                ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
                Elapse(1);
                ExecuteEvents.Execute(next, click, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
                ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
                Assert.IsTrue(Complete);
                Assert.Zero(finishes);
                Click();
            }
            Assert.AreEqual(1, finishes);
        }

        [Test]
        public void InstantRevealIsSilentAndSeparateFromAdvance()
        {
            Assert.IsTrue(Open((npc, "A,B"), (player, "Answer.")));
            Elapse(0.08);
            Assert.AreEqual(8, VisibleVertices());
            Click();
            Assert.IsTrue(Complete);
            Assert.IsFalse(Elapse(5));
            Assert.AreEqual("A,B", text.text);
            Click();
            Assert.AreEqual(4, VisibleVertices());
            Click();
            Assert.Zero(finishes);
            Assert.IsTrue(Complete);
            Click();
            Assert.AreEqual(1, finishes);
        }

        [TestCase(1.05f, 1.05f)]
        [TestCase(0f, 1f)]
        [TestCase(-1f, 1f)]
        [TestCase(10f, 1f)]
        [TestCase(float.NaN, 1f)]
        [TestCase(float.PositiveInfinity, 1f)]
        [TestCase(float.NegativeInfinity, 1f)]
        public void PitchFollowsAnchorAcrossExchanges(float configured, float expected)
        {
            var voice = player.gameObject.AddComponent(Runtime("ChapterSpeakerVoice"));
            voice.GetType().GetField("pitch", Private).SetValue(voice, configured);
            var source = presenter.GetComponent<AudioSource>();
            Assert.IsTrue(Open((npc, "N"), (player, "P")));
            Assert.IsTrue(Complete);
            Assert.AreEqual(1f, source.pitch, 0.001f);
            Click();
            Assert.AreEqual(expected, source.pitch, 0.001f);
            Click();
            Assert.IsTrue(Open((player, "P"), (npc, "N")));
            Assert.AreEqual(expected, source.pitch, 0.001f);
            Click();
            Assert.AreEqual(1f, source.pitch, 0.001f);
            Click();
            Assert.AreEqual(2, finishes);
        }

        [TestCase("clip")]
        [TestCase("source")]
        [TestCase("disabled")]
        public void PlaceholderIsConfiguredButOptional(string missing)
        {
            var source = presenter.GetComponent<AudioSource>();
            Assert.AreEqual(1, presenter.GetComponentsInChildren<AudioSource>(true).Length);
            Assert.AreEqual("ChapterSpeechPulse_Placeholder", source.clip.name);
            Assert.That(source.clip.length, Is.InRange(0.05f, 0.07f));
            Assert.AreEqual(0.10f, source.volume, 0.001f);
            Assert.IsFalse(source.loop || source.playOnAwake);
            Assert.Zero(source.spatialBlend);
            if (missing == "clip") source.clip = null;
            if (missing == "disabled") source.enabled = false;
            if (missing == "source") UnityEngine.Object.DestroyImmediate(source);
            Assert.IsTrue(Open((npc, "Test")));
            Advance();
            Assert.AreEqual(1, finishes);
        }

        [Test]
        public void PressDeliveredOnOpeningFrameCannotAdvanceOnLaterRelease()
        {
            Assert.IsTrue(Open((npc, "First"), (player, "Second")));
            var control = next.GetComponent(Runtime("ChapterContinue"));
            // Preview scenes have no player loop. Model delivery either side of the frame boundary.
            var opened = control.GetType().GetField("openedFrame", BindingFlags.NonPublic | BindingFlags.Instance);
            Elapse(1);
            opened.SetValue(control, Time.frameCount);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerDownHandler);
            opened.SetValue(control, Time.frameCount - 1);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("First", text.text);
            Advance();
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
            Advance();
            Assert.AreEqual("It's quiet.", text.text);
            Assert.AreEqual(left, bubble.anchoredPosition.x);
            Advance();
            Assert.AreEqual("Yes.", text.text);
            Assert.Greater(bubble.anchoredPosition.x, left);
            Advance();
            Assert.AreEqual("I'll help.", text.text);
            Assert.AreEqual(left, bubble.anchoredPosition.x);
            Assert.Zero(finishes);
            Advance();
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
            Advance();
            ExecuteEvents.Execute(next, click, ExecuteEvents.pointerClickHandler);
            Assert.AreEqual("Second", text.text);
            Assert.Zero(finishes);
            var control = next.GetComponent(Runtime("ChapterContinue"));
            var old = (Action<bool>)control.GetType().GetField("advance",
                BindingFlags.NonPublic | BindingFlags.Instance).GetValue(control);
            Advance();
            Assert.IsTrue(Open((npc, "New")));
            old(true);
            Assert.AreEqual(1, finishes);
            Assert.IsTrue(next.activeSelf);
            Advance();
            Assert.AreEqual(2, finishes);
        }

        [TestCase("missing")]
        [TestCase("disabled")]
        [TestCase("misbound")]
        public void InvalidRevealRejectsOnceAndRecovers(string fault)
        {
            var field = presenter.GetType().GetField("reveal", Private);
            var effect = (Behaviour)Reveal;
            Assert.AreSame(effect, field.GetValue(presenter));
            if (fault == "missing") field.SetValue(presenter, null);
            if (fault == "disabled") effect.enabled = false;
            if (fault == "misbound")
            {
                var label = next.GetComponentInChildren<Text>(true);
                field.SetValue(presenter, label.gameObject.AddComponent(effect.GetType()));
            }

            LogAssert.Expect(LogType.Error, "Chapter dialogue: assign an enabled ChapterCharacterReveal " +
                "on the line Text's GameObject to the presenter's Reveal field.");
            Assert.IsFalse(Open((npc, "AB")));
            LogAssert.NoUnexpectedReceived();
            Assert.IsFalse((bool)presenter.GetType().GetProperty("IsOpen").GetValue(presenter));
            Assert.IsFalse(next.activeSelf);
            Assert.IsFalse(text.transform.parent.gameObject.activeSelf);
            Assert.Zero(finishes);
            foreach (var owner in new[] { movement, interaction })
                Assert.That(owner.GetType().GetField("inputBlockers", Private).GetValue(owner), Is.Empty);

            effect.enabled = true;
            field.SetValue(presenter, effect);
            Assert.IsTrue(Open((npc, "AB")));
            Assert.IsFalse(Complete);
            Assert.Zero(finishes);
            Advance();
            Assert.AreEqual(1, finishes);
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
            Advance();
            Assert.AreEqual(1, finishes);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LostAnchorCancelsEvenBeforeFinalClickAndDiscardsPress(bool destroy)
        {
            Assert.IsTrue(Open((player, "First"), (npc, "Last")));
            Advance();
            Elapse(1);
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
            Advance();
            Assert.AreEqual(1, finishes);
        }
    }
}
