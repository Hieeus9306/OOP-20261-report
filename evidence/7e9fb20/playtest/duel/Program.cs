using GoatDuel.Composition;
using GoatDuel.Domain.Events;
using GoatDuel.Domain.Contracts;
using GoatDuel.Domain.Setup;
using GoatDuel.Domain.Duel;
using GoatDuel.Domain.Results;
using GoatDuel.Domain.Commands;
using GoatDuel.Domain.Cards;
using GoatDuel.Domain.Turn;
using System.Security.Cryptography;
using System.Reflection;
using static System.Console;
var games=new GameServices(Path.GetFullPath("../../../Goat-Duel-Simulator/data"),Path.GetFullPath("pt-profile"),GameServices.CreateCardDatabaseFetcher(),GameServices.CreateScriptLibraryFetcher());
var all=games.Catalog.All;
var vanilla=all.Where(c=>c.Type==CardType.Monster&&c.SubType==CardSubType.Normal&&c.Level<=4&&c.Attack==1600).OrderBy(c=>c.Id.Value).ToArray();
WriteLine($"Run {DateTimeOffset.Now:O} runtime={Environment.Version} compatibility={games.CompatibilityFingerprint}");
foreach(var path in Directory.GetFiles(AppContext.BaseDirectory,"GoatDuel.*dll").OrderBy(path=>path))
 WriteLine($"{Path.GetFileName(path)} {Assembly.LoadFrom(path).GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion} SHA256={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))}");
var P=PlayerId.One;
var Q=PlayerId.Two;
var pool=all.Where(c=>c.Type==CardType.Monster&&c.SubType==CardSubType.Normal&&c.Level<=4).OrderByDescending(c=>c.Attack==1600).ThenBy(c=>c.Id.Value).SelectMany(c=>Enumerable.Repeat(c.Id,3)).ToArray();
var jar=all.Single(c=>c.Name=="Jar of Greed");
var keto=all.Single(c=>c.Name=="Dian Keto the Cure Master");
var combat=new DeckList("Practice40",pool.Take(40).ToArray());
var combo=new DeckList("Combo40",pool.Take(34).Concat(Enumerable.Repeat(jar.Id,3)).Concat(Enumerable.Repeat(keto.Id,3)).ToArray());
foreach(var deck in new[]{combat,combo}){
  var errors=games.Validator.Validate(deck);
  WriteLine($"Deck {deck.Name} = {string.Join(',',deck.Main.Select(id=>id.Value))} violations={errors.Count}");
  if(errors.Count>0)throw new Exception(string.Join(", ",errors));
}
List<DomainEvent> observed=new();
IDuelEngine Open(DeckList deck,bool spells){
 for(ulong n=42;n<300;n++){
 var d=games.EngineFactory.Create(new DuelSetup(deck,combat,new DuelSeed(n),games.Config));
 var init=d.Start();
 var hand=d.State.CardsIn(P,ZoneType.Hand).Select(c=>c.Definition).ToArray();
 if((spells && hand.Any(x=>x.Id==jar.Id)&&hand.Any(x=>x.Id==keto.Id))||(!spells&&hand.Any(x=>x.Attack==1600))){
  observed.Clear();observed.AddRange(init);
  WriteLine($"BEGIN {deck.Name} vs Practice40 seed={n} hash={d.ComputeHash().Value} hand={string.Join(", ", hand.Select(c=>c.Name))}");
  return d;
 }
 d.Dispose();
 }
 throw new Exception("No initial deal");
}
void Check(bool ok,string label){ WriteLine($"{(ok?"OK":"FAIL")} {label}"); if(!ok)throw new Exception(label);}
IDuelCommand[] Acts(IDuelEngine d)=>d.PendingDecision?.LegalActions.ToArray()??[];
void Send(IDuelEngine d,IDuelCommand cmd,bool shouldAccept=true){
 var count=d.CommandLog.Count;
 var before=d.ComputeHash();
 var x=d.Submit(cmd);
 var after=d.ComputeHash();
 WriteLine($"P{cmd.Player.Index+1} {cmd.Kind} {cmd.Key} | {cmd.Description} | {(x.Accepted?"ACCEPT":"REJECT "+x.RejectReason)} | log={count}->{d.CommandLog.Count} hash={before.Value}->{after.Value}");
 observed.AddRange(x.Events);
 foreach(var ev in x.Events)WriteLine("  "+ev);
 if(shouldAccept!=x.Accepted)throw new Exception("Unexpected acceptance");
 if(!shouldAccept)Check(d.CommandLog.Count==count&&x.Events.Count==0&&before==after,"rejected command has unchanged hash & command count and no events");
}
void Step(IDuelEngine d){
 var options=Acts(d);
 foreach(var kind in new[]{ActionKind.PassPriority, ActionKind.NextPhase, ActionKind.Discard}){
 var a=options.FirstOrDefault(c=>c.Kind==kind);
 if(a!=null){Send(d,a);return;}
 }
 throw new Exception("Unexpected request: "+string.Join(" | ",options.Select(c=>c.Description)));
}
void Until(IDuelEngine d,Func<bool> stop){
 for(var i=0;i<65;i++){if(stop())return;Step(d);}
 throw new Exception("Reached step limit");
}
using(var d=Open(combat,false)){
 Until(d,()=>d.State.TurnNumber==3&&Acts(d).Any(c=>c.Kind==ActionKind.NormalSummon));
 var choices=Acts(d).Where(c=>c.Kind==ActionKind.NormalSummon).ToArray();
 var summon=choices.First(c=>d.State.GetCard(c.Source!.Value).Definition.Attack==1600);
 var illegal=choices.First(c=>c.Source!=summon.Source&&c.Placement!=summon.Placement);
 Send(d,summon);
 Until(d,()=>Acts(d).Any(c=>c.Kind==ActionKind.NextPhase));
 WriteLine("PT-15 trying to normal summon a different monster at a different slot");
 Check(!Acts(d).Any(c=>c.Kind==ActionKind.NormalSummon),"second normal summon is absent");
 Send(d,illegal,false);
 Until(d,()=>Acts(d).Any(c=>c.Kind==ActionKind.DeclareAttack));
 var attack=Acts(d).First(c=>c.Kind==ActionKind.DeclareAttack);
 Check(attack.Source==summon.Source,"PT-07 same summoned monster is now attacking");
 Send(d,attack);
 Until(d,()=>d.State.TurnNumber==4&&Acts(d).Any(c=>c.Kind==ActionKind.NextPhase));
 var phases=observed.SkipWhile(x=>x is not TurnStarted{Turn:3}).TakeWhile(x=>x is not TurnStarted{Turn:4}).OfType<PhaseChanged>().Select(x=>x.Phase.ToString()).ToArray();
 WriteLine("PT-06 turn 3 phases "+string.Join(" ",phases));
 Check(phases.Length==6,"PT-06 six phase events");
 Check(observed.OfType<LifePointsChanged>().Any(x=>x.Player==Q&&x.OldValue==8000&&x.NewValue==6400),"PT-07 P2 LP 8000 -> 6400");
 WriteLine($"PT-15 wrong turn, decision for P{d.PendingDecision!.Player.Index+1}, sending P1 command");
 Check(d.PendingDecision.Player==Q,"P2 to act");
 Send(d,illegal,false);
 for(int i=0;i<140&&d.Result==null;i++){
  var hit=Acts(d).FirstOrDefault(c=>c.Kind==ActionKind.DeclareAttack&&c.Player==P);
  if(hit!=null)Send(d,hit);else Step(d);
 }
 var points=observed.OfType<LifePointsChanged>().Where(x=>x.Player==Q).Select(x=>x.NewValue).ToArray();
 Check(points.SequenceEqual(new[]{6400,4800,3200,1600,0}) && d.Result?.Winner==P && d.Result.Reason==DuelEndReason.LifePointsZero,"PT-11 exact lethal 5 x 1600 and P1 victory");
 WriteLine($"END combat commands={d.CommandLog.Count} turn={d.State.TurnNumber} hash={d.ComputeHash().Value}");
}
using(var d=Open(combo,true)){
 IDuelCommand? Find(ActionKind kind, CardDefinition card)=>Acts(d).FirstOrDefault(c=>c.Kind==kind&&c.Source!=null&&d.State.GetCard(c.Source.Value).Definition.Id==card.Id);
 Until(d,()=>Find(ActionKind.SetSpellTrap,jar)!=null);
 var set=Find(ActionKind.SetSpellTrap,jar)!;
 Send(d,set);
 Until(d,()=>d.State.TurnNumber==3&&Find(ActionKind.Activate,keto)!=null);
 var spell=Find(ActionKind.Activate,keto)!;
 var count=d.State.CardsIn(P,ZoneType.Hand).Count;
 Send(d,spell);
 Until(d,()=>Find(ActionKind.Activate,jar)!=null);
 Send(d,Find(ActionKind.Activate,jar)!);
 Until(d,()=>observed.OfType<ChainLinkResolved>().Count()>=2);
 var order=observed.OfType<ChainLinkResolved>().Select(x=>x.Number).ToArray();
 WriteLine("PT-08 resolved "+string.Join(",",order));
 Check(order.SequenceEqual(new[]{2,1}),"PT-08 link 2 then 1");
 Check(observed.OfType<LifePointsChanged>().Any(x=>x.Player==P&&x.OldValue==8000&&x.NewValue==9000),"PT-08 Dian Keto restored 1000 LP");
 Check(d.State.CardsIn(P,ZoneType.Hand).Count==count && d.State.GetCard(set.Source!.Value).Zone==ZoneType.Graveyard && d.State.GetCard(spell.Source!.Value).Zone==ZoneType.Graveyard,"PT-08 spell left hand, Jar drew one, both cards sent to graveyard");
 WriteLine($"END combo commands={d.CommandLog.Count} turn={d.State.TurnNumber} hash={d.ComputeHash().Value}");
}
