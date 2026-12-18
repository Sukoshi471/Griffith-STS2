using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int RiftHz=32000;
 static readonly AudioStreamWav[] riftBank=new AudioStreamWav[4];
 readonly AudioStreamPlayer[] riftVoices=new AudioStreamPlayer[4];
 int riftSlot;
 bool riftAudioFailed;

 // Slots 0/1 are the two warp events. The two quieter sword tails alternate
 // independently so that a combo cannot cut off a redirected projectile.
 internal void RiftAudio(int cue,int beat){
  if(cue is <0 or >3||beat<0||muted||riftAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   var sound=riftBank[cue]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=RiftHz,Stereo=true,Data=FieldAudio.Pair(cue)??RiftPcm(cue)
   };
   bool sword=cue>=2;
   int slot=sword?2+riftSlot:cue;
   if(sword)riftSlot^=1;
   var v=riftVoices[slot];
   if(!GodotObject.IsInstanceValid(v)){
    v=riftVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){v.Bus=bus;break;}
    canvas.AddChild(v);
   }
   v.Stop();
   v.Stream=sound;
   v.PitchScale=(cue,beat) switch{
    (2,1)=>.94387f,(2,>=2)=>.84090f,(3,1)=>1.12246f,(3,>=2)=>1.25992f,_=>1
   };
   v.VolumeDb=Mathf.LinearToDb(gain*gain)+(sword?-19f:-15f);
   v.Play();
  }catch(Exception ex){
   riftAudioFailed=true;
   GD.PushWarning("[Griffith] rift audio unavailable: "+ex.Message);
  }
 }

 static byte[] RiftPcm(int cue){
  int ms=cue switch{0 or 1=>680,2=>287,3=>325,_=>throw new ArgumentOutOfRangeException(nameof(cue))};
  int frames=ms*(RiftHz/1000);
  byte[] data=new byte[4*frames];
  const double tau=2*Math.PI;
  static double Swell(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Tail(double d,double hz,double length)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/length);
  static double Fold(double d,double hz,double bend,double length)=>
   d<0?0:Math.Sin(tau*(hz*d+bend*(1-Math.Exp(-d/.022))))*Math.Exp(-d/length);
  static void Write(byte[] buf,int pos,double x,double fade){
   short s=(short)(21000*fade*Math.Tanh(x));
   buf[pos]=unchecked((byte)s);
   buf[pos+1]=unchecked((byte)(s>>8));
  }
  uint seed=0x359a91e5u+(uint)(cue*421);
  double lp=0,bp=0,low=0,mid=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/RiftHz;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double noise=seed/2147483648.0-1;
   low+=.039*(noise-low);mid+=.23*(noise-mid);
   double f=cue switch{
    0 or 1=>.038+.217*Swell(t-.102,.069),
    2=>.037+.132*Math.Exp(-t/.063),
    _=>.14+.24*Swell(t-.096,.077)
   };
   lp+=f*bp;bp+=f*(noise-lp-.31*bp);
   double center,side,pan;
   if(cue<=1){
    // The gate opens over 120 ms. The first return strand lands at 306 ms.
    double pull=Swell(t-.088,.065);
    center=(.78*bp+.41*Math.Sin(tau*(104*t+524*t*t)))*pull;
    side=.46*(mid-low)*pull;
    pan=-.37*pull;
    if(cue==0){
     // Seal in place. The two slowly drifting resonances collapse together.
     double d=t-.306;
     pan=.37*pull;
     center+=.83*Fold(d,63,3.3,.123)+.48*Fold(d,64,1.19,.149)
      +(.62*bp+.42*low)*Swell(t-.216,.067);
     side+=.23*Tail(d,213,.064);
    }else{
     // A second front travels across the field and opens on the enemy.
     double d=t-.306;
     center+=(.95*bp+.33*Math.Sin(tau*(81*t+656*t*t)))*Swell(d+.064,.068)
      +.86*Fold(d,92,4.7,.071)+.63*Tail(d,441,.091)+.34*Tail(d,712,.081);
     side+=.31*Tail(d-.012,447,.074);
     pan+=.57*Swell(d,.098);
    }
   }else if(cue==2){
    // Femto: a falling undertone, then the wings close from the edges.
    center=.71*Fold(t,67,2.65,.074)+.42*Fold(t,99,1.58,.071)
     +(.78*bp+.4*low)*(Swell(t-.073,.028)+.78*Swell(t-.143,.044));
    side=.37*Tail(t-.023,203,.068)+.43*(mid-low)*Swell(t-.061,.038);
    pan=.29*Math.Sin(tau*6*t)*Math.Exp(-t/.11);
   }else{
    // Falcon of Light: staggered high partials trail the rising point.
    center=.49*Tail(t-.013,587.33,.114)+.45*Tail(t-.032,880,.097)
     +.36*Tail(t-.056,1174.66,.092)+.59*bp*Swell(t-.061,.046);
    side=.17*Tail(t-.042,884,.098)+.22*Tail(t-.078,1760,.066);
    pan=.31*Math.Sin(tau*(3.9*t-.22));
   }
   double fade=Math.Min(1,i/32.0)*Math.Min(1,(frames-1-i)/832.0);
   Write(data,4*i,center*(1-pan)+side,fade);
   Write(data,4*i+2,center*(1+pan)-side,fade);
  }
  return data;
 }
}
