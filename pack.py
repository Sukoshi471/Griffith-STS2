from pathlib import Path
from PIL import Image, ImageOps
import io,struct,hashlib
base=Path(__file__).resolve().parent
files={}
def save(name,b):
 b=b.convert("RGBA")
 buf=io.BytesIO();b.save(buf,format="WEBP",lossless=not name.startswith(('card','anim_')),quality=94,method=3)
 data=buf.getvalue()
 files["Griffith/"+name+".ctex"]=struct.pack("<4s9IHHIII",b"GST2",1,*b.size,0,0xffffffff,0,0,0,2,*b.size,0,5,len(data))+data
# Match the released PCK on both LF and CRLF checkouts. Never normalise audio.
def text_asset(path):return path.read_bytes().replace(b'\r\n',b'\n')
def tile(b,r):return b.crop(r)
a=Image.open(base/'art/actors.png');c=Image.open(base/'art/cards.png')
bodies=[tile(a,r) for r in [(0,0,600,580),(627,0,1254,593),(0,580,610,1254),(630,594,1254,1254)]]+[Image.open(base/'art/knight.png'),Image.open(base/'art/council/body5.png')]
for i,body in enumerate(bodies):
 if i==0:continue # embedded talon.png
 body=body.crop(body.getbbox());save('body'+str(i),body)
for i in range(4):
 pic=Image.open(base/f'art/council/{i}.png')
 save('herald'+str(i),pic)
 if i<2:save(['keep','vermin'][i],ImageOps.fit(pic,(1000,750),centering=(0.1 if i==0 else 0.75,0.5)))
for i in range(3,6):
 for suffix in ('','_outline'):
  name=f'boss{i}{suffix}'
  with Image.open(base/f'art/map/{name}.png') as icon:
   assert icon.size==(350,298) and icon.mode=='RGBA'
   save(name,icon)
with Image.open(base/'art/sonia.png') as portrait:save('sonia',portrait.resize((256,256),Image.Resampling.LANCZOS))
# Native power row and large hover icon. Pack only the reviewed permanent powers.
for key in (*range(50,57),*range(76,82),86):
 with Image.open(base/f'art/powers/{key}.png') as icon:
  if icon.mode!='RGBA' or icon.size!=(128,128):raise ValueError(f'Unexpected ability icon {key}')
  save(f'power_{key}',icon)
with Image.open(base/'art/powers/oath.png') as crest:
 if crest.size!=(128,128) or crest.mode!='RGBA':raise ValueError('Invalid Side by Side relic icon')
 save('side_by_side',crest)
for i in range(3):save('icon' if i==0 else 'icon'+str(i),Image.open(base/f'art/chibi{i}.png'))
for i in range(3,9):save('stall'+str(i),Image.open(base/f'art/stall{i}.png'))
files['Griffith/merchant.tscn']=text_asset(base/'merchant.tscn')
cells=[c.crop((418*(i%4)+3,235*(i//4)+3,418*(i%4)+415,235*(i//4)+232)) for i in range(16)]
for name,i,x in [('flag',2,35),('moon',7,180)]:
 save(name,cells[i].crop((x,0,x+225,225)).resize((128,128)))
# The moon relic still uses cell 7. SnowHill has its own full illustration.
with Image.open(base/'art/story/snow_duel.png') as duel:
 if duel.size!=(1536,1024): raise ValueError('Unexpected snow duel size')
 save('snow_duel',duel)
for relic in ('egg','awakened'):
 with Image.open(base/'art'/(relic+'.png')) as icon:
  assert icon.mode=='RGBA' and icon.width==icon.height
  save(relic,icon.resize((256,256),Image.Resampling.LANCZOS))
for i in range(92):
 with Image.open(base/f"art/portraits/{i:02d}.png") as img:
  assert img.width>=1000 and img.height>=760 and 1.25<img.width/img.height<1.55, (i,img.size)
  save("card"+str(i),ImageOps.fit(img,(1000,760),method=Image.Resampling.LANCZOS))
for i in range(12):save('ally'+str(i),Image.open(base/f'art/shop/{i}.png'))
# Street spectators: the top edge is authored in the plate's pixel coordinates.
# Store only a 1D height field. The moving layer samples the same city atlas.
def street_profile():
 points=list(map(float,(base/'art/selection/procession-contour.txt').read_text().split()))
 poly=list(zip(points[::2],points[1::2]))
 assert len(poly)*2==len(points) and poly[0][0]==0 and poly[-1][0]==1774
 assert all(480<=y<=640 for x,y in poly)
 # Three crossings allow sky below a raised arm. Bake one stop per texel:
 # interpolating across a change in crossing count would leave thin streaks.
 cols=[i*.5 for i in range(3549)]
 heights=[]
 for x in cols:
  u=min(x,1773.999)
  hits=sorted(y+(b-y)*(u-a)/(z-a) for (a,y),(z,b) in zip(poly,poly[1:]) if min(a,z)<=u<max(a,z))
  assert len(hits)%2==1, (x,hits)
  while len(hits)>3:
   j=min(range(len(hits)-1),key=lambda k:hits[k+1]-hits[k])
   del hits[j:j+2]
  if len(hits)==1:hits+=[640,640]
  heights.append(','.join(f'{(v-480)/160:.6f}' for v in hits)+',1')
 stops=','.join(f'{x/1774:.8f}' for x in cols)
 heights=','.join(heights)
 return f'''[gd_resource type="GradientTexture1D" load_steps=2 format=3]
[sub_resource type="Gradient" id="Profile"]
offsets = PackedFloat32Array({stops})
colors = PackedColorArray({heights})
[resource]
gradient = SubResource("Profile")
width = 3549
'''.encode()
files['Griffith/crowd.tres']=street_profile()
save('sky',Image.open(base/'art/selection/procession.png'))
save('hawk_helm',Image.open(base/'art/selection/parade-helm.png'))
save('return_rider',Image.open(base/'art/selection/caparison.png'))
save('select_face',Image.open(base/'art/selection/portrait.png'))
save('duel',Image.open(base/'art/selection/duel.png'))
files['Griffith/duel.gdshader']=text_asset(base/'duel.gdshader')
files['Griffith/dream.gdshader']=text_asset(base/'dream.gdshader')
# The packaged playlist is an allowlist. Never scan user Music directories.
music=base/'music'
for key in ['playlist.txt','CREDITS.txt','deck.tscn','vinyl.gdshader','sleeve.gdshader']:
 files['Griffith/music/'+key]=text_asset(music/key)
for row in (music/'playlist.txt').read_text('utf-8-sig').splitlines():
 if not row.strip():continue
 name,title,artist,tint,scenes,slug=row.split('|')
 assert Path(name).name==name and name.endswith('.mp3') and len(tint)==6 and int(tint,16)
 files['Griffith/music/'+name]=(music/name).read_bytes()
for f in (base/"art/FoleyMix").glob("*.wav"):files["Griffith/"+f.name]=f.read_bytes()
# Only live sheets ship. Slot 0 is embedded, slot 13 is retired. Never glob old artwork.
sheets = ('forms','guts','bandA','bandB','bandC','bandD','boss','hand','abyss','breath',
          'fall','armor','beasts','shroud','thorn','omen','pippin','rebuke','leap','palm_follow')
sizes = {name:(1536,1024) for name in ('pippin','leap','rebuke','palm_follow')}
sizes.update(boss=(1254,804), abyss=(1254,826))
for name in sorted(sheets):
 with Image.open(base/'art/motion'/(name+'.png')) as im:
  if im.mode!='RGBA' or im.size!=sizes.get(name,(1254,1254)):
   raise ValueError(f'Unexpected motion sheet {name}: {im.size}, {im.mode}')
  save('anim_'+name,im)
for key in ['hand']+['camp'+str(i) for i in range(15)]+['eclipse'+str(i) for i in range(6)]:
 with Image.open(base/'art'/'story'/(key+'.png')) as im:
  save(key,im)
with Image.open(base/'art/story/oath_memory.png') as im:
 assert im.size==(1774,887)
 save('oath_memory',im)
for plate in ('oath_grip','oath_return'):
 with Image.open(base/'art/story'/(plate+'.png')) as im:
  assert im.size==(1774,887)
  save(plate,im)
for i in range(3,6):
 for suffix in ['','_outline']:
  files[f'Griffith/boss{i}{suffix}.png.import']=f'[remap]\nimporter="texture"\ntype="CompressedTexture2D"\npath="res://Griffith/boss{i}{suffix}.ctex"\n'.encode()
files['Griffith/selection.tscn']=text_asset(base/'selection.tscn')
files['Griffith/head.tscn']=text_asset(base/'head.tscn')
for key in ('gate','tomorrow','rider','slap','vows'):
 with Image.open(base/'art'/'oath'/(key+'.png')) as im:
  save(key,im)
# Only new textures for the two native Ancient rewards.
for key in ('city','pledge'):
 with Image.open(base/f'art/ancient/{key}.png') as portrait:
  save('card_ancient_'+key,ImageOps.fit(portrait,(1000,760),method=Image.Resampling.LANCZOS))
  if key=='pledge':
   save('power_pledge',ImageOps.fit(portrait,(128,128),method=Image.Resampling.LANCZOS))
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
