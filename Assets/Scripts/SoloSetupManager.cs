using UnityEngine;
using UnityEngine.SceneManagement;

public class SoloSetupManager : MonoBehaviour
{
    [SerializeField]
    private string gameplayScene = "ARQuizScene";

    public void Play5Card()
    {
        GameManager.Instance.ResetGame();

        GameManager.Instance.currentMode =
            GameManager.GameMode.FiveCard;

        GameManager.Instance.totalQuestion = 5;

        SceneManager.LoadScene(gameplayScene);
    }

    public void Play10Card()
    {
        GameManager.Instance.ResetGame();

        GameManager.Instance.currentMode =
            GameManager.GameMode.TenCard;

        GameManager.Instance.totalQuestion = 10;

        SceneManager.LoadScene(gameplayScene);
    }

    public void Play15Card()
    {
        GameManager.Instance.ResetGame();

        GameManager.Instance.currentMode =
            GameManager.GameMode.FifteenCard;

        GameManager.Instance.totalQuestion = 15;

        SceneManager.LoadScene(gameplayScene);
    }

    public void Play2Minutes()
    {
        GameManager.Instance.ResetGame();

        GameManager.Instance.currentMode =
            GameManager.GameMode.TwoMinutes;

        GameManager.Instance.remainingTime = 120;

        SceneManager.LoadScene(gameplayScene);
    }
}