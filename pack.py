from pathlib import Path
from PIL import Image
import io,struct,hashlib
base=Path(__file__).resolve().parent
files={}
def save(name,b):
 b=b.convert("RGBA")
 buf=io.BytesIO();b.save(buf,format="WEBP",lossless=not name.startswith(('card','anim_')),quality=94,method=3)
 data=buf.getvalue()
 files["Griffith/"+name+".ctex"]=struct.pack("<4s9IHHIII",b"GST2",1,*b.size,0,0xffffffff,0,0,0,2,*b.size,0,5,len(data))+data
def tile(b,r):return b.crop(r)
a=Image.open(base/'art/actors.png');b=Image.open(base/'art/bosses.png');c=Image.open(base/'art/cards.png')
bodies=[tile(a,r) for r in [(0,0,600,580),(627,0,1254,593),(0,580,610,1254),(630,594,1254,1254)]]+[tile(b,(0,0,880,887)),tile(b,(880,0,1774,887))]
for i,body in enumerate(bodies):
 body=body.crop(body.getbbox());save('body'+str(i),body)
for i,r in enumerate([(733,650,1033,950),(124,0,414,290),(1120,0,1410,290)]):
 save('boss'+str(i+3),(a if not i else b).crop(r).resize((144,144)))
for i in range(3):save('icon' if i==0 else 'icon'+str(i),Image.open(base/f'art/chibi{i}.png'))
for i in range(9):save('stall'+str(i),Image.open(base/f'art/stall{i}.png'))
files['Griffith/merchant.tscn']=(base/'merchant.tscn').read_bytes()
cells=[c.crop((418*(i%4)+3,235*(i//4)+3,418*(i%4)+415,235*(i//4)+232)) for i in range(16)]
for name,i,x in [('egg',15,85),('flag',2,35),('moon',7,180)]:
 save(name,cells[i].crop((x,0,x+225,225)).resize((128,128)))
save('hill',cells[7])
save('awakened',Image.open(base/'art/awakened.png'))
last=Image.open(base/'art/final.png')
new=[last.crop((x+4,y+4,x+832,y+466)) for y in (0,470) for x in (0,836)]
portraits=cells[:15]+new[:2]+[cells[15]]+new[2:]
for i in range(92):
 with Image.open(base/f"art/portraits/{i:02d}.png") as img:
  assert img.size==(1000,760)
  save("card"+str(i),img)
for i in range(12):save('ally'+str(i),Image.open(base/f'art/shop/{i}.png'))
save('sky',new[1])
for f in (base/"art/FoleyMix").glob("*.wav"):files["Griffith/"+f.name]=f.read_bytes()
for sheet in sorted((base/'art/motion').glob('*.png')):
 with Image.open(sheet) as im:
  assert im.mode=='RGBA' and im.size==(1254,1254)
  save('anim_'+sheet.stem,im)
for key in ['hand']+['camp'+str(i) for i in range(15)]+['eclipse'+str(i) for i in range(6)]:
 with Image.open(base/'art'/'story'/(key+'.png')) as im:
  save(key,im)
for i in range(3,6):
 for suffix in ['','_outline']:
  files[f'Griffith/boss{i}{suffix}.png.import']=f'[remap]\nimporter="texture"\ntype="CompressedTexture2D"\npath="res://Griffith/boss{i}.ctex"\n'.encode()
files['Griffith/selection.tscn']=b'''[gd_scene load_steps=4 format=3]

[ext_resource type="CompressedTexture2D" path="res://Griffith/sky.ctex" id="1"]
[ext_resource type="CompressedTexture2D" path="res://Griffith/body0.ctex" id="2"]
[ext_resource type="Script" path="res://src/Core/Nodes/Screens/CharacterSelect/NCharacterSelectScreenBg.cs" id="3"]

[node name="WhiteHawk" type="Control"]
offset_right = 1920.0
offset_bottom = 1080.0
mouse_filter = 2
script = ExtResource("3")

[node name="Castle" type="TextureRect" parent="."]
offset_right = 1920.0
offset_bottom = 1080.0
modulate = Color(0.34,0.42,0.57,1)
mouse_filter = 2
texture = ExtResource("1")
expand_mode = 1
stretch_mode = 6

[node name="Falcon" type="TextureRect" parent="."]
offset_left = 690.0
offset_top = 16.0
offset_right = 1710.0
offset_bottom = 1300.0
mouse_filter = 2
texture = ExtResource("2")
expand_mode = 1
stretch_mode = 5
'''

files['Griffith/head.tscn']=(base/'head.tscn').read_bytes()
dst=base/'Griffith/Griffith.pck'
def pad(f):f.write(bytes(-f.tell()%16))
with dst.open('wb') as f:
 f.write(struct.pack('<4s5IQQ',b'GDPC',3,4,5,1,2,112,0));f.write(bytes(72));idx=[]
 for name,data in files.items():
  idx.append((name.encode(),f.tell()-112,len(data),hashlib.md5(data).digest()))
  f.write(data);pad(f)
 off=f.tell();f.write(struct.pack('<I',len(idx)))
 for n,o,l,h in idx:
  n+=bytes(-len(n)%4)
  f.write(struct.pack('<I',len(n))+n+struct.pack('<QQ16sI',o,l,h,0))
 f.seek(32);f.write(struct.pack('<Q',off))
with dst.open("rb") as f:
 f.seek(32);f.seek(struct.unpack("<Q",f.read(8))[0]);count=struct.unpack("<I",f.read(4))[0]
 for i in range(count):
  name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
  o,l,h,_=struct.unpack('<QQ16sI',f.read(36));pos=f.tell();f.seek(o+112);data=f.read(l);assert hashlib.md5(data).digest()==h and data==files[name]
  if name.endswith('.ctex'):Image.open(io.BytesIO(data[56:])).load()
  f.seek(pos)
print('Verified',count,'resources')









