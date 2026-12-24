using System.Collections;
using System.Security.Cryptography;
using System.Reflection;
using GoatDuel.Composition;
using GoatDuel.Domain.Cards;
using GoatDuel.Domain.Commands;
using GoatDuel.Domain.Contracts;
using GoatDuel.Domain.Decks;
using GoatDuel.Domain.Duel;
using GoatDuel.Domain.Exceptions;
using GoatDuel.Domain.Setup;
using GoatDuel.Domain.Turn;
using GoatDuel.Duel.Commands;
using GoatDuel.Duel.Session;
using GoatDuel.Gui.Controllers;
using static System.Console;

try {
WriteLine($"date={DateTimeOffset.Now:O} runtime={Environment.Version}");
foreach(var file in Directory.GetFiles(AppContext.BaseDirectory,"GoatDuel.*dll").Order())
  WriteLine($"{Path.GetFileName(file)} SHA256={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}");
var games=new GameServices(Path.GetFullPath(args[0]),Path.GetFullPath("profile"),GameServices.CreateCardDatabaseFetcher(),GameServices.CreateScriptLibraryFetcher());
WriteLine($"Compatibility={games.CompatibilityFingerprint}");
var pool=games.Catalog.All.Where(c=>c.Type==CardType.Monster&&c.SubType==CardSubType.Normal&&c.Level<=4)
    .OrderByDescending(c=>c.Attack==1600).ThenBy(c=>c.Id.Value).SelectMany(c=>Enumerable.Repeat(c.Id,3)).ToArray();
var combat=new DeckList("Practice40",pool.Take(40).ToArray());
void Require(bool ok,string reason){if(!ok)throw new Exception(reason);}
Require(games.Validator.Validate(combat).Count==0,"invalid baseline");
var a=games.Catalog.All.Single(x=>x.Name=="Umi");
var b=games.Catalog.All.Single(x=>x.Name=="A Legendary Ocean");
foreach(var card in new[]{a,b}) WriteLine($"{card.Name}: id={card.Id.Value} rule={card.RulesCode.Value} status={games.Banlist.GetStatus(card.Id)}");
foreach(var (na,nb,added) in new[]{(2,1,a),(3,1,b),(1,3,a),(4,0,a),(0,4,b)}){
 var ids=pool.Take(40-na-nb).Concat(Enumerable.Repeat(a.Id,na)).Concat(Enumerable.Repeat(b.Id,nb)).ToList();
 ids.Remove(added.Id);
 var gate=AliasGate.CanAdd(games,ids,added);
 var deck=new DeckList("Alias40",ids.Append(added.Id).ToArray());
 var err=games.Validator.Validate(deck);
 WriteLine($"Umi={na} Ocean={nb} last={added.Name} add_gate={gate} validated={err.Count==0} {string.Join(" | ",err.Select(x=>x.Code+" "+x.Message))}");
}
var p=PlayerId.One;
string F(IEnumerable<InstanceId> ids)=>"["+string.Join(",",ids.Select(x=>x.Value))+"]";
foreach(var zone in new[]{ZoneType.Hand,ZoneType.Deck})
foreach(var op in new[]{"reverse","same-ref","duplicate","foreign","short","long"}){
 var s=new DuelState(new LifePoints(8000));
 var x=s.CreateCard(a,p,zone).Id;
 var y=s.CreateCard(a,p,zone).Id;
 var z=s.GetPlayer(p).GetZone(zone);
 IReadOnlyList<InstanceId> input=op switch{
    "reverse"=>[y,x],"same-ref"=>z.Cards,"duplicate"=>[x,x],"foreign"=>[x,new(8)],"short"=>[y],_=>[x,y,x]};
 var before=F(z.Cards);var order=F(input); bool accepted=true;
 try{if(zone==ZoneType.Hand)s.ReorderHand(p,input);else s.ReorderDeck(p,input);}
 catch(IllegalActionException){accepted=false;}
 var ok=op=="reverse"?accepted&&z.Cards.SequenceEqual(new[]{y,x}): accepted==(op=="same-ref")&&F(z.Cards)==before;
 WriteLine($"{zone} {op} before={before} order={order} accepted={accepted} after={F(z.Cards)} invariant={(ok?"OK":"FAIL")}");
}
foreach(var field in new[]{"DraftOperations","UnclassifiedEvents","PendingSummonAttempts","PendingChainCleanup","ResponseActivations","DraftTargets","PendingTriggers","PickedSoFar"}){
 var s=new DuelState(new(8000)); var clone=s.Clone();
 var prop=typeof(IDuelStateView).GetProperty(field)!;
 IList Get(object o)=>(IList)prop.GetValue(o)!;
 var target=Get(s);var type=prop.PropertyType.GetGenericArguments()[0];
 var sample=type.IsValueType?Activator.CreateInstance(type):null;
 try{
    target.Add(sample);
    var count=Get(s).Count;
    target[0]=sample;
    var cloneCount=Get(clone).Count;
    target.RemoveAt(0);
    WriteLine($"{field} view=IList add={count} set=allowed remove={Get(s).Count} priorClone={cloneCount}");
 }catch(NotSupportedException){WriteLine($"{field} add=blocked after={Get(s).Count}");}
}
var keys=new List<string>(); var hashes=new List<string>();
foreach(var label in new[]{"AI","GUI","Replay"}){
 using var engine=games.EngineFactory.Create(new DuelSetup(combat,combat,new DuelSeed(42),games.Config));
 using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(75));
 var queue=new Queue<string>(keys);
 int n=0; int rejected=0; int blocked=0;
 IPlayerController Controller(string name,ulong seed){
   if(label=="AI")return games.CreateAi(Difficulty.Medium,seed);
   if(label=="Replay")return new ReplayController(name,queue);
   var human=new GuiHumanController(name);
   human.DecisionRequested+=req=>{var key=queue.Dequeue(); human.Choose(req.LegalActions.Single(c=>c.Key==key));};
   return human;
 }
 var session=new DuelSession(engine,Controller("P1",101),Controller("P2",102));
 session.CommandRejected+=(cmd,reason)=>{rejected++;throw new Exception(reason);};
 session.CommandAccepted+=(cmd,result)=>{
   var hash=engine.ComputeHash().Value.ToString()!;
   if(label=="AI"){keys.Add(cmd.Key);hashes.Add(hash);}
   else Require(keys[n]==cmd.Key&&hashes[n]==hash,"divergent key/hash at "+n);
   n++;
   if(n==24)cancel.Cancel();
 };
 try{await session.RunAsync(cancel.Token,_=>{
    var before=engine.ComputeHash();var len=engine.CommandLog.Count;
    var bad=engine.Submit(new WrongPlayer(engine.PendingDecision!.Player.Opponent,engine.PendingDecision.LegalActions[0]));
    Require(!bad.Accepted&&bad.Events.Count==0&&before==engine.ComputeHash()&&len==engine.CommandLog.Count,"wrong player");
    blocked++;
    return Task.CompletedTask;
 });}catch(OperationCanceledException)when(n==24){}
 Require(n==24&&blocked==24&&queue.Count==0&&rejected==0,"count mismatch");
 WriteLine($"DuelSession {label} accepted={n} rejected={rejected} offturn-blocked={blocked} hash={engine.ComputeHash().Value} matches={n}");
 if(label=="AI")for(int i=0;i<n;i++)WriteLine($"{i+1:D2} {keys[i]} {hashes[i]}");
}

} catch (Exception error) { WriteLine(error); Environment.ExitCode=1; }
record WrongPlayer(PlayerId Player, IDuelCommand Real):IDuelCommand{
 public ActionKind Kind=>Real.Kind;
 public string Key=>Real.Key;
 public string Description=>Real.Description;
 public InstanceId? Source=>Real.Source;
 public IReadOnlyList<InstanceId> Targets=>Real.Targets;
}
static class AliasGate
{
    // Only the guard logic from DeckBuilderScreen.AddCard, without UI effects.
    public static bool CanAdd(GameServices games, List<CardId> _main, CardDefinition card)
    {
        List<CardId> _extra=[];
        var config = games.Config;
        var status = games.Banlist.GetStatus(card.Id);
        var allowed = Math.Min(config.MaxCopies, (int)status);
        var copies = _main.Concat(_extra).Count(id => id == card.Id);
        if (!card.IsFusionMonster && _main.Count >= Math.Min(config.MaxMainDeck, 60))
        return false;
        if (card.IsFusionMonster && _extra.Count >= Math.Min(config.MaxFusionDeck, 20))
        return false;
        if (status == LimitStatus.Forbidden) return false;
        if (copies >= allowed) return false;

        return true;
    }
}
