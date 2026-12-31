'use strict';

// İşlemin açıldığı günün kapanışı sınıflandırmaya girmez.
function marketRegimes(closes,n,trend,vol){
    const dates=Object.keys(closes).sort(),result=new Map();
    for(let i=0;i<dates.length;i++){
        let name='Yetersiz geçmiş';
        if(i>=n){
            const prices=dates.slice(i-n,i).map(d=>closes[d]);
            if(prices.every(x=>x>0)){
                const change=100*(prices.at(-1)/prices[0]-1);
                const daily=prices.slice(1).map((x,j)=>100*(x/prices[j]-1));
                const mean=daily.reduce((x,y)=>x+y,0)/daily.length;
                const sd=Math.sqrt(daily.reduce((x,y)=>x+(y-mean)**2,0)/daily.length);
                name=sd>=vol?'Oynak':change>=trend?'Yükselen':change<=-trend?'Düşen':'Yatay';
            }
        }
        result.set(dates[i],name);
    }
    return result;
}

function costScenario(rows,capital,multiplier,slip){
    let net=0,fees=0,slippage=0,wins=0,peak=capital,dd=0;
    for(const r of rows){
        const fee=r.commission*multiplier,cost=2*Math.abs(r.quantity)*slip;
        const pnl=r.net-(fee-r.commission)-cost;
        fees+=fee;slippage+=cost;net+=pnl;
        if(pnl>0)wins++;
        peak=Math.max(peak,capital+net);
        if(peak>0)dd=Math.max(dd,100*(peak-capital-net)/peak);
    }
    return [rows.length,rows.length?100*wins/rows.length:null,fees,slippage,net,capital>0?dd:null];
}

function mountTradeTools(id,capital){
    const host=$('tradeTools');
    host.innerHTML=`
    <details id="scenarioPanel"><summary>Scenario Testing · İşlem maliyetleri</summary>
    <div class="actions"><label>Komisyon çarpanı <input type="number" min="0" step="any" value="1.5" id="feeFactor"></label>
    <label>Tek yön kayma / birim (hesap parası) <input type="number" min="0" step="any" value="0" id="slip"></label>
    <button id="scenarioSave">CSV indir</button></div>
    <p>Filtrelenmiş kapalı işlemlerin fiyatları ve miktarları sabit kalır. Kayma giriş ve çıkışta ayrı uygulanır. Sinyaller tekrar üretilmez.</p>
    <div id="costResults" class="scroll"></div></details>
    <details id="regimePanel"><summary>Market Regime Analysis · Giriş gününe göre piyasa</summary>
    <div class="actions"><label>Önceki kapanış <input type="number" min="3" max="500" value="20" id="lookback"></label>
    <label>Trend eşiği % <input type="number" step="any" value="3" id="trendLimit"></label>
    <label>Günlük sapma eşiği % <input type="number" step="any" value="2" id="volLimit"></label>
    <button id="regimeSave">CSV indir</button></div>
    <p>Girişten önceki kapanışlar kullanılır. Günlük getiri sapması eşiğe ulaşırsa oynak, diğer günlerde dönem getirisine göre yükselen, düşen veya yatay kabul edilir. Yalnız filtrelenmiş kapalı işlemler dahildir.</p>
    <div id="regimeResults" class="scroll"></div></details>`;
    let rows=[],prices,seq=0;
    function table(target,save,groups,params){
        const head=['Grup','İşlem','Kazanma %','Komisyon','Ek kayma','Net K/Z','Düşüş %'];
        const data=groups.map(([name,set,factor=1,slip=0])=>[name,...costScenario(set,capital,factor,slip)]);
        target.innerHTML='<table><thead><tr>'+head.map(k=>'<th>'+k+'</th>').join('')+'</tr></thead><tbody>'+
            data.map(r=>'<tr>'+r.map((x,i)=>'<td>'+(i<2?esc(x):x===null?'—':x.toFixed(2))+'</td>').join('')+'</tr>').join('')+'</tbody></table>';
        save.disabled=false;
        save.onclick=()=>{
            const csv=[params,head,...data].map(r=>r.join(';')).join('\r\n')+'\r\n';
            const a=document.createElement('a');
            a.href=URL.createObjectURL(new Blob(['\ufeff',csv],{type:'text/csv;charset=utf-8'}));
            a.download=target.id+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000);
        };
    }
    function scenario(){
        if(!$('scenarioPanel').open)return;
        const factor=$('feeFactor').valueAsNumber,slip=$('slip').valueAsNumber;
        if(!(factor>=0&&slip>=0)){
            $('costResults').textContent='Maliyetler sıfır veya pozitif olmalıdır.';$('scenarioSave').disabled=true;
        }else table($('costResults'),$('scenarioSave'),[['Arşiv',rows],['Yalnız komisyon değişimi',rows,factor],
            ['Yalnız ek kayma',rows,1,slip],['Birlikte',rows,factor,slip]],['Komisyon çarpanı',factor,'Tek yön kayma',slip]);
    }
    async function regime(){
        const ticket=++seq;
        if(!host.isConnected||!$('regimePanel').open)return;
        const n=$('lookback').valueAsNumber,t=$('trendLimit').valueAsNumber,v=$('volLimit').valueAsNumber;
        const target=$('regimeResults'),save=$('regimeSave');
        save.disabled=true;target.textContent='Günlük kapanışlar okunuyor…';
        try{
            if(!Number.isInteger(n)||n<3||n>500||!(t>0&&v>0))throw Error('3–500 kapanış ve pozitif eşikler girin.');
            prices=prices||get('/comparison/closes/'+id);
            const closes=await prices;
            if(ticket!==seq||!host.isConnected)return;
            const byDate=marketRegimes(closes,n,t,v);
            const groups=['Yükselen','Düşen','Yatay','Oynak','Yetersiz geçmiş'].map(name=>
                [name,rows.filter(r=>(byDate.get(r.entry.slice(0,10))||'Yetersiz geçmiş')===name)]);
            table(target,save,groups,['Kapanış',n,'Trend %',t,'Sapma %',v]);
        }catch(e){if(ticket===seq){prices=null;target.textContent=e.message}}
    }
    $('scenarioPanel').ontoggle=scenario;$('regimePanel').ontoggle=regime;
    for(const k of ['feeFactor','slip'])$(k).oninput=scenario;
    for(const k of ['lookback','trendLimit','volLimit'])$(k).onchange=regime;
    host.update=matched=>{
        rows=matched.filter(r=>!r.open).sort((a,b)=>a.exit.localeCompare(b.exit)||a.id-b.id);
        scenario();regime();
    };
}
