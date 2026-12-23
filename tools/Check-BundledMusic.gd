extends SceneTree

func _initialize():
    verify.call_deferred()

func verify():
    var args = OS.get_cmdline_user_args()
    if args.size() != 1 or not ProjectSettings.load_resource_pack(args[0]):
        quit(1)
        return
    var base = "res://Griffith/music/"
    var deck = load(base + "deck.tscn").instantiate()
    root.add_child(deck)
    var tracks = []
    for row in FileAccess.get_file_as_string(base + "playlist.txt").strip_edges().split("\n"):
        tracks.append(base + row.split("|")[0])
    if tracks.size() != 10 or not deck.has_node("Box/Playlist"):
        quit(2)
        return
    var player = AudioStreamPlayer.new()
    root.add_child(player)
    var capture = AudioEffectCapture.new()
    AudioServer.add_bus_effect(0,capture)
    for path in tracks:
        var source = path
        var raw = FileAccess.get_file_as_bytes(source)
        var clip = AudioStreamMP3.load_from_buffer(raw) if path.ends_with(".mp3") else AudioStreamWAV.load_from_buffer(raw)
        if not clip or clip.get_length() < 95:
            push_error("Decode failed " + path)
            quit(3)
            return
        player.stream = clip
        deck.get_node("Box/Playlist").add_item(path.get_file())
        capture.clear_buffer()
        player.play(47.0)
        await create_timer(0.28).timeout
        var peak = 0.0
        for value in capture.get_buffer(capture.get_frames_available()):
            peak = max(peak, value.length())
        if not player.playing or peak < 0.00001:
            push_error("Silent " + path)
            quit(4)
            return
        player.stream_paused = true
        # Let the dummy driver finish its last queued mix block before comparing positions.
        await create_timer(0.22).timeout
        var pos = player.get_playback_position()
        await create_timer(0.2).timeout
        if not player.stream_paused or not is_equal_approx(pos,player.get_playback_position()):
            push_error("Pause " + path + " " + str(pos) + " -> " + str(player.get_playback_position()))
            quit(5)
            return
        player.stream_paused = false
        player.seek(90.0)
        await create_timer(0.16).timeout
        if player.get_playback_position() < 89.0:
            quit(6)
            return
        print(path.get_file(), "  seconds=", int(clip.get_length()), "  signal=", snapped(peak,0.0001))
        player.stop()
        player.stream = null
        await create_timer(0.08).timeout
    await create_timer(0.55).timeout
    AudioServer.remove_bus_effect(0,0)
    deck.queue_free()
    player.queue_free()
    await process_frame
    await process_frame
    print("PASS 10 packaged, no external library, dummy mixer, pause and seek")
    quit(0)
