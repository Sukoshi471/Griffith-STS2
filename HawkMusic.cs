using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;
using static WhiteHawk.HawkText;
namespace WhiteHawk;

// Only the explicit score manifest is packed. Account music stays private.
public static class HawkPlaylist {
 public const string Root="res://Griffith/music/";
 public record Track(string Path,string Title,string Artist,string Tint,string[] Scenes,string Source);
 public static Track[] Included(string list){
  var result=new List<Track>();
  foreach(var row in list.Split('\n',StringSplitOptions.RemoveEmptyEntries)){
   var parts=row.Trim().Split('|');
   if(parts.Length!=6||parts[0].IndexOfAny(['/', '\\', ':'])>=0||!Supported("Music/"+parts[0]))continue;
   result.Add(new(Root+parts[0],parts[1],parts[2],parts[3],parts[4].Split(',',StringSplitOptions.RemoveEmptyEntries),parts[5]));
  }
  return result.ToArray();
 }
 public static (double at,string text)[] Lyrics(string raw){
  var lines=new List<(double at,string text)>();
  if(string.IsNullOrWhiteSpace(raw))return [];
  foreach(string row in raw.Split('\n')){
   var tags=System.Text.RegularExpressions.Regex.Matches(row,@"\[(\d{1,3}):([0-5]\d)(?:[.:](\d{1,3}))?\]");
   if(tags.Count==0)continue;
   var last=tags[tags.Count-1];
   foreach(System.Text.RegularExpressions.Match m in tags){
    var digits=m.Groups[3].Value.PadRight(3,'0');
    if(int.TryParse(m.Groups[1].Value,out int min)&&int.TryParse(m.Groups[2].Value,out int sec)&&int.TryParse(digits,out int ms))
     lines.Add((min*60+sec+ms/1000d,row[(last.Index+last.Length)..].Trim()));
   }
  }
  return lines.OrderBy(l=>l.at).ToArray();
 }
 public static bool Supported(string p)=>p!=null&&p.StartsWith("Music/",StringComparison.Ordinal)
  &&!p.Contains("..")&&!p.Contains('\\')&&!p.Contains(':')&&p.Split('/').All(k=>k.Length>0)
  &&(p.EndsWith(".mp3",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".ogg",StringComparison.OrdinalIgnoreCase)||p.EndsWith(".wav",StringComparison.OrdinalIgnoreCase));
 public static string Title(string p)=>p[(p.LastIndexOf('/')+1)..p.LastIndexOf('.')];
 // Match the song title, including Bandcamp's numbered file names. Avoid
 // picking "Maria", "Aria (Karaoke)" or an unrelated movement by accident.
 public static int AriaTrack(string[] paths){
  for(int i=0;i<paths.Length;i++){
   if(!Supported(paths[i]))continue;
   string title=Title(paths[i]).Trim();
   if(title.Equals("Aria",StringComparison.OrdinalIgnoreCase))return i;
  }
  return Array.FindIndex(paths,p=>Supported(p)&&System.Text.RegularExpressions.Regex.IsMatch(
   Title(p),@"(?:^|[\s._–—-]|\d)aria\s*$",System.Text.RegularExpressions.RegexOptions.IgnoreCase|System.Text.RegularExpressions.RegexOptions.CultureInvariant));
 }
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
   i=name=="aria"?AriaTrack(files):Array.FindIndex(files,p=>string.Concat(Title(p).Where(char.IsLetterOrDigit)).Contains(name,StringComparison.OrdinalIgnoreCase));
   if(i>=0)return i;
  }
  return -1;
 }
 public static int Resolve(Track[] tracks,string scene){
  int local=Match(tracks.Select(t=>t.Path).TakeWhile(Supported).ToArray(),scene);
  return local>=0?local:Array.FindIndex(tracks,t=>t.Scenes.Contains(scene));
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
    CrimsonEgg.HawkPlayer.Mount(host,state);
   }catch(Exception ex){GD.PushWarning("[Griffith] music "+ex.Message);}
  }).CallDeferred();
 }
}
public partial class CrimsonEgg {
 internal sealed partial class HawkPlayer(IRunState run) {
  readonly CanvasLayer layer=new(){Name="WhiteHawkMusic",Layer=3};
  readonly AudioStreamPlayer voice=new(){Name="WhiteHawkPlayer",MaxPolyphony=1};
  const string Root=HawkPlaylist.Root;
  readonly Control dock=GD.Load<PackedScene>(Root+"deck.tscn").Instantiate<Control>();
  Control box,handle;
  ModStorage data;
  OptionButton tracks,mode;
  Label info,time,artist,caption,number;
  Button play,lrc;
  HSlider seek,volume;
  ShaderMaterial record,sleeve;
  HawkPlaylist.Track[] library=[];
  (double at,string text)[] lyrics=[];
  int generation;
  string current="",scene="";
  float gain=.65f,lastBgm=-1,phase;
  bool muted,closed,drag,enabled,loaded,loading,showLyrics=true;
  Vector2 anchor=new(.98f,.165f);
  Color tint=new("dfb976"),target=new("dfb976");
  TNode Get<TNode>(string name) where TNode:Node=>box.GetNode<TNode>(name);
  static bool Exists(Node node)=>GodotObject.IsInstanceValid(node)&&node.IsInsideTree();
  public static void Mount(Node host,IRunState run){
   if(!Exists(host)||host.HasNode("WhiteHawkMusic"))return;
   try{new HawkPlayer(run).Attach(host);}
   catch(Exception ex){
    host.GetNodeOrNull<Node>("WhiteHawkMusic")?.QueueFree();
    GD.PushWarning("[Griffith] player "+ex);
   }
  }
  object roomKey;
  string resumePath="";
  float resumeAt,fade=1;
  void Forget(){router.Clear();resumePath="";resumeAt=0;}
  string Scene(){
   if(run==null)return "Hawk";
   var r=run.CurrentRoom;
   var enemy=(r as CombatRoom)?.Encounter;
   var egg=run.Players[0].Relics.OfType<CrimsonEgg>().FirstOrDefault();
   if(!ReferenceEquals(r,roomKey)){Forget();roomKey=r;}
   var normal=HawkPlaylist.Scene((r as EventRoom)?.CanonicalEvent is BlackSun,enemy is HillGate,enemy is ZoddGate,
     r?.RoomType is RoomType.Boss or RoomType.Elite,r?.RoomType is RoomType.Shop or RoomType.RestSite,
     egg?.Dark==true&&run.CurrentActIndex>=2,egg?.Dark==true);
   if(!MusicRoute.Exclusive(normal))normal=r?.RoomType switch{
    RoomType.Shop=>"Shop",RoomType.RestSite=>"Rest",RoomType.Elite=>"Elite",_=>normal
   };
   var hero=run.Players[0].Creature;
   var combat=MegaCrit.Sts2.Core.Combat.CombatManager.Instance;
   bool live=r is CombatRoom&&combat.IsInProgress&&!combat.IsOverOrEnding&&!combat.IsAboutToLose;
   if(!live||hero.CurrentHp<=0||hero.MaxHp<=0)Forget();
   return router.ResolveScene(normal,live,hero.CurrentHp,hero.MaxHp,external);
  }
  void Mix(bool playing){
   var audio=NAudioManager.Instance;
   var settings=SaveManager.Instance?.SettingsSave;
   if(settings==null||!GodotObject.IsInstanceValid(audio))return;
   float bgm=settings.VolumeBgm;
   if(playing){
    if(!muted||bgm!=lastBgm){audio.SetBgmVol(0);lastBgm=bgm;muted=true;}
    voice.VolumeDb=Mathf.LinearToDb(Math.Max(.00001f,fade*gain*bgm*bgm*settings.VolumeMaster*settings.VolumeMaster));
   }else if(muted){audio.SetBgmVol(bgm);muted=false;}
  }
  void Stop(){
   Forget();issue="";fade=1;++generation;loading=false;enabled=false;current=scene="";
   voice.Stop();voice.StreamPaused=false;voice.Stream=null;Mix(false);
   play.Text=T("播放");seek.Value=0;lyrics=[];caption.Hide();
   Display(tracks.Selected);RefreshList();
  }
  void Display(int i){
   time.Text="0:00   /   —";
   if(i<0||i>=library.Length){info.Text=T("无法访问音乐目录");artist.Text="";return;}
   var item=library[i];
   target=new Color(item.Tint);
   number.Text=$"NO.   {i+1:00}    /    {library.Length:00}";
   info.Text=item.Title;info.TooltipText=item.Title;
   artist.Text=item.Artist;artist.TooltipText=item.Path;
   if(item.Source=="berserk"){
    artist.Text+="   ·   BERSERK";
    artist.TooltipText=item.Title+" — "+item.Artist+"\nBERSERK";
   }else if(item.Source!=""){
    artist.Text+="   ·   CC BY 4.0";
    artist.TooltipText=item.Title+" — "+item.Artist+"\nhttps://www.scottbuckley.com.au/library/"+item.Source+"/\nhttps://creativecommons.org/licenses/by/4.0/";
   }
  }
  void SaveOptions(){
   if(!loaded||closed||data==null)return;
   try{data.WriteText("music-settings.txt",$"{mode.Selected}|{(int)volume.Value}|{(int)(anchor.X*10000)}|{(int)(anchor.Y*10000)}|{(showLyrics?1:0)}");}
   catch(Exception ex){GD.PushWarning("[Griffith] music settings "+ex.Message);}
  }
  void Preferences(){
   try{
    data=ModStorage.For("Griffith");
    var opts=data?.ReadText("music-settings.txt")?.Split('|');
    if(opts?.Length>=2&&int.TryParse(opts[0],out int m)&&int.TryParse(opts[1],out int v)){
     mode.Select(Math.Clamp(m,0,FavoritesMode));volume.Value=Math.Clamp(v,0,100);
    }
    if(opts?.Length>=5&&int.TryParse(opts[2],out int x)&&int.TryParse(opts[3],out int y)){
     anchor=new(Math.Clamp(x/10000f,0,1),Math.Clamp(y/10000f,0,1));
     showLyrics=opts[4]!="0";
    }
   }catch(Exception ex){GD.PushWarning("[Griffith] music preferences "+ex.Message);}
   loaded=true;
   gain=(float)volume.Value/100;
   lrc.ButtonPressed=showLyrics;
  }
  void Pick(int i){
   Forget();issue="";
   if(i<0||i>=library.Length)return;
   if(mode.Selected==3||(mode.Selected==FavoritesMode&&!favorites.Has(library[i].Path))){mode.Select(0);SaveOptions();}
   if(current==library[i].Path&&!loading&&voice.Playing&&!voice.StreamPaused){ShowReason();return;}
   Start(i);
  }
  void Scan(){
   var list=new List<HawkPlaylist.Track>();
   router.Broken.Clear();issue="";
   string remembered=tracks.Selected>=0&&tracks.Selected<library.Length?library[tracks.Selected].Path:"";
   try{
    data??=ModStorage.For("Griffith");
    if(data.FolderExists("Music")||data.CreateFolder("Music")){
     foreach(var path in data.List("Music").Where(HawkPlaylist.Supported).Distinct(StringComparer.Ordinal).OrderBy(p=>p,StringComparer.OrdinalIgnoreCase))
      list.Add(new(path,HawkPlaylist.Title(path),T("本地曲目"),"abbded",[],""));
    }
   }catch(Exception ex){GD.PushWarning("[Griffith] local music "+ex.Message);}
   list.AddRange(HawkPlaylist.Included(Godot.FileAccess.GetFileAsString(Root+"playlist.txt")));
   library=list.ToArray();
   tracks.Clear();
   var repeated=library.GroupBy(t=>t.Title,StringComparer.OrdinalIgnoreCase)
    .Where(g=>g.Count()>1).Select(g=>g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
   for(int n=0;n<library.Length;n++){
    var entry=library[n];
    string sourceTag=repeated.Contains(entry.Title)?"  ·  "+M(HawkPlaylist.Supported(entry.Path)?2:1):"";
    tracks.AddItem($"{n+1:00}    {entry.Title}{sourceTag}");
   }
   tracks.Disabled=play.Disabled=library.Length==0;
   CheckFavorites();
   int i=Array.FindIndex(library,t=>t.Path==current);
   bool resume=enabled&&mode.Selected==3;
   if(i>=0&&!loading){tracks.Select(i);Display(i);}
   else{
    int aria=HawkPlaylist.AriaTrack(library.Select(t=>t.Path).ToArray());
    int rememberedAt=Array.FindIndex(library,t=>t.Path==remembered);
    if(library.Length>0)tracks.Select(rememberedAt>=0?rememberedAt:Math.Max(0,aria));
    Stop();
   }
   if(resume)Follow();
   if(mode.Selected==FavoritesMode&&!favorites.Has(library[tracks.Selected].Path)){
    tracks.Select(FavoriteStep());Display(tracks.Selected);
   }
   if(remembered!=""&&!library.Any(t=>t.Path==remembered))issue=M(11);
   RefreshList();
  }
  async void Start(int i,float offset=0){
   if(closed||i<0||i>=library.Length)return;
   int token=++generation;loading=true;enabled=true;
   bool cross=voice.Playing&&!voice.StreamPaused;
   if(!cross){voice.Stop();voice.Stream=null;current="";}
   var item=library[i];tracks.Select(i);Display(i);
   play.Text=T("停止");info.Text=T("读取中…");caption.Hide();
   ShowReason();
   try{
    var path=item.Path;
    var result=await Task.Run(()=>{
     bool local=HawkPlaylist.Supported(path);
     byte[] raw=local?data.ReadBytes(path):Godot.FileAccess.GetFileAsBytes(path);
     string text=null;
     if(local){
      string sidecar=path[..path.LastIndexOf('.')]+".lrc";
      try{if(data.Exists(sidecar))text=data.ReadText(sidecar);}catch(Exception){/* optional */}
     }
     return (raw,lines:HawkPlaylist.Lyrics(text));
    });
    if(closed||token!=generation)return;
    var bytes=result.raw;
    if(bytes==null||bytes.Length<16)throw new InvalidOperationException();
    AudioStream stream=path.ToLowerInvariant() switch {
     var p when p.EndsWith(".mp3")=>AudioStreamMP3.LoadFromBuffer(bytes),
     var p when p.EndsWith(".ogg")=>AudioStreamOggVorbis.LoadFromBuffer(bytes),
     _=>AudioStreamWav.LoadFromBuffer(bytes)
    };
    if(stream==null||stream.GetLength()<=0)throw new InvalidOperationException();
    if(stream is AudioStreamWav wav)wav.LoopMode=AudioStreamWav.LoopModeEnum.Disabled;
    if(cross){
     for(int j=0;j<5;j++){
      if(closed||token!=generation)return;
      fade=(4-j)*.2f;Mix(true);
      await layer.ToSignal(layer.GetTree().CreateTimer(.024,true,false,true),SceneTreeTimer.SignalName.Timeout);
     }
    }
    if(closed||token!=generation)return;
    fade=.08f;voice.Stop();voice.Stream=stream;voice.StreamPaused=false;
    lyrics=result.lines;current=path;seek.MaxValue=stream.GetLength();seek.Value=0;
    router.Broken.Remove(path);loading=false;Mix(true);voice.Play(offset>=0&&offset<seek.MaxValue?offset:0);play.Text=T("暂停");info.Text=item.Title;RefreshList();
   }catch(Exception ex){
    if(!closed&&token==generation){
     loading=false;fade=1;router.Broken.Add(item.Path);
     if(mode.Selected==3)Follow();
     else if(mode.Selected==FavoritesMode&&FavoriteStep(i)>=0){Change(1);return;}
     else{Stop();info.Text=T("无法播放，请检查音频文件。");}
     issue=T("无法播放，请检查音频文件。");ShowReason();
     GD.PushWarning("[Griffith] decode failed: "+ex.GetType().Name);
    }
   }
  }
  void Change(int step){
   Forget();issue="";
   if(library.Length==0)return;
   if(mode.Selected==3){mode.Select(0);SaveOptions();}
   if(mode.Selected==FavoritesMode){
    int next=FavoriteStep(tracks.Selected,step);
    if(next>=0)Start(next);else Stop();
    return;
   }
   int i=HawkPlaylist.Step(tracks.Selected,library.Length,step);
   if(mode.Selected==2&&library.Length>1)i=HawkPlaylist.Step(tracks.Selected,library.Length,Random.Shared.Next(1,library.Length));
   Start(i);
  }
  void Follow(){
   if(library.Length==0)return;
   string was=scene;string next=Scene();
   if(next=="Crisis"&&was!="Crisis"&&current!=""&&voice.Playing&&!loading){
    resumePath=current;resumeAt=voice.GetPlaybackPosition();
   }
   int i=router.Choose(library,next,out bool missing);
   if(i<0){
    Stop();enabled=true;scene=next;info.Text=T("该场景没有匹配曲目。");play.Text=T("停止");
    issue=missing?M(11):info.Text;ShowReason();return;
   }
   issue=missing?M(11):"";scene=next;enabled=true;
   float at=was=="Crisis"&&next!="Crisis"&&resumePath==library[i].Path?resumeAt:0;
   if(next!="Crisis"){resumePath="";resumeAt=0;}
   if(loading&&tracks.Selected==i){ShowReason();return;}
   if(current==library[i].Path&&voice.Stream!=null&&(voice.Playing||voice.StreamPaused)){
    ++generation;loading=false;tracks.Select(i);Display(i);
    voice.StreamPaused=false;play.Text=T("暂停");Mix(true);RefreshList();return;
   }
   Start(i,at);
  }
  void Toggle(){
   if(loading){Stop();return;}
   if(voice.Stream==null){
    if(enabled){Stop();return;}
    if(mode.Selected==3)Follow();
    else if(mode.Selected==FavoritesMode&&!favorites.Has(library[tracks.Selected].Path))Change(1);
    else Start(tracks.Selected);
   }else{
    voice.StreamPaused=!voice.StreamPaused;enabled=!voice.StreamPaused;
    play.Text=T(enabled?"暂停":"播放");Mix(enabled);
    if(enabled&&mode.Selected==3)Follow();
    ShowReason();
   }
  }
  static string Stamp(double s)=>$"{(int)s/60}:{(int)s%60:00}";
  void Tick(Node host){
   if(closed)return;
   if(host is CanvasItem backdrop&&!backdrop.IsVisibleInTree()){
    if(layer.Visible){layer.Hide();box.Hide();Stop();}
    return;
   }
   if(!layer.Visible)layer.Show();
   if(!ReferenceEquals(roomKey,run?.CurrentRoom)){Forget();roomKey=run?.CurrentRoom;}
   if(enabled&&mode.Selected==3&&scene!=Scene())Follow();
   if(enabled&&!loading&&fade<1)fade=Math.Min(1,fade+.15f);
   if(voice.Stream!=null&&enabled)Mix(true);
   bool awake=enabled&&!loading&&voice.Playing;
   if(awake)phase=(phase+.027f)%Mathf.Tau;
   if(awake)record.SetShaderParameter("phase",phase);
   if(!tint.IsEqualApprox(target)){
    tint=tint.Lerp(target,.12f);
    if(Math.Abs(tint.R-target.R)+Math.Abs(tint.G-target.G)+Math.Abs(tint.B-target.B)<.002f)tint=target;
    record.SetShaderParameter("tint",tint);sleeve.SetShaderParameter("tint",tint);
    artist.Modulate=tint;Get<Label>("Header").Modulate=tint;
   }
   if(voice.Stream==null||loading)return;
   var pos=voice.GetPlaybackPosition();
   if(showLyrics&&lyrics.Length>0&&awake){
    int i=Array.FindLastIndex(lyrics,line=>line.at<=pos);
    caption.Text=i>=0?lyrics[i].text:"";caption.Visible=caption.Text.Length!=0;
   }else caption.Hide();
   if(!box.Visible)return;
   if(!drag)seek.Value=pos;
   time.Text=Stamp(seek.Value)+"   /   "+Stamp(seek.MaxValue);
  }
  Vector2 Area()=>layer.GetViewport().GetVisibleRect().Size;
  Vector2 Span()=>(Area()-handle.Size*dock.Scale).Max(Vector2.One);
  void Place(){
   Vector2 v=Area();
   float k=Math.Min(1.15f,Math.Min(Math.Min(v.X/1320,v.Y/780),Math.Min(v.X/424,v.Y/480)));
   dock.Scale=Vector2.One*k;
   dock.Position=Span()*anchor;
   Vector2 corner=new(dock.Position.X+60*k-box.Size.X*k,dock.Position.Y+65*k);
   if(corner.Y+box.Size.Y*k>v.Y)corner.Y=dock.Position.Y-(box.Size.Y+5)*k;
   if(corner.Y<0)corner.X=dock.Position.X<v.X/2?dock.Position.X+64*k:dock.Position.X-(box.Size.X+4)*k;
   box.Position=(corner.Clamp(Vector2.One*4,v-box.Size*k-Vector2.One*4)-dock.Position)/k;
   PlaceDrawer();
   caption.Position=(new Vector2(v.X*.5f,v.Y*.122f)-dock.Position)/k-new Vector2(350,22);
  }
  void Attach(Node host){
   host.AddChild(layer);layer.AddChild(dock);layer.AddChild(voice);
   layer.TreeEntered+=()=>closed=false;
   layer.TreeExiting+=()=>{closed=true;Stop();};
   handle=dock.GetNode<Control>("Handle");box=dock.GetNode<Control>("Box");box.Hide();
   caption=dock.GetNode<Label>("Caption");
   record=(ShaderMaterial)handle.Material;sleeve=(ShaderMaterial)box.Material;
   info=Get<Label>("Song");time=Get<Label>("Time");number=Get<Label>("Number");artist=Get<Label>("Artist");
   artist.RemoveThemeColorOverride("font_color");artist.Modulate=tint;
   info.MouseFilter=artist.MouseFilter=Control.MouseFilterEnum.Pass;
   var header=Get<Label>("Header");header.Text=T("白鹰音乐盒");header.RemoveThemeColorOverride("font_color");header.Modulate=tint;
   handle.TooltipText=header.Text;
   tracks=Get<OptionButton>("Playlist");mode=Get<OptionButton>("Mode");
   foreach(var name in new[]{"顺序循环","单曲循环","随机播放","跟随场景"})mode.AddItem(T(name));
   mode.AddItem(M(20));mode.FitToLongestItem=false;mode.ClipText=true;
   mode.ItemSelected+=i=>{
    SaveOptions();
    if(i==3){Follow();return;}
    Forget();
    if(i==FavoritesMode&&library.Length>0&&!favorites.Has(library[tracks.Selected].Path)){
     int next=FavoriteStep();
     if(next>=0){
      if(enabled||loading)Start(next);
      else{tracks.Select(next);Stop();}
     }
    }else if(voice.Stream==null||loading)Stop();
    ShowReason();
   };
   tracks.ItemSelected+=i=>Pick((int)i);
   Button Bind(string name,string label,Action press,bool icon=false){
    var b=Get<Button>(name);b.TooltipText=T(label);if(!icon)b.Text=b.TooltipText;
    b.Pressed+=press;return b;
   }
   Bind("Close","关闭音乐盒",()=>box.Hide(),true);
   Bind("Prev","上一首",()=>Change(-1),true);
   Bind("Next","下一首",()=>Change(1),true);
   play=Bind("Play","播放",Toggle);play.TooltipText="";
   Bind("Stop","停止",Stop);
   Bind("Folder","打开音乐目录",()=>{try{data?.ShowFolder();}catch(Exception){info.Text=T("无法访问音乐目录");}});
   Bind("Scan","重新扫描",Scan);
   lrc=Get<Button>("Lrc");lrc.ToggleMode=true;lrc.TooltipText="Music / *.lrc";
   lrc.Toggled+=v=>{showLyrics=v;if(!v)caption.Hide();SaveOptions();};
   seek=Get<HSlider>("Seek");seek.DragStarted+=()=>drag=true;
   seek.DragEnded+=changed=>{drag=false;if(changed&&voice.Stream!=null)voice.Seek((float)seek.Value);};
   volume=Get<HSlider>("Volume");volume.TooltipText=T("音乐盒音量");
   volume.ValueChanged+=v=>gain=(float)v/100;volume.DragEnded+=_=>SaveOptions();
   Preferences();Directory();Place();
   var vp=layer.GetViewport();vp.SizeChanged+=Place;
   layer.TreeExiting+=()=>{if(GodotObject.IsInstanceValid(vp))vp.SizeChanged-=Place;};
   layer.TreeEntered+=()=>{if(GodotObject.IsInstanceValid(vp)){vp.SizeChanged+=Place;Place();}};
   bool held=false,moved=false;
   Vector2 from=default,start=default;
   handle.GuiInput+=ev=>{
    if(ev is InputEventMouseButton {ButtonIndex:MouseButton.Left} b){
     if(b.Pressed){held=true;moved=false;from=vp.GetMousePosition();start=dock.Position;}
     else if(held){
      held=false;
      if(moved)SaveOptions();
      else{if(library.Length==0)Scan();box.Visible=!box.Visible;Place();}
     }
     handle.AcceptEvent();
    }else if(ev is InputEventMouseMotion&&held){
     var d=vp.GetMousePosition()-from;
     if(!moved&&d.Length()<5)return;
     moved=true;anchor=((start+d)/Span()).Clamp(Vector2.Zero,Vector2.One);Place();
     handle.AcceptEvent();
    }
   };
   voice.Finished+=()=>{if(!enabled||closed||loading)return;if(mode.Selected is 1 or 3)voice.Play();else Change(1);};
   var timer=new Godot.Timer{WaitTime=1d/30,Autostart=true};timer.Timeout+=()=>Tick(host);layer.AddChild(timer);
  }
 }
}
