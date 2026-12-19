using UnityEngine;
using Vuforia;

public class VuforiaCardTracker : MonoBehaviour
{
    [Header("Card Data")]
    public CardData cardData;

    private ObserverBehaviour observer;

    private void Start()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer != null)
        {
            observer.OnTargetStatusChanged +=
                OnTargetStatusChanged;
        }
    }

    private void OnDestroy()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -=
                OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool detected =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (detected)
        {
            QuizManager.Instance.CardDetected(cardData);

            GameManager.Instance.SetCurrentCard(
                cardData.markerCode,
                cardData.cardName,
                cardData.bonusPoint
            );

            Debug.Log(
                $"Card Detected : {cardData.cardName}");
        }
    }
}