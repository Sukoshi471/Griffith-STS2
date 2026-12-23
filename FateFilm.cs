namespace WhiteHawk;
public static partial class FateInk {
 // The same inexpensive canvas shader is reused by all seven shots. Only the
 // branch for this frame runs. No screen copy, warp, screen-space UI or TIME.
 const string FilmSource=LightTools+"\n"+FirstPlates+"\n"+MemoryLight+"\n"+ReturnLight+"\n"+PrintPlate;
 const string LightTools="""
shader_type canvas_item;
render_mode unshaded;
uniform int panel_id = 0;
uniform vec3 sun_cue = vec3(0.0);       // solar centre in UV, time of first accent
uniform vec4 exposure_data = vec4(0.0); // local page clock, opacity, choice, specular pass

float grey(vec3 c) { return dot(c,vec3(0.26,0.62,0.12)); }
float skin_or_steel(vec3 c) { return smoothstep(0.04,0.58,grey(c)); }
float soft(vec2 p,vec2 at,vec2 extent) {
 vec2 q=(p-at)/extent;
 return 1.0-smoothstep(0.15,1.0,dot(q,q));
}
float stroke(vec2 p,vec2 a,vec2 b,float width) {
 vec2 d=b-a;
 vec2 v=p-a;
 float t=clamp(dot(v,d)/dot(d,d),0.0,1.0);
 return 1.0-smoothstep(width*0.58,width,length(v-d*t));
}
float peak(float x,float half_width) { return 1.0-smoothstep(0.0,half_width,abs(x)); }
vec3 shade_ink(vec3 c,float weight) {
 // Retain the engraved blacks and cool the reflected paper without flattening it.
 return c*mix(vec3(1.0),vec3(0.26,0.37,0.56),clamp(weight,0.0,1.0));
}
vec3 wash(vec3 c,vec3 dye,float weight) {
 return c+(vec3(1.0)-0.78*c)*dye*weight;
}
// Place a single glancing highlight on existing luminous clouds. No analytic ring.
float edge_of_sun(vec2 p,vec2 center,float radius,vec3 c,vec2 direction) {
 vec2 d=(p-center)/radius;
 float plume=smoothstep(0.15,0.69,c.g)*smoothstep(0.35,0.86,c.r);
 return plume*smoothstep(0.34,0.97,dot(d,direction))*(1.0-smoothstep(1.0,3.6,dot(d,d)));
}
""";
 const string PrintPlate="""
void fragment() {
 // FullPlate also issues untextured DrawRect commands for the native frame.
 if(TEXTURE_PIXEL_SIZE.x<0.01 && exposure_data.y>0.0) {
  vec3 c=COLOR.rgb;
  float t=exposure_data.x;
  float detail=exposure_data.w;
  vec3 result=c;
  // The extra sample follows the print's actual incisions. A dark silhouette
  // cannot acquire an independent synthetic outline or light in empty space.
  float relief=0.0;
  if(detail>0.0) {
   vec3 beyond=texture(TEXTURE,UV+vec2(0.0028,0.0039)).rgb;
   relief=clamp(2.6*(grey(c)-grey(beyond)),0.0,1.0);
  }
  if(panel_id==0) { result=stone(UV,c,t,relief,detail); }
  else if(panel_id==1) { result=dusk(UV,c,t,relief,detail); }
  else if(panel_id==2) { result=vacancy(UV,c,t,relief,detail); }
  else if(panel_id==3) { result=turn_back(UV,c,t,exposure_data.z,relief,detail); }
  else if(panel_id==4) { result=last_sunset(UV,c,t,relief,detail); }
  else if(panel_id==5) { result=hold_fast(UV,c,t,relief,detail); }
  else if(panel_id==6) { result=break_out(UV,c,t,relief,detail); }
  COLOR.rgb=mix(c,clamp(result,vec3(0.0),vec3(1.0)),exposure_data.y);
 }
}
""";
}
