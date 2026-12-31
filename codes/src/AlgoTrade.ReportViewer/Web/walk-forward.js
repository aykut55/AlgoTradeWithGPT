'use strict';
const $=id=>document.getElementById(id);
const fmt=x=>x.toFixed(2);
const el=(tag,text='',cls='')=>{const n=document.createElement(tag);n.textContent=text;n.className=cls;return n};
const tone=x=>x<0?'down':x>0?'up':'';
const main=document.querySelector('main');
let chart,seq=0;
async function read(url){
    const r=await fetch('/walk-forward/'+url);
    if(!r.ok)throw Error('Kayıt okunamadı. Arşiv listesini yenileyin.');
    return r.json();
}
async function load(refresh){
    const ticket=++seq;
    if(chart){chart.remove();chart=null}
    main.hidden=$('csv').hidden=true;
    $('status').textContent='Okunuyor…';
    try{
        if(refresh){
            const ids=await read('runs');
            if(ticket!==seq)return;
            $('runs').replaceChildren(...ids.map(id=>new Option(id,id)));
        }
        const id=$('runs').value;
        if(!id){$('status').textContent='Kayıt yok. Önce [19] ile Walk-Forward çalıştırın.';return}
        const r=await read('run/'+id);
        if(ticket!==seq)return;
        const w=r.Windows,s=r.Settings;
        $('status').textContent=[r.Mode||'Single',r.Strategy,r.Symbol,r.Period,s.Metric,(r.Workers||1)+' çalışan','Eğitim '+s.TrainingBars+' bar','Sınama '+s.TestBars+' bar',
            'Aday '+r.First+'–'+r.Last,'Minimum işlem '+s.MinimumTrades].join(' · ');
        $('csv').href='/walk-forward/run/'+id+'?csv=true';
        const avg=key=>fmt(w.reduce((sum,x)=>sum+x[key].ReturnPercent,0)/w.length)+'%';
        const stat=(key,value)=>{const a=el('article');a.append(el('small',key),el('strong',value));return a};
        $('stats').replaceChildren(stat('Pozitif sınama',w.filter(x=>x.Test.ReturnPercent>0).length+' / '+w.length),
            stat('Ortalama eğitim',avg('Training')),stat('Ortalama sınama',avg('Test')),
            stat('En kötü sınama',fmt(Math.min(...w.map(x=>x.Test.ReturnPercent)))+'%'),
            stat('En büyük sınama düşüşü',fmt(Math.max(...w.map(x=>x.Test.DrawdownPercent)))+'%'));
        const range=p=>[p.From,p.To].map(t=>t.slice(0,19).replace('T',' ')).join(' — ');
        $('list').replaceChildren();
        for(const x of w){
            const tr=el('tr'),a=x.Training.ReturnPercent,b=x.Test.ReturnPercent;
            tr.append(...[x.Number,range(x.Training),range(x.Test),'#'+x.Candidate,x.Eligible].map(v=>el('td',v)),
                ...[a,b,b-a].map(v=>el('td',fmt(v),tone(v))),el('td',fmt(x.Test.DrawdownPercent)),el('td',x.Test.Trades),
                el('td',fmt(x.Test.NetProfit),tone(x.Test.NetProfit)),el('td',Object.entries(x.Parameters).map(pair=>pair.join(' = ')).join(' · ')));
            $('list').append(tr);
        }
        main.hidden=$('csv').hidden=false;
        const L=LightweightCharts;
        chart=L.createChart($('plot'),{autoSize:true,layout:{background:{color:'#121c2a'},textColor:'#afc4da'},
            grid:{vertLines:{color:'#213043'},horzLines:{color:'#213043'}},timeScale:{timeVisible:true}});
        for(const [key,title,color] of [['Training','Eğitim','#8ebaff'],['Test','Sınama','#66dfbe']]){
            const line=chart.addSeries(L.LineSeries,{title,color,lineWidth:2,pointMarkersVisible:true,priceLineVisible:false});
            line.setData(w.map(x=>({time:Date.parse(x.Test.From.slice(0,19)+'Z')/1000,value:x[key].ReturnPercent})));
        }
        chart.timeScale().fitContent();
    }catch(e){if(ticket===seq)$('status').textContent=e.message}
}
$('fit').onclick=()=>chart.timeScale().fitContent();
$('reload').onclick=()=>load(true);
$('runs').onchange=()=>load(false);
load(true);
