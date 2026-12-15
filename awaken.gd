extends SceneTree
func _init():
 var img=Image.load_from_file("res://art/awakening.png")
 img.resize(256,256,Image.INTERPOLATE_LANCZOS)
 quit(img.save_png("res://art/awakened.png"))
