namespace WhiteHawk;
public partial class CrimsonEgg {
 int renewKey,renewedPortraits;
 ulong renewedUntil;
 internal void RenewHint(int key,int stage){
  if(key is not (5 or 22)||!GodotObject.IsInstanceValid(panel))return;
  int next=stage is 1 or 2?key:0;
  if(next==renewKey)return;
  renewKey=next;
  PaintHud();
 }
 void RenewBorder(Panel box,int slot,Rect2 rect){
  if(!faces[slot].HasMeta("ally"))return;
  int id=faces[slot].GetMeta("ally").AsInt32();
  int preview=renewKey==0?0:ResetTargets(renewKey==22);
  int kind=RenewState(id,preview,Time.GetTicksMsec()<renewedUntil?renewedPortraits:0,Used(id));
  if(kind==0)return;
  var color=new Color(kind==1?"99e9ff":"ffe594");
  box.DrawRect(rect.Grow(1),color,false,2,true);
  if(kind==2)box.DrawLine(rect.Position+new Vector2(7,-4),rect.Position+new Vector2(46,-4),color,2,true);
 }
 public static int RenewState(int id,int preview,int refreshed,bool used){
  if(id is <0 or >=12)return 0;
  return used?(preview>>id)&1:2*((refreshed>>id)&1);
 }
}
public sealed partial class Motion {
 readonly float[] renewSpeed=new float[12];
 readonly bool[] renewAll=new bool[12];
 public static float RenewArrival(bool all,int rank)=>.23f+Math.Clamp(rank,0,2)*(all?.061f:.046f);
 float RenewAge(int id)=>(float)(clock-resetStamps[id])*renewSpeed[id]-.23f;
 void RenewHints(){
  if(!WickVisible||wickKey is not (5 or 22)||heldBond==null)return;
  float age=(float)(clock-wickAt);
  float a=WickHeat/.6f;
  if(wickStage==3)a*=1-Ease((age-.22f)/.33f);
  if(a<=.001f)return;
  int mask=heldBond.BondMask(wickKey)&fieldMask;
  for(int id=0;id<12;id++){
   if((mask&(1<<id))==0)continue;
   RenewPennon(id,FieldSlot(fieldMask,id),wickKey==22,wickStage is 0 or 3?.22f:age,a);
  }
 }
}
