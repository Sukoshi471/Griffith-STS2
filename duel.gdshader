shader_type canvas_item;
render_mode unshaded;
uniform float preview_time=-1.0;
// 035-10. The two eyes lie on different planes in this three-quarter view.
float lid(vec2 p,vec2 anchor,vec2 shape,float close_amt){
 vec2 d=p-anchor;
 vec2 v=vec2(.884*d.x+.467*d.y,-.467*d.x+.884*d.y)/shape;
 float mask=(1.-smoothstep(.84,1.,abs(v.x)))*(1.-smoothstep(.68,1.,abs(v.y)));
 float arc=.35-.53*v.x*v.x;
 return mask*close_amt*(1.+(1.-smoothstep(.07,.22,abs(v.y-arc))));
}
void fragment(){
 float t=(preview_time<0.?TIME:preview_time)*TAU/12.;
 vec2 size=vec2(1024.,1536.);
 vec2 p=UV*size;
 float breath=.5-.5*cos(t*3.);
 float twist=sin(t*2.-.71);
 // Stand on the balls of both feet. Weight transfers at the hip.
 vec2 q=p+vec2(3.3*twist,4.8*breath)*(1.-smoothstep(419.,1100.,p.y));
 float tip=smoothstep(708.,1300.,q.y)*(1.-smoothstep(418.,464.,q.x));
 q.x+=tip*(2.5*twist+3.*breath);
 q.y+=tip*(2.7*twist+2.*breath);
 // Fold rotation around the belted waist. Keep the trousers behind the lapels.
 float coat=smoothstep(712.,1120.,q.y)*smoothstep(675.,848.,q.x);
 q.x+=coat*(16.*sin(t*4.-q.y*.009)+5.*cos(t*7.-q.x*.017));
 q.y+=coat*10.*sin(t*4.-q.y*.01-q.x*.002);
 float wind=smoothstep(720.,864.,q.x)*smoothstep(126.,232.,q.y)*(1.-smoothstep(346.,430.,q.y));
 q.y+=wind*(10.*sin(t*5.-.022*q.x+.016*q.y)+3.*cos(t*9.-.04*q.x));
 q.x+=wind*(4.*sin(t*5.-.023*q.x)+2.*cos(t*8.-.024*q.y));
 vec2 uv=q/size;
 vec2 px=.24*fwidth(uv);
 vec4 col=(texture(TEXTURE,uv+px)+texture(TEXTURE,uv-px)+texture(TEXTURE,uv+vec2(-px.x,px.y))+texture(TEXTURE,uv+vec2(px.x,-px.y)))*.25;
 float blink=1.-smoothstep(.011,.053,min(abs(t-1.53),min(abs(t-3.68),abs(t-5.97))));
 float lid_mask=lid(q,vec2(672.,116.),vec2(24.,16.),blink)+lid(q,vec2(713.,145.),vec2(15.,13.),blink);
 col.rgb=mix(col.rgb,vec3(.955,.79,.65),min(1.,lid_mask));
 col.rgb=mix(col.rgb,vec3(.11,.068,.106),max(0.,lid_mask-1.));
 // A cold flash travels down the polished cutting edge.
 float beam=(q.y+.42*q.x-830.-fract(t*2./TAU)*2040.)/58.;
 float steel=(1.-smoothstep(453.,470.,q.x))*smoothstep(734.,785.,q.y)*smoothstep(.56,.95,col.b);
 col.rgb+=vec3(.39,.55,.72)*exp(-beam*beam)*steel;
 COLOR=col;
}
