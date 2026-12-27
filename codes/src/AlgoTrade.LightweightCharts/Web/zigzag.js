// Sadece ZigZag grafiği tarafından yüklenir. BarNo her zaman özgün serinin indeksidir.
window.createZigZag = function(api){
 const $=id=>document.getElementById(id);
 const {profiles,defaultVisible,left,right,count,archived,quality:defaultsQuality}=JSON.parse($('zzConfig').textContent);
 const dips=new Uint32Array(count),peaks=new Uint32Array(count);
 const colors=['#46dacc','#ffbd58','#b799ff','#77baff','#f981b6','#d5ed72','#ffb347','#7feab0','#f38b82','#8ae4fa','#fad889','#a5a3ff','#d39aff','#92dc85','#ffc0dc','#5ee4ff','#eb9370','#87edbd','#f3b3ff','#d2a376','#86d8ce','#b6ceff','#edf581'];
 function defaultSelection(){
  const selected=profiles.flatMap((v,k)=>defaultVisible.includes(v)?[k]:[]);
  if(defaultVisible.length&&!selected.length)selected.push(0);
  return selected;
 }
 const active=new Set(defaultSelection());
 let series=[],selected=-1,focus=[...active][0]??-1,markers=true;
 const bar=document.createElement('section');
 bar.id='zzBar';
 bar.innerHTML='<b>ZigZag</b><small>'+(archived?'Arşiv':'Koşum')+'</small>'+
  '<button id="zzMenu" aria-controls="zzOptions">ZigZag Profilleri</button><div id="zzKeys"></div>'+
  '<button id="zzOverview">Genel Değerlendirme</button><button id="zzQuality" disabled>Kalite</button><button id="zzTrend">Trend</button>'+
  '<button id="zzStats">İstatistikler</button><button id="zzReversals">Dönüş Analizi</button>'+
  '<label>En az <input id="zzMin" type="number" value="1" min="1" max="'+profiles.length+'"> profil</label>'+
  '<button id="zzPrev" title="Önceki dönüş">◀</button><button id="zzNext" title="Sonraki dönüş">▶</button>'+
  '<label>Bar <input id="zzNumber" type="number" min="0" max="'+(count-1)+'" placeholder="No"></label>'+
  '<button id="zzGo">Git</button><button id="zzDetail">Komşular</button><span id="zzStatus">Dönüşler yükleniyor…</span>';
 const options=document.createElement('section');
 options.id='zzOptions';options.popover='auto';
 options.innerHTML='<div class="chartGrip"><strong>ZigZag Profilleri</strong><span id="zzCount"></span><button id="zzDismiss" aria-label="Kapat">×</button></div>'+
  '<div id="zzBulk"><button id="zzDefaults" title="Yapılandırmadaki görünür profillere dön">Defaults</button><button id="zzAll">Tümünü Göster</button><button id="zzNone">Tümünü Gizle</button>'+
  '<button id="zzFilter" aria-controls="zzFilterForm" aria-expanded="false">Filtre</button><button id="zzExport">Export</button></div>'+
  '<form id="zzFilterForm" hidden><label>Sapma (%) <select id="zzCompare">'+
  '<option value="lt">Altı (&lt;)</option><option value="le">Altı veya eşit (≤)</option>'+
  '<option value="eq">Eşit (=)</option><option value="ge">Üstü veya eşit (≥)</option>'+
  '<option value="gt">Üstü (&gt;)</option><option value="range" selected>Arasında (dahil)</option></select></label>'+
  '<input id="zzLimit" aria-label="Sapma yüzdesi" inputmode="decimal" placeholder="0,5">'+
  '<label id="zzUpper">– <input id="zzMax" aria-label="Üst sınır" inputmode="decimal" placeholder="3"></label>'+
  '<button type="submit" id="zzApply">Grafiğe uygula</button><button type="button" id="zzClear">Temizle</button>'+
  '<output id="zzMatches" aria-live="polite"></output></form><div id="zzList"></div>'+
  '<label><input id="zzMarkers" type="checkbox" checked> Dip ve tepe işaretleri</label>'+
  '<p>Alt panelde tüm profilleri veya yalnızca OHLC üzerinde görünür profilleri sayabilirsiniz. Kalite filtresi iki seçimde de uygulanır. Yeşil dipler sıfırın altında, kırmızı tepeler üstündedir. Birleştirilmiş mumlarda her yönün en yüksek sayısı gösterilir.</p>';
 const info=document.createElement('section');
 info.id='zzInfo';info.hidden=true;
 const rowsPerColumn=15;
 options.style.setProperty('--zzColumns',Math.ceil(profiles.length/rowsPerColumn));
 options.style.setProperty('--zzRows',Math.min(profiles.length,rowsPerColumn));
 document.body.append(bar,options,info);
 const trend=document.createElement('dialog');
 trend.id='zzTrendDialog';
 trend.innerHTML=`<div class="zqHead chartGrip"><strong></strong><button type="button" id="zzTrendClose" aria-label="Kapat" title="Kapat">×</button></div>
  <output></output><div id="zzTrendRows"></div>
  <small>Son iki teyitli tepe ve dip karşılaştırılır. HH + HL yükseliş, LH + LL düşüş.
  BOS trend yönünde, CHoCH ters yönde kapanışla kırılımdır. Kalite filtreleri uygulanmaz.</small>`;
 document.body.append(trend);
 $('zzTrendClose').onclick=()=>trend.close();
 $('zzTrend').onclick=async()=>{
  if(!api.ready()||!series.length)return;
  const n=selected<0?count-1:selected;
  const summary=trend.querySelector('output'),body=$('zzTrendRows');
  trend.querySelector('strong').textContent='Trend · #'+n+' · '+api.date(n);
  summary.textContent='Hesaplanıyor…';body.replaceChildren();trend.showModal();
  $('zzTrend').disabled=true;
  try{
   const response=await fetch('/zigzag/trend?bar='+n,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(profiles)});
   const rows=await response.json();
   if(!response.ok)throw Error(rows);
   const names={Up:'Yükseliş',Down:'Düşüş',Flat:'Yatay','':'—'};
   const up=rows.filter(r=>r.direction==='Up').length,down=rows.filter(r=>r.direction==='Down').length;
   const flat=rows.filter(r=>r.direction==='Flat').length;
   const net=up-down;
   summary.textContent=(net>0?'Yükseliş':net<0?'Düşüş':'Yön yok')+' · Güç %'+(100*Math.abs(net)/rows.length).toFixed(1)+
    ' · '+up+' ↑   '+down+' ↓   '+flat+' yatay · '+(rows.length-up-down-flat)+' yetersiz';
   summary.title='Güç = 100 × |yükselen − düşen| / toplam profil';
   body.innerHTML='<table><thead><tr><th>Profil</th><th>Tepe</th><th>Dip</th><th>Trend</th><th>Süre (bar)</th><th>Son kırılım</th></tr></thead><tbody>'+
    rows.map(r=>'<tr><td>%'+r.profile+'</td><td>'+(r.peak||'—')+'</td><td>'+(r.dip||'—')+'</td><td class="zt'+r.direction+'">'+
     names[r.direction]+'</td><td>'+(r.duration||'—')+'</td><td>'+(r.breakBar==null?'—':r.lastBreak+' #'+r.breakBar)+'</td></tr>').join('')+'</tbody></table>';
  }catch(error){summary.textContent=error.message;}
  finally{$('zzTrend').disabled=false;}
 };
 $('zzMenu').onclick=()=>options.togglePopover();
 $('zzDismiss').onclick=()=>options.hidePopover();
 options.addEventListener('beforetoggle',e=>{
  if(e.newState==='open')for(const prop of ['left','top','right','bottom','margin'])options.style.removeProperty(prop);
 });
 const original=profiles.slice();
 const styles=profiles.map((v,k)=>({color:colors[k]??'#'+((k*1375687)&0xffffff).toString(16).padStart(6,'0'),width:2,line:0,markers:true}));
 const defaults=structuredClone(styles);
 const color=k=>styles[k].color;
 const settings=document.createElement('section');
 settings.id='zzSettings';settings.popover='auto';
 settings.innerHTML='<form><strong class="chartGrip"></strong>'+
  '<label>Sapma (%) <input name="deviation" type="number" min="0" step="any" required></label>'+
  '<label>Renk <input type="color" name="color"></label>'+
  '<label>Kalınlık (px) <input name="width" type="number" min="1" max="6" step="1" required></label>'+
  '<label>Çizgi <select name="line"><option>Düz</option><option>Noktalı</option><option>Kesik</option></select></label>'+
  '<label>Dip ve tepe işaretleri <input name="markers" type="checkbox"></label>'+
  '<small>Yalnızca bu grafik değişir. Kayıtlı analiz korunur.</small><output></output>'+
  '<div class="zzFooter"><button type="button">Sıfırla</button><button type="button">İptal</button><button type="submit">Uygula</button></div></form>';
 document.body.append(settings);
 const form=settings.firstChild,fields=form.elements,message=form.querySelector('output');
 let editing=-1,saving=false;
 function fill(v,style){
  fields.deviation.value=v;fields.color.value=style.color;fields.width.value=style.width;
  fields.line.selectedIndex=style.line;fields.markers.checked=style.markers;message.textContent='';
 }
 function edit(k){
  if(saving||!series[k])return;
  (options.matches(':popover-open')?options:document.body).append(settings);
  editing=k;settings.querySelector('strong').textContent='ZigZag '+label(k)+' · Ayarlar';
  fill(profiles[k],styles[k]);settings.showPopover();
 }
 form.onkeydown=e=>e.stopPropagation();
 const buttons=form.querySelectorAll('button');
 buttons[0].onclick=()=>fill(original[editing],defaults[editing]);
 buttons[1].onclick=()=>settings.hidePopover();
 const countScope=document.createElement('select');
 countScope.id='zzCountScope';
 countScope.setAttribute('aria-label','Dip ve tepe sayımına katılan profiller');
 countScope.add(new Option('Tüm profiller','all'));
 countScope.add(new Option('Görünür profiller','visible'));
 countScope.title='Görünür profiller yalnızca OHLC üzerinde açık çizgileri sayar.';
 countScope.onkeydown=e=>e.stopPropagation();
 countScope.onchange=()=>{recount();show();};
 const visibleOnly=()=>countScope.value==='visible';
 const visible=k=>!groupHidden&&active.has(k);
 function recount(){
  dips.fill(0);peaks.fill(0);
  series.forEach((s,k)=>{
   if(visibleOnly()&&!visible(k))return;
   for(let j=0;j<s.length;j+=2)(s[j]>0?peaks:dips)[Math.abs(s[j])-1]++;
  });
  if(api.ready()){api.recount();api.refreshCopies();}
 }
 const quality=window.createZigZagQuality(profiles,defaultsQuality,next=>{
  series=next;
  if(api.ready())refresh(true);
  else recount();
 });
 window.setupZigZagAnalysis(api,profiles,quality,()=>selected<0?count-1:selected,select);
 form.onsubmit=async e=>{
  e.preventDefault();if(saving)return;
  const k=editing,v=fields.deviation.valueAsNumber;
  if(!Number.isFinite(v)||v<=0||profiles.some((x,i)=>k!==i&&x===v)){
   message.textContent='Benzersiz ve pozitif bir sapma girin.';return;
  }
  const next={color:fields.color.value,width:fields.width.valueAsNumber,line:fields.line.selectedIndex,markers:fields.markers.checked};
  try{
   saving=true;buttons[2].disabled=true;
   if(v!==profiles[k]){
    message.textContent='Hesaplanıyor…';
    const pending=profiles.slice();pending[k]=v;
    if(!await quality.apply(quality.current(),pending,()=>settings.matches(':popover-open')))return;
   }
   styles[k]=next;syncRows();keys();refreshTree();show();api.redraw();api.refreshCopies();
   message.textContent='';settings.hidePopover();
  }catch(err){message.textContent=err.message;}
  finally{saving=false;buttons[2].disabled=false;}
 };
 const label=k=>'%'+profiles[k];
 const price=(i,high)=>api.value(high?2:3,i);
 const index=(s,j)=>Math.abs(s[j*2])-1;
 function lower(s,i){
  let l=0,r=s.length/2;
  while(l<r){const m=(l+r)>>>1;if(index(s,m)<i)l=m+1;else r=m;}
  return l;
 }
 const percent=new Intl.NumberFormat('en-US',{style:'percent',minimumFractionDigits:2,maximumFractionDigits:2,signDisplay:'exceptZero',useGrouping:false});
 function pivotText(s,j){
  const current=price(index(s,j),s[j*2]>0);
  const change=quality.metric(s,j).change;
  return api.num(current)+(Number.isFinite(change)?' · '+percent.format(change/100):'');
 }
 const rows=[],removed=new Set();
 let groupHidden=false,group;
 function refresh(force=false){
  if(force||visibleOnly())recount();
  selectedLines=[];hover([]);keys();syncRows();refreshTree();show();api.redraw();
 }
 function selectAll(on){
  active.clear();groupHidden=false;
  if(on){
   removed.clear();profiles.forEach((_,k)=>active.add(k));
  }
  focus=on?0:-1;
  refresh();
 }
 const filter=$('zzFilterForm'),compare=$('zzCompare'),limit=$('zzLimit'),upper=$('zzMax');
 function readPercent(field){
  const text=field.value.trim().replace(',','.');
  return /^(?:[0-9]+(?:[.][0-9]*)?|[.][0-9]+)$/.test(text)?Number(text):NaN;
 }
 function filterProfiles(){
  const op=compare.value,range=op==='range';
  $('zzUpper').hidden=!range;
  const a=readPercent(limit),b=readPercent(upper);
  const empty=filter.hidden||(!limit.value.trim()&&(!range||!upper.value.trim()));
  const valid=Number.isFinite(a)&&(!range||Number.isFinite(b)&&a<=b);
  const selected=[];
  profiles.forEach((v,k)=>{
   const match=empty||valid&&({lt:v<a,le:v<=a,eq:v===a,ge:v>=a,gt:v>a,range:v>=a&&v<=b})[op];
   rows[k].row.hidden=!match;
   if(match)selected.push(k);
  });
  options.style.setProperty('--zzRows',Math.max(1,Math.min(selected.length,rowsPerColumn)));
  $('zzMatches').textContent=empty?'':!valid?(range?'Geçerli bir alt ve üst sınır girin.':'Geçerli bir yüzde girin.'):
   selected.length?selected.length+' profil':'Eşleşen profil yok.';
  $('zzApply').disabled=empty||!selected.length;
  return selected;
 }
 const dialog=document.createElement('dialog');
 dialog.id='zzExportDialog';dialog.setAttribute('aria-labelledby','zzExportTitle');
 dialog.innerHTML=`<form>
  <strong class="chartGrip" id="zzExportTitle">ZigZag Export</strong>
  <label>Profiller<select id="zzScope"><option value="all">Tüm profiller</option>
   <option value="active">OHLC üzerinde görünür profiller</option><option value="filtered">Filtreye uyan profiller</option></select></label>
  <label>Bar aralığı<select id="zzRange"><option value="all">Tüm barlar</option>
   <option value="view">Ekranda görünen barlar</option><option value="manual">BarNo ile seç</option></select></label>
  <div class="zzBounds"><label>Başlangıç<input id="zzFrom" type="number" min="0" required></label>
   <label>Bitiş<input id="zzTo" type="number" min="0" required></label>
   <button type="button" id="zzPick">Grafikten seç</button></div>
  <fieldset><legend>Dosyalar</legend><label><input type="checkbox" id="zzLists" checked>ZigZagPivotLists</label>
   <label><input type="checkbox" id="zzPivots" checked>ZigZagPivots</label>
   <label><input type="checkbox" id="zzNeighbors">ZigZagNeighbors</label></fieldset>
  <fieldset><legend>Biçim</legend><label><input type="checkbox" id="zzCsv" checked>CSV</label>
   <label><input type="checkbox" id="zzTxt" checked>TXT</label></fieldset>
  <label><input type="checkbox" id="zzQualityExport">Kalite filtresini uygula ve dönüş ölçümlerini ekle</label>
  <small id="zzQualityNote"></small>
  <output id="zzExportSummary"></output><output role="status" id="zzExportStatus"></output>
  <div class="zzFooter"><button type="button" id="zzExit">Kapat</button><button id="zzSave">Export</button></div>
 </form>`;
 document.body.append(dialog);
 const exportForm=dialog.firstChild,scope=$('zzScope'),range=$('zzRange'),start=$('zzFrom'),end=$('zzTo');
 const status=$('zzExportStatus'),save=$('zzSave');
 let exporting=false;
 start.max=end.max=count-1;
 function selection(){
  const chosen=profiles.filter((_,k)=>scope.value==='all'||(scope.value==='active'?visible(k):!rows[k].row.hidden));
  return {profiles:chosen,startBar:start.valueAsNumber,endBar:end.valueAsNumber,
   lists:$('zzLists').checked,pivots:$('zzPivots').checked,neighbors:$('zzNeighbors').checked,
   csv:$('zzCsv').checked,txt:$('zzTxt').checked,
   quality:$('zzQualityExport').checked?quality.current():null,
   referenceProfiles:$('zzQualityExport').checked?profiles:null};
 }
 function summarize(){
  if(exporting)return;
  status.textContent='';
  const q=selection(),n=q.endBar-q.startBar+1;
  $('zzQualityNote').textContent=q.quality?
   'İki sınır dahil. Ortaklık tüm profillerle hesaplanır. '+(q.pivots?'Ölçümler ZigZagPivots tablosuna eklenir.':'Ölçüm sütunları için ZigZagPivots seçin.'):
   'İki sınır dahil. Seçilen profillerin ham dönüşleri yazılır.';
  const problem=!q.profiles.length?'Profil seçin.':!Number.isInteger(q.startBar)||!Number.isInteger(q.endBar)||q.startBar<0||q.endBar>=count||n<1?
   'Bar aralığını kontrol edin.':!q.csv&&!q.txt?'Dosya biçimi seçin.':!q.lists&&!q.pivots&&!q.neighbors?'Tablo seçin.':'';
  save.disabled=!!problem;
  $('zzExportSummary').textContent=problem||q.profiles.length+' profil · '+n.toLocaleString('tr-TR')+' bar · '+
    (q.lists+q.pivots+q.neighbors)*(q.csv+q.txt)+' veri dosyası + ExportConfig.json';
 }
 function bounds(pair){
  if(pair){start.value=pair[0];end.value=pair[1]-1;}
  start.readOnly=end.readOnly=range.value!=='manual';
  summarize();
 }
 range.onchange=()=>bounds(range.value==='view'?api.visibleBars():range.value==='all'?[0,count]:null);
 exportForm.oninput=summarize;
 exportForm.onkeydown=e=>e.stopPropagation();
 $('zzExport').onclick=()=>{
  if(!series.length)return;
  options.hidePopover();
  scope.options[2].disabled=$('zzApply').disabled;
  scope.value=!scope.options[2].disabled?'filtered':active.size&&!groupHidden?'active':'all';
  $('zzQualityExport').checked=quality.filtered();
  range.value='all';bounds([0,count]);dialog.showModal();
 };
 $('zzPick').onclick=()=>{
  dialog.close();
  api.pickBars(pair=>{
   if(pair){range.value='manual';bounds(pair);}
   dialog.showModal();
  });
 };
 dialog.oncancel=e=>{if(exporting)e.preventDefault();};
 $('zzExit').onclick=()=>dialog.close();
 exportForm.onsubmit=async e=>{
  e.preventDefault();if(exporting||save.disabled)return;
  const request=selection();
  exporting=true;status.textContent='Dosyalar yazılıyor…';
  const controls=[...exportForm.querySelectorAll('button,input,select')];
  controls.forEach(el=>el.disabled=true);
  try{
   const response=await fetch('/zigzag/export',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(request)});
   const result=await response.json();
   status.textContent=response.ok?'Kaydedildi · '+result.path:String(result);
  }catch{status.textContent='Export tamamlanamadı. Grafik bağlantısını kontrol edin.';}
  finally{exporting=false;controls.forEach(el=>el.disabled=false);}
 };
 function clearFilter(){
  limit.value=upper.value='';filterProfiles();
 }
 $('zzFilter').onclick=()=>{
  filter.hidden=!filter.hidden;
  $('zzFilter').setAttribute('aria-expanded',String(!filter.hidden));
  filterProfiles();
  if(!filter.hidden)limit.focus();
 };
 filter.onkeydown=e=>e.stopPropagation();
 filter.oninput=filterProfiles;
 compare.onchange=filterProfiles;
 $('zzClear').onclick=()=>{clearFilter();limit.focus();};
 filter.onsubmit=e=>{
  e.preventDefault();
  const selected=filterProfiles();
  if($('zzApply').disabled)return;
  showSelection(selected);
 };
 function showSelection(selected){
  active.clear();groupHidden=false;
  for(const k of selected){active.add(k);removed.delete(k);}
  focus=selected[0]??-1;refresh();
 }
 $('zzDefaults').onclick=()=>{clearFilter();showSelection(defaultSelection());};
 $('zzAll').onclick=()=>{clearFilter();selectAll(true);};
 $('zzNone').onclick=()=>selectAll(false);
 function setVisible(k,on){
  if(on){removed.delete(k);groupHidden=false;active.add(k);focus=k;}
  else{active.delete(k);if(k===focus)focus=active.values().next().value??-1;}
  refresh();
 }
 function value(k,i){
  const s=series[k];
  if(!s||!api.raw()||!Number.isInteger(i))return NaN;
  return lineValue(s,i,lower(s,i+1)-1);
 }
 function lineValue(s,i,j){
  if(j<0)return NaN;
  const n=index(s,j),p=price(n,s[2*j]>0);
  if(n===i)return p;
  if(j+1>=s.length/2)return NaN;
  const b=index(s,j+1);
  return p+(price(b,s[2*j+2]>0)-p)*(i-n)/(b-n);
 }
 const items=profiles.map((_,k)=>({
  id:'zigzag:'+k,kind:'zigzag',k,get name(){return 'ZigZag '+label(k);},
  panel:{id:'price',name:'OHLC',get lines(){return [[label(k),color(k),i=>value(k,i)]];},
   get style(){return {values:true,color0:color(k),width:styles[k].width,axis:false};}}
 }));
 let lastBar=-1,refreshTree=()=>{};
 function eachProfile(add){
  profiles.forEach((v,k)=>add('ZigZag '+label(k),active.has(k),()=>setVisible(k,!active.has(k)),k));
 }
 function updateRows(i){
  lastBar=i;
  for(const k of active){
   const s=series[k],row=rows[k];
   if(!row||!s)continue;
   let text='—';
   if(api.raw()&&i>=0){
    const j=lower(s,i+1)-1;
    if(j>=0){
     const n=index(s,j),high=s[2*j]>0;
     text=(high?'T ':'D ')+api.num(price(n,high));
     if(j>0&&index(s,j-1)===n)text=(high?'D ':'T ')+api.num(price(n,!high))+' / '+text;
     if(n===i)text='● '+text;
    }
   }
   if(row.output.textContent!==text)row.output.textContent=text;
  }
 }
 function setEye(button,path,name,visible){
  button.title=visible?'Gizle':'Göster';
  button.setAttribute('aria-label',name+' · '+button.title);
  button.setAttribute('aria-pressed',String(visible));
  button.querySelector('path').setAttribute('d',path+(visible?'':'M3 3l18 18'));
 }
 function syncRows(){
  if(!group)return;
  const shown=!groupHidden&&active.size>0;
  setEye(group.eye,group.path,'ZigZag Profilleri',shown);
  group.row.classList.toggle('muted',!shown);
  group.output.textContent=(shown?active.size:0)+' / '+profiles.length;
  $('zzCount').textContent=active.size+' / '+profiles.length+' seçili'+(groupHidden?' · Grup gizli':'');
  eachProfile((name,visible,toggle,k)=>{
   const {row,eye,output,title,remove}=rows[k];
   title.textContent=name;title.style.color=output.style.color=color(k);
   row.classList.toggle('removed',removed.has(k));
   row.classList.toggle('muted',!visible);
   output.hidden=!visible;
   remove.title=removed.has(k)?'Geri ekle':'Kaldır';
   remove.setAttribute('aria-label',name+' · '+remove.title);
   remove.innerHTML=removed.has(k)?'+':group.trash;
   setEye(eye,group.path,name,visible);
  });
  filterProfiles();updateRows(lastBar);
 }
 function mountRows(host,actionFactory,path,drawTree,drag){
  refreshTree=drawTree;
  const row=document.createElement('div'),title=document.createElement('span');
  const actions=document.createElement('div'),output=document.createElement('output');
  row.className='studyRow';row.id='zzGroup';row.tabIndex=0;
  title.textContent='ZigZag Profilleri';actions.className='studyActions';
  const action=actionFactory(actions);
  const eye=action('eye','Gizle',()=>{
   if(!active.size)selectAll(true);
   else{groupHidden=!groupHidden;refresh();}
  });
  const gear=action('settings','ZigZag ayarları',()=>options.showPopover());
  title.onclick=()=>gear.click();
  row.append(title,actions,output);host.append(row);
  group={row,output,eye,path};
  eachProfile((name,visible,toggle,k)=>{
   const entry=document.createElement('div'),handle=document.createElement('span');
   const buttons=document.createElement('div'),value=document.createElement('output');
   entry.className='zzStudy';buttons.className='studyActions';
   value.title='Son dönüş · D dip, T tepe, ● imlecin bulunduğu barda dönüş';
   const button=actionFactory(buttons);
   const show=button('eye','Gizle',toggle);
   button('settings',name+' · Ayarlar',()=>edit(k));
   const remove=button('remove','Kaldır',()=>{
    const restore=removed.has(k);
    if(!restore)removed.add(k);
    setVisible(k,restore);
   });
   group.trash=remove.innerHTML;
   entry.append(handle,value,buttons);$('zzList').append(entry);
   rows[k]={row:entry,eye:show,output:value,title:handle,remove};
   drag(handle,()=>items[k],'price');
  });
  syncRows();
 }
 function keys(){
  $('zzKeys').replaceChildren();
  for(const k of active){
   const b=document.createElement('button');
   b.textContent=label(k);b.style.color=color(k);b.title='Önceki ve sonraki dönüş için bu profili seç';
   b.classList.toggle('focus',focus===k);
   b.onclick=()=>{focus=k;keys();show();api.redraw();};
   $('zzKeys').append(b);
  }
  $('zzPrev').disabled=$('zzNext').disabled=focus<0;
 }
 keys();
 $('zzMarkers').onchange=e=>{markers=e.target.checked;api.redraw();};
 function show(){
  if(selected<0||!api.ready())return;
  const n=selected;
  $('zzStatus').textContent='#'+n+(quality.filtered()?' · Geçen ':' · ')+dips[n]+'D / '+peaks[n]+'T · Skor '+(peaks[n]-dips[n]);
  if(info.hidden)return;
  const events=[];
  if(!groupHidden)for(const k of active){
   const s=series[k];if(!s)continue;
   for(let j=lower(s,n);j<s.length/2&&index(s,j)===n;j++){
    const high=s[2*j]>0,confirm=s[2*j+1];
    events.push('<div style="color:'+color(k)+'">'+label(k)+' · '+(high?'Tepe':'Dip')+' '+pivotText(s,j)+
     ' · '+(confirm<0?'Teyitsiz':'Teyit #'+confirm+' (+'+(confirm-n)+')')+'</div>'+quality.details(s,j));
   }
  }
  let html='<div class="zzTitle chartGrip"><strong>#'+n+' · '+api.date(n)+'</strong><button id="zzClose">×</button></div>'+
   (selectedLines.length?'<div class="zzLines">'+lineNames(selectedLines)+'</div>':'')+
   (events.join('')||'<small>Görünür profillerde bu barda dönüş yok.</small>')+
   '<table><thead><tr><th>Bar</th><th>No</th><th>Low</th><th>Close</th><th>High</th></tr></thead><tbody>';
  for(let i=Math.max(0,n-left);i<=Math.min(count-1,n+right);i++){
   html+='<tr'+(i===n?' class="origin"':'')+'><td>'+(i>n?'+':'')+(i-n)+'</td><td>'+i+'</td>'+
    [3,4,2].map(field=>'<td>'+api.num(api.value(field,i))+'</td>').join('')+'</tr>';
  }
  info.innerHTML=html+'</tbody></table><small>Dip '+dips[n]+' · Tepe '+peaks[n]+' · '+(visibleOnly()?(groupHidden?0:active.size):profiles.length)+' profil</small>';
  $('zzClose').onclick=()=>{info.hidden=true;};
 }
 function select(i,center,lines=[]){
  if(!api.ready()||!Number.isInteger(i)||i<0||i>=count)return;
  selectedLines=lines;
  if(lines.length&&active.has(lines[0])){focus=lines[0];keys();}
  selected=i;$('zzNumber').value=i;
  if(center)api.go(i);
  info.hidden=false;show();api.redraw();
 }
 function move(direction){
  const s=series[focus];if(!s||!api.ready())return;
  const i=selected<0?api.center():selected;
  let j=direction<0?lower(s,i)-1:lower(s,i+1);
  if(j>=0&&j<s.length/2){
   select(index(s,j),true);return;
  }
  $('zzStatus').textContent='Bu yönde eşleşen dönüş yok.';
 }
 $('zzPrev').onclick=()=>move(-1);$('zzNext').onclick=()=>move(1);
 $('zzGo').onclick=()=>select($('zzNumber').valueAsNumber,true);
 $('zzNumber').onkeydown=e=>{if(e.key==='Enter')$('zzGo').click();};
 bar.onkeydown=e=>e.stopPropagation();
 $('zzDetail').onclick=()=>{
  if(!info.hidden)info.hidden=true;
  else select(selected<0?api.center():selected,false);
 };
 async function load(){
  if(!series.length){
   await quality.apply(quality.current());
   $('zzStatus').textContent='Bir muma tıklayın';
  }
 }
 // Her panelin son çizilen ekran koordinatlarını kullan. Seyreltilmiş çizimle seçim aynı kalır.
 const traces=new WeakMap(),hint=document.createElement('div');
 hint.id='zzHover';hint.hidden=true;document.body.append(hint);
 let selectedLines=[];
 function beginPane(pane){traces.set(pane,[]);}
 function near(pane,x,y){
  const hits=[];
  if(!groupHidden&&api.ready())for(const {k,points} of traces.get(pane)??[]){
   const radius=5+styles[k].width/2;
   let lo=0,hi=points.length,best=Infinity;
   while(lo<hi){const m=(lo+hi)>>>1;if(points[m].u<x-radius)lo=m+1;else hi=m;}
   for(let i=Math.max(0,lo-1);i<points.length&&points[i].u<=x+radius;i++){
    const a=points[i],b=points[i+1]??a,dx=b.u-a.u,dy=b.y-a.y;
    const t=Math.max(0,Math.min(1,((x-a.u)*dx+(y-a.y)*dy)/(dx*dx+dy*dy||1)));
    best=Math.min(best,Math.hypot(x-a.u-t*dx,y-a.y-t*dy));
   }
   if(best<=radius)hits.push({k,best});
  }
  return hits.sort((a,b)=>a.best-b.best).map(hit=>hit.k);
 }
 function lineNames(lines){
  return lines.map(k=>'<span style="color:'+color(k)+'">ZigZag '+label(k)+'</span>').join('');
 }
 function hover(lines,x,y){
  hint.hidden=!lines.length;
  if(lines.length){
   const html=lineNames(lines);
   if(hint.dataset.labels!==html){hint.innerHTML=html;hint.dataset.labels=html;}
   const w=hint.offsetWidth,h=hint.offsetHeight;
   hint.style.left=Math.max(4,x+w+20>innerWidth?x-w-14:x+14)+'px';
   hint.style.top=Math.max(4,y+h+20>innerHeight?y-h-14:y+14)+'px';
  }
 }
 function draw(pane,target,buckets,ts,source,copy=null){
  if(groupHidden||!api.ready()||!buckets.length||!series.length)return;
  const range=ts.getVisibleLogicalRange();if(!range)return;
  const a=Math.max(0,Math.floor(range.from)),b=Math.min(buckets.length-1,Math.ceil(range.to));
  if(b<a)return;
  const first=buckets[a].start,last=buckets[b].end;
  const spacing=ts.options().barSpacing;
  const x0=ts.logicalToCoordinate(a);
  if(x0==null)return;
  function x(i){
   let l=a,r=b;
   while(l<r){const mid=(l+r)>>1;if(buckets[mid].end<=i)l=mid+1;else r=mid;}
   const bucket=buckets[l];
   return x0+spacing*(l-a+(i-bucket.start+.5)/(bucket.end-bucket.start)-.5);
  }
  target.useMediaCoordinateSpace(({context:g,mediaSize})=>{
   g.save();
   if(copy===null&&selected>=0&&selected+right>=first&&selected-left<last){
    const start=x(selected-left-.5),end=x(selected+right+.5);
    g.fillStyle='#70baff22';g.fillRect(start,0,end-start,mediaSize.height);
    g.strokeStyle='#c2deff';g.lineWidth=1;g.setLineDash([4,4]);
    g.beginPath();g.moveTo(x(selected),0);g.lineTo(x(selected),mediaSize.height);g.stroke();g.setLineDash([]);
   }
   for(const k of copy===null?active:[copy]){
    const s=series[k],points=[];
    let j=lower(s,first)-1;
    let prev=-Infinity;
    for(j=Math.max(0,j);j<s.length/2;j++){
     const i=index(s,j),u=x(i);
     if(i<last&&u-prev<.65&&i!==selected&&spacing/(buckets[a].end-buckets[a].start)<1)continue;
     const high=s[2*j]>0,y=source.priceToCoordinate(price(i,high));
     if(y!=null){points.push({u,y,i,j,high,open:s[2*j+1]<0});prev=u;}
     if(i>=last)break;
    }
    traces.get(pane).push({k,points});
    g.setLineDash([[],[2,3],[8,5]][styles[k].line]);g.lineWidth=styles[k].width;g.strokeStyle=color(k);g.lineJoin='round';g.beginPath();
    points.forEach(({u,y},j)=>{if(j)g.lineTo(u,y);else g.moveTo(u,y);});g.stroke();
    g.setLineDash([]);
    if(markers&&styles[k].markers)for(const point of points){
     const {u,y,i,high,open}=point;
     if(i<first||i>=last||points.length>220&&i!==selected)continue;
     g.beginPath();g.arc(u,y,i===selected?5:3,0,Math.PI*2);
     g.fillStyle=open?'#111d2d':high?'#ff7389':'#39e4bc';g.fill();
     g.strokeStyle=color(k);g.lineWidth=1;g.stroke();
     if((k===focus||copy!==null)&&(points.length<18||i===selected)){
      g.fillStyle=color(k);g.font='bold 11px Segoe UI';g.textAlign='center';
      const text='#'+i+' · '+pivotText(s,point.j),half=g.measureText(text).width/2+4;
      const tx=Math.max(half,Math.min(mediaSize.width-half,u)),ty=y+(high?-10:17);
      g.strokeStyle='#0c1420';g.lineWidth=3;g.strokeText(text,tx,ty);g.fillText(text,tx,ty);
     }
    }
   }
   g.restore();
  });
 }
 function bucketValue(line,bar){
  let best=0;
  for(let i=bar.start;i<bar.end;i++)best=Math.max(best,(line?peaks:dips)[i]);
  return api.raw()?(!line&&best?-best:best):NaN;
 }
 function copyColumns(first,copies){
  const columns=[];
  series.forEach((s,k)=>{
   if(groupHidden||(!active.has(k)&&!copies.has(k)))return;
   let j=lower(s,first),mask=0;
   const name='ZZ '+label(k);
   columns.push([name,i=>{
    mask=0;
    while(j<s.length/2&&index(s,j)===i){mask|=s[2*j]>0?2:1;j++;}
    return lineValue(s,i,j-1);
   }],[name+' Dip/Tepe',()=>[0,-1,1,2][mask]]);
  });
  return columns;
 }
 return {selectedBar:()=>selected<0?null:selected,copyColumns,countScope,load,beginPane,draw,near,hover,select,setVisible,edit,bucketValue,mountRows,updateRows,eachProfile,counts:[['Dip','#23c6a4',i=>api.raw()?(-dips[i]||0):NaN,true],
  ['Tepe','#fa6578',i=>api.raw()?peaks[i]:NaN,true]]};
};
