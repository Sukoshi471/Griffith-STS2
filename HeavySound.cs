using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // Shared mono samples. Slot zero lets a sword in flight or a row of latches
 // ring out independently of the three alternating contact voices.
 const int HeavyHz=32000;
 static readonly Dictionary<(int key,int variation,bool plate),AudioStreamWav> heavyBank=new();
 readonly AudioStreamPlayer[] heavyVoices=new AudioStreamPlayer[4];
 int heavySlot;
 ulong heavyNextContact;
 bool heavyAudioFailed;

 internal void HeavySound(int key,int beat,bool metal){
  if(key is not (14 or 58 or 76)||beat< -1||muted||heavyAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool ready=beat<0;
   ulong now=Godot.Time.GetTicksMsec();
   // Instant mode may report dozens of X-cost hits in a single mix buffer.
   if(key==58&&!ready&&beat>0&&now<heavyNextContact)return;
   if(key==58)heavyNextContact=ready?0:now+23;
   int variation=ready?-1:key==58?beat%3:key==76&&beat>0?1:0;
   bool plate=!ready&&metal&&!(key==76&&beat==0);
   if(!heavyBank.TryGetValue((key,variation,plate),out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=HeavyHz,
     Stereo=false,Data=FieldAudio.Get(variation<0?2:plate?(variation==1?15:14):variation==1?19:10)??HeavyPcm(key,variation,plate)};
    heavyBank.Add((key,variation,plate),clip);
   }
   int slot=ready?0:1+heavySlot;
   if(!ready)heavySlot=(heavySlot+1)%3;
   var player=heavyVoices[slot];
   if(!GodotObject.IsInstanceValid(player)){
    player=heavyVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){player.Bus=bus;break;}
    canvas.AddChild(player);
   }
   player.Stop();
   player.Stream=clip;
   player.PitchScale=key==58&&beat>=0?((beat%4) switch{1=>1.063f,2=>.948f,3=>1.021f,_=>1f}):1f;
   player.VolumeDb=Mathf.LinearToDb(gain*gain)+(ready?-12f:key==58?-11.5f:-9.5f)-(plate?.8f:0);
   player.Play();
  }catch(Exception ex){
   heavyAudioFailed=true;
   GD.PushWarning("[Griffith] heavy sword audio unavailable: "+ex.Message);
  }
 }

 // Synthetic close-mic Foley. All noise and filters are local, leaving game RNG
 // and frame rate independent of hit count, platform and playback speed.
 static byte[] HeavyPcm(int key,int variation,bool plate){
  bool ready=variation<0,lockIn=key==76&&variation==0;
  int ms=key switch{14=>ready?248:396,58=>ready?172:213,76=>ready?292:lockIn?554:276,
   _=>throw new ArgumentOutOfRangeException(nameof(key))};
  int samples=ms*(HeavyHz/1000);
  byte[] bytes=new byte[2*samples];
  const double tau=2*Math.PI;
  uint rng=0x7824df19u^(uint)(key*101+variation*511);
  double rumble=0,low=0,mid=0,air=0,lp=0,bp=0;
  static double Tap(double t,double f,double decay)=>
   t<0?0:Math.Sin(tau*f*t)*Math.Exp(-t/decay);
  static double Weight(double t,double hz,double bend,double decay)=>
   t<0?0:Math.Sin(tau*(hz*t+bend*(1-Math.Exp(-t/.013))))*Math.Exp(-t/decay);
  static double Bell(double t,double f,double decay)=>
   .55*Tap(t,f,decay)+.36*Tap(t,f*1.617,decay*.8)+.41*Tap(t,f*2.76,decay*.5)
   +.25*Tap(t,f*2.783,decay*.62)+.18*Tap(t,f*4.2,decay*.34);
  static double Cloud(double t,double center,double width){
   double d=(t-center)/width;
   return Math.Exp(-d*d);
  }
  static double Latch(double t,double f,double grit)=>
   t<0||t>.13?0:.49*Bell(t,f,.024)+.83*grit*Math.Exp(-t/.006)+.26*Weight(t,221,1.44,.009);
  for(int i=0;i<samples;i++){
   double t=(double)i/HeavyHz,u=(double)i/samples;
   rng^=rng<<13;rng^=rng>>17;rng^=rng<<5;
   double noise=rng/2147483648.0-1;
   rumble+=.026*(noise-rumble);low+=.097*(noise-low);
   mid+=.38*(noise-mid);air+=.86*(noise-air);
   double grit=air-mid,bark=mid-low;
   double flow=variation==1?u:1-u;
   double f=.047+.164*flow;
   lp+=f*bp;bp+=f*(noise-lp-.29*bp);
   double wake=.87*bp+.43*low+.19*grit;
   double y;
   if(ready&&key==14){
    // A thrown blade: accelerated rotations pass the ear, then a short catch.
    double rev=.56+.44*Math.Cos(tau*(9*t+19*t*t));
    y=Cloud(t,.123,.079)*(.85*wake+rev*(.87*bark+.51*grit))
     +.22*Tap(t,391,.077)+.34*Latch(t-.192,973,grit);
   }else if(ready&&key==58){
    // Greatsword pulled free, chain slack, and the rush into the first swing.
    y=.59*Latch(t,478,grit)+.36*Latch(t-.033,845,grit)
     +Cloud(t,.111,.049)*(1.04*wake+.4*bark)+.26*Weight(t,82,1.23,.033);
   }else if(ready){
    // Armour ratchets engage from the wrists toward the jaw.
    y=.55*Latch(t,1276,grit)+.61*Latch(t-.064,1092,grit)
     +.69*Latch(t-.119,853,grit)+.78*Latch(t-.166,748,grit)
     +.88*Latch(t-.202,586,grit)+.6*Cloud(t,.174,.083)*(bp+rumble);
   }else if(lockIn){
    // Clasp, spinal lock and a rough, descending throat resonance underneath.
    double pitch=75*t+1.85*(1-Math.Exp(-t/.052))+.025*Math.Sin(tau*19*t);
    double throat=Math.Tanh(1.58*Math.Sin(tau*pitch)+.72*Math.Sin(tau*2.03*pitch)
     +.54*Math.Sin(tau*4.9*pitch)+.4*low);
    y=.86*Weight(t,54,3.7,.092)+.68*Bell(t,481,.095)
     +.75*Latch(t-.024,759,grit)+.95*Latch(t-.075,373,grit)
     +Cloud(t,.191,.163)*(.52*throat+.56*rumble+.28*bp);
   }else{
    // Contact for Loaned Blade, alternating Hundred Man cuts and armoured pursuit.
    bool flurry=key==58;
    double root=key==14?441:key==76?318:variation switch{0=>388,1=>512,_=>303};
    double hit=flurry?.033:.056;
    double crack=(bark*(plate?.68:1.43)+grit*(plate?1.32:.67))*Math.Exp(-t/.012);
    y=crack+(plate?.59:.92)*Weight(t,root*.173,2.68,hit)
     +(plate?.96:.45)*Bell(t,root*(plate?1.43:1),flurry?.048:.085)
     +(.69*wake+.24*grit)*Cloud(t,.027,flurry?.036:.061);
    if(plate)y+=.51*Latch(t-.031,root*2.3,grit);
    if(key==14)y+=.45*Weight(t-.026,108,1.16,.07)+.23*Bell(t-.058,731,.087);
    if(key==76)y+=.69*Latch(t-.018,759,grit)+.47*Weight(t-.046,59,1.7,.055);
    if(flurry&&variation==2)y+=.49*Weight(t-.022,127,1.2,.041);
   }
   double fade=Math.Min(1,i/12.0)*Math.Min(1,(samples-1-i)/449.0);
   short v=(short)(24900*fade*Math.Tanh(y));
   bytes[2*i]=unchecked((byte)v);
   bytes[2*i+1]=unchecked((byte)(v>>8));
  }
  return bytes;
 }
}
