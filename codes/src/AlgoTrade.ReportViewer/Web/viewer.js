'use strict';
const $=id=>document.getElementById(id), view=$('view'), archive=$('archive');
const pages=[
 ['Genel Bakış','M2 3v18h20M4 16l5-6 4 3 8-9'],
 ['GenelBakış2','M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',true],
 ['İşlem Geçmişi','M4 4h16v16H4z M4 9h16M4 14h16M10 9v11'],
 ['Performans','M3 20V4M3 20h18M6 15l5-6 4 3 6-8'],
 ['İstatistikler','M4 20V9h3v11zM11 20V4h3v16zM18 20v-8h3v8z'],
 ['Risk ve Getiri','M12 3l8 3v6q0 5-8 9-8-4-8-9V6z M8 12h2l2-4 2 8 2-4'],
 ['Parametreler','M3 6h6m4 0h8M3 17h10m4 0h4M9 4h4v4H9zM13 15h4v4h-4z'],
 ['TXT ve CSV','M5 3h9l5 5v13H5zM14 3v6h5M9 13h6M9 17h6'],
 ['Performans New','M3 3h18v18H3z M3 9h18 M9 9v12 M15 9v12'],
 ['Bar Kararları','M3 4h18v16H3z M3 9h18M3 14h18M9 4v16']
];
let run,logs=[],tab=new URLSearchParams(location.search).get("view")==="trades"?2:0,epoch=0,plotObserver,filesIndex=0,runRequest=0;
const esc=s=>String(s??'—').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
let groupThousands=true,showTips=true,updateOverview=null;
const counterLabels=['İşlem sayısı','Alış','Satış','Flat','Pas','Kâr al','Zarar kes','Komisyon işlem sayısı'];
let selectedCounters=[],navigation='last';
const prefs=$('preferencesDialog'),prefForm=$('preferencesForm');
$('counterChoices').innerHTML=counterLabels.map((label,i)=>'<label><input type="checkbox" name="counter" value="'+i+'">'+label+'</label>').join('');
const groupBox=prefForm.elements.group;
groupBox.onchange=()=>$('numberPreview').textContent=groupBox.checked?'1,260,276.50':'1260276.50';
$('preferences').onclick=()=>{
 groupBox.checked=groupThousands;
 groupBox.onchange();
 prefForm.elements.tips.checked=showTips;
 prefForm.elements.navigation.value=navigation;
 for(const box of prefForm.elements.counter)box.checked=selectedCounters.includes(+box.value);
 $('historyChoices').innerHTML=columnChoices();
 prefs.showModal();
};
$('cancelPrefs').onclick=$('dismissPrefs').onclick=()=>prefs.close();
prefForm.onsubmit=e=>{
 e.preventDefault();
 const changed=groupThousands!==groupBox.checked;
 groupThousands=groupBox.checked;
 showTips=prefForm.elements.tips.checked;
 navigation=prefForm.elements.navigation.value;
 selectedCounters=new FormData(prefForm).getAll('counter').map(Number);
 historyColumns=new FormData(prefForm).getAll('historyColumn');
 prefs.close();
 if((tab===2||tab===8)&&refreshHistory)refreshHistory();
 else if(updateOverview)updateOverview();
 else if(changed&&run&&tab!==0&&tab!==7)show(tab);
};
const formats=new Map();
function fmt(x,n=2){
 const key=n+'-'+groupThousands;
 if(!formats.has(key))formats.set(key,new Intl.NumberFormat('en-US',{useGrouping:groupThousands,minimumFractionDigits:n,maximumFractionDigits:n}));
 return Number.isFinite(x)?formats.get(key).format(x):'—';
}
const pct=x=>Number.isFinite(x)?'%'+fmt(x):'—', tone=x=>x>0?'up':x<0?'down':'';
const date=(s,time=false)=>s?esc(s.slice(0,10).split('-').reverse().join('.')+(time?' '+s.slice(11,16):'')):'—';
const pair=(k,v)=>'<div class="pair"><span>'+esc(k)+'</span><strong>'+v+'</strong></div>';
const val=x=>typeof x==='number'?fmt(x,Number.isInteger(x)?0:Math.min(8,(String(x).split('.')[1]||'').length,4)):typeof x==='boolean'?(x?'Evet':'Hayır'):esc(x);
const table=(heads,rows)=>'<div class="scroll"><table><thead><tr>'+heads.map(x=>'<th>'+esc(x)+'</th>').join('')+'</tr></thead><tbody>'+rows+'</tbody></table></div>';
const option=(id,text)=>'<option value="'+esc(id)+'">'+esc(text)+'</option>';
const nav=$('nav');
nav.innerHTML=pages.map(([title,d])=>'<button><svg viewBox="0 0 24 24"><path d="'+d+'"/></svg>'+title+'</button>').join('');
const navButtons=[...nav.children];
navButtons[2].after(navButtons[9],navButtons[8]);
navButtons[9].hidden=true;
let archives=[],groupRun='';
function confirmedAccount(path){
 const match=path.match(/^confirmed(Multiple)?Trader\/([^/]+)\/(Virtual|Actual)\.stb$/i);
 return match?{multiple:!!match[1],id:match[2],label:match[3]==='Virtual'?'Sanal':'Gerçek'}:null;
}
function selectAccount(id){
 const path=archives.find(item=>item.id===id)?.name||'';
 const match=path.match(/(?:^|\/)multipleTrader\/([^/]+)\/(Main|Children\/[^/]+)\/[^/]+\.stb$/i);
 groupRun=match?.[1]||'';
 const account=confirmedAccount(path);
 const type=account?(account.multiple?'Teyitli MultipleTrader · ':'Teyit · ')+account.label:groupRun?'MultipleTrader':'SingleTrader';
 document.title=type+' · Report Viewer';
 $('traderType').textContent=type.toUpperCase();
 navButtons[9].hidden=!groupRun;
 if(!groupRun&&tab===9)tab=0;
}
// Eski görünümler menünün sonunda kalır, sayfa kimlikleri değişmez.
navButtons.forEach((button,i)=>{
 button.onclick=()=>show(i);
 if(pages[i][2])nav.append(button);
});
$('close').onclick=()=>$('detail').close();
function fail(e){$('error').textContent=e.message;$('error').hidden=false}
async function get(path,signal){
 const response=await fetch(path,{signal});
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
  archives=list;
  const regular=[],confirmed=[],multiple=[];
  for(const x of list){
   const account=confirmedAccount(x.name);
   if(account)(account.multiple?multiple:confirmed).push(option(x.id,account.label+' · '+date(x.modified,true)+' · '+account.id));
   else regular.push(option(x.id,x.name+'  ·  '+date(x.modified,true)));
  }
  if(confirmed.length)regular.push('<optgroup label="Teyitli SingleTrader">'+confirmed.join('')+'</optgroup>');
  if(multiple.length)regular.push('<optgroup label="Teyitli MultipleTrader">'+multiple.join('')+'</optgroup>');
  archive.innerHTML=regular.join('')||option('','STB bulunamadı');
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
 $('compareStrategy').href='/strategy-comparison'+(id?'#'+id:'');
 selectAccount(id);
 clearCharts();run=null;epoch++;$('error').hidden=true;$('heading').replaceChildren();
 view.innerHTML='<div class="empty">Koşum sonuçları okunuyor…</div>';
 try{
  const next=id?await get('/run/'+id):null;
  if(request===runRequest){run=next;show(!run&&logs.length?7:tab)}
 }catch(e){if(request===runRequest){show(logs.length?7:0);fail(e)}}
}
archive.onchange=openRun;$('refresh').onclick=refresh;
const scriptButton=$('archiveScript');
get('/archive-script/enabled').then(enabled=>{scriptButton.hidden=!enabled}).catch(()=>{scriptButton.hidden=true});
scriptButton.onclick=async()=>{
 const id=archive.value,request=runRequest;
 if(!run||!id)return;
 scriptButton.disabled=true;
 try{
  const response=await fetch('/archive-script/'+encodeURIComponent(id),{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
  const text=await response.text();
  if(request===runRequest&&id===archive.value){
   if(!response.ok)throw Error(text||'Script çalıştırılamadı.');
   const box=$('scriptResult');box.querySelector('pre').textContent=text;box.showModal();
  }
 }catch(error){if(request===runRequest)fail(error)}
 finally{scriptButton.disabled=false}
};
function reportLine(groups,source){
 const names=groups.flatMap(group=>['Csv','Txt'].map(format=>run.reportNames[group+format])).filter(Boolean);
 const content=names.length?'İlgili raporlar · '+names.map(esc).join(' · '):'STB · results.json / '+esc(source);
 return '<div class="reportLine">'+content+'</div>';
}

let charts=[];
function clearCharts(){
 updateOverview=null;
 for(const chart of charts)chart.remove();
 charts=[];
}
function fitPeriod(scale,count){
 const end=count-1,margin=Math.max(1,end*.025);
 scale.setVisibleLogicalRange({from:-2*margin,to:end+margin});
}
function addChartControls(card,chart,count,name){
 const scale=chart.timeScale();
 const controls=document.createElement('div');
 controls.className='chartControls';
 controls.setAttribute('role','group');
 controls.setAttribute('aria-label',name+' görünümü');
 const actions=[
  ['first','En başa git','M4 5v14 M18 5l-8 7 8 7'],
  ['back','Sola kaydır','M15 5l-7 7 7 7'],
  ['out','Uzaklaştır','M5 12h14'],
  ['in','Yakınlaştır','M5 12h14 M12 5v14'],
  ['reset','Tüm dönemi göster','M4 10a8 8 0 1 1 2 8 M4 4v6h6'],
  ['forward','Sağa kaydır','M9 5l7 7-7 7'],
  ['last','En sona git','M20 5v14 M6 5l8 7-8 7']
 ];
 function navigate(action){
  const range=scale.getVisibleLogicalRange();
  if(action==='reset'){
   for(const panel of charts)for(const pane of panel.panes())for(const series of pane.getSeries())series.priceScale().setAutoScale(true);
   fitPeriod(scale,count);
  }else if(range&&count>1){
   const end=count-1,span=range.to-range.from;
   const factor=action==='in'?0.5:action==='out'?2:1;
   let width=Math.max(Math.min(2,end),span*factor);
   let start=(range.from+range.to-width)/2;
   if(action==='first'||action==='last'){
    // Tüm dönem görünürken de ilk ve son bölüme doğrudan yaklaş.
    if(width>=end-1)width=Math.min(end,Math.max(2,end/4));
    const margin=width/43;
    start=action==='first'?-2*margin:end-width+margin;
   }else if(action==='back'||action==='forward'){
    start+=(action==='back'?-1:1)*width/4;
   }
   if(action==='out'&&width>=end*1.075)fitPeriod(scale,count);
   else scale.setVisibleLogicalRange({from:start,to:start+width});
  }
 }
 for(const [action,title,path] of actions){
  const button=document.createElement('button');
  button.type='button';
  button.title=title;
  button.setAttribute('aria-label',title);
  button.innerHTML='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+path+'"/></svg>';
  button.onclick=()=>navigate(action);
  controls.append(button);
 }
 card.append(controls);
}
async function loadCurves(id){
 const response=await fetch('/curves/'+id);
 if(!response.ok)throw Error('Grafik verileri okunamadı.');
 const buffer=await response.arrayBuffer();
 const values=new Float64Array(buffer);
 const [grossDD,troughIndex,netLoss,grossLoss]=values;
 return {raw:values.subarray(32),counts:values.subarray(24,32),troughIndex,grossDD,netLoss,grossLoss,
  equity:values.subarray(4,12),balance:values.subarray(12,20),openPL:values.subarray(20,24)};
}
// Zaman, net %, net tutar, brüt %, brüt tutar, al ve tut %.
const curveStride=6;
// Her grupta üç getiri serisinin dip ve tepelerini aynı zaman ekseninde koru.
function curvePoints(raw,first,last){
 const result=[],step=Math.ceil((last-first+1)/1500);
 for(let i=first;i<=last;i+=step){
  const stop=Math.min(i+step-1,last);
  let a=i,b=i,c=i,d=i,low=i,high=i;
  for(let k=i+1;k<=stop;k++){
   if(raw[curveStride*k+6]<raw[curveStride*low+6])low=k;
   if(raw[curveStride*k+6]>raw[curveStride*high+6])high=k;
   if(raw[curveStride*k+3]<raw[curveStride*a+3])a=k;
   if(raw[curveStride*k+3]>raw[curveStride*b+3])b=k;
   if(raw[curveStride*k+5]<raw[curveStride*c+5])c=k;
   if(raw[curveStride*k+5]>raw[curveStride*d+5])d=k;
  }
  for(const k of [i,a,b,c,d,low,high,stop].sort((x,y)=>x-y))
   if(result.at(-1)!==k)result.push(k);
 }
 return result;
}
const compactNumber=new Intl.NumberFormat('en-US',{useGrouping:false,maximumFractionDigits:2});
function axisValue(value,format,percent){
 const magnitude=Math.abs(value);
 let label=format(value);
 if(!percent&&magnitude>=1000){
  const [divisor,suffix]=magnitude>=1e9?[1e9,'B']:magnitude>=1e6?[1e6,'M']:[1e3,'K'];
  label=compactNumber.format(value/divisor)+suffix;
 }
 return label;
}
function curveTooltip(card,lines){
 const host=card.firstElementChild,tip=document.createElement('div');
 tip.className='curveTip';
 tip.hidden=true;
 host.append(tip);
 const stamp=document.createElement('strong');
 tip.append(stamp);
 const values=lines.map(line=>{
  const item=document.createElement('div');
  item.style.color=line.output.style.color;
  tip.append(item);
  return item;
 });
 return e=>{
  const point=lines[0].data[e.logical];
  tip.hidden=!showTips||!point||!e.point||!lines.some(line=>line.visible);
  if(!tip.hidden){
   stamp.textContent=date(new Date(point.time*1000).toISOString(),true);
   lines.forEach((line,i)=>{
    values[i].hidden=!line.visible;
    values[i].textContent=line.title+'  '+line.format(line.data[e.logical].value);
   });
   const {x,y}=e.point,w=tip.offsetWidth,h=tip.offsetHeight;
   tip.style.left=Math.max(0,x+w+14<=host.clientWidth?x+12:x-w-12)+'px';
   tip.style.top=Math.max(0,Math.min(host.clientHeight-h,y+h+12<=host.clientHeight?y+10:y-h-10))+'px';
  }
 };
}
async function overview(token){
 try{
  const names=['Net Return %','Net Return','Gross Return %','Gross Return'];
  const {InitialCapital:initial,NetProfit,TotalCommission}=run.metrics;
  const profit=NetProfit+TotalCommission;
  const gross={profit,percent:initial===0?0:100*profit/initial,equity:initial+profit};
  const curves={};
  const loading='<div class="hint">Hesaplanıyor…</div>';
  view.innerHTML='<div class="reportOverview"><div class="overview"></div><section class="runSummary"></section></div>';
  function renderSummary(performance='summary',balance='equity',risk='summary',direction='all'){
   view.querySelector('.runSummary').innerHTML=summaryCards(gross)+distributionCard(true,curves.counts)+riskBalances(curves)+
    '<div class="summaryBottom">'+performanceCard()+recentCard(run.recent)+'</div>';
   $('allTrades').onclick=()=>show(2);
   $('recentTrades').querySelectorAll('button').forEach((button,i)=>button.onclick=()=>showTrade(run.recent[i]));
   const mode=$('performanceMode');
   mode.onchange=()=>{
    if(mode.value==='open'&&!curves.openPL){
     $('performanceBasis').textContent='Gerçekleşmemiş K/Z';
     $('performanceValues').innerHTML=loading;
     return;
    }
    $('performanceBasis').textContent=mode.value==='open'?'Gerçekleşmemiş K/Z':'Kapanan işlemler';
    $('performanceValues').innerHTML=performanceValues(mode.value,curves.openPL);
   };
   const basis=$('balanceMode');
   basis.onchange=()=>{$('balanceValues').innerHTML=curves.raw?balanceValues(curves,basis.value):loading};
   const riskMode=$('riskMode'),tradeMode=$('tradeMode');
   riskMode.value=risk;
   tradeMode.value=direction;
   riskMode.onchange=()=>{
    const summary=riskMode.value==='summary';
    const ready=summary?curves.raw:curves.risk;
    $('riskValues').innerHTML=ready?riskValues(curves,riskMode.value):curves.riskError&&!summary?'Risk verileri okunamadı.':loading;
   };
   tradeMode.onchange=()=>$('tradeValues').innerHTML=tradeMode.value==='all'
    ?tradeBreakdown('Net',run.stats.All.Net)+tradeBreakdown('Brüt',run.stats.All.Gross)
    :tradeBreakdown('Long · Brüt',run.stats.Long.Gross)+tradeBreakdown('Short · Brüt',run.stats.Short.Gross);
   riskMode.onchange();
   tradeMode.onchange();
   mode.value=performance;
   basis.value=balance;
   mode.onchange();
   basis.onchange();
  }
  renderSummary();
  const stack=view.querySelector('.overview');
  stack.dataset.navigation=navigation;
  const panels=[],rows=[];
  updateOverview=()=>{
   stack.dataset.navigation=navigation;
   for(const panel of panels)panel.showTip({});
   $('barCount').textContent=fmt(+run.metadata.BarCount,0);
   renderSummary($('performanceMode').value,$('balanceMode').value,$('riskMode').value,$('tradeMode').value);
   for(const row of rows){
    row.output.textContent=row.format(row.data.at(-1).value);
    row.series.applyOptions({priceFormat:row.priceFormat});
   }
  };
  stack.innerHTML=names.map(name=>'<article><h2>'+name+'</h2><div class="hint">Grafik hazırlanıyor…</div></article>').join('');
  const activeRun=run;
  const id=archive.value;
  (activeRun.riskTask??=get('/risk/'+id)).then(risk=>{
   if(token!==epoch)return;
   curves.risk=risk;
   if($('riskMode').value!=='summary')$('riskMode').onchange();
  }).catch(()=>{
   delete activeRun.riskTask;
   if(token!==epoch)return;
   curves.riskError=true;
   $('riskMode').onchange();
  });
  const data=await (activeRun.curves??=loadCurves(id));
  if(token!==epoch)return;
  Object.assign(curves,data);
  $('balanceMode').onchange();
  if($('riskMode').value==='summary')$('riskMode').onchange();
  if($('performanceMode').value==='open')$('performanceMode').onchange();
  if(selectedCounters.length)$('extraCounters').innerHTML=counterValues(curves.counts);
  const {raw}=curves;
  const capital=raw[0],lastBar=(raw.length-1)/curveStride-1;
  const points=curvePoints(raw,0,lastBar);
  const L=LightweightCharts;
  stack.replaceChildren();
  names.forEach((name,j)=>{
   const card=document.createElement('article');
   card.innerHTML='<div class="seriesPlot"></div>';
   stack.append(card);
   const chart=L.createChart(card.firstElementChild,{
    autoSize:true,layout:{background:{color:'#0c1420'},textColor:'#adbed2'},
    grid:{vertLines:{color:'#1c2939'},horzLines:{color:'#1c2939'}},
    localization:{locale:'tr-TR'},crosshair:{mode:L.CrosshairMode.Normal},
    timeScale:{timeVisible:true,secondsVisible:false,minBarSpacing:0.01,fixLeftEdge:false,fixRightEdge:false},
    leftPriceScale:{visible:false},rightPriceScale:{minimumWidth:132,entireTextOnly:true,tickMarkDensity:1.7},handleScale:{mouseWheel:true,pinch:true},
    handleScroll:{mouseWheel:false,vertTouchDrag:false,horzTouchDrag:true,pressedMouseMove:true}
   });
   charts.push(chart);
   const percent=j%2===0;
   const legend=document.createElement('div');
   legend.className='curveLegend';
   const heading=document.createElement('h2');
   heading.textContent=name;
   card.append(heading,legend);
   const format=percent?x=>'%'+fmt(x):x=>fmt(x)+' '+run.settings.Currency;
   const priceFormat={type:'custom',minMove:0.01,formatter:value=>axisValue(value,format,percent)};
   const lines=[];
   function addLine(title,color,equity,benchmark=false){
    const visible=!benchmark&&(!equity||!percent);
    const series=chart.addSeries(L.LineSeries,{
     color,lineWidth:2,visible,priceLineVisible:false,lastValueVisible:false,
     priceScaleId:equity&&!percent?'left':'right',
     priceFormat
    });
    const read=k=>({time:raw[curveStride*k+1],value:benchmark?raw[curveStride*k+6]*(percent?1:capital/100):raw[curveStride*k+j+2]+(equity&&!percent?capital:0)});
    const data=points.map(read);
    series.setData(data);
    const button=document.createElement('button');
    button.type='button';
    button.setAttribute('aria-label',title);
    button.innerHTML='<span>'+title+'</span><strong></strong><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M2 12Q12 -3 22 12Q12 27 2 12Z M15 12a3 3 0 1 1-6 0a3 3 0 1 1 6 0"/><path class="slash" d="M3 3L21 21"/></svg>';
    const output=button.querySelector('strong');
    output.style.color=color;
    output.textContent=format(data.at(-1).value);
    legend.append(button);
    const row={read,priceFormat,series,button,output,visible,data,format,title};
    rows.push(row);
    lines.push(row);
    button.onclick=()=>{
     row.visible=!row.visible;
     series.applyOptions({visible:row.visible});
     applyVisibility();
    };
   }
   function applyVisibility(){
    for(const row of lines){
     row.button.setAttribute('aria-pressed',String(row.visible));
     row.button.title=row.title+(row.visible?' gizle':' göster');
     row.output.hidden=!row.visible;
    }
    const separate=!percent&&lines[1].visible;
    // Getiri ve Equity çizgileri aynı dikey aralığı kullansın, aralarında pay kalsın.
    const margins=separate ? {top:.36,bottom:.24} : {top:.28,bottom:.26};
    lines[0].series.priceScale().applyOptions({scaleMargins:margins});
    if(!percent)lines[1].series.priceScale().applyOptions({visible:false,scaleMargins:{top:.24,bottom:.36}});
   }
   addLine(name,j<2?'#66adff':'#c3a5ff',false);
   addLine(name.replace('Return','Equity'),j<2?'#ffd54a':'#b6f554',true);
   if(Number.isFinite(raw.at(-1)))addLine(percent?'Buy & Hold %':'Buy & Hold','#ffad66',false,true);
   lines[0].series.createPriceLine({price:0,color:'#72849a',lineWidth:1,lineStyle:L.LineStyle.Dashed,axisLabelVisible:false});
   applyVisibility();
   panels.push({chart,lines,host:card.firstElementChild,showTip:curveTooltip(card,lines)});
   addChartControls(card,chart,points.length,name+' · Tüm paneller');
  });
  // Programlı ölçek ve imleç güncellemelerini diğer grafiklere geri yansıtma.
  let updating=false;
  for(const source of panels){
   source.chart.timeScale().subscribeVisibleLogicalRangeChange(range=>{
    if(!range||updating||token!==epoch)return;
    updating=true;
    try{
     for(const target of panels){
      if(target===source)continue;
      const scale=target.chart.timeScale(),current=scale.getVisibleLogicalRange();
      if(!current||Math.abs(current.from-range.from)>.01||Math.abs(current.to-range.to)>.01)
       scale.setVisibleLogicalRange(range);
     }
    }finally{updating=false}
   });
   source.host.addEventListener('pointerleave',()=>{
    for(const target of panels)target.showTip({});
   });
   source.chart.subscribeCrosshairMove(e=>{
    if(updating||token!==epoch)return;
    updating=true;
    try{
     source.showTip(e);
     for(const row of rows){
      const point=row.data[e.logical]??row.data.at(-1);
      row.output.textContent=row.format(point.value);
     }
     for(const target of panels){
      if(target===source)continue;
      const line=target.lines.find(row=>row.visible);
      const point=line?.data[e.logical];
      if(point&&e.point){
       target.chart.setCrosshairPosition(point.value,point.time,line.series);
       const x=target.chart.timeScale().timeToCoordinate(point.time);
       const y=line.series.priceToCoordinate(point.value);
       target.showTip({logical:e.logical,point:x==null||y==null?null:{x,y}});
      }else{
       target.chart.clearCrosshairPosition();
       target.showTip({});
      }
     }
    }finally{updating=false}
   });
  }
  requestAnimationFrame(()=>{
   if(token===epoch)for(const panel of panels)fitPeriod(panel.chart.timeScale(),points.length);
  });
 }catch(e){
  if(token===epoch){clearCharts();delete run.curves;view.querySelector('.overview')?.replaceChildren();fail(e)}
 }
}
let logTimer,pageCounter;
function show(i){
 refreshHistory=null;clearCharts();clearTimeout(logTimer);pageCounter?.abort();
 const token=++epoch;tab=i;plotObserver?.disconnect();$('error').hidden=true;
 navButtons.forEach((b,j)=>b.classList.toggle('active',i===j));
 if(i===9&&groupRun){decisionView(token,groupRun);return}
 if(i===8){performanceFileView(token);return}
 if(i===7){
  $('heading').innerHTML='<h1>TXT ve CSV</h1><div class="hint">outputs / logs · Güncel dosyalar, arşiv seçiminden bağımsızdır.</div>';
  logView(token);return;
 }
 if(!run){$('heading').replaceChildren();view.innerHTML='<div class="empty">inputs / binaries klasörüne sürüm 2 STB dosyası ekleyip Yenile düğmesine basın.</div>';return}
 const m=run.metadata;
 $('heading').innerHTML='<h1>'+esc(m.GrafikSembol.split("'").pop())+' <span class="tag">'+esc(m.GrafikPeriyot)+' · '+esc(run.strategy)+'</span> <span class="tag">'+esc(run.market)+' · '+esc(run.settings.Currency)+'</span></h1>'+
  '<div class="hint">'+esc(m.Baslangic_Tarihi)+' — '+esc(m.Bitis_Tarihi)+' &nbsp; / &nbsp; <span id="barCount">'+fmt(+m.BarCount,0)+'</span> bar &nbsp; · &nbsp; Koşum '+date(run.start,true)+'</div>';
 const groups=[['Metrics','Statistics'],['Metrics','Statistics'],['TradeHistory','Performans'],[],['Metrics','Statistics'],['Metrics'],[]];
 const sources=['data.bin','Metrics, Statistics','Performances.Rows','Performances.Daily, data.bin','Statistics','Metrics','StrategyArgs, TradeParams, SignalCounts, Position'];
 $('heading').insertAdjacentHTML('beforeend',reportLine(groups[i],sources[i]));
 [overview,dashboard,historyView,periods,statistics,risk,settings][i](token);
}
function summaryCards(gross){
 const m=run.metrics,s=run.stats.All.Net,unit=esc(run.settings.Currency);
 const holdProfit=m.InitialCapital*m.BuyAndHoldReturnPercent/100;
 const ratio=gross&&gross.profit>0?pct(100*m.TotalCommission/gross.profit):'—';
 const card=(key,value,hint,cls='')=>'<article><span class="muted">'+key+'</span><div class="value '+cls+'">'+value+'</div><small>'+hint+'</small></article>';
 return '<div class="kpis">'+card(gross?'Net Kar/Zarar':'Net kâr / zarar',fmt(m.NetProfit),pct(gross?Math.abs(m.TotalReturnPercent):m.TotalReturnPercent)+' · '+unit,tone(m.NetProfit))+
 card(gross?'Son Sermaye':'Son sermaye',fmt(m.FinalCapital),'Başlangıç '+fmt(m.InitialCapital)+' '+unit)+
 (gross?card('Al ve Tut Getirisi',fmt(holdProfit),pct(m.BuyAndHoldReturnPercent)+' · '+unit,'benchmark'):card('Kazanma oranı',pct(s.WinRate),fmt(s.TotalTrades,0)+' kapanan işlem'))+
 (gross
  ?card('Brüt Kar/Zarar',fmt(gross.profit),pct(gross.percent)+' · '+unit,tone(gross.profit))+
   card('Brüt Sermaye',fmt(gross.equity),'Başlangıç '+fmt(m.InitialCapital)+' '+unit)+
   card('Toplam Komisyon',fmt(m.TotalCommission)+' <small>'+unit+'</small>','Komisyon / Brüt Kâr <strong>'+ratio+'</strong>')
  :card('Maksimum düşüş',pct(m.MaximumDrawdownPercent),fmt(m.MaximumDrawdown)+' '+unit,'down'))+'</div>';
}
function balanceValues(curves,mode){
 const {raw}=curves;
 const data=curves[mode];
 const cell=i=>{
  const value=data[i],index=data[i+2];
  const time=index<0?'Başlangıç':date(new Date(raw[1+curveStride*index]*1000).toISOString(),true);
  const change=raw[0]>0?pct(100*(value-raw[0])/raw[0]):'—';
  return '<strong>'+fmt(value)+'<small>'+change+'</small><small>'+time+'</small></strong>';
 };
 const row=(label,i)=>'<div class="comparison"><span>'+label+'</span>'+cell(i)+cell(i+4)+'</div>';
 return row('Minimum',0)+row('Maksimum',1);
}
function riskValues(curves,mode){
 const {raw,grossDD,troughIndex,netLoss,grossLoss}=curves;
 const detail=(value,note)=>value+'<small>'+note+'</small>';
 const drawdown=(percent,loss,time)=>detail(pct(percent),fmt(loss)+' '+esc(run.settings.Currency))+'<small>'+time+'</small>';
 const netDate=run.metrics.MaximumDrawdownPercent>0?date(run.metrics.TroughTime,true):'—';
 const grossDate=troughIndex>=0?date(new Date(raw[1+curveStride*troughIndex]*1000).toISOString(),true):'—';
 // RefProje her iki skorda da brüt maksimum düşüşü kullanır.
 const score=percent=>fmt(grossDD===0?0:percent/grossDD);
 const {net,gross,intraday:t}=curves.risk??{};
 const row=(label,a,b)=>'<div class="comparison"><span>'+label+'</span><strong>'+a+'</strong><strong>'+b+'</strong></div>';
 const head=row('','Net','Brüt');
 const day=x=>/^\d{4}\./.test(x)?date(x.replaceAll('.','-')):esc(x||'—');
 if(mode==='trade'){
  return row('Kayıp','Puan','Yüzde')+['Ortalama','P95','En kötü'].map((label,i)=>row(label,fmt(t.points[i]),'%'+fmt(t.percent[i],3))).join('')+
   '<div class="hint">%1 aşan '+fmt(t.overOne,0)+' işlem · %2 aşan '+fmt(t.overTwo,0)+' işlem</div>';
 }
 if(mode==='daily'){
  return head+row('En kötü gün',detail(fmt(net.worst),day(net.date)),detail(fmt(gross.worst),day(gross.date)))+
   row('Günlük ort.',fmt(net.average),fmt(gross.average))+row('Kârlı gün',pct(net.profitable),pct(gross.profitable));
 }
 if(mode==='duration'){
  return head+row('Takvim günü',fmt(net.days,0),fmt(gross.days,0))+row('İşlem günü',fmt(net.trading,0),fmt(gross.trading,0))+
   row('Başlangıç',day(net.start),day(gross.start))+row('Bitiş',day(net.end),day(gross.end));
 }
 return head+row('MaxDD',drawdown(run.metrics.MaximumDrawdownPercent,netLoss,netDate),drawdown(grossDD,grossLoss,grossDate))+
  row('Skor',score(raw.at(-5)),score(raw.at(-3)));
}
function riskBalances(curves){
 return '<div class="riskBalances"><article><div class="row"><h2>Bakiye · '+esc(run.settings.Currency)+'</h2>'+
  '<select id="balanceMode" aria-label="Bakiye görünümü"><option value="equity">Özsermaye</option><option value="balance">Bakiye</option></select></div>'+
  '<div class="comparison muted"><span></span><span>Net</span><span>Brüt</span></div>'+
  '<div id="balanceValues"></div></article>'+
  '<article><div class="row"><h2>Risk</h2>'+
  '<select id="riskMode" aria-label="Risk görünümü"><option value="summary">Risk Özeti</option><option value="trade">İşlem İçi Risk</option><option value="daily">Günlük Performans</option><option value="duration">En Uzun Drawdown</option></select></div><div id="riskValues"></div></article></div>';
}
function performanceCard(){
 return '<article><div class="row"><h2>Performans</h2>'+
  '<select id="performanceMode" aria-label="Performans görünümü"><option value="summary">Özet</option><option value="payoff">Kazanç ve kayıp</option><option value="open">Açık Pozisyon K/Z</option></select></div>'+
  '<div class="comparison muted"><span id="performanceBasis">Kapanan işlemler</span><span>Net</span><span>Brüt</span></div>'+
  '<div id="performanceValues">'+performanceValues('summary')+'</div></article>';
}
function performanceValues(mode,openPL){
 const {Net:net,Gross:gross}=run.stats.All;
 const metric=(label,n,g)=>'<div class="comparison"><span>'+label+'</span><strong>'+n+'</strong><strong>'+g+'</strong></div>';
 const unit=esc(run.settings.Currency);
 if(mode==='open'){
  return metric('Maksimum kâr · '+unit,fmt(openPL[0]),fmt(openPL[1]))+
   metric('Maksimum zarar · '+unit,fmt(openPL[2]),fmt(openPL[3]));
 }
 if(mode==='payoff'){
  return metric('Ortalama kazanç · '+unit,fmt(net.AverageWin),fmt(gross.AverageWin))+
   metric('Ortalama kayıp · '+unit,fmt(net.AverageLoss),fmt(gross.AverageLoss))+
   metric('Kazanç / kayıp oranı',fmt(net.PayoffRatio),fmt(gross.PayoffRatio));
 }
 return metric('Kazanma oranı',pct(net.WinRate),pct(gross.WinRate))+
  metric('Kâr faktörü (işlem)',fmt(net.ProfitFactor),fmt(gross.ProfitFactor))+
  metric('İşlem başına ortalama K/Z · '+esc(run.settings.Currency),fmt(net.Expectancy),fmt(gross.Expectancy));
}
function tradeBreakdown(title,s){
 const width=n=>100*n/(s.TotalTrades||1);
 return '<div><div class="row"><strong>'+title+'</strong><span class="muted">Toplam '+fmt(s.TotalTrades,0)+'</span></div>'+
  '<div class="split"><b style="width:'+width(s.Winners)+'%"></b><b style="width:'+width(s.Losers)+'%"></b></div>'+
  pair('Kazandıran','<span class="up">'+fmt(s.Winners,0)+'</span>')+
  pair('Kaybettiren','<span class="down">'+fmt(s.Losers,0)+'</span>')+
  pair('Nötr',fmt(s.Breakeven,0))+'</div>';
}
function counterValues(counts){
 return selectedCounters.map(i=>pair(counterLabels[i],counts?fmt(counts[i],0):'…')).join('');
}
function distributionCard(compare=false,counts){
 const m=run.metrics,s=run.stats.All.Net;
 if(compare){
  const extras='<div id="extraCounters" style="display:contents">'+counterValues(counts)+'</div>';
  return '<article><div class="row"><h2>İşlem Dağılımı</h2><select id="tradeMode" aria-label="Kapanan işlemler"><option value="all">Net / Brüt</option><option value="direction">Long / Short</option></select></div>'+
   '<div id="tradeValues" class="summaryPairs breakdown"></div>'+
   '<div class="summaryPairs">'+pair('Piyasada kalma',pct(m.MarketExposurePercent))+pair('Açık pozisyon',run.position.IsOpen?esc(run.position.Type):'Yok')+extras+'</div></article>';
 }
 return '<article><h2>İşlem Dağılımı</h2><div class="hint">Kapanan işlemler · Net</div><div class="split"><b style="width:'+100*s.Winners/(s.TotalTrades||1)+'%"></b><b style="width:'+100*s.Losers/(s.TotalTrades||1)+'%"></b></div>'+
 '<div class="row muted"><span class="up">'+fmt(s.Winners,0)+' kâr</span><span class="down">'+fmt(s.Losers,0)+' zarar</span><span>'+fmt(s.Breakeven,0)+' nötr</span></div>'+
 pair('Kâr faktörü',fmt(s.ProfitFactor))+pair('Beklenen getiri',fmt(s.Expectancy))+
 pair('Toplam komisyon',fmt(m.TotalCommission))+pair('Piyasada kalma',pct(m.MarketExposurePercent))+pair('Açık pozisyon',run.position.IsOpen?esc(run.position.Type):'Yok')+'</article>';
}
function dashboard(){
 const unit=esc(run.settings.Currency);
 view.innerHTML=summaryCards()+
 '<div class="grid"><article><div class="row"><h2>Sermaye Eğrisi</h2><select id="curve"><option>Net sermaye</option><option>Zirveden düşüş</option></select></div><div class="hint">Gün sonu · '+unit+'</div><div class="chart"><canvas id="plot"></canvas><div id="tip" hidden></div></div></article>'+
 distributionCard()+'</div>'+
 '<article><div class="row"><h2>Son İşlemler</h2><button class="link" id="all">Tüm İşlemler →</button></div><div id="rows"></div></article>';
 $('all').onclick=()=>show(2);tradeTable(run.recent);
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
   c.fillText(v.toLocaleString('en-US',{useGrouping:false,notation:'compact',maximumFractionDigits:1}),left-8,y(v)+4);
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
function recentCard(rows){
 const items=rows.map(({Trade:t,IsOpen,NetProfit})=>{
  const time=date(t.EntryTime,true);
  const amount=(NetProfit>0?'+':'')+fmt(NetProfit);
  return '<button class="recentRow" type="button" title="İşlem #'+esc(t.TradeId)+' · '+time+'">'+
   '<span class="recentId">#'+esc(t.TradeId)+'</span><span>'+time.slice(0,5)+time.slice(10)+'</span><span class="'+(t.Direction==='Long'?'up':t.Direction==='Short'?'down':t.Direction==='Flat'?'flat':'')+'">'+esc(t.Direction)+(IsOpen?' <small>Açık</small>':'')+'</span>'+
   '<strong class="'+tone(NetProfit)+'">'+amount+'</strong></button>';
 }).join('');
 return '<article><div class="row"><h2>Son İşlemler</h2><button class="link" id="allTrades">Tümü →</button></div>'+
  '<div id="recentTrades">'+(items?'<div class="recentRow muted"><span>ID</span><span>Giriş</span><span>Yön</span><span>Net K/Z · '+esc(run.settings.Currency)+'</span></div>'+items:'<p class="muted">İşlem bulunamadı.</p>')+'</div></article>';
}
function tradeTable(rows){
 $('rows').innerHTML=rows.length?table(['İşlem','Yön','Giriş','Giriş Fiyatı','Çıkış','Bar','Değişim %','Brüt','Komisyon','Net',''],rows.map(({Trade:t,IsOpen,DirectionalChangePercent:change,GrossProfit,NetProfit},i)=>
 '<tr data-id="'+i+'"><td><button class="link">#'+esc(t.TradeId)+'</button></td><td><span class="side '+(t.Direction==='Long'?'up':'down')+'">'+esc(t.Direction)+'</span></td><td>'+date(t.EntryTime,true)+'</td><td>'+val(t.EntryPrice)+'</td><td>'+(IsOpen?'Açık':date(t.ExitTime,true))+'</td><td>'+fmt(t.BarsInPosition,0)+'</td><td title="Giriş fiyatına göre yönlü değişim, komisyon hariç" class="'+tone(change)+'">'+(Number.isFinite(change)?fmt(change,2)+'%':'—')+'</td><td>'+fmt(GrossProfit)+'</td><td>'+fmt(t.Commission)+'</td><td class="'+tone(NetProfit)+'">'+fmt(NetProfit)+'</td><td class="tradeSpacer" aria-hidden="true"></td></tr>').join('')):'<p class="empty">İşlem bulunamadı.</p>';
 $('rows').querySelectorAll('tr[data-id]').forEach(tr=>tr.onclick=()=>showTrade(rows[tr.dataset.id]));
}
function showTrade(r){
  $('body').innerHTML='<h2>İşlem #'+esc(r.Trade.TradeId)+' · '+esc(r.Trade.Direction)+'</h2>'+reportLine(r.IsOpen?['Performans']:['TradeHistory','Performans'],'Performances.Rows')+'<div class="halves">'+fields('İşlem Ayrıntıları',r.Trade)+fields('Performans',r)+'</div>';
  $('detail').showModal();
}
// Arşivdeki yerel saati tarayıcının saat diliminden bağımsız olarak koru.
function historyRange(end,unit,n){
 const time=new Date(end.slice(0,19)+'Z');
 if(unit==='months'||unit==='years'){
  const months=unit==='years'?12*n:n;
  const day=time.getUTCDate();
  time.setUTCDate(1);
  time.setUTCMonth(time.getUTCMonth()-months);
  const last=new Date(time);
  last.setUTCMonth(last.getUTCMonth()+1,0);
  time.setUTCDate(Math.min(day,last.getUTCDate()));
 }else{
  time.setUTCHours(time.getUTCHours()-n*({hours:1,days:24,weeks:168})[unit]);
 }
 return time.getUTCFullYear()<1?'0001-01-01T00:00:00':time.toISOString().slice(0,19);
}
function pageLabel(page,total){
 return 'Sayfa '+(total===0?0:page+1)+'/'+(total??'…');
}
function pager(page,more,label,load,total){
 $('pager').innerHTML='<div class="row pager"><small>'+esc(label)+'</small><div class="actions"><button id="prev">← Önceki</button><span id="pageLabel">'+pageLabel(page,total)+'</span><button id="next">Sonraki →</button></div></div>';
 $('prev').disabled=!page;$('next').disabled=!more;
 $('prev').onclick=()=>load(page-1);$('next').onclick=()=>load(page+1);
}
// Kayan pencerede ilk birimin açılışı ile son birimin kapanışı karşılaştırılır.
function rollingPeriods(units,unit,size){
 const key=s=>{
  if(unit==='m')return Number(s.slice(0,4))*12+Number(s.slice(5,7));
  if(unit==='w')return Math.floor((Date.parse(s.slice(0,10))/86400000+3)/7);
  return Math.floor(Date.parse(s.slice(0,13)+':00:00Z')/3600000);
 };
 const rows=[];
 for(let i=0;i+size<=units.length;i++){
  const first=units[i],last=units[i+size-1];
  // Tatillerde işlem günlerini say. Diğer birimlerde eksik aralıkları birleştirme.
  if(unit!=='d'&&key(last.Start)-key(first.Start)!==size-1)continue;
  rows.push({Start:first.Start,End:last.End,StartCapital:first.StartCapital,EndCapital:last.EndCapital,
   Profit:last.EndCapital-first.StartCapital});
 }
 return rows.reverse();
}
function performancePeriods(days,interval,raw,rolling=false){
 const unit=interval[0],size=Number(interval.slice(1));
 if(rolling&&(size>1||unit==='y')){
  const step=unit==='y'?'m':unit;
  const units=performancePeriods(days,step+'1',raw).reverse();
  return rollingPeriods(units,step,unit==='y'?12:size);
 }
 const n=size,rows=[];
 if(unit==='h'){
  const stamp=i=>new Date(raw[i]*1000).toISOString().slice(0,19);
  let capital=raw[0],first=1;
  for(let i=1;i<raw.length;i+=curveStride){
   const next=i+curveStride;
   if(next>=raw.length||Math.floor(raw[i]/(3600*n))!==Math.floor(raw[next]/(3600*n))){
    const end=raw[0]+raw[i+2];
    rows.push({Start:stamp(first),End:stamp(i),StartCapital:capital,EndCapital:end});
    capital=end;first=next;
   }
  }
 }else{
  let lastKey,firstWeek;
  const firstYear=days.length?Number(days[0].Start.slice(0,4)):0;
  days.forEach((day,i)=>{
   const year=Number(day.Start.slice(0,4)),month=Number(day.Start.slice(5,7))-1;
   let key;
   if(unit==='d')key=Math.floor(i/n);
   else if(unit==='w'){
    const week=Math.floor((Date.parse(day.Start.slice(0,10))/86400000+3)/7);
    firstWeek??=week;
    key=Math.floor((week-firstWeek)/n);
   }else if(unit==='m')key=Math.floor(((year-firstYear)*12+month)/n);
   else key=year;
   if(key!==lastKey){
    rows.push({Start:day.Start,StartCapital:day.StartCapital});
    lastKey=key;
   }
   const row=rows.at(-1);
   row.End=day.End;row.EndCapital=day.EndCapital;
  });
 }
 for(const row of rows)row.Profit=row.EndCapital-row.StartCapital;
 return rows.reverse();
}
function periods(token){
 const active=run,id=archive.value;
 const choices=[['h',4,'Saat'],['d',5,'Gün'],['w',4,'Hafta'],['m',11,'Ay'],['y',1,'Yıl (12 Ay)']]
  .map(([unit,count,label])=>Array.from({length:count},(_,i)=>option(unit+(i+1),(i+1)+' '+label)).join('')).join('');
 view.innerHTML='<article><div class="row"><h2>Dönemsel Performans</h2><button id="periodReset">Filtreleri temizle</button></div>'+
  '<form id="filters"><div class="filterGrid">'+
  '<label>Dönem<select id="interval">'+choices+'</select></label>'+
  '<label>Gruplama<select id="periodMode">'+option('rolling','Kayan pencere')+option('fixed','Sabit dönem')+'</select></label>'+
  '<label>Getiri hesabı<select id="periodBase">'+option('initial','Koşum başı sermaye')+option('period','Dönem başı sermaye')+'</select></label>'+
  '<label>Başlangıç<input type="date" id="periodStart"></label><label>Bitiş<input type="date" id="periodEnd"></label>'+
  '<label>Net sonuç<select id="periodResult">'+option('all','Tümü')+option('gain','Kârlı')+option('loss','Zararlı')+option('flat','Başabaş')+'</select></label></div></form>'+
  '<div class="hint" id="periodInfo" aria-live="polite"></div><div id="pager"></div><div id="rows"></div></article>';
 $('interval').value='m1';
 let all=[],filtered=[],sequence=0;
 function load(page){
  const hourly=$('interval').value[0]==='h',initial=$('periodBase').value==='initial';
  const rows=filtered.slice(page*100,page*100+100);
  $('rows').innerHTML=rows.length?table(['Başlangıç','Bitiş','İlk sermaye','Son sermaye','Net K/Z',initial?'Getiri % · Koşum başı':'Getiri % · Dönem başı'],rows.map(p=>{
   const base=initial?active.metrics.InitialCapital:p.StartCapital;
   const value=base>0?100*p.Profit/base:null;
   const text=value===null?'<span title="Başlangıç sermayesi sıfır veya negatif">Tanımsız</span>':pct(value);
   return '<tr><td>'+date(p.Start,hourly)+'</td><td>'+date(p.End,hourly)+'</td><td>'+fmt(p.StartCapital)+'</td><td>'+fmt(p.EndCapital)+'</td><td class="'+tone(p.Profit)+'">'+fmt(p.Profit)+'</td><td class="'+tone(value)+'">'+text+'</td></tr>';
  }).join('')):'<p class="empty">Seçilen filtrelere uygun dönem bulunamadı.</p>';
  pager(page,(page+1)*100<filtered.length,fmt(filtered.length,0)+' / '+fmt(all.length,0)+' dönem',load,Math.ceil(filtered.length/100));
 }
 function filter(){
  const start=$('periodStart').value,end=$('periodEnd').value,result=$('periodResult').value;
  if(start&&end&&start>end){
   $('periodInfo').textContent='Başlangıç tarihi bitişten sonra olamaz.';
   $('rows').replaceChildren();$('pager').replaceChildren();return;
  }
  filtered=all.filter(p=>(!start||p.End.slice(0,10)>=start)&&(!end||p.Start.slice(0,10)<=end)&&
   (result==='all'||(result==='gain'?p.Profit>0:result==='loss'?p.Profit<0:p.Profit===0)));
  const base=$('periodBase').value==='initial'?'koşum başı sermayeye ('+fmt(active.metrics.InitialCapital)+' '+active.settings.Currency+')':'dönem başı sermayeye';
  const hint={h:'Saatler bar zamanına göre gruplanır.',d:'Günler işlem günüdür.',w:'Haftalar pazartesi başlar.',m:'Aylar takvime göre gruplanır.',y:'Takvim yılı kullanılır.'};
  const step={h:'saat',d:'işlem günü',w:'hafta',m:'ay',y:'ay'};
  const unit=$('interval').value[0];
  const info=$('periodMode').value==='rolling'?'Pencere bir '+step[unit]+' ilerler. Yalnızca gerekli sayıda ardışık birim varsa gösterilir.':hint[unit];
  $('periodInfo').textContent=info+' Net K/Z '+base+' bölünür.'+((start||end)?' Tarihlerle kesişen dönemler bütünüyle gösterilir.':'');
  load(0);
 }
 async function refresh(){
  const seq=++sequence,interval=$('interval').value;
  all=[];$('pager').replaceChildren();$('periodInfo').textContent='';$('rows').textContent='Dönemler hazırlanıyor…';
  try{
   const raw=interval[0]==='h'?(await (active.curves??=loadCurves(id))).raw:null;
   if(epoch!==token||seq!==sequence)return;
   all=performancePeriods(active.daily,interval,raw,$('periodMode').value==='rolling');
   filter();
  }catch(e){
   if(interval[0]==='h')delete active.curves;
   if(epoch===token&&seq===sequence)$('rows').textContent=e.message;
  }
 }
 $('filters').onsubmit=e=>e.preventDefault();
 $('interval').onchange=$('periodMode').onchange=refresh;
 for(const key of ['periodStart','periodEnd','periodResult','periodBase'])$(key).onchange=filter;
 $('periodReset').onclick=()=>{
  $('periodStart').value=$('periodEnd').value='';$('periodResult').value='all';filter();
 };
 refresh();
}
function statistics(){
 view.innerHTML='<article><div class="row"><h2>Kapalı İşlemler</h2><select id="basis">'+option('Net','Net')+option('Gross','Brüt')+'</select></div><div id="stats"></div></article>';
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
 const rows=Object.entries(object).filter(([,v])=>v===null||typeof v!=='object').map(([k,v])=>pair(k,/(BarIndex|BarNo)$/.test(k)&&Number.isInteger(v)?String(v):k.endsWith('Percent')?pct(v):val(v))).join('');
 return '<article><h2>'+esc(title)+'</h2>'+rows+'</article>';
}
function risk(){
 view.innerHTML='<div class="halves">'+fields('Portföy · Net',run.metrics)+fields('İşlem Sonuçları · Net',run.stats.All.Net)+'</div>';
}
function settings(){
 view.innerHTML='<div class="halves">'+fields(run.strategy,run.args)+fields('Sinyaller',run.signals)+'</div><div class="halves">'+fields('İşlem Ayarları',run.settings)+fields('Son Pozisyon',run.position)+'</div><article><h2>Tüm İşlem Parametreleri</h2><pre>'+esc(JSON.stringify(run.settings,null,2))+'</pre></article>';
}
async function decisionView(token,runId){
 $('heading').innerHTML='<h1>Bar Kararları</h1><div class="hint">MainTrader ve tüm çocuklar · '+esc(runId)+'</div>';
 view.innerHTML='<article><form class="row" id="decisionsForm"><label>Bar no <input type="number" id="decisionIndex" required min="0" value="0"></label><button>Bul</button><button type="button" id="decisionFirst">« Başa Git</button><button type="button" id="decisionPrev">‹ Önceki</button><button type="button" id="decisionNext">Sonraki ›</button><button type="button" id="decisionLast">Sona Git »</button><small id="decisionInfo"></small></form><div id="decisionGrid"></div></article>';
 const firstButton=$('decisionFirst'),lastButton=$('decisionLast');
 const input=$('decisionIndex'),prev=$('decisionPrev'),next=$('decisionNext'),status=$('decisionInfo'),grid=$('decisionGrid');
 let start=0,end=0,sequence=0;
 async function load(index){
  const seq=++sequence;
  firstButton.disabled=lastButton.disabled=prev.disabled=next.disabled=true;
  status.textContent='Okunuyor…';
  try{
   const catalog=await get('/catalog');
   if(token!==epoch||seq!==sequence)return;
   let file,prefix;
   const current='multipleTrader/Current/';
   for(prefix of [current,'multipleTrader/Archive/'+runId+'/', 'multipleTrader/'+runId+'/']){
    const files=catalog.filter(f=>!f.archive&&(prefix!==current||f.runId===runId)&&f.name.startsWith(prefix)&&!f.name.slice(prefix.length).includes('/'));
    file=files.find(f=>/\.csv$/i.test(f.name))||files.find(f=>/\.txt$/i.test(f.name));
    if(file)break;
   }
   if(!file){
    status.textContent='Bu koşumun ortak CSV veya TXT dosyası yok. Yazım sürüyorsa Yenile düğmesine basın.';
    return;
   }
   const data=await get('/log/'+file.id+'/decisions?bar='+index);
   if(token!==epoch||seq!==sequence)return;
   if(!data.rows.length){
    status.textContent='Bu bar bulunamadı.';
    firstButton.disabled=lastButton.disabled=prev.disabled=false;input.value=start;
    return;
   }
   const split=line=>line.split(/\.csv$/i.test(file.name)?/;(?=(?:[^"]*"[^"]*")*[^"]*$)/:'\t').map(v=>v.replace(/^"|"$/g,'').replace(/""/g,'"'));
   const columns=split(data.header),rows=data.rows.map(split);
   start=+rows[0][0];end=+rows.at(-1)[0];input.min=data.first;input.value=start;
   firstButton.disabled=prev.disabled=start<=data.first;lastButton.disabled=next.disabled=!data.more;
   status.textContent=start+' – '+end+' · '+file.name.slice(prefix.length);
   const leading=['BarNo','Date','Time','Close','MainTrader_Sinyal','MainTrader_Pozisyon','Consensus','Target','AppliedCommand','EntryBlock'];
   const fields=columns.map((key,i)=>({key,i}));
   const priority=({key,i})=>{
    const rank=leading.indexOf(key);
    if(rank>=0)return rank;
    if(i<3)return i;
    return leading.length+(key.endsWith('_Sinyal')||['BuyVotes','SellVotes','FlatVotes','Exit','ReEntryLock','ReEntryBlocked'].includes(key)?0:1);
   };
   const ordered=fields.sort((a,b)=>priority(a)-priority(b));
   const cell=(key,value)=>{
    let color='';
    if(/_(Sinyal|Pozisyon)$/.test(key))color=value==='1'?'up':value==='-1'?'down':'';
    if(value==='Buy'||value==='Long')color='up';
    if(value==='Sell'||value==='Short')color='down';
    return '<td class="'+color+'">'+esc(value==='None'||value===''?'—':value)+'</td>';
   };
   grid.innerHTML=table(ordered.map(x=>x.key),rows.map(row=>'<tr>'+ordered.map(x=>cell(x.key,row[x.i])).join('')+'</tr>').join(''));
  }catch(e){if(token===epoch&&seq===sequence)status.textContent=e.message}
 }
 $('decisionsForm').onsubmit=e=>{e.preventDefault();load(input.valueAsNumber)};
 firstButton.onclick=()=>load(+input.min);
 lastButton.onclick=()=>load(-1);
 prev.onclick=()=>load(Math.max(+input.min,start-100));
 next.onclick=()=>load(end+1);
 await load(0);
}
function logView(token){
 view.innerHTML='<article><div class="row"><h2>Rapor Dosyaları</h2><small id="logStatus"></small></div><select id="file"></select><div id="pager"></div><div id="preview"></div></article>';
 let offsets=[0],seq=0,header=[],currentPage=0,hasMore=false;
 const file=$('file');
 let countKey='',totalPages;
 function countLogPages(f){
  const key=[f.id,f.size,f.modified].join('/');
  if(key===countKey)return;
  countKey=key;
  totalPages=undefined;
  pageCounter?.abort();
  pageCounter=new AbortController();
  const {signal}=pageCounter;
  get('/log/'+f.id+'/pages',signal).then(total=>{
   if(signal.aborted||epoch!==token||key!==countKey)return;
   totalPages=total;
   if($('pageLabel'))$('pageLabel').textContent=pageLabel(currentPage,total);
  }).catch(e=>{
   if(!signal.aborted&&epoch===token){
    countKey='';
    if($('pageLabel'))$('pageLabel').textContent=pageLabel(currentPage,'?');
   }
  });
 }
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
    else if(hasMore&&next)countLogPages(next);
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
   if(data.more)countLogPages(f);
   pager(page,data.more,'100 satır / sayfa · '+date(f.modified,true),load,data.more?totalPages:(data.next?page+1:0));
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
 file.onchange=()=>{pageCounter?.abort();countKey='';filesIndex=+file.value;offsets=[0];currentPage=0;hasMore=false;$('preview').replaceChildren();$('pager').replaceChildren();load(0)};
 if(logs.length)load(0);
 logTimer=setTimeout(poll,3000);
}
refresh();
