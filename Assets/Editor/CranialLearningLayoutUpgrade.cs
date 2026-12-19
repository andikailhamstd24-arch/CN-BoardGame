using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using static CranialStageOneBuilder;

/// <summary>Upgrade only Learn and Names; Home/Guidebook and existing object IDs are preserved.</summary>
public static class CranialLearningLayoutUpgrade
{
    static readonly Color Ink = new Color32(38, 75, 132, 255);
    static readonly Color Navy = new Color32(22, 43, 77, 255);
    static readonly Color Cream = new Color32(246, 233, 213, 255);
    const string GreenButton = "Assets/asset/button.png";

    [MenuItem("Cranial Lens/Tahap 1/Update Learn and Name Panels")]
    public static void Install() { CranialMainMenuInstaller.Install(); }

    public static void Apply(CranialNavigation nav)
    {
        BuildGallery(nav); BuildNames(nav); nav.uiRevision = 3;
        nav.ShowHome(); Debug.Log("CRANIAL_LEARN_NAMES_LAYOUT_OK");
    }
    public static void RepairSurfaces(CranialNavigation nav)
    {
        foreach (var panel in nav.GetComponentsInChildren<CranialRoundedPanel>(true))
        {
            if (panel.GetComponent<CanvasRenderer>() == null) panel.gameObject.AddComponent<CanvasRenderer>();
            panel.SetAllDirty();
        }
        foreach (var view in nav.learnGallery.cards)
        {
            view.function.textWrappingMode = TextWrappingModes.Normal; view.function.overflowMode = TextOverflowModes.Truncate;
            view.title.textWrappingMode = TextWrappingModes.Normal; view.title.overflowMode = TextOverflowModes.Truncate;
        }
        nav.learnGallery.detailText.textWrappingMode = TextWrappingModes.Normal;
        nav.learnGallery.detailText.overflowMode = TextOverflowModes.Truncate;
        nav.uiRevision = 4;
    }
    static void BuildGallery(CranialNavigation nav)
    {
        var page = nav.pages[(int)CranialNavigation.Page.Learn].transform;
        ArchiveExcept(page, "Archive - Previous Learn", new[] { "Back", "Previous", "Next" });
        var gallery = page.gameObject.AddComponent<CranialLearnGallery>(); nav.learnGallery = gallery;
        gallery.catalogJson = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/CranialLearningCatalog.json");
        gallery.brainTextures = nav.brainTextures;
        gallery.cards = new CranialLearningCardView[4];
        for (int slot = 0; slot < 4; slot++)
        {
            var root = Surface("Card" + slot, page, 272 + slot * 349, 255, 325, 570, 10, Navy);
            var view = root.gameObject.AddComponent<CranialLearningCardView>(); gallery.cards[slot] = view;
            view.gallery = gallery; view.slot = slot;
            var button = root.gameObject.AddComponent<Button>(); button.targetGraphic = root.GetComponent<CranialRoundedPanel>();
            button.targetGraphic.raycastTarget = true;
            UnityEventTools.AddPersistentListener(button.onClick, view.Open);
            Surface("Category", root, 0, 18, 82, 26, 4, new Color32(217, 217, 217, 255));
            var category = Label(root, "Category Label", "Anatomi Otak", 3, 18, 76, 26, 9, Color.black); category.fontStyle = FontStyles.Bold;
            Surface("Number Badge", root, 191, 18, 30, 22, 11, new Color32(217, 217, 217, 255));
            view.number = Label(root, "Number", "", 191, 18, 30, 22, 13, Color.black);
            view.viewLabel = Label(root, "View", "", 224, 18, 98, 22, 9, Color.white);
            Surface("Title Badge", root, 55, 76, 215, 34, 9, new Color32(217, 217, 217, 255));
            view.title = Label(root, "Title", "", 60, 77, 205, 32, 13, Color.black); view.title.fontStyle = FontStyles.Bold;
            view.title.enableAutoSizing = true; view.title.fontSizeMin = 11; view.title.fontSizeMax = 14;
            Surface("Brain Surface", root, 34, 163, 254, 162, 10, new Color32(255, 199, 0, 255));
            var brain = Rect("Brain", root, 161, 244, 220, 145).gameObject.AddComponent<RawImage>();
            brain.rectTransform.pivot = new Vector2(.5f, .5f); brain.raycastTarget = false; view.brain = brain;
            view.function = Label(root, "Function", "", 40, 378, 245, 132, 14, Color.white);
            view.function.alignment = TextAlignmentOptions.TopLeft; view.function.richText = true;
            Label(root, "Read Hint", "Ketuk untuk membaca", 40, 529, 245, 24, 12, new Color32(187, 219, 238, 255));
        }
        StyleButton(page.Find("Back"), 10, 976, 145, 80, "BACK");
        StyleButton(page.Find("Previous"), 675, 976, 140, 80, "<");
        StyleButton(page.Find("Next"), 1105, 976, 140, 80, ">");
        gallery.previousButton = page.Find("Previous").GetComponent<Button>(); gallery.nextButton = page.Find("Next").GetComponent<Button>();
        gallery.pageLabel = Label(page, "Gallery Page", "", 820, 982, 280, 64, 28, Ink);

        var detail = Surface("Card Detail", page, 0, 0, 1920, 1080, 0, new Color(0, 0, 0, .45f));
        detail.GetComponent<CranialRoundedPanel>().raycastTarget = true;
        Surface("Border", detail, 240, 105, 1440, 870, 35, Ink);
        Surface("Paper", detail, 267, 145, 1386, 792, 40, Cream);
        gallery.detailTitle = Label(detail, "Title", "", 340, 185, 1240, 130, 48, Ink); gallery.detailTitle.fontStyle = FontStyles.Bold;
        var largeBrain = Rect("Brain", detail, 620, 530, 500, 330).gameObject.AddComponent<RawImage>();
        largeBrain.rectTransform.pivot = new Vector2(.5f, .5f); largeBrain.raycastTarget = false; gallery.detailImage = largeBrain;
        gallery.detailText = Label(detail, "Function", "", 950, 345, 590, 490, 32, Ink); gallery.detailText.alignment = TextAlignmentOptions.TopLeft;
        Button(detail, "Close", "", 1570, 145, 90, 90, gallery.CloseDetail, "Assets/Images/Images Button/Tombol tutup.png");
        gallery.detailRoot = detail.gameObject; detail.gameObject.SetActive(false);
        gallery.ShowFirstPage();
    }
    static void BuildNames(CranialNavigation nav)
    {
        var page = nav.pages[(int)CranialNavigation.Page.Names].transform;
        ArchiveExcept(page, "Archive - Previous Names", new[] { "Title", "Player1Input", "Player2Input", "Validation", "Back", "Next" });
        var border = Surface("Border", page, 122, 144, 1626, 790, 34, Ink); border.SetAsFirstSibling();
        var paper = Surface("Paper", page, 141, 201, 1584, 674, 56, Cream); paper.SetSiblingIndex(1);
        var title = page.Find("Title"); Position(title, 370, 234, 1120, 120);
        var heading = title.GetComponent<TMP_Text>(); heading.text = "Isi Nama Kamu"; heading.fontSize = 88; heading.fontStyle = FontStyles.Bold;
        nav.nameStepLabel = Label(page, "Player Step", "PLAYER 1 DARI 2", 490, 399, 884, 60, 28, Ink);
        foreach (var input in new[] { nav.player1Input, nav.player2Input })
        {
            Position(input.transform, 490, 477, 884, 124);
            Position(input.textViewport, 22, 12, 840, 100);
            Position(input.textComponent.transform, 0, 0, 840, 100);
            Position(input.placeholder.transform, 0, 0, 840, 100);
            input.textComponent.fontSize = 40; input.textComponent.richText = false;
            ((TMP_Text)input.placeholder).fontSize = 36;
            ((TMP_Text)input.placeholder).text = input == nav.player1Input ? "Nama Player 1" : "Nama Player 2";
        }
        Position(nav.validation.transform, 400, 658, 1120, 96); nav.validation.fontSize = 32;
        StyleButton(page.Find("Back"), 10, 976, 145, 80, "BACK");
        var back = page.Find("Back").GetComponent<Button>(); back.onClick = new Button.ButtonClickedEvent(); UnityEventTools.AddPersistentListener(back.onClick, nav.NamePrevious);
        StyleButton(page.Find("Next"), 1660, 926, 180, 100, "NEXT", false);
        Button(page, "Close", "", 99, 159, 90, 96, nav.ShowHome, "Assets/Images/Images Button/Tombol tutup.png");
        nav.sequentialNames = true; nav.ShowNames();
    }
    static void ArchiveExcept(Transform page, string name, string[] keep)
    {
        var children = page.Cast<Transform>().ToArray();
        var archive = Rect(name, page, 0, 0, 1920, 1080);
        foreach (var child in children) if (!keep.Contains(child.name)) child.SetParent(archive, false);
        archive.gameObject.SetActive(false);
    }
    static RectTransform Surface(string name, Transform parent, float x, float y, float w, float h, float radius, Color color)
    {
        var rect = Rect(name, parent, x, y, w, h); var panel = rect.gameObject.AddComponent<CranialRoundedPanel>();
        panel.radius = radius; panel.color = color; panel.raycastTarget = false; return rect;
    }
    static void Position(Transform transform, float x, float y, float w, float h)
    {
        var rect = (RectTransform)transform; rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.localScale = Vector3.one; rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(w, h);
    }
    static void StyleButton(Transform transform, float x, float y, float w, float h, string label, bool green = true)
    {
        Position(transform, x, y, w, h);
        if (green) transform.GetComponent<RawImage>().texture = Texture(GreenButton);
        var text = transform.GetComponentInChildren<TMP_Text>(true);
        Position(text.transform, 6, 2, w - 12, h - 12); text.text = label; text.fontSize = 28;
        text.fontStyle = FontStyles.Bold; text.color = green ? Color.white : Ink;
    }
}
