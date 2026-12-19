using UnityEngine;

/// <summary>Fit the landscape reference inside the available safe area, without stretching.</summary>
[ExecuteAlways, RequireComponent(typeof(RectTransform))]
public class CranialDesignFit : MonoBehaviour
{
    void LateUpdate()
    {
        var r = (RectTransform)transform;
        var parent = r.parent as RectTransform;
        if (parent == null) return;
        float scale = Mathf.Min(parent.rect.width / 1920f, parent.rect.height / 1080f);
        if (scale > 0) r.localScale = Vector3.one * scale;
    }
}
