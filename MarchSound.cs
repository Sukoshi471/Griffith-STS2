using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 public static int MarchLeadMs(int key)=>key switch{
  21=>154,36=>142,39=>164,72=>135,16=>157,18=>188,
  65=>177,85=>193,88=>198,_=>0
 };
 static bool MarchCueValid(int key,int cue)=>key==-1
  ?cue is >=0 and <=3
  :(cue is -2 or -1)&&MarchLeadMs(key)>0;
 bool marchAudioFailed;

 internal void MarchSound(int key,int cue){
  if(muted||marchAudioFailed||TestMode.IsOn||!MarchCueValid(key,cue))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   // Guard, Ember, Choice and Bond use separate tags through 34.
   var tag=(key,cue+40);
   if(!guardBank.TryGetValue(tag,out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?30:31)??MarchPcm(key,cue)};
    guardBank.Add(tag,wave);
   }
   int slot=cue<0?0:2;
   for(int i=0;i<guardVoices.Length;i++){
    int j=(slot+i)%guardVoices.Length;
    if(!GodotObject.IsInstanceValid(guardVoices[j])||!guardVoices[j].Playing){slot=j;break;}
   }
   var voice=guardVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=guardVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=wave;
   voice.PitchScale=cue==-1?Rate:1;
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(cue switch{-2=>-17,-1=>-15,2=>-15,_=>-14});
   voice.Play();
  }catch(Exception ex){
   marchAudioFailed=true;
   GD.PushWarning("[Griffith] march audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Keep card identity separate from the actual reward.
 public static byte[] MarchPcm(int key,int cue){
  if(!MarchCueValid(key,cue))return [];
  int ms=cue switch{-2=>86,-1=>MarchLeadMs(key),0=>191,1=>163,2=>132,_=>187};
  const double tau=2*Math.PI;
  static double Cloud(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Ring(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*d*hz)*Math.Exp(-d/decay);
  static double Bell(double d,double hz)=>.6*Ring(d,hz,.064)+.27*Ring(d,hz*1.52,.042)
   +.18*Ring(d,hz*2.81,.032)+.17*Ring(d,hz*2.86,.025);
  static double Step(double d,double hz,double grit)=>d<0?0:
   .73*Math.Sin(tau*(hz*d+.63*(1-Math.Exp(-d/.007))))*Math.Exp(-d/.026)
   +1.31*grit*Math.Exp(-d/.008);
  static double Bloom(double d,double hz)=>d<0?0:
   (1-Math.Exp(-d/.018))*Ring(d,hz,.079);
  double root=key switch{
   21=>246.94,36=>293.66,39=>196,72=>392,16=>440,18=>329.63,
   65=>220,85=>587.33,88=>493.88,_=>294
  };
  int frames=ms*(GuardRate/1000);
  var data=new byte[frames*2];
  uint seed=0x621f9b71u^(uint)((key+1)*3997+(cue+2)*2381);
  double low=0,mid=0,bp=0,lp=0,first=0,second=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.048*(white-low);mid+=.31*(white-mid);
   double dust=mid-low;
   double f=.055+.136*(cue==-1?u:1-u);
   lp+=f*bp;bp+=f*(white-lp-.33*bp);
   double wind=bp+.54*low;
   double y;
   switch(cue){
    case -2:
     y=.53*Bell(t-.004,root)+.64*wind*Cloud(t-.035,.018)
      +.39*Step(t-.043,root*.46,dust);
     break;
    case -1:
     y=.44*wind*Cloud(u-.706,.186);
     y+=key switch{
      // Night column, campfire crackle, masonry, moonlit gallop.
      21=>.73*Step(t-.011,97,dust)+.68*Step(t-.084,119,dust)+.35*Ring(t-.049,root,.065),
      36=>.66*Step(t-.008,316,dust)+.54*Step(t-.026,447,dust)
       +.48*Step(t-.079,211,dust)+.54*wind*Cloud(t-.064,.039),
      39=>.87*Step(t-.023,81,dust)+.71*Bell(t-.041,root)+.51*Step(t-.096,162,dust),
      72=>.63*Step(t-.004,152,dust)+.67*Step(t-.031,123,dust)
       +.74*Step(t-.079,98,dust)+.38*Bell(t-.047,root),
      // Fading dream, city bells, the gates locking together.
      16=>.59*Ring(t-.011,root,.077)+.51*Ring(t-.029,436,.077)+.38*Bloom(t-.054,220),
      18=>.63*Bell(t-.006,root)+.59*Bell(t-.043,493.88)+.62*Bell(t-.081,659.26),
      65=>.71*Step(t-.008,119,dust)+.61*Step(t-.057,87,dust)
       +.73*Bell(t-.085,root)+.39*Ring(t-.092,110,.043),
      // Slow upper partials for the dove; gusts between branches for the tree.
      85=>.77*Bloom(t,root)+.63*Bloom(t-.034,880)+.49*Bloom(t-.071,1174.66),
      _=>.57*wind*(Cloud(u-.25,.119)+Cloud(u-.53,.115))+.67*Bloom(t-.013,246.94)
       +.53*Bloom(t-.068,root)+.46*Ring(t-.118,739.99,.051)
     };
     break;
    case 0:
     // A suspended interval with a delayed echo, unlike immediate energy.
     y=.53*Ring(t,330,.054)+.63*Ring(t-.041,440,.057)
      +.36*Ring(t-.109,440,.049)+.43*wind*Cloud(t-.064,.024);
     break;
    case 1:
     // The rim is caught by the latch rather than ringing out freely.
     y=.83*Bell(t-.005,294)+.67*Step(t-.049,138,dust)+.56*Bell(t-.067,196);
     break;
    case 2:
     // Two short outward snaps for Thorns.
     y=.72*Step(t-.006,289,dust)+.62*Bell(t-.017,661)
      +.68*Step(t-.045,393,dust)+.58*Bell(t-.056,836);
     break;
    default:
     // A soft shell closes around the player when Buffer is actually gained.
     y=.67*Bloom(t,293.66)+.58*Bloom(t-.016,587.33)
      +.51*Bloom(t-.037,880)+.64*wind*Cloud(t-.084,.034);
     break;
   }
   first+=.43*(y-first);second+=.43*(first-second);
   double fade=Math.Min(1,i/29.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(second));
   data[2*i]=unchecked((byte)value);
   data[2*i+1]=unchecked((byte)(value>>8));
  }
  return data;
 }
}
