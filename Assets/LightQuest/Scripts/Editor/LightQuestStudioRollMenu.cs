using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;

public static class LightQuestStudioRollMenu
{
    const string Root = "Assets/LightQuest/Art/StudioRoll/";
    // Source layout is 1672 x 941; fit it uniformly into the 1920 x 1080 frame.
    const float Scale = 1080f / 941f;
    const float Left = (1920f - 1672f * Scale) * .5f;
    public static void Build(LightQuestManager manager, Transform panel)
    {
        Art(panel, "background_studio", 0, 0, 1672, 941);
        Art(panel, "logo_studio_roll", 280, 90, 726, 333);
        Link(Art(panel, "tombol_start", 339, 439, 613, 203), manager.ShowPanel, 26);
        Link(Art(panel, "tombol_pengaturan", 350, 631, 594, 177), manager.ToggleMusicVolumePanel, 0);
    }
    static Image Art(Transform parent, string file, float x, float y, float width, float height)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + file + ".png");
        var rect = new GameObject(file, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(Left + x * Scale, -y * Scale);
        rect.sizeDelta = new Vector2(width * Scale, height * Scale);
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (sprite == null) Debug.LogError("Studio Roll: asset belum diimpor: " + file);
        return image;
    }
    static void Link(Image image, UnityAction<int> action, int destination)
    {
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        UnityEventTools.AddIntPersistentListener(button.onClick, action, destination);
    }
}
