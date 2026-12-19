using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalTimer : MonoBehaviour
{
    [SerializeField] private string resultScene = "ResultScene";

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.currentMode !=
            GameManager.GameMode.TwoMinutes)
            return;

        GameManager.Instance.remainingTime -= Time.deltaTime;

        if (GameManager.Instance.remainingTime <= 0)
        {
            GameManager.Instance.remainingTime = 0;

            SceneManager.LoadScene(resultScene);
        }
    }
}