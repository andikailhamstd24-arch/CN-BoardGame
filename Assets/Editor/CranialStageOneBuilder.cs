using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class CranialStageOneBuilder
{
    public const string ScenePath = "Assets/Scenes/CranialLensNavigation.unity";
    const string ButtonTexture = "Assets/asset/button yeloow.png";
    static readonly Color Ink = new Color32(38, 75, 132, 255);
    static TMP_FontAsset Font => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

    [MenuItem("Cranial Lens/Tahap 1/Build or Open Navigation")]
    public static void Build()
    {
        CranialMainMenuInstaller.Install();
    }

    // Kept as a source template only. MainMenu is now the shipped entry point.
    public static void BuildReference()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        // Existing generated scene is never rebuilt or erased: subsequent UI edits are preserved.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            EditorSceneManager.OpenScene(ScenePath);
            RegisterScenes(); Validate(); return;
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camera.tag = "MainCamera";
        camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.GetComponent<Camera>().backgroundColor = Ink;
        var canvasGo = new GameObject("Stage1 Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var sky = new Texture2D(1, 256) { name = "Cranial Sky" };
        for (int y = 0; y < 256; y++) sky.SetPixel(0, y, Color.Lerp(new Color32(224, 242, 254, 255), new Color32(56, 189, 248, 255), y / 255f));
        sky.Apply();
        const string skyPath = "Assets/Art/UI/Figma/CranialSky.asset";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(skyPath) == null) AssetDatabase.CreateAsset(sky, skyPath);
        else { UnityEngine.Object.DestroyImmediate(sky); sky = AssetDatabase.LoadAssetAtPath<Texture2D>(skyPath); }
        var bg = new GameObject("Sky (UGUI gradient)", typeof(RectTransform), typeof(RawImage));
        bg.transform.SetParent(canvasGo.transform, false); Stretch((RectTransform)bg.transform);
        bg.GetComponent<RawImage>().texture = sky; bg.GetComponent<RawImage>().raycastTarget = false;
        var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
        safe.transform.SetParent(canvasGo.transform, false); Stretch((RectTransform)safe.transform);
        var content = Rect("Design 1920x1080", safe.transform, 0, 0, 1920, 1080);
        content.anchorMin = content.anchorMax = content.pivot = new Vector2(.5f, .5f); content.anchoredPosition = Vector2.zero;
        content.gameObject.AddComponent<CranialDesignFit>();
        var nav = canvasGo.AddComponent<CranialNavigation>();
        nav.pages = new GameObject[Enum.GetValues(typeof(CranialNavigation.Page)).Length];
        foreach (CranialNavigation.Page page in Enum.GetValues(typeof(CranialNavigation.Page)))
            nav.pages[(int)page] = Rect(page.ToString(), content, 0, 0, 1920, 1080).gameObject;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        // Every action is a serialized persistent UnityEvent, inspectable in the Inspector.
        var p = nav.pages[0].transform;
        Label(p, "Title", "CRANIAL LENS", 400, 175, 1120, 120, 96, Color.white);
        Picture(p, "Brain", "Assets/Images/Left Cerebral Hemisphere 4.png", 790, 303, 315, 297);
        Button(p, "Play", "PLAY", 610, 628, 707, 108, nav.ShowGuidebook);
        Button(p, "Learn", "LEARN", 610, 754, 707, 108, nav.ShowLearn);
        Button(p, "About", "ABOUT", 612, 899, 707, 108, nav.ShowAbout);
        Button(p, "Leaderboard", "", 59, 956, 100, 100, nav.ShowLeaderboard, "Assets/Images/Images Button/Button leaderboard.png");
        Button(p, "Music", "MUSIK ON", 1650, 953, 220, 90, nav.ToggleMusic);
        Label(p, "AudioPending", "Audio belum tersedia", 1570, 1035, 340, 32, 22, Ink);

        p = nav.pages[1].transform; Frame(p, "GuideBook Permainan");
        nav.guideText = Label(p, "Rules", "", 420, 290, 1080, 490, 38, Ink);
        nav.guideCounter = Label(p, "Page", "", 810, 800, 300, 60, 32, Ink);
        Button(p, "Previous", "<", 285, 460, 82, 162, nav.GuidePrevious);
        Button(p, "NextRule", ">", 1570, 460, 82, 162, nav.GuideNext);
        Button(p, "Back", "HOME", 60, 940, 230, 96, nav.ShowHome);
        Button(p, "Continue", "NEXT", 1652, 931, 200, 96, nav.ShowNames);

        p = nav.pages[2].transform; Frame(p, "Isi Nama Kamu");
        Label(p, "Player1Label", "PLAYER 1", 370, 300, 500, 70, 44, Ink);
        Label(p, "Player2Label", "PLAYER 2", 1050, 300, 500, 70, 44, Ink);
        nav.player1Input = Input(p, "Player1Input", 360, 420);
        nav.player2Input = Input(p, "Player2Input", 1050, 420);
        Label(p, "VS", "VS", 860, 425, 200, 110, 72, Ink);
        nav.validation = Label(p, "Validation", "", 380, 680, 1160, 110, 36, new Color32(150, 30, 30, 255));
        Button(p, "Back", "HOME", 60, 940, 230, 96, nav.ShowHome);
        Button(p, "Next", "NEXT", 1652, 931, 200, 96, nav.ConfirmNames);

        p = nav.pages[3].transform; Frame(p, "Pilih Jumlah Kartu");
        Button(p, "SixCards", "", 360, 390, 550, 100, nav.SelectSix, "Assets/Images/Images Button/6 card.png");
        Button(p, "TwelveCards", "", 1010, 390, 550, 100, nav.SelectTwelve, "Assets/Images/Images Button/12 card.png");
        nav.selectionText = Label(p, "Selection", "", 400, 600, 1120, 130, 40, Ink);
        Button(p, "Back", "BACK", 60, 940, 230, 96, nav.ShowNames);
        nav.startButton = Button(p, "Start", "NEXT", 1652, 931, 200, 96, nav.BeginPreview); nav.startButton.interactable = false;

        p = nav.pages[4].transform; Frame(p, "LEARN - 12 Saraf Kranial");
        var img = Rect("Brain", p, 760, 260, 400, 250).gameObject.AddComponent<Image>(); img.raycastTarget = false; img.preserveAspect = true;
        nav.learnImage = img;
        nav.brainTextures = new[] {
            Texture("Assets/Images/Left Cerebral Hemisphere 4.png"), Texture("Assets/Art/UI/Figma/brain-right.png"),
            Texture("Assets/Art/UI/Figma/brain-top.png"), Texture("Assets/Art/UI/Figma/brain-under.png")
        };
        nav.learnText = Label(p, "Material", "", 430, 540, 1060, 300, 36, Ink);
        Button(p, "Previous", "<", 285, 460, 82, 162, nav.LearnPrevious);
        Button(p, "Next", ">", 1570, 460, 82, 162, nav.LearnNext);
        Button(p, "Back", "HOME", 60, 940, 230, 96, nav.ShowHome);

        p = nav.pages[5].transform; Frame(p, "ABOUT");
        Label(p, "About", "CRANIAL LENS\n\nPermainan edukasi fungsi 12 saraf kranial untuk dua pemain pada satu HP.\n\nProfil pengembang dan kredit aset menunggu konten resmi.\n\nVersi ini: pratinjau navigasi Tahap 1.", 420, 290, 1080, 500, 40, Ink);
        Button(p, "Back", "HOME", 60, 940, 230, 96, nav.ShowHome);

        p = nav.pages[6].transform;
        Label(p, "Title", "GAMEPLAY - PRATINJAU", 480, 65, 960, 100, 58, Color.white);
        nav.gameplayText = Label(p, "Session", "", 400, 200, 1120, 560, 40, Ink);
        Button(p, "Player1Minus", "P1 -", 200, 760, 240, 96, nav.Player1Minus);
        Button(p, "Player1Plus", "P1 +", 460, 760, 240, 96, nav.Player1Plus);
        Button(p, "Player2Minus", "P2 -", 1220, 760, 240, 96, nav.Player2Minus);
        Button(p, "Player2Plus", "P2 +", 1480, 760, 240, 96, nav.Player2Plus);
        Button(p, "Home", "HOME", 60, 940, 230, 96, nav.ShowHome);
        Button(p, "Result", "PRATINJAU HASIL", 1250, 940, 600, 96, nav.PreviewResult);

        p = nav.pages[7].transform; Frame(p, "RESULT");
        nav.resultText = Label(p, "Result", "", 420, 290, 1080, 500, 40, Ink);
        Button(p, "Replay", "MAIN ULANG", 420, 800, 480, 96, nav.Replay);
        Button(p, "Home", "HOME", 1020, 800, 480, 96, nav.ShowHome);
        p = nav.pages[8].transform; Frame(p, "LEADERBOARD");
        Label(p, "Empty", "Belum ada hasil pertandingan.\n\nPenyimpanan skor lokal akan dihubungkan pada tahap hasil pertandingan.\nPratinjau navigasi tidak dicatat sebagai skor.", 420, 300, 1080, 450, 40, Ink);
        Button(p, "Back", "HOME", 60, 940, 230, 96, nav.ShowHome);
        nav.ShowHome();
        EditorSceneManager.SaveScene(scene, ScenePath);
        RegisterScenes(); AssetDatabase.SaveAssets(); Validate();
        Debug.Log("CRANIAL_STAGE1_BUILD_OK");
    }

    static void RegisterScenes()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        foreach (var path in new[] { "Assets/Scenes/Splash.unity", ScenePath })
        {
            int index = scenes.FindIndex(s => s.path == path);
            if (index < 0) scenes.Add(new EditorBuildSettingsScene(path, true));
            else scenes[index].enabled = true;
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }
    internal static Texture2D Texture(string path)
    {
        var result = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (result == null) throw new InvalidOperationException("Required asset missing: " + path);
        return result;
    }
    internal static RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h); return r;
    }
    internal static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    internal static RawImage Picture(Transform parent, string name, string path, float x, float y, float w, float h)
    {
        var image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<RawImage>(); image.texture = Texture(path); image.raycastTarget = false; return image;
    }
    internal static TMP_Text Label(Transform parent, string name, string text, float x, float y, float w, float h, float size, Color color)
    {
        var label = Rect(name, parent, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = Font; label.text = text; label.fontSize = size; label.color = color; label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false; label.richText = false; return label;
    }
    internal static Button Button(Transform parent, string name, string text, float x, float y, float w, float h, UnityAction action, string texture = ButtonTexture)
    {
        var image = Picture(parent, name, texture, x, y, w, h); image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
        if (!string.IsNullOrEmpty(text)) Label(image.transform, "Label", text, 12, 4, w - 24, h - 15, h > 120 ? 54 : 40, Ink);
        UnityEventTools.AddPersistentListener(button.onClick, action); return button;
    }
    static void Frame(Transform parent, string title)
    {
        Picture(parent, "Panel Frame", "Assets/Images/Group 31.png", 192, 130, 1536, 849);
        Picture(parent, "Title Ribbon", ButtonTexture, 606, 116, 707, 108);
        Label(parent, "Title", title, 620, 118, 680, 95, 44, Ink);
    }
    static TMP_InputField Input(Transform parent, string name, float x, float y)
    {
        var bg = Picture(parent, name, ButtonTexture, x, y, 510, 120); bg.raycastTarget = true;
        var input = bg.gameObject.AddComponent<TMP_InputField>(); input.targetGraphic = bg;
        var viewport = Rect("Viewport", bg.transform, 24, 12, 462, 96); viewport.gameObject.AddComponent<RectMask2D>();
        var text = Label(viewport, "Text", "", 0, 0, 462, 96, 38, Ink);
        var placeholder = Label(viewport, "Placeholder", "Nama pemain", 0, 0, 462, 96, 38, new Color32(85, 101, 130, 255));
        input.textViewport = viewport; input.textComponent = text; input.placeholder = placeholder;
        input.characterLimit = 24; input.lineType = TMP_InputField.LineType.SingleLine; input.richText = false;
        return input;
    }

    [MenuItem("Cranial Lens/Tahap 1/Validate Open Navigation")]
    public static void Validate()
    {
        var nav = UnityEngine.Object.FindFirstObjectByType<CranialNavigation>();
        if (nav == null || nav.pages.Length < 9 || nav.pages.Any(p => p == null)) throw new Exception("Navigation pages incomplete");
        if (nav.uiRevision >= 5 && (nav.pages.Length != 10 || nav.player1Summary == null || nav.player2Summary == null || nav.cardPlayPanel == null)) throw new Exception("Player/card phase references incomplete");
        if (nav.player1Input == null || nav.player2Input == null || nav.startButton == null || nav.brainTextures.Any(t => t == null)) throw new Exception("References incomplete");
        if (nav.uiRevision >= 3)
        {
            if (nav.learnGallery == null || nav.learnGallery.catalogJson == null || nav.learnGallery.cards.Length != 4 || !nav.sequentialNames || nav.nameStepLabel == null)
                throw new Exception("Learn/name references incomplete");
            var data = JsonUtility.FromJson<CranialLearningCatalog>(nav.learnGallery.catalogJson.text);
            if (data.entries.Length != 12 || data.entries.Select(e => e.nerveNumber).Distinct().Count() != 12)
                throw new Exception("Learning catalog must contain 12 unique cranial nerves");
        }
        foreach (var button in nav.GetComponentsInChildren<Button>(true))
            if (button.onClick.GetPersistentEventCount() != 1 || button.onClick.GetPersistentTarget(0) == null)
                throw new Exception("Button not wired: " + button.name);
        Debug.Log("CRANIAL_STAGE1_REFERENCES_OK");
    }
}
