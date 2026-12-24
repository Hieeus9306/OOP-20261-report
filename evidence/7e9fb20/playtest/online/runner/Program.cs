using GoatDuel.Composition;
using GoatDuel.Domain.Commands;
using GoatDuel.Domain.Contracts;
using GoatDuel.Domain.Determinism;
using GoatDuel.Domain.Duel;
using GoatDuel.Domain.Events;
using GoatDuel.Domain.Exceptions;
using GoatDuel.Domain.Results;
using GoatDuel.Domain.Setup;
using GoatDuel.Infrastructure.Network;
using GoatDuel.Online.Protocol;
using GoatDuel.Online.Rooms;
using GoatDuel.Online.Sessions;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

bool host=args[0]=="host";
string test=args[1];
using var deadline=new CancellationTokenSource(TimeSpan.FromMinutes(12));
var ct=deadline.Token;
var game = new GameServices(args[2],args[3],GameServices.CreateCardDatabaseFetcher(),GameServices.CreateScriptLibraryFetcher());
var code = new RoomCode("DUEL42");
var serializer = new JsonMessageSerializer();
var deck = game.Decks.Load("goat_beatdown");
var ai=game.CreateAi(host?Difficulty.Easy:Difficulty.Medium,host?42ul:43ul);
Console.WriteLine($"BEGIN {DateTime.UtcNow:O} pid={Environment.ProcessId} role={args[0]} case={test} protocol={NetMessage.CurrentProtocolVersion} room={code} fingerprint={game.CompatibilityFingerprint} deck={deck.Name}");
if(host){
    using var listen=new TcpListener(IPAddress.Loopback,0);
    listen.Start();
    using var inbox=new TcpTransport.TcpRoomListener(listen);
    Console.WriteLine($"LISTEN {listen.LocalEndpoint}");
    File.WriteAllText(args[4],((IPEndPoint)listen.LocalEndpoint).Port.ToString());
    var room=new OnlineRoom(serializer,code,game.CompatibilityFingerprint);
    var (session,peer,setup)=await room.WaitForGuestAsync(inbox.AcceptAsync,deck,new DuelSeed(42),game.Config,game.Validator,ct);
    await using var connection=peer;
    using var engine=new Recorder(game.EngineFactory.Create(setup));
    Console.WriteLine($"CONNECTED P{session.LocalPlayer.Index+1} {ai.Name}");
    await Play(engine,session.RunAsync,peer);
}else{
    var client=await TcpTransport.ConnectAsync("127.0.0.1",int.Parse(args[4]),ct);
    await using var peer=new PeerLink(client,serializer);
    peer.Start();
    var session=new OnlineGuestSession(peer,game.EngineFactory,game.CompatibilityFingerprint);
    using var engine=new Recorder(await session.JoinAsync(code,deck,ct));
    session.Rejected+=reason=>Console.WriteLine($"REJECT {reason} seq={engine.CommandLog.Count} hash={engine.ComputeHash().Value}");
    Console.WriteLine($"CONNECTED P{session.LocalPlayer.Index+1} {ai.Name}");
    await Play(engine,session.RunAsync,peer);
}
async Task Play(Recorder engine,Func<IDuelEngine,IPlayerController,CancellationToken,Task<DuelResult>> run,PeerLink peer){
    Console.WriteLine("SETUP "+JsonSerializer.Serialize(DuelSetupDto.From(engine.Setup)));
    try{
        var result=await run(engine,ai,ct);
        Console.WriteLine($"RESULT winner=P{result.Winner?.Index+1} reason={result.Reason} turn={result.Turn} seq={engine.CommandLog.Count} hash={engine.ComputeHash().Value}");
        if(test!="PT-04" || result.Fault!=null || result.IntegrityFault!=null) throw new Exception("Unexpected result.");
    }catch(ConnectionLostException e) when(test=="PT-14"){
        Console.WriteLine($"OFFLINE {nameof(ConnectionLostException)} {peer.End} noResult={engine.Result==null} turn={engine.State.TurnNumber} seq={engine.CommandLog.Count} hash={engine.ComputeHash().Value} details={e.Message}");
        if(engine.Result!=null||peer.End!=PeerLinkEnd.Disconnected)throw;
    }
    Console.WriteLine($"END {DateTime.UtcNow:O}");
}
sealed class Recorder(IDuelEngine inner):IDuelEngine {
    public DuelSetup Setup=>inner.Setup;
    public IDuelStateView State=>inner.State;
    public IDuelEventStream Events=>inner.Events;
    public DecisionRequest? PendingDecision=>inner.PendingDecision;
    public DuelResult? Result=>inner.Result;
    public IReadOnlyList<string> CommandLog=>inner.CommandLog;
    public StateHash ComputeHash()=>inner.ComputeHash();
    public StateHash ComputeLegacyHash()=>inner.ComputeLegacyHash();
    public void Dispose()=>inner.Dispose();
    public int ReadAttack(InstanceId card)=>inner.ReadAttack(card);
    public int ReadDefense(InstanceId card)=>inner.ReadDefense(card);
    public bool IsCardPublic(InstanceId card)=>inner.IsCardPublic(card);
    public IReadOnlyList<DomainEvent> PendingSummonPreview=>inner.PendingSummonPreview;
    private void Record(string key)=>Console.WriteLine($"STATE seq={CommandLog.Count} turn={State.TurnNumber} player=P{State.TurnPlayer.Index+1} phase={State.Phase} hash={ComputeHash().Value} key={key}");
    public IReadOnlyList<DomainEvent> Start(){
        var events=inner.Start(); Record("Start"); return events;
    }
    public CommandResult Submit(IDuelCommand command){
        var result=inner.Submit(command);
        if(result.Accepted)Record(command.Key);else Console.WriteLine("DENIED "+result.RejectReason);
        return result;
    }
}
