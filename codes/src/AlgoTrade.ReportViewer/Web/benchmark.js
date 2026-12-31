"use strict";

function benchmarkReturns(daily,series,keys){
    const days=daily.filter(p=>keys.every(k=>Number.isFinite(series[k][p.date])));
    if(days.length<2)throw Error('En az iki ortak gün gerekiyor. Referans seçimini daraltabilirsiniz.');
    const dates=days.map(p=>p.date);
    const curves=[days.map(p=>p.equity),...keys.map(k=>dates.map(d=>series[k][d]))].map(values=>{
        const start=values[0];
        if(!(start>0))throw Error('İlk ortak kapanışta fiyat ve özkaynak pozitif olmalıdır.');
        let peak=start,loss=0;
        const points=values.map((v,i)=>{
            peak=Math.max(peak,v);
            loss=Math.max(loss,100*(1-v/peak));
            return {time:dates[i],value:100*(v/start-1)};
        });
        return {points,loss,end:points.at(-1).value};
    });
    return {dates,curves};
}

const benchmark=(()=>{
    const names={hold:'Al-tut',XU100:'BIST 100',XU030:'BIST 30'};
    let plot,version=0,active,loaded;
    function reset(){
        if(plot){plot.remove();plot=null}
        $('benchTable').replaceChildren();
        $('benchFit').disabled=$('benchCsv').disabled=$('benchPlot').hidden=true;
        $('benchCsv').onclick=null;
        $('benchRange').textContent='';
    }
    function draw(entry,data){
        reset();
        const keys=Object.keys(names).filter(k=>data.series[k]&&$(k).checked);
        const note=$('benchRange');
        note.textContent=data.warnings.join(' ');
        if(!keys.length){note.textContent+=' En az bir kullanılabilir referans seçin.';return}
        try{
            const {dates,curves}=benchmarkReturns(entry.data.daily,data.series,keys);
            const labels=[entry.strategy||entry.data.strategy,...keys.map(k=>names[k])];
            note.textContent+=' '+dates[0]+' — '+dates.at(-1)+' · '+dates.length+' / '+entry.data.daily.length+' ortak gün · '+entry.symbol;
            $('benchPlot').hidden=false;
            const L=LightweightCharts;
            plot=L.createChart($('benchPlot'),{autoSize:true,layout:{background:{color:'#121c2a'},textColor:'#afc4da'},
                grid:{vertLines:{color:'#213043'},horzLines:{color:'#213043'}}});
            const head=['Seri','Getiri %','Strateji farkı (puan)','Maks. düşüş %'];
            const row=el('tr');row.append(...head.map(x=>el('th',x)));$('benchTable').append(row);
            const csv=[['Arşiv',entry.name],['Sembol',entry.symbol],head];
            curves.forEach(({points,end,loss},i)=>{
                const line=plot.addSeries(L.LineSeries,{color:palette[i],title:labels[i],priceLineVisible:false,lineWidth:2});
                line.setData(points);
                const d=curves[0].end-end;
                const tr=el('tr'),title=el('td',labels[i]);title.style.color=palette[i];
                tr.append(title,el('td',fmt(end),tone(end)),el('td',i?fmt(d):'—',tone(d)),el('td',fmt(loss)));
                $('benchTable').append(tr);
                csv.push([labels[i],end,i?d:'',loss]);
            });
            plot.timeScale().fitContent();
            $('benchFit').disabled=$('benchCsv').disabled=false;
            $('benchCsv').onclick=()=>exportCsv([...csv,[],['Tarih',...labels],...dates.map((date,i)=>
                [date,...curves.map(c=>c.points[i].value)])],'BenchmarkComparison.csv');
        }catch(e){note.textContent+=' '+e.message}
    }
    async function load(){
        const seq=++version;
        reset();
        const entry=chosen.get($('benchRun').value);
        if(!$('benchmark').open||!entry?.data)return;
        if(entry!==active){active=entry;loaded=null}
        $('benchRange').textContent='Günlük kapanışlar okunuyor…';
        try{
            loaded=loaded||get('benchmark/'+entry.id);
            const data=await loaded;
            if(seq===version){
                for(const key of Object.keys(names))$(key).disabled=!data.series[key];
                draw(entry,data);
            }
        }catch(e){
            if(seq===version){loaded=null;$('benchRange').textContent=e.message}
        }
    }
    function update(entries){
        const select=$('benchRun'),id=select.value;
        select.replaceChildren(...entries.map((r,i)=>new Option(label(i)+' · '+r.strategy+' · '+r.symbol+' · '+r.period,r.id)));
        if(chosen.has(id))select.value=id;
        $('benchmark').hidden=!entries.length;
        if(!entries.length){active=null;loaded=null}
        load();
    }
    $('benchmark').ontoggle=load;
    $('benchRun').onchange=load;
    for(const k of Object.keys(names))$(k).onchange=load;
    $('benchFit').onclick=()=>plot.timeScale().fitContent();
    return {update};
})();
