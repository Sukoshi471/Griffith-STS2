namespace WhiteHawk;
public sealed partial class Motion {
 // The game uses FMOD alongside Godot. Apply the same player settings to
 // direct samples, animation cues, and short hits, including the mute case.
 static float CombatDb(float gain)=>Mathf.LinearToDb(gain);
 static string FoleyKey(int id)=>"HawkFoley"+id;
 static void PrepareFoley(){
  if(audio.ContainsKey(FoleyKey(63)))return;
  foreach(int id in new[]{0,1,2,30,31,40,45,46,47,48,49,50,51,52,53,54,55,56,57,58,59,60,61,62,63}){
   var pcm=FieldAudio.Get(id);
   if(pcm!=null)audio[FoleyKey(id)]=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,Data=pcm};
  }
 }
 void Foley(int id,float db,float skip=0)=>PlayWave(FoleyKey(id),skip,db);
 int lastGutsTake=-1;
 void GutsContact(int hit,bool metal,bool last){
  int take=last?(hit==0?(lastGutsTake+1)%3:2):hit%2;
  if(take==lastGutsTake)take=(take+1)%3;
  lastGutsTake=take;
  Foley((metal?48:45)+take,last?-10:-12);
 }
 // Schedule only air during the existing movement. Never predict an impact.
 int preBladeSerial=-1,preBladeIndex=-1;
 void SteelAir(Track t){
  if(!steelSync||t!=main||t.Style==null||steelNext>=t.Hits||t.Style.Key==31||dead>=0||ending)return;
  if(steelSerial==preBladeSerial&&preBladeIndex==steelNext)return;
  bool broad=t.Style.Key==32&&OwnGuts;
  if(broad&&CourtProof)return;
  float lead=broad?.150f:.094f;
  float remaining=Contact(t,steelNext,false)*t.Duration-(float)(clock-t.Start);
  if(remaining<=.012f||remaining>lead)return;
  preBladeSerial=steelSerial;preBladeIndex=steelNext;
  Foley(broad?2:steelNext%2,broad?-15:-20);
 }
 static int CourtHitSample(int move,int index,ClawSurface surface){
  if(surface==ClawSurface.Miss)return -1;
  if(move==1)return surface==ClawSurface.Guard?60:59;
  if(move!=2)return -1;
  if(surface==ClawSurface.Break)return 55;
  if(surface==ClawSurface.Guard)return 53+index%2;
  return index==5?58:56+index%2;
 }
 double previousCourtAccent=-100;
 void SoundCourtHit(EnemyMark hit){
  int sample=CourtHitSample(hit.move,hit.index,hit.kind);
  if(sample<0)return;
  // Do not stack identical wavefronts if instant mode resolves a burst at once.
  if(hit.index>0&&clock-previousCourtAccent<.045&&hit.kind!=ClawSurface.Break)return;
  previousCourtAccent=clock;
  Foley(sample,hit.move==1?-11:hit.kind==ClawSurface.Break||hit.index==5?-10:-13);
 }
}
