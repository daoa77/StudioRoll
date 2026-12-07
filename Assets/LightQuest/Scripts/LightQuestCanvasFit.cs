using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public sealed class LightQuestCanvasFit : MonoBehaviour
{
    void OnEnable() { Fit(); }
    void LateUpdate() { Fit(); }
    void OnRectTransformDimensionsChange() { Fit(); }
    void Fit()
    {
        var frame = transform as RectTransform;
        var parent = frame != null ? frame.parent as RectTransform : null;
        if (parent == null) return;
        float scale = Mathf.Min(parent.rect.width / 1920f, parent.rect.height / 1080f);
        Vector3 target = new Vector3(scale, scale, 1f);
        if (frame.localScale != target) frame.localScale = target;
    }
}
