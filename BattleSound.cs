namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Dictionary<string,AudioStreamWav> audio=new();
 static bool muted;
 static void Prepare(string tag){
  if(muted)return;
  try{
   for(int i=1;i<=3;i++)foreach(string mat in new[]{"Body","Plate"}){
    var key=$"{tag}_{mat}_{i}";
    if(!audio.ContainsKey(key))audio[key]=AudioStreamWav.LoadFromBuffer(Godot.FileAccess.GetFileAsBytes("res://Griffith/"+key+".wav"));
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
  if(muted||track.Clip==null||track.Tag==null)return;
  var u=U(track);
  while(track.Next<track.Hits){
   float contact=track==chase?.17f+.72f*(track.Next+.55f)/track.Hits:.56f;
   if((contact-u)*track.Duration>.12f)break;
   var k=track.Next++;
   if((u-contact)*track.Duration>.075f)continue;
   var name=track.Tag.StartsWith("Apostle")?track.Tag:track.Tag+(track.Metal?"_Plate_":"_Body_")+(k==track.Hits-1?3:k%2+1);
   PlayWave(name,Math.Max(0,.12f+(u-contact)*track.Duration),track.Tag.StartsWith("Apostle")?-13:-10);
  }
 }
 void PlayWave(string name,float offset,float volume){
   if(!audio.TryGetValue(name,out var wave)||wave==null)return;
   try{
    int i=currentVoice++%voices.Length;
    if(voices[i]==null){
     var voice=new AudioStreamPlayer{VolumeDb=-10};
     foreach(var bus in new[]{"SFX","Sfx","Effects"})if(AudioServer.GetBusIndex(bus)>=0){voice.Bus=bus;break;}
     canvas.AddChild(voice);voices[i]=voice;
    }
    voices[i].VolumeDb=volume;voices[i].Stream=wave;voices[i].Play(offset);
   }catch(Exception ex){muted=true;GD.PushWarning(ex.Message);}
 }
}
