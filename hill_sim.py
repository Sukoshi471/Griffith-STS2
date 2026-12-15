"""Fourth act proxy based on lab3. 15 cards, 4 upgrades, fixed allies, no potions. Not engine win rates."""
from pathlib import Path
import json,random,math,itertools,statistics,csv,sys
from concurrent.futures import ProcessPoolExecutor
here=Path(__file__).resolve().parent
data=json.loads((here/'deck.json').read_text('utf-8-sig'))
# 100+ means upgraded, 99 means curse. Per-copy indices, not key ids, travel between piles.
base=[0,0,0,1,1,1,2,3,4,5]
packs={'剑技':[11,30,28,55,31,35,29,89],'伏击':[66,7,46,86,12,36,71,34],
 '追击':[52,15,31,76,25,8,58,62],'弃牌':[30,41,34,53,61,70,71,90],
 '消耗':[38,60,14,78,56,83,62,9],'指挥':[15,51,8,50,25,22,69,24]}
pairs=[(n,n) for n in packs]+list(itertools.combinations(packs,2))
bosses=[(202,[(11,0),(6,10),(23,0)]),(296,[(8,19),(27,0),(16,9),(32,0)]),(423,[(18,10),(26,0),(10,28),(43,0)])]
sword={0,3,11,28,29,30,31,35,89}
mill={2:3,7:2,12:3,34:3,66:2}
exhaust={4,5,9,14,15,22,24,41,62,90}
blocks={1,2,7,10,15,25,34,36,60,69}
draws={4,9,22,38,41,61,70}
traps={1,3,29,36,46,66,71}
stats={99:(99,0,0,0,'Curse')}
for r in data:
 for u in (0,1):
  cost,n,b,t=[r[k] for k in (['costPlus','plus','bonusPlus','trapPlus'] if u else ['cost','normal','bonus','trap'])]
  stats[r['id']+100*u]=(0 if cost=='X' else cost,n,b,t,r['type'])
def duel(pair,seed,params,hp=74,tempt=False,*,mirror=True,aware=True,order=False,crew=None,swap=None,trim=False,legacy=False,priority=99):
 enemy,final,basehits,plague=params
 deck=decks(pair,seed)
 if swap:
  a,b=swap
  j=next(i for i,v in enumerate(deck) if v%100==a)
  deck[j]+=b-a
 if trim:deck.remove(0);deck.remove(1)
 original=len(deck)
 team=list(crew or teams[pair[0]])
 rank=[8,8];lead=0;phase=carry=0;initial=hp;reserve=[];rats=0;style=0
 rng=random.Random(seed);pile=list(range(len(deck)));rng.shuffle(pile)
 hand=[];disc=[];burned=strength=vuln=weak=board=0
 powers=[0]*92;keys=[v%100 for v in deck];vals=[stats[v] for v in deck]
 dark=light=False
 lead=7 if dark else 0;adv=blade=guarded=0;peak=0;reflected=0;calls=0
 def draw(n):
  for _ in range(n):
   if len(hand)>=10:return
   if not pile:
    if not disc:return
    rng.shuffle(disc);pile.extend(disc);disc.clear()
   hand.append(pile.pop())
 def block(n):
  nonlocal armor,guarded,energy,captain
  armor+=n;guarded+=n
  if guarded>=15 and not captain and 1 in team:
   captain=True;draw(2);energy+=len(done)>=2
 def strike(n,hits=1):
  nonlocal dmg
  dmg+=int((n+strength)*(1.5 if vuln else 1))*hits
 def actone(i,extra=False,amb=False):
  nonlocal energy,strength,calls,guts
  if i not in team or (not extra and i in spent):return
  if not extra:spent.add(i)
  fresh=i not in done;done.add(i);calls+=1
  if i==lead:
   rank[0]+=not dark
   normal=4 if dark or rank[0]<3 else 5 if rank[0]<7 else 3
   hits=1+int(dark or rank[0]>=7)+int(bool(powers[76]))
   amount=normal+powers[52]
   if not dark and rank[0]>=7:amount=max(amount,math.ceil(((5+powers[52])*(hits-1)-strength)/hits))
   strike(amount,hits)
  elif i==2:
   draw(2)
   if hand:pile.append(hand.pop(0))
  elif i==5:
   for j in hand:
    if keys[j]!=99 and deck[j]<100:deck[j]+=100;vals[j]=stats[deck[j]];break
  elif i==1:
   rank[1]+=1;block(5+(rank[1]>=3)+(rank[1]>=7))
  elif i==3:block(4)
  elif i==8:block(8)
  elif i==9:strength+=1
  elif i in (4,11):energy+=1
  elif i==6:draw(1)
  if i!=0 and not guts:guts=True;actone(0,True)
  if i!=3:actone(3)
  if fresh:draw(powers[50])
  if calls<=2:block(powers[51])
 def allcrew():
  nonlocal strength,charge
  for i in team:actone(i,True)
  if powers[50] and not charge:strength+=synergy;charge=True
 def scout(n):
  for _ in range(min(n,len(pile))):
   if not pile:break
   j=pile.pop()
   if keys[j]==99:burn();continue
   disc.append(j)
   if keys[j] in traps and j not in registered:
    registered.add(j);waiting.append(j)
 def respond(k,amb=False):
  nonlocal streak,signals,free,banner,discount
  names.add(k)
  if len(names)>=3:
   actone(6)
   if 6 in team and not banner:
    banner=True;draw(2)
    if legacy:free=max((q for q in hand if keys[q]!=99 and vals[q][0]==1),default=free)
    else:discount=max((q for q in hand if keys[q]!=99 and vals[q][0]>0),key=lambda q:vals[q][0],default=None)
  if k in sword:actone(9)
  if data[k]['type']=='Attack':
   streak+=1;signals+=1
   if streak>=2:actone(lead,amb=amb)
   if signals==3 and powers[76]:actone(lead,True,amb)
  elif not amb:streak=0
  if k in ({1,36} if amb else blocks):actone(1);actone(8)
 def fire():
  nonlocal dmg,energy,fired,weak
  for j in waiting:
   k=keys[j];_,_,b,t,_=vals[j]
   for _ in range(1+int(not fired and 2 in team)):
    if k in (1,36):block(t)
    elif k==29:weak+=t
    elif k==71:draw(t)
    else:strike(t)
   respond(k,True)
   if not legacy:actone(2)
   if not fired and powers[86]:energy+=1;draw(powers[86])
   fired=True
  waiting.clear()
 def burn(idx=None):
  nonlocal burned,energy,strength,fuel,smith
  if idx is not None:
   if keys[idx]!=99:reserve.append(idx)
   if not smith and 5 in team and idx<original and keys[idx]!=99:
    smith=True;disc.append(len(keys));keys.append(keys[idx]);vals.append(stats[100+keys[idx]]);deck.append(100+keys[idx])
  burned+=1;block(powers[56])
  if not fuel and powers[78]:energy+=powers[78];strength+=1
  fuel=True
 def score(j):
  k=keys[j];cost,n,b,t,kind=vals[j]
  if k==99:return -1000
  if move==3 and aware and not atk and kind=="Attack":
   if order in (True,"mirror"):
    times={31:2+(lead in done),89:2 if done else 3}.get(k,1)
    return 78-(n+strength)*times
   return (80 if armor else 20)-n
  if order in (True,"combo") and k in sword:
   if chain and chain[-1]!=k:
    if k==3:return 129
    if k==35 and not vuln:return 125
    if k==11 and len(chain)>=2 and k!=chain[-2]:return 124
    if k==28:return 119
    if powers[55] and len(chain)==2 and k not in chain and not danced:return 114
   if not chain and k==30:return 105
   if not chain and k==29 and danger and not weak:return 99
   if k==11 and len(chain)==1:return 77
  if kind=='Power':return 109 if k!=55 or not chain else 72
  if k==3 and chain and chain[-1]!=k:return 128
  if k==11 and chain and chain[-1]!=k:return 122
  if k==5:return 104 if lead in spent else 3
  if k in (30,41,9,4,62,14):return 102
  if k in (38,60) and any(keys[h]==99 for h in hand):return 117
  if k==28 and chain and chain[-1]!=28:return 106
  if k in (35,46) and not vuln:return 95 if k==46 or chain else 52
  if k in (31,25,71):return 88 if lead in done else 44
  if k==22:return 90 if len(spent)>=2 else 16
  if k in (90,69):return 89 if len(hand)<=2 or k==69 and done else 4
  if k in (58,83):return 66 if energy>=2 or k==83 and burned>=3 else 15
  if k in blocks:
   return (84 if style==0 else 55) if danger>armor else (58 if k in (2,7,15,34,36,60) else 5)
  if k==11:return 42
  if k==89:return priority
  if k==29 and danger and not weak:return 93
  return 75 if kind=='Attack' else 62
 def drop():
  nonlocal drops
  if not hand:return None
  j=min(hand,key=score);hand.remove(j);disc.append(j)
  drops+=1
  if drops==1:draw(powers[53]+(4 in team))
  actone(4);actone(11)
  return vals[j][4]
 def rat(dest):
  nonlocal rats
  rats+=1;dest.append(len(keys));deck.append(99);keys.append(99);vals.append(stats[99])
 for turn in range(1,51):
  move=(turn-1)%4 if phase==0 else -1
  hits=[1,2,6,1][move] if phase==0 else 0
  inc=int(basehits[move]*(1+.15*((turn-1)//4))+.5)
  danger=inc*hits
  energy=3;captain=guts=banner=smith=False
  charge=False;guarded=0;temp=0;revive=False
  dmg=armor=streak=signals=plays=calls=drops=atk=atk_swords=0
  registered=set();names=set();chain=[];waiting=[];spent=set();done=set();free=discount=None
  danced=fired=fuel=echo=False
  if carry:block(carry)
  draw(5)
  if move==0 and tempt and team and len(hand)<10:
   team.pop();energy+=2;draw(3);burn()
  if move==1:
   for _ in range(plague):rat(pile)
   for i in range(plague):
    j=rng.randrange(len(pile)-i);pile.insert(j,pile.pop())
  if phase and phase<=len(team):
   aide=team[phase-1]
   if aide==0:actone(0,True)
   elif aide==1:block(20);energy+=1
   elif aide==2:waiting.extend(j for j in disc if keys[j] in traps);fire()
   elif aide==3:buffer=True
   elif aide==4:
    for j in hand[:]:
     if keys[j]==99:hand.remove(j);disc.append(j);draw(1)
   elif aide==5 and reserve:
    j=reserve.pop();deck[j]=100+keys[j];vals[j]=stats[deck[j]];hand.append(j);free=j
   elif aide==6:draw(2);energy+=1
  for step in range(120):
   j=max((j for j in hand if vals[j][0]-(j==discount)<=energy or j==free and keys[j]!=99),key=score,default=None)
   if j is None or score(j)<0:break
   hand.remove(j);plays+=1
   k=keys[j];cost,n,b,t,kind=vals[j]
   x=energy if k in (10,58,83) else 0
   energy-=x if k in (10,58,83) else 0 if j==free else cost-(j==discount)
   if free==j:free=None
   if discount==j:discount=None
   link=bool(chain and chain[-1]!=k)
   if kind=='Attack':
    if move==2:hp-=1;strength+=2;temp+=2
    if hp<=0:return False,turn,phase,rats
    repeats={31:2+(lead in done),71:3 if done else 1,58:2*x+bool(done),83:x+min(burned,8),89:2 if done else 3}.get(k,1)
    if mirror and move==3 and atk==0:
     back=(n+strength)*repeats
     hp-=max(0,back-armor);armor=max(0,armor-back)
     if hp<=0:return False,turn,phase,rats
    else:strike(n,repeats)
   elif kind=='Power':
    powers[k]+=n
    if k==76:strength+=n
    if k==51:strength+=max(0,min(2,len(team)-1))
    if k==52:actone(lead,True)
   elif k in blocks:block(n if k!=10 else x*n+len(done)*3)
   elif k in draws:draw(n)
   if k==4 and hand and any(keys[q] in mill or keys[q]==5 for q in hand):
    top=next((q for q in hand if keys[q] in traps and keys[q] not in mill),None)
    if top!=None:hand.remove(top);pile.append(top)
   if k in (34,41,61,70):
    s=drop()
    if k==41 and s=='Skill' or k==61 and lead in done:energy+=1
    if k==70:
     z=drop()
     if z and s and z!=s:energy+=2
   if k==90:
    m=len(hand)
    for _ in range(m):drop()
    draw(n);energy+=m>=3
   if k in mill:scout(mill[k])
   if k==5:scout(n);spent.discard(lead)
   if k==22:spent.clear()
   if k==3 and link or k==9 and len(done)>=2:energy+=1
   if k in (8,24):allcrew()
   if k==15 or k==25 and lead in done:actone(lead,True)
   if k in (14,62):strength+=2 if k==14 else n
   if k in (38,60) and hand:
    q=min(hand,key=(lambda z:(keys[z]!=99,vals[z][4]=="Attack",score(z))) if True else score);hand.remove(q);burn(q)
    if k==38 and vals[q][4]=="Attack":actone(0,True)
    if k==38 and keys[q]==99:energy+=1
   if k in (7,24,30,60) or k==28 and link or k==36 and atk or k==62 and done:draw(b)
   if k==69:draw(len(done)*b)
   if k==11 and link:draw(b if len(chain)>=2 and k!=chain[-2] else 1)
   if k==30:drop()
   if k==29:weak+=b
   if k==46 or k==35 and link:vuln+=b
   if k in sword:
    blade+=1
    if k in chain:chain=chain[chain.index(k)+1:]
    chain=(chain+[k])[-3:]
    if len(chain)==3 and not danced:
     danced=True
     if powers[55]:energy+=1;draw(powers[55])
    if light and 9 in team and blade>=3 and not echo and atk_swords>=2 and (not fixecho or kind=='Attack'):dmg+=n;echo=True
    atk_swords+=1
   else:chain.clear()
   atk+=kind=='Attack'
   respond(k)
   if plays==3:allcrew()
   if k in exhaust:burn(j)
   elif kind!='Power':disc.append(j)
   fire()
   if dmg>=enemy+board:break
  strength-=temp
  enemy-=dmg
  if enemy<=0:
   if phase:return True,turn,phase,rats
   phase=1;buffer=False;enemy=final;inc=hits=0
  elif phase:
   if phase>=3:
    if not buffer:return False,turn,phase,rats
    buffer=False
   phase+=1
  incoming=int(inc*(.75 if weak else 1))*hits
  hp-=max(0,incoming-armor)
  if hp<=0:return False,turn,phase,rats
  carry=min(15,max(0,armor-incoming)) if 3 in team else 0
  weak=max(0,weak-1);vuln=max(0,vuln-1)
  for j in hand:
   if keys[j]==99:rat(disc)
   if j<original or keys[j]==99:disc.append(j)
  hand.clear()
 return False,turn,phase,rats

def draft(pair,seed):
 a,b=pair
 if a==b:return packs[a][:]
 # alternate halves so no side always gets its signature power first
 if seed%2:a,b=b,a
 return [packs[k][2*i+((seed//(2 if j==0 else 4)+i)%2)] for i in range(4) for j,k in enumerate((a,b))]
def decks(pair,seed):
 # four upgrades on either package, two strikes and one defend removed
 return [0,1,1,2,3,4,5]+[k+100*(i<4) for i,k in enumerate(draft(pair,seed))]
synergy=2
teams=dict(zip(packs,[(0,1,6),(0,1,2),(0,1,3),(0,4,6),(0,3,5),(0,1,6)]))
baseline=(750,300,[24,12,6,54],3)
def test(params,start,count,allpairs=False,hp=74,tempt=False):
 for pair in pairs[:21 if allpairs else 6]:
  results=[duel(pair,i,params,hp,tempt) for i in range(start,start+count)]
  win=sum(x[0] for x in results)
  print('/'.join(dict.fromkeys(pair)),win,round(100*win/count,1),round(statistics.mean(x[1] for x in results),1),sum(x[2]>0 for x in results))
tuned=(430,115,[19,10,4,43],3)
if __name__=='__main__':
 (here/'dist').mkdir(exist_ok=True)
 with (here/'dist'/'神之手-模拟.csv').open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.writer(f)
  w.writerow(['流派','起始种子','次数','调整前74血胜场','调整后74血胜场','调整后60血胜场','调整后74血每次接受城堡胜场','调整后74血进入终局次数'])
  start,count=50000,512
  for pair in pairs:
   wins=[]
   for p,h,t,synergy in [((460,125,[19,10,4,40],2),74,False,0),(tuned,74,False,2),(tuned,60,False,2),(tuned,74,True,2)]:
    results=[duel(pair,i,p,h,t) for i in range(start,start+count)]
    if len(wins)==1:phase=sum(x[2]>0 for x in results)
    wins.append(sum(x[0] for x in results))
   w.writerow(['/'.join(dict.fromkeys(pair)),start,count,*wins,phase])
   print(pair,wins)
