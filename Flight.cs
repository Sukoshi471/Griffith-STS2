namespace WhiteHawk;
public enum Road { Hawk,Femto,Defiance }
public static class Flight {
 public static bool Eclipse(int act,int floor,int hp,int max,Road route) =>
  route==Road.Hawk && act>=1 && (act>=2 || floor>=5 || hp*3<=max);
 public static int Rank(int orders)=>orders>=7?2:orders>=3?1:0;
 public static int Strike(int rank,bool apostle,int sword)=>sword+(apostle?11:rank==0?12:rank==1?8:7);
 public static int Hits(int rank,bool apostle,int armor)=>(apostle?3:rank+1)+(armor>0?1:0);
 public static string[] Names={"格斯","卡思嘉","捷度","比宾","柯尔卡斯","里基特","加斯顿","佐德","古伦贝尔德","洛克斯","欧文","罗刹"};
 public static string[] Traits={"首攻追击，逐段享受力量","首张格挡牌追加10～16格挡","首次额外抽牌再抽1～2张","首攻获10格挡","首次弃牌获得1能量","每战首轮获得2力量","首次格挡牌抽2张","首攻追击11×3","首张格挡牌追加22格挡","首攻获得2力量","首次额外抽牌再抽3张","首次弃牌获得2能量"};
 public static int Count(int mask)=>System.Numerics.BitOperations.PopCount((uint)mask);
 public static int Cost(int id)=>id>=8?85:65;
 public static bool CanHire(bool dark,int mask,int id,int gold)=>id>=1&&id<12&&id!=7&&dark==(id>=8)&&
  Count(mask)<3&&(mask&(1<<id))==0&&gold>=Cost(id);
}

