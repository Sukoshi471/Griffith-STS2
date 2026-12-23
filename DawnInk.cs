namespace WhiteHawk;
public static partial class FateInk {
 public static float DawnOpacity(float age)=>Ramp(age/.22f)*(1-Ramp((age-1.79f)/.61f));

 const string ReturnLight="""
// DAWN. The hand catches the light. Leave the ink of the abyss untouched.
vec3 hold_fast(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 float hands=soft(p,sun_cue.xy*dim,vec2(76.0,115.0));
 float face=soft(p,vec2(874.0,683.0),vec2(76.0,66.0));
 float reflected=hands*peak(t-sun_cue.z,0.47)+0.55*face*peak(t-1.20,0.52);
 vec3 ink=shade_ink(c,0.15*(1.0-hands)*(1.0-face));
 return wash(ink,vec3(1.0,0.78,0.50),reflected*(0.14*skin_or_steel(c)+0.19*detail*relief));
}
// BREAKOUT. Trace the painted rim, then the rider and the armour at the right.
vec3 break_out(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 float corona=peak(length(p-sun_cue.xy*dim)-23.0,17.0)*peak(t-sun_cue.z,0.34);
 float rider=soft(p,vec2(1112.0,345.0),vec2(134.0,108.0))*peak(t-0.87,0.46);
 float shoulder=soft(p,vec2(1473.0,431.0),vec2(146.0,88.0))*peak(t-1.39,0.48);
 float gleam=(0.15*corona+0.12*rider+0.10*shoulder)*skin_or_steel(c);
 return wash(c,vec3(1.0,0.74,0.42),gleam+(0.19*rider+0.23*shoulder)*relief*detail);
}
""";
}
