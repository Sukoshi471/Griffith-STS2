using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[] tombWaves=new AudioStreamWav[6];
 AudioStreamPlayer tombVoice;
 int tombLastKind=-1;
 ulong tombAgain;
 bool tombAudioFailed;

 internal void TombTone(int kind){
  if(kind is <0 or >5||TestMode.IsOn||tombAudioFailed)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(tombVoice);
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(live)tombVoice.Stop();
    return;
   }
   ulong now=Godot.Time.GetTicksMsec();
   if(kind==tombLastKind&&now<tombAgain)return;
   tombLastKind=kind;tombAgain=now+58;
   if(live)tombVoice.Stop();
   else{
    tombVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){tombVoice.Bus=bus;break;}
    canvas.AddChild(tombVoice);
   }
   tombVoice.Stream=tombWaves[kind]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,Data=FieldAudio.Get(kind==0?9:5)??TombPcm(kind)
   };
   tombVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(kind switch{0=>-18,1 or 2=>-17,_=>-15});
   tombVoice.Play();
  }catch(Exception ex){
   tombAudioFailed=true;
   GD.PushWarning("[Griffith] tomb audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Each outcome is one bounded voice. The first two
 // dungeon variants share the same break, even down to the link noise.
 public static byte[] TombPcm(int kind){
  if(kind is <0 or >5)return [];
  int frames=32*(kind switch{0=>196,1=>318,2=>287,3=>218,4=>334,_=>203});
  byte[] pcm=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Puff(double t,double width)=>Math.Exp(-t*t/(width*width));
  static double Note(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.001));
  static double Link(double t,double hz,double grit)=>t<=0?0:
   .53*Note(t,hz,.041)+.31*Note(t,hz*1.72,.027)+.23*Note(t,hz*2.44,.022)
   +.21*Note(t,hz*2.51,.019)+grit*Math.Exp(-t/.006);
  static double Crack(double t,double hz,double grit)=>t<=0?0:
   .62*Note(t,hz,.046)+.33*Note(t,2.64*hz,.028)+1.1*grit*Math.Exp(-t/.009);
  uint seed=0x6caf01a3u^(uint)((kind==4?3:kind)*3541);
  double bass=0,mid=0,treble=0,lp=0,bp=0,outlet=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/32000;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   bass+=.038*(white-bass);mid+=.25*(white-mid);treble+=.78*(white-treble);
   double grain=mid-bass,edge=treble-mid;
   double f=kind==1?.045+.59*t:.045+.106*Puff(t-.082,.052);
   lp+=f*bp;bp+=f*(white-lp-.37*bp);
   double y;
   if(kind==0){
    // Fine ash settling back onto stone.
    y=(.87*lp+.64*grain)*Puff(t-.062,.043)+.39*Note(t-.047,123.5,.042)
     +.51*grain*Puff(t-.125,.018);
   }else if(kind==1){
    // The original energy chime has the attack. Fire circles it and rises.
    double spin=.71+.29*Math.Cos(tau*(6*t+21*t*t));
    y=spin*(.86*bp+.48*grain)*Puff(t-.137,.081)
     +.43*Note(t-.087,370,.073)+.46*Note(t-.146,494,.062)
     +.39*Note(t-.204,741,.044);
   }else if(kind==2){
    // Staggered fracture followed by displaced air, leaving the blade
    // impact itself to the vanguard's confirmed damage cue.
    y=.72*Crack(t-.026,91,grain)+.79*Crack(t-.061,118,grain)
     +.41*Crack(t-.098,211,edge)+(.87*lp+.61*bass)*Puff(t-.143,.067)
     +.42*Note(t-.073,74,.069);
   }else{
    y=kind==5?0:.53*Link(t-.009,721,edge)+.84*Link(t-.044,485,grain)
     +.55*Crack(t-.043,121,grain)+.46*Link(t-.095,624,edge);
    if(kind!=3){
     // Paper alone must not imply an exhaust when no chain was broken.
     double d=t-(kind==4?.131:0);
     if(d>0)y+=(.78*grain+.6*edge)*(Puff(d-.034,.014)+Puff(d-.083,.016))
      +.59*bp*Puff(d-.067,.041)+.38*Note(d-.054,294,.05)+.33*Note(d-.108,441,.035);
    }
   }
   outlet+=.45*(y-outlet);
   double fade=Math.Min(1,i/52.0)*Math.Min(1,(frames-1-i)/509.0);
   short sample=(short)(22200*fade*Math.Tanh(outlet));
   pcm[2*i]=unchecked((byte)sample);
   pcm[2*i+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
