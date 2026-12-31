const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const api = { $: () => ({}) };
vm.runInNewContext(fs.readFileSync(path.join(__dirname,'../src/AlgoTrade.ReportViewer/Web/benchmark.js'),'utf8'),api);
const daily = [90,100,300,80].map((equity,i)=>({date:'2026-01-0'+(i+1),equity}));
const prices = {hold:{'2026-01-02':50,'2026-01-03':60,'2026-01-04':55},
    XU100:{'2026-01-01':40,'2026-01-02':40,'2026-01-04':50}};

test('Bütün seriler aynı kapanıştan başlar ve eksik güne fiyat eklenmez',()=>{
    const {dates,curves}=api.benchmarkReturns(daily,prices,['hold','XU100']);
    assert.deepEqual(Array.from(dates),['2026-01-02','2026-01-04']);
    assert.ok(curves.every(c=>c.points[0].value===0));
    assert.deepEqual(Array.from(curves,c=>Math.round(c.end)),[-20,10,25]);
    assert.equal(Math.round(curves[0].loss),20);
    const single=api.benchmarkReturns(daily,prices,['hold']);
    assert.equal(single.dates.length,3);
    assert.equal(Math.round(single.curves[0].loss),73);
});

test('Tek ortak gün veya sıfır başlangıçta getiri hesaplanmaz',()=>{
    assert.throws(()=>api.benchmarkReturns(daily.slice(0,2),prices,['hold']),/iki ortak/);
    assert.throws(()=>api.benchmarkReturns(daily.map(p=>({...p,equity:0})),prices,['hold']),/pozitif/);
});
