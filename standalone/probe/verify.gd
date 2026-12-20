extends SceneTree
func _init():
    if not ProjectSettings.load_resource_pack(OS.get_cmdline_user_args()[0]): quit(1); return
    for entry in ["card_portraits/trainer/strike_trainer","card_portraits/trainer/defend_trainer","charui/trainer/big_energy","charui/trainer/text_energy","charui/trainer/energy_counter"]:
        var tex = load("res://TrainerMod/images/" + entry + ".png")
        if not tex or tex.get_width() <= 0: quit(2); return
        print(entry," ",tex.get_size())
    var scene = load("res://TrainerMod/scenes/energy_counter_trainer.tscn")
    if not scene: quit(3); return
    var n = scene.instantiate()
    if not n.get_node("Layers/Orb").texture or not n.get_node("Label"): quit(4); return
    n.free()
    print("PASS")
    quit()
