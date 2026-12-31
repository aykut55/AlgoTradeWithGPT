const $=id=>document.getElementById(id);
const el=(tag,text)=>{const node=document.createElement(tag);node.textContent=text;return node};
const fmt=value=>value==null?'—':value.toFixed(2);
const date=value=>value?value.replace('T',' ').slice(0,19):'—';
const direction=row=>['—','AL','SAT','Karma','Yönsüz'][row.summary?.lastMatch?.result.direction]??'—';
const key=row=>[row.market,row.symbol,row.period,row.alias].join(' · ');
const groups=(rows,field)=>Map.groupBy(rows,r=>r[field]);
const columns=[
 ['#',r=>r.number],['Piyasa',r=>r.market],['Sembol',r=>r.symbol],['Periyot',r=>r.period],['Sorgu',r=>r.alias],
 ['Son bar',r=>r.summary?(r.summary.lastBarMatched?'Evet':r.summary.lastBar?.result.ready?'Hayır':'Hazır değil'):r.status],
 ['Son eşleşme',r=>date(r.summary?.lastMatch?.time)],['Yön',direction],['Bar önce',r=>r.summary?.barsSinceMatch],
 ['Adet',r=>r.summary?.matches],['Hazır',r=>r.summary?.readyBars],['Oran %',r=>r.summary?.matchPercent],
 ['Kapanış',r=>r.summary?.lastMatch?.close],['Değer 1',r=>r.summary?.lastMatch?.result.first],
 ['Değer 2',r=>r.summary?.lastMatch?.result.second],['Güncel kapanış',r=>r.summary?.lastBar?.close],
 ['Değişim %',r=>r.summary?.lastMatch?.close?+(100*(r.summary.lastBar.close/r.summary.lastMatch.close-1)).toFixed(2):null],
 ['Açıklama',r=>r.message]
];
let runs=[],rows=[],filtered=[],id='',tab=0,page=0,sort=-1,sign=1,loading=false,follow=true;
const tabs=[...document.querySelectorAll('nav button')];
async function get(path){
 const res=await fetch('/queries/'+path);
 if(!res.ok)throw Error('Koşum okunamadı. Yeniden deneniyor.');
 return res.json();
}
function optionList(name,label){
 const select=$(name),old=select.value;
 const values=[...new Set(rows.map(r=>r[name]))].sort();
 select.replaceChildren(new Option(label,''),...values.map(x=>new Option(x,x)));
 if(values.includes(old))select.value=old;
}
let reference=null, replaying=false;
async function replay(row){
 if(replaying)return;
 replaying=true;
 const status=$('replayStatus');
 status.textContent=key(row)+' · Tekrar çalıştırılıyor…';
 try{
  const res=await fetch('/queries/replay?id='+id+'&number='+row.number,{method:'POST',headers:{'X-Query-Replay':'1'}});
  const result=await res.json();
  if(!res.ok)throw Error(result.error??'Koşum açılamadı.');
  const link=el('a','Eşleşmeler ve OHLC grafiğini aç ↗');
  link.href='/query-report?kind=replay&source=current&alias='+encodeURIComponent(result.alias);
  link.target='_blank';link.rel='noopener';
  status.replaceChildren(key(row)+' · Özet doğrulandı. ',link);
 }catch(error){status.textContent=error.message}
 finally{replaying=false}
}
function plotButton(row,label){
 const button=el('button',label);
 button.title=key(row)+' · Doğrula ve grafiği hazırla';
 button.onclick=()=>replay(row);
 return button;
}
function heatmap(list){
 const periods=[...new Set(list.map(r=>r.period))].sort((a,b)=>a.localeCompare(b,'tr',{numeric:true}));
 const matrix=Map.groupBy(list,r=>[r.market,r.symbol,r.alias].join(' · '));
 const entries=[...matrix];
 paginate(entries.length);
 const box=el('div',''),t=el('table',''),head=t.createTHead().insertRow();
 box.className='grid';
 for(const h of ['Piyasa · Sembol · Sorgu',...periods])head.append(el('th',h));
 const body=t.createTBody();
 for(const [name,group] of entries.slice(page*100,page*100+100)){
  const tr=body.insertRow();
  tr.insertCell().textContent=name;
  const map=new Map(group.map(r=>[r.period,r]));
  for(const p of periods){
   const td=tr.insertCell(),row=map.get(p),age=row?.summary?.barsSinceMatch;
   if(age==null){td.textContent=row&&row.status!=='OK'?row.status:'—';continue}
   const dir=direction(row),color=dir==='AL'?'42,190,142':dir==='SAT'?'221,75,101':'210,154,48';
   td.style.backgroundColor='rgba('+color+','+(0.12+0.6/(1+age/5))+')';
   const b=plotButton(row,dir+' · '+age);
   b.style.background='transparent';td.append(b);
  }
 }
 box.append(t);$('data').append(el('p','Son eşleşme yönü ve üzerinden geçen bar sayısı. Koyu renk daha güncel eşleşmeyi gösterir.'),box);
}
function paginate(total){
 const pages=Math.max(1,Math.ceil(total/100));
 page=Math.max(0,Math.min(page,pages-1));
 $('page').textContent=(page+1)+' / '+pages;
 $('prev').disabled=page===0;$('next').disabled=page===pages-1;
}
function compareTable(list){
 const target=$('compareStatus');
 if(!reference){target.textContent='Önce başka bir koşum seçin.';return}
 const changed=[];
 const seen=new Set(rows.map(key));
 function add(a,b){
  const label=r=>r?(r.status!=='OK'?r.status:r.summary?.lastMatch?direction(r)+' · '+date(r.summary.lastMatch.time):'Eşleşme yok'):'Seri yok';
  const before=b?.summary?.matches,now=a?.summary?.matches;
  if(label(a)!==label(b)||before!==now||a?.summary?.lastBarMatched!==b?.summary?.lastBarMatched)
   changed.push([key(a??b),label(b),label(a),before??'—',now??'—',a?.summary?.lastBarMatched?'Evet':'—']);
 }
 for(const row of list)add(row,reference.get(key(row)));
 if(rows.length===runs.find(r=>r.id===id)?.total)
  for(const [k,old] of reference)if(!seen.has(k)&&accept(old))add(null,old);
 target.textContent=changed.length+' farklı kayıt · Yalnız yüklenmiş sonuçlar karşılaştırılır.';
 paginate(changed.length);
 const t=el('table',''),head=t.createTHead().insertRow(),body=t.createTBody();
 for(const name of ['Seri','Önceki son sinyal','Seçili son sinyal','Önceki adet','Seçili adet','Son barda'])head.append(el('th',name));
 for(const fields of changed.slice(page*100,page*100+100)){
  const tr=body.insertRow();for(const x of fields)tr.insertCell().textContent=x;
 }
 const box=el('div','');box.className='grid';box.append(t);$('data').append(box);
}
$('compareRun').onchange=()=>{reference=null;page=0;render()};
$('compare').onclick=async()=>{
 const other=$('compareRun').value,current=id;
 if(!other)return;
 $('compare').disabled=true;
 try{
  const all=[];
  while(true){
   const result=await get('snapshot?id='+other+'&after='+all.length);
   if(id!==current||other!==$('compareRun').value)return;
   all.push(...result.rows);
   if(!result.rows.length||all.length>=result.state.done)break;
  }
  reference=new Map(all.map(r=>[key(r),r]));page=0;render();
 }catch(e){$('compareStatus').textContent=e.message}
 finally{$('compare').disabled=false}
};
function table(list){
 const box=el('div',''),t=el('table',''),head=t.createTHead().insertRow();
 box.className='scroll';
 columns.forEach(([label],i)=>{
  const button=el('button',label+(sort===i?(sign>0?' ↑':' ↓'):''));
  button.onclick=()=>{sign=sort===i?-sign:1;sort=i;page=0;render()};
  const th=el('th','');th.append(button);head.append(th);
 });
 const body=t.createTBody();
 for(const row of list){
  const tr=body.insertRow();
  columns.forEach(([,read],i)=>{
   const td=tr.insertCell(),x=read(row);
   td.textContent=x==null?'—':i===11?fmt(x):x;
   if(i===2&&row.status==='OK')td.replaceChildren(plotButton(row,row.symbol+' ↗'));
   if(i===5)td.className=row.summary?.lastBarMatched?'hit':row.status==='Error'?'fail':'';
   if((i===13||i===14)&&row.summary){
    const label=row.summary.schema[i===13?'first':'second'].label;
    td.textContent=label+' '+td.textContent;
   }
  });
 }
 box.append(t);$('data').append(box);
}
function accept(r){
 const n=$('recentBars').value,rate=$('rate').value,since=$('since').value;
 return (!n||(r.summary?.barsSinceMatch??Infinity)<+n)&&(!rate||(r.summary?.matchPercent??-1)>=+rate)&&
  (!since||(r.summary?.lastMatch?.time??'')>=since)&&['market','period','alias'].every(k=>!$(k).value||$(k).value===r[k])&&
  r.symbol.toUpperCase().includes($('symbol').value.trim().toUpperCase())&&(!$('last').checked||r.summary?.lastBarMatched)&&
  (!$('direction').value||direction(r)===$('direction').value)&&(r.summary?.matches??0)>=Number($('min').value);
}
function render(){
 $('data').replaceChildren();
 $('filters').hidden=tab===4;
 $('filters').style.display=tab===4?'none':'flex';
 $('tools').style.display=tab===4?'none':'flex';
 $('pager').style.display=[1,2,5,6].includes(tab)?'flex':'none';
 $('compareBox').hidden=tab!==6;
 $('csv').hidden=tab===6;
 const run=runs.find(r=>r.id===id);
 if(tab===4){$('data').append(el('pre',JSON.stringify(run?.profile??{},null,2)));return}
 filtered=rows.filter(r=>accept(r)&&(tab!==2||r.summary?.lastMatch));
 $('count').textContent=filtered.length+' / '+rows.length+' satır';
 if(sort>=0){
  const read=columns[sort][1];
  filtered.sort((a,b)=>{const x=read(a),y=read(b);return x==null?(y==null?0:1):y==null?-1:sign*(x<y?-1:x>y?1:0)});
 }else if(tab===0||tab===2){
  filtered.sort((a,b)=>(a.summary?.barsSinceMatch??Infinity)-(b.summary?.barsSinceMatch??Infinity)||a.number-b.number);
 }
 if(tab===6){compareTable(filtered);return}
 if(tab===5){heatmap(filtered);return}
 if(!filtered.length){$('data').append(el('p','Gösterilecek kayıt yok.'));$('pager').style.display='none';return}
 if(tab===0){
  for(const [name,list] of groups(filtered,'market')){
   $('data').append(el('h2',name+' · İlk '+Math.min(10,list.length)));table(list.slice(0,10));
  }
 }else if(tab===3){
  for(const [name,list] of groups(filtered,'alias')){
   const matches=list.reduce((a,r)=>a+(r.summary?.matches??0),0);
   $('data').append(el('h2',name),el('p',list.length+' seri · '+matches+' eşleşme · '+list.filter(x=>x.summary?.lastBarMatched).length+' son barda'));
  }
 }else{
  if(tab===2)$('data').append(el('p','Her seri ve sorgu için yalnız son eşleşme gösterilir.'));
  const pages=Math.ceil(filtered.length/100);
  page=Math.max(0,Math.min(page,pages-1));table(filtered.slice(page*100,page*100+100));
  $('page').textContent=(page+1)+' / '+pages;
  $('prev').disabled=page===0;$('next').disabled=page===pages-1;
 }
}
function selectRun(next){
 id=next;rows=[];page=0;sort=-1;reference=null;
 $('compareRun').replaceChildren(...runs.filter(r=>r.id!==id).map(r=>new Option(new Date(r.started).toLocaleString('tr-TR')+' · '+r.id.slice(0,6),r.id)));
 for(const name of ['workers','recent','summary','data'])$(name).replaceChildren();
}
async function update(){
 if(loading)return;
 loading=true;
 try{
  runs=await get('runs');
  if(!runs.length){$('notice').textContent='Henüz tarama yok. Konsoldan [17] ile başlatın.';return}
  if(follow||!runs.some(r=>r.id===id)){if(id!==runs[0].id)selectRun(runs[0].id)}
  if([...$('runs').options].map(o=>o.value).join()!==runs.map(r=>r.id).join()){
   $('runs').replaceChildren(...runs.map((r,i)=>new Option((i?'Arşiv':'Güncel')+' · '+new Date(r.started).toLocaleString('tr-TR'),r.id)));
  }
  $('runs').value=id;
  const selected=id,run=runs.find(r=>r.id===id);
  const {state,activity,rows:batch}=await get('snapshot?id='+id+'&after='+rows.length);
  if(selected!==id)return;
  rows.push(...batch);
  const secs=state.milliseconds/1000,percent=100*state.done/run.total;
  const eta=state.done&&state.status==='Running'?' · Kalan ~'+Math.round(secs*(run.total-state.done)/state.done)+' sn':'';
  $('summary').textContent=state.status+' · '+state.done+' / '+run.total+' · %'+fmt(percent)+' · '+fmt(secs)+' sn'+eta+
    ' · Başarılı '+rows.filter(r=>r.status==='OK').length+' · Atlanan '+rows.filter(r=>r.status==='Skipped').length+' · Hatalı '+rows.filter(r=>r.status==='Error').length;
  $('progress').firstElementChild.style.width=percent+'%';
  $('workers').replaceChildren(...activity.workers.map(w=>el('span','Ç'+w.slot+' · #'+w.first+' · '+key({...w,alias:w.strategy})+' · '+w.stage)));
  $('notice').textContent='';
  if(batch.length||!rows.length){
   $('recent').replaceChildren(...rows.slice(-5).reverse().map(r=>el('span','#'+r.number+' · '+key(r))));
   for(const [k,label] of [['market','Tüm piyasalar'],['period','Tüm periyotlar'],['alias','Tüm sorgular']])optionList(k,label);
   render();
  }
  if(rows.length<state.done)setTimeout(update,30);
 }catch(e){$('notice').textContent=e.message}
 finally{loading=false}
}
tabs.forEach((button,i)=>button.onclick=()=>{
 tab=i;page=0;sort=-1;tabs.forEach(b=>b.setAttribute('aria-current',String(b===button)));render();
});
$('filters').oninput=()=>{page=0;render()};
$('reset').onclick=()=>{for(const f of $('filters').querySelectorAll('input,select')){if(f.type==='checkbox')f.checked=false;else f.value=''}page=0;sort=-1;render()};
$('prev').onclick=()=>{page--;render()};$('next').onclick=()=>{page++;render()};
$('runs').onchange=()=>{follow=$('runs').selectedIndex===0;selectRun($('runs').value);update()};
$('refresh').onclick=update;
$('csv').onclick=()=>{
 function quote(v){
  let s=String(v??'');
  if(typeof v==='string'&&/^\s*[=+\-@]/.test(s))s="'"+s;
  return '"'+s.replaceAll('"','""')+'"';
 }
 const data=[columns.map(c=>c[0]),...filtered.map(r=>columns.map(c=>c[1](r)))];
 const url=URL.createObjectURL(new Blob(['\ufeff',data.map(line=>line.map(quote).join(';')).join('\r\n')],{type:'text/csv;charset=utf-8'}));
 const a=el('a','');a.href=url;a.download='QueryScanner_'+id+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);
};
update();setInterval(update,1500);
