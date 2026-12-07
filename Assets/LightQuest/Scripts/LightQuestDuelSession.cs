using System;

public enum LightQuestDuelPhase { Roll, Moving, Question, Feedback, Reward, Finished }

// Two local players share one board and take one roll per turn. No quiz points.
public sealed class LightQuestDuelSession
{
    readonly int[] positions = { 1, 1 };
    readonly int[] turns = { 0, 0 };
    bool rewardMovement;
    public int ActivePlayer { get; private set; }
    public int Winner { get; private set; } = -1;
    public int PendingCamera { get; private set; } = -1;
    public bool CorrectAnswer { get; private set; }
    public LightQuestDuelPhase Phase { get; private set; } = LightQuestDuelPhase.Roll;
    public int Score { get { return 0; } }
    public int Position(int player) { return positions[player]; }
    public int Turns(int player) { return turns[player]; }
    public bool TryRoll(int dice, out LightQuestBoardMove move)
    {
        move = new LightQuestBoardMove();
        if (Phase != LightQuestDuelPhase.Roll || dice < 1 || dice > 6) return false;
        int from = positions[ActivePlayer];
        bool overshoot = from + dice > LightQuestBoardRules.Finish;
        int landing = overshoot ? from : from + dice;
        int destination = overshoot ? from : LightQuestBoardRules.Destination(landing);
        move = new LightQuestBoardMove { From = from, Landing = landing, Destination = destination, Dice = dice, Overshoot = overshoot };
        positions[ActivePlayer] = destination;
        turns[ActivePlayer]++;
        PendingCamera = overshoot ? -1 : Array.IndexOf(LightQuestBoardRules.Cameras, destination);
        rewardMovement = false;
        Phase = LightQuestDuelPhase.Moving;
        return true;
    }
    public bool CompleteMove()
    {
        if (Phase != LightQuestDuelPhase.Moving || rewardMovement) return false;
        if (CheckWinner()) return true;
        if (PendingCamera >= 0) Phase = LightQuestDuelPhase.Question;
        else EndTurn();
        return true;
    }
    public bool SubmitAnswer(bool correct)
    {
        if (Phase != LightQuestDuelPhase.Question) return false;
        CorrectAnswer = correct;
        Phase = LightQuestDuelPhase.Feedback;
        return true;
    }
    public bool ContinueAfterAnswer()
    {
        if (Phase != LightQuestDuelPhase.Feedback) return false;
        if (CorrectAnswer) Phase = LightQuestDuelPhase.Reward;
        else EndTurn();
        return true;
    }
    // 0: move self forward; 1: move the opponent backward. One choice only.
    // Bonus clamps to board bounds and applies a snake/ladder at its endpoint.
    // It does not open another camera quiz in the same turn.
    public bool ChooseReward(int choice, out int player, out LightQuestBoardMove move)
    {
        player = ActivePlayer;
        move = new LightQuestBoardMove();
        if (Phase != LightQuestDuelPhase.Reward || choice < 0 || choice > 1) return false;
        if (choice == 1) player = 1 - ActivePlayer;
        int from = positions[player];
        int landing = Math.Max(1, Math.Min(LightQuestBoardRules.Finish, from + (choice == 0 ? 5 : -5)));
        int destination = LightQuestBoardRules.Destination(landing);
        positions[player] = destination;
        PendingCamera = -1;
        rewardMovement = true;
        move = new LightQuestBoardMove { From = from, Landing = landing, Destination = destination };
        Phase = LightQuestDuelPhase.Moving;
        return true;
    }
    public bool CompleteReward()
    {
        if (Phase != LightQuestDuelPhase.Moving || !rewardMovement) return false;
        if (!CheckWinner()) EndTurn();
        return true;
    }
    bool CheckWinner()
    {
        for (int i = 0; i < 2; i++) if (positions[i] == LightQuestBoardRules.Finish)
        { Winner = i; PendingCamera = -1; Phase = LightQuestDuelPhase.Finished; return true; }
        return false;
    }
    void EndTurn()
    {
        PendingCamera = -1;
        CorrectAnswer = false;
        rewardMovement = false;
        ActivePlayer = 1 - ActivePlayer;
        Phase = LightQuestDuelPhase.Roll;
    }
}
