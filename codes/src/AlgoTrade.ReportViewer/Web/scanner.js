'use strict';
const $ = id => document.getElementById(id);
const pages = ['Genel Bakış','Sonuçlar','Karşılaştırma','Getiri Eğrileri','HeatMap','Metrik Karşılaştırma','Koşum Bilgisi','Konsol'];
const metrics = {net:'Net PnL',returnPercent:'Getiri %',drawdown:'Maks. düşüş %',trades:'İşlem',commission:'Komisyon',profitFactor:'PF',winRate:'Kazanma %'};
const columns = {number:'#',market:'Piyasa',symbol:'Sembol',period:'Periyot',key:'Strateji',kind:'Tür',...metrics,position:'Pozisyon',signal:'Son sinyal',signalTime:'Sinyal zamanı',first:'Başlangıç',last:'Bitiş',bars:'Bar',status:'Durum',message:'Açıklama'};
const colors = ['#5ce0bd','#87b5ff','#ffbf69','#ff8293','#cba5ff','#63d4f4','#cfe782','#f9a2df'];
const esc = value => String(value ?? '').replace(/[<>&"']/g,c=>'&#'+c.charCodeAt(0)+';');
const fmt = n => n == null ? '—' : Number(n).toFixed(2);
const stamp = t => t ? t.slice(0,19).replace('T',' ') : '—';
const marketLabel = r => r.settings.markets?.length ? r.settings.markets.join(', ') : r.settings.market;
const marketNames={BistHisse:'BIST Hisse',BistEndeks:'BIST Endeks',Viop:'VİOP',ViopHisse:'VİOP Hisse',ViopEndex:'VİOP Endeks',ViopParite:'VİOP Parite',ViopMetal:'VİOP Metal',FxParite:'Forex',FxEndex:'Forex Endeks',FxMetal:'Forex Metal',Crypto:'Kripto'};
function groupOf(row) {
  const key=row.market||run.marketGroups[0];
  return key.startsWith('Viop') && run.marketGroups.includes('Viop')?'Viop':key;
}
const instrument = r => r.market ? r.market+' · '+r.symbol : r.symbol;
const title = r => esc([instrument(r),r.period,r.key].join(' · '));
const table = (head,body) => `<div class="grid"><table><thead><tr>${head}</tr></thead><tbody>${body}</tbody></table></div>`;
const options = obj => Object.entries(obj).map(([key,text])=>`<option value="${esc(key)}">${esc(text)}</option>`).join('');
const val = (r,k) => r.metrics?.[k] ?? r[k];
const cell = (r,k) => {
  const v=val(r,k), tone=['net','returnPercent'].includes(k) ? v>0?'up':v<0?'down':'' : '';
  const s=['first','last','signalTime'].includes(k)?stamp(v):k in metrics && k!=='trades'?fmt(v):v;
  return `<td class="${tone}">${esc(s ?? '—')}</td>`;
};
let page=0,run,state,rows=[],sort='net',order=-1,busy=false,follow=true,revision=0,replaying=false;
const chosen=new Set(), curves=new Map(), reports=new Map();
const notify = text => $('notice').textContent=text;
async function api(path,init) {
  const response=await fetch('/scanner/'+path,init);
  if(!response.ok) throw Error((await response.json().catch(()=>({}))).error || 'İstek tamamlanamadı ('+response.status+')');
  return response.json();
}
const ranges={net:'Net Getiri',returnPercent:'Net Getiri %'};
const ops={gt:'>',ge:'>=',lt:'<',le:'<=',between:'Aralık'};
$('ranges').innerHTML=Object.entries(ranges).map(([field,label])=>`
  <div class="range" data-field="${field}">
    <label><input id="${field}On" type="checkbox"> ${label}</label>
    <select id="${field}Op" aria-label="${label} karşılaştırması">${options(ops)}</select>
    <input id="${field}Low" type="text" inputmode="decimal" placeholder="Değer" aria-label="${label} değeri veya alt sınırı">
    <input id="${field}High" type="text" inputmode="decimal" placeholder="Üst sınır" aria-label="${label} üst sınırı" hidden>
  </div>`).join('<b>VE</b>');
function resetFilters(){
  for(const id of ['market','period','key','status','search']) $(id).value='';
  for(const field of Object.keys(ranges)){
    $(field+'On').checked=false;
    $(field+'Op').value='gt';
    $(field+'Low').value=$(field+'High').value='';
    $(field+'Low').placeholder='Değer';
    $(field+'High').hidden=true;
  }
  $('filterError').hidden=true;
}
function decimal(text){
  const value=text.trim().replace(',','.');
  return /^[+-]?(?:\d+\.?\d*|\.\d+)$/.test(value)?Number(value):NaN;
}
function filterRows(){
  const market=$('market').value,period=$('period').value,key=$('key').value;
  const searchable=page===1||page===7;
  const status=searchable?$('status').value:'';
  const q=searchable?$('search').value.trim().toLowerCase():'';
  const conditions=[],errors=[];
  for(const [field,label] of Object.entries(ranges)){
    if(!$(field+'On').checked) continue;
    const op=$(field+'Op').value,low=decimal($(field+'Low').value),high=decimal($(field+'High').value);
    if(!Number.isFinite(low) || (op==='between'&&!Number.isFinite(high)))
      errors.push(label+' için geçerli bir sayı girin.');
    else if(op==='between' && low>high)
      errors.push(label+' alt sınırı üst sınırdan büyük olamaz.');
    else conditions.push(r=>{
      const v=r.metrics?.[field];
      if(!Number.isFinite(v)) return false;
      switch(op){
        case 'gt': return v>low;
        case 'ge': return v>=low;
        case 'lt': return v<low;
        case 'le': return v<=low;
        case 'between': return v>=low && v<=high;
      }
    });
  }
  $('filterError').hidden=!errors.length;
  $('filterError').textContent=errors.join(' ');
  $('positive').setAttribute('aria-pressed',$('netOn').checked && $('netOp').value==='gt' && decimal($('netLow').value)===0);
  const matching=errors.length?[]:rows.filter(r=>
    (!market||groupOf(r)===market)&&(!period||r.period===period)&&(!key||r.key===key)&&
    (!status||r.status===status)&&conditions.every(test=>test(r))&&
    (!q||[r.market,r.symbol,r.period,r.key,r.message].join(' ').toLowerCase().includes(q)));
  $('matches').textContent=matching.length+' / '+rows.length+' satır eşleşti';
  return matching;
}
function results(list,compact=false) {
  const keys=compact?['market','symbol','period','key','net','returnPercent','drawdown','trades']:Object.keys(columns);
  const head='<th>Seç</th><th>Rapor</th>'+keys.map(k=>`<th><button data-sort="${k}">${columns[k]} ${sort===k?(order>0?'↑':'↓'):''}</button></th>`).join('');
  const body=list.map(r=>{
    const n=r.number, ok=r.status==='OK', selected=chosen.has(n);
    const report=reports.has(n)?`<a href="/#${encodeURIComponent(reports.get(n))}" target="_blank" rel="noopener">Raporu aç ↗</a>`:`<button data-replay="${n}">Tekrar çalıştır</button>`;
    return `<tr class="${selected?'picked':''}"><td>${ok?`<input aria-label="Satır ${n}" type="checkbox" value="${n}" ${selected?'checked':''}>`:''}</td><td>${ok?report:esc(r.status)}</td>${keys.map(k=>cell(r,k)).join('')}</tr>`;
  }).join('');
  return table(head,body);
}
function heatmap(items,k) {
  const periods=$('period').value?[$('period').value]:run.periods;
  const symbols=[...new Set(items.map(instrument))];
  const lookup=new Map(items.map(r=>[JSON.stringify([instrument(r),r.period]),val(r,k)]));
  const max=Array.from(lookup.values()).reduce((m,n)=>Math.max(m,Math.abs(n??0)),0)||1;
  return table('<th>Sembol</th>'+periods.map(p=>'<th>'+esc(p)+'</th>').join(''),symbols.map(s=>
    '<tr><td>'+esc(s)+'</td>'+periods.map(p=>{
      const n=lookup.get(JSON.stringify([s,p]));
      const rgb=['commission','drawdown'].includes(k)||n<0?'255,130,147':'92,224,189';
      return n==null?'<td></td>':`<td style="background:rgba(${rgb},${0.08+0.62*Math.abs(n)/max})">${fmt(n)}</td>`;
    }).join('')+'</tr>').join(''));
}
function bars(list,k) {
  const max=Math.max(...list.map(r=>Math.abs(val(r,k)??0)))||1;
  return table('<th>Hesap</th><th>'+metrics[k]+'</th><th></th>',list.map(r=>{
    const n=val(r,k)??0, w=50*Math.abs(n)/max;
    return `<tr><td>${title(r)}</td>${cell(r,k)}<td><div class="bar"><i style="left:${n<0?50-w:50}%;width:${w}%;background:var(--${n<0?'down':'up'})"></i></div></td></tr>`;
  }).join(''));
}
async function chart(list,version) {
  const basis=$('basis').value, id=run.id;
  const series=await Promise.all(list.map(async r=>{
    const key=id+'/'+r.number;
    if(!curves.has(key)) curves.set(key,await api(`curve?id=${id}&number=${r.number}`));
    return curves.get(key).map(p=>[Date.parse(p.time.replace(/Z$/,'')+'Z'),p[basis]]);
  }));
  if(version!==revision) return;
  const all=series.flat(), xs=all.map(p=>p[0]),ys=all.map(p=>p[1]);
  const min=Math.min(...xs),max=Math.max(...xs),low=Math.min(0,...ys),high=Math.max(0,...ys);
  const x=t=>80+870*(t-min)/(max-min||1), y=v=>362-330*(v-low)/(high-low||1);
  let svg='<svg viewBox="0 0 1020 430" role="img" aria-label="Getiri yüzdesi"><g fill="#adbed2" font-size="13">';
  for(let i=0;i<=5;i++){
    const v=low+(high-low)*i/5,t=min+(max-min)*i/5;
    const time=stamp(new Date(t).toISOString());
    if(i===0||high!==low) svg+=`<path stroke="#354458" d="M80 ${y(v)}h870"/><text x="70" y="${y(v)+4}" text-anchor="end">${fmt(v)}%</text>`;
    if(i===0||max!==min) svg+=`<text x="${x(t)}" y="389" text-anchor="middle">${time.slice(0,10)}<tspan x="${x(t)}" dy="18">${time.slice(11)}</tspan></text>`;
  }
  series.forEach((points,i)=>{
    svg+=`<polyline fill="none" stroke-width="2" stroke="${colors[i]}" points="${points.map(([t,v])=>x(t)+','+y(v)).join(' ')}"/>`;
    const [t,v]=points.at(-1);
    svg+=`<circle cx="${x(t)}" cy="${y(v)}" r="3" fill="${colors[i]}"/>`;
  });
  $('chart').innerHTML='<div class="legend">'+list.map((r,i)=>`<span style="border-color:${colors[i]}">${title(r)} · ${fmt(series[i].at(-1)[1])}%</span>`).join('')+'</div>'+svg+'</g></svg>';
}
function recentResults(filtered) {
  const latest=filtered.slice(-5).reverse();
  const fields=['number','market','symbol','period','key','net','returnPercent','status'];
  const head=fields.map(k=>`<th>${columns[k]}</th>`).join('');
  const body=latest.map(r=>`<tr title="${esc(r.message)}">${fields.map(k=>cell(r,k)).join('')}</tr>`).join('');
  const content=latest.length?table(head,body):'<p>Henüz eşleşen sonuç yok.</p>';
  return `<section class="recent"><strong>Son eklenenler · ${latest.length} kayıt</strong>${content}</section>`;
}
let live, fetchingLive=false;
function showActivity() {
  const box=$('activity');
  if(!box) return;
  box.hidden=state.status!=='Running';
  if(box.hidden) return;
  const snapshot=live?.id===run.id ? live : null;
  const recent=snapshot && Date.now()-Date.parse(snapshot.updated)<10000;
  const jobs=recent?snapshot.workers:[];
  const label=jobs.length?`Şu anda işlenenler · ${jobs.length} çalışan`:
    recent?'Sonuçlar kaydediliyor veya sıradaki seri hazırlanıyor…':'Canlı çalışan bilgisi bekleniyor…';
  box.innerHTML=`<strong>${label}</strong><div class="workers">`+jobs.map(w=>{
    const span=w.first===w.last?w.first:w.first+'–'+w.last;
    const secs=Math.max(0,Math.floor((Date.now()-Date.parse(w.started))/1000));
    return `<div><b>Ç${w.slot} · #${span} / ${run.total}</b>
      <strong>${esc(instrument(w))} · ${esc(w.period)}</strong>
      <span>${esc(w.strategy)}</span><span>${esc(w.stage)} · ${secs} sn</span></div>`;
  }).join('')+'</div>';
}
async function refreshActivity() {
  if(fetchingLive || !run || state?.status!=='Running' || page>1) return;
  fetchingLive=true;
  const id=run.id;
  try {
    const snapshot=await api('activity?id='+id);
    if(run.id===id) live=snapshot;
  } catch { live=null; }
  finally { fetchingLive=false;showActivity(); }
}
function render() {
  const version=++revision;
  document.querySelectorAll('nav button').forEach((b,i)=>b.setAttribute('aria-current',i===page));
  for(const [id,visible] of Object.entries({limit:[0],search:[1,7],status:[1,7],metric:[4,5],basis:[3],clear:[0,1,2,3,5],count:[0,1,2,3,5]})) $(id).hidden=!visible.includes(page);
  if(!state) { $('panel').textContent='Tarama sonucu bekleniyor.'; return; }
  const filtered=filterRows(), ok=filtered.filter(r=>r.status==='OK');
  const selected=new Map(ok.filter(r=>chosen.has(r.number)).map(r=>[r.number,r]));
  const list=Array.from(chosen,n=>selected.get(n)).filter(Boolean);
  const k=$('metric').value;
  const warn=new Set(list.map(r=>r.metrics.first+r.metrics.last)).size>1?'<p class="down">Seçilen hesapların tarih aralıkları farklı.</p>':'';
  $('count').textContent=chosen.size+' / 8 seçili'+(list.length<chosen.size?' · '+list.length+' görünür':'');
  $('progress').firstElementChild.style.width=(100*rows.length/run.total)+'%';
  $('summary').innerHTML=`<b>${esc(marketLabel(run))} · ${esc(run.settings.mode)}</b> ${esc(state.status)} · ${rows.length} / ${run.total} satır · ${fmt(100*rows.length/run.total)}%`;
  const sorted=a=>a.sort((r,s)=>{
    const x=val(r,sort),y=val(s,sort);
    return x==null?(y==null?0:1):y==null?-1:order*(typeof x==='number'?x-y:String(x).localeCompare(String(y),'tr'));
  });
  let html='';
  if(page===0) {
    const cards={'Tamamlanan / Toplam':rows.length+' / '+run.total,'İlerleme':fmt(100*rows.length/run.total)+'%','Başarılı':rows.filter(r=>r.status==='OK').length,'Atlanan':rows.filter(r=>r.status==='Skipped').length,'Hatalı':rows.filter(r=>r.status==='Error').length,'Süre':fmt(state.milliseconds/1000)+' sn'};
    const limit=Number($('limit').value);
    const markets=$('market').value?[$('market').value]:run.marketGroups;
    const groups=new Map(markets.map(m=>[m,{all:0,success:[]}]));
    for(const row of filtered) {
      const group=groups.get(groupOf(row));
      if(group) {
        group.all++;
        if(row.status==='OK') group.success.push(row);
      }
    }
    html='<h2>Koşum geneli</h2><div class="cards">'+Object.entries(cards).map(([label,n])=>`<div>${label}<strong>${n}</strong></div>`).join('')+'</div>';
    for(const [market,group] of groups) {
      const visible=sorted(group.success).slice(0,limit);
      const empty=rows.some(r=>groupOf(r)===market)?'Filtreyle eşleşen başarılı sonuç yok.':state.status==='Running'?'Sonuç bekleniyor…':'Başarılı sonuç yok.';
      html+=`<section class="marketGroup"><div class="ranking"><h2>${esc(marketNames[market]||market)} · İlk ${limit}</h2>
        <span>${columns[sort]} ${order>0?'↑':'↓'} · ${visible.length} / ${group.success.length} başarılı sonuç</span>
        <button data-all="${esc(market)}">Sonuçlarda aç (${group.all})</button></div>
        ${visible.length?results(visible,true):'<p>'+empty+'</p>'}</section>`;
    }
  } else if(page===1) {
    html=results(sorted([...filtered]))+(filtered.length?'':'<p>Filtreyle eşleşen sonuç yok.</p>');
  } else if([2,3,5].includes(page)) {
    if(!list.length && chosen.size) html='<p>Seçilen sonuçlar filtre dışında kaldı. Seçimleriniz korunuyor.</p>';
    else if(!list.length) html='<p>Genel Bakış veya Sonuçlar sayfasından karşılaştırılacak satırları seçin.</p>';
    else if(page===2) html=warn+table('<th>Metrik</th>'+list.map(r=>'<th>'+title(r)+'</th>').join(''),['first','last','bars',...Object.keys(metrics),'signal','signalTime','position'].map(field=>'<tr><td>'+columns[field]+'</td>'+list.map(r=>cell(r,field)).join('')+'</tr>').join(''));
    else if(page===3) html=warn+'<div id="chart" class="chart">Eğriler yükleniyor…</div>';
    else html=warn+bars(list,k);
  } else if(page===4) {
    const matrices=new Map();
    for(const row of ok){
      if(!matrices.has(row.key)) matrices.set(row.key,[]);
      matrices.get(row.key).push(row);
    }
    html=Array.from(matrices,([key,items])=>`<h2>${esc(key)} · ${metrics[k]}</h2>`+heatmap(items,k)).join('')||'<p>Eşleşen başarılı sonuç yok.</p>';
  }
  else if(page===6) html='<pre>'+esc(JSON.stringify(run,null,2))+'</pre>'+results(ok);
  else html='<pre>'+filtered.slice(-250).reverse().map(r=>`#${r.number}  ${title(r)}  ${esc(r.status)}  ${esc(r.message)||fmt(r.metrics?.net)}`).join('\n')+'</pre>';
  const positions=Array.from(document.querySelectorAll('#panel .grid'),g=>[g.scrollLeft,g.scrollTop]);
  $('panel').innerHTML=html;
  if(page<=1) {
    const active=state.status==='Running';
    const workers=active?'<section id="activity"></section>':'';
    const strip='<div class="scanStrip">'+workers+recentResults(filtered)+'</div>';
    document.querySelector('#panel .marketGroup, #panel .grid').insertAdjacentHTML('beforebegin',strip);
    if(active) {showActivity();refreshActivity();}
  }
  document.querySelectorAll('#panel .grid').forEach((g,i)=>{if(positions[i]) g.scrollTo(...positions[i]);});
  if($('chart')) chart(list,version).catch(e=>notify(e.message));
}
async function refresh(force=false) {
  if(busy) return;
  busy=true;
  try {
    const runs=await api('runs'), current=follow?runs[0]:runs.find(r=>r.id===$('runs').value)??runs[0];
    if(!current) {render();return;}
    const changed=current.id!==run?.id;
    const next=await api('state?id='+current.id);
    const after=changed?0:rows.length;
    const additions=next.done>after?await api(`rows?id=${current.id}&after=${after}`):[];
    const choices=options(Object.fromEntries(runs.map((r,i)=>[r.id,(i===0?'Son · ':'')+new Date(r.started).toLocaleString('tr-TR')+' · '+r.settings.mode+' · '+marketLabel(r)])));
    if($('runs').innerHTML!==choices) $('runs').innerHTML=choices;
    $('runs').value=current.id;
    if(changed) {
      run=current; rows=[]; chosen.clear(); curves.clear(); reports.clear(); notify('');
      $('market').innerHTML='<option value="">Tüm piyasalar</option>'+options(Object.fromEntries(run.marketGroups.map(m=>[m,marketNames[m]||m])));
      const keys=run.settings.mode==='Consensus'?[]:run.settings.strategies.map(s=>s.key);
      if(run.settings.mode!=='Independent') keys.push('Main');
      const labels=new Map(run.settings.strategies.map(s=>[s.key,`${s.id} · ${s.key} (${s.version})`]));
      $('key').innerHTML='<option value="">Tüm stratejiler</option>'+options(Object.fromEntries(keys.map(x=>[x,labels.get(x)||'Main · Bileşke'])));
      $('period').innerHTML='<option value="">Tüm periyotlar</option>'+run.periods.map(p=>`<option value="${esc(p)}">${esc(p)}</option>`).join('');
      resetFilters();
    }
    rows=rows.concat(additions);
    const update=changed||force||additions.length||state?.status!==next.status;
    state=next;
    if(update) render();
  } catch(e) { notify(e.message); }
  finally {busy=false;}
}
document.querySelector('nav').innerHTML=pages.map((name,i)=>`<button data-page="${i}">${name}</button>`).join('');
$('metric').innerHTML=options(metrics);
$('metric').value='returnPercent';
$('runs').onchange=()=>{follow=$('runs').selectedIndex===0;refresh(true);};
$('refresh').onclick=()=>refresh(true);
$('clear').onclick=()=>{chosen.clear();render();};
let filterTimer;
function filterChanged(e){
  const field=e.target.closest('.range')?.dataset.field;
  if(field){
    const interval=$(field+'Op').value==='between';
    $(field+'High').hidden=!interval;
    $(field+'Low').placeholder=interval?'Alt sınır':'Değer';
    if(e.target!==$(field+'On')) $(field+'On').checked=true;
    if(e.target===$(field+'On') && e.target.checked && !$(field+'Low').value) $(field+'Low').value='0';
  }
  clearTimeout(filterTimer);
  if(e.target.type==='text'||e.target.type==='search') filterTimer=setTimeout(render,220);
  else render();
}
$('filters').oninput=$('tools').oninput=filterChanged;
$('unfilter').onclick=()=>{resetFilters();render();};
$('positive').onclick=()=>{
  $('netOn').checked=true; $('netOp').value='gt'; $('netLow').value='0';
  $('netLow').placeholder='Değer'; $('netHigh').hidden=true;
  render();
};
$('panel').onchange=e=>{
  const n=Number(e.target.value);
  if(e.target.checked && chosen.size>=8) {e.target.checked=false;notify('En fazla 8 sonuç seçebilirsiniz.');}
  else {if(e.target.checked) chosen.add(n); else chosen.delete(n);render();}
};
document.onclick=async e=>{
  const d=e.target.dataset;
  if(d.all) {
    $('market').value=d.all; $('search').value=''; $('status').value=''; page=1; render();
  }
  if(d.page) {page=Number(d.page);render();}
  if(d.sort) {order=sort===d.sort?-order:-1;sort=d.sort;render();}
  if(d.replay&&!replaying) {
    const id=run.id,n=Number(d.replay);
    replaying=true;notify('Satır '+n+' yeniden çalıştırılıyor…');
    try {
      const result=await api(`replay?id=${id}&number=${n}`,{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
      if(id===run.id) {reports.set(n,result.path);notify('Rapor hazır. Satır '+n+' üzerinden açabilirsiniz.');render();}
    } catch(err) {notify(err.message);}
    finally {replaying=false;}
  }
};
refresh();
setInterval(()=>refresh(),3000);
setInterval(refreshActivity,1000);
