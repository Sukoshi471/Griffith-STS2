namespace WhiteHawk;
public static partial class FateInk {
 // All six plates have a different horizon. SunCenter retains the original
 // inspection tool's 960 x 540 coordinates, converted to UV in FateFrame.
 public static Vector2 SunCenter(int page)=>page switch{
  0=>new(842,321),1=>new(157,58),2=>new(649,51),
  3=>new(726,59),4=>new(482,153),_=>new(597,58)
 };
 public static float PreludeBeat(int page)=>page switch{0=>.58f,1=>.24f,2=>.51f,3=>.32f,4=>.38f,_=>ShieldBeat(0)};

 const string FirstPlates="""
// INITIAL. The only object that catches the setting sun is already painted
// on the stone. The glint turns with the two trails, ending inside the drops.
vec3 stone(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 p=uv*vec2(1024.0,508.0);
 vec2 sun=sun_cue.xy*vec2(1024.0,508.0);
 float gem=soft(p,vec2(537.0,201.0),vec2(160.0,220.0));
 float sunward=soft(p,sun,vec2(290.0,218.0));
 float eclipse=smoothstep(0.04,0.64,t+(p.x-820.0)/1680.0+0.092*(c.r-c.g));
 float shade=(0.44*(1.0-gem)+0.47*sunward)*eclipse;
 vec3 out_rgb=shade_ink(c,shade);
 float stone_light=gem*smoothstep(0.09,0.51,c.r);
 out_rgb=wash(out_rgb,vec3(0.72,0.105,0.045),0.33*stone_light*peak(t-sun_cue.z,0.55));
 float q=smoothstep(0.07,0.86,t);
 vec2 left_drop=mix(vec2(489.0,119.0),vec2(454.0,213.0),vec2(1.0-(1.0-q)*(1.0-q),q));
 left_drop.x+=6.0*q*(1.0-q)*3.0;
 float w=smoothstep(0.21,1.16,t);
 vec2 right_drop=vec2(612.0+16.0*w*(1.0-w),143.0+100.0*w);
 float cut=soft(p,left_drop,vec2(5.5,15.5))*peak(t-0.58,0.51);
 cut+=soft(p,right_drop,vec2(5.3,15.0))*peak(t-0.80,0.59);
 cut+=soft(p,vec2(456.0,212.0),vec2(7.0,10.0))*peak(t-0.84,0.18);
 cut+=soft(p,vec2(610.0,243.0),vec2(7.0,10.0))*peak(t-1.12,0.27);
 return wash(out_rgb,vec3(1.0,0.69,0.41),cut*(0.36*detail+0.75*relief)*smoothstep(0.22,0.56,c.r));
}

// DUSK. Light retreats from armour and bandages, catches the uneven lip
// of the eclipsed sun once, then goes out across the ranks behind them.
vec3 dusk(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 float pair=max(soft(p,vec2(1000.0,258.0),vec2(154.0,180.0)),
                soft(p,vec2(650.0,401.0),vec2(146.0,140.0)));
 float figures=smoothstep(-0.065,0.13,c.g-0.50*c.r);
 float near_mask=soft(p,vec2(875.0,608.0),vec2(614.0,635.0))*figures;
 float near_time=t-0.09+0.34*uv.y-0.18*uv.x;
 float retreat=smoothstep(0.0,0.50,near_time);
 float sky=smoothstep(0.18,0.88,t+0.23*uv.x-0.21*uv.y);
 float relief_edge=near_mask*peak(near_time-0.24,0.18);
 float extinguish=mix(0.93*sky,0.87*retreat,near_mask)*(1.0-0.76*pair);
 vec3 base=shade_ink(c,extinguish);
 float hot=edge_of_sun(p,sun_cue.xy*dim,35.0,c,vec2(0.86,0.52));
 base=wash(base,vec3(1.0,0.50,0.16),0.74*detail*hot*peak(t-sun_cue.z,0.19));
 return wash(base,vec3(1.0,0.60,0.30),0.70*relief_edge*relief*(1.0-pair));
}

// ABYSS. Leave the last seat under a blade of light; nothing travels
// between portraits and the vacant finger, and the eclipse itself stays fixed.
vec3 vacancy(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 float vacant=soft(p,vec2(1582.0,482.0),vec2(206.0,197.0));
 float palm=smoothstep(0.32,0.82,uv.y);
 float turn=t-0.46*uv.x+0.14*uv.y+0.115*(c.r-c.g);
 float shadow=smoothstep(-0.13,0.41,turn)*(0.75+0.19*palm);
 float finger=smoothstep(0.01,0.17,c.g-0.39*c.r);
 float release=smoothstep(0.36,0.74,t)*vacant*finger;
 vec3 base=shade_ink(c,shadow*(1.0-0.96*release));
 float last_light=peak(uv.x+0.24*uv.y-(0.79+0.31*smoothstep(0.27,0.96,t)),0.12);
 float lit=release*skin_or_steel(c)*(0.31+0.43*last_light+0.75*relief*last_light);
 base=wash(base,vec3(1.0,0.61,0.34),lit);
 float hot=edge_of_sun(p,sun_cue.xy*dim,46.0,c,vec2(0.78,0.63));
 return wash(base,vec3(1.0,0.50,0.28),hot*detail*peak(t-sun_cue.z,0.24));
}

// CHOICE. The open hand in eclipse3 reaches towards the camera. Its five
// fingers and face form two islands of light. Bias is zero until focus exists.
float outstretched(vec2 p) {
 float hand=soft(p,vec2(276.0,365.0),vec2(159.0,155.0));
 hand=max(hand,stroke(p,vec2(181.0,134.0),vec2(277.0,315.0),58.0));
 hand=max(hand,stroke(p,vec2(77.0,288.0),vec2(276.0,336.0),53.0));
 hand=max(hand,stroke(p,vec2(89.0,443.0),vec2(253.0,374.0),46.0));
 hand=max(hand,stroke(p,vec2(193.0,508.0),vec2(238.0,438.0),36.0));
 hand=max(hand,stroke(p,vec2(466.0,362.0),vec2(318.0,401.0),61.0));
 return hand;
}
vec3 turn_back(vec2 uv,vec3 c,float t,float bias,float relief,float detail) {
 vec2 dim=vec2(1024.0,508.0);
 vec2 p=uv*dim;
 float hand=outstretched(p);
 float face=soft(p,vec2(549.0,156.0),vec2(147.0,153.0));
 float eye=stroke(p,vec2(483.0,135.0),vec2(599.0,105.0),36.0);
 float armour=soft(p,vec2(376.0,263.0),vec2(144.0,126.0));
 float red=smoothstep(0.0,1.0,bias);
 float hold=smoothstep(0.0,1.0,-bias);
 float west=1.0-smoothstep(0.25,0.82,uv.x);
 float black_sun=soft(p,sun_cue.xy*dim,vec2(194.0,180.0));
 float reaching=max(hand,face);
 float cut=peak(t-sun_cue.z+0.24*(0.30-uv.x),0.31);
 float quiet=(1.0-0.87*reaching)*(0.39+0.27*black_sun);
 float eclipse_shade=red*smoothstep(0.0,0.94,red+0.30*west);
 float extinguish=(1.0-0.87*face)*(0.43+0.72*hand)*eclipse_shade;
 float shade=quiet*(1.0-black_sun*red)+extinguish+hold*black_sun*0.32;
 vec3 base=shade_ink(c,shade);
 float paper=skin_or_steel(c);
 float key=(0.10+0.24*cut)*max(hand,face+eye*0.32)*paper*(1.0-red);
 base=wash(base,vec3(0.98,0.63,0.43),key);
 // Warm return along fingers, then cheek. Input also drives the return
 // to neutral, so leaving a button cannot cause a second flash.
 float reach=smoothstep(0.04+0.32*uv.x,0.70+0.32*uv.x,-bias);
 float gaze=smoothstep(0.30,0.98,-bias);
 float tips=max(soft(p,vec2(178.0,126.0),vec2(50.0,58.0)),soft(p,vec2(75.0,288.0),vec2(56.0,44.0)));
 tips=max(tips,soft(p,vec2(472.0,350.0),vec2(48.0,40.0)));
 float midtones=1.0-0.64*smoothstep(0.58,0.88,grey(c));
 float palm_fill=reach*hand*paper*(0.17+0.095*tips)*midtones;
 float cheek_fill=gaze*face*paper*(0.065+0.055*eye)*midtones;
 base=wash(base,vec3(1.0,0.70,0.38),palm_fill+cheek_fill);
 // Cool glints only catch the steel, never the palm or face.
 float silver=1.0-smoothstep(0.055,0.21,c.r-c.b);
 float glint=0.48*hold*armour*(1.0-hand)*silver*relief;
 base=wash(base,vec3(0.68,0.83,1.0),glint);
 // On sacrifice the same silver is withheld, drawing the gaze back to the sky.
 float rim=edge_of_sun(p,sun_cue.xy*dim,78.0,c,vec2(-0.56,0.83));
 return wash(base,vec3(1.0,0.35,0.14),detail*rim*(0.26*cut+0.77*red));
}
""";
}
