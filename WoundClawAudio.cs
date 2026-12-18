using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[,] woundClawWaves=new AudioStreamWav[2,3];
 AudioStreamPlayer woundClawVoice;
 bool woundClawAudioFailed;

 // Trigger only on a confirmed contact. An accelerated hit can interrupt
 // the previous accent without cutting off a separate target impact.
 internal void WoundClawTone(int index,bool mounted){
  if(index is <0 or >2||woundClawAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(woundClawVoice);
   if(live)woundClawVoice.Stop();
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0))return;
   if(!live){
    woundClawVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){woundClawVoice.Bus=bus;break;}
    canvas.AddChild(woundClawVoice);
   }
   woundClawVoice.Stream=woundClawWaves[mounted?1:0,index]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,
    Data=FieldAudio.Get(index==0?8:mounted?18:20)??WoundClawPcm(index,mounted)
   };
   woundClawVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(index==2?-14:-15);
   woundClawVoice.Play();
  }catch(Exception ex){
   woundClawAudioFailed=true;
   GD.PushWarning("[Griffith] wounded claw audio unavailable: "+ex.Message);
  }
 }

 // Mono S16LE, 107/119/134 ms. Each stroke ends within one recoil.
 public static byte[] WoundClawPcm(int index,bool mounted){
  if(index is <0 or >2)return [];
  int frames=32*(index switch{0=>107,1=>119,_=>134});
  byte[] pcm=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Brush(double t,double w)=>Math.Exp(-t*t/(w*w));
  static double Ring(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.0009));
  static double Pawl(double t,double hz,double grit)=>t<=0?0:
   .55*Ring(t,hz,.021)+.28*Ring(t,1.71*hz,.017)+.19*Ring(t,2.56*hz,.014)
   +.93*grit*Math.Exp(-t/.005);
  static double Strap(double t,double hz,double fiber)=>t<=0?0:
   .62*Ring(t,hz,.031)+.27*Ring(t,2.46*hz,.022)+fiber*Math.Exp(-t/.012);
  uint seed=0x7353ab19u^(uint)(index*5171+(mounted?7129:0));
  double low=0,mid=0,high=0,filtered=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.048*(n-low);mid+=.26*(n-mid);high+=.71*(n-high);
   double fiber=mid-low,grit=high-mid;
   // Short catch, reverse travel, then the brass stop on the linked hit.
   double y=index switch{
    0=>.79*Pawl(t-.004,514,grit)+.46*Pawl(t-.027,379,fiber),
    1=>.56*Pawl(t-.003,339,grit)+.73*Pawl(t-.019,611,grit)+.47*fiber*Brush(t-.034,.012),
    _=>.77*Pawl(t-.003,429,grit)+.61*Pawl(t-.026,643,grit)+.46*Ring(t-.041,857,.034)
   };
   if(mounted){
    // Reins pull taut; a stirrup rattles against the saddle.
    y+=.73*Strap(t-.008,114+index*8,fiber)+.58*Pawl(t-.039,491,grit)
      +.37*Pawl(t-.059,498,fiber);
   }else{
    // A wrapped arm brushes cloth. The thin mask has two close resonances.
    y+=.87*fiber*Brush(t-.026,.019)+.38*Ring(t-.012,289,.042)
      +.34*Ring(t-.012,297,.037)+.36*Strap(t-.044,177,fiber);
   }
   filtered+=.44*(y-filtered);
   double fade=Math.Min(1,i/45.0)*Math.Min(1,(frames-1-i)/362.0);
   short s=(short)(22100*fade*Math.Tanh(filtered));
   pcm[2*i]=unchecked((byte)s);
   pcm[2*i+1]=unchecked((byte)(s>>8));
  }
  return pcm;
 }
}
