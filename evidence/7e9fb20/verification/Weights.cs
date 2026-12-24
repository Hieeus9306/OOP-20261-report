using GoatDuel.AI.Evaluation;
using GoatDuel.Domain.Duel;
using GoatDuel.Infrastructure.Config;
using GoatDuel.Domain.Exceptions;
using System.Text.Json.Nodes;
var raw = File.ReadAllText(args[0]);
var local = "trial.json";
var state = new DuelState(new LifePoints(8000));
state.SetLifePoints(PlayerId.Two, new LifePoints(6400));
var json = JsonNode.Parse(raw)!;
Console.WriteLine(typeof(BoardEvaluator).Assembly.GetName().Name);
foreach(var weight in new[]{1d,2d,1d}){
 json["lifePoints"]=weight;
 File.WriteAllText(local, weight==1 ? raw : json.ToJsonString());
 var w=JsonConfigProvider.LoadOrDefault<EvaluationWeights>(local);
 var ev=new BoardEvaluator(w);
 var a=ev.Evaluate(state, PlayerId.One);var b=ev.Evaluate(state, PlayerId.Two);
 Console.WriteLine($"LP=8000/6400 lifePoints={w.LifePoints} threshold={w.LifeThreshold} factor={w.HighLifeFactor} P1={a} P2={b}");
 if (Math.Abs(a-480*weight)>0.001||Math.Abs(a+b)>0.001)throw new Exception("Unexpected score");
}
File.WriteAllText(local,"{");
try{ JsonConfigProvider.LoadOrDefault<EvaluationWeights>(local);throw new Exception("missing error");}
catch(ConfigException){Console.WriteLine("Malformed JSON: ConfigException");}
File.WriteAllText(local,raw);
Console.WriteLine($"Original unchanged: {File.ReadAllText(args[0])==raw}");
