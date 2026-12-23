namespace WhiteHawk;
public static partial class FateInk {
 // Each of the seven plates has its own focal point. SunCenter retains the original
 // inspection tool's 960 x 540 coordinates, converted to UV in FateFrame.
 public static Vector2 SunCenter(int page)=>page switch{
  0=>new(479,159),1=>new(157,58),2=>new(649,51),
  3=>new(620,40),4=>new(501,161),5=>new(486,299),_=>new(603,20)
 };
 public static float PreludeBeat(int page)=>page switch{0=>.58f,1=>.24f,2=>.51f,3=>.32f,4=>.38f,5=>.66f,_=>.42f};

 const string FirstPlates="""
// INITIAL. The 073-11 establishing shot is 1774 x 887. Keep the disk and
// silhouettes black. Only the printed corona and existing water glints light up.
vec3 stone(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1774.0,887.0);
 vec2 p=uv*dim;
 vec2 sun=sun_cue.xy*dim;
 float radius=length(p-sun);
 float corona=smoothstep(90.0,95.0,radius)*(1.0-smoothstep(97.0,116.0,radius));
 float sky=1.0-smoothstep(445.0,488.0,p.y);
 float fade=smoothstep(0.0,0.58,t);
 vec3 ink=shade_ink(c,0.24*sky*fade*(1.0-corona));
 float lit=corona*peak(t-sun_cue.z,0.35)*smoothstep(0.48,0.91,c.g);
 ink=wash(ink,vec3(1.0,0.84,0.59),0.29*lit*detail);
 float water=soft(p,vec2(886.0,843.0),vec2(108.0,32.0));
 float reflection=water*smoothstep(0.32,0.79,c.g)*peak(t-0.92,0.34);
 return wash(ink,vec3(1.0,0.84,0.63),reflection*(0.17*detail+0.25*relief));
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
