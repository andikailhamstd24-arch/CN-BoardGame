using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    public GameObject[] tutorialCards;

    int currentCard;

    void Start()
    {
        ShowCard();
    }

    void ShowCard()
    {
        foreach (var card in tutorialCards)
            card.SetActive(false);

        tutorialCards[currentCard].SetActive(true);
    }

    public void Next()
    {
        currentCard++;

        if(currentCard >= tutorialCards.Length)
        {
            SceneManager.LoadScene("SoloSetupScene");
            return;
        }

        ShowCard();
    }

    public void Prev()
    {
        if(currentCard <= 0)
            return;

        currentCard--;

        ShowCard();
    }
}