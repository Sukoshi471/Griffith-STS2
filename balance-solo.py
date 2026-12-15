"""Reproducible solo offensive ceiling, not game win probability.
base/plus use the original Rift with updated ambushes. oldTrap retains preview.1 ambush rules. two upgrades only 11 & 30.
third/twoThird apply the candidate Rift rule to plus/two, respectively.
draw1 caps both zero-cost draws, first11/30 limits the extra draw to once per turn. Fixed order heuristic, free ambush clicked
after play. One veteran Guts, 3 energy, no relic upgrades/potions/route buffs.
third models v0.7.3. armor2 tests +1 strength. current uses the new upgraded sword.
X cards consume remaining energy after powers and combos, no Chemical X.
Measures incoming HP needed if allowed to keep fighting after death.
"""
from pathlib import Path
from statistics import median
import json, random, re, csv
root=Path(__file__).resolve().parent
cards=json.loads((root/'deck.json').read_text(encoding='utf-8-sig'))
src=(root/'Encounters.cs').read_text(encoding='utf8')
bosses=[]
for n,h,raw in re.findall(r'BossName=>"([^"]+)";\s+public override int MinInitialHp=>(\d+);\s+protected override .*?Pattern=>\[(.*?)\]',src):
    bosses.append((n,int(h),[(int(a),int(b)) for a,b in re.findall(r'",(\d+),(\d+)\)',raw)]))
assert [len(x[2]) for x in bosses]==[3,4,4]
decks={
 'control':[0,0,0,1,1,1,2,3,12,7],
 'blades':[0,1,1,2,3,11,28,30,31,55],
 'armor':[0,1,1,2,3,11,30,31,52,76],
 'ambush':[0,1,1,2,3,5,7,66,71,86],
 'armorX':[0,1,10,2,3,11,30,58,52,76],
 'burnX':[0,1,10,2,3,5,7,66,83,86],
 'trimmed':[3,11,28,30,31,55],
}
swords={0,3,11,28,30,31}
mills={2:3,7:2,12:3,66:2}
traps={1,3,66,71}
def fight(deck,up,seed,stage,mode='plus'):
    rng=random.Random(seed)
    _,hp,pattern=bosses[stage]
    pile=list(range(len(deck))); rng.shuffle(pile)
    hand=[]; discard=[]; powers={}
    board=loss=maxplays=total_traps=burned=0
    def draw(n):
        for _ in range(n):
            if len(hand)>=10:return
            if not pile:
                if not discard:return
                rng.shuffle(discard);pile.extend(discard);discard.clear()
            hand.append(pile.pop())
    def val(k,field='normal'):
        return cards[k][{'normal':'plus','cost':'costPlus','bonus':'bonusPlus','trap':'trapPlus'}[field] if up and (mode not in ('two','twoThird') or k in (11,30)) else field]
    def chase():
        nonlocal dmg,acted
        dmg+=(3+powers.get(52,0)+strength)*(2+int(76 in powers))
        acted=True
    for turn in range(60):
        incoming,shield=pattern[turn%len(pattern)]
        incoming+=(turn//len(pattern))*(3 if stage==0 else 2)
        used=acted=danced=fired=False
        registered=set(); seen=set(); chain=[]; draw(5)
        energy=3; dmg=block=streak=attacks=plays=0
        strength=powers.get(76,0)
        def priority(i):
            k=deck[i]
            if k==10:return 45 if incoming>block else -1
            if k in (58,83):return 58 if energy else 2
            if k in (52,55,76,86):return 120
            if k==3 and chain and chain[-1]!=3:return 110
            if k==11 and chain and chain[-1]!=11:return 103
            if k==30:return 99
            if k==28 and chain and chain[-1]!=28:return 95
            if k==5:return 89 if used else 1
            if k==71:return 92 if acted else 4
            if k==31:return 82 if used else 40
            return {0:54,1:6,2:12,3:50,7:26,11:19,12:44,28:47,66:52}[k]
        while plays<100:
            choice=max((i for i in hand if (deck[i] in (10,58,83) or val(deck[i],'cost')<=energy)),key=priority,default=None)
            if choice is None:break
            hand.remove(choice);plays+=1
            k=deck[choice];x=energy if k in (10,58,83) else 0
            energy-=x if k in (10,58,83) else val(k,'cost')
            assert energy>=0
            n=val(k);bonus=val(k,'bonus')
            link=chain and chain[-1]!=k
            if cards[k]['type']=='Attack':
                hits=(3 if used else 2) if k==31 else (3 if acted else 1) if k==71 else 1
                if k==58:hits=2*x+int(acted)
                if k==83:hits=x+min(8,burned)
                dmg+=(n+strength)*hits
            elif cards[k]['type']=='Power':
                if k==76 and mode=='armor2':n+=1
                if k==52 and mode!='current' and n>2:n=3
                powers[k]=n
                if k==76:strength=n
                if k==52:chase()
            elif k==10:block+=x*n+3*int(acted)
            elif k!=5:block+=n
            waiting=[]
            for _ in range(n if k==5 else mills.get(k,0)):
                if not pile:break
                i=pile.pop();discard.append(i)
                if deck[i] in traps and i not in registered:
                    registered.add(i);waiting.append(deck[i])
            if k==5:used=False;burned+=1
            if k==3 and link:energy+=1
            if k==7 or (k in (11,28) and link) or k==30:
                limited=mode in ('third','twoThird','armor2','current') and k==11 and (len(chain)<2 or k in chain[-2:]) or mode=='draw1' and k in (11,30) or mode=='first'+str(k) and k in seen
                draw(1 if limited else bonus)
                seen.add(k)
            if k==30 and hand:
                tossed=min(hand,key=priority);hand.remove(tossed);discard.append(tossed)
            if k in swords:
                if k in chain:chain=chain[chain.index(k)+1:]
                chain=(chain+[k])[-3:]
                if len(chain)==3 and not danced:
                    danced=True
                    if 55 in powers:energy+=1;draw(powers[55])
            else:chain.clear()
            if cards[k]['type']=='Attack':
                attacks+=1;streak+=1
                if streak>=2 and not used:chase();used=True
                if attacks==3 and 76 in powers:chase()
            else:streak=0
            if k!=5 and cards[k]['type']!='Power':discard.append(choice)
            for trap in waiting:
                total_traps+=1
                amount=cards[trap]['trap'] if mode=='oldTrap' and trap!=71 else val(trap,'trap')
                if trap==1:block+=amount
                elif trap==71:draw(val(71,'bonus'))
                else:dmg+=amount
                if trap!=1 and mode!='oldTrap':
                    attacks+=1;streak+=1
                    if streak>=2 and not used:chase();used=True
                    if attacks==3 and 76 in powers:chase()
                if not fired and 86 in powers:energy+=1;draw(powers[86])
                fired=True
            if dmg>=hp+board:break
        assert plays<100
        maxplays=max(plays,maxplays)
        hp-=max(0,dmg-board)
        if hp<=0:return turn+1,loss,maxplays,total_traps
        loss+=max(0,incoming-block);board=shield
        discard.extend(hand);hand.clear()
        assert sorted(hand+pile+discard)==[i for i,k in enumerate(deck) if k not in powers and (k!=5 or i in pile+discard)]
    raise ValueError((deck,mode,seed,stage,'turn cap'))
def report():
    rows=[]
    for stage in range(3):
        for name,deck in decks.items():
            modes=['base','plus']
            if 76 in deck:modes+=['armor2','current']
            if name=='ambush':modes+=['oldTrap']
            if name=='armorX':modes+=['third']
            elif 11 in deck:modes+=['two','draw1','first30','first11','third','twoThird']
            for mode in modes:
                runs=[fight(deck,mode!='base',seed,stage,mode) for seed in range(256)]
                ts,loss,peak,traps=zip(*runs)
                rows.append((stage+1,name,mode,median(ts),median(loss),sorted(peak)[243],median(traps),sum(t==1 for t in ts)))
    with (root/'balance-solo.csv').open('w',encoding='utf8',newline='') as f:
        out=csv.writer(f,lineterminator='\n')
        out.writerow(['act','deck','mode','turns_med','hp_lost_med','peak_cards_p95','ambush_med','turn1_kills_of_256'])
        out.writerows(rows)
    print(len(rows)*256,'runs')
if __name__=='__main__':report()
