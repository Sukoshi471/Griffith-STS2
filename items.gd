extends SceneTree
# Atlas region import. Each card draws an opaque 25:19 window in the source.
var xfocus = {0:0.69,1:0.44,2:0.57,4:0.53,6:0.39,10:0.55,11:0.75,12:0.21,13:0.44,14:0.62,16:0.53,17:0.54,20:0.83,37:0.5,42:0.42,43:0.27,44:0.52,46:0.56,52:0.21,51:0.37,76:0.17,75:0.45,61:0.68,73:0.25,86:0.16,88:0.26,89:0.79,82:0.39,48:0.50,90:0.4,68:0.54,32:0.25,33:0.24,35:0.35,53:0.49,27:0.48}
var swap={4:102,1:103,17:96,27:97,80:98,87:99,72:100,30:101,48:104,37:105,84:106,90:107}
func _init():
 import_items()
 quit(0)
func unused():
 var sheet=Image.create(6*160,16*122,false,Image.FORMAT_RGB8)
 var atlases=[]
 for i in 9:
  var atlas=Image.load_from_file("res://art/atlases/%d.png"%i)
  if atlas==null:
   quit(2)
   return
  print(i," ",atlas.get_size())
  atlases.append(atlas)
 for k in 92:
  var a=swap.get(k,k)
  var img=atlases[a/12]
  var w=img.get_width()/3.0
  var h=img.get_height()/4.0
  var height=int(h)-10
  var width=roundi(height*25./19.)
  var px=roundi((a%3)*w+(w-width)*xfocus.get(k,0.5))
  var py=roundi((int(a%12)/3)*h+5)
  var tile=img.get_region(Rect2i(px,py,width,height))
  tile.convert(Image.FORMAT_RGB8)
  tile.resize(1000,760,Image.INTERPOLATE_LANCZOS)
  if tile.save_png("res://art/portraits/%02d.png"%k)!=OK:
   quit(3)
   return
  tile.resize(160,122,Image.INTERPOLATE_LANCZOS)
  sheet.blit_rect(tile,Rect2i(0,0,160,122),Vector2i(k%6*160,k/6*122))
 import_items()
 sheet.save_png("res://proof.png")
 quit(0)


func import_items():
 var image=Image.load_from_file("res://art/equipment.png")
 var idx=0
 for k in [52,76]:
  var pic=image.get_region(Rect2i(8,7+idx*773,1000,760))
  pic.save_png("res://art/portraits/%02d.png"%k)
  idx+=1
 var names=["格斯","卡思嘉","捷度","比宾","柯尔卡斯","里基特","加斯顿","佐德","古伦贝尔德","洛克斯","欧文","罗刹"]
 for i in names.size():
  var it=Image.load_from_file("res://art/companions/%s.png"%names[i])
  it.resize(roundi(240.0*it.get_width()/it.get_height()),240,Image.INTERPOLATE_LANCZOS)
  it.save_png("res://art/shop/%d.png"%i)

