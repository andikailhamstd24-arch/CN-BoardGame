using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    #region ENUMS

    public enum GameMode
    {
        FiveCard,
        TenCard,
        FifteenCard,
        TwoMinutes
    }

    #endregion

    #region PLAYER DATA

    [Header("Player")]
    public string playerName = "";

    #endregion

    #region GAME MODE

    [Header("Mode")]
    public GameMode currentMode;

    #endregion

    #region SCORE SYSTEM

    [Header("Score")]
    public int score = 0;

    public int correctAnswerCount = 0;

    public int wrongAnswerCount = 0;

    #endregion

    #region QUESTION SYSTEM

    [Header("Question")]
    public int currentQuestion = 0;

    public int totalQuestion = 0;

    #endregion

    #region TIMER SYSTEM

    [Header("Timer")]
    public float gameDuration = 120f;

    public float remainingTime = 120f;

    #endregion

    #region CARD SYSTEM

    [Header("Card")]
    public string currentMarkerCode = "";

    public string currentCardName = "";

    public int currentCardBonus = 0;

    #endregion

    #region LEADERBOARD

    [Header("Leaderboard")]
    public int ranking = -1;

    #endregion

    #region UNITY

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion

    #region GAME CONTROL

    public void ResetGame()
    {
        score = 0;

        correctAnswerCount = 0;

        wrongAnswerCount = 0;

        currentQuestion = 0;

        currentMarkerCode = "";

        currentCardName = "";

        currentCardBonus = 0;

        ranking = -1;

        remainingTime = gameDuration;
    }

    #endregion

    #region SCORE

    public void AddScore(int amount)
    {
        score += amount;
    }

    public void AddCorrectAnswer()
    {
        correctAnswerCount++;
    }

    public void AddWrongAnswer()
    {
        wrongAnswerCount++;
    }

    #endregion

    #region QUESTION

    public void NextQuestion()
    {
        currentQuestion++;
    }

    public int RemainingCard()
    {
        int remain = totalQuestion - currentQuestion;

        return Mathf.Max(remain, 0);
    }

    #endregion

    #region MODE

    public bool IsQuestionMode()
    {
        return currentMode != GameMode.TwoMinutes;
    }

    #endregion

    #region FINISH CHECK

    public bool IsGameFinished()
    {
        if(currentMode == GameMode.TwoMinutes)
        {
            return remainingTime <= 0;
        }

        return currentQuestion >= totalQuestion;
    }

    #endregion

    #region CARD

    public void SetCurrentCard(
        string markerCode,
        string cardName,
        int bonusPoint)
    {
        currentMarkerCode = markerCode;

        currentCardName = cardName;

        currentCardBonus = bonusPoint;
    }

    public void ClearCurrentCard()
    {
        currentMarkerCode = "";

        currentCardName = "";

        currentCardBonus = 0;
    }

    #endregion

    #region DEBUG

    [ContextMenu("Debug Game State")]
    private void DebugGameState()
    {
        Debug.Log(
            $"Player : {playerName}\n" +
            $"Score : {score}\n" +
            $"Correct : {correctAnswerCount}\n" +
            $"Wrong : {wrongAnswerCount}\n" +
            $"Question : {currentQuestion}/{totalQuestion}\n" +
            $"Mode : {currentMode}\n" +
            $"Time : {remainingTime}\n" +
            $"Card : {currentCardName}\n" +
            $"Bonus : {currentCardBonus}"
        );
    }

    #endregion
}