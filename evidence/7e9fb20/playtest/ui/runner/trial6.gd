extends RefCounted
func start(a):
	if a.btn("End") and not a.btn("End").disabled:await a.press("End")
	elif a.btn("Pass") and not a.btn("Pass").disabled:await a.press("Pass")
	else:
		a.dump_ui()
		showboard(a)
		return
	await observe(a,18)
	a.dump_ui()
	await a.snap("PT16-after")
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
