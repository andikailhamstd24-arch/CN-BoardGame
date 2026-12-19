using System;
using UnityEditor;
using UnityEngine;

/// <summary>Single entry point in the Unity main menu for all versioned scene upgrades.</summary>
public static class CranialProjectUpdater
{
    public const int LatestUiRevision = 6;
    [MenuItem("Cranial Lens/Terapkan Semua Pembaruan", false, 0)]
    public static void ApplyAll()
    {
        try
        {
            EditorUtility.DisplayProgressBar("Cranial Lens", "Menerapkan pembaruan scene dan referensi...", .3f);
            CranialMainMenuInstaller.Install();
            var nav = UnityEngine.Object.FindFirstObjectByType<CranialNavigation>();
            if (nav == null || nav.uiRevision < LatestUiRevision) return; // Save/open cancelled: do not report success.
            Selection.activeGameObject = nav.gameObject;
            Debug.Log("Cranial Lens: semua pembaruan terpasang. Scene awal: MainMenu. Revisi UI " + nav.uiRevision);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Pembaruan belum selesai", error.Message + "\nLihat Console untuk detail.", "OK");
            if (Application.isBatchMode) throw;
        }
        finally { EditorUtility.ClearProgressBar(); }
    }
    [MenuItem("Cranial Lens/Terapkan Semua Pembaruan", true)]
    static bool CanApply() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
}
