using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[] supplyToneBank=new AudioStreamWav[4];
 AudioStreamPlayer supplyToneVoice;
 bool supplyToneFailed;
 ulong supplyStrikeUntil,supplyLiftUntil;
 int supplyLiftKind=-1;

 // One accent channel beside EmberSound. A real ignition takes priority
 // over the preview, even if the player picks up Supply in the same frame.
 internal void SupplyTone(int kind){
  if(kind is <0 or >3||supplyToneFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(supplyToneVoice);
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(live)supplyToneVoice.Stop();
    return;
   }
   ulong now=Godot.Time.GetTicksMsec();
   if(now<supplyStrikeUntil)return;
   if(kind<2)supplyStrikeUntil=now+149;
   else{
    if(kind==supplyLiftKind&&now<supplyLiftUntil)return;
    supplyLiftKind=kind;supplyLiftUntil=now+125;
   }
   if(live)supplyToneVoice.Stop();
   else{
    supplyToneVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){supplyToneVoice.Bus=bus;break;}
    canvas.AddChild(supplyToneVoice);
   }
   supplyToneVoice.Stream=supplyToneBank[kind]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,
    Data=FieldAudio.Get(kind==0?32:36)??SupplyTonePcm(kind)
   };
   supplyToneVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(kind<2?-15:-20);
   supplyToneVoice.Play();
  }catch(Exception ex){
   supplyToneFailed=true;
   GD.PushWarning("[Griffith] camp supply audio unavailable: "+ex.Message);
  }
 }

 public static byte[] SupplyTonePcm(int kind){
  if(kind is <0 or >3)return [];
  int frames=32*(kind switch{0=>141,1=>149,2=>132,_=>116});
  var data=new byte[frames*2];
  const double tau=2*Math.PI;
  static double Grain(double t,double w)=>Math.Exp(-t*t/(w*w));
  static double Ring(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.0008));
  static double Split(double t,double hz,double bark)=>t<=0?0:
   .65*Ring(t,hz,.022)+.33*Ring(t,hz*2.92,.011)+1.1*bark*Math.Exp(-t/.004);
  uint seed=0x211cc1d5u^(uint)(kind*2399);
  double low=0,mid=0,high=0,lp=0,bp=0,filtered=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.041*(n-low);mid+=.27*(n-mid);high+=.77*(n-high);
   double bark=mid-low,grit=high-mid;
   double f=.056+.089*(kind==3?1-u:u);
   lp+=f*bp;bp+=f*(n-lp-.43*bp);
   double y=kind switch{
    // Steel drawn along flint, then sparks catching the tinder.
    0=>.81*grit*Grain(t-.023,.012)+.55*Ring(t-.029,990,.032)
      +.29*Ring(t-.03,1589,.017)+.51*Split(t-.061,483,bark)+.71*bp*Grain(t-.081,.029),
    // Kindling dropped onto a hollow log and the crack of a dry twig.
    1=>.82*Split(t-.013,196,bark)+.56*Split(t-.042,297,bark)
      +.54*Ring(t-.043,132,.049)+.73*lp*Grain(t-.081,.035),
    // Original pickup is 89 ms at E4. Leave its attack alone, then let
    // the warm fifth rise above the coals or brush the cold ashes away.
    2=>.61*Ring(t-.038,495,.051)+.37*Ring(t-.064,660,.033)
      +.66*bp*Grain(t-.074,.029)+.51*grit*Grain(t-.089,.006),
    _=>.78*lp*Grain(t-.059,.023)+.79*bark*Grain(t-.071,.02)
      +.34*Ring(t-.04,165,.024)
   };
   filtered+=.5*(y-filtered);
   double fade=Math.Min(1,i/55.0)*Math.Min(1,(frames-1-i)/388.0);
   short sample=(short)(22300*fade*Math.Tanh(filtered));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
