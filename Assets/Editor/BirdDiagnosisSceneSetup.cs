using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class BirdDiagnosisSceneSetup
{
    [MenuItem("Repaired/Add Bird Diagnosis to Prototype")]
    private static void AddToPrototype()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1 ||
            scene.isDirty || Path.ChangeExtension(scene.path, null) != "Assets/Scenes/Prototype")
            throw new InvalidOperationException("Open Prototype by itself, exit Play Mode, and save existing edits.");

        GameObject shop = GameObject.Find("Repair Shop");
        var bird = shop == null ? null : shop.transform.Find("Mechanical Bird")?.GetComponent<InspectableObject>();
        var canvas = Find<Canvas>();
        var progress = Find<PrototypeProgress>();
        var movement = Find<HorizontalMovement>();
        var interaction = Find<PlayerInteraction>();
        var inspection = Find<InspectionPanelUI>();
        var dialogue = Find<DialogueUI>();
        if (bird == null || canvas == null || progress == null || movement == null ||
            interaction == null || inspection == null || dialogue == null)
            throw new InvalidOperationException("Prototype needs the existing bird, Canvas, progression, player, inspection and dialogue.");
        if (Find<BirdDiagnosisUI>() != null)
            throw new InvalidOperationException("Bird diagnosis already exists.");

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add Bird Diagnosis");
        var controller = new GameObject("Bird Diagnosis UI");
        var overlay = new GameObject("Bird Diagnosis Overlay", typeof(RectTransform));
        try
        {
            controller.transform.SetParent(canvas.transform, false);
            var diagnosis = controller.AddComponent<BirdDiagnosisUI>();
            var overlayRect = (RectTransform)overlay.transform;
            overlayRect.SetParent(canvas.transform, false);
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = overlayRect.offsetMax = Vector2.zero;
            overlay.AddComponent<Image>().color = new Color(0, 0, 0, 0.75f);

            RectTransform card = Rect("Diagnosis Card", overlayRect, Vector2.zero, new Vector2(1320, 760));
            card.gameObject.AddComponent<Image>().color = new Color(0.13f, 0.11f, 0.1f);
            Label("Title", card, new Vector2(0, 320), new Vector2(1100, 60), 40, "Mechanical Bird");
            Text clue = Label("Clue", card, new Vector2(0, 135), new Vector2(1120, 112), 34, "");
            Text feedback = Label("Feedback", card, new Vector2(0, -155), new Vector2(1120, 116), 32, "");
            RectTransform choices = Rect("Diagnosis Choices", card, Vector2.zero, Vector2.zero);
            Label("Fault question", choices, new Vector2(0, 44), new Vector2(1100, 48), 30, "Which part is faulty?");
            string[] areas = { "Casing", "Spring", "Wing linkage" };
            var examine = new Button[areas.Length];
            var examineLabels = new Text[areas.Length];
            var faults = new Button[areas.Length];
            var faultLabels = new Text[areas.Length];
            for (int index = 0; index < areas.Length; index++)
            {
                float x = (index - 1) * 385;
                examine[index] = Control("Examine " + areas[index], choices, new Vector2(x, 235), 360, out examineLabels[index]);
                faults[index] = Control(areas[index], choices, new Vector2(x, -23), 360, out faultLabels[index]);
            }

            Button submit = Control("Submit", choices, new Vector2(170, -290), 290, out _);
            Button close = Control("Close (Esc)", card, new Vector2(-170, -290), 290, out _);
            submit.interactable = false;
            overlay.SetActive(false);

            var fields = new SerializedObject(diagnosis);
            Assign(fields, ("progress", progress), ("movement", movement), ("interaction", interaction),
                ("inspection", inspection), ("dialogue", dialogue), ("panelRoot", overlay),
                ("choicesRoot", choices.gameObject), ("clue", clue), ("feedback", feedback),
                ("submitButton", submit), ("closeButton", close));
            AssignArray(fields, "examineButtons", examine);
            AssignArray(fields, "examineLabels", examineLabels);
            AssignArray(fields, "faultButtons", faults);
            AssignArray(fields, "faultLabels", faultLabels);
            fields.ApplyModifiedPropertiesWithoutUndo();
            Undo.RegisterCreatedObjectUndo(controller, "Create diagnosis controller");
            Undo.RegisterCreatedObjectUndo(overlay, "Create diagnosis overlay");

            var birdFields = new SerializedObject(bird);
            Assign(birdFields, ("birdDiagnosis", diagnosis));
            birdFields.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Bird diagnosis added to Prototype. Review and save the scene.");
        }
        catch
        {
            Undo.RevertAllDownToGroup(group);
            if (controller != null) Object.DestroyImmediate(controller);
            if (overlay != null) Object.DestroyImmediate(overlay);
            throw;
        }
    }

    private static T Find<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Text Label(string name, Transform parent, Vector2 position, Vector2 size, int fontSize, string value)
    {
        var text = Rect(name, parent, position, size).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = value;
        text.raycastTarget = false;
        return text;
    }

    private static Button Control(string name, Transform parent, Vector2 position, float width, out Text label)
    {
        RectTransform rect = Rect(name, parent, position, new Vector2(width, 70));
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.38f, 0.25f, 0.16f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        label = Label("Label", rect, Vector2.zero, new Vector2(width - 16, 65), 30, name);
        return button;
    }

    private static void Assign(SerializedObject target, params (string Field, Object Value)[] fields)
    {
        foreach (var (field, value) in fields)
            target.FindProperty(field).objectReferenceValue = value;
    }

    private static void AssignArray(SerializedObject target, string field, Object[] items)
    {
        SerializedProperty property = target.FindProperty(field);
        property.arraySize = items.Length;
        for (int index = 0; index < items.Length; index++)
            property.GetArrayElementAtIndex(index).objectReferenceValue = items[index];
    }
}
