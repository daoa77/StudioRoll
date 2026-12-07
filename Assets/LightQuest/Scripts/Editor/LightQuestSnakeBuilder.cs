using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;

public static class LightQuestSnakeBuilder
{
    const string ArtRoot="Assets/LightQuest/Art/Aset_Ular_Tangga/";
    static Font Font { get {return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");} }
    static readonly Color Ink=new Color32(37,14,74,255);
    public static void Build(Transform panel,LightQuestManager manager) {
        var game=panel.GetComponent<LightQuestSnakeGame>();if(game==null) game=panel.gameObject.AddComponent<LightQuestSnakeGame>();
        game.manager=manager;manager.snakeGame=game;
        game.questionData=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/LightQuest/Data/QuizQuestions.json");
        Image(panel,"00_Background_1920x1080",0,0,1920,1080);
        game.board=Image(panel,"papan-revisi",70,190,1320,1320f*931f/1690f).rectTransform;
        for(int i=0;i<5;i++) Transport(game.board,"Tangga_"+(i+1).ToString("00"),LightQuestBoardRules.LadderFeet[i],LightQuestBoardRules.LadderTops[i],false);
        for(int i=0;i<5;i++) Transport(game.board,"Ular_"+(i+1).ToString("00"),LightQuestBoardRules.SnakeTails[i],LightQuestBoardRules.SnakeHeads[i],true);
        game.cameraImages=new Image[5];
        for(int i=0;i<5;i++) {
            int number=LightQuestBoardRules.Cameras[i];
            float x=LightQuestBoardRules.CellX(number)*game.board.sizeDelta.x;
            float y=LightQuestBoardRules.CellArtY(number)*game.board.sizeDelta.y;
            float size=Mathf.Min(LightQuestBoardRules.CellWidth(number)*game.board.sizeDelta.x*.72f,LightQuestBoardRules.CellHeight(number)*game.board.sizeDelta.y*.5f);
            game.cameraImages[i]=Image(game.board,"Kamera_01",x-size*.5f,y-size*.5f,size,size);
            game.cameraImages[i].name="Kamera_Kotak_"+number;
        }
        // A yellow player marker keeps the five camera sprites dedicated to quiz triggers.
        var pawn=Box(game.board,"PionPemain",0,0,46,46,new Color(1f,.8f,.12f));
        pawn.rectTransform.pivot=new Vector2(.5f,.5f);game.pawn=pawn.rectTransform;
        var outline=pawn.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.15f,.05f,.35f);outline.effectDistance=new Vector2(3,-3);
        Text(pawn.transform,"P1",2,0,42,44,24,Ink,TextAnchor.MiddleCenter).fontStyle=FontStyle.Bold;
        var pawnTwo=Box(game.board,"PionPemain2",0,0,46,46,new Color(.25f,.9f,1f));
        pawnTwo.rectTransform.pivot=new Vector2(.5f,.5f);game.pawn2=pawnTwo.rectTransform;
        var outlineTwo=pawnTwo.gameObject.AddComponent<Outline>();outlineTwo.effectColor=Ink;outlineTwo.effectDistance=new Vector2(3,-3);
        Text(pawnTwo.transform,"P2",2,0,42,44,24,Ink,TextAnchor.MiddleCenter).fontStyle=FontStyle.Bold;
        var turnCard=Box(panel,"GiliranDuaPemain",1425,190,420,110,new Color32(40,89,153,255));
        game.turnLabel=Text(turnCard.transform,"GILIRAN P1",10,10,400,90,36,Color.white,TextAnchor.MiddleCenter);
        game.turnLabel.fontStyle=FontStyle.Bold;
        var playerCard=Box(panel,"PosisiDuaPemain",1425,322,420,125,new Color32(201,242,247,255));
        game.playersLabel=Text(playerCard.transform,"P1  •  Kotak 1\nP2  •  Kotak 1",20,10,380,105,30,Ink,TextAnchor.MiddleCenter);
        game.playersLabel.fontStyle=FontStyle.Bold;game.scoreLabel=null;
        game.positionLabel=Text(panel,"KOTAK 1 / 50",1440,320,390,45,30,Color.white,TextAnchor.MiddleCenter);
        game.positionLabel.gameObject.SetActive(false);
        float boardBottom=190f+game.board.sizeDelta.y;
        const float diceHeight=150f,rollHeight=83f,diceGap=24f;
        game.diceImage=Image(panel,"Dadu_01",1570,boardBottom-rollHeight-diceGap-diceHeight,130,diceHeight);
        game.diceSprites=new Sprite[6];for(int i=0;i<6;i++) game.diceSprites[i]=Sprite("Dadu_"+(i+1).ToString("00"));
        var rollArt=CroppedArt(panel,"03_Tombol_Lempar_Dadu",1460,boardBottom-rollHeight,350,rollHeight);
        // Align the visible artwork's bottom, including any unused fit-box space.
        var rollRect=rollArt.rectTransform;
        rollRect.anchoredPosition=new Vector2(rollRect.anchoredPosition.x,-(boardBottom-rollRect.sizeDelta.y));
        game.rollButton=Hook(rollArt,game.RollDice,0);
        game.progressLabel=Text(panel,"",1450,655,370,95,27,Color.white,TextAnchor.MiddleCenter);
        game.statusLabel=Text(panel,"",1440,760,390,135,26,new Color(.84f,.96f,1),TextAnchor.MiddleCenter);
        game.progressLabel.gameObject.SetActive(false);
        game.statusLabel.gameObject.SetActive(false);
        BuildQuestionPopup(panel,game);
        BuildFeedbackPopup(panel,game);
        BuildRewardPopup(panel,game);
        BuildFinishPopup(panel,game);
        game.questionPopup.SetActive(false);game.feedbackPopup.SetActive(false);game.rewardPopup.SetActive(false);game.finishPopup.SetActive(false);
        EditorUtility.SetDirty(game);EditorUtility.SetDirty(manager);
    }
    static Sprite Sprite(string file) {var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot+file+".png");if(sprite==null) throw new Exception("Aset ular tangga tidak ditemukan: "+file);return sprite;}
    static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h) {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    static Image Image(Transform p,string file,float x,float y,float w,float h) {
        var image=Rect(p,file,x,y,w,h).gameObject.AddComponent<Image>();image.sprite=Sprite(file);image.preserveAspect=true;image.raycastTarget=false;return image;
    }
    static Image Box(Transform p,string name,float x,float y,float w,float h,Color color) {
        var image=Rect(p,name,x,y,w,h).gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return image;
    }
    static RawImage CroppedArt(Transform p,string file,float x,float y,float w,float h) {
        int tw,th;var crop=LightQuestTransportArt.MainFigureBounds(ArtRoot+file+".png",out tw,out th);
        float sw=crop.width*tw,sh=crop.height*th,scale=Mathf.Min(w/sw,h/sh);
        var r=Rect(p,file,x+(w-sw*scale)*.5f,y+(h-sh*scale)*.5f,sw*scale,sh*scale);
        var raw=r.gameObject.AddComponent<RawImage>();raw.texture=AssetDatabase.LoadAssetAtPath<Texture2D>(ArtRoot+file+".png");raw.uvRect=crop;raw.raycastTarget=false;return raw;
    }
    static Text Text(Transform p,string value,float x,float y,float w,float h,int size,Color color,TextAnchor anchor=TextAnchor.UpperLeft) {
        var label=Rect(p,"Text",x,y,w,h).gameObject.AddComponent<Text>();label.font=Font;label.text=value;label.fontSize=size;label.color=color;label.alignment=anchor;label.raycastTarget=false;label.horizontalOverflow=HorizontalWrapMode.Wrap;label.verticalOverflow=VerticalWrapMode.Truncate;return label;
    }
    static Button Hook(Graphic image,UnityAction<int> callback,int arg) {
        image.raycastTarget=true;var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;
        var colors=b.colors;colors.highlightedColor=new Color(.88f,.95f,1);colors.pressedColor=new Color(.7f,.8f,1);colors.disabledColor=new Color(.65f,.65f,.65f);b.colors=colors;
        UnityEventTools.AddIntPersistentListener(b.onClick,callback,arg);return b;
    }
    static Button AssetButton(Transform p,string file,float x,float y,float w,float h,UnityAction<int> callback,int arg) {return Hook(Image(p,file,x,y,w,h),callback,arg);}
    static Button PlainButton(Transform p,string label,float x,float y,float w,float h,UnityAction<int> callback,int arg) {
        var image=Box(p,"Button_"+label,x,y,w,h,new Color32(40,89,153,255));var b=Hook(image,callback,arg);Text(image.transform,label,10,5,w-20,h-10,26,Color.white,TextAnchor.MiddleCenter);return b;
    }
    static void Transport(RectTransform board,string file,int low,int high,bool snake) {
        LightQuestTransportArt.Create(board,file,low,high,snake);
    }
    static RectTransform Modal(Transform panel,string name) {
        var shade=Box(panel,name,0,0,1920,1080,new Color(0,0,.05f,.74f));shade.raycastTarget=true;return shade.rectTransform;
    }
    static void BuildQuestionPopup(Transform p,LightQuestSnakeGame game) {
        var root=Modal(p,"PopupKuis");game.questionPopup=root.gameObject;
        const float x=430,y=90,w=1060,h=887;
        Image(root,"01_Panel_KUIS_Besar",x,y,w,h);
        game.popupStatus=null;
        game.questionLabel=Text(root,"",x+100,y+215,w-200,200,38,Ink,TextAnchor.MiddleCenter);
        game.questionLabel.fontStyle=FontStyle.Bold;game.questionLabel.lineSpacing=1.08f;
        game.options=new Button[4];game.optionLabels=new Text[4];
        game.selectionStrokes=new LightQuestSelectionStroke[4];
        for(int i=0;i<4;i++) {
            float ox=x+63+(i%2)*482,oy=y+469+(i/2)*119;
            var highlight=Box(root,"Option_"+(char)('A'+i),ox,oy,454,96,Color.clear);
            game.options[i]=Hook(highlight,game.SelectAnswer,i);
            game.options[i].transition=Selectable.Transition.None;
            var strokeRect=Rect(highlight.transform,"SelectionStroke",0,0,454,96);
            var stroke=strokeRect.gameObject.AddComponent<LightQuestSelectionStroke>();
            stroke.color=new Color32(255,188,25,255);stroke.thickness=5;stroke.raycastTarget=false;
            game.selectionStrokes[i]=stroke;stroke.gameObject.SetActive(false);
            game.optionLabels[i]=Text(root,"",ox+116,oy+7,318,82,24,Ink,TextAnchor.MiddleLeft);
            game.optionLabels[i].fontStyle=FontStyle.Bold;
            game.optionLabels[i].resizeTextForBestFit=true;game.optionLabels[i].resizeTextMinSize=18;game.optionLabels[i].resizeTextMaxSize=24;
        }
        var submit=Box(root,"Kirim",x+325,y+715,430,115,Color.clear);game.submitButton=Hook(submit,game.SubmitAnswer,0);
    }
    static void BuildFeedbackPopup(Transform p,LightQuestSnakeGame game) {
        var root=Modal(p,"PopupUmpanBalik");game.feedbackPopup=root.gameObject;
        Image(root,"07_Kotak_Teks_Kosong",360,350,1200,470);
        game.feedbackBanner=null;
        game.correctBannerVisual=CroppedArt(root,"05_Banner_Hebat",510,185,900,190).gameObject;
        game.wrongBannerVisual=CroppedArt(root,"06_Banner_Belum_Tepat",510,185,900,190).gameObject;
        game.wrongBannerVisual.SetActive(false);
        game.correctBanner=Sprite("05_Banner_Hebat");game.wrongBanner=Sprite("06_Banner_Belum_Tepat");
        game.feedbackText=Text(root,"",450,425,1020,290,40,Ink,TextAnchor.MiddleCenter);
        game.feedbackText.fontStyle=FontStyle.Bold;game.feedbackText.lineSpacing=1.12f;
        AssetButton(root,"13_Tombol_Lanjutkan",710,835,500,130,game.ContinueTurn,0);
    }
    static void BuildFinishPopup(Transform p,LightQuestSnakeGame game) {
        var root=Modal(p,"PopupSelesai");game.finishPopup=root.gameObject;
        Image(root,"07_Kotak_Teks_Kosong",360,300,1200,500);
        CroppedArt(root,"05_Banner_Hebat",510,135,900,190).name="FinishBannerCentered";
        game.finishText=Text(root,"",450,375,1020,350,40,Ink,TextAnchor.MiddleCenter);
        game.finishText.fontStyle=FontStyle.Bold;game.finishText.lineSpacing=1.12f;
        LightQuestGameButtons.SkinRestart(PlainButton(root,"ULANGI PERMAINAN",470,830,440,110,game.RestartGame,0));
        LightQuestGameButtons.SkinMenu(PlainButton(root,"MENU UTAMA",1010,830,440,110,game.manager.ShowPanel,1));
    }
    static void BuildRewardPopup(Transform p,LightQuestSnakeGame game) {
        var root=Modal(p,"PopupPilihBonus");game.rewardPopup=root.gameObject;
        // Keep the panel close to its source aspect so its visible frame fills
        // the container. Both choices are children of this same panel.
        var card=Image(root,"07_Kotak_Teks_Kosong",240,270,1440,570);
        card.name="PanelBonus";
        CroppedArt(root,"05_Banner_Hebat",510,115,900,190);
        game.rewardText=Text(card.transform,"",120,45,1200,180,32,Ink,TextAnchor.MiddleCenter);
        game.rewardText.fontStyle=FontStyle.Bold;
        game.rewardText.resizeTextForBestFit=true;game.rewardText.resizeTextMinSize=28;game.rewardText.resizeTextMaxSize=32;
        game.rewardButtons=new Button[2];
        var source=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/LightQuest/Art/StudioRoll/pilihan_bonus_dua_pemain.png");
        for(int i=0;i<2;i++) {
            // The supplied image contains two buttons: reuse its two halves as UVs.
            float h=850f*source.height/(2f*source.width);
            var r=Rect(card.transform,i==0?"BonusMaju5":"BonusLawanMundur5",295,235+i*155,850,h);
            var raw=r.gameObject.AddComponent<RawImage>();raw.texture=source;
            raw.uvRect=new Rect(0,i==0?.5f:0,1,.5f);
            game.rewardButtons[i]=Hook(raw,game.ChooseReward,i);
            game.rewardButtons[i].transition=Selectable.Transition.None;
        }
    }
}
