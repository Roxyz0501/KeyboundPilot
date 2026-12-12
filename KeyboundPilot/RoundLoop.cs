namespace KeyboundPilot;

public enum LoopAction { None, Queue, Accept, StartTyping, Leave, ConfirmExit, ConfirmKeyboard, Exchange }
public enum LoopPhase { Idle, Requesting, Waiting, Playing, Leaving, Complete, Stopped, Error, Exchanging }
public readonly record struct LoopSnapshot(bool LoggedIn,bool Lobby,bool InGame,bool Loading,bool OtherQueue,
    bool Queued,bool EntryReady,bool Result,bool LeaveReady,bool ExitConfirm,bool Preparing=false,bool KeyboardWarning=false,bool WaitingForMatch=false);

/// <summary>One request per round and one response per confirmation; never retry uncertain mutations.</summary>
public sealed class RoundLoop
{
    private readonly Func<int,int,int> random;
    private int sampledExitDelay,sampledExitMin,sampledExitMax;
    public RoundLoop(Func<int,int,int>? random=null) {this.random=random??Random.Shared.Next;}
    public LoopPhase Phase {get;private set;}
    public bool Active=>Phase is LoopPhase.Requesting or LoopPhase.Waiting or LoopPhase.Playing or LoopPhase.Leaving or LoopPhase.Exchanging;
    public bool Paused {get;private set;}
    public bool WaitingForScores {get;private set;}
    // Pure display projection: never samples randomness or changes the exit deadline.
    public int? ExitWaitSeconds(long now) => Active && !left && exitReadyAt>=0 && Phase is LoopPhase.Playing or LoopPhase.Leaving
        ? (int)((Math.Max(0,sampledExitDelay-Math.Max(0,now-exitReadyAt))+999)/1000) : null;
    public bool StopAfterCurrentRequested {get;private set;}
    internal bool CanStartExchange(LoopSnapshot state)=>Phase is LoopPhase.Requesting or LoopPhase.Leaving
        && !StopAfterCurrentRequested && state.Lobby && !state.InGame && !state.Queued;
    public void RequestStopAfterCurrent() {if(Active)StopAfterCurrentRequested=true;}
    public void ToggleStopAfterCurrent() {if(Active)StopAfterCurrentRequested=!StopAfterCurrentRequested;}
    public int Total {get;private set;}
    public int Completed {get;private set;}
    public int Current=>Total==0?0:Math.Min(Total,Phase is LoopPhase.Leaving or LoopPhase.Complete?Completed:Completed+1);
    private long since,blockedAt=-1,exitReadyAt=-1;
    private bool accepted,left,confirmed,wasPreparing,keyboardConfirmed;
    public void Start(long now,int count,bool inGame)
    {Total=Math.Clamp(count,1,9999);Completed=0;Paused=StopAfterCurrentRequested=WaitingForScores=false;blockedAt=exitReadyAt=-1;accepted=left=confirmed=wasPreparing=keyboardConfirmed=false;Set(inGame?LoopPhase.Playing:LoopPhase.Requesting,now);}
    public void Stop(bool error=false) {Phase=error?LoopPhase.Error:LoopPhase.Stopped;Paused=StopAfterCurrentRequested=WaitingForScores=false;blockedAt=exitReadyAt=-1;}
    public void Pause() {if(Active)Paused=true;}
    public void Resume() {Paused=false;}
    private void Set(LoopPhase phase,long now) {Phase=phase;since=now;}
    public LoopAction Tick(long now,LoopSnapshot state,bool blocked=false,int exitDelayMs=0,bool scoresReady=true,int? exitMaximumMs=null,bool exchangeDue=false,bool exchangeFinished=false)
    {
        if(!Active)return LoopAction.None;
        if(!state.LoggedIn || state.OtherQueue) {Stop(true);return LoopAction.None;}
        // Observe a return to matchmaking even while paused or input-blocked. A hidden/disabled
        // commence button alone is not evidence of withdrawal: it also follows our acceptance.
        if(Phase==LoopPhase.Waiting && state.Lobby && !state.InGame && !state.Loading
            && state.Queued && state.WaitingForMatch && !state.EntryReady)accepted=false;
        var minimum=Math.Clamp(exitDelayMs,0,60000);
        var maximum=Math.Clamp(exitMaximumMs??minimum,minimum,60000);
        if(state.InGame && state.Result && state.LeaveReady && !state.Loading)
        {
            if(!left && (exitReadyAt<0 || minimum!=sampledExitMin || maximum!=sampledExitMax))
            {
                sampledExitMin=minimum;sampledExitMax=maximum;
                sampledExitDelay=minimum==maximum?minimum:random(minimum,maximum+1);
            }
            if(exitReadyAt<0)exitReadyAt=now;
        }
        else exitReadyAt=-1;
        WaitingForScores=!scoresReady;
        var canLeave=state.LeaveReady && exitReadyAt>=0 && now-exitReadyAt>=sampledExitDelay && scoresReady;
        if(Paused || blocked || state.Loading) {if(blockedAt<0)blockedAt=now;return LoopAction.None;}
        if(blockedAt>=0) {since+=now-blockedAt;blockedAt=-1;}
        switch(Phase)
        {
            case LoopPhase.Requesting:
                if(StopAfterCurrentRequested) {Set(LoopPhase.Complete,now);break;}
                if(!state.Lobby || state.Queued || state.InGame) {Stop(true);break;}
                if(exchangeDue){Set(LoopPhase.Exchanging,now);return LoopAction.Exchange;}
                exitReadyAt=-1;accepted=left=confirmed=wasPreparing=keyboardConfirmed=false;Set(LoopPhase.Waiting,now);return LoopAction.Queue;
            case LoopPhase.Exchanging:
                if(exchangeFinished)Set(Completed>=Total || StopAfterCurrentRequested?LoopPhase.Complete:LoopPhase.Requesting,now);
                break;
            case LoopPhase.Waiting:
                if(state.Preparing)wasPreparing=true;
                else if(wasPreparing){wasPreparing=false;since=now;}
                if(state.InGame) {Set(LoopPhase.Playing,now);return LoopAction.StartTyping;}
                if(state.Lobby && state.KeyboardWarning && !keyboardConfirmed){keyboardConfirmed=true;return LoopAction.ConfirmKeyboard;}
                if(state.EntryReady && state.Queued && !accepted) {accepted=true;return LoopAction.Accept;}
                if((!state.Queued && !accepted && now-since>(state.Preparing?120000:15000)) || now-since>1800000)Stop(true);
                break;
            case LoopPhase.Playing:
                if(state.Result)
                {Completed++;Set(LoopPhase.Leaving,now);if(canLeave){left=true;return LoopAction.Leave;}}
                else if(!state.InGame)Stop(true);
                break;
            case LoopPhase.Leaving:
                if(!state.InGame && state.Lobby && !state.Queued)
                {if(exchangeDue && !StopAfterCurrentRequested){Set(LoopPhase.Exchanging,now);return LoopAction.Exchange;}
                 Set(Completed>=Total || StopAfterCurrentRequested?LoopPhase.Complete:LoopPhase.Requesting,now);break;}
                if(state.ExitConfirm && left && !confirmed) {confirmed=true;return LoopAction.ConfirmExit;}
                if(state.Result && canLeave && !left) {left=true;return LoopAction.Leave;}
                if(now-since>120000)Stop(true);
                break;
        }
        return LoopAction.None;
    }
}
