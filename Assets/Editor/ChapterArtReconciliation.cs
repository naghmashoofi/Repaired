using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ChapterArtReconciliation
{
    private const string ScenePath = "Assets/Scenes/Chapter.unity";

    private static GameObject Child(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Remove(Transform parent, string name)
    {
        var old = parent.Find(name);
        if (old) Object.DestroyImmediate(old.gameObject);
    }

    private static void Shape(Transform parent, string name, Vector2[] points, Color color, int order)
    {
        string path = "Assets/Settings/Chapter" + name.Replace(" ", "") + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!mesh)
        {
            mesh = new Mesh { name = name };
            var vertices = new Vector3[points.Length];
            for (int i = 0; i < points.Length; i++) vertices[i] = points[i];
            mesh.vertices = vertices;
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
        }
        var go = Child(parent, name);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        var colors = new Color[points.Length];
        for (int i = 0; i < colors.Length; i++) colors[i] = color;
        mesh.colors = colors;
        EditorUtility.SetDirty(mesh);
        renderer.sortingOrder = order;
    }

    private static void Block(Transform parent, string name, Vector2 position, Vector2 size, Color color, int order)
    {
        var go = Child(parent, name);
        go.transform.localPosition = position;
        go.transform.localScale = new Vector3(size.x, size.y, 1);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");
        renderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private static void Reference(Component component, string property, Object value)
    {
        var serialized = new SerializedObject(component);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Text Label(Transform parent, string name, string message, Vector2 position, Vector2 size, int fontSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = new Color(.16f, .19f, .22f);
        text.alignment = TextAnchor.MiddleCenter;
        text.text = message;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(.5f, .5f);
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = size;
        return text;
    }

    // Separate authoring operation; never invoked by the visual reconciliation path.
    private static void Notebook(Transform world, Transform player)
    {
        var scene = world.gameObject.scene;
        foreach (var root in scene.GetRootGameObjects())
            if (root.GetComponentInChildren<ChapterNotebookUI>(true)) return;
        var canvas = new GameObject("Chapter Notebook", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.GetComponent<Canvas>().sortingOrder = 100;
        var scale = canvas.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1280, 720);
        var panel = new GameObject("Notebook Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(880, 500);
        panel.GetComponent<Image>().color = new Color(1, .94f, .81f);
        Label(panel.transform, "Title", "Notebook", new Vector2(0, 185), new Vector2(800, 60), 36);
        var objective = Label(panel.transform, "Objective", "Talk to Mara", new Vector2(0, 100), new Vector2(800, 70), 28);
        var clues = Label(panel.transform, "Clues", "No clues collected yet.", new Vector2(0, -20), new Vector2(800, 140), 25);
        var close = Label(panel.transform, "Close", "Close", new Vector2(0, -180), new Vector2(220, 60), 28);
        var button = close.gameObject.AddComponent<Button>();
        button.targetGraphic = close;
        var notebook = canvas.AddComponent<ChapterNotebookUI>();
        Reference(notebook, "world", world.GetComponent<ChapterWorld>());
        Reference(notebook, "movement", player.GetComponent<HorizontalMovement>());
        Reference(notebook, "interaction", player.GetComponent<PlayerInteraction>());
        Reference(notebook, "panelRoot", panel);
        Reference(notebook, "objective", objective);
        Reference(notebook, "clues", clues);
        Reference(notebook, "closeButton", button);
        panel.SetActive(false);
        bool events = false;
        foreach (var root in scene.GetRootGameObjects())
            if (root.GetComponentInChildren<EventSystem>(true)) events = true;
        if (!events) new GameObject("Chapter Events", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    // Explicit notebook authoring entry; does not invoke any visual reconciliation.
    public static void AddNotebook(Scene scene)
    {
        if(Application.isPlaying || scene.name != "Chapter") throw new System.InvalidOperationException("Chapter Edit Mode only.");
        Transform world=null, player=null;
        foreach(var root in scene.GetRootGameObjects()) {
            if(root.GetComponent<ChapterWorld>())world=root.transform;
            if(root.GetComponent<HorizontalMovement>())player=root.transform;
        }
        if(!world || !player)throw new System.InvalidOperationException("Missing chapter owners.");
        Notebook(world,player);
        EditorSceneManager.MarkSceneDirty(scene);
    }
    public static void Apply(Scene scene)
    {
        if (Application.isPlaying || scene.path != ScenePath) throw new System.InvalidOperationException("Use the existing Chapter in Edit Mode.");
        Transform world = null, player = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.GetComponent<ChapterWorld>()) world = root.transform;
            if (root.GetComponent<HorizontalMovement>()) player = root.transform;
            foreach (var text in root.GetComponentsInChildren<TextMesh>(true))
                if (text.text == "Elin's Clocks") text.text = "Elin's Flowers";
            if (root.name == "Elin's Clocks") root.name = "Elin's Flowers";
            foreach (var door in root.GetComponentsInChildren<ChapterDoor>(true))
            {
                var serialized = new SerializedObject(door);
                var prompt = serialized.FindProperty("prompt");
                if (prompt.stringValue == "Enter Elin's Clocks") prompt.stringValue = "Enter Elin's Flowers";
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name.Contains("Elin's Clocks")) child.name = child.name.Replace("Elin's Clocks", "Elin's Flowers");
            }
        }
        if (!world || !player) throw new System.InvalidOperationException("Missing existing chapter owners.");
        var config = new SerializedObject(world.GetComponent<ChapterWorld>());
        var roots = config.FindProperty("roots");
        Color wallColor = new Color(.36f, .31f, .29f);
        Color wood = new Color(.49f, .30f, .22f);
        for (int i = 1; i < roots.arraySize; i++)
        {
            var root = ((GameObject)roots.GetArrayElementAtIndex(i).objectReferenceValue).transform;
            Remove(root, "Art Reconciliation");
            Remove(root, "Counter");
            Remove(root, "Worktop");
            var art = Child(root, "Art Reconciliation").transform;
            Shape(art, "Left Side Wall", new[] { new Vector2(-8, 0), new Vector2(-5.5f, .5f), new Vector2(-5.5f, 6), new Vector2(-8, 7) }, wallColor, 0);
            Shape(art, "Right Side Wall", new[] { new Vector2(5.5f, .5f), new Vector2(8, 0), new Vector2(8, 7), new Vector2(5.5f, 6) }, wallColor, 0);
            var exit = root.Find("Return to street");
            Remove(exit, "Door"); Remove(exit, "Panel"); Remove(exit, "Handle");
            Shape(exit, "Side Wall Door", new[] { new Vector2(-.7f, -1.3f), new Vector2(.4f, -.95f), new Vector2(.4f, 1.65f), new Vector2(-.7f, 1.3f) }, wood, 4);
            Block(exit, "Handle", new Vector2(.2f, 0), new Vector2(.12f, .16f), new Color(1, .94f, .75f), 5);
            string counterName = i == (int)ChapterWorld.Place.Repair ? "Workbench" : "Counter";
            Shape(art, counterName + " Foreground", new[] { new Vector2(4.2f, 0), new Vector2(7.5f, .4f), new Vector2(7.5f, 1.4f), new Vector2(4.2f, 1) }, wood, 30);
            Shape(art, counterName + " Top", new[] { new Vector2(4.2f, 1), new Vector2(7.5f, 1.4f), new Vector2(8, 1.7f), new Vector2(4.7f, 1.3f) }, new Color(.22f, .25f, .24f), 31);
            if (i != (int)ChapterWorld.Place.Repair)
            {
                var npc = Child(art, "Shopkeeper Visual Anchor").transform;
                npc.localPosition = new Vector3(6, .2f, 0);
                npc.localScale = new Vector3(-1, 1, 1);
                Block(npc, "Clothing", new Vector2(0, .65f), new Vector2(.65f, 1.3f), i == (int)ChapterWorld.Place.Elin ? new Color(.48f, .59f, .43f) : wood, 20);
                Block(npc, "Face", new Vector2(0, 1.48f), new Vector2(.48f, .5f), new Color(.96f, .76f, .58f), 21);
                Block(npc, "Facing", new Vector2(.29f, 1.46f), new Vector2(.12f, .12f), new Color(.96f, .76f, .58f), 21);
            }
            if (i == (int)ChapterWorld.Place.Elin)
            {
                foreach (var clock in root.GetComponentsInChildren<Transform>(true))
                    if (clock && clock.name == "Clock") Object.DestroyImmediate(clock.gameObject);
                for (int n = 0; n < 4; n++)
                {
                    float x = .8f + n * 1.2f;
                    Block(art, "Flower pot", new Vector2(x, 3), new Vector2(.65f, .6f), wood, 2);
                    Block(art, "Foliage", new Vector2(x, 3.65f), new Vector2(.85f, .8f), new Color(.39f, .54f, .33f), 1);
                    Block(art, "Sunflower", new Vector2(x, 4.1f), new Vector2(.5f, .5f), new Color(.87f, .65f, .28f), 3);
                }
            }
        }
        // Visual reconciliation deliberately leaves notebook wiring untouched.
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Repaired/Reconcile Chapter Visuals Only")]
    public static void ApplyToExisting()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.isDirty) throw new System.InvalidOperationException("Preserve unsaved changes before applying chapter authoring.");
        if (scene.path != ScenePath) scene = EditorSceneManager.OpenScene(ScenePath);
        Apply(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.InvalidOperationException("Chapter save failed.");
    }
}
