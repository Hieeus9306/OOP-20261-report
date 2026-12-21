import csv,math,collections,statistics as st
B="D:/StudyMaterials/OOP/FinalTermProject/Report/Báo cáo/evidence/balance/results.csv"
def wil(k,n,z=1.96):
    if n==0:return (0,0)
    p=k/n;d=1+z*z/n;c=(p+z*z/(2*n))/d;h=z*math.sqrt(p*(1-p)/n+z*z/(4*n*n))/d
    return (c-h,c+h)
rows=list(csv.DictReader(open(B,encoding="utf-8")))
cells=collections.OrderedDict()
for r in rows: cells.setdefault((r["ai1"],r["ai2"]),[]).append(r)
out=["| Ghế P1 (beatdown) | Ghế P2 (control) | Số trận | P1 thắng | P2 thắng | Hòa/lỗi | P1 thắng % (Wilson 95%) |","|---|---|---|---|---|---|---|"]
for (a,b),rs in cells.items():
    n=len(rs);w1=sum(r["winner"]=="P1" for r in rs);w2=sum(r["winner"]=="P2" for r in rs)
    lo,hi=wil(w1,n);out.append(f"| {a} | {b} | {n} | {w1} | {w2} | {n-w1-w2} | {100*w1/n:.0f}% ({100*lo:.0f}-{100*hi:.0f}) |")
out+=["","Gộp hai ghế theo cặp mức (thắng của mức đầu trên tổng trận; mức đó chơi cả hai bộ bài):","","| Cặp | Số trận | Thắng mức A | Thắng mức B | A thắng % (Wilson 95%) |","|---|---|---|---|---|"]
for A,Bb in [("easy","medium"),("medium","hard"),("easy","hard"),("medium","medium"),("easy","easy"),("hard","hard")]:
    n=wa=wb=0
    for (a,b),rs in cells.items():
        if (a,b)==(A,Bb):
            for r in rs:
                n+=1;wa+=r["winner"]=="P1";wb+=r["winner"]=="P2"
        elif (a,b)==(Bb,A) and A!=Bb:
            for r in rs:
                n+=1;wa+=r["winner"]=="P2";wb+=r["winner"]=="P1"
    lo,hi=wil(wa,n);out.append(f"| {A} vs {Bb} | {n} | {wa} | {wb} | {100*wa/n:.0f}% ({100*lo:.0f}-{100*hi:.0f}) |")
# deck win rate
tot=len(rows);p1=sum(r["winner"]=="P1" for r in rows)
out+=["","Lý do kết thúc: "+str(dict(collections.Counter(r["reason"] for r in rows))),f"Tổng {tot} trận; mọi trận hoàn thành, exit code khác 0: {sum(r['exit_code']!='0' for r in rows)}"]
print("\n".join(out))
