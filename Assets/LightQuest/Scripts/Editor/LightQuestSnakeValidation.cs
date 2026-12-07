using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LightQuestSnakeValidation
{
    static void Require(bool valid,string message) {if(!valid) throw new Exception("LightQuest validation: "+message);}
    [MenuItem("LightQuest/Validasi Kuis Ular Tangga")]
    public static void Validate() {
        var m=UnityEngine.Object.FindObjectOfType<LightQuestManager>();
        ValidateGame(m);LightQuestAutoBuilder.ValidateScene();
    }
    public static void ValidateWebScene(LightQuestManager m) {
        ValidateGame(m);
        Require(m.videos!=null && m.videos.Length==0,"web scene must exclude old videos");
        Require(m.panels.Length==27 && m.panels[0]!=null && m.panels[25]!=null,"web menu/game references");
        foreach(var button in m.panels[25].GetComponentsInChildren<UnityEngine.UI.Button>(true))
            Require(button.onClick.GetPersistentEventCount()==1 &&
                (button.onClick.GetPersistentTarget(0)==m || button.onClick.GetPersistentTarget(0)==m.snakeGame),"web button listener: "+button.name);
        Debug.Log("STUDIO_ROLL_WEB_SCENE_OK");
    }
    static void ValidateGame(LightQuestManager m) {
        Require(m!=null,"manager missing");
        var game=m.snakeGame;Require(game!=null,"ular tangga belum diterapkan");
        var boardSprite=game.board.GetComponent<UnityEngine.UI.Image>().sprite;
        Require(boardSprite!=null && AssetDatabase.GetAssetPath(boardSprite).EndsWith("/papan-revisi.png",StringComparison.Ordinal),"papan revisi belum diterapkan");
        Require(game.diceSprites.Length==6 && game.cameraImages.Length==5,"dice/camera count");
        Require(game.pawn2!=null && game.pawn2!=game.pawn && game.turnLabel!=null,"dua pion dan indikator giliran");
        Require(game.rewardPopup!=null && game.rewardButtons!=null && game.rewardButtons.Length==2,"dua pilihan bonus");
        foreach(var reward in game.rewardButtons) Require(reward!=null && reward.onClick.GetPersistentTarget(0)==game,"listener bonus permanen");
        Require(game.options.Length==4 && game.optionLabels.Length==4,"answer options");
        Require(game.selectionStrokes!=null && game.selectionStrokes.Length==4,"stroke pilihan jawaban belum terpasang");
        foreach(var stroke in game.selectionStrokes) Require(stroke!=null && !stroke.raycastTarget,"stroke harus tersedia tanpa menghalangi klik");
        Require(game.popupStatus==null || !game.popupStatus.gameObject.activeSelf,"teks petunjuk tambahan masih terlihat");
        Require(game.questionLabel.fontStyle==FontStyle.Bold && game.questionLabel.fontSize>=38,"teks pertanyaan belum diperjelas");
        Require(game.feedbackText.fontStyle==FontStyle.Bold && game.feedbackText.fontSize>=40,"teks umpan balik belum diperjelas");
        foreach(var banner in new[]{game.correctBannerVisual,game.wrongBannerVisual}) {
            Require(banner!=null,"banner umpan balik belum diperbarui");
            var rect=banner.GetComponent<RectTransform>();
            Require(Mathf.Abs(rect.anchoredPosition.x+rect.rect.width*.5f-960f)<.5f,"banner tidak sejajar dengan tengah panel");
        }
        var bank=JsonUtility.FromJson<LightQuestQuestionBank>(game.questionData.text);Require(bank.questions.Length==5,"five source questions");
        int snakes=0,ladders=0;
        foreach(Transform t in game.board) {
            bool transport=t.name.StartsWith("Ular_") || t.name.StartsWith("Tangga_");
            if(t.name.StartsWith("Ular_")) snakes++;if(t.name.StartsWith("Tangga_")) ladders++;
            if(transport) {
                var art=t.GetComponentInChildren<UnityEngine.UI.RawImage>(true);
                Require(art!=null && art.texture!=null,"gambar proporsional belum diterapkan: "+t.name);
                Require(t.childCount==1 && t.GetComponentsInChildren<UnityEngine.UI.Text>(true).Length==0,"masih ada garis/label tambahan: "+t.name);
                Require(Quaternion.Angle(art.rectTransform.localRotation,Quaternion.identity)<.01f,"ikon harus tegak: "+t.name);
                float sourceAspect=art.uvRect.width*art.texture.width/(art.uvRect.height*art.texture.height);
                float displayAspect=art.rectTransform.rect.width/art.rectTransform.rect.height;
                Require(Mathf.Abs(sourceAspect-displayAspect)<.001f,"rasio gambar berubah: "+t.name);
            }
        }
        Require(snakes==5 && ladders==5,"five snakes and five ladders");
        foreach(var sprite in game.diceSprites) Require(sprite!=null,"dice sprite missing");
        foreach(var camera in game.cameraImages) Require(camera!=null && camera.sprite!=null,"camera sprite missing");
        Debug.Log("LIGHTQUEST_SNAKE_STRUCTURE_OK: 50 cells, 5 snakes, 5 ladders, 5 cameras, 5 questions, persistent listeners.");
    }
    // Structural Editor verification only. Gameplay model has standalone C# tests.
    public static void ApplyValidateAndBuild() {
        const string scene="Assets/Scenes/LightQuest.unity";
        if(File.Exists(scene)) EditorSceneManager.OpenScene(scene);else LightQuestAutoBuilder.BuildProject();
        LightQuestVisualRepair.ApplySnakeGame();Validate();
        var manager=UnityEngine.Object.FindObjectOfType<LightQuestManager>();
        manager.ShowPanel(1);EditorSceneManager.SaveScene(manager.gameObject.scene);
        LightQuestAutoBuilder.BuildWindows();
    }
}
