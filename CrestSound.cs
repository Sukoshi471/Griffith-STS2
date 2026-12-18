using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 public static int CrestLeadMs(int key)=>key switch{
  50=>145,51=>138,52=>167,53=>129,54=>122,55=>151,56=>141,
  77=>179,78=>155,79=>137,80=>174,81=>187,86=>161,_=>0
 };
 bool crestAudioFailed;
 ulong crestQuietUntil;

 internal void CrestSound(int key,int cue){
  if(muted||crestAudioFailed||TestMode.IsOn||cue is < -2 or >0||CrestLeadMs(key)==0)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   // Multiple passives can fire in a single frame. A quiet response should
   // never steal a block, draw or strike, or become its own drum roll.
   ulong now=Godot.Time.GetTicksMsec();
   if(cue==0&&now<crestQuietUntil)return;
   int slot=key==52&&cue==-1?3:0;
   bool idle=false;
   for(int i=0;i<guardVoices.Length;i++){
    int j=(slot+i)%guardVoices.Length;
    if(!GodotObject.IsInstanceValid(guardVoices[j])||!guardVoices[j].Playing){
     slot=j;idle=true;break;
    }
   }
   if(cue==0&&!idle)return;
   // Slots 48..50 are above the shared Guard through March tags.
   var tag=(key,cue+50);
   if(!guardBank.TryGetValue(tag,out var wave)){
    wave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?35:36)??CrestPcm(key,cue)};
    guardBank.Add(tag,wave);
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
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+(cue switch{-2=>-17,-1=>key==52?-13:-15,_=>-22});
   voice.Play();
   if(cue==0)crestQuietUntil=now+104;
  }catch(Exception ex){
   crestAudioFailed=true;
   GD.PushWarning("[Griffith] crest audio unavailable: "+ex.Message);
  }
 }

 // The sword falls 210 ms after the reveal on card 52. One continuous
 // wave keeps its 167 ms lead, drop and 128 ms decay on the same tempo.
 public static byte[] CrestPcm(int key,int cue){
  int lead=CrestLeadMs(key);
  if(lead==0||cue is < -2 or >0)return [];
  int ms=cue switch{-2=>79,-1=>key==52?lead+210+128:lead,_=>78};
  int frames=ms*(GuardRate/1000);
  var data=new byte[2*frames];
  const double tau=2*Math.PI;
  static double Air(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Tone(double d,double hz,double length=.048)=>
   d<0?0:Math.Sin(tau*d*hz)*Math.Exp(-d/length);
  static double Steel(double d,double hz)=>.59*Tone(d,hz)+.36*Tone(d,hz*1.71,.037)
   +.24*Tone(d,hz*2.51,.024)+.2*Tone(d,hz*2.57,.022);
  static double Knock(double d,double hz,double grit)=>d<0?0:
   .74*Math.Sin(tau*(hz*d+.78*(1-Math.Exp(-d/.006))))*Math.Exp(-d/.026)
   +1.36*grit*Math.Exp(-d/.008);
  double root=key switch{
   50=>392,51=>293.66,52=>196,53=>329.63,54=>246.94,55=>493.88,56=>369.99,
   77=>440,78=>220,79=>261.63,80=>349.23,81=>523.25,_=>311.13
  };
  uint seed=0x302c9b8bu^(uint)(key*7529+(cue+2)*317);
  double low=0,mid=0,bp=0,lp=0,first=0,second=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.047*(n-low);mid+=.29*(n-mid);
   double cloth=mid-low,f=.052+.139*(cue==-1?u:1-u);
   lp+=f*bp;bp+=f*(n-lp-.35*bp);
   double wind=bp+.46*low;
   double y;
   if(cue==0){
    // A rounded fragment of the card's pitch, with no attack transient.
    y=(.53*Math.Sin(tau*root*t)+.17*Math.Sin(tau*root*1.5*t)+.12*wind)*Air(t-.026,.018);
   }else if(cue==-2){
    y=.56*Steel(t-.006,root)+.66*wind*Air(t-.035,.018)+.34*Knock(t-.039,root*.48,cloth);
   }else if(key==52){
    double d=t-(lead+210)*.001;
    y=.68*Steel(t-.018,root*1.5)+.53*wind*Air(t-.103,.039)
     +.46*Tone(t-.154,root,.087)+.79*wind*Air(d+.048,.029);
    if(d>=0)y+=1.18*Knock(d,66,cloth)+.89*Steel(d,371)+.64*Tone(d,88,.065)
     +.48*Steel(d-.021,237);
   }else{
    y=.38*wind*Air(u-.65,.199);
    y+=key switch{
     // Commander's call, a pair of shields, turning pages, shuffle, three
     // rapier exchanges, then a hammer strike and a short anvil rebound.
     50=>.67*Tone(t-.006,root)+.53*Tone(t-.054,root*1.5)+.56*cloth*Air(u-.41,.15),
     51=>.69*Knock(t-.008,121,cloth)+.59*Knock(t-.053,153,cloth)+.62*Steel(t-.057,root),
     53=>.8*(wind+.64*cloth)*(Air(t-.027,.016)+Air(t-.071,.019))+.45*Tone(t-.067,root),
     54=>.84*cloth*(Air(t-.02,.011)+Air(t-.037,.009)+Air(t-.054,.012))+.87*Knock(t-.069,127,cloth),
     55=>.64*Steel(t-.006,root)+.57*Steel(t-.042,root*1.26)+.62*Steel(t-.08,root*1.5),
     56=>.84*Knock(t-.016,143,cloth)+.77*Steel(t-.02,root)+.56*Steel(t-.066,root*1.54),
     // Fanfare, heartbeat, break from confinement, wind across the sword
     // hill, city bells, a low marching beat under the fortress walls.
     77=>.56*Tone(t-.004,root*.5,.081)+.53*Tone(t-.047,root*.75,.072)+.52*Tone(t-.082,root),
     78=>.88*Knock(t-.009,71,low)+.69*Knock(t-.068,89,low)+.47*Tone(t-.039,root),
     79=>.58*Knock(t-.012,143,cloth)+.84*wind*Air(u-.436,.151)+.62*Steel(t-.062,root*1.5),
     80=>.63*Steel(t-.007,root)+.58*Tone(t-.042,root*1.013,.071)+.71*wind*Air(u-.359,.184),
     81=>.63*Steel(t-.005,root*.5)+.58*Steel(t-.043,root*.75)+.54*Steel(t-.086,root),
     _=>.73*Knock(t-.007,113,cloth)+.59*Knock(t-.048,87,cloth)+.63*Steel(t-.074,root)
    };
   }
   first+=.43*(y-first);second+=.43*(first-second);
   double fade=Math.Min(1,i/29.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(second));
   data[2*i]=unchecked((byte)value);
   data[2*i+1]=unchecked((byte)(value>>8));
  }
  return data;
 }
}
