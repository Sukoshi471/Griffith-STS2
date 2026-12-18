namespace WhiteHawk;
public sealed partial class Motion {
 // Blade roots and axes measured on the painted side of each cup guard.
 static readonly Vector2[] cups=[new(177,230),new(602,132),new(1137,211),new(264,568),new(749,562),new(1159,680),new(306,1092),new(710,847),new(1166,1122),
  new(222,217),new(689,119),new(697,934),new(1063,1059),new(1116,79),new(249,463),new(669,495),new(1103,535),new(280,896)];
 static readonly Vector2[] tips=[new(278,372),new(793,122),new(1245,211),new(389,542),new(855,561),new(1242,750),new(385,1139),new(794,797),new(1250,1194),
  new(375,241),new(790,72),new(802,882),new(1212,1118),new(1217,8),new(370,416),new(794,438),new(1238,465),new(366,838)];
 public static Vector2 RapierRoot(int pose)=>.795f*(cups[pose]-V(cuts[pose][4],cuts[pose][5]));
 public static Vector2 RapierTip(int pose){
  float length=pose switch{0=>142,5 or 6 or 8=>156,7=>184,_=>209};
  return RapierRoot(pose)+(tips[pose]-cups[pose]).Normalized()*length;
 }
 void LongSteel(Vector2 root,Vector2 tip,float opacity){
  var dir=(tip-root).Normalized();
  var side=dir.Orthogonal();
  var ridge=root.Lerp(tip,.79f);
  canvas.DrawColoredPolygon([root+side*4.1f,ridge+side*2,tip,root-side*4.1f],Alpha(new Color("191526"),opacity));
  canvas.DrawColoredPolygon([root+side*2.9f,ridge+side*1.45f,tip-dir*2,root-side*2.9f],Alpha(new Color("8c92ad"),opacity));
  canvas.DrawLine(root+side*1.8f,tip-dir*2,Alpha(new Color("fff4da"),opacity),1.75f,true);
  canvas.DrawLine(root-side*1.6f,ridge-side*.73f,Alpha(new Color("40435b"),opacity),1.25f,true);
  float glint=Pulse((float)((clock*.83)%1));
  canvas.DrawLine(ridge,tip,Alpha(Colors.White,glint*opacity),1.15f,true);
 }
}
