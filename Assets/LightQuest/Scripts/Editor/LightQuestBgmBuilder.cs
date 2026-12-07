using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LightQuestBgmBuilder
{
    const string ClipPath="Assets/LightQuest/Audio/Resources/LightQuestBGM.wav";
    const string Version="LQ.BGM.v1";
    [InitializeOnLoadMethod]
    static void Initialize() {EditorApplication.delayCall+=AutoApply;}
    static void AutoApply() {
        if(Application.isBatchMode || SessionState.GetBool(Version,false)) return;
        if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) {EditorApplication.delayCall+=AutoApply;return;}
        if(Object.FindObjectOfType<LightQuestManager>()==null) return;
        SessionState.SetBool(Version,true);ApplyToScene();
    }
    [MenuItem("LightQuest/Pasang BGM")]
    public static void ApplyToScene() {
        if(EditorApplication.isPlayingOrWillChangePlaymode) {Debug.LogWarning("Hentikan Play Mode sebelum memasang BGM.");return;}
        var manager=Object.FindObjectOfType<LightQuestManager>();if(manager==null) return;
        bool wasDirty=manager.gameObject.scene.isDirty;Apply(manager);
        EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        if(!wasDirty && manager.gameObject.scene.path=="Assets/Scenes/LightQuest.unity") EditorSceneManager.SaveScene(manager.gameObject.scene);
        Debug.Log("LightQuest: BGM Inquietude dipasang, loop, volume awal 18%, terhubung ke tombol suara.");
    }
    public static void Apply(LightQuestManager manager) {
        var importer=AssetImporter.GetAtPath(ClipPath) as AudioImporter;
        if(importer==null) {Debug.LogError("BGM belum diimpor: "+ClipPath);return;}
        var sample=importer.defaultSampleSettings;
        bool changed=sample.loadType!=AudioClipLoadType.Streaming || sample.compressionFormat!=AudioCompressionFormat.Vorbis || Mathf.Abs(sample.quality-.65f)>.001f || importer.forceToMono || sample.preloadAudioData || !importer.loadInBackground;
        sample.loadType=AudioClipLoadType.Streaming;sample.compressionFormat=AudioCompressionFormat.Vorbis;sample.quality=.65f;sample.preloadAudioData=false;
        importer.defaultSampleSettings=sample;importer.forceToMono=false;importer.loadInBackground=true;
        if(changed) importer.SaveAndReimport();
        Undo.RecordObject(manager,"Pasang BGM");
        manager.backgroundMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(ClipPath);
        if(manager.bgmSource==null) manager.bgmSource=Undo.AddComponent<AudioSource>(manager.gameObject);
        var source=manager.bgmSource;Undo.RecordObject(source,"Atur BGM");
        source.clip=manager.backgroundMusic;source.loop=true;source.playOnAwake=false;source.spatialBlend=0;source.volume=manager.backgroundMusicVolume;source.mute=PlayerPrefs.GetInt("LQ.Muted",0)==1;
        EditorUtility.SetDirty(manager);EditorUtility.SetDirty(source);
    }
}
