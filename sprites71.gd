extends SceneTree
func _init():
 var heads=Image.load_from_file("res://art/heads.png")
 var shops=Image.load_from_file("res://art/shops.png")
 var cut=[0,380,790,1254]
 var feet=[[217,200,188],[234,230,211],[221,214,211]]
 for im in [heads,shops]:
  for y in im.get_height():
   for x in im.get_width():
    if im.get_pixel(x,y).a<0.09:im.set_pixel(x,y,Color.TRANSPARENT)
 for i in 3:
  var pic=heads.get_region(Rect2i(i*724,0,724,724))
  var icon=Image.create(800,800,false,Image.FORMAT_RGBA8)
  icon.fill(Color.TRANSPARENT)
  icon.blit_rect(pic,Rect2i(0,0,724,724),Vector2i(38,38))
  icon.resize(256,256,Image.INTERPOLATE_LANCZOS)
  icon.save_png("res://art/chibi"+str(i)+".png")
  for j in 3:
   var frame=shops.get_region(Rect2i(418*j,cut[i],418,cut[i+1]-cut[i]))
   var tile=Image.create(512,512,false,Image.FORMAT_RGBA8)
   tile.fill(Color.TRANSPARENT)
   var bounds=frame.get_used_rect()
   tile.blit_rect(frame,bounds,Vector2i(256-feet[i][j]+bounds.position.x,506-bounds.size.y))
   tile.save_png("res://art/stall"+str(i*3+j)+".png")
   print(i,j,bounds)
 quit()
