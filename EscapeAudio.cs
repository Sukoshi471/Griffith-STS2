using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[,] escapeSounds=new AudioStreamWav[3,2];
 AudioStreamPlayer escapeVoice;
 bool escapeAudioFailed;
 ulong escapeAgain;
 int escapeLast=-1;
 static int EscapeSlot(int key)=>key switch{41=>0,61=>1,90=>2,_=>-1};

 internal void EscapeTone(int key,bool paid){
  int slot=EscapeSlot(key);
  if(slot<0||escapeAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(escapeVoice);
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(live)escapeVoice.Stop();
    return;
   }
   int variant=paid?1:0;
   ulong now=Godot.Time.GetTicksMsec();
   if(escapeLast==slot*2+variant&&now<escapeAgain)return;
   escapeLast=slot*2+variant;escapeAgain=now+64;
   if(live)escapeVoice.Stop();
   else{
    escapeVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){escapeVoice.Bus=bus;break;}
    canvas.AddChild(escapeVoice);
   }
   escapeVoice.Stream=escapeSounds[slot,variant]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,
    Data=FieldAudio.Get(paid?4:0)??EscapePcm(key,paid)
   };
   escapeVoice.VolumeDb=Mathf.LinearToDb(gain*gain)-16;
   escapeVoice.Play();
  }catch(Exception ex){
   escapeAudioFailed=true;
   GD.PushWarning("[Griffith] escape audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Leave the original Ember energy attack unobscured.
 // Footfalls, wheel spacing and paper texture stay the same on either outcome.
 public static byte[] EscapePcm(int key,bool paid){
  if(EscapeSlot(key)<0)return [];
  int frames=32*((key switch{41=>268,61=>305,_=>292})+(paid?72:0));
  byte[] data=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Gust(double t,double w)=>Math.Exp(-t*t/(w*w));
  static double Ring(double t,double hz,double decay)=>t<=0?0:
   Math.Sin(tau*hz*t)*Math.Exp(-t/decay)*(1-Math.Exp(-t/.0017));
  static double Hoof(double d,double hz,double grit)=>d<=0?0:
   .74*Ring(d,hz,.028)+.34*Ring(d,2.56*hz,.014)+grit*Math.Exp(-d/.007);
  static double Board(double d,double hz,double grit)=>d<=0?0:
   .62*Ring(d,hz,.038)+.33*Ring(d,1.86*hz,.029)+.44*Ring(d,3.2*hz,.013)
   +.91*grit*Math.Exp(-d/.005);
  double root=key switch{41=>392,61=>294,_=>262};
  uint seed=0x1848ac71u^(uint)(key*7027);
  double low=0,mid=0,high=0,lp=0,bp=0,filtered=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.041*(n-low);mid+=.28*(n-mid);high+=.78*(n-high);
   double bark=mid-low,edge=high-mid;
   double f=.053+.148*Gust(t-.134,.066);
   lp+=f*bp;bp+=f*(n-lp-.37*bp);
   double y;
   if(key==41){
    // A canter crossing the listener. Leaves brush past in the suspension.
    y=.72*Hoof(t-.034,118,bark)+.65*Hoof(t-.092,151,bark)
     +.84*Hoof(t-.128,99,bark)+.54*Hoof(t-.197,112,bark)
     +(.65*bp+.33*edge)*Gust(t-.161,.053);
   }else if(key==61){
    // Uneven boards under two axles, and a small eccentric hub squeak.
    y=.61*Board(t-.026,153,bark)+.51*Board(t-.091,176,bark)
     +.72*Board(t-.144,153,bark)+.52*Board(t-.209,176,bark)
     +.73*low*Gust(t-.146,.099)
     +.17*Math.Sin(tau*t*(409+262*t))*Gust(t-.169,.047);
   }else{
    // A whole hand slips across felt. Broad water resonance underneath.
    double flicks=Gust(t-.042,.011)+Gust(t-.078,.012)+Gust(t-.108,.011)
     +Gust(t-.132,.009)+Gust(t-.151,.009);
    y=(.77*edge+.66*bark)*flicks+.65*bp*Gust(t-.111,.063)
     +.4*Ring(t-.143,131,.071)+.29*Ring(t-.171,196,.062);
   }
   if(paid){
    double d=t-(key==41?.172:key==61?.216:.195);
    y+=.43*Ring(d,root*1.5,.063)+.39*Ring(d-.041,root*2,.057);
   }
   filtered+=.46*(y-filtered);
   double fade=Math.Min(1,i/64.0)*Math.Min(1,(frames-1-i)/592.0);
   short s=(short)(22200*fade*Math.Tanh(filtered));
   data[i*2]=unchecked((byte)s);
   data[i*2+1]=unchecked((byte)(s>>8));
  }
  return data;
 }
}
