using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public static partial class FateInk {
 const int FateRate=32000;
 static readonly AudioStreamWav[] pageWaves=new AudioStreamWav[5];

 // The event owns the player. No combat object, persistent audio node,
 // await or callbacks into the page are needed when the room goes away.
 internal static void Sound(Node parent,int page){
  if(TestMode.IsOn||!GodotObject.IsInstanceValid(parent))return;
  try{
   if(!parent.IsInsideTree()||parent.IsQueuedForDeletion())return;
   var voice=parent.GetNodeOrNull<AudioStreamPlayer>("HawkEclipseVoice");
   voice?.Stop();
   if(page is <1 or >5)return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   var clip=pageWaves[page-1]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=FateRate,
    Stereo=false,Data=FieldAudio.Get(page==1?2:5)??FatePcm(page)
   };
   if(voice==null){
    voice=new AudioStreamPlayer{Name="HawkEclipseVoice",MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    parent.AddChild(voice);
   }
   voice.Stream=clip;
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)-(page<4?12f:10f);
   voice.Play();
  }catch(Exception ex){
   GD.PushWarning("[Griffith] eclipse page audio unavailable: "+ex.Message);
  }
 }

 // The eclipse starts with a heartbeat inside a helmet. Both choices repeat
 // its two pulses but resolve the suspended interval in opposite directions.
 public static byte[] FatePcm(int page){
  int ms=page switch{1=>760,2=>910,3=>830,4 or 5=>2400,_=>0};
  if(ms==0)return [];
  int count=ms*(FateRate/1000);
  var data=new byte[count*2];
  const double tau=2*Math.PI;
  static double Cloud(double d,double width){
   double a=d/width;
   return Math.Exp(-a*a);
  }
  static double Ring(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Fall(double d,double hz,double bend,double decay)=>
   d<0?0:Math.Sin(tau*(hz*d+bend*(1-Math.Exp(-d/.023))))*Math.Exp(-d/decay);
  static double PulsePair(double d,double grit)=>
   .88*Fall(d,65,1.15,.054)+.59*Fall(d-.139,83,.77,.043)
    +.57*grit*(Cloud(d-.009,.01)+Cloud(d-.145,.009));
  static double Shell(double d,double hz,double decay)=>
   .57*Ring(d,hz,decay)+.29*Ring(d,hz*1.63,decay*.68)
    +.21*Ring(d,hz*2.67,decay*.47)+.17*Ring(d,hz*2.71,decay*.41);
  static double Foot(double d,double hz,double grit)=>
   d<0||d>.26?0:.73*Fall(d,hz,1.12,.038)+.98*grit*Math.Exp(-d/.012);
  static double Shield(double d,double hz,double grit)=>
   d<0||d>.52?0:Foot(d,hz*.32,grit)+.82*Shell(d,hz,.091)+.48*Shell(d-.022,hz*1.3,.043);
  static double Wall(double t,double dust){
   double y=0;
   // DawnInk locks twelve shields in order. Accents correspond to
   // the first, fifth, ninth and last shields; the rest are brief latches.
   for(int i=0;i<12;i++){
    double d=t-(.55+.093*i);
    if(d<0)break;
    if(d>.52)continue;
    y+=i switch{
     0=>.85*Shield(d,292,dust),4=>.79*Shield(d,347,dust),
     8=>.82*Shield(d,411,dust),11=>.95*Shield(d,218,dust),
     _=>.46*Foot(d,140+(i*31)%79,dust)+.36*Ring(d,379+(i*67)%168,.027)
    };
   }
   return y;
  }
  static double Wing(double d,double wind,double dust)=>
   (.93*wind+.42*dust)*Cloud(d,.106)+.56*Fall(d-.013,52,2.37,.107);
  uint rng=0x82d6bf39u^(uint)(page*8317);
  double low=0,mid=0,lp=0,bp=0,first=0,second=0;
  for(int i=0;i<count;i++){
   double t=(double)i/FateRate;
   rng^=rng<<13;rng^=rng>>17;rng^=rng<<5;
   double n=rng/2147483648.0-1;
   low+=.037*(n-low);mid+=.28*(n-mid);
   double dust=mid-low;
   double f=.032+.139*Cloud(t-(page<4?.23:.68),page<4?.16:.31);
   lp+=f*bp;bp+=f*(n-lp-.34*bp);
   double wind=.93*bp+.67*low;
   double y;
   switch(page){
    case 1: // DUSK: iron shifting against cloth; a breath cut short.
     y=.57*Shell(t-.039,423,.098)+.44*Shell(t-.093,366,.084)
      +.96*PulsePair(t-.239,dust)+(.58*wind+.28*dust)*Cloud(t-.36,.129)
      +.32*Ring(t-.24,220,.186);
     break;
    case 2: // ABYSS: hollow stairs climb while the floor sinks away.
     y=.77*Foot(t-.047,128,dust)+.63*Foot(t-.234,153,dust)
      +.53*Foot(t-.394,181,dust)+.65*Shell(t-.51,587,.172)
      +.72*Fall(t-.509,51,4.3,.164)+.65*wind*Cloud(t-.522,.194)
      +.24*Ring(t-.511,584,.176);
     break;
    case 3: // CHOICE: fingers scrape rock. Leave the final question open.
     y=.83*dust*(Cloud(t-.082,.035)+Cloud(t-.148,.023))
      +.94*PulsePair(t-.18,dust)+.71*Shell(t-.32,293.66,.158)
      +.29*Ring(t-.413,311.13,.151)+.37*wind*Cloud(t-.49,.123);
     break;
    case 4: // BIRTH: compressed darkness, two broad wings and a fading low choir.
     double phase=tau*(112*t-14*t*t+.023*Math.Sin(tau*14*t));
     double throat=Math.Tanh(1.26*Math.Sin(phase)+.71*Math.Sin(phase*1.51)
      +.48*Math.Sin(phase*3.01)+.51*low);
     y=.82*PulsePair(t-.047,dust)+.36*Shell(t-.095,277,.103)
      +.93*Fall(t-.38,49,4.45,.217)+.58*Shell(t-.38,342,.122)
      +.43*throat*Cloud(t-1.205,.529)+.77*Wing(t-.49,wind,dust)
      +.43*Foot(t-.73,192,dust)+.38*Foot(t-.787,253,dust)
      +.71*Wing(t-1.02,wind,dust)+.32*wind*Cloud(t-1.72,.314)
      +.67*Fall(t-1.32,60,1.84,.145)+.23*Ring(t-1.32,103.83,.407)
      +.17*Ring(t-1.332,110,.381);
     break;
    default: // DAWN: clasp, blade unsheathed, shields closing in an uneven row.
     y=.82*PulsePair(t-.047,dust)+.72*Foot(t-.261,118,dust)
      +(.74*wind+.52*dust)*Cloud(t-.361,.103)+.54*Shell(t-.448,736,.151)
      +Wall(t,dust)+.29*Ring(t-1.573,146.83,.357)
      +.28*Ring(t-1.619,220,.339)+.25*Ring(t-1.669,293.66,.327)
      +.34*wind*Cloud(t-1.831,.245);
     break;
   }
   first+=.43*(y-first);second+=.43*(first-second);
   double fade=Math.Min(1,i/96.0)*Math.Min(1,(count-1-i)/(page<4?2176.0:5440.0));
   short sample=(short)(23500*fade*Math.Tanh(second));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
