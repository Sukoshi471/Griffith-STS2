using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // 0 sheathe, 1 draw, 2 target confirmed, 3..5 successive contacts.
 // One bounded cache for the whole mod, two short-lived voices per actor.
 const int TalonHz=32000;
 static readonly AudioStreamWav[] talonWaves=new AudioStreamWav[9];
 readonly AudioStreamPlayer[] talonVoices=new AudioStreamPlayer[2];
 int talonVoice,talonLastUi=-1;
 ulong talonNextUi,talonNextHit;
 bool talonAudioFailed;

 internal void TalonSound(int cue){
  if((uint)cue>=6||talonAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   ulong now=Godot.Time.GetTicksMsec();
   if(cue<3){
    // Cancel must still interrupt a very recent lock sound.
    if(cue==talonLastUi&&now<talonNextUi)return;
    talonLastUi=cue;
    if(cue==0)foreach(var player in talonVoices)
     if(GodotObject.IsInstanceValid(player)&&player.Playing)player.Stop();
    talonNextUi=now+38;
   }else{
    if(now<talonNextHit)return;
    talonNextHit=now+22;
   }
   int slot=talonVoice++&1;
   var v=talonVoices[slot];
   if(!GodotObject.IsInstanceValid(v)){
    v=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){v.Bus=bus;break;}
    canvas.AddChild(v);
    talonVoices[slot]=v;
   }
   int sample=cue>=3&&talonMetal?cue+3:cue;
   var wave=talonWaves[sample]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=TalonHz,Stereo=false,Data=FieldAudio.Get(sample switch{0=>21,1=>22,2=>3,3=>42,4=>43,5=>44,6=>25,7=>26,_=>29})??TalonPcm(cue)
   };
   v.Stop();
   // The game's master and SFX controls can be on a separate mixer from Godot.
   v.VolumeDb=(cue switch{0=>-16f,1=>-11f,2=>-14f,3=>-9f,4=>-8.5f,_=>-8f})+Mathf.LinearToDb(gain*gain);
   v.Stream=wave;
   v.Play();
  }catch(Exception e){
   talonAudioFailed=true;
   GD.PushWarning("[Griffith] Talon audio unavailable: "+e.Message);
  }
 }

 // Signed little-endian PCM. Deterministic noise, moving air, steel modes,
 // two detuned high partials and a downward pitch transient on contact.
 static byte[] TalonPcm(int cue){
  int length=TalonHz*(cue switch{0=>88,1=>230,2=>112,3=>146,4=>165,_=>260})/1000;
  var pcm=new byte[length*2];
  uint seed=0x7ACDF613u^(uint)cue;
  double low=0,mid=0,air=0;
  const double tau=2*Math.PI;
  static double Mode(double t,double f,double decay)=>Math.Sin(tau*t*f)*Math.Exp(-t/decay);
  for(int i=0;i<length;i++){
   double t=(double)i/TalonHz;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.055*(white-low);mid+=.31*(white-mid);air+=.79*(white-air);
   double edge=air-mid,body=mid-low;
   double y;
   if(cue==0){
    y=(body*.64+edge*.15)*Math.Exp(-t/.021)+.55*Mode(t,354,.015)+.23*Mode(t,921,.013);
   }else if(cue==1){
    double end=Math.Max(0,t-.104);
    double hiss=Math.Exp(-230*(t-.062)*(t-.062));
    y=.26*Mode(t,805,.018)+.21*Mode(t,2420,.029)
      +hiss*(.76*edge+.35*body+.084*Math.Sin(tau*t*(1360+2350*t)))
      +.28*Mode(end,1751,.055)+.19*Mode(end,2837,.037)+.12*Mode(end,3931,.023);
   }else if(cue==2){
    double echo=Math.Max(0,t-.019);
    y=.29*Mode(t,1205,.02)+.34*Mode(echo,1810,.029)+.14*Mode(echo,3513,.013)
      +.57*edge*Math.Exp(-t/.005);
   }else{
    double k=cue==3?1:cue==4?1.18:.74;
    double tail=cue==5?1.48:1;
    double hz=cue==5?64:cue==4?129:103;
    double strike=Math.Sin(tau*(hz*t+2.35*(1-Math.Exp(-t/.011))));
    y=.75*strike*Math.Exp(-t/(.032*tail))
      +(.94*body+.56*edge)*Math.Exp(-t/.015)
      +.41*Mode(t,712*k,.036*tail)+.37*Mode(t,1467*k,.049*tail)
      +.23*Mode(t,2497*k,.04*tail)+.12*Mode(t,2505*k,.031*tail)
      +.18*Mode(t,3928*k,.021*tail)+.125*Mode(t,5312*k,.017*tail);
    if(cue==5)y+=.45*Mode(Math.Max(0,t-.015),219,.056)+.35*low*Math.Exp(-t/.084);
   }
   double gate=Math.Min(1,i/10.0)*Math.Min(1,(length-1-i)/(.011*TalonHz));
   short sample=(short)(26000*gate*Math.Tanh(y));
   pcm[i*2]=(byte)(sample&255);pcm[i*2+1]=(byte)((sample>>8)&255);
  }
  return pcm;
 }
}

