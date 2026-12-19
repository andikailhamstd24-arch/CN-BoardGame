using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CranialLearningCardView : MonoBehaviour
{
    public CranialLearnGallery gallery;
    public int slot;
    public TMP_Text title, viewLabel, number, function;
    public RawImage brain;
    public void Open() { gallery.OpenDetail(slot); }
    public void Display(CranialLearningEntry entry, int index, Texture2D texture)
    {
        title.text = entry.title; number.text = index.ToString("00");
        viewLabel.text = entry.contentAvailable ? entry.viewLabel : "Belum tersinkron";
        function.text = entry.contentAvailable ? "<b>Fungsi:</b> " + entry.function : "Materi belum tersinkron dari Figma.";
        brain.texture = texture; brain.gameObject.SetActive(texture != null);
        if (texture != null) CranialLearnGallery.FitImage(brain, texture, new Vector2(220, 145));
    }
}
