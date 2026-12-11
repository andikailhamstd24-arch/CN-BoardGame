using System.Collections.Generic;
using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance;

    [Header("Question Database")]
    public List<QuestionData> allQuestions =
        new List<QuestionData>();

    private List<QuestionData> availableQuestions;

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

    private void Start()
    {
        availableQuestions =
            new List<QuestionData>(allQuestions);
    }

    public QuestionData GetRandomQuestion()
    {
        if (availableQuestions.Count == 0)
        {
            return null;
        }

        int randomIndex =
            Random.Range(
                0,
                availableQuestions.Count);

        QuestionData selectedQuestion =
            availableQuestions[randomIndex];

        availableQuestions.RemoveAt(randomIndex);

        return selectedQuestion;
    }
}