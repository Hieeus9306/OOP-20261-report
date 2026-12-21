import csv,statistics as st,collections
rows=list(csv.DictReader(open("measurements.csv",encoding="utf-8")))
g=collections.OrderedDict()
for r in rows: g.setdefault((r["ai1"],r["ai2"]),[]).append(r)
print("| P1 | P2 | n | median ms | min | max | median ms/command | median commands | startup ms (1 tien trinh) |")
print("|---|---|---|---|---|---|---|---|---|")
for k,rs in g.items():
    d=[int(r["duel_ms"]) for r in rs];c=[int(r["commands"]) for r in rs]
    pc=[int(r["duel_ms"])/int(r["commands"]) for r in rs]
    print(f"| {k[0]} | {k[1]} | {len(rs)} | {st.median(d):.0f} | {min(d)} | {max(d)} | {st.median(pc):.0f} | {st.median(c):.0f} | {rs[0]['process_startup_ms']} |")
s=list(csv.DictReader(open("startup.csv")))
w=[int(x["wall_ms"]) for x in s];print("startup",w,st.median(w),min(w),max(w))
print("startup runs 2-5",st.median(w[1:]),min(w[1:]),max(w[1:]))
print("proc startup (to first duel line) all:",sorted(set(int(r['process_startup_ms']) for r in rows)))
