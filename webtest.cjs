const {chromium}=require('playwright');
(async()=>{const browser=await chromium.launch({channel:'msedge',headless:true,args:['--disable-background-networking']});
try{
 const p=await browser.newPage();let errors=[];p.on('pageerror',e=>errors.push(e.message));
 for(const page of ['战斗动画','蚀与篝火','全卡表','插画图鉴']){
 await p.goto(require('url').pathToFileURL(require('path').resolve(page+'.html')).href);
 if(page==='战斗动画'){
 await p.waitForFunction(()=>images.every(i=>i.naturalWidth>0));
 await p.evaluate(()=>{window.requestAnimationFrame=()=>{};for(let i=0;i<47;i++){select(i);for(let n=0;n<2000;n+=30)tick(start+n)}});
 }
 if(page==='蚀与篝火')await p.locator('#seats button').first().click({timeout:2000});
 console.log(page,await p.locator('button').count(),await p.locator('article').count())
 }
 if(errors.length)throw Error(errors.join(','))
}finally{await browser.close()}})()
