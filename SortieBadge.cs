namespace WhiteHawk;

public partial class CrimsonEgg {
 // The child TextureRects obscure the panel beneath them. Use the narrow
 // rail above each portrait, clear of RenewBorder's line at rect.Y - 4.
 static readonly Color sortieMint=new("9bf4de"),sortieGold=new("ffda79"),
  sortieCoral=new("ff8c69"),sortiePaper=new("fff6d7"),sortieInk=new("11141b");
 public static float SortieBadgeAlpha(bool preview,float age){
  if(!float.IsFinite(age)||age<0)return 0;
  if(preview)return .86f+.12f*MathF.Sin(5*age);
  if(age>=.64f)return 0;
  float q=Math.Clamp((age-.35f)/.29f,0,1);
  return 1-q*q*(3-2*q);
 }
 public static Vector2 SortieBadgeCenter(Rect2 rect)=>new(rect.Position.X+.5f*rect.Size.X,rect.Position.Y-9);
 void SortieBadge(Panel box,Rect2 rect,int id,bool preview,bool extra,float age){
  if(id is <0 or >=12||rect.Size.X<48)return;
  float a=SortieBadgeAlpha(preview,age);
  if(a<=.002f)return;
  var p=SortieBadgeCenter(rect);
  var ink=new Color(sortieInk,a);
  var accent=new Color(extra?sortieCoral:preview?sortieMint:sortieGold,a);
  var tip=new Color(sortiePaper,a);
  // Cover only the thin decorative rail, not the reset glint below.
  box.DrawLine(p-new Vector2(22,0),p+new Vector2(22,0),ink,6);
  void Barb(float x,int sign,Color tint){
   var point=p+new Vector2(x,0);
   box.DrawLine(point-new Vector2(4*sign,2),point,tint,1.8f,true);
   box.DrawLine(point-new Vector2(4*sign,-2),point,tint,1.8f,true);
  }
  if(preview){
   // Open, inward-facing brackets denote a potential link. They stay
   // readable even if the panel redraws only when the selected card changes.
   float gap=6+1.5f*MathF.Cos(age*5);
   for(int side=-1;side<=1;side+=2){
    Barb(side*gap,-side,accent);
    if(extra)Barb(side*(gap+6),-side,accent);
    else box.DrawLine(p+new Vector2(13*side,0),p+new Vector2(20*side,0),accent,1.5f,true);
   }
   return;
  }
  // One outbound spear for an action, two heads for an extra action.
  // Start visible: a low refresh rate must not swallow the activation.
  float q1=Math.Min(1,age/.22f);
  float lead=(extra?-3:-9)+(extra?21:27)*(1-(1-q1)*(1-q1));
  float tail=-19+12*Math.Clamp((age-.22f)/.34f,0,1);
  box.DrawLine(p+new Vector2(tail,0),p+new Vector2(lead-2,0),accent,2,true);
  Barb(lead,1,tip);
  if(extra)Barb(lead-7,1,accent);
 }
}
