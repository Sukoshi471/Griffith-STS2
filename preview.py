from pathlib import Path
import io,struct,base64,json
root=Path(__file__).resolve().parent
f=(root/'Griffith/Griffith.pck').open('rb'); f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0])
icons={}
for _ in range(struct.unpack('<I',f.read(4))[0]):
 name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
 o,l,h,_=struct.unpack('<QQ16sI',f.read(36));pos=f.tell()
 if name.endswith('.ctex'):
  f.seek(o+112+56);icons[Path(name).stem]='data:image/webp;base64,'+base64.b64encode(f.read(l-56)).decode()
 f.seek(pos)
cards=json.loads((root/'deck.json').read_text(encoding='utf-8-sig'))
for c,cost in zip(cards,[1,1,1,1,1,0,1,1,2,0,1,0,1,2,2,0,1,2,2,2]):c['cost']=cost
doc="""<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>白鹰 · 格里菲斯</title>
<style>*{box-sizing:border-box}body{margin:0;background:#10121c;color:#eae6df;font:16px/1.65 'Microsoft Yahei',sans-serif}main{width:min(1150px,94%);margin:auto}header,nav{display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap;padding:16px 0}small,b{color:#e7c891;letter-spacing:.1em}h1,h2{font-family:serif;font-weight:400;margin:0}section{background-position:center;background-size:cover;border:1px solid #696052;display:grid;grid-template-columns:40% 60%;align-items:center;padding:4%}article{background:#111522eb;border:1px solid #756953;padding:6%}section img{width:100%;height:360px;object-fit:contain;filter:drop-shadow(5px 6px 5px #07071380)}button,select{background:#202638;color:inherit;border:1px solid #524f4d;font:inherit;padding:7px 12px;cursor:pointer}button:hover,button:focus{border-color:#f5d991;background:#333245}#grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(191px,1fr));gap:14px;padding-bottom:44px}#grid button{padding:0 0 16px;text-align:left;align-content:start}#grid img{width:100%;display:block;margin-bottom:9px}#grid span,#grid b{display:block;padding:0 12px}#grid span{font-size:14px;color:#c7c9d1}p{margin:10px 0}#result{min-height:64px;color:#ffe2a8} @media(max-width:680px){section{grid-template-columns:1fr}section img{height:240px}#grid{grid-template-columns:1fr 1fr;gap:6px}}</style>
<main><header><h1>格里菲斯　<span style="color:#afbfdf">白鹰之梦</span></h1><small>SLAY THE SPIRE 2　 /　0.1.0　·　卡牌演练</small></header>
<section id="stage"><img id="figure" alt="当前形态"><article><small id="kind"></small><h2 id="form"></h2><p id="help"></p><div id="result" aria-live="polite"></div><button onclick="play(5)">归队</button> <button onclick="play(3)">蚀</button> <button onclick="play(4)">千年之光</button></article></section>
<nav><label>对手　<select id="enemy"><option>不死的佐德</option><option>骷髅骑士</option><option>神之手</option></select></label><label><input id="up" type="checkbox"> 升级卡牌</label><button onclick="reset()">重置</button></nav>
<details><summary>查看对手立绘与基础行动</summary><img id="boss" height="225" style="max-width:100%;object-fit:contain"><p id="pattern"></p></details>
<p>点选卡牌查看结算。此页读取模组逻辑的测试结果，只演示羁绊、形态与基础数值，不限制费用和抽牌顺序。</p><div id="grid"></div></main><script>
const data=__CARDS__,pics=__PICS__,el=id=>document.getElementById(id);let mode=0,bond=2;
el('stage').style.backgroundImage='linear-gradient(90deg,#11152255,#111522b0),url('+pics.sky+')';
function display(){el('figure').src=pics['body'+mode];el('kind').textContent='羁绊　'+bond+' / 9';el('form').textContent=['白鹰','费蒙特','光之鹰'][mode];el('help').textContent=['本家牌结算后增加 1 羁绊。','攻击可消耗 1 羁绊，追加 5 点伤害。','每张本家牌额外获得羁绊一半的格挡，向上取整。'][mode]}
function reset(){mode=0;bond=2;el('result').textContent='试试「集结 → 蚀 → 千年之光 → 归队」';display()}
function play(i){let card=data[i],r=card.effects[+el('up').checked*30+mode*10+bond];let change=r[1]-bond;[mode,bond]=r;el('result').textContent=card.title+'　'+[change?'羁绊 '+(change>0?'+':'')+change:'',...r.slice(2).map((v,j)=>v?['伤害 ','格挡 ','抽牌 ','能量 +'][j]+v:'')].filter(Boolean).join(' · ');display()}
function render(){el('grid').innerHTML=data.map(c=>'<button onclick="play('+c.id+')"><img src="'+pics['card'+c.id]+'"><b>'+c.cost+' 费　'+c.title+'</b><span>'+c.des.replace('{HawkValue}',c.val[+el('up').checked])+'</span></button>').join('')}
function enemy(){let i=el('enemy').selectedIndex;el('boss').src=pics['body'+(i+3)];el('pattern').textContent=['202 HP　试探 → 兽化 → 不死者的咆哮','296 HP　蔷薇之盾 → 因果反击 → 幽骑 → 断界','423 HP　幻视 → 瘟疫 → 幽界 → 因果律'][i]}
el('enemy').onchange=enemy;el('up').onchange=render;reset();render();enemy()</script></html>"""
(root/'Preview.html').write_text(doc.replace('__CARDS__',json.dumps(cards,ensure_ascii=False)).replace('__PICS__',json.dumps(icons)),encoding='utf-8')
