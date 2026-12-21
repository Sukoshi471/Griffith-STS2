"""One changed event portrait. Guard every other PCK entry against the .2 release candidate."""
import hashlib, io, runpy, sys
from pathlib import Path
from PIL import Image

if not __debug__:
    raise SystemExit("Run without -O")
base = Path(__file__).resolve().parents[1]
index = runpy.run_path(str(base/'tools/Check-KnightMigration.py'))['index']
def digest(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f, 'sha256').hexdigest().upper()

prev = Path(sys.argv[1])
assert digest(prev)=='F37552FB429152818028B09B2DBC29DEADBB4ECF7BB6B1C9DAE6EBC2ABF45BED'
pack = base/'Griffith/Griffith.pck'
a, b = index(prev), index(pack)
old, new = 'Griffith/hill.ctex', 'Griffith/snow_duel.ctex'
assert a.keys()-b.keys()=={old} and b.keys()-a.keys()=={new}
diff = [k for k in a.keys() & b.keys() if a[k]!=b[k]]
assert not diff, (len(diff), diff[:12])
art = base/'art/story/snow_duel.png'
assert digest(art)=='B9C2845F4DD70BB5ED3590B7DBF03B1F2D66A9E2747B61FEED9DDAFBB0E3523F'
with Image.open(art) as source, Image.open(io.BytesIO(b[new][56:])) as game:
    assert game.size==source.size==(1536,1024)
    assert game.convert('RGBA').tobytes()==source.convert('RGBA').tobytes()
print('PASS snow duel RGBA,',len(b)-1,'other entries unchanged, including all icons, music and audio')
print(digest(pack))
