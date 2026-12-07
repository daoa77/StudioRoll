using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

public static class LightQuestSoundBuilder
{
    const string OnPath="Assets/LightQuest/Art/Ikon/Suara nyala.png";
    const string OffPath="Assets/LightQuest/Art/Ikon/Silent Suara.png";
    const string Version="LQ.SoundIcon.v1";
    [InitializeOnLoadMethod]
    static void Initialize() {EditorApplication.delayCall+=AutoApply;}
    static void AutoApply() {
        if(Application.isBatchMode || SessionState.GetBool(Version,false)) return;
        if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) {EditorApplication.delayCall+=AutoApply;return;}
        var manager=Object.FindObjectOfType<LightQuestManager>();
        if(manager==null || manager.contentFrame==null) return;
        SessionState.SetBool(Version,true);ApplyToScene();
    }
    [MenuItem("LightQuest/Ganti Tombol Suara dengan Ikon")]
    public static void ApplyToScene() {
        if(EditorApplication.isPlayingOrWillChangePlaymode) {Debug.LogWarning("Hentikan Play Mode sebelum memperbarui tombol suara.");return;}
        var manager=Object.FindObjectOfType<LightQuestManager>();if(manager==null || manager.contentFrame==null) return;
        bool dirtyBefore=manager.gameObject.scene.isDirty;
        Apply(manager);EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        if(!dirtyBefore && manager.gameObject.scene.path=="Assets/Scenes/LightQuest.unity") EditorSceneManager.SaveScene(manager.gameObject.scene);
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        Debug.Log("LightQuest: tombol suara memakai ikon Suara nyala / Silent Suara.");
    }
    public static void Apply(LightQuestManager manager) {
        Button button=null;
        if(manager.soundIcon!=null) button=manager.soundIcon.GetComponent<Button>();
        if(button==null && manager.soundLabel!=null) button=manager.soundLabel.GetComponentInParent<Button>();
        if(button==null) {
            var rect=new GameObject("SoundToggle",typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(manager.contentFrame,false);
            button=rect.gameObject.AddComponent<Button>();
            UnityEventTools.AddIntPersistentListener(button.onClick,manager.ToggleSound,0);
        }
        Undo.RecordObject(manager,"Replace sound button");Undo.RecordObject(button,"Replace sound button");
        foreach(var text in button.GetComponentsInChildren<Text>(true)) Undo.DestroyObjectImmediate(text.gameObject);
        var oldImage=button.GetComponent<Image>();if(oldImage!=null) Undo.DestroyObjectImmediate(oldImage);
        var raw=button.GetComponent<RawImage>();if(raw==null) raw=Undo.AddComponent<RawImage>(button.gameObject);
        var r=button.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=r.pivot=new Vector2(1,1);r.anchoredPosition=new Vector2(-60,-28);r.sizeDelta=new Vector2(96,96);r.localScale=Vector3.one;
        button.name="SoundToggle";button.targetGraphic=raw;button.transition=Selectable.Transition.None;raw.raycastTarget=true;raw.color=Color.white;
        manager.soundLabel=null;manager.soundIcon=raw;
        manager.soundOnTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(OnPath);
        manager.soundOffTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(OffPath);
        int width,height;
        manager.soundOnUv=LightQuestTransportArt.MainFigureBounds(OnPath,out width,out height);
        manager.soundOffUv=LightQuestTransportArt.MainFigureBounds(OffPath,out width,out height);
        bool muted=PlayerPrefs.GetInt("LQ.Muted",0)==1;
        raw.texture=muted?manager.soundOffTexture:manager.soundOnTexture;raw.uvRect=muted?manager.soundOffUv:manager.soundOnUv;
        r.SetAsLastSibling();EditorUtility.SetDirty(manager);EditorUtility.SetDirty(button);EditorUtility.SetDirty(raw);
    }
}
