using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.IO;

public static class AssignmentSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";

    [MenuItem("Course Assignment/Create Demo Scenes")]
    public static void CreateScenes()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        CreateMainMenu();
        CreateGameScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SceneFolder + "/MainMenu.unity", true),
            new EditorBuildSettingsScene(SceneFolder + "/GameScene.unity", true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Готово", "Сцены созданы. Запусти MainMenu из Assets/Scenes.", "OK");
    }

    private static void CreateMainMenu()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera.main.backgroundColor = new Color(0.08f, 0.10f, 0.16f);
        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "КОРУТИНЫ", 42, new Vector2(0, 130), new Vector2(600, 80));
        CreateText(canvas.transform, "Переходы между сценами и система перезарядки", 18, new Vector2(0, 65), new Vector2(700, 50));

        SceneTransition transition = canvas.gameObject.AddComponent<SceneTransition>();
        Button startButton = CreateButton(canvas.transform, "Начать игру", new Vector2(0, -30), null);
        MenuButtonAction startAction = startButton.gameObject.AddComponent<MenuButtonAction>();
        startAction.transition = transition;
        Image fade = CreateFadeImage(canvas.transform);
        transition.fadeImage = fade;
        EditorSceneManager.SaveScene(scene, SceneFolder + "/MainMenu.unity");
    }

    private static void CreateGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera camera = Camera.main;
        camera.transform.position = new Vector3(0, 2.5f, -7);
        camera.transform.LookAt(Vector3.zero);
        camera.backgroundColor = new Color(0.12f, 0.14f, 0.18f);

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Объект для способностей";
        cube.transform.position = Vector3.zero;
        cube.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "СИСТЕМА СПОСОБНОСТЕЙ", 30, new Vector2(0, 280), new Vector2(700, 60));
        CreateText(canvas.transform, "Нажми кнопку. У каждой способности своя перезарядка.", 17, new Vector2(0, 235), new Vector2(800, 40));

        AbilityCooldown manager = canvas.gameObject.AddComponent<AbilityCooldown>();
        manager.targetRenderer = cube.GetComponent<Renderer>();
        manager.abilities = new AbilityCooldown.Ability[3];

        Color[] colors = { new Color(0.2f, 0.7f, 1f), new Color(1f, 0.35f, 0.3f), new Color(0.35f, 1f, 0.45f) };
        string[] names = { "Лёд", "Огонь", "Яд" };
        float[] cooldowns = { 3f, 5f, 7f };
        for (int i = 0; i < 3; i++)
        {
            Button button = CreateButton(canvas.transform, names[i] + "", new Vector2(-220 + i * 220, -260), null);
            Text buttonText = button.GetComponentInChildren<Text>();
            manager.abilities[i] = new AbilityCooldown.Ability
            {
                abilityName = names[i], cooldown = cooldowns[i], button = button,
                buttonText = buttonText, effectColor = colors[i]
            };
        }

        SceneTransition transition = canvas.gameObject.AddComponent<SceneTransition>();
        Button menuButton = CreateButton(canvas.transform, "В меню", new Vector2(0, -175), null);
        MenuButtonAction menuAction = menuButton.gameObject.AddComponent<MenuButtonAction>();
        menuAction.transition = transition;
        menuAction.returnToMenu = true;
        Image fade = CreateFadeImage(canvas.transform);
        transition.fadeImage = fade;
        EditorSceneManager.SaveScene(scene, SceneFolder + "/GameScene.unity");
    }

    private static Canvas CreateCanvas()
    {
        GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        return canvas;
    }

    private static Text CreateText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
    {
        GameObject go = new GameObject("Text - " + value, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return text;
    }

    private static Button CreateButton(Transform parent, string value, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject("Button - " + value, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(230, 58);
        Image image = go.GetComponent<Image>();
        image.color = new Color(0.38f, 0.16f, 0.72f);
        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        if (action != null) button.onClick.AddListener(action);
        Text label = CreateText(go.transform, value, 20, Vector2.zero, new Vector2(220, 52));
        label.raycastTarget = false;
        return button;
    }

    private static Image CreateFadeImage(Transform parent)
    {
        GameObject go = new GameObject("Fade Overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = go.GetComponent<Image>();
        image.color = new Color(0, 0, 0, 1);
        image.raycastTarget = false;
        go.transform.SetAsLastSibling();
        return image;
    }
}
