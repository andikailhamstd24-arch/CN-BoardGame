using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] float splashDuration = 3f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(splashDuration);

        SceneManager.LoadScene("MainMenuScene");
    }
}