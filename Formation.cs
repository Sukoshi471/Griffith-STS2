using MegaCrit.Sts2.Core.Saves.Runs;
namespace WhiteHawk;
public partial class CrimsonEgg {
 [SavedProperty] public int Reserves{get;set;}
 public int Owned=>Dark?(128|Apostles):(1|Recruits);
 public int Team=>Owned&~Reserves&~banished;
 public bool VanguardOnField=>Has(Lead(0));
 public string ReserveNotice=>VanguardOnField?null:HawkText.F($"{Flight.Names[Lead(0)]}在后备 · 无法追击");
 public bool Owns(int id)=>(Owned&(1<<id))!=0;
 public bool Hire(int id){
  if(!Flight.CanHire(Dark,Owned,id,int.MaxValue))return false;
  if(TeamCount>=3)Reserves|=1<<id;
  if(Dark)Apostles|=1<<id;else Recruits|=1<<id;
  return true;
 }
 public bool Change(int id,int replace=-1){
  if(id<0||id>11||!Owns(id))return false;
  if(Has(id)){
   if(TeamCount==1)return false;
   Reserves|=1<<id;
  }else{
   if(TeamCount==3){
    if(replace<0||replace>11||!Has(replace))return false;
    Reserves|=1<<replace;
   }
   Reserves&=~(1<<id);
  }
  return true;
 }
 public void SacrificeBand(){
  Fate=(int)Road.Femto;
  Reserves=0;
  Recruits=0;
 }
}
