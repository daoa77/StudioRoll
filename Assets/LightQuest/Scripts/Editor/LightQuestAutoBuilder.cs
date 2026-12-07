using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

public static class LightQuestAutoBuilder
{
    const string Root="Assets/LightQuest/Art/";
    const string ScenePath="Assets/Scenes/LightQuest.unity";
    static LightQuestManager manager;
    static Font font;
    static Color Navy=new Color32(21,37,59,255), Blue=new Color32(40,89,153,255), Cyan=new Color32(201,242,247,255), Grey=new Color32(209,213,219,255);
    static readonly string[] Titles={"LightQuest","Capaian & Tujuan Pembelajaran","Profil Pengembang","Jelajahi Materi","Konsep Dasar Cahaya  1/2","Pengaruh Cahaya  2/2","Arah Cahaya  1/2","Jenis Arah Cahaya  2/2","Front Light","Side Light","Back Light","Cahaya Alami  1/2","Cahaya Buatan  2/2","Intensitas Cahaya  1/2","Kualitas Cahaya  2/2","Perbandingan Kualitas Cahaya","Hard Light","Semi Hard Light","Soft Light","Teknik Pencahayaan  1/2","Three-Point Lighting","Video Tata Letak Lampu","Teknik Pola Pencahayaan  1/2","Video Pola Pencahayaan","Pilih Level Permainan","Level 1 • Kuis","Level 2 • Studio Cahaya"};
    // One-based destinations: exactly the navigation requested in the brief.
    static readonly int[] Back={0,1,1,1,4,5,4,7,8,8,8,4,12,4,14,15,16,16,16,4,20,0,20,20,1,1,1};
    static readonly int[] Next={0,0,0,0,6,4,8,0,0,0,0,13,4,15,16,0,0,0,0,0,22,20,24,20,0,0,0};

    [InitializeOnLoadMethod]
    static void FirstImport() {
        EditorApplication.delayCall += () => {
            if(Application.isBatchMode || File.Exists(ScenePath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { FirstImport(); return; }
            // Only generate in this delivered project, never in an unrelated project
            // where the two scripts might later be copied.
            if(File.Exists("LightQuest.project")) BuildProject();
        };
    }

    [MenuItem("LightQuest/Bangun Proyek Lengkap")]
    public static void BuildProject()
    {
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ImportArt();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        manager=new GameObject("LightQuestManager").AddComponent<LightQuestManager>();
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.backgroundColor=Navy;camera.clearFlags=CameraClearFlags.SolidColor;camera.gameObject.AddComponent<AudioListener>();
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var canvas=new GameObject("LightQuestCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        // Inner reference frame stays 16:9 at every window aspect ratio.
        RectTransform frame=Rect("LandscapeFrame",canvas.transform,0,0,1920,1080);
        frame.anchorMin=frame.anchorMax=frame.pivot=new Vector2(.5f,.5f);frame.anchoredPosition=Vector2.zero;
        manager.contentFrame=frame;
        frame.gameObject.AddComponent<LightQuestCanvasFit>();
        manager.panels=new GameObject[27];manager.videos=new VideoPlayer[2];manager.videoStatus=new Text[2];
        for(int n=1;n<=27;n++) {
            RectTransform panel=Rect("Panel"+n.ToString("00")+"_"+Titles[n-1],frame,0,0,1920,1080);
            panel.anchorMin=Vector2.zero;panel.anchorMax=Vector2.one;panel.offsetMin=Vector2.zero;panel.offsetMax=Vector2.zero;
            panel.gameObject.AddComponent<Image>().color=Navy;manager.panels[n-1]=panel.gameObject;
            BuildPanel(n,panel);
            if(Back[n-1]>0) ConfigureBack(n,Button(panel,"<  KEMBALI",80,950,270,74,manager.ShowPanel,Back[n-1]));
            if(Next[n-1]>0) Button(panel,"LANJUT  >",1570,950,270,74,manager.ShowPanel,Next[n-1]);
            panel.gameObject.SetActive(n==1);
        }
        LightQuestSoundBuilder.Apply(manager);
        LightQuestVolumeBuilder.Apply(manager);
        LightQuestBgmBuilder.Apply(manager);
        PlayerSettings.companyName="LightQuest UNESA";PlayerSettings.productName="LightQuest";
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.runInBackground=true;PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets(); ValidateScene(); Debug.Log("LIGHTQUEST_BUILD_SCENE_OK: 27 panels saved with persistent button listeners.");
    }
    public static void ImportArt() {
        foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/LightQuest/Art"})) {
            var imp=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
            if(imp==null) continue;
            bool dirty=imp.textureType!=TextureImporterType.Sprite || imp.spriteImportMode!=SpriteImportMode.Single || imp.mipmapEnabled || imp.maxTextureSize!=4096 || imp.textureCompression!=TextureImporterCompression.Uncompressed || imp.filterMode!=FilterMode.Bilinear || imp.npotScale!=TextureImporterNPOTScale.None;
            imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.maxTextureSize=4096;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.filterMode=FilterMode.Bilinear;imp.npotScale=TextureImporterNPOTScale.None;
            foreach(string platform in new[]{"Standalone","Android","iPhone","WebGL"}) {
                var settings=imp.GetPlatformTextureSettings(platform);
                if(settings.overridden) { imp.ClearPlatformTextureSettings(platform);dirty=true; }
            }
            if(dirty) imp.SaveAndReimport();
        }
    }
    static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h) {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    static Image Box(Transform parent,float x,float y,float w,float h,Color color) {var r=Rect("Card",parent,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;return im;}
    static Text Label(Transform parent,string text,float x,float y,float w,float h,int size=32,Color? color=null,TextAnchor align=TextAnchor.UpperLeft) {
        var r=Rect("Text",parent,x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=text;t.fontSize=size;t.color=color??Color.white;t.alignment=align;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
    }
    static Image Art(Transform parent,string file,float x,float y,float w,float h,bool preserve=true) {
        var r=Rect(Path.GetFileNameWithoutExtension(file),parent,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+file+".png");im.preserveAspect=preserve;im.raycastTarget=false;if(im.sprite==null) Debug.LogError("Missing art: "+file);return im;
    }
    static Button Button(Transform parent,string text,float x,float y,float w,float h,UnityAction<int> action,int argument) {
        var im=Box(parent,x,y,w,h,Blue);im.name="Button_"+text;im.raycastTarget=true;var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;
        var colors=b.colors;colors.highlightedColor=new Color(.75f,.92f,1);colors.pressedColor=new Color(.5f,.8f,1);colors.disabledColor=Color.white;b.colors=colors;
        Label(im.transform,text,16,6,w-32,h-12,26,Color.white,TextAnchor.MiddleCenter);
        UnityEventTools.AddIntPersistentListener(b.onClick,action,argument);return b;
    }
    static void ImageLink(Transform parent,string file,float x,float y,float w,float h,int target) {
        if(file.StartsWith("Ikon/",StringComparison.Ordinal)) {
            // Icon PNGs contain large transparent margins. UV cropping preserves
            // the source file while fitting the visible artwork to the UI card.
            var source=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+file+".png");
            var readable=new Texture2D(2,2,TextureFormat.RGBA32,false);
            readable.LoadImage(File.ReadAllBytes(Root+file+".png"));
            Color32[] pixels=readable.GetPixels32();int left=readable.width,bottom=readable.height,right=-1,top=-1;
            for(int py=0;py<readable.height;py++) for(int px=0;px<readable.width;px++) if(pixels[py*readable.width+px].a>8) {left=Mathf.Min(left,px);right=Mathf.Max(right,px);bottom=Mathf.Min(bottom,py);top=Mathf.Max(top,py);}
            if(right<left) {left=bottom=0;right=readable.width-1;top=readable.height-1;}
            float cw=right-left+1,ch=top-bottom+1,scale=Mathf.Min(w/cw,h/ch);
            var r=Rect("Icon_"+Path.GetFileName(file),parent,x+(w-cw*scale)/2,y+(h-ch*scale)/2,cw*scale,ch*scale);
            var image=r.gameObject.AddComponent<RawImage>();image.texture=source;image.uvRect=new Rect(left/(float)readable.width,bottom/(float)readable.height,cw/readable.width,ch/readable.height);
            var button=r.gameObject.AddComponent<Button>();button.targetGraphic=image;UnityEventTools.AddIntPersistentListener(button.onClick,manager.ShowPanel,target);
            UnityEngine.Object.DestroyImmediate(readable);return;
        }
        var im=Art(parent,file,x,y,w,h);im.raycastTarget=true;var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;UnityEventTools.AddIntPersistentListener(b.onClick,manager.ShowPanel,target);
    }
    public static void RestoreOriginalPages(LightQuestManager target,bool quizOnly=false) {
        manager=target;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        foreach(int number in quizOnly?new[]{26}:new[]{1,2,3,4,8,16,17,25,26}) {
            Transform panel=target.panels[number-1].transform;
            for(int i=panel.childCount-1;i>=0;i--) {
                GameObject child=panel.GetChild(i).gameObject;
                // Preserve the existing back button and its persistent listener.
                if(child.GetComponent<Button>()!=null && child.name.Contains("KEMBALI")) continue;
                Undo.DestroyObjectImmediate(child);
            }
            BuildPanel(number,panel);
            // Back controls must remain above the restored artwork.
            foreach(Transform child in panel) if(child.GetComponent<Button>()!=null && child.name.Contains("KEMBALI")) {ConfigureBack(number,child.GetComponent<Button>());child.SetAsLastSibling();break;}
        }
    }
    static void ConfigureBack(int number,Button button) {
        if(number==26) { LightQuestGameButtons.SkinBack(button);return; }
        if(number!=8 && number!=25) return;
        var r=button.GetComponent<RectTransform>();r.anchoredPosition=new Vector2(39,-43);r.sizeDelta=new Vector2(140,140);
        button.GetComponent<Image>().color=Color.clear;
        var text=button.GetComponentInChildren<Text>(true);if(text!=null) text.text="";
    }
    static void Hotspot(Transform parent,string name,float x,float y,float w,float h,int target) {
        var button=Button(parent,"",x,y,w,h,manager.ShowPanel,target);
        button.name="Hotspot_"+name;button.GetComponent<Image>().color=Color.clear;
        var label=button.GetComponentInChildren<Text>();label.text="";
    }
    static void Heading(Transform p,int n,string subtitle) {Label(p,"LIGHTQUEST  /  BELAJAR FOTOGRAFI",80,38,1300,45,24,Cyan);Label(p,Titles[n-1],80,130,1760,110,56);Label(p,subtitle,80,252,1760,90,29,Cyan);}
    static void Slide(Transform p,string file) { Art(p,file,0,0,1920,1080,false); }
    static void BuildPanel(int n,Transform p) {
        switch(n) {
        case 1: LightQuestStudioRollMenu.Build(manager,p);break;
        case 2:
            Slide(p,"52");break;
        case 3:
            Slide(p,"Profil");break;
        case 4:
            Heading(p,n,"Pilih topik untuk mulai belajar.");
            string[] topic={"Konsep dasar Cahaya","Arah Cahaya","Jenis Cahaya","Intensitas","Teknik Pencahayaan"};
            string[] names={"Konsep Dasar Cahaya","Arah Cahaya","Jenis Cahaya","Intensitas dan\nKualitas Cahaya","Teknik Pencahayaan"};int[] targets={5,7,12,14,20};
            for(int i=0;i<5;i++) {float x=80+i*354;ImageLink(p,"Ikon/"+topic[i],x,350,330,500,targets[i]);} break;
        case 5:Slide(p,"51");break;
        case 6:Slide(p,"54");break;
        case 7:Slide(p,"55");break;
        case 8:
            Slide(p,"Reference/ArahCahaya");
            for(int i=0;i<3;i++) Hotspot(p,new[]{"Front","Side","Back"}[i],200+i*565,263,390,552,9+i);break;
        case 9:Slide(p,"61");break;case 10:Slide(p,"62");break;case 11:Slide(p,"63");break;
        case 12:Slide(p,"64");break;case 13:Slide(p,"65");break;case 14:Slide(p,"66");break;case 15:Slide(p,"67");break;
        case 16:
            Slide(p,"Reference/KualitasCahaya");
            Hotspot(p,"HardLight",348,433,261,355,17);
            Hotspot(p,"SemiHardLight",822,433,266,355,18);
            Hotspot(p,"SoftLight",1348,433,291,355,19);break;
        case 17:Slide(p,"69 (1)");break;case 18:Slide(p,"70");break;case 19:Slide(p,"71");break;
        case 20:
            Heading(p,n,"Pilih judul atau gambar untuk mempelajari teknik pencahayaan.");
            ImageLink(p,"tata letak lampu",100,370,810,455,21);ImageLink(p,"pola cahaya",1010,370,810,455,23);
            Button(p,"TEKNIK TATA LETAK LAMPU",100,835,810,78,manager.ShowPanel,21);Button(p,"TEKNIK POLA PENCAHAYAAN",1010,835,810,78,manager.ShowPanel,23);break;
        case 21:Slide(p,"tata letak lampu");break;case 23:Slide(p,"pola cahaya");break;
        case 22:case 24: BuildVideo(p,n);break;
        case 25: manager.levelProgress=null;break;
        case 26:BuildQuiz(p);break;case 27:BuildSimulation(p);break;
        }
    }
    static void BuildVideo(Transform p,int n) {
        Heading(p,n,n==22?"Key light • Fill light • Back light":"Loop • Rembrandt • Split • Butterfly");int index=n==22?0:1;
        var rt=new RenderTexture(1280,720,0);rt.name=n==22?"ThreePointVideo":"PortraitVideo";
        string rtPath="Assets/LightQuest/"+rt.name+".renderTexture";
        var existing=AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);if(existing!=null) {UnityEngine.Object.DestroyImmediate(rt);rt=existing;}else AssetDatabase.CreateAsset(rt,rtPath);
        var raw=Rect("VideoScreen",p,450,345,1020,574).gameObject.AddComponent<RawImage>();raw.texture=rt;raw.raycastTarget=false;
        var player=raw.gameObject.AddComponent<VideoPlayer>();player.playOnAwake=false;player.source=VideoSource.Url;player.renderMode=VideoRenderMode.RenderTexture;player.targetTexture=rt;player.audioOutputMode=VideoAudioOutputMode.Direct;player.waitForFirstFrame=true;
        manager.videos[index]=player;manager.videoStatus[index]=Label(p,"",80,310,1760,40,23,Cyan,TextAnchor.MiddleCenter);
        Button(p,"JEDA / PUTAR",80,480,310,78,manager.VideoControl,0);Button(p,"PUTAR ULANG",80,580,310,78,manager.VideoControl,1);
    }
    static void BuildQuiz(Transform p) {
        LightQuestSnakeBuilder.Build(p,manager);
    }
    static void BuildSimulation(Transform p) {
        Heading(p,27,"Laboratorium 2D • ubah parameter, amati hasil, selesaikan tantangan.");
        manager.simulationTask=Label(p,"",80,340,1760,110,34,Cyan);
        var preview=Rect("LightingPreview",p,80,470,470,420).gameObject.AddComponent<RawImage>();preview.raycastTarget=false;manager.simulationPreview=preview;
        string[][] options={new[]{"FRONT","SIDE","BACK"},new[]{"RENDAH","SEDANG","TINGGI"},new[]{"HARD","SEMI HARD","SOFT"}};
        string[] groups={"ARAH CAHAYA","INTENSITAS CAHAYA","KUALITAS CAHAYA"};
        for(int row=0;row<3;row++) {Label(p,groups[row],620,460+row*124,1180,36,24,Cyan);for(int col=0;col<3;col++) Button(p,options[row][col],620+col*400,502+row*124,370,66,manager.SimulationOption,row*3+col);}
        manager.simulationSettings=Label(p,"",620,844,1200,60,23,Cyan);
        manager.simulationFeedback=Label(p,"",80,902,1760,46,26,Cyan);
        Button(p,"ULANGI",710,970,350,70,manager.RestartSimulation,0);Button(p,"PERIKSA",1350,970,490,70,manager.EvaluateSimulation,0);
        Label(p,"Model visual konseptual; bukan pengukur exposure kamera.",80,1050,1760,26,20,Grey,TextAnchor.MiddleCenter);
    }
    [MenuItem("LightQuest/Build Windows x64")]
    public static void BuildWindows() {
        if(!File.Exists(ScenePath)) BuildProject();
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../LightQuest-Windows/LightQuest.exe"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{ScenePath},locationPathName=path,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None });
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Build failed: "+report.summary.result);
        Debug.Log("LIGHTQUEST_WINDOWS_BUILD_OK: "+path);
    }
    [MenuItem("LightQuest/Validasi Scene")]
    public static void ValidateScene() {
        var m=UnityEngine.Object.FindObjectOfType<LightQuestManager>();
        if(m==null || m.panels.Length!=27) throw new Exception("Scene harus memiliki manager dan 27 panel.");
        if(UnityEngine.Object.FindObjectsOfType<EventSystem>().Length!=1) throw new Exception("Scene harus memiliki satu EventSystem.");
        int count=0;
        for(int i=0;i<27;i++) {
            if(m.panels[i]==null) throw new Exception("Panel kosong: "+(i+1));
            foreach(Button b in m.panels[i].GetComponentsInChildren<Button>(true)) {
                if(b.onClick.GetPersistentEventCount()!=1 || (b.onClick.GetPersistentTarget(0)!=m && b.onClick.GetPersistentTarget(0)!=m.snakeGame)) throw new Exception("Listener tidak permanen: "+b.name);
                count++;
            }
        }
        foreach(VideoPlayer v in m.videos) if(v==null || v.targetTexture==null || v.GetComponent<RawImage>()==null) throw new Exception("Video belum terpasang.");
        var scaler=UnityEngine.Object.FindObjectOfType<CanvasScaler>();
        if(scaler==null || scaler.referenceResolution!=new Vector2(1920,1080) || scaler.matchWidthOrHeight!=.5f) throw new Exception("Canvas tidak sesuai spesifikasi.");
        Debug.Log("LIGHTQUEST_VALIDATION_OK: 27 panels; "+count+" persistent panel buttons; 2 VideoPlayers; 1920x1080 Canvas.");
    }
}
