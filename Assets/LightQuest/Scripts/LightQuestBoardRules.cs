using System;

// Independent of Unity so movement, transports and quiz scoring can be tested directly.
public static class LightQuestBoardRules
{
    public const int Finish = 50;
    // Order follows the five snake artwork colors: orange, purple, green, blue, pink.
    public static readonly int[] SnakeHeads = {36,47,12,23,16};
    public static readonly int[] SnakeTails = {25,34,9,18,5};
    public static readonly int[] LadderFeet = {3,8,27,32,39};
    public static readonly int[] LadderTops = {18,13,34,49,42};
    public static readonly int[] Cameras = {14,19,26,31,45};
    public static int Destination(int cell) {
        int i=Array.IndexOf(SnakeHeads,cell);if(i>=0) return SnakeTails[i];
        i=Array.IndexOf(LadderFeet,cell);return i>=0?LadderTops[i]:cell;
    }
    // Revised board: start at bottom right and alternate direction on every row.
    public static int RowFromBottom(int cell) { return (cell-1)/10; }
    public static int Column(int cell) { int c=(cell-1)%10;return RowFromBottom(cell)%2==0?9-c:c; }
    // Measured grid boundaries in the revised 1690x931 source image.
    static readonly float[] XEdges={47,210,367,526,685,848,1008,1168,1329,1489,1643};
    static readonly float[] YEdges={47,223,393,561,723,884};
    public static float CellX(int cell) {int c=Column(cell);return (XEdges[c]+XEdges[c+1])*.5f/1690f;}
    public static float CellY(int cell) {int r=4-RowFromBottom(cell);return (YEdges[r]+(YEdges[r+1]-YEdges[r])*.68f)/931f;}
    public static float CellArtY(int cell) {int r=4-RowFromBottom(cell);return (YEdges[r]+(YEdges[r+1]-YEdges[r])*.69f)/931f;}
    public static float CellWidth(int cell) {int c=Column(cell);return (XEdges[c+1]-XEdges[c])/1690f;}
    public static float CellHeight(int cell) {int r=4-RowFromBottom(cell);return (YEdges[r+1]-YEdges[r])/931f;}
}

public struct LightQuestBoardMove
{
    public int From, Landing, Destination, Dice;
    public bool Overshoot;
}

public sealed class LightQuestBoardSession
{
    public int Position { get; private set; } = 1;
    public int Turns { get; private set; }
    public int Score { get; private set; }
    public int PendingCamera { get; private set; } = -1;
    public bool AnswerSubmitted { get; private set; }
    public bool Finished { get { return Position==LightQuestBoardRules.Finish; } }
    readonly bool[] credited = new bool[5];
    public int MasteredCameras { get { int count=0;foreach(bool b in credited) if(b) count++;return count; } }
    public bool IsCredited(int index) { return credited[index]; }
    public bool TryRoll(int dice,out LightQuestBoardMove move) {
        move=new LightQuestBoardMove();
        if(dice<1 || dice>6 || Finished || PendingCamera>=0) return false;
        move.From=Position;move.Dice=dice;move.Overshoot=Position+dice>50;
        move.Landing=move.Overshoot?Position:Position+dice;
        move.Destination=move.Overshoot?Position:LightQuestBoardRules.Destination(move.Landing);
        Position=move.Destination;Turns++;
        if(!move.Overshoot) PendingCamera=Array.IndexOf(LightQuestBoardRules.Cameras,Position);
        AnswerSubmitted=false;return true;
    }
    public bool SubmitAnswer(bool correct) {
        if(PendingCamera<0 || AnswerSubmitted) return false;
        AnswerSubmitted=true;
        if(correct && !credited[PendingCamera]) {credited[PendingCamera]=true;Score+=20;}
        return true;
    }
    public bool ContinueAfterAnswer() {
        if(PendingCamera<0 || !AnswerSubmitted) return false;
        PendingCamera=-1;AnswerSubmitted=false;return true;
    }
}

[Serializable]
public sealed class LightQuestQuestionBank { public string source; public LightQuestQuestion[] questions; }
[Serializable]
public sealed class LightQuestQuestion {
    public string question;
    public string[] options;
    public int correctIndex;
    public string explanation;
    public string wrongFeedback;
}
