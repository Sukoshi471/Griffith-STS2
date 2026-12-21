namespace WhiteHawk;

public sealed partial class Motion {
 // Source and permitted changes travel with the assembly as well as the art inventory.
 public const string DeflectionCredit="Free VFX Asset Pack / Impact 1 by CodeManu (https://codemanu.itch.io/vfx-free-pack), CC BY 4.0 https://creativecommons.org/licenses/by/4.0/ . Frames 3-8, retimed, oriented and tinted in engine.";
 public static int DeflectionCell(float age)=>age>=0&&age<.124f?3+Math.Min(5,(int)(age*6/.124f)):-1;
 // True means the atlas owns the whole guard, including its silent tail.
 // A missing sheet leaves the procedural response in place for this strike.
 bool useDeflection;
 bool DrawDeflection(Vector2 at,Vector2 axis,float age){
  if(!useDeflection||deflectSheet==null||axis.LengthSquared()<.01f)return false;
  int cell=DeflectionCell(age);
  if(cell<0)return true;
  var area=new Rect2(291*(cell%6),301*(cell/6),291,301);
  float k=68f/301;
  var dst=new Rect2(-V(160,168)*k,area.Size*k);
  try{
   canvas.DrawSetTransform(at,axis.Angle());
   canvas.DrawTextureRectRegion(deflectSheet,dst,area,new Color(.69f,.88f,1f,.96f*(1-Ease((age-.075f)/.049f))));
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
  return true;
 }
}
