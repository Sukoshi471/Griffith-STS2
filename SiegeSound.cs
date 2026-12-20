using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 bool siegeAudioFailed;
 public static int SiegeLeadMs(int key)=>key switch{
  46=>265,48=>310,14 or 57=>355,58=>295,19=>345,83=>275,91=>395,_=>0
 };
 // Normalize BEFORE hashing, indexing the four impact players, or generating
 // samples. X can be arbitrarily large; the complete set is always 36 waves.
 static int SiegeVariant(int key,int beat){
  if(SiegeLeadMs(key)==0||beat< -2)return -3;
  if(beat<=0)return beat;
  return key switch{83=>beat%4,57 when beat<=3=>beat,_=>-3};
 }
 internal void SiegeSound(int key,int beat,bool metal){
  if(key is 14 or 58){key=57;if(beat>=0)beat%=4;}
  int variant=SiegeVariant(key,beat);
  if(variant< -2||muted||siegeAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   bool plate=variant>=0&&metal;
   if(!cavalryBank.TryGetValue((key,variant,plate),out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=ChargeHz,Stereo=false,Data=FieldAudio.Get(variant<0?40:plate?37:9)};
    cavalryBank.Add((key,variant,plate),clip);
   }
   int slot=variant+2;
   var voice=cavalryVoices[slot];
   if(!GodotObject.IsInstanceValid(voice)){
    voice=cavalryVoices[slot]=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
    canvas.AddChild(voice);
   }
   voice.Stop();
   voice.Stream=clip;
   voice.PitchScale=beat==-1?BandTempo:1;
   float db=beat switch{-2=>-16,-1=>-13,_=>key switch{83=>-16,57=>-13.5f,_=>-11}};
   voice.VolumeDb=CombatDb(gain)+db-(plate?.9f:0);
   voice.Play();
  }catch(Exception ex){
   siegeAudioFailed=true;
   GD.PushWarning("[Griffith] siege audio unavailable: "+ex.Message);
  }
 }

 // Deterministic 32 kHz mono S16LE. The launch ends at the first contact;
 // subsequent strikes are rendered only when their own callback arrives.
 public static byte[] SiegePcm(int key,int beat,bool metal){
  int v=SiegeVariant(key,beat);
  if(v< -2)return [];
  int ms=v switch{
   -2=>132,-1=>SiegeLeadMs(key),
   _=>key switch{46=>241,48=>304,57=>v switch{0=>208,1=>172,2=>221,_=>304},
    19=>235,83=>107,_=>367}
  };
  int frames=ms*(ChargeHz/1000);
  byte[] data=new byte[frames*2];
  const double tau=2*Math.PI;
  static double Hush(double d,double width){
   double x=d/width;
   return Math.Exp(-x*x);
  }
  static double Ring(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*hz*d)*Math.Exp(-d/decay);
  static double Drop(double d,double hz,double bend,double decay)=>
   d<0?0:Math.Sin(tau*(hz*d+bend*(1-Math.Exp(-d/.011))))*Math.Exp(-d/decay);
  static double Bronze(double d,double hz,double decay)=>
   .57*Ring(d,hz,decay)+.32*Ring(d,hz*1.557,decay*.86)
    +.31*Ring(d,hz*2.69,decay*.57)+.22*Ring(d,hz*2.73,decay*.47);
  static double Chip(double d,double hz,double dust)=>
   d<0?0:.47*Drop(d,hz,1.08,.017)+1.35*dust*Math.Exp(-d/.007);
  double hz=key switch{
   46=>387,48=>632,57=>v switch{1=>428,2=>266,3=>223,_=>344},
   19=>319,83=>v switch{1=>251,2=>404,3=>189,_=>304},_=>587.33
  };
  uint seed=0xb2852f31u^(uint)(key*6751+(v+2)*193);
  double low=0,mid=0,top=0,lp=0,bp=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/ChargeHz,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double n=seed/2147483648.0-1;
   low+=.039*(n-low);mid+=.24*(n-mid);top+=.84*(n-top);
   double gravel=mid-low,snap=top-mid;
   double f=.036+.17*(v<0?u:1-u);
   lp+=f*bp;bp+=f*(n-lp-.34*bp);
   double breath=bp+.53*low;
   double y;
   if(v==-2){
    // Crumbling stone, guard click, horn scrape, folded wing, suction, chime.
    y=key switch{
     46=>.84*Chip(t-.011,152,gravel)+.58*Chip(t-.043,347,snap)+.47*Chip(t-.066,530,gravel),
     48=>.71*Bronze(t-.015,hz,.049)+.71*snap*Hush(t-.056,.021),
     57=>.72*Drop(t,81,1.26,.054)+.69*gravel*Hush(t-.061,.04)+.43*Bronze(t-.039,hz,.039),
     19=>.78*breath*Hush(t-.061,.034)+.54*Drop(t-.044,127,1.75,.029),
     83=>.55*Math.Sin(tau*(230*t-541*t*t))*Hush(t-.058,.041)+.69*bp*Hush(t-.084,.023),
     _=>.59*Ring(t-.009,hz,.065)+.36*Ring(t-.035,880,.053)+.4*snap*Hush(t-.057,.037)
    };
   }else if(v==-1){
    // Normalize the wind-up against this card's travel time. No baked hit.
    switch(key){
     case 46:
      y=.68*Chip(t-.04,134,gravel)+.56*Chip(t-.081,181,gravel)
       +(.87*breath+.57*gravel)*Hush(u-.759,.182);
      break;
     case 48:
      y=.47*Bronze(t-.046,hz,.073)+.63*snap*Hush(u-.2,.091)
       +(.94*bp+.65*gravel)*Hush(u-.846,.133);
      break;
     case 57:
      double roar=tau*(81*t+64*t*t+.031*Math.Sin(tau*22*t));
      y=.64*Math.Tanh(1.61*Math.Sin(roar)+.87*Math.Sin(roar*2.07)
       +.71*Math.Sin(roar*4.39)+.77*low)*Hush(u-.481,.26)
       +.85*breath*Hush(u-.831,.136);
      break;
     case 19:
      y=.47*Math.Sin(tau*(181*t-161*t*t))*Hush(u-.51,.29)
       +(.91*breath+.55*gravel)*(Hush(u-.27,.105)+Hush(u-.762,.164));
      break;
     case 83:
      double pulse=.62+.38*Math.Sin(tau*(8*t+26*t*t));
      y=(.69*Math.Sin(tau*(156*t-161*t*t))+.93*breath)*Hush(u-.63,.307)*pulse;
      break;
     default:
      y=.51*Ring(t-.041,293.66,.154)+.46*Ring(t-.096,440,.14)
       +.37*Ring(t-.166,hz,.13)+.86*breath*Hush(u-.825,.179);
      break;
    }
   }else{
    double grit=metal?snap+.47*gravel:gravel+.3*snap;
    y=1.22*grit*Math.Exp(-t/.012)+(metal?.53:.85)*Drop(t,hz*.178,2.67,key==83?.022:.052)
     +(metal?.91:.41)*Bronze(t,hz*(metal?1.39:1),key==83?.022:.055);
    if(metal)y+=.42*Chip(t-.019,hz*2.29,snap);
    y+=key switch{
     // Fracture runs through masonry in shrinking pieces.
     46=>.84*Chip(t-.022,182,gravel)+.7*Chip(t-.057,297,snap)+.54*Chip(t-.098,647,gravel)
      +.47*Chip(t-.154,523,snap)+1.23*low*Hush(t-.078,.064),
     // A single decisive edge with a long, falling guard resonance.
     48=>.67*Drop(t-.013,81,1.37,.086)+.59*Bronze(t-.036,489,.097)+.71*bp*Hush(t-.052,.032),
     // Left and right passes, then progressively heavier descending blows.
     57=>.74*breath*Hush(t-(v%2==0?.041:.06),.039)
      +(.46+.09*v)*Drop(t-.019,102-13*v,1.32,.058)+.37*Chip(t-.079,hz,gravel),
     // The wings close around a low interval before the vanguard enters.
     19=>.58*Drop(t-.014,57,1.51,.071)+.51*Drop(t-.025,85,1.29,.064)
      +.71*bp*Hush(t-.103,.037),
     // Four short pressure pulses cycle independently of the X cost.
     83=>.57*Drop(t-.008,hz*.37,1.03,.03)+.58*breath*Hush(t-.03,.021),
     // A high, spreading open fifth over the ground strike.
     _=>.59*Drop(t,74,3.65,.073)+.41*Ring(t-.034,587.33,.132)
      +.36*Ring(t-.052,880,.121)+.31*Ring(t-.074,1174.66,.102)+.69*bp*Hush(t-.113,.069)
    };
   }
   double fade=Math.Min(1,i/13.0)*Math.Min(1,(frames-1-i)/448.0);
   short value=(short)(21500*fade*Math.Tanh(y));
   data[2*i]=unchecked((byte)value);
   data[2*i+1]=unchecked((byte)(value>>8));
  }
  return data;
 }
}
