using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 public static int BondLeadMs(int key)=>key switch{
  5=>129,22=>178,15=>147,17=>164,25=>158,42=>174,67=>142,
  9=>121,47=>135,62=>155,69=>190,_=>0
 };
 static bool BondCueValid(int key,int cue)=>key==-1
  ?cue is >=0 and <=4
  :(cue is -2 or -1)&&BondLeadMs(key)>0;
 bool bondAudioFailed;
 ulong bondDrawUntil;

 internal void BondSound(int key,int cue){
  if(muted||bondAudioFailed||TestMode.IsOn||!BondCueValid(key,cue))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   // Several allies can draw in one update. Let a single fan of cards
   // ring through, but never suppress the energy or vanguard cue.
   if(cue==3){
    ulong now=Godot.Time.GetTicksMsec();
    if(now<bondDrawUntil)return;
    bondDrawUntil=now+52;
   }
   // Bank lanes: Guard -2..4, Ember 8..11, Choice 18..25, Bond 28..34.
   var tag=(key,cue+30);
   if(!guardBank.TryGetValue(tag,out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?4:5)??BondPcm(key,cue)};
    guardBank.Add(tag,wave);
   }
   int slot=cue switch{<0=>0,2=>1,4=>3,_=>2};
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
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(cue switch{-2=>-17,-1=>-15,2=>-16,_=>-14});
   voice.Play();
  }catch(Exception ex){
   bondAudioFailed=true;
   GD.PushWarning("[Griffith] bond audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Keep card identity separate from the actual reward.
 public static byte[] BondPcm(int key,int cue){
  if(!BondCueValid(key,cue))return [];
  int ms=cue switch{
   -2=>86,-1=>BondLeadMs(key),0=>131,1=>194,2=>119,3=>124,_=>166
  };
  const double tau=Math.PI*2;
  static double Gust(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Tap(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Guard(double d,double hz)=>.59*Tap(d,hz,.049)+.34*Tap(d,hz*1.71,.031)
   +.21*Tap(d,hz*2.63,.022)+.16*Tap(d,hz*2.68,.018);
  static double Step(double d,double hz,double grit)=>d<0?0:
   .73*Math.Sin(tau*(d*hz+.71*(1-Math.Exp(-d/.006))))*Math.Exp(-d/.024)
   +1.33*grit*Math.Exp(-d/.008);
  static double Call(double d,double hz)=>d<0?0:
   (.75*Tap(d,hz,.054)+.23*Tap(d,hz*2,.031)+.17*Tap(d,hz*3,.023))*(1-Math.Exp(-d/.004));
  double hz=key switch{
   5=>392,22=>523.25,15=>349.23,17=>440,25=>293.66,42=>247,67=>330,
   9=>262,47=>494,62=>370,69=>220,_=>294
  };
  int frames=ms*(GuardRate/1000);
  var pcm=new byte[frames*2];
  uint seed=0x7321e2abu^(uint)((key+1)*1531+(cue+2)*1061);
  double low=0,mid=0,lp=0,bp=0,a=0,b=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.05*(n-low);mid+=.31*(n-mid);
   double cloth=mid-low,grit=n-mid;
   double f=.054+.162*(cue==-1?u:1-u);
   lp+=f*bp;bp+=f*(n-lp-.35*bp);
   double wind=bp+.48*low;
   double y;
   switch(cue){
    case -2:
     y=.56*Guard(t-.007,hz)+.67*wind*Gust(t-.032,.016)
      +.44*Step(t-.041,hz*.39,cloth);
     break;
    case -1:
     y=.44*wind*Gust(u-.72,.189);
     y+=key switch{
      // Fall in, unfurl the standard, plant it on the battlement.
      5=>.67*Step(t-.008,137,cloth)+.71*Step(t-.054,108,cloth)+.47*Guard(t-.062,hz),
      22=>.72*(wind+.47*cloth)*(Gust(u-.244,.115)+Gust(u-.58,.143))+.38*Call(t-.041,hz),
      15=>.72*cloth*Gust(u-.23,.17)+.86*Step(t-.067,114,low)+.51*Guard(t-.073,hz),
      // A close pair of strings, joined guards, the standard rising again.
      17=>.53*Tap(t-.01,hz,.082)+.49*Tap(t-.039,444,.079)+.38*Tap(t-.064,220,.061),
      25=>.66*Guard(t-.009,hz)+.69*Guard(t-.054,hz*1.5)+.62*Step(t-.058,104,cloth),
      42=>.77*Step(t-.018,103,cloth)+.59*Guard(t-.043,hz)+.68*wind*Gust(u-.611,.156),
      67=>.67*Step(t-.009,136,cloth)+.73*Step(t-.059,108,cloth)+.48*Step(t-.092,173,cloth),
      // Fire crackle, a quiet request, stone echoes, rain under an overhang.
      9=>.61*Step(t-.006,226,grit)+.51*Step(t-.038,389,grit)+.54*Tap(t-.046,hz,.051),
      47=>.56*Tap(t-.014,hz,.063)+.48*Tap(t-.064,hz*.75,.044)+.48*cloth*Gust(u-.25,.176),
      62=>.71*Step(t-.006,171,cloth)+.52*Step(t-.049,139,cloth)
       +.35*Step(t-.089,106,cloth)+.39*Tap(t-.052,hz,.057),
      _=>.58*cloth*Gust(u-.484,.34)+.58*Step(t-.02,487,low)
       +.49*Step(t-.051,713,low)+.62*Step(t-.103,352,low)+.39*Tap(t-.09,hz,.064)
     };
     break;
    case 0:case 1:
     // Same initial call. A wider formation answers in two staggered voices.
     y=Call(t,392)+.58*Call(t-.034,523.25);
     if(cue==1)y+=.86*Call(t-.068,587.33)+.73*Call(t-.099,784);
     break;
    case 2:
     // A handoff, not a second weapon impact.
     y=.83*wind*Gust(t-.04,.023)+.59*Guard(t-.055,392)+.48*Tap(t-.021,196,.042);
     break;
    case 3:
     y=(.67*wind+.68*cloth+.28*grit)*(Gust(t-.022,.012)+Gust(t-.057,.021))
      +.58*Step(t-.067,168,cloth);
     break;
    default:
     y=.57*Tap(t,330,.054)+.61*Tap(t-.032,495,.057)
      +.48*Tap(t-.061,660,.053)+.37*wind*Gust(t-.046,.025);
     break;
   }
   a+=.43*(y-a);b+=.43*(a-b);
   double fade=Math.Min(1,i/29.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(b));
   pcm[2*i]=unchecked((byte)value);
   pcm[2*i+1]=unchecked((byte)(value>>8));
  }
  return pcm;
 }
}
