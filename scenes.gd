extends SceneTree
func src(k):
 return Image.load_from_file("res://art/"+k+".png")
func asset(im,k):
 if im.save_png("res://art/story/"+k+".png")!=OK:
  push_error(k)
func _init():
 DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path("res://art/story"))
 var hand=src("handart")
 hand.resize(256,256,Image.INTERPOLATE_LANCZOS)
 asset(hand,"hand")
 var gold=src("campgold")
 var dark=src("campdark")
 for i in range(8):
  var x=[0,406,842,0,400,846,0,400][i]
  var right=[404,842,1254,400,846,1254,400,836][i]
  asset(gold.get_region(Rect2i(x,418*(i/3),right-x,417)),"camp"+str(12 if i==0 else i-1))
 for i in range(6):
  var part=dark.get_region(Rect2i(512*(i%3),512*(i/3),512,512))
  asset(part,"camp"+str(13 if i==0 else i+6))
 asset(gold.get_region(Rect2i(837,836,417,418)),"camp14")
 var first=src("eclmask")
 var last=src("endfinal")
 for i in range(6):
  if i==2 or i==5:
   asset(src("council" if i==2 else "defiance"),"eclipse"+str(i))
   continue
  if i==1:
   asset(src("eyesScene"),"eclipse1")
   continue
  var page=first if i<3 else last
  asset(page.get_region(Rect2i(0,512*(i%3)+2,1024,508)),"eclipse"+str(i))
 quit()

