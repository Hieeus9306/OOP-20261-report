extends RefCounted
func start(a):
	var found=false
	for b in a.buttons():
		if not (b is Button) or b.disabled or b.text!="" or b.global_position.y<825 or b.size.x>95: continue
		a.logx(["hand",b.global_position,b.size,b.tooltip_text.left(55)])
		b.pressed.emit()
		await a.tick(4)
		for m in a.root.find_children("*","PopupMenu",true,false):
			if not m.visible:continue
			var choice=-1
			for j in m.item_count:
				a.logx(["offer",m.get_item_text(j)])
				if m.get_item_text(j).contains("Normal Summon"):choice=m.get_item_id(j)
			if choice!=-1:
				m.id_pressed.emit(choice)
				found=true
			m.hide()
		await a.tick(3)
		if found:break
	if not found:
		showboard(a)
		return
	await a.snap("PT16-choice")
	for b in a.buttons():
		if b is Button and not b.disabled and b.text=="" and b.global_position.y>540 and b.global_position.y<710 and b.size.x==100:
			a.logx(["summon slot",Time.get_ticks_msec(),b.global_position])
			b.pressed.emit()
			break
	await observe(a,2)
	await a.snap("PT16-summon")
	a.dump_ui()
	showboard(a)
func showboard(a):
	a.logx(a.buttons().filter(func(b):return b is Button and not b.disabled).map(func(b):return b.text if b.text else [b.global_position.round(),b.size]))
func observe(a,secs):
	var deadline=Time.get_ticks_msec()+secs*1000
	var prev=""
	var gaps=[]
	var mark=Time.get_ticks_msec()
	var last=mark
	while Time.get_ticks_msec()<deadline:
		await a.tick(1)
		var now=Time.get_ticks_msec()
		gaps.append(now-last)
		last=now
		var frame=""
		for l in a.root.find_children("*","RichTextLabel",true,false):
			var msg=l.get_parsed_text()
			if msg.length()>20:frame+=msg.right(210)
		if frame!=prev:
			a.logx(["frame",now,frame])
			prev=frame
	a.logx(["time start",mark,"frame intervals ms",gaps])
