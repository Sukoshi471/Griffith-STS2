using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // 120 ms of travel ahead of the transient, matching BattleSound's clip clock.
 // A damage callback can instead start directly at the contact sample.
 const int SteelRate=32000, SteelLeadSamples=3840;
 static readonly Dictionary<(int key,bool plate),AudioStreamWav> steelBank=new();
 readonly AudioStreamPlayer[] steelPlayers=new AudioStreamPlayer[3];
 int steelSlot;
 bool steelFailed;

 internal void SteelSound(int key,int beat,bool metal){
  float age=main.Clip==null?0:(U(main)-Contact(main,beat,false))*main.Duration;
  if(age<=.075f)PlaySteel(key,beat,metal,age);
 }
 internal void SteelHit(int key,int beat,bool metal)=>PlaySteel(key,beat,metal,0);

 void PlaySteel(int key,int beat,bool metal,float age){
  if(steelFailed||TestMode.IsOn||Duel.Find(key)==null||key==31)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool plate=metal||key is 29 or 37;
   if(!steelBank.TryGetValue((key,plate),out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=SteelRate,Stereo=false,Data=FieldAudio.Steel(key,plate)??SteelPcm(key,plate)};
    steelBank.Add((key,plate),wave);
   }
   var slot=steelSlot;
   steelSlot=(steelSlot+1)%steelPlayers.Length;
   var voice=steelPlayers[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=steelPlayers[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=wave;
   // Whip up in pitch on the return cut and drop onto the finishing downstroke.
   float pitch=beat switch{0=>1,1=>1.109f,_=>.833f};
   voice.PitchScale=pitch;
   voice.VolumeDb=(key switch{37=>-13f,28 or 32 or 89=>-9.5f,_=>-10f})
    +Mathf.LinearToDb(gain*gain)-(plate?.9f:0)-(beat==1?1.3f:0);
   voice.Play(Math.Max(0,(float)SteelLeadSamples/SteelRate+age*pitch));
  }catch(Exception e){
   steelFailed=true;
   GD.PushWarning("[Griffith] sword audio unavailable: "+e.Message);
  }
 }

 // Each blade has a fundamental, duration, edge resonance, weight and sweep.
 // No external samples. Noise state stays local to avoid touching the run's RNG.
 static byte[] SteelPcm(int key,bool plate){
  var (hz,ms,ring,mass,air)=key switch{
   0  =>(892,183,.44,.56,.61), // Eagle Strike
   3  =>(723,230,.46,.71,.93),
   11 =>(1168,151,.32,.36,.52),
   28 =>(477,389,.59,1.1,.95),
   29 =>(654,355,.72,.63,.56),
   30 =>(783,315,.31,.49,1.0),
   32 =>(612,461,.27,.67,1.18),
   35 =>(963,226,.46,.65,.82),
   37 =>(1015,295,.56,.24,.27),
   68 =>(843,317,.58,.66,.77),
   89 =>(393,335,.47,1.2,.87),
   _  =>throw new ArgumentOutOfRangeException(nameof(key))
  };
  int count=SteelLeadSamples+ms*(SteelRate/1000);
  var pcm=new byte[count*2];
  uint seed=0x452a68efu^(uint)key;
  const double tau=2*Math.PI;
  double low=0,mid=0,high=0,bp=0,lp=0;
  bool heavy=key is 28 or 89,wide=key is 30 or 32;
  double decay=ms*.00023*(plate?1.26:.87);
  double slope=key is 11 or 35 or 68?1:-1;
  double edgeGain=ring*(plate?1.21:.72);
  for(int i=0;i<count;i++){
   double t=(double)(i-SteelLeadSamples)/SteelRate;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double noise=seed/2147483648.0-1;
   low+=.049*(noise-low);mid+=.31*(noise-mid);high+=.83*(noise-high);
   double edge=high-mid,body=mid-low;
   // Moving resonant band of air. Turn-through cuts have a second gust.
   double sweep=Math.Clamp((t+.111)/.196,0,1);
   double f=(heavy?.054:.091)+(slope>0?sweep:1-sweep)*(wide?.165:.31);
   lp+=f*bp;
   bp+=f*(noise-lp-.33*bp);
   double trail=(t+.018)/(t<-.018?.038:wide?.084:.035);
   double wind=Math.Exp(-trail*trail);
   if(wide)wind+=.47*Math.Exp(-Math.Pow((t-.12)/.062,2));
   double y=air*wind*(.74*bp+.32*edge+.19*body);
   if(key==68&&t<0)y+=.21*Math.Sin(tau*t*(1960+4830*t))*Math.Exp(-Math.Pow((t+.04)/.035,2));
   if(t>=0){
    double tap=Math.Min(1,t*5600);
    double strike=Math.Sin(tau*((heavy?61:plate?183:115)*t+2.2*(1-Math.Exp(-t/.009))));
    double thump=strike*mass*(plate?.55:.87)*Math.Exp(-t/(heavy?.048:.028));
    double crack=(body*(plate?.72:1.32)+edge*(plate?1.25:.58))*Math.Exp(-t/.014);
    double phase=tau*t*hz;
    double ringOut=Math.Exp(-t/decay);
    double steel=.48*Math.Sin(phase)+.32*Math.Sin(phase*2.18)
     +.23*Math.Sin(phase*2.204)+.28*Math.Sin(phase*3.63)*ringOut
     +.18*Math.Sin(phase*5.19)*ringOut;
    y+=tap*(thump+crack+edgeGain*ringOut*steel);
    if(heavy&&t>.024){
     double u=t-.024;
     y+=(.4*Math.Sin(tau*176*u)+.94*low)*Math.Exp(-u/.058);
    }
    if(plate&&t>.041){
     double u=t-.041;
     y+=(.18*Math.Sin(tau*hz*1.49*u)+.34*edge)*Math.Exp(-u/.032);
    }
   }
   // The direct-hit path seeks exactly here. Cross zero over 0.25 ms to
   // avoid a discontinuity without shaving off the edge of the attack.
   double seam=Math.Min(1,Math.Abs(i-SteelLeadSamples)/8.0);
   double gate=seam*Math.Min(1,i/96.0)*Math.Min(1,(count-1-i)/512.0);
   short sample=(short)(24900*gate*Math.Tanh(y));
   pcm[2*i]=unchecked((byte)sample);
   pcm[2*i+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
