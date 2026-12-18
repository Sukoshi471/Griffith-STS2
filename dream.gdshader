shader_type canvas_item;
render_mode unshaded;
uniform sampler2D city : source_color, filter_linear, repeat_disable;
uniform sampler2D crowd_contour : filter_nearest, repeat_disable;
uniform sampler2D rider : source_color, filter_linear, repeat_disable;
uniform sampler2D helm : source_color, filter_linear, repeat_disable;
uniform float preview_time=-1.0;
uniform float preview_zoom=1.;

float hash(vec2 p){
 vec3 v=fract(p.xyx*vec3(.1031,.1030,.0973));
 v+=dot(v,v.yzx+33.33);
 return fract((v.x+v.y)*v.z);
}
// Two depths of wind-borne petals. Repeat cell IDs only at the loop boundary.
float petals(vec2 p,float c,float depth){
 vec2 g=p*vec2(6.,4.)*depth+vec2(-2.,-5.)*c;
 vec2 cell=floor(g);
 float n=hash(vec2(dot(cell,vec2(5.,-2.)),depth));
 vec2 v=fract(g)-.5;
 v+=.26*vec2(sin(n*57.+c*12.56637),cos(n*35.+c*6.283185));
 float a=c*18.84956+n*71.+.64*sin(c*12.56637+n*15.);
 v=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*v;
 v.y+=.2*abs(v.x);
 v.y*=1.45/(.23+.77*abs(sin(2.*a)));
 float r=length(v);
 return smoothstep(.28,.6,n)*(1.-smoothstep(.012,.027,r))*(.56+.44*sin(a)*sin(a));
}

// Cinematic profile, 1254 art units square. Plate 580 moves left. The near and
// far versions of each limb use the same drawing, reconstructed at different
// joint angles. Feet are in road coordinates, not in the moving saddle frame.

// A loose walk through the gates. Shorten the stride slightly as stance
// lengthens so the planted leg does not stretch behind the shoulder.
const float STRIDE_SECONDS = 1.5;
const float STRIDES_PER_STREET = 10.;
const float LENGTH = 532.;
const float FLOOR_Y = 1204.0;
const float STANCE = .66;
const float SWING = 1.-STANCE;
const float CURB = FLOOR_Y-202.;
const float AXIS = 625.;
const float RUN = LENGTH*STRIDES_PER_STREET;
// Street coordinates, measured in art units at the near hoof. At the curb
// the entire crowd passes once per ten strides. Project within that plane.
const float WALK_SCALE = 1.97;
const float WALK_WIDTH = 1737.*WALK_SCALE;
const float SLOPE = (1.-WALK_WIDTH/RUN)/(FLOOR_Y-CURB);
float lane(float y){return 1.+(y-FLOOR_Y)*SLOPE;}

vec2 turn(vec2 v, float a) {
 float s=sin(a), c=cos(a);
 return vec2(c*v.x-s*v.y,s*v.x+c*v.y);
}
float bell(vec2 v) {return exp(-dot(v,v));}
float box(vec2 p,vec2 lo,vec2 hi) {
 return step(lo.x,p.x)*step(lo.y,p.y)*step(p.x,hi.x)*step(p.y,hi.y);
}

// The hoof stays flat through loading. Roll over the toe before lift-off.
// At both ends of the swing its horizontal velocity matches the paving stones.
vec3 foot(float phase,float pivot,float near_z,float fore) {
 float f=fract(phase);
 float recovery=(f-STANCE)/SWING;
 float u=clamp(recovery,0.,1.);
 float x=pivot+LENGTH*(f-.5*STANCE-u*u*(3.-2.*u));
 float lift=sin(3.14159265*u);
 float rail=FLOOR_Y-(1.-near_z)*9.;
 x=AXIS+(x-AXIS)*lane(rail);
 float y=rail-lift*lift*(34.+fore*7.+10.*cos(3.14159265*u));
 // Ease off the heel before toe-off, then level the shoe for contact.
 float roll=smoothstep(-.19,.14,recovery)*(1.-smoothstep(.16,.74,recovery));
 float pitch=-roll*(.60+.25*fore)+.06*smoothstep(.52,.77,u)*(1.-smoothstep(.77,1.,u));
 return vec3(x,y,pitch);
}
float contact(vec2 p,vec3 toe,float rail) {
 float press=exp(-.052*(rail-toe.y));
 vec2 d=p-vec2(toe.x+31.*cos(toe.z),rail+2.);
 return press*(.62*bell(d/vec2(42.,7.))+.32*bell(d/vec2(75.,14.)));
}
vec4 silk(vec2 uv,float px) {
 vec2 v=vec2(.31,.13)*px;
 vec2 w=vec2(-v.y,v.x);
 return .25*(texture(rider,(uv+v)/1254.)+texture(rider,(uv-v)/1254.)+
    texture(rider,(uv+w)/1254.)+texture(rider,(uv-w)/1254.));
}
vec3 limb(vec3 under,vec2 p,vec3 toe,float phase,float pivot,float fore,float light,float sun,float px) {
 if(abs(p.x-pivot)>372.)return under;
 float f=fract(phase);
 float support=f/STANCE;
 float load=smoothstep(0.,.17,support)*(1.-smoothstep(.77,.935,support));
 vec2 ankle=toe.xy+turn(vec2(56.,-82.+load*7.),toe.z);
 float recovery=(f-STANCE)/SWING;
 float fold=smoothstep(-.145,.31,recovery)*(1.-smoothstep(.31,.84,recovery));
 // The fore carpus leads the hoof in recovery, the hock points backwards.
 float lean=(ankle.x-pivot-mix(91.,52.,fore))/507.+mix(-.29,.55,fore)*fold;
 vec2 d=p-ankle;
 float top=lean-.163;
 // Articulate above the cannon. Its tangent cannot be extended through
 // the shoulder when the carpus is bent and the hoof is tucked under.
 vec2 joint=ankle+turn(vec2(-21.,-132.),-top);
 float below=p.y-joint.y;
 float shoulder=pivot+mix(72.,38.,fore);
 // Fit a short cannon to the knee, then draw the upper limb back under
 // its own panel. Separate source strips keep the hock and carpus distinct.
 float high=clamp((joint.y-p.y)/max(joint.y-838.,42.),0.,1.);
 float cx=mix(joint.x,shoulder,high);
 float near_joint=smoothstep(-18.,18.,below);
 vec2 local=turn(d,mix(-toe.z,top,smoothstep(-15.,18.,-d.y)));
 local.y*=1.+.10*load*smoothstep(0.,60.,local.y);
 vec2 uv=vec2(394.,1134.)+local;
 float breadth=mix(1.,1.65,high);
 float fit=369.+(p.x-cx)/breadth;
 if(uv.y<1014.) {
  uv.x+=(1014.-uv.y)*.20;
  uv.y=1014.;
 }
 uv.x=mix(fit,uv.x,near_joint);
 if(uv.x<316.||uv.x>440.||uv.y>1220.)return under;
 vec4 leg=silk(uv,px);
 float shade=.69+.31*smoothstep(976.,1116.,p.y);
 leg.rgb*=mix(vec3(.61,.58,.67),vec3(.99,.97,1.),light)*shade*(.9+.10*sun);
 return mix(under,leg.rgb,leg.a);
}

// Use folds from the same piece of fabric to finish the two separate hems.
// Preserve the transparent gap and the saddle girth in the new master.
vec4 tunic(vec2 v,float px) {
 if(v.y>1006. && v.x<1120.)return vec4(0.);
 if(v.y<925. || v.x>1100.)return silk(v,px);
 float x=v.x;
 float f=smoothstep(926.,951.,v.y);
 if(x<247.) {
  if(x<172.+.37*abs(v.y-959.))return vec4(0.);
  return mix(silk(v,px),silk(v+vec2(88.,0.),px),f*(1.-smoothstep(235.,247.,x)));
 }
 float knee=smoothstep(312.,322.,x)*(1.-smoothstep(388.,398.,x));
 float left=smoothstep(751.,763.,x)*(1.-smoothstep(828.,843.,x));
 float right=smoothstep(975.,990.,x)*(1.-smoothstep(1059.,1070.,x));
 float offset=knee>0.?-87.:(left>0.?117.:-116.);
 return mix(silk(v,px),silk(v+vec2(offset,0.),px),f*(knee+left+right));
}

// Atlas anchors. The withers are carried by the trunk, then two neck
// segments turn in sequence. The skull, cheekpiece and bit form one link.
const vec2 WITHERS=vec2(372.,550.);
const vec2 CREST=vec2(305.,351.);
const vec2 POLL=vec2(222.,226.);
const vec2 BIT=vec2(155.,384.);
const vec2 GRIP=vec2(470.,419.);

vec2 weight(vec2 p,float a,float t,vec2 fronts) {
 float b=2.*a;
 float thorax=cos(b-.78);
 float fore=1.-smoothstep(340.,910.,p.x);
 float shift=3.8*sin(a-.29);
 vec2 q=p+vec2(shift,6.7*thorax*(2.*fore-1.));
 vec2 seat=vec2(5.*sin(b-.64)+shift*.4,4.*sin(b-.37)+2.6*cos(a));
 vec2 torso=vec2(1.8*sin(b-.8)+1.9*sin(a),2.4*sin(b-.47)+1.9*cos(a));
 float knight=smoothstep(389.,527.,p.x)*(1.-smoothstep(675.,841.,p.x))*(1.-smoothstep(773.,891.,p.y));
 vec2 body=mix(torso,seat,smoothstep(170.,464.,p.y));
 body.x+=smoothstep(572.,836.,p.y)*6.*sin(a-.86);
 q=mix(q,p+body,knight);

 if(p.x<659. && p.y<566.) {
  // Use the exact same two phases as foot(). The foreleg in swing
  // has the larger phase, changing sides the instant it plants.
  float beat=max(fronts.x,fronts.y)-STANCE;
  // The toe reaches its forward limit just before contact. Continue
  // through the transfer of weight with a full half-wave for recovery.
  float phase=2.*TAU*(beat-.93*SWING);
  // A longer change of carriage spans several footfalls. At a higher
  // carriage the rein is steadier and the skull rotates less.
  float attention=.5+.5*cos(3.*t+.51*sin(t+.27)-2.8);
  float carriage=attention*attention-.375;
  float amplitude=.92-.14*carriage+.045*cos(2.*t-.1);
  float base_arc=.014*carriage-.031*amplitude*cos(phase+.16);
  float crest_arc=.021*carriage-.055*amplitude*cos(phase-.09);
  float pitch=.017*carriage+.008*amplitude*cos(phase-.28);
  vec2 base=WITHERS-vec2(shift,6.7*thorax);
  vec2 bend=base+turn(CREST-WITHERS,base_arc);
  vec2 poll=bend+turn(POLL-CREST,crest_arc);
  // Absorb most of the vertical motion of the withers in the neck.
  // Forward reach and the small nod now come from the same rotation.
  poll.y+=.88*6.7*thorax;
  vec2 skull=POLL+turn(p-poll,-pitch);
  vec2 lower=WITHERS+turn(p-base,-base_arc);
  vec2 upper=POLL+turn(p-poll,-crest_arc);
  vec2 neck=mix(upper,lower,smoothstep(292.,436.,p.y));
  float cheek=1.-smoothstep(241.,301.,skull.x+.18*(skull.y-264.));
  float bridle=(1.-smoothstep(406.,464.,p.x))*(1.-smoothstep(433.,564.,p.y));
  q=mix(q,mix(neck,skull,cheek),bridle);

  // Solve the rein between the moving bit and yielding glove. The
  // leather takes up slack during reach and hangs deeper on recovery.
  vec2 bit=poll+turn(BIT-POLL,pitch);
  vec2 hand=.39*(bit-BIT)-.48*torso;
  vec2 grip=GRIP+hand;
  float arm=1.-smoothstep(26.,65.,abs(p.y-(grip.y-.307*(p.x-grip.x))));
  arm*=smoothstep(422.,455.,p.x)*(1.-smoothstep(537.,650.,p.x));
  q=mix(q,p-hand,arm);
  float u=clamp((p.x-bit.x)/(grip.x-bit.x),0.,1.);
  float bow=40.-.59*(length(grip-bit)-length(GRIP-BIT));
  float line=mix(bit.y,grip.y,u)+4.*bow*u*(1.-u);
  float rein=(1.-smoothstep(11.,40.,abs(p.y-line)))*smoothstep(.015,.15,u)*(1.-smoothstep(.88,.99,u));
  float v=clamp((q.x-BIT.x)/(GRIP.x-BIT.x),0.,1.);
  float rest=mix(BIT.y,GRIP.y,v)+160.*v*(1.-v);
  q.y=mix(q.y,rest+(p.y-line),rein);
 }
 // Crest of a gust reaches the hair first, then the cape, then the tail.
 float wind=.7+.28*sin(2.*t+.8);
 float hair=smoothstep(629.,849.,p.x)*(1.-smoothstep(246.,335.,p.y));
 float mantle=smoothstep(681.,1017.,p.x)*smoothstep(265.,477.,p.y)*(1.-smoothstep(780.,944.,p.y));
 q+=hair*wind*vec2(5.*cos(4.*t-.014*p.x),16.*sin(5.*t-.016*p.x)+3.*sin(a));
 q.y+=mantle*(wind*16.*sin(4.*t-.012*p.x-.005*p.y)+3.*sin(b-.013*p.x));
 float tail=smoothstep(1040.,1146.,p.x)*smoothstep(541.,1070.,p.y);
 q.x+=tail*(19.*sin(3.*t-.008*p.y)+12.*cos(a-.009*p.y));
 q.y+=tail*9.*sin(3.*t-.008*p.y-1.1);
 return q;
}

// Caparison, in saddle space. The near foreleg catches the fabric during
// recovery. The returning leg releases it, leaving a short, damped swing.
// Travel down a fold takes time. The stirrup belongs to the rider and is rigid.
vec4 drape(vec2 q, float a,float t,float px) {
 if(q.y<665.||q.x>1120.)return tunic(q,px);
 float front=1.-smoothstep(606.,678.,q.x);
 float rear=smoothstep(690.,730.,q.x)*(1.-smoothstep(1080.,1120.,q.x));
 float side=front+rear;
 float x=mix(q.x-900.,q.x-320.,front);
 float fall=clamp((q.y-689.)/mix(310.,351.,front),0.,1.);
 float boot=smoothstep(315.,383.,q.x)*(1.-smoothstep(515.,550.,q.x))*(1.-smoothstep(849.,897.,q.y));
 float swing=side*fall*fall*(1.-boot);
 float phase=a-1.5707963*front;
 float wave=phase-1.18*fall-.0032*x;
 float air=4.*t-.012*q.x-.008*q.y;
 float ripple=sin(2.*wave-.011*x)+.48*sin(air+wave);
 float knee=pow(max(0.,cos(phase+TAU*.405*SWING-.44*fall)),4.)*exp(-.000052*(x+46.)*(x+46.));
 float sweep=sin(wave-1.8)+.26*sin(2.*wave-.57);
 vec2 v=q;
 v.x+=swing*(mix(16.,23.,front)*sweep+12.*knee+4.*ripple+6.*sin(air));
 v.y+=swing*(4.7*cos(wave-.85)+3.2*ripple+14.*knee+2.7*sin(air-.9));
 // Extra length belongs in the flat folds above the scalloped border.
 v.y-=front*46.*smoothstep(846.,995.,v.y);
 v.x+=front*11.*smoothstep(790.,962.,v.y)*(1.-smoothstep(229.,349.,v.x));
 vec4 cloth=tunic(v,px);
 // The sewn return under the boot falls diagonally back from the girth.
 // Re-use the hem at its actual pitch and keep the belly and blade exposed.
 if(v.x>407. && v.x<633. && v.y>699. && v.y<1010.) {
  float panel=clamp((v.y-717.)/269.,0.,1.);
  float edge=517.+81.*panel;
  vec2 uv=vec2(481.+v.x-edge, 848.+(v.y-717.)*.422);
  uv.y=mix(uv.y,v.y,smoothstep(899.,953.,v.y));
  vec4 lining=tunic(uv,px);
  float seam=1.-smoothstep(0.,2.,v.x-edge+max(0.,950.-v.y)*.057);
  // Do not double the cutwork of the top layer where the hems overlap.
  lining.a*=seam*smoothstep(706.,729.,v.y)*mix(1.,smoothstep(467.,479.,v.x),smoothstep(932.,956.,v.y));
  lining.rgb*=vec3(.84,.825,.90)+.118*smoothstep(792.,952.,v.y);
  float cover=lining.a*(1.-cloth.a);
  cloth.rgb=(cloth.rgb*cloth.a+lining.rgb*cover)/max(.001,cloth.a+cover);
  cloth.a+=cover;
 }
 // Grazing light shifts between pleats, with no change on armour or tack.
 cloth.rgb*=1.+swing*(.040*sin(2.*wave-.039*x)+.029*cos(.062*x+.8*ripple));
 return cloth;
}

// Golden Age, manga 029/10: a single visible eye port above the open
// mouth. The scabbard passes in front of the hanging helmet.
vec3 casque(vec3 base,vec2 q,float a,float scale_px) {
 if(box(q,vec2(588.,441.),vec2(784.,644.))<.5)return base;
 float swing=.039*sin(a-.92)+.015*sin(2.*a-1.);
 vec2 r=turn(q-vec2(678.,466.),-swing)-vec2(0.,72.);
 // Tilt the mask toward the crowd and expose the rim between eye and mouth.
 vec2 mask=r;
 float cheek=1.-smoothstep(23.,53.,abs(r.x+6.));
 mask.y+=cheek*(2.4+9.8*smoothstep(0.,49.,r.y))*
  (1.-smoothstep(41.,75.,r.y))*smoothstep(-45.,-7.,r.y);
 // The mouth runs back under the cheek guard, past the scabbard.
 // Broaden its rear edge so it cannot read as a second pointed eye.
 float jaw=smoothstep(31.,47.,r.y)*(1.-smoothstep(-24.,17.,r.x));
 float lip=jaw*(1.-smoothstep(64.,73.,length(r)));
 mask.x+=lip*clamp((7.-r.x)*.53,0.,22.);
 mask.y+=lip*(54.-r.y)*.15;
 vec2 uv=turn(mask,-.68)*vec2(-1.,1.)/196.+vec2(.487,.483);
 float sword=1.-smoothstep(-1.5,1.5,q.x-(633.+.158*(q.y-475.)));
 // Cloth backing behind the movable shell covers the old pendant.
 float old=smoothstep(471.,489.,q.y)*(1.-smoothstep(603.,616.,q.y))*(1.-smoothstep(5.,12.,abs(q.x-699.)));
 base=mix(base,texture(rider,(q+vec2(20.,0.))/1254.).rgb,old);
 vec2 v=vec2(.31,.13)*scale_px/196.;
 vec2 w=vec2(-v.y,v.x);
 vec4 steel=.25*(texture(helm,uv+v)+texture(helm,uv-v)+texture(helm,uv+w)+texture(helm,uv-w));
 float shadow=1.-smoothstep(63.,85.,length((r-vec2(2.,6.))*vec2(1.02,1.)));
 base*=1.-.48*shadow*(1.-sword);
 steel.rgb*=.63+.37*smoothstep(0.,12.,q.x-(633.+.158*(q.y-475.)));
 steel.rgb*=mix(vec3(1.,.98,.99),vec3(.62,.615,.73),smoothstep(-47.,62.,r.y+.28*r.x));
 return mix(base,steel.rgb,steel.a*(1.-sword));
}
vec3 arcade(vec2 b) {
 vec2 dx=vec2(.00112,0.);
 vec3 wall=texture(city,b).rgb*.34;
 wall+=.235*(texture(city,b-dx).rgb+texture(city,b+dx).rgb);
 wall+=.095*(texture(city,b-2.*dx).rgb+texture(city,b+2.*dx).rgb);
 return wall;
}
// All street distances are expressed relative to the tracking camera.
// The two-storey facade is behind the waving crowd. Its period is twice
// as long, so arms and hats can cross pillars without bending the masonry.
vec3 palace(vec2 p,float circuit,float t,float framing) {
 float pitch=max(2.39,(.827*1254./framing-565.)/475.);
 float span=1725.*pitch;
 float x=fract(.304+(p.x-AXIS)/span-circuit)*1725.;
 float y=476.+(p.y-639.)/pitch;
 // Only the loggia is needed behind the silhouettes. Hide the painted
 // street audience below the lintels, even in the gaps between hats.
 y=clamp(y,1.,490.);
 vec2 atlas=vec2(1774.,887.);
 vec2 v=vec2(x,y);
 // Banners hang from fixed crossbars, loose ends carry the common breeze.
 float flag=min(min(abs(x-432.),abs(x-704.)),min(abs(x-962.),abs(x-1416.)));
 float loose=(1.-smoothstep(16.,33.,flag))*smoothstep(x>1350.?314.:419.,x>1350.?477.:555.,y);
 v.x+=loose*3.4*sin(t*4.-y*.040-x*.012);
 v.y+=loose*1.5*cos(t*4.-y*.045);
 vec3 wall=arcade(v/atlas);
 if(x<49.)wall=mix(arcade((v+vec2(1725.,0.))/atlas),wall,smoothstep(0.,49.,x));
 float lantern=bell((v-vec2(657.,493.))/vec2(25.,38.))+bell((v-vec2(1004.,489.))/vec2(25.,38.));
 wall+=vec3(.19,.115,.033)*lantern*(.68+.32*sin(15.*t+.3*x));
 return wall*mix(1.,.72,smoothstep(520.,690.,p.y));
}
float outline(vec2 v){
 vec3 rim=480.+160.*texture(crowd_contour,vec2((2.*v.x+.5)/3549.,.5)).rgb;
 vec3 coverage=smoothstep(rim-vec3(1.5),rim+vec3(1.5),vec3(v.y));
 return coverage.r-coverage.g+coverage.b;
}
// Move raised arms around the shoulder. The pavement, boots and hems stay still.
vec4 spectators(vec2 v,float t){
 float x=v.x;
 float lift=1.-smoothstep(563.,631.,v.y);
 if(lift>0.){
  float wave=sin(5.*t+.036*x)+.49*sin(9.*t-.05*x);
  v.x+=lift*(3.7*wave+1.6*sin(3.*t+.076*x));
  v.y+=lift*(2.9*cos(6.*t+.067*x)+1.6*sin(4.*t+.03*x));
 }
 v.x=clamp(v.x,.5,1773.5);
 float alpha=1.;
 if(v.y<638.)alpha=.50*outline(v)+.25*(outline(v+vec2(.62,0.))+outline(v-vec2(.62,0.)));
 vec2 uv=v/vec2(1774.,887.);
 vec2 dx=vec2(.00055,0.);
 vec3 tint=texture(city,uv).rgb*.58+.21*(texture(city,uv+dx).rgb+texture(city,uv-dx).rgb);
 return vec4(tint,alpha);
}
vec3 crowd(vec3 behind,vec2 p,float path,float t){
 float x=fract(.433+(p.x-AXIS)/WALK_WIDTH-path)*1737.;
 float y=809.+(p.y-CURB)/WALK_SCALE;
 vec4 row=spectators(vec2(x,y),t);
 vec3 result=mix(behind,row.rgb,row.a);
 if(x<37.){
  vec4 join=spectators(vec2(x+1737.,y),t);
  result=mix(mix(behind,join.rgb,join.a),result,smoothstep(4.,32.,x));
 }
 return result;
}
// Project the paving onto the horizontal road. Each course has the same
// world speed. More distant stones recede and the foreground fans out.
vec3 paving_course(float u,float row,float dz){
 float x=fract(u+.369*row+.061*sin(11.*row))*1698.;
 vec2 sample_pos=vec2(x,810.5+dz*68.);
 vec2 atlas=vec2(1774.,887.);
 vec3 stone=texture(city,sample_pos/atlas).rgb;
 if(x<76.)stone=mix(texture(city,(sample_pos+vec2(1698.,0.))/atlas).rgb,stone,smoothstep(.5,75.,x));
 return stone;
}
vec3 street(vec2 p,float path) {
 float ratio=lane(p.y);
 vec2 world=(p-vec2(AXIS,FLOOR_Y))/ratio;
 float z=(world.y+(FLOOR_Y-CURB)/lane(CURB))/144.;
 float u=.293+world.x*2./RUN-2.*path;
 float row=floor(z), dz=fract(z);
 vec3 stone=paving_course(u,row,dz);
 if(dz<.095)stone=mix(paving_course(u,row-1.,dz+1.),stone,smoothstep(0.,.095,dz));
 // Long patches of light across the road, fixed to the stones.
 float along=TAU*(u-.00047*world.y);
 float pool=smoothstep(-.46,.87,sin(along*3.)+.45*cos(along*5.+.013*world.y));
 vec3 light=mix(vec3(.72,.76,.87),vec3(1.08,1.02,.96),pool);
 float falloff=1.-.37*smoothstep(63.,380.,p.y-FLOOR_Y);
 return stone*light*falloff*(.76+.24*smoothstep(0.,26.,p.y-CURB));
}
void fragment(){
 // Wind, petals, light and the crowd's gestures keep their 12 s cycle.
 // One 30 s pass of the buildings contains two streets of ten strides.
 float seconds=preview_time<0.?TIME:preview_time;
 float c=fract(seconds/12.);
 float t=c*TAU;
 float circuit=fract(seconds/(2.*STRIDES_PER_STREET*STRIDE_SECONDS));
 // A small easing of pace carries the whole street and every contact.
 circuit+=.0017*sin(4.*TAU*circuit)+.0007*sin(3.*TAU*circuit);
 float path=fract(2.*circuit);
 float steps=STRIDES_PER_STREET*path;
 float a=TAU*steps;
 // Character select overscans its art node non-uniformly. Frame the actual viewport.
 vec2 p=SCREEN_UV;
 float aspect=SCREEN_PIXEL_SIZE.y/SCREEN_PIXEL_SIZE.x;
 float lens=.5-.5*cos(t);
 float framing=min(.747,aspect*.345);
 float h=framing*(1.+.032*lens);
 float w=h/aspect;
 float left=.642-.011*sin(t)-.002*sin(2.*t-.3);
 float ground=.817+.003*cos(t);
 vec2 xy=vec2((p.x-left)/w,(p.y-ground)/h)*1254.+vec2(0.,FLOOR_Y);
 if(preview_zoom>1. && preview_zoom<2.) xy=(p-.5)*vec2(aspect,1.)*1340.+vec2(604.,628.);
 if(preview_zoom>=2. && preview_zoom<4.) xy=(p-.5)*vec2(aspect,1.)*1254./h/preview_zoom+vec2(604.,882.);
 if(preview_zoom>4.) xy=(p-.5)*vec2(aspect,1.)*1254./h/preview_zoom+vec2(673.,533.);
 float px=1254.*SCREEN_PIXEL_SIZE.y/h/preview_zoom;
 if(preview_zoom>1. && preview_zoom<2.) px=1340.*SCREEN_PIXEL_SIZE.y;
 vec3 bg=vec3(0.);
 if(xy.y<CURB+3.){
  if(xy.y<656.)bg=palace(xy,circuit,t,framing);
  if(xy.y>360.)bg=crowd(bg,xy,path,t);
 }
 if(xy.y>CURB-2.)bg=mix(bg,street(xy,path),smoothstep(CURB-2.,CURB+2.,xy.y));
 float sun=smoothstep(-.7,.73,sin(2.*t+.38)+.3*sin(5.*t));
 vec3 gold=vec3(1.,.82,.53);
 bg*=vec3(.795,.826,.887)+.078*sun;
 float menu=(1.-smoothstep(.426,.66,p.x))*smoothstep(.076,.335,p.y)*(1.-smoothstep(.58,.78,p.y));
 bg*=1.-.16*menu;
 bg=mix(bg,gold,petals(p,c,1.82)*.44*(1.-menu));
 if(xy.x>-100.&&xy.x<1350.&&xy.y>0.&&xy.y<1300.) {
  vec2 fronts=fract(vec2(steps-.25,steps-.75));
  if(xy.y>844.) {
   vec3 lf=foot(fronts.x,265.,1.,1.);
   vec3 rf=foot(fronts.y,265.,0.,1.);
   vec3 lh=foot(steps,857.,1.,0.);
   vec3 rh=foot(steps-.5,857.,0.,0.);
   float under=bell((xy-vec2(645.,1195.))/vec2(529.,51.));
   float shade=contact(xy,lf,FLOOR_Y)+contact(xy,rf,FLOOR_Y-9.)+contact(xy,lh,FLOOR_Y)+contact(xy,rh,FLOOR_Y-9.);
   bg*=1.-min(.85,shade+.43*under);
   bg=limb(bg,xy,rf,fronts.y,265.,1.,0.,sun,px);
   bg=limb(bg,xy,rh,steps-.5,857.,0.,0.,sun,px);
   bg=limb(bg,xy,lf,fronts.x,265.,1.,1.,sun,px);
   bg=limb(bg,xy,lh,steps,857.,0.,1.,sun,px);
  }
  if(xy.y<1150.) {
   vec2 q=weight(xy,a,t,fronts);
   if(box(q,vec2(0.),vec2(1253.))>.5) {
    vec4 hero=drape(q,a,t,px);
    hero.rgb=casque(hero.rgb,q,a,px);
    float band=q.x+.43*q.y-543.-332.*sin(2.*t-.3);
    float glint=exp(-band*band*.00024);
    hero.rgb*=vec3(.864,.875,.93)+vec3(.162,.123,.078)*sun;
    hero.rgb+=gold*.126*glint*smoothstep(.53,.94,hero.r);
    bg=mix(bg,hero.rgb,hero.a);
   }
  }
 }
 float petal=petals(p,c,1.)*(1.-menu)*(1.-smoothstep(.71,.97,p.y));
 bg=mix(bg,vec3(1.,.83,.60),.86*petal);
 COLOR=vec4(bg,1.);
}
