using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Physical card phase before a question. Does not fabricate AR, questions or scores.</summary>
public class CranialCardPlayPanel : MonoBehaviour
{
    public enum Phase { PlayingCards, AwaitingCounts, TieExtension, QuestionPending, ZeroCountsUnresolved }
    public TMP_Text player1Text, player2Text, count1Text, count2Text, clockText, statusText;
    public Button confirmButton;
    public Button[] countButtons;
    public Phase CurrentPhase { get; private set; }
    public float SecondsLeft { get; private set; }
    public int FirstResponder { get; private set; } = -1;
    readonly int[] counts = { -1, -1 };
    string player1, player2;
    int total;

    public void Begin(string firstName, string secondName, int totalCards)
    {
        player1 = firstName; player2 = secondName; total = totalCards;
        counts[0] = counts[1] = -1; FirstResponder = -1;
        CurrentPhase = Phase.PlayingCards; SecondsLeft = 60; Refresh();
    }
    void Update() { Advance(Time.deltaTime); }
    public void Advance(float seconds)
    {
        if (CurrentPhase != Phase.PlayingCards && CurrentPhase != Phase.TieExtension) return;
        SecondsLeft = Mathf.Max(0, SecondsLeft - Mathf.Max(0, seconds));
        if (SecondsLeft == 0) CurrentPhase = Phase.AwaitingCounts;
        Refresh();
    }
    public void Adjust(int player, int change)
    {
        if (player < 0 || player > 1 || (CurrentPhase != Phase.AwaitingCounts && CurrentPhase != Phase.ZeroCountsUnresolved)) return;
        counts[player] = Mathf.Clamp(Mathf.Max(0, counts[player]) + change, 0, total);
        CurrentPhase = Phase.AwaitingCounts; Refresh();
    }
    public void ConfirmCounts()
    {
        if (CurrentPhase != Phase.AwaitingCounts || counts[0] < 0 || counts[1] < 0) return;
        if (counts[0] == 0 && counts[1] == 0)
        { CurrentPhase = Phase.ZeroCountsUnresolved; Refresh(); return; }
        if (counts[0] == counts[1])
        {
            CurrentPhase = Phase.TieExtension; SecondsLeft = 15;
            counts[0] = counts[1] = -1; Refresh(); return;
        }
        FirstResponder = counts[0] > counts[1] ? 0 : 1;
        CurrentPhase = Phase.QuestionPending; Refresh();
    }
    void Refresh()
    {
        player1Text.text = player1 + "\nPoin: 0"; player2Text.text = player2 + "\nPoin: 0";
        count1Text.text = "Sisa kartu: " + Count(0); count2Text.text = "Sisa kartu: " + Count(1);
        bool activeClock = CurrentPhase == Phase.PlayingCards || CurrentPhase == Phase.TieExtension;
        int seconds = Mathf.CeilToInt(SecondsLeft);
        clockText.text = activeClock ? $"{seconds / 60:00}:{seconds % 60:00}" : "00:00";
        bool editable = CurrentPhase == Phase.AwaitingCounts || CurrentPhase == Phase.ZeroCountsUnresolved;
        foreach (var button in countButtons) button.interactable = editable;
        confirmButton.interactable = CurrentPhase == Phase.AwaitingCounts && counts[0] >= 0 && counts[1] >= 0;
        switch (CurrentPhase)
        {
            case Phase.PlayingCards: statusText.text = $"Mainkan kartu fisik selama 60 detik sebelum soal.\nMode: {total} kartu TOTAL. Jumlah sisa kartu diisi manual setelah waktu habis."; break;
            case Phase.AwaitingCounts: statusText.text = "Waktu bermain kartu selesai.\nIsi sisa kartu kedua pemain dengan + / -, lalu konfirmasi."; break;
            case Phase.TieExtension: statusText.text = "Sisa kartu sama. Perpanjangan 15 detik.\nSetelah itu, masukkan kembali jumlah sisa kartu kedua pemain."; break;
            case Phase.QuestionPending: statusText.text = "Penjawab utama: " + (FirstResponder == 0 ? player1 : player2) + ".\nFase kartu selesai. Sesi soal 120 detik menunggu bank soal dan integrasi berikutnya."; break;
            case Phase.ZeroCountsUnresolved: statusText.text = "Kedua pemain mengisi 0 kartu. Aturan kondisi ini belum ditentukan.\nPeriksa input; aplikasi tidak memilih penjawab atau hasil pertandingan sendiri."; break;
        }
    }
    string Count(int index) => counts[index] < 0 ? "belum diisi" : counts[index].ToString();
}
