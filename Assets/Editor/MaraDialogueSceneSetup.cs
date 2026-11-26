using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class MaraDialogueSceneSetup
{
    [MenuItem("Repaired/Add Mara Dialogue to Prototype")]
    public static void AddToPrototype()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1 ||
            scene.isDirty || Path.ChangeExtension(scene.path, null) != "Assets/Scenes/Prototype")
            throw new InvalidOperationException("Stop Play Mode, open Prototype by itself, and save any current edits.");

        GameObject shop = scene.GetRootGameObjects().Single(go => go.name == "Repair Shop");
        HorizontalMovement movement = Find<HorizontalMovement>();
        PlayerInteraction interaction = Find<PlayerInteraction>();
        InspectionPanelUI inspection = Find<InspectionPanelUI>();
        Canvas canvas = Find<Canvas>();
        Sprite square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");
        if (movement == null || interaction == null || inspection == null || canvas == null ||
            Find<InputSystemUIInputModule>() == null || square == null)
            throw new InvalidOperationException("Prototype needs the player, bird inspection, Canvas, Input System EventSystem and placeholder sprite.");
        if (Find<DialogueUI>() != null || Find<DialogueInteractable>() != null ||
            Find<PrototypeProgress>() != null || shop.transform.Find("Mara") != null)
            throw new InvalidOperationException("Mara dialogue or progression already exists.");

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add Mara Dialogue");
        try
        {
            Text objective = Label("Objective", canvas.transform, Vector2.zero, new Vector2(640, 42), 28, "Talk to Mara");
            objective.rectTransform.anchorMin = objective.rectTransform.anchorMax = new Vector2(0.5f, 1);
            objective.rectTransform.anchoredPosition = new Vector2(0, -78);
            var progress = Create("Prototype Progress").AddComponent<PrototypeProgress>();
            Wire(progress, ("objectiveLabel", objective));

            var dialogue = Create("Dialogue UI", canvas.transform, typeof(RectTransform)).AddComponent<DialogueUI>();
            RectTransform overlay = Rect("Dialogue Overlay", canvas.transform, Vector2.zero, Vector2.zero);
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            overlay.offsetMin = overlay.offsetMax = Vector2.zero;
            overlay.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.75f);
            RectTransform card = Rect("Dialogue Card", overlay, Vector2.zero, new Vector2(1000, 440));
            card.gameObject.AddComponent<Image>().color = new Color(0.13f, 0.11f, 0.1f);
            Text speaker = Label("Speaker", card, new Vector2(0, 138), new Vector2(880, 70), 40, "Mara");
            Text line = Label("Line", card, new Vector2(0, 20), new Vector2(880, 144), 32, "");
            Button close = CreateButton(card, "Close (Esc)", -175, out _);
            Button advance = CreateButton(card, "Continue", 175, out Text advanceLabel);
            overlay.gameObject.SetActive(false);
            Wire(dialogue, ("panelRoot", overlay.gameObject), ("speakerText", speaker), ("lineText", line),
                ("advanceLabel", advanceLabel), ("advanceButton", advance), ("closeButton", close),
                ("movement", movement), ("interaction", interaction), ("inspection", inspection));

            GameObject mara = Create("Mara", shop.transform);
            // Between the bird and the return spawn, clear of the normal bird and door ranges.
            mara.transform.localPosition = new Vector3(2.7f, -1.5f, 0);
            var trigger = mara.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.2f, 3);
            var visual = Create("Mara Placeholder", mara.transform);
            visual.transform.localScale = new Vector3(0.75f, 1.5f, 1);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = square;
            renderer.color = new Color(0.73f, 0.51f, 0.64f);
            renderer.sortingOrder = 5;
            var label = Create("Mara Label", mara.transform);
            label.transform.localPosition = new Vector3(0, 1, 0);
            var text = label.AddComponent<TextMesh>();
            text.text = "Mara";
            text.anchor = TextAnchor.MiddleCenter;
            text.characterSize = 0.055f;
            text.fontSize = 64;
            label.GetComponent<MeshRenderer>().sortingOrder = 6;
            Wire(mara.AddComponent<DialogueInteractable>(), ("dialogue", dialogue), ("progress", progress));
            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Mara dialogue added. Review and save Prototype.");
        }
        catch
        {
            Undo.RevertAllDownToGroup(undoGroup);
            throw;
        }
    }

    public static void ApplyAndSave()
    {
        if (SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save the current scene before opening Prototype.");
        var asset = AssetDatabase.FindAssets("Prototype t:Scene", new[] { "Assets/Scenes" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Single(path => Path.ChangeExtension(path, null) == "Assets/Scenes/Prototype");
        Scene scene = EditorSceneManager.OpenScene(asset);
        AddToPrototype();
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Prototype could not be saved.");
    }

    private static T Find<T>() where T : Object =>
        Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);

    private static GameObject Create(string name, Transform parent = null, params Type[] components)
    {
        var go = new GameObject(name, components);
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        if (parent != null) Undo.SetTransformParent(go.transform, parent, "Parent " + name);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go;
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)Create(name, parent, typeof(RectTransform)).transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Text Label(string name, Transform parent, Vector2 position, Vector2 size, int fontSize, string value)
    {
        Text label = Rect(name, parent, position, size).gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.alignment = TextAnchor.MiddleCenter;
        label.fontSize = fontSize;
        label.color = Color.white;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }

    private static Button CreateButton(Transform parent, string name, float x, out Text label)
    {
        var rect = Rect(name, parent, new Vector2(x, -138), new Vector2(300, 76));
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.38f, 0.25f, 0.16f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        label = Label("Label", rect, Vector2.zero, new Vector2(290, 70), 30, name);
        return button;
    }

    private static void Wire(Object target, params (string Property, Object Value)[] references)
    {
        var serialized = new SerializedObject(target);
        foreach (var (property, value) in references)
            serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
