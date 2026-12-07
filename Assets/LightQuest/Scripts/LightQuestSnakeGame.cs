using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class LightQuestSnakeGame : MonoBehaviour
{
    public LightQuestManager manager;
    public TextAsset questionData;
    public RectTransform board, pawn, pawn2;
    public Text turnLabel, playersLabel, rewardText;
    public GameObject rewardPopup;
    public Button[] rewardButtons;
    public Image diceImage;
    public Sprite[] diceSprites;
    public Image[] cameraImages;
    public Button rollButton, submitButton;
    public Button[] options;
    public LightQuestSelectionStroke[] selectionStrokes;
    public Text scoreLabel, positionLabel, statusLabel, progressLabel, questionLabel, popupStatus;
    public Text[] optionLabels;
    public GameObject questionPopup, feedbackPopup, finishPopup;
    public Image feedbackBanner;
    public GameObject correctBannerVisual, wrongBannerVisual;
    public Sprite correctBanner, wrongBanner;
    public Text feedbackText, finishText;
    LightQuestQuestionBank bank;
    LightQuestDuelSession session;
    bool moving;
    int selected = -1;
    public int Score { get { return 0; } }
    public int Position { get { return session == null ? 1 : session.Position(session.ActivePlayer); } }
    public int ActivePlayer { get { return session == null ? 0 : session.ActivePlayer; } }
    public bool WaitingForAnswer { get { return session != null && session.PendingCamera >= 0; } }
    public bool AnswerSubmitted { get { return session != null && (session.Phase == LightQuestDuelPhase.Feedback || session.Phase == LightQuestDuelPhase.Reward); } }
    public static Vector2 CellPosition(int cell, Vector2 size) {
        return new Vector2(LightQuestBoardRules.CellX(cell)*size.x, -LightQuestBoardRules.CellY(cell)*size.y);
    }
    RectTransform Pawn(int player) { return player == 0 ? pawn : pawn2; }
    public void ResetGame() {
        StopAllCoroutines(); moving=false; selected=-1;
        session=new LightQuestDuelSession(); ClearSelectionStrokes();
        foreach(var label in new[]{scoreLabel,positionLabel,statusLabel,progressLabel}) if(label!=null) label.gameObject.SetActive(false);
        questionPopup.SetActive(false);feedbackPopup.SetActive(false);finishPopup.SetActive(false);
        if(rewardPopup!=null) rewardPopup.SetActive(false);
        bank=questionData==null?null:JsonUtility.FromJson<LightQuestQuestionBank>(questionData.text);
        if(pawn2==null || rewardPopup==null || rewardButtons==null || rewardButtons.Length!=2) {
            rollButton.interactable=false;
            Debug.LogError("Terapkan LightQuest > Terapkan Dua Pemain dan Bonus sebelum bermain.");return;
        }
        if(bank==null || bank.questions==null || bank.questions.Length!=5) {
            rollButton.interactable=false;Debug.LogError("Data lima soal belum tersedia.");return;
        }
        foreach(var q in bank.questions) if(q.options==null || q.options.Length!=4 || q.correctIndex<0 || q.correctIndex>3) {
            rollButton.interactable=false;Debug.LogError("Data jawaban soal tidak valid.");return;
        }
        diceImage.sprite=diceSprites[0];
        UpdateHud(); rollButton.interactable=true;
    }
    public void RollDice(int unused) {
        if(session==null || moving || session.Phase!=LightQuestDuelPhase.Roll) return;
        moving=true;rollButton.interactable=false;StartCoroutine(RollAndMove());
    }
    IEnumerator RollAndMove() {
        Click();int player=session.ActivePlayer;
        for(int i=0;i<10;i++) {diceImage.sprite=diceSprites[Random.Range(0,6)];yield return new WaitForSeconds(.055f);}
        int dice=Random.Range(1,7);diceImage.sprite=diceSprites[dice-1];
        LightQuestBoardMove move;
        if(!session.TryRoll(dice,out move)) {moving=false;yield break;}
        yield return AnimateMove(player,move);
        session.CompleteMove();moving=false;UpdateHud();
        if(session.Phase==LightQuestDuelPhase.Finished) Finish();
        else if(session.Phase==LightQuestDuelPhase.Question) ShowQuestion();
        else rollButton.interactable=true;
    }
    IEnumerator AnimateMove(int player,LightQuestBoardMove move) {
        if(move.Overshoot) {yield return new WaitForSeconds(.3f);yield break;}
        int step=move.Landing>=move.From?1:-1;
        for(int cell=move.From+step;step>0?cell<=move.Landing:cell>=move.Landing;cell+=step) {
            MovePawnTo(player,cell);yield return new WaitForSeconds(.16f);
        }
        if(move.Destination!=move.Landing) {
            Click();var piece=Pawn(player);
            Vector2 from=piece.anchoredPosition,to=PawnPosition(player,move.Destination);float elapsed=0;
            while(elapsed<.65f) {elapsed+=Time.deltaTime;piece.anchoredPosition=Vector2.Lerp(from,to,Mathf.SmoothStep(0,1,elapsed/.65f));yield return null;}
        }
        MovePawnTo(player,move.Destination);
    }
    Vector2 PawnPosition(int player,int cell) {
        // Side-by-side markers remain distinguishable even on the same square.
        return CellPosition(cell,board.sizeDelta)+new Vector2(player==0?-24:24,0);
    }
    void MovePawnTo(int player,int cell) {Pawn(player).anchoredPosition=PawnPosition(player,cell);}
    void UpdateHud() {
        if(turnLabel!=null) {
            turnLabel.text=session.Winner>=0?"P"+(session.Winner+1)+" MENANG":"GILIRAN P"+(session.ActivePlayer+1);
            turnLabel.color=session.ActivePlayer==0?new Color(1,.87f,.28f):new Color(.4f,.94f,1);
        }
        if(playersLabel!=null) playersLabel.text="P1  •  Kotak "+session.Position(0)+"\nP2  •  Kotak "+session.Position(1);
        MovePawnTo(0,session.Position(0));if(pawn2!=null) MovePawnTo(1,session.Position(1));
        for(int i=0;i<cameraImages.Length;i++) cameraImages[i].color=Color.white;
    }
    void ShowQuestion() {
        selected=-1;questionPopup.SetActive(true);feedbackPopup.SetActive(false);ClearSelectionStrokes();
        questionLabel.text=bank.questions[session.PendingCamera].question;
        if(popupStatus!=null) {popupStatus.text="";popupStatus.gameObject.SetActive(false);}
        submitButton.interactable=false;
        for(int i=0;i<4;i++) {optionLabels[i].text=bank.questions[session.PendingCamera].options[i];options[i].interactable=true;options[i].GetComponent<Image>().color=Color.clear;}
        Click();
    }
    public void SelectAnswer(int choice) {
        if(session==null || session.Phase!=LightQuestDuelPhase.Question || choice<0 || choice>3 || !questionPopup.activeSelf) return;
        selected=choice;
        for(int i=0;i<4;i++) {options[i].transition=Selectable.Transition.None;options[i].GetComponent<Image>().color=Color.clear;}
        if(selectionStrokes!=null) for(int i=0;i<selectionStrokes.Length;i++) if(selectionStrokes[i]!=null) selectionStrokes[i].gameObject.SetActive(i==choice);
        submitButton.interactable=true;Click();
    }
    public void SubmitAnswer(int unused) {
        if(session==null || selected<0 || session.Phase!=LightQuestDuelPhase.Question) return;
        var q=bank.questions[session.PendingCamera];bool correct=selected==q.correctIndex;
        if(!session.SubmitAnswer(correct)) return;
        questionPopup.SetActive(false);
        if(correct) {
            session.ContinueAfterAnswer();
            rewardText.text="Benar, P"+(session.ActivePlayer+1)+"!\n"+q.explanation+"\nPilih satu keuntungan:";
            foreach(var button in rewardButtons) button.interactable=true;
            rewardPopup.SetActive(true);
        } else {
            feedbackPopup.SetActive(true);
            if(feedbackBanner!=null) feedbackBanner.sprite=wrongBanner;
            if(correctBannerVisual!=null) correctBannerVisual.SetActive(false);
            if(wrongBannerVisual!=null) wrongBannerVisual.SetActive(true);
            feedbackText.text=q.wrongFeedback;
        }
        Click();
    }
    public void ContinueTurn(int unused) {
        if(session==null || session.Phase!=LightQuestDuelPhase.Feedback || !session.ContinueAfterAnswer()) return;
        feedbackPopup.SetActive(false);UpdateHud();rollButton.interactable=true;Click();
    }
    public void ChooseReward(int choice) {
        if(session==null || moving || session.Phase!=LightQuestDuelPhase.Reward) return;
        int player;LightQuestBoardMove move;
        if(!session.ChooseReward(choice,out player,out move)) return;
        foreach(var button in rewardButtons) button.interactable=false;
        rewardPopup.SetActive(false);moving=true;Click();StartCoroutine(ApplyReward(player,move));
    }
    IEnumerator ApplyReward(int player,LightQuestBoardMove move) {
        yield return AnimateMove(player,move);
        session.CompleteReward();moving=false;UpdateHud();
        if(session.Phase==LightQuestDuelPhase.Finished) Finish();else rollButton.interactable=true;
    }
    void Finish() {
        rollButton.interactable=false;questionPopup.SetActive(false);feedbackPopup.SetActive(false);rewardPopup.SetActive(false);
        finishText.text="P"+(session.Winner+1)+" MENANG!\nPemain pertama mencapai kotak 50.\n\nP1: kotak "+session.Position(0)+"  •  "+session.Turns(0)+" lemparan\nP2: kotak "+session.Position(1)+"  •  "+session.Turns(1)+" lemparan";
        finishPopup.SetActive(true);Click();
    }
    void ClearSelectionStrokes() {if(selectionStrokes!=null) foreach(var stroke in selectionStrokes) if(stroke!=null) stroke.gameObject.SetActive(false);}
    public void RestartGame(int unused) {ResetGame();Click();}
    void Click() {if(manager!=null) manager.PlayUiClick();}
    void OnDisable() {StopAllCoroutines();moving=false;}
}