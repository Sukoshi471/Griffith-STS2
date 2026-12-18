using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // Skirmishes and mass charges have disjoint keys and the same voice layout.
 // Reuse the pool: pickup, launch, then one voice per real damage callback.
 bool skirmishAudioFailed;
 public static int SkirmishLeadMs(int key)=>key switch{
  6=>240,12=>290,33=>265,66=>315,71=>190,74=>280,_=>0
 };
 static bool HasSkirmishBeat(int key,int beat)=>
  SkirmishLeadMs(key)>0&&beat>=-2&&beat<=(key==71?2:0);

 internal void SkirmishSound(int key,int beat,bool metal){
  if(muted||skirmishAudioFailed||TestMode.IsOn||!HasSkirmishBeat(key,beat))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool plate=beat>=0&&metal;
   if(!cavalryBank.TryGetValue((key,beat,plate),out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=ChargeHz,Stereo=false,Data=FieldAudio.Get(beat<0?0:plate?28:20)??SkirmishPcm(key,beat,plate)};
    cavalryBank.Add((key,beat,plate),clip);
   }
   int slot=beat+2;
   var voice=cavalryVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=cavalryVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=clip;
   voice.PitchScale=beat==-1?Rate:1;
   float db=beat switch{-2=>-16,-1=>-13,_=>key==71?-13:-11};
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+db-(plate?.9f:0);
   voice.Play();
  }catch(Exception ex){
   skirmishAudioFailed=true;
   GD.PushWarning("[Griffith] skirmish audio unavailable: "+ex.Message);
  }
 }

 // Pure mono 16-bit little-endian PCM. Clips for pickup and launch contain
 // no contact sound, so cancelling or an interrupted attack never scores a hit.
 public static byte[] SkirmishPcm(int key,int beat,bool metal){
  if(!HasSkirmishBeat(key,beat))return [];
  int ms=beat switch{
   -2=>126,-1=>SkirmishLeadMs(key),
   _=>key switch{6=>176,12=>211,33=>262,66=>236,71=>beat==2?191:135,_=>227}
  };
  int frames=ms*(ChargeHz/1000);
  byte[] data=new byte[frames*2];
  const double tau=Math.PI*2;
  static double Bump(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Note(double d,double hz,double length)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/length);
  static double Edge(double d,double hz,double length)=>
   .61*Note(d,hz,length)+.38*Note(d,hz*1.78,length*.61)
    +.36*Note(d,hz*2.59,length*.51)+.26*Note(d,hz*2.63,length*.5);
  static double Step(double d,double hz,double rough)=>
   d<0?0:.73*Math.Sin(tau*(d*hz+.89*(1-Math.Exp(-d/.008))))*Math.Exp(-d/.028)
    +1.18*rough*Math.Exp(-d/.008);
  double hz=key switch{6=>728,12=>519,33=>336,66=>413,71=>beat switch{1=>1439,2=>919,_=>1221},_=>464};
  uint seed=0xc331591du^(uint)(key*157+(beat+2)*5431);
  double bass=0,mid=0,air=0,lp=0,bp=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/ChargeHz,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double noise=seed/2147483648.0-1;
   bass+=.057*(noise-bass);mid+=.31*(noise-mid);air+=.84*(noise-air);
   double grit=air-mid,cloth=mid-bass;
   double f=.039+(key==71?.33:.174)*(beat<0?u:1-u);
   lp+=f*bp;bp+=f*(noise-lp-.31*bp);
   double y;
   if(beat==-2){
    // Latch, twigs, shield strap, cloak, knife sheath, two crossed guards.
    y=.56*cloth*Bump(t-.032,.027)+(key switch{
     6=>.66*Edge(t-.011,hz,.032)+.43*Step(t-.053,168,grit),
     12=>.52*Step(t-.013,hz,grit)+.46*Step(t-.034,371,grit)+.55*bp*Bump(t-.076,.03),
     33=>.79*Step(t-.008,113,cloth)+.57*Edge(t-.041,hz,.036),
     66=>.89*(bp+.36*grit)*Bump(t-.063,.037)+.51*Note(t-.038,hz,.034),
     71=>.54*Edge(t-.012,hz,.019)+.48*Edge(t-.049,1677,.021)+.56*grit*Bump(t-.07,.019),
     _=>.62*Edge(t-.007,hz,.029)+.52*Edge(t-.039,832,.038)
    });
   }else if(beat==-1){
    // Motion is in normalized travel time, so each attack owns its wind-up.
    y=key switch{
     6=>.63*Step(t-.022,139,cloth)+.59*Step(t-.083,112,cloth)
      +(.92*bp+.51*grit)*Bump(u-.78,.16),
     12=>.77*(cloth+grit)*(Bump(u-.18,.06)+Bump(u-.36,.051)+Bump(u-.64,.084))
      +.74*bp*Bump(u-.83,.127)+.56*Step(t-.134,167,cloth),
     33=>.88*Step(t-.031,76,cloth)+.68*Edge(t-.083,hz,.061)
      +(.69*bp+.48*cloth)*Bump(u-.72,.208),
     66=>.44*Math.Sin(tau*(189*t-153*t*t))*Bump(u-.46,.234)
      +(.91*bp+.59*bass)*Bump(u-.846,.119)+.57*grit*Bump(u-.32,.042),
     71=>.55*Edge(t-.021,hz,.023)+(.67+.37*Math.Cos(tau*38*t))*(bp+.63*grit)*Bump(u-.646,.229),
     _=>.71*Step(t-.019,84,cloth)+.59*Step(t-.067,142,cloth)
      +.87*bp*Bump(u-.618,.151)+.79*(grit+bp)*Bump(u-.849,.099)
    };
   }else{
    // Armor catches the edge. Body hits leave more of the low transient.
    double rough=metal?grit+.36*cloth:cloth+.31*grit;
    y=Step(t,hz*(metal?.24:.153),rough)+(metal?.95:.43)*Edge(t,hz*(metal?1.31:1),.048);
    if(metal)y+=.32*Edge(t-.026,hz*1.76,.032);
    y+=key switch{
     6=>.74*bp*Bump(t-.029,.025)+.38*Note(t-.012,105,.038),
     12=>.59*bp*Bump(t-.051,.042)+.76*grit*(Bump(t-.079,.013)+Bump(t-.129,.021)),
     33=>.61*Step(t-.021,81,bass)+.72*Edge(t-.061,476,.077)+.37*Note(t-.061,109,.082),
     66=>.68*Note(t,84,.073)+.62*bp*Bump(t-.079,.055)+.43*Edge(t-.104,hz*.75,.044),
     71=>.58*Note(t-.005,hz*.49,.034)+.51*grit*Bump(t-.019,.018)
      +(beat==2?.39*Note(t-.033,133,.047):0),
     _=>.49*Edge(t,847,.063)+.58*Note(t,78,.062)+.74*bp*Bump(t-.045,.035)
    };
   }
   double fade=Math.Min(1,i/13.0)*Math.Min(1,(frames-1-i)/448.0);
   short sample=(short)(22000*fade*Math.Tanh(y));
   data[2*i]=unchecked((byte)sample);
   data[2*i+1]=unchecked((byte)(sample>>8));
  }
  return data;
 }
}
