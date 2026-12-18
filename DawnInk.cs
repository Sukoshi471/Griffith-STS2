namespace WhiteHawk;

public static partial class FateInk {
 static float DawnRamp(float x){
  x=Math.Clamp(x,0f,1f);
  return x*x*(3-2*x);
 }
 public static float DawnOpacity(float age)=>age<=0||age>=2.4f?0:DawnRamp(age/.22f)*(1-DawnRamp((age-1.79f)/.61f));

 // The shield rims in eclipse5, ordered from the standard to the far flank.
 // Skip the kneeling prisoner, the swordsman, and the openings between ranks.
 static readonly (Vector2 left,Vector2 right,Vector2 foot)[] DawnWall=[
  (new(14,407),new(40,413),new(17,469)),
  (new(47,385),new(70,376),new(42,445)),
  (new(194,387),new(215,393),new(192,443)),
  (new(223,389),new(245,394),new(219,444)),
  (new(290,394),new(312,399),new(302,448)),
  (new(353,401),new(369,406),new(363,442)),
  (new(566,399),new(585,394),new(576,442)),
  (new(594,402),new(613,400),new(601,446)),
  (new(677,407),new(702,412),new(682,461)),
  (new(856,433),new(881,430),new(870,480)),
  (new(892,424),new(914,426),new(920,476)),
  (new(921,435),new(943,443),new(938,495))
 ];
 static readonly Color DawnIron=new("341c1a"),DawnCopper=new("ef8342"),
  DawnAmber=new("ffc478"),DawnLinen=new("ffefd0");

 // An extra thread follows each torn edge. Motion is zero at its attachment
 // and the delayed gust reaches the free ends in order of their length.
 static void DawnFray(CanvasItem c,Vector2 root,Vector2 tail,float width,float time,float alpha){
  float gust=DawnRamp((time-.15f)/.53f)*(1-DawnRamp((time-1.25f)/.8f));
  var prev=root;
  var cross=tail.Orthogonal().Normalized();
  for(int j=1;j<=10;j++){
   float f=j*.1f;
   float phase=7.1f*time-7*f+.013f*root.Y;
   var q=root+tail*f+cross*(f*gust*(17+11*MathF.Sin(phase)+5*MathF.Sin(1.7f*phase)));
   float w=width*(1.08f-f*.94f);
   c.DrawLine(prev,q,new Color(DawnCopper,alpha*.79f),w,true);
   c.DrawLine(prev+cross*w*.43f,q+cross*w*.43f,new Color(DawnLinen,alpha),.86f,true);
   prev=q;
  }
 }
 internal static void Dawn(CanvasItem canvas,float age){
  float a=DawnOpacity(age);
  if(a<=.001f)return;
  var lamp=new Vector2(56,0);
  float sweep=DawnRamp((age-.05f)/1.66f);
  // Light pours from the small gap above the torn standard, never from
  // the eclipse. Taper before it reaches the surviving men in the centre.
  for(int j=0;j<6;j++){
   float lean=.15f+j*.13f+sweep*.21f;
   float y=316-j*17;
   float width=5+(j%3)*6;
   var end=lamp+new Vector2(lean*y,y);
   var hot=new Color(DawnLinen,a*(j%2==0?.16f:.32f));
   var cold=new Color(DawnAmber,0);
   canvas.DrawPolygon(new Vector2[]{lamp-new Vector2(3,0),lamp+new Vector2(3,0),end+new Vector2(width,0),end-new Vector2(width,0)},
    new Color[]{hot,hot,cold,cold});
  }
  DawnFray(canvas,new Vector2(150,116),new Vector2(70,33),4,age,a);
  DawnFray(canvas,new Vector2(190,194),new Vector2(91,50),6,age-.06f,a);
  DawnFray(canvas,new Vector2(163,250),new Vector2(67,69),5,age-.14f,a);
  DawnFray(canvas,new Vector2(122,253),new Vector2(31,59),2,age-.2f,a);

  // The outer files raise their lances in sequence. Keep the middle open.
  for(int j=0;j<10;j++){
   bool left=j<4;
   var grip=left?new Vector2(9+j*53,379-j*6):new Vector2(744+(j-4)*39,391+(j-4)*8);
   float local=age-.28f-.071f*j;
   float up=DawnRamp(local/.36f);
   float settle=DawnRamp((local-.35f)/.23f);
   var dir=Vector2.Up.Rotated((left?1:-1)*(.89f-.57f*up+.085f*settle+.042f*(j%3)));
   var point=grip+dir*(91+11*(j%4));
   var n=dir.Orthogonal();
   float s=a*up;
   if(s<=.005f)continue;
   canvas.DrawLine(grip,point,new Color(DawnIron,s),3,true);
   canvas.DrawLine(grip+n,point+n,new Color(DawnAmber,.68f*s),.9f,true);
   canvas.DrawColoredPolygon([point+n*3,point+dir*17,point-n*3,point-dir*4],new Color(DawnIron,s));
   canvas.DrawLine(point+n*3,point+dir*17,new Color(DawnLinen,s*(1-.69f*settle)),1.4f,true);
  }
  for(int i=0;i<DawnWall.Length;i++){
   var (l,r,b)=DawnWall[i];
   float t=age-.38f-i*.093f;
   float lift=DawnRamp(t/.17f);
   float lockIn=DawnRamp((t-.17f)/.14f);
   float glow=a*lift*(1-DawnRamp((t-.21f)/.45f));
   if(glow<.004f)continue;
   var d=new Vector2(0,3-6*lift+3*lockIn);
   l+=d;r+=d;b+=d;
   var m=(l+r)*.5f;
   canvas.DrawColoredPolygon([l,m,b],new Color(DawnAmber,.29f*glow));
   canvas.DrawPolyline([b,l,r,b],new Color(DawnAmber,.78f*glow),1.5f,true);
   canvas.DrawLine(m,b,new Color(DawnLinen,glow*.7f),1.2f,true);
   var glint=l.Lerp(r,lockIn);
   var ray=new Vector2(9,-2)*glow;
   canvas.DrawLine(glint-ray,glint+ray,new Color(DawnLinen,glow),2,true);
   canvas.DrawCircle(glint,2.6f,new Color(DawnLinen,glow));
  }
  // Ash carried outward by the same wind as the standard.
  for(int j=0;j<37;j++){
   float f=(age-.031f*j)/1.21f;
   if(f<=0||f>=1)continue;
   var q=new Vector2(19+j*37%185,105+j*47%208)+
    new Vector2((68+j%6*11)*f,37*f+11*MathF.Sin(5*f+j));
   var ray=new Vector2(2+j%5,1.5f*MathF.Cos(j+f*3));
   canvas.DrawLine(q,q+ray,new Color(DawnLinen,a*MathF.Sin(f*MathF.PI)*.86f),j%3==0?2:1,true);
  }
 }
}
