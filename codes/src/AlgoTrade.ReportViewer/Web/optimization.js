'use strict';
const $ = id => document.getElementById(id);
const multipleView=location.pathname==='/confirmed-multiple-optimization';
const confirmedView=multipleView||location.pathname==='/confirmed-optimization';
const optApi=multipleView?'/confirmed-multiple-opt':confirmedView?'/confirmed-opt':'/opt';
if(confirmedView){
 const title=multipleView?'Confirmed MultipleTrader Optimization Viewer':'Confirmed Optimization Viewer';
 document.title='AlgoTrade · '+title;
 document.querySelector('.brand small').textContent=title.toUpperCase();
 document.querySelector('aside .eyebrow').textContent=multipleView?'ÇOKLU TEYİT OPTİMİZASYONU':'TEYİT OPTİMİZASYONU';
}
const pages = ['Genel Bakış','Sonuçlar','Karşılaştırma','Getiri Eğrileri','HeatMap','Metrik Karşılaştırma','Koşum Bilgisi','Konsol','Parametre Kararlılığı'];
const icons = ['◫','≡','⇄','∿','▦','⠿','⚙','›_','±'];
const palette = ['#5ce0bd','#87b5ff','#ffbb70','#ff8293','#bb9dfa','#80d8ff','#f2df79','#ff97d1','#aada78','#dfac90'];
const esc = v => String(v ?? '').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const num = v => v==null || String(v).trim()==='' ? NaN : Number(v);
const nf = new Intl.NumberFormat('en-US',{useGrouping:false,maximumFractionDigits:4});
const fmt = v => Number.isFinite(num(v)) ? nf.format(num(v)) : esc(v || '—');
const option = (v,label=v) => '<option value="'+esc(v)+'">'+esc(label)+'</option>';
const pair = (k,v) => '<div class="pair"><span>'+esc(k)+'</span><strong>'+v+'</strong></div>';
const btn = (text,attr) => '<button '+attr+'>'+text+'</button>';
const empty = (title,note) => '<article class="empty"><h2>'+title+'</h2><p class="hint">'+note+'</p>'+btn('Sonuçlara geç','data-tab="1"')+'</article>';
const required = ['Number','Status'];
let tab=0, epoch=0, busy=false, offset=0, binary=0, id='', meta={}, fields=[], keys=[], parameters=[], rows=[], projected=null;
let sort=[], page=0, direction=-1, hasBinary=false, drag=-1, chart=null;
const chosen = new Map();
let allRows=[], totalCompleted=0, gate=null, filterTimer;
const operators={gt:(v,n)=>v>n,ge:(v,n)=>v>=n,lt:(v,n)=>v<n,le:(v,n)=>v<=n};
function matchesFilters(r){
 return !gate || completed(r)&&gate.every(({field,op,limit})=>{
  const v=num(val(r,field));
  return Number.isFinite(v)&&operators[op](v,limit);
 });
}
function includeRow(r){
 if(matchesFilters(r)){
  rows.push(r);
  if(completed(r))completedRows.push(r);
  if(r.console)terminal.push(r);
 }
}
const returnTypes={NetReturnPercent:'netPct',GrossReturnPercent:'grossPct',NetProfit:'net',GrossProfit:'gross'};
function applyReturnFilter(){
 clearTimeout(filterTimer);
 const conditions=[];
 for(const prefix of ['filter','commission']){
  const input=$(prefix+'Value'), enabled=$(prefix+'On').checked;
  const normalized=input.value.trim().replace(',','.');
  if(input.value!==normalized)input.value=normalized;
  const limit=num(normalized);
  input.setCustomValidity(enabled&&!Number.isFinite(limit)?'Geçerli bir sayı girin.':'');
  if(!input.reportValidity())return;
  if(enabled)conditions.push({field:prefix==='filter'?$('filterField').value:'Commission',op:$(prefix+'Op').value,limit});
 }
 const field=$('filterField').value;
 if($('filterOn').checked&&!gate?.some(c=>c.field===field)){
  $('curveType').value=returnTypes[field];
  if(tab===0&&(profits.includes(field)||hiddenMetrics.includes(field)||keys.includes(field)))$('metric').value=field;
 }
 gate=conditions.length?conditions:null;
 zoom=null;pinned=null;job++;layer=null;followed.clear();page=0;consolePage=-1;
 rows=[];completedRows=[];terminal=[];
 for(const r of allRows)includeRow(r);
 render();
}
$('filterField').onchange=()=>{$('filterOn').checked=true;applyReturnFilter();};
for(const prefix of ['filter','commission']){
 $(prefix+'On').onchange=applyReturnFilter;
 $(prefix+'Op').onchange=()=>{$(prefix+'On').checked=true;applyReturnFilter();};
 $(prefix+'Value').oninput=()=>{
  $(prefix+'On').checked=true;
  clearTimeout(filterTimer);
  filterTimer=setTimeout(applyReturnFilter,300);
 };
 $(prefix+'Value').onkeydown=e=>{if(e.key==='Enter')applyReturnFilter();};
}
$('positive').onclick=()=>{
 $('filterOn').checked=true;$('filterOp').value='gt';$('filterValue').value='0';
 applyReturnFilter();
};
$('unfilter').onclick=()=>{$('filterOn').checked=$('commissionOn').checked=false;applyReturnFilter();};
const visiblePicks=()=>[...chosen.keys()].filter(n=>!gate||rows.some(r=>number(r)===n));
let terminal=[], headings=[], consolePage=-1, legacy=false;
const profits=['NetProfit','GrossProfit'];
const shortcuts=[
 ['NetProfit','Net Profit'],['GrossProfit','Gross Profit'],['NetReturnPercent','Net %'],
 ['GrossReturnPercent','Gross %'],['NetScore','Score'],['Commission','Commission'],
 ['MaxDrawdown','MaxDD'],['MaxDrawdownPercent','MaxDD %'],['WinRate','Win %'],
 ['ProfitFactor','PF Net'],['GrossProfitFactor','PF Brüt'],['Trades','Trades']
];
let hiddenMetrics=[];
const metric = ()=>$('metric').value;
const val = (r,k)=>k==='NetProfit' ? r.net ?? r.values[keys.indexOf(k)] :
 k==='GrossProfit' ? r.gross ?? r.values[keys.indexOf(k)] :
 r.values[keys.indexOf(k)] ?? r.supplement?.[hiddenMetrics.indexOf(k)];
const number = r=>val(r,'Number');
const completed = r=>val(r,'Status')==='Completed';
const args = r=>parameters.map(k=>esc(k)+' = '+fmt(val(r,k))).join(' · ');
const link = r=>btn('#'+number(r),'class="link" data-detail="'+number(r)+'"');
const asObject = (names,values)=>Object.fromEntries(names.map((k,i)=>[k,values[i]]));
const isCurrent = ()=>$('run').value==='Current';
const updateNav = ()=>{
 $('nav').innerHTML=pages.map((p,i)=>btn('<span>'+icons[i]+'</span>'+p+(i===2 && chosen.size?' ('+visiblePicks().length+')':''),'data-tab="'+i+'" class="'+(tab===i?'active':'')+'"')).join('');
 $('title').textContent=pages[tab];
 $('tools').hidden=tab!==1;
 $('resultMetrics').hidden=tab!==1 || !rows.length;
 $('recentMode').hidden=tab!==0;
 $('tracking').hidden=tab!==3;
 $('metric').parentNode.hidden=tab>1 && !(tab===3 && ['all','best','ten'].includes($('follow').value));
 $('connection').innerHTML=$('live').checked?'<i></i> Canlı izleme':'Yerel kayıt';
};
async function fetchJson(url) {
 const res=await fetch(url,{cache:'no-store'});
 const data=await res.json();
 if(!res.ok) throw Error(data.error || 'Okuma başarısız.');
 return data;
}
async function catalog(){
 const before=$('run').value;
 const runs=await fetchJson(optApi+'/runs');
 $('run').innerHTML=runs.map(v=>option(v,v==='Current'?'Current · Son Tarama':v.replace('Archive/','').slice(0,22)+'…')).join('');
 if(runs.includes(before)) $('run').value=before;
}
let hasCurves=false, completedRows=[], job=0, layer=null;
const cache=new Map();
const curveNames={netPct:'Net Getiri %',grossPct:'Brüt Getiri %',net:'Net Getiri (TL)',gross:'Brüt Getiri (TL)'};
const followed=new Map();
function remember(n,d){
 cache.set(n,d);
 const limit=Math.max(64,Math.floor(16*1024*1024/(16*(meta.CurveSamples||512)+16)));
 while(cache.size>limit)cache.delete(cache.keys().next().value);
}
async function loadBatch(items,seq){
 const missing=items.filter(r=>!cache.has(number(r)));
 if(!missing.length)return;
 if(hasCurves){
  const q=new URLSearchParams({run:$('run').value,id,indexes:missing.map(r=>r.curveIndex).join(',')});
  const response=await fetch(optApi+'/curves?'+q,{cache:'no-store'});
  if(!response.ok)throw Error('Eğri kaydı okunamadı. Taramayı yenileyin.');
  const bytes=await response.arrayBuffer(), samples=meta.CurveSamples, stride=16+samples*16;
  if(seq!==epoch)return;
  if(bytes.byteLength!==stride*missing.length)throw Error('Örnek sayısı uyuşmuyor.');
  const view=new DataView(bytes);
  missing.forEach((r,i)=>{
   const at=i*stride,n=number(r);
   if(Number(view.getBigInt64(at,true))!==n)throw Error('Eğri ve aday numarası uyuşmuyor.');
   remember(n,{capital:view.getFloat64(at+8,true),net:new Float64Array(bytes,at+16,samples).slice(),
    gross:new Float64Array(bytes,at+16+samples*8,samples).slice()});
  });
 }else{
  for(const r of missing){
   const d=await fetchJson(url(r.at,r.binary,true));
   if(seq!==epoch)return;
   if(d.id!==id || d.rows[0]?.values[0]!==number(r))throw Error('Tarama değişti.');
   remember(number(r),{legacy:d.rows[0].analysis?.NetReturnPercentCurve});
  }
 }
}
// OptimizationStore.WriteCurves ve OPT1 aynı sıfır tabanlı barları kaydeder.
function curveCount(){
 return hasCurves&&meta.CurveSamples?meta.CurveSamples:Math.min(512,meta.Bars||512);
}
function lastBar(count=curveCount()){return (meta.Bars||count)-1;}
function sourceBar(i,count){
 return Math.floor(i*lastBar(count)/Math.max(1,count-1));
}
function sampleFraction(i,count){
 return sourceBar(i,count)/Math.max(1,lastBar(count));
}
// İki kayıt arasındaki kesir yalnızca çizgiye isabet kontrolü içindir.
function samplePosition(bar,count){
 const end=lastBar(count);
 if(count<=1||bar<=0)return 0;
 if(bar>=end)return count-1;
 const i=Math.floor(bar*(count-1)/end),left=sourceBar(i,count),right=sourceBar(i+1,count);
 return bar>=right?i+1:i+(bar-left)/(right-left);
}
function sampleAt(fraction,count=curveCount()){
 const bar=fraction*lastBar(count);
 const index=Math.round(samplePosition(bar,count)),source=sourceBar(index,count);
 const cursor=Math.round(bar);
 const label=cursor===source?'Bar '+source:'Bar '+cursor+' (örnek yok) · En yakın bar '+source;
 return {index,source,label};
}
function samplesFor(n,type){
 const item=cache.get(n);
 if(!item)return null;
 if(item.legacy)return type==='netPct'?item.legacy:null;
 const data=type.startsWith('gross')?item.gross:item.net;
 if(!data || !type.endsWith('Pct'))return data;
 return item.capital>0?data.map(x=>100*x/item.capital):null;
}
// Geçmiş çizgiler sabit boyutlu bir tuvalde birleşir. Yeni aday eski serileri tekrar okutmaz.
function addLayer(items,type){
 const batch=items.map(r=>samplesFor(number(r),type));
 let lo=layer.lo,hi=layer.hi;
 for(const a of batch)if(a?.length)for(const y of a){lo=Math.min(lo,y);hi=Math.max(hi,y);}
 if(hi===lo){lo--;hi++;}
 const w=1600,h=640;
 if(!layer.canvas || lo<layer.lo || hi>layer.hi){
  const canvas=document.createElement('canvas');canvas.width=w;canvas.height=h;
  const pad=(hi-lo)*.06;lo-=pad;hi+=pad;
  if(layer.canvas)canvas.getContext('2d').drawImage(layer.canvas,0,h*(hi-layer.hi)/(hi-lo),w,h*(layer.hi-layer.lo)/(hi-lo));
  resizeHits(w,h,lo,hi);
  Object.assign(layer,{canvas,lo,hi});
 }
 const ctx=layer.canvas.getContext('2d');ctx.strokeStyle='rgba(151,173,198,.13)';ctx.lineWidth=1.4;
 for(let k=0;k<batch.length;k++){
  const a=batch[k];
  if(!a?.length)continue;
  indexLine(a,layer.done+k,w,h);layer.count++;
  ctx.beginPath();
  for(let i=0;i<a.length;i++)ctx.lineTo(sampleFraction(i,a.length)*w,h*(hi-a[i])/(hi-lo));
  ctx.stroke();
 }
 layer.done+=items.length;
}
$('follow').onchange=$('curveType').onchange=()=>{job++;render();};
function reset(keep=false){
 closeNearby();
 zoom=null;infoDismissed=false;pinned=null;allRows=[];totalCompleted=0;completedRows=[];layer=null;cache.clear();job++;
 terminal=[];headings=[];consolePage=-1;legacy=false;
 epoch++; followed.clear(); busy=false; offset=binary=page=0; rows=[]; sort=[]; keys=[]; chart=null;
 if(!keep){
  $('follow').value='all';$('curveType').value='netPct';hasCurves=false;hasBinary=false;direction=-1;$('direction').textContent='En Yüksek ↓';
  metricComparison.reset();
  stability.reset();
  heat={size:0,labels:true,fixed:{}}; fields=[]; projected=null; parameters=[]; id=''; meta={}; chosen.clear();
  $('metric').replaceChildren(); $('min').value=$('max').value=$('status').value='';
 }
 $('visibleCount').textContent='';$('info').textContent=''; $('view').innerHTML='<article>Sonuçlar okunuyor…</article>';
 updateNav();
}
function url(at,bin,detail=false){
 const q=new URLSearchParams({run:$('run').value,offset:at,binary:bin,detail,previous:id});
 if(projected && !detail) q.set('columns',projected.join(','));
 return optApi+'/read?'+q;
}
function setup(data){
 keys=data.selected; fields=data.fields; parameters=data.parameters.filter(k=>keys.includes(k));
 heat.names=data.parameters; heat.ranges=data.meta.Ranges || data.ranges || {};
 const old=metric();
 hiddenMetrics=data.hidden || [];
 const options=[...new Set([...profits,...hiddenMetrics,...keys])].filter(k=>!['Number','Status','Message'].includes(k));
 $('metric').innerHTML=options.map(k=>option(k)).join('');
 $('metric').value=[old,'NetReturnPercent','NetProfit','NetScore',options[0]].find(k=>options.includes(k)) || '';
}
async function read(){
 if(busy) return;
 const seq=epoch;
 busy=true;
 try{
  let lastPaint=0;
  do{
   const d=await fetchJson(url(offset,binary));
   if(seq!==epoch) return;
   if((id && d.id!==id) || d.start!==offset){reset(); return read();}
   id=d.id; meta=d.meta; meta.OptimizationTo=d.plannedEnd; hasBinary=d.hasBinary;hasCurves=d.hasCurves;
   if(!keys.length && d.rows.length) setup(d);
   else if(d.rows.length && keys.some((k,i)=>d.selected[i]!==k)){
    const order=keys.map(k=>d.selected.indexOf(k));
    for(const r of d.rows)r.values=order.map(i=>r.values[i]);
   }
   legacy ||= !!d.legacy;
   for(const row of d.rows){
    if(completed(row))row.curveIndex=totalCompleted++;
    if(row.headings && (headings.length!==row.headings.length || row.headings.some((h,i)=>h!==headings[i])))headings=row.headings;
    if(row.console)row.headings=headings;
    includeRow(row);
   }
   allRows.push(...d.rows);
   const changed=offset!==d.offset;
   offset=d.offset; binary=d.binary;
   $('error').hidden=true;
   $('updated').textContent='Son kontrol '+new Date().toLocaleTimeString('tr-TR');
   if(!allRows.length || changed && (offset>=d.end || performance.now()-lastPaint>700)){
    if(chart?.dragging)chart.pendingPaint=true;
    else if(tab===4 && $('heatPlot')?.hasAttribute('data-moving'))heat.pending=true;
    else render(); lastPaint=performance.now();
   }
   if(!changed || offset>=d.end) break;
  }while(seq===epoch);
 }catch(e){
  if(seq===epoch){
   $('error').hidden=false; $('error').textContent=e.message;
   if(!allRows.length) $('view').innerHTML='<article>Tarama kaydı bekleniyor.</article>';
  }
 }finally{if(seq===epoch) busy=false;}
}
function compare(a,b,order){
 const x=num(a),y=num(b);
 if(Number.isFinite(x) || Number.isFinite(y)) return !Number.isFinite(x)?1:!Number.isFinite(y)?-1:order*(x-y);
 return order*String(a??'').localeCompare(String(b??''),'tr',{numeric:true});
}
function rank(){
 const k=metric();
 return rows.filter(r=>completed(r)&&Number.isFinite(num(val(r,k)))).sort((a,b)=>direction*(num(val(a,k))-num(val(b,k))));
}
function render(){
 if(nearby&&(!(tab===3||tab===0&&preview)||!completedRows.length))closeNearby();
 updateNav();
 const first=meta.FirstCombination || 1;
 const end=meta.OptimizationTo>0?meta.OptimizationTo:meta.TotalCombinations;
 const total=end?end-first+1:null;
 $('info').textContent=[meta.StrategyId,meta.StrategyVersion,meta.Symbol,meta.Period?'Periyot '+meta.Period:'',meta.Bars?fmt(meta.Bars)+' bar':'',id.slice(0,15)].filter(Boolean).join(' · ');
 const box=$('view'), scroll=box.querySelector('.scroll');
 const left=scroll?.scrollLeft || 0,top=scroll?.scrollTop || 0;
 chart=null;
 $('visibleCount').textContent=gate?fmt(completedRows.length)+' / '+fmt(totalCompleted)+' aday · Koşum sonu':'Filtre kapalı';
 $('positive').classList.toggle('focus',!!gate&&gate.some(c=>c.field!=='Commission'&&c.limit===0&&c.op==='gt'));
 if(!allRows.length) box.innerHTML='<article>İlk adayın kaydedilmesi bekleniyor.</article>';
 else if(!rows.length && tab!==6 && tab!==4 && tab!==0)box.innerHTML='<article>Filtreye uyan aday yok. Sınırı değiştirin veya Tümünü Göster’i seçin.</article>';
 else if(tab===0) overview(total);
 else if(tab===1) results();
 else if(tab===2) comparison();
 else if(tab===3) curves();
 else if(tab===4) heatMap();
 else if(tab===5)metricComparison.show();
 else if(tab===7)consoleView();
 else if(tab===8)stability.show();
 else settings();
 const next=box.querySelector('.scroll');
 if(next){next.scrollLeft=left; next.scrollTop=top;}
 if(tab===7 && consolePage<0){
  const last=box.querySelector('.terminal:last-child');
  if(last)last.scrollTop=last.scrollHeight;
 }
 if(chart) draw();
}
function consoleTable(items){
 if(!items.length)return '<p class="hint">Henüz konsol satırı yok.</p>';
 let html='', previous=null;
 for(const r of items){
  if(previous!==r.headings){
   if(previous)html+='</tbody></table></div>';
   html+='<div class="scroll terminal"><table><thead><tr>'+r.headings.map(h=>'<th>'+esc(h)+'</th>').join('')+'<th>Durum / Mesaj</th></tr></thead><tbody>';
   previous=r.headings;
  }
  const cells=r.console.split('\t');
  if(cells.length===1)cells.unshift(String(number(r)));
  html+='<tr>'+r.headings.map((h,i)=>'<td>'+(i===0?link(r):esc(cells[i]??'—'))+'</td>').join('')+
   '<td class="wrap">'+esc(r.note)+'</td></tr>';
 }
 return (legacy?'<p class="hint">Eski satırlar kayıtlı metriklerden oluşturuldu. Kaydedilmeyen süre ve bellek değerleri gösterilmez.</p>':'')+html+'</tbody></table></div>';
}
function consoleView(){
 const n=terminal.length, end=consolePage<0?n:Math.min(consolePage,n), start=Math.max(0,end-100);
 $('view').innerHTML='<article><div class="row"><h2>'+fmt(n)+' Konsol Satırı</h2><div class="actions">'+
 btn('‹ Önceki','data-stop="'+start+'" '+(!start?'disabled':''))+
 btn('Sonraki ›','data-stop="'+(end+100>=n?-1:end+100)+'" '+(end>=n?'disabled':''))+
 btn('Son satırı izle','data-stop="-1" '+(consolePage<0?'class="focus"':''))+
 '</div></div>'+consoleTable(terminal.slice(start,end))+'</article>';
}
$('recentMode').onchange=render;
let recentOrder='arrival';
function recentPanel(key,ranked){
 const isConsole=$('recentMode').value==='console';
 const ordered=recentOrder==='metric';
 const source=isConsole?terminal:rows;
 const items=ordered?(isConsole?ranked.filter(r=>r.console):ranked).slice(0,6):source.slice(-6).reverse();
 const configured=meta.Reference?.CustomFields;
 const custom=configured?.length?configured:[...(meta.ResultFields||[]),...(heat.names||[]),'Milliseconds'];
 const columns=[...new Set(confirmedView?['Number','Status',...custom]:
  ['Number','Status',...parameters,key,'NetProfit','MaxDrawdownPercent','Milliseconds'])]
  .filter(k=>keys.includes(k)||hiddenMetrics.includes(k)||profits.includes(k));
 const label='Seçili Metriğe Göre '+(direction<0?'↓':'↑');
 return '<article><div class="row"><h2>Son Kayıtlar</h2><div class="actions">'+
  '<select id="recentOrder" aria-label="Son Kayıtlar sıralaması"><option value="arrival">Geliş Sırası</option>'+
  '<option value="metric" '+(ordered?'selected':'')+'>'+label+'</option></select>'+
  btn('Tüm Sonuçlar →','class="link" data-tab="1"')+'</div></div>'+
  (ordered?'<p class="hint">'+esc(key)+' · '+(direction<0?'En yüksek':'En düşük')+' 6 sonuç</p>':'')+
  (isConsole?consoleTable(items):table(items,columns,false))+'</article>';
}
$('view').onchange=e=>{
 if(e.target.id==='showCurveInfo'){
  showCurveInfo=e.target.checked;
  infoDismissed=false;
  if(chart?.toggleInfo)chart.toggleInfo();
 }else if(e.target.id==='previewType'){
  $('curveType').value=e.target.value;
  render();
 }else if(e.target.id==='recentOrder'){
  recentOrder=e.target.value;
  render();
  $('recentOrder').focus({preventScroll:true});
 }
};
function quickMetrics(ok,key){
 const buttons=shortcuts.map(([k,label])=>{
  const enabled=ok.some(r=>Number.isFinite(num(val(r,k))));
  const hint=enabled?k:label+' için bu taramada sayısal değer yok';
  return btn(label,'data-metric="'+k+'" aria-pressed="'+(key===k)+'" title="'+hint+'"'+(enabled?'':' disabled'));
 });
 return '<div class="quickMetrics" role="group" aria-label="Hızlı metrik seçimi">'+buttons.join('')+'</div>';
}
let preview=false;
let showCurveInfo=true,infoDismissed=false;
function infoToggle(){
 return '<label class="infoToggle" title="Esc ile geçici olarak gizle"><input type="checkbox" id="showCurveInfo" '+(showCurveInfo?'checked':'')+'> Bilgi Kutusu</label>';
}
function overview(total){
 const ok=completedRows, skipped=allRows.filter(r=>val(r,'Status')==='Skipped').length;
 const ranked=rank(),best=ranked.slice(0,6), key=metric(), winner=best[0];
 const points=preview?[]:ok.filter(r=>Number.isFinite(num(val(r,key)))).map(r=>[number(r),num(val(r,key))]);
 const count=preview?ok.length:points.length;
 const badge=fmt(count)+' / '+fmt(totalCompleted)+' aday';
 const noMatches=gate&&!ok.length;
 const noPlot='<div class="noPlot">'+(noMatches?'Filtreye uyan aday yok.':'Bu metrik için çizilecek veri yok.')+'</div>';
 const percent=total?Math.min(100,100*allRows.length/total):0;
 const card=(name,value,sub)=>'<article><small>'+name+'</small><div class="value">'+value+'</div><small>'+sub+'</small></article>';
 $('view').innerHTML='<div class="kpis">'+
 card('Kaydedilen Aday',fmt(allRows.length)+(total?' / '+fmt(total):''),total?'<div class="meter"><b style="width:'+percent+'%"></b></div>':'Son aday #'+number(allRows.at(-1)))+
 card('Tamamlanan',fmt(totalCompleted),fmt(skipped)+' atlandı · '+fmt(allRows.length-totalCompleted-skipped)+' hata')+
 card(esc(key),winner?fmt(val(winner,key)):'—',winner?link(winner)+' · '+(direction<0?'En Yüksek':'En Düşük'):'Geçerli aday yok')+
 card('Ortalama Çalışma',ok.length&&keys.includes('Milliseconds')?fmt(Math.round(ok.reduce((s,r)=>s+num(val(r,'Milliseconds')),0)/ok.length))+' ms':'—',gate?'Filtrelenen adaylar':'Tamamlanan adaylar')+'</div>'+
 '<div class="grid"><article class="distribution"><div class="plotTabs">'+
 btn('Aday Dağılımı','data-preview="dots" aria-pressed="'+!preview+'"')+
 btn('Getiri Eğrileri','data-preview="curves" aria-pressed="'+preview+'"')+
 '<span class="plotCount">'+badge+'</span></div>'+quickMetrics(ok,key)+
 (preview?'<div class="previewOptions"><select id="previewType" aria-label="Getiri türü">'+Object.entries(curveNames).map(([k,v])=>option(k,v)).join('')+'</select><span id="curveCount"></span>'+infoToggle()+zoomControls()+btn('Büyüt ↗','data-tab="3"')+'</div><div id="previewPlot"></div>':
 '<p class="hint plotNote">'+esc(key)+' · Yatay eksen kombinasyon numarasıdır.</p>'+(points.length?plot():noPlot))+'</article>'+
 '<article><div class="row"><h2>Öne Çıkanlar</h2>'+btn('İlk 5’i seç','data-top="5"')+'</div>'+
 best.map(r=>pair('#'+number(r),fmt(val(r,key))+' &nbsp; '+btn('İncele','class="link" data-detail="'+number(r)+'"'))).join('')+
 (winner?'<p class="hint">'+args(winner)+'</p>':'<p class="hint">'+(gate&&!ok.length?'Filtreye uyan aday yok.':'Sayısal sonuç bekleniyor.')+'</p>')+'</article></div>'+
 recentPanel(key,ranked);
 if(preview){
  $('previewType').value=$('curveType').value||'netPct';
  if(noMatches)$('previewPlot').innerHTML=noPlot;
  else curves(true);
 }else if(points.length)chart={dots:true,series:[{name:key,points}]};
}
function table(items,cols,sortable){
 const head=cols.map(k=>{
  const pos=sort.findIndex(s=>s.k===k);
  return '<th '+(sortable?'draggable="true" data-key="'+keys.indexOf(k)+'"':'')+'>'+esc(k)+(sortable && pos>=0?(sort[pos].dir<0?' ↓':' ↑')+(pos+1):'')+'</th>';
 }).join('');
 const endHead=sortable?'<th class="tradeSpacer" aria-hidden="true"></th>':'';
 const endCell=sortable?'<td class="tradeSpacer" aria-hidden="true"></td>':'';
 const ref=confirmedView&&meta.Reference;
 function referenceValue(k){
  if(k==='Number')return 'Referans';
  if(k==='CoveragePercent'&&ref.Count>0)return fmt(100);
  return fmt(ref.Metrics[k]);
 }
 const baseline=ref?'<tr class="reference"><th colspan="2">Sanal</th>'+cols.map(k=>
  '<th>'+referenceValue(k)+'</th>').join('')+endHead+'</tr>':'';
 function cellClass(r,k){
  if(k==='Message')return 'wrap';
  if(k==='Status')return completed(r)?'up':val(r,k)==='Error'?'down':'muted';
  if(ref&&(k==='DeltaPnL'||k==='DeltaReturn'))return val(r,k)>0?'up':val(r,k)<0?'down':'';
  return '';
 }
 return '<div class="scroll"><table><thead><tr><th>Seç</th><th>Analiz</th>'+head+endHead+'</tr>'+baseline+'</thead><tbody>'+items.map(r=>{
  const n=number(r), on=chosen.has(n);
  return '<tr class="'+(on?'chosen':'')+'"><td><input type="checkbox" aria-label="Aday '+n+'" data-pick="'+n+'" '+(on?'checked':'')+'></td><td>'+(completed(r)?stability.button(n):'—')+'</td>'+
   cols.map(k=>'<td class="'+cellClass(r,k)+'">'+(k==='Number'?link(r):fmt(val(r,k)))+'</td>').join('')+endCell+'</tr>';
 }).join('')+'</tbody></table></div>';
}
function results(){
 const shortcutsHtml=quickMetrics(completedRows,metric());
 if($('resultMetrics').dataset.layout!==shortcutsHtml){
  $('resultMetrics').innerHTML=shortcutsHtml;
  $('resultMetrics').dataset.layout=shortcutsHtml;
 }
 const low=num($('min').value),high=num($('max').value),status=$('status').value;
 const filterKey=metric();
 let found=rows.filter(r=>(!status || val(r,'Status')===status) && (isNaN(low)||num(val(r,filterKey))>=low) && (isNaN(high)||num(val(r,filterKey))<=high));
 if(sort.length) found.sort((a,b)=>{
  for(const s of sort){const c=compare(val(a,s.k),val(b,s.k),s.dir); if(c) return c;}
  return number(a)-number(b);
 });
 const max=Math.max(1,Math.ceil(found.length/50));
 page=Math.min(Math.max(0,page),max-1);
 $('view').innerHTML='<article><div class="row"><h2>'+fmt(found.length)+' Aday</h2><div class="actions">'+btn('Karşılaştır ('+visiblePicks().length+')','data-tab="2"')+btn('Eğriler','data-tab="3"')+'</div></div>'+
 '<p class="hint">Sınırlar '+esc(metric())+' için uygulanır. Shift ile ek sıralama seç. Aday numarası ayrıntıyı açar.</p>'+
 table(found.slice(page*50,page*50+50),keys,true)+
 '<div class="pager"><span>Sayfa '+(page+1)+' / '+max+'</span><div>'+[['İlk',0],['‹',page-1],['›',page+1],['Son',max-1]].map(([t,n])=>btn(t,'data-page="'+n+'" '+(n===page||n<0||n>=max?'disabled':''))).join('')+'</div></div></article>';
}
function flatten(obj,path='',out={}){
 for(const [k,v] of Object.entries(obj || {})){
  if(k==='NetReturnPercentCurve') continue;
  if(v && typeof v==='object') flatten(v,path+k+'.',out);
  else out[path+k]=v;
 }
 return out;
}
let working=false;
const replays=new Map();
async function replay(n){
 const d=chosen.get(n);
 if(!d || working || !confirm('Aday #'+n+' güncel AppConfig ve yerel stratejiyle çalıştırılıp ayrı bir STB dosyasına kaydedilecek. Devam edilsin mi?'))return;
 const key=id+'-'+n;
 const query=new URLSearchParams({run:$('run').value,id,offset:d.at,number:n});
 working=true;render();
 try{
  const response=await fetch(optApi+'/replay?'+query,{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
  const data=await response.json();
  if(!response.ok)throw Error(data.error);
  replays.set(key,data.file);
 }catch(e){alert(e.message);}
 finally{working=false;render();}
}
function replayAction(n){
 const path=replays.get(id+'-'+n);
 if(path)return '<a href="/#'+encodeURIComponent(path)+'" target="_blank" rel="noopener">Raporu aç ↗</a>';
 return chosen.get(n).info.Status==='Completed'?btn(working?'Çalışıyor…':multipleView?'Teyitli hesap ↗':'SingleTrader ↗','data-replay="'+n+'" '+(working?'disabled':'')):'—';
}
function comparison(){
 const picks=visiblePicks();
 if(!picks.length){$('view').innerHTML=empty('Karşılaştırma',chosen.size?'Seçilen adaylar filtrenin dışında.':'Sonuçlar tablosundan en fazla sekiz aday seç.');return;}
 const entries=picks.map(n=>chosen.get(n));
 const names=[...new Set(entries.flatMap(d=>Object.keys(d.info)))];
 $('view').innerHTML='<article><div class="row"><h2>'+picks.length+' Aday · '+names.length+' Alan</h2><div class="actions">'+btn('Seçimi temizle','data-clear="1"')+btn('Getiri eğrileri →','data-tab="3"')+'</div></div>'+
 '<div class="scroll"><table><thead><tr><th>Alan</th>'+picks.map(n=>'<th>#'+n+' '+btn('×','data-remove="'+n+'"')+'</th>').join('')+'</tr></thead><tbody>'+
 '<tr><td>Parametre kararlılığı</td>'+picks.map(n=>'<td>'+stability.button(n)+'</td>').join('')+'</tr>'+
 '<tr><td>Yeniden Çalıştır</td>'+picks.map(n=>'<td>'+replayAction(n)+'</td>').join('')+'</tr>'+
 names.map(k=>'<tr><td>'+esc(k)+'</td>'+entries.map(d=>'<td class="wrap">'+fmt(d.info[k])+'</td>').join('')+'</tr>').join('')+'</tbody></table></div></article>';
}
let heat={};
function heatAxes(names){
 const axes=new Map();
 let total=1;
 for(const k of names){
  const r=heat.ranges[k];
  const count=r?.Values?.length || Math.floor((r?.Max-r?.Min)/r?.Step+1e-9)+1;
  if(!Number.isInteger(count)||count<1||count>100000)return observedAxes(names);
  const labels=r.Values?.map(v=>JSON.stringify(v)) ||
   Array.from({length:count},(_,i)=>String(+(r.Min+i*r.Step).toPrecision(14)));
  axes.set(k,labels);
  total*=count;
 }
 // Özel script aralıkları arşivdeki profilden farklı olabilir.
 if(total!==meta.TotalCombinations)return observedAxes(names);
 for(const row of allRows){
  let n=number(row)-1;
  for(let j=names.length-1;j>=0;j--){
   const k=names[j],a=axes.get(k),i=n%a.length,v=String(val(row,k));
   if(a[i]!==v && num(a[i])!==num(v))return observedAxes(names);
   a[i]=v;
   n=Math.floor(n/a.length);
  }
 }
 return axes;
}
function observedAxes(names){
 return new Map(names.map(k=>[k,[...new Set(allRows.map(r=>String(val(r,k))))].sort((a,b)=>num(a)-num(b)||a.localeCompare(b,'tr',{numeric:true}))]));
}
function heatMap(){
 const names=heat.names,box=$('view');
 if(names.length<2){
  box.innerHTML=empty('İki tarama parametresi gerekiyor','Bu taramada yalnızca bir parametre değişiyor.');
  return;
 }
 const axes=heatAxes(names);
 if(heat.scale&&heat.scale.key!==heat.key)heat.scale=null;
 const metrics=[...new Set(['NetReturnPercent',...shortcuts.map(s=>s[0]),...hiddenMetrics,...keys])]
  .filter(k=>!names.includes(k)&&!['Number','Status','Message'].includes(k)&&
   (keys.includes(k)||hiddenMetrics.includes(k)||profits.includes(k)));
 heat.x??=names[1];heat.y??=names[0];
 if(!metrics.includes(heat.key)){heat.key=metrics[0];heat.scale=null;}
 const {x,y,key}=heat, xs=axes.get(x),ys=axes.get(y);
 const extra=names.filter(k=>k!==x&&k!==y);
 const select=(label,id,values)=>'<label>'+esc(label)+' <select id="'+id+'">'+values.map(v=>option(v)).join('')+'</select></label>';
 box.innerHTML='<article class="heat"><div class="actions">'+select('X','hx',names)+select('Y','hy',names)+
  select('Renk','hkey',metrics)+extra.map((k,i)=>select(k,'fixed'+i,axes.get(k))).join('')+
  '<label class="toggle"><input id="hlabels" type="checkbox"> Değerler</label>'+
  '<label class="toggle"><input id="hauto" type="checkbox"> Otomatik renk ölçeği</label>'+
  '<button id="hminus">−</button><button id="hplus">+</button><button id="hfit">Sığdır</button></div>'+
  '<div id="heatMetrics"></div><div class="heatLegend" id="hlegend"></div><canvas id="heatPlot" aria-label="Parametre ısı haritası"></canvas>'+
  '<div id="hinfo" class="hint"></div></article>';
 for(const k of ['x','y','key']){
  const el=$('h'+k);el.value=heat[k];
  el.onchange=()=>{
   if(k!=='key'){
    const other=k==='x'?'y':'x';
    if(heat[other]===el.value)heat[other]=heat[k];
    heat.size=0;
   }
   if(k==="key")heat.scale=null;
   heat[k]=el.value;render();
  };
 }
 extra.forEach((k,i)=>{
  if(!axes.get(k).includes(heat.fixed[k]))heat.fixed[k]=axes.get(k)[0];
  const el=$('fixed'+i);el.value=heat.fixed[k];
  el.onchange=()=>{heat.fixed[k]=el.value;render();};
 });
 const visible=[];
 const cells=new Map(),indices=a=>new Map(a.map((v,i)=>[v,i])),ix=indices(xs),iy=indices(ys);
 let lo=Infinity,hi=-Infinity;
 for(const r of allRows){
  if(extra.some(k=>String(val(r,k))!==heat.fixed[k]))continue;
  const i=ix.get(String(val(r,x))),j=iy.get(String(val(r,y))),v=num(val(r,key));
  let state=val(r,'Status');
  if(completed(r)){
   if(!matchesFilters(r))state='Filtered';
   else {
    visible.push(r);
    if(!Number.isFinite(v))state='Missing';
    else {lo=Math.min(lo,v);hi=Math.max(hi,v);}
   }
  }
  cells.set(j*xs.length+i,{r,v,state});
 }
 $('heatMetrics').innerHTML=quickMetrics(visible,key);
 $('hauto').checked=!heat.scale;
 $('hauto').disabled=lo>hi&&!heat.scale;
 $('hauto').onchange=e=>{heat.scale=e.target.checked?null:{lo,hi,key};render();};
 if(heat.scale){lo=heat.scale.lo;hi=heat.scale.hi;}
 const lower=/drawdown|commission|milliseconds/i.test(key);
 const signed=!lower&&/profit$|return|score/i.test(key);
 const colors={Skipped:'#0b111a',Error:'#bd82fc',Filtered:'#354454',Missing:'#71879c',Pending:'#c2ced9'};
 const labels={Skipped:'Geçersiz',Error:'Hata',Filtered:'Filtre dışı',Missing:'Veri yok',Pending:'Kayıt yok'};
 function color(v){
  v=clamp(v,signed?Math.min(0,lo):lo,signed?Math.max(0,hi):hi);
  const t=hi===lo ? .5:(v-lo)/(hi-lo);
  const score=signed?(v<0?v/Math.max(-lo,0.000000001):v/(hi||1)):lower?1-2*t:2*t-1;
  const end=score<0?[226,76,92]:[25,188,143];
  return 'rgb('+[248,205,105].map((c,i)=>Math.round(c+(end[i]-c)*Math.abs(score))).join(',')+')';
 }
 $('hlegend').innerHTML='<strong>'+xs.length+' × '+ys.length+'</strong>'+
  (lo<=hi?fmt(lo)+'<span class="heatScale" style="background:linear-gradient(90deg,'+
   Array.from({length:21},(_,i)=>color(lo+(hi-lo)*i/20)).join(',')+')"></span>'+fmt(hi):'Sayısal sonuç bekleniyor')+
  Object.keys(colors).map(k=>'<span><i style="background:'+colors[k]+'"></i>'+labels[k]+'</span>').join('');
 const canvas=$('heatPlot'),ctx=canvas.getContext('2d'),left=68,top=29;
 let w,h,cw,ch,dragging;
 const hint='Tekerlekle yakınlaştırın · Sürükleyerek gezinin · Sol tıkla seçin · Sağ tıkla ayrıntıları açın';
 $('hinfo').textContent=hint;
 function paint(){
  w=canvas.clientWidth;h=canvas.clientHeight;
  const ratio=window.devicePixelRatio||1;
  canvas.width=w*ratio;canvas.height=h*ratio;ctx.scale(ratio,ratio);
  cw=Math.max(2,(w-left)/xs.length)* (heat.size||1);
  ch=Math.max(2,(h-top)/ys.length)* (heat.size||1);
  heat.left=clamp(heat.left||0,0,Math.max(0,xs.length*cw-w+left));
  heat.top=clamp(heat.top||0,0,Math.max(0,ys.length*ch-h+top));
  const a=Math.floor(heat.left/cw),b=Math.floor(heat.top/ch);
  ctx.textAlign='center';ctx.textBaseline='middle';ctx.font='11px system-ui';
  ctx.save();ctx.beginPath();ctx.rect(left,top,w-left,h-top);ctx.clip();
  for(let j=b;j<ys.length&&j*ch-heat.top<h-top;j++){
   for(let i=a;i<xs.length&&i*cw-heat.left<w-left;i++){
    const cell=cells.get(j*xs.length+i),u=left+i*cw-heat.left,v=top+j*ch-heat.top;
    ctx.fillStyle=colors[cell?.state||'Pending']||color(cell.v);
    ctx.fillRect(u,v,cw-1,ch-1);
    if(cell?.state==='Completed'&&heat.labels&&cw>=24&&ch>=13){
     ctx.fillStyle='#0a1520';ctx.fillText(cell.v.toFixed(cw>=55?2:0),u+cw/2,v+ch/2,cw-4);
    }
    if(cell&&chosen.has(number(cell.r))){
     ctx.strokeStyle='#fff';ctx.lineWidth=2;ctx.strokeRect(u+1,v+1,cw-3,ch-3);
    }
   }
  }
  ctx.restore();ctx.fillStyle='#bfcedc';
  for(let i=a;i<xs.length&&i*cw-heat.left<w-left;i+=Math.ceil(29/cw))
   ctx.fillText(xs[i],left+(i+.5)*cw-heat.left,14,Math.max(26,cw-2));
  for(let j=b;j<ys.length&&j*ch-heat.top<h-top;j+=Math.ceil(15/ch))
   ctx.fillText(ys[j],left/2,top+(j+.5)*ch-heat.top,left-5);
 }
 function magnify(factor,u=(w-left)/2,v=(h-top)/2){
  const old=heat.size||1;
  heat.size=clamp(old*factor,1,32);
  heat.left=(heat.left+u)*heat.size/old-u;heat.top=(heat.top+v)*heat.size/old-v;
  paint();
 }
 $('hlabels').checked=heat.labels;
 $('hlabels').onchange=e=>{heat.labels=e.target.checked;paint();};
 $('hfit').onclick=()=>{heat.size=heat.left=heat.top=0;paint();};
 $('hplus').onclick=()=>magnify(1.4);$('hminus').onclick=()=>magnify(1/1.4);
 canvas.onwheel=e=>{e.preventDefault();magnify(e.deltaY<0?1.2:1/1.2,e.offsetX-left,e.offsetY-top);};
 function hit(e){
  if(e.offsetX<left||e.offsetY<top)return;
  const i=Math.floor((e.offsetX-left+heat.left)/cw),j=Math.floor((e.offsetY-top+heat.top)/ch);
  if(i<xs.length&&j<ys.length)return {i,j,cell:cells.get(j*xs.length+i)};
 }
 canvas.onpointerdown=e=>{
  if(e.button===0){canvas.dataset.moving="1";canvas.setPointerCapture(e.pointerId);dragging={x:e.clientX,y:e.clientY,l:heat.left,t:heat.top};}
 };
 canvas.onpointermove=e=>{
  if(dragging){
   const dx=dragging.x-e.clientX,dy=dragging.y-e.clientY;
   if(Math.abs(dx)+Math.abs(dy)>3)dragging.moved=true;
   if(dragging.moved){heat.left=dragging.l+dx;heat.top=dragging.t+dy;paint();}
  }else{
   const p=hit(e),c=p?.cell;
   $('hinfo').innerHTML=!p?hint:esc(x+' = '+xs[p.i]+' · '+y+' = '+ys[p.j])+' · '+
    (!c?labels.Pending:'#'+number(c.r)+' · '+(labels[c.state]||esc(key)+' = '+fmt(c.v)+
     (key==='NetReturnPercent'?'':' · Net % '+fmt(val(c.r,'NetReturnPercent')))+
     (key==='MaxDrawdownPercent'?'':' · MaxDD % '+fmt(val(c.r,'MaxDrawdownPercent')))));
  }
 };
 canvas.onlostpointercapture=()=>{
  delete canvas.dataset.moving;dragging=null;
  if(heat.pending&&tab===4){heat.pending=false;render();}
 };
 canvas.onpointerup=e=>{
  const click=dragging&&!dragging.moved;dragging=null;
  const c=hit(e)?.cell;
  if(click&&c&&matchesFilters(c.r)){
   const n=number(c.r);
   if(chosen.delete(n))render();
   else if(chosen.size<8)pick([n]).catch(handleError);
   else $('hinfo').textContent='En fazla sekiz aday seçilebilir.';
  }
 };
 canvas.oncontextmenu=e=>{
  e.preventDefault();const c=hit(e)?.cell;
  if(c&&matchesFilters(c.r))pick([number(c.r)],true,2).catch(handleError);
 };
 paint();
}
function settings(){
 const info=flatten(meta);
 for(const k of ['Fingerprint','Files','Header','ResultFields','Ranges']) for(const name in info) if(name.startsWith(k)) delete info[name];
 $('view').innerHTML='<div class="halves"><article><h2>Tarama</h2>'+Object.entries(info).map(([k,v])=>pair(k,fmt(v))).join('')+
 '</article><article><h2>Kayıtlar</h2>'+pair('Kaynak',esc($('run').value))+pair('Optimization.stb',hasBinary?'Var':'Yok')+pair('ReturnCurves.bin',hasCurves?'Var':'Yok')+pair('Alan Sayısı',fields.length)+pair('Taranan Parametreler',parameters.map(esc).join('<br>'))+'</article></div>';
}
// Tek bir vurgu katmanı ile tabloyu yeniden çizmeden sütunu izle.
const columnGuide=document.createElement('div');
columnGuide.className='columnGuide';
$('view').addEventListener('mouseover',e=>{
 const cell=e.target.closest('.scroll td,.scroll th');
 if(!cell||cell.classList.contains('tradeSpacer')){columnGuide.remove();return;}
 const box=cell.closest('.scroll');
 if(columnGuide.parentNode!==box)box.append(columnGuide);
 const rect=cell.getBoundingClientRect();
 columnGuide.style.left=(rect.left-box.getBoundingClientRect().left-box.clientLeft+box.scrollLeft)+'px';
 columnGuide.style.width=rect.width+'px';
 columnGuide.style.height=cell.closest('table').offsetHeight+'px';
});
$('view').addEventListener('mouseleave',()=>columnGuide.remove());

function plot(large=false,curve=false){
 return '<div class="chart '+(large?'large':'')+'"><canvas id="plot"></canvas><canvas id="highlight" aria-hidden="true"></canvas><span id="guide" hidden></span><div id="tip" hidden></div><div id="zoomBox" hidden></div></div>'+(curve?'<div id="region" hidden></div>':'');
}
async function curves(compact=false){
 const mode=compact?'all':$('follow').value, type=$('curveType').value||'netPct', all=mode==='all';
 const seq=epoch, task=++job, box=$(compact?'previewPlot':'view');
 const valid=()=>seq===epoch && task===job && (compact?tab===0&&preview:tab===3);
 if(!hasCurves && (!hasBinary || type!=='netPct')){
  closeNearby();
  box.innerHTML=empty(curveNames[type],'Bu seri kaydedilmemiş. Yeni taramada SaveReturnCurves açık olmalı.');return;
 }
 const best=mode==='best'||mode==='ten'||all?rank().slice(0,mode==='ten'?10:5):[];
 const recent=completedRows.slice(-1);
 const manual=completedRows.filter(r=>chosen.has(number(r)));
 const targets=all?[...new Set([...best,...recent,...manual])]:mode==='recent'?completedRows.slice(-8):mode?best:manual;
 if(!targets.length && !(all && completedRows.length)){
  closeNearby();
  box.innerHTML=empty(curveNames[type],mode?'Geçerli sonuç bekleniyor.':'Sonuçlar tablosundan tamamlanan adayları seç.');return;
 }
 try{
  if(all){
   if(!layer || layer.type!==type)layer={type,done:0,count:0,lo:0,hi:0};
   while(layer.done<completedRows.length){
    const part=completedRows.slice(layer.done,layer.done+(hasCurves?64:8));
    if(layer.done===0 || completedRows.length-layer.done>64)
     box.innerHTML='<article>Eğriler çiziliyor · '+fmt(layer.done)+' / '+fmt(completedRows.length)+'</article>';
    await loadBatch(part,seq);
    if(!valid())return;
    addLayer(part,type);
    if(layer.done<completedRows.length)await new Promise(resolve=>setTimeout(resolve,0));
    if(!valid())return;
   }
  }
  await loadBatch(targets,seq);
  if(!valid())return;
  const series=[];
  followed.clear();
  for(const r of targets){
   const n=number(r), a=samplesFor(n,type);
   if(!a?.length)continue;
   const picked=all&&chosen.has(n), last=all&&recent[0]===r;
   const color=picked?'#52f6a6':last?'#ffcf58':palette[(series.length+(all?1:0))%palette.length];
   series.push({row:r,name:'#'+n+(picked?' · seçili':last?' · son':''),color,width:picked?3.2:last?2.6:1.8,
    points:Array.from(a,(y,i)=>[sourceBar(i,a.length),y])});
   if(followed.size<8)followed.set(n,{});
  }
  if(!series.length && !(all&&layer.count)){
   box.innerHTML=empty(curveNames[type],'Seçilen adaylarda getiri serisi bulunamadı.');return;
  }
  const action=all?btn('İlk 5’i karşılaştır','data-top="5"'):mode?btn(mode==='ten'?'İlk 8’i karşılaştır':'Bu grubu karşılaştır','data-group="1"'):btn('Karşılaştırma','data-tab="2"');
  const ref=confirmedView&&meta.Reference;
  const samples=ref&&(type.startsWith('gross')?ref.Gross:ref.Net);
  const factor=ref&&type.endsWith('Pct')?100/ref.Capital:1;
  const baseline=samples?.length&&Number.isFinite(factor)?{
   name:'Sanal referans',color:'#f2f5ff',width:2,points:samples.map((y,i)=>[sourceBar(i,samples.length),y*factor])
  }:null;
  if(compact){
   $('curveCount').textContent=fmt(layer.count)+' eğri · İlk 5 renkli';
   box.innerHTML=plot(false,true);
  }else box.innerHTML='<article><div class="row"><h2>'+curveNames[type]+'</h2><div class="actions">'+infoToggle()+zoomControls()+action+'</div></div>'+
   '<p class="hint">'+(all?fmt(layer.count)+' eğri · İlk 5 renkli · ':'')+'Bar indeksi · '+fmt(curveCount())+' örnek · Ara zirveler ve dipler görünmeyebilir. Tekerlekle yakınlaştır veya bir bölge seç. Tıkla: sabitle · Çift tıkla: incele · Esc: bırak.</p>'+
   '<div class="legend">'+(baseline?[baseline,...series]:series).map(s=>'<b style="color:'+s.color+'">'+s.name+'</b>').join('')+'</div>'+plot(true,true)+'</article>';
  chart={mode,type,series,baseline,background:all?layer:null};draw();
 }catch(e){if(valid())box.innerHTML='<article>'+esc(e.message)+'</article>';}
}
// Görünür eğrileri tek bir sabit boyutlu aday haritasında tut.
// Önbellekten düşen bir eğri seçildiğinde yalnızca o aday yeniden okunur.
function resizeHits(w,h,lo,hi){
 const hits=new Uint32Array(w*h);
 if(layer.hits){
  for(let y=0;y<h;y++){
   const value=layer.hi-y*(layer.hi-layer.lo)/h;
   const dest=Math.round((hi-value)*h/(hi-lo))*w;
   for(let x=0;x<w;x++){
    const index=layer.hits[y*w+x];
    if(index)hits[dest+x]=index;
   }
  }
 }
 layer.hits=hits;
}
function indexLine(a,index,w,h){
 const y=v=>Math.round(h*(layer.hi-v)/(layer.hi-layer.lo));
 let x0=0,y0=y(a[0]);
 for(let i=1;i<a.length;i++){
  const x1=Math.round(sampleFraction(i,a.length)*(w-1)),y1=y(a[i]);
  const steps=Math.max(1,x1-x0,Math.abs(y1-y0));
  for(let j=0;j<=steps;j++){
   layer.hits[Math.round(y0+(y1-y0)*j/steps)*w+Math.round(x0+(x1-x0)*j/steps)]=index+1;
  }
  x0=x1;y0=y1;
 }
}
let pinned=null;
// Fare hareketi yalnızca imleci taşır. Sıralama ilk seçilen barı izler.
function pinCurve(row,fraction){
 pinned={row,fraction,anchor:fraction,count:completedRows.length,type:chart?.type,mode:chart?.mode,range:zoom};
}
async function buildTrace(selection,current){
 const {type,background,series}=current;
 const source=background?completedRows.slice(0,selection.count):series.map(s=>s.row);
 const values=[],seq=epoch,size=hasCurves?64:8;
 for(let i=0;i<source.length;i+=size){
  const batch=source.slice(i,i+size);
  if(batch.some(r=>!cache.has(number(r))))await loadBatch(batch,seq);
  if(pinned!==selection||seq!==epoch)return [];
  for(const row of batch){
   const value=nearbyValue(row,type,selection.anchor);
   if(Number.isFinite(value))values.push({row,value});
  }
 }
 values.sort((a,b)=>b.value-a.value||number(a.row)-number(b.row));
 return values.map(item=>item.row);
}
async function stepCurve(direction){
 const selection=pinned;
 try{
  selection.order??=buildTrace(selection,chart);
  const order=await selection.order;
  if(selection!==pinned||!chart?.trace)return;
  const index=order.indexOf(selection.row);
  if(index<0)return;
  let next=index+direction;
  while(order[next]&&!chart.background&&!chart.series.some(s=>s.row===order[next]))next+=direction;
  if(order[next]){
   selection.row=order[next];
   selection.fraction=selection.anchor;
   chart.trace();
  }
 }catch(e){
  if(pinned===selection){selection.order=null;handleError(e);}
 }
}
function openRunPicker(){
 const input=$('curveNumber');
 $('curveMessage').textContent='';
 input.value=pinned?String(number(pinned.row)):'';
 $('curvePicker').showModal();
 input.focus();input.select();
}
$('curveCancel').onclick=()=>$('curvePicker').close();
$('curveForm').onsubmit=e=>{
 e.preventDefault();
 const text=$('curveNumber').value.trim().replace(/^#/,'');
 const n=Number(text),row=allRows.find(r=>number(r)===n);
 let message='';
 if(!/^\d+$/.test(text)||!Number.isSafeInteger(n)||n<1)message='Geçerli bir koşum numarası girin.';
 else if(!row)message='Bu taramada henüz böyle bir kayıt yok.';
 else if(!completed(row))message='Koşum '+val(row,'Status')+' durumunda. Getiri eğrisi yok.';
 else if(!matchesFilters(row))message='Koşum etkin filtrelerin dışında.';
 if(message){$('curveMessage').textContent=message;return;}
 $('curvePicker').close();
 const needsAll=tab===3&&$('follow').value!=='all'&&!chart?.series.some(s=>s.row===row);
 if(needsAll)$('follow').value='all';
 pinCurve(row,.5);
 infoDismissed=false;
 if(needsAll||!chart?.trace||zoom){zoom=null;render();}
 else chart.trace();
};

let zoom=null;
function zoomControls(){
 const button=(op,name,text)=>btn(text,'data-zoom="'+op+'" title="'+name+'" aria-label="'+name+'"');
 return '<span class="zoomControls"><button id="toggleNearby" aria-pressed="'+!!nearby+'" title="Taşınabilir koşum paneli">Panel</button><button id="pickCurve" title="Koşum numarasıyla seç · ↑ ↓ ile gezin" aria-label="Koşum numarasıyla seç">#</button>'+button('in','Yakınlaştır','+')+button('out','Uzaklaştır','−')+button('reset','Tam grafiğe dön','Sıfırla')+'</span>';
}
const clamp=(v,min,max)=>Math.max(min,Math.min(max,v));
function windowBounds(min,max,a,b,center,factor,minimum){
 const size=Math.min(max-min,Math.max(minimum,(b-a)*factor));
 const start=clamp(center-size*(center-a)/(b-a),min,max-size);
 return [start,start+size];
}
function bindZoom(canvas,current,full,area,margin,w,h,clear){
 const {left,right,lo,hi}=area, width=w-margin-28,height=h-44;
 const point=(x,y)=>[left+(right-left)*(x-margin)/width,hi-(hi-lo)*(y-12)/height];
 const inside=(x,y)=>x>=margin&&x<=w-28&&y>=12&&y<=h-32;
 const minX=Math.max(1,(full.right-full.left)/Math.min(64,Math.max(1,curveCount()-1)));
 const minY=(full.hi-full.lo)/64;
 function change(x,y){
  zoom=x[1]-x[0]>=full.right-full.left-1e-7&&y[1]-y[0]>=(full.hi-full.lo)*.999999?null:
   {left:x[0],right:x[1],lo:y[0],hi:y[1],type:current.type,mode:current.mode};
  draw();
 }
 current.zoom=(op,x=margin+width/2,y=12+height/2)=>{
  if(op==='reset'){zoom=null;draw();return;}
  const [bar,value]=point(x,y),factor=op==='in'?1/1.4:1.4;
  change(windowBounds(full.left,full.right,left,right,bar,factor,minX),
         windowBounds(full.lo,full.hi,lo,hi,value,factor,minY));
 };
 let origin=null;
 const rect=$('zoomBox');
 current.cancelDrag=()=>{origin=null;current.dragging=false;rect.hidden=true;if(current.pendingPaint&&current===chart){current.pendingPaint=false;setTimeout(render,0);}};
 canvas.onwheel=e=>{
  if(!e.ctrlKey&&inside(e.offsetX,e.offsetY)&&e.deltaY){
   e.preventDefault();
   if(!origin)current.zoom(e.deltaY<0?'in':'out',e.offsetX,e.offsetY);
  }
 };
 canvas.onpointerdown=e=>{
  canvas.skipClick=false;
  if(e.button!==0||!inside(e.offsetX,e.offsetY))return;
  origin=[e.offsetX,e.offsetY];current.dragging=true;
  canvas.setPointerCapture(e.pointerId);
 };
 canvas.onpointermove=e=>{
  if(!origin)return;
  const [a,b]=origin,x=clamp(e.offsetX,margin,w-28),y=clamp(e.offsetY,12,h-32);
  if(Math.abs(x-a)<8){rect.hidden=true;return;}
  clear();rect.hidden=false;
  const horizontal=Math.abs(y-b)<8;
  Object.assign(rect.style,{left:Math.min(a,x)+'px',top:(horizontal?12:Math.min(b,y))+'px',
   width:Math.abs(x-a)+'px',height:(horizontal?height:Math.abs(y-b))+'px'});
 };
 canvas.onpointercancel=canvas.onlostpointercapture=current.cancelDrag;
 canvas.onpointerup=e=>{
  if(!origin)return;
  const [a,b]=origin,x=clamp(e.offsetX,margin,w-28),y=clamp(e.offsetY,12,h-32);
  current.cancelDrag();
  if(Math.abs(x-a)<8)return;
  canvas.skipClick=true;setTimeout(()=>{canvas.skipClick=false;},0);
  const [l,upper]=point(Math.min(x,a),Math.min(y,b)),[r,lower]=point(Math.max(x,a),Math.max(y,b));
  change(windowBounds(full.left,full.right,l,r,(l+r)/2,1,minX),Math.abs(y-b)<8?[lo,hi]:
         windowBounds(full.lo,full.hi,lower,upper,(lower+upper)/2,1,minY));
 };
}
function sampleRange(range,count){
 return [range.left,range.right].map(x=>Math.round(samplePosition(x,count)));
}
function segment(a,range){
 const [first,last]=sampleRange(range,a.length);
 let low=Infinity,high=-Infinity;
 for(let i=first;i<=last;i++){low=Math.min(low,a[i]);high=Math.max(high,a[i]);}
 return {delta:a[last]-a[first],spread:high-low,low,high};
}
function regionalSummary(current,area){
 const box=$('region');
 box.hidden=!zoom;
 if(!zoom)return;
 const selected=zoom,seq=epoch,unit=current.type.endsWith('Pct')?' yp':' TL';
 const list=current.background?completedRows:current.series.map(s=>s.row);
 const start=selected.scanned||0;
 const state=selected.summary||{count:0};
 const mark=()=>current===chart&&selected===zoom&&seq===epoch;
 function paint(){
  if(!mark())return;
  const item=(title,d,field)=>d?btn(title+' #'+d.n+' · '+fmt(d[field])+unit,'data-region="'+d.n+'" title="Eğriyi sabitle"'):'';
  const count=curveCount(),[first,last]=sampleRange(area,count);
  box.innerHTML='<span>Örnek barlar '+sourceBar(first,count)+'–'+sourceBar(last,count)+' · '+state.count+' aday</span>'+
   item('↑',state.up,'delta')+item('En dar aralık',state.flat,'spread')+item('↓',state.down,'delta');
 }
 async function scan(){
  for(let i=start;i<list.length;i+=64){
   const batch=list.slice(i,i+64);
   if(batch.some(r=>!cache.has(number(r))))await loadBatch(batch,seq);
   if(!mark())return;
   for(const row of batch){
    const n=number(row),a=samplesFor(n,current.type);
    if(!a?.length)continue;
    const s=segment(a,area);
    if(s.high<area.lo||s.low>area.hi)continue;
    state.count++;
    if(s.delta>0&&(!state.up||s.delta>state.up.delta))state.up={n,...s};
    if(s.delta<0&&(!state.down||s.delta<state.down.delta))state.down={n,...s};
    if(!state.flat||s.spread<state.flat.spread)state.flat={n,...s};
   }
   if(current.background){selected.scanned=i+batch.length;selected.summary=state;}
  }
  paint();
 }
 box.textContent='Bölge hesaplanıyor…';
 clearTimeout(current.scanTimer);
 current.scanTimer=setTimeout(()=>{if(mark())scan().catch(e=>{if(mark())box.textContent=e.message;});},140);
}
// Sağ tıklanan andaki görünümü koru. Canlı kayıt okuması arka planda sürer.
let nearby=null,panelPosition=null;
function placePanel(panel,left,top){
 const x=clamp(left,4,Math.max(4,window.innerWidth-panel.offsetWidth-4));
 const y=clamp(top,4,Math.max(4,window.innerHeight-panel.offsetHeight-4));
 panel.style.left=x+'px';panel.style.top=y+'px';
}
function makeMovable(panel,canvas,x){
 const bar=panel.querySelector('.nearHandle'),rect=canvas.getBoundingClientRect();
 const initial=panelPosition||{x:x>canvas.clientWidth/2?rect.left+8:rect.left+rect.width-panel.offsetWidth-8,y:rect.top+8};
 placePanel(panel,initial.x,initial.y);
 let drag=null;
 bar.onpointerdown=e=>{
  if(e.button!==0)return;
  const r=panel.getBoundingClientRect();
  drag={id:e.pointerId,x:e.clientX-r.left,y:e.clientY-r.top};
  bar.setPointerCapture(e.pointerId);
  e.preventDefault();
 };
 bar.onpointermove=e=>{
  if(drag&&e.pointerId===drag.id){
   placePanel(panel,e.clientX-drag.x,e.clientY-drag.y);
   panelPosition={x:parseFloat(panel.style.left),y:parseFloat(panel.style.top)};
  }
 };
 bar.onpointerup=bar.onpointercancel=bar.onlostpointercapture=()=>{drag=null;};
}
function updatePanelButton(){
 const b=$('toggleNearby');
 if(b)b.setAttribute('aria-pressed',String(!!nearby));
}
function closeNearby(){
 if(!nearby)return;
 const state=nearby;
 nearby=null;
 state.panel.remove();
 updatePanelButton();
 state.restore();

}
function nearbyValue(row,type,fraction,hitTest=false){
 const item=cache.get(number(row));
 if(!item)return NaN;
 const a=item.legacy||(type.startsWith('gross')?item.gross:item.net);
 if(!a?.length)return NaN;
 const pos=samplePosition(fraction*lastBar(a.length),a.length),i=Math.floor(pos);
 const value=hitTest?a[i]+(pos-i)*((a[i+1]??a[i])-a[i]):a[Math.round(pos)];
 return !item.legacy&&type.endsWith('Pct')?value*100/item.capital:value;
}
function openNearby(canvas,current,x,y,fraction,level,bind){
 if(nearby){
  nearby.locate(fraction,level);bind();return;
 }
 const panel=document.createElement('div');
 panel.className='nearbyPanel';
 panel.setAttribute('role','dialog');
 panel.setAttribute('aria-label','Koşumları incele');
 panel.innerHTML='<div class="nearHandle" title="Taşımak için sürükle">⠿ &nbsp; Koşumlar</div><div class="nearTabs"><button data-pane="both">Birlikte</button><button data-pane="list">Yakındakiler</button><button data-pane="detail">Detay</button><button class="nearClose" aria-label="Kapat">×</button></div>'+
  '<form class="nearFind"><input aria-label="Koşum numarası" placeholder="Koşum no." inputmode="numeric"><button>Seç</button><button type="button" data-step="-1" aria-label="Üst eğri">↑</button><button type="button" data-step="1" aria-label="Alt eğri">↓</button></form>'+
  '<small class="nearMessage" role="status"></small>'+
  '<div class="nearStatus"></div><div class="nearRows"></div>'+
  '<div class="nearInfo"><small>Bir eğriye tıkla veya koşum numarası gir.</small></div>';
 document.body.append(panel);
 const state=nearby={panel,version:0};
 makeMovable(panel,canvas,x);updatePanelButton();
 const search=panel.querySelector('input'),list=panel.querySelector('.nearRows'),status=panel.querySelector('.nearStatus');
 const info=panel.querySelector('.nearInfo'),message=panel.querySelector('.nearMessage');
 let visible=[],found=[],shown=0,scanned=0,lastScale='';
 state.locate=(position,value)=>{
  fraction=position;level=value;lastScale='';search.value='';message.textContent='';
 };
 function pane(name){
  panel.dataset.pane=name;
  for(const b of panel.querySelectorAll('[data-pane]'))b.setAttribute('aria-pressed',String(b.dataset.pane===name));
  if(name!=='list'&&pinned)state.show(pinned.row,pinned.fraction);
 }
 function appendPage(){
  const batch=visible.slice(shown,shown+50);
  list.insertAdjacentHTML('beforeend',batch.map(({row,value},i)=>
   '<button type="button" data-near="'+(shown+i)+'" aria-pressed="'+(pinned?.row===row)+'"><b>#'+number(row)+'</b><strong>'+fmt(value)+(state.chart.type.endsWith('Pct')?'%':' TL')+'</strong>'+
   '<small>'+args(row)+'</small></button>').join(''));
  shown+=batch.length;
 }
 function refresh(reset=false){
  const top=reset?0:list.scrollTop,limit=reset?50:Math.max(50,shown);
  const term=search.value.trim().replace(/^#/,'');
  visible=term?found.filter(d=>String(number(d.row)).includes(term)):found;
  status.textContent=sampleAt(fraction).label+' · '+curveNames[state.chart.type]+' · '+visible.length+' / '+found.length+' yakın';
  shown=0;list.textContent='';
  do{appendPage();}while(shown<limit&&shown<visible.length);
  if(!visible.length)list.textContent=term?'Yakında eşleşme yok. Seç ile tüm adaylarda ara.':'Bu noktaya yakın eğri yok.';
  list.scrollTop=top;
 }
 state.details=(row,html,sample)=>{
  if(pinned?.row!==row)return;
  info.innerHTML='<div class="nearSummary"><strong>Koşum #'+number(row)+'</strong><small>↑ ↓ · Esc</small>'+html+'<div class="nearSample">'+esc(sample)+'</div></div>';
  for(const b of list.querySelectorAll('[data-near]'))b.setAttribute('aria-pressed',String(visible[+b.dataset.near]?.row===row));
 };
 state.update=async(current,canvas,Y,show,restore)=>{
  Object.assign(state,{chart:current,show,restore});
  if(state.lastType!==current.type||state.source!==completedRows){
   if(state.lastType&&state.lastType!==current.type)level=nearbyValue(pinned?.row||current.series[0]?.row||completedRows[0],current.type,fraction);
   if(!Number.isFinite(level))level=0;
   state.lastType=current.type;state.source=completedRows;lastScale='';
   if(!pinned)info.textContent='Bir eğriye tıkla veya koşum numarası gir.';
  }
  const version=++state.version,seq=epoch;
  const items=current.background?completedRows:current.series.map(s=>s.row);
  const scale=[Y(0),Y(1),current.type].join('|');
  if(!current.background||lastScale!==scale){scanned=0;found=[];lastScale=scale;}
  if(!scanned)status.textContent='Eğriler taranıyor…';
  const size=hasCurves?64:8;
  try{
   while(scanned<items.length){
    const batch=items.slice(scanned,scanned+size);
    if(batch.some(r=>!cache.has(number(r))))await loadBatch(batch,seq);
    if(state!==nearby||version!==state.version||seq!==epoch)return;
    for(const row of batch){
     const value=nearbyValue(row,current.type,fraction),distance=Math.abs(Y(value)-Y(level));
     if(distance<=12)found.push({row,value,distance});
    }
    scanned+=batch.length;
   }
   found.sort((a,b)=>a.distance-b.distance||number(a.row)-number(b.row));
   refresh();
  }catch(e){if(state===nearby)status.textContent=e.message;}
 };
 function select(row){
  if(!row||!chart?.trace)return;
  message.textContent='';
  pinCurve(row,fraction);infoDismissed=false;
  if(panel.dataset.pane==='list')pane('both');
  chart.trace();
 }
 for(const b of panel.querySelectorAll('[data-pane]'))b.onclick=()=>pane(b.dataset.pane);
 for(const b of panel.querySelectorAll('[data-step]'))b.onclick=()=>state.step(+b.dataset.step);
 state.step=direction=>{
  if(!pinned)select(visible[0]?.row);
  else if(chart?.trace)stepCurve(direction);
 };
 panel.querySelector('.nearClose').onclick=()=>closeNearby();
 panel.querySelector('form').onsubmit=e=>{
  e.preventDefault();
  const n=Number(search.value.trim().replace(/^#/,''));
  const row=allRows.find(r=>number(r)===n);
  if(!row)message.textContent='Koşum bulunamadı.';
  else if(!completed(row))message.textContent='Eğri yok · '+val(row,'Status');
  else if(!matchesFilters(row))message.textContent='Koşum etkin filtrelerin dışında.';
  else{
   search.value='';refresh(true);search.blur();
   if(!chart?.background&&!chart?.series.some(s=>s.row===row)){
    $('follow').value='all';pinCurve(row,fraction);render();
   }else select(row);
  }
 };
 search.oninput=()=>{message.textContent='';refresh(true);};
 list.onscroll=()=>{if(shown<visible.length&&list.scrollHeight-list.scrollTop-list.clientHeight<100)appendPage();};
 list.onmouseover=e=>{
  const b=e.target.closest('[data-near]');
  if(b&&visible[+b.dataset.near])state.show(visible[+b.dataset.near].row,fraction);
 };
 list.onmouseleave=()=>{if(pinned)state.show(pinned.row,pinned.fraction);};
 list.onclick=e=>{
  const b=e.target.closest('[data-near]');
  if(b)select(visible[+b.dataset.near]?.row);
 };
 state.reveal=()=>{if(panel.dataset.pane==='list')pane('both');};
 bind();
 pane('both');
}
function inspectChart(canvas,w,h,scale,X,Y,full,area,margin){
 const current=chart, {type,series,background:bg}=current;
 const overlay=$('highlight'), tip=$('tip'),guide=$('guide');
 overlay.width=w*scale;overlay.height=h*scale;
 const ctx=overlay.getContext('2d');ctx.scale(scale,scale);
 const start=X(full.left),width=X(full.right)-start;
 ctx.beginPath();ctx.rect(margin,12,w-margin-28,h-44);ctx.clip();
 bindZoom(canvas,current,full,area,margin,w,h,()=>{cancelAnimationFrame(frame);clear();});
 regionalSummary(current,area);
 let active=null, points=null, ticket=0,frame=0,details='';
 const valid=()=>current===chart && canvas===$('plot') && current.unlock===unlock;
 function unlock(){
  current.cancelDrag();cancelAnimationFrame(frame);
  infoDismissed=canvas.matches(':hover');
  pinned=null;clear();
  $('pickCurve').textContent='#';
 }
 function nearest(x,y){
  const fraction=Math.max(0,Math.min(1,(x-start)/width));
  let distance=10,match=null;
  // Renkli çizgiler aynı noktada çakışırsa önceliklidir.
  for(const s of series){
   const p=s.points,pos=samplePosition(fraction*lastBar(p.length),p.length),i=Math.floor(pos);
   const v=p[i][1]+(pos-i)*((p[i+1]||p[i])[1]-p[i][1]);
   const d=Math.abs(y-Y(v));
   if(d<distance){match=s.row;distance=d;}
  }
  if(current.precise){
   for(const row of completedRows){
    const d=Math.abs(y-Y(nearbyValue(row,type,fraction,true)));
    if(d+.1<distance){distance=d;match=row;}
   }
  }
  if(bg&&!current.precise){
   const cols=bg.canvas.width,rows=bg.canvas.height,top=Y(bg.hi),unit=(Y(bg.lo)-top)/rows;
   const col=Math.round(fraction*(cols-1)),row=Math.round((y-top)/unit);
   const dy=Math.ceil(distance/unit),dx=Math.ceil(2*cols/width);
   for(let i=Math.max(0,row-dy);i<=Math.min(rows-1,row+dy);i++){
    for(let j=Math.max(0,col-dx);j<=Math.min(cols-1,col+dx);j++){
     const k=bg.hits[i*cols+j];
     if(!k)continue;
     const d=Math.hypot((j-col)*width/cols,top+i*unit-y);
     if(d+.5<distance){distance=d;match=completedRows[k-1];}
    }
   }
  }
  return match;
 }
 function clear(){
  ticket++;active=points=null;ctx.clearRect(0,0,w,h);
  tip.hidden=guide.hidden=true;canvas.style.opacity='';
 }
 function display(row,fraction){
  const n=number(row);
  if(active!==row){
   clear();
   const values=samplesFor(n,type);
   if(!values?.length)return;
   active=row;points=values;
   canvas.style.opacity='.45';
   ctx.strokeStyle='#66ffe0';ctx.lineWidth=2.5;ctx.beginPath();
   for(let i=0;i<points.length;i++)ctx.lineTo(X(sourceBar(i,points.length)),Y(points[i]));
   ctx.stroke();
   const field=(k,suffix='')=>{
    const v=num(val(row,k));
    return Number.isFinite(v)?fmt(v)+suffix:'—';
   };
   const line=(label,value)=>'<span>'+label+'</span><b>'+value+'</b>';
   details=
    '<div class="inspectParams">'+args(row)+'</div>'+
    line('Net Getiri',field('NetProfit',' TL')+' · '+field('NetReturnPercent','%'))+
    line('Brüt Getiri',field('GrossProfit',' TL')+' · '+field('GrossReturnPercent','%'))+
    line('MaxDD',field('MaxDrawdownPercent','%'))+line('PF Net',field('ProfitFactor'))+
    line('Win %',field('WinRate','%'))+line('İşlem Sayısı',field('Trades'))+
    line('Komisyon',field('Commission',' TL'))+
    (zoom?line('Bölge değişimi',fmt(segment(points,area).delta)+(type.endsWith('Pct')?' yp':' TL')):'');
   tip.innerHTML='<strong>Koşum #'+n+'</strong><small id="lockState"></small>'+details+'<div id="sampleValue"></div>';
  }
  const {index:i,source,label}=sampleAt(fraction,points.length),x=X(source);
  if(pinned?.row===row)$('pickCurve').textContent='#'+n;
  $('lockState').textContent=pinned?'↑ ↓ · Esc':'Tıkla · Sabitle';
  $('sampleValue').textContent=label+' · '+curveNames[type]+'  '+fmt(points[i]);
  guide.style.left=clamp(x,margin,w-28)+'px';guide.hidden=false;
  if(nearby)nearby.details(row,details,$('sampleValue').textContent);
  tip.hidden=!!nearby||!showCurveInfo||infoDismissed;
  if(!tip.hidden)tip.style.left=(x>w/2?8:Math.max(8,w-tip.offsetWidth-8))+'px';
 }
 async function show(row,fraction){
  const token=++ticket;
  if(row!==active&&!cache.has(number(row))){
   try{await loadBatch([row],epoch);}
   catch(e){if(valid()&&token===ticket)clear();return;}
  }
  if(valid()&&ticket===token)display(row,fraction);
 }
 function move(x,y,lock){
  if(!valid())return;
  if(x<margin||x>w-28||y<12||y>h-32){if(!pinned)clear();return;}
  const fraction=(x-start)/width;
  const row=!lock&&pinned?pinned.row:nearest(x,y);
  if(!row){if(!pinned)clear();return;}
  if(lock){
   pinCurve(row,fraction);
   if(nearby)nearby.reveal();
  }
  if(pinned)pinned.fraction=fraction;
  show(row,fraction);
 }
 canvas.onmousemove=e=>{
  if(current.dragging||nearby)return;
  cancelAnimationFrame(frame);
  const {offsetX:x,offsetY:y}=e;
  frame=requestAnimationFrame(()=>move(x,y,false));
 };
 canvas.onmouseleave=()=>{
  if(nearby)return;
  cancelAnimationFrame(frame);
  infoDismissed=false;
  if(!pinned)clear();
 };
 canvas.onclick=e=>{if(canvas.skipClick)return;cancelAnimationFrame(frame);infoDismissed=false;move(e.offsetX,e.offsetY,true);};
 canvas.ondblclick=e=>{
  if(canvas.skipClick||e.offsetX<margin||e.offsetX>w-28||e.offsetY<12||e.offsetY>h-32)return;
  const row=nearest(e.offsetX,e.offsetY);
  if(row)pick([number(row)],true,2).catch(handleError);
 };
 canvas.oncontextmenu=async e=>{
  const x=e.offsetX,y=e.offsetY;
  if(!valid()||x<margin||x>w-28||y<12||y>h-32)return;
  e.preventDefault();
  cancelAnimationFrame(frame);
  clear();
  const fraction=clamp((x-start)/width,0,1);
  guide.style.left=clamp(X(sampleAt(fraction).source),margin,w-28)+'px';guide.hidden=false;
  const row=nearest(x,y);
  if(row&&!cache.has(number(row))){
   const token=++ticket;
   try{await loadBatch([row],epoch);}
   catch(error){if(valid()&&token===ticket)handleError(error);return;}
   if(!valid()||token!==ticket)return;
  }
  const level=row?nearbyValue(row,type,fraction):area.hi-(y-12)*(area.hi-area.lo)/(h-44);
  openNearby(canvas,current,x,y,fraction,level,bindPanel);
 };
 function bindPanel(){
  nearby.update(current,canvas,Y,show,()=>{
   clear();
   if(pinned&&valid())show(pinned.row,pinned.fraction);
  });
 }
 current.openPanel=()=>{
  const fraction=pinned?.fraction??((area.left+area.right)/2-full.left)/(full.right-full.left);
  const row=pinned?.row||series[0]?.row||completedRows[0];
  if(!row)return;
  if(!pinned)pinCurve(row,fraction);
  const level=nearbyValue(row,type,fraction);
  openNearby(canvas,current,0,0,fraction,level,bindPanel);
  show(row,fraction);
 };
 current.unlock=unlock;
 current.trace=()=>{
  cancelAnimationFrame(frame);
  infoDismissed=false;
  show(pinned.row,pinned.fraction);
 };
 current.pin=n=>{
  const row=completedRows.find(r=>number(r)===n);
  if(row){
   const fraction=((area.left+area.right)/2-full.left)/(full.right-full.left);
   pinCurve(row,fraction);infoDismissed=false;show(row,fraction);
  }
 };
 current.toggleInfo=()=>{
  tip.hidden=true;
  if(showCurveInfo&&pinned)show(pinned.row,pinned.fraction);
 };
 $('pickCurve').textContent='#';
 if(nearby){
  bindPanel();
  if(pinned&&pinned.count!==completedRows.length){
   pinned={...pinned,count:completedRows.length,order:null};
  }
 }
 if(pinned){
  if(pinned.type!==type||pinned.mode!==current.mode||pinned.range!==zoom){
   const anchor=clamp(pinned.anchor,(area.left-full.left)/(full.right-full.left),(area.right-full.left)/(full.right-full.left));
   pinned={...pinned,type,mode:current.mode,range:zoom,anchor,order:null};
  }
  pinned.fraction=clamp(pinned.fraction,(area.left-full.left)/(full.right-full.left),(area.right-full.left)/(full.right-full.left));
  if(bg?completedRows.includes(pinned.row):series.some(s=>s.row===pinned.row))show(pinned.row,pinned.fraction);
  else{
   pinned=null;
   if(nearby)nearby.panel.querySelector('.nearInfo').textContent='Seçili koşum artık görüntülenen grupta yok.';
  }
 }
}
document.addEventListener('keydown',e=>{
 if($('curvePicker').open||$('chooser').open)return;
 if((e.key==='ArrowUp'||e.key==='ArrowDown')&&(pinned||nearby)&&chart?.trace&&!chart.dragging&&
    !e.altKey&&!e.ctrlKey&&!e.metaKey&&!e.shiftKey&&!e.target.closest('input,select,textarea,[contenteditable]')){
  e.preventDefault();
  const direction=e.key==='ArrowUp'?-1:1;
  if(nearby)nearby.step(direction);else stepCurve(direction);
 }else if(e.key==='Escape'){
  if(nearby){e.preventDefault();closeNearby();return;}
  pinned=null;
  if(chart?.unlock)chart.unlock();
 }
});
window.addEventListener('resize',()=>{
 if(nearby){
  const panel=nearby.panel;
  placePanel(panel,parseFloat(panel.style.left),parseFloat(panel.style.top));
 }
});
function draw(){
 const canvas=$('plot');
 if(!canvas || !chart) return;
 const w=canvas.clientWidth,h=canvas.clientHeight, scale=window.devicePixelRatio||1;
 canvas.width=w*scale; canvas.height=h*scale;
 const ctx=canvas.getContext('2d');ctx.scale(scale,scale);
 let lo=Infinity,hi=-Infinity,left=Infinity,right=-Infinity;
 const plotted=chart.baseline?[...chart.series,chart.baseline]:chart.series;
 for(const s of plotted) for(const [x,y] of s.points){
  lo=Math.min(lo,y);hi=Math.max(hi,y);left=Math.min(left,x);right=Math.max(right,x);
 }
 const bg=chart.background;
 if(bg){lo=Math.min(lo,bg.lo);hi=Math.max(hi,bg.hi);left=0;right=lastBar();}
 if(!isFinite(lo)) return;
 const pad=(hi-lo || Math.abs(hi)||1)*.08;
 lo-=pad;hi+=pad;
 if(left===right){if(chart.dots)left--;right++;}
 const full={left,right,lo,hi};
 if(!chart.dots&&zoom){
  if(zoom.type!==chart.type||zoom.mode!==chart.mode)zoom=null;
  else ({left,right,lo,hi}=zoom);
 }
 ctx.font='12px Segoe UI';ctx.fillStyle='#adbed2';ctx.strokeStyle='#253040';ctx.textAlign='right';
 const margin=Math.min(w*.4,Math.max(60,ctx.measureText(fmt(lo)).width+12,ctx.measureText(fmt(hi)).width+12));
 const X=x=>margin+(w-margin-28)*(x-left)/(right-left),Y=y=>12+(h-44)*(hi-y)/(hi-lo);
 for(let j=0;j<=5;j++){
  const v=lo+(hi-lo)*j/5, y=Y(v);
  ctx.fillText(fmt(v),margin-8,y+4);ctx.beginPath();ctx.moveTo(margin,y);ctx.lineTo(w-28,y);ctx.stroke();
 }
 ctx.textAlign='center';
 const ticks=Math.max(1,Math.floor(Math.min(right-left,(w-margin)/90)));
 for(let j=0;j<=ticks;j++){
  const n=Math.round(left+(right-left)*j/ticks);
  if(chart.dots||n<=lastBar())ctx.fillText(chart.dots?fmt(n):String(n),X(n),h-9);
 }
 ctx.save();ctx.beginPath();ctx.rect(margin,12,w-margin-28,h-44);ctx.clip();
 if(bg){
  // Yakında, bellekteki eğrilerin yalnızca görünür kesitini örneklerden çiz.
  chart.precise=!!zoom&&completedRows.length<=cache.size&&completedRows.every(r=>cache.has(number(r)));
  if(chart.precise){
   ctx.strokeStyle='rgba(151,173,198,.18)';ctx.lineWidth=1;
   for(const row of completedRows){
    const item=cache.get(number(row));
    const a=item.legacy||(chart.type.startsWith('gross')?item.gross:item.net);
    if(!a?.length)continue;
    const factor=!item.legacy&&chart.type.endsWith('Pct')?100/item.capital:1;
    const first=Math.floor(samplePosition(left,a.length)),last=Math.ceil(samplePosition(right,a.length));
    ctx.beginPath();
    for(let i=first;i<=last;i++)ctx.lineTo(X(sourceBar(i,a.length)),Y(a[i]*factor));
    ctx.stroke();
   }
  }else ctx.drawImage(bg.canvas,X(full.left),Y(bg.hi),X(full.right)-X(full.left),Y(bg.lo)-Y(bg.hi));
 }
 plotted.forEach((s,i)=>{
  if(s===chart.baseline)ctx.setLineDash([6,4]);
  ctx.strokeStyle=ctx.fillStyle=s.color||palette[i];ctx.lineWidth=s.width||1.8;ctx.beginPath();
  for(const [x,y] of s.points){
   if(chart.dots||s.points.length===1){if(s.points.length>3000)ctx.fillRect(X(x),Y(y),2,2);else{ctx.moveTo(X(x)+3,Y(y));ctx.arc(X(x),Y(y),3,0,Math.PI*2);}}
   else ctx.lineTo(X(x),Y(y));
  }
  if(chart.dots||s.points.length===1)ctx.fill();else ctx.stroke();
 });
 ctx.restore();
 if(!chart.dots){
  $('tip').className='inspectTip';
  $('tip').hidden=$('guide').hidden=true;
  canvas.style.opacity='';
  inspectChart(canvas,w,h,scale,X,Y,full,{left,right,lo,hi},margin);
  return;
 }
 const guide=$('guide'),tip=$('tip');
 const hide=()=>{guide.hidden=tip.hidden=true;};
 hide();
 canvas.onmousemove=e=>{
  const x=e.offsetX;
  if(x<margin||x>w-28||e.offsetY<12||e.offsetY>h-32){hide();return;}
  let label='',n;
  for(const s of chart.series){
   const p=s.points;
   if(!p.length)continue;
   let a=0,b=p.length-1;
   while(a<b){const m=(a+b)>>1;if(X(p[m][0])<x)a=m+1;else b=m;}
   if(a && Math.abs(X(p[a-1][0])-x)<Math.abs(X(p[a][0])-x))a--;
   n=p[a][0];label+='\n'+s.name+'  '+nf.format(p[a][1]);
  }
  if(n===undefined){hide();return;}
  guide.style.left=Math.round(X(n))+'px';
  guide.hidden=false;
  tip.textContent=(chart.dots?'Aday #':'Bar ')+n+label;tip.hidden=false;
  tip.style.left=(x>w/2?8:Math.max(8,w-tip.offsetWidth-8))+'px';
 };
 canvas.onmouseleave=hide;
}
async function pick(numbers,replace=false,next=tab){
 const seq=epoch;
 const list=numbers.map(n=>rows.find(r=>number(r)===n)).filter(Boolean);
 const results=await Promise.all(list.map(async r=>{
  const data=await fetchJson(url(r.at,r.binary,true));
  const item=data.rows[0];
  if(data.id!==id || !item || item.values[0]!==number(r)) throw Error('Tarama değişti. Yenileyin.');
  const info={...asObject(data.selected,item.values),...flatten(item.analysis)};
  return [number(r),{at:r.at,info,curve:item.analysis?.NetReturnPercentCurve}];
 }));
 if(seq!==epoch)return;
 if(replace)chosen.clear();
 for(const [n,d] of results)if(chosen.size<8)chosen.set(n,d);
 if(next===2)$('follow').value='';
 tab=next;render();
}
function handleError(e){$('error').textContent=e.message;$('error').hidden=false;render();}
document.addEventListener('click',e=>{
 const b=e.target.closest('button,th[data-key],input[data-pick]');
 if(!b)return;
 const d=b.dataset;
 if(d.stable){stability.select(+d.stable);tab=8;render();return;}
 if(b.id==='toggleNearby'){
  if(nearby)closeNearby();else if(chart?.openPanel)chart.openPanel();
  return;
 }
 if(b.id==='pickCurve'){openRunPicker();return;}
 if(d.zoom){if(chart?.zoom)chart.zoom(d.zoom);return;}
 if(d.region){if(chart?.pin)chart.pin(+d.region);return;}
 if(d.metric){
  const selector=$(tab===4?'hkey':'metric');
  selector.value=d.metric;
  selector.onchange();
  $(tab===1?'resultMetrics':'view').querySelector('[data-metric="'+d.metric+'"]')?.focus({preventScroll:true});
  return;
 }
 if(d.preview||d.tab!=null)infoDismissed=false;
 if(d.preview){
  preview=d.preview==='curves';
  job++;
 }else if(d.tab!=null){if(tab===0&&preview&&+d.tab===3)$('follow').value='all';if((tab===1||tab===2) && +d.tab===3 && visiblePicks().length)$('follow').value='';tab=+d.tab;}
 else if(d.stop!=null)consolePage=+d.stop;
 else if(d.page!=null)page=+d.page;
 else if(d.key!=null){
  const k=keys[+d.key], old=sort.find(s=>s.k===k);
  sort=e.shiftKey?sort.filter(s=>s.k!==k):[];
  sort.push({k,dir:old?-old.dir:-1});page=0;
 }else if(d.replay)return replay(+d.replay);
 else if(d.detail)return pick([+d.detail],true,2).catch(handleError);
 else if(d.group){$('follow').value='';return pick([...followed.keys()],true,2).catch(handleError);}
 else if(d.top)return pick(rank().slice(0,5).map(number),true,2).catch(handleError);
 else if(d.pick && b.checked){
  if(chosen.size>=8){b.checked=false;return handleError(Error('En fazla sekiz aday seçilebilir.'));}
  return pick([+d.pick]).catch(handleError);
 }else if(d.pick||d.remove)chosen.delete(+(d.pick||d.remove));
 else if(d.clear)chosen.clear();
 else return;
 render();
 if(d.page!=null || d.stop!=null && consolePage>=0){const s=document.querySelector('.scroll');if(s)s.scrollTop=0;}
});
$('view').ondragstart=e=>{drag=Number(e.target.dataset.key);};
$('view').ondragover=e=>e.preventDefault();
$('view').ondrop=e=>{
 e.preventDefault();
 const dest=Number(e.target.dataset.key);
 if(!Number.isInteger(dest)||!Number.isInteger(drag)||drag<0)return;
 const order=keys.map((_,i)=>i);
 order.splice(dest,0,...order.splice(drag,1));
 for(const r of allRows)r.values=order.map(i=>r.values[i]);
 keys=order.map(i=>keys[i]);projected=keys.map(k=>fields.indexOf(k));drag=-1;render();
};
$('columns').onclick=()=>{
 $('search').value='';
 const all=[...keys,...fields.filter(k=>!keys.includes(k))];
 $('choices').innerHTML=all.map(k=>'<label><input type="checkbox" value="'+fields.indexOf(k)+'" '+(keys.includes(k)?'checked ':'')+(required.includes(k)?'disabled':'')+'> '+esc(k)+'</label>').join('');
 $('chooser').showModal();
};
$('search').oninput=()=>{for(const l of $('choices').children)l.hidden=!l.textContent.toLowerCase().includes($('search').value.toLowerCase());};
$('cancel').onclick=()=>$('chooser').close();
$('apply').onclick=()=>{
 const list=[...$('choices').querySelectorAll(':checked')].map(x=>+x.value);
 if(list.length>40||list.length<3){alert('3 ile 40 arasında sütun seç.');return;}
 projected=list;$('chooser').close();reset(true);read();
};
function updateRanking(){
 $('direction').textContent=direction<0?'En Yüksek ↓':'En Düşük ↑';
 page=0;
 if(tab===1)sort=[{k:metric(),dir:direction}];
 render();
}
$('metric').onchange=()=>{
 direction=['MaxDrawdown','MaxDrawdownPercent','GrossMaxDrawdownPercent'].includes(metric())?1:-1;
 updateRanking();
};
$('direction').onclick=()=>{direction*=-1;updateRanking();};
for(const k of ['status','min','max']) $(k).oninput=()=>{page=0;render();};
$('reset').onclick=()=>{sort=[];page=0;$('min').value=$('max').value=$('status').value='';render();};
$('run').onchange=()=>{$('live').disabled=!isCurrent();$('live').checked=isCurrent();reset();read();};
$('live').onchange=()=>{updateNav();if($('live').checked)read();};
$('refresh').onclick=async()=>{try{await catalog();reset();await read();}catch(e){handleError(e);}};
window.onresize=()=>{if(tab===4||tab===5)render();else draw();};
reset();
catalog().then(read).catch(handleError);
setInterval(()=>{if($('live').checked && !document.hidden)read();},2000);
