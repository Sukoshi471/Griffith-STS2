namespace WhiteHawk;
public static partial class FateInk {
 public static float BirthOpacity(float age)=>Ramp(age/.22f)*(1-Ramp((age-1.88f)/.52f));

 const string WingLight="""
// BIRTH. Geometry is expressed in the source print's 1024 x 508 space.
// The two arches between the tips have different widths on either wing.
// They stop the shadow at the scallops, above the sky and ruined pillars.
float scallop(float x,float a,float b,float height) {
 float k=(x-a)/(b-a);
 return height*sqrt(max(0.0,4.0*k*(1.0-k)));
}
float wing_skirt(vec2 p,float side) {
 float end1=mix(27.0,70.0,side);
 float end2=mix(194.0,235.0,side);
 float end3=mix(276.0,314.0,side);
 float lip=418.0;
 if(p.x<end1) { lip=mix(306.0,400.0,pow(max(0.0,p.x/end1),3.1)); }
 else if(p.x<end2) { lip+=0.22*(p.x-end1)-17.0-scallop(p.x,end1,end2,103.0); }
 else if(p.x<end3) { lip=442.0+0.34*(p.x-end2)-scallop(p.x,end2,end3,63.0); }
 else { lip=493.0; }
 return 1.0-smoothstep(lip-6.0,lip+6.0,p.y);
}
float sail_gap(float x,float lo,float hi) {
 float u=clamp((x-lo)/max(hi-lo,1.0),0.0,1.0);
 return 4.0*u*(1.0-u);
}
vec3 black_wings(vec2 uv,vec3 c,float t,float relief,float detail) {
 vec2 dim=vec2(1024.0,508.0);
 vec2 p=uv*dim;
 float side=step(512.0,p.x);
 vec2 local_p=vec2(min(p.x,1024.0-p.x),p.y);
 float x=local_p.x;
 float y=local_p.y;
 float crest=mix(313.0,328.0,side);
 float fold=mix(0.0,37.0,side);
 // The image between the wrists, and the open hands themselves, remains still.
 float person=max(stroke(p,vec2(513.0,50.0),vec2(518.0,493.0),103.0),
                  soft(p,vec2(516.0,187.0),vec2(147.0,115.0)));
 float limb=max(stroke(p,vec2(251.0,274.0),vec2(430.0,180.0),45.0),
                stroke(p,vec2(594.0,174.0),vec2(741.0,310.0),48.0));
 float palms=max(soft(p,vec2(277.0,268.0),vec2(66.0,39.0)),
                 soft(p,vec2(735.0,308.0),vec2(67.0,37.0)));
 float exposed=1.0-max(person,max(limb,palms));
 float front=crest-34.0*peak(y-82.0,114.0)+109.0*smoothstep(112.0,220.0,y);
 float membrane=wing_skirt(local_p,side)*smoothstep((crest-x)*0.30-8.0,(crest-x)*0.30+8.0,y);
 membrane*=1.0-smoothstep(front-8.0,front+8.0,x);
 membrane*=1.0-smoothstep(0.09,0.30,c.r-c.g);
 // Use the measured curved ribs as hinges. A bay yields later than its edges.
 float r1=crest-(321.0-fold)*pow(min(y/116.0,1.0),0.68);
 float r2=crest-(323.0-fold)*pow(min(y/262.0,1.0),0.62);
 float r3=crest-(286.0-fold)*pow(min(y/416.0,1.0),0.42);
 float r4=crest-(120.0-fold)*pow(min(y/443.0,1.0),0.32);
 float r5=crest-37.0*min(y/456.0,1.0)-26.0*peak(y-149.0,225.0);
 float flex=max(max(sail_gap(x,r1,r2),sail_gap(x,r2,r3)),max(sail_gap(x,r3,r4),sail_gap(x,r4,r5)));
 float travel=length(vec2((crest-x)*0.72,y))/483.0;
 float strike=t-(0.34+0.079*side+0.84*travel+0.19*flex);
 float cast_shade=smoothstep(-0.015,0.22,strike);
 float rebound=peak(strike-0.58,0.34)*(0.26+0.74*flex);
 float extinction=smoothstep(0.01,sun_cue.z,t);
 float opening=peak(t-0.57-0.28*side,0.39);
 vec2 sun=sun_cue.xy*dim;
 float fire=edge_of_sun(p,sun,181.0,c,vec2(mix(-0.89,0.85,side),-0.38));
 float ember=soft(p,sun,vec2(252.0,223.0));
 float sky=0.74*extinction+0.19*cast_shade-0.57*opening*ember;
 float sail=0.87*cast_shade+0.16*extinction-0.28*rebound;
 vec3 base=shade_ink(c,exposed*mix(sky,sail,membrane));
 // A last touch of reflected colour follows the original engraved hatching.
 float ink=smoothstep(0.025,0.28,grey(c));
 float glancing=peak(strike+0.01,0.24)*(0.74+0.26*(1.0-flex));
 float edge=exposed*membrane*(ink*0.52+relief*0.48);
 base=wash(base,vec3(0.91,0.32,0.22),edge*glancing*0.86);
 base=wash(base,vec3(0.42,0.41,0.62),edge*rebound*detail*0.56);
 return wash(base,vec3(1.0,0.52,0.21),exposed*fire*opening*detail);
}
""";
}
