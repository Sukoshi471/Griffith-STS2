namespace WhiteHawk;
public static partial class FateInk {
 public static float BirthOpacity(float age)=>Ramp(age/.22f)*(1-Ramp((age-1.88f)/.52f));

 const string MemoryLight="""
// BIRTH, the last daylight (073-02). Preserve the printed oval in shadow.
// Pick out the cloud rim, then the hanging drop and its reflection below.
vec3 last_sunset(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 vec2 sun=sun_cue.xy*dim;
 float sunset=soft(p,sun,vec2(510.0,286.0));
 float descent=smoothstep(0.13,1.52,t);
 float light=smoothstep(0.16,0.88,c.g);
 float shore=1.0-smoothstep(601.0,646.0,p.y);
 vec3 ink=shade_ink(c,0.37*descent*shore*light*(1.0-0.73*sunset));
 float rim=sunset*peak(t-sun_cue.z,0.36)*relief;
 float drop=soft(p,vec2(959.0,614.0),vec2(5.5,10.0))*peak(t-0.78,0.26);
 float water=soft(p,vec2(953.0,831.0),vec2(164.0,52.0))*peak(t-1.22,0.39);
 return wash(ink,vec3(1.0,0.77,0.44),light*(0.15*rim+0.22*drop*detail+0.26*water*relief));
}
""";
}
