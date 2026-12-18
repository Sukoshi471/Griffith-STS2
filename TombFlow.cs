namespace WhiteHawk;
public sealed partial class Motion {
 double tombAt=-80;
 float tombTempo=1;
 bool tombSoundPending;
 public static float TombDelay(int cue)=>cue switch{2=>.146f,3 or 4=>.078f,5=>.20f,_=>0};
 int tombCue=-1,dungeonCards;
 public static int TombBranch(bool burned,bool energy,bool chase)=>!burned?-1:chase?2:energy?1:0;
 public static int DungeonBranch(bool burned,int draws)=>draws>0?(burned?4:5):burned?3:-1;
 bool TombMoving=>tombCue>=0&&(clock-tombAt)*tombTempo<(tombCue<3?.8:.82);
 internal static void TombReceipt(Creature actor,int cue,int cards=0)=>Try(actor,m=>m.TombStamp(cue,cards));
 void TombStamp(int cue,int cards=0){
  if(dead>=0||form>=3||cue is <0 or >5)return;
  tombCue=cue;tombAt=clock;tombTempo=BandTempo;
  dungeonCards=Math.Clamp(cards,0,10);next=0;
  tombSoundPending=TombDelay(cue)>0;
  if(!tombSoundPending)TombTone(cue);
 }
 void PaintTomb(){
  if(!TombMoving)return;
  float t=(float)(clock-tombAt)*tombTempo;
  if(tombSoundPending&&t>=TombDelay(tombCue)){
   tombSoundPending=false;
   if(t<TombDelay(tombCue)+.16f)TombTone(tombCue);
  }
  if(tombCue<3)TombInk(tombCue,t);
  else DungeonInk(tombCue!=5,dungeonCards,t);
 }
}
