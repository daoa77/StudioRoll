using System;
public static class DuelTests {
    static int checks, bonusWins, diceWins, overshoots;
    static bool[] cameraCoverage=new bool[5];
    static int[] winners=new int[2];
    static void Check(bool value,string message) {checks++;if(!value) throw new Exception(message);}
    static void Roll(LightQuestDuelSession s,int dice) {
        LightQuestBoardMove move;Check(s.TryRoll(dice,out move),"roll");Check(s.CompleteMove(),"move complete");
    }
    static LightQuestDuelSession AtCamera14() {
        var s=new LightQuestDuelSession();Roll(s,6);Roll(s,1);Roll(s,6);Roll(s,2);Roll(s,1);
        Check(s.ActivePlayer==0 && s.Position(0)==14 && s.Position(1)==4,"fixture positions");
        Check(s.Phase==LightQuestDuelPhase.Question,"camera phase");return s;
    }
    public static void Main() {
        LightQuestBoardMove move;int player;
        var s=new LightQuestDuelSession();
        Check(s.Position(0)==1 && s.Position(1)==1 && s.ActivePlayer==0,"initial state");
        Check(!s.TryRoll(0,out move) && !s.TryRoll(7,out move),"invalid dice");
        Check(!s.ChooseReward(0,out player,out move) && !s.SubmitAnswer(true),"premature actions");
        s=AtCamera14();Check(s.SubmitAnswer(false),"wrong");
        Check(!s.SubmitAnswer(true) && !s.ChooseReward(0,out player,out move),"no duplicate answer or wrong reward");
        Check(s.ContinueAfterAnswer() && s.ActivePlayer==1 && s.Position(0)==14 && s.Score==0,"wrong passes turn without score or movement");
        for(int choice=0;choice<2;choice++) {
            s=AtCamera14();Check(s.SubmitAnswer(true) && s.ContinueAfterAnswer(),"correct reward");
            Check(!s.TryRoll(1,out move) && !s.ContinueAfterAnswer(),"reward locks turn");
            Check(!s.ChooseReward(-1,out player,out move) && !s.ChooseReward(2,out player,out move),"invalid reward");
            Check(s.ChooseReward(choice,out player,out move) && player==choice,"reward target");
            Check(!s.ChooseReward(choice,out player,out move),"one bonus only");
            Check(s.CompleteReward() && s.ActivePlayer==1 && s.Phase==LightQuestDuelPhase.Roll,"reward passes turn");
            Check(s.Score==0 && s.PendingCamera==-1,"bonus no score or chained camera");
            Check(choice==0?s.Position(0)==19:s.Position(1)==1,"self plus five or opponent minimum one");
        }
        var random=new Random(91823);
        for(int game=0;game<400;game++) {
            s=new LightQuestDuelSession();int count=0;
            while(s.Phase!=LightQuestDuelPhase.Finished && count++<4000) {
                int active=s.ActivePlayer,other=1-active,from=s.Position(active),otherFrom=s.Position(other),turns=s.Turns(active),dice=random.Next(1,7);
                Check(s.TryRoll(dice,out move),"random roll");
                int landing=from+dice>50?from:from+dice;
                int expected=from+dice>50?from:LightQuestBoardRules.Destination(landing);
                Check(s.Position(active)==expected && s.Position(other)==otherFrom,"roll affects only current player");
                Check(s.Turns(active)==turns+1 && s.ActivePlayer==active,"turn count");
                if(from+dice>50) {overshoots++;Check(move.Overshoot && expected==from,"exact dice finish");}
                Check(!s.TryRoll(1,out move) && !s.CompleteReward(),"movement locks normal roll");
                Check(s.CompleteMove(),"complete dice animation");
                if(s.Phase==LightQuestDuelPhase.Finished) {diceWins++;continue;}
                if(s.Phase==LightQuestDuelPhase.Question) {
                    cameraCoverage[s.PendingCamera]=true;
                    Check(s.ActivePlayer==active,"quiz belongs to landing player");
                    bool correct=random.Next(3)!=0;
                    Check(s.SubmitAnswer(correct),"submit");
                    Check(!s.SubmitAnswer(!correct),"double submission");
                    Check(s.ContinueAfterAnswer(),"feedback");
                    if(correct) {
                        int choice=random.Next(2),target=choice==0?active:other,before=s.Position(target);
                        int bonusLanding=Math.Max(1,Math.Min(50,before+(choice==0?5:-5)));
                        int targetExpected=LightQuestBoardRules.Destination(bonusLanding);
                        Check(s.ChooseReward(choice,out player,out move),"choose");
                        Check(player==target && s.Position(target)==targetExpected,"bonus and endpoint transport");
                        Check(!s.ChooseReward(1-choice,out player,out move) && !s.CompleteMove(),"single reward and proper completion");
                        Check(s.CompleteReward(),"complete reward animation");
                        if(s.Phase==LightQuestDuelPhase.Finished) bonusWins++;
                    }
                }
                Check(s.Score==0,"no quiz scores");
                Check(s.Position(0)>=1 && s.Position(0)<=50 && s.Position(1)>=1 && s.Position(1)<=50,"board bounds");
                if(s.Phase!=LightQuestDuelPhase.Finished) Check(s.ActivePlayer==other && s.Phase==LightQuestDuelPhase.Roll,"alternating turns");
            }
            Check(s.Winner>=0 && s.Position(s.Winner)==50,"game terminates at winner");winners[s.Winner]++;
            Check(!s.TryRoll(1,out move) && !s.SubmitAnswer(true) && !s.ChooseReward(0,out player,out move),"winner locks match");
        }
        foreach(bool covered in cameraCoverage) Check(covered,"all five cameras exercised");
        Check(winners[0]>0 && winners[1]>0 && bonusWins>0 && diceWins>0 && overshoots>0,"both players and finish paths exercised");
        Console.WriteLine("PASS: "+checks+" assertions; 400 full matches; P1 wins "+winners[0]+", P2 wins "+winners[1]+"; bonus wins "+bonusWins+", dice wins "+diceWins+".");
    }
}
