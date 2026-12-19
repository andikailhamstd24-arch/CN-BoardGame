using UnityEngine;
using UnityEngine.UI;

/// <summary>Code-native rounded UGUI surface; no page screenshot or generated bitmap.</summary>
[AddComponentMenu("Cranial Lens/Rounded Panel")]
[RequireComponent(typeof(CanvasRenderer))]
public class CranialRoundedPanel : MaskableGraphic
{
    public float radius = 24;
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect rect = GetPixelAdjustedRect();
        float r = Mathf.Clamp(radius, 0, Mathf.Min(rect.width, rect.height) * .5f);
        mesh.AddVert(rect.center, color, new Vector2(.5f, .5f));
        var corners = new[] {
            new Vector2(rect.xMax - r, rect.yMax - r), new Vector2(rect.xMin + r, rect.yMax - r),
            new Vector2(rect.xMin + r, rect.yMin + r), new Vector2(rect.xMax - r, rect.yMin + r)
        };
        const int segments = 8;
        for (int corner = 0; corner < 4; corner++)
            for (int step = 0; step <= segments; step++)
            {
                float angle = (corner * 90 + step * 90f / segments) * Mathf.Deg2Rad;
                Vector2 point = corners[corner] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
                mesh.AddVert(point, color, Vector2.zero);
            }
        int count = corners.Length * (segments + 1);
        for (int i = 0; i < count; i++) mesh.AddTriangle(0, (i + 1) % count + 1, i + 1);
    }
}
