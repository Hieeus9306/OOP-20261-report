extends SceneTree
var out=OS.get_environment("PT_OUT")+"/"
var file=FileAccess.open(out+OS.get_environment("PT_CASE")+".log",FileAccess.WRITE)
func logx(v):
	print(v)
	file.store_line(str(v))
	file.flush()
func tick(n=2):
	for i in range(n):
		await process_frame
func buttons():
	return root.find_children("*","BaseButton",true,false).filter(func(b):return b.is_visible_in_tree())
func btn(t):
	for b in buttons():
		if b is Button and b.text==t:
			return b
	return null
func press(t):
	var b=btn(t)
	if not b or b.disabled:
		logx("NOT AVAILABLE "+t)
		dump_ui()
		quit(2)
		await process_frame
		return
	logx("press "+t)
	b.pressed.emit()
	await tick(3)
func labels():
	var a=[]
	for l in root.find_children("*","Label",true,false):
		if l.is_visible_in_tree() and l.text.strip_edges()!="":
			a.append(l.text)
	return a
func dump_ui():
	logx(str(labels()).left(1250))
	logx(str(buttons().map(func(b):return b.text if b is Button and b.text else b.get_class())).left(1100))
	for l in root.find_children("*","LineEdit",true,false):
		if l.is_visible_in_tree():logx([l.placeholder_text,l.text])
func snap(tag):
	await tick(3)
	logx([tag,Time.get_ticks_msec(),labels().filter(func(s):return s.length()<155)])
	if DisplayServer.get_name()!="headless":
		RenderingServer.force_draw(false)
		var img=root.get_texture().get_image()
		logx([tag,img.get_size(),img.save_png(out+tag+".png")])
func _initialize():
	run.call_deferred()
func run():
	logx([Time.get_datetime_string_from_system(),Engine.get_version_info().string,DisplayServer.get_name()])
	var packed=load("res://Main.tscn")
	var main=packed.instantiate()
	root.add_child(main)
	current_scene=main
	var t=Time.get_ticks_msec()
	while not btn("Deck Builder") and Time.get_ticks_msec()-t<650000:
		await tick(4)
	await tick(4)
	if not btn("Deck Builder"):
		dump_ui()
		quit(1)
		return
	logx("MENU READY")
	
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
