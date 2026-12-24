"""Pass a vanilla White Hawk 0.10.10 folder or PCK. Never write to either package."""
import hashlib,sys,io,runpy
from pathlib import Path
from PIL import Image

index=runpy.run_path(str(Path(__file__).with_name("Check-KnightMigration.py")))["index"]
def verify(path,expected):
    val=hashlib.sha256(path.read_bytes()).hexdigest()
    if val!=expected: raise ValueError(f"Changed {path}: {val}")
    print(path.name,val)

def main(previous):
    root=Path(__file__).resolve().parents[1]
    old=previous/"Griffith.pck" if previous.is_dir() else previous
    new=root/"Griffith/Griffith.pck"
    verify(old,"c861b599688bf89b108cc711ae6a7ae38308526bfc5eef31c594b50f5891b143")
    verify(root/"art/ancient/city.png","ce6003287b472638f4ed20e3f0ed7d10d510db9ffa0181c7687eb7b6448a5359")
    verify(root/"art/ancient/pledge.png","0d8d0abde16850a31c259687b2c24b35c5e8da117a8421b845d4dc81bfac912a")
    base=index(old)
    cand=index(new)
    sizes={"Griffith/card_ancient_city.ctex":(1000,760),
           "Griffith/card_ancient_pledge.ctex":(1000,760),
           "Griffith/power_pledge.ctex":(128,128)}
    if len(base)!=318 or any(cand.get(k)!=v for k,v in base.items()): raise ValueError("legacy data changed")
    if cand.keys()-base.keys()!=sizes.keys(): raise ValueError("unexpected inventory")
    if len(sys.argv)>2:
        previous_trial=Path(sys.argv[2])
        verify(previous_trial,"49289ec4ac95a50864461c4107b7a61139e4bb7cb9f451fe1eae97d93e4cb2e4")
        trial=index(previous_trial)
        assert all(trial[k]==cand[k] for k in sizes), "Ancient candidate art changed"
    for k,size in sizes.items():
        with Image.open(io.BytesIO(cand[k][56:])) as img:
            img.load()
            if img.size!=size: raise ValueError(k)
            print(k,img.size,hashlib.sha256(cand[k]).hexdigest())
    assert sum(k.endswith((".mp3",".ogg")) for k in cand)==10
    print("PASS unchanged 318 base resources with 10 tracks and 3 additional textures only")
if __name__=="__main__":main(Path(sys.argv[1]))
