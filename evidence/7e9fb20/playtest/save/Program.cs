using GoatDuel.Composition;
using GoatDuel.Domain.Commands;
using GoatDuel.Domain.Contracts;
using GoatDuel.Domain.Duel;
using GoatDuel.Domain.Results;
using GoatDuel.Domain.Setup;
using GoatDuel.Duel.Session;
using System.Diagnostics;
using System.Reflection;
using static System.Console;

var token=new CancellationTokenSource(TimeSpan.FromMinutes(8)).Token;
var data=Path.GetFullPath(args[0]);
var profile=Path.GetFullPath(args[1]);
var version=typeof(GameServices).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
WriteLine($"local={DateTimeOffset.Now:O} runtime={Environment.Version} game={version}");
var game=new GameServices(data,profile,GameServices.CreateCardDatabaseFetcher(),GameServices.CreateScriptLibraryFetcher());
var deck=game.Decks.Load("goat_beatdown");
var setup=new DuelSetup(deck,deck,new DuelSeed(42),game.Config);
WriteLine($"deck P1=P2={deck.Name} seed=42 fingerprint={game.CompatibilityFingerprint}");
string? shared=null;
foreach(var difficulty in new[]{Difficulty.Easy,Difficulty.Medium,Difficulty.Hard}){
    using var engine=game.EngineFactory.Create(setup);
    engine.Start();
    var request=engine.PendingDecision!;
    var keys=string.Join(" | ",request.LegalActions.Select(a=>a.Key));
    var before=engine.ComputeHash().Value;
    if(shared==null) {
        shared=before+" "+keys;
        WriteLine($"PT-03 initial P{request.Player.Index+1} Legal actions: {keys}");
    }
    if(shared!=before+" "+keys) throw new Exception("Different starting position or options.");
    var controller=game.CreateAi(difficulty,42UL);
    var watch=Stopwatch.StartNew();
    var action=await controller.RequestCommandAsync(request,token);
    watch.Stop();
    bool legal=request.LegalActions.Any(x=>x.Key==action.Key);
    var submitted=engine.Submit(action);
    WriteLine($"PT-03 {difficulty} before={before} key={action.Key} kind={action.Kind} time_ms={watch.Elapsed.TotalMilliseconds:F3} legal={legal} accepted={submitted.Accepted} after={engine.ComputeHash().Value}");
    if(!legal || !submitted.Accepted) throw new Exception("AI selection failed.");
}
using var original=game.EngineFactory.Create(setup);
var play=new DuelSession(original,game.CreateAi(Difficulty.Easy,42UL),game.CreateAi(Difficulty.Easy,43UL));
var gameResult=await play.RunAsync(token);
var slot=GameServices.ReplaySlot;
var save=game.ToSave(original,"AI vs AI","Easy / Easy");
game.Saves.Save(slot,save);
string summary(DuelResult r)=>$"winner=P{r.Winner?.Index+1} reason={r.Reason} turn={r.Turn}";
WriteLine($"PT-12 original {summary(gameResult)} hash={original.ComputeHash().Value} commands={original.CommandLog.Count} finished={save.Finished} slot={slot}");
for(int n=1;n<=2;n++){
    var loaded=game.Saves.Load(slot);
    using var engine=game.Restorer.CreateReplay(loaded,slot,game.CompatibilityFingerprint);
    var keys=new Queue<string>(loaded.Commands);
    var replay=new DuelSession(engine,new ReplayController("Replay P1",keys),new ReplayController("Replay P2",keys));
    var result=await replay.RunAsync(token);
    DuelRestorer.VerifyReplay(loaded,slot,engine,keys.Count);
    bool same=summary(gameResult)==summary(result) && engine.CommandLog.SequenceEqual(original.CommandLog) && original.ComputeHash()==engine.ComputeHash();
    WriteLine($"PT-12 run={n} {summary(result)} hash={engine.ComputeHash().Value} commands={engine.CommandLog.Count} remaining={keys.Count} identical={same} VerifyReplay=OK");
    if(!same || keys.Count!=0) throw new Exception("Replay mismatch.");
}
