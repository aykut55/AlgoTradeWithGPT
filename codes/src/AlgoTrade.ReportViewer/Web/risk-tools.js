'use strict';
function correlations(series){
    const dates=Object.keys(series[0]).filter(d=>series.every(s=>Number.isFinite(s[d]))).sort();
    if(dates.length<3)throw Error('En az üç ortak kapanış gerekiyor.');
    const returns=series.map(s=>{
        const r=dates.slice(1).map((d,i)=>{
            if(s[dates[i]]<=0)throw Error('Getiri başlangıcı sıfır veya negatif. Dönemi kontrol edin.');
            return s[d]/s[dates[i]]-1;
        });
        const mean=r.reduce((a,b)=>a+b,0)/r.length;
        const dev=r.map(v=>v-mean),norm=Math.sqrt(dev.reduce((a,v)=>a+v*v,0));
        return norm<=Number.EPSILON*Math.sqrt(r.length)?null:dev.map(v=>v/norm);
    });
    const matrix=returns.map(a=>returns.map(b=>a&&b?
        Math.max(-1,Math.min(1,a.reduce((sum,v,i)=>sum+v*b[i],0))):null));
    return {dates,matrix};
}

const riskTools=(()=>{
    let seq=0,job=0,worker,current;
    function row(id,values,tag='td'){
        const tr=el('tr');tr.append(...values.map(x=>el(tag,x)));$(id).append(tr);return tr;
    }
    async function matrix(){
        const ticket=++seq,a=[...chosen.values()],price=$('priceCorr').checked;
        $('corrCsv').disabled=true;$('corrTable').replaceChildren();
        if(!$('corr').open||main.hidden)return;
        $('corrStatus').textContent='Kapanışlar okunuyor…';
        try{
            const series=[];
            for(const r of a){
                if(price){
                    if(!r.hold)r.hold=await get('closes/'+r.id);
                    if(ticket!==seq)return;
                    series.push(r.hold);
                }else series.push(Object.fromEntries(r.data.daily.map(d=>[d.date,d.equity])));
            }
            const {dates,matrix}=correlations(series);
            const headers=a.map((r,i)=>label(i)+' · '+(price?r.symbol:r.strategy));
            const title=price?'Sembol':'Strateji';
            $('corrStatus').textContent=dates[0]+' — '+dates.at(-1)+' · '+(dates.length-1)+' getiri aralığı';
            row('corrTable',[title,...headers],'th');
            matrix.forEach((values,i)=>{
                const tr=row('corrTable',[headers[i],...values.map(fmt)]);
                values.forEach((v,j)=>{
                    if(v!==null)tr.cells[j+1].style.background='rgba('+(v<0?'224,70,90':'24,169,121')+','+Math.abs(v)*.65+')';
                });
            });
            $('corrCsv').disabled=false;
            $('corrCsv').onclick=()=>exportCsv([['Dönem',$('corrStatus').textContent],['Arşiv',...a.map(r=>r.name)],
                [title,...headers],...matrix.map((r,i)=>[headers[i],...r])],'Correlation.csv');
        }catch(e){if(ticket===seq)$('corrStatus').textContent=e.message}
    }
    function stop(message=''){
        job++;
        if(worker)worker.terminate();
        worker=null;$('mcStatus').textContent=message;
        $('simulate').disabled=false;$('stopMc').disabled=true;
    }
    function clear(){
        stop();$('mcTable').replaceChildren();$('mcCsv').disabled=true;$('mcCsv').onclick=null;
        $('mcHist').replaceChildren();$('mcHist').hidden=true;$('mcScale').replaceChildren();
        current=chosen.get($('mcRun').value);
    }
    $('simulate').onclick=async()=>{
        clear();
        const ticket=job,r=current,count=$('mcCount').valueAsNumber,seed=$('mcSeed').valueAsNumber,threshold=$('mcThreshold').valueAsNumber;
        if(!r?.data){stop('Hesabın yüklenmesini bekleyin.');return}
        $('simulate').disabled=true;$('stopMc').disabled=false;$('mcStatus').textContent='Kapalı işlemler okunuyor…';
        try{
            const profits=await get('profits/'+r.id);
            if(ticket!==job)return;
            worker=new Worker('/simulation.js');
            worker.onerror=()=>stop('Simülasyon başlatılamadı.');
            worker.onmessage=({data})=>{
                if(ticket!==job)return;
                if(typeof data==='number'){$('mcStatus').textContent=data+' / '+count;return}
                if(data.error){stop(data.error);return}
                stop(profits.length+' kapalı işlem · '+count+' tekrar · Maksimum düşüş dağılımı');
                const headings=['Gerçek sıra %','En düşük %','P50 %','P95 %','P99 %','En yüksek %','Eşik ve üstü %','Sermaye ≤ 0 %'];
                row('mcTable',headings,'th');row('mcTable',data.stats.map(fmt));
                const bins=Array(20).fill(0),max=data.stats[5];
                for(const d of data.samples)bins[max?Math.min(19,Math.floor(d/max*20)):0]++;
                const high=Math.max(...bins);
                $('mcHist').hidden=false;
                bins.forEach((n,i)=>{
                    const b=el('div');b.style.cssText='flex:1;background:#89b9ff;height:'+100*n/high+'%';
                    b.title=fmt(max*i/20)+'–'+fmt(max*(i+1)/20)+'% · '+n+' tekrar';$('mcHist').append(b);
                });
                $('mcScale').append(el('span','0%'),el('span',fmt(max)+'%'));
                $('mcCsv').disabled=false;
                $('mcCsv').onclick=()=>exportCsv([['Arşiv',r.name],['Seed',seed],['Eşik',threshold],['İşlem',profits.length],
                    headings,data.stats,['Tekrar','Maksimum düşüş %'],...data.samples.map((d,i)=>[i+1,d])],'MonteCarlo.csv');
            };
            worker.postMessage({profits,capital:r.data.metrics.InitialCapital,count,seed,threshold});
        }catch(e){if(ticket===job)stop(e.message)}
    };
    $('stopMc').onclick=()=>stop('Durduruldu.');
    for(const id of ['mcRun','mcSeed','mcCount','mcThreshold'])$(id).oninput=clear;
    $('corr').ontoggle=matrix;$('priceCorr').onchange=matrix;
    function update(a){
        const pick=$('mcRun'),id=pick.value;
        pick.replaceChildren(...a.map((r,i)=>new Option(label(i)+' · '+r.strategy+' · '+r.symbol+' · '+r.period,r.id)));
        if(chosen.has(id))pick.value=id;
        if(chosen.get(pick.value)!==current)clear();
        $('mc').hidden=!a.length;
        matrix();
    }
    return {update};
})();
