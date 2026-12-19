using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Optional Play Mode smoke check; does not create scores or invoke legacy quiz code.</summary>
[InitializeOnLoad]
public static class CranialStageOneSmoke
{
    const string Pending = "Cranial.Stage1.Smoke";
    static CranialStageOneSmoke() { EditorApplication.update += Tick; }

    [MenuItem("Cranial Lens/Tahap 1/Run Play Mode Smoke Check")]
    public static void Run()
    {
        CranialProjectUpdater.ApplyAll();
        CranialProjectUpdater.ApplyAll(); // The user's one-click updater must also be safe to repeat.
        if (SessionState.GetBool("Cranial.Stage1.Batch", false))
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity");
        SessionState.SetBool(Pending, true);
        EditorApplication.isPlaying = true;
    }
    public static void RunBatch() { SessionState.SetBool("Cranial.Stage1.Batch", true); Run(); }
    static void Tick()
    {
        if (!SessionState.GetBool(Pending, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        var nav = UnityEngine.Object.FindFirstObjectByType<CranialNavigation>();
        if (nav == null) return;
        SessionState.SetBool(Pending, false);
        try
        {
            CranialStageOneBuilder.Validate();
            Check(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu", "Splash -> MainMenu");
            var design = nav.transform.Find("Safe Area/Design 1920x1080");
            Check(design != null && ((RectTransform)design).pivot == new Vector2(.5f, .5f), "centered reference layout");
            Check(design.GetComponent<CranialDesignFit>() != null, "safe area aspect fit");
            Click(nav, "Home", "Play"); Check(nav.CurrentPage == CranialNavigation.Page.Guidebook, "Home -> Guidebook");
            Click(nav, "Guidebook", "NextRule"); Click(nav, "Guidebook", "Previous"); Click(nav, "Guidebook", "Continue");
            nav.player1Input.text = " "; nav.player2Input.text = "B"; Click(nav, "Names", "Next");
            Check(nav.CurrentPage == CranialNavigation.Page.Names && nav.validation.text.Length > 0, "blank name validation");
            nav.player1Input.text = "Alpha"; nav.player2Input.text = "Beta"; Click(nav, "Names", "Next");
            Check(nav.CurrentPage == CranialNavigation.Page.Names && nav.NameEntryStep == 1, "sequential name entry");
            Check(!nav.player1Input.gameObject.activeSelf && nav.player2Input.gameObject.activeSelf, "only Player 2 field visible");
            Click(nav, "Names", "Back"); Check(nav.NameEntryStep == 0, "back preserves Player 1");
            Check(nav.player1Input.text == "Alpha", "first name retained"); Click(nav, "Names", "Next");
            nav.player2Input.text = " "; Click(nav, "Names", "Next");
            Check(nav.CurrentPage == CranialNavigation.Page.Names, "empty second name rejected");
            nav.player2Input.text = "Beta"; Click(nav, "Names", "Next");
            Check(nav.CurrentPage == CranialNavigation.Page.Player && nav.player1Summary.text == "Alpha" && nav.player2Summary.text == "Beta", "names -> Player confirmation");
            Check(nav.pages.Count(p => p.name == "Player") == 1, "updater does not duplicate Player panel");
            Click(nav, "Player", "Next"); Check(nav.CurrentPage == CranialNavigation.Page.Cards, "Player -> card selection");
            Check(!nav.startButton.interactable, "mode required");
            Click(nav, "Cards", "Back"); Check(nav.CurrentPage == CranialNavigation.Page.Player, "card selection Back -> Player");
            Click(nav, "Player", "Next");
            foreach (var mode in new[] { "SixCards", "TwelveCards" })
            {
                Click(nav, "Cards", mode); Click(nav, "Cards", "Start");
                Check(nav.CurrentPage == CranialNavigation.Page.Gameplay, "mode -> gameplay");
                Check(nav.Player1 == "Alpha" && nav.Player2 == "Beta", "names retained");
                Check(nav.TotalCards == (mode == "SixCards" ? 6 : 12), "total cards");
                var cardPhase = nav.cardPlayPanel;
                Check(cardPhase.CurrentPhase == CranialCardPlayPanel.Phase.PlayingCards && cardPhase.SecondsLeft > 59, "60-second card phase before questions");
                Check(!cardPhase.countButtons[0].interactable && !cardPhase.confirmButton.interactable, "wait for card phase before confirming counts");
                cardPhase.Advance(60);
                if (mode == "SixCards")
                {
                    for (int extension = 0; extension < 2; extension++)
                    {
                        Click(nav, "Gameplay", "Player1Plus"); Click(nav, "Gameplay", "Player2Plus"); Click(nav, "Gameplay", "Confirm Counts");
                        Check(cardPhase.CurrentPhase == CranialCardPlayPanel.Phase.TieExtension && cardPhase.SecondsLeft == 15, "repeated 15-second tie extension");
                        cardPhase.Advance(15);
                    }
                    Click(nav, "Gameplay", "Player1Minus"); Click(nav, "Gameplay", "Player2Minus"); Click(nav, "Gameplay", "Confirm Counts");
                    Check(cardPhase.CurrentPhase == CranialCardPlayPanel.Phase.ZeroCountsUnresolved && cardPhase.FirstResponder == -1, "both zero does not invent a rule");
                }
                Click(nav, "Gameplay", "Player1Plus"); Click(nav, "Gameplay", "Player2Minus"); Click(nav, "Gameplay", "Confirm Counts");
                Check(cardPhase.CurrentPhase == CranialCardPlayPanel.Phase.QuestionPending && cardPhase.FirstResponder == 0, "more remaining cards gets first answer without opening a fake quiz");
                Click(nav, "Gameplay", "Result"); Check(nav.CurrentPage == CranialNavigation.Page.Result, "result");
                Click(nav, "Result", "Replay"); Check(nav.TotalCards == 0, "replay reset selection");
            }
            nav.ShowHome(); Click(nav, "Home", "Learn");
            Check(nav.learnGallery.EntryCount == 12 && nav.learnGallery.PageCount == 3, "12 distinct learning slots / three pages");
            Check(!nav.learnGallery.previousButton.interactable, "gallery starts on first page");
            foreach (var card in nav.learnGallery.cards)
            {
                Check(card.GetComponent<CanvasRenderer>() != null, "learning card has a renderer");
                Check(card.function.textWrappingMode == TMPro.TextWrappingModes.Normal, "learning function wraps within card");
                Check(card.GetComponent<Button>().targetGraphic.raycastTarget, "learning card receives pointer input");
            }
            Click(nav, "Learn", "Card0"); Check(nav.learnGallery.detailRoot.activeSelf, "learning card opens detail");
            nav.learnGallery.detailRoot.transform.Find("Close").GetComponent<Button>().onClick.Invoke();
            Check(!nav.learnGallery.detailRoot.activeSelf, "learning detail closes");
            for (int i = 1; i < 3; i++) Click(nav, "Learn", "Next");
            Check(!nav.learnGallery.nextButton.interactable && nav.learnGallery.PageIndex == 2, "gallery ends after all 12 slots");
            Click(nav, "Learn", "Previous"); Check(nav.learnGallery.PageIndex == 1, "gallery previous page");
            Click(nav, "Learn", "Back"); Click(nav, "Home", "About"); Click(nav, "About", "Back");
            Click(nav, "Home", "Leaderboard"); Click(nav, "Leaderboard", "Back");
            Check(nav.usesExistingMainMenu, "existing MainMenu is the primary UI");
            Click(nav, "Home", "Settings"); Check(nav.settingsPanel.activeSelf, "settings opens");
            Check(nav.modalBackdrop.activeSelf && nav.modalBackdrop.GetComponent<Image>().raycastTarget, "popup shields underlying buttons");
            nav.musicSlider.value = .4f; nav.sfxSlider.value = .7f;
            Check(Mathf.Approximately(nav.musicSource.volume, .4f), "music slider wired");
            Check(Mathf.Approximately(nav.sfxSource.volume, .7f), "SFX slider wired");
            nav.settingsPanel.transform.Find("Close").GetComponent<Button>().onClick.Invoke();
            Check(!nav.settingsPanel.activeSelf, "settings closes");
            Click(nav, "Home", "Exit"); Check(nav.exitPanel.activeSelf, "exit opens");
            nav.exitPanel.transform.Find("Cancel").GetComponent<Button>().onClick.Invoke();
            Check(!nav.exitPanel.activeSelf, "exit cancelled");
            Check(!nav.modalBackdrop.activeSelf, "popup shield closes");
            Check(nav.pages[0].transform.Find("Play").GetComponent<Button>() != null, "original home controls reused");
            Check(nav.pages.Count(p => p.activeSelf) == 1, "one visible page");
            Debug.Log("CRANIAL_STAGE1_PLAY_SMOKE_OK");
            Finish(0);
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }
    static void Click(CranialNavigation nav, string page, string name)
    {
        var button = nav.pages.First(p => p.name == page).transform.Find(name).GetComponent<Button>();
        Check(button.interactable, "button interactable: " + name); button.onClick.Invoke();
    }
    static void Check(bool success, string message) { if (!success) throw new Exception("Stage1 smoke failed: " + message); }
    static void Finish(int code)
    {
        EditorApplication.isPlaying = false;
        if (SessionState.GetBool("Cranial.Stage1.Batch", false)) EditorApplication.delayCall += () => EditorApplication.Exit(code);
    }
}
