using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

public static class LightQuestVolumeBuilder
{
    const string Version="LQ.VolumeUI.v4.FixedRoundHandles";
    const string Root="Assets/LightQuest/Art/UI_Setting/";
    [InitializeOnLoadMethod]
    static void Initialize() {EditorApplication.delayCall+=AutoApply;}
    static void AutoApply() {
        if(Application.isBatchMode || SessionState.GetBool(Version,false)) return;
        if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) {EditorApplication.delayCall+=AutoApply;return;}
        if(Object.FindObjectOfType<LightQuestManager>()==null) return;
        SessionState.SetBool(Version,true);ApplyToScene();
    }
    [MenuItem("LightQuest/Pasang UI Pengaturan Volume")]
    [MenuItem("LightQuest/Terapkan Asset UI Setting")]
    public static void ApplyToScene() {
        if(EditorApplication.isPlayingOrWillChangePlaymode) {Debug.LogWarning("Hentikan Play Mode sebelum memasang UI pengaturan.");return;}
        var manager=Object.FindObjectOfType<LightQuestManager>();if(manager==null || manager.contentFrame==null) return;
        bool wasDirty=manager.gameObject.scene.isDirty;
        LightQuestAutoBuilder.ImportArt();Apply(manager);EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        if(!wasDirty && manager.gameObject.scene.path=="Assets/Scenes/LightQuest.unity") EditorSceneManager.SaveScene(manager.gameObject.scene);
    }
    public static void Apply(LightQuestManager manager) {
        Undo.RecordObject(manager,"Pasang asset UI setting");
        if(manager.musicVolumePanel!=null) Undo.DestroyObjectImmediate(manager.musicVolumePanel);
        if(manager.volumeSettingsButton!=null) Undo.DestroyObjectImmediate(manager.volumeSettingsButton.gameObject);
        manager.volumeSettingsButton=Hook(Art(manager.contentFrame,"logo_setting",1644,28,96,96),manager.ToggleMusicVolumePanel);
        manager.volumeSettingsButton.name="SettingsButton";
        manager.volumeSettingsButton.gameObject.SetActive(manager.panels == null || manager.panels.Length == 0 || manager.panels[0] == null || !manager.panels[0].activeSelf);
        var modal=Box(manager.contentFrame,"AudioSettingsPanel",0,0,1920,1080,new Color(0,0,.03f,.64f));
        manager.musicVolumePanel=modal.gameObject;
        Art(modal.transform,"panel_setting",400,260,1120,600);
        Art(modal.transform,"TittlePanel_setting",595,165,730,180);
        Hook(Art(modal.transform,"ikonX_setting",1400,230,110,110),manager.ToggleMusicVolumePanel).name="CloseSettings";
        Art(modal.transform,"ikonBGM_setting",475,428,250,104);
        Art(modal.transform,"ikonSFX_setting",475,598,250,104);
        manager.musicVolumeSlider=VolumeSlider(modal.transform,"MusicVolumeSlider",780,430,PlayerPrefs.GetFloat("LQ.MusicVolume",manager.backgroundMusicVolume),manager.SetMusicVolume);
        manager.sfxVolumeSlider=VolumeSlider(modal.transform,"SfxVolumeSlider",780,600,PlayerPrefs.GetFloat("LQ.SfxVolume",manager.soundEffectsVolume),manager.SetSfxVolume);
        Art(modal.transform,"indikatorPersen_setting",1320,443,145,74);
        Art(modal.transform,"indikatorPersen_setting",1320,613,145,74);
        manager.musicVolumeLabel=Label(modal.transform,Mathf.RoundToInt(manager.musicVolumeSlider.value*100)+"%",1320,443,145,74);
        manager.sfxVolumeLabel=Label(modal.transform,Mathf.RoundToInt(manager.sfxVolumeSlider.value*100)+"%",1320,613,145,74);
        if(manager.soundIcon!=null) {
            var context=manager.soundIcon.GetComponent<LightQuestSoundContext>();if(context==null) context=Undo.AddComponent<LightQuestSoundContext>(manager.soundIcon.gameObject);
            context.manager=manager;EditorUtility.SetDirty(context);
        }
        modal.gameObject.SetActive(false);EditorUtility.SetDirty(manager);
    }
    static Slider VolumeSlider(Transform parent,string name,float x,float y,float value,UnityAction<float> changed) {
        var root=Box(parent,name,x,y,520,100,Color.clear);
        var slider=root.gameObject.AddComponent<Slider>();slider.minValue=0;slider.maxValue=1;slider.wholeNumbers=false;slider.direction=Slider.Direction.LeftToRight;
        Art(root.transform,"slideBarBiru_setting",0,19,520,62);
        var fillArea=Rect(root.transform,"FillArea",7,23,506,54);
        var mask=Rect(fillArea,"FillMask",0,0,506,54);Stretch(mask);mask.gameObject.AddComponent<RectMask2D>();
        Art(mask,"slideBarKuning_setting",0,0,506,54);
        var handleArea=Rect(root.transform,"HandleArea",40,0,440,100);
        // Slider stretches its handleRect in Y. Only this empty wrapper stretches;
        // the artwork stays centered at its own fixed aspect-preserving size.
        var handleSlot=Rect(handleArea,"HandleSlot",0,0,74,0);
        handleSlot.pivot=new Vector2(.5f,.5f);
        var handle=Art(handleSlot,"SlideBarBulat_setting",0,0,74,74);
        handle.rectTransform.anchorMin=handle.rectTransform.anchorMax=handle.rectTransform.pivot=new Vector2(.5f,.5f);handle.rectTransform.anchoredPosition=Vector2.zero;handle.raycastTarget=true;
        slider.fillRect=mask;slider.handleRect=handleSlot;slider.targetGraphic=handle;slider.transition=Selectable.Transition.None;
        slider.value=Mathf.Clamp01(value);UnityEventTools.AddPersistentListener<float>(slider.onValueChanged,changed);
        EditorUtility.SetDirty(slider);return slider;
    }
    static void Stretch(RectTransform rect) {rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
    static RawImage Art(Transform parent,string file,float x,float y,float w,float h) {
        // Exclude faint extraction haze so visible art, not semitransparent noise,
        // determines alignment and proportions.
        int width,height;var uv=LightQuestTransportArt.MainFigureBounds(Root+file+".png",out width,out height,200);
        float sw=uv.width*width,sh=uv.height*height,scale=Mathf.Min(w/sw,h/sh);
        var rect=Rect(parent,file,x+(w-sw*scale)*.5f,y+(h-sh*scale)*.5f,sw*scale,sh*scale);
        var raw=rect.gameObject.AddComponent<RawImage>();raw.texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+file+".png");raw.uvRect=uv;raw.raycastTarget=false;return raw;
    }
    static Button Hook(Graphic graphic,UnityAction<int> callback) {
        graphic.raycastTarget=true;var button=graphic.gameObject.AddComponent<Button>();button.targetGraphic=graphic;button.transition=Selectable.Transition.None;
        UnityEventTools.AddIntPersistentListener(button.onClick,callback,0);return button;
    }
    static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h) {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    static Image Box(Transform parent,string name,float x,float y,float w,float h,Color color) {var image=Rect(parent,name,x,y,w,h).gameObject.AddComponent<Image>();image.color=color;return image;}
    static Text Label(Transform parent,string value,float x,float y,float w,float h) {
        var text=Rect(parent,"Percent",x,y,w,h).gameObject.AddComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.text=value;text.fontSize=38;text.fontStyle=FontStyle.Bold;text.color=Color.white;text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;return text;
    }
}
