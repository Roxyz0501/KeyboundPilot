using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Command;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using Dalamud.Game.Inventory.InventoryEventArgTypes;
using Roxyz0501.Dalamud.CommonUi;

namespace KeyboundPilot;

public sealed class Plugin : IDalamudPlugin
{
    private readonly StandardPluginInfo dependencyInfo = new(new PluginDependency("vnavmesh", "vnavmesh", false,
        new InfoText("Automatic movement to reception and exchange NPCs.", "参加受付・交換NPCへの自動移動。", "Automatischer Weg zu Anmeldung und Tausch-NPCs.", "Déplacement automatique vers les PNJ d’inscription et d’échange.", "참가 접수 및 교환 NPC로 자동 이동.", "自动移动至参加接待及兑换NPC。", "自動移動至參加接待及兌換NPC。")));
    private readonly StandardPluginCommands commandsTab = PilotCommands.Create();
    private readonly IDalamudPluginInterface pi;
    private readonly ICommandManager commands;
    private readonly IFramework framework;
    private readonly IClientState client;
    private readonly IPlayerState playerState;
    private readonly ITextureProvider textures;
    private readonly IDataManager data;
    private readonly IPluginLog log;
    private readonly ConfigurationStore settings;
    private readonly Configuration config;
    private readonly LocalizedFonts fonts;
    private readonly GameReader reader;
    private readonly TypingSession typing = new();
    private readonly Func<char,bool> sendKey;
    private readonly System.Action onSubmitted;
    private bool hasContentState,loopCleanupPending;
    private readonly ImeInput ime = new();
    private readonly EncounterPolicy encounter = new();
    private readonly AutomationLifecycle automation = new();
    private readonly RoundLoop loop=new();
    private readonly ExchangeCatalog exchangeCatalog;
    private readonly ExchangeHoldings exchangeHoldings;
    private readonly IGameInventory gameInventory;
    private readonly HoldingsRefresh holdingsRefresh;
    private bool captureHoldingsStorage=true;
    private readonly IAddonLifecycle addonLifecycle;
    private bool loopWasActive;
    private int exchangeDeferredRound=-1;
    private readonly ExchangeShop exchangeShop;
    private readonly ExchangeLedger exchangeLedger;
    private readonly ExchangeSession exchangeSession=new();
    private readonly ExchangePanel exchangePanel=new();
    private readonly Dictionary<uint,ExchangeObservation> exchangeObservations=new();
    private int? exchangeCurrency;
    private long exchangeSample;
    private long exchangeDataWait=-1;
    private ulong exchangeCharacter;
    private bool exchangeVisible;
    private ExchangeObservation ExchangeObserved(uint id)
    {
        var held=exchangeHoldings.Total(id);
        return exchangeObservations.GetValueOrDefault(id,new(ExchangeKnowledge.Unknown,-1,false)) with {TotalOwned=held.Count,OwnedComplete=held.Complete};
    }
    private void RefreshHoldings(bool captureStorage=true)
    {
        if(!client.IsLoggedIn || Loading || !ExchangeHoldings.InventoryReady){holdingsRefresh.Invalidate();return;}
        exchangeHoldings.Refresh(playerState.ContentId,exchangeCatalog.Items,captureStorage || captureHoldingsStorage);
        captureHoldingsStorage=false;
        holdingsRefresh.Complete(Environment.TickCount64);
    }
    private void InventoryChanged(IReadOnlyCollection<InventoryEventArgs> changes)
    {
        if(stopping)return;
        foreach(var change in changes)
        {
            // Raw events preserve both ends of moves/removals; ignore repair and spiritbond-only changes.
            if(change is InventoryItemChangedArgs modified && modified.Item.ItemId==modified.OldItemState.ItemId
                && modified.Item.Quantity==modified.OldItemState.Quantity)continue;
            if(holdingsRefresh.Tracks((uint)change.Item.ContainerType,change.Item.BaseItemId)
                || change is InventoryItemChangedArgs old && holdingsRefresh.Tracks((uint)old.OldItemState.ContainerType,old.OldItemState.BaseItemId))
            {holdingsRefresh.Invalidate();break;}
        }
    }
    private void StorageClosed(Dalamud.Game.Addon.Lifecycle.AddonEvent _,Dalamud.Game.Addon.Lifecycle.AddonArgTypes.AddonArgs args)
    {try{exchangeHoldings.CaptureStorage(client.IsLoggedIn?playerState.ContentId:0);holdingsRefresh.Invalidate();}catch(Exception ex){log.Warning(ex,"Exchange storage snapshot unavailable");}}
    private ExchangeItem? NextExchange()=>ExchangePolicy.Next(exchangeCatalog.Items,config.Exchange,exchangeCurrency??0,exchangeLedger.Completed,ExchangeObserved);
    private void ResetExchange(){exchangeSession.Stop();exchangeShop.Reset();exchangeDataWait=-1;}
    private readonly ScoreSession scores=new();
    private readonly ScoreReader scoreReader;
    private readonly ScoreHistory scoreHistory;
    private readonly ScorePanel scorePanel;
    private long scoreSample,scoreExitWait=-1;
    private int scoreFailures;
    private bool scoreErrorShown,wasScoreInGame;
    private readonly ActivityKeeper activity=new();
    private readonly LoopGameUi loopUi;
    private readonly ICondition condition;
    private readonly IObjectTable objects;
    private bool visuallyObstructed;
    private long loopSample;
    private string controlGate="Idle";
    private string preparedWord="";
    private uint currentEntity;
    private readonly DiagnosticRecorder diagnostics;
    private readonly DiagnosticReader diagnosticReader;
    private bool diagnosticAttempted;
    private long lastDiagnosticSample;
    private readonly CommandInfo command;
    private readonly CancellationTokenRegistration shutdown, unload;
    private readonly object executionGate = new();
    private volatile bool stopping;
    private bool open, disposed;
    private long scanned;
    private uint territory;
    private bool inContent;
    private int failures;
    private bool uiCaptures;
    private ActivitySnapshot activitySnapshot;
    private long activitySample;

    public Plugin(IDalamudPluginInterface pi, ICommandManager commands, IFramework framework,
        IClientState client, IPlayerState playerState, ITextureProvider textures, IAddonLifecycle addonLifecycle, IDataManager data, IGameGui gui, IPluginLog log, IGameLifecycle lifecycle, ICondition condition, IObjectTable objects, IGameInventory gameInventory)
    {
        this.pi = pi; this.commands = commands; this.framework = framework;
        this.client = client;this.playerState=playerState;this.textures=textures; this.data = data; this.log = log;this.condition=condition;this.objects=objects;loopUi=new LoopGameUi(gui,data,objects,pi);
        Loc.CheckCompleteness();
        settings = new ConfigurationStore(pi.ConfigFile.FullName, ex => { log.Error(ex, "Configuration saving stopped"); open = true; },
            onFinalFailure: ex => { log.Error(ex, "Final configuration flush failed"); open = true; });
        config = settings.Configuration;
        if(config.RecordDiagnostics){config.RecordDiagnostics=false;settings.Update(config);}
        if (!Loc.IsSupported(config.Language))
        {
            config.Language = Loc.FromGame(client.ClientLanguage) ?? Loc.Normalize(pi.UiLanguage) ?? "en";
            settings.Update(config);
        }
        reader = new GameReader(gui);
        sendKey=SendKey;
        onSubmitted=()=>activity.OnSubmission(Environment.TickCount64,ContentActivity.Touch);
        scoreReader=new ScoreReader(gui);
        exchangeCatalog=new(data);exchangeShop=new(gui,objects,pi,exchangeCatalog);
        exchangeHoldings=new(data,exchangeCatalog.Items);this.addonLifecycle=addonLifecycle;
        holdingsRefresh=new(exchangeCatalog.Items.Select(i=>i.Id));this.gameInventory=gameInventory;
        addonLifecycle.RegisterListener(Dalamud.Game.Addon.Lifecycle.AddonEvent.PreFinalize,["MiragePrismPrismBox","Cabinet","CabinetWithdraw"],StorageClosed);
        exchangeLedger=new(Path.Combine(pi.GetPluginConfigDirectory(),"exchanges"));
        scoreHistory=new ScoreHistory(Path.Combine(pi.GetPluginConfigDirectory(),"scores"));
        scorePanel=new ScorePanel(scoreHistory);
        if(client.TerritoryType!=LoopGameUi.GameTerritory)scoreHistory.EndSession();
        diagnostics = new DiagnosticRecorder(Path.Combine(pi.GetPluginConfigDirectory(),"diagnostics"));
        diagnosticReader = new DiagnosticReader(gui);
        fonts = new LocalizedFonts(pi.UiBuilder.FontAtlas,log,
            Loc.Codes.Select(commandsTab.GetFontText).Append(DependencyFontText.Value).Append(diagnostics.DirectoryPath));
        open = settings.Recovered || settings.LoadWarning != null;
        command = new CommandInfo((_, args) =>
        {
            if (PilotCommands.IsStop(args)) StopByUser();
            else open = true;
        }) { HelpMessage = T("CommandHelp") };
        commands.AddHandler(PilotCommands.Root, command);
        framework.Update += Update;
        pi.UiBuilder.Draw += Draw;
        pi.UiBuilder.OpenMainUi += Open;
        pi.UiBuilder.OpenConfigUi += Open;
        client.Logout += Logout;
        gameInventory.InventoryChangedRaw += InventoryChanged;
        shutdown = lifecycle.GameShuttingDownToken.Register(Stop);
        unload = lifecycle.DalamudUnloadingToken.Register(Stop);
    }
    private bool UiBlocked => Keyboard.ForegroundGame && uiCaptures;
    private bool Loading => condition[ConditionFlag.BetweenAreas] || condition[ConditionFlag.BetweenAreas51];
    private bool InputAllowed => config.DirectInput || Keyboard.ForegroundGame;
    private bool EscapePressed => Keyboard.ForegroundGame && Keyboard.Escape;
    private bool ModifierPressed => Keyboard.ForegroundGame && Keyboard.Modifier;
    private string T(string key) => Loc.Get(config.Language, key);
    private void Open() => open = true;
    private void Logout(int type, int code) { lock (executionGate) { ResetExchange();exchangeHoldings.Select(0);exchangeLedger.Select(0);scores.SetRecording(config.RecordScores);scores.End(scoreHistory.Add);scoreHistory.EndSession();scoreHistory.Flush();activity.End();loop.Stop();loopUi.CancelQueuePreparation();typing.Stop(); Keyboard.Release(true); ime.Restore(); encounter.Reset(); automation.Reset(); reader.Clear(); diagnostics.Stop();diagnosticReader.Reset();diagnosticAttempted=false;settings.Flush(); } }
    private void Stop() { lock (executionGate) { stopping = true;ResetExchange();exchangeLedger.Dispose();scores.SetRecording(config.RecordScores);scores.End(scoreHistory.Add);scorePanel.Dispose();scoreHistory.Dispose();activity.End();loop.Stop();loopUi.CancelQueuePreparation(); typing.Stop(); Keyboard.Release(true);ime.Restore();diagnostics.Dispose(); settings.Dispose(); } }
    private bool IsContent()
    {
        if (!client.IsLoggedIn) return false;
        if (territory != client.TerritoryType || territory == 0)
        {
            territory = client.TerritoryType;
            inContent = data.GetExcelSheet<TerritoryType>().GetRowOrDefault(territory)?.TerritoryIntendedUse.RowId == 65;
        }
        return inContent;
    }
    private void Update(IFramework _)
    {
        lock (executionGate) UpdateCore();
    }
    private void StartTyping(long now,string source)
    {
        activity.Begin();automation.Start(now);activity.Reset();failures=0;scanned=0;reader.ResetFocus();
        if(typing.Running && typing.ManualPaused)typing.ResumeByUser();
        else {preparedWord="";currentEntity=0;typing.Start(now);}
        controlGate="Starting";
        diagnostics.Event("typing_start",new {source});
    }
    private void StopByUser()
    {
        ResetExchange();activity.End();loop.Stop();loopUi.CancelQueuePreparation();activity.Reset();automation.Suppress();typing.Stop();controlGate="ManualStop";Keyboard.Release(true);ime.Restore();
    }
    private void PauseByUser(){activity.End();loop.Pause();typing.PauseByUser();controlGate="ManualPause";Keyboard.Release(true);}
    private void ResumeLoop(){activity.Begin();loop.Resume();typing.ResumeByUser();reader.ResetFocus();}
    private bool SendKey(char c)=>!stopping && !Loading && IsContent() && !UiBlocked && !encounter.Paused(Environment.TickCount64)
        && reader.FocusedNow() && (c=='\b' || reader.StillVisible(typing.CurrentWord,currentEntity))
        && (config.DirectInput?reader.SendDirect(c):(c==TypingSession.LatinModeKey?ime.Prepare(false):Keyboard.Send(c,typing.ExactCase)));
    private void UpdateCore()
    {
        if(stopping)return;
        settings.Tick();
        try
        {
            var now=Environment.TickCount64;
            if(open && config.ShowDebug && now-activitySample>=250){activitySnapshot=ContentActivity.Read();activitySample=now;}
            if(activity.Requested && EscapePressed){StopByUser();return;}
            var inGame=IsContent();
            UpdateScores(now,inGame);
            if(!inGame)activity.End();
            activity.Tick(now,inGame && !Loading && !reader.ContentComplete && activity.Requested && !typing.ManualPaused && !loop.Paused,ContentActivity.Touch);
            if(!Keyboard.Release()) {typing.Stop("SendFailed");controlGate="KeyReleaseFailed";if(loop.Active)loop.Stop(true);return;}
            RefreshExchange(now);
            UpdateLoop(now);
            if(loopWasActive && !loop.Active)RefreshHoldings();
            loopWasActive=loop.Active;

            if(!inGame)
            {
                automation.Reset();
                if(hasContentState){reader.Clear();encounter.Reset();hasContentState=false;}
                if(typing.Running){typing.Stop("Completed");controlGate="OutsideContent";}
                return;
            }
            hasContentState=true;
            var needsRead=typing.Running || loop.Active || activity.Requested || (open && config.ShowDebug) || (config.AutoStart && !automation.Consumed);
            if(needsRead && !Loading && now-scanned>=50) {reader.Refresh(config.ExcludeUnseenPrompts,config.LowHpEnabled);visuallyObstructed=objects.LocalPlayer?.StatusList.Any(s=>VisualObstruction.IsStatus(s.StatusId)) == true;scanned=now;}
            if(reader.ContentComplete) {activity.End();automation.Suppress();typing.Stop("Completed");controlGate="ContentComplete";Keyboard.Release(true);return;}
            if(encounter.Update(now,reader.Enemies))diagnostics.Event("input_prohibition_cast_end",new {waitMs=4000,source="cast_disappeared_after_90_percent"});
            if(!typing.Running)
            {
                ime.Restore();preparedWord="";currentEntity=0;
                if(inGame && EscapePressed)automation.Suppress();
                if(loop.Active || !config.AutoStart || automation.Consumed)return;
                var playable=!Loading && reader.Available && reader.InputEnabled && reader.Words.Count>0;
                if(automation.TryAutoStart(inGame,config.AutoStart,playable,
                    !UiBlocked && InputAllowed && !ModifierPressed && !EscapePressed && !reader.CompetingFocus()))
                    StartTyping(now,"game_started");
                else return;
            }
            var gate=automation.Evaluate(now,inGame,EscapePressed,InputAllowed,ModifierPressed,
                !Loading && reader.InputEnabled && reader.Available,UiBlocked,reader.CompetingFocus());
            controlGate=gate.ToString();
            if(gate==RunGate.Escape) {StopByUser();return;}
            if(gate!=RunGate.Run)
            {
                reader.ResetFocus();
                Keyboard.Release(true);
                typing.BeginTick(now,true,paused:true);return;
            }
            var paused=encounter.Paused(now) || typing.ManualPaused || (config.DirectInput && ime.Inspect(true).Composing);
            var focused=!typing.NeedsInputFocus || (!paused && reader.EnsureFocus(now));
            if(typing.CurrentWord.Length==0) {preparedWord="";currentEntity=0;}
            if(!config.DirectInput && !paused && focused && !typing.Recovering && typing.NeedsPreparation && preparedWord!=typing.CurrentWord)
            {
                if(!string.IsNullOrEmpty(reader.EvaluatedText())) {controlGate="ExistingInput";typing.RecoverIme(now);return;}
                if(!ime.Prepare(typing.Japanese)) {controlGate="ImePreparation";typing.RecoverIme(now);return;}
                preparedWord=typing.CurrentWord;controlGate="ImeSettling";return;
            }
            if(config.DirectInput && focused && !paused && typing.NeedsPreparation && !string.IsNullOrEmpty(reader.EvaluatedText()))
            {typing.RecoverIme(now);return;}
            var imeState=config.DirectInput?default:ime.Inspect();
            if(!config.DirectInput && !paused && focused && !typing.Recovering && typing.Japanese && !typing.Submitted && preparedWord.Length>0 && (!imeState.Available || !imeState.Open || (imeState.Conversion&3)!=1))
            {controlGate="ImeState";typing.RecoverIme(now);return;}
            var previousWord=typing.CurrentWord;
            controlGate=typing.ManualPaused?"ManualPause":paused?"JammerWait":!focused?"FocusWait":"Typing";
            var inputSettings=config.ResolveInput(visuallyObstructed,reader.HealthPercent);
            typing.ConfigureMistypes(inputSettings.MistypeEnabled,inputSettings.TypoMin,inputSettings.TypoMax);
            if(typing.BeginTick(now,true,paused || !focused))
            {
                var candidate=previousWord.Length==0 && reader.Words.Count!=0?reader.Words[0]:null;
                var visible=previousWord.Length!=0 && reader.StillVisible(previousWord,currentEntity);
                typing.TickReady(now,candidate,visible,inputSettings.MinimumMs,inputSettings.MaximumMs,sendKey,
                    imeState.Composing,reader.EvaluatedText(),inputSettings.WaitMin,config.DirectInput,inputSettings.WaitMax,onSubmitted);
                if(previousWord.Length==0 && typing.CurrentWord.Length>0)currentEntity=reader.Source(typing.CurrentWord);
            }
            failures=0;
        }
        catch(Exception ex)
        {
            exchangeShop.Suspend();exchangeSession.Fail();controlGate="Exception";if(loop.Active)loop.Stop(true);loopUi.CancelQueuePreparation();typing.Stop("Fault");open=true;
            if(++failures<=3)log.Error(ex,"Keybound read stopped; restart is manual");
        }
        finally {if(!typing.Running){ime.Restore();if(loop.Active && loop.Phase==LoopPhase.Playing && typing.Status!="Completed")loop.Stop(true);}}
    }
    private void UpdateScores(long now,bool inGame)
    {
        scores.SetRecording(config.RecordScores);
        if(!inGame)
        {
            if(scores.Active)scores.End(scoreHistory.Add);
            if(wasScoreInGame)scoreHistory.EndSession();
            wasScoreInGame=false;scoreFailures=0;return;
        }
        wasScoreInGame=true;
        if(!config.RecordScores){scoreFailures=0;scoreExitWait=-1;return;}
        if(scoreHistory.Error!=null && !scoreErrorShown){scoreErrorShown=true;open=true;log.Warning("Score history saving stopped; use Retry in Score history.");}
        if(scoreHistory.Error==null)scoreErrorShown=false;
        if(Loading || now-scoreSample<250 || scoreFailures>=3)return;
        scoreSample=now;
        try
        {
            var name=objects.LocalPlayer?.Name.TextValue;
            if(string.IsNullOrWhiteSpace(name))return;
            if(!scores.Active){var marker=scoreHistory.BeginSession(name);scores.Begin(name,marker.Id,marker.Result);}
            var sample=scoreReader.Read(name);
            scores.Observe(now,null,sample.ResultVisible,sample.Rows,scoreHistory.Add);scoreFailures=0;
        }
        catch(Exception ex){if(++scoreFailures==3){log.Error(ex,"Score reading stopped for this game");open=true;}}
    }
    private void StartLoop()
    {
        if(!loopUi.Supported || !client.IsLoggedIn || client.TerritoryType is not (LoopGameUi.LobbyTerritory or LoopGameUi.GameTerritory))return;
        var now=Environment.TickCount64;
        StopByUser();RefreshHoldings();loop.Start(now,config.LoopCount,IsContent());exchangeDeferredRound=-1;loopWasActive=true;loopSample=0;scoreExitWait=-1;
        if(IsContent())StartTyping(now,"loop_current_game");
    }
    private void UpdateLoop(long now)
    {
        if(!loop.Active)
        {
            if(loopCleanupPending || exchangeSession.Active)
            {
                loopUi.CancelQueuePreparation();exchangeShop.Suspend();
                if(exchangeSession.Active)exchangeSession.Fail();
                loopCleanupPending=false;
            }
            return;
        }
        loopCleanupPending=true;
        if(Keyboard.ForegroundGame && Keyboard.Escape){StopByUser();return;}
        if(now-loopSample<200)return;loopSample=now;
        var loading=condition[ConditionFlag.BetweenAreas] || condition[ConditionFlag.BetweenAreas51];
        if(loop.Paused || loading || !InputAllowed || ModifierPressed || UiBlocked){loopUi.SuspendTravel();exchangeShop.Suspend();}
        var snapshot=loopUi.Read(client.IsLoggedIn,client.TerritoryType,loading);
        var scoresReady=true;
        if(!snapshot.Result || !config.RecordScores)scoreExitWait=-1;
        else
        {
            if(scoreExitWait<0)scoreExitWait=now;
            if(now-scoreExitWait<5000 && scoreFailures<3 && (!scores.ResultSeen || !scores.ReadyToLeave(now)))scoresReady=false;
        }
        var blocked=!InputAllowed || ModifierPressed || UiBlocked;
        if(loop.Phase==LoopPhase.Waiting && !loop.Paused && !blocked && !loading && snapshot.LoggedIn && !snapshot.OtherQueue && !snapshot.InGame && !snapshot.KeyboardWarning
            && !loopUi.AdvanceQueue(now,client.TerritoryType))loop.Stop(true);
        if(loop.Phase==LoopPhase.Exchanging)
        {
            if(!snapshot.LoggedIn || !snapshot.Lobby || snapshot.Queued || snapshot.OtherQueue){exchangeSession.Fail();loop.Stop(true);return;}
            var nextExchange=NextExchange();
            var batch=nextExchange==null?0:ExchangePolicy.BatchSize(nextExchange,config.Exchange,exchangeCurrency??0,exchangeLedger.Completed(nextExchange.Id),ExchangeObserved(nextExchange.Id));
            var previousStep=exchangeSession.Step;
            exchangeSession.Tick(now,blocked || loop.Paused || loading,config.Exchange.Enabled,exchangeLedger,nextExchange,exchangeCurrency,
                id=>ExchangeCatalog.Observe(exchangeCatalog.Items.Single(i=>i.Id==id)),exchangeShop.Approach,exchangeShop.Matches,
                item=>exchangeShop.Select(item,exchangeLedger.Current?.Pending?.Quantity??0),
                item=>exchangeShop.Confirm(item,exchangeLedger.Current?.Pending?.Quantity??0),()=>exchangeShop.DialogOpen,exchangeShop.Close,batch,exchangeShop.Prepare);
            if(previousStep is ExchangeStep.Confirm or ExchangeStep.Acknowledge && exchangeSession.Step==ExchangeStep.Commit)
                RefreshHoldings(false);
            if(exchangeSession.Deferred && exchangeDeferredRound!=loop.Completed)
            {exchangeDeferredRound=loop.Completed;log.Warning("Exchange deferred before purchase at {Step}: {Shop}",previousStep,exchangeShop.Describe());}
            if(exchangeSession.Step==ExchangeStep.Failed){log.Warning("Exchange stopped at {Step}: {Shop}; ledger={Ledger}",previousStep,exchangeShop.Describe(),exchangeLedger.Error??"ok");exchangeShop.Suspend();loop.Stop(true);open=true;return;}
        }
        var due=loop.CanStartExchange(snapshot) && exchangeCatalog.Supported && exchangeLedger.Ready && exchangeLedger.Current!.Pending==null && config.Exchange.Enabled
            && exchangeDeferredRound!=loop.Completed && exchangeCurrency>=config.Exchange.Threshold && NextExchange()!=null;
        // Do not submit a new queue while enabled exchange data or a previous transaction is unresolved.
        if(loop.Phase==LoopPhase.Requesting && config.Exchange.Enabled)
        {
            if(exchangeLedger.Error!=null || exchangeLedger.Ready && exchangeLedger.Current!.Pending!=null || !exchangeCatalog.Supported)
            {exchangeSession.Fail();loop.Stop(true);open=true;return;}
            if(!exchangeLedger.Ready || exchangeCurrency==null)
            {
                if(exchangeDataWait<0)exchangeDataWait=now;
                if(now-exchangeDataWait>15000){exchangeSession.Fail();loop.Stop(true);open=true;}
                return;
            }
            exchangeDataWait=-1;
        }
        var action=loop.Tick(now,snapshot,blocked,config.ExitMin,scoresReady,config.ExitMax,due,exchangeSession.Step==ExchangeStep.Done);
        if(action==LoopAction.Exchange){RefreshHoldings();exchangeShop.Reset();exchangeSession.Start(now);return;}
        if(action==LoopAction.StartTyping)StartTyping(now,"loop_entry");
        else if(action!=LoopAction.None && !loopUi.Execute(action,client.TerritoryType))loop.Stop(true);
        if(loop.Phase is LoopPhase.Error or LoopPhase.Complete){loopUi.CancelQueuePreparation();automation.Suppress();typing.Stop(loop.Phase==LoopPhase.Complete?"Completed":"Fault");Keyboard.Release(true);}
    }
    private void RefreshExchange(long now)
    {
        exchangeLedger.Poll();
        var id=client.IsLoggedIn?playerState.ContentId:0;
        if(id!=exchangeCharacter)
        {ResetExchange();exchangeLedger.Select(0);exchangeCharacter=id;exchangeHoldings.Select(id);exchangeObservations.Clear();exchangeCurrency=null;exchangeSample=0;holdingsRefresh.Reset();captureHoldingsStorage=true;}
        if(holdingsRefresh.Pending && holdingsRefresh.Due(now,id!=0 && !Loading && objects.LocalPlayer!=null && ExchangeHoldings.InventoryReady))
        {
            RefreshHoldings(false);
            foreach(var item in exchangeCatalog.Items)exchangeObservations[item.Id]=ExchangeCatalog.Observe(item);
        }
        if(!config.Exchange.Enabled && !exchangeSession.Active)return;
        exchangeLedger.Select(id);
        if(!exchangeSession.Active && exchangeLedger.RecoverUnsubmitted())return;
        if(id==0 || Loading || (client.TerritoryType!=LoopGameUi.LobbyTerritory && !(open && exchangeVisible)) || (!exchangeSession.Active && !loop.Active && !(open && exchangeVisible)) || now-exchangeSample<(exchangeSession.Active?200:1000))return;
        exchangeSample=now;exchangeCurrency=ExchangeCatalog.Currency();
        foreach(var item in exchangeCatalog.Items)exchangeObservations[item.Id]=ExchangeCatalog.Observe(item);
    }
    private void StartDiagnostics()
    {
        SetDiagnostics(true);diagnostics.Stop();diagnosticReader.Reset();
        diagnosticAttempted=IsContent();
        if(diagnosticAttempted)diagnostics.Start();
    }
    private void SetDiagnostics(bool enabled)
    {
        if(config.RecordDiagnostics!=enabled){config.RecordDiagnostics=enabled;settings.Update(config);}
        diagnosticAttempted=false;diagnosticReader.Reset();
        if(!enabled)diagnostics.Stop();
    }
    private void UpdateDiagnostics()
    {
        if(!config.RecordDiagnostics)return;
        if(!IsContent()) { diagnostics.Stop();diagnosticAttempted=false;return; }
        if(!diagnosticAttempted) { diagnosticAttempted=true;diagnosticReader.Reset();diagnostics.Start(); }
        var now=Environment.TickCount64;
        if(diagnostics.Active && now-lastDiagnosticSample>=100)
        {
            lastDiagnosticSample=now;
            var sample=diagnosticReader.Capture(typing,ime.Inspect(),encounter.Paused(now),
                new {gate=controlGate,activityFailed=activity.Failed,loopPhase=loop.Phase.ToString(),loop.Current,loop.Total,loop.Completed,currentEntity,betweenWordsMs=config.BetweenWordsMs,reader.FocusState,reader.FocusAttempts,reader.FocusRequestAccepted,uiCaptures,autoStart=config.AutoStart,autoConsumed=automation.Consumed});
            if(sample!=null)diagnostics.Observe(sample);
        }
        diagnostics.Tick();
    }
    private void DrawDiagnostics()
    {
        ImGui.TextWrapped(T("DiagHelp"));
        ImGui.TextUnformatted(T(config.RecordDiagnostics?diagnostics.State:"DiagDisabled"));
        ImGui.TextWrapped(diagnostics.DirectoryPath);
        if(ImGui.Button(T("DiagStart")))StartDiagnostics();
        ImGui.SameLine();
        if(ImGui.Button(T("DiagStop"))) {SetDiagnostics(false);}
        if(ImGui.Button(T("DiagCopy")))ImGui.SetClipboardText(diagnostics.DirectoryPath);
        if(ImGui.Button(T("DiagBlock")))diagnostics.Mark("block");
        ImGui.SameLine();
        if(ImGui.Button(T("DiagCast")))diagnostics.Mark("cast");
        ImGui.TextUnformatted(T("DiagRecords")+": "+diagnostics.Records+" / "+diagnostics.BytesWritten+" B");
    }
    private void Draw()
    {
        uiCaptures = ImGui.GetIO().WantTextInput || ImGui.IsAnyItemActive();
        if (stopping || !open) return;
        fonts.Ensure(reader.Words.Append(typing.CurrentWord).Concat(scorePanel.Names).Concat(config.Exchange.Enabled?exchangeCatalog.Items.Select(i=>i.Name):[]));
        exchangeVisible=false;
        using var font = fonts.Push(config.Language);
        ImGui.SetNextWindowSize(new Vector2(780, 940), ImGuiCond.FirstUseEver);
        if (ImGui.Begin("Keybound Pilot###KeyboundPilot", ref open))
        {
            if(!fonts.Available)
            {
                ImGui.TextWrapped(Loc.Get("en",fonts.Failed?"FontFailed":"FontLoading"));
                ImGui.End();return;
            }
            if (ImGui.BeginTabBar("Tabs"))
            {
                if (ImGui.BeginTabItem(T("Main") + "###Main"))
                {
                    PlaybackControls.StableText(T("Status") + ": " + T(typing.Status));
                    var mode=typing.Running && !Loading?config.ResolveMode(visuallyObstructed,reader.HealthPercent):InputMode.Normal;
                    PlaybackControls.StableText(T("InputMode")+": "+T(mode switch {InputMode.Obstruction=>"ObstructionProfile",InputMode.LowHp=>"LowHpProfile",_=>"NormalProfile"}));
                    PlaybackControls.StableText(typing.Running && !typing.ManualPaused && typing.CurrentWord.Length>0?T("Current")+": "+typing.CurrentWord:"");
                    PlaybackControls.StableText(activity.Failed?T("ActivityUnavailable"):activity.Requested && !typing.Running?T("ActivityHeld"):"");
                    PlaybackControls.Draw(typing.Running||loop.Active||activity.Requested,loop.Active?loop.Paused:typing.ManualPaused || (activity.Requested && !typing.Running),T,
                        ()=>{if(loop.Active)ResumeLoop();else StartTyping(Environment.TickCount64,"button");},PauseByUser,StopByUser);
                    ImGui.SameLine();
                    PlaybackControls.Help(T("Guide")+"\n\n"+T("LoopHelp")+"\n\n"+T("ReceptionHelp"),30);
                    ImGui.Spacing();ImGui.Separator();ImGui.Spacing();
                    PlaybackControls.StableText(T("LoopStatus")+": "+(loop.Total>0
                        ?string.Format(T("LoopProgress"),loop.Current,loop.Total,loop.Completed)+" / "+T(loop.Paused?"UserPaused":loop.Phase==LoopPhase.Complete && loop.StopAfterCurrentRequested?"LoopStopped":"Loop"+loop.Phase)
                        :T("LoopIdle"))+ExitWaitText());
                    PlaybackControls.StableText(loop.Active && loop.StopAfterCurrentRequested?T("StopAfterCurrentPending"):"");
                    ImGui.BeginDisabled(loop.Active);
                    var count=config.LoopCount;ImGui.SetNextItemWidth(Math.Min(400,ImGui.GetContentRegionAvail().X));
                    if(PlaybackControls.Number("###LoopCount",ref count,1,9999,1,T("NumberHelp")))
                    {config.LoopCount=count;settings.Update(config);}
                    ImGui.EndDisabled();
                    PlaybackControls.DrawLoop(loop.Active?loop.Paused:loopUi.Supported && client.IsLoggedIn && client.TerritoryType is LoopGameUi.LobbyTerritory or LoopGameUi.GameTerritory,T(loop.Active && loop.Paused?"Resume":"LoopButton"),()=>{if(loop.Active)ResumeLoop();else StartLoop();});
                    PlaybackControls.DrawLoopPauseStop(loop.Active,loop.Paused,T,PauseByUser,StopByUser);
                    PlaybackControls.DrawStopAfterCurrent(loop.Active,T,loop.ToggleStopAfterCurrent,loop.StopAfterCurrentRequested);
                    exchangeVisible=true;
                    exchangePanel.Draw(config,T,()=>settings.Update(config),exchangeCatalog.Items,exchangeCurrency,exchangeLedger.Completed,ExchangeObserved,
                        exchangeSession.Deferred?"ExchangeDeferred":"Exchange"+exchangeSession.Step,exchangeSession.Active || exchangeLedger.Busy,exchangeLedger.Current?.Pending,
                        purchased=>{if(!loop.Active)exchangeLedger.Resolve(purchased);},exchangeLedger.Error!=null || exchangeSession.Step==ExchangeStep.Failed,DrawExchangeIcon);
                    if(config.ShowDebug)
                    {
                        ImGui.Spacing();ImGui.Separator();ImGui.Spacing();
                        ImGui.TextUnformatted(T("Words")+": "+reader.Words.Count);
                        ImGui.TextUnformatted(T("DetectedList"));
                        if(ImGui.BeginChild("DetectedWords",new Vector2(0,120),true))
                            foreach(var word in reader.Words)ImGui.TextUnformatted(word);
                        ImGui.EndChild();
                        ImGui.TextUnformatted(T("InputVisible")+": "+T(reader.InputVisible?"Yes":"No"));
                        ImGui.TextUnformatted(T("InputFocused")+": "+T(reader.InputFocused?"Yes":"No"));
                        ImGui.TextUnformatted(T("Sent")+": "+typing.Sent);
                        PlaybackControls.StableText(activitySnapshot.Available?string.Format(T("ActivityTimers"),activitySnapshot.Content,activitySnapshot.Input,activitySnapshot.Afk,activitySnapshot.Limit):T("ActivityNoData"));
                        PlaybackControls.StableText(activitySnapshot.Available?string.Format(T("ActivityDevices"),activitySnapshot.Controller,activitySnapshot.Mouse):"");
                        PlaybackControls.StableText(activitySnapshot.Ktg.Available?string.Format(T("KtgActivity"),activitySnapshot.Ktg.IdleSeconds,activitySnapshot.Ktg.SameKeySeconds,ContentActivity.LastAttempt==0?"—":T(ContentActivity.DedicatedSucceeded?"Yes":"No")):T("KtgActivityUnavailable"));
                        PlaybackControls.StableText(string.Format(T("ActivityReset"),ContentActivity.LastAttempt==0?"—":T(ContentActivity.LastSucceeded?"Yes":"No"),ContentActivity.ResetCount,ContentActivity.LastAttempt==0?"—":((Environment.TickCount64-ContentActivity.LastAttempt)/1000d).ToString("F1"),activitySnapshot.Territory,activitySnapshot.Status));
                    }
                    ImGui.EndTabItem();
                }
                if(ImGui.BeginTabItem(T("ScoreHistory")+"###ScoreHistory")){scorePanel.Draw(T,scoreFailures>=3,()=>scoreFailures=0);ImGui.EndTabItem();}
                var code = config.Language ?? "en";
                StandardPluginTabs.DrawStandardTrailingTabs(T("Settings"), "Settings", DrawSettings,
                    T("Language"), DrawLanguage, T("Support"), () =>
                    StandardPluginTabs.DrawSupportContent(T("Support"), T("SupportText"), T("Recipient"), T("Donate")),
                    infoLabel: StandardPluginInfo.Title(code), drawInfo: () => dependencyInfo.Draw(pi, code),
                    commandsLabel: StandardPluginCommands.Title(code), drawCommands: () => commandsTab.Draw(code));
                ImGui.EndTabBar();
            }
        }
        ImGui.End();
    }
    private void DrawExchangeIcon(ExchangeItem item,float size)
    {
        if(item.Icon!=0 && textures.GetFromGameIcon(new Dalamud.Interface.Textures.GameIconLookup(item.Icon)).TryGetWrap(out var texture,out _))
            ImGui.Image(texture.Handle,new Vector2(size));
        else ImGui.Dummy(new Vector2(size));
    }
    private string ExitWaitText()
    {
        var remaining=loop.ExitWaitSeconds(Environment.TickCount64);
        if(remaining==null)return "";
        return " / "+(remaining>0?string.Format(T("ExitCountdown"),remaining):T(loop.WaitingForScores?"ExitScoreWait":"ExitReadyWait"));
    }
    private void DrawSettings()
    {
        SettingsPanel.Draw(config,T,()=>{scores.SetRecording(config.RecordScores);settings.Update(config);},StopByUser);
        if (settings.Recovered) ImGui.TextWrapped(T("Recovered"));
        if (settings.LoadWarning != null || settings.LastError != null || settings.Stopped)
        {
            ImGui.TextWrapped(T("Persistence"));
            if (ImGui.Button(T("Retry"))) settings.Retry();
        }
    }
    private void DrawLanguage()
    {
        var code = StandardPluginTabs.DrawLanguageSelector(T("Language"), T("LanguageHelp"), config.Language ?? "en");
        if (code == null) return;
        config.Language = code; settings.Update(config); command.HelpMessage = T("CommandHelp");
    }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true; Stop();
        addonLifecycle.UnregisterListener(StorageClosed);
        gameInventory.InventoryChangedRaw -= InventoryChanged;
        framework.Update -= Update; pi.UiBuilder.Draw -= Draw;
        pi.UiBuilder.OpenMainUi -= Open; pi.UiBuilder.OpenConfigUi -= Open;
        client.Logout -= Logout; commands.RemoveHandler(PilotCommands.Root);
        shutdown.Dispose(); unload.Dispose(); settings.Dispose(); fonts.Dispose(); reader.Clear();
    }
}

