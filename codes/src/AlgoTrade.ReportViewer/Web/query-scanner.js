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
 ['Değer 2',r=>r.summary?.lastMatch?.result.second],['Açıklama',r=>r.message]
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
   if(i===5)td.className=row.summary?.lastBarMatched?'hit':row.status==='Error'?'fail':'';
   if((i===13||i===14)&&row.summary){
    const label=row.summary.schema[i===13?'first':'second'].label;
    td.textContent=label+' '+td.textContent;
   }
  });
 }
 box.append(t);$('data').append(box);
}
function render(){
 $('data').replaceChildren();
 $('filters').hidden=tab===4;
 $('filters').style.display=tab===4?'none':'flex';
 $('tools').style.display=tab===4?'none':'flex';
 $('pager').style.display=tab===1||tab===2?'flex':'none';
 const run=runs.find(r=>r.id===id);
 if(tab===4){$('data').append(el('pre',JSON.stringify(run?.profile??{},null,2)));return}
 const symbol=$('symbol').value.trim().toUpperCase();
 filtered=rows.filter(r=>['market','period','alias'].every(k=>!$(k).value||$(k).value===r[k])
  &&r.symbol.toUpperCase().includes(symbol)&&(!$('last').checked||r.summary?.lastBarMatched)
  &&(!$('direction').value||direction(r)===$('direction').value)
  &&(r.summary?.matches??0)>=Number($('min').value)&&(tab!==2||r.summary?.lastMatch));
 $('count').textContent=filtered.length+' / '+rows.length+' satır';
 if(sort>=0){
  const read=columns[sort][1];
  filtered.sort((a,b)=>{const x=read(a),y=read(b);return x==null?(y==null?0:1):y==null?-1:sign*(x<y?-1:x>y?1:0)});
 }else if(tab===0||tab===2){
  filtered.sort((a,b)=>(a.summary?.barsSinceMatch??Infinity)-(b.summary?.barsSinceMatch??Infinity)||a.number-b.number);
 }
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
 id=next;rows=[];page=0;sort=-1;
 for(const name of ['workers','recent','summary','data'])$(name).replaceChildren();
}
async function update(){
 if(loading)return;
 loading=true;
 try{
  runs=await get('runs');
  if(!runs.length){$('notice').textContent='Henüz tarama yok. Konsoldan [15] ile başlatın.';return}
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
