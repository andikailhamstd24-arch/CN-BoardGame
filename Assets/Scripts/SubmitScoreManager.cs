using UnityEngine;
using UnityEngine.SceneManagement;

public class SubmitScoreManager : MonoBehaviour
{
    [SerializeField]
    private string mainMenuScene =
        "MainMenuScene";

    public void SubmitFinished()
    {
        Debug.Log(
            "Submit Success");

        SceneManager.LoadScene(
            mainMenuScene);
    }
}