using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizUI : MonoBehaviour
{
    public GameObject questionPanel;

    public TMP_Text questionText;

    public TMP_Text optionA;
    public TMP_Text optionB;
    public TMP_Text optionC;
    public TMP_Text optionD;

    private QuestionData currentQuestion;

    public void ShowQuestion()
    {
        currentQuestion =
            QuestionManager.Instance
            .GetRandomQuestion();

        if(currentQuestion == null)
            return;

        questionPanel.SetActive(true);

        questionText.text =
            currentQuestion.question;

        optionA.text =
            currentQuestion.optionA;

        optionB.text =
            currentQuestion.optionB;

        optionC.text =
            currentQuestion.optionC;

        optionD.text =
            currentQuestion.optionD;
    }

    public void SelectAnswer(string answer)
    {
        bool isCorrect =
            answer ==
            currentQuestion.correctAnswer;

        if(isCorrect)
        {
            int totalReward =
                currentQuestion.rewardPoint +
                QuizManager.Instance
                .currentCard.bonusPoint;

            GameManager.Instance
                .AddScore(totalReward);
        }

        FinishQuestion();
    }

    void FinishQuestion()
    {
        GameManager.Instance.NextQuestion();

        QuizManager.Instance.FinishQuestion();

        questionPanel.SetActive(false);

        if(GameManager.Instance.IsGameFinished())
        {
            SceneManager.LoadScene(
                "ResultScene");
        }
    }
    public void TimeOut()
        {
            Debug.Log("Waktu Habis");

            GameManager.Instance.AddWrongAnswer();

            FinishQuestion();
        }
}