"""Verify the two new event views without changing any other 0.10.6 asset."""
import hashlib, io, runpy, sys
from pathlib import Path
from PIL import Image

if not __debug__:
    raise SystemExit("Checks require Python without -O")

def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest().upper()

base = Path(__file__).resolve().parents[1]
index = runpy.run_path(str(base/"tools/Check-KnightMigration.py"))["index"]
old = Path(sys.argv[1])
new = Path(sys.argv[2]) if len(sys.argv)>2 else base/"Griffith/Griffith.pck"
assert sha(old) == "CFD089C0BD5119D9B6FFC4FC0E9F2D39081FF0280B0BD08C628CC64DC0E5F903"
a,b = index(old),index(new)
keys = {
    "eclipse0":"39642AB05D5CA94CE2CCD7D9B7AB8B17DE9FF786EA75481EC7414737FA17C77A",
    "oath_memory":"E3D5FA09AF8CA64F767A5CE03674AC450A903082F9B03763166BC95754D3DC94",
}
assert b.keys()-a.keys() == {"Griffith/oath_memory.ctex"} and not a.keys()-b.keys(), "Expected one new sunset"
changes = [k for k in a if a[k]!=b[k]]
assert changes == ["Griffith/eclipse0.ctex"], changes[:20]
assert a["Griffith/eclipse4.ctex"] == b["Griffith/eclipse4.ctex"]
for name,expected in keys.items():
    data = b["Griffith/"+name+".ctex"]
    art = base/"art/story"/(name+".png")
    assert sha(art)==expected and data.startswith(b"GST2")
    with Image.open(art) as source, Image.open(io.BytesIO(data[56:])) as game:
        assert source.size == game.size == (1774,887)
        assert game.convert("RGBA").tobytes()==source.convert("RGBA").tobytes()
print("PASS E01 and E05 exact pixels,",len(b)-2,"other entries unchanged including eclipse4, refusal, audio and animation")
print(sha(new))
