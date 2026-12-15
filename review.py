from pathlib import Path
from base64 import b64encode
import re
root=Path(__file__).resolve().parent
out=['''<!doctype html><html lang="zh"><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1">
<title>蚀 · 两版构图对照</title><style>body{margin:28px auto;max-width:1620px;width:94%;background:#151211;color:#eed9bd;font:16px/1.6 system-ui}small{letter-spacing:3px;color:#dd995c}h1,h2{font-family:serif}section{display:grid;grid-template-columns:1fr 1fr;gap:16px}img{max-width:100%;display:block;cursor:zoom-in}figure{margin:0}figcaption{margin-bottom:7px;color:#ddb891}dialog{border:0;background:#151211;padding:0;max-width:98vw}dialog img{max-height:94vh;cursor:zoom-out}dialog::backdrop{background:#000e}@media(max-width:820px){section{grid-template-columns:1fr}}</style>
<small>GRIFFITH　 /　 THE ECLIPSE</small><h1>蚀 · 四位神之手</h1><p>两张图均取自各版游戏资源包。点击画面可放大，再点一次关闭。</p>''']
for i,title in [(2,'空着的指尖'),(5,'拒绝 · 断旗下')]:
 out.append('<h2>'+title+'</h2><section>')
 for version,folder in [('0.5.0',root.parent/'Griffith-0.5'),('0.5.1',root)]:
  doc=(folder/'蚀与篝火.html').read_text(encoding='utf8')
  src=re.search('"eclipse'+str(i)+'" *: *"(data:image/webp;base64,[^"]+)"',doc)[1]
  out.append(f'<figure><figcaption>v{version}</figcaption><img src="{src}" alt="{title} {version}"></figure>')
 out.append('</section>')
out.append('''<dialog id="view"><img id="full"></dialog><script>const v=document.getElementById('view');document.querySelectorAll('figure img').forEach(img=>img.onclick=()=>{document.getElementById('full').src=img.src;v.showModal()});v.onclick=()=>v.close()</script></html>''')
(root/'神之手对照.html').write_text(''.join(out),encoding='utf8')
