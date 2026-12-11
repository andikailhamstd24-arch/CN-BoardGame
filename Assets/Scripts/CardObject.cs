using UnityEngine;

public class CardObject : MonoBehaviour
{
    public void OpenQuestion()
    {
        QuizManager.Instance
            .StartQuestion();

        FindObjectOfType<QuizUI>()
            .ShowQuestion();
    }
}