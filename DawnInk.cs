namespace WhiteHawk;
public static partial class FateInk {
 public static float DawnOpacity(float age)=>Ramp(age/.22f)*(1-Ramp((age-1.79f)/.61f));
 public static float ShieldBeat(int index)=>.55f+.093f*index;

 const string ShieldLight="""
// DAWN. A raking reflection reaches each existing boss and rim. l and r
// sit on the top edge, toe follows the inclination of that shield. Light
// is selected by real paint and relief, never a new outline or triangle.
float shield_facet(vec2 p,float delta_sec,vec2 l,vec2 r,vec2 toe,float metal,float relief) {
 if(delta_sec< -0.145 || delta_sec>0.55) { return 0.0; }
 vec2 m=(l+r)*0.5;
 float u=(p.y-m.y-(p.x-m.x)*(r.y-l.y)/(r.x-l.x))/(toe.y-m.y);
 float v=(p.x-mix(m.x,toe.x,u))/((r.x-l.x)*0.5);
 float feather=(1.0-smoothstep(0.65,1.37,abs(v)+0.65*u*u))*smoothstep(-0.17,0.055,u)*(1.0-smoothstep(0.79,1.09,u));
 float time_pos=(delta_sec+0.039)*3.92;
 float edge=peak(u+0.23*v-time_pos,0.45);
 float latch=peak(delta_sec-0.14,0.41);
 return feather*(edge*(1.32*relief+0.76*metal)+latch*(0.88*metal+0.24*relief));
}
float rampart(vec2 p,float t,float metal,float relief) {
 if(p.y<592.0 || p.y>843.0) { return 0.0; }
 float time_offset=t-sun_cue.z;
 float f=0.0;
 // The spaces around the prisoner, the standard and the sword stay open.
 if(p.x<735.0) {
  f+=shield_facet(p,time_offset,vec2(24.0,665.0),vec2(79.0,681.0),vec2(33.0,767.0),metal,relief);
  f+=shield_facet(p,time_offset-0.093,vec2(84.0,630.0),vec2(132.0,616.0),vec2(81.0,712.0),metal,relief);
  f+=shield_facet(p,time_offset-0.186,vec2(354.0,636.0),vec2(402.0,647.0),vec2(356.0,727.0),metal,relief);
  f+=shield_facet(p,time_offset-0.279,vec2(411.0,635.0),vec2(453.0,646.0),vec2(411.0,722.0),metal,relief);
  f+=shield_facet(p,time_offset-0.372,vec2(536.0,644.0),vec2(579.0,653.0),vec2(560.0,730.0),metal,relief);
  f+=shield_facet(p,time_offset-0.465,vec2(650.0,650.0),vec2(684.0,657.0),vec2(672.0,721.0),metal,relief);
 } else if(p.x>1023.0) {
  f+=shield_facet(p,time_offset-0.558,vec2(1046.0,650.0),vec2(1085.0,645.0),vec2(1067.0,721.0),metal,relief);
  f+=shield_facet(p,time_offset-0.651,vec2(1098.0,652.0),vec2(1136.0,658.0),vec2(1117.0,730.0),metal,relief);
  f+=shield_facet(p,time_offset-0.744,vec2(1254.0,669.0),vec2(1299.0,677.0),vec2(1264.0,756.0),metal,relief);
  f+=shield_facet(p,time_offset-0.837,vec2(1587.0,705.0),vec2(1635.0,701.0),vec2(1611.0,793.0),metal,relief);
  f+=shield_facet(p,time_offset-0.930,vec2(1650.0,694.0),vec2(1697.0,702.0),vec2(1711.0,779.0),metal,relief);
  f+=shield_facet(p,time_offset-1.023,vec2(1701.0,713.0),vec2(1748.0,726.0),vec2(1738.0,809.0),metal,relief);
 }
 return f;
}
vec3 first_light(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 p=uv*vec2(1780.0,883.0);
 float paper=skin_or_steel(c);
 float pennant=soft(p,vec2(207.0,202.0),vec2(316.0,306.0));
 float captive=soft(p,vec2(274.0,763.0),vec2(177.0,160.0));
 float guard=soft(p,vec2(874.0,586.0),vec2(165.0,224.0));
 float plane=smoothstep(0.43,0.74,uv.y);
 float horizon=1.0-smoothstep(0.21,0.64,uv.y);
 float recover=smoothstep(1.23,1.91,t);
 float protect=guard*0.71+captive*recover*0.97;
 // The sky contracts over the distant hand; the front is illuminated by
 // the opening above the standard, already clipped by the banner itself.
 float night=0.33+0.43*horizon+0.24*(1.0-smoothstep(0.25,0.89,t));
 night*=1.0-0.78*pennant;
 vec3 base=shade_ink(c,night*(1.0-protect));
 float flag_time=t-(0.02+0.00038*p.x+0.00049*p.y);
 float cloth=pennant*peak(flag_time,0.34)*smoothstep(0.08,0.55,c.g);
 base=wash(base,vec3(1.0,0.78,0.45),cloth*(0.62+0.45*relief));
 // The reflection runs down the uncovered edge of the sword.
 float sword=stroke(p,vec2(964.0,606.0),vec2(1038.0,743.0),14.0);
 float steel=sword*peak(t-(0.36+0.0011*(p.y-606.0)),0.105);
 base=wash(base,vec3(0.88,0.94,1.0),detail*steel*paper+steel*relief);
 float glint=rampart(p,t,paper,relief);
 float swath=peak(t-0.608-1.028*uv.x,0.34)*plane*peak(p.y-(631.0+95.0*uv.x),140.0);
 base=wash(base,vec3(1.0,0.72,0.34),0.30*paper*swath+detail*glint);
 // The last cue bends back towards the captive, not into the black sun.
 float back=peak(t-1.58,0.46)*guard*paper;
 float home=smoothstep(1.45,1.89,t)*captive;
 base=wash(base,vec3(1.0,0.78,0.45),0.47*back+home*(0.61*paper+0.66*relief));
 return base;
}
""";
}
