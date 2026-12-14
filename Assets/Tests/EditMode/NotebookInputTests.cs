using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Repaired.Tests
{
    public sealed class NotebookInputTests
    {
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string EditModeInputFlag = "RUN_PLAYER_UPDATES_IN_EDIT_MODE";
        private Scene scene;
        private Keyboard keyboard;
        private InputSettings inputSettings;
        private bool ranPlayerUpdatesInEditMode;
        private Component interaction;
        private Component notebook;
        private Component dialogue;

        [SetUp]
        public void SetUp()
        {
            scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Prototype.unity");
            // This process-local feature flag lets a manual input update process game actions.
            inputSettings = InputSystem.settings;
            ranPlayerUpdatesInEditMode = (bool)inputSettings.GetType().GetMethod("IsFeatureEnabled", Members)
                .Invoke(inputSettings, new object[] { EditModeInputFlag });
            inputSettings.SetInternalFeatureFlag(EditModeInputFlag, true);
            keyboard = InputSystem.AddDevice<Keyboard>();
            Call(FindComponent("LocationManager"), "Start");
            interaction = FindComponent("PlayerInteraction");
            notebook = FindComponent("NotebookUI");
            dialogue = FindComponent("DialogueUI");
            Call(interaction, "Awake");
            Call(interaction, "OnEnable");
            Call(notebook, "Awake");
            Call(notebook, "OnEnable");
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (notebook != null)
                {
                    Call(notebook, "OnDisable");
                    Call(notebook, "OnDestroy");
                }
                if (interaction != null)
                {
                    Call(interaction, "OnDisable");
                    Call(interaction, "OnDestroy");
                }
            }
            finally
            {
                if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
                if (inputSettings != null)
                    inputSettings.SetInternalFeatureFlag(EditModeInputFlag, ranPlayerUpdatesInEditMode);
                if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [TestCase("DialogueInteractable", true)]
        [TestCase("DialogueInteractable", false)]
        [TestCase("DoorwayTransition", true)]
        [TestCase("DoorwayTransition", false)]
        public void NotebookWinsOverWorldInteractionInEitherUpdateOrder(string targetType, bool notebookFirst)
        {
            RegisterTarget(targetType);
            var location = FindComponent("LocationManager");
            object initialLocation = GetProperty(location, "CurrentLocation");
            var panel = (GameObject)notebook.GetType().GetField("panelRoot", Members).GetValue(notebook);

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.N, Key.E));
            InputSystem.Update();
            Call(notebookFirst ? notebook : interaction, "Update");
            Call(notebookFirst ? interaction : notebook, "Update");

            Assert.That(GetProperty(dialogue, "IsOpen"), Is.False, "E should not open Mara's dialogue.");
            Assert.That(GetProperty(location, "CurrentLocation"), Is.EqualTo(initialLocation),
                "E should not travel through the doorway.");
            Assert.That(panel.activeSelf, Is.True, "N should open the notebook once.");
        }

        [TestCase("DialogueInteractable")]
        [TestCase("DoorwayTransition")]
        public void EAloneDispatchesToTheRegisteredTarget(string targetType)
        {
            RegisterTarget(targetType);
            var location = FindComponent("LocationManager");
            object initialLocation = GetProperty(location, "CurrentLocation");

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            InputSystem.Update();
            Call(interaction, "Update");

            if (targetType == "DialogueInteractable")
                Assert.That(GetProperty(dialogue, "IsOpen"), Is.True);
            else
                Assert.That(GetProperty(location, "CurrentLocation"), Is.Not.EqualTo(initialLocation));
        }

        private void RegisterTarget(string typeName)
        {
            var mara = FindComponent("DialogueInteractable");
            // Use the shop's exit, beside Mara in the authored location root.
            var target = typeName == "DoorwayTransition"
                ? mara.transform.parent.GetComponentsInChildren(RuntimeType(typeName)).Single()
                : mara;
            Call(interaction, "OnTriggerEnter2D", target.GetComponent<Collider2D>());
        }

        private Component FindComponent(string typeName)
        {
            var type = RuntimeType(typeName);
            return scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren(type))
                .Single();
        }

        private static Type RuntimeType(string typeName) => Type.GetType(typeName + ", Assembly-CSharp", true);

        private static object GetProperty(Component target, string name) =>
            target.GetType().GetProperty(name, Members).GetValue(target);

        private static void Call(Component target, string name, params object[] arguments) =>
            target.GetType().GetMethod(name, Members).Invoke(target, arguments);
    }
}
