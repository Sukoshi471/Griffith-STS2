from pathlib import Path
import json,base64,struct,re
base=Path(__file__).parent
data={}
with (base/'Griffith/Griffith.pck').open('rb') as f:
 f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0])
 for _ in range(struct.unpack('<I',f.read(4))[0]):
  name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
  off,size,h,_=struct.unpack('<QQ16sI',f.read(36))
  key=Path(name).stem
  if key.startswith(('stall','icon','eclipse','hill','Apostle','anim_fall')):
   pos=f.tell();audio=name.endswith('.wav');skip=0 if audio else 56
   f.seek(112+off+skip);buf=f.read(size-skip);f.seek(pos)
   data[key]=('data:audio/wav;base64,' if audio else 'data:image/webp;base64,')+base64.b64encode(buf).decode()
assert len(data)==35,len(data)
texts=[]
for file in ('Eclipse.cs','Encounters.cs'):
 texts+=re.findall(r'new EventPageLoc\("[A-Z]+","([^"]+)"',(base/file).read_text(encoding='utf-8-sig'))[:6 if file=='Eclipse.cs' else 1]
assert len(texts)==7
template=(base/'showcase.html').read_text(encoding='utf-8-sig')
boxes=json.loads((base/'motion.json').read_text(encoding='utf-8-sig'))['areas'][99:108]
(base/'更新预览.html').write_text(template.replace('ASSETS',json.dumps(data)).replace('FALLBOX',json.dumps(boxes)).replace('STORY',json.dumps(texts,ensure_ascii=False)),encoding='utf8')
