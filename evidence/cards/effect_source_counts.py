# Dem so la chay effect bang Lua (EffectSource.Script) va bang JSON (EffectSource.Json) theo CardIdCoverage.csv da commit.
import csv, sys, collections, json
clone = sys.argv[1]
rows = list(csv.DictReader(open(clone + "/tests/GoatDuel.Tests/reports/CardIdCoverage.csv" if len(sys.argv)<3 else sys.argv[2], encoding="utf-8")))
b = lambda r, k: r[k] == "True"
print("CardIdCoverage.csv data rows:", len(rows))
c = collections.Counter()
for r in rows:
    lua, dsl, noown = b(r, "LuaEnabled"), b(r, "DslEffect"), b(r, "NoOwnEffect")
    # EffectSource: Script neu LuaEnabled; Json neu khong Script va co Effects (DslEffect); con lai None
    if lua: src = "Script"
    elif dsl: src = "Json"
    else: src = "None"
    c[src] += 1
    c[("Script&Dsl" if lua and dsl else "x")] += 0
    if lua and dsl: c["Script va DslEffect cung True"] += 1
print("EffectSource=Script (LuaEnabled=True):", c["Script"])
print("EffectSource=Json (LuaEnabled=False, DslEffect=True):", c["Json"])
print("EffectSource=None (khac):", c["None"])
print("Script va DslEffect cung True (JSON bi bo vi Script thang):", c["Script va DslEffect cung True"])
print("DslEffect=True tong:", sum(b(r, "DslEffect") for r in rows))
# Chi tiet nhom None
n = collections.Counter()
for r in rows:
    if not b(r,"LuaEnabled") and not b(r,"DslEffect"):
        if b(r,"NoOwnEffect"): n["None: NoOwnEffect (quai thuong khong effect)"] += 1
        elif b(r,"StandardRitual") or b(r,"StandardFusion") or b(r,"FusionSubstitute"): n["None: Ritual/Fusion chuan"] += 1
        else: n["None: con lai (chua ho tro hoac vo effect)"] += 1
for k,v in sorted(n.items()): print(k, v)
# effects.json
e = json.load(open(clone + "/data/effects.json", encoding="utf-8"))
print("effects.json: la co effect =", len(e["effects"]), "; la co continuous =", len(e.get("continuous", {})))
