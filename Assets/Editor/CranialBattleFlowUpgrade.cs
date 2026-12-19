using System;
using System.Linq;
using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using static CranialStageOneBuilder;

/// <summary>Player confirmation -> vertical card selection -> pre-question card play.</summary>
public static class CranialBattleFlowUpgrade
{
    static readonly Color Ink = new Color32(38, 75, 132, 255);
    const string Green = "Assets/asset/button.png";
    public static void Apply(CranialNavigation nav)
    {
        if (nav.pages.Length < 10) { var pages = nav.pages; Array.Resize(ref pages, 10); nav.pages = pages; }
        var design = nav.pages[0].transform.parent;
        var players = nav.pages[(int)CranialNavigation.Page.Player] != null
            ? (RectTransform)nav.pages[(int)CranialNavigation.Page.Player].transform
            : Rect("Player", design, 0, 0, 1920, 1080);
        nav.pages[(int)CranialNavigation.Page.Player] = players.gameObject;
        nav.player1Summary = Text(players, "Player1", "Player 1", 184, 500, 380, 156, 96, Ink);
        nav.player2Summary = Text(players, "Player2", "Player 2", 1411, 500, 380, 156, 96, Ink);
        foreach (var label in new[] { nav.player1Summary, nav.player2Summary })
        { label.enableAutoSizing = true; label.fontSizeMin = 30; label.fontSizeMax = 96; label.overflowMode = TextOverflowModes.Ellipsis; }
        Surface("Avatar1 Border", players, 570, 509, 137, 137, 69, Color.black);
        Surface("Avatar1", players, 572, 511, 133, 133, 67, new Color32(217, 217, 217, 255));
        Surface("Avatar2 Border", players, 1226, 509, 137, 137, 69, Color.black);
        Surface("Avatar2", players, 1228, 511, 133, 133, 67, new Color32(217, 217, 217, 255));
        var versus = Text(players, "VS", "VS", 846, 480, 227, 193, 180, Color.white);
        versus.gameObject.AddComponent<Outline>().effectColor = Color.black;
        versus.GetComponent<Outline>().effectDistance = new Vector2(3, -3);
        Button(players, "Back", "BACK", 54, 942, 145, 82, nav.ShowNames, Green);
        Button(players, "Next", "NEXT", 1666, 936, 187, 96, nav.ShowCards);

        var cards = nav.pages[(int)CranialNavigation.Page.Cards].transform;
        Archive(cards, "Archive - Previous Cards", new[] { "SixCards", "TwelveCards", "Selection", "Back", "Start" });
        Position(cards.Find("SixCards"), 396, 256, 1120, 195);
        Position(cards.Find("TwelveCards"), 396, 645, 1120, 195);
        Position(nav.selectionText.transform, 520, 851, 880, 65); nav.selectionText.fontSize = 28;
        Position(cards.Find("Start"), 1666, 936, 187, 96);
        Position(cards.Find("Back"), 54, 942, 145, 82);
        var back = cards.Find("Back").GetComponent<Button>(); back.onClick = new Button.ButtonClickedEvent();
        UnityEventTools.AddPersistentListener(back.onClick, nav.ShowPlayers);
        StyleSmallButton(back, true);
        StyleSmallButton(cards.Find("Start").GetComponent<Button>(), false);

        var game = nav.pages[(int)CranialNavigation.Page.Gameplay].transform;
        Archive(game, "Archive - Previous Gameplay", new[] { "Player1Minus", "Player1Plus", "Player2Minus", "Player2Plus", "Home", "Result" });
        var phase = game.gameObject.AddComponent<CranialCardPlayPanel>(); nav.cardPlayPanel = phase;
        Picture(game, "Player1 HUD", Green, 0, 51, 358, 100);
        Picture(game, "Player2 HUD", Green, 1562, 63, 358, 100);
        Surface("Avatar1", game, 13, 66, 59, 59, 30, new Color32(217, 217, 217, 255));
        Surface("Avatar2", game, 1842, 78, 59, 59, 30, new Color32(217, 217, 217, 255));
        phase.player1Text = Text(game, "Player1", "", 89, 55, 250, 82, 30, Color.white);
        phase.player2Text = Text(game, "Player2", "", 1584, 67, 250, 82, 30, Color.white);
        phase.player1Text.enableAutoSizing = phase.player2Text.enableAutoSizing = true;
        phase.player1Text.fontSizeMin = phase.player2Text.fontSizeMin = 20;
        phase.player1Text.fontSizeMax = phase.player2Text.fontSizeMax = 30;
        var vs = Text(game, "VS", "VS", 896, 58, 128, 124, 96, Color.white);
        vs.gameObject.AddComponent<Outline>().effectColor = Color.black;
        Text(game, "Preview Label", "PRATINJAU TANPA KAMERA", 650, 8, 620, 42, 24, Ink);
        phase.clockText = Text(game, "Card Phase Clock", "01:00", 801, 190, 318, 66, 54, Ink);
        Surface("Scan Area", game, 801, 280, 318, 298, 0, new Color(1, 1, 1, .2f));
        Text(game, "Scan Placeholder", "AREA AR", 825, 350, 270, 90, 46, Ink);
        Text(game, "Camera Status", "Kamera belum terhubung", 720, 493, 480, 65, 25, Ink);
        for (int i = 0; i < 5; i++)
        {
            var left = Surface("Left Hand Illustration " + i, game, 160 + i * 26, 471, 109, 237, 12, new Color32(213, 213, 213, 255));
            var right = Surface("Right Hand Illustration " + i, game, 1659 - i * 26, 471, 109, 237, 12, new Color32(213, 213, 213, 255));
            foreach (var hand in new[] { left, right })
            { var shadow = hand.gameObject.AddComponent<Shadow>(); shadow.effectColor = new Color(0, 0, 0, .25f); shadow.effectDistance = new Vector2(10, -2); }
        }
        Text(game, "Hand1 Hint", "ILUSTRASI", 135, 413, 300, 45, 22, Ink);
        Text(game, "Hand2 Hint", "ILUSTRASI", 1520, 413, 300, 45, 22, Ink);
        phase.count1Text = Text(game, "Remaining1", "Sisa kartu: belum diisi", 100, 345, 420, 65, 28, Ink);
        phase.count2Text = Text(game, "Remaining2", "Sisa kartu: belum diisi", 1400, 345, 420, 65, 28, Ink);
        Position(game.Find("Player1Minus"), 150, 735, 100, 80);
        Position(game.Find("Player1Plus"), 290, 735, 100, 80);
        Position(game.Find("Player2Minus"), 1470, 735, 100, 80);
        Position(game.Find("Player2Plus"), 1610, 735, 100, 80);
        phase.countButtons = new[] { "Player1Minus", "Player1Plus", "Player2Minus", "Player2Plus" }.Select(n => game.Find(n).GetComponent<Button>()).ToArray();
        foreach (var button in phase.countButtons) { StyleSmallButton(button, false); button.GetComponentInChildren<TMP_Text>().text = button.name.EndsWith("Plus") ? "+" : "-"; }
        phase.confirmButton = Button(game, "Confirm Counts", "KONFIRMASI SISA KARTU", 665, 720, 590, 95, phase.ConfirmCounts);
        Surface("Phase Panel Border", game, 370, 846, 1180, 190, 34, Ink);
        Surface("Phase Panel Paper", game, 400, 870, 1120, 140, 26, new Color32(246, 233, 213, 255));
        phase.statusText = Text(game, "Phase Status", "", 440, 885, 1040, 110, 28, Ink);
        phase.statusText.textWrappingMode = TextWrappingModes.Normal;
        Position(game.Find("Home"), 54, 970, 210, 80); StyleSmallButton(game.Find("Home").GetComponent<Button>(), true);
        Position(game.Find("Result"), 1590, 970, 290, 80); StyleSmallButton(game.Find("Result").GetComponent<Button>(), false);
        game.Find("Result").GetComponentInChildren<TMP_Text>().text = "HASIL (PREVIEW)";
        nav.uiRevision = 5; nav.ShowHome();
        Debug.Log("CRANIAL_PLAYER_CARD_FLOW_OK");
    }
    public static void Polish(CranialNavigation nav)
    {
        foreach (var page in new[] { nav.pages[(int)CranialNavigation.Page.Player], nav.pages[(int)CranialNavigation.Page.Gameplay] })
        {
            var versus = page.transform.Find("VS").GetComponent<TMP_Text>();
            versus.overflowMode = TextOverflowModes.Overflow; versus.enableAutoSizing = true;
            versus.fontSizeMin = 50; versus.fontSizeMax = page.name == "Player" ? 150 : 82;
        }
        foreach (var shadow in nav.pages[(int)CranialNavigation.Page.Gameplay].GetComponentsInChildren<Shadow>(true))
            if (shadow.gameObject.name.StartsWith("Left Hand Illustration")) shadow.effectDistance = new Vector2(-6, -1);
        nav.uiRevision = CranialProjectUpdater.LatestUiRevision;
    }
    static void Archive(Transform parent, string name, string[] keep)
    {
        var old = parent.Cast<Transform>().ToArray(); var archive = Rect(name, parent, 0, 0, 1920, 1080);
        foreach (var child in old) if (!keep.Contains(child.name)) child.SetParent(archive, false);
        archive.gameObject.SetActive(false);
    }
    static RectTransform Surface(string name, Transform parent, float x, float y, float w, float h, float radius, Color color)
    {
        var rect = Rect(name, parent, x, y, w, h); var graphic = rect.gameObject.AddComponent<CranialRoundedPanel>();
        graphic.radius = radius; graphic.color = color; graphic.raycastTarget = false; return rect;
    }
    static TMP_Text Text(Transform parent, string name, string value, float x, float y, float w, float h, float size, Color color)
    {
        var text = Label(parent, name, value, x, y, w, h, size, color); text.fontStyle = FontStyles.Bold;
        text.overflowMode = TextOverflowModes.Ellipsis; return text;
    }
    static void Position(Transform target, float x, float y, float w, float h)
    {
        var rect = (RectTransform)target; rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.localScale = Vector3.one; rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(w, h);
    }
    static void StyleSmallButton(Button button, bool green)
    {
        if (green) button.GetComponent<RawImage>().texture = Texture(Green);
        var size = ((RectTransform)button.transform).sizeDelta;
        var label = button.GetComponentInChildren<TMP_Text>(true); Position(label.transform, 6, 3, size.x - 12, size.y - 13);
        label.fontSize = 26; label.color = green ? Color.white : Ink; label.fontStyle = FontStyles.Bold;
    }
}
