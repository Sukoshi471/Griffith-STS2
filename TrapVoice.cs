using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // Two lanes only. The second pass must survive clearing the manual tray.
 static readonly Dictionary<(int key,int stage),AudioStreamWav> trapVoiceBank=new();
 readonly AudioStreamPlayer[] trapVoiceLanes=new AudioStreamPlayer[2];
 int trapCursorKey;
 ulong trapHoverStamp;
 bool trapVoiceFailed;

 internal void TrapVoice(int key,int stage){
  if(stage is not (0 or 1 or 3 or 4)||!GuardCueValid(key,4)||TestMode.IsOn||trapVoiceFailed)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    foreach(var lane in trapVoiceLanes)if(GodotObject.IsInstanceValid(lane))lane.Stop();
    trapCursorKey=0;
    return;
   }
   int channel=stage==4?1:0;
   var voice=trapVoiceLanes[channel];
   bool live=GodotObject.IsInstanceValid(voice);
   if(stage==1){
    if(trapCursorKey==key)return;
    trapCursorKey=key;trapHoverStamp=Godot.Time.GetTicksMsec();
   }
   if(stage is 0 or 3){
    // A release can arrive just after MouseExited started a soft return.
    if(trapCursorKey!=key&&!(stage==3&&trapCursorKey==-key))return;
    trapCursorKey=stage==3?0:-key;
    if(live)voice.Stop();
    // No return sound for a click, or while sweeping across many buttons.
    if(stage==3||Godot.Time.GetTicksMsec()-trapHoverStamp<56)return;
   }
   if(!live){
    voice=trapVoiceLanes[channel]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   if(!trapVoiceBank.TryGetValue((key,stage),out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(stage==0?4:1)??TrapVoicePcm(key,stage)};
    trapVoiceBank.Add((key,stage),clip);
   }
   voice.Stop();
   voice.Stream=clip;
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(stage switch{0=>-20,1=>-17,_=>-15});
   voice.Play();
  }catch(Exception ex){
   trapVoiceFailed=true;
   GD.PushWarning("[Griffith] ambush sound unavailable: "+ex.Message);
  }
 }

 // GuardPcm's tuning, but no impact transients on a manual preview.
 // A soft fifth above the original note distinguishes a vow's second pass.
 public static byte[] TrapVoicePcm(int key,int stage){
  if(stage is not (0 or 1 or 4)||!GuardCueValid(key,4))return [];
  int frames=(GuardRate/1000)*(stage switch{0=>77,1=>121,_=>168});
  byte[] pcm=new byte[frames*2];
  double hz=key switch{
   1=>349,36=>311,73=>220,3=>415,66=>262,6=>466,13=>392,29=>277,46=>233,_=>523
  };
  const double tau=Math.PI*2;
  static double Tone(double t,double hz,double tail)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/tail)*(1-Math.Exp(-t/.0025));
  static double Rim(double t,double hz)=>.62*Tone(t,hz,.046)
   +.31*Tone(t,1.61*hz,.032)+.21*Tone(t,2.42*hz,.023)+.15*Tone(t,2.48*hz,.018);
  static double Puff(double t,double width)=>Math.Exp(-t*t/(width*width));
  uint seed=0x37a20b9du^(uint)(key*4421+stage*3151);
  double low=0,mid=0,outlet=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.055*(white-low);mid+=.31*(white-mid);
   double paper=mid-low;
   double y;
   if(stage==0){
    y=.64*paper*Puff(t-.019,.014)+.47*Tone(t-.016,hz*.72,.023);
   }else{
    // Give the real activation its initial click and keep the echo off
    // GuardSound's 34-46 ms attack. A hover only rustles the card edge.
    double d=t-(stage==4?.057:.011);
    double f=stage==4?hz*1.5:hz;
    y=stage==4?.4*Tone(t-.012,hz,.047):.72*paper*Puff(t-.018,.013);
    if(d>0)y+=key switch{
     1 or 36 or 73=>.72*Rim(d,f)+.34*Tone(d-.012,f*.5,.032),
     3 or 66=>.55*Rim(d,f)+.81*paper*Puff(d-.026,.018),
     46=>.55*Rim(d,f)+.48*Tone(d-.017,f*.5,.043)+.64*low*Puff(d-.037,.025),
     6 or 29=>.5*Tone(d,f,.038)+.34*Tone(d-.018,f*(key==6?1.25:.75),.027),
     13=>.44*Tone(d,f,.042)+.45*Tone(d-.026,f*1.5,.039),
     _=>.42*Tone(d,f,.038)+.82*paper*(Puff(d-.024,.011)+Puff(d-.052,.012))
    };
   }
   outlet+=.38*(y-outlet);
   double fade=Math.Min(1,i/80.0)*Math.Min(1,(frames-1-i)/384.0);
   short sample=(short)(21700*fade*Math.Tanh(outlet));
   pcm[2*i]=unchecked((byte)sample);
   pcm[2*i+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
