namespace WhiteHawk;
using Track=HawkPlaylist.Track;

// Pure routing. A scene contains no track numbers, and never initiates playback.
public sealed class MusicRoute {
 public static readonly string[] Slots=["Hawk","Camp","Shop","Rest","Elite","Boss","Eclipse","Zodd","GodHand","Femto","Falcon","Crisis"];
 public readonly Dictionary<string,string> Bound=new();
 public readonly HashSet<string> Broken=new();
 public bool OptIn;
 public bool InDanger {get;private set;}
 public static string Group(string scene)=>scene switch{"Shop" or "Rest"=>"Camp","Elite"=>"Boss","Crisis"=>"Boss",_=>scene};
 public static bool Exclusive(string scene)=>scene is "Zodd" or "GodHand" or "Eclipse";
 public string ResolveScene(string scene,bool fighting,int hp,int max,bool external=false){
  bool possible=OptIn&&!external&&fighting&&hp>0&&max>0&&!Exclusive(scene);
  InDanger=possible&&(InDanger?5L*hp<2L*max:4L*hp<=max);
  return InDanger?"Crisis":scene;
 }
 public void Clear()=>InDanger=false;
 public static int[] Filter(Track[] songs,string text,int source){
  string key=(text??"").Trim();
  return Enumerable.Range(0,songs.Length).Where(i=>{
   var s=songs[i];bool local=HawkPlaylist.Supported(s.Path);
   return (source==0||source==(local?2:1))&&(key.Length==0||
    s.Title.Contains(key,StringComparison.OrdinalIgnoreCase)||s.Path.Contains(key,StringComparison.OrdinalIgnoreCase)||
    s.Artist.Contains(key,StringComparison.OrdinalIgnoreCase));
  }).ToArray();
 }
 public static bool AcceptPath(string path)=>HawkPlaylist.Supported(path)||
  path!=null&&path.StartsWith(HawkPlaylist.Root,StringComparison.Ordinal)&&HawkPlaylist.Supported("Music/"+path[HawkPlaylist.Root.Length..]);
 public string Pack()=>string.Join("\n",new[]{OptIn?"v1:1":"v1:0"}.Concat(Bound.OrderBy(x=>x.Key).Select(x=>x.Key+"|"+Uri.EscapeDataString(x.Value))));
 public void Restore(string config){
  var lines=(config??"").Replace("\r","").Split('\n');
  Bound.Clear();OptIn=lines[0]=="v1:1";
  if(lines[0] is not ("v1:0" or "v1:1"))return;
  foreach(var row in lines.Skip(1)){
   var pair=row.Split('|',2);
   if(pair.Length!=2||!Slots.Contains(pair[0]))continue;
   var path=Uri.UnescapeDataString(pair[1]);
   if(AcceptPath(path))Bound[pair[0]]=path;
  }
 }
 public int Choose(Track[] all,string scene,out bool missing){
  string group=Group(scene);missing=false;
  var good=all.Where(t=>!Broken.Contains(t.Path)).ToArray();
  foreach(string key in scene==group||scene=="Crisis"?new[]{scene}:new[]{scene,group}){
   if(!Bound.TryGetValue(key,out var path))continue;
   int i=Array.FindIndex(all,t=>t.Path==path&&!Broken.Contains(path));
   if(i>=0)return i;
   missing=true;
  }
  int index=HawkPlaylist.Resolve(good,scene);
  if(index<0&&scene!=group){
   index=scene=="Crisis"?Array.FindIndex(good,t=>t.Scenes.Contains(group)):HawkPlaylist.Resolve(good,group);
  }
  return index<0?-1:Array.IndexOf(all,good[index]);
 }
}

// Store stable relative paths only. A temporarily missing track stays starred,
// but neither it nor a failed decoder can be picked by the playback queue.
public sealed class MusicFavorites {
 readonly HashSet<string> paths=new(StringComparer.Ordinal);
 public bool Has(string path)=>paths.Contains(path);
 public bool Toggle(string path){
  if(!MusicRoute.AcceptPath(path))return false;
  if(!paths.Add(path))paths.Remove(path);
  return true;
 }
 public string Pack()=>string.Join("\n",new[]{"v1"}.Concat(paths.OrderBy(p=>p,StringComparer.Ordinal).Select(Uri.EscapeDataString)));
 public void Restore(string data){
  paths.Clear();
  var lines=(data??"").Replace("\r","").Split('\n');
  if(lines[0]!="v1")return;
  foreach(string row in lines.Skip(1)){
   string p=Uri.UnescapeDataString(row);
   if(MusicRoute.AcceptPath(p)&&!p.Any(char.IsControl))paths.Add(p);
  }
 }
 public int[] Filter(Track[] songs,string query)=>MusicRoute.Filter(songs,query,0).Where(i=>Has(songs[i].Path)).ToArray();
 public int Step(Track[] songs,int at,int direction,HashSet<string> broken){
  for(int n=0;n<songs.Length;n++){
   at=HawkPlaylist.Step(at,songs.Length,direction);
   string p=songs[at].Path;
   if(Has(p)&&!broken.Contains(p))return at;
  }
  return -1;
 }
}
