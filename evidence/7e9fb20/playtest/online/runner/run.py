import os,sys,time,json,subprocess as sp,socket,select,struct,re,hashlib,pathlib
from pathlib import Path
base=Path(__file__).resolve().parent
root=base.parents[2]
ev=root/'Report/Báo cáo/evidence/7e9fb20/playtest/online'
ev.mkdir(parents=True,exist_ok=True)
bin=base/'run2'
dotnet='C:/Program Files/dotnet/dotnet.exe'
temp=base/str(time.time_ns())
temp.mkdir()
summary={}
def exact(s,n):
    a=b''
    while len(a)<n:
        b=s.recv(n-len(a))
        if not b:raise EOFError("peer closed")
        a+=b
    return a
def exercise(port,server,out):
    server.settimeout(420)
    guest,_=server.accept()
    with guest,socket.create_connection(('127.0.0.1',port),timeout=60) as host:
        key=None
        reject=False
        injected=False
        first=None
        last_seq=0
        while 1:
            available,_,_=select.select([host,guest],[],[],100)
            if not available:raise TimeoutError('no TCP messages')
            for s in available:
                prefix=exact(s,4)
                size=struct.unpack('>I',prefix)[0]
                assert 0<size<=1048576
                data=exact(s,size)
                frame=prefix+data
                m=json.loads(data)
                typ=m['Type']
                if typ!='ping':
                    print(('guest' if s is guest else 'host'),typ,m['Seq'],m['Key'],m['Hash'],m['Reason'],file=out,flush=True)
                if typ=='sequenced':
                    assert m['Seq']==last_seq+1
                    last_seq=m['Seq']
                if typ=='command' and s is guest:
                    assert m['Seq']==last_seq
                    if first is None:
                        first=(frame,m['Seq'],m['Key'])
                    elif not injected and last_seq>=4:
                        assert first[1]<last_seq
                        frame=first[0]
                        print('PT14 REPLAY same bytes from guest seq',first[1],first[2],'instead of current seq',last_seq,file=out,flush=True)
                        injected=True
                        seq=last_seq
                    elif reject and last_seq>seq:
                        print('PT14 cut both TCP legs at confirmed seq',last_seq,'before forwarding the next command.',file=out,flush=True)
                        return
                elif typ=='reject':
                    assert injected and m['Reason']=='Command is stale.' and m['Seq']==seq
                    reject=True
                (guest if s is host else host).sendall(frame)
def run(case):
    marker=temp/case
    jobs=[]
    def start(role,arg):
        profile=temp/(case+role)
        profile.mkdir()
        f=(ev/(case+'-'+role+'.log')).open('wb')
        jobs.append(sp.Popen([dotnet,str(bin/'Player.dll'),role,case,str(root/'Goat-Duel-Simulator/data'),str(profile),str(arg)],stdout=f,stderr=sp.STDOUT))
        f.close()
    try:
        start('host',marker)
        start_t=time.monotonic()
        while not (marker.exists() and marker.stat().st_size):
            assert jobs[0].poll()==None and time.monotonic()-start_t<420
            time.sleep(.1)
        port=int(marker.read_text())
        if case=='PT-04': start('guest',port)
        else:
            with socket.socket() as server,(ev/'PT-14-link.log').open('w',encoding='utf8') as f:
                server.bind(('127.0.0.1',0))
                server.listen(1)
                start('guest',server.getsockname()[1])
                exercise(port,server,f)
        codes=[j.wait(timeout=750) for j in jobs]
        assert codes==[0,0],codes
    finally:
        for j in jobs:
            if j.poll()==None:j.terminate()
    def load(role):return (ev/(case+'-'+role+'.log')).read_text(encoding='utf-8-sig').splitlines()
    h,g=load('host'),load('guest')
    def lines(v,x):return [l for l in v if l.startswith(x)]
    a,b=[lines(v,'STATE ') for v in [h,g]]
    assert a==b and len(a)>1
    assert lines(h,'SETUP ')==lines(g,'SETUP ') and len(lines(h,'SETUP '))==1
    if case=='PT-04':assert lines(h,'RESULT ')==lines(g,'RESULT ') and len(lines(g,'RESULT '))==1
    else:
        assert len(lines(g,'REJECT Command is stale.'))==1
        assert all(len(lines(v,'OFFLINE '))==1 for v in [h,g])
        assert all('noResult=True' in lines(v,'OFFLINE ')[0] for v in [h,g])
    summary[case]=dict(setupEqual=True,statesEqual=len(a),last=a[-1],host=h[-2],guest=g[-2],rejections=lines(g,'REJECT '))
    print(summary[case],flush=True)
    (ev/'summary.json').write_text(json.dumps(summary,indent=2),encoding='utf8')
for case in sys.argv[1:] or ('PT-04','PT-14'):run(case)