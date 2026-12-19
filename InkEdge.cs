namespace WhiteHawk;
public sealed partial class Motion {
 // The printed sky and terrain should run dry at their edge. Preserve the
 // exact registered UVs, including concavities. Rigid pieces stay rigid.
 sealed class Wash {
  readonly Vector2[] pts,uv;
  readonly Color[] tint,draw;
  readonly int[] indices;
  public Wash(RelicPiece part,float band){
   var outline=part.shape;
   var mesh=Geometry2D.TriangulatePolygon(outline);
   if(mesh.Length==0)return;
   const int n=12;
   int count=(n+1)*(n+2)/2*mesh.Length/3;
   pts=new Vector2[count];uv=new Vector2[count];tint=new Color[count];draw=new Color[count];
   indices=new int[n*n*mesh.Length];
   int k=0,h=0;
   var pivot=part.uv[0]*V(472,359)-outline[0];
   for(int f=0;f<mesh.Length;f+=3){
    var origin=outline[mesh[f]];
    var u=outline[mesh[f+1]]-origin;
    var v=outline[mesh[f+2]]-origin;
    for(int y=0;y<=n;y++){
     int span=n-y;
     for(int x=0;x<=span;x++){
      var p=origin+(u*x+v*y)/n;
      pts[k]=p;uv[k]=(p+pivot)/V(472,359);
      float dist=band*band*2;
      for(int j=0;j<outline.Length;j++){
       var a=outline[j];var edge=outline[(j+1)%outline.Length]-a;
       var inner=p-a;
       dist=Math.Min(dist,(inner-edge*Math.Clamp(inner.Dot(edge)/Math.Max(.001f,edge.LengthSquared()),0,1)).LengthSquared());
      }
      float fiber=4f*Mathf.Sin((p.X-.29f*p.Y)*.168f)+3f*Mathf.Cos((p.Y+.12f*p.X)*.66f);
      float ink=Ease(MathF.Sqrt(dist)/Math.Max(5,band+fiber));
      tint[k]=new Color(.53f+.47f*ink,.49f+.49f*ink,.58f+.39f*ink,ink);
      if(x<span){
       indices[h++]=k;indices[h++]=k+1;indices[h++]=k+span+1;
       if(x+1<span){
        indices[h++]=k+span+1;indices[h++]=k+1;indices[h++]=k+span+2;
       }
      }
      k++;
     }
    }
   }
  }
  public bool Ink(Node2D surface,Texture2D texture,float opacity){
   if(indices==null)return false;
   for(int i=0;i<draw.Length;i++){
    var c=tint[i];c.A*=opacity;draw[i]=c;
   }
   RenderingServer.CanvasItemAddTriangleArray(surface.GetCanvasItem(),indices,pts,draw,uv,texture:texture.GetRid());
   return true;
  }
 }
 // Keep connected anatomy, architecture and the procession on one
 // registration. The sky breaks at the silhouette, away from the face.
 static readonly RelicPiece shout=new(56,V(221,161),
  V(4,115),V(45,41),V(96,27),V(133,0),V(237,3),V(304,50),V(324,36),V(348,49),V(454,0),V(438,90),V(465,72),
  V(413,211),V(448,188),V(379,297),V(302,333),V(125,295),V(18,302),V(69,263),V(36,259),V(106,217),V(63,184));
 static readonly RelicPiece victory=new(77,V(236,191),
  V(9,85),V(40,31),V(70,88),V(122,53),V(182,88),V(327,33),V(363,89),V(436,8),V(403,107),V(470,63),
  V(384,226),V(436,202),V(362,283),V(338,268),V(236,349),V(151,312),V(156,329),V(58,298),V(6,212),V(36,222));
 static readonly RelicPiece summit=new(80,V(234,194),
  V(2,67),V(72,95),V(139,61),V(176,84),V(251,18),V(316,8),V(407,38),V(465,7),V(427,122),V(467,106),
  V(395,193),V(452,167),V(351,227),V(259,242),V(316,282),V(184,313),V(23,356),V(47,307),V(3,321));
 static readonly RelicPiece city=new(81,V(249,178),
  V(3,130),V(115,65),V(67,66),V(214,13),V(204,31),V(391,0),V(317,78),V(469,34),V(422,136),
  V(456,115),V(372,227),V(419,204),V(301,339),V(151,357),V(176,310),V(45,293),V(115,247),V(38,217));
 static readonly RelicPiece keep=new(86,V(246,180),
  V(2,205),V(113,87),V(124,26),V(165,41),V(230,9),V(285,19),V(319,84),V(357,96),V(448,28),V(430,83),
  V(470,67),V(442,242),V(417,233),V(376,279),V(134,334),V(209,294),V(40,331),V(65,273),V(4,287));
 void Relief(RelicPiece piece,Vector2 center,float scale,float a){
  if(!sceneTextures.TryGetValue(piece.key,out var tex))sceneTextures[piece.key]=tex=Art.Tex("card"+piece.key);
  if(tex==null)return;
  canvas.DrawSetTransform(center,0,V(scale,scale));
  try{InkEdge(piece,tex,a,31);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 static readonly Dictionary<RelicPiece,Wash> prints=new();
 void InkEdge(RelicPiece part,Texture2D tex,float a,float band){
  if(!prints.TryGetValue(part,out var wash))prints[part]=wash=new Wash(part,band);
  if(!wash.Ink(canvas,tex,a))canvas.DrawPolygon(part.shape,new Color[]{Alpha(Colors.White,a)},part.uv,tex);
 }
}
