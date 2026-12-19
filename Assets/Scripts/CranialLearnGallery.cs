using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class CranialLearningEntry
{
    public int nerveNumber;
    public string title, viewLabel, function, source;
    public int imageIndex;
    public bool contentAvailable;
}
[Serializable]
public class CranialLearningCatalog { public CranialLearningEntry[] entries; }

public class CranialLearnGallery : MonoBehaviour
{
    public TextAsset catalogJson;
    public Texture2D[] brainTextures;
    public CranialLearningCardView[] cards;
    public Button previousButton, nextButton;
    public TMP_Text pageLabel;
    public GameObject detailRoot;
    public TMP_Text detailTitle, detailText;
    public RawImage detailImage;
    CranialLearningEntry[] entries;
    public int PageIndex { get; private set; }
    public int EntryCount { get { EnsureCatalog(); return entries.Length; } }
    public int PageCount => Mathf.CeilToInt(EntryCount / 4f);
    public int AvailableCount
    {
        get { EnsureCatalog(); int count = 0; foreach (var entry in entries) if (entry.contentAvailable) count++; return count; }
    }
    void EnsureCatalog()
    {
        if (entries != null) return;
        entries = catalogJson != null ? JsonUtility.FromJson<CranialLearningCatalog>(catalogJson.text)?.entries : null;
        if (entries == null) entries = Array.Empty<CranialLearningEntry>();
    }
    public void ShowFirstPage() { PageIndex = 0; CloseDetail(); Refresh(); }
    public void NextPage() { PageIndex = Mathf.Min(PageIndex + 1, Mathf.Max(0, PageCount - 1)); Refresh(); }
    public void PreviousPage() { PageIndex = Mathf.Max(PageIndex - 1, 0); Refresh(); }
    void Refresh()
    {
        EnsureCatalog(); CloseDetail();
        for (int slot = 0; slot < cards.Length; slot++)
        {
            int index = PageIndex * 4 + slot;
            cards[slot].gameObject.SetActive(index < entries.Length);
            if (index < entries.Length) cards[slot].Display(entries[index], index + 1, TextureFor(entries[index]));
        }
        previousButton.interactable = PageIndex > 0;
        nextButton.interactable = PageIndex + 1 < PageCount;
        pageLabel.text = $"Halaman {PageIndex + 1} / {Mathf.Max(1, PageCount)}";
    }
    Texture2D TextureFor(CranialLearningEntry entry) => entry.contentAvailable && entry.imageIndex >= 0 && entry.imageIndex < brainTextures.Length ? brainTextures[entry.imageIndex] : null;
    public void OpenDetail(int slot)
    {
        EnsureCatalog(); int index = PageIndex * 4 + slot;
        if (index < 0 || index >= entries.Length) return;
        var entry = entries[index]; detailTitle.text = entry.title;
        detailText.text = entry.contentAvailable ? "Fungsi\n\n" + entry.function : "Materi kartu ini belum tersinkron dari Figma.\n\nKonten tidak diganti dengan tebakan.";
        var texture = TextureFor(entry); detailImage.texture = texture; detailImage.gameObject.SetActive(texture != null);
        if (texture != null) FitImage(detailImage, texture, new Vector2(500, 330));
        detailRoot.SetActive(true);
    }
    public void CloseDetail() { if (detailRoot != null) detailRoot.SetActive(false); }
    public static void FitImage(RawImage image, Texture texture, Vector2 bounds)
    {
        float ratio = (float)texture.width / texture.height;
        image.rectTransform.sizeDelta = ratio > bounds.x / bounds.y ? new Vector2(bounds.x, bounds.x / ratio) : new Vector2(bounds.y * ratio, bounds.y);
    }
}
