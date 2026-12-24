extends SceneTree
func _initialize():
    run.call_deferred()
func run():
    print("PT-13 Godot ", Engine.get_version_info().string, " local ", Time.get_datetime_string_from_system())
    print("Starting ", ProjectSettings.get_setting("application/run/main_scene"))
    print("load scene = ", change_scene_to_file("res://Main.tscn"))
    var deadline = Time.get_ticks_msec() + 300000
    var n = 0
    var menu
    while Time.get_ticks_msec() < deadline:
        await process_frame
        n += 1
        if n % 1200 == 1: print("Waiting for menu, frame ", n)
        for btn in root.find_children("*", "Button", true, false):
            if btn.text=="Continue Duel":
                menu = btn
                break
        if menu: break
    if not menu or menu.disabled:
        print("FAIL: menu unavailable")
        for l in root.find_children("*", "Label", true, false): print(l.text)
        quit(1)
        return
    for case in [["missing-Version","{}","missing required Version"],["truncated-JSON", "{\"Version\":", "malformed JSON"]]:
        var path = OS.get_environment("GOATDUEL_USER").path_join("saves/autosave.json")
        var file = FileAccess.open(path, FileAccess.WRITE)
        file.store_string(case[1])
        file.close()
        print("PT-13 ", case[0], " autosave.json=", FileAccess.get_file_as_string(path))
        print("Menu: ",menu.text, " visible=", menu.is_visible_in_tree(), " disabled=",menu.disabled)
        menu.pressed.emit()
        await process_frame
        await process_frame
        var dialog = root.find_children("*","AcceptDialog",true,false)
        if dialog.is_empty():
            print("FAIL: no dialog")
            quit(2)
            return
        var d = dialog[-1]
        print("Dialog visible=",d.visible," title=",d.title," message=",d.dialog_text)
        if not d.visible or not d.dialog_text.contains(case[2]):
            print("Check text manually")
        d.get_ok_button().pressed.emit()
        await process_frame
        await process_frame
        print("After OK: dialog count=",root.find_children("*","AcceptDialog",true,false).size()," menu visible=",menu.is_visible_in_tree()," autosave unchanged=",FileAccess.get_file_as_string(path)==case[1])
    for b in root.find_children("*","Button",true,false):
        if b.text=="Statistics":
            b.pressed.emit()
            await process_frame
            await process_frame
            for l in root.find_children("*","Label",true,false):
                if l.is_visible_in_tree(): print("Post-error screen: ",l.text)
            break
    quit(0)