using TMPro;
using UnityEngine;

public class QuizHUD : MonoBehaviour
{
    public TMP_Text scoreText;

    public TMP_Text remainText;

    public TMP_Text instructionText;

    private void Update()
    {
        scoreText.text =
            "Score : " +
            GameManager.Instance.score;

        if(GameManager.Instance.currentMode ==
           GameManager.GameMode.TwoMinutes)
        {
            remainText.text =
                "Time : " +
                Mathf.CeilToInt(
                    GameManager.Instance
                    .remainingTime);
        }
        else
        {
            remainText.text =
                "Sisa Kartu : " +
                GameManager.Instance
                .RemainingCard();
        }

        instructionText.text =
            QuizManager.Instance.waitingForCard
            ? "Silakan Ambil 1 Kartu"
            : "Jawab Pertanyaan";
    }
}