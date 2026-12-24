extends RefCounted
func start(a):
	await a.press("Exit")
	await a.tick(6)
	a.dump_ui()
	if a.btn("Save and Quit to Menu"):await a.press("Save and Quit to Menu")
	await a.tick(20)
	a.dump_ui()
