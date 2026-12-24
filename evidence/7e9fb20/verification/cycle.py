from pathlib import Path
import re,hashlib,json,csv
r=Path("Report/Báo cáo")
e=r/'evidence/7e9fb20'; t=e/'playtest'; c=r/'contents'
def tex(stem):return (c/(stem+'.tex')).read_text(encoding='utf8')


import subprocess,os,time,datetime
pw=Path('Report/agent-work/pt-ui').resolve()
project=pw/'fresh/src/GoatDuel.Godot'
game=Path('Goat-Duel-Simulator').resolve()
exe=Path('D:/Programming/Godot/Godot_v4.7.2-stable_mono_win64/Godot_v4.7.2-stable_mono_win64.exe')
wrk=pw/'rubric-extra'
wrk.mkdir(exist_ok=True)

import psutil
d=wrk/datetime.datetime.now().strftime('mem-%H%M%S')
d.mkdir()
print(d,flush=True)
files=[x for x in (game/'src').rglob('*.cs') if not {'bin','obj','.godot'}&set(x.parts)]
bad=[f.name for f in files if not (pw/'fresh/src'/f.relative_to(game/'src')).is_file() or f.read_bytes().replace(b'\r',b'')!=(pw/'fresh/src'/f.relative_to(game/'src')).read_bytes().replace(b'\r',b'')]
print('src',len(files),bad[:8],flush=True)
s=(project/'pt.gd').read_text(encoding='utf-8-sig').split('var k=2')[0]
s+="""
	for j in range(21):
		if j>0:
			for namex in ["Watch AI Duel","Watch Last Replay"]:
				await press(namex)
				if namex=="Watch AI Duel":
					await tick(6)
					await press("Start")
				await tick(22)
				await press("Exit")
				await tick(6)
				await press("Quit to Menu")
				await tick(15)
		if not btn("Deck Builder"):
			dump_ui()
			quit(3)
			return
		logx("MENU %d %d %d %d %d %d" % [j,Time.get_ticks_msec(),get_node_count(),Performance.get_monitor(Performance.OBJECT_ORPHAN_NODE_COUNT),Performance.get_monitor(Performance.OBJECT_COUNT),OS.get_static_memory_usage()])
		await create_timer(0.25).timeout
	quit()
"""
script=d/'menu-check.gd'
script.write_text(s,encoding='utf8')
import shutil
(d/'profile/saves').mkdir(parents=True)
shutil.copy2(t/'save/last_replay.json',d/'profile/saves/last_replay.json')
env=dict(os.environ,GOATDUEL_DATA=str(game/'data'),GOATDUEL_USER=str(d/'profile'),PT_OUT=str(d),PT_CASE='menu')
with (d/'console.log').open('wb') as o, (d/'ram.csv').open('w',newline='') as stream:
 p=subprocess.Popen([str(exe),'--headless','--path',str(project),'--script',script.as_posix(),'--max-fps',os.environ.get('SAMPLE_FPS','60'),'--log-file',str(d/'engine.log')],stdout=o,stderr=o,env=env,cwd=project,creationflags=subprocess.CREATE_NO_WINDOW)
 proc=psutil.Process(p.pid);start=time.monotonic()
 cw=csv.writer(stream);cw.writerow(['cycle','ticks_ms','nodes','orphans','objects','static_bytes','rss_bytes','private_bytes'])
 n=0
 while p.poll() is None:
  if time.monotonic()-start>270:p.terminate();break
  if (d/'menu.log').exists():
   lines=[l for l in (d/'menu.log').read_text(encoding='utf8',errors='ignore').splitlines() if l.startswith('MENU ') and len(l.split())==7]
   if len(lines)>n:
    n=len(lines);mem=proc.memory_info()
    cw.writerow(lines[-1].split()[1:]+[mem.rss,mem.private]);stream.flush()
  time.sleep(.047)
 print('exit',p.wait(),n)
print((d/'console.log').read_text(encoding='utf8',errors='ignore')[-410:])
