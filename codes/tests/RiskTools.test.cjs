const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const api = { $: () => ({}) };
for(const f of ['risk-tools','simulation','trade-tools']){
    vm.runInNewContext(fs.readFileSync(path.join(__dirname,'../src/AlgoTrade.ReportViewer/Web/'+f+'.js'),'utf8'),api);
}
test('Aynı seed ile işlem sırası, yüzdelikler ve eşik tekrarlanır',()=>{
    const options={profits:[100,-100],capital:100,count:500,seed:42,threshold:50};
    const result=api.simulate(options,()=>{});
    assert.deepEqual(result,api.simulate(options,()=>{}));
    assert.equal(result.original,50);
    assert.equal(result.hits,500);
    assert.equal(result.ruin,result.samples.filter(x=>x===100).length);
    assert.equal(result.stats[3],100);
    assert.ok(result.ruin>0&&result.ruin<500);
    assert.deepEqual(options.profits,[100,-100]);
    assert.throws(()=>api.simulate({...options,capital:0},()=>{}));
});
test('Kayıplar zirveden ölçülür, sıfırın altına düşüş gizlenmez',()=>{
    const result=api.simulate({profits:[-20,-100],capital:100,count:10,seed:0,threshold:120},()=>{});
    assert.equal(result.ruin,10);
    assert.equal(result.hits,10);
    assert.equal(result.stats[5],120);
});
test('Korelasyon ortak tarihlerden hesaplanır ve sabit getiride boş bırakılır',()=>{
    const a={a:100,b:110,c:99,d:500},b={a:100,b:90,c:99},constant={a:100,b:100,c:100};
    const {dates,matrix}=api.correlations([a,b,constant]);
    assert.equal(dates.length,3);
    assert.equal(Math.round(matrix[0][0]),1);
    assert.equal(Math.round(matrix[0][1]),-1);
    assert.equal(matrix[1][0],matrix[0][1]);
    assert.equal(matrix[2][2],null);
    assert.throws(()=>api.correlations([a,{a:100,b:101}]));
    assert.throws(()=>api.correlations([a,{a:100,b:0,c:100}]));
});

test('Piyasa rejiminde giriş gününün fiyatı kullanılmaz',()=>{
    const dates={a:100,b:102,c:104,d:1,e:120};
    const groups=api.marketRegimes(dates,3,3,2);
    assert.equal(groups.get('c'),'Yetersiz geçmiş');
    assert.equal(groups.get('d'),'Yükselen');
    assert.equal(groups.get('e'),'Oynak');
    assert.equal(api.marketRegimes({...dates,d:1000},3,3,2).get('d'),'Yükselen');
});
test('Komisyon farkı ve çift yönlü kayma işlem miktarına uygulanır',()=>{
    const trades=[{net:20,commission:4,quantity:2},{net:-10,commission:4,quantity:1}];
    assert.equal(api.costScenario(trades,100,1,0)[4],10);
    const data=api.costScenario(trades,100,2,1);
    assert.deepEqual(Array.from(data.slice(0,5)),[2,50,16,6,-4]);
    assert.equal(data[5],100*16/112);
});
