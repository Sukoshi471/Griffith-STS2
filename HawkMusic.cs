using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;
using static WhiteHawk.HawkText;
namespace WhiteHawk;

// The directory is local to the active Steam account. Audio never enters the public PCK.
public static class HawkPlaylist {
 public static bool Supported(string p)=>p!=null&&p.StartsWith("Music/",StringComparison.Ordinal)
  &&!p.Contains("..")&&!p.Contains('\\')&&!p.Contains(':')&&p.Split('/').All(k=>k.Length>0)
  &&(p.EndsWith(".mp3",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".ogg",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".wav",StringComparison.OrdinalIgnoreCase));
 public static string Title(string p)=>p[(p.LastIndexOf('/')+1)..p.LastIndexOf('.')];
 public static int Step(int at,int n,int d)=>n==0?-1:at<0?(d<0?n-1:0):(at+d+n)%n;
 public static string Scene(bool eclipse,bool final,bool zodd,bool boss,bool camp,bool light,bool dark)=>eclipse?"Eclipse":final?"GodHand":zodd?"Zodd":boss?"Boss":camp?"Camp":light?"Falcon":dark?"Femto":"Hawk";
 static readonly Dictionary<string,string[]> hints=new(){
  ["Hawk"]=["forces","aria","earth"],["Camp"]=["gats","guts","gatsu","behelit","earth"],
  ["Eclipse"]=["murder","fear","sacrifice"],["Femto"]=["sign","ashcrow"],
  ["Falcon"]=["aria","forcesii","indra"],["Zodd"]=["zoddo","sign"],
  ["Boss"]=["灰よ","haiyo","forcesii","sign"],["GodHand"]=["ashcrow","sign3","灰よ"]
 };
 public static int Match(string[] files,string scene){
  int i=Array.FindIndex(files,p=>p.StartsWith("Music/"+scene+"/",StringComparison.OrdinalIgnoreCase));
  if(i>=0)return i;
  if(hints.TryGetValue(scene,out var names))foreach(var name in names){
   i=Array.FindIndex(files,p=>string.Concat(Title(p).Where(char.IsLetterOrDigit)).Contains(name,StringComparison.OrdinalIgnoreCase));
   if(i>=0)return i;
  }
  return -1;
 }
}
[HarmonyPatch(typeof(NRunMusicController),nameof(NRunMusicController.SetRunState))]
public static class HawkMusicMount {
 static void Postfix(NRunMusicController __instance,IRunState __0){
  if(TestMode.IsOn||__0?.Players.Count!=1||__0.Players[0].Character is not Griffith)return;
  var host=__instance;var state=__0;
  Callable.From(()=>{
   try{
    if(!GodotObject.IsInstanceValid(host)||!host.IsInsideTree()||host.HasNode("WhiteHawkMusic"))return;
    new CrimsonEgg.HawkPlayer(state).Attach(host);
   }catch(Exception ex){GD.PushWarning("[Griffith] music "+ex.Message);}
  }).CallDeferred();
 }
}
public partial class CrimsonEgg {
 internal sealed class HawkPlayer(IRunState run) {
  readonly CanvasLayer layer=new(){Name="WhiteHawkMusic",Layer=3};
  readonly AudioStreamPlayer voice=new(){Name="WhiteHawkPlayer",MaxPolyphony=1};
  readonly Panel box=new(){Visible=false,Size=new(372,278)};
  readonly Control dock=new(){MouseFilter=Control.MouseFilterEnum.Ignore};
  ModStorage data;
  OptionButton tracks,mode;
  Label info,time;
  Button play;
  HSlider seek,volume;
  bool loaded,loading;
  string[] files=[];
  string current="",scene="";
  float gain=.65f,lastBgm=-1;
  bool muted,closed,drag,enabled;
  int generation;
  string Scene(){
   var r=run.CurrentRoom;
   var enemy=(r as CombatRoom)?.Encounter;
   var egg=run.Players[0].Relics.OfType<CrimsonEgg>().FirstOrDefault();
   return HawkPlaylist.Scene((r as EventRoom)?.CanonicalEvent is BlackSun,enemy is HillGate,enemy is ZoddGate,
     r?.RoomType is RoomType.Boss or RoomType.Elite,r?.RoomType is RoomType.Shop or RoomType.RestSite,
     egg?.Dark==true&&run.CurrentActIndex>=2,egg?.Dark==true);
  }
  void Mix(bool playing){
   var audio=NAudioManager.Instance;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null||!GodotObject.IsInstanceValid(audio))return;
   float bgm=settings.VolumeBgm;
   if(playing){
    if(!muted||bgm!=lastBgm){audio.SetBgmVol(0);lastBgm=bgm;muted=true;}
    voice.VolumeDb=Mathf.LinearToDb(Math.Max(.00001f,gain*bgm*bgm*settings.VolumeMaster*settings.VolumeMaster));
   }else if(muted){audio.SetBgmVol(bgm);muted=false;}
  }
  void Stop(){
   generation++;loading=false;enabled=false;current="";scene="";
   voice.Stop();voice.StreamPaused=false;voice.Stream=null;Mix(false);
   play.Text=T("播放");time.Text="";seek.Value=0;info.Text=files.Length>0?T("本地曲目")+"  ·  "+files.Length:T("将 MP3、OGG 或 WAV 放入 Music 文件夹，然后重新扫描。");
  }
  void SaveOptions(){
   if(!loaded||closed)return;
   try{data.WriteText("music-settings.txt",$"{mode.Selected}|{(int)volume.Value}");}
   catch(Exception ex){GD.PushWarning("[Griffith] music settings "+ex.Message);}
  }
  void Scan(){
   try{
    data??=ModStorage.For("Griffith");
    if(!data.FolderExists("Music")&&!data.CreateFolder("Music"))throw new InvalidOperationException();
    if(!loaded){
     try{
      var opts=data.ReadText("music-settings.txt")?.Split('|');
      if(opts?.Length==2&&int.TryParse(opts[0],out int m)&&int.TryParse(opts[1],out int v)){
       mode.Select(Math.Clamp(m,0,3));volume.Value=Math.Clamp(v,0,100);
      }
     }catch(Exception){}
     loaded=true;
    }
    files=data.List("Music").Where(HawkPlaylist.Supported).OrderBy(p=>p,StringComparer.OrdinalIgnoreCase).ToArray();
    tracks.Clear();foreach(var f in files)tracks.AddItem(HawkPlaylist.Title(f));
    int i=Array.IndexOf(files,current);
    if(i>=0)tracks.Select(i);else if(enabled&&mode.Selected==3&&files.Length>0)Follow();else Stop();
    tracks.Disabled=play.Disabled=files.Length==0;
    if(files.Length>0)info.Text=T("本地曲目")+"  ·  "+files.Length;
   }catch(Exception){Stop();info.Text=T("无法访问音乐目录");}
  }
  async void Start(int i){
   if(closed||i<0||i>=files.Length)return;
   int token=++generation;loading=true;
   string path=files[i];tracks.Select(i);enabled=true;info.Text=T("读取中…");
   try{
    byte[] bytes=await Task.Run(()=>data.ReadBytes(path));
    if(closed||token!=generation)return;
    if(bytes==null||bytes.Length<16)throw new InvalidOperationException();
    AudioStream stream=path.ToLowerInvariant() switch {
     var p when p.EndsWith(".mp3")=>AudioStreamMP3.LoadFromBuffer(bytes),
     var p when p.EndsWith(".ogg")=>AudioStreamOggVorbis.LoadFromBuffer(bytes),
     _=>AudioStreamWav.LoadFromBuffer(bytes)
    };
    if(stream==null||stream.GetLength()<=0)throw new InvalidOperationException();
    if(stream is AudioStreamWav wav)wav.LoopMode=AudioStreamWav.LoopModeEnum.Disabled;
    voice.Stop();voice.Stream=stream;voice.StreamPaused=false;
    current=path;seek.MaxValue=stream.GetLength();seek.Value=0;
    loading=false;Mix(true);voice.Play();play.Text=T("暂停");info.Text=HawkPlaylist.Title(path);info.TooltipText=path;
   }catch(Exception){if(!closed&&token==generation){Stop();info.Text=T("无法播放，请检查音频文件。");}}
  }
  void Change(int step){
   if(files.Length==0)return;
   if(mode.Selected==3){mode.Select(0);SaveOptions();}
   int i=HawkPlaylist.Step(tracks.Selected,files.Length,step);
   if(mode.Selected==2&&files.Length>1)i=HawkPlaylist.Step(tracks.Selected,files.Length,Random.Shared.Next(1,files.Length));
   Start(i);
  }
  void Follow(){
   scene=Scene();int i=HawkPlaylist.Match(files,scene);
   if(i<0){Stop();enabled=true;scene=Scene();info.Text=T("该场景没有匹配曲目。");play.Text=T("停止");return;}
   if(current!=files[i]||!voice.Playing)Start(i);
  }
  void Toggle(){
   if(loading){Stop();return;}
   if(voice.Stream==null){
    if(enabled){Stop();return;}
    if(mode.Selected==3)Follow();else Start(tracks.Selected);
   }else{
    voice.StreamPaused=!voice.StreamPaused;enabled=!voice.StreamPaused;
    play.Text=T(enabled?"暂停":"播放");Mix(enabled);
    if(enabled&&mode.Selected==3)Follow();
   }
  }
  static string Stamp(double s)=>$"{(int)s/60}:{(int)s%60:00}";
  void Tick(){
   if(closed)return;
   if(enabled&&mode.Selected==3&&scene!=Scene())Follow();
   if(voice.Stream!=null&&enabled)Mix(true);
   if(box.Visible)info.TooltipText=info.Text;
   if(!box.Visible||voice.Stream==null)return;
   var pos=voice.GetPlaybackPosition();
   if(!drag)seek.Value=pos;
   time.Text=Stamp(seek.Value)+" / "+Stamp(seek.MaxValue);
  }
  public void Attach(Node host){
   host.AddChild(layer);layer.AddChild(dock);dock.AddChild(box);layer.AddChild(voice);
   layer.TreeExiting+=()=>{closed=true;generation++;Mix(false);};
   box.AddThemeStyleboxOverride("panel",Ink("101319fb","a7844f"));
   void Place(){
    var v=layer.GetViewport().GetVisibleRect().Size;
    float k=Math.Clamp(Math.Min(v.X/1600,v.Y/900),.55f,1.15f);
    dock.Position=new(v.X-392*k,Math.Min(.18f*v.Y,v.Y-340*k));dock.Scale=new(k,k);
   }
   layer.GetViewport().SizeChanged+=Place;
   layer.TreeExiting+=()=>layer.GetViewport().SizeChanged-=Place;Place();
   Button Btn(string caption,int x,int y,int w,Action action){
    var b=new Button{Text=caption,TooltipText=caption,ClipText=true,Position=new(x,y),Size=new(w,34),FocusMode=Control.FocusModeEnum.None};
    Gild(b,15);box.AddChild(b);b.Pressed+=action;return b;
   }
   var toggle=new Button{Text="♫",TooltipText=T("白鹰音乐盒"),Position=new(330,0),Size=new(42,37),FocusMode=Control.FocusModeEnum.None};
   Gild(toggle,24);dock.AddChild(toggle);
   box.Position=new(0,42);
   toggle.Pressed+=()=>{box.Visible=!box.Visible;if(box.Visible&&data==null)Scan();};
   var title=Line(box,new(15,9),new(290,32),20);title.Text=T("白鹰音乐盒");title.Modulate=new Color("f5d79b");
   Btn("×",322,9,36,()=>box.Hide()).TooltipText=T("关闭音乐盒");
   info=Line(box,new(15,45),new(342,25),14);
   info.MouseFilter=Control.MouseFilterEnum.Pass;
   OptionButton Select(int x,int y,int w){
    var pick=new OptionButton{Position=new(x,y),Size=new(w,34),ClipText=true,FitToLongestItem=false};
    Gild(pick,15);box.AddChild(pick);return pick;
   }
   tracks=Select(14,75,342);
   tracks.ItemSelected+=i=>{if(mode.Selected==3){mode.Select(0);SaveOptions();}Start((int)i);};
   seek=new HSlider{Position=new(16,118),Size=new(218,20),Step=.1};
   box.AddChild(seek);seek.DragStarted+=()=>drag=true;
   seek.DragEnded+=changed=>{drag=false;if(changed&&voice.Stream!=null)voice.Seek((float)seek.Value);};
   time=Line(box,new(241,114),new(120,24),14);
   Btn("◀",14,145,40,()=>Change(-1)).TooltipText=T("上一首");
   play=Btn(T("播放"),60,145,128,Toggle);
   Btn("▶",194,145,40,()=>Change(1)).TooltipText=T("下一首");
   Btn(T("停止"),240,145,116,Stop);
   mode=Select(14,186,174);
   foreach(var name in new[]{"顺序循环","单曲循环","随机播放","跟随场景"})mode.AddItem(T(name));
   mode.ItemSelected+=i=>{SaveOptions();if(i==3&&files.Length>0)Follow();else if(voice.Stream==null)Stop();};
   Line(box,new(197,190),new(28,24),16).Text="♪";
   volume=new HSlider{Position=new(222,193),Size=new(132,22),MinValue=0,MaxValue=100,Value=65,TooltipText=T("音乐盒音量")};
   box.AddChild(volume);volume.ValueChanged+=v=>gain=(float)v/100;volume.DragEnded+=_=>SaveOptions();
   Btn(T("打开音乐目录"),14,230,129,()=>{try{data?.ShowFolder();}catch(Exception){info.Text=T("无法访问音乐目录");}});
   Btn(T("重新扫描"),149,230,96,Scan);
   Btn(T("原声专辑"),251,230,105,()=>ModHelper.OpenLink("https://susumuhirasawa.com/discography/item-45/"));
   voice.Finished+=()=>{if(!enabled||closed||loading)return;if(mode.Selected is 1 or 3)voice.Play();else Change(1);};
   var timer=new Godot.Timer{WaitTime=.25,Autostart=true};timer.Timeout+=Tick;layer.AddChild(timer);
  }
 }
}
