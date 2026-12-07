using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class LightQuestManager : MonoBehaviour
{
    public GameObject[] panels = new GameObject[27];
    public Text quizQuestion, quizProgress, quizFeedback, quizScore;
    public Text[] answerLabels;
    public Button[] answerButtons;
    public Button nextQuestion;
    public Text simulationTask, simulationFeedback, simulationSettings;
    public RawImage simulationPreview;
    public VideoPlayer[] videos;
    public Text[] videoStatus;
    public Text soundLabel;
    public RawImage soundIcon;
    public Texture2D soundOnTexture,soundOffTexture;
    public Rect soundOnUv=new Rect(0,0,1,1),soundOffUv=new Rect(0,0,1,1);
    public AudioClip backgroundMusic;
    public AudioSource bgmSource;
    [Range(0f,1f)] public float backgroundMusicVolume=.18f;
    public GameObject musicVolumePanel;
    public Button volumeSettingsButton;
    public Slider musicVolumeSlider;
    public Text musicVolumeLabel;
    [Range(0f,1f)] public float soundEffectsVolume=.7f;
    public Slider sfxVolumeSlider;
    public Text sfxVolumeLabel;
    public Text levelProgress;
    public RectTransform contentFrame;
    public LightQuestSnakeGame snakeGame;
    public int CurrentPanel { get; private set; }
    public int QuizScore { get { return snakeGame!=null?snakeGame.Score:score; } }
    public bool QuizAnswered { get { return snakeGame!=null?snakeGame.AnswerSubmitted:answered; } }
    public int SimulationStage { get { return stage; } }
    int question, score, stage, direction, intensity = 1, softness = 1;
    bool answered, muted;
    Texture2D preview;
    AudioSource audioSource;
    AudioClip click;
    static readonly string[] Questions = {
        "Apa peran utama cahaya dalam fotografi?", "Cahaya dekat kamera yang menyinari depan objek disebut ...",
        "Untuk menonjolkan tekstur dan dimensi, pilih ...", "Siluet paling mudah dibuat dengan ...",
        "Manakah contoh sumber cahaya alami?", "Keunggulan utama cahaya buatan adalah ...",
        "Intensitas cahaya terutama memengaruhi ...", "Ciri hard light adalah ...",
        "Apa fungsi fill light pada three-point lighting?", "Bagaimana membuat bayangan potret lebih lembut?" };
    static readonly string[][] Answers = {
        new[]{"Merekam bentuk, tekstur, dan suasana", "Mengubah ukuran sensor", "Mengganti lensa", "Menghapus semua bayangan"},
        new[]{"Back light", "Front light", "Side light", "Rim light"},
        new[]{"Front light merata", "Flash tepat di kamera", "Side light", "Tanpa sumber cahaya"},
        new[]{"Fill light kuat", "Front light", "Cahaya dari bawah", "Back light dengan depan lebih gelap"},
        new[]{"Matahari", "Lampu LED", "Flash studio", "Lampu neon"},
        new[]{"Selalu tanpa bayangan", "Arah dan daya lebih mudah dikontrol", "Tidak perlu listrik", "Selalu lebih lembut"},
        new[]{"Panjang fokus", "Ukuran cetakan", "Terang-gelap / exposure", "Resolusi sensor"},
        new[]{"Bayangan tidak ada", "Gradasi selalu halus", "Kontras selalu rendah", "Tepi bayangan tajam dan kontras kuat"},
        new[]{"Mengurangi kepekatan bayangan dari key light", "Mengganti kamera", "Membuat latar selalu hitam", "Menghilangkan key light"},
        new[]{"Memperkecil sumber relatif", "Memperbesar sumber relatif dengan diffuser", "Menjauhkan softbox tanpa perubahan lain", "Melepas semua diffuser"}
    };
    static readonly int[] Correct = {0,1,2,3,0,1,2,3,0,1};
    static readonly string[] Explanation = {
        "Cahaya membentuk informasi visual: terang-gelap, warna, bentuk, tekstur, dan suasana.",
        "Front light berasal dari arah depan; bayangan relatif minim.", "Side light menegaskan relief melalui kontras terang dan bayangan.",
        "Back light dengan bagian depan lebih gelap menghasilkan siluet.", "Matahari adalah sumber alami; LED, flash, dan neon adalah buatan.",
        "Cahaya buatan memungkinkan pengaturan posisi, daya, dan warna.", "Dengan pengaturan kamera tetap, intensitas lebih tinggi membuat foto lebih terang.",
        "Hard light menghasilkan tepi bayangan tegas dan kontras kuat.", "Fill light mengisi bayangan dari key light agar detail tetap terlihat.",
        "Sumber yang tampak lebih besar dari subjek menghasilkan transisi bayangan lebih lembut." };

    void Awake()
    {
        muted = PlayerPrefs.GetInt("LQ.Muted", 0) == 1;
        backgroundMusicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("LQ.MusicVolume",backgroundMusicVolume));
        soundEffectsVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("LQ.SfxVolume",soundEffectsVolume));
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume=soundEffectsVolume;audioSource.spatialBlend=0;audioSource.mute=muted;
        float[] samples = new float[2205];
        for (int i=0;i<samples.Length;i++) samples[i] = Mathf.Sin(i * 2 * Mathf.PI * 660 / 44100) * .06f * (1f-i/(float)samples.Length);
        click = AudioClip.Create("LightQuest UI", samples.Length, 1, 44100, false);
        click.SetData(samples,0);
        if(backgroundMusic==null) backgroundMusic=Resources.Load<AudioClip>("LightQuestBGM");
        if(bgmSource==null) bgmSource=gameObject.AddComponent<AudioSource>();
        bgmSource.clip=backgroundMusic;bgmSource.loop=true;bgmSource.playOnAwake=false;
        bgmSource.spatialBlend=0;bgmSource.volume=backgroundMusicVolume;bgmSource.mute=muted;
        if(backgroundMusic!=null) bgmSource.Play();
        foreach (VideoPlayer v in videos) {
            v.prepareCompleted += OnVideoPrepared;
            v.errorReceived += OnVideoError;
            v.loopPointReached += OnVideoEnded;
        }
        UpdateSound();
        ShowPanel(1);
    }
    public void ShowPanel(int number)
    {
        if(number < 1 || number > panels.Length || panels[number-1] == null) return;
        foreach (VideoPlayer v in videos) { v.Stop(); if(v.targetTexture != null) { RenderTexture old=RenderTexture.active; RenderTexture.active=v.targetTexture; GL.Clear(true,true,Color.black); RenderTexture.active=old; } }
        for(int i=0;i<panels.Length;i++) panels[i].SetActive(i==number-1);
        CurrentPanel=number;
        if(volumeSettingsButton != null) volumeSettingsButton.gameObject.SetActive(number != 1);
        if(musicVolumePanel!=null) {if(musicVolumePanel.activeSelf) PlayerPrefs.Save();musicVolumePanel.SetActive(false);}
        if(number==26) StartQuiz();
        if(number==27) StartSimulation();
        if(number==22 || number==24) {
            int n=number==22?0:1;
            videos[n].url=Path.Combine(Application.streamingAssetsPath,n==0?"ThreePoint.mp4":"PortraitPatterns.mp4");
            videoStatus[n].text="Menyiapkan video...";
            videos[n].Prepare();
        }
        if(levelProgress != null) levelProgress.text="REKOR KUIS  " + PlayerPrefs.GetInt("LQ.QuizBest",0) + "/100     •     SIMULASI  " + PlayerPrefs.GetInt("LQ.SimBest",0) + "/3 tantangan";
        PlayClick();
    }
    void OnVideoPrepared(VideoPlayer v) { if(v.gameObject.activeInHierarchy) { UpdateSound(); v.Play(); SetVideoStatus(v,"Video diputar • gunakan Jeda / Putar ulang"); } }
    void OnVideoError(VideoPlayer v,string message) { SetVideoStatus(v,"Video gagal diputar. Pilih Putar ulang untuk mencoba lagi."); Debug.LogWarning("LightQuest video: "+message); }
    void OnVideoEnded(VideoPlayer v) { SetVideoStatus(v,"Video selesai • pilih Putar ulang untuk menonton kembali"); }
    void SetVideoStatus(VideoPlayer v,string s) { int n=Array.IndexOf(videos,v); if(n>=0) videoStatus[n].text=s; }
    public void VideoControl(int action) {
        int n=CurrentPanel==22?0:1; VideoPlayer v=videos[n];
        if(action==1) { v.Stop(); v.Prepare(); }
        else if(v.isPlaying) { v.Pause(); SetVideoStatus(v,"Dijeda"); }
        else if(v.isPrepared) { v.Play(); SetVideoStatus(v,"Video diputar"); } else v.Prepare();
        PlayClick();
    }
    public void ToggleSound(int unused) { muted=!muted; PlayerPrefs.SetInt("LQ.Muted",muted?1:0); PlayerPrefs.Save(); UpdateSound(); PlayClick(); }
    void UpdateSound() {
        if(audioSource!=null) audioSource.mute=muted;
        if(bgmSource!=null) bgmSource.mute=muted;
        if(soundIcon!=null) {soundIcon.texture=muted?soundOffTexture:soundOnTexture;soundIcon.uvRect=muted?soundOffUv:soundOnUv;}
        if(soundLabel!=null) soundLabel.text=muted?"SUARA: MATI":"SUARA: NYALA";
        foreach(VideoPlayer v in videos) for(ushort track=0;track<v.audioTrackCount;track++) v.SetDirectAudioMute(track,muted);
        RefreshMusicVolumeUi();
    }
    public void SetMusicVolume(float value) {
        backgroundMusicVolume=Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("LQ.MusicVolume",backgroundMusicVolume);
        UpdateMusicVolume();RefreshMusicVolumeUi();
    }
    public void AdjustMusicVolume(int direction) {SetMusicVolume(backgroundMusicVolume+direction*.05f);PlayerPrefs.Save();}
    public void SetSfxVolume(float value) {
        soundEffectsVolume=Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("LQ.SfxVolume",soundEffectsVolume);
        if(audioSource!=null) audioSource.volume=soundEffectsVolume;
        RefreshMusicVolumeUi();
    }
    public void AdjustSfxVolume(int direction) {SetSfxVolume(soundEffectsVolume+direction*.05f);PlayClick();PlayerPrefs.Save();}
    public void ToggleMusicVolumePanel(int unused) {
        if(musicVolumePanel==null) return;
        musicVolumePanel.SetActive(!musicVolumePanel.activeSelf);
        if(musicVolumePanel.activeSelf) {musicVolumePanel.transform.SetAsLastSibling();RefreshMusicVolumeUi();}
        else PlayerPrefs.Save();
    }
    void RefreshMusicVolumeUi() {
        if(musicVolumeSlider!=null) musicVolumeSlider.SetValueWithoutNotify(backgroundMusicVolume);
        if(musicVolumeLabel!=null) musicVolumeLabel.text=Mathf.RoundToInt(backgroundMusicVolume*100)+"%";
        if(sfxVolumeSlider!=null) sfxVolumeSlider.SetValueWithoutNotify(soundEffectsVolume);
        if(sfxVolumeLabel!=null) sfxVolumeLabel.text=Mathf.RoundToInt(soundEffectsVolume*100)+"%";
    }
    void OnApplicationPause(bool paused) {if(paused) PlayerPrefs.Save();}
    void OnApplicationQuit() {PlayerPrefs.Save();}
    void LateUpdate() {
        UpdateMusicVolume();
        if(contentFrame==null) return;
        RectTransform root=contentFrame.parent as RectTransform;
        if(root==null) return;
        float scale=Mathf.Min(root.rect.width/1920f,root.rect.height/1080f);
        contentFrame.localScale=new Vector3(scale,scale,1);
    }
    void UpdateMusicVolume() {
        if(bgmSource==null) return;
        bool videoPlaying=false;
        if(videos!=null) foreach(var video in videos) if(video!=null && video.gameObject.activeInHierarchy && video.isPlaying) {videoPlaying=true;break;}
        bgmSource.volume=backgroundMusicVolume*(videoPlaying?.22f:1f);
    }
    public void PlaySoundEffect(AudioClip effect) {if(!muted && audioSource!=null && effect!=null) audioSource.PlayOneShot(effect);}
    void PlayClick() {PlaySoundEffect(click);}
    public void PlayUiClick() { PlayClick(); }
    public void StartQuiz() { if(snakeGame!=null) {snakeGame.ResetGame();return;} foreach(Button b in answerButtons) b.gameObject.SetActive(true); question=0;score=0; RefreshQuestion(); }
    void RefreshQuestion() {
        answered=false; quizProgress.text="LEVEL 1  /  SOAL "+(question+1)+" DARI "+Questions.Length;
        quizQuestion.text=Questions[question]; quizFeedback.text="Pilih satu jawaban. Umpan balik muncul setelah kamu menjawab.";
        quizScore.text="SKOR  "+score; nextQuestion.gameObject.SetActive(false);
        for(int i=0;i<4;i++) { answerLabels[i].text=((char)('A'+i))+".  "+Answers[question][i]; answerButtons[i].interactable=true; answerButtons[i].GetComponent<Image>().color=new Color32(40,89,153,255); }
    }
    public void AnswerQuiz(int answer) {
        if(snakeGame!=null) {snakeGame.SelectAnswer(answer);snakeGame.SubmitAnswer(0);return;}
        if(CurrentPanel!=26 || answered || question>=Questions.Length || answer<0 || answer>3) return;
        answered=true; bool correct=answer==Correct[question]; if(correct) score+=10;
        for(int i=0;i<4;i++) { answerButtons[i].interactable=false; if(i==Correct[question]) answerButtons[i].GetComponent<Image>().color=new Color32(32,112,94,255); }
        quizFeedback.text=(correct?"BENAR!  ":"BELUM TEPAT.  ")+Explanation[question]; quizScore.text="SKOR  "+score;
        nextQuestion.gameObject.SetActive(true); nextQuestion.GetComponentInChildren<Text>().text=question==Questions.Length-1?"LIHAT HASIL":"SOAL BERIKUTNYA"; PlayClick();
    }
    public void NextQuestion(int unused) {
        if(snakeGame!=null) {snakeGame.ContinueTurn(0);return;}
        if(!answered) return; question++;
        if(question<Questions.Length) { RefreshQuestion(); return; }
        quizProgress.text="LEVEL 1  /  SELESAI"; quizQuestion.text="Skormu: "+score+" / 100";
        quizFeedback.text=score>=80?"Hebat! Kamu sudah menguasai konsep dasar. Coba terapkan pada Level 2.":"Terus berlatih! Baca kembali materi, lalu ulangi kuis untuk memperkuat pemahaman.";
        foreach(Button b in answerButtons) b.gameObject.SetActive(false);
        nextQuestion.gameObject.SetActive(false);
        PlayerPrefs.SetInt("LQ.QuizBest",Mathf.Max(score,PlayerPrefs.GetInt("LQ.QuizBest",0))); PlayerPrefs.Save();
    }
    public void RestartQuiz(int unused) { if(snakeGame!=null) {snakeGame.ResetGame();return;} foreach(Button b in answerButtons) b.gameObject.SetActive(true); StartQuiz(); }
    public void StartSimulation() { stage=0;direction=0;intensity=1;softness=1; UpdateSimulation(); }
    public void SimulationOption(int option) {
        if(option<3) direction=option; else if(option<6) intensity=option-3; else softness=option-6;
        UpdateSimulation(); PlayClick();
    }
    public void EvaluateSimulation(int unused) {
        if(stage>=3) return;
        bool ok=stage==0 ? direction==1&&intensity==1&&softness==0 : stage==1 ? direction==0&&intensity==1&&softness==2 : direction==2&&intensity==0;
        if(ok) { stage++; PlayerPrefs.SetInt("LQ.SimBest",Mathf.Max(stage,PlayerPrefs.GetInt("LQ.SimBest",0)));PlayerPrefs.Save(); UpdateSimulation(); simulationFeedback.text=stage==3?"TUNTAS! Ketiga tantangan berhasil. Kamu siap menerapkan konsep pencahayaan.":"Tepat! Lanjutkan ke tantangan berikutnya."; }
        else simulationFeedback.text=stage==0?"Coba cahaya samping, intensitas sedang, dan bayangan tegas (hard).":stage==1?"Gunakan cahaya depan, intensitas sedang, dan sumber soft untuk potret lembut.":"Letakkan sumber di belakang dan rendahkan intensitas depan untuk siluet.";
        PlayClick();
    }
    public void RestartSimulation(int unused) { StartSimulation(); }
    void UpdateSimulation() {
        simulationTask.text=stage==0?"01 / 03  •  TEKSTUR DRAMATIS\nBuat cahaya samping dengan intensitas sedang dan bayangan hard.":stage==1?"02 / 03  •  POTRET LEMBUT\nBuat cahaya depan dengan intensitas sedang dan kualitas soft.":stage==2?"03 / 03  •  SILUET\nGunakan cahaya belakang dan intensitas depan rendah.":"03 / 03  •  SEMUA TANTANGAN SELESAI";
        simulationFeedback.text="Amati arah, terang-gelap, dan tepi bayangan. Tekan PERIKSA saat siap.";
        simulationSettings.text="ARAH: "+new[]{"FRONT","SIDE","BACK"}[direction]+"    INTENSITAS: "+new[]{"RENDAH","SEDANG","TINGGI"}[intensity]+"    KUALITAS: "+new[]{"HARD","SEMI HARD","SOFT"}[softness];
        DrawPreview();
    }
    void DrawPreview() {
        const int size=400; if(preview==null) { preview=new Texture2D(size,size,TextureFormat.RGBA32,false); preview.filterMode=FilterMode.Bilinear; simulationPreview.texture=preview; }
        Color[] pixels=new Color[size*size]; Vector3 light=direction==0?new Vector3(-.1f,.25f,1).normalized:direction==1?new Vector3(-1,.2f,.12f).normalized:new Vector3(.2f,.4f,-1).normalized;
        float power=new[]{.45f,.85f,1.35f}[intensity]; float wrap=new[]{0f,.25f,.65f}[softness];
        for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
            float nx=(x-200)/128f, ny=(y-220)/154f, rr=nx*nx+ny*ny;
            Color c=new Color(.055f,.09f,.15f);
            bool bust=Mathf.Abs(nx)<.74f && y<100 && y>35;
            if(rr<1 || bust) {
                float z=Mathf.Sqrt(Mathf.Max(0,1-rr)); Vector3 n=new Vector3(nx,ny,z).normalized;
                float dot=Vector3.Dot(n,light); float shade=Mathf.Clamp01((dot+wrap)/(1+wrap));
                if(softness==0) shade=shade>.18f?shade:.02f;
                float brightness=.09f+shade*power; if(direction==2) brightness=.035f+Mathf.Pow(1-z,5)*power;
                float detail=1;
                if(rr<1) { float eye1=Mathf.Pow((nx+.36f)/.17f,2)+Mathf.Pow((ny-.13f)/.06f,2); float eye2=Mathf.Pow((nx-.36f)/.17f,2)+Mathf.Pow((ny-.13f)/.06f,2); if(eye1<1||eye2<1) detail=.45f; if(Mathf.Abs(nx)<.08f && ny<.1f && ny>-.25f) detail=1.2f; if(Mathf.Abs(nx)<.27f&&Mathf.Abs(ny+.43f)<.018f) detail=.45f; }
                c=new Color(.83f,.78f,.68f)*brightness*detail; c.a=1;
            }
            pixels[y*size+x]=c;
        }
        preview.SetPixels(pixels); preview.Apply(false);
    }
    void OnDestroy() {
        foreach(VideoPlayer v in videos) if(v!=null) { v.prepareCompleted-=OnVideoPrepared;v.errorReceived-=OnVideoError;v.loopPointReached-=OnVideoEnded; }
        if(preview!=null) Destroy(preview); if(click!=null) Destroy(click);
    }
}
