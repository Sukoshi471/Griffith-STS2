from pathlib import Path
import base64,json,struct,subprocess,tempfile,sys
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
assert sum(k.startswith('Boss4_') for k in files)==12
from PIL import Image
import io
data=(base/'motion.json').read_text(encoding='utf-8-sig')
d=json.loads(data)
retired={*range(69,72),*range(87,90),*range(117,126)}
assert len(d['areas'])==168 and d['sheets'][13]==''
assert {k[5:] for k in files if k.startswith('anim_')}=={s for s in d['sheets'][1:] if s}
for k,(x,y,w,h) in enumerate(d['areas']):
 assert (k in retired)==(w==h==0)
 if k<9 or k in retired:continue
 name=d['sheets'][k//9]
 with Image.open(io.BytesIO(base64.b64decode(files['anim_'+name].split(',')[1]))) as im:
  assert x>=0 and y>=0 and x+w<=im.width and y+h<=im.height and im.crop((x,y,x+w,y+h)).getbbox(),(name,k)
for seq in [c['Keys'] for c in d['clips']+d['ascended']]+list(d['chase'].values())+d['idle']:
 assert all(0<=k<len(d['areas']) and k not in retired for k in seq)
# The current white hawk uses two embedded atlases. Never look up the removed anim_hawk.
for name,source in [('talon','art/motion/talon.png'),('guard','Studio/guard.png')]:
 files[name]='data:image/png;base64,'+base64.b64encode((base/source).read_bytes()).decode()
with tempfile.TemporaryDirectory() as tmp:
 meta=Path(tmp)/'poses.json'
 subprocess.run(['pwsh','-NoProfile','-File',str(base/'tools/Read-PreviewPoses.ps1'),'-OutputFile',str(meta)],check=True)
 d.update(json.loads(meta.read_text(encoding='utf-8-sig')))
assert {r[0] for r in d['escape']}=={156,157,158}
assert d['version']==json.loads((base/'Griffith/Griffith.json').read_text(encoding='utf-8-sig'))['version']
out=Path(sys.argv[1]) if len(sys.argv)>1 else base/'战斗动画.html'
out.write_text((base/'battle.html').read_text(encoding='utf-8-sig').replace('__DATA__',json.dumps(d)).replace('__FILES__',json.dumps(files)),encoding='utf8')
print('PASS 168 slots, 15 retired, 20 live PCK sheets, knight and chase tables')
