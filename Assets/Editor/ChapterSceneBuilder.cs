using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Place = ChapterWorld.Place;

public static class ChapterSceneBuilder
{
    private const string Path = "Assets/Scenes/Chapter.unity";
    private const string Ink = "253840", Cream = "FFF0BF", Wood = "92553E";
    private static Sprite square;

    private static GameObject At(Transform parent, string name, float x, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(x, y, 0);
        return go;
    }

    private static GameObject Block(Transform parent, string name, float x, float y,
        float width, float height, string hex, int order = 0)
    {
        var go = At(parent, name, x, y);
        go.transform.localScale = new Vector3(width, height, 1);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        ColorUtility.TryParseHtmlString("#" + hex, out var color);
        renderer.color = color;
        renderer.sortingOrder = order;
        return go;
    }

    private static void TextAt(Transform parent, string message, float x, float y, float size, string color)
    {
        var text = At(parent, message, x, y).AddComponent<TextMesh>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 64;
        text.characterSize = size / 4;
        text.anchor = TextAnchor.MiddleCenter;
        text.text = message;
        ColorUtility.TryParseHtmlString("#" + color, out var tint);
        text.color = tint;
        var renderer = text.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = text.font.material;
        renderer.sortingOrder = 9;
    }

    private static void Clock(Transform parent, float x, float y, float scale, int hour, int minute)
    {
        var face = At(parent, "Clock", x, y).transform;
        face.localScale = Vector3.one * scale;
        Block(face, "Case", 0, 0, 3.7f, 3.7f, Wood, 2);
        Block(face, "Dial", 0, 0, 3.42f, 3.42f, Cream, 3);
        for (int i = 1; i <= 12; i++)
        {
            Vector3 point = Quaternion.Euler(0, 0, -i * 30) * Vector3.up * 1.42f;
            TextAt(face, i.ToString(), point.x, point.y, .31f, Ink);
        }
        void Hand(string name, float angle, float length, float width)
        {
            var pivot = At(face, name, 0, 0).transform;
            pivot.localRotation = Quaternion.Euler(0, 0, -angle);
            Block(pivot, "Hand", 0, length / 2, width, length, Ink, 5);
        }
        Hand("Hour", 30 * hour + minute * .5f, .81f, .14f);
        Hand("Minute", minute * 6, 1.21f, .075f);
        Block(face, "Pivot", 0, 0, .2f, .2f, Wood, 6);
    }

    private static void Ref(Component owner, string name, Object value)
    {
        var so = new SerializedObject(owner);
        so.FindProperty(name).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Door(ChapterWorld world, Transform parent, Place from, Place to,
        float x, Transform target, string prompt)
    {
        var door = At(parent, prompt, x, 1.3f);
        Block(door.transform, "Door", 0, 0, 1.9f, 2.6f, Ink, 3);
        Block(door.transform, "Panel", 0, 0, 1.56f, 2.35f, Wood, 4);
        Block(door.transform, "Handle", .55f, -.1f, .17f, .17f, Cream, 5);
        var trigger = door.AddComponent<BoxCollider2D>();
        trigger.size = new Vector2(1.8f, 2.6f);
        trigger.isTrigger = true;
        var script = door.AddComponent<ChapterDoor>();
        Ref(script, "world", world);
        Ref(script, "spawn", target);
        var so = new SerializedObject(script);
        so.FindProperty("from").intValue = (int)from;
        so.FindProperty("to").intValue = (int)to;
        so.FindProperty("prompt").stringValue = prompt;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Floor(Transform room, float half)
    {
        // Continue the floor under the backdrop beyond the walkable edges.
        Block(room, "Floor", 0, -.5f, Mathf.Max(32, half * 2), 1, "584745").AddComponent<BoxCollider2D>();
        foreach (int side in new[] { -1, 1 })
        {
            var wall = At(room, "Boundary", side * (half + .5f), 2);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 6);
        }
    }

    private static void Interior(Transform root, Place place, string color)
    {
        Floor(root, 8);
        Block(root, "Plaster", 0, 5, 32, 10, color, -2);
        Block(root, "Wainscot", 0, 1, 32, 2, "785445", -1);
        Block(root, "Counter", 4, .68f, 5, 1.36f, Wood, 1);
        Block(root, "Worktop", 4, 1.42f, 5.4f, .19f, Ink, 2);
        TextAt(root, "Street", -6, 3, .41f, Cream);
        switch (place)
        {
            case Place.Ivo:
                Block(root, "Tool board", 4, 4, 6, 3, Ink, 1);
                for (int i = 0; i < 5; i++)
                {
                    Block(root, "Handle", 2 + i, 3.8f, .16f, 1.55f, Wood, 2);
                    Block(root, "Hammer", 2 + i, 4.6f, .69f, .32f, Cream, 3);
                }
                break;
            case Place.Bakery:
                for (int row = 0; row < 3; row++)
                {
                    Block(root, "Bread shelf", 3.5f, 2.6f + row, 6, .16f, Ink, 2);
                    for (int i = 0; i < 4; i++)
                        Block(root, "Loaf", 1.4f + i * 1.4f, 2.9f + row, 1.1f, .46f, "EFB767", 1);
                }
                break;
            case Place.Repair:
                Block(root, "Parts drawers", 3.5f, 4, 5.8f, 2.6f, Ink, 1);
                for (int i = 0; i < 12; i++)
                {
                    float x = 1.45f + i % 4 * 1.36f, y = 3.22f + i / 4 * .78f;
                    Block(root, "Drawer", x, y, 1.26f, .68f, Wood, 2);
                    Block(root, "Label", x, y, .4f, .12f, Cream, 3);
                }
                break;
            case Place.Elin:
                Clock(root, 2, 4, .65f, 10, 10);
                Clock(root, 5.5f, 4.5f, .77f, 2, 0);
                break;
        }
    }

    [MenuItem("Repaired/Create Chapter Foundations")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Path))
            throw new System.InvalidOperationException("Chapter already exists. Preserve authored work.");
        square = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        var world = new GameObject("Chapter").AddComponent<ChapterWorld>();
        var view = At(null, "Camera", 0, 4).AddComponent<Camera>();
        view.tag = "MainCamera";
        view.orthographic = true;
        view.orthographicSize = 5;
        view.transform.position = new Vector3(0, 4, -10);
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.68f, .82f, .82f);
        view.gameObject.AddComponent<AudioListener>();
        var player = At(null, "Celestia", -4.5f, .85f);
        player.tag = "Player";
        Block(player.transform, "Coat", 0, -.15f, .74f, 1.3f, "263145", 12);
        Block(player.transform, "Face", 0, .59f, .58f, .54f, "F6C195", 12);
        Block(player.transform, "Hair", -.03f, .83f, .69f, .24f, "573735", 13);
        var body = player.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        var box = player.AddComponent<BoxCollider2D>();
        box.size = new Vector2(.8f, 1.6f);
        box.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Settings/PlayerFrictionless.physicsMaterial2D");
        player.AddComponent<HorizontalMovement>();
        var interaction = player.AddComponent<PlayerInteraction>();
        Ref(world, "walker", body);
        Ref(world, "view", view);
        var hud = new GameObject("Prompt", typeof(Canvas)).GetComponent<Canvas>();
        hud.renderMode = RenderMode.ScreenSpaceOverlay;
        var text = new GameObject("Prompt text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(hud.transform, false);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 26;
        text.alignment = TextAnchor.MiddleCenter;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(.5f, 0);
        text.rectTransform.sizeDelta = new Vector2(650, 56);
        text.rectTransform.anchoredPosition = new Vector2(0, 34);
        var prompt = hud.gameObject.AddComponent<InteractionPromptUI>();
        Ref(prompt, "promptText", text);
        Ref(interaction, "promptUI", prompt);
        var street = new GameObject("Street").transform;
        Floor(street, 26);
        string[] names = { "Street", "Ivo's Workshop", "Bakery", "Repair Shop", "Elin's Flowers" };
        string[] colors = { "", "527987", "BD6951", "638573", "766387" };
        var config = new SerializedObject(world);
        var roots = config.FindProperty("roots");
        roots.arraySize = names.Length;
        roots.GetArrayElementAtIndex(0).objectReferenceValue = street.gameObject;
        for (int i = 1; i < names.Length; i++)
        {
            var place = (Place)i;
            float x = (i - 1) * 12 - 18;
            var room = new GameObject(names[i]).transform;
            roots.GetArrayElementAtIndex(i).objectReferenceValue = room.gameObject;
            Interior(room, place, colors[i]);
            var front = At(street, names[i], x, 0).transform;
            Block(front, "Facade", 0, 3.1f, 7, 6.2f, colors[i]);
            Block(front, "Cornice", 0, 6.2f, 7.45f, .44f, Ink, 1);
            Block(front, "Sign", 0, 4.25f, 6.5f, 1, Ink, 1);
            TextAt(front, names[i], 0, 4.25f, .46f, Cream);
            foreach (int side in new[] { -1, 1 })
                Block(front, "Window", side * 2.2f, 1.85f, 1.6f, 1.72f, Cream, 1);
            Door(world, street, Place.Street, place, x, At(room, "Arrival", -4.5f, .82f).transform, "Enter " + names[i]);
            Door(world, room, place, Place.Street, -6, At(street, names[i] + " return", x + 1.5f, .82f).transform, "Return to street");
            room.gameObject.SetActive(place == Place.Repair);
        }
        config.ApplyModifiedPropertiesWithoutUndo();
        Block(street, "Post", -1, 1.5f, .38f, 3, Ink);
        Clock(street, -1, 4.3f, 1, 8, 35);
        for (int i = 0; i < 3; i++)
        {
            float x = 13 + .8f * i, height = 1.65f + i % 2 * .6f;
            Block(street, "Stem", x, height / 2, .1f, height, "426647");
            for (int petal = 0; petal < 4; petal++)
                Block(street, "Petals", x, height, .78f, .26f, "F5AE24", 2).transform.Rotate(0, 0, petal * 45);
            Block(street, "Seeds", x, height, .34f, .34f, Wood, 3);
        }
        street.gameObject.SetActive(false);
        if (!EditorSceneManager.SaveScene(scene, Path)) throw new System.InvalidOperationException(Path);
        ChapterArtReconciliation.Apply(scene);
        if (!EditorSceneManager.SaveScene(scene, Path)) throw new System.InvalidOperationException(Path);
        EditorSceneManager.CloseScene(scene, true);
    }
}
