using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // The library can draw between discards. Keep its page turn separate
 // from both steps so even two immediate choices preserve their order.
 static readonly AudioStreamWav[] ballroomWaves=new AudioStreamWav[4];
 readonly AudioStreamPlayer[] ballroomVoices=new AudioStreamPlayer[3];
 readonly ulong[] ballroomAgain=new ulong[4];
 bool ballroomAudioFailed;

 internal void BallroomTone(int kind){
  if(kind is <0 or >3||ballroomAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    foreach(var player in ballroomVoices)if(GodotObject.IsInstanceValid(player))player.Stop();
    return;
   }
   ulong now=Godot.Time.GetTicksMsec();
   if(now<ballroomAgain[kind])return;
   ballroomAgain[kind]=now+54;
   int lane=kind switch{0=>0,3=>2,_=>1};
   var voice=ballroomVoices[lane];
   if(GodotObject.IsInstanceValid(voice))voice.Stop();
   else{
    voice=ballroomVoices[lane]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stream=ballroomWaves[kind]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,
    Data=FieldAudio.Get(kind==0?4:1)??BallroomPcm(kind)
   };
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(kind switch{2=>-16,3=>-19,_=>-17});
   voice.Play();
  }catch(Exception ex){
   ballroomAudioFailed=true;
   GD.PushWarning("[Griffith] ballroom audio unavailable: "+ex.Message);
  }
 }

 // Mono S16LE. The dance begins in A, continuing the card's original
 // 440/330/392 Hz phrase. Only a confirmed payout resolves upwards.
 public static byte[] BallroomPcm(int kind){
  if(kind is <0 or >3)return [];
  int frames=32*(kind switch{0=>154,1=>171,2=>238,_=>158});
  byte[] pcm=new byte[2*frames];
  const double tau=Math.PI*2;
  static double Rub(double t,double w)=>Math.Exp(-t*t/(w*w));
  static double Note(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.002));
  static double StringPluck(double t,double hz)=>
   .72*Note(t,hz,.056)+.27*Note(t,2.003*hz,.032)+.16*Note(t,3.011*hz,.021);
  static double Heel(double t,double grit)=>t<=0?0:
   .58*Note(t,147,.022)+.31*Note(t,396,.014)+grit*Math.Exp(-t/.008);
  uint seed=0x597d31a1u^(uint)(kind*1301);
  double low=0,mid=0,high=0,smoothed=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double noise=seed/2147483648.0-1;
   low+=.046*(noise-low);mid+=.32*(noise-mid);high+=.74*(noise-high);
   double silk=mid-low,paper=high-mid;
   double y=kind switch{
    // Leading foot and a short plucked question.
    0=>.56*Heel(t-.009,silk)+.74*StringPluck(t-.027,440)+.67*silk*Rub(t-.048,.021),
    // A matched pair closes low; no reward implied.
    1=>.53*Heel(t-.038,silk)+.68*StringPluck(t-.053,330)+.47*Note(t-.076,220,.043),
    // A light turn up to the octave, leaving the initial energy cue room.
    2=>.68*StringPluck(t-.036,554.37)+.63*StringPluck(t-.084,659.25)
      +.61*StringPluck(t-.132,880)+.41*silk*Rub(t-.11,.045),
    // Folio sliding out, a soft wooden stop and a sympathetic D.
    _=>.81*paper*Rub(t-.031,.011)+.83*silk*Rub(t-.065,.019)
      +.46*Note(t-.067,196,.03)+.51*Note(t-.081,587.33,.036)
   };
   smoothed+=.52*(y-smoothed);
   double fade=Math.Min(1,i/56.0)*Math.Min(1,(frames-1-i)/481.0);
   short sample=(short)(22500*fade*Math.Tanh(smoothed));
   pcm[2*i]=unchecked((byte)sample);
   pcm[2*i+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
