shader_type canvas_item;
render_mode unshaded;
uniform vec4 tint:source_color=vec4(.87,.725,.46,1.);
void fragment(){
 vec2 p=UV;
 vec2 radial=(p-vec2(.159,.284))*vec2(1.,.966);
 float d=length(radial);
 float rings=.5+.5*cos(420.*d);
 float a=1.-smoothstep(.0,.64,d);
 vec3 ink=mix(vec3(.061,.073,.112),vec3(.033,.047,.079),p.y);
 ink+=tint.rgb*(.17+.06*rings)*a*a;
 ink+=tint.rgb*.032*(.5+.5*cos(61.*p.x+53.*p.y))*smoothstep(.64,1.,p.x)*(1.-p.y);
 float line=1.-smoothstep(.0006,.0021,min(abs(p.y-.121),abs(p.y-.848)));
 ink+=tint.rgb*.42*line;
 ink=mix(ink,tint.rgb,.78*(1.-smoothstep(.004,.006,p.y)));
 COLOR=vec4(ink,.994);
}
