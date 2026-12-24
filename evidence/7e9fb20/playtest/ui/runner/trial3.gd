extends RefCounted
func start(a):
	await a.press("Deck Builder")
	await a.press("New")
	a.dump_ui()
	for l in a.root.find_children("*","LineEdit",true,false):
		if l.placeholder_text=="Deck name":
			l.text="PT-40"
			l.text_changed.emit(l.text)
		if l.placeholder_text=="" and search==null: search=l
	var names=["Axe Raider","Battle Ox","Celtic Guardian","Archfiend Soldier","Gemini Elf","Mechanicalchaser","Opticlops","Luster Dragon","Goblin Attack Force","Berserk Gorilla","Giant Soldier of Stone","Mystical Elf","La Jinn the Mystical Genie of the Lamp"]
	for card in names:
		await add_cards(a,card,3)
	await a.snap("PT09-39")
	await add_cards(a,"Pot of Greed",1)
	await a.snap("PT10-one")
	await add_cards(a,"Pot of Greed",1)
	await a.snap("PT10-two")
	await add_cards(a,"Dark Hole",1)
	await a.snap("PT10-forbidden")
	await add_cards(a,"Thousand-Eyes Restrict",1)
	await a.snap("PT02-fusion")
	await a.press("Save")
	await a.snap("PT01-save")
	if a.btn("Deck Builder"): await a.press("Deck Builder")
	await a.press("New")
	await a.tick(5)
	var found=false
	for opt in a.root.find_children("*","OptionButton",true,false):
		for i in opt.item_count:
			if opt.get_item_text(i)=="PT-40":
				opt.select(i)
				opt.item_selected.emit(i)
				found=true
				break
	if not found:a.logx("RELOAD FAILED")
	await a.tick(6)
	await a.snap("PT05-reload")
	for l in a.root.find_children("*","LineEdit",true,false):
		if l.placeholder_text=="Deck name":
			a.logx(["reload",l.text])
			l.text="PT-40-reloaded"
			l.text_changed.emit(l.text)
	await a.press("Save")
	if a.btn("Deck Builder"): await a.press("Deck Builder")
	for card in ["Fissure","Smashing Ground","Sakuretsu Armor","Dust Tornado","Waboku","Scapegoat"]:
		await add_cards(a,card,3)
	await add_cards(a,"Book of Moon",2)
	await a.snap("PT09-60")
	await add_cards(a,"Jar of Greed",1)
	await a.snap("PT09-61")
	await a.press("New")
	for d in a.root.find_children("*","ConfirmationDialog",true,false):
		if d.visible: d.confirmed.emit()
	await a.tick(5)
	return
var search
func add_cards(a,s,c):
	search.text=s
	search.text_submitted.emit(s)
	await a.tick(3)
	var tile=null
	for b in a.buttons():
		if b is Button and b.text=="" and (b.custom_minimum_size.x==88 or b.size.x==88):
			tile=b
			break
	if tile==null:
		a.logx(["NO CARD",s,a.buttons().filter(func(b):return b is Button and b.text=="").map(func(b):return b.custom_minimum_size)])
		a.dump_ui()
		return
		await a.tick()
		return
	for j in c:
		tile.pressed.emit()
		await a.tick(2)
	a.logx([s,c,a.labels().filter(func(t):return t.begins_with("Added") or t.begins_with("Main Deck:") or t.begins_with("Fusion Deck:") or t.contains("Forbidden") or t.contains("up to"))])
