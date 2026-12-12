using KeyboundPilot;

internal static class FrameTests
{
    public static void Run(Action<bool,string> check)
    {
        var typing=new TypingSession((min,_)=>min,(min,_)=>min);
        var sent=new List<char>();
        int reads=0;
        void Frame(long now,string? candidate=null,bool visible=true,string text="",bool paused=false)
        {
            if(!typing.BeginTick(now,true,paused))return;
            reads++;
            typing.TickReady(now,candidate,visible,100,100,c=>{sent.Add(c);return true;},false,text,200,false,200,null);
        }
        Frame(0);
        check(reads==0,"a stopped session requests no text");
        typing.Start(0);
        Frame(0);Frame(99,"ABC");
        check(reads==1 && typing.CurrentWord.Length==0,"empty prompt search waits 100 ms");
        Frame(100,"ABC");Frame(149);Frame(150,paused:true);Frame(4149,paused:true);
        check(reads==2 && sent.Count==0,"no reads during key delay or prohibition");
        Frame(4150);Frame(4199);
        check(reads==2,"resume keeps remaining key delay");
        Frame(4200);
        check(reads==3 && sent.SequenceEqual("A"),"resume sends exactly at shifted deadline");
        Frame(4299,visible:false,text:"A");Frame(4300,visible:false,text:"A");
        check(reads==4 && sent.SequenceEqual("A\b"),"disappearing target clears instead of typing");
        Frame(4400,visible:false);Frame(4401,"D");Frame(4501);Frame(4601);
        check(typing.Submitted && sent.SequenceEqual("A\bD\r"),"next target starts only after clear");
        Frame(4701);Frame(4800,"E");
        check(typing.Status=="BetweenWords" && typing.CurrentWord.Length==0,"submission wait preserved");
        Frame(4801,"E");
        check(typing.CurrentWord=="E","new prompt read at submission wait boundary");
        typing.PauseByUser();var before=reads;Frame(4810);Frame(4901);
        check(reads==before,"manual pause avoids text reads");
        typing.Stop();Frame(5000);
        check(reads==before && !typing.Running,"manual stop remains stopped");
        typing.Start(6000);typing.ConfigureMistypes(true,1,1);Frame(6000,"A");Frame(6100);
        typing.ConfigureMistypes(false,1,1);Frame(6101,text:"b");
        check(typing.Recovering && sent[^1]=='\b',"cancelled mistype overrides a pending key delay");

        var a=new KtgWord(1,"A",0,"呪いの視線",90,0,ScreenY:50);
        var b=a with {EntityId=2,Word="B",Cast="動体感知ジャマー",Progress=99};
        var c=a with {EntityId=3,Progress=89};
        var policy=new EncounterPolicy();
        policy.Update(0,[a,b,c]);
        check(policy.Update(10,[a with {Cast=""},c with {Cast=""}]) && policy.PauseUntil==4010,"simultaneous cast endings and removal");
        check(!policy.Update(11,[a,b,c]) && policy.Paused(4009) && !policy.Paused(4010),"no duplicate extension");
        check(!policy.Update(4010,[c with {Cast=""}]),"interruption and vanished casts do not trigger");
        var motion=new TargetMotion();var seen=new SeenPrompts();
        motion.Update(0,[a,b,c]);seen.Update([a,b,c],[new(1,"A",true),new(2,"B",true),new(3,"C",true)]);
        var changed=a with {Word="Z",ScreenY=52};
        var hidden=b with {Visible=false};
        var moving=motion.Update(1,[changed,hidden]);
        seen.Update(moving,[]);
        check(!seen.Contains(a) && !seen.Contains(b) && !seen.Contains(c),"all stale observations removed in one scan");
        check(moving[0].Moving && !moving[1].Moving && !a.Moving,"motion does not mutate input snapshots");
        check(!motion.Update(2,[b with {ScreenY=70}])[0].Moving,"hidden targets lose motion history");

        var config=new Configuration { ObstructionIntervalEnabled=true };
        var normal=config.NormalInput;var obstructed=config.ObstructionInput;
        check(ReferenceEquals(normal,config.NormalInput) && ReferenceEquals(obstructed,config.ObstructionInput),"reuse immutable settings");
        config.BetweenWordsMs=90;config.MistypeInterval=30;config.MistypeEnabled=true;
        check(config.NormalInput==new InputSettings(80,150,90,90,true,25,35) && config.ObstructionInput==new InputSettings(150,250,90,90,true,25,35),"legacy fallback changes visible immediately");
        config.SetNormalInput(new(30,70,170,250,false,1,9));
        config.ObstructionMinimumMs=80;config.ObstructionMaximumMs=270;
        check(config.NormalInput==new InputSettings(30,70,170,250,false,1,9) && config.ObstructionInput==new InputSettings(80,270,170,250,false,1,9),"all bounds update without stale cache");
        config.ObstructionSettings=normal;
        check(config.ResolveInput(true,null)==normal,"explicit profile replaces fallback immediately");

        var loop=new RoundLoop();
        var lobby=new LoopSnapshot(true,true,false,false,false,false,false,false,false,false);
        var game=lobby with {Lobby=false,InGame=true};
        loop.Start(0,1,false);
        check(loop.CanStartExchange(lobby) && !loop.CanStartExchange(lobby with {Queued=true}),"exchange selection only before queue");
        loop.Tick(1,lobby);
        check(!loop.CanStartExchange(lobby),"no selection while matching");
        loop.Tick(2,game);
        check(!loop.CanStartExchange(game),"no selection while playing");
        loop.Tick(3,game with {Result=true});
        check(!loop.CanStartExchange(game) && loop.CanStartExchange(lobby),"final exchange available after return");
        loop.ToggleStopAfterCurrent();
        check(!loop.CanStartExchange(lobby),"stop request prevents final exchange");
        loop.ToggleStopAfterCurrent();
        check(loop.Tick(4,lobby,exchangeDue:loop.CanStartExchange(lobby))==LoopAction.Exchange && !loop.CanStartExchange(lobby),"no duplicate selection during exchange");
    }
}
