using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int GuardRate=32000;
 static readonly Dictionary<(int key,int cue),AudioStreamWav> guardBank=new();
 readonly AudioStreamPlayer[] guardVoices=new AudioStreamPlayer[4];
 bool guardAudioFailed;
 ulong guardWallUntil;

 public static int GuardLeadMs(int key)=>key switch{
  1=>128,2=>156,7=>178,10=>139,13=>149,20=>109,34=>122,49=>185,_=>0
 };
 static bool GuardCueValid(int key,int cue)=>cue switch{
  >=-2 and <=1=>GuardLeadMs(key)>0,
  2 or 3=>key==-1,
  4=>key is 1 or 36 or 73 or 3 or 66 or 6 or 13 or 29 or 46 or 71,
  _=>false
 };
 internal void GuardSound(int key,int cue){
  if(muted||guardAudioFailed||TestMode.IsOn||!GuardCueValid(key,cue))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   // X-cost blocks can all be awarded in one mix buffer. Keep the first
   // block audible without gating the companion shield or the next play.
   if(key==10){
    if(cue==-1)guardWallUntil=0;
    if(cue==0){
     ulong now=Godot.Time.GetTicksMsec();
     if(now<guardWallUntil)return;
     guardWallUntil=now+36;
    }
   }
   if(!guardBank.TryGetValue((key,cue),out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?5:38)??GuardPcm(key,cue)};
    guardBank.Add((key,cue),clip);
   }
   // A trap may trigger while the troop signal and a block still ring.
   int slot=cue switch{<0=>0,0=>1,4=>3,_=>2};
   var voice=guardVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=guardVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=clip;
   voice.PitchScale=cue==-1?Rate:1;
   float db=cue switch{-2=>-17,-1=>-15,0=>-13,1=>-15,4=>-14,_=>-16};
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+db;
   voice.Play();
  }catch(Exception ex){
   guardAudioFailed=true;
   GD.PushWarning("[Griffith] guard audio unavailable: "+ex.Message);
  }
 }

 // Pure S16LE mono. The troop signal reports a result once, independently
 // of how many cards moved. The ambush motif starts only on resolution.
 public static byte[] GuardPcm(int key,int cue){
  if(!GuardCueValid(key,cue))return [];
  int ms=cue switch{-2=>87,-1=>GuardLeadMs(key),0=>145,1=>159,2=>102,3=>148,_=>137};
  int frames=ms*(GuardRate/1000);
  var data=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Puff(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Tap(double d,double hz,double decay)=>d<0?0:
   Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Rim(double d,double hz)=>.59*Tap(d,hz,.044)+.31*Tap(d,hz*1.61,.033)
   +.22*Tap(d,hz*2.42,.022)+.18*Tap(d,hz*2.48,.019);
  static double RingBack(double t,double hz)=>Tap(t,hz*.5,.041)+.42*Tap(t,hz*1.49,.036);
  static double Knock(double d,double hz,double dust)=>d<0?0:
   .75*Math.Sin(tau*(hz*d+.54*(1-Math.Exp(-d/.005))))*Math.Exp(-d/.023)
   +1.38*dust*Math.Exp(-d/.008);
  double root=key switch{
   1=>349,2=>294,7=>440,10=>247,13=>392,20=>494,34=>370,49=>330,
   36=>311,73=>220,3=>415,66=>262,6=>466,29=>277,46=>233,71=>523,_=>294
  };
  uint seed=0x51a3b10du^(uint)((key+1)*659+(cue+2)*3191);
  double low=0,mid=0,res=0,vel=0,first=0,second=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.053*(n-low);mid+=.31*(n-mid);
   double cloth=mid-low;
   double f=.059+.131*(cue==-1?u:1-u);
   res+=f*vel;vel+=f*(n-res-.37*vel);
   double wind=vel+.48*low;
   double y;
   switch(cue){
    case -2: // Glove tightens on the strap.
     y=.64*cloth*Puff(t-.019,.014)+.46*Rim(t-.026,root*1.41)+.43*Knock(t-.006,root*.45,low);
     break;
    case -1:
     y=.56*wind*Puff(u-.73,.214);
     y+=key switch{
      1=>.48*Rim(t-.014,root)+.62*cloth*Puff(u-.48,.115),
      2=>.55*Knock(t-.011,107,cloth)+.61*Knock(t-.065,136,cloth),
      7=>.61*wind*Puff(u-.32,.19)+.31*Tap(t-.049,root,.059),
      10=>.54*Rim(t-.017,root)+.49*Rim(t-.054,root*1.5),
      13=>.78*cloth*Puff(u-.25,.183)+.52*Knock(t-.047,121,cloth),
      20=>.68*wind*Puff(u-.24,.148)+.45*Tap(t-.032,root,.028),
      34=>.57*Knock(t-.008,179,cloth)+.67*cloth*Puff(u-.59,.171),
      _=>.59*Knock(t-.01,95,low)+.55*Knock(t-.089,104,low)
       +.7*cloth*(Puff(u-.22,.131)+Puff(u-.64,.138))
     };
     break;
    case 0: // Braced leather and a muted shield rim.
     y=Knock(t,root*.34,cloth)+.71*Rim(t,root)+.49*wind*Puff(t-.02,.021)
      +.28*RingBack(t-.031,root);
     break;
    case 1: // The overlapping guard answers a fifth above the first rim.
     y=.67*Knock(t,root*.45,cloth)+.51*Rim(t,root)
      +.69*Rim(t-.039,root*1.5)+.35*Tap(t-.053,root*2,.049);
     break;
    case 2:case 3:
     // Paper fans out and folds back. Only a new ambush adds the upstroke.
     y=(.91*cloth+.61*wind)*(Puff(t-.021,.013)+Puff(t-.054,.017))
      +.58*Knock(t-.016,173,cloth);
     if(cue==3)y+=.53*Tap(t-.039,392,.037)+.61*Tap(t-.074,587,.042);
     break;
    default:
     // Reverse the upstroke on springing a trap. Keep the effect's own
     // register: guard, debuff, ally signal, draw or direct attack.
     y=.65*Tap(t,587,.027)+.61*Tap(t-.022,392,.047)+.66*wind*Puff(t-.031,.023);
     y+=key switch{
      1 or 36 or 73=>.63*Rim(t-.039,root)+.57*Knock(t-.038,root*.4,cloth),
      6 or 29=>.67*cloth*Puff(t-.059,.029)+.54*Tap(t-.046,root,.039),
      13=>.52*Rim(t-.045,root*1.5)+.42*Rim(t-.073,root),
      71=>.78*cloth*(Puff(t-.065,.015)+Puff(t-.09,.014))+.54*Tap(t-.043,root,.038),
      _=>.79*Knock(t-.034,root*.45,cloth)+.49*Rim(t-.037,root)
     };
     break;
   }
   // Roll off the broadband noise before the nonlinear output stage.
   first+=.42*(y-first);second+=.42*(first-second);
   double fade=Math.Min(1,i/32.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(second));
   data[2*i]=unchecked((byte)value);
   data[2*i+1]=unchecked((byte)(value>>8));
  }
  return data;
 }
}
