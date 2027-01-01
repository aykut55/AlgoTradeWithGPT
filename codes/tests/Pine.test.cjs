const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const vm=require('node:vm');
const read=file=>fs.readFileSync(path.join(__dirname,'../src/AlgoTrade.LightweightCharts/Web',file),'utf8');
const worker=read('vendor/pinets.min.js')+'\n'+read('pine-worker.js');
async function run(code,n=120){
 let result;
 const ctx={console,postMessage:data=>{result=data}};
 ctx.self=ctx;
 vm.runInNewContext(worker,ctx);
 const values=new Float64Array(n*6);
 for(let i=0;i<n;i++){
  const x=10000+Math.round(1200*Math.sin(i/7));
  [27000000+i,x,x+100,x-100,x+30,412+i].forEach((v,k)=>values[n*k+i]=v);
 }
 await ctx.onmessage({data:{symbol:'TEST',period:'01',code,values}});
 return result;
}
test('v5 fiyat ölçeği, hacim ve başlangıç barları',async()=>{
 const r=await run('//@version=5\nindicator("Test")\nplot(ta.sma(close,3),"SMA")\nplot(volume,"V")');
 assert.equal(r.error,undefined);
 assert.equal(r.overlay,false);
 const [s,v]=r.lines;
 assert.equal(s.points.length,120);
 assert.ok(Number.isNaN(s.points[1]));
 assert.ok(Math.abs(s.points[2]-(10030+10201+10368)/300)<1e-7);
 assert.equal(v.points[119],531);
});
test('v6 örnek SuperTrend yön çizgileri, gizli seri, dolgu ve işaretler',async()=>{
 const snippet=read('chart.js').split('pineCode.value=[')[1].split('].join')[0];
 const r=await run(vm.runInNewContext('['+snippet+']').join('\n'));
 assert.equal(r.error,undefined);
 assert.equal(r.overlay,true);
 assert.equal(r.lines.length,2);
 assert.equal(r.fills.length,2);
 assert.ok(r.lines.every(l=>l.broken&&l.points.some(Number.isFinite)));
 assert.ok(r.marks.some(m=>m.below)&&r.marks.some(m=>!m.below));
});
test('Yerel gösterge sınırları ve yorumlar',async()=>{
 for(const code of ['strategy("S")','indicator("A")\nplot(request.security("B","D",close))','import foo/bar/1\nindicator("A")']){
  assert.match((await run('//@version=6\n'+code)).error,/yerel/);
 }
 const r=await run('//@version=6\n// strategy("S")\nindicator("Test",overlay=true)\nplot(close)');
 assert.equal(r.error,undefined);
 assert.equal(r.lines[0].points[0],100.3);
});
test('Görünür sonuç yoksa açıklayıcı hata verilir',async()=>{
 const r=await run('//@version=6\nindicator("Test")\nplot(close,display=display.none)');
 assert.match(r.error,/Görünür/);
});
