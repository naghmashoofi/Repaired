using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PrototypeSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Prototype.unity";
    private const string PlaceholderSpritePath = "Assets/Settings/PlaceholderSquare.asset";

    public static void BuildAndValidate()
    {
        Build();
        Validate();
    }

    [MenuItem("Repaired/Build HA02 Prototype Scene")]
    public static void Build()
    {
        Sprite square = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderSpritePath);
        if (square == null)
        {
            throw new InvalidOperationException($"Missing placeholder sprite at {PlaceholderSpritePath}.");
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        CreateGlobalLight();

        Canvas canvas = CreateCanvas();
        Text locationLabel = CreateText(canvas.transform, "Location Label", new Vector2(0f, -30f),
            new Vector2(700f, 60f), 28, TextAnchor.MiddleCenter);
        Text promptText = CreateText(canvas.transform, "Interaction Prompt", new Vector2(0f, 60f),
            new Vector2(700f, 60f), 24, TextAnchor.MiddleCenter);
        promptText.gameObject.SetActive(false);

        InteractionPromptUI promptUI = canvas.gameObject.AddComponent<InteractionPromptUI>();
        SetObjectReference(promptUI, "promptText", promptText);

        GameObject managerObject = new("Location Manager");
        LocationManager manager = managerObject.AddComponent<LocationManager>();

        Transform player = CreatePlayer(square, promptUI);

        GameObject repairShop = CreateLocationRoot("Repair Shop", square, new Color(0.55f, 0.34f, 0.24f));
        GameObject villageStreet = CreateLocationRoot("Village Street", square, new Color(0.34f, 0.50f, 0.48f));
        GameObject ivoWorkshop = CreateLocationRoot("Ivo Workshop", square, new Color(0.34f, 0.30f, 0.46f));

        Transform repairInitial = CreateSpawn(repairShop.transform, "Initial Spawn", -4f);
        Transform repairReturn = CreateSpawn(repairShop.transform, "From Street Spawn", 5.2f);
        Transform streetFromShop = CreateSpawn(villageStreet.transform, "From Repair Shop Spawn", -5.2f);
        Transform streetFromIvo = CreateSpawn(villageStreet.transform, "From Ivo Spawn", 5.2f);
        Transform ivoReturn = CreateSpawn(ivoWorkshop.transform, "From Street Spawn", -5.2f);

        CreateDoorway(repairShop.transform, "Door to Village Street", 7.2f, manager,
            LocationId.VillageStreet, streetFromShop, "Village Street");
        CreateDoorway(villageStreet.transform, "Door to Repair Shop", -7.2f, manager,
            LocationId.RepairShop, repairReturn, "Repair Shop");
        CreateDoorway(villageStreet.transform, "Door to Ivo Workshop", 7.2f, manager,
            LocationId.IvoWorkshop, ivoReturn, "Ivo's Workshop");
        CreateDoorway(ivoWorkshop.transform, "Door to Village Street", -7.2f, manager,
            LocationId.VillageStreet, streetFromIvo, "Village Street");

        repairShop.SetActive(true);
        villageStreet.SetActive(false);
        ivoWorkshop.SetActive(false);

        ConfigureLocationManager(manager, player, repairInitial, locationLabel, repairShop, villageStreet, ivoWorkshop);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log($"Built HA02 prototype scene at {ScenePath}.");
    }

    [MenuItem("Repaired/Validate HA02 Prototype Scene")]
    public static void Validate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        LocationManager manager = UnityEngine.Object.FindFirstObjectByType<LocationManager>(FindObjectsInactive.Include);
        PlayerInteraction playerInteraction = UnityEngine.Object.FindFirstObjectByType<PlayerInteraction>(FindObjectsInactive.Include);
        DoorwayTransition[] doorways = UnityEngine.Object.FindObjectsByType<DoorwayTransition>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        Require(manager != null, "LocationManager is missing.");
        Require(playerInteraction != null, "PlayerInteraction is missing.");
        Require(doorways.Length == 4, $"Expected 4 doorways, found {doorways.Length}.");
        Require(doorways.All(doorway => doorway.GetComponent<Collider2D>().isTrigger),
            "Every doorway collider must be a trigger.");

        string[] rootNames = { "Repair Shop", "Village Street", "Ivo Workshop" };
        GameObject[] sceneRoots = scene.GetRootGameObjects();
        GameObject[] roots = rootNames.Select(rootName =>
            sceneRoots.FirstOrDefault(root => root.name == rootName)).ToArray();
        Require(roots.All(root => root != null), "One or more location roots are missing.");
        Require(roots.Count(root => root.activeSelf) == 1 && roots[0].activeSelf,
            "Only the Repair Shop must be active in the saved scene.");

        foreach (DoorwayTransition doorway in doorways)
        {
            SerializedObject serializedDoorway = new(doorway);
            Transform spawn = serializedDoorway.FindProperty("destinationSpawn").objectReferenceValue as Transform;
            Require(spawn != null, $"{doorway.name} has no destination spawn.");
            Require(Mathf.Abs(spawn.position.x - doorway.transform.position.x) >= 1.5f,
                $"{doorway.name} destination spawn is too close to its trigger.");
        }

        Require(EditorBuildSettings.scenes.Any(entry => entry.path == ScenePath && entry.enabled),
            "Prototype scene is not enabled in Build Settings.");

        Debug.Log("HA02 prototype scene validation passed: 3 roots, 4 trigger doorways, safe spawns, player interaction, and build entry.");
    }

    private static void CreateCamera()
    {
        GameObject cameraObject = new("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = new Color(0.12f, 0.10f, 0.14f);
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
    }

    private static void CreateGlobalLight()
    {
        GameObject lightObject = new("Global Light 2D");
        Light2D light = lightObject.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 1f;
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new("Prototype UI", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition,
        Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = name == "Interaction Prompt" ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.text = string.Empty;
        return text;
    }

    private static Transform CreatePlayer(Sprite square, InteractionPromptUI promptUI)
    {
        GameObject player = new("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(-4f, -1.75f, 0f);
        player.transform.localScale = new Vector3(0.9f, 1.6f, 1f);

        SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = new Color(0.91f, 0.77f, 0.38f);
        renderer.sortingOrder = 10;

        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        player.AddComponent<BoxCollider2D>();
        player.AddComponent<HorizontalMovement>();
        PlayerInteraction interaction = player.AddComponent<PlayerInteraction>();
        SetObjectReference(interaction, "promptUI", promptUI);
        return player.transform;
    }

    private static GameObject CreateLocationRoot(string name, Sprite square, Color backgroundColor)
    {
        GameObject root = new(name);

        CreateBlock(root.transform, "Backdrop", square, Vector3.zero, new Vector3(18f, 9f, 1f),
            backgroundColor, false, -20);
        CreateBlock(root.transform, "Ground", square, new Vector3(0f, -3.25f, 0f),
            new Vector3(18f, 1f, 1f), new Color(0.25f, 0.20f, 0.18f), true, 0);
        CreateBlock(root.transform, "Left Wall", square, new Vector3(-8.75f, 0f, 0f),
            new Vector3(0.5f, 7f, 1f), new Color(0.18f, 0.16f, 0.18f), true, 0);
        CreateBlock(root.transform, "Right Wall", square, new Vector3(8.75f, 0f, 0f),
            new Vector3(0.5f, 7f, 1f), new Color(0.18f, 0.16f, 0.18f), true, 0);
        return root;
    }

    private static void CreateBlock(Transform parent, string name, Sprite square, Vector3 position,
        Vector3 scale, Color color, bool hasCollider, int sortingOrder)
    {
        GameObject block = new(name);
        block.transform.SetParent(parent);
        block.transform.position = position;
        block.transform.localScale = scale;
        SpriteRenderer renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        if (hasCollider)
        {
            block.AddComponent<BoxCollider2D>();
        }
    }

    private static Transform CreateSpawn(Transform parent, string name, float x)
    {
        GameObject spawn = new(name);
        spawn.transform.SetParent(parent);
        spawn.transform.position = new Vector3(x, -1.75f, 0f);
        return spawn.transform;
    }

    private static void CreateDoorway(Transform parent, string name, float x, LocationManager manager,
        LocationId destination, Transform destinationSpawn, string destinationName)
    {
        GameObject doorway = new(name);
        doorway.transform.SetParent(parent);
        doorway.transform.position = new Vector3(x, -1.5f, 0f);
        BoxCollider2D trigger = doorway.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1.5f, 3f);

        DoorwayTransition transition = doorway.AddComponent<DoorwayTransition>();
        SerializedObject serialized = new(transition);
        serialized.FindProperty("locationManager").objectReferenceValue = manager;
        serialized.FindProperty("destination").enumValueIndex = (int)destination;
        serialized.FindProperty("destinationSpawn").objectReferenceValue = destinationSpawn;
        serialized.FindProperty("destinationName").stringValue = destinationName;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureLocationManager(LocationManager manager, Transform player, Transform initialSpawn,
        Text locationLabel, GameObject repairShop, GameObject villageStreet, GameObject ivoWorkshop)
    {
        SerializedObject serialized = new(manager);
        serialized.FindProperty("initialLocation").enumValueIndex = (int)LocationId.RepairShop;
        serialized.FindProperty("initialSpawn").objectReferenceValue = initialSpawn;
        serialized.FindProperty("player").objectReferenceValue = player;
        serialized.FindProperty("locationLabel").objectReferenceValue = locationLabel;

        SerializedProperty locations = serialized.FindProperty("locations");
        locations.arraySize = 3;
        ConfigureLocation(locations.GetArrayElementAtIndex(0), LocationId.RepairShop, "Repair Shop", repairShop);
        ConfigureLocation(locations.GetArrayElementAtIndex(1), LocationId.VillageStreet, "Village Street", villageStreet);
        ConfigureLocation(locations.GetArrayElementAtIndex(2), LocationId.IvoWorkshop, "Ivo's Workshop", ivoWorkshop);
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureLocation(SerializedProperty property, LocationId id, string displayName, GameObject root)
    {
        property.FindPropertyRelative("id").enumValueIndex = (int)id;
        property.FindPropertyRelative("displayName").stringValue = displayName;
        property.FindPropertyRelative("root").objectReferenceValue = root;
    }

    private static void SetObjectReference(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
    {
        SerializedObject serialized = new(target);
        serialized.FindProperty(propertyName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddSceneToBuildSettings()
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        if (scenes.Any(scene => scene.path == ScenePath))
        {
            EditorBuildSettings.scenes = scenes.Select(scene =>
                scene.path == ScenePath ? new EditorBuildSettingsScene(ScenePath, true) : scene).ToArray();
            return;
        }

        EditorBuildSettings.scenes = scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
