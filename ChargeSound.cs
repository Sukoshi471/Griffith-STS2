using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int ChargeHz=32000;
 static readonly Dictionary<(int key,int beat,bool plate),AudioStreamWav> cavalryBank=new();
 readonly AudioStreamPlayer[] cavalryVoices=new AudioStreamPlayer[6];
 bool cavalryAudioFailed;

 // Each callback identifies a formation pass, not an individual enemy.
 // Separate contact slots let four real hits overlap even at instant speed.
 internal void ChargeSound(int key,int beat,bool metal){
  if(muted||cavalryAudioFailed||TestMode.IsOn||beat< -2||beat>=(key switch{
    8 or 24=>1,45=>2,64=>4,_=>-2}))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool plate=beat>=0&&metal;
   if(!cavalryBank.TryGetValue((key,beat,plate),out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=ChargeHz,Stereo=false,Data=FieldAudio.Get(beat<0?2:plate?15:18)??ChargePcm(key,beat,plate)};
    cavalryBank.Add((key,beat,plate),wave);
   }
   int slot=beat+2;
   var player=cavalryVoices[slot];
   if(!GodotObject.IsInstanceValid(player)){
    player=cavalryVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){player.Bus=bus;break;}
    canvas.AddChild(player);
   }
   player.Stop();
   player.PitchScale=beat==-1?Rate:1;
   player.Stream=wave;
   float db=beat switch{-2=>-16,-1=>-13,0=>-11,_=>key==64?-15:-12};
   player.VolumeDb=Mathf.LinearToDb(gain*gain)+db-(plate?.8f:0);
   player.Play();
  }catch(Exception ex){
   cavalryAudioFailed=true;
   GD.PushWarning("[Griffith] cavalry audio unavailable: "+ex.Message);
  }
 }

 static byte[] ChargePcm(int key,int beat,bool plate){
  // Nothing before the damage callback contains an impact or a predicted hit.
  int ms=beat switch{-2=>136,-1=>258,_=>key switch{8=>167,24=>192,45=>240,_=>183}};
  const double tau=2*Math.PI;
  double pitch=key switch{8=>659,24=>523,45=>883,64=>339,_=>throw new ArgumentOutOfRangeException(nameof(key))};
  int frames=ms*(ChargeHz/1000);
  var pcm=new byte[frames*2];
  static double PulseAt(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Tap(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Thump(double d,double hz,double bend,double decay)=>
   d<0?0:Math.Sin(tau*(hz*d+bend*(1-Math.Exp(-d/.008))))*Math.Exp(-d/decay);
  static double Brass(double d,double hz,double decay)=>
   .54*Tap(d,hz,decay)+.37*Tap(d,hz*1.69,decay*.73)+.26*Tap(d,hz*2.94,decay*.53)
   +.23*Tap(d,hz*2.98,decay*.45);
  static double Hoof(double d,double hz,double grit)=>
   d<0||d>.118?0:.79*Thump(d,hz,.81,.024)+.36*Tap(d,hz*4.33,.012)
    +1.07*grit*Math.Exp(-d/.008);
  uint state=0x639b95afu^(uint)(key*7141+(beat+2)*37);
  double low=0,mid=0,high=0,lp=0,bp=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/ChargeHz;
   state^=state<<13;state^=state>>17;state^=state<<5;
   double n=state/2147483648.0-1;
   low+=.05*(n-low);mid+=.24*(n-mid);high+=.87*(n-high);
   double dirt=mid-low,edge=high-mid;
   double f=.04+.16*(beat<0||key==45&&beat==1?(double)i/frames:1-(double)i/frames);
   lp+=f*bp;bp+=f*(n-lp-.32*bp);
   double y;
   if(beat==-2){
    // Tack, standard, scabbard or lowered visor.
    y=.54*Brass(t,pitch,.035)+.64*dirt*PulseAt(t-.025,.023);
    y+=key switch{
     8=>.39*Brass(t-.039,1139,.028)+.48*edge*PulseAt(t-.067,.018),
     24=>.74*bp*PulseAt(t-.063,.037)+.43*Tap(t-.041,392,.034),
     45=>.52*edge*PulseAt(t-.064,.042)+.41*Brass(t-.077,1410,.021),
     _=>.51*Hoof(t-.037,167,edge)+.68*Brass(t-.048,493,.031)
    };
   }else if(beat==-1){
    // One horse runs clean. In a formation a second rank rides just off beat.
    double h=key==64?71:key==45?129:104;
    y=.45*Hoof(t,h,dirt)+.57*Hoof(t-.053,h*1.17,dirt)
     +.74*Hoof(t-.138,h*.88,dirt)+.82*Hoof(t-.179,h*1.06,dirt)
     +(.69*bp+.64*low)*PulseAt(t-.19,.065);
    if(key!=45)y+=.38*Hoof(t-.079,h*1.26,dirt)+.46*Hoof(t-.201,h*.74,dirt);
    y+=key switch{
     8=>.43*Brass(t-.062,pitch,.057)+.54*edge*PulseAt(t-.156,.042),
     24=>.43*Math.Tanh(1.45*Math.Sin(tau*(258*t+12*t*t))+.44*Math.Sin(tau*526*t))
      *PulseAt(t-.103,.072)+.51*bp*PulseAt(t-.049,.025),
     45=>.39*Tap(t-.093,pitch,.067)+.65*edge*PulseAt(t-.21,.032),
     _=>.51*Brass(t-.027,pitch,.069)+.47*Brass(t-.126,406,.057)+.65*low
    };
   }else{
    double hz=pitch*(beat switch{1=>1.19,2=>.89,3=>.71,_=>1});
    double crack=plate?1.46*edge+.62*dirt:1.53*dirt+.52*edge;
    y=crack*Math.Exp(-t/.011)+(plate?.56:.84)*Thump(t,hz*.16,2.4,.043)
     +(plate?.97:.39)*Brass(t,hz*(plate?1.25:1),.058);
    if(plate)y+=.35*Brass(t-.017,hz*1.88,.031);
    y+=key switch{
     8=>.72*bp*PulseAt(t-.037,.033)+.47*Hoof(t-.058,108,dirt),
     24=>.51*Thump(t-.018,71,1.7,.039)+.64*(edge+bp)*(PulseAt(t-.078,.013)+PulseAt(t-.121,.016)),
     45=>.81*(bp+.49*edge)*PulseAt(t-.064,.058)+.39*Brass(t-.063,hz*.69,.061),
     _=>.62*Brass(t-.023,hz*1.54,.051)+.73*Hoof(t-.038,beat==0?72:113,dirt)
    };
   }
   double fade=Math.Min(1,i/14.0)*Math.Min(1,(frames-1-i)/448.0);
   short value=(short)(22000*fade*Math.Tanh(y));
   pcm[2*i]=unchecked((byte)value);
   pcm[2*i+1]=unchecked((byte)(value>>8));
  }
  return pcm;
 }
}
