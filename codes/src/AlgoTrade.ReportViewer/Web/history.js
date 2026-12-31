'use strict';
const tradeLabels={
 id:'İşlem',side:'Yön',quantity:'Kontrat Sayısı',first:'Açılış Barı',entry:'Giriş',price:'Giriş Fiyatı',
 last:'Kapanış Barı',exit:'Çıkış',close:'Çıkış Fiyatı',bars:'Bar',minutes:'Süre',raw:'Ham Değişim %',
 change:'Değişim %',gross:'Brüt',commission:'Komisyon',net:'Net',netPercent:'Net %',mae:'MAE %',mfe:'MFE %',
 reason:'Çıkış Nedeni',grossBalance:'Brüt Sermaye',grossTotal:'Birikimli Brüt',grossPercent:'Brüt Getiri %',
 netTotal:'Birikimli Net',equity:'Net Sermaye',open:'Açık',entryDate:'Açılış Tarihi',entryTime:'Açılış Saati',
 exitDate:'Kapanış Tarihi',exitTime:'Kapanış Saati'
};
const reportLabels={...tradeLabels,id:'No',price:'Açılış Fiyatı',close:'Kapanış Fiyatı',change:'Yön Bazlı Değişim %',gross:'Kar/Zarar',grossBalance:'Bakiye Puan',grossTotal:'Getiri Puan',grossPercent:'Getiri %'};
const headerHints={
 quantity:'Miktar = birim adedi × kontrat çarpanı. TXT raporunda KontratSayisi olarak geçer.',
 change:'Giriş fiyatına göre işlem yönündeki değişim, komisyon hariç.',
 grossBalance:'Başlangıç sermayesi + birikimli brüt kâr/zarar (rapordaki Bakiye Puan).',
 grossTotal:'İlk işlemden bu satıra kadar toplam brüt kâr/zarar.',
 grossPercent:'Birikimli brüt kâr/zararın başlangıç sermayesine oranı.',
 mae:'İşlem boyunca en olumsuz yönlü fiyat değişimi.',
 mfe:'İşlem boyunca en olumlu yönlü fiyat değişimi.',
 minutes:'Saat, dakika ve saniye. Açık işlem için son değerleme anına kadar.'
};
const reportKeys='id side quantity first entryDate entryTime price last exitDate exitTime close raw change gross grossBalance grossTotal grossPercent open'.split(' ');
const defaultColumns='id side entry price exit close bars minutes change gross commission net netPercent mae mfe reason'.split(' ');
let historyColumns=defaultColumns.slice(),refreshHistory=null;
const columnWidths=new Map();
function columnChoices(){
 return Object.keys(tradeLabels).filter(k=>!k.endsWith('Date')&&!k.endsWith('Time')).map(k=>
  `<label><input name="historyColumn" value="${k}" type="checkbox" ${historyColumns.includes(k)?'checked':''} ${k==='id'?'disabled':''}>${tradeLabels[k]}</label>`).join('');
}
function parsePerformance(text){
 const lines=text.replace(/^\uFEFF/,'').split(/\r?\n/);
 const header=lines.findIndex(x=>/^\s*No\s*\|/.test(x));
 if(header<0||!lines[header].includes('Kapanış Fiyatı'))throw Error('Performans başlığı bulunamadı.');
 const rows=[];
 for(const line of lines.slice(header+1)){
  if(!/^\s*\d+\s*\|/.test(line))continue;
  const v=line.split('|').map(x=>x.trim());
  if(v.length<18||!v[17])continue;
  const numbers=v.slice(0,18).map(x=>Number(x.replace(',','.')));
  const [id,,quantity,first,,,price,last,,,close,raw,change,gross,grossBalance,grossTotal,grossPercent,open]=numbers;
  if(![id,quantity,first,price,last,close,raw,change,gross,grossBalance,grossTotal,grossPercent,open].every(Number.isFinite))throw Error('Geçersiz performans kaydı #'+v[0]);
  rows.push({id,side:v[1]==='A'?'Long':v[1]==='S'?'Short':v[1],quantity,first,price,last,close,raw,change,gross,grossBalance,grossTotal,grossPercent,open:!!open,
   entryDate:v[4],entryTime:v[5],exitDate:v[8],exitTime:v[9],entry:v[4].replaceAll('.','-')+'T'+v[5],exit:v[8].replaceAll('.','-')+'T'+v[9]});
 }
 return {rows,info:lines.slice(0,3)};
}
async function performanceFileView(token){
 $('heading').innerHTML='<h1>Performans New</h1><div class="hint">SingleTraderPerformans.txt · Güncel rapor dosyası</div>';
 view.innerHTML='<div class="empty">Performans dosyası okunuyor…</div>';
 try{
  const files=(await get('/catalog')).filter(f=>!f.archive&&/(^|[\\/])SingleTraderPerformans\.txt$/i.test(f.name));
  if(token!==epoch)return;
  if(!files.length)throw Error('outputs/logs içinde SingleTraderPerformans.txt bulunamadı.');
  const symbol=run?.metadata.GrafikSembol.split("'").pop();
  const selected=files.find(f=>symbol&&f.name.split(/[\\/]/).includes(symbol))??files[0];
  $('heading').insertAdjacentHTML('beforeend','<select id="reportPath" aria-label="Performans dosyası">'+files.map(f=>option(f.id,f.name)).join('')+'</select><div id="reportStamp" class="hint"></div>');
  const picker=$('reportPath');
  picker.value=selected.id;
  let serial=0;
  picker.onchange=async()=>{
   const n=++serial;
   refreshHistory=null;
   $('reportStamp').textContent='';
   view.innerHTML='<div class="empty">Performans dosyası okunuyor…</div>';
   try{
    const response=await fetch('/performance-file/'+picker.value);
    if(!response.ok)throw Error('Performans dosyası okunamadı.');
    const text=await response.text();
    if(token!==epoch||n!==serial)return;
    const {rows,info}=parsePerformance(text);
    $('reportStamp').textContent=info.join(' · ');
    const end=info[2]?.match(/\d{4}\.\d{2}\.\d{2} \d\d:\d\d:\d\d/g)?.at(-1)?.replaceAll('.','-').replace(' ','T');
    mountHistory(rows,true,end??rows.at(-1)?.exit);
   }catch(e){if(token===epoch&&n===serial)view.innerHTML='<div class="empty">'+esc(e.message)+'</div>'}
  };
  picker.onchange();
 }catch(e){if(token===epoch)view.innerHTML='<div class="empty">'+esc(e.message)+'</div>'}
}
async function historyView(token){
 const active=run;
 view.innerHTML='<div class="empty">İşlem Geçmişi hazırlanıyor…</div>';
 try{
  const rows=await (active.history??=get('/history/'+archive.value));
  if(token!==epoch)return;
  mountHistory(rows,false,run.daily.at(-1)?.End??rows.at(-1)?.exit);
 }catch(e){delete active.history;if(token===epoch)view.innerHTML='<div class="empty">'+esc(e.message)+'</div>'}
}
const tradeRanges={id:'İşlem ID',net:'Net K/Z',gross:'Brüt K/Z',commission:'Komisyon',quantity:'Miktar',price:'Giriş fiyatı',change:'Değişim %',bars:'Bar',minutes:'Süre (dk)',mae:'MAE %',mfe:'MFE %'};
function advancedFilters(rows,report){
 const ranges=Object.entries(tradeRanges).filter(([k])=>!report||['id','change','minutes'].includes(k));
 const limits=ranges.map(([k,title])=>`<label>${title}<span><input name="${k}Min" placeholder="Min" type="number" step="any" aria-label="${title} alt sınır"><input name="${k}Max" placeholder="Maks" type="number" step="any" aria-label="${title} üst sınır"></span></label>`).join('');
 const reasons=[...new Set(rows.filter(r=>!r.open).map(r=>r.reason).filter(Boolean))].sort();
 return `<details id="moreFilters"><summary>Gelişmiş Filtreler</summary><div class="filterGrid">${limits}
 <label>Giriş saati<span><input type="time" name="after" aria-label="İlk saat"><input type="time" name="before" aria-label="Son saat"></span></label>
 <label>Giriş günü<select name="weekday"><option value="">Tüm günler</option>${['Pazar','Pazartesi','Salı','Çarşamba','Perşembe','Cuma','Cumartesi'].map((v,i)=>option(i,v)).join('')}</select></label>
 ${report?'':`<label>Çıkış nedeni<select name="reason"><option value="">Tüm nedenler</option>${reasons.map(v=>option(v,v)).join('')}</select></label>
 <label><span><input type="checkbox" name="cost">Brütte kâr, nette zarar</span></label>`}
 </div></details>`;
}
function selectTrades(rows,f,report,last){
 let start='',end='';
 if(f.period==='custom'){
  start=f.from||'';
  end=f.to?f.to+'T23:59:59.9999999':'';
 }else if(f.period!=='all'){
  end=last;
  start=historyRange(end,f.period,Number(f.duration));
 }
 if(end&&start>end)throw Error('Başlangıç tarihi bitişten sonra olamaz.');
 const ranges=[];
 for(const [k,title] of Object.entries(tradeRanges)){
  const low=f[k+'Min'],high=f[k+'Max'];
  if(!low&&!high)continue;
  if(low&&high&&+low>+high)throw Error(title+' alt sınırı üst sınırı aşıyor.');
  ranges.push([k,low?+low:-Infinity,high?+high:Infinity]);
 }
 const search=f.search.trim().replace(/^#/,'');
 const pl=report?'gross':'net';
 let result=rows.filter(r=>{
  if((start&&r.entry<start)||(end&&r.entry>end))return false;
  if(search&&String(r.id)!==search&&!r.entry.startsWith(search))return false;
  if(f.side!=='all'&&r.side!==f.side)return false;
  if(f.result==='open'?!r.open:f.result!=='all'&&(r.open||Math.sign(r[pl])!==({win:1,loss:-1,flat:0})[f.result]))return false;
  if(f.reason&&(r.open||r.reason!==f.reason))return false;
  if(f.cost&&!(r.gross>0&&r.net<0))return false;
  if(f.weekday&&r.day!==+f.weekday)return false;
  if(f.after||f.before){
   const time=r.entry.slice(11,16);
   if(f.after&&f.before&&f.after>f.before?time<f.after&&time>f.before:(f.after&&time<f.after)||(f.before&&time>f.before))return false;
  }
  return ranges.every(([k,min,max])=>r[k]>=min&&r[k]<=max);
 });
 const limit=Number(f.limit);
 if(f.subset==='best'||f.subset==='worst'){
  const sign=f.subset==='best'?-1:1;
  result=result.filter(r=>!r.open).sort((a,b)=>sign*(a[pl]-b[pl])).slice(0,limit);
 }else if(f.subset==='first')result=result.slice(0,limit);
 else if(f.subset==='last')result=result.slice(-limit).reverse();
 else if(!report)result.reverse();
 return {result,start,end};
}
function tradeSummary(rows,report){
 let gross=0,net=0,fees=0,closed=0,wins=0,positive=0,negative=0;
 for(const r of rows){
  gross+=r.gross;
  if(!report){net+=r.net;fees+=r.commission}
  if(!r.open){
   closed++;
   const p=report?r.gross:r.net;
   if(p>0){wins++;positive+=p}else negative-=p;
  }
 }
 const box=(name,text,cls='')=>`<div><small>${name}</small><strong class="${cls}">${text}</strong></div>`;
 const basis=report?'Brüt':'Net';
 return box('İşlem',fmt(rows.length,0))+box('Kazanma · '+basis,closed?pct(100*wins/closed):'—')+
  box('Brüt K/Z',fmt(gross),tone(gross))+(report?'':box('Komisyon',fmt(fees))+box('Net K/Z',fmt(net),tone(net)))+
  box('Kâr Faktörü · '+basis,negative?fmt(positive/negative):positive?'∞':'—');
}
function durationText(minutes){
 const secs=Math.round(minutes*60);
 return [Math.floor(secs/3600),Math.floor(secs/60)%60,secs%60].map(n=>String(n).padStart(2,'0')).join(':');
}
const percentKeys=['raw','change','netPercent','mae','mfe','grossPercent'];
const signedKeys=[...percentKeys,'gross','net','netTotal','grossTotal'];
function cellValue(r,k,report){
 const x=r[k];
 if(k==='id')return '<button class="link">#'+esc(x)+'</button>';
 if(k==='side')return '<span class="side '+(x==='Long'?'up':x==='Short'?'down':'flat')+'">'+esc(x)+'</span>';
 if(k==='open')return x?'<span class="tag">Açık</span>':'Kapalı';
 if(k==='entry'||k==='exit')return k==='exit'&&r.open?'Açık':date(x,true);
 if(!report&&r.open&&['last','close','reason'].includes(k))return '—';
 if(k==='minutes')return durationText(x);
 if(['first','last','bars'].includes(k))return esc(x);
 if(typeof x!=='number')return esc(x);
 const value=fmt(Object.is(x,-0)?0:x)+(percentKeys.includes(k)?'%':'');
 return signedKeys.includes(k)?'<span class="'+tone(x)+'">'+value+'</span>':value;
}
function exportTrades(rows,keys,labels,report){
 const encode=x=>'"'+String(x??'').replaceAll('"','""')+'"';
 const lines=[keys.map(k=>encode(labels[k])).join(';')];
 for(const r of rows)lines.push(keys.map(k=>{
  if(!report&&r.open&&['exit','close','last','reason'].includes(k))return '""';
  const v=k==='minutes'?durationText(r[k]):k==='open'?Number(r[k]):r[k];
  return encode(typeof v==='string'&&/^\s*[=+@-]/.test(v)?"'"+v:v);
 }).join(';'));
 const url=URL.createObjectURL(new Blob(['\uFEFF',lines.join('\r\n'),'\r\n'],{type:'text/csv;charset=utf-8'}));
 const a=document.createElement('a');
 a.href=url;
 a.download=report?'SingleTraderPerformans-filtreli.csv':'IslemGecmisi-filtreli.csv';
 a.click();
 setTimeout(()=>URL.revokeObjectURL(url),1000);
}
function mountHistory(rows,report,last){
 for(const r of rows){
  const entry=new Date(r.entry.slice(0,19)+'Z');
  r.day=entry.getUTCDay();
  r.minutes=(Date.parse(r.exit.slice(0,19)+'Z')-entry.getTime())/60000;
 }
 const labels=report?reportLabels:tradeLabels;
 const basis=report?'brüt':'net';
 view.innerHTML=`<article class="historyPanel"><div class="row"><h2>${report?'SingleTraderPerformans.txt':'İşlem Geçmişi'}</h2>
 <div class="actions"><small id="rangeHint"></small>${report?'':'<button id="chooseColumns">Sütunlar</button>'}<button id="downloadRows">CSV İndir</button></div></div>
 <form id="filters"><div class="actions">
 <select name="period" aria-label="Giriş zamanı">${[['all','Tüm tarihler'],['custom','Tarih aralığı'],['hours','Son N Saat'],['days','Son N Gün'],['weeks','Son N Hafta'],['months','Son N Ay'],['years','Son N Yıl']].map(([k,v])=>option(k,v)).join('')}</select>
 <input name="duration" type="number" min="1" max="100000" value="1" required aria-label="Süre">
 <label>Başlangıç <input type="date" name="from"></label><label>Bitiş <input type="date" name="to"></label>
 <select name="subset" aria-label="İşlem sırası"><option value="all">Tüm işlemler</option><option value="first">İlk N İşlem</option><option value="last">Son N İşlem</option><option value="best">En iyi N · ${basis}</option><option value="worst">En kötü N · ${basis}</option></select>
 <input type="number" name="limit" min="1" max="2147483647" value="100" required aria-label="İşlem adedi">
 <input name="search" placeholder="İşlem no veya YYYY-AA-GG" aria-label="İşlem no veya tarih">
 <select name="side" aria-label="Yön"><option value="all">Tüm yönler</option><option>Long</option><option>Short</option></select>
 <select name="result" aria-label="Sonuç"><option value="all">Tüm sonuçlar</option><option value="win">Kâr</option><option value="loss">Zarar</option><option value="flat">Nötr</option><option value="open">Açık</option></select>
 <button type="submit">Ara</button><button type="reset">Temizle</button></div>${advancedFilters(rows,report)}</form>
 <div id="historyStats"></div><div id="tradeTools"></div>
 <div class="hint">${report?'TXT’deki kapanış alanları açık işlem için son değerlemeyi gösterir.':'İşlem numarası ayrıntıları, satıra çift tıklama OHLC grafiğini açar.'} Oranlar kapalı işlemlerden, tutarlar tüm seçimden hesaplanır.</div>
 <div class="row pager"><div class="actions"><select id="pageSize" aria-label="Sayfa boyutu">${[25,50,100,250,500].map(x=>option(x,x+' / sayfa')).join('')}</select><small id="rowCount"></small></div>
 <div class="actions"><button id="firstPage" title="İlk sayfa">«</button><button id="prev">← Önceki</button><span id="pageLabel"></span><button id="next">Sonraki →</button><button id="lastPage" title="Son sayfa">»</button>
 <form id="jump"><input type="number" min="1" aria-label="Sayfa numarası" required><button>Git</button></form></div></div>
 <div id="rows" class="scroll"></div></article>`;
 const form=$('filters'),fields=form.elements,host=$('rows'),size=$('pageSize'),jump=$('jump').elements[0];
 if(!report)mountTradeTools(archive.value,run.metrics.InitialCapital);
 size.value='50';
 let page=0,pages=0,matched=[],sortKey='',order=1,keys=[];
 function sync(){
  const period=fields.period.value;
  fields.duration.disabled=fields.duration.hidden=['all','custom'].includes(period);
  for(const input of [fields.from,fields.to])input.disabled=input.parentElement.hidden=period!=='custom';
  fields.limit.disabled=fields.limit.hidden=fields.subset.value==='all';
 }
 function apply(){
  sync();
  if(!form.reportValidity())return;
  try{
   const filters=Object.fromEntries(new FormData(form));
   const {result,start,end}=selectTrades(rows,filters,report,last);
   matched=result;
   if(!report)$('tradeTools').update(result);
   $('error').hidden=true;
   $('rangeHint').textContent=start||end?'Giriş · '+date(start,true)+' — '+date(end,true):'';
   sort();
   paint(0);
  }catch(e){fail(e)}
 }
 function sort(){
  if(!sortKey)return;
  matched.sort((a,b)=>{
   const x=a[sortKey],y=b[sortKey];
   return order*(typeof x==='string'?x.localeCompare(y,'tr'):x-y);
  });
 }
 function paint(n){
  const length=Number(size.value);
  pages=Math.ceil(matched.length/length);
  page=Math.max(0,Math.min(pages-1,n));
  const visible=matched.slice(page*length,(page+1)*length);
  keys=report?reportKeys:['id',...Object.keys(tradeLabels).filter(k=>k!=='id'&&historyColumns.includes(k))];
  $('historyStats').innerHTML=tradeSummary(matched,report);
  $('rowCount').textContent=fmt(matched.length,0)+' işlem';
  $('pageLabel').textContent=pageLabel(page,pages);
  $('firstPage').disabled=$('prev').disabled=page===0;
  $('lastPage').disabled=$('next').disabled=page+1>=pages;
  jump.value=page+1;jump.max=Math.max(1,pages);
  jump.disabled=$('downloadRows').disabled=!pages;
  const left=host.scrollLeft;
  const heads=keys.map(k=>`<th data-key="${k}" aria-sort="${k!==sortKey?'none':order>0?'ascending':'descending'}"><button>${labels[k]}${sortKey===k?order>0?' ↑':' ↓':''}</button><span class="grip"></span></th>`).join('');
  host.innerHTML=visible.length?`<table class="historyTable"><thead><tr>${heads}<th></th></tr></thead><tbody>${visible.map((r,i)=>`<tr data-id="${i}">${keys.map(k=>'<td>'+cellValue(r,k,report)+'</td>').join('')}<td class="tradeSpacer"></td></tr>`).join('')}</tbody></table>`:'<p class="empty">İşlem bulunamadı.</p>';
  for(const th of host.querySelectorAll('th[data-key]')){
   const k=th.dataset.key,key=report+'-'+k;
   if(headerHints[k])th.title=headerHints[k];
   const setWidth=w=>{th.style.minWidth=w+'px';th.style.width=w+'px';columnWidths.set(key,w)};
   if(columnWidths.has(key))setWidth(columnWidths.get(key));
   th.querySelector('button').onclick=()=>{
    order=sortKey===k?-order:1;sortKey=k;sort();paint(0);
   };
   const grip=th.querySelector('.grip');
   grip.onpointerdown=e=>{
    e.preventDefault();
    const x=e.clientX,w=th.offsetWidth;
    grip.setPointerCapture(e.pointerId);
    grip.onpointermove=ev=>setWidth(Math.max(54,w+ev.clientX-x));
    grip.onlostpointercapture=()=>grip.onpointermove=null;
   };
  }
  for(const tr of host.querySelectorAll('tr[data-id]')){
   const r=visible[tr.dataset.id];
   tr.onclick=async e=>{
    if(report){
     $('body').innerHTML='<h2>İşlem #'+r.id+'</h2>'+reportKeys.map(k=>pair(labels[k],cellValue(r,k,true))).join('');
     $('detail').showModal();
    }else if(e.target.closest('button')){
     const token=epoch;
     try{
      const data=await get('/trades/'+archive.value+'?page=0&side=all&result=all&search='+r.id);
      if(token===epoch&&data.rows.length)showTrade(data.rows[0]);
     }catch(err){if(token===epoch)fail(err)}
    }
   };
   if(!report)tr.ondblclick=e=>{if(!e.target.closest('button'))tradeChart(r)};
  }
  host.scrollTop=0;host.scrollLeft=left;
 }
 form.onsubmit=e=>{e.preventDefault();apply()};
 form.onchange=e=>{if(e.target.name!=='search')apply()};
 form.onreset=()=>setTimeout(()=>{if(form.isConnected){sortKey='';apply()}},0);
 size.onchange=()=>paint(0);
 $('firstPage').onclick=()=>paint(0);
 $('prev').onclick=()=>paint(page-1);
 $('next').onclick=()=>paint(page+1);
 $('lastPage').onclick=()=>paint(pages-1);
 $('jump').onsubmit=e=>{e.preventDefault();paint(Number(jump.value)-1)};
 $('downloadRows').onclick=()=>exportTrades(matched,keys,labels,report);
 if(!report)$('chooseColumns').onclick=()=>{$('columnPrefs').open=true;$('preferences').click();$('columnPrefs').scrollIntoView({block:'nearest'})};
 refreshHistory=()=>paint(page);
 apply();
}
async function tradeChart(r){
 const dialog=$('tradeChart'),area=$('tradePlot'),L=LightweightCharts;
 $('chartTitle').textContent='#'+r.id+' · '+r.side+' · '+date(r.entry,true)+' — '+date(r.exit,true);
 area.textContent='OHLC hazırlanıyor…';
 dialog.showModal();
 let chart;
 const request=new AbortController();
 dialog.onclose=()=>{request.abort();if(chart)chart.remove();area.replaceChildren()};
 try{
  const bars=await get('/ohlc/'+archive.value+'?first='+r.first+'&last='+r.last,request.signal);
  if(request.signal.aborted)return;
  area.replaceChildren();
  chart=L.createChart(area,{autoSize:true,layout:{background:{color:'#0c1420'},textColor:'#adbed2'},
   grid:{vertLines:{color:'#1c2939'},horzLines:{color:'#1c2939'}},timeScale:{timeVisible:true,secondsVisible:false,minBarSpacing:0.01}});
  const series=chart.addSeries(L.BarSeries,{upColor:'#5ce0bd',downColor:'#ff8293',lastValueVisible:false,priceLineVisible:false});
  series.setData(bars);
  const long=r.side==='Long';
  const marker=(index,up,text)=>({time:bars[index-bars[0].index].time,position:up?'belowBar':'aboveBar',shape:up?'arrowUp':'arrowDown',color:up?'#5ce0bd':'#ff8293',text});
  L.createSeriesMarkers(series,[marker(r.first,long,'Giriş '+fmt(r.price)),marker(r.last,!long,(r.open?'Son ':'Çıkış ')+fmt(r.close))]);
  chart.timeScale().fitContent();
 }catch(e){if(!request.signal.aborted)area.textContent=e.message}
}
