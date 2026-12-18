extends SceneTree
const BASE="res://Griffith/music/"
func _init():
 test.call_deferred()
func test():
 if not ProjectSettings.load_resource_pack(ProjectSettings.globalize_path("res://Griffith/Griffith.pck")):
  quit(1)
  return
 var deck=load(BASE+"deck.tscn").instantiate()
 root.add_child(deck)
 deck.position=Vector2(386,20)
 var box=deck.get_node("Box")
 var voice=AudioStreamPlayer.new()
 root.add_child(voice)
 var mixer=AudioEffectCapture.new()
 AudioServer.add_bus_effect(0,mixer)
 var series=FileAccess.get_file_as_string(BASE+"playlist.txt").strip_edges().split("\n")
 var source=FileAccess.get_file_as_string(BASE+"CREDITS.txt")
 var sys=SystemFont.new()
 sys.font_names=PackedStringArray(["Microsoft YaHei UI","Microsoft YaHei","SimHei"])
 for label in box.get_children():
  if label is Label or label is Button:
   label.add_theme_font_override("font",sys)
 for s in series:
  var title=s.split("|")[1]
  box.get_node("Playlist").add_item("%02d    "%(box.get_node("Playlist").item_count+1)+title)
 box.get_node("Mode").add_item("跟随场景")
 box.get_node("Play").text="暂停"
 box.get_node("Lrc").toggle_mode=true
 box.get_node("Lrc").button_pressed=true
 var num=0
 for s in series:
  num+=1
  var details=s.split("|")
  if not source.contains(details[1]):
   quit(2)
   return
  var color=Color.from_string(details[3],Color.WHITE)
  box.material.set_shader_parameter("tint",color)
  box.get_node("Record").material.set_shader_parameter("tint",color)
  box.get_node("Header").add_theme_color_override("font_color",color)
  box.get_node("Artist").add_theme_color_override("font_color",color)
  box.get_node("Song").text=details[1]
  box.get_node("Number").text="NO.   %02d    /    %02d"%[num,series.size()]
  box.get_node("Playlist").select(num-1)
  var track=AudioStreamMP3.load_from_buffer(FileAccess.get_file_as_bytes(BASE+details[0]))
  if not track or track.get_length()<30:
   quit(3)
   return
  voice.stream=track
  mixer.clear_buffer()
  voice.play(47.)
  await create_timer(0.25).timeout
  var samples=mixer.get_buffer(mixer.get_frames_available())
  var peak=0.
  for frame in samples:peak=max(peak,frame.length())
  var length=int(track.get_length())
  if not voice.playing or peak<0.00001:
   push_error("Silent track: "+s)
   quit(4)
   return
  print(details[1]," duration ",length," peak ",peak)
  box.get_node("Time").text="0:47   /   %d:%02d"%[length/60,length%60]
  box.get_node("Seek").value=4700./length
  await process_frame
  await RenderingServer.frame_post_draw
  if root.get_texture().get_image().save_png("res://Studio/MusicBox%d.png"%num)!=OK:
   quit(5)
   return
  box.hide()
  voice.stream_paused=true
  await create_timer(.12).timeout
  voice.stream_paused=false
  voice.seek(90.)
  await create_timer(.16).timeout
  if voice.get_playback_position()<89.:
   quit(6)
   return
  voice.stop()
  voice.stream=null
  track=null
  box.show()
 # Let the dummy mixer retire the last playback before tearing down the engine.
 await create_timer(.55).timeout
 AudioServer.remove_bus_effect(0,0)
 deck.queue_free()
 voice.queue_free()
 await process_frame
 await process_frame
 print("PASS music deck and packed audio")
 quit()
