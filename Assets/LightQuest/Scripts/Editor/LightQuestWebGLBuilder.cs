using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

public static class LightQuestWebGLBuilder
{
    [MenuItem("LightQuest/Build WebGL untuk itch.io")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("Hentikan Play Mode sebelum build."); return; }
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new InvalidOperationException("Pasang WebGL Build Support untuk Unity 2022.3.62f3.");
        Configure();
        CreateGameScene();
        string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../StudioRoll-WebGL"));
        string[] args = Environment.GetCommandLineArgs();
        for (int i=0;i<args.Length-1;i++) if (args[i]=="-studioRollOutput") output=Path.GetFullPath(args[i+1]);
        Directory.CreateDirectory(output);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[]{"Assets/Scenes/StudioRollWebGL.unity"},
            locationPathName = output, target = BuildTarget.WebGL, options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("WebGL build: "+report.summary.result);
        File.WriteAllText(Path.Combine(output,"build-info.json"),
            "{\"unity\":\"2022.3.62f3\",\"game\":\"Studio Roll\",\"players\":2,\"build\":\"WebGL\"}");
        Debug.Log("STUDIO_ROLL_WEBGL_BUILD_OK: "+output+"; bytes="+report.summary.totalSize);
    }
    static void Configure()
    {
        PlayerSettings.productName="Studio Roll";
        PlayerSettings.companyName="Studio Roll";
        PlayerSettings.defaultWebScreenWidth=1280;PlayerSettings.defaultWebScreenHeight=720;
        PlayerSettings.runInBackground=true;
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.dataCaching=true;
        PlayerSettings.WebGL.threadsSupport=false;
        PlayerSettings.WebGL.initialMemorySize=256;
        PlayerSettings.WebGL.maximumMemorySize=1024;
        PlayerSettings.WebGL.exceptionSupport=WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.nameFilesAsHashes=false;
        PlayerSettings.WebGL.template="PROJECT:StudioRoll";
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL,ManagedStrippingLevel.Low);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL,ScriptingImplementation.IL2CPP);
        AssetDatabase.SaveAssets();
    }
    static RectTransform Rect(string name,Transform parent)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        return r;
    }
    static void CreateGameScene()
    {
        // Dedicated web scene: only the current menu, two-player board and audio UI.
        // The desktop scene and its historical learning panels remain untouched.
        LightQuestAutoBuilder.ImportArt();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var manager=new GameObject("LightQuestManager").AddComponent<LightQuestManager>();
        manager.videos=new VideoPlayer[0];manager.videoStatus=new Text[0];
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";
        camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color32(21,37,59,255);
        camera.gameObject.AddComponent<AudioListener>();
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var canvas=new GameObject("StudioRollCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        var frame=Rect("LandscapeFrame",canvas.transform);
        frame.anchorMin=frame.anchorMax=frame.pivot=new Vector2(.5f,.5f);
        frame.sizeDelta=new Vector2(1920,1080);frame.anchoredPosition=Vector2.zero;
        frame.gameObject.AddComponent<LightQuestCanvasFit>();manager.contentFrame=frame;
        manager.panels=new GameObject[27];
        for (int i=0;i<27;i++) {
            var panel=Rect("Panel"+(i+1).ToString("00"),frame);manager.panels[i]=panel.gameObject;
            if (i==0) LightQuestStudioRollMenu.Build(manager,panel);
            if (i==25) {
                LightQuestSnakeBuilder.Build(panel,manager);
                var back=Rect("Button_KEMBALI",panel);var image=back.gameObject.AddComponent<Image>();
                var button=back.gameObject.AddComponent<Button>();button.targetGraphic=image;
                UnityEventTools.AddIntPersistentListener(button.onClick,manager.ShowPanel,1);
                LightQuestGameButtons.SkinBack(button);
            }
            panel.gameObject.SetActive(i==0);
        }
        LightQuestSoundBuilder.Apply(manager);LightQuestVolumeBuilder.Apply(manager);LightQuestBgmBuilder.Apply(manager);
        Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,"Assets/Scenes/StudioRollWebGL.unity");
        AssetDatabase.SaveAssets();
        LightQuestSnakeValidation.ValidateWebScene(manager);
    }
}
