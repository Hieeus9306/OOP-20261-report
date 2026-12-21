import json, csv, glob, os, collections, sys
root = sys.argv[1]
data = os.path.join(root, "data")
out = []
def p(s=""): out.append(s); print(s)
j = json.load(open(os.path.join(data,"goat_cards.json"), encoding="utf-8"))
p(f"goat_cards.json: version={j['version']} entries(cards)={len(j['cards'])} with_script_field={sum(1 for c in j['cards'] if c.get('script'))} without={sum(1 for c in j['cards'] if not c.get('script'))}")
rows = list(csv.DictReader(open(os.path.join(root,"tests/GoatDuel.Tests/reports/CardIdCoverage.csv"), encoding="utf-8")))
p(f"CardIdCoverage.csv: data_rows={len(rows)} distinct_CardId={len({r['CardId'] for r in rows})}")
for col in rows[0].keys():
    if col in ("CardId","Name","Banlist"): continue
    p(f"  {col}: True={sum(1 for r in rows if r[col]=='True')} False={sum(1 for r in rows if r[col]=='False')}")
p("  Banlist: " + ", ".join(f"{k}={v}" for k,v in sorted(collections.Counter(r['Banlist'] for r in rows).items())))
g = list(csv.DictReader(open(os.path.join(root,"tests/GoatDuel.Tests/reports/LuaApiGaps.csv"), encoding="utf-8")))
ids=set(); 
for r in g:
    for x in r['CardIds'].split(';'):
        if x.strip(): ids.add(x.strip())
p(f"LuaApiGaps.csv: data_rows(api)={len(g)} distinct_card_ids={len(ids)} sum_BlockedCards_col={sum(int(r['BlockedCards']) for r in g)}")
decks = glob.glob(os.path.join(data,"decks","*.json"))
p(f"data/decks: files={len(decks)}")
sizes=[]
for f in decks:
    d=json.load(open(f,encoding="utf-8")); sizes.append(sum(e['count'] for e in d['main']))
p(f"  main-deck size min={min(sizes)} max={max(sizes)}; decks_with_extra={sum(1 for f in decks if json.load(open(f,encoding='utf-8')).get('extra'))}")
b = json.load(open(os.path.join(data,"banlist.json"),encoding="utf-8"))
p(f"banlist.json: name={b['name']!r} forbidden={len(b.get('forbidden',[]))} limited={len(b.get('limited',[]))} semiLimited={len(b.get('semiLimited',[]))}")
e = json.load(open(os.path.join(data,"effects.json"),encoding="utf-8"))
effs=e['effects']; cont=e.get('continuous',{})
p(f"effects.json: version={e['version']} effects_cards={len(effs)} effect_definitions={sum(len(v) for v in effs.values())} continuous_cards={len(cont)} continuous_definitions={sum(len(v) for v in cont.values())}")
ops=collections.Counter()
for v in effs.values():
    for d in v:
        for o in d.get('operations',[]): ops[o['op']]+=1
        for o in (d.get('cost') or []): ops['cost:'+o['op']]+=1
p(f"  distinct_operation_ops={len([k for k in ops if not k.startswith('cost:')])} total_operation_uses={sum(v for k,v in ops.items() if not k.startswith('cost:'))}; distinct_cost_ops={len([k for k in ops if k.startswith('cost:')])}")
p("  ops: " + ", ".join(f"{k}={v}" for k,v in sorted(ops.items())))
ab=collections.Counter(c['ability'] for v in cont.values() for c in v)
p(f"  continuous distinct abilities={len(ab)}: " + ", ".join(f"{k}={v}" for k,v in sorted(ab.items())))
kinds=collections.Counter(d.get('kind','Activated') for v in effs.values() for d in v)
p("  effect kind: " + ", ".join(f"{k}={v}" for k,v in sorted(kinds.items())))
so = os.path.join(data,"script_overrides")
lua = glob.glob(os.path.join(so,"c*.lua"))
p(f"script_overrides: lua_files={len(lua)}")
for fn in ["excluded_scripts.json","phase3_scripts.json","phase4_scripts.json"]:
    d=json.load(open(os.path.join(so,fn),encoding="utf-8"))
    k=[x for x in d if x not in ("version",)]
    p(f"  {fn}: keys={list(d.keys())} " + ", ".join(f"{x}={len(d[x])}" for x in d if isinstance(d[x],list)))
open(os.path.join(sys.argv[2],"card_counts_output.txt"),"w",encoding="utf-8").write("\n".join(out)+"\n")
