using UnityEngine;

/// <summary>
/// Menyesuaikan RectTransform agar berada di dalam safe area perangkat,
/// sehingga UI tidak tertutup notch, punch-hole, maupun gesture bar.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect lastSafeArea;
    private ScreenOrientation lastOrientation;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        // Safe area bisa berubah saat rotasi layar atau munculnya system UI.
        if (Screen.safeArea != lastSafeArea ||
            Screen.orientation != lastOrientation)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        lastSafeArea = Screen.safeArea;
        lastOrientation = Screen.orientation;

        Vector2 anchorMin = lastSafeArea.position;
        Vector2 anchorMax = lastSafeArea.position + lastSafeArea.size;

        // Konversi dari piksel ke nilai anchor (0 - 1)
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;

        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Debug.Log(
            $"[SafeArea] Applied: {lastSafeArea} | Screen: {Screen.width}x{Screen.height}"
        );
    }
}