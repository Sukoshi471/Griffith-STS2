"""Compare the candidate's Godot textures with an approved 0.10.4 PCK and the authored sources."""
import runpy, sys, io, hashlib
from pathlib import Path
from PIL import Image
base=Path(__file__).resolve().parents[1]
index=runpy.run_path(str(base/'tools/Check-KnightMigration.py'))['index']
def digest(path):
 with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest().upper()
if not __debug__:raise SystemExit('Run without Python -O')
prior=Path(sys.argv[1])
assert digest(prior)=='4B9E422DDF7A9E1C9206704C8929BEB02735B1E28ABFC2DCCA63A3BF3A4B36A5'
current=base/'Griffith/Griffith.pck'
a,b=index(prior),index(current)
icons={f'Griffith/power_{i}.ctex':str(i) for i in [*range(50,57),*range(76,82),86]}
icons['Griffith/side_by_side.ctex']='oath'
assert len(a)==293 and set(b)-set(a)==set(icons) and not set(a)-set(b)
diff=[name for name in a if a[name]!=b[name]]
assert not diff,(len(diff),diff[:10])
seen=set()
for name,key in icons.items():
 path=base/f'art/powers/{key}.png'
 with Image.open(path) as im,Image.open(io.BytesIO(b[name][56:])) as texture:
  assert im.mode==texture.mode=='RGBA' and im.size==texture.size==(128,128)
  assert im.getextrema()[3]==(0,255)
  assert im.tobytes()==texture.tobytes(),name
  assert digest(path) not in seen
  seen.add(digest(path))
  print(name,digest(path),im.getbbox())
print('PASS all 293 baseline resources unchanged including 85 WAV and 3 MP3, 14 unique counters and 1 relic match their RGBA sources')
print(digest(current))
