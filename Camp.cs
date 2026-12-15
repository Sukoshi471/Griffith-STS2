using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Rooms;
namespace WhiteHawk;

[HarmonyPatch(typeof(NRestSiteRoom),nameof(NRestSiteRoom._Ready))]
public static class Camp {
 public static int[] Roster(Road road,int mask){
  var list=new List<int>{road==Road.Femto?13:road==Road.Defiance?14:12};
  for(int i=road==Road.Femto?7:0;i<(road==Road.Femto?12:7)&&list.Count<4;i++)
   if((mask&(1<<i))!=0)list.Add(i);
  return list.ToArray();
 }
 static void Postfix(NRestSiteRoom __instance){
  var room=__instance;
  var actors=room.Characters;
  if(actors==null||actors.Count!=1)return;
  var host=actors[0];
  var egg=host.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(egg==null)return;
  var bg=room.GetNodeOrNull<Control>("BgContainer");
  if(bg==null||bg.HasNode("HawkCamp"))return;
  var cast=Roster(egg.Route,egg.Team);
  var textures=cast.Select(id=>Art.Tex("camp"+id)).ToArray();
  if(textures.Any(t=>t==null))return;
  var layer=new Control{Name="HawkCamp",MouseFilter=Control.MouseFilterEnum.Ignore};
  var sprites=new Sprite2D[cast.Length];
  foreach(int i in new[]{2,3,1,0}){
   if(i>=cast.Length)continue;
   var s=new Sprite2D{Texture=textures[i],FlipH=i==1||i==3,Name="Seat"+cast[i]};
   layer.AddChild(s);sprites[i]=s;
  }
  void Arrange(){
   var size=bg.Size;
   if(size.X<1||size.Y<1)size=room.GetViewportRect().Size;
   float scale=Math.Min(size.X/1400f,size.Y/1080f);
   for(int i=0;i<cast.Length;i++){
    var s=sprites[i];
    float h=(i<2?296:230)*scale;
    s.Scale=Vector2.One*h/s.Texture.GetHeight();
    float dx=(i<2?300:520)*(s.FlipH?1:-1);
    s.Position=new Vector2(size.X/2+dx*scale,size.Y*.89f-(i<2?0:102)*scale-h*.5f);
   }
  }
  bg.AddChild(layer);
  Arrange();bg.Resized+=Arrange;
  foreach(var child in host.GetChildren().OfType<Node2D>())
   if(child.GetClass()=="SpineSprite")child.Visible=false;
 }
}
