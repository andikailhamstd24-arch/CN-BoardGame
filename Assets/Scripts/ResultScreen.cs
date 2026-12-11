using TMPro;
using UnityEngine;

public class ResultScreen : MonoBehaviour
{
    public TMP_Text scoreText;

    public TMP_InputField playerNameInput;

    private void Start()
    {
        scoreText.text =
            "Score : " +
            GameManager.Instance.score;
    }

    public void Submit()
    {
        if(string.IsNullOrWhiteSpace(
            playerNameInput.text))
        {
            Debug.Log("Nama wajib diisi");
            return;
        }

        GameManager.Instance.playerName =
            playerNameInput.text;

        Debug.Log(
            "Submit Score Ke Server");
    }
}