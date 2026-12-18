using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int RevealRate=32000;
 static readonly AudioStreamWav[] revealTones=new AudioStreamWav[5];
 readonly AudioStreamPlayer[] revealPlayers=new AudioStreamPlayer[5];
 bool revealAudioFailed;

 // One slot per simultaneous transformation. These voices never steal the
 // Foley players used by PlayWave or the strikes following the reveal.
 internal void RevealSound(int id){
  if(id is <7 or >11||muted||revealAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   int slot=id-7;
   var sound=revealTones[slot]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=RevealRate,
    Stereo=false,Data=FieldAudio.Get(9)??RevealPcm(id)
   };
   var voice=revealPlayers[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=revealPlayers[slot]=new AudioStreamPlayer{MaxPolyphony=1,Stream=sound};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   int count=1;
   foreach(var v in revealPlayers)
    if(v!=voice&&GodotObject.IsInstanceValid(v)&&v.Playing)count++;
   float db=Mathf.LinearToDb(gain*gain/MathF.Sqrt(count))-15;
   foreach(var v in revealPlayers)
    if(GodotObject.IsInstanceValid(v)&&v.Playing)v.VolumeDb=db;
   voice.VolumeDb=db;
   voice.Play();
  }catch(Exception ex){
   revealAudioFailed=true;
   GD.PushWarning("[Griffith] apostle tone unavailable: "+ex.Message);
  }
 }

 // The original transformation WAV already owns the 120 and 282 ms attacks.
 // Sustain the changed silhouette from the flash (.45 * .86s) to the handoff.
 static byte[] RevealPcm(int id){
  if(id is <7 or >11)throw new ArgumentOutOfRangeException(nameof(id));
  const double tau=2*Math.PI;
  const int size=RevealRate*86/100;
  byte[] bytes=new byte[2*size];
  static double Peak(double t,double center,double width){
   double d=(t-center)/width;
   return Math.Exp(-d*d);
  }
  static double Ring(double t,double hz,double decay)=>
   t<0?0:Math.Sin(tau*hz*t)*Math.Exp(-t/decay);
  static double Crystal(double t,double hz)=>
   .59*Ring(t,hz,.102)+.34*Ring(t,hz*1.012,.083)+.27*Ring(t,hz*2.72,.053);
  static double Hoof(double t,double hz,double dirt)=>t<0?0:
   (Ring(t,hz,.031)+.5*Ring(t,hz*3.71,.012)+1.45*dirt*Math.Exp(-t/.008));
  static double Bow(double t,double hz)=>t<0?0:
   (Math.Sin(tau*(hz*t+.48*(1-Math.Exp(-t/.014))))+.35*Math.Sin(tau*hz*3.028*t)
    +.29*Math.Sin(tau*hz*5.088*t))*Math.Exp(-t/.091);
  uint rng=0x39d8845bu^(uint)(id*2053);
  double bass=0,mid=0,high=0,lp=0,bp=0;
  for(int i=0;i<size;i++){
   double t=(double)i/RevealRate;
   rng^=rng<<13;rng^=rng>>17;rng^=rng<<5;
   double white=rng/2147483648.0-1;
   bass+=.043*(white-bass);mid+=.26*(white-mid);high+=.79*(white-high);
   double dirt=mid-bass,hiss=high-mid;
   double f=.045+.21*Peak(t,.407,.123);
   lp+=f*bp;bp+=f*(white-lp-.29*bp);
   double y;
   switch(id){
    case 7: // Zodd: laryngeal growl breaks into two wing downstrokes.
     double p=tau*(128*t-44*t*t+.037*Math.Sin(tau*19*t));
     double throat=Math.Tanh(1.6*Math.Sin(p)+.96*Math.Sin(2.06*p)
      +.59*Math.Sin(5.15*p)+.72*bass);
     y=.68*throat*Peak(t,.488,.141)
      +(.92*bp+.53*dirt)*(Peak(t,.398,.04)+Peak(t,.631,.069));
     break;
    case 8: // Grunbeld: heavy stone plates interlock, then crystalline overtones split.
     y=.88*Hoof(t-.394,84,dirt)+.79*Hoof(t-.465,61,dirt)
      +.72*Crystal(t-.417,452)+.59*Crystal(t-.479,683)
      +.56*Crystal(t-.523,1128)+.38*Crystal(t-.57,1431)+1.37*bass*Peak(t,.541,.092);
     break;
    case 9: // Locus: galloping hooves resolve into a continuous, rising silver edge.
     y=.58*Hoof(t-.344,147,dirt)+.68*Hoof(t-.405,119,dirt)
      +.84*Hoof(t-.514,101,dirt)+.73*Hoof(t-.559,136,dirt)
      +(.33*Math.Sin(tau*(126*t+571*t*t))+.62*bp)*Peak(t,.49,.109)
      +.52*Crystal(t-.584,862);
     break;
    case 10: // Irvine: sinew under increasing tension, a twang and a quiet sympathetic string.
     y=(.56*dirt+.94*bass)*Peak(t,.393,.101)*(.71+.29*Math.Sin(tau*45*t))
      +.78*Bow(t-.477,181)+.44*Bow(t-.496,362)+.31*Bow(t-.559,544)
      +.64*bp*Peak(t,.543,.054);
     break;
    default: // Rakshas: cloth draws inward in three breaths. Hollow porcelain answers.
     y=(.82*bp+.49*hiss)*(Peak(t,.303,.027)+Peak(t,.385,.042)+Peak(t,.503,.065))
      +.65*Crystal(t-.583,763)+.43*Crystal(t-.621,1134)
      +(.39*Math.Sin(tau*(291*t-98*t*t))+.79*bass)*Peak(t,.654,.064);
     break;
   }
   double fade=Math.Clamp((t-.156)/.174,0,1)*Math.Min(1,(size-1-i)/2432.0);
   short v=(short)(20500*fade*Math.Tanh(y));
   bytes[2*i]=unchecked((byte)v);
   bytes[2*i+1]=unchecked((byte)(v>>8));
  }
  return bytes;
 }
}
