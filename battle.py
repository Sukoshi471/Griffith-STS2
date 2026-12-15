from pathlib import Path
import base64,json,struct
base=Path(__file__).resolve().parent
files={}
with (base/'Griffith/Griffith.pck').open('rb') as f:
 f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0])
 for _ in range(struct.unpack('<I',f.read(4))[0]):
  name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
  off,size,h,_=struct.unpack('<QQ16sI',f.read(36))
  key=Path(name).stem
  if key.startswith('Boss4_'):
   pos=f.tell();f.seek(112+off)
   files[key]='data:audio/wav;base64,'+base64.b64encode(f.read(size)).decode()
   f.seek(pos)
  if key.startswith('anim_'):
   pos=f.tell();f.seek(112+off+56);img=f.read(size-56);f.seek(pos)
   files[key]='data:image/webp;base64,'+base64.b64encode(img).decode()
assert len(files)==30
from PIL import Image
import io
data=(base/'motion.json').read_text(encoding='utf-8-sig')
d=json.loads(data)
assert len(d['areas'])==162
for i,name in enumerate(d['sheets']):
 im=Image.open(io.BytesIO(base64.b64decode(files['anim_'+name].split(',')[1])))
 for x,y,w,h in d['areas'][9*i:9*i+9]:
  assert x>=0 and y>=0 and x+w<=im.width and y+h<=im.height and im.crop((x,y,x+w,y+h)).getbbox(),(name,x,y)
assert all(0<=k<162 for c in d['ascended'] for k in c['Keys'])
assert all(0<=k<162 and k not in (70,71) for seq in [c['Keys'] for c in d['clips']]+list(d['chase'].values()) for k in seq)
(base/'战斗动画.html').write_text((base/'battle.html').read_text(encoding='utf-8-sig').replace('__DATA__',data).replace('__FILES__',json.dumps(files)),encoding='utf8')
print('PASS 162 regions and chase tables')
