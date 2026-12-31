"use strict";
const $ = id => document.getElementById(id);
const palette = ['#5ce0bd','#ffba73','#89b9ff','#ff8baf','#bf9aff','#e7e477','#74d9f5','#f99474'];
const chosen = new Map();
let items=[], page=0, chart, tableRows=[], epoch=0, unreadable=0;
const main=document.querySelector('main');
const label=i=>String.fromCharCode(65+i);
const fmt=x=>Number.isFinite(x)?x.toLocaleString('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:2}):'—';
const numeric=x=>typeof x==='number'?fmt(x):x??'—';
const tone=x=>x>0?'up':x<0?'down':'';
function el(tag,text='',cls=''){
    const n=document.createElement(tag);n.textContent=text;n.className=cls;return n;
}
function button(text,onClick){
    const n=el('button',text);n.onclick=onClick;return n;
}
async function get(path){
    const r=await fetch('/comparison/'+path);
    if(!r.ok)throw Error('Kayıt okunamadı. Arşiv listesini yenileyin. HTTP '+r.status);
    return r.json();
}
function options(id,key,all){
    const select=$(id),old=select.value;
    const values=[...new Set(items.map(r=>r[key]).filter(Boolean))].sort((a,b)=>a.localeCompare(b,'tr',{numeric:true}));
    select.replaceChildren(new Option(all,''),...values.map(v=>new Option(v,v)));
    if(values.includes(old))select.value=old;
}
function list(){
    const q=$('search').value.trim().toLowerCase();
    const matches=items.filter(r=>(!$('symbol').value||r.symbol===$('symbol').value)&&
        (!$('period').value||r.period===$('period').value)&&[r.name,r.symbol,r.strategy].join(' ').toLowerCase().includes(q));
    const start=page*50;
    $('list').replaceChildren();
    for(const r of matches.slice(start,start+50)){
        const line=el('tr'),cell=el('td'),check=el('input');
        check.type='checkbox';check.checked=chosen.has(r.id);
        check.setAttribute('aria-label',r.name);
        check.disabled=!check.checked&&chosen.size>=palette.length;
        if(check.checked)line.className='on';
        cell.append(check);
        const name=el('td',r.strategy||'Hesap');
        name.title=r.name;name.append(el('small',r.name));
        line.append(cell,name,...[r.symbol,r.period,r.bars,r.from,r.to,r.modified.slice(0,16).replace('T',' ')].map(v=>el('td',v)));
        check.onchange=()=>toggle(r);
        line.onclick=e=>{if(e.target!==check)check.click()};
        $('list').append(line);
    }
    $('catalog').scrollTop=0;
    $('found').textContent=chosen.size+' / '+palette.length+' seçili · '+matches.length+' kayıt';
    if(unreadable)$('found').textContent+=' · '+unreadable+' okunamayan arşiv atlandı';
    $('page').textContent=matches.length?(start+1)+'–'+Math.min(start+50,matches.length)+' / '+matches.length:'Kayıt bulunamadı';
    $('prev').disabled=!page;$('next').disabled=start+50>=matches.length;
}
async function toggle(item){
    $('error').textContent='';
    if(chosen.has(item.id)){chosen.delete(item.id);render()}
    else if(chosen.size<palette.length){
        const entry={...item};
        chosen.set(item.id,entry);render();
        try{
            const data=await get('run/'+item.id);
            if(chosen.get(item.id)===entry){entry.data=data;render()}
        }catch(e){
            if(chosen.get(item.id)===entry){chosen.delete(item.id);$('error').textContent=e.message;render()}
        }
    }
}
function card(r,i){
    const n=el('article'),row=el('div','','bar'),actions=el('div','','bar');
    n.style.borderColor=palette[i];
    const title=el('strong',label(i)+' · '+(r.strategy||r.data?.strategy||'Hesap'));
    title.style.color=palette[i];
    row.append(title,button('Kaldır',()=>toggle(r)));
    const link=el('a','Rapor ↗');link.href='/#'+encodeURIComponent(r.name);link.target='_blank';link.rel='noopener';
    const explorer=el('a','Trade Explorer ↗');
    explorer.href='/?view=trades#'+encodeURIComponent(r.name);explorer.target='_blank';explorer.rel='noopener';
    actions.append(link,explorer);
    if(i)actions.append(button('Referans yap',()=>{
        const rest=[...chosen.values()].filter(x=>x!==r);chosen.clear();
        for(const entry of [r,...rest])chosen.set(entry.id,entry);
        render();
    }));
    else actions.append(el('small','Referans'));
    n.append(row,el('div',r.symbol+' · '+r.period+' · '+(r.data?r.data.version||'STB':'Yükleniyor…')),el('small',r.name),actions);
    return n;
}
const rows=[
    ['Sembol',r=>r.symbol],['Periyot',r=>r.period],['İlk bar',r=>r.from],['Son bar',r=>r.to],
    ['Bar',r=>r.bars],['Para birimi',r=>r.data.settings.Currency],['Başlangıç',r=>r.data.metrics.InitialCapital,'money'],
    ['Son sermaye',r=>r.data.metrics.FinalCapital,'money'],['Net K/Z',r=>r.data.metrics.NetProfit,'money'],
    ['Net getiri %',r=>r.data.metrics.TotalReturnPercent],['Maksimum düşüş %',r=>r.data.metrics.MaximumDrawdownPercent],
    ['Kapanan işlem',r=>r.data.net.TotalTrades],['Kazanma %',r=>r.data.net.WinRate],
    ['Kâr faktörü',r=>r.data.net.ProfitFactor],['Sharpe',r=>r.data.metrics.SharpeRatio],
    ['İşlem başına K/Z',r=>r.data.net.Expectancy,'money'],['Komisyon',r=>r.data.metrics.TotalCommission,'money'],
    ['Piyasada kalma %',r=>r.data.metrics.MarketExposurePercent]
];
function flatten(obj,path,out){
    if(obj&&typeof obj==='object'&&!Array.isArray(obj)){
        for(const [k,v] of Object.entries(obj))flatten(v,path+'.'+k,out);
    }else out.set(path,Array.isArray(obj)?JSON.stringify(obj):String(obj));
}
function tables(a){
    const headings=['Ölçüm',...a.map((r,i)=>label(i)+' · '+(r.strategy||r.data.strategy))];
    const head=title=>{
        const line=el('tr');
        [title,...headings.slice(1)].forEach((s,i)=>{
            const cell=el('th',s);if(i)cell.style.color=palette[i-1];line.append(cell);
        });
        const box=el('thead');box.append(line);return box;
    };
    const body=el('tbody');
    tableRows=[headings,['Arşiv',...a.map(r=>r.name)]];
    for(const [name,value,kind] of rows){
        const values=a.map(value),base=values[0],line=el('tr');
        tableRows.push([name,...values]);line.append(el('td',name));
        const differences=[null];
        values.forEach((v,i)=>{
            const cell=el('td',name==='Bar'||name==='Kapanan işlem'?String(v):numeric(v));
            if(name==='Net K/Z'||name==='Net getiri %')cell.className=tone(v);
            if(i&&$('delta').checked&&Number.isFinite(v)&&Number.isFinite(base)&&
                (kind!=='money'||a[i].data.settings.Currency===a[0].data.settings.Currency)){
                const d=v-base;
                differences[i]=d;
                cell.append(el('small','Δ '+(d>0?'+':'')+fmt(d)));
            }
            line.append(cell);
        });
        if(differences.length>1)tableRows.push(['Δ '+name,...a.map((_,i)=>differences[i]??'')]);
        body.append(line);
    }
    $('metrics').replaceChildren(head('Ölçüm'),body);
    const params=a.map(r=>{
        const out=new Map();flatten(r.data.args,'Strategy',out);flatten(r.data.settings,'Trade',out);return out;
    });
    const fields=[...new Set(params.flatMap(m=>[...m.keys()]))].sort();
    const diff=el('tbody');
    for(const field of fields){
        const vals=params.map(m=>m.get(field)??'—');
        if($('diff').checked&&new Set(vals).size===1)continue;
        const line=el('tr');line.append(...[field,...vals].map(x=>el('td',x)));diff.append(line);
        tableRows.push([field,...vals]);
    }
    if(!diff.childElementCount){const row=el('tr');row.append(el('td','Farklı parametre yok.'));diff.append(row);}
    $('parameters').replaceChildren(head('Parametre'),diff);
}
function draw(a){
    if(chart){chart.remove();chart=null}
    $('legend').replaceChildren();
    const common=$('scope').value==='common', key=$('metric').value;
    const series=a.map(r=>r.data.daily);
    const sets=series.map(d=>new Set(d.map(p=>p.date)));
    const days=new Set(series[0].filter(p=>sets.every(s=>s.has(p.date))).map(p=>p.date));
    const selected=series.map(d=>common?d.filter(p=>days.has(p.date)):d);
    const start=selected.map((d,i)=>common?d[0]?.equity:a[i].data.metrics.InitialCapital);
    let problem='';
    if(common&&days.size<2)problem='En az iki ortak gün gerekiyor. Tüm dönemler görünümünü seçebilirsiniz.';
    else if(selected.some(d=>!d.length))problem='Günlük özkaynak verisi eksik.';
    else if(key==='equity'&&new Set(a.map(r=>r.data.settings.Currency)).size>1)problem='Para birimleri farklı. Yüzde görünümünü seçin.';
    else if(key!=='equity'&&start.some(x=>!(x>0)))problem='Başlangıç özkaynağı pozitif olmadığı için yüzde hesaplanamadı.';
    $('plot').hidden=!!problem;$('fit').disabled=!!problem;
    if(problem){$('range').textContent=problem;return}
    const dates=selected[0];
    $('range').textContent=(common?dates[0].date+' — '+dates.at(-1).date+' · '+days.size+' ortak gün · İlk ortak günün kapanışı baz alınır.':'Her koşum kendi başlangıç sermayesine göre gösterilir.')+
        (key==='dd'?' Düşüşler yalnızca gösterilen gün sonlarına göre hesaplanır.':'');
    const L=LightweightCharts;
    chart=L.createChart($('plot'),{autoSize:true,layout:{background:{color:'#121c2a'},textColor:'#afc4da'},
        grid:{vertLines:{color:'#213043'},horzLines:{color:'#213043'}}});
    const lines=selected.map((days,i)=>{
        const line=chart.addSeries(L.LineSeries,{color:palette[i],title:label(i),lineWidth:2,priceLineVisible:false});
        let peak=start[i];
        const points=days.map(p=>{
            peak=Math.max(peak,p.equity);
            const value=key==='equity'?p.equity:key==='dd'?100*(p.equity-peak)/peak:100*(p.equity/start[i]-1);
            return {time:p.date,value};
        });
        line.setData(points);return {line,end:points.at(-1)};
    });
    const legend=p=>{
        $('legend').replaceChildren(...lines.map(({line,end},i)=>{
            const v=p?.time?p.seriesData.get(line)?.value:end.value;
            const text=el('span',label(i)+' · '+(p?.time?'':end.time+' · ')+fmt(v)+(key==='equity'?' '+a[i].data.settings.Currency:'%'));
            text.style.color=palette[i];return text;
        }));
    };
    chart.subscribeCrosshairMove(legend);legend();chart.timeScale().fitContent();
}
function render(){
    const a=[...chosen.values()];
    list();
    $('selected').replaceChildren(...a.map(card));
    main.hidden=$('export').disabled=a.length<2||a.some(r=>!r.data);
    benchmark.update(a);
    riskTools.update(a);
    const warnings=[];
    if(!items.length)warnings.push('STB arşivi bulunamadı. Önce bir strateji koşumunu STB olarak kaydedin.');
    else if(a.length<2)warnings.push(a.length?'Benchmark Comparison bölümünü açın veya ikinci bir STB seçin.':'Bir strateji için bir STB, stratejiler arası karşılaştırma için en az iki STB seçin.');
    else if(main.hidden)warnings.push('Koşumlar okunuyor…');
    if(!main.hidden){
        if(new Set(a.map(r=>r.symbol+'|'+r.period)).size>1)warnings.push('Sembol veya periyot farklı.');
        if(new Set(a.map(r=>r.from+'|'+r.to)).size>1)warnings.push('Koşum tarihleri farklı. Tablo her koşumun kendi dönemini gösterir.');
        if(new Set(a.map(r=>r.data.settings.Currency)).size>1)warnings.push('Farklı para birimlerinde tutar farkları hesaplanmaz.');
        tables(a);draw(a);
    }else if(chart){chart.remove();chart=null}
    $('message').textContent=warnings.join(' ');
}
async function refresh(){
    const seq=++epoch;
    const ids=chosen.size?[...chosen.keys()]:[location.hash.slice(1)];
    $('error').textContent='';
    try{
        const result=await get('runs');
        if(seq!==epoch)return;
        items=result.items;unreadable=result.unreadable;chosen.clear();
        options('symbol','symbol','Tüm semboller');options('period','period','Tüm periyotlar');
        page=0;render();
        for(const id of ids){
            const item=items.find(r=>r.id===id);
            if(item)toggle(item);
        }
    }catch(e){$('error').textContent=e.message}
}
function exportCsv(data,file){
    const quote=x=>{
        let s=String(x??'');
        if(typeof x==='string'&&/^\s*[=+@-]/.test(s))s="'"+s;
        return '"'+s.replaceAll('"','""')+'"';
    };
    const csv=data.map(row=>row.map(quote).join(';')).join('\r\n')+'\r\n';
    const link=el('a');link.href=URL.createObjectURL(new Blob(['\ufeff',csv],{type:'text/csv;charset=utf-8'}));
    link.download=file;link.click();setTimeout(()=>URL.revokeObjectURL(link.href),1000);
};
$('export').onclick=()=>exportCsv(tableRows,'StrategyComparison.csv');
for(const id of ['symbol','period','search'])$(id).oninput=()=>{page=0;list()};
for(const id of ['scope','metric'])$(id).onchange=()=>draw([...chosen.values()]);
for(const id of ['delta','diff'])$(id).onchange=()=>tables([...chosen.values()]);
$('clear').onclick=()=>{chosen.clear();render()};
$('prev').onclick=()=>{page--;list()};$('next').onclick=()=>{page++;list()};
$('refresh').onclick=refresh;$('fit').onclick=()=>chart.timeScale().fitContent();
window.addEventListener('DOMContentLoaded',refresh);
