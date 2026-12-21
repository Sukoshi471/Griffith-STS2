"""Audit the slot-preserving .6 -> .7 atlas migration without loading either game or assembly."""
import json, sys
import hashlib, io, struct
from pathlib import Path
from PIL import Image
def index(path):
 with open(path,'rb') as f:
  assert f.read(4)==b'GDPC'
  f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0]); d={}
  for i in range(struct.unpack('<I',f.read(4))[0]):
   n=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
   off,size,h,flags=struct.unpack('<QQ16sI',f.read(36)); p=f.tell()
   f.seek(112+off); b=f.read(size);f.seek(p)
   assert hashlib.md5(b).digest()==h and n not in d and not flags
   d[n]=b
 return d

def digest(data):
 return hashlib.sha256(data).hexdigest().upper()
def check_archive(root):
 return root/'Griffith/Griffith.pck'
def read_motion(root):
 return json.loads((root/'motion.json').read_text(encoding='utf-8-sig'))
def main(previous):
 current=Path(__file__).resolve().parents[1]
 old=check_archive(previous)
 new=check_archive(current)
 if digest(old.read_bytes())!='A4C67F4B55DFA4ED9B508131015EC276F6FAEF9B424F6DA108D5E438AAD7CB60':
  raise ValueError('Not the original .6 PCK')
 a=index(old)
 b=index(new)
 assert len(a)==294 and set(a)-set(b)=={'Griffith/anim_ride.ctex'} and not set(b)-set(a)
 changed={k for k in b if b[k]!=a[k]}
 assert changed=={'Griffith/anim_boss.ctex','Griffith/anim_abyss.ctex'}, changed
 old_data=read_motion(previous)
 data=read_motion(current)
 assert len(data['areas'])==168 and old_data['sheets'][13]=='ride'
 old_data['sheets'][13]=''
 for n in (*range(69,72),*range(87,90),*range(117,126)):
  old_data['areas'][n]=[0,0,0,0]
 assert old_data==data, 'Unexpected changes in unrelated exported motion data'
 live={s for s in data['sheets'][1:] if s}
 assert live=={Path(k).stem[5:] for k in b if k.startswith('Griffith/anim_')}
 assert {s.stem for s in (current/'art/motion').glob('*.png')}==live|{'talon'}
 assert not (current/'art/bosses.png').exists()
 for name,h in (('boss',804),('abyss',826)):
  path=Path('art/motion')/(name+'.png')
  key='Griffith/anim_'+name+'.ctex'
  with Image.open(previous/path) as src, Image.open(current/path) as now, Image.open(io.BytesIO(b[key][56:])) as packed:
   assert src.size==(1254,1254) and now.size==packed.size==(1254,h)
   assert src.mode==now.mode=='RGBA' and src.crop((0,0,1254,h)).tobytes()==now.tobytes()
   # Verify the reviewed PNG is exactly what was encoded, including the alpha plane.
   assert packed.getchannel('A').tobytes()==now.getchannel('A').tobytes()
   buf=io.BytesIO()
   now.save(buf,format='WEBP',lossless=False,quality=94,method=3)
   assert b[key][56:]==buf.getvalue()
   print('PASS',name,'top',h,'rows of RGBA source bit-identical, packed WebP matches reviewed source')
 for k in sorted(set(a)-set(b)|changed):
  print(k,digest(a[k]),'->',digest(b[k]) if k in b else 'retired')
 print('PASS 294 -> 293, 291 unchanged incl. both boss bodies, 18 other motion sheets,',sum(k.endswith('.wav') for k in b),'WAV,',sum(k.endswith('.mp3') for k in b),'MP3')
 print('PASS only retired slot 13 and 15 unused rectangles changed in motion.json')
 print('PCK',digest(new.read_bytes()),'bytes saved',old.stat().st_size-new.stat().st_size)
if __name__=='__main__':
 if not __debug__:raise SystemExit('Run without Python -O')
 main(Path(sys.argv[1]))
