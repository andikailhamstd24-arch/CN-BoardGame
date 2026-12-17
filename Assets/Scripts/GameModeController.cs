using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeController : MonoBehaviour
{
    [Header("Scene Names")]
    public string tutorialScene = "TutorialScene";

    public string versusScene = "VersusScene";

    public string materiScene = "MateriScene";

    public string leaderboardScene = "LeaderboardScene";

    public string mainMenuScene = "MainMenuScene";

    public void MainSendiri()
    {
        SceneManager.LoadScene(tutorialScene);
    }

    public void ModeVersus()
    {
        SceneManager.LoadScene(versusScene);
    }

    public void Materi()
    {
        SceneManager.LoadScene(materiScene);
    }

    public void Leaderboard()
    {
        SceneManager.LoadScene(leaderboardScene);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }
}