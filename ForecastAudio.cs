using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // Four shield counts and nine abyss depths, each with three short gestures.
 static readonly AudioStreamWav[,] forecastWaves=new AudioStreamWav[13,3];
 AudioStreamPlayer forecastVoice;
 int forecastOwner,forecastCue=-1,forecastVariant=-1;
 bool forecastAudioFailed;
 ulong forecastRepeatAt;

 internal void ForecastAudio(int key,int stage,int bonus){
  if(key is not (10 or 83)||stage is <0 or >3||forecastAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(forecastVoice);
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(live)forecastVoice.Stop();
    forecastCue=-1;
    return;
   }
   if(stage is 0 or 3 && forecastCue>=0 && key!=forecastOwner)return;
   if(stage==0&&forecastCue is 0 or 3)return;
   bonus=Math.Clamp(bonus,0,key==10?3:8);
   int slot=(key==10?0:4)+bonus;
   ulong now=Godot.Time.GetTicksMsec();
   if(stage==forecastCue&&slot==forecastVariant&&now<forecastRepeatAt)return;
   if(live)forecastVoice.Stop();
   forecastOwner=key;forecastCue=stage;forecastVariant=slot;forecastRepeatAt=now+75;
   if(stage==3)return;
   if(!live){
    forecastVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){forecastVoice.Bus=bus;break;}
    canvas.AddChild(forecastVoice);
   }
   forecastVoice.Stream=forecastWaves[slot,stage]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,
    Data=FieldAudio.Get(stage==0?4:3)??ForecastPcm(key,stage,bonus)
   };
   forecastVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(stage switch{0=>-17,1=>-13,_=>-15});
   forecastVoice.Play();
  }catch(Exception ex){
   forecastAudioFailed=true;
   GD.PushWarning("[Griffith] X preview audio unavailable: "+ex.Message);
  }
 }

 public static byte[] ForecastPcm(int key,int stage,int bonus){
  if(key is not (10 or 83)||stage is <0 or >2)return [];
  bool shield=key==10;
  bonus=Math.Clamp(bonus,0,shield?3:8);
  int ms=stage switch{0=>96,1=>shield?174:210,_=>shield?102:125};
  int count=ms*32;
  var data=new byte[count*2];
  const double tau=2*Math.PI;
  static double Ring(double t,double hz,double decay)=>
   t<=0?0:Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.0019));
  static double Cloud(double t,double width)=>Math.Exp(-t*t/(width*width));
  static double Plate(double t,double hz)=>
   .6*Ring(t,hz,.031)+.34*Ring(t,hz*1.73,.021)+.22*Ring(t,hz*2.48,.016);
  static double Hollow(double t,double hz,double d)=>
   Ring(t,hz,d)+.38*Ring(t,hz*2.04,d*.61)-.21*Ring(t,hz*3.08,d*.41);
  uint seed=0x7a4da15du^(uint)(key*331+stage*7759);
  double low=0,mid=0,lp=0,bp=0,smooth=0;
  for(int i=0;i<count;i++){
   double t=i/32000.0,u=(double)i/count;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.043*(white-low);mid+=.29*(white-mid);
   double y;
   if(shield){
    // Strap tension and edge friction, followed by a separate lamella
    // for each companion. Leave the shield slam for confirmed block.
    y=(mid-low)*Cloud(u-.32,.21)+.46*Plate(t-.006,stage switch{0=>226,1=>334,_=>513});
    for(int j=0;j<bonus;j++){
     double delay=(.21+j*.216)*ms*.001;
     double pitch=(j switch{0=>493,1=>622,_=>740})*(stage switch{0=>.68,1=>1,_=>1.23});
     y+=.43*Plate(t-delay,pitch)+.34*(mid-low)*Cloud(t-delay,.004);
    }
   }else{
    // The cavity grows deeper with exhaust count. Two quiet reflections
    // replace a rapid train of ticks that would imply real hits.
    double depth=bonus*.125;
    double hz=(stage switch{0=>145,1=>177,_=>236})*(1-.32*depth);
    double f=.034+.079*(stage==0?1-u:u)*(1-.42*depth);
    lp+=f*bp;bp+=f*(white-lp-.29*bp);
    double d=ms*.00031;
    double delay=(.13+.16*depth)*ms*.001;
    y=.49*Hollow(t-.005,hz,d)
      +depth*(.27*Hollow(t-delay,hz*.75,d)+.19*Hollow(t-2*delay,hz*.51,d))
      +(.73*bp+.42*low)*Cloud(u-.44,.27);
   }
   smooth+=.47*(y-smooth);
   double fade=Math.Min(1,i/60.0)*Math.Min(1,(count-1-i)/438.0);
   short sample=(short)(22500*fade*Math.Tanh(smooth));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
