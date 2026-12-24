extends SceneTree
var dir=OS.get_environment("PT_OUT")+"/"
var f=FileAccess.open(dir+"frames.tsv",FileAccess.WRITE)
var last=0
var lognode
var slots=[]
var last_log=""
var old=""
var click=false
var due=0
var counter=0
var was_ready=false
var beats=FileAccess.open(dir+"events.tsv",FileAccess.WRITE)
func beat():
	beats.store_line(str(Time.get_ticks_usec())+"\tprocess")
	if Engine.get_process_frames()%60==0:
		beats.flush()
		f.flush()
func input_event(ev):
	if ev is InputEventMouseButton:
		beats.store_line(str(Time.get_ticks_usec())+"\t"+("down" if ev.pressed else "up")+"\t"+str(ev.position))
func _initialize():
	root.window_input.connect(input_event)
	process_frame.connect(beat)
	f.store_line("usec\tgap_usec\tinput\tlog_change\tfield_change")
	print("PT16 ",Time.get_datetime_string_from_system()," ",Engine.get_version_info().string)
	RenderingServer.frame_post_draw.connect(record)
	change_scene_to_file("res://Main.tscn")
func record():
	var now=Time.get_ticks_usec()
	var pressed=Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT)
	var event=""
	if click!=pressed:
		event=("down " if pressed else "up ")+str(root.get_mouse_position().round())
		click=pressed
		due=now+3000000
	if not is_instance_valid(lognode) and was_ready:
		for l in root.find_children("*","RichTextLabel",true,false):
			if l.get_parsed_text().contains("shuffles") or l.get_parsed_text().contains("Turn 1:"):
				lognode=l
				break
	if not was_ready and Engine.get_frames_drawn()%5==0:
		for b in root.find_children("*","Button",true,false):
			if b.text=="Play vs AI":
				print("PT16 MENU ready")
				was_ready=true
	var msg=""
	var diff=""
	if is_instance_valid(lognode):
		if slots.is_empty() or not is_instance_valid(slots[0]):
			slots=[]
			for b in root.find_children("*","Button",true,false):
				if abs(b.size.x-100)<1 and abs(b.size.y-144)<1 and b.is_visible_in_tree():slots.append(b)
		var s=lognode.get_parsed_text()
		if last_log!=s:
			msg=(s.substr(last_log.length()) if s.begins_with(last_log) else s.right(160)).strip_edges().replace("\n"," / ")
			last_log=s
			if msg!="":
				print(now," ",msg)
				due=now+2300000
		var view=[]
		for b in slots:
			if is_instance_valid(b) and (b.tooltip_text!="" or abs(b.rotation)>0.0001):
				view.append(str(b.global_position.round())+" "+b.tooltip_text.get_slice("\n",0)+" "+str(snappedf(b.rotation,0.001)))
		var field="; ".join(view)
		if field!=old:
			diff=field
			old=field
	else:
		last_log=""
		slots=[]
	f.store_line(str(now)+"\t"+str(now-last if last else 0)+"\t"+event+"\t"+msg+"\t"+diff)
	last=now
	if Engine.get_frames_drawn()%60==0:f.flush()
