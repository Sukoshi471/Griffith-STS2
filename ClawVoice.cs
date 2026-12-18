using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 const int ClawRate=32000;
 static readonly AudioStreamWav[,] clawWaves=new AudioStreamWav[5,3];
 AudioStreamPlayer clawUiVoice;
 bool clawUiFailed;
 int clawLastLook=-1,clawLastCue=-1;
 ulong clawRepeatAt;

 // The cursor owns one monophonic channel. In particular, cancelling a
 // fresh lock must never stop an impact still ringing on talonVoices.
 internal void ClawVoice(int look,int cue){
  if(look is <0 or >4||cue is <0 or >2||clawUiFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(GodotObject.IsInstanceValid(clawUiVoice))clawUiVoice.Stop();
    clawLastCue=-1;
    return;
   }
   ulong now=Godot.Time.GetTicksMsec();
   // Suppress only repeated notifications of the very same state.
   if(clawLastCue==cue&&clawLastLook==look&&now<clawRepeatAt)return;
   clawLastCue=cue;clawLastLook=look;clawRepeatAt=now+38;
   if(GodotObject.IsInstanceValid(clawUiVoice))clawUiVoice.Stop();
   else{
    clawUiVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){clawUiVoice.Bus=bus;break;}
    canvas.AddChild(clawUiVoice);
   }
   var wave=clawWaves[look,cue]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=ClawRate,
    Stereo=false,Data=FieldAudio.Get(cue==0?(look==0?21:23):cue==1?(look==0?22:24):look==0?3:35)??ClawPcm(look,cue)
   };
   clawUiVoice.Stream=wave;
   clawUiVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(cue switch{0=>-17,1=>-13,_=>-15});
   clawUiVoice.Play();
  }catch(Exception ex){
   clawUiFailed=true;
   GD.PushWarning("[Griffith] claw cursor audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. The 78 ms lock ends before even a linked 82 ms
 // approach. No attack transients are anticipated by these cursor sounds.
 public static byte[] ClawPcm(int look,int cue){
  if(look is <0 or >4||cue is <0 or >2)return [];
  int ms=cue switch{0=>86,1=>171,_=>78};
  int frames=ms*(ClawRate/1000);
  var data=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Puff(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Ring(double t,double hz,double decay)=>
   t<0?0:Math.Sin(tau*hz*t)*Math.Exp(-t/decay);
  static double Shell(double t,double hz)=>
   .55*Ring(t,hz,.044)+.31*Ring(t,1.63*hz,.032)
    +.23*Ring(t,2.56*hz,.022)+.19*Ring(t,2.61*hz,.019);
  static double Bend(double t,double hz,double shift,double decay)=>
   t<0?0:Math.Sin(tau*(hz*t+shift*(1-Math.Exp(-t/.011))))*Math.Exp(-t/decay);
  static double Buckle(double t,double hz,double grit)=>
   t<0?0:.63*Bend(t,hz,.62,.026)+1.23*grit*Math.Exp(-t/.007);
  uint seed=0x783faf1bu^(uint)(look*7589+cue*6037);
  double low=0,mid=0,high=0,lp=0,bp=0,a=0,b=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/ClawRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.053*(white-low);mid+=.28*(white-mid);high+=.84*(white-high);
   double cloth=mid-low,edge=high-mid;
   double f=.057+.198*(cue==1?u:1-u);
   lp+=f*bp;bp+=f*(white-lp-.31*bp);
   double air=bp+.48*low;
   double y;
   if(cue==0){
    // Short falling replies: sheath, contracting rift, feather, cloth, reins.
    y=look switch{
     0=>.74*edge*Puff(t-.017,.012)+.69*Buckle(t-.028,267,cloth)+.37*Shell(t-.031,687),
     1=>.76*Bend(t,91,2.21,.023)+.78*air*Puff(t-.031,.017),
     2=>.5*Ring(t,880,.024)+.62*Ring(t-.017,587,.029)+.52*air*Puff(t-.027,.016),
     3=>.93*cloth*Puff(t-.019,.016)+.63*Shell(t-.024,234)+.42*low,
     _=>.71*Buckle(t-.006,143,cloth)+.63*Buckle(t-.037,94,low)+.31*Shell(t-.041,394)
    };
   }else if(cue==1){
    // Wounded Griffith never draws a sword. Hear the bandages and hollow
    // iron mask when seated, then saddle leather and stirrup when mounted.
    y=look switch{
     0=>.54*Shell(t-.006,896)+(.83*edge+.59*air)*Puff(t-.061,.032)
      +.51*Shell(t-.081,1231),
     1=>.58*Bend(t,107,2.41,.077)+.4*Bend(t-.025,162,1.56,.059)
      +.87*air*Puff(t-.097,.036),
     2=>.58*Ring(t,440,.071)+.53*Ring(t-.035,660,.062)
      +.44*Ring(t-.066,880,.054)+.67*air*Puff(t-.078,.042),
     3=>.84*(air+.48*cloth)*Puff(t-.06,.038)+.57*Shell(t-.023,296)
      +.44*Ring(t-.083,153,.047),
     _=>.73*Buckle(t-.009,139,cloth)+.58*Buckle(t-.055,181,cloth)
      +.49*Shell(t-.073,493)+.76*cloth*Puff(t-.087,.036)
    };
   }else{
    // A single point of focus, not a confirmation of damage.
    y=look switch{
     0=>.61*Shell(t,903)+.51*Ring(t-.014,1355,.025),
     1=>.61*Bend(t,206,2.31,.021)+.47*Ring(t-.013,311,.031)+.47*air*Puff(t-.026,.014),
     2=>.59*Ring(t,739.99,.026)+.61*Ring(t-.013,1108.73,.031)+.33*Ring(t-.024,1480,.022),
     3=>.67*Shell(t,369)+.42*Ring(t-.016,375,.029)+.52*cloth*Puff(t-.014,.01),
     _=>.61*Buckle(t-.004,211,cloth)+.62*Shell(t-.017,587)
    };
   }
   a+=.51*(y-a);b+=.51*(a-b);
   double fade=Math.Min(1,i/24.0)*Math.Min(1,(frames-1-i)/352.0);
   short sample=(short)(22100*fade*Math.Tanh(b));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
