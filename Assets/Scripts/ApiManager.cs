using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    [Header("API URL")]
    public string baseUrl =
        "https://your-domain.com/api/";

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

    public IEnumerator GetRequest(
        string endpoint,
        System.Action<string> onSuccess)
    {
        using UnityWebRequest request =
            UnityWebRequest.Get(
                baseUrl + endpoint);

        yield return request.SendWebRequest();

        if(request.result ==
            UnityWebRequest.Result.Success)
        {
            onSuccess?.Invoke(
                request.downloadHandler.text);
        }
        else
        {
            Debug.LogError(
                request.error);
        }
    }

    public IEnumerator PostJson(
        string endpoint,
        string jsonData,
        System.Action<string> onSuccess)
    {
        byte[] bodyRaw =
            System.Text.Encoding.UTF8.GetBytes(
                jsonData);

        UnityWebRequest request =
            new UnityWebRequest(
                baseUrl + endpoint,
                "POST");

        request.uploadHandler =
            new UploadHandlerRaw(bodyRaw);

        request.downloadHandler =
            new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json");

        yield return request.SendWebRequest();

        if(request.result ==
            UnityWebRequest.Result.Success)
        {
            onSuccess?.Invoke(
                request.downloadHandler.text);
        }
        else
        {
            Debug.LogError(
                request.error);
        }
    }
}