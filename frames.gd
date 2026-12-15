extends SceneTree
const names=["hawk","forms","guts","bandA","bandB","bandC","bandD","boss","hand","abyss","breath","fall","armor","ride","beasts","shroud","thorn","omen"]
func split(im,vertical,lo,hi,edge):
 var best=99999
 var cut=edge
 for i in range(edge-100,edge+100):
  var score=abs(i-edge)*0.1
  for j in range(lo,hi):
   var a=im.get_pixel(j,i).a if vertical else im.get_pixel(i,j).a
   if a>0.4: score+=5
  if score<best:
   cut=i
   best=score
 return cut
func _init():
 var rects=[]
 var out=FileAccess.open("res://Frames.cs",FileAccess.WRITE)
 out.store_string("namespace WhiteHawk;\npublic static class Frames {\n public static readonly string[] Sheets="+JSON.stringify(names)+";\n public static readonly Rect2[] Regions=[\n")
 for key in names:
  if not FileAccess.file_exists("res://art/motion/"+key+".png"):continue
  var im=Image.load_from_file("res://art/motion/"+key+".png")
  var w=im.get_width()
  var h=im.get_height()
  var ys=[0,split(im,true,0,w,h/3),split(im,true,0,w,h*2/3),h]
  var proof=Image.create(450,450,false,Image.FORMAT_RGBA8)
  proof.fill(Color("1b2030"))
  for r in 3:
   var a=ys[r]
   var b=ys[r+1]
   var xs=[0,split(im,false,a,b,w/3),split(im,false,a,b,w*2/3),w]
   if key=="boss" and r==2: xs[2]=762
   for c in 3:
    var part=im.get_region(Rect2i(xs[c],a,xs[c+1]-xs[c],b-a))
    var mask=BitMap.new()
    mask.create_from_image_alpha(part,0.55)
    var box=mask.convert_to_image().get_size()
    var l=box.x
    var t=box.y
    var right=0
    var bottom=0
    for j in box.y:
     for i in box.x:
      if mask.get_bit(i,j):
       l=mini(l,i)
       t=mini(t,j)
       right=maxi(right,i)
       bottom=maxi(bottom,j)
    var rr=Rect2i(l,t,right-l+1,bottom-t+1).grow(2).intersection(Rect2i(Vector2i.ZERO,box))
    var tile=part.get_region(rr)
    rr.position+=Vector2i(xs[c],a)
    var row=[rr.position.x,rr.position.y,rr.size.x,rr.size.y]
    out.store_string("  new(%d,%d,%d,%d),\n"%row)
    rects.append(row)
    var scale=138.0/maxi(tile.get_width(),tile.get_height())
    tile.resize(roundi(tile.get_width()*scale),roundi(tile.get_height()*scale),Image.INTERPOLATE_LANCZOS)
    proof.blend_rect(tile,Rect2i(Vector2i.ZERO,tile.get_size()),Vector2i(c*150+(150-tile.get_width())/2,r*150+145-tile.get_height()))
  if key in ["thorn","omen"]: proof.save_png("res://../tmp/proof-"+key+".png")
 out.store_string(" ];\n}\n")
 out.close()
 print("Frames ",rects.size())
 quit()


