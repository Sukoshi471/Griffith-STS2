namespace WhiteHawk;
public enum Road { Hawk,Femto,Defiance }
public static class Flight {
 public static bool Eclipse(int act,int floor,int hp,int max,Road route) =>
  route==Road.Hawk && act>=1 && (act>=2 || floor>=5 || hp*3<=max);
 public static int Rank(int orders)=>orders>=7?2:orders>=3?1:0;
 public static int Strike(int rank,bool apostle,int sword)=>sword+(apostle?4:rank==0?4:rank==1?5:3);
 public static int ChaseDamage(int rank,bool apostle,int sword,int hits,int strength){
  // Rank protection is part of the vanguard's innate damage. Apply the
  // entire Dragon Slayer stack per hit AFTER rounding that base, including
  // hits granted by armor and the awakened relic.
  int normal=Strike(rank,apostle,0);
  if(!apostle&&rank==2&&hits>1){
   int previous=Strike(1,false,0)*(hits-1)-Math.Max(0,strength);
   normal=Math.Max(normal,(previous+hits-1)/hits);
  }
  return normal+sword;
 }
 public static int Hits(int rank,bool apostle,int armor)=>(apostle?2:rank==2?2:1)+(armor>0?1:0);
 public static string[] Names=>HawkText.List("Flight.Names",static()=>[HawkText.T("格斯"),HawkText.T("卡思嘉"),HawkText.T("捷度"),HawkText.T("比宾"),HawkText.T("柯尔卡斯"),HawkText.T("里基特"),HawkText.T("加斯顿"),HawkText.T("佐德"),HawkText.T("古伦贝尔德"),HawkText.T("洛克斯"),HawkText.T("欧文"),HawkText.T("罗刹")]);
 public static string[] Traits=>HawkText.List("Flight.Traits",static()=>[HawkText.T("连续两张攻击后追击"),HawkText.T("格挡牌追加5～7格挡，突刺造成3点伤害"),HawkText.T("伏击后投掷飞刀，造成5～7点伤害"),HawkText.T("其他同伴出击后获得4格挡"),(HawkText.Locale=="zhs"?"弃牌或调兵移牌后获得1点能量":HawkText.T("弃牌后获得1能量")),HawkText.T("打能力牌升级最左可升级手牌"),HawkText.T("打出3种牌名后抽1"),HawkText.T("连续两张攻击后追击"),HawkText.T("格挡牌追加8格挡"),HawkText.T("剑技后获得1点力量"),HawkText.T("额外抽牌后调兵2"),(HawkText.Locale=="zhs"?"主动弃牌后获得1点能量":HawkText.T("弃牌后获得1能量"))]);
 public static string[] Tasks=>HawkText.List("Flight.Tasks",static()=>[HawkText.T("打出攻击"),HawkText.T("获得格挡"),HawkText.T("打出剑技"),HawkText.T("发动伏击"),HawkText.T("主动弃牌")]);
 public static string[] Gifts=>HawkText.List("Flight.Gifts",static()=>[HawkText.T("追击全体，击杀恢复行动"),HawkText.T("回合末以一半格挡伤害全体"),HawkText.T("第三张及之后的首张攻击剑技追加基础伤害"),HawkText.T("首次伏击回手，本轮免费"),HawkText.T("首次弃掉的攻击自动打出")]);
 public static string[] Forms=>HawkText.List("Flight.Forms",static()=>[HawkText.T("不死者"),HawkText.T("炎龙"),HawkText.T("月光骑士"),HawkText.T("魔弓"),HawkText.T("夜幕")]);
 public static string[] Brief=>HawkText.List("Flight.Brief",static()=>[HawkText.T("追击全体"),HawkText.T("格挡反击"),HawkText.T("剑技回响"),HawkText.T("伏击回手"),HawkText.T("弃牌突袭")]);
 public static string Requirement(int i)=>Tasks[i-7]+" "+Campaign.Limits[i-7];
 public static string Hint(int i)=>Traits[i]+HawkText.T("。每回合一次。")+(i==4?"\n"+HawkText.T("主动弃牌或将牌从抽牌堆直接移入弃牌堆（含调兵）均可触发。正常出牌、消耗和洗牌不算。"):"")+(i<7?"":HawkText.T("\n第三幕上阵后，每战累计")+Requirement(i)+HawkText.T("，解放至战斗结束。\n")+Forms[i-7]+" · "+Gifts[i-7]+(i==11?HawkText.T("。调兵不算弃牌。"):""));
 public static int Count(int mask)=>System.Numerics.BitOperations.PopCount((uint)mask);
 public static int Cost(int id)=>id>=8?85:65;
 public static bool CanHire(bool dark,int mask,int id,int gold)=>id>=1&&id<12&&id!=7&&dark==(id>=8)&&
  (mask&(1<<id))==0&&gold>=Cost(id);
}

