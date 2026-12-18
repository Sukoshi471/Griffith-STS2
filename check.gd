extends SceneTree
const FPS = 48
const STRIDE_FRAMES = 72
# The rider and city repeat in 30 s. Wind, the portrait and petals repeat in 12 s.
const LOOP_SECONDS = 60
const LOOP_FRAMES = LOOP_SECONDS * FPS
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
 # The merchant receives its texture at runtime in C#.
 if not stall.get_node_or_null("HawkStall") is Sprite2D:
  quit(8)
  return
 for i in range(3,9):
  if not load("res://Griffith/stall"+str(i)+".ctex"):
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
  if castle.size!=size or castle.stretch_mode!=TextureRect.STRETCH_SCALE:
   push_error(str(castle.size,size))
   quit(11)
   return
 var icon=load("res://Griffith/select_face.ctex")
 if not icon or icon.get_size()!=Vector2(1024,1536) or not castle.material is ShaderMaterial or not castle.material.shader:
  quit(12)
  return
 var rider=castle.material.get_shader_parameter("rider")
 var contour=castle.material.get_shader_parameter("crowd_contour")
 if not contour or contour.get_width()!=3549 or not castle.material.get_shader_parameter("helm") or castle.texture.get_size()!=Vector2(1774,887) or not rider or rider.get_size()!=Vector2(1254,1254):
  quit(13)
  return
 if "gallery" in OS.get_cmdline_user_args() and DisplayServer.get_name()!="headless":
  host.size=Vector2(root.size)
  var duel=Sprite2D.new()
  duel.texture=load("res://Griffith/duel.ctex")
  duel.material=ShaderMaterial.new()
  duel.material.shader=load("res://Griffith/duel.gdshader")
  if not duel.texture or not duel.material.shader or duel.texture.get_size()!=Vector2(1024,1536):
   quit(18)
   return
  if "overscan" in OS.get_cmdline_user_args():
   castle.material.set_shader_parameter("preview_time",1.75)
   await process_frame
   await RenderingServer.frame_post_draw
   var original=root.get_texture().get_image()
   host.scale=Vector2(1.57,1.24)
   host.position=-Vector2(root.size)*(host.scale-Vector2.ONE)*0.5
   await process_frame
   await RenderingServer.frame_post_draw
   var distorted=root.get_texture().get_image()
   if original.get_data()!=distorted.get_data():
    push_error("Parent scaling still affects the selection artwork")
    quit(17)
    return
   print("PASS nonuniform overscan ",host.scale)
   host.scale=Vector2.ONE
   host.position=Vector2.ZERO
  if "duel" in OS.get_cmdline_user_args():
   var plate=Panel.new()
   var ink=StyleBoxFlat.new()
   ink.bg_color=Color(0.03,0.04,0.08,0.74)
   ink.set_corner_radius_all(int(root.size.y*.022))
   plate.add_theme_stylebox_override("panel",ink)
   plate.position=Vector2(root.size)*Vector2(.486,.307)
   plate.size=Vector2(root.size)*Vector2(.14,.354)
   host.add_child(plate)
   host.add_child(duel)
   duel.scale=Vector2.ONE*root.size.y*.302/1536.
   duel.position=Vector2(root.size)*Vector2(.556,.484)
  else:duel.free()
  DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path("res://dist/parade"))
  var frames = [0, 10, 18, 24, 32, 40, 48, 55, 71, 96, 192, 288, 480, 576, 719, 720, 1439, 1440, LOOP_FRAMES-1] if "sample" in OS.get_cmdline_user_args() else range(LOOP_FRAMES)
  if "detail" in OS.get_cmdline_user_args():
   castle.material.set_shader_parameter("preview_zoom",8.0)
   for i in [0,14,41]:
    castle.material.set_shader_parameter("preview_time",float(i)/FPS)
    await process_frame
    await RenderingServer.frame_post_draw
    root.get_texture().get_image().save_png("res://dist/parade/detail%03d.png"%i)
   castle.material.set_shader_parameter("preview_zoom",2.6)
   for i in [0,10,21,30,39,50]:
    castle.material.set_shader_parameter("preview_time",float(i)/FPS)
    await process_frame
    await RenderingServer.frame_post_draw
    root.get_texture().get_image().save_jpg("res://dist/parade/legs%03d.jpg"%i,0.97)
   castle.material.set_shader_parameter("preview_zoom",1.0)
   if not "sample" in OS.get_cmdline_user_args(): frames=[]
  if "stride" in OS.get_cmdline_user_args(): frames=range(STRIDE_FRAMES)
  var prefix="res://dist/parade/"
  # Keep both forehooves and the muzzle in frame for ten successive steps.
  if "walk" in OS.get_cmdline_user_args():
   prefix+="walk"
   castle.material.set_shader_parameter("preview_zoom",1.5)
   frames=range(5*STRIDE_FRAMES)
  if "drape" in OS.get_cmdline_user_args():
   prefix+="drape"
   castle.material.set_shader_parameter("preview_zoom",2.45)
   frames=range(240)
  if "visor" in OS.get_cmdline_user_args():
   prefix+="visor"
   castle.material.set_shader_parameter("preview_zoom",6.0)
   frames=range(144)
  var opening: Image
  for i in frames:
   castle.material.set_shader_parameter("preview_time",float(i)/FPS)
   if is_instance_valid(duel):duel.material.set_shader_parameter("preview_time",float(i)/FPS)
   await process_frame
   await RenderingServer.frame_post_draw
   var shot=root.get_texture().get_image()
   if i==0: opening=shot
   if shot.save_jpg(prefix+"%03d.jpg"%i, 0.97)!=OK:
    quit(14)
    return
  if frames.size()==LOOP_FRAMES or ("sample" in OS.get_cmdline_user_args() and not frames.is_empty()):
   castle.material.set_shader_parameter("preview_time",float(LOOP_SECONDS))
   if is_instance_valid(duel):duel.material.set_shader_parameter("preview_time",0.0)
   await process_frame
   await RenderingServer.frame_post_draw
   var ending=root.get_texture().get_image()
   if opening.get_data()!=ending.get_data():
    push_error("Selection loop failed at %d seconds"%LOOP_SECONDS)
    quit(15)
    return
   print("Loop verified at ",opening.get_size())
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
 quit(0 if count==189 and sounds==85 else 3)














