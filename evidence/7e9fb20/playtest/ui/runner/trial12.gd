extends RefCounted
func start(a):
	if a.btn("Back") and not a.btn("Play vs AI"):
		await a.press("Back")
		for dialog in a.root.find_children("*","ConfirmationDialog",true,false):
			if dialog.visible:
				a.logx(dialog.dialog_text)
				dialog.confirmed.emit()
				dialog.hide()
		await a.tick(8)
	if a.btn("Play vs AI"): await a.press("Play vs AI")
	await a.tick(10)
	a.dump_ui()
	var opts=a.root.find_children("*","OptionButton",true,false).filter(func(o):return o.is_visible_in_tree())
	for j in opts.size():
		var o=opts[j]
		var n="PT-40" if j==0 else "goat_control"
		for i in o.item_count:
			if o.get_item_text(i)==n:
				o.select(i)
				o.item_selected.emit(i)
				break
		a.logx(["selected",o.text])
	await a.tick(5)
	a.dump_ui()
	if not a.btn("Start") or a.btn("Start").disabled:return
	a.btn("Start").pressed.emit()
	await a.tick(1)
	for d in a.root.find_children("*","ConfirmationDialog",true,false):
		if d.visible:
			a.logx(["start practice only",d.dialog_text])
			if d.dialog_text.to_lower().contains("duel") or d.dialog_text.to_lower().contains("save"):
				d.confirmed.emit()
	var prev=""
	var t=Time.get_ticks_msec()
	for j in 350:
		await a.tick(1)
		var now=Time.get_ticks_msec()
		var rot=[]
		for b in a.root.find_children("*","Control",true,false):
			if abs(b.rotation)>0.00001 and abs(b.rotation)<0.14:
				rot.append([b.global_position.round(),b.rotation])
		var latest=""
		for l in a.root.find_children("*","RichTextLabel",true,false):
			var msg=l.get_parsed_text()
			if msg.contains("shuffles"):latest=msg.strip_edges().split("\n")[-1]
		if str([rot,latest])!=prev:
			a.logx(["PT16 opening trial3",now,rot,latest])
			prev=str([rot,latest])
	a.dump_ui()
