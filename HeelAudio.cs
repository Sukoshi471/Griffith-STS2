using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[] heelWaves=new AudioStreamWav[4];
 AudioStreamPlayer heelVoice;
 bool heelAudioFailed;
 static int HeelSlot(int id,bool beast)=>id switch{0=>0,12=>1,7=>beast?3:2,_=>-1};

 // One launch, never a sound per hit. A superseding chase cuts off only
 // the approach, preserving the separate damage and armour voices.
 internal void HeelTone(int id,bool beast){
  int slot=HeelSlot(id,beast);
  if(slot<0||heelAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(heelVoice);
   if(live)heelVoice.Stop();
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0))return;
   if(!live){
    heelVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){heelVoice.Bus=bus;break;}
    canvas.AddChild(heelVoice);
   }
   heelVoice.Stream=heelWaves[slot]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,Data=FieldAudio.Get(beast?31:30)??HeelPcm(id,beast)
   };
   heelVoice.PitchScale=Rate;
   heelVoice.VolumeDb=Mathf.LinearToDb(gain*gain)-14;
   heelVoice.Play();
  }catch(Exception ex){
   heelAudioFailed=true;
   GD.PushWarning("[Griffith] vanguard approach audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Both pounces also fit the short 100 ms lead.
 public static byte[] HeelPcm(int id,bool beast){
  int slot=HeelSlot(id,beast);
  if(slot<0)return [];
  int frames=32*(slot switch{0=>298,1=>321,_=>94});
  byte[] pcm=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Rush(double t,double w)=>Math.Exp(-t*t/(w*w));
  static double Ring(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.001));
  static double Boot(double t,double hz,double grit)=>t<=0?0:
   .72*Math.Sin(tau*(hz*t+.97*(1-Math.Exp(-t/.009))))*Math.Exp(-t/.033)
   +.29*Ring(t,hz*2.71,.023)+grit*Math.Exp(-t/.009);
  static double Tooth(double t,double hz,double grit)=>t<=0?0:
   .64*Ring(t,hz,.019)+.32*Ring(t,hz*1.68,.014)+.23*Ring(t,hz*2.61,.013)
   +.94*grit*Math.Exp(-t/.005);
  uint seed=0x6865656cu^(uint)(slot*4937);
  double low=0,mid=0,high=0,lp=0,bp=0,filtered=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/32000,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.038*(n-low);mid+=.27*(n-mid);high+=.73*(n-high);
   double sole=mid-low,grit=high-mid;
   double f=.051+(slot==3?.06:.157)*u;
   lp+=f*bp;bp+=f*(n-lp-.34*bp);
   double y;
   if(slot==0){
    // Gravel skids, the lead heel grabs halfway through the approach,
    // then the mass of the blade catches up to the shoulders.
    y=.56*Boot(t-.009,116,sole)+.73*sole*Rush(t-.082,.04)
     +.88*Boot(t-.148,81,sole)+.43*Tooth(t-.174,385,grit)
     +(.85*bp+.41*low)*Rush(t-.239,.044)+.32*Ring(t-.207,188,.054);
   }else if(slot==1){
    // Plates ratchet down under load, then spring free at 129 ms.
    y=.58*Tooth(t-.008,715,grit)+.63*Tooth(t-.052,592,grit)
     +.69*Tooth(t-.085,493,grit)+.71*Tooth(t-.109,382,grit)
     +.87*Boot(t-.129,73,sole)+.57*lp*Rush(t-.171,.043)
     +(.74*bp+.41*sole)*Rush(t-.262,.052);
   }else if(slot==2){
    // A planted foot and a short blade hiss.
    y=.76*Boot(t-.004,108,sole)+.51*Tooth(t-.019,438,grit)
     +(.72*bp+.52*sole)*Rush(t-.057,.024);
   }else{
    // Claws pushing off, a compressed low snarl and one wing stroke.
    double throat=tau*(117*t-323*t*t+.024*Math.Sin(tau*27*t));
    y=.57*sole*(Rush(t-.008,.006)+Rush(t-.017,.005))
     +.69*Math.Tanh(1.42*Math.Sin(throat)+.49*Math.Sin(2.08*throat)+low)*Rush(t-.031,.022)
     +(.93*lp+.66*low)*Rush(t-.059,.022);
   }
   filtered+=.46*(y-filtered);
   double fade=Math.Min(1,i/52.0)*Math.Min(1,(frames-1-i)/416.0);
   short s=(short)(22400*fade*Math.Tanh(filtered));
   pcm[2*i]=unchecked((byte)s);
   pcm[2*i+1]=unchecked((byte)(s>>8));
  }
  return pcm;
 }
}
