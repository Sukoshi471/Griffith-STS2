using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static bool EmberCueValid(int key,int cue)=>cue switch{
  >=-2 and <=0=>EmberLeadMs(key)>0,
  1=>key is 53 or 56 or 78 or -1 or -2 or -3,
  _=>false
 };
 public static int EmberLeadMs(int key)=>key switch{
  38=>169,40=>126,41=>144,60=>181,61=>154,70=>177,90=>136,_=>0
 };
 bool emberAudioFailed;
 ulong emberDiscardUntil,emberBurnUntil,emberForgeUntil;

 internal void EmberSound(int key,int cue){
  if(muted||emberAudioFailed||TestMode.IsOn||!EmberCueValid(key,cue))return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null)return;
   float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(!(gain>0))return;
   // Discarding a whole hand or exhausting several cards in one update
   // should not restart a sample for every card. Keep each passive audible.
   if(cue==1){
    ulong now=Godot.Time.GetTicksMsec();
    switch(key){
     case -1:if(now<emberDiscardUntil)return;emberDiscardUntil=now+42;break;
     case -2:if(now<emberBurnUntil)return;emberBurnUntil=now+42;break;
     case 56:if(now<emberForgeUntil)return;emberForgeUntil=now+50;break;
    }
   }
   // Guard owns cache cues -2..4. Use 8..11 even for the shared -1 key.
   var tag=(key,cue+10);
   if(!guardBank.TryGetValue(tag,out var clip)){
    clip=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
     MixRate=GuardRate,Stereo=false,Data=FieldAudio.Get(cue==0?3:7)??EmberPcm(key,cue)};
    guardBank.Add(tag,clip);
   }
   int slot=cue switch{<0=>0,0=>1,_=>key switch{-1 or -2=>2,78=>1,_=>3}};
   // Try an idle voice first when effects stack (exhaust, block, strength).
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
   voice.Stream=clip;
   voice.PitchScale=cue==-1?Rate:1;
   float db=cue switch{-2=>-17,-1=>-15,0=>-14,_=>key is -1 or -2?-17:-15};
   voice.VolumeDb=Mathf.LinearToDb(gain*gain)+db;
   voice.Play();
  }catch(Exception ex){
   emberAudioFailed=true;
   GD.PushWarning("[Griffith] ember audio unavailable: "+ex.Message);
  }
 }

 // Original 32 kHz mono S16LE. Paper, fire and iron are separate sounds.
 // Only an actual energy award plays the rising interval.
 public static byte[] EmberPcm(int key,int cue){
  if(!EmberCueValid(key,cue))return [];
  int ms=cue switch{
   -2=>89,-1=>EmberLeadMs(key),0=>key==70?188:157,
   _=>key switch{-1=>87,-2=>119,-3=>137,53=>138,56=>154,_=>179}
  };
  const double tau=Math.PI*2;
  static double Puff(double d,double width){
   double u=d/width;
   return Math.Exp(-u*u);
  }
  static double Note(double d,double hz,double decay)=>
   d<0?0:Math.Sin(tau*d*hz)*Math.Exp(-d/decay);
  static double Bell(double d,double hz)=>
   .65*Note(d,hz,.047)+.34*Note(d,hz*1.74,.029)+.22*Note(d,hz*2.49,.019);
  static double Knock(double d,double hz,double grit)=>d<0?0:
   .64*Math.Sin(tau*(d*hz+.63*(1-Math.Exp(-d/.006))))*Math.Exp(-d/.026)
    +1.51*grit*Math.Exp(-d/.007);
  static double Fire(double d,double grit)=>
   .67*Knock(d,217,grit)+.58*Knock(d-.021,373,grit)+.44*Knock(d-.058,516,grit);
  double root=key switch{38=>247,40=>330,41=>392,60=>196,61=>294,70=>440,90=>262,_=>220};
  int frames=ms*(GuardRate/1000);
  byte[] pcm=new byte[2*frames];
  uint seed=0x674af927u^(uint)((key+4)*1559+(cue+2)*7043);
  double bass=0,mid=0,high=0,lp=0,bp=0,a=0,b=0;
  for(int i=0;i<frames;i++){
   double t=(double)i/GuardRate,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double white=seed/2147483648.0-1;
   bass+=.059*(white-bass);mid+=.34*(white-mid);high+=.78*(white-high);
   double cloth=mid-bass,grit=high-mid;
   double f=.054+.176*(cue==-1?u:1-u);
   lp+=f*bp;bp+=f*(white-lp-.31*bp);
   double paper=.76*bp+.67*grit+.53*cloth;
   double y;
   if(cue==-2){
    y=.53*Bell(t-.009,root*1.38)+.65*paper*Puff(t-.032,.017);
    y+=key switch{
     38 or 40=>.43*Fire(t-.014,cloth),
     60=>.53*Bell(t-.039,571),
     70=>.41*Note(t-.03,330,.026),
     _=>.38*Knock(t-.047,root*.51,cloth)
    };
   }else if(cue==-1){
    y=key switch{
     // Cinders rising against the tower, then a quieter cooking fire.
     38=>.87*Fire(t-.028,grit)+.96*(bp+.57*bass)*Puff(u-.641,.24),
     40=>.93*Fire(t-.006,cloth)+.53*Note(t-.031,164,.048)+.61*paper*Puff(u-.704,.132),
     // Approaching hooves, a prison door, a hurried retreat.
     41=>.69*Knock(t-.008,146,cloth)+.83*Knock(t-.061,104,cloth)+.77*bp*Puff(u-.73,.19),
     60=>.73*Bell(t-.006,511)+.64*Bell(t-.033,417)+.96*Knock(t-.088,71,cloth)
      +.41*Bell(t-.102,root),
     61=>.77*Knock(t-.009,126,cloth)+.56*Knock(t-.047,171,cloth)
      +.39*Knock(t-.073,214,cloth)+.91*paper*Puff(u-.61,.24),
     // A measured three-step and a fan of loose cards.
     70=>.59*Note(t-.006,440,.043)+.53*Note(t-.057,330,.043)
      +.52*Note(t-.107,392,.041)+.45*bp*Puff(u-.69,.22),
     _=>.84*paper*(Puff(t-.013,.009)+Puff(t-.037,.011)+Puff(t-.062,.014)+Puff(t-.094,.019))
      +.63*Knock(t-.094,126,cloth)
    };
   }else if(cue==0){
    y=.56*Note(t,root,.053)+.61*Note(t-.031,root*1.5,.051)
     +.43*Note(t-.054,root*2,.044)+.44*bp*Puff(t-.039,.027);
    if(key==70)y+=.52*Note(t-.096,root*2.5,.039);
   }else{
    y=key switch{
     -1=>.86*paper*(Puff(t-.021,.012)+Puff(t-.047,.017))+.53*Knock(t-.026,164,cloth),
     -2=>.89*Fire(t-.008,grit)+.86*(bp+.5*bass)*Puff(t-.049,.029),
     -3=>.68*Knock(t-.005,121,cloth)+.75*Bell(t-.038,483)+.55*bp*Puff(t-.078,.031),
     53=>.79*paper*(Puff(t-.021,.013)+Puff(t-.077,.02))
      +.64*Note(t-.044,392,.041)+.37*Note(t-.057,388,.039),
     56=>Knock(t-.004,134,cloth)+.71*Bell(t-.013,529)+.48*Bell(t-.063,673),
     _=>.87*Knock(t-.007,79,bass)+.66*Knock(t-.071,98,cloth)
      +.52*Note(t-.045,220,.071)+.49*Note(t-.091,330,.049)
    };
   }
   a+=.43*(y-a);b+=.43*(a-b);
   double fade=Math.Min(1,i/29.0)*Math.Min(1,(frames-1-i)/352.0);
   short value=(short)(21700*fade*Math.Tanh(b));
   pcm[2*i]=unchecked((byte)value);
   pcm[2*i+1]=unchecked((byte)(value>>8));
  }
  return pcm;
 }
}
