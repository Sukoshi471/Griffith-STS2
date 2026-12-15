const fs=require('fs'),vm=require('vm'),assert=require('assert')
const src=fs.readFileSync('战斗动画.html','utf8').split('<script>')[1].split('</script>')[0]
let count=0, voices=0
const g=new Proxy({drawImage(img,a,b,w,h,x,y,d,e){
 assert(x>=0&&x+d<=1260&&y+130>=0&&y+130+e<=624,[a,b,x,y,d,e].join())
 count++
}},{get:(o,k)=>o[k]||(()=>{})})
const elem=()=>({append(){},setAttribute(){},getContext(){return g},value:'1'})
const mock={document:{getElementById:elem,createElement:elem},Image:class{decode(){}},Audio:class{
 constructor(source){assert(source.startsWith('data:audio/wav;base64,UklG'));voices++}
 play(){return Promise.resolve()} pause(){}
},requestAnimationFrame(){},performance:{now:()=>0}}
vm.runInNewContext(src+`
for(let i=25;i<29;i++){
 select(i);for(let ms=0;ms<1350;ms+=5)tick(ms)
}
`,mock)
assert.equal(voices,8);console.log('PASS 1080 preview samples,',count,'draws,',voices,'sound cues')
