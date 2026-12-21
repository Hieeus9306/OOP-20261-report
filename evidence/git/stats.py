import subprocess, csv, collections, datetime, fnmatch, re, sys, os
R="D:/StudyMaterials/OOP/FinalTermProject/Goat-Duel-Simulator"
O="D:/StudyMaterials/OOP/FinalTermProject/Report/Báo cáo/evidence/git"
def g(*a):
    return subprocess.run(["git","-C",R,*a],capture_output=True,text=True,encoding="utf-8",errors="replace").stdout
rows=[l.split("|",4) for l in g("log","--no-merges","--format=%H|%an|%ae|%aI|%s").splitlines()]
rows2=[l.split("|",4) for l in g("log","--format=%H|%an|%ae|%aI|%s").splitlines()]
wk=collections.Counter()
for h,an,ae,d,s in rows:
    dt=datetime.datetime.fromisoformat(d)
    mon=(dt.date()-datetime.timedelta(days=dt.weekday()))
    wk[(mon,an)]+=1
with open(O+"/commits-per-week.csv","w",newline="",encoding="utf-8") as f:
    w=csv.writer(f);w.writerow(["week_start_monday","author","commits_no_merge"])
    for (m,a),c in sorted(wk.items()): w.writerow([m.isoformat(),a,c])
weeks=sorted({m for m,a in wk})
allw=sorted({(datetime.datetime.fromisoformat(d).date()-datetime.timedelta(days=datetime.datetime.fromisoformat(d).weekday())) for _,_,_,d,_ in rows2})
last=datetime.datetime.fromisoformat(rows2[0][3])
def within(h):
    return [r for r in rows2 if last-datetime.datetime.fromisoformat(r[3])<=datetime.timedelta(hours=h)]
w48=within(48);w7=within(168)
w48n=[r for r in rows if last-datetime.datetime.fromisoformat(r[3])<=datetime.timedelta(hours=48)]
w7n=[r for r in rows if last-datetime.datetime.fromisoformat(r[3])<=datetime.timedelta(hours=168)]
print("last",last,"all",len(rows2),"nomerge",len(rows))
print("48h all",len(w48),"nomerge",len(w48n),"7d all",len(w7),"nomerge",len(w7n))
print("weeks(nomerge)",len(weeks),"weeks(all)",len(allw),[w.isoformat() for w in allw])
iso=sorted({ (m.isocalendar()[0],m.isocalendar()[1]) for m in allw}); print(iso)
# per-author per-week
cnt=collections.Counter(a for _,a,_,_,_ in rows);print(cnt)
cm=collections.Counter(a for _,a,_,_,_ in rows2);print(cm)
# blame
files=g("ls-files","-z","--","src","tests").split("\0")
cs=[f for f in files if f.endswith(".cs")]
def gen(f): return "/obj/" in "/"+f or f.endswith(".g.cs") or f.endswith(".Designer.cs")
scopes={
 "a_logic":[f for f in cs if f.startswith("src/") and not f.startswith("src/GoatDuel.Godot/") and not f.startswith("src/GoatDuel.Console/") and not gen(f)],
 "b_all_src":[f for f in cs if f.startswith("src/")],
 "c_tests":[f for f in cs if f.startswith("tests/")]}
res={}
for sc,fl in scopes.items():
    c=collections.Counter()
    for f in fl:
        out=subprocess.run(["git","-C",R,"blame","-w","-M","-C","--line-porcelain","HEAD","--",f],capture_output=True,encoding="utf-8",errors="replace").stdout
        auth=None
        for l in out.splitlines():
            if l.startswith("author "): auth=l[7:]
            elif l.startswith("\t"):
                if l[1:].strip(): c[auth]+=1
    res[sc]=(len(fl),c)
with open(O+"/blame.csv","w",newline="",encoding="utf-8") as f:
    w=csv.writer(f);w.writerow(["scope","files","author","nonblank_lines","percent"])
    for sc,(n,c) in res.items():
        t=sum(c.values())
        for a,v in c.most_common(): w.writerow([sc,n,a,v,f"{100*v/t:.1f}"])
        w.writerow([sc,n,"TOTAL",t,"100.0"])
for sc,(n,c) in res.items(): print(sc,n,dict(c),sum(c.values()))
