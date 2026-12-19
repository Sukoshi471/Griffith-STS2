using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int BandRate=32000;
 static readonly Dictionary<(int id,bool sworn),AudioStreamWav> bandBank=new();
 readonly AudioStreamPlayer[] bandVoices=new AudioStreamPlayer[3];
 int bandSlot;
 bool bandAudioFailed;

 // Trigger on entrance. Retune the resonators, never the sample playback
 // speed: both versions must still land on the same frame of the animation.
 internal void BandSound(int id,bool sworn){
  if(id is <1 or >6||muted||bandAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   if(!bandBank.TryGetValue((id,sworn),out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=BandRate,Stereo=false,Data=FieldAudio.Get(id switch{1=>61,2=>41,3=>31,4=>62,5=>30,_=>sworn?63:32})};
    bandBank.Add((id,sworn),wave);
   }
   int slot=bandSlot;
   bandSlot=(bandSlot+1)%bandVoices.Length;
   var voice=bandVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=bandVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=wave;
   voice.PitchScale=Rate/1.3f;
   voice.VolumeDb=CombatDb(gain)+(id switch{3=>-12f,5=>-15f,_=>-13f});
   voice.Play();
  }catch(Exception e){
   bandAudioFailed=true;
   GD.PushWarning("[Griffith] band audio unavailable: "+e.Message);
  }
 }

 static byte[] BandPcm(int id,bool sworn){
  var (contact,length,note)=id switch{
   1=>(184,460,587.33),2=>(290,435,880.0),3=>(320,640,293.66),
   4=>(176,400,739.99),5=>(255,550,440.0),6=>(212,460,369.99),
   _=>throw new ArgumentOutOfRangeException(nameof(id))
  };
  const double tau=Math.PI*2;
  static double Ring(double t,double hz,double decay)=>
   t<0?0:Math.Sin(tau*hz*t)*Math.Exp(-t/decay);
  static double Plate(double t,double hz,double decay)=>
   .61*Ring(t,hz,decay)+.34*Ring(t,hz*1.57,decay*.65)
    +.3*Ring(t,hz*2.63,decay*.47)+.22*Ring(t,hz*2.67,decay*.44);
  static double PulseAt(double t,double center,double width){
   double d=(t-center)/width;
   return Math.Exp(-d*d);
  }
  static double Knock(double t,double hz,double dust)=>
   t<0?0:.84*Math.Sin(tau*(t*hz+.92*(1-Math.Exp(-t/.006))))*Math.Exp(-t/.037)
    +1.61*dust*Math.Exp(-t/.011);
  int count=length*(BandRate/1000);
  byte[] bytes=new byte[count*2];
  uint seed=0x38eda43fu^(uint)(id*6871);
  double body=0,mid=0,edge=0,air=0,lo=0;
  double tune=sworn?1.122462048:1;
  for(int i=0;i<count;i++){
   double t=(double)i/BandRate,d=t-contact*.001;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   body+=.052*(white-body);mid+=.24*(white-mid);edge+=.83*(white-edge);
   double grit=edge-mid,cloth=mid-body;
   double f=.055+.172*PulseAt(d,-.039,.06);
   lo+=f*air;air+=f*(white-lo-.32*air);
   double y;
   switch(id){
    case 1: // Casca: cloak whip, forearm guard, a short blade singing over it.
     y=(.73*air+.53*cloth)*PulseAt(d,-.057,.06)
      +Knock(d,137,cloth)+.85*Plate(d,642*tune,.071)
      +.35*Plate(d-.036,1063*tune,.05);
     break;
    case 2: // Judeau: wrist releases at 170 ms. A spinning knife strikes the target.
     y=.44*Plate(t-.17,1497*tune,.029)
      +(.67+.39*Math.Cos(tau*34*d))*(air+.67*grit)*PulseAt(d,-.058,.046)
      +.69*Knock(d,241,cloth)+.62*Plate(d,1141*tune,.041)
      +.73*grit*PulseAt(d,.053,.018);
     break;
    case 3: // Pippin: boot plant then the much heavier braced haft.
     y=.59*Knock(t-.071,81,cloth)+.57*(air+body)*PulseAt(d,-.073,.084)
      +1.29*Knock(d,63,cloth)+.54*Plate(d,203*tune,.089)
      +.51*Knock(d-.049,94,body)+1.13*body*PulseAt(d,.052,.081);
     break;
    case 4: // Corkus: scabbard catch, short draw, rising energy shimmer.
     y=.53*Knock(t-.044,187,cloth)+.74*grit*PulseAt(d,-.053,.048)
      +.77*Plate(d,839*tune,.063)+.58*Ring(d-.035,988*tune,.048)
      +.44*Ring(d-.078,1318*tune,.045);
     break;
    case 5: // Rickert: hammer, anvil resonance, rebound and scattered sparks.
     y=.68*air*PulseAt(d,-.05,.043)+.88*Knock(d,102,grit)
      +1.04*Plate(d,784*tune,.11)+.49*Plate(d-.079,1174*tune,.067)
      +.54*grit*(PulseAt(d,.046,.007)+PulseAt(d,.123,.012));
     break;
    default: // Gaston: shoulder tap, two marching beats and a card sliding free.
     y=.59*Knock(t-.038,187,cloth)+.51*Knock(t-.113,117,body)
      +(.58*air+.82*grit)*PulseAt(d,-.021,.036)+.79*Knock(d,152,cloth)
      +.42*Ring(d,294*tune,.073)+.38*Ring(d-.062,440*tune,.062);
     break;
   }
   // Distinct voices within one D-major chord during a sworn team action.
   if(sworn)y+=.33*Ring(d-.024,note,.086)+.22*Ring(d-.062,note*2,.061);
   double fade=Math.Min(1,i/24.0)*Math.Min(1,(count-1-i)/512.0);
   short v=(short)(24300*fade*Math.Tanh(y));
   bytes[2*i]=unchecked((byte)v);
   bytes[2*i+1]=unchecked((byte)(v>>8));
  }
  return bytes;
 }
}
