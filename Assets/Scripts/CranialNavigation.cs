using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Stage 1 navigation only. Deliberately isolated from the legacy solo quiz.</summary>
public class CranialNavigation : MonoBehaviour
{
    // Append new pages: existing serialized page indices must not shift.
    public enum Page { Home, Guidebook, Names, Cards, Learn, About, Gameplay, Result, Leaderboard, Player }
    public GameObject[] pages;
    public TMP_InputField player1Input, player2Input;
    public TMP_Text validation, guideText, guideCounter, gameplayText, resultText, selectionText, learnText;
    public Button startButton;
    public Image learnImage;
    public Texture2D[] brainTextures;
    [Header("Integrated MainMenu")]
    public bool usesExistingMainMenu;
    public int uiRevision;
    public GameObject modalBackdrop;
    public GameObject settingsPanel, exitPanel;
    public Slider musicSlider, sfxSlider;
    public TMP_Text audioStatus;
    public AudioSource musicSource, sfxSource;
    [Header("Learning gallery and sequential names")]
    public CranialLearnGallery learnGallery;
    public bool sequentialNames;
    public TMP_Text nameStepLabel;
    [Header("Player confirmation and pre-question phase")]
    public TMP_Text player1Summary, player2Summary;
    public CranialCardPlayPanel cardPlayPanel;
    public int NameEntryStep { get; private set; }
    public Page CurrentPage { get; private set; }
    public string Player1 { get; private set; }
    public string Player2 { get; private set; }
    public int TotalCards { get; private set; }
    int guideIndex, learnIndex;
    readonly int[] remaining = { -1, -1 };
    bool muted;

    static readonly string[] Guides = {
        "Dua pemain berbagi satu HP.\n\nMasukkan dua nama, lalu pilih 6 atau 12 kartu TOTAL untuk satu pertandingan.\n\nJumlah sisa kartu fisik dimasukkan manual dengan tombol + / -.",
        "Sebelum SETIAP pertanyaan: bermain kartu selama 60 detik.\n\nJika sisa kartu sama, tambah 15 detik. Ulangi sampai berbeda.\n\nPemain dengan sisa kartu lebih banyak menjawab pertama selama 120 detik.",
        "Jawaban utama gagal: soal dan bobot yang sama dilempar ke lawan dengan timer BARU 60 detik.\n\nJawaban benar memberi poin kepada penjawab. Jika keduanya gagal, lanjut ke pertanyaan berikutnya.\n\nTahap ini hanya pratinjau navigasi; AR dan battle belum aktif."
    };
    static readonly string[] Nerves = {
        "I - Olfaktorius", "II - Optikus", "III - Okulomotorius", "IV - Troklearis",
        "V - Trigeminus", "VI - Abdusens", "VII - Fasialis", "VIII - Vestibulokoklearis",
        "IX - Glosofaringeus", "X - Vagus", "XI - Aksesorius", "XII - Hipoglosus"
    };

    void Start()
    {
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Cranial.Music", 1f));
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Cranial.Sfx", 1f));
        ApplyAudio(); ShowHome();
    }
    public void Show(Page page)
    {
        CurrentPage = page;
        CloseSettings(); CancelExit();
        for (int i = 0; i < pages.Length; i++) pages[i].SetActive(i == (int)page);
        if (page == Page.Guidebook) RefreshGuide();
        if (page == Page.Learn)
        {
            if (learnGallery != null) learnGallery.ShowFirstPage(); else RefreshLearn();
        }
    }
    public void ShowHome() { Show(Page.Home); }
    public void ShowGuidebook() { guideIndex = 0; Show(Page.Guidebook); }
    public void ShowNames()
    {
        NameEntryStep = 0; validation.text = ""; Show(Page.Names); RefreshNameStep();
    }
    public void NamePrevious()
    {
        if (!sequentialNames || NameEntryStep == 0) { ShowHome(); return; }
        NameEntryStep = 0; validation.text = ""; RefreshNameStep();
    }
    void RefreshNameStep()
    {
        if (!sequentialNames) return;
        player1Input.gameObject.SetActive(NameEntryStep == 0);
        player2Input.gameObject.SetActive(NameEntryStep == 1);
        if (nameStepLabel != null) nameStepLabel.text = $"PLAYER {NameEntryStep + 1} DARI 2";
    }
    public void ShowCards() { Show(Page.Cards); RefreshSelection(); }
    public void ShowPlayers()
    {
        if (string.IsNullOrEmpty(Player1) || string.IsNullOrEmpty(Player2)) { ShowNames(); return; }
        if (pages.Length <= (int)Page.Player) { ShowCards(); return; }
        player1Summary.text = Player1; player2Summary.text = Player2; Show(Page.Player);
    }
    public void ShowLearn() { Show(Page.Learn); }
    public void ShowAbout() { Show(Page.About); }
    public void ShowLeaderboard() { Show(Page.Leaderboard); }
    public void GuideNext() { guideIndex = Mathf.Min(guideIndex + 1, Guides.Length - 1); RefreshGuide(); }
    public void GuidePrevious() { guideIndex = Mathf.Max(guideIndex - 1, 0); RefreshGuide(); }
    void RefreshGuide() { guideText.text = Guides[guideIndex]; guideCounter.text = $"{guideIndex + 1} / {Guides.Length}"; }
    public void ConfirmNames()
    {
        if (sequentialNames && NameEntryStep == 0)
        {
            if (string.IsNullOrWhiteSpace(player1Input.text)) { validation.text = "Isi nama Player 1 terlebih dahulu."; return; }
            NameEntryStep = 1; validation.text = ""; RefreshNameStep(); return;
        }
        if (string.IsNullOrWhiteSpace(player1Input.text) || string.IsNullOrWhiteSpace(player2Input.text))
        { validation.text = "Isi nama kedua pemain terlebih dahulu."; return; }
        Player1 = player1Input.text.Trim(); Player2 = player2Input.text.Trim();
        ShowPlayers();
    }
    public void SelectSix() { TotalCards = 6; RefreshSelection(); }
    public void SelectTwelve() { TotalCards = 12; RefreshSelection(); }
    void RefreshSelection()
    {
        startButton.interactable = TotalCards == 6 || TotalCards == 12;
        selectionText.text = startButton.interactable ? $"Dipilih: {TotalCards} kartu TOTAL pertandingan" : "Pilih jumlah kartu TOTAL pertandingan";
    }
    public void BeginPreview()
    {
        if (TotalCards != 6 && TotalCards != 12) return;
        if (string.IsNullOrEmpty(Player1) || string.IsNullOrEmpty(Player2)) { ShowNames(); return; }
        remaining[0] = remaining[1] = -1;
        Show(Page.Gameplay);
        if (cardPlayPanel != null) cardPlayPanel.Begin(Player1, Player2, TotalCards);
        else RefreshGameplay();
    }
    void RefreshGameplay()
    {
        gameplayText.text = $"{Player1}    VS    {Player2}\n{TotalCards} kartu TOTAL\n\nSIMULASI NAVIGASI - BUKAN AR\n\nSisa kartu {Player1}: {Count(0)}\nSisa kartu {Player2}: {Count(1)}\n\nKontrol manual dapat dicoba. Timer, scan, soal dan skor belum aktif.";
    }
    string Count(int player) => remaining[player] < 0 ? "belum diisi" : remaining[player].ToString();
    void Adjust(int player, int amount)
    {
        if (cardPlayPanel != null) { cardPlayPanel.Adjust(player, amount); return; }
        remaining[player] = Mathf.Clamp(Mathf.Max(0, remaining[player]) + amount, 0, TotalCards); RefreshGameplay();
    }
    public void Player1Plus() { Adjust(0, 1); }
    public void Player1Minus() { Adjust(0, -1); }
    public void Player2Plus() { Adjust(1, 1); }
    public void Player2Minus() { Adjust(1, -1); }
    public void PreviewResult()
    {
        resultText.text = $"{Player1}    VS    {Player2}\n\nPRATINJAU HASIL\n\nSkor kedua pemain: belum tersedia.\nBelum ada pertandingan yang diselesaikan.\n\nPratinjau ini tidak menentukan pemenang\ndan tidak disimpan ke leaderboard.";
        Show(Page.Result);
    }
    public void Replay() { TotalCards = 0; ShowCards(); }
    public void ToggleMusic()
    {
        muted = !muted;
        ApplyAudio();
        var label = pages[0].transform.Find("Music/Label")?.GetComponent<TMP_Text>();
        if (label != null) label.text = muted ? "MUSIK OFF" : "MUSIK ON";
    }
    public void OpenSettings() { CancelExit(); if (settingsPanel != null) settingsPanel.SetActive(true); SyncBackdrop(); }
    public void CloseSettings() { if (settingsPanel != null) settingsPanel.SetActive(false); SyncBackdrop(); }
    public void AskExit() { CloseSettings(); if (exitPanel != null) exitPanel.SetActive(true); SyncBackdrop(); }
    public void CancelExit() { if (exitPanel != null) exitPanel.SetActive(false); SyncBackdrop(); }
    public void CloseModals() { CloseSettings(); CancelExit(); }
    void SyncBackdrop()
    {
        if (modalBackdrop != null) modalBackdrop.SetActive(
            (settingsPanel != null && settingsPanel.activeSelf) || (exitPanel != null && exitPanel.activeSelf));
    }
    public void ExitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void SetMusicVolume(float value) { PlayerPrefs.SetFloat("Cranial.Music", value); ApplyAudio(); }
    public void SetSfxVolume(float value) { PlayerPrefs.SetFloat("Cranial.Sfx", value); ApplyAudio(); }
    void ApplyAudio()
    {
        if (musicSource != null) { musicSource.mute = muted; musicSource.volume = musicSlider != null ? musicSlider.value : 1; }
        if (sfxSource != null) sfxSource.volume = sfxSlider != null ? sfxSlider.value : 1;
        if (audioStatus != null) audioStatus.text = (muted ? "Musik OFF" : "Musik ON") + " | Klip musik/SFX belum tersedia";
    }
    public void LearnNext()
    {
        if (learnGallery != null) { learnGallery.NextPage(); return; }
        learnIndex = (learnIndex + 1) % 12; RefreshLearn();
    }
    public void LearnPrevious()
    {
        if (learnGallery != null) { learnGallery.PreviousPage(); return; }
        learnIndex = (learnIndex + 11) % 12; RefreshLearn();
    }
    void RefreshLearn()
    {
        // Only the four descriptions actually supplied in the inspected Figma frame.
        string detail = "Materi fungsi untuk saraf ini belum tersedia pada frame yang telah dibaca. Menunggu konten tervalidasi.";
        int image = 0;
        if (learnIndex == 1) detail = "Berfungsi untuk menerima dan mengirimkan informasi visual dari mata ke otak sehingga kita dapat melihat.";
        if (learnIndex == 2) { image = 1; detail = "Mengontrol sebagian besar gerakan bola mata, mengangkat kelopak mata, serta mengatur ukuran pupil."; }
        if (learnIndex == 6) { image = 3; detail = "Mengontrol ekspresi wajah seperti tersenyum, mengerutkan dahi, dan menutup mata. Juga berperan dalam pengecapan bagian depan lidah."; }
        if (learnIndex == 9) { image = 2; detail = "Mengatur berbagai fungsi organ tubuh, seperti detak jantung, pencernaan, pernapasan, dan membantu proses menelan."; }
        learnText.text = $"{learnIndex + 1} / 12   {Nerves[learnIndex]}\n\n{detail}";
        learnImage.gameObject.SetActive(learnIndex == 1 || learnIndex == 2 || learnIndex == 6 || learnIndex == 9);
        if (learnImage.gameObject.activeSelf && brainTextures[image] != null)
        {
            var texture = brainTextures[image];
            if (learnImage.sprite != null) Destroy(learnImage.sprite);
            learnImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100);
        }
    }
}
