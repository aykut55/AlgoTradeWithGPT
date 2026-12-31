"use strict";
const $ = id => document.getElementById(id);
const main = document.querySelector('main');
const fmt = x => x.toLocaleString('tr-TR',{minimumFractionDigits:2,maximumFractionDigits:2});
const date = t => t.slice(0,16).replace('T',' ');
const sign = x => x < 0 ? 'down' : 'up';
const node = (tag,text,cls='') => {
    const el=document.createElement(tag);
    el.textContent=text;
    el.className=cls;
    return el;
};
let chart, curve=[], historyRows=[], page=0, request;
function table(id,headers,rows) {
    const tr=node('tr','');
    tr.append(...headers.map(h=>node('th',h)));
    const body=node('tbody','');
    for(const row of rows) {
        const line=node('tr','');
        line.append(...row.map((v,i)=>node('td',typeof v==='number'?fmt(v):v,i===row.length-1?sign(v):'')));
        body.append(line);
    }
    $(id).replaceChildren(tr,body);
}
function trades() {
    const filtered=historyRows.filter(r=>(!$('account').value||r[0]===$('account').value)&&(!$('side').value||r[3]===$('side').value));
    const start=page*50;
    $('count').textContent=(filtered.length?start+1:0)+'–'+Math.min(start+50,filtered.length)+' / '+filtered.length;
    $('prev').disabled=page===0;
    $('next').disabled=start+50>=filtered.length;
    table('trades',['Hesap','Giriş','Çıkış','Yön','Adet','Çarpan','Giriş fiyatı','Çıkış fiyatı','Brüt','Komisyon','Net'],
        filtered.slice(start,start+50).map(r=>[r[0],date(r[1]),date(r[2]),r[3],...r.slice(4).map(Number)]));
}
function draw() {
    if(chart) chart.remove();
    const L=LightweightCharts;
    chart=L.createChart($('plot'),{autoSize:true,layout:{background:{color:'#111e2d'},textColor:'#adc4db'},
        grid:{vertLines:{color:'#203147'},horzLines:{color:'#203147'}},timeScale:{timeVisible:true}});
    const key=$('series').value;
    const fields=key==='profit'?['realized','unrealized']:key==='capital'?['used','available']:[key];
    const labels={equity:'Özkaynak',drawdownPercent:'Düşüş',realized:'Gerçekleşen',unrealized:'Açık',used:'Kullanılan',available:'Serbest',openPositions:'Pozisyon'};
    for(const [i,f] of fields.entries()){
        const line=chart.addSeries(L.LineSeries,{color:f==='drawdownPercent'?'#ff8591':i?'#fbc971':'#55e3ba',priceLineVisible:false,lineWidth:2});
        line.setData(curve.map(p=>({time:Date.parse(p.time.slice(0,19)+'Z')/1000,value:p[f]})));
    }
    const show=p=>{$('legend').textContent=date(p.time)+' · '+fields.map(f=>labels[f]+' '+fmt(p[f])).join(' · ')};
    show(curve.at(-1));
    chart.subscribeCrosshairMove(p=>show(curve[p.logical]||curve.at(-1)));
    chart.timeScale().fitContent();
}
async function load(refresh) {
    request?.abort();
    const controller=request=new AbortController();
    const get=async path=>{
        const r=await fetch('/portfolio/'+path,{signal:controller.signal});
        if(!r.ok) throw Error('Arşiv okunamadı ('+r.status+')');
        return r;
    };
    try {
        $('error').textContent='';
        main.hidden=true;
        if(refresh){
            const runs=await (await get('runs')).json();
            $('runs').replaceChildren(...runs.map((id,i)=>new Option((i?'Arşiv':'Son')+' · '+id,id)));
            if(!runs.length) throw Error('Kayıt yok. Menüden [18] ile bir portföy çalıştırın.');
            if(location.search.includes('archive=1')&&runs.length>1) $('runs').selectedIndex=1;
        }
        const root=$('runs').value+'/';
        const {result:r,curve:points}=await (await get(root+'Summary.json')).json();
        const csv=await (await get(root+'Trades.csv')).text();
        if(controller.signal.aborted)return;
        historyRows=csv.trim().split(/\r?\n/).slice(1).reverse().map(line=>line.split(';'));
        curve=points;
        const f=r.final;
        $('name').textContent=r.settings.name;
        $('status').textContent=date(points[0].time)+' — '+date(f.time)+' · TRY'+(r.entryHalted?' · Düşüş sınırında yeni girişler durduruldu':'');
        $('files').replaceChildren(...['Report.txt','Trades.csv','Equity.csv','Summary.json'].map(file=>{
            const link=node('a',file);link.href='/portfolio/'+root+file;link.download=file;return link;
        }));
        const values=[['Başlangıç',r.settings.initialCapital],['Özkaynak',f.equity],['Net getiri %',r.returnPercent,true],
            ['Maks. düşüş %',r.maxDrawdownPercent],['Gerçekleşen K/Z',f.realized,true],['Açık K/Z',f.unrealized,true],
            ['Kullanılan',f.used],['Serbest',f.available],['Komisyon',r.commission],['Kapanan işlem',String(r.closed)],['Kazanma %',r.winPercent],['Açık pozisyon',String(f.openPositions)]];
        $('metrics').replaceChildren(...values.map(([key,value,signed])=>{
            const card=node('article','');card.append(node('small',key),node('strong',typeof value==='number'?fmt(value):value,signed?sign(value):''));return card;
        }));
        table('accounts',['Hesap','Sembol','Periyot','Strateji','Pay %','Bar','İşlem','Engel','Pozisyon','Adet','Giriş','Son','Kullanılan','Komisyon','Net'],
            r.accounts.map(a=>[a.key,a.symbol,a.period,a.strategy,a.allocationPercent,String(a.bars),String(a.closed),String(a.blocked),a.position,a.units,a.entryPrice,a.lastPrice,a.used,a.commission,a.net]));
        $('account').replaceChildren(new Option('Tüm hesaplar',''),...r.accounts.map(a=>new Option(a.key,a.key)));
        main.hidden=false;
        page=0;trades();draw();
    } catch(e){if(e.name!=='AbortError')$('error').textContent=e.message}
}
$('series').onchange=draw;
$('fit').onclick=()=>chart.timeScale().fitContent();
$('prev').onclick=()=>{page--;trades()};
$('next').onclick=()=>{page++;trades()};
$('side').onchange=$('account').onchange=()=>{page=0;trades()};
$('refresh').onclick=()=>load(true);
$('runs').onchange=()=>load(false);
load(true);
