extends SceneTree
func _init():
 ProjectSettings.load_resource_pack(ProjectSettings.globalize_path("res://Griffith/Griffith.pck"))
 for i in range(6):
  var tex=load("res://Griffith/body"+str(i)+".ctex")
  var im=tex.get_image()
  im.resize(roundi(356.0*im.get_width()/im.get_height()),356,Image.INTERPOLATE_LANCZOS)
  im.save_png("res://art/model/"+str(i)+".png")
 quit()
