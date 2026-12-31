"use strict";

// Komşu numarası, JSONL satır sırasından veya aday numarasından türetilmez.
function stabilityGrid(names,ranges,records,read,fixed={}){
    const scalar=v=>{
        if(typeof v!=='string')return v;
        try{return JSON.parse(v)}catch{return v}
    };
    const axes=names.map(name=>{
        const range=ranges[name];
        const wait=/^(Buy|Sell)\.MaxWaitBars$/.test(name);
        let values=range?.Values,observed=false;
        if(!values&&Number.isFinite(range?.Min)&&Number.isFinite(range.Max)&&range.Step>0){
            const count=Math.floor((range.Max-range.Min)/range.Step+1e-9)+1;
            if(count>0&&count<=100000)values=Array.from({length:count},(_,i)=>+(range.Min+i*range.Step).toPrecision(14));
        }
        const seen=new Set(records.map(r=>scalar(read(r,name))));
        const expected=new Set(values||[]);
        if(!values?.length||[...seen].some(x=>!expected.has(x))){
            values=[...seen];observed=true;
        }
        const ordered=[...new Set(values)].filter(v=>!wait||v!==0);
        const numeric=ordered.length>1&&ordered.every(Number.isFinite);
        if(numeric)ordered.sort((a,b)=>a-b);
        return {name,observed,numeric,ordered,positions:new Map(ordered.map((v,i)=>[v,i]))};
    });
    const coords=new Map(),byKey=new Map();
    for(const r of records){
        const values=names.map(k=>scalar(read(r,k)));
        const key=JSON.stringify(values);
        coords.set(r,values);
        byKey.set(key,byKey.has(key)?null:r);
    }
    function neighbors(row,radius){
        const values=coords.get(row).slice(),out=[];
        for(let i=0;i<axes.length;i++){
            const {name,numeric,positions,ordered}=axes[i];
            if(!numeric||!positions.has(values[i]))continue;
            const [side,field]=name.split('.');
            const trigger=side+'.Trigger',ix=names.indexOf(trigger);
            const mode=ix<0?fixed[trigger]:values[ix];
            if((mode==='ProfitOnly'&&['LossConfirmationThreshold','Adverse'].includes(field))||
               (mode==='LossOnly'&&['ProfitConfirmationThreshold','Favorable'].includes(field)))continue;
            const from=values[i],at=positions.get(from);
            for(let j=Math.max(0,at-radius);j<=Math.min(ordered.length-1,at+radius);j++){
                if(j===at)continue;
                values[i]=ordered[j];
                out.push({name,from,to:ordered[j],step:j-at,row:byKey.get(JSON.stringify(values))});
            }
            values[i]=from;
        }
        return out;
    }
    return {axes,neighbors,unique:r=>byKey.get(JSON.stringify(coords.get(r)))===r};
}

function stabilityStats(center,links,readValue,lower){
    const values=links.map(x=>readValue(x.row)).filter(Number.isFinite).sort((a,b)=>a-b);
    const count=values.length;
    const result={count,total:links.length};
    if(count){
        const mean=values.reduce((a,b)=>a+b,0)/count;
        const median=(values[Math.floor((count-1)/2)]+values[Math.floor(count/2)])/2;
        const worst=lower?values.at(-1):values[0];
        Object.assign(result,{mean,median,worst,spread:Math.sqrt(values.reduce((sum,v)=>sum+(v-mean)**2,0)/count),
            loss:Math.max(0,lower?worst-center:center-worst),floor:lower?Math.max(center,worst):Math.min(center,worst)});
    }
    return result;
}

const stability=(()=>{
    let state;
    function reset(){state={n:0,key:'',radius:1,lower:false,grid:null,count:-1,ranked:null}}
    function select(n){state.n=n}
    function button(n){return btn('±','class="link stablePick" data-stable="'+n+'" title="Parametre kararlılığı · #'+n+'" aria-label="Kararlılık #'+n+'"')}
    const value=r=>r&&completed(r)?num(val(r,state.key)):NaN;
    const display=v=>Number.isFinite(v)?fmt(v):'—';
    const delta=d=>Number.isFinite(d)?(d>0?'+':'')+fmt(d):'—';
    const direction=k=>['MaxDrawdown','MaxDrawdownPercent','GrossMaxDrawdownPercent','Commission','TotalCommission','Milliseconds','UlcerIndex'].includes(k);
    const candidate=n=>btn('#'+n,'class="link" data-stable="'+n+'"');
    const stat=(title,v)=>'<div><small>'+title+'</small><strong>'+v+'</strong></div>';
    const head=columns=>'<div class="scroll"><table><thead><tr>'+columns.map(k=>'<th>'+esc(k)+'</th>').join('')+'</tr></thead><tbody>';
    const end='</tbody></table></div>';
    function download(lines){
        const quote=x=>{
            let s=String(x??'');
            if(typeof x==='string'&&/^\s*[=+@-]/.test(s))s="'"+s;
            return '"'+s.replaceAll('"','""')+'"';
        };
        const csv=lines.map(row=>row.map(quote).join(';')).join('\r\n')+'\r\n';
        const a=document.createElement('a');
        a.href=URL.createObjectURL(new Blob(['\ufeff',csv],{type:'text/csv;charset=utf-8'}));
        a.download='Stability_'+id+'_'+state.n+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000);
    }
    function show(){
        const box=$('view'),names=heat.names||[];
        const metrics=[...new Set(['NetReturnPercent',...profits,...(meta.ResultFields||[]),...keys,...hiddenMetrics])]
            .filter(k=>!names.includes(k)&&!['Number','Status','Message'].includes(k))
            .filter(k=>keys.includes(k)||profits.includes(k)||hiddenMetrics.includes(k));
        if(!metrics.includes(state.key)){
            state.key=metrics.includes(metric())?metric():metrics[0];
            state.lower=direction(state.key);
        }
        if(state.records!==allRows||state.count!==allRows.length){
            state.records=allRows;
            state.grid=stabilityGrid(names,heat.ranges||{},allRows,val,meta.FixedStrategyParameters||{});
            state.count=allRows.length;
            state.ranked=null;
        }
        if(state.pool!==rows){
            state.pool=rows;state.ranked=null;
        }
        const grid=state.grid;
        let center,best;
        for(const r of completedRows){
            if(!Number.isFinite(value(r)))continue;
            if(number(r)===state.n)center=r;
            if(!best||(state.lower?value(r)<value(best):value(r)>value(best)))best=r;
        }
        center=center||best;
        if(center)state.n=number(center);
        const tools='<article class="stable"><div class="actions"><label>Aday # <input id="stableN" type="number" min="1" value="'+state.n+'"></label>'+
            btn('İncele','id="stableGo"')+btn('En iyi aday','id="stableBest"')+
            '<label>Metrik <select id="stableMetric">'+metrics.map(k=>option(k)).join('')+'</select></label>'+
            btn(state.lower?'Düşük daha iyi ↑':'Yüksek daha iyi ↓','id="stableOrder"')+
            '<label>Komşuluk <select id="radius">'+[1,2,3].map(n=>option(n,'±'+n+' adım')).join('')+'</select></label></div>'+
            '<p class="hint" id="stableNote">Her seferinde tek sayısal parametre değişir. Diğerleri sabit kalır. Filtreler merkez adayları sınırlar, komşular tüm kayıtlardan alınır.</p></article>';
        const observed=grid.axes.some(a=>a.observed);
        const notices=[];
        if(observed)notices.push('Tam tarama aralığı doğrulanamadı. Yalnız gözlenen değerler kullanıldı. Eksik adımlar olabilir.');
        if(!center)notices.push('Bu metrik için filtreye uyan, tamamlanmış sayısal sonuç yok.');
        else if(!grid.unique(center))notices.push('Aynı parametrelerle birden fazla kayıt var. Tek bir merkez belirlenemedi.');
        const links=center&&grid.unique(center)?grid.neighbors(center,state.radius):[];
        if(center&&!links.length)notices.push('Bu aday için değişebilen sayısal komşu bulunamadı.');
        let content='',csv=[];
        if(center){
            const v=value(center),s=stabilityStats(v,links,value,state.lower);
            if(s.count<s.total)notices.push('Eksik, atlanan, hatalı veya yinelenen komşular istatistiğe katılmadı.');
            const caption=names.map(k=>esc(k)+' = '+fmt(val(center,k))).join(' · ');
            content='<article class="stable"><div class="row"><h2>'+link(center)+' · '+esc(state.key)+'</h2><div class="actions">'+
                btn('CSV indir','id="stableCsv"')+btn('Ayrıntı','data-detail="'+state.n+'"')+'</div></div><p class="hint">'+caption+'</p>'+
                '<div class="stableStats">'+stat('Merkez',display(v))+stat('Geçerli komşu',s.count+' / '+s.total)+
                stat('Ortalama',display(s.mean))+stat('Medyan',display(s.median))+stat('Standart sapma',display(s.spread))+
                stat('En kötü komşu',display(s.worst))+stat('En büyük bozulma',display(s.loss))+'</div>'+
                '<p class="hint">Bozulma, merkezden kötü yöndeki en büyük farktır. Yüzdeler için birim yüzde puanıdır. Ortalama, medyan ve standart sapmaya merkez dahil edilmez.</p></article>';
            csv=[['Run','Center','Metric','Direction','Radius','Parameter','From','To','Steps','Number','Status','Value','Delta',...names],
                 [id,state.n,state.key,state.lower?'Min':'Max',state.radius,'','','',0,state.n,'Center',v,0,...names.map(k=>val(center,k))]];
            if(links.length){
                const scale=Math.max(...links.map(x=>Number.isFinite(value(x.row))?Math.abs(value(x.row)-v):0));
                const lines=links.map(x=>{
                    const r=x.row,w=value(r),ok=Number.isFinite(w),d=w-v;
                    const n=r?number(r):'';
                    const status=r===undefined?'Kayıt yok':r===null?'Yinelenen':!completed(r)?val(r,'Status'):ok?'Completed':'Metrik yok';
                    const good=state.lower?d<0:d>0;
                    const cls=!ok||d===0?'muted':good?'up':'down';
                    const bar=ok&&scale?Math.abs(d)/scale*50:0;
                    csv.push([id,state.n,state.key,state.lower?'Min':'Max',state.radius,x.name,x.from,x.to,x.step,n,status,ok?w:'',ok?d:'',
                        ...names.map(k=>k===x.name?x.to:val(center,k))]);
                    return '<tr><td>'+esc(x.name)+'</td><td>'+fmt(x.from)+' → '+fmt(x.to)+'</td><td>'+delta(x.step)+'</td><td>'+
                        (ok&&matchesFilters(r)?candidate(n):n?'#'+n:'—')+'</td><td>'+esc(status)+'</td><td>'+display(w)+'</td><td class="'+cls+'">'+delta(d)+
                        '</td><td><div class="stableBar '+cls+'"><i style="width:'+bar+'%;left:'+(d<0?50-bar:50)+'%"></i></div></td></tr>';
                });
                content+='<article class="stable"><h2>Tek parametre değiştiğinde</h2>'+
                    head(['Parametre','Değişim','Adım','Aday','Durum',state.key,'Fark','Merkeze göre'])+lines.join('')+end+
                    '<p class="hint">Yeşil daha iyi, kırmızı daha kötü sonucu gösterir. Çubuk yönü sayısal farkın işaretidir. Aday numarasına tıklayarak merkezi değiştirebilirsiniz.</p></article>';
            }
        }
        const shortlist=state.ranked;
        if(center&&!observed){
            content+='<article class="stable"><div class="row"><h2>En kötü sonuca göre ilk 10</h2>'+btn('Sırala','id="stableRank"')+'</div>'+
                '<p class="hint" id="rankInfo">Merkez ve komşular arasındaki en kötü değer sıralanır. Tüm beklenen komşuları ölçülmüş ve en az iki komşusu olan merkezler alınır. Sınırdaki adayların komşu sayısı farklı olabilir.</p>'+
                (shortlist?shortlist.length?head(['Aday','Merkez','En kötü değer','Bozulma','Komşu','Parametreler'])+shortlist.map(x=>
                    '<tr><td>'+candidate(number(x.r))+'</td><td>'+display(x.v)+'</td><td>'+display(x.floor)+'</td><td>'+display(x.loss)+'</td><td>'+x.count+'</td><td class="wrap">'+
                    names.map(k=>esc(k)+' = '+fmt(val(x.r,k))).join(' · ')+'</td></tr>').join('')+end:'<p>Yeterli komşusu olan aday yok.</p>':'')+'</article>';
        }
        box.innerHTML=tools+(notices.length?'<p class="stableWarning">'+notices.join(' ')+'</p>':'')+content;
        $('radius').value=String(state.radius);
        $('stableMetric').value=state.key;
        const change=()=>{state.ranked=null;render()};
        $('radius').onchange=e=>{state.radius=+e.target.value;change()};
        $('stableMetric').onchange=e=>{state.key=e.target.value;state.lower=direction(state.key);change()};
        $('stableOrder').onclick=()=>{state.lower=!state.lower;change()};
        $('stableBest').onclick=()=>{state.n=0;render()};
        $('stableGo').onclick=()=>{
            const n=+$('stableN').value;
            if(completedRows.some(r=>number(r)===n&&Number.isFinite(value(r)))){state.n=n;render()}
            else $('stableNote').textContent='Aday henüz yok, filtre dışında veya metrik geçersiz.';
        };
        $('stableN').onkeydown=e=>{if(e.key==='Enter')$('stableGo').click()};
        if($('stableCsv'))$('stableCsv').onclick=()=>download(csv);
        if($('stableRank'))$('stableRank').onclick=async e=>{
            const trigger=e.currentTarget;
            trigger.disabled=true;
            const top=[],order=state.lower?1:-1;
            for(let i=0;i<completedRows.length;i++){
                if(i%1000===0){
                    trigger.textContent=i+' / '+completedRows.length;
                    await new Promise(resolve=>setTimeout(resolve,0));
                    if(!trigger.isConnected)return;
                }
                const r=completedRows[i],v=value(r);
                if(!Number.isFinite(v)||!grid.unique(r))continue;
                const s=stabilityStats(v,grid.neighbors(r,state.radius),value,state.lower);
                if(s.count<2||s.count!==s.total)continue;
                top.push({r,v,...s});
                top.sort((a,b)=>order*(a.floor-b.floor)||a.loss-b.loss||number(a.r)-number(b.r));
                if(top.length>10)top.pop();
            }
            state.ranked=top;render();
        };
    }
    return {reset,show,button,select};
})();
