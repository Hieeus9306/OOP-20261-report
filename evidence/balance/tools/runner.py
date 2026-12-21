import subprocess, sys, time, re, csv, os, datetime
# usage: runner.py label ai1 ai2 deck1 deck2 seed duels logpath csvpath userdir [maxcmd]
label,ai1,ai2,d1,d2,seed,duels,log,csvp,user=sys.argv[1:11]
maxcmd=sys.argv[11] if len(sys.argv)>11 else "20000"
DLL=r"D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad/gds-wt-balance/src/GoatDuel.Console/bin/Release/net10.0/GoatDuel.Console.dll"
DATA=r"D:/StudyMaterials/OOP/FinalTermProject/Goat-Duel-Simulator/data"
cmd=["dotnet",DLL,"--data",DATA,"--user",user,"--deck1",d1,"--deck2",d2,"--ai1",ai1,"--ai2",ai2,"--duels",duels,"--seed",seed,"--max-commands",maxcmd]
os.makedirs(user,exist_ok=True)
t0=time.perf_counter(); start=datetime.datetime.now().isoformat(timespec='seconds')
p=subprocess.Popen(cmd,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,bufsize=1)
rows=[];cur=None;first=None;lastend=None
with open(log,"w",encoding="utf-8") as lf:
    lf.write("# cmd: "+" ".join(cmd)+"\n# start: "+start+"\n")
    for line in p.stdout:
        t=time.perf_counter()-t0
        lf.write(f"[{t:9.3f}s] {line}"); lf.flush()
        m=re.match(r"\[(\d+)/\d+\] seed=(\d+)",line)
        if m:
            cur={"idx":int(m.group(1)),"seed":m.group(2),"t_begin":t,"cmds":"","winner":"","reason":"","turn":""}
            if first is None: first=t
        if cur:
            m=re.search(r"commands=(\d+)",line)
            if m: cur["cmds"]=m.group(1)
            m=re.search(r"winner=(\S+) reason=(\S+) turn=(\d+)",line)
            if m:
                cur.update(winner=m.group(1),reason=m.group(2),turn=m.group(3),t_end=t); rows.append(cur);cur=None
            elif "failed" in line:
                cur.update(winner="FAILED",reason=line.strip(),t_end=t); rows.append(cur);cur=None
p.wait(); total=time.perf_counter()-t0
newfile=not os.path.exists(csvp)
with open(csvp,"a",newline="",encoding="utf-8") as f:
    w=csv.writer(f)
    if newfile: w.writerow("label,seed,deck1,deck2,ai1,ai2,winner,reason,turn,commands,duel_ms,process_startup_ms,process_total_ms,started_at,exit_code".split(","))
    for r in rows:
        # duel_ms measured from '[i/N]' line printed to result line (includes engine creation + play)
        w.writerow([label,r["seed"],d1,d2,ai1,ai2,r["winner"],r["reason"],r["turn"],r["cmds"],round((r["t_end"]-r["t_begin"])*1000),round((first or 0)*1000),round(total*1000),start,p.returncode])
print(label,"done",len(rows),"duels",round(total,1),"s exit",p.returncode)
