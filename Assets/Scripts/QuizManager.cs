using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;

    [Header("Quiz State")]
    public bool waitingForCard = true;

    [Header("Current Card")]
    public CardData currentCard;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CardDetected(CardData card)
    {
        currentCard = card;
    }

    public void StartQuestion()
    {
        waitingForCard = false;
    }

    public void FinishQuestion()
    {
        waitingForCard = true;
    }
}