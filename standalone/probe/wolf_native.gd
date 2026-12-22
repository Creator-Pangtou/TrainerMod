extends SceneTree

func _init():
    run.call_deferred()

func run():
    if not ProjectSettings.load_resource_pack(OS.get_cmdline_user_args()[0]): quit(1); return
    var atlas = ClassDB.instantiate("SpineAtlasResource")
    var skel = ClassDB.instantiate("SpineSkeletonFileResource")
    var data = ClassDB.instantiate("SpineSkeletonDataResource")
    var path = "res://TrainerMod/wolf/wolf"
    if atlas.load_from_atlas_file(path+".atlas")!=OK or skel.load_from_file(path+".spine-json")!=OK: quit(2);return
    data.set_atlas_res(atlas)
    data.set_skeleton_file_res(skel)
    if not data.is_skeleton_data_loaded() or atlas.get_textures().size()!=3: quit(3);return
    for texture in atlas.get_textures():
        if not texture or texture.get_width()<=0: quit(4);return
    var sprite = ClassDB.instantiate("SpineSprite")
    sprite.set_skeleton_data_res(data)
    sprite.scale = Vector2.ONE * 0.175
    root.add_child(sprite)
    var state=sprite.get_animation_state()
    for a in ["idle_loop","attack","cast","hurt","death"]:
        var anim=data.find_animation(a)
        if not anim or not state.set_animation(a,a=="idle_loop",0):quit(5);return
        if a!="idle_loop" and a!="death": state.add_animation("idle_loop",0.0,true,0)
        var duration=anim.get_duration()
        for j in range(ceil(duration*60)+8): sprite.update_skeleton(1.0/60)
        print("track time ", state.get_current(0).get_track_time())
        var current=state.get_current(0).get_animation().get_name()
        print(a," ",duration," -> ",current)
        if current!=("death" if a=="death" else "idle_loop"):quit(6);return
    sprite.free()
    print("PASS native spine ",data.get_version())
    quit()
