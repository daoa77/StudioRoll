using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class LightQuestHomeMenuRepair
{
    const string Key = "LQ.Home.StudioRoll.v3";
    static LightQuestHomeMenuRepair() { EditorApplication.delayCall += AutoApply; }
    static void AutoApply()
    {
        if (Application.isBatchMode || SessionState.GetBool(Key, false)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += AutoApply; return; }
        if (Object.FindObjectOfType<LightQuestManager>() == null) return;
        Apply(); SessionState.SetBool(Key, true);
    }
    [MenuItem("LightQuest/Terapkan Menu Studio Roll")]
    [MenuItem("LightQuest/Terapkan Menu Utama Hanya Mulai")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var manager = Object.FindObjectOfType<LightQuestManager>();
        if (manager == null || manager.panels == null || manager.panels.Length == 0) return;
        // Update existing return buttons so the level selector is never reopened.
        foreach (var page in manager.panels)
        {
            if (page == null) continue;
            foreach (var button in page.GetComponentsInChildren<Button>(true))
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                    if (button.onClick.GetPersistentTarget(i) == manager && button.onClick.GetPersistentMethodName(i) == "ShowPanel")
                    {
                        var serialized = new SerializedObject(button);
                        var argument = serialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls").GetArrayElementAtIndex(i).FindPropertyRelative("m_Arguments.m_IntArgument");
                        if (argument.intValue != 25 && argument.intValue != 27) continue;
                        UnityEventTools.RegisterIntPersistentListener(button.onClick, i, manager.ShowPanel, 1);
                        var text = button.GetComponentInChildren<Text>(true);
                        if (text != null && text.text == "PILIH LEVEL") text.text = "MENU UTAMA";
                        EditorUtility.SetDirty(button);
                    }
        }
        if (manager.panels.Length > 24 && manager.panels[24] != null) {
            var selector = manager.panels[24].transform;
            for (int i = selector.childCount - 1; i >= 0; i--) Undo.DestroyObjectImmediate(selector.GetChild(i).gameObject);
            selector.gameObject.SetActive(false);
        }
        var panel = manager.panels[0].transform;
        Undo.RegisterFullObjectHierarchyUndo(panel.gameObject, "Rapikan menu utama");
        for (int i = panel.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(panel.GetChild(i).gameObject);
        LightQuestAutoBuilder.ImportArt();
        LightQuestStudioRollMenu.Build(manager, panel);
        if(manager.volumeSettingsButton != null) manager.volumeSettingsButton.gameObject.SetActive(!panel.gameObject.activeSelf);
        EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
        Debug.Log("Menu utama diperbarui: Mulai langsung membuka ular tangga. Simpan scene untuk mempertahankan perubahan.");
    }
}
