'use strict';
const $=id=>document.getElementById(id), view=$('view'), archive=$('archive');
const pages=[
 ['Genel bakış','M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z'],
 ['İşlem geçmişi','M4 4h16v16H4z M4 9h16M4 14h16M10 9v11'],
 ['Performans','M3 20V4M3 20h18M6 15l5-6 4 3 6-8'],
 ['İstatistikler','M4 20V9h3v11zM11 20V4h3v16zM18 20v-8h3v8z'],
 ['Risk ve getiri','M12 3l8 3v6q0 5-8 9-8-4-8-9V6z M8 12h2l2-4 2 8 2-4'],
 ['Parametreler','M3 6h6m4 0h8M3 17h10m4 0h4M9 4h4v4H9zM13 15h4v4h-4z'],
 ['TXT ve CSV','M5 3h9l5 5v13H5zM14 3v6h5M9 13h6M9 17h6']
];
let run,logs=[],tab=0,epoch=0,plotObserver,filesIndex=0,runRequest=0;
const esc=s=>String(s??'—').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const fmt=(x,n=2)=>Number.isFinite(x)?x.toLocaleString('tr-TR',{minimumFractionDigits:n,maximumFractionDigits:n}):'—';
const pct=x=>Number.isFinite(x)?'%'+fmt(x):'—', tone=x=>x>0?'up':x<0?'down':'';
const date=(s,time=false)=>s?esc(s.slice(0,10).split('-').reverse().join('.')+(time?' '+s.slice(11,16):'')):'—';
const pair=(k,v)=>'<div class="pair"><span>'+esc(k)+'</span><strong>'+v+'</strong></div>';
const val=x=>typeof x==='number'?fmt(x,Number.isInteger(x)?0:Math.min(8,(String(x).split('.')[1]||'').length,4)):typeof x==='boolean'?(x?'Evet':'Hayır'):esc(x);
const table=(heads,rows)=>'<div class="scroll"><table><thead><tr>'+heads.map(x=>'<th>'+esc(x)+'</th>').join('')+'</tr></thead><tbody>'+rows+'</tbody></table></div>';
const option=(id,text)=>'<option value="'+esc(id)+'">'+esc(text)+'</option>';
const nav=$('nav');
nav.innerHTML=pages.map(([title,d])=>'<button><svg viewBox="0 0 24 24"><path d="'+d+'"/></svg>'+title+'</button>').join('');
[...nav.children].forEach((button,i)=>button.onclick=()=>show(i));
$('close').onclick=()=>$('detail').close();
function fail(e){$('error').textContent=e.message;$('error').hidden=false}
async function get(path){
 const response=await fetch(path);
 if(!response.ok)throw Error((await response.json().catch(()=>({}))).error||'Veriler alınamadı. Yenilemeyi deneyin.');
 return response.json();
}
async function refresh(){
 $('refresh').disabled=true;
 try{
  const old=archive.value, files=await get('/catalog');
  logs=files.filter(x=>!x.archive);
  filesIndex=0;
  const list=files.filter(x=>x.archive);
  archive.innerHTML=list.map(x=>option(x.id,x.name+'  ·  '+date(x.modified,true))).join('')||option('','STB bulunamadı');
  const selected=decodeURIComponent(location.hash.slice(1));
  if(!old&&selected){
   const match=list.find(x=>x.name===selected);
   if(!match){
    archive.insertAdjacentHTML('afterbegin',option('','Seçili STB bulunamadı'));
    archive.value='';
    throw Error('Grafiğe ait STB bulunamadı. '+selected);
   }
   archive.value=match.id;
  }else archive.value=list.find(x=>x.id===old)?.id||list[0]?.id||'';
  await openRun();
 }catch(e){fail(e)}finally{$('refresh').disabled=false}
}
async function openRun(){
 const request=++runRequest,id=archive.value;
 run=null;epoch++;$('error').hidden=true;$('heading').replaceChildren();
 view.innerHTML='<div class="empty">Koşum sonuçları okunuyor…</div>';
 try{
  const next=id?await get('/run/'+id):null;
  if(request===runRequest){run=next;show(!run&&logs.length?6:tab)}
 }catch(e){if(request===runRequest){show(logs.length?6:0);fail(e)}}
}
archive.onchange=openRun;$('refresh').onclick=refresh;
function reportLine(groups,source){
 const names=groups.flatMap(group=>['Csv','Txt'].map(format=>run.reportNames[group+format])).filter(Boolean);
 const content=names.length?'İlgili raporlar · '+names.map(esc).join(' · '):'STB · results.json / '+esc(source);
 return '<div class="reportLine">'+content+'</div>';
}
let logTimer;
function show(i){
 clearTimeout(logTimer);
 const token=++epoch;tab=i;plotObserver?.disconnect();$('error').hidden=true;
 [...nav.children].forEach((b,j)=>b.classList.toggle('active',i===j));
 if(i===6){
  $('heading').innerHTML='<h1>TXT ve CSV</h1><div class="hint">outputs / logs · Güncel dosyalar, arşiv seçiminden bağımsızdır.</div>';
  logView(token);return;
 }
 if(!run){$('heading').replaceChildren();view.innerHTML='<div class="empty">inputs / binaries klasörüne sürüm 2 STB dosyası ekleyip Yenile düğmesine basın.</div>';return}
 const m=run.metadata;
 $('heading').innerHTML='<div class="row"><div><h1>'+esc(m.GrafikSembol.split("'").pop())+' <span class="tag">'+esc(m.GrafikPeriyot)+' · '+esc(run.strategy)+'</span></h1><div class="hint">'+esc(m.Baslangic_Tarihi)+' — '+esc(m.Bitis_Tarihi)+' &nbsp; / &nbsp; '+fmt(+m.BarCount,0)+' bar</div></div><div class="muted">'+esc(run.market)+' · '+esc(run.settings.Currency)+'<br>Koşum &nbsp; '+date(run.start,true)+'</div></div>';
 const groups=[['Metrics','Statistics'],['TradeHistory','Performans'],[],['Metrics','Statistics'],['Metrics'],[]];
 const sources=['Metrics, Statistics','Performances.Rows','Performances','Statistics','Metrics','StrategyArgs, TradeParams, SignalCounts, Position'];
 $('heading').insertAdjacentHTML('beforeend',reportLine(groups[i],sources[i]));
 [dashboard,historyView,periods,statistics,risk,settings][i](token);
}
function dashboard(){
 const m=run.metrics,s=run.stats.All.Net,unit=esc(run.settings.Currency);
 const card=(key,value,hint,cls='')=>'<article><span class="muted">'+key+'</span><div class="value '+cls+'">'+value+'</div><small>'+hint+'</small></article>';
 view.innerHTML='<div class="kpis">'+card('Net kâr / zarar',fmt(m.NetProfit),pct(m.TotalReturnPercent)+' · '+unit,tone(m.NetProfit))+
 card('Son sermaye',fmt(m.FinalCapital),'Başlangıç '+fmt(m.InitialCapital)+' '+unit)+
 card('Kazanma oranı',pct(s.WinRate),fmt(s.TotalTrades,0)+' kapanan işlem')+
 card('Maksimum düşüş',pct(m.MaximumDrawdownPercent),fmt(m.MaximumDrawdown)+' '+unit,'down')+'</div>'+
 '<div class="grid"><article><div class="row"><h2>Sermaye eğrisi</h2><select id="curve"><option>Net sermaye</option><option>Zirveden düşüş</option></select></div><div class="hint">Gün sonu · '+unit+'</div><div class="chart"><canvas id="plot"></canvas><div id="tip" hidden></div></div></article>'+
 '<article><h2>İşlem dağılımı</h2><div class="hint">Kapanan işlemler · Net</div><div class="split"><b style="width:'+100*s.Winners/(s.TotalTrades||1)+'%"></b><b style="width:'+100*s.Losers/(s.TotalTrades||1)+'%"></b></div>'+
 '<div class="row muted"><span class="up">'+fmt(s.Winners,0)+' kâr</span><span class="down">'+fmt(s.Losers,0)+' zarar</span><span>'+fmt(s.Breakeven,0)+' nötr</span></div>'+
 pair('Kâr faktörü',fmt(s.ProfitFactor))+pair('Beklenen getiri',fmt(s.Expectancy))+pair('Toplam komisyon',fmt(m.TotalCommission))+pair('Piyasada kalma',pct(m.MarketExposurePercent))+pair('Açık pozisyon',run.position.IsOpen?esc(run.position.Type):'Yok')+'</article></div>'+
 '<article><div class="row"><h2>Son işlemler</h2><button class="link" id="all">Tüm işlemler →</button></div><div id="rows"></div></article>';
 $('all').onclick=()=>show(1);tradeTable(run.recent);
 $('curve').onchange=draw;plotObserver=new ResizeObserver(draw);plotObserver.observe($('plot'));draw();
}
function draw(){
 const canvas=$('plot');if(!canvas)return;
 const c=canvas.getContext('2d'),w=canvas.clientWidth,h=canvas.clientHeight,d=devicePixelRatio;
 canvas.width=w*d;canvas.height=h*d;c.scale(d,d);
 const dd=$('curve').selectedIndex===1,days=run.daily;
 const start=run.metrics.InitialCapital;
 let peak=start,lo=dd?0:start,hi=lo;
 const series=days.map(p=>{peak=Math.max(peak,p.EndCapital);const y=p.EndCapital-(dd?peak:0);lo=Math.min(lo,y);hi=Math.max(hi,y);return y});
 if(!series.length){c.fillStyle='#aabbcc';c.fillText('Günlük veri yok',15,30);return}
 const left=78,right=w-31,bottom=h-32,color=dd?'#ff8293':'#5ce0bd';
 const x=i=>left+(right-left)*i/Math.max(1,days.length-1),y=v=>12+(hi-v)*(bottom-12)/(hi-lo||1);
 function paint(index){
  c.clearRect(0,0,w,h);c.font='14px Segoe UI';c.fillStyle='#adbed2';c.textAlign='right';
  for(let i=0;i<=4;i++){
   let v=hi-(hi-lo)*i/4;
   c.strokeStyle='#263140';c.beginPath();c.moveTo(left,y(v));c.lineTo(right,y(v));c.stroke();
   c.fillText(v.toLocaleString('tr-TR',{notation:'compact',maximumFractionDigits:1}),left-8,y(v)+4);
  }
  c.textAlign='center';
  const ticks=Math.min(Math.max(1,Math.floor((right-left)/86)),days.length-1);
  for(let i=0;i<=ticks;i++){let j=Math.round((days.length-1)*i/(ticks||1));c.fillText(days[j].End.slice(0,7),x(j),h-7)}
  const g=c.createLinearGradient(0,0,0,bottom);g.addColorStop(0,color+'35');g.addColorStop(1,color+'02');
  c.beginPath();series.forEach((v,j)=>c.lineTo(x(j),y(v)));c.strokeStyle=color;c.lineWidth=1.7;c.stroke();
  c.lineTo(x(days.length-1),bottom);c.lineTo(left,bottom);c.closePath();c.fillStyle=g;c.fill();
  const tip=$('tip');tip.hidden=index==null;
  if(index!=null){
   c.strokeStyle='#b6c8d7';c.beginPath();c.moveTo(x(index),8);c.lineTo(x(index),bottom);c.stroke();
   c.beginPath();c.arc(x(index),y(series[index]),4,0,7);c.fillStyle=color;c.fill();
   tip.textContent=date(days[index].End)+' · '+fmt(series[index]);
   tip.style.left=Math.max(0,Math.min(w-tip.offsetWidth,x(index)+10))+'px';
  }
 }
 canvas.onpointermove=e=>paint(Math.round(Math.min(1,Math.max(0,(e.offsetX-left)/(right-left)))*(days.length-1)));
 canvas.onpointerleave=()=>paint();paint();
}
function tradeTable(rows){
 $('rows').innerHTML=rows.length?table(['İşlem','Yön','Giriş','Giriş fiyatı','Çıkış','Bar','Brüt','Komisyon','Net'],rows.map(({Trade:t,IsOpen,GrossProfit,NetProfit},i)=>
 '<tr data-id="'+i+'"><td><button class="link">#'+esc(t.TradeId)+'</button></td><td><span class="side '+(t.Direction==='Long'?'up':'down')+'">'+esc(t.Direction)+'</span></td><td>'+date(t.EntryTime,true)+'</td><td>'+val(t.EntryPrice)+'</td><td>'+(IsOpen?'Açık':date(t.ExitTime,true))+'</td><td>'+fmt(t.BarsInPosition,0)+'</td><td>'+fmt(GrossProfit)+'</td><td>'+fmt(t.Commission)+'</td><td class="'+tone(NetProfit)+'">'+fmt(NetProfit)+'</td></tr>').join('')):'<p class="empty">İşlem bulunamadı.</p>';
 $('rows').querySelectorAll('tr[data-id]').forEach(tr=>tr.onclick=()=>{
  const r=rows[tr.dataset.id];
  $('body').innerHTML='<h2>İşlem #'+esc(r.Trade.TradeId)+' · '+esc(r.Trade.Direction)+'</h2>'+reportLine(r.IsOpen?['Performans']:['TradeHistory','Performans'],'Performances.Rows')+'<div class="halves">'+fields('İşlem ayrıntıları',r.Trade)+fields('Performans',r)+'</div>';
  $('detail').showModal();
 });
}
function historyView(token){
 view.innerHTML='<article><div class="row"><h2>İşlem geçmişi</h2><form class="actions" id="filters"><input name="search" placeholder="İşlem no veya YYYY-AA-GG" aria-label="İşlem no veya tarih"><select name="side"><option value="all">Tüm yönler</option><option>Long</option><option>Short</option></select><select name="result"><option value="all">Tüm sonuçlar</option><option value="win">Kâr</option><option value="loss">Zarar</option><option value="flat">Nötr</option><option value="open">Açık</option></select><button>Ara</button></form></div><div id="pager"></div><div id="rows"></div></article>';
 let serial=0;
 async function load(page){
  const seq=++serial,q=new URLSearchParams(new FormData($('filters')));q.set('page',page);
  try{
   const data=await get('/trades/'+archive.value+'?'+q);
   if(seq!==serial||epoch!==token)return;
   tradeTable(data.rows);
   pager(data.page,(data.page+1)*data.size<data.total,fmt(data.total,0)+' işlem',load);
  }catch(e){if(epoch===token)fail(e)}
 }
 $('filters').onsubmit=e=>{e.preventDefault();load(0)};
 $('filters').onchange=e=>{if(e.target.tagName==='SELECT')load(0)};load(0);
}
function pager(page,more,label,load){
 $('pager').innerHTML='<div class="row pager"><small>'+esc(label)+'</small><div class="actions"><button id="prev">← Önceki</button><span>Sayfa '+(page+1)+'</span><button id="next">Sonraki →</button></div></div>';
 $('prev').disabled=!page;$('next').disabled=!more;
 $('prev').onclick=()=>load(page-1);$('next').onclick=()=>load(page+1);
}
function periods(){
 view.innerHTML='<article><div class="row"><h2>Dönemsel performans</h2><select id="interval">'+option('monthly','Aylık')+option('yearly','Yıllık')+option('daily','Günlük')+'</select></div><div id="pager"></div><div id="rows"></div></article>';
 function load(page){
  const a=run[$('interval').value],rows=a.slice().reverse().slice(page*100,page*100+100);
  $('rows').innerHTML=table(['Başlangıç','Bitiş','İlk sermaye','Son sermaye','Kâr / zarar','Getiri'],rows.map(p=>'<tr><td>'+date(p.Start)+'</td><td>'+date(p.End)+'</td><td>'+fmt(p.StartCapital)+'</td><td>'+fmt(p.EndCapital)+'</td><td class="'+tone(p.Profit)+'">'+fmt(p.Profit)+'</td><td class="'+tone(p.ReturnPercent)+'">'+pct(p.ReturnPercent)+'</td></tr>').join(''));
  pager(page,(page+1)*100<a.length,a.length+' dönem',load);
 }
 $('interval').onchange=()=>load(0);load(0);
}
function statistics(){
 view.innerHTML='<article><div class="row"><h2>Kapalı işlemler</h2><select id="basis">'+option('Net','Net')+option('Gross','Brüt')+'</select></div><div id="stats"></div></article>';
 function load(){
  const groups=['All','Long','Short'].map(k=>run.stats[k][$('basis').value]);
  const more=['AverageTradeDuration','MaximumTradeDuration','MaePercent','MfePercent'];
  $('stats').innerHTML=table(['Metrik','Tümü','Long','Short'],[...Object.keys(groups[0]),...more].map(k=>'<tr><td>'+esc(k)+'</td>'+groups.map((g,i)=>{
   const x=more.includes(k)?run.stats[['All','Long','Short'][i]][k]:g[k];
   return '<td>'+(k==='WinRate'||k.endsWith('Percent')?pct(x):val(x))+'</td>';
  }).join('')+'</tr>').join(''));
 }
 $('basis').onchange=load;load();
}
function fields(title,object){
 const rows=Object.entries(object).filter(([,v])=>v===null||typeof v!=='object').map(([k,v])=>pair(k,k.endsWith('Percent')?pct(v):val(v))).join('');
 return '<article><h2>'+esc(title)+'</h2>'+rows+'</article>';
}
function risk(){
 view.innerHTML='<div class="halves">'+fields('Portföy · Net',run.metrics)+fields('İşlem sonuçları · Net',run.stats.All.Net)+'</div>';
}
function settings(){
 view.innerHTML='<div class="halves">'+fields(run.strategy,run.args)+fields('Sinyaller',run.signals)+'</div><div class="halves">'+fields('İşlem ayarları',run.settings)+fields('Son pozisyon',run.position)+'</div><article><h2>Tüm işlem parametreleri</h2><pre>'+esc(JSON.stringify(run.settings,null,2))+'</pre></article>';
}
function logView(token){
 view.innerHTML='<article><div class="row"><h2>Rapor dosyaları</h2><small id="logStatus"></small></div><select id="file"></select><div id="pager"></div><div id="preview"></div></article>';
 let offsets=[0],seq=0,header=[],currentPage=0,hasMore=false;
 const file=$('file');
 function renderList(){
  file.hidden=!logs.length;
  file.innerHTML=logs.map((f,i)=>option(i,f.name+' · '+fmt(f.size/1048576)+' MB'+(f.writing?' · Yazılıyor…':''))).join('');
  file.value=filesIndex;
  $('logStatus').textContent=!logs.length?'Dosya bekleniyor…':logs.some(f=>f.writing)?'Yazılıyor… · Otomatik yenileme açık':'Otomatik yenileme açık';
 }
 async function poll(){
  try{
   const items=(await get('/catalog')).filter(x=>!x.archive);
   if(epoch!==token)return;
   const old=logs[filesIndex],index=items.findIndex(x=>x.id===old?.id);
   if(JSON.stringify(items)!==JSON.stringify(logs)){
    logs=items;filesIndex=Math.max(0,index);renderList();
    const next=logs[filesIndex];
    if(index<0||next.size<old.size||(!old.writing&&next.modified!==old.modified)){
     offsets=[0];header=[];currentPage=0;seq++;
     $('preview').replaceChildren();$('pager').replaceChildren();
     if(next)await load(0);
    }else if(!hasMore&&(old.size!==next.size||old.writing!==next.writing))await load(currentPage);
   }
  }catch(e){if(epoch===token)$('logStatus').textContent='Tekrar bağlanılıyor…'}
  finally{if(epoch===token)logTimer=setTimeout(poll,3000)}
 }
 renderList();
 async function load(page){
  const request=++seq,f=logs[filesIndex];
  try{
   const data=await get('/log/'+f.id+'?offset='+offsets[page]);
   if(epoch!==token||request!==seq)return;
   $('error').hidden=true;
   currentPage=page;hasMore=data.more;
   const scroll=$('preview').querySelector('.scroll,pre');
   const x=scroll?.scrollLeft||0,y=scroll?.scrollTop||0;
   offsets[page+1]=data.next;
   pager(page,data.more,'100 satır / sayfa · '+date(f.modified,true),load);
   if(f.name.toLowerCase().endsWith('.csv')){
    const rows=data.text.trimEnd().split(/\r?\n/).map(s=>s.split(/;(?=(?:[^"]*"[^"]*")*[^"]*$)/).map(v=>v.replace(/^"|"$/g,'').replace(/""/g,'"')));
    if(!page)header=rows.shift()||[];
    $('preview').innerHTML=table(header,rows.map(r=>'<tr>'+r.map(x=>'<td>'+esc(x)+'</td>').join('')+'</tr>').join(''));
   }else $('preview').innerHTML='<pre>'+esc(data.text)+'</pre>';
   if(scroll){
    const updated=$('preview').querySelector('.scroll,pre');
    updated.scrollTo(x,y);
   }
  }catch(e){if(epoch===token&&seq===request)fail(e)}
 }
 file.onchange=()=>{filesIndex=+file.value;offsets=[0];currentPage=0;hasMore=false;$('preview').replaceChildren();$('pager').replaceChildren();load(0)};
 if(logs.length)load(0);
 logTimer=setTimeout(poll,3000);
}
refresh();
