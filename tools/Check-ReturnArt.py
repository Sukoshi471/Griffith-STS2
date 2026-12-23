"""Verify the two new event views without changing any other 0.10.7 asset."""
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
assert sha(old) == "2E7A0AB66C8D6B36A96DD7B8C2918BB93358FFAC435547AFCCE5059E5EFB0036"
a,b = index(old),index(new)
keys = {
    "oath_grip":"67DD1966B49DE16FDDAB43DF8FEE928E01087FB7DFF0DC4D32C6B008DE54A9FB",
    "oath_return":"DBE485410FD49971CF246D1A25A2AC4D885D4B084E8856C3D614B21C77E91A36",
}
assert b.keys()-a.keys()=={"Griffith/"+k+".ctex" for k in keys} and not a.keys()-b.keys(), "Expected grip and breakout only"
changes = [k for k in a if a[k]!=b[k]]
assert not changes, changes[:20]
for name,expected in keys.items():
    data = b["Griffith/"+name+".ctex"]
    art = base/"art/story"/(name+".png")
    assert sha(art)==expected and data.startswith(b"GST2")
    with Image.open(art) as source, Image.open(io.BytesIO(data[56:])) as game:
        assert source.size == game.size == (1774,887)
        assert game.convert("RGBA").tobytes()==source.convert("RGBA").tobytes()
print("PASS EP06 and EP07 exact pixels,",len(b)-2,"other entries unchanged including eclipse4, eclipse5, audio and animation")
print(sha(new))
