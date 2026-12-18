shader_type canvas_item;
render_mode unshaded;
uniform vec4 tint:source_color=vec4(.87,.725,.46,1.);
uniform float phase=0.;
uniform float illuminated=0.;
void fragment(){
 vec2 point=UV*2.-1.;
 float r=length(point);
 float edge=max(.005,fwidth(r));
 float sweep=atan(point.y,point.x)+phase;
 float glint=pow(abs(cos(sweep)),8.);
 float grooves=.038*cos(r*144.+sin(sweep*2.));
 vec3 wax=vec3(.045,.059,.094)+vec3(.27,.28,.33)*(glint+grooves);
 wax+=tint.rgb*(.065+.07*illuminated+.16*pow(abs(sin(sweep)),14.));
 float ring=1.-smoothstep(.01,.01+edge,abs(r-.925));
 ring+=1.-smoothstep(.009,.009+edge,abs(r-.52));
 vec2 at=vec2(.51,.392)+point*vec2(.70,.4667);
 vec2 width=fwidth(at);
 vec3 art=vec3(0.);
 if(r<.57){
  for(int i=0;i<4;i++){
   for(int j=0;j<4;j++){
    art+=texture(TEXTURE,at+width*((vec2(float(i),float(j))+.5)*.25-.5)).rgb*.0625;
   }
  }
 }
 vec3 pigment=mix(wax,art,1.-smoothstep(.50,.50+edge,r));
 pigment=mix(pigment,tint.rgb,clamp(ring,0.,1.));
 COLOR=vec4(pigment,1.-smoothstep(.97-edge,.97,r));
}
