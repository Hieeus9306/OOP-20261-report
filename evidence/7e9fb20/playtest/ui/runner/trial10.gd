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
	await a.snap("PT16-choice-match2")
	for b in a.buttons():
		if b is Button and not b.disabled and b.text=="" and b.global_position.y>540 and b.global_position.y<710 and abs(b.size.x-100)<0.2 and b.global_position.x>970:
			a.logx(["summon slot",Time.get_ticks_msec(),b.global_position])
			b.pressed.emit()
			break
	var prev=""
	var t=Time.get_ticks_msec()
	while Time.get_ticks_msec()-t<3500:
		await a.tick(1)
		var now=Time.get_ticks_msec()
		var phase=a.btn("End")
		var msg=""
		for lab in a.root.find_children("*","RichTextLabel",true,false):
			if lab.get_parsed_text().contains("Turn 1: You"): msg=lab.get_parsed_text().strip_edges().split("\n")[-1]
		var seen=[]
		for k in a.buttons():
			if k.global_position.y>540 and k.global_position.y<710 and abs(k.size.x-100)<0.2 and k.tooltip_text!="":seen.append(k.tooltip_text.split("\n")[0])
		var state=str([msg,phase!=null and not phase.disabled,seen])
		if state!=prev:
			a.logx(["PT16 last event, End enabled, field tooltip",now,state])
			prev=state

	await a.snap("PT16-summon-match2")
	a.dump_ui()
	showboard(a)
func showboard(a):
	a.logx(a.buttons().filter(func(b):return b is Button and not b.disabled).map(func(b):return b.text if b.text else [b.global_position.round(),b.size]))
