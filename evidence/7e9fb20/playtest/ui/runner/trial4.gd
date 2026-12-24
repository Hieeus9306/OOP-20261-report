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
	await a.snap("PT16-setup")
	if not a.btn("Start") or a.btn("Start").disabled:return
	await a.press("Start")
	await observe(a,13)
	a.dump_ui()
	await a.snap("PT16-open")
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
