using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 static readonly AudioStreamWav[,] gripBank=new AudioStreamWav[3,3];
 AudioStreamPlayer gripVoice;
 int gripKey,gripStage=-1;
 ulong gripRepeatAt;
 bool gripAudioFailed;
 static int GripSlot(int key)=>key switch{14=>0,58=>1,76=>2,_=>-1};

 // Only the preview owns this channel. A commit releases it without a
 // sound, leaving the throw, swing and actual armour latch to HeavySound.
 internal void GripAudio(int key,int stage){
  int slot=GripSlot(key);
  if(slot<0||stage is <0 or >3||gripAudioFailed||TestMode.IsOn)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(gripVoice);
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0)){
    if(live)gripVoice.Stop();
    gripStage=-1;
    return;
   }
   // An old card's cleanup cannot interrupt a newly lifted heavy card.
   if(stage is 0 or 3 && gripStage>=0 && gripKey!=key)return;
   if(stage==0&&gripStage is 0 or 3)return;
   ulong now=Godot.Time.GetTicksMsec();
   if(gripKey==key&&gripStage==stage&&now<gripRepeatAt)return;
   if(live)gripVoice.Stop();
   gripStage=stage;gripKey=key;gripRepeatAt=now+48;
   if(stage==3)return;
   if(!live){
    gripVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){gripVoice.Bus=bus;break;}
    canvas.AddChild(gripVoice);
   }
   gripVoice.Stream=gripBank[slot,stage]??=new AudioStreamWav{
    Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,
    Stereo=false,Data=FieldAudio.Get(stage==0?39:41)??GripPcm(key,stage)
   };
   gripVoice.VolumeDb=Mathf.LinearToDb(gain*gain)+(stage switch{0=>-17,1=>-13,_=>-15});
   gripVoice.Play();
  }catch(Exception ex){
   gripAudioFailed=true;
   GD.PushWarning("[Griffith] heavy grip audio unavailable: "+ex.Message);
  }
 }

 // Deterministic 32 kHz mono S16LE. No strike, armour closure or target
 // contact is anticipated in these small hand and material gestures.
 public static byte[] GripPcm(int key,int stage){
  if(GripSlot(key)<0||stage is <0 or >2)return [];
  int frames=32*(stage switch{0=>112,1=>158,_=>74});
  var pcm=new byte[frames*2];
  const double tau=2*Math.PI;
  static double Rub(double t,double width)=>Math.Exp(-t*t/(width*width));
  static double Note(double t,double hz,double tail)=>
   t<=0?0:Math.Sin(tau*t*hz)*Math.Exp(-t/tail)*(1-Math.Exp(-t/.0016));
  static double Pin(double t,double hz)=>
   .61*Note(t,hz,.032)+.36*Note(t,1.59*hz,.024)+.18*Note(t,2.81*hz,.016);
  uint seed=0xead13f79u^(uint)(key*2017+stage*9571);
  double soft=0,edge=0,lp=0,bp=0,outlet=0;
  for(int i=0;i<frames;i++){
   double t=i/32000.0,u=(double)i/frames;
   seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
   double noise=seed/2147483648.0-1;
   soft+=.043*(noise-soft);edge+=.31*(noise-edge);
   double leather=edge-soft;
   double f=(key==14?.12:key==58?.048:.081)+.13*(stage==0?1-u:u);
   lp+=f*bp;bp+=f*(noise-lp-.39*bp);
   double y;
   if(stage==0){
    // A relaxing wrist, padded hilt or loosening gauntlet.
    y=(.76*lp+.55*leather)*Rub(t-.036,.026)+(key switch{
     14=>.45*Pin(t-.015,643)+.48*Note(t-.042,321,.022),
     58=>.58*Note(t-.022,191,.037)+.39*Note(t-.049,126,.024),
     _=>.38*Pin(t-.014,477)+.51*Pin(t-.041,259)
    });
   }else if(stage==1){
    y=key switch{
     // Blade turns in Zodd's palm. The rotational throw comes later.
     14=>.45*Pin(t-.011,596)+.43*Pin(t-.063,892)
      +(.75*bp+.34*leather)*Rub(t-.073,.037),
     // Both hands take up the weight of the greatsword, one after the other.
     58=>.53*Note(t-.013,164,.047)+.49*Pin(t-.058,285)
      +(1.05*leather+.52*lp)*(Rub(t-.032,.019)+Rub(t-.091,.024)),
     // Sliding plates; only a pair of quiet, unlatched teeth.
     _=>.61*Pin(t-.017,378)+.67*Pin(t-.053,526)
      +.3*Note(t-.058,182,.054)+.72*bp*Rub(t-.08,.042)
    };
   }else{
    y=.48*leather*Rub(t-.014,.009)+(key switch{
     14=>.58*Pin(t,791)+.34*Note(t-.011,1175,.02),
     58=>.49*Note(t,211,.029)+.51*Pin(t-.009,422),
     _=>.63*Pin(t,457)+.52*Pin(t-.015,648)
    });
   }
   outlet+=.44*(y-outlet);
   double fade=Math.Min(1,i/53.0)*Math.Min(1,(frames-1-i)/348.0);
   short sample=(short)(22400*fade*Math.Tanh(outlet));
   pcm[i*2]=unchecked((byte)sample);
   pcm[i*2+1]=unchecked((byte)(sample>>8));
  }
  return pcm;
 }
}
