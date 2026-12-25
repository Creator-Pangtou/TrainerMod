extends SceneTree
func _init():
    if not ProjectSettings.load_resource_pack(OS.get_cmdline_user_args()[0]): quit(1); return
    # Game over outside combat calls SetAnimation("die") on a fresh skeleton.
    var trainer = JSON.parse_string(FileAccess.get_file_as_string("res://TrainerMod/trainer/trainer.spine-json"))
    if not trainer or trainer.get("animations", {}).get("die", {}).is_empty():
        push_error("Missing trainer game-over animation: die")
        quit(18); return
    var whistle = load("res://TrainerMod/sounds/trainer_select.wav") as AudioStreamWAV
    if not whistle or whistle.loop_mode != AudioStreamWAV.LOOP_DISABLED or not is_equal_approx(whistle.get_length(), 2.5):
        quit(16); return
    print("Trainer select whistle: ", whistle.get_length(), " s")
    var growl = load("res://TrainerMod/sounds/trainer_transition.wav") as AudioStreamWAV
    if not growl or growl.loop_mode != AudioStreamWAV.LOOP_DISABLED or not is_equal_approx(growl.get_length(), 1.1):
        quit(17); return
    print("Trainer wolf growl: ", growl.get_length(), " s")
    var transition = load("res://TrainerMod/transitions/trainer.tres") as ShaderMaterial
    if not transition or not transition.shader or transition.get_shader_parameter("threshold") != 0.0:
        quit(15); return
    for relic in ["bone_whistle", "bone_horn", "giant_collar", "silver_bell_trainer", "tinder_trainer", "honeydew_trainer", "eye_patch_trainer", "spear_trainer", "bait_trainer"]:
        for part in [relic, relic + "_outline", "big/" + relic]:
            var icon = load("res://TrainerMod/images/relics/" + part + ".png")
            var side = 256 if part.begins_with("big/") else 128
            if not icon or icon.get_size() != Vector2(side, side): quit(12); return
            print(part, " ", icon.get_size())
    for asset in ["wolf.atlas", "wolf.spine-json"]:
        if not FileAccess.file_exists("res://TrainerMod/wolf/" + asset): quit(10); return
    for image in ["wolf", "strike", "howl"]:
        if not load("res://TrainerMod/wolf/images/" + image + ".png"): quit(11); return
    for entry in ["card_portraits/trainer/strike_trainer","card_portraits/trainer/defend_trainer","charui/trainer/big_energy","charui/trainer/text_energy","charui/trainer/energy_counter","charui/trainer/beast_team"]:
        var tex = load("res://TrainerMod/images/" + entry + ".png")
        if not tex or tex.get_width() <= 0: quit(2); return
        print(entry," ",tex.get_size())
    var scene = load("res://TrainerMod/scenes/energy_counter_trainer.tscn")
    if not scene: quit(3); return
    var n = scene.instantiate()
    if not n.get_node("Layers/Orb").texture or not n.get_node("Label"): quit(4); return
    var icons = "res://TrainerMod/images/charui/trainer/"
    var source = load(icons + "text_energy.png").get_image()
    var inline_icon = load(icons + "text_energy.res")
    if not inline_icon or inline_icon.get_size() != Vector2(24, 24): quit(13); return
    var pixels = inline_icon.get_image()
    var tint = n.get_node("Layers/Orb").self_modulate
    for y in pixels.get_height():
        for x in pixels.get_width():
            var expected = (source.get_pixel(x, y) * tint).clamp()
            var actual = pixels.get_pixel(x, y)
            if actual.a != expected.a or Vector3(actual.r, actual.g, actual.b).distance_to(Vector3(expected.r, expected.g, expected.b)) > 1.733 / 255.0:
                print("Inline icon mismatch: ", actual, " vs ", expected)
                quit(14); return
    print("Inline energy tint: ", tint)
    n.free()
    var bg = load("res://TrainerMod/scenes/char_select_bg_trainer.tscn")
    if not bg: quit(5); return
    var screen = bg.instantiate()
    var image = screen.get_node("Background").texture
    if not image or image.get_width() <= 0: quit(6); return
    print("Selection background: ",image.get_size())
    screen.free()
    var sizes = {"char_select":Vector2(132,195),"character_icon":Vector2(85,85),"character_icon_outline":Vector2(85,85)}
    for key in sizes:
        var icon = load("res://TrainerMod/images/char_select/trainer/" + key + ".png")
        if not icon or icon.get_size() != sizes[key]: quit(8); return
        print(key," ",icon.get_size())
    var avatar = load("res://TrainerMod/scenes/char_icon_trainer.tscn").instantiate()
    if not avatar.texture or avatar.texture.get_size()!=Vector2(512,512): quit(9); return
    avatar.free()
    var cards = OS.get_cmdline_user_args().slice(1)
    for file in cards:
        var portrait = load("res://TrainerMod/images/card_portraits/trainer/" + file)
        if not portrait or portrait.get_width() <= 0: quit(7); return
    print("Card portraits: ",cards.size())
    print("PASS")
    quit()
