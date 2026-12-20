namespace WhiteHawk;
public static partial class FateInk {
 // All six plates have a different horizon. SunCenter retains the original
 // inspection tool's 960 x 540 coordinates, converted to UV in FateFrame.
 public static Vector2 SunCenter(int page)=>page switch{
  0=>new(842,321),1=>new(157,58),2=>new(649,51),
  3=>new(620,40),4=>new(482,153),_=>new(597,58)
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

// CHOICE. The remembered battlefield (078-12). Cue is now the face
// above the interlocked shoulders. Preserve untouched ink at rest.
vec3 turn_back(vec2 uv,vec3 c,float t,float bias,float relief,float detail) {
 vec2 p=uv*vec2(1024.0,512.0);
 float faces=soft(p,sun_cue.xy*vec2(1024.0,512.0),vec2(69.0,65.0));
 faces=max(faces,soft(p,vec2(759.0,74.0),vec2(64.0,64.0)));
 float shoulder=stroke(p,vec2(607.0,80.0),vec2(717.0,84.0),40.0);
 float cloak=stroke(p,vec2(579.0,165.0),vec2(259.0,204.0),102.0);
 float silver=skin_or_steel(c)*(0.48+0.52*relief*detail);
 float keep=smoothstep(0.0,1.0,-bias);
 float lose=smoothstep(0.0,1.0,bias);
 float breath=0.92+0.08*sin(t*2.2);
 // On sacrifice the shadow rises from the fallen soldiers into the sky.
 // The white cloak and faces are the last details to lose their warmth.
 float line=uv.y+0.07*sin(uv.x*5.7)-0.21*max(faces,shoulder);
 float front=smoothstep(0.92,1.42,line+1.46*lose);
 vec3 burnt=mix(c,vec3(0.85,0.20,0.11)*grey(c),0.78*front);
 vec3 out_c=mix(c,burnt*(1.0-0.48*front),lose);
 out_c=wash(out_c,vec3(1.0,0.53,0.26),lose*silver*faces*0.31*breath);
 // On refusal trace the mantle back to the arm supporting both men.
 float join=peak(t-sun_cue.z-0.33*uv.x,0.25);
 float path=keep*(0.37*cloak+0.60*shoulder+0.32*faces);
 out_c=mix(out_c,out_c*vec3(0.76,0.89,1.0),keep*(1.0-0.9*faces));
 return wash(out_c,vec3(0.62,0.90,1.0),silver*(path*breath+0.14*join*shoulder));
}
""";
}
