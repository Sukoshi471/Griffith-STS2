from pathlib import Path
import base64,json,struct
base=Path(__file__).resolve().parent
files={}
with (base/'Griffith/Griffith.pck').open('rb') as f:
 f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0])
 for _ in range(struct.unpack('<I',f.read(4))[0]):
  name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
  off,size,h,_=struct.unpack('<QQ16sI',f.read(36))
  key=Path(name).stem
  if key.startswith(('camp','eclipse','hand')):
   pos=f.tell();f.seek(112+off+56);img=f.read(size-56);f.seek(pos)
   files[key]='data:image/webp;base64,'+base64.b64encode(img).decode()
assert len(files)==22
page="""<!doctype html><html lang=zh><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>蚀与篝火 · 白鹰</title>
<style>
body{background:#101015;color:#ece2cf;font:16px/1.7 system-ui;margin:auto;max-width:1050px;padding:4vw}small{letter-spacing:3px;color:#dbab74}h1,h2{font-family:serif;font-weight:400}h1{margin:4px 0}button{background:#201e24;color:#efdbc3;border:1px solid #615046;border-radius:5px;padding:9px 16px;font-size:15px;margin:4px;cursor:pointer}button[aria-pressed=true]{color:#24140f;background:#e3bf8b}button:disabled{opacity:.4;cursor:default}
#camp{margin:24px 0 8px;position:relative;aspect-ratio:3.3;background:radial-gradient(ellipse at 50% 80%,#ae542a 0,#432626 13%,#231d26 43%,#101015 76%);border-bottom:1px solid #463530}#camp img{position:absolute;transform:translateX(-50%)}#camp:after{content:"";position:absolute;bottom:12%;left:48%;width:4%;height:22%;border-radius:85% 7% 70% 38%;background:linear-gradient(30deg,#fff4bb,#fe9836,#ba3622);box-shadow:0 0 37px #ff8523;transform:rotate(19deg)}
section{display:flex;align-items:center;gap:18px;margin:36px 0;border-block:1px solid #4b3c34;padding:14px}#story img{width:100%;display:block}#story h2{margin:34px 0 12px}#story{max-width:920px;margin:auto}p{color:#bea993}
</style><small>GRIFFITH　 /　 0.5.1　 ·　 美术预览</small><h1>篝火旁的鹰之团</h1>
<div id=roads></div><div id=camp></div><div id=seats></div>
<p>先锋固定在队。点击名字切换其余两席。此处展示插画组合，游戏中沿用原有火堆和按钮。</p>
<section><img id=hand width=96><div><strong>神之手 · 费蒙特</strong><br>献祭后获得，每回合额外获得 2 点能量。格斯曾追击至少 3 次时，每战首回合再获得 1 点。</div></section>
<small>THE ECLIPSE　 /　 分支剧透</small><div id=story></div>
<script>
const art=ASSETS,el=x=>document.getElementById(x),names='格斯 卡思嘉 捷度 比宾 柯尔卡斯 里基特 加斯顿 佐德 古伦贝尔德 洛克斯 欧文 罗刹 银甲格里菲斯 费蒙特 囚徒格里菲斯'.split(' ')
let road=0,old=[0,1,2],apostles=[7,8,9]
function button(label,on,fn,disabled=false){let b=document.createElement('button');b.textContent=label;b.setAttribute('aria-pressed',on);b.onclick=fn;b.disabled=disabled;return b}
function render(){
 const dark=road===2,team=dark?apostles:old,cast=[[12,14,13][road],...team]
 el('roads').replaceChildren(...['黄金时代','拒绝献祭','新生鹰之团'].map((v,i)=>button(v,i===road,()=>{road=i;render()})))
 el('camp').replaceChildren()
 for(let i of [2,3,1,0]){
 if(i>=cast.length)continue
 const img=new Image();img.src=art['camp'+cast[i]];img.alt=names[cast[i]]
 img.style.cssText='left:'+ [28.6,71.4,12.9,87.1][i]+'%;height:'+(i<2?70:54)+'%;bottom:'+(i<2?4:28)+'%;'+(i%2?'transform:translateX(-50%) scaleX(-1)':'')
 el('camp').append(img)}
 el('seats').replaceChildren()
 for(let i=dark?7:0;i<(dark?12:7);i++){
 let here=team.includes(i)
 el('seats').append(button(names[i],here,()=>{if(here)team.splice(team.indexOf(i),1);else team.push(i);render()},team[0]===i||(!here&&team.length===3)))
 }}
el('hand').src=art.hand
;['霸王之卵的哭泣','日蚀','空着的指尖','唯有你','献祭　／　第五位神之手','拒绝　／　断旗下'].forEach((label,i)=>{let h=document.createElement('h2'),img=new Image();h.textContent='0'+(i+1)+'　'+label;img.src=art['eclipse'+i];img.alt=label;el('story').append(h,img)})
render()
</script></html>"""
(base/'蚀与篝火.html').write_text(page.replace('ASSETS',json.dumps(files)),encoding='utf8')
