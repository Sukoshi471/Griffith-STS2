using MegaCrit.Sts2.Core.Saves;
namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Dictionary<string,AudioStreamWav> audio=new();
 static bool muted;
 public static string BossCue(int form,int move,int stage)=>$"Boss{form}_{move}_{stage}";
 public static float BossContact(int form,int move)=>(form,move) switch{
  (3,0)=>.47f,(3,1)=>.55f,(3,2)=>.61f,
  (4,0)=>.45f,(4,1)=>.49f,(4,2)=>.51f,(4,3)=>.58f,
  (5,0)=>.43f,(5,1)=>.51f,(5,2)=>.49f,(5,3)=>.59f,_=>.5f
 };
 static void PrepareBoss(int form){
  PrepareFoley();
  for(int i=0;i<Clips.Bosses[form-3].Length;i++)for(int k=0;k<3;k++){
   string name=BossCue(form,i,k);
   if(audio.ContainsKey(name))continue;
   try{audio[name]=AudioStreamWav.LoadFromBuffer(Godot.FileAccess.GetFileAsBytes("res://Griffith/"+name+".wav"));}
   catch(Exception ex){GD.PushWarning("[Griffith] "+name+" "+ex.Message);}
  }
 }
 void BossSound(Track t){
  if(t.Next>=2)return;
  float since=(U(t)-BossContact(form,t.Id))*t.Duration;
  if(t.Next==0&&since>=-.18f){
   t.Next=1;
   if(since<0)PlayWave(BossCue(form,t.Id,0),.18f+since,-12);
  }
  // The impact cue is issued by BossResult, after target redirection.
 }
 public static void Impact(Creature dealer,Creature target,bool blocked)=>Try(dealer,m=>{
  if(m.form<3||m.main.Clip==null)return;
  m.main.Metal=blocked;
  if(target?.GetCreatureNode() is NCreature node&&node.IsInsideTree()){
   var aim=m.canvas.ToLocal(node.VfxSpawnPosition);
   if(aim.IsFinite()&&aim.Length()<2600){m.main.Aim=aim;m.main.HasAim=true;}
  }
 });
 static void PreparePalm(){
  if(audio.ContainsKey("Palm"))return;
  try{audio["Palm"]=AudioStreamWav.LoadFromBuffer(Godot.FileAccess.GetFileAsBytes("res://Griffith/Palm.wav"));}
  catch(Exception ex){GD.PushWarning(ex.Message);}
 }
 static void Prepare(string tag){
  PrepareFoley();
  if(muted)return;
  try{
   for(int i=1;i<=3;i++)foreach(string mat in new[]{"Body","Plate"}){
    var key=$"{tag}_{mat}_{i}";
    if(audio.ContainsKey(key))continue;
    var raw=tag switch{
     "Greatsword" or "Berserker"=>FieldAudio.Timed(2,(mat=="Plate"?48:45)+i-1),
     "Rapier"=>FieldAudio.Timed(0,mat=="Plate"?(i==3?29:25):41+i),
     _=>null
    };
    if(raw!=null)audio[key]=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=32000,Stereo=false,Data=raw};
    else audio[key]=AudioStreamWav.LoadFromBuffer(Godot.FileAccess.GetFileAsBytes("res://Griffith/"+key+".wav"));
   }
  }catch(Exception ex){muted=true;GD.PushWarning(ex.Message);}
 }
 public static string ApostleTag(int id,bool transformed,bool changing)=>$"Apostle{id}_{(changing?2:transformed?1:0)}";
 static void PrepareAlly(int id){
  for(int j=0;j<3;j++){
   var name=ApostleTag(id,j==1,j==2);
   if(audio.ContainsKey(name))continue;
   try{audio[name]=AudioStreamWav.LoadFromBuffer(Godot.FileAccess.GetFileAsBytes("res://Griffith/"+name+".wav"));}
   catch(Exception ex){GD.PushWarning(ex.Message);}
  }
 }
 readonly AudioStreamPlayer[] voices=new AudioStreamPlayer[5];
 int currentVoice;
 void Sound(Track track){
  if(muted||track.Clip==null||clock<track.Start)return;
  if(track==main&&form>=3){BossSound(track);return;}
  if(track==chase&&track.Tag==null)vanguardCue?.Air();
  bool steel=track==main&&track.Style!=null&&track.Style.Key!=31;
  if(steel&&steelSync){SteelAir(track);return;}
  if(!steel&&track.Tag==null)return;
  var u=U(track);
  while(track.Next<track.Hits){
   float contact=Contact(track,track.Next,track==chase);
   if((contact-u)*track.Duration>(steel&&form is 1 or 2?0:.12f))break;
   var k=track.Next++;
   if((u-contact)*track.Duration>.075f)continue;
   if(steel){SteelSound(track.Style.Key,k,track.Metal);if(form is 1 or 2)RiftAudio(form+1,k);continue;}
   var name=track.Tag.StartsWith("Apostle")?track.Tag:track.Tag+(track.Metal?"_Plate_":"_Body_")+(k==track.Hits-1?3:k%2+1);
   PlayWave(name,Math.Max(0,.12f+(u-contact)*track.Duration),track.Tag.StartsWith("Apostle")?-13:-10);
  }
 }
 void PlayWave(string name,float offset,float volume){
   if(!audio.TryGetValue(name,out var wave)||wave==null)return;
   try{
    var settings=SaveManager.Instance?.SettingsSave;
    if(settings==null||muted)return;
    float gain=Math.Clamp(settings.VolumeMaster,0f,1f)*Math.Clamp(settings.VolumeSfx,0f,1f);
    if(!(gain>0))return;
    int i=currentVoice++%voices.Length;
    if(voices[i]==null){
     var voice=new AudioStreamPlayer{VolumeDb=-10};
     foreach(var bus in new[]{"SFX","Sfx","Effects"})if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
     canvas.AddChild(voice);voices[i]=voice;
    }
    voices[i].VolumeDb=volume+CombatDb(gain);voices[i].Stream=wave;voices[i].Play(offset);
   }catch(Exception ex){muted=true;GD.PushWarning(ex.Message);}
 }
}
