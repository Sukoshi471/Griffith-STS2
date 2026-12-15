namespace WhiteHawk;
public enum Road { Hawk,Femto,Defiance }
public static class Flight {
 public static bool Eclipse(int act,int floor,int hp,int max,Road route) =>
  route==Road.Hawk && act>=1 && (act>=2 || floor>=5 || hp*3<=max);
 public static int Rank(int orders)=>orders>=7?2:orders>=3?1:0;
 public static int Strike(int rank,bool apostle,int sword)=>sword+(apostle?4:rank==0?4:rank==1?5:3);
 public static int ChaseDamage(int rank,bool apostle,int sword,int hits,int strength){
  int normal=Strike(rank,apostle,sword);
  if(apostle||rank!=2)return normal;
  // Preserve the previous rank's total including positive strength at whole damage per hit.
  int previous=Strike(1,false,sword)*(hits-1)-Math.Max(0,strength);
  return Math.Max(normal,(previous+hits-1)/hits);
 }
 public static int Hits(int rank,bool apostle,int armor)=>(apostle?2:rank==2?2:1)+(armor>0?1:0);
 public static string[] Names={"格斯","卡思嘉","捷度","比宾","柯尔卡斯","里基特","加斯顿","佐德","古伦贝尔德","洛克斯","欧文","罗刹"};
 public static string[] Traits={"连续两张攻击后追击","格挡牌追加5～7格挡","伏击后抽牌，将手牌最左放回牌顶","其他同伴出击后获得4格挡","弃牌后获得1能量","打能力牌升级最左可升级手牌","打出3种牌名后抽1","连续两张攻击后追击4×2","格挡牌追加8格挡","剑技后获得1点力量","额外抽牌后调兵2","弃牌后获得1能量"};
 public static string[] Tasks=["打出攻击","获得格挡","打出剑技","发动伏击","主动弃牌"];
 static readonly string[] Gifts=["追击全体，击杀恢复行动","回合末以一半格挡伤害全体","第三张及之后的首张攻击剑技追加基础伤害","首次伏击回手，本轮免费","首次弃掉的攻击自动打出"];
 public static readonly string[] Forms=["不死者","炎龙","月光骑士","魔弓","夜幕"];
 public static readonly string[] Brief=["追击全体","格挡反击","剑技回响","伏击回手","弃牌突袭"];
 public static string Requirement(int i)=>Tasks[i-7]+" "+Campaign.Limits[i-7];
 public static string Hint(int i)=>Traits[i]+"。每回合一次。"+(i<7?"":"\n第三幕上阵后，每战累计"+Requirement(i)+"，解放至战斗结束。\n"+Forms[i-7]+" · "+Gifts[i-7]+(i==11?"。调兵不算弃牌。":""));
 public static int Count(int mask)=>System.Numerics.BitOperations.PopCount((uint)mask);
 public static int Cost(int id)=>id>=8?85:65;
 public static bool CanHire(bool dark,int mask,int id,int gold)=>id>=1&&id<12&&id!=7&&dark==(id>=8)&&
  (mask&(1<<id))==0&&gold>=Cost(id);
}

