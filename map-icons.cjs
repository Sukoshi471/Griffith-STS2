// Run with Node and Playwright. White coverage masks are tinted by the map.
const {chromium}=require('playwright'),fs=require('fs');
const reflect=s=>s+'<g transform="translate(352 0) scale(-1 1)">'+s+'</g>';
const shape=d=>'<path d="'+d+'"/>';
const cut=d=>'<path fill="black" d="'+d+'"/>';
const zodd=reflect(shape("M129 90 Q35 110 82 16 Q-41 102 74 149 L105 141 Z M90 121 L52 155 L87 152 L47 207 L88 190 L67 244 L122 217 L146 147Z"))
+shape("M176 37 L190 58 L223 38 L218 70 L252 60 L240 116 Q263 130 240 171 L212 198 L205 246 L176 284 L147 246 L140 198 L112 171 Q89 130 112 116 L100 60 L134 70 L129 38 L162 58Z")
+reflect(cut("M103 106 L167 126 L161 151 L141 142 L143 134 L119 128 Z M118 154 L144 176 L135 190 Z M145 186 Q149 168 171 184 L171 197 Z M143 208 L172 213 L172 241 L162 230 L157 243 Z M55 65 Q29 122 101 120 Q49 112 55 65"))
+shape("M141 202 L148 252 L155 206 M211 202 L204 252 L197 206");
const knight=reflect(shape("M175 238 Q93 247 26 154 L58 212 L17 205 Q57 240 92 247 L62 260 L136 260 L176 287 Z M160 71 Q108 60 71 18 L81 54 L44 42 L88 91 L49 79 L84 121 L140 140 Z"))
+shape("M176 14 Q264 23 255 126 L239 164 L246 186 L208 203 L206 237 L176 255 L146 237 L144 203 L106 186 L113 164 L97 126 Q88 23 176 14Z")
+reflect(cut("M105 113 L170 142 Q159 176 127 160 Z M124 177 L150 179 L148 190Z M149 202 L157 203 L159 230 L151 225Z M162 208 L170 209 L170 240 L164 239Z M95 62 L74 52 L93 77 L111 87Z"))
+cut("M176 156 L191 190 L176 184 L161 190 Z M176 38 C194 24 208 43 199 54 C221 69 202 88 189 80 Q176 108 162 80 C145 88 132 69 153 54 C144 43 158 24 176 38Z")
+shape("M164 57 Q176 43 190 56 Q199 69 178 77 L185 63 Q171 78 164 57Z");
const hand=shape("M84 202 L28 157 Q10 141 26 126 Q39 113 59 126 L100 154 L75 68 Q68 46 88 40 Q107 36 115 56 L145 129 L139 35 Q138 12 159 12 Q178 11 180 34 L190 124 L207 42 Q212 21 231 26 Q250 29 246 52 L231 143 L272 79 Q286 61 302 73 Q317 84 306 105 L262 197 Q251 239 219 255 L218 282 L132 282 L129 255 Q105 237 84 202Z")
+cut("M176 122 A66 66 0 1 0 176.01 122Z")+shape("M176 134 A54 54 0 1 0 176.01 134Z")
+cut("M130 188 Q176 133 222 188 Q176 242 130 188Z")+shape("M176 165 Q149 188 176 211 Q203 188 176 165Z");
function svg(body,outline){return `<svg xmlns="http://www.w3.org/2000/svg" width="350" height="298" viewBox="1 0 350 298"><defs><mask id="m"><g fill="white">${body}</g></mask><filter id="edge" x="-20%" width="140%" y="-20%" height="140%"><feMorphology operator="dilate" radius="5"/></filter></defs><g ${outline?'filter="url(#edge)"':''}><rect width="352" height="298" mask="url(#m)" fill="white"/></g></svg>`}
(async()=>{const b=await chromium.launch({executablePath:'C:/Program Files/Google/Chrome/Application/chrome.exe',headless:true});try{
const p=await b.newPage({viewport:{width:350,height:298}});fs.mkdirSync('art/map',{recursive:true});
for(const [i,body] of [zodd,knight,hand].entries())for(const outline of [false,true]){
 await p.setContent('<style>body{margin:0}</style>'+svg(body,outline));await p.screenshot({omitBackground:true,path:'art/map/boss'+(i+3)+(outline?'_outline':'')+'.png'})
}
}finally{await b.close()}})()
