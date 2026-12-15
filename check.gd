extends SceneTree
func _init():
 run.call_deferred()
func run():
 if not ProjectSettings.load_resource_pack(ProjectSettings.globalize_path('res://Griffith/Griffith.pck')):
  quit(1)
  return
 var all = DirAccess.get_files_at('res://Griffith')
 for i in [3,4,5]:
  for suffix in ["","_outline"]:
   if not load("res://Griffith/boss"+str(i)+suffix+".png"):
    quit(4)
    return
 print("path probe ",ResourceLoader.exists("res://Griffith/icon.ctex")," ",ResourceLoader.exists("res://Griffith/icon.ctex","CompressedTexture2D"))
 var face=load("res://Griffith/head.tscn").instantiate()
 if not face.texture or face.texture.get_size()!=Vector2(256,256):
  quit(7)
  return
 face.free()
 var shop=FileAccess.get_file_as_string("res://Griffith/merchant.tscn")
 var scene=FileAccess.open("res://check-stall.tscn",FileAccess.WRITE)
 for line in shop.split("\n"):
  if line.contains("type=\"Script\"") or line.begins_with("script ="):continue
  scene.store_line(line)
 scene.close()
 var stall=load("res://check-stall.tscn").instantiate()
 if not stall.get_node("HawkStall").texture or stall.get_node("HawkStall").texture.get_size()!=Vector2(512,512):
  quit(8)
  return
 stall.free()
 var select_scene=FileAccess.open("res://check-select.tscn",FileAccess.WRITE)
 for line in FileAccess.get_file_as_string("res://Griffith/selection.tscn").split("\n"):
  if line.contains("type=\"Script\"") or line.begins_with("script ="):continue
  select_scene.store_line(line)
 select_scene.close()
 var selection=load("res://check-select.tscn").instantiate()
 if not selection.get_node("Castle").texture or selection.has_node("Falcon"):
  quit(9)
  return
 var host=Control.new()
 root.add_child(host)
 host.add_child(selection)
 var castle=selection.get_node("Castle")
 for size in [Vector2(1920,1080),Vector2(1920,1200),Vector2(3440,1440),Vector2(1440,1080)]:
  host.size=size
  await process_frame
  if castle.size!=size or castle.stretch_mode!=TextureRect.STRETCH_KEEP_ASPECT_COVERED:
   push_error(str(castle.size,size))
   quit(11)
   return
 host.free()
 print("PASS portrait, merchant and selection textures")
 var sounds=0
 var count = 0
 for file in all:
  if file.ends_with('.wav'):
   var snd=AudioStreamWAV.load_from_buffer(FileAccess.get_file_as_bytes('res://Griffith/'+file))
   if snd and snd.get_length()>0.12:sounds+=1
  if file.ends_with('.ctex'):
   var tex = load('res://Griffith/'+file)
   if not tex or tex.get_width()<1 or tex.get_image().is_empty():
    printerr('FAILED: ',file)
    quit(2)
    return
   if file.begins_with("card") and tex.get_size()!=Vector2(1000,760):
    quit(5)
    return
   count+=1
 print("Godot decoded ",count," textures and ",sounds," sounds")
 quit(0 if count==169 and sounds==84 else 3)














