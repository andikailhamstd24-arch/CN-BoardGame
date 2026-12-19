using System;
using System.IO;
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
using static CranialStageOneBuilder;

/// <summary>One-time, non-destructive integration of the user's MainMenu objects.</summary>
public static class CranialMainMenuInstaller
{
    public const string MainScene = "Assets/Scenes/MainMenu.unity";
    static readonly Color Ink = new Color32(38, 75, 132, 255);

    [MenuItem("Cranial Lens/Tahap 1/Use Existing MainMenu")]
    public static void Install()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var main = EditorSceneManager.OpenScene(MainScene, OpenSceneMode.Single);
        var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        var existing = canvas.GetComponent<CranialNavigation>();
        if (existing != null && existing.usesExistingMainMenu)
        {
            if (existing.uiRevision < CranialProjectUpdater.LatestUiRevision)
            {
                Directory.CreateDirectory("Docs/Backups");
                string revisionBackup = "Docs/Backups/MainMenu-before-revision-" + existing.uiRevision + ".unity.txt";
                if (!File.Exists(revisionBackup)) File.Copy(MainScene, revisionBackup);
                if (existing.uiRevision < 2) Polish(existing);
                if (existing.uiRevision < 3) CranialLearningLayoutUpgrade.Apply(existing);
                if (existing.uiRevision < 4) CranialLearningLayoutUpgrade.RepairSurfaces(existing);
                if (existing.uiRevision < 5) CranialBattleFlowUpgrade.Apply(existing);
                CranialBattleFlowUpgrade.Polish(existing);
                EditorSceneManager.MarkSceneDirty(main); EditorSceneManager.SaveScene(main);
            }
            Register(); Validate(); Debug.Log("CRANIAL_MAINMENU_ALREADY_INTEGRATED"); return;
        }

        // Backup outside Assets: no duplicate imported scene GUIDs. Never overwrite a previous backup.
        Directory.CreateDirectory("Docs/Backups");
        const string backup = "Docs/Backups/MainMenu-before-integration.unity.txt";
        if (!File.Exists(backup)) File.Copy(MainScene, backup);

        var home = Required(canvas.transform, "MainPanel");
        var title = Required(canvas.transform, "JudulCranial");
        var brain = Required(canvas.transform, "ImageOtak");
        var music = Required(canvas.transform, "BtnMusic");
        var leaderboard = Required(canvas.transform, "BtnLeaderboard");
        var guide = Required(canvas.transform, "PanelGuideBook");
        var settings = Required(canvas.transform, "SettingPanel");
        var exit = Required(canvas.transform, "ExitPanel");
        var play = Required(home, "Mulai");
        var learn = Required(home, "Setting");
        var about = Required(home, "Exit");

        // Clone only the previously built navigation as a template; preserve the user's objects in-place.
        var templateScene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var source = templateScene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<CranialNavigation>(true)).Single();
        var temporary = UnityEngine.Object.Instantiate(source.gameObject);
        SceneManager.MoveGameObjectToScene(temporary, main);
        temporary.SetActive(false);
        var sourceNav = temporary.GetComponent<CranialNavigation>();
        var nav = canvas.gameObject.AddComponent<CranialNavigation>();
        EditorUtility.CopySerialized(sourceNav, nav);
        foreach (var button in temporary.GetComponentsInChildren<Button>(true))
        {
            string method = button.onClick.GetPersistentMethodName(0);
            button.onClick = new Button.ButtonClickedEvent();
            UnityEventTools.AddPersistentListener(button.onClick, (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), nav, method));
        }
        EditorSceneManager.CloseScene(templateScene, true);
        SceneManager.SetActiveScene(main);

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvas.transform.localScale = Vector3.one;
        var background = Rect("Background", canvas.transform, 0, 0, 1920, 1080);
        Stretch(background);
        var bg = background.gameObject.AddComponent<Image>();
        bg.sprite = home.GetComponent<Image>().sprite; bg.raycastTarget = false;
        background.SetAsFirstSibling();
        home.GetComponent<Image>().enabled = false;
        var safe = Rect("Safe Area", canvas.transform, 0, 0, 1920, 1080);
        Stretch(safe); safe.gameObject.AddComponent<SafeAreaFitter>();
        var design = Rect("Design 1920x1080", safe, 0, 0, 1920, 1080);
        design.anchorMin = design.anchorMax = design.pivot = new Vector2(.5f, .5f);
        design.anchoredPosition = Vector2.zero; design.gameObject.AddComponent<CranialDesignFit>();
        for (int i = 2; i < nav.pages.Length; i++) nav.pages[i].transform.SetParent(design, false);
        Place(home, design, "Home", 0, 0, 1920, 1080);
        Place(title, home, "Title", 400, 175, 1120, 120);
        var titleText = title.GetComponent<TMP_Text>(); titleText.text = "CRANIAL LENS"; titleText.fontSize = 96;
        titleText.enableAutoSizing = false; titleText.alignment = TextAlignmentOptions.Center; titleText.raycastTarget = false;
        Place(brain, home, "Brain", 790, 303, 315, 297); brain.GetComponent<RawImage>().raycastTarget = false;
        Wire(play, home, "Play", "PLAY", 610, 628, 707, 108, nav.ShowGuidebook);
        Wire(learn, home, "Learn", "LEARN", 610, 754, 707, 108, nav.ShowLearn);
        Wire(about, home, "About", "ABOUT", 612, 899, 707, 108, nav.ShowAbout);
        Wire(music, home, "Music", null, 1750, 953, 82, 90, nav.ToggleMusic);
        Wire(leaderboard, home, "Leaderboard", null, 59, 956, 82, 90, nav.ShowLeaderboard);
        Button(home, "Settings", "SETTINGS", 1570, 35, 300, 80, nav.OpenSettings);
        Button(home, "Exit", "EXIT", 50, 35, 210, 80, nav.AskExit);
        nav.pages[0] = home.gameObject;

        // Reuse the actual guidebook frame/title/arrows instead of covering them with a second panel.
        Place(guide, design, "Guidebook", 0, 0, 1920, 1080);
        guide.GetComponent<Image>().enabled = false;
        var book = Required(guide, "GuideBook"); Place(book, guide, "Frame", 0, 0, 1920, 1080);
        Place(Required(book, "GuideBook_Permainan"), book, "Panel Frame", 192, 130, 1536, 849);
        Place(Required(guide, "Image_GuideBook"), guide, "Title Ribbon", 606, 116, 707, 108);
        Wire(Required(guide, "BtnGeserKanan (1)"), guide, "Previous", null, 285, 460, 82, 162, nav.GuidePrevious);
        Wire(Required(guide, "BtnGeserKanan"), guide, "NextRule", null, 1570, 460, 82, 162, nav.GuideNext);
        foreach (string name in new[] { "Rules", "Page", "Back", "Continue" })
            Required(nav.pages[1].transform, name).SetParent(guide, false);
        nav.pages[1] = guide.gameObject;

        var overlays = Rect("Overlays", design, 0, 0, 1920, 1080);
        ConfigureSettings(settings, overlays, nav);
        ConfigureExit(exit, overlays, nav);
        nav.usesExistingMainMenu = true;
        nav.musicSource = canvas.gameObject.AddComponent<AudioSource>(); nav.musicSource.playOnAwake = false; nav.musicSource.loop = true;
        nav.sfxSource = canvas.gameObject.AddComponent<AudioSource>(); nav.sfxSource.playOnAwake = false;
        // Input decoration is independent of actual TMP text and placeholder.
        foreach (var input in new[] { nav.player1Input, nav.player2Input })
            input.GetComponent<RawImage>().texture = Texture("Assets/Images/Images Button/input nama player.png");
        UnityEngine.Object.DestroyImmediate(temporary); // Only the throwaway cloned template, never user-authored objects.
        var manager = UnityEngine.Object.FindFirstObjectByType<MainMenuController>();
        if (manager != null)
        {
            var serialized = new SerializedObject(manager);
            serialized.FindProperty("navigation").objectReferenceValue = nav;
            serialized.FindProperty("settingPanel").objectReferenceValue = settings.gameObject;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        var es = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        var legacyInput = es.GetComponent<StandaloneInputModule>(); if (legacyInput != null) legacyInput.enabled = false;
        if (es.GetComponent<InputSystemUIInputModule>() == null) es.gameObject.AddComponent<InputSystemUIInputModule>();
        foreach (var graphic in guide.GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = graphic.GetComponent<Button>() != null;
        Polish(nav); CranialLearningLayoutUpgrade.Apply(nav); CranialLearningLayoutUpgrade.RepairSurfaces(nav); CranialBattleFlowUpgrade.Apply(nav); CranialBattleFlowUpgrade.Polish(nav); nav.ShowHome();
        EditorSceneManager.MarkSceneDirty(main); EditorSceneManager.SaveScene(main);
        Register(); AssetDatabase.SaveAssets(); Validate();
        Debug.Log("CRANIAL_MAINMENU_INTEGRATED_OK");
    }

    static void Polish(CranialNavigation nav)
    {
        var overlayRoot = nav.settingsPanel.transform.parent;
        if (nav.modalBackdrop == null)
        {
            var backdrop = Rect("Modal Backdrop", overlayRoot, 0, 0, 1920, 1080);
            backdrop.SetAsFirstSibling();
            var image = backdrop.gameObject.AddComponent<Image>(); image.color = new Color(0, 0, 0, .45f);
            var button = backdrop.gameObject.AddComponent<Button>(); button.targetGraphic = image; button.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(button.onClick, nav.CloseModals);
            nav.modalBackdrop = backdrop.gameObject; nav.modalBackdrop.SetActive(false);
        }
        var heading = nav.settingsPanel.transform.Find("Title").GetComponent<TMP_Text>();
        heading.color = Ink; heading.fontStyle = FontStyles.Bold; heading.enableAutoSizing = false;
        var title = nav.pages[0].transform.Find("Title").GetComponent<TMP_Text>(); title.fontStyle = FontStyles.Bold;
        foreach (var text in nav.GetComponentsInChildren<TMP_Text>(true))
            if (text.transform.parent.GetComponent<Button>() != null) text.fontStyle = FontStyles.Bold;
        var close = nav.settingsPanel.transform.Find("Close");
        if (close.Find("Icon") == null)
        {
            close.GetComponent<Image>().color = Color.clear;
            var text = close.GetComponentInChildren<TMP_Text>(true); if (text != null) text.enabled = false;
            Picture(close, "Icon", "Assets/Images/Images Button/Tombol tutup.png", 0, 0, 90, 90);
        }
        nav.uiRevision = 2;
    }

    static void ConfigureSettings(Transform settings, Transform parent, CranialNavigation nav)
    {
        Place(settings, parent, "Settings", 300, 190, 1320, 700);
        var bg = settings.GetComponent<Image>(); bg.sprite = null; bg.color = new Color32(246, 233, 213, 255); bg.raycastTarget = true;
        var heading = Required(settings, "SettingTitle"); Place(heading, settings, "Title", 320, 30, 680, 90);
        heading.GetComponent<TMP_Text>().text = "SETTINGS";
        heading.GetComponent<TMP_Text>().fontSize = 64;
        Place(Required(settings, "MusicSlide"), settings, "MusicVolume", 440, 260, 720, 50);
        Place(Required(settings, "SFXSlide"), settings, "SfxVolume", 440, 410, 720, 50);
        nav.musicSlider = Required(settings, "MusicVolume").GetComponent<Slider>();
        nav.sfxSlider = Required(settings, "SfxVolume").GetComponent<Slider>();
        foreach (var slider in new[] { nav.musicSlider, nav.sfxSlider }) { slider.minValue = 0; slider.maxValue = 1; slider.wholeNumbers = false; slider.value = 1; slider.onValueChanged = new Slider.SliderEvent(); }
        UnityEventTools.AddPersistentListener(nav.musicSlider.onValueChanged, nav.SetMusicVolume);
        UnityEventTools.AddPersistentListener(nav.sfxSlider.onValueChanged, nav.SetSfxVolume);
        Label(settings, "MusicLabel", "MUSIK", 90, 230, 280, 90, 40, Ink);
        Label(settings, "SfxLabel", "SFX", 90, 380, 280, 90, 40, Ink);
        nav.audioStatus = Label(settings, "AudioStatus", "Klip musik/SFX belum tersedia", 130, 535, 1060, 90, 28, Ink);
        Wire(Required(settings, "Close"), settings, "Close", "X", 1190, 30, 90, 90, nav.CloseSettings);
        nav.settingsPanel = settings.gameObject; settings.gameObject.SetActive(false);
    }
    static void ConfigureExit(Transform exit, Transform parent, CranialNavigation nav)
    {
        Place(exit, parent, "Exit Confirmation", 440, 290, 1040, 500);
        foreach (var layout in exit.GetComponents<LayoutGroup>()) layout.enabled = false;
        foreach (var fitter in exit.GetComponents<ContentSizeFitter>()) fitter.enabled = false;
        var bg = exit.GetComponent<Image>(); bg.sprite = null; bg.color = new Color32(246, 233, 213, 255); bg.raycastTarget = true;
        Label(exit, "Title", "Keluar dari Cranial Lens?", 80, 60, 880, 140, 52, Ink);
        Wire(Required(exit, "Eexit Yes"), exit, "Confirm", "YA, KELUAR", 80, 280, 410, 100, nav.ExitApplication);
        Wire(Required(exit, "Exit No"), exit, "Cancel", "BATAL", 550, 280, 410, 100, nav.CancelExit);
        nav.exitPanel = exit.gameObject; exit.gameObject.SetActive(false);
    }
    static Transform Required(Transform parent, string name) => parent.Find(name) ?? throw new Exception("Missing existing UI: " + parent.name + "/" + name);
    static void Place(Transform t, Transform parent, string name, float x, float y, float w, float h)
    {
        t.SetParent(parent, false); t.name = name;
        var r = (RectTransform)t; r.localScale = Vector3.one; r.localRotation = Quaternion.identity;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h);
    }
    static void Wire(Transform t, Transform parent, string name, string label, float x, float y, float w, float h, UnityAction action)
    {
        Place(t, parent, name, x, y, w, h);
        var button = t.GetComponent<Button>(); button.onClick = new Button.ButtonClickedEvent();
        UnityEventTools.AddPersistentListener(button.onClick, action);
        if (button.targetGraphic != null) button.targetGraphic.raycastTarget = true;
        if (label == null) return;
        var text = t.GetComponentInChildren<TMP_Text>(true) ?? Label(t, "Label", label, 12, 4, w - 24, h - 15, 40, Ink);
        text.name = "Label"; text.text = label; text.fontSize = h > 100 ? 56 : 36; text.enableAutoSizing = false;
        text.color = Ink; text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false;
        Place(text.transform, t, "Label", 12, 4, w - 24, h - 15);
    }
    static void Register()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        foreach (var scene in scenes.Where(s => s.path == ScenePath)) scene.enabled = false;
        foreach (var path in new[] { "Assets/Scenes/Splash.unity", MainScene })
        {
            var entry = scenes.FirstOrDefault(s => s.path == path);
            if (entry == null) scenes.Add(new EditorBuildSettingsScene(path, true)); else entry.enabled = true;
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
