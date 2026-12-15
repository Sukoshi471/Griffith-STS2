const {chromium}=require('playwright');
(async()=>{let b=await chromium.launch({channel:'msedge',headless:true,args:['--disable-background-networking']});
try{
const p=await b.newPage({viewport:{width:1120,height:880}}),e=[];p.on('pageerror',err=>e.push(err.message));
await p.goto(require('url').pathToFileURL(require('path').resolve('更新预览.html')).href);
await p.locator('#cast').screenshot({path:'店铺.png'});
await p.locator('#stage').screenshot({path:'事件.png'});
await p.click('#end');await p.waitForTimeout(560);
await p.locator('#cast').screenshot({path:'终局.png'});
await p.click('#shop');
console.log(await p.evaluate(async()=>{
 let count=0;for(const opt of $('ratio').options)for(let i=0;i<7;i++){
 $('ratio').value=opt.value;display(i);await $('plate').decode();await new Promise(requestAnimationFrame);
 let pic=$('plate').getBoundingClientRect(),s=$('stage').getBoundingClientRect(),copy=$('copy').getBoundingClientRect();
 if(pic.x<s.x||pic.right>=copy.x||pic.y<s.y+s.height*.17||pic.bottom>s.y+s.height*.81||$('option').getBoundingClientRect().bottom>s.bottom)throw Error('overlap '+opt.value+' '+i);
 count++
 }
 let aud=new OfflineAudioContext(1,32000,32000),seen=0;
 for(const k of Object.keys(data).filter(k=>k.startsWith('Apostle'))){let wave=await aud.decodeAudioData(await (await fetch(data[k])).arrayBuffer());if(wave.getChannelData(0).some(x=>x>.01))seen++}
 return [count,seen]
}));if(e.length)throw Error(e.join(','))
}finally{await b.close()}})()
