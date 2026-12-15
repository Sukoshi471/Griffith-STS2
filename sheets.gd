extends SceneTree
func _init():
 for tag in ["heads","shops"]:
  if not FileAccess.file_exists("res://art/"+tag+".png"): continue
  var im=Image.load_from_file("res://art/"+tag+".png")
  print(tag," ",im.get_size())
  var p=im.duplicate()
  p.resize(660,roundi(660.0*im.get_height()/im.get_width()),Image.INTERPOLATE_LANCZOS)
  p.save_png("res://"+tag+"-check.png")
 quit()
