"""Generate the illustrated Chinese card book from the current catalog on Windows."""
from pathlib import Path
from io import BytesIO
from PIL import Image
from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
from reportlab.lib.colors import HexColor
import json,os
base=Path(__file__).resolve().parent
os.chdir(base)
data=json.loads(Path('deck.json').read_text(encoding='utf-8-sig'))
assert len(data)==92 and len(set(x['id'] for x in data))==92
version=json.loads(Path('Griffith/Griffith.json').read_text(encoding='utf-8-sig'))['version']
for name,path in [('cn','msyh.ttc'),('bd','msyhbd.ttc'),('ser','simsun.ttc')]:
 fm.registerFont(TTFont(name,'C:/Windows/Fonts/'+path,subfontIndex=0))
W,H=540,828
file=base/'output/pdf'/f'Griffith-v{version}-Cards.pdf'
file.parent.mkdir(exist_ok=True,parents=True)
c=canvas.Canvas(str(file),pagesize=(W,H),pageCompression=1)
c.setTitle('白鹰之梦 · 格里菲斯全卡图鉴  v'+version)
c.setAuthor('Griffith · 杀戮尖塔 2 玩家自制模组')
ink='#192435';paper='#F8F4EB';gold='#D4B171';grey='#5D6671';teal='#006D5D'
def box(x,t,w,h,color):
 c.setFillColor(HexColor(color));c.rect(x,H-t-h,w,h,fill=1,stroke=0)
def txt(s,x,y,size=14,color=ink,font='cn',end=False):
 c.setFillColor(HexColor(color));c.setFont(font,size)
 (c.drawRightString if end else c.drawString)(x,H-y,s)
def pic(i,x,t,w):
 im=Image.open(f'art/portraits/{i:02d}.png').convert('RGB')
 im.thumbnail((660,502),Image.Resampling.LANCZOS)
 buf=BytesIO();im.save(buf,'JPEG',quality=84,optimize=True);buf.seek(0)
 c.drawImage(ImageReader(buf),x,H-t-w*.76,w,w*.76)
def body(s,x,y,w,size=15,color=ink):
 line=''
 for a in s:
  if fm.stringWidth(line+a,'cn',size)>w and a not in '，。；、）！：':
   txt(line,x,y,size,color);line='';y+=size*1.52
  line+=a
 txt(line,x,y,size,color);return y
def tag(name,title):
 c.bookmarkPage(name);c.addOutlineEntry(title,name,0)
def bar(n):
 box(24,781,492,1,'#C4B79F')
 txt('GRIFFITH   /   v'+version,24,804,11,grey,'Helvetica-Bold')
 txt('返回目录',252,805,11,grey)
 c.linkRect('', 'home',(240,10,317,42),relative=0,thickness=0)
 txt(f'{n:02d}   /   32',516,804,11,grey,'Helvetica-Bold',True)
def hero(n,title,code,accent):
 box(0,0,W,H,paper);box(0,0,W,94,ink);box(0,93,W,3,accent)
 txt('白鹰之梦    /    格里菲斯全卡图鉴',25,29,12,gold)
 txt(title,24,73,30,'#FFFFFF','bd')
 txt(code,516,69,13,accent,'Helvetica-Bold',True);bar(n)
groups=[('Basic','基础',6,'#C7D6DF'),('Common','普通',30,'#C9D0D2'),('Uncommon','罕见',33,'#87D8E6'),('Rare','稀有',21,'#FFD480'),('Token','蚀的抉择',2,'#FF9D8D')]
tag('home','目录与玩法')
box(0,0,W,H,ink);box(24,35,55,3,gold)
txt('SLAY THE SPIRE 2     /     FAN MOD',24,63,12,gold,'Helvetica-Bold')
txt('白鹰之梦',22,138,53,paper,'bd')
txt('格里菲斯全卡图鉴',26,182,22,paper,'ser')
txt('v'+version+'   ·   单人测试版',26,219,13,gold)
c.drawImage('art/chibi0.png',317,H-229,192,192,mask='auto')
box(0,252,W,576,paper)
txt('90 张可构筑牌  ·  2 张剧情抉择',25,295,20,ink,'bd')
txt('点选章节跳转。每页下方可返回目录。',26,323,13,grey)
n=2
for j,(key,label,num,col) in enumerate(groups):
 y=366+j*42
 txt(f'{j+1:02d}',26,y,13,'#896234','Helvetica-Bold')
 txt(label+('    /    含剧透' if j==4 else ''),64,y,16,ink,'bd')
 txt(f'{num} 张',361,y,14,grey,'cn',True)
 txt(f'{n:02d} — {n+num//3-1:02d}' if j!=4 else '32',510,y,15,ink,'Helvetica-Bold',True)
 box(25,y+12,489,.55,'#CFC6B6');c.linkRect('',key,(20,H-y-12,520,H-y+23),relative=0,thickness=0)
 n+=num//3
txt('第一战怎么打',24,594,20,ink,'bd')
for j,(k,s) in enumerate([('剑技','先打鹰击，再打出击。出击返还 1 能量，格斯追击。'),('调兵','将牌顶指定数量的牌移入弃牌堆。不会主动洗牌。'),('伏击','默认自动发动，可切手动。每张牌每回合限一次。'),('编队','商店可换人，最多三人上阵。后备不会自动行动。')]):
 y=632+j*35;txt(k,25,y,14,teal,'bd');txt(s,81,y,14)
box(24,766,492,1,'#C4B79F');txt('卡面正文为基础效果，绿色数字表示升级前后变化。',25,796,13,teal)
c.showPage()
n=2
for key,label,num,col in groups:
 rows=[x for x in data if x['rarity']==key];assert len(rows)==num
 tag(key,label)
 if key=='Token':break
 for j in range(0,num,3):
  hero(n,label+'牌',f'{j+1:02d} – {j+3:02d}    /    {num}',col)
  for h,row in enumerate(rows[j:j+3]):
   t=115+217*h;pic(row['id'],24,t+10,216)
   x=259
   kind={'Attack':'攻击','Skill':'技能','Power':'能力'}[row['type']]
   txt(kind+'   /   '+label,x,t+24,13,{'攻击':'#9C3D31','技能':'#235980','能力':'#705083'}[kind],'bd')
   txt(str(row['cost'])+' 费',514,t+24,14,ink,'bd',True)
   txt(row['name'],x,t+58,22,ink,'bd')
   y=body(row['effect'].replace('{HawkValue}',str(row['normal'])).replace('{HawkBonus}',str(row.get('bonus',0))).replace('{HawkTrap}',str(row.get('trap',0))),x,t+88,251,15)
   assert y<t+168,(row,y-t)
   txt((f"费用    {row['cost']} → {row['costPlus']}" if row.get('costPlus',row['cost'])!=row['cost'] else '升级    '+str(row['normal'])+' → '+str(row['plus'])+(f"    {row['bonus']} → {row['bonusPlus']}" if row.get('bonus') else '')+(f"    伏击 {row['trap']} → {row['trapPlus']}" if '{HawkTrap}' in row['effect'] else '')),x,t+191,14,teal,'bd')
   if h!=2:box(24,t+206,492,.65,'#D5CCBB')
  c.showPage();n+=1
assert n==32
hero(32,'蚀的抉择','STORY    /    SPOILERS','#FEAA98')
txt('以下两张记录剧情选择，不进入常规卡牌奖励。',24,132,15,grey)
for j,row in enumerate(rows):
 t=168+j*256;pic(row['id'],24,t,210);txt(row['name'],254,t+25,22,ink,'bd')
 body(row['effect'],254,t+56,258,15)
 if j==0:box(24,t+223,492,.7,'#D5CCBB')
box(24,652,492,101,ink)
txt('献祭后的成长',38,685,16,gold,'bd')
body('后备也会随旧团离开。献祭后每回合调兵 1，第三幕上阵的使徒达到各自条件后自动解放真身。',38,716,460,14,paper)
c.save();print(file,file.stat().st_size)

