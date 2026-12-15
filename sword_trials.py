from hill_sim import *
from math import sqrt
cases=[
 ('原策略',{}),('关反弹但保留原排序',dict(mirror=False)),('关反弹并正常出牌',dict(mirror=False,aware=False)),
 ('反弹开启但不避让',dict(aware=False)),('仅取消疫鼠',dict(plague=0)),('每次仅1鼠',dict(plague=1)),('仅调整出牌',dict(order=True)),
 ('格斯卡思嘉比宾',dict(crew=(0,1,3))),('格斯卡思嘉捷度',dict(crew=(0,1,2))),('格斯卡思嘉里基特',dict(crew=(0,1,5))),
 ('删鹰击和列阵',dict(trim=True)),('大剑换裂隙',dict(swap=(89,11))),('大剑换先登',dict(swap=(89,28))),
 ('大剑换刀背',dict(swap=(89,29))),('大剑换白马疾驰',dict(swap=(89,30))),('大剑换鹰爪',dict(swap=(89,31))),
 ('大剑换穿插',dict(swap=(89,35))),('大剑换裂隙并精简',dict(trim=True,swap=(89,11))),
 ('剑技消耗',dict(mix='消耗')),('剑技伏击',dict(mix='伏击')),('剑技追击',dict(mix='追击')),('剑技指挥',dict(mix='指挥')),('剑技弃牌',dict(mix='弃牌'))]
def run(args):
 hp,case,start,n=args
 title,opts=case
 opts=opts.copy()
 p=(*tuned[:3],opts.pop('plague',3))
 pair=('剑技',opts.pop('mix','剑技'))
 return [duel(pair,i,p,hp,**opts) for i in range(start,start+n)]
if __name__=='__main__':
 n=2048;start=83000
 filename='剑技复测.csv'
 if '--verify' in sys.argv:
  start=150000
  filename='剑技独立复核.csv'
  cases=[cases[0],('旧模拟器',dict(legacy=True)),cases[1],cases[2],('仅改反弹排序',dict(order='mirror')),('仅改连携排序',dict(order='combo')),cases[6],('仅降低大剑优先级',dict(priority=41)),('每次2鼠',dict(plague=2)),cases[4],cases[14],('保留大剑刀背换白马',dict(swap=(29,30))),('保留大剑鹰爪换白马',dict(swap=(31,30))),cases[11],cases[18]]
 else:
  cases=[(name,dict(opts,legacy=True)) for name,opts in cases]
 with ProcessPoolExecutor(max_workers=4) as pool, (here/'dist'/filename).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.writer(f)
  w.writerow(['初始生命','条件','起始种子','局数','胜场','胜率%','净胜率差百分点','配对差95%半宽','转胜','转负','首阶段失败','终局失败','平均回合'])
  for hp in [74,60]:
   for idx,r in enumerate(pool.map(run,[(hp,c,start,n) for c in cases])):
    if not idx:base=r
    d=[a[0]-b[0] for a,b in zip(r,base)]
    win=sum(x[0] for x in r)
    early=sum(not x[0] and not x[2] for x in r)
    row=[hp,cases[idx][0],start,n,win,round(100*win/n,2),round(100*sum(d)/n,2),round(196*statistics.stdev(d)/sqrt(n),2),d.count(1),d.count(-1),early,n-win-early,round(statistics.mean(x[1] for x in r),2)]
    w.writerow(row);f.flush()
    print(*row,flush=True)
