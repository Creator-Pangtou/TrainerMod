extends SceneTree
func _init():
    var pack = PCKPacker.new()
    var dest = OS.get_cmdline_user_args()[0]
    if pack.pck_start(dest) != OK: quit(1); return
    for ext in ["tres", "gdshader"]:
        var transition = "res://TrainerMod/transitions/trainer." + ext
        if pack.add_file(transition, transition) != OK: quit(7); return
    for folder in ["sounds/", "images/card_portraits/trainer/", "images/charui/trainer/", "images/char_select/trainer/", "images/locations/", "images/hands/", "images/powers/", "images/powers/big/", "images/relics/", "images/relics/big/", "scenes/", "wolf/", "wolf/images/", "trainer/", "trainer/images/", "hawk/", "hawk/images/", "stitched/", "stitched/images/", "bear/", "bear/images/", "rat/", "rat/images/", "turtle/", "turtle/images/", "rabbit/", "rabbit/images/", "fox/", "fox/images/", "lion/", "lion/images/", "elephant/", "elephant/images/"]:
        var dir = "res://TrainerMod/" + folder
        for name in DirAccess.get_files_at(dir):
            var path = dir + name
            if name.ends_with(".png.import") or name.ends_with(".wav.import"):
                var cfg = ConfigFile.new()
                if cfg.load(path) != OK: quit(2); return
                var tex = cfg.get_value("remap","path")
                if pack.add_file(tex,tex) != OK: quit(3); return
            elif not name.ends_with(".atlas") and not name.ends_with(".spine-json") and not name.ends_with(".tscn"): continue
            if pack.add_file(path,path) != OK: quit(4); return
            print(path)
    # Inline icons have no TextureRect to apply the energy counter tint at runtime.
    var counter = load("res://TrainerMod/scenes/energy_counter_trainer.tscn").instantiate()
    var tint = counter.get_node("Layers/Orb").self_modulate
    counter.free()
    var icons = "res://TrainerMod/images/charui/trainer/"
    var pixels = load(icons + "text_energy.png").get_image()
    for y in pixels.get_height():
        for x in pixels.get_width():
            pixels.set_pixel(x, y, (pixels.get_pixel(x, y) * tint).clamp())
    var temp = "user://trainer_text_energy.res"
    if ResourceSaver.save(ImageTexture.create_from_image(pixels), temp) != OK: quit(5); return
    if pack.add_file(icons + "text_energy.res", temp) != OK: quit(6); return
    quit(pack.flush())
