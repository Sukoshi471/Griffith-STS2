const fs=require('fs'),vm=require('vm'),assert=require('assert');
const source=fs.readFileSync('../狮子斩回放.html','utf8').split('<script>')[1].split('</script>')[0];
vm.runInNewContext(source+`
assert.equal(data.scenes.length,36);
assert.equal(Object.keys(data.waves).length,6);
for(const sound of Object.values(data.waves))assert.equal(sound.slice(0,4),'UklG');
let samples=0;
for(scene of data.scenes){
 assert.equal(scene.track.length,scene.duration/5+1);
 for(const t of scene.hits)assert.equal(scene.track[t/5][0],112);
 for(time=0;time<=scene.duration;time+=5){
 paint();samples++;const [f,x,y]=scene.track[time/5],s=scene,k=zoom(s);
 if(f<0)for(const [ink,...points] of data.keys[-1-f].panels)for(let i=0;i<points.length;i+=2){
 const px=750+(x+points[i]-s.x/2)*k,py=610+(y+points[i+1])*k;
 if(px<0||px>1500||py>710||py<0)throw Error([s.x,s.y,time,px,py].join(' '));
 }
 }
}
console.log('PASS',samples,'samples in 36 timelines, airborne bounds, 6 audio headers')
`,{assert,console,Image:class{},document:{querySelectorAll:()=>[],getElementById:()=>({value:'',getContext:()=>new Proxy({},{get:()=>()=>{}})})}});
