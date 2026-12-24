import json, pathlib, collections
base=pathlib.Path(__file__).parent
version=json.loads((base/'Griffith/Griffith.json').read_text(encoding='utf-8-sig'))['version']
rules=[
 ('先锋追击','连续打出两张攻击牌时，格斯或佐德追击。常规追击每回合限一次，额外追击不占这次机会。'),
 ('调兵与伏击','调兵把牌从抽牌堆顶移入弃牌堆，不足时不洗牌。伏击默认免费自动发动，每张实体牌每回合限一次。点击伏击区切换手动，可单独或全部发动。'),
 ('同伴协同','用「焚毁军报」消耗攻击牌，先锋就会额外追击。此时「石阶上的约定」可以抽牌。「篝火议事」需要两名不同同伴行动才能回能。'),
 ('扭曲','献祭后每战获得1次扭曲，反弹整次单体攻击。「黑翼降临」和「天使长的降临」各增加1次，次数可叠加并保留到战斗结束。')
]
rows=json.loads((base/'deck.json').read_text(encoding='utf-8-sig'))
decks=[["白鹰",0,0,0,1,1,1,2,3,4,5],["冲锋",1,2,3,6,12,28,31,42,47,50],["攻城",8,15,24,35,36,45,51,73,77,86],["黑剑士",0,4,9,14,16,39,40,52,76,85],["弃牌",30,34,41,46,53,61,66,70,74,90],["控顶",7,23,37,43,49,55,59,72,75,91],["反击",5,10,17,20,33,62,68,69,80,87],["消耗",9,15,19,38,56,60,63,78,82,83],["运转",11,13,21,22,25,54,67,71,79,81],["破阵",29,32,44,48,57,58,65,84,88,89],["接力",1,3,4,18,25,36,42,64,73,77],["格斯装备",52,76,58,0,1,2,3,4,50,8],["伏击", 2, 5, 6, 7, 12, 29, 49, 66, 73, 86],["剑技", 0, 1, 3, 11, 28, 29, 30, 35, 55, 68],["炎龙与魔弓", 2, 5, 6, 7, 12, 29, 49, 66, 73, 86],["月光与夜幕", 0, 3, 11, 20, 30, 34, 35, 41, 55, 70]]
assert len(rows)==92 and all(r['id']==i for i,r in enumerate(rows))
for i,d in enumerate(decks):
 assert set(d[1:])=={r['id'] for r in rows if i in r['presets']}
for c in rows:

 c['type']=dict(Attack='攻击',Skill='技能',Power='能力')[c['type']]
 c['rarity']=dict(Basic='基础',Common='普通',Uncommon='罕见',Rare='稀有',Token='抉择')[c['rarity']]
gifts=json.loads((base/'deck-ancient.json').read_text(encoding='utf-8-sig'))
assert {g['id'] for g in gifts}=={'ancient_city','ancient_pledge'} and len(gifts)==2
for g in gifts:
 g.update(bonus=0,bonusPlus=0,trap=0,trapPlus=0)
def effect(c,k):
 text=c.get('effectPlus',c['effect']) if k=='plus' else c['effect']
 return text.replace('\n','<br>').replace('{HawkValue}',str(c[k])).replace('{HawkBonus}',str(c['bonus' if k=='normal' else 'bonusPlus'])).replace('{HawkTrap}',str(c['trap' if k=='normal' else 'trapPlus']))
for c in rows:
 if 'effectPlus' in c:
  c['printed']=[effect(c,k) for k in ('normal','plus')]
assert '改为抽2张' in effect(rows[11],'plus') and '改为' not in effect(rows[11],'normal')
assert '最多额外8次' not in effect(rows[83],'normal') and '20格挡' not in effect(rows[27],'normal')
with (base/'全部卡牌.md').open('w',encoding='utf8') as f:
 print(f'# 白鹰之梦 · 全卡表 {version}\n\n90 张常规牌、2 张先古牌和 2 张剧情抉择。先古牌有独立的获取途径，不占用试玩编号。\n',file=f)
 for title,text in rules:print(f"**{title}**　{text}\n",file=f)
 print("## 先古馈赠\n",file=f)
 for g in gifts:
  price=str(g['cost'])+(' → '+str(g['costPlus']) if g['cost']!=g['costPlus'] else '')
  desc=effect(g,'normal').replace("<br>","")
  if g['normal']!=g['plus']:desc=g['effect'].replace('{HawkValue}',f"{g['normal']}（升级后 {g['plus']}）").replace("\n","")
  print(f"**{g['name']}**　{price} 费{g['type']}　·　{g['theme']}\n\n{desc}\n",file=f)
 print("## 试玩配置\n",file=f)
 for i,d in enumerate(decks):print(f"- {i} {d[0]}　"+'、'.join(rows[j]['name'] for j in d[1:]),file=f)
 for group in ['基础','普通','罕见','稀有','抉择']:
  print(f'\n## {group}\n\n牌名 | 费用 | 类型 | 效果 | 升级后 | 试玩编号\n---|---|---|---|---|---',file=f)
  for c in rows:
   if c['rarity']==group:print(c['name'],(str(c['cost'])+' → '+str(c['costPlus']) if c['costPlus']!=c['cost'] else c['cost']) if group!='抉择' else '—',c['type'] if group!='抉择' else '事件',effect(c,'normal'),effect(c,'plus') if group!='抉择' else '—',', '.join(map(str,c['presets'])) or '10',sep=' | ',file=f)
page="""<!doctype html><html lang=zh-CN><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>鹰之团 · 全卡表</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#f6f2e8;color:#212938;font:16px/1.65 system-ui}main,header div{max-width:1220px;margin:auto;padding:22px}header{background:#182539;color:#fdf8ee}header small{color:#dfbc82;letter-spacing:3px}h1,h2,p{margin:5px 0}h1{font: bold 34px/1.55 serif}h2{font: bold 21px/1.6 serif}nav{display:flex;gap:8px;flex-wrap:wrap;padding:10px 0;position:sticky;top:0;background:#f6f2e8;z-index:2}button,select,input{font:inherit;background:white;color:inherit;border:1px solid #ccbea5;padding:7px 10px;border-radius:5px;max-width:100%}button{cursor:pointer}#grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(100%,320px),1fr));gap:14px}article{background:#fffdf8;border-top:4px solid var(--c);padding:15px 18px;border-radius:4px;box-shadow:0 2px 6px #2423330b;display:flex;flex-direction:column}article small{color:var(--c)}article i{float:right;font:600 17px/34px system-ui}b{color:#15724b}footer{font-size:13px;color:#685d51;margin-top:auto;padding-top:14px}summary{cursor:pointer}#count{margin:12px 0}#info{color:#855331}article p{margin-bottom:10px;white-space:pre-line}#tip{font-size:14px}abbr{text-decoration:none}</style>
<header><div><small>PROJECT MIURA　/　VERSION</small><h1>鹰之团 · 全卡表</h1>90 张牌　·　29 攻击　/　47 技能　/　14 能力　·　另有 2 张先古牌和 2 张蚀的抉择</div></header>
<main><details><summary>怎么试牌与阅读卡表</summary><p>绿色数字为基础 → 升级。试玩前关闭游戏，将 mods/Griffith/practice.txt 改为对应编号并新开单人局。0 为正常模式，11 为格斯装备组，10 首个普通战斗或事件节点触发蚀。12 伏击，13 剑技，14 和 15 为使徒真身测试。请勿在续局时换号。</p>
</details>
<details><summary>追击、伏击与同伴联动（含蚀的剧透）</summary>RULES</details>
<nav><input id=q placeholder="搜索牌名、效果、机制"><select id=d><option value="-1">全部配置</option></select><select id=t><option value="">全部类型</option></select><select id=r><option value="">全部稀有度</option></select><select id=f><option value="">全部费用</option></select><button id=clear>重置</button></nav><p id=info></p><div id=count></div><section id=grid></section></main>
<script>
const cards=CARDDATA,gifts=GIFTDATA,decks=DECKDATA,$=id=>document.getElementById(id);
const add=(id,v,k)=>$(id).add(new Option(k,v));
decks.forEach((d,i)=>add('d',i,i+' · '+d[0]));
for(let k of ['攻击','技能','能力'])add('t',k,k);
for(let k of ['基础','普通','罕见','稀有','先古','抉择'])add('r',k,k);
for(let k=0;k<4;k++)add('f',k,k+' 费');add('f','X','X 费');
function render(){
 const [q,d,t,r,f]=['q','d','t','r','f'].map(id=>$(id).value.trim()),deck=decks[+d];
 $('info').textContent=deck?deck.slice(1).map(i=>cards[i].name).join(' · '):'';
 let list=cards.concat(gifts).filter(c=>(!deck||c.presets.includes(+d))&&(!q||(c.name+c.effect+(c.effectPlus||'')+c.theme).includes(q))&&(!t||c.type===t)&&(!r||c.rarity===r)&&(!f||String(c.cost)===f));
 $('count').textContent='当前显示 '+list.length+' 项'+(d==='10'?'　·　首个普通战斗或事件节点触发抉择，重置后选抉择可查两条路线':'');
 $('grid').innerHTML=list.map(c=>{
 let choice=c.rarity==='抉择',color=choice?'#362547':({攻击:'#9b4038',技能:'#275678',能力:'#876021'})[c.type];
 return '<article style="--c:'+color+'"><small>'+c.rarity+'　'+(choice?'剧情':c.type)+'　/　'+c.theme+'</small><h2><i>'+(choice?'':(c.cost===c.costPlus?c.cost:c.cost+'→'+c.costPlus)+' 费')+'</i>'+c.name+'</h2><p>'+(c.printed?c.printed[0]+'<br><b>升级后</b><br>'+c.printed[1]:c.effect.replace('{HawkValue}',c.normal===c.plus?String(c.normal):'<b>'+c.normal+' → '+c.plus+'</b>').replaceAll('{HawkBonus}','<b>'+c.bonus+' → '+c.bonusPlus+'</b>').replaceAll('{HawkTrap}','<b>'+c.trap+' → '+c.trapPlus+'</b>'))+'</p><footer>'+(c.rarity==='先古'?'先古馈赠':choice?'事件试验 10':'试玩 '+c.presets.map(i=>i+' '+decks[i][0]).join(' · '))+'</footer></article>'}).join('');
}
document.querySelector('nav').oninput=render;
$('clear').onclick=()=>{document.querySelectorAll('select').forEach(s=>s.selectedIndex=0);$('q').value='';render()};render();
</script></html>"""
def populate(page):
 return page.replace('DECKDATA',json.dumps(decks,ensure_ascii=False)).replace('GIFTDATA',json.dumps(gifts,ensure_ascii=False)).replace('CARDDATA',json.dumps(rows,ensure_ascii=False))
page=page.replace('VERSION',version).replace('RULES',''.join(f'<p><strong>{title}</strong>　{text}</p>' for title,text in rules))
(base/'全卡表.html').write_text(populate(page),encoding='utf8')
print('Verified 92 numbered cards plus 2 Ancient gifts,',len(decks),'loadouts')

import base64, struct
def load_illustrations():
 portraits={}
 with (base/'Griffith/Griffith.pck').open('rb') as f:
  f.seek(32);f.seek(struct.unpack('<Q',f.read(8))[0])
  for _ in range(struct.unpack('<I',f.read(4))[0]):
   name=f.read(struct.unpack('<I',f.read(4))[0]).rstrip(bytes(1)).decode()
   off,size,h,_=struct.unpack('<QQ16sI',f.read(36))
   if name.startswith("Griffith/card"):
    pos=f.tell();f.seek(112+off+56);img=f.read(size-56);f.seek(pos)
    assert img[:4]==b'RIFF'
    key=name.removeprefix('Griffith/card').split('.')[0]
    portraits[int(key) if key.isdigit() else key.removeprefix('_')]='data:image/webp;base64,'+base64.b64encode(img).decode()
 assert len(set(portraits.values()))==92+len(gifts)
 return portraits
art=load_illustrations()
for row in rows+gifts:row['img']=art[row['id']]
page=page.replace(""""><small>'+c.rarity""",""""><img alt="'+c.name+'" loading="lazy" src="'+c.img+'"><small>'+c.rarity""").replace('</style>', 'article img{display:block;width:100%;aspect-ratio:25/19;margin-bottom:12px;border-radius:3px}</style>')
assert 'src="' in page
(base/'插画图鉴.html').write_text(populate(page),encoding='utf8')
