using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BirdInspectionSceneSetup
{
    [MenuItem("Repaired/Add Bird Inspection to Prototype")]
    public static void AddToPrototype()
    {
        const string path = "Assets/Scenes/Prototype.unity";
        if (Application.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != path)
        {
            if (scene.isDirty) throw new InvalidOperationException("Save your current scene first.");
            scene = EditorSceneManager.OpenScene(path);
        }
        if (scene.isDirty) throw new InvalidOperationException("Save Prototype before adding inspection.");
        if (UnityEngine.Object.FindFirstObjectByType<InspectionPanelUI>(FindObjectsInactive.Include) != null)
            throw new InvalidOperationException("Inspection already exists; do not rebuild it.");

        GameObject shop = scene.GetRootGameObjects().Single(go => go.name == "Repair Shop");
        var movement = UnityEngine.Object.FindFirstObjectByType<HorizontalMovement>();
        var interaction = UnityEngine.Object.FindFirstObjectByType<PlayerInteraction>();
        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        Sprite square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");
        if (movement == null || interaction == null || canvas == null || square == null)
            throw new InvalidOperationException("Prototype player, UI or placeholder asset missing.");

        GameObject controller = new("Inspection UI");
        controller.transform.SetParent(canvas.transform, false);
        var panel = controller.AddComponent<InspectionPanelUI>();
        GameObject overlay = Rect("Inspection Overlay", canvas.transform, Vector2.zero, Vector2.zero);
        var overlayRect = (RectTransform)overlay.transform;
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = overlayRect.offsetMax = Vector2.zero;
        overlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
        GameObject card = Rect("Inspection Card", overlay.transform, Vector2.zero, new Vector2(1000, 480));
        card.AddComponent<Image>().color = new Color(0.13f, 0.11f, 0.1f, 1f);
        Text title = Label("Inspection Title", card.transform, new Vector2(0, 150), new Vector2(900, 70), 40, "Mechanical Bird");
        Text body = Label("Observation", card.transform, new Vector2(0, 25), new Vector2(880, 170), 32, "");
        GameObject buttonObject = Rect("Close", card.transform, new Vector2(0, -155), new Vector2(260, 70));
        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(0.38f, 0.25f, 0.16f);
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        Label("Close Label", buttonObject.transform, Vector2.zero, new Vector2(250, 65), 30, "Close (Esc)");
        Assign(panel, "panelRoot", overlay);
        Assign(panel, "titleText", title);
        Assign(panel, "observationText", body);
        Assign(panel, "closeButton", button);
        Assign(panel, "movement", movement);
        Assign(panel, "interaction", interaction);
        overlay.SetActive(false);

        GameObject bird = new("Mechanical Bird");
        bird.transform.SetParent(shop.transform, false);
        bird.transform.localPosition = new Vector3(0, -1.5f, 0);
        var trigger = bird.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2, 3);
        var inspectable = bird.AddComponent<InspectableObject>();
        Assign(inspectable, "panel", panel);
        var data = new SerializedObject(inspectable);
        data.FindProperty("displayTitle").stringValue = "Mechanical Bird";
        data.FindProperty("observation").stringValue = "The mechanical bird's wing does not move freely. A closer diagnosis is needed.";
        data.ApplyModifiedPropertiesWithoutUndo();
        GameObject visual = new("Bird Placeholder");
        visual.transform.SetParent(bird.transform, false);
        visual.transform.localScale = new Vector3(0.8f, 0.6f, 1);
        var renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.sortingOrder = 5;
        renderer.color = new Color(0.72f, 0.82f, 0.88f);
        GameObject label = new("Mechanical Bird Label");
        label.transform.SetParent(bird.transform, false);
        label.transform.localPosition = new Vector3(0, 1, 0);
        var text = label.AddComponent<TextMesh>();
        text.text = "Mechanical Bird";
        text.anchor = TextAnchor.MiddleCenter;
        text.characterSize = 0.055f;
        text.fontSize = 64;
        text.color = Color.white;
        label.GetComponent<MeshRenderer>().sortingOrder = 6;

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Bird inspection added to existing Prototype scene; existing roots and doors preserved.");
    }

    private static GameObject Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = new(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return go;
    }

    private static Text Label(string name, Transform parent, Vector2 position, Vector2 size, int fontSize, string value)
    {
        Text text = Rect(name, parent, position, size).AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.text = value;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }

    private static void Assign(UnityEngine.Object target, string property, UnityEngine.Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
