"""Audit the seven new score recordings against the previous approved PCK."""
import hashlib, runpy, sys
from pathlib import Path

if not __debug__:
    raise SystemExit("Run without -O")
base = Path(__file__).resolve().parents[1]
index = runpy.run_path(str(base / "tools/Check-KnightMigration.py"))["index"]
old = Path(sys.argv[1])
new = Path(sys.argv[2]) if len(sys.argv)>2 else base / "Griffith/Griffith.pck"
with old.open("rb") as f:
    assert hashlib.file_digest(f, "sha256").hexdigest().upper() == "196F87374FC675A598C8325B118163084A40C70E5D96AE2B7BC25751A5BB8C5B"
prefix = "Griffith/music/"
incoming = {
    "berserk_forces.mp3": "C3C39844C37C8F4CFBDB0EBE67582AA70896E622AD1CAD7E7EAC0B21760346DD",
    "berserk_gatsu.mp3": "347DE2A7C3FEB190EFBE16D15C099EB424E3FAA9B5C904E65DB2B801A6A60B74",
    "berserk_fear.mp3": "9FC3E2311747EC83DA698CA7761621E0DC7058046778C43C491B3A7F52A02D90",
    "berserk_sign.mp3": "996149CDE71B82721A3E9EF60E60DFA57A74398285E525E50FADA21E012A4BF2",
    "berserk_behelit.mp3": "731C4C165166BAF2538CBD1FD19B42A53F70854C395664EC71884DE4264D8994",
    "berserk_tell_me_why.mp3": "DDE1174BA804067B4738194EAE40FD58A8171BBA1B62B8AECF88AD6918D9C1F6",
    "berserk_waiting_so_long.mp3": "E6AEBE11C3385DAB2F0ED47295B856B48A9083B3AA0F5DBC69B3A1E9D28568A9"
}
a, b = index(old), index(new)
assert set(b)-set(a) == {prefix+k for k in incoming} and set(a)<=set(b), "Expected exactly seven new audio files"
assert {k for k in a if a[k]!=b[k]} == {prefix+"playlist.txt",prefix+"CREDITS.txt"}, "Unexpected asset change"
for k,expected in incoming.items():
    assert hashlib.sha256(b[prefix+k]).hexdigest().upper() == expected, k
for k in ["playlist.txt","CREDITS.txt",*incoming]:
    data = (base/"music"/k).read_bytes()
    if k.endswith(".txt"):
        data = data.replace(b"\r\n",b"\n")
    assert b[prefix+k] == data, k
playlist = [row.split("|") for row in b[prefix+"playlist.txt"].decode("utf8").splitlines()]
assert len(playlist)==10 and all(len(r)==6 for r in playlist)
assert {prefix+r[0] for r in playlist} == {p for p in b if p.lower().endswith((".mp3",".ogg"))}
assert {r[0] for r in playlist if r[5]=="berserk"} == set(incoming)
assert len({r[1] for r in playlist})==10
print(f"PASS {len(a)} -> {len(b)}, {len(a)-2} original assets unchanged, 7 OST + 3 existing tracks, manifest and credits")
