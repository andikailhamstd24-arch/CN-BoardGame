using TMPro;
using UnityEngine;

public class QuestionTimer : MonoBehaviour
{
    public TMP_Text timerText;

    public float duration = 15f;

    private float currentTime;

    public QuizUI quizUI;

    private void OnEnable()
    {
        currentTime = duration;
    }

    private void Update()
    {
        currentTime -= Time.deltaTime;

        timerText.text =
            Mathf.CeilToInt(currentTime)
            .ToString();

        if(currentTime <= 0)
        {
            quizUI.TimeOut();
        }
    }
}