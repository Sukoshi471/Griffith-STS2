using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[,] readBladeWaves=new AudioStreamWav[4,5];
 AudioStreamPlayer readBladeVoice;
 int readBladeLast=-1;
 ulong readBladeRepeatAt;
 bool readBladeSilent;
 static int ReadBladeSlot(int key)=>key switch{37=>0,10=>1,58=>2,83=>3,_=>-1};

 // Separate from sword, cursor and paid X channels. Only confirmed block
 // or an empty resolution (after all bonuses) belongs on this channel.
 internal void ReadBladeSound(int key,int look){
  int slot=ReadBladeSlot(key);
  if(slot<0||look is <0 or >4||readBladeSilent||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(GodotObject.IsInstanceValid(readBladeVoice))readBladeVoice.Stop();
    readBladeLast=-1;
    return;
   }
   ulong now=Godot.Time.GetTicksMsec();
   if(readBladeLast==slot*5+look&&now<readBladeRepeatAt)return;
   readBladeLast=slot*5+look;
   readBladeRepeatAt=now+45;
   if(GodotObject.IsInstanceValid(readBladeVoice))readBladeVoice.Stop();
   else{
    readBladeVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){readBladeVoice.Bus=bus;break;}
    canvas.AddChild(readBladeVoice);
   }
   readBladeVoice.Stream=readBladeWaves[slot,look]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,
    Stereo=false,Data=FieldAudio.Get(6)??ReadBladePcm(key,look)
   };
   readBladeVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(key==37?-18:-12);
   readBladeVoice.Play();
  }catch(Exception ex){
   readBladeSilent=true;
   GD.PushWarning("[Griffith] blade response audio unavailable: "+ex.Message);
  }
 }

 public static byte[] ReadBladePcm(int key,int look){
  if(ReadBladeSlot(key)<0||look is <0 or >4)return [];
  int frames=32*(key switch{37=>296,10=>286,58=>302,_=>331});
  var pcm=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Bell(double t,double hz,double decay)=>
   t<0?0:Math.Sin(tau*t*hz)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.0018));
  static double Brush(double x,double width)=>Math.Exp(-x*x/(width*width));
  uint seed=0xae29073bu^(uint)(key*19579+look*7841);
  double pitch=look switch{1=>.73,2=>1.19,3=>.85,4=>.92,_=>1.0};
  double lp=0,bp=0,low=0,mid=0,filtered=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.039*(white-low);mid+=.26*(white-mid);
   double cloth=mid-low;
   double f=pitch*(key switch{
    37=>.09+.17*Brush(t-.046,.04),
    10=>.19-.134*u,
    58=>.31-.17*u,
    _=>.033+.119*u*u
   });
   lp+=f*bp;bp+=f*(white-lp-.38*bp);
   double y;
   if(key==37){
    // Bind at 19 ms. The steel track already supplies the sharp attack.
    double s=t-.015;
    y=.56*Bell(s,236*pitch,.041)+.67*cloth*Brush(s,.011)
      +.42*bp*Brush(s-.046,.042);
    y+=look switch{
     0=>.43*Bell(s,714,.079)+.26*Bell(s,1151,.051)+.11*Bell(s,1162,.046),
     1=>.51*Bell(s,132,.071)+.3*Bell(s,199,.084)+.3*lp*Brush(t-.1,.058),
     2=>.36*Bell(s,587,.086)+.35*Bell(s-.024,880,.071)+.21*Bell(s-.046,1174,.065),
     3=>.41*Bell(s,334,.05)+.16*Bell(s,343,.063)+.87*cloth*Brush(t-.066,.04),
     _=>.49*Bell(s,166,.054)+.31*Bell(s-.029,495,.065)+.55*cloth*Brush(s-.033,.015)
    };
   }else if(key==10){
    // Two leaves rotating edge-on 55 ms apart, without a locking click.
    y=(.98*cloth+.57*bp)*Brush(t-.104,.045)
     +(.59*cloth+.89*lp)*Brush(t-.159,.046);
   }else if(key==58){
    // Friction in the scabbard, no sword strike.
    double glide=Math.Sin(tau*pitch*(965*t-970*t*t));
    y=(.85*bp+.48*cloth+.22*glide)*Brush(t-.145,.073)
      +.76*cloth*Brush(t-.243,.023);
   }else{
    // Inward breath cut off as the pupil vanishes. No outgoing impulse.
    double pull=Math.Sin(tau*pitch*(163*t-158*t*t));
    y=(.84*lp+.29*pull+.38*low)*Brush(t-.217,.094)
      *Math.Clamp((.309-t)/.039,0,1);
   }
   filtered+=.42*(y-filtered);
   double fade=Math.Min(1,i/112.0)*Math.Min(1,(frames-1-i)/480.0);
   short sample=(short)(22300*fade*Math.Tanh(filtered));
   pcm[i*2]=unchecked((byte)sample);
   pcm[i*2+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
