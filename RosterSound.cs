using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public static partial class Camp {
 const int RosterRate=32000;
 static readonly AudioStreamWav[,] rosterBank=new AudioStreamWav[12,3];

 // One voice per shop, tied to the lifetime of its UI. Only call after a
 // completed hire or formation change, never when selecting a replacement.
 internal static void RosterSound(Node parent,int id,int cue){
  if(id is <0 or >11||cue is <0 or >2||TestMode.IsOn||!GodotObject.IsInstanceValid(parent))return;
  try{
   if(!parent.IsInsideTree()||parent.IsQueuedForDeletion())return;
   var voice=parent.GetNodeOrNull<AudioStreamPlayer>("HawkRosterVoice");
   voice?.Stop();
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   var wave=rosterBank[id,cue]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=RosterRate,
    Stereo=false,Data=FieldAudio.Get(cue==0?30:35)??RosterPcm(id,cue)
   };
   if(voice==null){
    voice=new AudioStreamPlayer{Name="HawkRosterVoice",MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    parent.AddChild(voice);
   }
   voice.Stream=wave;
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)-(cue switch{0=>15,1=>16,_=>18});
   voice.Play();
  }catch(Exception ex){
   GD.PushWarning("[Griffith] roster sound unavailable: "+ex.Message);
  }
 }

 // S16LE mono. The familiar weapon or garment starts each gesture.
 // Hire leaves the first 45 ms free for the shop's own purchase sound.
 public static byte[] RosterPcm(int id,int cue){
  if(id is <0 or >11||cue is <0 or >2)return [];
  int ms=cue switch{0=>296,1=>193,_=>167};
  int frames=ms*(RosterRate/1000);
  var data=new byte[2*frames];
  const double tau=2*Math.PI;
  static double Gust(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Note(double d,double hz,double decay=.053)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Plate(double d,double hz)=>.61*Note(d,hz)+.31*Note(d,hz*1.67,.031)
   +.24*Note(d,hz*2.56,.023)+.17*Note(d,hz*2.63,.021);
  static double Fall(double d,double hz,double bend,double decay)=>
   d<0?0:Math.Sin(tau*(hz*d+bend*(1-Math.Exp(-d/.009))))*Math.Exp(-d/decay);
  static double Tap(double d,double hz,double grit)=>d<0?0:
   .69*Fall(d,hz,.67,.026)+1.22*grit*Math.Exp(-d/.008);
  uint seed=0x2bd93761u^(uint)(id*1721);
  int delay=cue==0?RosterRate*45/1000:0;
  double low=0,mid=0,lp=0,bp=0,a=0,b=0;
  for(int i=delay;i<frames;i++){
   double t=(double)(i-delay)/RosterRate;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.05*(white-low);mid+=.29*(white-mid);
   double dust=mid-low;
   double f=.056+.144*Gust(t-.049,.03);
   lp+=f*bp;bp+=f*(white-lp-.36*bp);
   double air=bp+.46*low;
   double y=id switch{
    // Guts: blade set down. Casca: forearm guard and short cloak.
    0=>.92*Tap(t-.009,81,dust)+.73*Plate(t-.017,291)+.39*Note(t-.025,146),
    1=>.69*air*Gust(t-.028,.021)+.73*Plate(t-.039,554)+.55*Tap(t-.044,169,dust),
    // Judeau: two knife fittings. Pippin: grounded shaft and broad haft.
    2=>.61*Plate(t-.009,879)+.58*Plate(t-.041,1107)+.39*air*Gust(t-.031,.018),
    3=>.85*Tap(t-.011,71,low)+.67*Tap(t-.047,123,dust)+.43*Note(t-.044,207),
    // Corkus: half draw. Rickert: hammer and rebound.
    4=>.68*Tap(t-.008,224,dust)+.96*dust*Gust(t-.039,.021)+.66*Plate(t-.054,698),
    5=>.73*Tap(t-.013,152,dust)+.73*Plate(t-.016,622)+.46*Plate(t-.061,932),
    // Gaston: marching pair. Zodd: wing and descending throat tone.
    6=>.69*Tap(t-.007,143,dust)+.77*Tap(t-.052,112,dust)+.49*Note(t-.056,294),
    7=>.73*Fall(t-.003,73,2.34,.049)+.47*Fall(t-.01,148,1.26,.056)+.61*air*Gust(t-.057,.032),
    // Grunbeld: adjacent crystal plates. Locus: armoured hoof and lance.
    8=>.64*Tap(t-.01,89,dust)+.61*Plate(t-.019,452)+.53*Plate(t-.037,463),
    9=>.64*Tap(t-.007,167,dust)+.71*Tap(t-.032,137,dust)+.61*Plate(t-.046,793),
    // Irvine: a loose bowstring. Rakshas: fabric and a hollow mask.
    10=>.69*Fall(t-.011,219,.37,.071)+.43*Note(t-.013,658,.044)+.32*Note(t-.038,441),
    _=>.86*air*(Gust(t-.02,.014)+Gust(t-.052,.019))+.64*Plate(t-.066,681)
   };
   y+=cue switch{
    0=>.41*Note(t-.076,293.66,.078)+.41*Note(t-.114,440,.068)+.4*Note(t-.148,587.33),
    1=>.45*Note(t-.062,329.63)+.46*Note(t-.099,493.88),
    _=>.42*Note(t-.051,329.63)+.46*Note(t-.088,220)
   };
   a+=.43*(y-a);b+=.43*(a-b);
   double fade=Math.Min(1,(i-delay)/32.0)*Math.Min(1,(frames-1-i)/480.0);
   short sample=(short)(21600*fade*Math.Tanh(b));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
