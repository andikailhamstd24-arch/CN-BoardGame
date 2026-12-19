using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Render actual UGUI components for visual review, never a runtime background asset.</summary>
public static class CranialUiPreviewCapture
{
    [MenuItem("Cranial Lens/Tahap 1/Capture UI Preview")]
    public static void Capture()
    {
        CranialMainMenuInstaller.Install();
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) throw new Exception("Capture requires a graphics device; omit -nographics.");
        var nav = UnityEngine.Object.FindFirstObjectByType<CranialNavigation>();
        var canvas = nav.GetComponent<Canvas>();
        var camera = Camera.main;
        var target = new RenderTexture(1920, 1080, 24);
        target.Create();
        var previousMode = canvas.renderMode; var previousCamera = canvas.worldCamera;
        var previousTarget = camera.targetTexture;
        try
        {
            camera.targetTexture = target;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Directory.CreateDirectory("Docs/UIReview");
            nav.ShowHome(); Save("01-Home", canvas, camera, target);
            nav.ShowGuidebook(); Save("02-Guidebook", canvas, camera, target);
            nav.ShowNames(); Save("03-Names", canvas, camera, target);
            nav.player1Input.text = "Player 1"; nav.ConfirmNames(); Save("03b-Names-Player2", canvas, camera, target);
            nav.player2Input.text = "Player 2"; nav.ConfirmNames(); Save("03c-Player", canvas, camera, target);
            nav.ShowCards(); nav.SelectSix(); Save("04-Cards", canvas, camera, target);
            nav.BeginPreview(); Save("05-Gameplay", canvas, camera, target);
            nav.PreviewResult(); Save("06-Result", canvas, camera, target);
            nav.ShowHome(); nav.OpenSettings(); Save("07-Settings", canvas, camera, target);
            nav.CloseSettings(); nav.AskExit(); Save("08-Exit", canvas, camera, target);
            nav.ShowLearn(); Save("09-Learn", canvas, camera, target);
            nav.learnGallery.OpenDetail(0); Save("10-Learn-Detail", canvas, camera, target);
            nav.learnGallery.CloseDetail(); nav.LearnNext(); Save("11-Learn-Pending", canvas, camera, target);
            Debug.Log("CRANIAL_UI_CAPTURE_OK");
        }
        finally
        {
            nav.ShowHome(); canvas.renderMode = previousMode; canvas.worldCamera = previousCamera;
            camera.targetTexture = previousTarget; target.Release(); UnityEngine.Object.DestroyImmediate(target);
        }
    }
    static void Save(string name, Canvas canvas, Camera camera, RenderTexture target)
    {
        Canvas.ForceUpdateCanvases();
        canvas.GetComponentInChildren<CranialDesignFit>(true).SendMessage("LateUpdate");
        Canvas.ForceUpdateCanvases();
        if (GraphicsSettings.currentRenderPipeline != null)
            RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = target });
        else camera.Render();
        var previous = RenderTexture.active; RenderTexture.active = target;
        var texture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); texture.Apply();
        File.WriteAllBytes("Docs/UIReview/" + name + ".png", texture.EncodeToPNG());
        RenderTexture.active = previous; UnityEngine.Object.DestroyImmediate(texture);
    }
    public static void RunBatch()
    {
        try { Capture(); CranialStageOneSmoke.RunBatch(); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
