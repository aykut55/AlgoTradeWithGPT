const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const api = {};
vm.runInNewContext(fs.readFileSync(path.join(__dirname, '../src/AlgoTrade.ReportViewer/Web/stability.js'), 'utf8'), api);
const read = (r,k) => r[k];

test('Komşular kaydın sırasından bağımsızdır ve tek eksende değişir', () => {
    const rows = [3,1,2].flatMap(x => [0.75,0.25,0.5].map(y => ({x,y})));
    const grid = api.stabilityGrid(['x','y'], {x:{Min:1,Max:3,Step:1},y:{Values:[0.75,0.5,0.25]}},rows,read);
    assert.deepEqual(Array.from(grid.neighbors(rows[8],1), n=>n.row),[rows[5],rows[2],rows[7],rows[6]]);
    assert.equal(grid.neighbors(rows[0],1).length,2);
    assert.equal(grid.neighbors(rows[0],2).length,4);
    assert.ok(grid.axes.every(a=>!a.observed));
});

test('Eksik ve yinelenen adım atlanarak daha uzak komşuya geçilmez', () => {
    const rows = [{x:1},{x:3},{x:3},{x:4}];
    const grid = api.stabilityGrid(['x'],{x:{Values:[1,2,3,4]}},rows,read);
    assert.equal(grid.unique(rows[1]),false);
    assert.deepEqual(Array.from(grid.neighbors(rows[0],2),n=>n.row),[undefined,null]);
    assert.ok(api.stabilityGrid(['x'],{},rows,read).axes[0].observed);
});

test('Teyitte devre dışı eşik ve sınırsız bekleme komşu sayılmaz', () => {
    const ranges = {'Buy.LossConfirmationThreshold':{Values:[0.25,0.5]},'Buy.ProfitConfirmationThreshold':{Values:[0.25,0.5]},'Buy.MaxWaitBars':{Values:[0,5,10]}};
    const names = Object.keys(ranges);
    const r = Object.fromEntries(names.map(k=>[k,ranges[k].Values[0]]));
    for(const [mode,i] of [['LossOnly',0],['ProfitOnly',1]]){
        const grid = api.stabilityGrid(names,ranges,[r],read,{'Buy.Trigger':mode});
        assert.deepEqual(Array.from(grid.neighbors(r,1),n=>n.name),[names[i]]);
    }
});

test('Bozulma yönü, medyan ve anakütle standart sapması', () => {
    const links = [9,8,11,4,NaN].map(row=>({row}));
    const s = api.stabilityStats(10,links,x=>x,false);
    assert.deepEqual([s.count,s.total,s.mean,s.median,s.worst,s.loss,s.floor],[4,5,8,8.5,4,6,4]);
    assert.equal(s.spread,Math.sqrt(6.5));
    const low = api.stabilityStats(10,links,x=>x,true);
    assert.deepEqual([low.worst,low.loss,low.floor],[11,1,11]);
});
