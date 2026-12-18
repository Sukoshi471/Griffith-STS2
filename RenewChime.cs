using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public sealed partial class Motion {
 // One return chord per actor. Reuse the stream instead of keeping a
 // permanent entry for every possible party, card and tempo.
 AudioStreamPlayer renewVoice;
 AudioStreamWav renewWave;
 int renewSignature=-1;
 bool renewAudioFailed;

 static int RenewMembers(int mask){
  int result=0;
  mask&=0xfff;
  for(int n=0;n<3&&mask!=0;n++){
   result|=mask&-mask;
   mask&=mask-1;
  }
  return result;
 }

 internal void RenewChime(int key,int mask,bool fast){
  if(key is not (5 or 22)||renewAudioFailed||TestMode.IsOn)return;
  mask=RenewMembers(mask);
  if(mask==0)return;
  try{
   if(!GodotObject.IsInstanceValid(canvas)||!canvas.IsInsideTree()||canvas.IsQueuedForDeletion())return;
   bool live=GodotObject.IsInstanceValid(renewVoice);
   if(live)renewVoice.Stop();
   var settings=SaveManager.Instance?.SettingsSave;
   float gain=settings==null?0:Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
   if(muted||!(gain>0))return;
   if(!live){
    renewVoice=new AudioStreamPlayer{MaxPolyphony=1};
    foreach(var bus in new[]{"SFX","Sfx","Effects"})
     if(AudioServer.GetBusIndex(bus)>=0){renewVoice.Bus=bus;break;}
    canvas.AddChild(renewVoice);
   }
   int signature=mask|(key==22?4096:0)|(fast?8192:0);
   if(!GodotObject.IsInstanceValid(renewWave)){
    renewWave=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false};
    renewSignature=-1;
   }
   if(signature!=renewSignature){
    renewWave.Data=FieldAudio.Get(4)??RenewPcm(key,mask,fast);
    renewSignature=signature;
   }
   renewVoice.Stream=renewWave;
   renewVoice.VolumeDb=Mathf.LinearToDb(gain*gain)-16;
   renewVoice.Play();
  }catch(Exception ex){
   renewAudioFailed=true;
   GD.PushWarning("[Griffith] return chord unavailable: "+ex.Message);
  }
 }

 // Mono S16LE. Tempo changes the entrance, spacing and decay, never pitch.
 // The first 7360 (4600 fast) samples are reserved for the original cue.
 public static byte[] RenewPcm(int key,int mask,bool fast){
  mask=RenewMembers(mask);
  if(key is not (5 or 22)||mask==0)return [];
  int count=System.Numerics.BitOperations.PopCount((uint)mask);
  int samplesPerMs=fast?20:32;
  int start=230*samplesPerMs;
  int gap=(key==5?46:61)*samplesPerMs;
  int tail=(key==5?238:301)*samplesPerMs;
  int frames=start+(count-1)*gap+tail;
  byte[] pcm=new byte[frames*2];
  const double tau=2*Math.PI;
  double root=key==5?392:523.25;
  double level=16800/Math.Sqrt(count);
  int onset=start;
  for(int id=0;id<12;id++){
   if((mask&(1<<id))==0)continue;
   // Octaves, open fifths and a major third share the lead's tuning.
   double hz=root*(id switch{
    0=>.75,1=>1,2=>1.5,3=>.5,4=>1.25,5=>1.5,
    6=>.75,7=>.375,8=>1,9=>1.25,10=>.625,_=>.5
   });
   for(int j=0;j<tail;j++){
    double t=j/32000.0,u=(double)j/tail,p=tau*hz*t;
    double core=Math.Sin(p);
    // Original band: blade, vambrace, paired knives, haft, half draw,
    // anvil rebound and marching heels. Apostles: wing, crystal, lance,
    // bowstring and a resonant mask.
    double tone=id switch{
     0=>.64*core+.23*Math.Sin(1.62*p)+.22*Math.Sin(2.69*p),
     1=>.74*core+.28*Math.Sin(2*p+.36*Math.Sin(5*tau*t)),
     2=>.56*core+.39*Math.Sin(1.504*p)+.16*Math.Sin(2.01*p),
     3=>.72*core+.33*Math.Sin(2*p)+.22*Math.Sin(3*p),
     4=>.65*core+.32*Math.Sin(2.42*p+1.3*Math.Exp(-u*16)),
     5=>.65*core+.27*Math.Sin(1.67*p)+.29*Math.Sin(2*p)*Math.Exp(-210*(u-.24)*(u-.24)),
     6=>.81*core*(.79+.21*Math.Cos(8*Math.PI*u))+.29*Math.Sin(2*p),
     7=>.73*Math.Sin(p-.9*Math.Exp(-u*19))+.38*Math.Sin(2.03*p)+.16*Math.Sin(4*p),
     8=>.48*core+.44*Math.Sin(p+tau*7*t)+.21*Math.Sin(2.57*p),
     9=>.69*core+.25*Math.Sin(2*p)+.21*Math.Sin(3.14*p),
     10=>.74*Math.Sin(p+.13*Math.Sin(6*tau*t))+.25*Math.Sin(3*p)+.16*Math.Sin(5*p),
     _=>.57*core+.41*Math.Sin(1.51*p)+.22*Math.Sin(3.02*p)
    };
    double envelope=(1-Math.Exp(-95*u))*Math.Exp(-3.8*u)*Math.Min(1,12*(1-u));
    int index=(onset+j)*2;
    short prior=unchecked((short)(pcm[index]|pcm[index+1]<<8));
    short sample=(short)Math.Clamp(prior+level*envelope*tone,-32000,32000);
    pcm[index]=unchecked((byte)sample);
    pcm[index+1]=unchecked((byte)(sample>>8));
   }
   onset+=gap;
  }
  return pcm;
 }
}
