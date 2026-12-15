extends SceneTree
func _init():
 if not ProjectSettings.load_resource_pack(ProjectSettings.globalize_path('res://Griffith/Griffith.pck')):
  quit(1)
  return
 var all = DirAccess.get_files_at('res://Griffith')
 for i in [3,4,5]:
  for suffix in ["","_outline"]:
   if not load("res://Griffith/boss"+str(i)+suffix+".png"):
    quit(4)
    return
 var count = 0
 for file in all:
  if file.ends_with('.ctex'):
   var tex = load('res://Griffith/'+file)
   if not tex or tex.get_width()<1 or tex.get_image().is_empty():
    printerr('FAILED: ',file)
    quit(2)
    return
   count+=1
 print("Godot decoded ",count," textures")
 quit(0 if count==35 else 3)


