using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class LightQuestGameButtons
{
    const string Version = "LQ.GameButtons.FinishHome.v4.LegacyButtonNames";
    const string Root = "Assets/LightQuest/Art/StudioRoll/";
    static LightQuestGameButtons() { EditorApplication.delayCall += AutoApply; }
    static void AutoApply()
    {
        if (Application.isBatchMode || SessionState.GetBool(Version, false)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += AutoApply; return; }
        var manager = Object.FindObjectOfType<LightQuestManager>();
        if (manager == null) return;
        Apply();
        SessionState.SetBool(Version, true);
    }
    [MenuItem("LightQuest/Terapkan Tombol Hasil Permainan")]
    [MenuItem("LightQuest/Terapkan Tombol Kembali dan Ulangi")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var manager = Object.FindObjectOfType<LightQuestManager>();
        if (manager == null || manager.panels == null || manager.panels.Length < 26 || manager.panels[25] == null) return;
        LightQuestAutoBuilder.ImportArt();
        var panel = manager.panels[25];
        Undo.RegisterFullObjectHierarchyUndo(panel, "Ganti asset tombol permainan");
        // Only direct board controls; popup buttons keep their own artwork.
        foreach (Transform child in panel.transform)
        {
            var button = child.GetComponent<Button>();
            if (button == null) continue;
            if (child.name.Contains("KEMBALI")) SkinBack(button);

        }
        var oldRestart = panel.transform.Find("Button_ULANGI PERMAINAN");
        if (oldRestart != null) Undo.DestroyObjectImmediate(oldRestart.gameObject);
        var game = panel.GetComponent<LightQuestSnakeGame>();
        if (game != null && game.finishPopup != null)
        {
            foreach (var button in game.finishPopup.GetComponentsInChildren<Button>(true))
                if (button.name == "Button_MAIN LAGI" || button.name == "Button_ULANGI PERMAINAN")
                {
                    SkinRestart(button);
                    button.name = "Button_ULANGI PERMAINAN";
                }
                else if (IsMenuButton(button))
                {
                    SkinMenu(button);
                    button.name = "Button_MENU UTAMA";
                }
        }
        EditorSceneManager.MarkSceneDirty(panel.scene);
        Debug.Log("Asset Kembali dan Ulangi Permainan diperbarui. Simpan scene.");
    }
    public static void SkinBack(Button button) { Skin(button, "tombol_kembali", 80); }
    public static void SkinRestart(Button button) { Skin(button, "tombol_ulangi_permainan", 470, 830, 110); }
    static bool IsMenuButton(Button button)
    {
        if (button.name == "Button_MENU UTAMA" || button.name == "Button_PILIH LEVEL") return true;
        foreach (var text in button.GetComponentsInChildren<Text>(true))
            if (text.text.Trim().ToUpperInvariant() == "MENU UTAMA") return true;
        return false;
    }
    public static void SkinMenu(Button button)
    {
        const string path = Root + "tombol_menu_utama.png";
        int width, height;
        var uv = LightQuestTransportArt.MainFigureBounds(path, out width, out height);
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null) { Debug.LogError("Asset Menu Utama tidak ditemukan."); return; }
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(1010, -830);
        rect.sizeDelta = new Vector2(440, 110);
        var image = button.GetComponent<Image>();
        image.color = Color.clear;
        image.raycastTarget = false;
        foreach (var text in button.GetComponentsInChildren<Text>(true)) text.text = "";
        var previous = rect.Find("MenuUtamaArt");
        if (previous != null) Object.DestroyImmediate(previous.gameObject);
        var art = new GameObject("MenuUtamaArt", typeof(RectTransform)).GetComponent<RectTransform>();
        art.SetParent(rect, false);
        art.anchorMin = art.anchorMax = art.pivot = new Vector2(.5f, .5f);
        art.anchoredPosition = Vector2.zero;
        float sw = uv.width * width, sh = uv.height * height;
        float scale = Mathf.Min(440 / sw, 110 / sh);
        art.sizeDelta = new Vector2(sw * scale, sh * scale);
        var raw = art.gameObject.AddComponent<RawImage>();
        raw.texture = texture;
        raw.uvRect = uv;
        raw.raycastTarget = true;
        button.targetGraphic = raw;
        button.transition = Selectable.Transition.None;
        EditorUtility.SetDirty(button);
        EditorUtility.SetDirty(image);
        EditorUtility.SetDirty(rect);
    }
    static void Skin(Button button, string file, float x, float y = 960, float height = 96)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + file + ".png");
        if (sprite == null) { Debug.LogError("Asset tombol tidak ditemukan: " + file); return; }
        var image = button.GetComponent<Image>();
        image.sprite = sprite;
        image.overrideSprite = null;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = true;
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        foreach (var text in button.GetComponentsInChildren<Text>(true)) text.text = "";
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(height * sprite.rect.width / sprite.rect.height, height);
        EditorUtility.SetDirty(button);
        EditorUtility.SetDirty(image);
        EditorUtility.SetDirty(rect);
    }
}
