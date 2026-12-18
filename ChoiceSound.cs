using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 public static int ChoiceLeadMs(int key)=>key switch{
  4=>139,23=>166,43=>154,44=>125,59=>178,63=>132,
  73=>164,75=>149,82=>117,84=>186,87=>172,_=>0
 };
 static bool ChoiceCueValid(int key,int cue)=>key==-1
  ?cue is >=0 and <=5
  :(cue is -2 or -1)&&ChoiceLeadMs(key)>0;
 readonly ulong[] choiceUntil=new ulong[6];
 bool choiceAudioFailed;

 internal void ChoiceSound(int key,int cue){
  if(muted||choiceAudioFailed||TestMode.IsOn||!ChoiceCueValid(key,cue))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   if(cue>=0){
    // One audible confirmation for simultaneous upgrades or a batch draw.
    ulong now=Godot.Time.GetTicksMsec();
    if(now<choiceUntil[cue])return;
    choiceUntil[cue]=now+55;
   }
   // Guard and Ember reserve -2..4 and 8..11 in this same bank.
   var tag=(key,cue+20);
   if(!guardBank.TryGetValue(tag,out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?33:34)??ChoicePcm(key,cue)};
    guardBank.Add(tag,wave);
   }
   int slot=cue<0?0:2;
   for(int i=0;i<guardVoices.Length;i++){
    int j=(slot+i)%guardVoices.Length;
    if(!GodotObject.IsInstanceValid(guardVoices[j])||!guardVoices[j].Playing){slot=j;break;}
   }
   var voice=guardVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=guardVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=wave;
   voice.PitchScale=cue==-1?Rate:1;
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(cue switch{-2=>-17,-1=>-15,_=>-14});
   voice.Play();
  }catch(Exception ex){
   choiceAudioFailed=true;
   GD.PushWarning("[Griffith] choice audio unavailable: "+ex.Message);
  }
 }

 // 32 kHz mono S16LE. Selection prompts contain no confirmation sound.
 // Cues 3, 4 and 5 share the same paper onset, even when heard in isolation.
 public static byte[] ChoicePcm(int key,int cue){
  if(!ChoiceCueValid(key,cue))return [];
  int ms=cue switch{
   -2=>87,-1=>ChoiceLeadMs(key),0=>117,1=>134,2=>173,3=>109,4=>180,_=>188
  };
  const double tau=Math.PI*2;
  static double Swell(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Pluck(double d,double hz,double decay=.049)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Chime(double d,double hz)=>.6*Pluck(d,hz,.056)+.29*Pluck(d,1.59*hz,.036)
   +.24*Pluck(d,2.64*hz,.027)+.18*Pluck(d,2.69*hz,.023);
  static double Tap(double d,double hz,double dust)=>d<0?0:
   .69*Math.Sin(tau*(hz*d+.75*(1-Math.Exp(-d/.007))))*Math.Exp(-d/.024)
   +1.22*dust*Math.Exp(-d/.009);
  static double Clasp(double d,double dust)=>.74*Tap(d,151,dust)+.62*Chime(d,311)
   +.51*Chime(d-.026,466);
  int frames=ms*(GuardRate/1000);
  byte[] data=new byte[frames*2];
  uint seed=0x7514da07u^(uint)((key+1)*379+Math.Min(cue+2,5)*9181);
  double hz=key switch{
   4=>392,23=>277,43=>330,44=>220,59=>247,63=>370,73=>196,
   75=>294,82=>415,84=>440,87=>349,_=>262
  };
  double low=0,mid=0,lp=0,bp=0,smooth=0,b=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   low+=.058*(white-low);mid+=.33*(white-mid);
   double dust=mid-low;
   double f=.057+.183*(cue<0?u:Math.Max(0,1-t/.11));
   lp+=f*bp;bp+=f*(white-lp-.32*bp);
   double paper=.77*bp+.73*dust+.23*(white-mid);
   double y;
   switch(cue){
    case -2:
     y=.73*paper*Swell(t-.026,.017)+.52*Chime(t-.012,hz)
      +.35*Pluck(t-.037,hz*1.5,.031);
     break;
    case -1:
     y=.48*paper*Swell(u-.6,.22);
     y+=key switch{
      // A distant bell, a low heartbeat, a dawn breeze.
      4=>.69*Chime(t-.008,hz)+.31*Chime(t-.064,hz*1.49),
      23=>.79*Tap(t-.013,104,low)+.67*Tap(t-.072,82,dust)+.38*Pluck(t-.03,hz),
      43=>.68*bp*Swell(u-.32,.22)+.49*Pluck(t-.069,hz),
      // Fingers lock in sequence. Footfalls spiral downward.
      44=>.62*Chime(t-.007,667)+.65*Chime(t-.034,514)+.73*Tap(t-.069,137,dust),
      59=>.71*Tap(t-.008,192,dust)+.65*Tap(t-.054,151,dust)
       +.52*Tap(t-.092,119,dust)+.43*Tap(t-.123,88,dust),
      63=>.6*Pluck(t,493,.037)+.58*Pluck(t-.046,hz)+.47*paper*Swell(u-.73,.163),
      73=>.9*Tap(t-.029,72,dust)+.66*Tap(t-.065,134,dust)+.55*Tap(t-.098,293,dust),
      75=>.71*Chime(t-.007,hz)+.53*Chime(t-.041,hz*1.5)+.49*Tap(t-.047,97,low),
      82=>.77*bp*Swell(u-.23,.118)+.63*bp*Swell(u-.76,.137)+.55*Tap(t-.042,163,dust),
      84=>.55*Pluck(t-.004,220,.083)+.52*Pluck(t-.042,330,.081)
       +.49*Pluck(t-.079,hz,.069)+.39*Chime(t-.103,554),
      _=>.51*Pluck(t-.013,523,.081)+.44*Pluck(t-.052,hz,.082)+.46*bp*Swell(u-.69,.219)
     };
     break;
    case 0: // Card lands squarely on top of the stack.
     y=.77*paper*Swell(t-.029,.019)+.91*Tap(t-.056,143,dust);
     break;
    case 1:
     y=Clasp(t-.009,dust);
     break;
    case 2: // Hammer and rising tempered ring.
     y=.86*Tap(t-.005,139,dust)+.74*Chime(t-.018,415)+.62*Chime(t-.062,622);
     break;
    default:
     y=.89*paper*(Swell(t-.018,.011)+Swell(t-.046,.016))+.73*Tap(t-.026,189,dust);
     if(cue==4)y+=.56*Pluck(t-.058,440)+.57*Pluck(t-.091,660);
     if(cue==5)y+=Clasp(t-.063,dust);
     break;
   }
   smooth+=.43*(y-smooth);b+=.43*(smooth-b);
   double fade=Math.Min(1,i/29.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(b));
   data[2*i]=unchecked((byte)value);
   data[2*i+1]=unchecked((byte)(value>>8));
  }
  return data;
 }
}
