namespace WhiteHawk;
public sealed partial class Motion {
 Texture2D gripSheet;
 // Atlas rectangles, feet and fingertips in the same local pixel space.
 // Conrad shares his skull fringe baseline. Slan turns on the forward toe.
 readonly record struct CouncilGripPose(Rect2 Region,Vector2 Sole,Vector2 Hand,float Scale);
 static readonly CouncilGripPose[] grips=[
  new(new(26,55,477,332),new(265,376),new(119,283),.489f),
  new(new(513,67,505,319),new(765,375),new(622,368),.473f),
  new(new(1029,33,496,354),new(1272,377),new(1123,368),.479f),
  new(new(93,409,329,577),new(170,974),new(266,438),.483f),
  new(new(422,409,590,577),new(686,974),new(442,708),.473f),
  new(new(1026,412,497,574),new(1133,974),new(1131,547),.481f)
 ];
 // Timings after an impact follow the world-space damage interval. A
 // fast setting changes the preparation, never the number of strokes.
 int LoadedGrip(int id,bool active,float u,float strike){
  if(gripSheet==null||id is not (1 or 2))return -1;
  if(strike>.48f)return id==1?2:5;
  if(!HasClash(id)&&!active)return -1;
  if(enemyCount==0||enemyMove!=id){
   if(!active)return -1;
   if(id==1)return u<.077f?-1:u<.196f?0:1;
   return u<.06f?-1:u<.29f?3:u<.411f?-1:4;
  }
  float s=AfterClash/Rate;
  if(id==1)return clashSide==0?(s<.091f?1:s<.161f?2:1):s<.134f?1:s<.295f?2:-1;
  if(clashSide==5||!enemyAccepting)return s<.081f?4:s<.225f?5:-1;
  // High and low overhand returns alternate. The same arm holds the whip.
  if((clashSide&1)==0)return s<.075f?4:s<.132f?5:s<.169f?3:-1;
  return s<.066f?-1:s<.16f?5:4;
 }
 void DrawGrip(int i,int index,Vector2 foot,float turn,Color shade){
  var g=grips[index];
  var size=g.Region.Size*g.Scale;
  var corner=(g.Region.Position-g.Sole)*g.Scale;
  canvas.DrawSetTransform(foot,turn);
  canvas.DrawTextureRectRegion(gripSheet,new Rect2(corner,size),g.Region,shade);
  canvas.DrawSetTransform(Vector2.Zero);
  courtPins[i]=foot+((g.Hand-g.Sole)*g.Scale).Rotated(turn);
 }
}
