using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // The long opening can overlap a draw, a troop signal and the choice UI.
 // Give it one voice on the combat canvas; short responses share Guard.
 AudioStreamPlayer omenOpening;
 bool omenAudioFailed;
 internal void OmenSound(int cue){
  if(cue is <0 or >9||muted||omenAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool opening=cue<=2;
   int slot=cue switch{4=>0,5 or 6=>1,9=>2,_=>3};
   if(!opening){
    bool idle=false;
    for(int i=0;i<guardVoices.Length;i++){
     int j=(slot+i)%guardVoices.Length;
     if(!GodotObject.IsInstanceValid(guardVoices[j])||!guardVoices[j].Playing){
      slot=j;idle=true;break;
     }
    }
    if(!idle&&cue is 3 or 7 or 8)return;
   }
   var tag=(-1,60+cue);
   if(!guardBank.TryGetValue(tag,out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?1:6)??OmenPcm(cue)};
    guardBank.Add(tag,wave);
   }
   var voice=opening?omenOpening:guardVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=new AudioStreamPlayer{MaxPolyphony=1};
    if(opening)omenOpening=voice;else guardVoices[slot]=voice;
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=wave;
   voice.PitchScale=1; // The palm contact and all omen markers use real seconds.
   float db=cue switch{0 or 1 or 2=>-12,3=>-25,7 or 8=>-21,4=>-17,_=>-15};
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+db;
   voice.Play();
  }catch(Exception ex){
   omenAudioFailed=true;
   GD.PushWarning("[Griffith] omen audio unavailable: "+ex.Message);
  }
 }

 // Deterministic mono S16LE. A normal X-cost draw has no free-card chime.
 public static byte[] OmenPcm(int cue){
  int ms=cue switch{
   0=>1120,1 or 2=>1060,3=>358,4=>248,5 or 6=>566,
   7 or 8=>147,9=>311,_=>0
  };
  if(ms==0)return [];
  const double tau=Math.PI*2;
  static double Swell(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Bell(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Fall(double d,double hz,double bend,double decay)=>
   d<0?0:Math.Sin(tau*(d*hz+bend*(1-Math.Exp(-d/.012))))*Math.Exp(-d/decay);
  static double Rim(double d,double hz)=>.59*Bell(d,hz,.09)+.33*Bell(d,hz*1.61,.062)
   +.23*Bell(d,hz*2.67,.032)+.19*Bell(d,hz*2.71,.029);
  static double Knock(double d,double hz,double grit)=>
   d<0?0:.77*Fall(d,hz,1.31,.038)+1.27*grit*Math.Exp(-d/.008);
  static double Latch(double d,double hz,double grit)=>Knock(d,hz*.34,grit)+.83*Rim(d,hz);
  static double Spark(double d,double hz)=>.54*Bell(d,hz,.071)+.39*Bell(d-.019,hz*1.5,.061);
  int frames=ms*(GuardRate/1000);
  byte[] pcm=new byte[frames*2];
  // Share the initial sounds for one/two energy and for both draw outcomes.
  int family=cue switch{2=>1,6=>5,_=>cue};
  uint seed=0x37ac21d1u^(uint)(family*7517);
  double bass=0,mid=0,lp=0,bp=0,first=0,second=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   bass+=.044*(n-bass);mid+=.32*(n-mid);
   double dust=mid-bass;
   double f=.057+.151*Swell(t-(cue<3?.21:.104),cue<3?.18:.096);
   lp+=f*bp;bp+=f*(n-lp-.34*bp);
   double wind=bp+.52*bass,paper=.73*wind+.67*dust+.24*(n-mid);
   double y;
   switch(cue){
    case 0: // Torn banner, overlapping shields and the central gold arc.
     y=(.78*wind+.44*dust)*Swell(t-.129,.069)
      +.53*Latch(t-.19,377,dust)+.54*Latch(t-.263,318,dust)
      +.59*Latch(t-.337,419,dust)+.62*Latch(t-.404,287,dust)
      +.98*Latch(t-.47,221,dust)+.67*Fall(t-.47,69,2.51,.116)
      +.41*Bell(t-.505,293.66,.221)+.3*Bell(t-.563,440,.216)
      +.27*Bell(t-.622,587.33,.178)+.31*wind*Swell(t-.741,.137);
     break;
    case 1:case 2:
     // The wing peaks at 270 ms. Fall silent before the 460 ms slap.
     double wing=(.83*wind+.47*dust)*Swell(t-.195,.069)
      +.86*Fall(t-.27,61,3.04,.056)+.57*Rim(t-.27,273);
     y=wing*Math.Clamp((.405-t)/.053,0,1);
     if(t>=.54)y+=.49*wind*Swell(t-.637,.057)+Spark(t-.79,392);
     if(cue==2&&t>=.62)y+=.38*dust*Swell(t-.723,.054)+Spark(t-.87,523.25);
     break;
    case 3: // A soft indication only, finished before the palm arrives.
     y=.39*wind*Swell(t-.104,.043)+.51*Bell(t-.235,392,.042)
      +.36*Bell(t-.29,587.33,.031);
     break;
    case 4:
     y=.82*paper*(Swell(t-.069,.019)+Swell(t-.11,.021)+Swell(t-.149,.019))
      +.48*Knock(t-.11,169,dust);
     break;
    case 5:case 6:
     y=.69*paper*Swell(t-.097,.052)+.69*Knock(t-.21,136,dust)
      +.76*paper*Swell(t-.369,.037)+.81*Knock(t-.42,181,dust);
     if(cue==5)y+=.79*Spark(t-.21,440)+.56*Bell(t-.42,660,.057);
     break;
    case 7:case 8:
     y=.39*paper*Swell(t-.047,.017)+.69*Rim(t-.08,cue==7?293.66:369.99);
     break;
    default: // Third link: the preceding notes return under the flag.
     y=.71*wind*Swell(t-.109,.041)+.79*Latch(t-.15,440,dust)
      +.41*Bell(t-.15,293.66,.073)+.34*Bell(t-.162,369.99,.066);
     break;
   }
   first+=.45*(y-first);second+=.45*(first-second);
   double fade=Math.Min(1,i/38.0)*Math.Min(1,(frames-1-i)/(cue<=2?2112.0:448.0));
   short sample=(short)(22200*fade*Math.Tanh(second));
   pcm[2*i]=unchecked((byte)sample);
   pcm[2*i+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
