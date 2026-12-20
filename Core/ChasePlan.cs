namespace WhiteHawk;

// A snapshot before a single pursuit. Values exclude modifiers applied by the
// game's damage command (Strength, enemy mitigation, other mod hooks).
internal readonly record struct ChasePlan(
 int LeaderId, int OrdersAfter, int Rank, int DamagePerHit, int SwordBonus,
 int Hits, bool Armored, bool Transformed) {
 public int BaseDamage=>DamagePerHit-SwordBonus;
 public bool AllEnemies=>LeaderId==7&&Transformed;
 public static int CountHits(int rank,bool apostle,int armor,bool awakened)=>
  Flight.Hits(rank,apostle,armor)+(awakened?1:0);

 public static ChasePlan Next(int leaderId,int orders,int sword,int armor,bool awakened,
                               int strength,bool transformed){
  bool apostle=leaderId==7;
  // Only Guts advances the saved order counter, before the attack.
  int after=orders+(apostle?0:1);
  int rank=Flight.Rank(after);
  int hits=CountHits(rank,apostle,armor,awakened);
  int damage=Flight.ChaseDamage(rank,apostle,sword,hits,strength);
  return new(leaderId,after,rank,damage,sword,hits,!apostle&&armor>0,transformed);
 }
}
