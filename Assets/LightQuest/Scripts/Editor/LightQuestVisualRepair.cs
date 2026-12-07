using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LightQuestVisualRepair
{
    const string Version="LQ.VisualRepair.v19.BonusInsidePanel";
    [InitializeOnLoadMethod]
    static void Initialize() { EditorApplication.delayCall += AutoRepair; }
    static void AutoRepair() {
        if(Application.isBatchMode || !File.Exists("LightQuest.project") || SessionState.GetBool(Version,false)) return;
        if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.delayCall += AutoRepair;return; }
        SessionState.SetBool(Version,true);
        ApplySnakeGame();
    }
    [MenuItem("LightQuest/Perbaiki Kualitas Gambar dan Layout")]
    public static void Repair() { RepairInternal(false); }
    [MenuItem("LightQuest/Terapkan Kuis Ular Tangga")]
    [MenuItem("LightQuest/Terapkan Dua Pemain dan Bonus")]
    [MenuItem("LightQuest/Rapikan Panel Pilihan Bonus")]
    [MenuItem("LightQuest/Perbaiki Bentuk Ular dan Tangga")]
    [MenuItem("LightQuest/Rapikan UI Kuis dan Umpan Balik")]
    public static void ApplySnakeGame() { RepairInternal(true); }
    static void RepairInternal(bool quizOnly) {
        if(EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("LightQuest: hentikan Play Mode sebelum memperbaiki scene.");return; }
        LightQuestAutoBuilder.ImportArt();
        var manager=Object.FindObjectOfType<LightQuestManager>();
        if(manager!=null && manager.panels.Length==27) {
            bool previouslyDirty=manager.gameObject.scene.isDirty;
            LightQuestAutoBuilder.RestoreOriginalPages(manager,quizOnly);
            EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
            if(!previouslyDirty && manager.gameObject.scene.path=="Assets/Scenes/LightQuest.unity") EditorSceneManager.SaveScene(manager.gameObject.scene);
        }
        if(manager!=null && manager.contentFrame!=null && manager.contentFrame.GetComponent<LightQuestCanvasFit>()==null) {
            bool previouslyDirty=manager.gameObject.scene.isDirty;
            Undo.AddComponent<LightQuestCanvasFit>(manager.contentFrame.gameObject);
            EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
            if(!previouslyDirty && manager.gameObject.scene.path=="Assets/Scenes/LightQuest.unity") EditorSceneManager.SaveScene(manager.gameObject.scene);
        }
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        Debug.Log("LightQuest: gambar diimpor tanpa kompresi, resolusi asli dipertahankan sampai 4096px, layout 16:9 aktif di Edit Mode dan Play Mode.");
    }
}
