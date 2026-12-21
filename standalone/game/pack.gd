extends SceneTree
func _init():
    var pack = PCKPacker.new()
    var dest = OS.get_cmdline_user_args()[0]
    if pack.pck_start(dest) != OK: quit(1); return
    for folder in ["images/card_portraits/trainer/", "images/charui/trainer/", "images/char_select/trainer/", "scenes/"]:
        var dir = "res://TrainerMod/" + folder
        for name in DirAccess.get_files_at(dir):
            var path = dir + name
            if name.ends_with(".png.import"):
                var cfg = ConfigFile.new()
                if cfg.load(path) != OK: quit(2); return
                var tex = cfg.get_value("remap","path")
                if pack.add_file(tex,tex) != OK: quit(3); return
            elif not name.ends_with(".tscn"): continue
            if pack.add_file(path,path) != OK: quit(4); return
            print(path)
    quit(pack.flush())
