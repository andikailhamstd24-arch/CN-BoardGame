using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private CranialNavigation navigation;

    public void PlayGame()
    {
        if (navigation == null) navigation = FindFirstObjectByType<CranialNavigation>();
        if (navigation != null) navigation.ShowGuidebook();
        else Debug.LogError("Run Cranial Lens > Tahap 1 > Use Existing MainMenu to connect navigation.");
    }

    public void OpenSetting()
    {
        if (settingPanel != null) settingPanel.SetActive(true);
    }

    public void CloseSetting()
    {
        if (settingPanel != null) settingPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
