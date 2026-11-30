using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class IvoMeasurementSceneSetup
{
    private static readonly string ScenePath = Path.ChangeExtension("Assets/Scenes/Prototype", "unity");

    [MenuItem("Repaired/Add Ivo Measurement to Prototype")]
    public static void AddToPrototype()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || SceneManager.sceneCount != 1 ||
            EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open Prototype by itself outside Play Mode and save existing edits.");

        var workshop = scene.GetRootGameObjects().Single(go => go.name == "Ivo Workshop");
        var canvas = Require<Canvas>();
        var progress = Require<PrototypeProgress>();
        var dialogue = Require<DialogueUI>();
        var movement = Require<HorizontalMovement>();
        var interaction = Require<PlayerInteraction>();
        var inspection = Require<InspectionPanelUI>();
        var diagnosis = Require<BirdDiagnosisUI>();
        Require<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        if (Find<Inventory>() != null || Find<LinkageMeasurementUI>() != null ||
            workshop.transform.Find("Ivo") != null)
            throw new InvalidOperationException("Ivo measurement or inventory already exists.");
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");
        if (sprite == null) throw new InvalidOperationException("Prototype placeholder sprite is missing.");

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add Ivo Measurement");
        try
        {
            var parts = Label("Parts Readout", canvas.transform, Vector2.zero, new Vector2(470, 60), 26, "Parts: none");
            parts.rectTransform.anchorMin = parts.rectTransform.anchorMax = Vector2.one;
            parts.rectTransform.anchoredPosition = new Vector2(-250, -43);
            parts.alignment = TextAnchor.MiddleRight;
            var inventory = Create("Prototype Inventory").AddComponent<Inventory>();
            Wire(inventory, ("partsLabel", parts));
            Wire(progress, ("inventory", inventory));

            var controller = Create("Linkage Measurement UI", canvas.transform).AddComponent<LinkageMeasurementUI>();
            var overlay = Rect("Linkage Measurement Overlay", canvas.transform, Vector2.zero, Vector2.zero);
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            overlay.offsetMin = overlay.offsetMax = Vector2.zero;
            overlay.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.78f);

            var card = Rect("Measurement Card", overlay, Vector2.zero, new Vector2(1200, 690));
            card.gameObject.AddComponent<Image>().color = new Color(0.13f, 0.11f, 0.1f);
            Label("Title", card, new Vector2(0, 285), new Vector2(1060, 65), 42, "Reference linkage");
            var instruction = Label("Instruction", card, new Vector2(0, 202), new Vector2(1080, 65), 32, "");
            var ruler = Rect("Ruler", card, new Vector2(0, 78), new Vector2(950, 140));
            Label("Ruler unit", card, new Vector2(527, 38), new Vector2(70, 40), 26, "cm");
            var feedback = Label("Feedback", card, new Vector2(0, -156), new Vector2(1060, 70), 30, "");
            var entry = Rect("Entry Controls", card, Vector2.zero, Vector2.zero);
            var answer = AnswerField(entry);
            var submit = CreateButton("Submit", entry, new Vector2(320, -67));
            var close = CreateButton("Close (Esc)", card, new Vector2(0, -259));

            overlay.gameObject.SetActive(false);
            Wire(controller, ("progress", progress), ("dialogue", dialogue), ("movement", movement),
                ("interaction", interaction), ("inspection", inspection), ("diagnosis", diagnosis),
                ("panelRoot", overlay.gameObject), ("ruler", ruler), ("instruction", instruction),
                ("feedback", feedback), ("entryControls", entry.gameObject), ("answer", answer),
                ("submitButton", submit), ("closeButton", close));

            var ivo = Create("Ivo", workshop.transform);
            ivo.transform.localPosition = new Vector3(0, -1.5f, 0);
            var trigger = ivo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.4f, 3);
            var visual = Create("Ivo Placeholder", ivo.transform);
            visual.transform.localScale = new Vector3(0.8f, 1.5f, 1);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = new Color(0.46f, 0.72f, 0.70f);
            renderer.sortingOrder = 5;
            var label = Create("Ivo Label", ivo.transform);
            label.transform.localPosition = Vector3.up;
            var name = label.AddComponent<TextMesh>();
            name.text = "Ivo";
            name.anchor = TextAnchor.MiddleCenter;
            name.characterSize = 0.055f;
            name.fontSize = 64;
            label.GetComponent<MeshRenderer>().sortingOrder = 6;
            Wire(ivo.AddComponent<IvoDialogueInteractable>(), ("dialogue", dialogue),
                ("progress", progress), ("measurement", controller));

            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Ivo measurement and inventory added. Review and save Prototype.");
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
    }

    private static T Find<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);

    private static T Require<T>() where T : Object
    {
        T component = Find<T>();
        return component != null ? component : throw new InvalidOperationException("Missing " + typeof(T).Name);
    }

    private static GameObject Create(string name, Transform parent = null, params Type[] components)
    {
        var go = new GameObject(name, components);
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        if (parent != null) go.transform.SetParent(parent, false);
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
        var text = Rect(name, parent, position, size).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.text = value;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(string name, Transform parent, Vector2 position)
    {
        var rect = Rect(name, parent, position, new Vector2(260, 68));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.38f, 0.25f, 0.16f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        Label("Label", rect, Vector2.zero, new Vector2(245, 60), 30, name);
        return button;
    }

    private static InputField AnswerField(Transform parent)
    {
        var rect = Rect("Answer Field", parent, new Vector2(-145, -67), new Vector2(300, 68));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.25f, 0.21f, 0.19f);
        var field = rect.gameObject.AddComponent<InputField>();
        field.targetGraphic = image;
        field.textComponent = Label("Value", rect, Vector2.zero, new Vector2(270, 55), 29, "");
        var placeholder = Label("Placeholder", rect, Vector2.zero, new Vector2(270, 55), 27, "Type length");
        placeholder.color = new Color(0.8f, 0.8f, 0.8f);
        field.placeholder = placeholder;
        Label("Answer unit", parent, new Vector2(54, -67), new Vector2(70, 44), 30, "cm");
        return field;
    }

    private static void Wire(Object target, params (string Field, Object Value)[] fields)
    {
        var serialized = new SerializedObject(target);
        foreach (var (field, value) in fields)
            serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }
}
