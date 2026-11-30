using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class PrototypeCompletionSceneSetup
{
    private static readonly string ScenePath = System.IO.Path.ChangeExtension("Assets/Scenes/Prototype", "unity");

    [MenuItem("Repaired/Add Prototype Completion")]
    public static void AddToPrototype()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || SceneManager.sceneCount != 1 ||
            EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open the saved Prototype by itself outside Play Mode.");
        if (Object.FindFirstObjectByType<PrototypeCompletionUI>(FindObjectsInactive.Include) != null)
            throw new InvalidOperationException("Prototype already has a completion screen.");

        var canvas = Require<Canvas>();
        var mara = Require<DialogueInteractable>();
        var movement = Require<HorizontalMovement>();
        var interaction = Require<PlayerInteraction>();
        Require<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add Prototype Completion");
        try
        {
            var controller = Rect("Prototype Completion UI", canvas.transform, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<PrototypeCompletionUI>();
            var overlay = Rect("Prototype Completion Overlay", canvas.transform, Vector2.zero, Vector2.zero);
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            overlay.offsetMin = overlay.offsetMax = Vector2.zero;
            overlay.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.85f);

            var card = Rect("Completion Card", overlay, Vector2.zero, new Vector2(1040, 470));
            card.gameObject.AddComponent<Image>().color = new Color(0.13f, 0.11f, 0.10f);
            Label("Title", card, 150, new Vector2(900, 74), 52, "Prototype Complete");
            Label("Summary", card, 38, new Vector2(850, 122), 36,
                "You diagnosed the bird's bent linkage, measured a reference linkage with Ivo, " +
                "received a Replacement Linkage, and reported back to Mara.");
            var feedback = Label("Replay Feedback", card, -66, new Vector2(850, 48), 28, "");
            var replay = CreateButton("Replay Prototype", card, new Vector2(0, -133), 330);
            var quit = CreateButton("Quit", card, new Vector2(0, -201), 190);
            overlay.gameObject.SetActive(false);

            Wire(controller, ("panelRoot", overlay.gameObject), ("replayButton", replay),
                ("quitButton", quit), ("feedback", feedback), ("movement", movement), ("interaction", interaction));
            Wire(mara, ("completion", controller));
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
        }
        catch
        {
            Undo.RevertAllDownToGroup(group);
            throw;
        }
    }

    public static void ApplyAndSave()
    {
        if (Enumerable.Range(0, SceneManager.sceneCount).Any(index => SceneManager.GetSceneAt(index).isDirty))
            throw new InvalidOperationException("Save open scene edits before loading Prototype.");
        var scene = EditorSceneManager.OpenScene(ScenePath);
        AddToPrototype();
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Prototype could not be saved.");
        Debug.Log("Saved Prototype with the completion screen.");
    }

    private static T Require<T>() where T : Object
    {
        var component = Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
        return component != null ? component : throw new InvalidOperationException("Missing " + typeof(T).Name);
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Text Label(string name, Transform parent, float y, Vector2 size, int fontSize, string value)
    {
        var text = Rect(name, parent, new Vector2(0, y), size).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.text = value;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(string name, Transform parent, Vector2 position, float width)
    {
        var rect = Rect(name, parent, position, new Vector2(width, 57));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.38f, 0.25f, 0.16f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        Label("Label", rect, 0, rect.sizeDelta, 30, name);
        return button;
    }

    private static void Wire(Object target, params (string Field, Object Value)[] fields)
    {
        var serialized = new SerializedObject(target);
        foreach (var (field, value) in fields)
            serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }
}
