(()=>{
const $=id=>document.getElementById(id),L=LightweightCharts,div=$('container');
const chartSettings=JSON.parse($('chartSettings').textContent);
const panelLayout=chartSettings.PanelLayout,surface=$('chartSurface');
let zigZagPick=null;
const zz=window.createZigZag?.({
 visibleBars:()=>sourceInterval(viewStart,viewEnd),
 pickBars:done=>{zigZagPick=done;startCsvPick();},
 ready:()=>loaded&&data===sourceData&&!!N,raw:()=>data===sourceData,
 value:(field,i)=>val(field,i),num:value=>num(value),date:i=>textTime(i),
 center:()=>Math.floor((viewStart+viewEnd-1)/2),go:i=>go(i,Math.min(160,capacity())),
 refreshCopies:()=>{if(placements.size)refreshPlacements();},
 recount:()=>{const panel=panelById.pane15;if(panel.enabled)plotPanel(panel);label(lastVisible);},
 redraw:()=>{for(const primitive of dividerPanes.values())primitive.redraw?.();}
});
// Ortak grafik pencereleri ve ZigZag açılır panelleri aynı başlık davranışını kullanır.
document.querySelectorAll('dialog h2,dialog .symbolBar').forEach(head=>head.classList.add('chartGrip'));
function placePanel(panel,x,y){
 panel.style.right=panel.style.bottom='auto';
 panel.style.margin='0';
 panel.style.left=Math.max(0,Math.min(x,innerWidth-panel.offsetWidth))+'px';
 panel.style.top=Math.max(0,Math.min(y,innerHeight-panel.offsetHeight))+'px';
}
function keepPanelVisible(panel){
 if(panel.offsetWidth&&panel.style.left){
  const box=panel.getBoundingClientRect();
  placePanel(panel,box.left,box.top);
 }
}
const movedPanels=new ResizeObserver(entries=>entries.forEach(entry=>keepPanelVisible(entry.target)));
window.addEventListener('resize',()=>document.querySelectorAll('.chartMoved').forEach(keepPanelVisible));
document.addEventListener('pointerdown',e=>{
 if(!e.isPrimary||e.button!==0||e.target.closest('button,input,select,textarea,a,label'))return;
 const panel=e.target.closest('.chartGrip')?.closest('dialog,[popover],#zzInfo');
 if(!panel)return;
 const box=panel.getBoundingClientRect(),dx=e.clientX-box.left,dy=e.clientY-box.top;
 const move=event=>{
  if(event.pointerId!==e.pointerId)return;
  if(!panel.classList.contains('chartMoved')){
   panel.classList.add('chartMoved');
   movedPanels.observe(panel);
  }
  placePanel(panel,event.clientX-dx,event.clientY-dy);
 };
 const stop=event=>{
  if(event.pointerId!==e.pointerId)return;
  panel.removeEventListener('pointermove',move);
  panel.removeEventListener('lostpointercapture',stop);
 };
 panel.setPointerCapture(e.pointerId);
 panel.addEventListener('pointermove',move);
 panel.addEventListener('lostpointercapture',stop);
 e.preventDefault();
});
// pane4 ve sonraki kayıtlı panel kimliklerini koru.
const panelNames=[null,null,null,null,'Signals','PnL','PnLPercent','NetReturn','NetReturnPercent',
 'GrossReturn','GrossReturnPercent','TotalCommission','RealizedPnL','RealizedPnLPercent','StrategyIndicators'];
function panelRule(id){
 if(playlist&&id!=='price'&&panelById[id]?.analysis)
  return {weight:1,min:115,visible:!!panelById[id].replayPanel};
 if(confirmed&&id!=='price'&&panelById[id]?.analysis){
  if(panelById[id].positionSignal)return {weight:.65,min:62,visible:true};
  return {weight:1,min:85,visible:panelById[id].splitPnl===true||['pane19','pane8','pane7','pane10','pane9'].includes(id)};
 }
 if(zz&&id==='pane15')return {weight:1.35,min:120,visible:true};
 const name=id==='price'?'OHLC':id.startsWith('plot-')?'StrategyIndicators':panelNames[Number(id.slice(4))];
 const rule=panelLayout.Overrides.find(item=>item.Panel===name);
 return {weight:rule?.HeightWeight??panelLayout.Default.HeightWeight,min:rule?.MinHeight??panelLayout.Default.MinHeight,
  visible:zz&&id!=='price'?false:rule?.Visible??(panelLayout.Default.Visible&&(!analysisMode||!!panelById[id]?.analysis))};
}
const fitPanels=$('fitPanels'),fitPanelsQuick=$('fitPanelsQuick');
fitPanelsQuick.checked=fitPanels.checked=!panelLayout.VerticalScrollEnabled;
fitPanelsQuick.onchange=()=>fitPanels.click();
fitPanels.onchange=()=>{
 fitPanelsQuick.checked=fitPanels.checked;
 restorePanes();
 div.scrollTop=0;
 resize(true);
};
div.append($('priceOverlay'));
const c=L.createChart(surface,{layout:{background:{color:'#0c1420'},textColor:'#93a4b9'}}),ts=c.timeScale();
const h={div,wrapper:div,series:c.addSeries(L.CandlestickSeries,{upColor:'#23c6a4',downColor:'#fa6578',borderVisible:false,wickUpColor:'#23c6a4',wickDownColor:'#fa6578'}),
 volumeSeries:c.addSeries(L.HistogramSeries,{visible:!zz,priceScaleId:'volume',priceFormat:{type:'volume'},lastValueVisible:false,priceLineVisible:false})};

const catalog=JSON.parse($('catalog').textContent);
const available=new Map(catalog.map(row=>[row.symbol,row.periods]));
const markets=Object.fromEntries(catalog.map(row=>[row.symbol,row.market]));
const instrumentInfo=Object.fromEntries(catalog.map(row=>[row.symbol,[row.market,row.symbol]]));
const standardPeriods=['01','05','10','15','20','30','60','120','240','G','H','A'];
function showPeriods(){
 const loadedPeriods=available.get(sym);
 const periods=[...new Set([...standardPeriods,...loadedPeriods])];
 const labels={G:'Günlük',H:'Haftalık',A:'Aylık',Y:'Yıllık'};
 $('period').replaceChildren(...periods.map(period=>{
  const b=document.createElement('button');
  b.dataset.k=period;
  b.textContent=labels[period]?period:(+period%60===0?+period/60+'s':+period+'d');
  b.title=labels[period]||+period+' dakika';
  b.classList.toggle('on',period===tf);
  b.setAttribute('aria-pressed',String(period===tf));
  b.disabled=!loadedPeriods.includes(period);
  if(b.disabled)b.title+=' · Veri yüklenmedi';
  return b;
 }));
}
let fmt=new Intl.NumberFormat('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:2});
const num=x=>Number.isFinite(x)?fmt.format(x):'—',int=x=>x.toLocaleString('tr-TR');
const iso=t=>new Date(t*1000).toISOString().slice(0,10),day=t=>iso(t).split('-').reverse().join('.');
const clock=(t,seconds=false)=>new Date(t*1000).toISOString().slice(11,seconds?19:16);
const up='#23c6a4',down='#fa6578',gold='#ffbe5b',blue='#5ab3ff';
const plotColors=chartSettings.PlotColors?.length?chartSettings.PlotColors:[blue,gold,'#57dbc1','#c3a5ff','#f48fb1'];
let sym=catalog[0].symbol,tf=catalog[0].defaultPeriod||catalog[0].periods[0],data,N=0,lo=0,hi=0,busy=false,token=0,job,key='',loaded=false;
window.addEventListener('keydown',e=>{
 if(e.target!==$('pineCode'))return;
 e.stopImmediatePropagation();
 if((e.ctrlKey||e.metaKey)&&e.key==='Enter'){e.preventDefault();$('pineApply').click()}
 else if((e.ctrlKey||e.metaKey)&&e.key.toLowerCase()==='s'){
  e.preventDefault();savePine();
 }else if(e.key==='Tab'&&!e.shiftKey){
  e.preventDefault();document.execCommand('insertText',false,'    ');
 }else if(e.key==='Escape')$('pineOptions').hidden=true;
},true);
const error=e=>{
 const cause=e?.error??e;
 const message=String(e?.message??cause);
 if(message.startsWith('ResizeObserver loop')){console.warn(message);return}
 const drawing=window.LightweightChartsDrawing?'Grafik':'Çizim modülü yüklenemedi';
 const location=e?.lineno?'Satır '+e.lineno+', sütun '+e.colno:'';
 const trace=[message,location,'Araç · '+drawing,cause?.stack].filter(Boolean).join('\n');
 console.error(trace);
 if(!$('errorDetails').hidden)return;
 $('busy').textContent='';
 $('errorTrace').textContent=trace;
 $('errorCopy').textContent='Kopyala';
 $('errorDetails').hidden=false;
};
$('errorClose').onclick=()=>{$('errorDetails').hidden=true};
$('errorCopy').onclick=async()=>{
 try{
  await navigator.clipboard.writeText($('errorTrace').textContent);
  $('errorCopy').textContent='Kopyalandı';
 }catch{
  const range=document.createRange();range.selectNodeContents($('errorTrace'));
  const selection=getSelection();selection.removeAllRanges();selection.addRange(range);
  $('errorCopy').textContent='Ctrl+C';
 }
};
window.addEventListener('error',error);window.addEventListener('unhandledrejection',e=>error(e.reason));

c.applyOptions({layout:{fontFamily:'Segoe UI',fontSize:12,panes:{separatorColor:'#334359'}},
 grid:{vertLines:{color:'#162234'},horzLines:{color:'#192638'}},
 rightPriceScale:{borderColor:'#293749',minimumWidth:85,scaleMargins:{top:.08,bottom:.26}},
 crosshair:{mode:0},timeScale:{timeVisible:true,secondsVisible:false,borderColor:'#293749',minBarSpacing:1.2},
 localization:{locale:'tr-TR',timeFormatter:t=>day(t)+(intraday()?' '+clock(t):'')}});
function intraday(){return /^\d+$/.test(tf)}
h.series.applyOptions({priceFormat:{type:'price',precision:2,minMove:.01},priceLineStyle:2});
h.volumeSeries.priceScale().applyOptions({scaleMargins:{top:.79,bottom:0}});
let buckets=[],viewStart=0,viewEnd=0,step=1;
const panels=[];
const analysisMode=!!catalog[0].hasAnalysis;
const chartGroups=catalog.flatMap(row=>Object.values(row.indicators));
const confirmed=chartGroups.some(group=>group.confirmed);
const playlist=chartGroups.find(group=>group.replay)?.replay;
const replayName=i=>playlist.labels.filter(label=>label===playlist.labels[i]).length>1
 ?(i+1)+' · '+playlist.labels[i]:playlist.labels[i];
const confirmationColumns=confirmed?10:0;
// ChartFrame sanal hesap sütunlarını gerçek hesap serileriyle eşleştir.
const confirmedColors={virtual:'#80bfff',actual:'#ffc857',virtualSell:'#f0b8ff',actualBuy:'#32d583',actualSell:'#ff647c'};
const virtualPnlPanels={5:17,6:18,12:20,13:21};
const virtualOffsets={2:2,3:3,9:4,10:5,4:6,5:7,6:8,7:9};
const confirmationNames={'2':'Sanal AL','1':'Gerçek AL','-2':'Sanal SAT','-1':'Gerçek SAT','0':'FLAT'};
let signalView=playlist?'0':'both',signalBar=0;
if(confirmed||playlist){
 const modes=playlist?[
  ...playlist.labels.map((_,i)=>[String(i),replayName(i),'OHLC · '+replayName(i)]),
  ['off','Sinyalleri gizle','Pozisyon renklerini ve giriş seviyelerini gizle']
 ]:[
  ['both','Birlikte','Teyit beklerken sanal, pozisyon açılınca gerçek hesabı göster'],
  ['virtual','Sanal','Sanal pozisyonları girişten çıkışa kadar göster'],
  ['actual','Gerçek','Yalnızca teyitli hesabın pozisyonlarını göster'],
  ['off','Kapalı','Pozisyon renklerini ve giriş seviyelerini gizle']
 ];
 const trigger=document.createElement('button'),group=document.createElement('div');
 trigger.id='signalView';trigger.type='button';trigger.hidden=true;
 trigger.title='OHLC sinyal görünümü';
 group.id='signalViewMenu';group.className='menu';
 if(playlist){trigger.className='replayAccount';group.classList.add('replayAccounts')}
 group.setAttribute('popover','auto');
 group.setAttribute('role','group');
 group.setAttribute('aria-label',trigger.title);
 trigger.setAttribute('popovertarget',group.id);
 const divider=document.createElement('span');
 divider.className='divider';divider.setAttribute('aria-hidden','true');
 $('quickView').before(trigger,group,divider);
 function syncSignalMenu(){
  const selected=modes.find(([mode])=>mode===signalView)[1];
  trigger.textContent=playlist?'Replay · '+(signalView==='off'?'Kapalı':selected)+' ▾':'Entry Confirmation ▾';
  trigger.title='OHLC sinyal görünümü · '+selected;
  for(const item of group.children)item.setAttribute('aria-pressed',String(item.value===signalView));
 }
 for(const [mode,text,title] of modes){
  const button=document.createElement('button');
  button.type='button';button.value=mode;button.textContent=text;button.title=title;
  button.onclick=()=>{
   group.hidePopover();
   if(mode===signalView||busy||!loaded||!analysis||data!==sourceData)return;
   const range=ts.getVisibleLogicalRange();
   signalView=mode;
   syncSignalMenu();
   analysis.selectAccount(playlist&&mode!=='off'?Number(mode):0);
   updatePriceData();
   if(range)ts.setVisibleLogicalRange(range);
   if(confirmed)updateSignalLabel(signalBar);
  };
  group.append(button);
 }
 syncSignalMenu();
}
if(confirmed){
 const key=document.createElement('strong');
 key.id='confirmedPosition';
 key.hidden=signalView==='off';
 key.title='Sanal AL açık mavi, sanal SAT açık lila. Gerçek AL zümrüt yeşili, gerçek SAT mercan.';
 $('legend').insertBefore(key,$('priceDisplay'));
}
const signalChildren=chartGroups.find(group=>group.childSignals?.length)?.childSignals??[];
const indicatorNames=[...new Set(chartGroups.flatMap(group=>group.names))];
let analysis=null;
if(analysisMode){
 const series=[
  // Keep column numbers and saved panel IDs stable when changing display order.
  [1,'Signals','#ffbe5b'],
  [3,'PnL %','#57dbc1'],
  [2,'PnL','#57dbc1'],
  [10,'Realized PnL %','#f48fb1'],
  [9,'Realized PnL','#f48fb1'],
  [5,'Net Return %',blue],
  [4,'Net Return',blue],
  [7,'Gross Return %','#c3a5ff'],
  [6,'Gross Return','#c3a5ff'],
  [8,'Total Commission','#ff9968']
 ];
 series.forEach(([column,name,color])=>{
  const read=i=>analysis&&data===sourceData?analysis.columns[column][i]:NaN;
  const lines=[[name,color,read]];
  if(confirmed&&column===1){
   panelNames[16]='VirtualSignals';
   const positionPanel=(id,title,tint,get)=>panels.push({
    id,name:title,analysis:true,positionSignal:true,levels:[0],
    lines:[[title,tint,i=>analysis&&data===sourceData?get(i):NaN,false,true]]
   });
   positionPanel('pane16','Sanal Signals',confirmedColors.virtual,i=>analysis.virtual[1][i]);
   positionPanel('pane4','Gerçek Signals',confirmedColors.actual,i=>analysis.columns[0][i]);
   return;
  }
  if(confirmed&&column in virtualOffsets){
   const offset=virtualOffsets[column];
   lines[0]=['Sanal',confirmedColors.virtual,i=>analysis&&data===sourceData?analysis.virtual[offset][i]:NaN];
   lines.push(['Gerçek',confirmedColors.actual,read]);
   const virtualPanel=virtualPnlPanels[column+3];
   if(virtualPanel){
    panelNames[virtualPanel]='Virtual'+panelNames[column+3];
    lines.forEach(([account,tint,get],j)=>{
     const title=account+' '+name;
     panels.push({id:'pane'+(j===0?virtualPanel:column+3),name:title,analysis:true,splitPnl:true,
      levels:[0],lines:[[title,tint,get,false,column===9||column===10]]});
    });
    return;
   }
  }
  const signals=column===1&&signalChildren.length>0;
  if(signals){
   lines[0][0]='MainTrader';
   const colors=['#50d6e9','#ee89c4','#98df67','#af9cff','#ff8768','#77aaff','#e2db68'];
   signalChildren.forEach(({name,id},j)=>{
    const title=signalChildren.some((other,k)=>k!==j&&other.name===name)||name==='MainTrader'?name+' · '+id:name;
    lines.push([title,colors[j%colors.length],i=>analysis&&data===sourceData?analysis.childSignals[j][i]:NaN]);
   });
  }
  const equity=!confirmed&&column>=4&&column<=7;
  const equityPercent=column===5||column===7;
  if(equity){
   const title=name.replace('Return','Equity');
   // Equity % and Return % both measure the change relative to initial capital.
   const readEquity=equityPercent?read:i=>analysis?analysis.capital+read(i):NaN;
   lines.push([title,column<=5?'#ffd54a':'#b6f554',readEquity]);
  }
  panels.push({id:'pane'+(column+3),name,analysis:true,levels:[0],lines,equity,signals,separateScale:equity&&!equityPercent});
 });
 if(indicatorNames.length){
  const colors=plotColors;
  const lines=indicatorNames.map((name,j)=>[name,colors[j%colors.length],
   i=>analysis&&data===sourceData?analysis.plotIndicators.get(name)?.[i]??NaN:NaN]);
  panels.push({id:'pane14',name:'Strateji göstergeleri',analysis:true,strategy:true,levels:[],lines});
 }
 // Her sembol ve periyotta aynı adlı panel farklı seriler içerebilir.
 const known=new Set();
 for(const group of chartGroups){
  const groups=new Map();
  (group.plots??[]).forEach((plot,index)=>{
   if(playlist&&index<playlist.width*playlist.labels.length&&index%playlist.width>=playlist.visible)return;
   if(!groups.has(plot.panel))groups.set(plot.panel,[]);
   groups.get(plot.panel).push({...plot,index});
  });
  group.plotPanels=new Map();
  for(const [name,plots] of groups){
   const id='plot-'+encodeURIComponent(JSON.stringify([name,plots.map(p=>[p.name,p.signal])]));
   group.plotPanels.set(id,plots.map(p=>p.index));
   if(known.has(id))continue;
   known.add(id);
   const colors=plotColors;
   const lines=plots.map((plot,j)=>[plot.name,colors[j%colors.length],
    i=>analysis&&data===sourceData?analysis.plots.get(id)?.[j][i]??NaN:NaN,false,plot.signal]);
   const replayPanel=playlist&&plots[0].index<playlist.width*playlist.labels.length;
   panels.push({id,name,analysis:true,customPlot:true,replayPanel,levels:[],lines});
  }
 }
}
if(confirmed){
 panelNames[19]='DeltaReturn';
 const title='Delta Return (TL)';
 const delta=i=>analysis&&data===sourceData?analysis.columns[4][i]-analysis.virtual[virtualOffsets[4]][i]:NaN;
 panels.push({id:'pane19',name:title,analysis:true,levels:[0],negativeColor:confirmedColors.actualSell,
  lines:[[title,confirmedColors.actualBuy,delta,true]]});
}
if(zz){
 panelNames[15]='ZigZag';
 panels.push({id:'pane15',name:'ZigZag · Dip (−) / Tepe (+)',levels:[0],lines:zz.counts});
}
if(playlist){
 for(const panel of panels)
  if(panel.analysis&&!panel.replayPanel)panel.name+=' · '+replayName(0);
}
const panelById=Object.fromEntries(panels.map((p,i)=>{
 p.id??='pane'+i;
 p.style={width:2,values:true,axis:false,hidden:false,down:p.negativeColor??down,
  ...Object.fromEntries(p.lines.map((line,j)=>['color'+j,line[1]]))};
 if(confirmed&&(p.splitPnl||p.positionSignal||p.lines[0]?.[0]==='Sanal'))p.style.width=1;
 if(p.signals){
  p.style.source=JSON.stringify(signalChildren.map(child=>child.id));
  p.lines.forEach((_,j)=>{p.style['hidden'+j]=false});
 }
 if(p.strategy){
  p.style.source=JSON.stringify(indicatorNames);
  indicatorNames.forEach((name,j)=>{
   p.style['width'+j]=2;
   p.style['hidden'+j]=false;
   const ma=/^(EMA|SMA|WMA)\(([1-9]\d*)\)$/.exec(name);
   if(ma){
    p.style['method'+j]=ma[1];
    p.style['period'+j]=Number(ma[2]);
   }
  });
 }
 if(p.equity)p.style.showEquity=p.separateScale;
 return [p.id,p];
}));
function isZigZagPanel(p){return zz&&p.id==='pane15'}
function plotPanel(p){
 if(p.temporary){plotInterval(p);return}
 p.series.forEach((s,j)=>{
  if(p.equity&&j===1&&!p.style.showEquity){s.setData([]);return}
  const [,,read,hist,pineStart,broken]=p.lines[j],points=[];
  for(const bar of buckets){
   if(pineStart!=null&&bar.end<=pineStart)continue;
   const value=isZigZagPanel(p)?zz.bucketValue(j,bar):read(bar.end-1);
   if(pineStart!=null&&!Number.isFinite(value)){
    if(broken&&points.length)points[points.length-1].color='transparent';
    continue;
   }
   if(pineStart!=null&&hist)points.push({time:bar.time,value,color:p.style['color'+j]});
   else if(Number.isFinite(value))points.push(hist?{time:bar.time,value,color:(isZigZagPanel(p)?p.style['color'+j]:value>=0?p.style.color0:p.style.down)+'99'}:{time:bar.time,value});
  }
  s.setData(points);
 });
}
const placements=new Map();
let maximized=null,priceIndex=0;
let paneOrder=['price',...panels.map(p=>p.id)];
if(playlist)paneOrder=['price',...panels.filter(p=>p.replayPanel).map(p=>p.id),...panels.filter(p=>!p.replayPanel).map(p=>p.id)];
function activeOrder(){return paneOrder.filter(id=>id==='price'||panelById[id].enabled)}
function syncPaneIndices(){
 const order=activeOrder();
 priceIndex=order.indexOf('price');
 for(const p of panels)p.index=order.indexOf(p.id);
}
function arrangePanes(){
 const current=['price',...panels.filter(p=>p.enabled).map(p=>p.id)];
 activeOrder().forEach((id,i)=>{
  const from=current.indexOf(id);
  if(from!==i){
   c.swapPanes(i,from);
   [current[i],current[from]]=[current[from],current[i]];
  }
 });
 syncPaneIndices();
}
const paneTools=document.createElement('div');
paneTools.id='paneTools';paneTools.hidden=true;document.body.append(paneTools);
let hoverPane=-1;
const compactPanes=new Map();
function paneButton(label,path,action){
 const button=document.createElement('button');
 button.title=label;button.setAttribute('aria-label',label);
 button.innerHTML='<svg viewBox="0 0 24 24"><path d="'+path+'"/></svg>';
 button.onclick=()=>{
  const i=hoverPane;
  paneTools.hidden=true;
  if(i<0||busy)return;
  action(i,activeOrder()[i]);
  requestAnimationFrame(positionTags);
 };
 paneTools.append(button);return button;
}
function shiftPane(i,delta){
 const order=activeOrder(),j=i+delta;
 if(maximized||!order[j])return;
 dismissRuler();clearZoom();
 const a=paneOrder.indexOf(order[i]),b=paneOrder.indexOf(order[j]);
 c.swapPanes(i,j);
 [paneOrder[a],paneOrder[b]]=[paneOrder[b],paneOrder[a]];
 syncPaneIndices();updateLayoutStatus();
}
const paneUp=paneButton('Bölmeyi yukarı taşı','M12 20V4m-7 7 7-7 7 7',i=>shiftPane(i,-1));
const paneDown=paneButton('Bölmeyi aşağı taşı','M12 4v16m-7-7 7 7 7-7',i=>shiftPane(i,1));
const paneDelete=paneButton('Bölmeyi kaldır','M4 6h16M9 6V3h6v3M6 6l1 15h10l1-15M10 10v7m4-7v7',(_,id)=>{
 if(panelById[id]?.temporary){$('intervalGraph').checked=false;syncIntervalGraph()}
 else studyRows[id].remove.click();
});
const paneShrink=paneButton('Bölmeyi küçült','M6 4l6 6 6-6M6 20l6-6 6 6',(i,id)=>{
 const pane=c.panes()[i];
 if(compactPanes.has(id)||pane.getHeight()<=40){
  pane.setHeight(compactPanes.get(id)??120);compactPanes.delete(id);
 }else{
  compactPanes.set(id,pane.getHeight());pane.setHeight(36);
 }
 requestAnimationFrame(updateLayoutStatus);
});
const paneExpand=paneButton('Bölmeyi büyüt','M3 9V4h6m6 0h6v5M3 15v5h6m6 0h6v-5',togglePane);
function paneLabel(button,label){button.title=label;button.setAttribute('aria-label',label)}
document.addEventListener('pointermove',e=>{
 if(paneTools.contains(e.target))return;
 if(e.buttons||!$('container').contains(e.target)||!loaded){paneTools.hidden=true;return}
 if(!paneTools.hidden&&hoverPane>=0){
  const rect=c.panes()[hoverPane]?.getHTMLElement()?.getBoundingClientRect();
  if(rect&&e.clientY>=rect.top&&e.clientY<rect.bottom)return;
 }
 paneTools.hidden=true;
 const panes=c.panes();
 const i=panes.findIndex(p=>{
  const r=p.getHTMLElement()?.getBoundingClientRect();
  return r&&r.height&&e.clientY>=r.top&&e.clientY<r.bottom;
 });
 if(i<0||panes.length<2)return;
 hoverPane=i;
 const r=panes[i].getHTMLElement().getBoundingClientRect();
 paneUp.hidden=!!maximized||i===0;
 paneDown.hidden=!!maximized||i===panes.length-1;
 paneDelete.hidden=i===priceIndex;
 paneShrink.hidden=!!maximized;
 const small=compactPanes.has(activeOrder()[i])||panes[i].getHeight()<=40;
 paneLabel(paneShrink,small?'Bölmeyi geri yükle':'Bölmeyi küçült');
 paneShrink.querySelector('path').setAttribute('d',small?'M6 10l6-6 6 6M6 14l6 6 6-6':'M6 4l6 6 6-6M6 20l6-6 6 6');
 paneLabel(paneExpand,maximized?'Bölmeleri geri yükle':'Bölmeyi büyüt');
 paneTools.style.top=(Math.max(r.top,$('container').getBoundingClientRect().top)+4)+'px';
 paneTools.style.left=(r.left+ts.width()-5)+'px';
 paneTools.hidden=false;
});
document.documentElement.addEventListener('pointerleave',()=>paneTools.hidden=true);
let ruler=null,rulerButton=null,syncRuler=null,lastRulerClick=-Infinity;
const zoomLayer=$('areaZoom'),zoomRect=zoomLayer.firstElementChild,zoomHistory=[];
let zoomStart=null,zoomButton=null,zoomOutButton=null;
function cancelZoom(){
 zoomLayer.hidden=zoomRect.hidden=true;zoomStart=null;
 zoomButton?.setAttribute('aria-pressed','false');
 if(zoomOutButton)zoomOutButton.hidden=!zoomHistory.length;
}
function clearZoom(){
 while(zoomHistory.length){
  const {scale,range,auto}=zoomHistory.pop();
  if(auto||!range)scale.setAutoScale(true);
  else scale.setVisibleRange(range);
 }
 cancelZoom();
}
function armZoom(){
 if(!zoomLayer.hidden){cancelZoom();return}
 if(!loaded||busy||pickingCsv||!N)return;
 resetTool();
 flush();clearTimeout(job);
 const r=$('container').getBoundingClientRect();
 Object.assign(zoomLayer.style,{left:r.left+'px',top:r.top+'px',width:ts.width()+'px',height:(r.height-ts.height())+'px'});
 zoomLayer.hidden=false;zoomButton.setAttribute('aria-pressed','true');
}
zoomLayer.onpointerdown=e=>{
 if(e.button!==0||zoomStart)return;
 const panes=c.panes(),index=panes.findIndex(p=>{
  const r=p.getHTMLElement().getBoundingClientRect();
  return r.height&&e.clientY>=r.top&&e.clientY<r.bottom;
 });
 if(index<0)return;
 const series=index===priceIndex?h.series:panels.find(p=>p.enabled&&p.index===index)?.series[0];
 if(!series)return;
 const r=panes[index].getHTMLElement().getBoundingClientRect(),layer=zoomLayer.getBoundingClientRect();
 zoomStart={id:e.pointerId,series,r,layer,x:e.clientX,y:e.clientY};
 zoomLayer.setPointerCapture(e.pointerId);e.preventDefault();
};
function zoomBounds(e){
 const {x,y,r,layer}=zoomStart;
 const x2=clamp(e.clientX,layer.left,layer.right),y2=clamp(e.clientY,r.top,r.bottom);
 return {left:Math.min(x,x2)-layer.left,top:Math.min(y,y2)-layer.top,width:Math.abs(x-x2),height:Math.abs(y-y2)};
}
zoomLayer.onpointermove=e=>{
 if(zoomStart?.id!==e.pointerId)return;
 const rect=zoomBounds(e);
 for(const k in rect)zoomRect.style[k]=rect[k]+'px';
 zoomRect.hidden=false;
};
zoomLayer.onpointerup=e=>{
 if(zoomStart?.id!==e.pointerId)return;
 const {series,r,layer}=zoomStart,{left,top,width,height}=zoomBounds(e);
 cancelZoom();
 if(width<5||height<5||!buckets.length)return;
 const a=ts.coordinateToLogical(left),b=ts.coordinateToLogical(left+width);
 if(a==null||b==null||b<0||a>buckets.length-1)return;
 const first=buckets[clamp(Math.round(a),0,buckets.length-1)].start;
 const last=buckets[clamp(Math.round(b),0,buckets.length-1)].end;
 const y=top+layer.top-r.top,from=series.coordinateToPrice(y+height),to=series.coordinateToPrice(y);
 if(!Number.isFinite(from)||!Number.isFinite(to)||from===to||last-first<minimum())return;
 const scale=series.priceScale();
 const visible=ts.getVisibleLogicalRange();
 const offsets=visible?[visible.from-clamp(Math.round(visible.from),0,buckets.length-1),visible.to-lastVisible]:[0,0];
 zoomHistory.push({scale,range:scale.getVisibleRange(),auto:scale.options().autoScale,start:viewStart,end:viewEnd,granularity:step,offsets});
 render(first,last);
 scale.setVisibleRange({from:Math.min(from,to),to:Math.max(from,to)});
 zoomOutButton.hidden=false;
};
function undoZoom(){
 if(!loaded||busy||!zoomHistory.length){cancelZoom();return}
 const {start,end,granularity,offsets}=zoomHistory[0];
 flush();
 render(start,end,{granularity,offsets});
 clearZoom();
}
zoomLayer.onpointercancel=zoomLayer.oncontextmenu=e=>{e.preventDefault();cancelZoom()};
window.addEventListener('resize',cancelZoom);
window.addEventListener('blur',cancelZoom);
window.addEventListener('keydown',e=>{
 if(e.key==='Escape'&&!zoomLayer.hidden){cancelZoom();e.stopPropagation()}
},true);
function restorePanes(){
 if(!maximized)return;
 paneTools.hidden=true;
 const {weights,rows,scrollTop}=maximized;
 maximized=null;
 for(const row of rows)row.classList.remove('collapsedPane');
 c.panes().forEach((pane,i)=>pane.setStretchFactor(weights[i]));
 resize('restore');div.scrollTop=scrollTop;
 requestAnimationFrame(positionTags);
}
function togglePane(index){
 paneTools.hidden=true;
 if(maximized){restorePanes();return}
 const panes=c.panes();
 if(!panes[index]||panes.length<2)return;
 const rows=[];
 const companion=index===priceIndex&&panelById.intervalReturn?.enabled?panelById.intervalReturn.index:-1;
 maximized={index,companion,scrollTop:div.scrollTop,weights:panes.map(p=>p.getStretchFactor()),rows};
 panes.forEach((pane,i)=>{
  const row=pane.getHTMLElement();
  if(i!==index&&i!==companion)rows.push(row);
  if(i<panes.length-1&&!(i===index&&companion===index+1))rows.push(row.nextElementSibling);
  pane.setStretchFactor(i===index?4:i===companion?1:0);
 });
 for(const row of rows)row.classList.add('collapsedPane');
 div.scrollTop=0;resize();
 requestAnimationFrame(positionTags);
}
const updateClock=$('updateClock'),updateInfo=$('updateInfo');
function markLastUpdate(){
 const now=new Date(),stamp=$('lastUpdate');
 stamp.dateTime=now.toISOString();
 stamp.textContent=now.toLocaleDateString('tr-TR',{day:'2-digit',month:'2-digit',year:'numeric'})+
  ' · '+now.toLocaleTimeString('tr-TR',{hour12:false});
 updateClock.title='Son güncelleme · '+stamp.textContent;
 updateClock.setAttribute('aria-label',updateClock.title);
}
function positionUpdateInfo(){
 const rect=updateClock.getBoundingClientRect();
 updateInfo.style.left=Math.max(6,Math.min(rect.left,innerWidth-226))+'px';
 updateInfo.style.top=rect.bottom+7+'px';
}
updateInfo.onbeforetoggle=e=>{if(e.newState==='open')positionUpdateInfo()};
$('tools').addEventListener('scroll',()=>{if(updateInfo.matches(':popover-open'))positionUpdateInfo()});
window.addEventListener('resize',()=>{if(updateInfo.matches(':popover-open'))positionUpdateInfo()});
function positionTags(){
 const origin=div.getBoundingClientRect().top-div.scrollTop;
 const panes=c.panes();
 const main=panes[priceIndex]?.getHTMLElement();
 $('priceOverlay').hidden=!!maximized&&maximized.index!==priceIndex;
 if(main)$('priceOverlay').style.top=(main.getBoundingClientRect().top-origin+3)+'px';
 for(const p of panels){
  p.tag.hidden=!p.enabled||!!maximized&&p.index!==maximized.index&&p.index!==maximized.companion;
  if(p.tag.hidden)continue;
  const node=panes[p.index]?.getHTMLElement();
  if(node)p.tag.style.top=(node.getBoundingClientRect().top-origin+3)+'px';
 }
 if(placements.size)positionPlacements();
}
// Zaman ayraçları panelin kendisine bağlıdır. Bir seriyi gizlemek ayraçları kaldırmaz.
const dividerUnits={
 min:['Dakika','dk',60],s:['Saatlik','S',3600],d:['Günlük','G',86400],
 w:['Haftalık','H',604800],m:['Aylık','A',2592000],y:['Yıllık','Y',31536000]
};
const dividerKey='algotrade.dividers.v1';
const dividerMenu=$('dividerMenu');
let dividerPrefs={byPeriod:true,profiles:{}},dividerSettings,dividerCache;
const dividerPanes=new Map();
function defaultDividers(){
 const colors=['#8194aa','#92abc7','#569ef5','#f3a24c','#bc8ef7'];
 return {thin:true,labels:false,rows:['s','d','w','m','y'].map((unit,i)=>({
  unit,n:1,on:unit==='d',color:colors[i],opacity:i===0?35:55,width:1,style:['dot','dash','dash','solid','solid'][i]
 }))};
}
try{
 const stored=JSON.parse(localStorage.getItem(dividerKey));
 if(stored?.profiles&&typeof stored.byPeriod==='boolean')dividerPrefs=stored;
}catch{}
function dividerProfile(){return dividerPrefs.byPeriod?'tf-'+tf:'common'}
function saveDividers(){
 dividerPrefs.profiles[dividerProfile()]=dividerSettings;
 try{localStorage.setItem(dividerKey,JSON.stringify(dividerPrefs))}catch{}
 dividerCache=null;
 for(const primitive of dividerPanes.values())primitive.redraw?.();
}
function loadDividers(){
 dividerSettings=dividerPrefs.profiles[dividerProfile()]??defaultDividers();
 for(const row of dividerSettings.rows)if(!row.custom)row.n=1;
 dividerCache=null;
 if(dividerMenu.matches(':popover-open'))drawDividerMenu();
}
function dividerPeriod(t,row){
 if(row.unit==='m'||row.unit==='y'){
  const date=new Date(t*1000),year=date.getUTCFullYear();
  return Math.floor((row.unit==='m'?year*12+date.getUTCMonth():year)/row.n);
 }
 // Haftalar pazartesi, günler grafik saatinde gece yarısı başlar.
 return Math.floor((t+(row.unit==='w'?3*86400:0))/(dividerUnits[row.unit][2]*row.n));
}
function visibleDividers(){
 const range=ts.getVisibleLogicalRange();
 if(!range||!buckets.length)return [];
 const {from,to}=range,width=ts.width();
 if(dividerCache?.bars===buckets&&dividerCache.from===from&&dividerCache.to===to&&dividerCache.width===width)return dividerCache.lines;
 const lines=[];
 dividerCache={bars:buckets,from,to,width,lines};
 const first=Math.max(0,Math.floor(from)),last=Math.min(buckets.length-1,Math.ceil(to));
 if(first>last||!width)return lines;
 const size=r=>r.n*dividerUnits[r.unit][2];
 const rows=dividerSettings.rows.filter(r=>r.on).sort((a,b)=>size(b)-size(a));
 const gap=dividerSettings.thin?48:1;
 const occupied=new Uint8Array(width+1);
 for(const row of rows){
  let previous=buckets[first].start?dividerPeriod(time(buckets[first].start-1),row):null;
  for(let i=first;i<=last;i++){
   const bar=buckets[i],period=dividerPeriod(time(bar.end-1),row);
   if(period===previous)continue;
   const before=previous;
   previous=period;
   const x=Math.round(ts.logicalToCoordinate(i));
   if(x<0||x>width||occupied[x])continue;
   occupied.fill(1,Math.max(0,x-gap+1),x+gap);
   // Gruplu mumda etiketi ilk zaman geçişinin gerçek barına bağla.
   let start=bar.start,end=bar.end-1;
   if(dividerSettings.labels){
    while(start<end){
     const mid=Math.floor((start+end)/2);
     if(dividerPeriod(time(mid),row)===before)start=mid+1;
     else end=mid;
    }
   }
   lines.push({x,row,t:time(start)});
  }
 }
 return lines;
}
function drawDividers(target,pane,labels){
 if(labels&&(!dividerSettings.labels||pane.paneIndex()!==priceIndex))return;
 const lines=visibleDividers();
 if(!lines.length)return;
 target.useMediaCoordinateSpace(({context:ctx,mediaSize})=>{
  ctx.save();
  let lastLabel=-Infinity;
  const ordered=labels?lines.slice().sort((a,b)=>a.x-b.x):lines;
  for(const {x,row,t} of ordered){
   if(!labels){
    const pos=x+(row.width%2 ? .5 : 0);
    ctx.globalAlpha=row.opacity/100;ctx.lineWidth=row.width;ctx.strokeStyle=row.color;
    ctx.setLineDash(row.style==='solid'?[]:row.style==='dash'?[5,4]:[1,3]);
    ctx.beginPath();ctx.moveTo(pos,0);ctx.lineTo(pos,mediaSize.height);ctx.stroke();
   }else if(x>lastLabel+5){
    const label=dividerLabel(row,t);
    ctx.font='11px Segoe UI';ctx.globalAlpha=.95;
    const width=ctx.measureText(label).width+8;
    if(x+width>mediaSize.width)continue;
    ctx.fillStyle='#0c1420';ctx.fillRect(x+1,mediaSize.height-18,width,17);
    ctx.fillStyle=row.color;ctx.fillText(label,x+5,mediaSize.height-5);
    lastLabel=x+width;
   }
  }
  ctx.restore();
 });
}
function dividerLabel(row,t){
 return row.unit==='min'||row.unit==='s'?day(t).slice(0,5)+' '+clock(t).slice(0,5):day(t);
}
function attachDividers(){
 for(const pane of c.panes()){
  const views=['bottom','top'].map(order=>({
   zOrder:()=>order,renderer:()=>({draw:target=>drawDividers(target,pane,order==='top')})
  }));
  views.push({zOrder:()=>'top',renderer:()=>({draw(target){
   drawIntervalOverlay(target,pane);
   drawBarChanges(target,pane);
   if(zz&&loaded){
    zz.beginPane(pane);
    if(pane.paneIndex()===priceIndex)zz.draw(pane,target,buckets,ts,alternate||h.series);
    else for(const copy of placements.values()){
     if(copy.item.kind==='zigzag'&&!copy.hidden&&copy.series.length&&panelById[copy.target]?.index===pane.paneIndex())
      zz.draw(pane,target,buckets,ts,copy.series[0],copy.item.k);
    }
   }
  }})});
  const primitive={attached({requestUpdate}){this.redraw=requestUpdate},paneViews:()=>views};
  pane.attachPrimitive(primitive);
  dividerPanes.set(pane,primitive);
 }
}
function detachDividers(){
 for(const [pane,primitive] of dividerPanes)pane.detachPrimitive(primitive);
 dividerPanes.clear();
}
loadDividers();
function drawDividerMenu(){
 $('thinDividers').checked=dividerSettings.thin;
 $('rememberDividers').checked=dividerPrefs.byPeriod;
 $('labelDividers').checked=dividerSettings.labels;
 const rows=$('dividerRows');
 rows.replaceChildren();
 for(const row of dividerSettings.rows){
  const entry=document.createElement('div');
  entry.className='dividerEntry';
  entry.innerHTML='<div class="dividerLine"><label><input type="checkbox"><span></span></label>'+
   '<input type="number" min="1" max="9999" aria-label="Ayraç aralığı"><select aria-label="Zaman birimi"></select>'+
   '<button class="dividerSample" title="Çizgi tipi ve kalınlığı"><span></span></button>'+
   '<button class="dividerColor" title="Renk ve opaklık"></button></div>'+
   '<div class="dividerEdit" hidden><select aria-label="Çizgi tipi"><option value="solid">Düz</option><option value="dash">Kesikli</option><option value="dot">Noktalı</option></select>'+
   '<select aria-label="Çizgi kalınlığı"><option value="1">1 px</option><option value="2">2 px</option><option value="3">3 px</option></select>'+
   '<input type="color" aria-label="Çizgi rengi"><input type="range" min="5" max="100" aria-label="Opaklık"><output></output></div>';
  const [on,n,color,opacity]=entry.querySelectorAll('input');
  const [unit,style,width]=entry.querySelectorAll('select');
  const [sample,swatch]=entry.querySelectorAll('button');
  const editor=entry.querySelector('.dividerEdit');
  const caption=entry.querySelector('label span');
  const code=document.createElement('b');
  caption.before(code);
  caption.textContent=row.custom?'Özel':dividerUnits[row.unit][0];
  n.hidden=unit.hidden=!row.custom;
  n.title='Ayraç aralığını değiştir';
  for(const [id,[name,suffix]] of Object.entries(dividerUnits)){
   if(row.custom||id===row.unit)unit.add(new Option(suffix,id));
  }
  on.checked=row.on;n.value=row.n;unit.value=row.unit;unit.disabled=!row.custom;
  style.value=row.style;width.value=row.width;color.value=row.color;opacity.value=row.opacity;
  function preview(){
   code.textContent=row.n+dividerUnits[row.unit][1];
   swatch.style.background=row.color;
   const line=sample.firstElementChild;
   line.style.borderTop=row.width+'px '+({solid:'solid',dot:'dotted',dash:'dashed'})[row.style]+' '+row.color;
   line.style.opacity=row.opacity/100;
   entry.querySelector('output').textContent=row.opacity+'%';
  }
  preview();
  function changeRow(){
   if(!n.value||!n.validity.valid)n.value=row.n;
   Object.assign(row,{on:on.checked,n:n.valueAsNumber,unit:unit.value,style:style.value,
    width:Number(width.value),color:color.value,opacity:opacity.valueAsNumber});
   preview();saveDividers();
  }
  on.onchange=n.onchange=unit.onchange=style.onchange=width.onchange=color.oninput=opacity.oninput=changeRow;
  sample.onclick=swatch.onclick=()=>{
   const open=editor.hidden;
   for(const el of rows.querySelectorAll('.dividerEdit'))el.hidden=true;
   editor.hidden=!open;
  };
  if(row.custom){
   const remove=document.createElement('button');
   remove.title='Özel ayracı kaldır';remove.textContent='×';
   remove.onclick=()=>{dividerSettings.rows.splice(dividerSettings.rows.indexOf(row),1);entry.remove();saveDividers()};
   entry.firstElementChild.append(remove);
  }
  rows.append(entry);
 }
}
dividerMenu.onbeforetoggle=e=>{
 if(e.newState!=='open')return;
 drawDividerMenu();
 const rect=$('dividerButton').getBoundingClientRect();
 dividerMenu.style.left=clamp(rect.left,4,Math.max(4,innerWidth-354))+'px';
 dividerMenu.style.top=rect.bottom+5+'px';
 dividerMenu.style.maxHeight=Math.max(100,innerHeight-rect.bottom-20)+'px';
};
dividerMenu.onkeydown=e=>e.stopPropagation();
$('thinDividers').onchange=e=>{dividerSettings.thin=e.target.checked;saveDividers()};
$('labelDividers').onchange=e=>{dividerSettings.labels=e.target.checked;saveDividers()};
$('rememberDividers').onchange=e=>{
 dividerPrefs.byPeriod=e.target.checked;
 dividerSettings=structuredClone(dividerSettings);
 saveDividers();
};
$('hideDividers').onclick=()=>{
 for(const row of dividerSettings.rows)row.on=false;
 saveDividers();drawDividerMenu();
};
$('resetDividers').onclick=()=>{dividerSettings=defaultDividers();saveDividers();drawDividerMenu()};
$('addDivider').onclick=()=>{
 dividerSettings.rows.push({custom:true,on:true,n:15,unit:'min',style:'dot',width:1,color:'#47c4ae',opacity:65});
 saveDividers();drawDividerMenu();
 const field=$('dividerRows').lastElementChild.querySelector('input[type=number]');
 field.focus();field.select();
};
function configurePanels(){
 detachDividers();
 paneTools.hidden=true;
 dismissRuler();
 clearZoom();
 restorePanes();
 const view=ts.getVisibleLogicalRange();
 compactPanes.clear();
 for(const copy of placements.values())detachPlacement(copy);
 if(priceIndex)c.swapPanes(0,priceIndex);
 for(const p of [...panels].reverse())for(const s of p.series||[])c.removeSeries(s);
 let index=0;
 for(const p of panels){
  p.series=[];p.tag.hidden=!p.enabled;
  if(!p.enabled)continue;
  p.index=++index;
  if(p.temporary){
   const line=c.addSeries(L.BaselineSeries,{baseValue:{type:'price',price:0},lineWidth:2,
    topLineColor:'#39d9a6',bottomLineColor:'#ff798d',topFillColor1:'#39d9a64a',topFillColor2:'#39d9a607',
    bottomFillColor1:'#ff798d07',bottomFillColor2:'#ff798d4a',priceLineVisible:false,lastValueVisible:false,
    priceFormat:{type:'percent',precision:2,minMove:.01}},index);
   line.createPriceLine({price:0,color:'#899bb5',lineWidth:1,lineStyle:2,axisLabelVisible:false});
   p.series.push(line);plotInterval(p);
   continue;
  }
  for(const [j,[,,,hist]] of p.lines.entries()){
   const equity=p.equity&&j===1;
   const s=c.addSeries(hist?L.HistogramSeries:L.LineSeries,{
    ...(equity&&p.separateScale?{priceScaleId:'left'}:{}),
    color:p.style['color'+j],lineWidth:p.style['width'+j]??p.style.width,lineType:(p.lines[j][4]||p.name==='Signals'||p.name.startsWith('Realized PnL')||p.name==='Total Commission')?1:0,priceLineVisible:false,
    visible:equity?p.style.showEquity:!p.style.hidden&&!p.style['hidden'+j],lastValueVisible:p.style.axis,crosshairMarkerRadius:2,priceFormat:{type:'price',precision:2,minMove:.01}},index);
   p.series.push(s);
  }
  const main=p.series[0];
  // Equal price ranges with a small vertical offset keep the two parallel lines distinct.
  main.priceScale().applyOptions({scaleMargins:{top:p.separateScale&&p.style.showEquity ? .35 : .21,bottom:.07}});
  if(p.separateScale)p.series[1].priceScale().applyOptions({visible:p.style.showEquity,scaleMargins:{top:.21,bottom:.21}});
  if(p.positionSignal)main.applyOptions({autoscaleInfoProvider:()=>({priceRange:{minValue:-1,maxValue:1}})});
  if(p.levels.length===2)main.applyOptions({autoscaleInfoProvider:()=>({priceRange:{minValue:0,maxValue:100}})});
  for(const price of p.levels)main.createPriceLine({price,color:'#52637c',lineWidth:1,lineStyle:2,axisLabelVisible:false});
  if(N)plotPanel(p);
 }
 arrangePanes();
 attachDividers();
 if(placements.size)refreshPlacements();
 resize(true);
 if(view)ts.setVisibleLogicalRange(view);
 requestAnimationFrame(positionTags);
}
for(const p of panels){
 p.enabled=panelRule(p.id).visible;
 p.tag=document.createElement('div');p.tag.className='readout';div.append(p.tag);
}
function resize(reset=false){
 paneTools.hidden=true;
 const panes=c.panes(),order=activeOrder(),rules=order.map(panelRule);
 const scroll=!fitPanels.checked&&!maximized;
 div.classList.toggle('scrollable',scroll);
 // Ayırıcılar ve her panelin tam piksele yuvarlanması için pay bırak.
 const frame=Math.max(30,ts.height())+3*panes.length;
 const unit=panelLayout.Default.MinHeight/panelLayout.Default.HeightWeight;
 const targets=rules.map((rule,i)=>compactPanes.has(order[i])?36:Math.max(rule.min,Math.round(rule.weight*unit)));
 const required=targets.reduce((sum,h)=>sum+h,0);
 const height=scroll?Math.max(div.clientHeight,required+frame):div.clientHeight;
 surface.style.height=height+'px';
 if(reset===true&&!maximized){
  panes.forEach((pane,i)=>pane.setStretchFactor(scroll?targets[i]:rules[i].weight));
 }
 const repaint=reset===true||reset==='restore';
 c.resize(div.clientWidth,height,repaint);
 if(repaint)positionTags();
 requestAnimationFrame(positionTags);
}
div.addEventListener('scroll',()=>{paneTools.hidden=true});
div.addEventListener('wheel',event=>{
 if(event.shiftKey&&div.scrollHeight>div.clientHeight&&!fitPanels.checked){
  event.preventDefault();event.stopPropagation();
  div.scrollTop+=event.deltaY||event.deltaX;
 }
},{capture:true,passive:false});
configurePanels();
window.addEventListener('pointerup',()=>requestAnimationFrame(positionTags));
window.addEventListener('resize',resize);
const time=i=>data[i]*60,val=(k,i)=>data[k*N+i]/100;
const [indexCell,stampCell,...priceCells]=$('ohlc').tBodies[0].rows[0].cells;
const verticalCells=$('verticalInfo').querySelectorAll('dd');
const percentFormat=new Intl.NumberFormat('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:2,signDisplay:'exceptZero'});
// Alt panel ve OHLC kopyaları aynı barı, seri adlarını ve renkleri kullanır.
function updateStudyValues(output,p,index,onlyLine=null){
 if(output.hidden||!Number.isInteger(index))return;
 const count=onlyLine!=null||p.equity?1:p.lines.length;
 while(output.childElementCount>count)output.lastElementChild.remove();
 for(let k=0;k<count;k++){
  const j=onlyLine??k;
  const [name,,read,hist]=p.lines[j],value=read(index);
  const formatted=Number.isFinite(value)?num(value):'—';
  const text=count>1?name+' '+formatted:formatted;
  const span=output.children[k]??output.appendChild(document.createElement('span'));
  span.hidden=!!p.signals&&!!p.style['hidden'+j];
  if(span.textContent!==text)span.textContent=text;
  span.style.color=hist&&!isZigZagPanel(p)&&value<0?p.style.down:p.style['color'+j];
 }
 if(p.equity&&p.style.showEquity)p.equityRow.output.textContent=num(p.lines[1][2](index));
}
function label(i,exact=null){
 if(exact==null&&(i<0||i>=N))return;
 const displayed=prefs.kind==='ha'?haBars:buckets;
 // Seçim katmanı fare olaylarını yakalarken OHLC satırı da seçilen tek barı izler.
 const bar=exact==null?displayed[i]:{
  start:exact,end:exact+1,time:time(exact),open:val(1,exact),high:val(2,exact),
  low:val(3,exact),close:val(4,exact),volume:data[5*N+exact],
  turnover:data===sourceData?turnoverData?.[exact]:null
 };
 if(!bar)return;
 const previous=(exact==null?displayed[i-1]?.close:null)??(bar.start>0?val(4,bar.start-1):null);
 const t=bar.time;i=bar.end-1;
 if(confirmed)updateSignalLabel(i);
 zz?.updateRows(i);
 const barIndex=String(data.sourceIndices?data.sourceIndices[i]:i);
 if(indexCell.textContent!==barIndex)indexCell.textContent=barIndex;
 const stamp=day(t)+(intraday()?' '+clock(t):'');
 $('stamp').textContent=day(t)+' '+clock(t,true);
 if(stampCell.textContent!==stamp)stampCell.textContent=stamp;
 const delta=previous==null?null:bar.close-previous;
 const signed=v=>(v>0?'+':'')+num(v);
 const direction=delta??bar.close-bar.open;
 $('ohlc').style.setProperty('--change',direction>0?up:direction<0?down:'#d2deec');
 const cells=[num(bar.open),num(bar.high),num(bar.low),num(bar.close),
  delta==null?'—':signed(delta),previous?percentFormat.format(delta/Math.abs(previous)*100)+'%':'—'];
 cells.forEach((text,j)=>{if(priceCells[j].textContent!==text)priceCells[j].textContent=text});
 if($('infoView').value==='vertical'){
  const amount=bar.turnover;
  const equity=(instrumentInfo[sym]?.[0]??markets[sym])==='IMKBH';
  const average=equity&&bar.volume&&amount?num(amount/bar.volume):'—';
  const details=[barIndex,day(t),intraday()?clock(t):'—',...cells.slice(0,4),
   amount==null?'—':int(amount),int(bar.volume),average,cells[4]+' ('+cells[5]+')'];
  $('verticalInfo').style.setProperty('--change',$('ohlc').style.getPropertyValue('--change'));
  details.forEach((v,j)=>{verticalCells[j].textContent=v});
 }
 for(const copy of placements.values())updatePlacementValue(copy,i);
 $('volumeValue').textContent=int(bar.volume)+' lot';
 $('volumeValue').style.color=bar.close>=bar.open?styles.volume.color:styles.volume.down;
 for(const p of panels){
  if(p.strategy){
   p.rows.forEach(({row,output},j)=>{
    if(!row.hidden&&!output.hidden)output.textContent=num(p.lines[j][2](i));
   });
   continue;
  }
  if(p.temporary){
   const item=intervalBar(bar);
   p.tag.textContent='Aralık değişimi %  '+(item?intervalPercent(item.close):'—');
  }else updateStudyValues(studyRows[p.id].output,p,i);
 }
 if(!$('treePanel').hidden&&!$('dataRows').hidden)drawData(bar,cells,i,direction);
}
c.subscribeCrosshairMove(p=>{
 if(busy||!N)return;
 const i=p.logical==null?lastVisible:Math.round(p.logical);
 if(intervalOpen){
  showIntervalTip(p,i);
  if(pickDrag||p.logical==null||!autoCopyActive()&&(choosing>=0||copyingBars&&singleCopy)){
   labelSelection();
   return;
  }
 }
 label(buckets[i]?i:lastVisible);
});
function seek(t){let a=0,b=N;while(a<b){const m=(a+b)>>1;if(time(m)<t)a=m+1;else b=m}return Math.min(N-1,a)}
// Half-open intervals [a,b) are always in original bars, even for the grouped view.
const rail=$('range'),thumb=$('thumb'),tip=$('tip');
const clamp=(x,a,b)=>Math.max(a,Math.min(x,b));
const minimum=()=>Math.min(N,2),normalSpan=()=>Math.min(N,Math.max(40,Math.round(innerWidth/8.6)));
const capacity=()=>Math.max(100,Math.min(1800,Math.floor(($('container').clientWidth-99)/1.65)));
let activeDate=null;
let lastVisible=0,drag=null,pending=0,requested=null,expected=null;
function centered(i,size){
 size=clamp(Math.round(size),minimum(),N);
 const a=clamp(Math.round(i-size/2),0,N-size);
 return [a,a+size];
}
// A logarithmic component keeps a minute-scale viewport usable in a multi-year history.
const gripWidth=64;
function railScale(a,b){
 const span=Math.max(minimum(),b-a);
 return span>=N?0:(.4+.6*Math.log(N/span)/Math.log(N/minimum()))/N;
}
function geometry(a,b,w){
 const scale=(w-gripWidth)*railScale(a,b);
 return [scale*a,w-scale*(N-b)];
}
function moveEdge(part,x,a,b,w){
 const left=part==='left';
 let l=left?0:a+minimum(),r=left?b-minimum():N;
 const pixel=v=>left?geometry(v,b,w)[0]:geometry(a,v,w)[1];
 while(l<r){const mid=Math.floor((l+r)/2);if(pixel(mid)<x)l=mid+1;else r=mid}
 return left?[l,b]:[a,l];
}
function textTime(i){const t=time(i);return day(t)+(intraday()?' '+clock(t):'')}
function paint(a,b){
 if(!N||b<=a)return;
 if(referenceLine)setBasePrice(prefs.baseLevel??val(4,a));
 const w=rail.clientWidth,[x,y]=geometry(a,b,w);
 // Kenar boşlukları ray genişliğiyle aynı karede değişsin.
 const scale=railScale(a,b);
 const inset=bars=>'calc('+scale*bars*100+'% - '+scale*bars*gripWidth+'px)';
 thumb.style.left=inset(a);
 thumb.style.right=inset(N-b);
 tip.textContent=textTime(a)+'  –  '+textTime(b-1)+'  ·  '+int(b-a)+' mum';
 tip.style.left=clamp((x+y)/2,170-rail.offsetLeft,rail.parentElement.clientWidth-rail.offsetLeft-170)+'px';
 for(const [el,lo,hi,v] of [[$('leftGrip'),0,b-minimum(),a],[$('rightGrip'),a+minimum()-1,N-1,b-1],[$('moveGrip'),0,N-(b-a),a]]){
  el.setAttribute('aria-valuemin',lo+1);el.setAttribute('aria-valuemax',hi+1);
  el.setAttribute('aria-valuenow',v+1);el.setAttribute('aria-valuetext',el.id==='moveGrip'?tip.textContent:textTime(v));
 }
 // Görünen aralık [a,b) olduğundan son barın indeksi b-1.
 const visible=b-a,travel=N-visible;
 const percent=travel>0?100*a/travel:0;
 const unit=prefs.kind==='renko'?'tuğla':'bar';
 $('status').textContent=int(N)+' / ['+a+'-'+(b-1)+'] / ['+percent.toFixed(2)+'%] / '+int(visible);
 $('status').title='Toplam '+unit+' / [İlk-son indeks] / [Kaydırma yüzdesi] / Görünen '+unit+
  (step>1?' · Gruplama ×'+int(step):'');
 const centerTime=time(Math.floor((a+b-1)/2));
 $('date').value=iso(centerTime);
 $('dateText').value=day(centerTime);
}
// Grafik ve alt kaydırıcı aynı görünür mum sınırlarını kullanır.
function syncVisibleBars(range){
 const first=clamp(Math.round(range.from),0,buckets.length-1);
 lastVisible=clamp(Math.round(range.to),first,buckets.length-1);
 viewStart=buckets[first].start;
 viewEnd=buckets[lastVisible].end;
 if(activeDate&&(viewStart!==activeDate.start||viewEnd!==activeDate.end||data!==activeDate.data)){
  activeDate.button.removeAttribute('aria-pressed');
  activeDate=null;
 }
 paint(viewStart,viewEnd);
}
function render(a,b,rebase=null){
 if(!N||busy||b<=a)return;
 clearTimeout(job);busy=true;
 const span=b-a,granularity=rebase?.granularity??Math.ceil(span/capacity());
 let first;
 if(!rebase&&step===1&&granularity===1&&buckets.length&&(lo===0||a>=lo+100)&&(hi===N||b<=hi-100)){
  first=a-lo;lastVisible=b-lo-1;
 }else{
  step=granularity;
  const pad=step===1?Math.floor((6000-span)/2):Math.ceil(span/step);
  lo=Math.max(0,a-step*pad);hi=Math.min(N,b+step*pad);
  if(step===1){lo=Math.max(0,Math.min(lo,N-6000));hi=Math.min(N,lo+6000)}
  buckets=[];
  const vol=[];
  function append(start,end){
   for(let i=start;i<end;i+=step){
    const stop=Math.min(i+step,end),t=time(i),open=val(1,i),close=val(4,stop-1);
    let high=-Infinity,low=Infinity,volume=0;
    for(let j=i;j<stop;j++){high=Math.max(high,data[2*N+j]);low=Math.min(low,data[3*N+j]);volume+=data[5*N+j]}
    const candle={time:t,open,high:high/100,low:low/100,close};
    let turnover=null;
    if(turnoverData&&data===sourceData){
     turnover=0;
     for(let j=i;j<stop;j++)turnover+=turnoverData[j];
    }
    buckets.push({...candle,start:i,end:stop,volume,turnover});
    vol.push(volumePoint(buckets.at(-1)));
   }
  }
  append(lo,a);first=buckets.length;append(a,b);lastVisible=buckets.length-1;append(b,hi);
  updatePriceData();h.volumeSeries.setData(vol);
  panels.filter(p=>p.enabled).forEach(plotPanel);
  requestAnimationFrame(positionTags);
  if(loaded)manager.redraw();
 }
 // Preserve fractional bar offsets (and trailing blank space) when moving the data buffer.
 expected=rebase?.offsets
  ?{from:first+rebase.offsets[0],to:lastVisible+rebase.offsets[1]}
  :{from:first,to:lastVisible};
 ts.setVisibleLogicalRange(expected);
 syncVisibleBars(expected);if(intervalOpen)labelSelection();else label(lastVisible);busy=false;
}
function flush(){
 cancelAnimationFrame(pending);pending=0;
 if(requested){const pair=requested;requested=null;render(...pair)}
}
function queue(a,b,rebase=null){
 clearTimeout(job);requested=[a,b,rebase];paint(a,b);
 if(!pending)pending=requestAnimationFrame(flush);
}
function go(i,size=viewEnd-viewStart||normalSpan()){
 if(!busy&&N)render(...centered(i,size));
}
const viewMenu=$('viewRange'),viewButton=$('viewRangeButton');
const viewConfig=chartSettings.ViewRange,panConfig=chartSettings.PanStep;
const fitPixels={normal:viewConfig.NormalBarWidth,wide:viewConfig.WideBarWidth,ultra:viewConfig.UltraBarWidth};
const viewCounts={first:viewConfig.FirstN,last:viewConfig.LastN,range:0};
const initialMode=[...viewMenu.elements.mode].find(input=>input.labels[0].textContent.trim()===viewConfig.Mode).value;
let selectedMode='default',appliedView=null;
function showViewFields(){
 const mode=viewMenu.elements.mode.value;
 if(selectedMode in viewCounts&&$('viewCount').validity.valid)
  viewCounts[selectedMode]=$('viewCount').valueAsNumber;
 selectedMode=mode;
 $('viewOffsetRow').hidden=$('viewOffset').disabled=mode!=='range';
 $('viewFields').hidden=$('viewCount').disabled=!(mode in viewCounts);
 if(mode in viewCounts)$('viewCount').value=viewCounts[mode];
}
viewMenu.onclick=e=>{
 if(e.target.name==='mode'){
  showViewFields();
  if(!(selectedMode in viewCounts))applySelectedView();
 }
};
viewMenu.onsubmit=e=>{e.preventDefault();applySelectedView()};
viewMenu.onkeydown=e=>e.stopPropagation();
viewMenu.onbeforetoggle=e=>{
 if(e.newState!=='open')return;
 const rect=viewButton.getBoundingClientRect();
 viewMenu.style.left=clamp(rect.left,4,Math.max(4,innerWidth-272))+'px';
 viewMenu.style.top=rect.bottom+5+'px';
 viewMenu.style.maxHeight=Math.max(90,innerHeight-rect.bottom-30)+'px';
 showViewFields();
};
function fitBarCount(mode){
 return Math.min(N,Math.max(100,Math.floor((ts.width()||800)/fitPixels[mode])));
}
const viewPadding=size=>Math.max(1,size*.015);
function applyViewRange({mode,offset,count,exactStart=false}){
 if(busy||drag||!N)return;
 flush();dismissRuler();clearZoom();
 let size=N,start=0;
 if(mode in fitPixels){
  size=fitBarCount(mode);
  start=N-size;
 }else if(mode==='range'){
  start=clamp(offset,0,N-1);
  size=clamp(count,1,N-start);
 }else if(mode==='first'||mode==='last'){
  size=clamp(count,1,N);
  if(mode==='last')start=N-size;
 }
 h.series.priceScale().setAutoScale(true);
 for(const panel of panels)if(panel.enabled)
  for(const series of panel.series)series.priceScale().setAutoScale(true);
 if(mode==='default'){
  go(N-1,normalSpan());
 }else{
  const granularity=mode in fitPixels&&size<=6000?1:Math.ceil(size/capacity());
  const pad=viewPadding(size)/granularity;
  render(start,start+size,{granularity,offsets:[exactStart?0:-pad,pad]});
 }
}
let beforeFull=null;
function forgetFullView(){
 beforeFull=null;
 $('restoreBeforeFull').disabled=true;
}
function visibleSeries(){
 return [h.series,...panels.filter(p=>p.enabled).flatMap(p=>p.series)];
}
function rememberFullView(){
 flush();
 const range=ts.getVisibleLogicalRange();
 if(beforeFull||!range||!buckets.length)return;
 const i=clamp(Math.round(range.from),0,buckets.length-1);
 const j=clamp(Math.round(range.to),i,buckets.length-1);
 const scales=new Map();
 for(const series of visibleSeries()){
  const scale=series.priceScale();
  if(!scale.options().autoScale)scales.set(series,scale.getVisibleRange());
 }
 beforeFull={start:buckets[i].start,end:buckets[j].end,granularity:step,
  offsets:[range.from-i,range.to-j],scales,appliedView};
 $('restoreBeforeFull').disabled=false;
}
$('fitUltra').onclick=()=>{
 if(!loaded||busy||drag||!N)return;
 viewMenu.querySelector('input[name="mode"][value="ultra"]').click();
};
$('fullData').onclick=()=>{
 if(!loaded||busy||drag||!N)return;
 rememberFullView();
 applyViewRange({mode:'full'});
};
$('restoreBeforeFull').onclick=()=>{
 if(!beforeFull||!loaded||busy||drag)return;
 flush();dismissRuler();clearZoom();
 const {start,end,granularity,offsets,scales}=beforeFull;
 render(start,end,{granularity,offsets});
 for(const series of visibleSeries()){
  const range=scales.get(series);
  if(range)series.priceScale().setVisibleRange(range);
  else series.priceScale().setAutoScale(true);
 }
 appliedView=beforeFull.appliedView;
 forgetFullView();
};
function applySelectedView(){
 if(!loaded||busy||drag||!N||!viewMenu.checkValidity())return;
 if(selectedMode==='full')rememberFullView();else forgetFullView();
 appliedView={mode:selectedMode,offset:$('viewOffset').valueAsNumber,count:$('viewCount').valueAsNumber};
 applyViewRange(appliedView);
}
const panMode=$('panMode'),panStep=$('panStep');
panMode.value=[...panMode.options].find(option=>option.text===panConfig.Mode).value;
panStep.value=panConfig.UserDefined;
function updatePanControls(){
 panStep.hidden=panMode.value!=='custom';
 const amount=panMode.value==='screen'?'1 ekran':(panStep.hidden?panMode.value:panStep.value)+' bar';
 for(const [pages,nav,text] of [['-1','left','geri'],['1','right','ileri']]){
  for(const button of document.querySelectorAll('[data-pages="'+pages+'"],[data-nav="'+nav+'"]')){
   button.title=amount+' '+text;
   button.setAttribute('aria-label',button.title);
  }
 }
}
panMode.onchange=updatePanControls;
panStep.oninput=updatePanControls;
panStep.onkeydown=e=>{
 e.stopPropagation();
 if(e.key==='Enter'&&panStep.reportValidity())panStep.blur();
};
updatePanControls();

function panChart(direction){
 if(!direction||!loaded||busy||drag||!buckets.length)return;
 flush();
 const range=ts.getVisibleLogicalRange();
 if(!range)return;
 const span=viewEnd-viewStart;
 let start;
 if(direction==='first')start=0;
 else if(direction==='last')start=N-span;
 else{
  if(panMode.value==='custom'&&!panStep.reportValidity())return;
  const amount=panMode.value==='screen'?span:panMode.value==='custom'?panStep.valueAsNumber:Number(panMode.value);
  start=clamp(viewStart+Number(direction)*amount,0,N-span);
 }
 if(start===viewStart)return;
 // Preserve the selected bar count and View / Range padding even for grouped bars.
 const first=lastVisible-Math.ceil(span/step)+1;
 render(start,start+span,{granularity:step,offsets:[range.from-first,range.to-lastVisible]});
}
$('paging').onclick=e=>panChart(e.target.dataset.pages);
$('alignLastBar').onclick=()=>{
 if(!loaded||busy||drag||!buckets.length)return;
 flush();
 const range=ts.getVisibleLogicalRange();
 if(!range)return;
 // Boş alan dahil tam genişliği koru. Son veri arabelleğin dışında olabilir.
 const width=range.to-range.from;
 const count=Math.round(width)+1;
 const start=Math.max(0,N-count*step);
 const firstOffset=Math.ceil((N-start)/step)-1-width;
 render(start,N,{granularity:step,offsets:[firstOffset,0]});
};
$('zoomAtCenter').onclick=()=>{
 if(!loaded||busy||drag||!buckets.length)return;
 flush();
 const range=ts.getVisibleLogicalRange();
 if(!range)return;
 // Gruplu görünümde merkezdeki mumun temsil ettiği ham bar aralığına dön.
 const mid=(range.from+range.to)/2;
 const index=clamp(Math.round(mid),0,buckets.length-1);
 const bar=buckets[index];
 const center=clamp((bar.start+bar.end-1)/2+(mid-index)*(bar.end-bar.start),0,N-1);
 const fit=initialMode in fitPixels;
 const size=fit?fitBarCount(initialMode):initialMode==='default'?normalSpan():
  initialMode==='full'?N:clamp(initialMode==='range'?(viewConfig.RangeCount||N-viewConfig.RangeStart):initialMode==='first'?viewConfig.FirstN:viewConfig.LastN,1,N);
 const half=(size-1)/2;
 const start=Math.round(center-half);
 const a=Math.max(0,start),b=Math.min(N,start+size);
 const granularity=fit&&size<=6000?1:Math.ceil(size/capacity());
 const pad=initialMode==='default'?0:viewPadding(size);
 const left=(center-half-a-pad)/granularity;
 const right=left+(size+2*pad)/granularity-Math.ceil((b-a)/granularity);
 render(a,b,{granularity,offsets:[left,right]});
};
$('centerPrice').onclick=()=>{
 if(!loaded||busy||drag||!buckets.length)return;
 flush();
 const scale=h.series.priceScale(),range=scale.getVisibleRange();
 const bar=(prefs.kind==='ha'?haBars:buckets)[lastVisible];
 if(!range||!bar)return;
 const half=(range.to-range.from)/2;
 if(half>0)scale.setVisibleRange({from:bar.close-half,to:bar.close+half});
};
function dragTo(e){
 if(!drag||drag.id!==e.pointerId)return;
 const {part,x,a,b,w,left,right}=drag,dx=e.clientX-x;
 if(part==='move'){
  const span=b-a,travel=w-(right-left);
  const start=clamp(a+Math.round(dx*(N-span)/Math.max(travel,.001)),0,N-span);
  if(start!==viewStart||requested)queue(start,start+span,drag.rebase);
 }else queue(...moveEdge(part,(part==='left'?left:right)+dx,a,b,w));
}
rail.onpointerdown=e=>{
 if(!loaded||busy||drag||e.button!==0)return;
 e.preventDefault();flush();clearTimeout(job);
 const r=rail.getBoundingClientRect(),w=rail.clientWidth;
 const [left,right]=geometry(viewStart,viewEnd,w);
 const range=ts.getVisibleLogicalRange();
 const rebase={granularity:step,offsets:range?
  [range.from-Math.round(range.from),range.to-Math.round(range.to)]:[0,0]};
 let part=e.target.dataset.part;
 if(!part){
  const span=viewEnd-viewStart;
  const start=Math.round(clamp((e.clientX-r.left-(right-left)/2)/Math.max(.001,w-right+left),0,1)*(N-span));
  render(start,start+span,rebase);part='move';
 }
 const [x1,x2]=geometry(viewStart,viewEnd,w);
 drag={part,rebase,id:e.pointerId,x:e.clientX,a:viewStart,b:viewEnd,w,left:x1,right:x2};
 rail.setPointerCapture(e.pointerId);tip.hidden=false;
};
rail.onpointermove=dragTo;
function finish(e){
 if(!drag||drag.id!==e.pointerId)return;
 if(e.type==='pointerup')dragTo(e);
 flush();drag=null;tip.hidden=true;
}
rail.onpointerup=rail.onpointercancel=rail.onlostpointercapture=finish;
rail.onkeydown=e=>{
 if(!N||busy||drag)return;
 const part=e.target.dataset.part;if(!part)return;
 const sign={ArrowLeft:-1,ArrowRight:1,Home:-N,End:N}[e.key];
 if(!sign)return;
 e.preventDefault();const a=viewStart,b=viewEnd,s=b-a;
 const delta=sign*(e.shiftKey?1:Math.max(1,Math.round(s/10)));
 if(part==='left')render(clamp(a+delta,0,b-minimum()),b);
 else if(part==='right')render(a,clamp(b+delta,a+minimum(),N));
 else {const x=clamp(a+delta,0,N-s);render(x,x+s,{granularity:step})}
};
rail.addEventListener('wheel',e=>{
 if(!loaded||drag||busy)return;
 e.preventDefault();const [a,b]=requested||[viewStart,viewEnd];
 queue(...centered((a+b)/2,(b-a)*(e.deltaY<0?.8:1.25)));
},{passive:false});

// Native chart gestures own the viewport. Never feed a rounded scrollbar
// range back to the chart during a drag, including pauses between moves.
const chartPointers=new Set();
function settleChart(){
 clearTimeout(job);
 if(chartPointers.size||busy||drag||pending||!loaded)return;
 job=setTimeout(()=>{
  if(chartPointers.size||busy||drag||pending||!loaded||!buckets.length)return;
  const r=ts.getVisibleLogicalRange();
  if(!r)return;
  const i=clamp(Math.round(r.from),0,buckets.length-1),j=clamp(Math.round(r.to),i,buckets.length-1);
  const a=buckets[i].start,b=buckets[j].end;
  const edge=(i<100&&lo>0)||(j>=buckets.length-100&&hi<N);
  const width=r.to-r.from+1,limit=capacity();
  // Hysteresis prevents oscillation at a grouping threshold while panning.
  const regroup=width>limit*1.12||(step>1&&width<limit*.45);
  const granularity=regroup?Math.max(1,Math.ceil(width*step/limit)):step;
  if(!edge&&granularity===step)return;
  // Expand internal buffer edges, but preserve real whitespace at either end.
  const start=lo>0&&r.from<0?Math.max(0,lo+Math.round(r.from)*step):a;
  const end=hi<N&&r.to>buckets.length-1?Math.min(N,hi+(Math.round(r.to)-j)*step):b;
  const left=r.from-i+(a-start)/step,right=r.to-j-(end-b)/step;
  const ratio=granularity===step?1:Math.ceil((end-start)/granularity)/(width+left-right);
  render(start,end,{granularity,offsets:[left*ratio,right*ratio]});
 },140);
}
h.div.addEventListener('pointerdown',e=>{
 clearTimeout(job);chartPointers.add(e.pointerId);
},true);
function releaseChart(e){
 if(chartPointers.delete(e.pointerId)&&!chartPointers.size)settleChart();
}
window.addEventListener('pointerup',releaseChart,true);
window.addEventListener('pointercancel',releaseChart,true);
window.addEventListener('blur',()=>{
 chartPointers.clear();clearTimeout(job);
 if(drag){drag=null;tip.hidden=true;flush()}
});
ts.subscribeVisibleLogicalRangeChange(r=>{
 if(!r||busy||drag||pending||!buckets.length)return;
 if(expected&&Math.abs(r.from-expected.from)<.01&&Math.abs(r.to-expected.to)<.01)return;
 expected=null;clearTimeout(job);
 syncVisibleBars(r);
 settleChart();
});
const D=LightweightChartsDrawing,list=$('drawList');
const manager=new D.DrawingManager(c,h.series,{bars:()=>buckets,magnet:'weak',dragToPlace:true});
const drawingTitles={'font-icon':'Simge'};
const drawingRail=$('drawingRail');
function resetTool(){
 manager.setTool(null);
 manager.select([]);
}

function measureDuration(seconds){
 const minutes=Math.round(Math.abs(seconds)/60);
 const days=Math.floor(minutes/1440),hours=Math.floor(minutes/60)%24,mins=minutes%60;
 return [days&&days+'g',hours&&hours+'s',mins&&mins+'dk'].filter(Boolean).join(' ')||'0dk';
}
function measureVolume(total){
 const rank=total>=1e9?3:total>=1e6?2:total>=1e3?1:0;
 return (total/1000**rank).toLocaleString('en-US',{useGrouping:false,maximumFractionDigits:2})+['','B','Mn','Mr'][rank];
}
function paintMeasure({context:ctx,mediaSize},view,drawing){
 const temporary=drawing===ruler&&drawing.done;
 const {x:x1,y:y1}=view._p1,{x:x2,y:y2}=view._p2;
 if(![x1,x2,y1,y2].every(Number.isFinite)||!buckets.length){
  if(temporary)rulerGrip.hidden=true;
  return;
 }
 const {width:w,height:hgt}=mediaSize;
 const left=Math.min(x1,x2),right=Math.max(x1,x2),top=Math.min(y1,y2),bottom=Math.max(y1,y2);
 if(right<0||left>w||bottom<0||top>hgt){
  if(temporary&&!rulerDrag)rulerGrip.hidden=true;
  return;
 }
 const a=drawing.p1,b=drawing.p2,stepSize=h.series.options().priceFormat.minMove||.01;
 const ticks=Math.round(b.price/stepSize)-Math.round(a.price/stepSize);
 const change=ticks*stepSize,positive=change>=0,sign=ticks>0?'+':'';
 const pct=a.price?(change*100/a.price).toLocaleString('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:2,signDisplay:'exceptZero'})+'%':'—';
 const i=Math.round(Math.min(a.logical,b.logical)),j=Math.round(Math.max(a.logical,b.logical));
 const start=Math.max(0,i),end=Math.min(j,buckets.length-1);
 let volume=0;
 for(let k=start;k<=end;k++)volume+=buckets[k].volume;
 const elapsed=buckets[i]&&buckets[j]?measureDuration(buckets[j].time-buckets[i].time):'';
 const lines=[sign+num(change)+' ('+pct+') '+sign+int(ticks),
  int(j-i)+' çubukta'+(elapsed?', '+elapsed:''),'Hacim '+(start<=end?measureVolume(volume):'—')];
 const cx=(x1+x2)/2,cy=(y1+y2)/2,color=positive?'#2962ff':'#f7525f';
 ctx.save();
 ctx.fillStyle=color+'30';ctx.fillRect(left,top,right-left,bottom-top);
 ctx.strokeStyle=color;ctx.lineWidth=1;ctx.setLineDash([]);
 function arrow(x,y,dx,dy){
  const size=Math.min(5,Math.hypot(dx,dy)/3);
  ctx.save();ctx.translate(x,y);ctx.rotate(Math.atan2(dy,dx));
  ctx.beginPath();ctx.moveTo(-Math.hypot(dx,dy),0);ctx.lineTo(0,0);
  ctx.moveTo(-size,-size);ctx.lineTo(0,0);ctx.lineTo(-size,size);ctx.stroke();ctx.restore();
 }
 arrow(x2,cy,x2-x1,0);arrow(cx,y2,0,y2-y1);
 if(drawing.hovered)for(const [x,y] of [[x1,y1],[x2,y2]]){
  ctx.fillStyle='#101b2b';ctx.beginPath();ctx.arc(x,y,4,0,Math.PI*2);ctx.fill();ctx.stroke();
 }
 ctx.font='600 12px "Segoe UI",sans-serif';ctx.textAlign='center';ctx.textBaseline='middle';
 const width=Math.max(...lines.map(line=>ctx.measureText(line).width))+18,height=70;
 const x=clamp(cx-width/2,2,Math.max(2,w-width-2));
 const above=top-height-10,below=bottom+10;
 const y=clamp((positive?above>=2:below+height>hgt-2)?above:below,2,Math.max(2,hgt-height-2));
 ctx.fillStyle=color;ctx.beginPath();ctx.roundRect(x,y,width,height,5);ctx.fill();
 ctx.fillStyle='#fff';lines.forEach((line,n)=>ctx.fillText(line,x+width/2,y+15+n*20));
 ctx.restore();
 if(temporary){
  const pane=c.panes()[drawing.index]?.getHTMLElement()?.getBoundingClientRect();
  if(!pane?.height){rulerGrip.hidden=true;return}
  const place=(el,x,y,w,h)=>Object.assign(el.style,{left:x+'px',top:y+'px',width:w+'px',height:h+'px'});
  place(rulerGrip,$('container').getBoundingClientRect().left,pane.top,w,hgt);
  place(rulerGrip.children[0],cx-Math.max(4,(right-left)/2),cy-Math.max(4,(bottom-top)/2),Math.max(8,right-left),Math.max(8,bottom-top));
  place(rulerGrip.children[1],x,y,width,height);
  rulerGrip.hidden=false;
 }
}

// The ruler lives for one measurement only. Never add it to the saved drawings.
const rulerGrip=$('rulerGrip');
let rulerDrag=null;
function releaseRuler(e){
 if(!rulerDrag||e&&e.pointerId!==rulerDrag.id)return;
 const id=rulerDrag.id;
 rulerDrag=null;rulerGrip.classList.remove('moving');
 if(rulerGrip.hasPointerCapture(id))rulerGrip.releasePointerCapture(id);
}
rulerGrip.onpointerdown=e=>{
 if(e.button!==0||!ruler?.done||rulerDrag)return;
 const rect=rulerGrip.getBoundingClientRect(),series=ruler.series;
 const spacing=ts.logicalToCoordinate(1)-ts.logicalToCoordinate(0);
 const price=series.coordinateToPrice(e.clientY-rect.top);
 if(!Number.isFinite(price)||!(spacing>0))return;
 e.preventDefault();e.stopPropagation();
 rulerDrag={id:e.pointerId,x:e.clientX,rect,spacing,price,a:ruler.p1,b:ruler.p2};
 rulerGrip.classList.add('moving');rulerGrip.setPointerCapture(e.pointerId);
};
rulerGrip.onpointermove=e=>{
 if(!ruler||rulerDrag?.id!==e.pointerId)return;
 const {x,rect,spacing,price,a,b}=rulerDrag;
 const next=ruler.series.coordinateToPrice(clamp(e.clientY-rect.top,0,rect.height));
 if(!Number.isFinite(next))return;
 const shift=Math.round((clamp(e.clientX,rect.left,rect.right)-x)/spacing);
 const tick=ruler.series.options().priceFormat.minMove||.01;
 const delta=Math.round((next-price)/tick)*tick;
 const move=p=>({logical:p.logical+shift,price:p.price+delta});
 ruler.p1=move(a);ruler.p2=move(b);ruler.redraw?.();
};
rulerGrip.onpointerup=rulerGrip.onpointercancel=rulerGrip.onlostpointercapture=releaseRuler;
window.addEventListener('blur',()=>releaseRuler());
function dismissRuler(){
 if(!ruler)return;
 releaseRuler();rulerGrip.hidden=true;
 const old=ruler;ruler=null;
 if(old.primitive)old.series.detachPrimitive(old.primitive);
 syncRuler();
}
function toggleRuler(){
 if(ruler){const done=ruler.done;dismissRuler();if(!done)return}
 if(!loaded||busy||pickingCsv)return;
 cancelZoom();
 resetTool();
 ruler={};
 syncRuler();
}
function rulerPoint(e,series){
 if(!e.point||e.logical==null)return null;
 const price=series.coordinateToPrice(e.point.y);
 return Number.isFinite(price)?{price,logical:Math.round(e.logical)}:null;
}
c.subscribeClick(e=>{
 if(!ruler||ruler.done||busy||!loaded)return;
 const index=e.paneIndex??0;
 const series=index===priceIndex?(alternate||h.series):panels.find(p=>p.enabled&&p.index===index)?.series[0];
 if(!series||ruler.series&&ruler.series!==series)return;
 const point=rulerPoint(e,series);
 if(!point)return;
 lastRulerClick=performance.now();
 const current=ruler;
 if(current.p1){
  current.p2=point;current.done=true;current.redraw?.();syncRuler();return;
 }
 Object.assign(current,{series,index,p1:point});
 const coords=p=>({x:ts.logicalToCoordinate(p.logical),y:series.priceToCoordinate(p.price)});
 const renderer={draw(target){
  if(current!==ruler||!current.p2)return;
  const view={_p1:coords(current.p1),_p2:coords(current.p2)};
  target.useMediaCoordinateSpace(scope=>paintMeasure(scope,view,current));
 }};
 const view={zOrder:()=>'top',renderer:()=>renderer};
 current.primitive={attached({requestUpdate}){current.redraw=requestUpdate},paneViews:()=>[view]};
 series.attachPrimitive(current.primitive);
});
c.subscribeCrosshairMove(e=>{
 if(!ruler?.p1||ruler.done||busy||(e.paneIndex??0)!==ruler.index)return;
 const point=rulerPoint(e,ruler.series);
 if(point){ruler.p2=point;ruler.redraw?.()}
});
document.addEventListener('pointerdown',e=>{
 if(!ruler||rulerButton.contains(e.target))return;
 if(ruler.done&&e.button===0&&rulerGrip.contains(e.target))return;
 if(ruler.done||e.button!==0||!h.div.contains(e.target)||drawingRail.contains(e.target))dismissRuler();
},true);
window.addEventListener('keydown',e=>{
 if(ruler&&e.key==='Escape'){dismissRuler();e.stopPropagation()}
},true);
function initLeftTools(){
 const rail=drawingRail,menu=$('drawMenu');
 rail.classList.add('leftTools');
 rail.setAttribute('aria-label','Çizim araçları');
 const paths={
  cross:'M12 0v9m0 6v9M0 12h9m6 0h9',
  horizontal:'M1 12h5m3 0h6m3 0h5',vertical:'M12 1v5m0 3v6m0 3v5',
  dot:'M12 12h.1',pointer:'M5 3l15 10-7 1 4 6-3 2-4-7-5 5Z',
  present:'M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0ZM8 6l10 8-6-1-3 5Z',
  erase:'M3 15l12-12 6 6L9 21H8ZM8 10l6 6M9 21h13',
  line:'M5 19L19 5',fib:'M2 3h20M2 9h20M2 15h20M2 21h20',
  pattern:'M3 21L6 4l14 14L18 5Z',position:'M3 4h19M3 12h19M3 20h19M10 6v4h4',
  projection:'M1 13h3m3 0h3m3 0h3m3 0h3M2 20h9L21 5',
  brush:'M11 12Q16 1 21 2T13 15M2 21q3-2 4-6c3-6 11 1 5 5Q9 22 2 21Z',
  text:'M5 6V3h14v3M12 3v18M8 21h8',
  smile:'M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0ZM8 9v1m8-1v1M8 15q4 5 8 0',
  range:'M2 3v18M22 3v18M6 12l4-2 2-4 2 4 4 2-4 2-2 4-2-4Z',
  ruler:'M2 17L17 2l5 5L7 22ZM6 13l3 3m0-6 2 2m1-5 3 3m0-6 2 2',
  zoom:'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0ZM15 15l7 7M6 10h8m-4-4v8',
  zoomOut:'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0ZM15 15l7 7M6 10h8',
  magnet:'M4 19V10a8 8 0 0 1 16 0v9h-5v-9a3 3 0 0 0-6 0v9ZM4 15h5m6 0h5',
  pencil:'M2 17L16 3l5 5L7 22H2ZM13 6l5 5M14 18h8v5h-8Zm2 0v-2a2 2 0 0 1 4 0v2',
  lock:'M5 10h14v11H5ZM8 10V6a4 4 0 0 1 8 0',
  eye:'M1 12Q12-2 23 12 12 26 1 12ZM16 12a4 4 0 1 1-8 0 4 4 0 1 1 8 0Z',
  link:'M10 8l4-4a5 5 0 0 1 7 7l-4 4M14 16l-4 4a5 5 0 0 1-7-7l4-4M8 16l8-8',
  trash:'M3 6h18M6 6l1 15h10l1-15M9 6V3h6v3'
 };
 const nodes={line:[[4,20],[20,4]],fib:[[20,9],[4,21]],pattern:[[3,21],[6,4],[20,18],[18,5]],position:[[3,4],[20,12],[3,20]]};
 function icon(key){
  return '<svg width="24" height="24" viewBox="-1 -1 26 26" fill="none" stroke="currentColor" stroke-width="1.1" stroke-linejoin="round" stroke-linecap="round" aria-hidden="true"><path d="'+paths[key]+'" stroke-width="'+(key==='dot'?6:1.1)+'"/>'+
   (nodes[key]||[]).map(([x,y])=>'<circle cx="'+x+'" cy="'+y+'" r="1.8" fill="#101115"/>').join('')+'</svg>';
 }

 const lineSections=[
  ['ÇİZGİLER',[
   ['trend-line','Trend çizgisi','M3 21L21 3',[3,21,21,3]],
   ['ray','Işın','M3 21L23 1',[3,21,12,12]],
   ['info-line','Bilgi çizgisi','M3 21L21 3M14 16h9v6h-9Z',[3,21,21,3]],
   ['extended-line','Uzatılmış çizgi','M1 23L23 1',[7,17,17,7]],
   ['trend-angle','Trend açısı','M3 21L21 3M3 21h20M13 21a10 10 0 0 0-3-7',[3,21,21,3]],
   ['horizontal-line','Yatay çizgi','M1 12h22',[12,12]],
   ['horizontal-ray','Yatay ışın','M3 12h20',[3,12]],
   ['vertical-line','Dikey çizgi','M12 1v22',[12,12]],
   ['cross-line','Kesişim çizgisi','M1 12h22M12 1v22',[12,12]]
  ]],
  ['KANALLAR',[
   ['parallel-channel','Paralel kanal','M2 16L16 2M8 22L22 8',[2,16,16,2,8,22,22,8]],
   ['regression-trend','Regresyon trendi','M2 12L22 2v10L2 22ZM2 17L22 7',[2,17,22,7]],
   ['flat-top-bottom','Düz tepe/dip','M2 11L21 3M2 20h19',[2,11,21,3,2,20,21,20]],
   ['disjoint-channel','Ayrık kanal','M2 12L21 3M2 15L21 22',[2,12,21,3,2,15,21,22]]
  ]],
  ['DİRGENLER',[
   ['pitchfork','Dirgen','M3 21L10 14 22 2M5 9l10 10 8-8M5 9l8-8',[3,21,5,9,15,19]],
   ['schiff-pitchfork','Schiff dirgeni','M3 21L13 11 23 1M3 21h14l6-6M3 14L15 2M3 14l14 7',[3,21,3,14,17,21]],
   ['modified-schiff-pitchfork','Modifiye Schiff dirgeni','M1 21h16l6-6M4 15L17 2M4 15l13 6M5 22L23 4',[1,21,4,15,17,21]],
   ['inside-pitchfork','İç dirgen','M2 21L12 17 17 2M5 14l14 6 4-12M5 14L9 2',[2,21,5,14,19,20]]
  ]]
 ];
 const sections={line:lineSections,fib:[
  ['FİBONACCİ',[
   ['fib-retracement','Fib düzeltmesi',paths.fib,nodes.fib.flat()],
   ['trend-based-fib-extension','Trend temelli fib uzatması','M2 13V8L17 3M2 14h21M2 18h21M2 22h21',[2,13,2,8,17,3]],
   ['fib-channel','Fib kanalı','M2 13L21 2M2 20L21 9M9 23L21 16',[2,13,21,2,2,20]],
   ['fib-time-zone','Fib zaman bölgesi','M2 2v20M12 2v20M18 2v20M23 2v20M2 8l10 9',[2,8,12,17]],
   ['fib-speed-resistance-fan','Fib hız direnç fanı','M2 2v20h21M2 22L8 2M2 22L22 2M2 22L22 14M2 9h20M15 8v14',[2,22]],
   ['trend-based-fib-time','Trend temelli fib zamanı','M2 7l6 14h6V1M18 1v21M23 1v21',[2,7,8,21,14,21]],
   ['fib-circles','Fib çemberleri','M1 12a11 11 0 1 0 22 0a11 11 0 1 0-22 0M4 12a8 8 0 1 0 16 0a8 8 0 1 0-16 0M7 12a5 5 0 1 0 10 0a5 5 0 1 0-10 0',[20,4]],
   ['fib-spiral','Fib sarmalı','M12 12L22 2M12 12c0-5 7-4 7 1C19 24 2 23 3 11Q5-2 21 7',[12,12,19,6]],
   ['fib-speed-resistance-arcs','Fib hız direnç yayları','M0 7a12 12 0 0 0 24 0M4 7a8 8 0 0 0 16 0M8 7a4 4 0 0 0 8 0',[12,7,12,15]],
   ['fib-wedge','Fib takozu','M2 2V22H22M2 5a17 17 0 0 1 17 17M2 10a12 12 0 0 1 12 12M2 15a7 7 0 0 1 7 7',[2,2,2,22,22,22]],
   ['pitchfan','Andrews çatalı','M2 22L7 2M2 22L22 2M2 22L23 17M5 9l12 12M9 13l7-11',[2,22,5,9,17,21]]
  ]],
  ['GANN',[
   ['gann-box','Gann kutusu','M1 1h22v22H1ZM8 1v22M16 1v22M1 8h22M1 16h22',[1,23,23,1]],
   ['gann-square-fixed','Sabit Gann karesi','M1 1h22v22H1ZM1 23L23 1M1 1l22 22M1 12h22M12 1v22M1 23L12 1M1 23L23 12',[1,23]],
   ['gann-square','Gann karesi','M1 1h22v22H1ZM1 23L23 1M1 1l22 22M1 12h22M12 1v22M1 23L12 1M1 23L23 12',[1,23,23,1]],
   ['gann-fan','Gann fanı','M2 22L6 2M2 22L13 2M2 22L22 2M2 22L23 12M2 22L23 20',[2,22,13,11]]
  ]]
 ],pattern:[
  ['GRAFİK DESENLERİ',[
   ['xabcd-pattern','XABCD deseni',paths.pattern,nodes.pattern.flat()],
   ['cypher-pattern','Cypher formasyonu','M2 21L6 4L20 18L18 5ZM9 15l3 4',[2,21,6,4,20,18,18,5]],
   ['head-and-shoulders','Omuz baş omuz','M1 18L5 8L9 15L13 2L17 15L20 8L23 18M1 15h22',[1,18,5,8,9,15,13,2,17,15,20,8,23,18]],
   ['abcd-pattern','ABCD deseni','M2 20L6 4L19 18L22 2L6 4M2 20L19 18',[2,20,6,4,19,18,22,2]],
   ['triangle-pattern','Üçgen deseni','M1 22V2L23 11ZM1 22L8 4L12 16L17 9',[1,22,8,4,12,16,17,9]],
   ['three-drives-pattern','Üç basamak deseni','M1 5L5 18L9 7L13 21L17 10L21 22L23 2',[1,5,5,18,9,7,13,21,17,10,21,22,23,2]]
  ]],
  ['ELLIOTT DALGALARI',[
   ['elliott-impulse','Elliott dürtü dalgası (1·2·3·4·5)','1 5'],
   ['elliott-correction','Elliott düzeltme dalgası (A·B·C)','A C'],
   ['elliott-triangle','Elliott üçgen dalgası (A·B·C·D·E)','A E'],
   ['elliott-double-combo','Elliott çift kombo dalga (W·X·Y)','W Y'],
   ['elliott-triple-combo','Elliott üçlü kombine dalgası (W·X·Y·X·Z)','W Z']
  ].map(([id,name,letters])=>[id,name,'M1 20L8 13L15 20L22 13',[1,20,8,13,15,20,22,13],letters])],
  ['DÖNGÜLER',[
   ['cyclic-lines','Döngüsel çizgiler','M2 1v22M8 1v22M14 1v22M20 1v22',[2,12,8,12]],
   ['time-cycles','Zaman döngüleri','M0 6Q6 6 6 17Q12-4 18 17Q18 6 24 6',[6,17,18,17]],
   ['sine-line','Sinüs çizgisi','M1 12Q6-5 12 12T23 12',[6,4,18,20]]
  ]]
 ],position:[
  ['TAHMİN',[
   ['long-position','Uzun pozisyon',paths.position,nodes.position.flat()],
   ['short-position','Kısa pozisyon','M3 4h19M3 12h19M3 20h19M14 14q-6 0-2 2t-2 2',nodes.position.flat()],
   ['position-forecast','Pozisyon tahmini','M4 2v20M2 9h4v9H2ZM12 1v20M10 6h4v9h-4ZM20 1v13m-2-3h4m-2-8h2',[20,14]],
   ['bar-pattern','Çubuk deseni','M3 8v12M1 12h4v5H1ZM10 2v20M8 7h4v9H8ZM17 5v14M15 10h4v6h-4ZM23 6v8'],
   ['ghost-feed','Hayalet çizgiler','M2 18L22 6M5 13v9M10 8v10M16 4v10M20 2v9',[2,18,22,6]],
   ['sector','Sektör','M2 2V22H22A20 20 0 0 0 2 2Z',[2,2,2,22,22,22]]
  ]],
  ['HACİM TABANLI',[
   ['anchored-vwap','Sabitlenmiş VWAP','M5 5v16M2 10h6v7H2ZM15 2v20M12 7h6v10h-6ZM1 17L23 6'],
   ['fixed-range-volume-profile','Sabit aralıklı hacim profili','M2 2v20M2 5h6v3H2M2 9h10v3H2M2 13h7v3H2M22 4v18',[2,22,22,4]],
   ['anchored-volume-profile','Sabitlenmiş hacim profili','M22 2v20M22 5h-8v3h8M22 9H7v3h15M22 13H11v3h11M2 11h5',[2,11]]
  ]],
  ['ÖLÇÜMLER',[
   ['price-range','Fiyat aralığı','M2 2h20M2 22h20M12 5v14M9 8l3-3 3 3M9 16l3 3 3-3',[22,2,2,22]],
   ['date-range','Tarih aralığı','M2 2v20M22 2v20M5 12h14M8 9l-3 3 3 3M16 9l3 3-3 3',[2,22,22,2]],
   ['date-and-price-range','Tarih ve fiyat aralığı','M2 2h20v20H2ZM12 5v14M5 12h14M9 8l3-3 3 3M16 9l3 3-3 3',[2,22,22,2]]
  ]]
 ],brush:[
  ['FIRÇALAR',[
   ['brush','Fırça',paths.brush],['highlighter','Vurgulayıcı','M15 1L5 12l7 7 11-11M5 12l-4 8 6 2 5-3M7 10l7 7']
  ]],
  ['OKLAR',[
   ['arrow-marker','Ok işaretçisi','M2 22L13 7 9 6 22 2 18 15 17 11Z'],
   ['arrow','Ok','M3 21L21 3M12 6l9-3-3 9Z',[3,21,21,3]],
   ['arrow-mark-up','Yukarı ok işareti','M2 14L12 3 22 14H16V21H8V14Z'],
   ['arrow-mark-down','Aşağı ok işareti','M2 10L12 21 22 10H16V3H8V10Z']
  ]],
  ['ŞEKİLLER',[
   ['rectangle','Dikdörtgen','M3 3h18v18H3Z',[3,3,21,3,21,21,3,21]],
   ['rotated-rectangle','Döndürülmüş dikdörtgen','M1 15L15 1 23 9 9 23Z',[1,15,15,1,23,9,9,23]],
   ['path','Yol','M1 17L8 9 15 15 23 5M17 5h6v6',[8,9,15,15]],
   ['circle','Daire','M1 12a11 11 0 1 0 22 0a11 11 0 1 0-22 0',[12,12,23,12]],
   ['ellipse','Elips','M1 12a11 8 0 1 0 22 0a11 8 0 1 0-22 0',[1,12,12,4,23,12,12,20]],
   ['polyline','Çoklu çizgi','M2 21L4 9L12 3 21 5 18 13 22 20 11 16Z',[2,21,4,9,12,3,21,5,18,13,22,20,11,16]],
   ['triangle','Üçgen','M4 3v18h16Z',[4,3,4,21,20,21]],
   ['arc','Yay','M3 20L20 3Q25 26 3 20',[3,20,20,3,18,18]],
   ['curve','Eğri','M3 21Q3 4 21 3',[3,21,8,8,21,3]],
   ['double-curve','Çift eğri','M2 22C30 23-8 0 20 2',[2,22,14,20,9,5,20,2]]
  ]]
 ],text:[
  ['METİN VE NOTLAR',[
   ['text','Metin',paths.text],
   ['note','Not','M2 2h20v14H2ZM12 16v6M8 6h8M12 6v7M10 13h4',[12,22]],
   ['price-note','Fiyat notu','M2 2h20v14H2ZM12 16v6M12 4v10M15 6C6 4 7 9 12 9S18 14 9 12',[12,22]],
   ['pin','İğne','M12 23Q-4 2 12 1Q28 2 12 23ZM8 9a4 4 0 1 0 8 0a4 4 0 1 0-8 0'],
   ['table','Tablo','M1 3h22v18H1ZM7 3v18M1 9h22M1 15h22'],
   ['callout','Açıklama balonu','M2 3h20v14H8l-6 5Z'],
   ['comment','Yorum','M2 19V12A7 7 0 0 1 9 5h6a7 7 0 0 1 0 14Z'],
   ['price-label','Fiyat etiketi','M3 21V3h19v13H8Z',[3,21]],
   ['signpost','Tabela','M12 23v-5M3 10a9 9 0 1 0 18 0a9 9 0 1 0-18 0M12 5l2 4h3l-3 2 1 4-3-2-3 2 1-4-3-2h3Z'],
   ['flag-mark','Bayrak işareti','M3 22V3H22L17 9 22 15H3']
  ]],
  ['İÇERİK',[
   ['image','Görsel','M1 2h22v20H1ZM1 20l7-8 8 10M12 16l5-8 6 9',[7,7]],

   ['font-icon','Simge',paths.smile]
  ]]
 ]};
 for(const rows of Object.values(sections)){
  for(const [,entries] of rows){
   for(const [kind,name] of entries) drawingTitles[kind]=name;
  }
 }

 const widths={line:252,fib:280,pattern:364,position:278,brush:266,text:216};
 const defaultStars={
  line:['trend-line','trend-angle','horizontal-line','horizontal-ray','vertical-line','parallel-channel'],
  fib:['fib-retracement','trend-based-fib-extension','fib-channel','gann-box'],
  pattern:['elliott-impulse'],position:['position-forecast'],
  brush:['arrow-marker','arrow','arrow-mark-up','arrow-mark-down','rectangle','triangle','arc'],text:['text','price-label']
 };
 function buildSections(key){
  menu.style.setProperty('--menu-width',widths[key]+'px');
  const favoriteKey='pylightcharts.'+key+'Favorites';
  let favorites=new Set(defaultStars[key]);
  try{
   const saved=JSON.parse(localStorage.getItem(favoriteKey));
   if(Array.isArray(saved))favorites=new Set(saved);
  }catch{}
  for(const [title,entries] of sections[key]){
   if(menu.childElementCount)menu.append(document.createElement('hr'));
   const heading=document.createElement('h3');
   heading.textContent=title;menu.append(heading);
   for(const [id,name,path,points=[],letters] of entries){
    const item=document.createElement('div'),row=document.createElement('button'),star=document.createElement('button');

    item.className='lineItem';
    paths[id]=path;nodes[id]=[];
    for(let i=0;i<points.length;i+=2)nodes[id].push([points[i],points[i+1]]);
    row.innerHTML=icon(id);
    if(letters)row.firstElementChild.insertAdjacentHTML('beforeend','<text x="4" y="8" font-size="8" fill="currentColor" stroke="none">'+letters+'</text>');
    row.append(name);
    row.dataset.kind=id;
    row.disabled=!Object.hasOwn(D.OVERLAY_SPECS,id);
    row.classList.toggle('current',manager.tool()===id);
    row.onclick=()=>{menu.hidePopover();activateTool(key,id)};

    star.className='favorite';
    function refreshStar(){
     const on=favorites.has(id);
     star.textContent=on?'★':'☆';
     star.setAttribute('aria-pressed',String(on));
     star.title=name+(on?' · Favorilerden çıkar':' · Favorilere ekle');
     star.setAttribute('aria-label',star.title);
    }
    refreshStar();
    star.onclick=()=>{
     if(favorites.has(id))favorites.delete(id);else favorites.add(id);
     refreshStar();
     try{localStorage.setItem(favoriteKey,JSON.stringify([...favorites]))}catch{}
    };
    item.append(row,star);menu.append(item);
   }
  }
 }
 const cursors={cross:'Artı',horizontal:'Yatay imleç',vertical:'Dikey imleç',dot:'Nokta',pointer:'Ok işareti',present:'Sunum',erase:'Silici'};
 const groups=[
  ['cross','İmleçler',Object.keys(cursors)],
  ...Object.entries(sections).map(([key,rows])=>[key,({line:'Çizgiler',fib:'Fibonacci ve Gann',pattern:'Grafik desenleri',position:'Tahmin ve ölçümler',brush:'Geometrik şekiller',text:'Metin ve notlar'})[key],rows.flatMap(([,entries])=>entries.map(([id])=>id))]),
  ['smile','Simgeler'],
  null,['range','Aralık'],['ruler','Ölç',['measure']],['zoom','Yakınlaştır'],['zoomOut','Uzaklaştır'],
  null,['magnet','Mıknatıs'],['pencil','Çizim modunda kal'],['lock','Çizimleri kilitle'],['eye','Çizimleri gizle'],['link','Çizimleri eşitle'],
  null,['trash','Çizimleri kaldır',['Seçileni sil','Tümünü sil']]
 ];
 let owner=null,cursor='cross',tips=true;
 const controls=[];
 let activeGroup=null,activeItem=null;
 function activateTool(key,id){
  if(!loaded||busy)return;
  dismissRuler();cancelZoom();resetTool();
  if(maximized&&maximized.index!==priceIndex)restorePanes();
  if(id==='image'){$('imageFile').click();return}
  manager.setTool(id,id==='font-icon'?{glyph:'★'}:{});
 }
 function sync(){
  activeItem=manager.tool();
  activeGroup=controls.find(([,key,items])=>key!=='ruler'&&items.includes(activeItem))?.[1]||'cross';
  if(ruler&&!ruler.done)activeGroup='ruler';

  for(const [button,key] of controls)button.classList.toggle('chosen',key===activeGroup);
 }
 function popup(button,key,items){
  const close=owner===button&&menu.matches(':popover-open');
  if(menu.matches(':popover-open'))menu.hidePopover();
  if(close)return;
  owner=button;menu.replaceChildren();
  menu.classList.toggle('lines',!!sections[key]);
  if(sections[key])buildSections(key);
  else for(const id of items){
   const row=document.createElement('button');
   const action=key==='trash'?$(id==='Seçileni sil'?'erase':'clear'):null;
   if(id==='erase')menu.append(document.createElement('hr'));
   row.innerHTML=icon(cursors[id]?id:key);
   row.append(cursors[id]||id);
   row.disabled=action?action.disabled:!cursors[id];
   row.classList.toggle('current',id===cursor);
   row.onclick=()=>{
    menu.hidePopover();
    if(action)action.click();

    else{
     resetTool();
     cursor=id;button.innerHTML=icon(id);button.title=cursors[id];
    }
   };
   menu.append(row);
  }
  if(key==='cross'){
   const label=document.createElement('label'),toggle=document.createElement('input');
   toggle.type='checkbox';toggle.checked=tips;toggle.onchange=()=>{tips=toggle.checked};
   label.append('Uzun basışta değerler araç ipucu',toggle);
   menu.append(document.createElement('hr'),label);
  }
  menu.showPopover({source:button});
  button.setAttribute('aria-expanded','true');
  const r=button.getBoundingClientRect();
  menu.style.left=rail.getBoundingClientRect().right+2+'px';
  menu.style.top=Math.max(4,Math.min(r.top-5,innerHeight-menu.offsetHeight-6))+'px';
 }
 menu.addEventListener('beforetoggle',e=>{
  if(e.newState==='closed')owner?.setAttribute('aria-expanded','false');
 });
 for(const group of groups){
  if(!group){rail.append(document.createElement('hr'));continue}
  const [key,name,items]=group,button=document.createElement('button');
  button.innerHTML=icon(key);button.title=name;button.setAttribute('aria-label',name);
  if(key==='ruler'){rulerButton=button;syncRuler=sync;button.onclick=toggleRuler}
  else if(key==='zoom'){zoomButton=button;button.setAttribute('aria-pressed','false');button.onclick=armZoom}
  else if(key==='zoomOut'){zoomOutButton=button;button.hidden=true;button.onclick=undoZoom}
  else if(key==='smile')button.onclick=()=>activateTool(key,'font-icon');
  else if(['magnet','pencil','eye','lock'].includes(key)){
   let on=key==='magnet';
   button.setAttribute('aria-pressed',String(on));
   button.onclick=()=>{
    on=!on;button.setAttribute('aria-pressed',String(on));
    if(key==='magnet')manager.setMagnet(on?'weak':'off');
    if(key==='pencil')manager.setStayInDrawingMode(on);
    if(key==='eye')manager.setDrawingsVisible(!on);
    if(key==='lock'){
     resetTool();manager.setInteractive(!on);
    }
   };
  }
  else if(!items){button.disabled=true;button.title+=' · Yakında'}
  else if(items.length===1)button.onclick=()=>activateTool(key,items[0]);
  else{
   button.setAttribute('aria-expanded','false');
   button.setAttribute('aria-controls','drawMenu');
   button.popoverTargetElement=menu;
   button.onclick=e=>{e.preventDefault();popup(button,key,items)};
  }
  rail.append(button);controls.push([button,key,items||[]]);
 }
 manager.on('tool',sync);

 rail.addEventListener('scroll',()=>menu.hidePopover());
 window.addEventListener('resize',()=>menu.hidePopover());
 sync();
}
initLeftTools();
const title=kind=>drawingTitles[kind]||kind;
function syncList(){
 const items=manager.drawings(),ids=manager.selection();
 list.replaceChildren(new Option('Çizimler ('+items.length+')',''));
 items.forEach((d,i)=>list.add(new Option((i+1)+'. '+title(d.kind),d.id)));
 list.value=ids[0]||'';
 $('erase').disabled=!ids.length;$('clear').disabled=!items.length;
 if(!$('treePanel').hidden)drawTree();
}
manager.on('selection',syncList);
$('imageFile').onchange=async e=>{
 const file=e.target.files[0],originalKey=key;e.target.value='';
 if(!file)return;
 try{
  const bitmap=await createImageBitmap(file),canvas=document.createElement('canvas');
  const scale=Math.min(1,800/Math.max(bitmap.width,bitmap.height));
  canvas.width=Math.max(1,bitmap.width*scale);canvas.height=Math.max(1,bitmap.height*scale);
  canvas.getContext('2d').drawImage(bitmap,0,0,canvas.width,canvas.height);bitmap.close();
  const img=new Image();img.src=canvas.toDataURL('image/webp',.85);await img.decode();
  if(originalKey!==key)return;
  const name=key+'-image-'+Date.now();
  localStorage.setItem(name,img.src);D.cacheImage(name,img);
  manager.addImage({name,width:img.width,height:img.height});
 }catch{$('busy').textContent='Görsel açılamadı veya depolama alanı dolu.'}
};
manager.on('textEdit',d=>{
 const text=prompt('Metin',d.text||'');
 if(text!==null)manager.update({...d,text});
});
manager.on('tableEdit',(d,cell)=>{
 const text=prompt('Hücre metni');
 if(text!==null)manager.setTableCellText(d.id,cell,text);
 manager.endTableEdit();
});

list.onchange=()=>{manager.select(list.value?[list.value]:[]);list.blur()};
$('erase').onclick=()=>{for(const id of [...manager.selection()])manager.remove(id)};
$('clear').onclick=()=>{
 if(loaded&&confirm(sym+' · '+document.querySelector('#period .on').textContent+' için tüm çizimler silinsin mi?'))manager.clear();
};
c.subscribeDblClick(({paneIndex})=>{
 if(loaded&&!busy&&!drag&&!ruler&&!pickingCsv&&performance.now()-lastRulerClick>450&&!manager.tool()&&!manager.hoveredId()&&Number.isInteger(paneIndex))togglePane(paneIndex);
});
document.addEventListener('keydown',e=>{
 if(!e.defaultPrevented&&e.key==='Escape'&&!manager.tool()&&!manager.selection().length)restorePanes();
});

const prefs={kind:'bar',baseLevel:null,brickSize:0,volume:!zz,grid:true,crosshair:true,price:true};
const priceStyles={
 bar:[L.BarSeries,{upColor:up,downColor:down}],
 line:[L.LineSeries,{color:blue,lineWidth:2}],
 marked:[L.LineSeries,{color:blue,lineWidth:2,pointMarkersVisible:true,pointMarkersRadius:3}],
 hlc:[L.LineSeries,{color:'#97caff',lineWidth:2}],
 baseline:[L.BaselineSeries,{topLineColor:up,bottomLineColor:down,lineWidth:2,
  topFillColor1:'#23c6a455',topFillColor2:'#23c6a405',bottomFillColor1:'#fa657805',bottomFillColor2:'#fa657855'}],
 area:[L.AreaSeries,{lineColor:blue,lineWidth:2,topColor:'#389fff66',bottomColor:'#389fff04'}]
};
let alternate=null,referenceLine=null,basePrice=null,sourceData=null;
const baseGrip=$('baseGrip');
let baseDrag=null,gripFrame=0;
function setBasePrice(price){
 if(!referenceLine||price===basePrice||!Number.isFinite(price))return;
 basePrice=price;
 alternate.applyOptions({baseValue:{type:'price',price}});
 referenceLine.applyOptions({price});
}
function positionBaseGrip(){
 if(!referenceLine)return;
 gripFrame=requestAnimationFrame(positionBaseGrip);
 const pane=c.panes()[priceIndex].getHTMLElement();
 const y=alternate.priceToCoordinate(basePrice);
 if(!loaded||!pane||y==null||manager.tool()||maximized&&maximized.index!==priceIndex){
  baseGrip.hidden=true;return;
 }
 const rect=pane.getBoundingClientRect();
 const top=rect.top+clamp(y,7,rect.height-7);
 const viewport=div.getBoundingClientRect();
 baseGrip.hidden=top<viewport.top||top>viewport.bottom;
 baseGrip.style.left=rect.left+'px';
 baseGrip.style.width=ts.width()+'px';
 baseGrip.style.top=top+'px';
}
baseGrip.onpointerdown=e=>{
 if(!loaded||busy||baseDrag||e.button!==0||!referenceLine)return;
 e.preventDefault();
 const rect=baseGrip.getBoundingClientRect();
 baseDrag={id:e.pointerId,before:prefs.baseLevel,offset:e.clientY-rect.top-rect.height/2};
 baseGrip.setPointerCapture(e.pointerId);
};
baseGrip.onpointermove=e=>{
 if(!baseDrag||e.pointerId!==baseDrag.id||!referenceLine)return;
 const rect=c.panes()[priceIndex].getHTMLElement().getBoundingClientRect();
 const y=clamp(e.clientY-rect.top-baseDrag.offset,0,rect.height-1);
 const price=alternate.coordinateToPrice(y);
 if(!Number.isFinite(price))return;
 prefs.baseLevel=Number(price.toFixed(alternate.options().priceFormat.precision));
 setBasePrice(prefs.baseLevel);
};
function finishBaseDrag(e){
 if(!baseDrag||e.pointerId!==baseDrag.id)return;
 record('baseLevel',baseDrag.before,prefs.baseLevel);
 baseDrag=null;
}
baseGrip.onpointerup=baseGrip.onpointercancel=baseGrip.onlostpointercapture=finishBaseDrag;
baseGrip.ondblclick=()=>change('baseLevel',null);
// Fill the two bands behind the close line without covering volume or grid lines.
function hlcBands(series){
 const renderer={draw(target){
  const range=ts.getVisibleLogicalRange();
  if(!range)return;
  const first=Math.max(0,Math.floor(range.from)),last=Math.min(buckets.length-1,Math.ceil(range.to));
  if(last<first)return;
  target.useMediaCoordinateSpace(({context:ctx})=>{
   ctx.save();
   const point=(i,field)=>[ts.logicalToCoordinate(i),series.priceToCoordinate(buckets[i][field])];
   for(const [field,color] of [['high',up],['low',down]]){
    ctx.beginPath();
    ctx.moveTo(...point(first,field));
    for(let i=first+1;i<=last;i++)ctx.lineTo(...point(i,field));
    ctx.strokeStyle=color;ctx.lineWidth=1;ctx.stroke();
    for(let i=last;i>=first;i--)ctx.lineTo(...point(i,'close'));
    ctx.closePath();ctx.fillStyle=color+'40';ctx.fill();
   }
   ctx.restore();
  });
 }};
 const view={zOrder:()=>'bottom',renderer:()=>renderer};
 return {paneViews:()=>[view],autoscaleInfo(start,end){
  let minValue=Infinity,maxValue=-Infinity;
  for(let i=Math.max(0,Math.floor(start));i<=Math.min(buckets.length-1,Math.ceil(end));i++){
   minValue=Math.min(minValue,buckets[i].low);maxValue=Math.max(maxValue,buckets[i].high);
  }
  return minValue<=maxValue?{priceRange:{minValue,maxValue}}:null;
 }};
}
let haOpen=null,haBars=[];
function renko(src,requested,precision){
 const n=src.length/6,scale=10**precision;
 const tick=(k,i)=>Math.round(src[k*n+i]*scale/100);
 const first=Math.max(0,n-14);
 let total=0;
 for(let i=first;i<n;i++){
  const prev=i?tick(4,i-1):tick(1,i);
  total+=Math.max(prev,tick(2,i))-Math.min(prev,tick(3,i));
 }
 const size=Math.max(1,Math.round(requested?requested*scale:total/(n-first)));
 if(!Number.isSafeInteger(size)||requested&&requested*scale<.999999)
  throw Error('Kutu boyutu fiyat hassasiyetine uygun değil.');
 // One box continues a trend, two boxes reverse it. Count before allocating.
 function walk(emit){
  let last=tick(4,0),direction=0,count=0,volume=0;
  for(let i=0;i<n;i++){
   volume+=src[5*n+i];
   const delta=tick(4,i)-last,sign=Math.sign(delta);
   const reverse=direction&&sign!==direction?1:0;
   const length=Math.floor(Math.abs(delta)/size)-reverse;
   if(length<=0)continue;
   if(count+length>3000000)throw Error('Çok fazla Renko tuğlası oluşuyor. Kutu boyutunu büyütün.');
   const start=last+reverse*sign*size;
   if(emit)for(let j=0;j<length;j++){
    const open=start+j*sign*size;
    emit(count+j,src[i]+j/length,open,open+sign*size,volume/length,i);
   }
   count+=length;direction=sign;last=start+length*sign*size;volume=0;
  }
  return count;
 }
 const m=walk(null);
 if(!m)throw Error('Renko tuğlası oluşmadı. Daha küçük bir kutu boyutu seçin.');
 const out=new Float64Array(m*6);
 out.sourceIndices=new Uint32Array(m);
 walk((j,t,a,b,volume,sourceIndex)=>{
  out.sourceIndices[j]=sourceIndex;
  const open=a/scale*100,close=b/scale*100;
  out[j]=t;out[m+j]=open;out[2*m+j]=Math.max(open,close);out[3*m+j]=Math.min(open,close);
  out[4*m+j]=close;out[5*m+j]=volume;
 });
 $('brickSize').placeholder=String(size/scale);
 return out;
}
function syncAnalysisPanels(){
 if(confirmed||playlist){
  $('signalView').hidden=!analysis||data!==sourceData;
  if(analysis&&analysis.price.view!==signalView)analysis.selectAccount(playlist&&signalView!=='off'?Number(signalView):0);
 }
 let changed=false;
 for(const p of panels){
  if(!p.analysis)continue;
  const available=!!analysis&&data===sourceData&&(!p.strategy||analysis.indicators.size>0)&&
   (!p.customPlot||analysis.plots.has(p.id));
  if(p.customPlot)$(p.id).parentElement.hidden=!available;
  $(p.id).disabled=!available;
  const enabled=available&&prefs[p.id];
  if(p.enabled!==enabled){p.enabled=enabled;changed=true}
 }
 if(changed)configurePanels();
}
// Panel kapatma ve boyutlandırma zaman eksenini tetikleyebilir.
// Eski indeksleri yalnızca kendi veri dizileri geçerliyken kullan.
function prepareBarChange(){
 if(pineTask)stopPine('Grafik değişti. Yeniden çalıştırın.');
 if(pineStudy)removeIndicator(pineStudy);
 selectedCopyBar=null;
 if(intervalOpen)openDock(null);
 forgetFullView();
 dismissRuler();
 clearZoom();
 clearTimeout(job);
 expected=null;buckets=[];viewStart=viewEnd=lastVisible=0;
}
function refreshBars(anchor){
 N=data.length/6;haOpen=null;
 refreshStrategyIndicators();
 syncAnalysisPanels();
 if(indicatorNames.length)syncStudyRow('pane14');
 $('start').textContent=day(time(0));$('end').textContent=day(time(N-1));
 $('date').min=iso(time(0));$('date').max=iso(time(N-1));
 // Kaydırırken rakam sayısı değişse de sürgünün konumu sabit kalsın.
 $('status').style.width=(4*int(N).length+17)+'ch';
 viewCounts.range=viewConfig.RangeCount||Math.max(1,N-viewConfig.RangeStart);
 $('viewOffset').value=viewConfig.RangeStart;
 selectedMode='default';
 viewMenu.elements.mode.value=initialMode;
 showViewFields();
 if(initialMode==='default'){
  appliedView=null;
  go(anchor!=null?seek(anchor):N-1);
 }else{
  appliedView={mode:initialMode,offset:viewConfig.RangeStart,count:viewCounts[initialMode]};
  applyViewRange(appliedView);
 }
 document.title=(playlist?'Replay · ':'')+sym+' · '+int(N)+(prefs.kind==='renko'?' tuğla':' mum');
}
function heikinAshi(){
 // Seed once from the full loaded history, before grouping bars for display.
 const closeAt=i=>(data[N+i]+data[2*N+i]+data[3*N+i]+data[4*N+i])/400;
 if(!haOpen&&N){
  haOpen=new Float64Array(N);
  haOpen[0]=(val(1,0)+val(4,0))/2;
  for(let i=1;i<N;i++)haOpen[i]=(haOpen[i-1]+closeAt(i-1))/2;
 }
 return buckets.map(bar=>{
  const open=haOpen[bar.start],close=closeAt(bar.end-1);
  // Subsequent synthetic opens lie between the first open and the bucket extrema.
  return {...bar,open,close,high:Math.max(open,bar.high),low:Math.min(open,bar.low)};
 });
}
function updateSignalLabel(i){
 signalBar=i;
 const key=$('confirmedPosition');
 key.hidden=signalView==='off'||!analysis||data!==sourceData;
 if(!key.hidden){
  const side=analysis.price.side[i];
  key.textContent=confirmationNames[side];key.style.color=sideColor(side);
 }
}
function sideColor(side){
 if(confirmed){
  if(Math.abs(side)===2)return side>0?confirmedColors.virtual:confirmedColors.virtualSell;
  if(Math.abs(side)===1)return side>0?confirmedColors.actualBuy:confirmedColors.actualSell;
 }
 return side===1?'#28c85a':side===-1?'#dc4646':'#e1e1e1';
}
function priceBar({time,open,high,low,close,end}){
 const bar={time,open,high,low,close};
 if(analysis&&data===sourceData&&signalView!=='off'){
  const color=sideColor(analysis.price.side[end-1]);
  Object.assign(bar,{color,borderColor:color,wickColor:color});
 }
 return bar;
}
// Long için giriş barının dibi, Short için tepesi pozisyon boyunca sabit kalır.
const levelView={zOrder:()=>'normal',renderer:()=>({draw(target){
 if(!analysis||data!==sourceData||!buckets.length||signalView==='off')return;
 const range=ts.getVisibleLogicalRange();
 if(!range)return;
 const first=Math.max(0,Math.floor(range.from)),last=Math.min(buckets.length-1,Math.ceil(range.to));
 target.useMediaCoordinateSpace(({context:ctx})=>{
  ctx.save();ctx.lineWidth=2.5;ctx.lineCap='round';
  for(let j=first;j<=last;){
   const from=j,index=buckets[j].end-1,start=analysis.price.starts[index],side=analysis.price.side[index];
   while(++j<=last&&analysis.price.starts[buckets[j].end-1]===start){}
   if(!side)continue;
   const y=levelSeries.priceToCoordinate(val(side>0?3:2,start));
   const x=ts.logicalToCoordinate(from),right=ts.logicalToCoordinate(j-1);
   if(x==null||right==null||y==null)continue;
   ctx.strokeStyle=sideColor(side);ctx.beginPath();
   ctx.moveTo(x,y);ctx.lineTo(Math.max(x+1,right),y);ctx.stroke();
   if(confirmed&&right-x>85){
    ctx.font='bold 12px Segoe UI';ctx.fillStyle=sideColor(side);
    ctx.fillText(confirmationNames[side],x+3,y+(side>0?14:-6));
   }
  }
  ctx.restore();
 });
}})};
const tradeLevels={paneViews:()=>[levelView]};
let levelSeries=null;
// Seri verisi kaynak panelde kalır. Hedefler değişken panel sırası yerine kalıcı kimlikle tutulur.

function placementKey(id,target){return JSON.stringify([id,target])}
function hasPlacement(item,target){return placements.has(placementKey(item.id,target))}
function placementName(item){
 return item.kind==='strategy'?item.panel.lines[item.index][0]:item.name;
}
function detachPlacement(copy){
 for(const s of copy.series)c.removeSeries(s);
 copy.series=[];copy.row.hidden=true;
}
function dropPlacement(copy){
 if(copy.item.pine&&copy.target==='price')pineMarkers?.setMarkers([]);
 detachPlacement(copy);
 copy.row.remove();
 placements.delete(placementKey(copy.item.id,copy.target));
}
function hasCopies(item){
 return [...placements.values()].some(copy=>copy.item===item);
}
function removePlacement(copy){
 dropPlacement(copy);
 const item=copy.item;
 if(item.kind==='added'&&!panelChecks.has(item.panel)&&!hasCopies(item))removeIndicator(item);
 else syncIndicatorMenus();
}
function setCopyVisible(copy,visible){
 copy.hidden=!visible;
 if(copy.item.pine)refreshPineMarkers();
 for(const series of copy.series)series.applyOptions({visible});
 syncPlacementRow(copy);
 syncIndicatorMenus();
}
function toggleLibraryPrice(item){
 const copy=placements.get(placementKey(item.id,'price'));
 if(!copy)setPlacement(item,'price',true);
 else if(copy.hidden)setCopyVisible(copy,true);
 else removePlacement(copy);
}
function priceButton(item){
 const copy=placements.get(placementKey(item.id,'price'));
 const active=copy&&!copy.hidden;
 const verb=!copy?'OHLC üzerine kopyala':copy.hidden?'OHLC üzerinde göster':'OHLC üzerinden kaldır';
 const button=studyButton(active?'✓ OHLC':copy?'Göster':'+ OHLC',item.name+' '+verb,()=>toggleLibraryPrice(item));
 button.setAttribute('aria-pressed',String(!!active));
 return button;
}
function setPlacement(item,target,on){
 const key=placementKey(item.id,target),copy=placements.get(key);
 if(copy&&!on){
  removePlacement(copy);return;
 }else if(copy&&on){
  setCopyVisible(copy,true);return;
 }else if(!copy&&on){
  const row=document.createElement('div'),title=document.createElement('span');
  const actions=document.createElement('div'),output=document.createElement('output');
  row.className='placedStudy studyRow';row.tabIndex=0;row.hidden=true;
  actions.className='studyActions';output.setAttribute('aria-live','off');
  row.append(title,actions,output);
  if(target==='price')$('chartStudies').append(row);else div.append(row);
  draggableStudy(title,()=>item,target);
  const entry={item,target,row,title,output,series:[],hidden:false};
  const action=studyActionFactory(actions);
  entry.eye=action('eye','Gizle',()=>setCopyVisible(entry,entry.hidden));
  action('settings','Ayarlar',button=>{
   if(item.kind==='zigzag')zz.edit(item.k);
   else if(item.kind==='added')editIndicator(item);
   else studyMenu(item.panel.id,button,false,item.index??null);
  });
  entry.remove=action('remove','Kaldır',()=>removePlacement(entry));
  action('more','Daha Fazla',button=>item.kind==='zigzag'?openStudyMove(item,target):studyMenu(item.panel.id,button,true,item.index??null,entry));
  placements.set(key,entry);
 }
 refreshPlacements();
 syncIndicatorMenus();
}
function updatePlacementValue(copy,i){
 const {item,output}=copy;
 updateStudyValues(output,item.panel,i,item.kind==='strategy'?item.index:null);
}
function syncPlacementRow(copy){
 const {item,eye,row,title,hidden,output}=copy;
 const name=hidden?'Göster':'Gizle';
 row.classList.toggle('muted',hidden);
 eye.title=name;eye.setAttribute('aria-label',placementName(item)+' · '+name);
 eye.querySelector('path').setAttribute('d',studyIcons.eye+(hidden?'M3 3l18 18':''));
 title.textContent=item.panel.local&&item.panel.lines.length>1?item.name.split(' · ')[0]:placementName(item);
 output.hidden=hidden||!item.panel.style.values;
 updatePlacementValue(copy,buckets[lastVisible]?.end-1);
}
function refreshPlacements(){
 for(const copy of placements.values()){
  const {item,target,title}=copy,p=item.panel;
  const index=target==='price'?priceIndex:panelById[target]?.index;
  if(index==null||index<0||item.kind==='strategy'&&(!analysis?.indicators.has(item.key)||data!==sourceData)){
   if(copy.series.length)detachPlacement(copy);
   continue;
  }
  if(item.kind==='zigzag'){
   if(!copy.series.length)copy.series=[c.addSeries(L.LineSeries,{priceScaleId:'zigzag',lineVisible:false,
    priceLineVisible:false,lastValueVisible:false,crosshairMarkerVisible:false},index)];
   copy.series[0].applyOptions({visible:!copy.hidden});
   syncPlacementRow(copy);
   plotPanel({series:copy.series,lines:p.lines,style:p.style});
   continue;
  }
  const indices=item.kind==='strategy'?[item.index]:p.lines.map((_,j)=>j);
  if(!copy.series.length)copy.series=indices.map(j=>c.addSeries(p.lines[j][3]?L.HistogramSeries:L.LineSeries,
   {priceLineVisible:false,lastValueVisible:false},index));
  syncPlacementRow(copy);
  copy.series.forEach((s,k)=>{
   const j=indices[k];
   s.applyOptions({visible:!copy.hidden&&!(p.signals&&p.style['hidden'+j]),lastValueVisible:p.style.axis,color:p.style['color'+j],lineWidth:p.style['width'+j]??p.style.width});
  });
  plotPanel({id:p.id,series:copy.series,lines:indices.map(j=>p.lines[j]),style:p.style});
  if(item.pine&&target==='price')refreshPineMarkers();
 }
 requestAnimationFrame(positionTags);
}
function positionPlacements(){
 const rows=new Map(),origin=div.getBoundingClientRect().top-div.scrollTop;
 for(const {target,row,series} of placements.values()){
  if(target==='price'){row.hidden=!series.length;continue}
  const parent=panelById[target]?.tag;
  row.hidden=!series.length||!parent||parent.hidden;
  if(row.hidden)continue;
  const y=rows.get(target)??parent.getBoundingClientRect().bottom-origin;
  row.style.top=y+'px';rows.set(target,y+row.offsetHeight);
 }
}
function setOriginal(item,on){
 const p=item.panel;
 if(item.kind==='zigzag')zz.setVisible(item.k,on);
 else if(item.kind==='strategy'){
  p.style['hidden'+item.index]=!on;
  if(on&&(!p.enabled||p.style.hidden)){$(p.id).checked=true;applyPreference(p.id,true)}
  else applyStudyStyle(p.id);
 }else{
  $(p.id).checked=on;
  applyPreference(p.id,on);
 }
 updateLayoutStatus();
}
function transferStudy(item,from,to,copy){
 if(from===to||busy)return;
 const home=item.panel.id;
 if(to===home)setOriginal(item,true);
 else setPlacement(item,to,true);
 if(!copy){
  if(from===home){
   setOriginal(item,false);
   if(item.panel.local)unregisterPanelChoice(item.panel);
  }
  else setPlacement(item,from,false);
 }
}
function panelTitle(id){return id==='price'?'OHLC':panelById[id].name}
function fillTargets(select,from,item){
 select.replaceChildren();
 if(!item)select.add(new Option('Yeni alt panel','new'));
 else if(from!==item.panel.id)select.add(new Option('Kendi paneli · '+item.panel.name,item.panel.id));
 for(const id of activeOrder()){
  if(!panelById[id]?.temporary&&id!==from&&id!==item?.panel.id)select.add(new Option(panelTitle(id),id));
 }
}
let draggedStudy=null;
const dropHint=document.createElement('div');
dropHint.id='studyDropHint';dropHint.hidden=true;document.body.append(dropHint);
function finishStudyDrag(){draggedStudy=null;dropHint.hidden=true}
function dragTarget(e){
 const bounds=div.getBoundingClientRect();
 if(e.clientX<bounds.left||e.clientX>bounds.right||e.clientY<bounds.top||e.clientY>bounds.bottom)return;
 const order=activeOrder();
 for(const [i,pane] of c.panes().entries()){
  const rect=pane.getHTMLElement()?.getBoundingClientRect();
  if(rect&&e.clientY>=rect.top&&e.clientY<rect.bottom&&!panelById[order[i]]?.temporary&&order[i]!==draggedStudy.from)
   return {id:order[i],rect};
 }
}
function draggableStudy(title,resolve,from){
 title.draggable=true;title.classList.add('studyHandle');title.tabIndex=0;
 title.title=(panelById[from]?.local||title.closest('.placedStudy')&&resolve()?.kind==='added'
  ?'Parametreler için tıkla':'Hedef seçmek için tıkla')+' · Taşımak için sürükle · Ctrl ile kopyala';
 if(title.closest('.zzStudy'))title.title='Ayarlar için tıkla · Taşımak için sürükle · Ctrl ile kopyala';
 title.ondragstart=e=>{
  const item=resolve();
  if(!item||busy){e.preventDefault();return}
  draggedStudy={item,from};
  e.dataTransfer.effectAllowed='copyMove';e.dataTransfer.setData('text/plain',placementName(item));
 };
 title.ondragend=finishStudyDrag;
 title.onkeydown=e=>{if(e.key==='Enter'){e.preventDefault();title.click()}};
 title.onclick=()=>{
  const item=resolve();
  if(!item||busy)return;
  if(item.kind==='zigzag')zz.edit(item.k);
  else if(item.kind==='added')editIndicator(item);
  else openStudyMove(item,from);
 };
}
function openStudyMove(item,from){
  const dialog=$('studyMoveDialog'),select=$('studyMoveTarget');
  fillTargets(select,from,item);
  if(!select.length)return;
  $('studyMoveTitle').textContent=placementName(item);
  dialog.onclose=()=>{
   if(dialog.returnValue==='move'||dialog.returnValue==='copy')transferStudy(item,from,select.value,dialog.returnValue==='copy');
  };
  dialog.returnValue='';dialog.showModal();
}
div.addEventListener('dragover',e=>{
 if(!draggedStudy)return;
 e.preventDefault();
 const hit=dragTarget(e),copy=e.ctrlKey||e.metaKey;
 e.dataTransfer.dropEffect=hit?(copy?'copy':'move'):'none';
 dropHint.hidden=!hit;
 const bounds=div.getBoundingClientRect();
 if(hit){
  const top=Math.max(bounds.top,hit.rect.top),bottom=Math.min(bounds.bottom,hit.rect.bottom);
  Object.assign(dropHint.style,{top:top+'px',left:hit.rect.left+'px',width:hit.rect.width+'px',height:(bottom-top)+'px'});
  dropHint.textContent=(copy?'Kopyala → ':'Taşı → ')+panelTitle(hit.id);
 }
 if(e.clientY<bounds.top+35)div.scrollTop-=30;
 else if(e.clientY>bounds.bottom-35)div.scrollTop+=30;
});
div.addEventListener('dragleave',e=>{if(!div.contains(e.relatedTarget))dropHint.hidden=true});
div.addEventListener('drop',e=>{
 if(!draggedStudy)return;
 e.preventDefault();
 const hit=dragTarget(e),{item,from}=draggedStudy;
 finishStudyDrag();
 if(hit)transferStudy(item,from,hit.id,e.ctrlKey||e.metaKey);
});
let csxOverlay;
function clearCsxOverlay(){
 if(csxOverlay){
  csxOverlay.markers.detach();
  c.removeSeries(csxOverlay.line);
  csxOverlay=null;
 }
}
function updateCsxOverlay(){
 const overlay=csxOverlay;
 if(!overlay)return;
 if(overlay.source!==data){clearCsxOverlay();return}
 const points=[],marks=[];
 for(const bucket of buckets){
  const i=Math.min(bucket.end-1,overlay.first+overlay.values.length-1);
  if(i>=bucket.start&&i>=overlay.first)points.push({time:bucket.time,value:overlay.values[i-overlay.first]});
  if(bucket.start<=overlay.marker&&bucket.end>overlay.marker)
   marks.push({time:bucket.time,position:'aboveBar',shape:'circle',color:'#f9b348',text:overlay.text});
 }
 overlay.line.setData(points);
 overlay.markers.setMarkers(marks);
}
function updatePriceData(){
 if(placements.size)refreshPlacements();
 haBars=prefs.kind==='ha'?heikinAshi():[];
 h.series.setData((prefs.kind==='ha'?haBars:buckets).map(priceBar));
 updateCsxOverlay();
 if(!alternate)return;
 alternate.setData(prefs.kind==='bar'?buckets.map(priceBar):
  buckets.map(({time,close})=>({time,value:close})));
}
function applyPreference(id,value){
 if(pickingCsv&&(id==='kind'||id==='brickSize'))stopCsvPick();
 const kind=id==='kind'?value:prefs.kind;
 const rebuild=id==='brickSize'||id==='kind'&&(kind==='renko'||prefs.kind==='renko');
 let next=sourceData;
 if(rebuild&&kind==='renko'&&sourceData){
  try{
   next=renko(sourceData,id==='brickSize'?value:prefs.brickSize,h.series.options().priceFormat.precision);
  }catch(err){
   $('brickSize').value=prefs.brickSize||'';
   alert(err.message);return false;
  }
 }
 prefs[id]=value;
 if(id==='baseLevel'){
  setBasePrice(value??val(4,viewStart));
  return;
 }
 if(id==='kind'||id==='brickSize'){
  showKind(kind);
  $('renkoControls').hidden=kind!=='renko';
  $('brickSize').value=prefs.brickSize||'';
  const range=ts.getVisibleLogicalRange();
  cancelAnimationFrame(gripFrame);baseGrip.hidden=true;baseDrag=null;
  dismissRuler();
  if(levelSeries){
   levelSeries.detachPrimitive(tradeLevels);
   levelSeries=null;
  }
  if(alternate)c.removeSeries(alternate);
  alternate=null;referenceLine=null;basePrice=null;
  // Keep the original series attached for drawing coordinates and OHLC lookups.
  const candles=['candle','ha','renko'].includes(kind);
  h.series.applyOptions({visible:candles,wickVisible:kind!=='renko'});
  if(!candles){
   const [type,style]=priceStyles[kind];
   alternate=c.addSeries(type,{...style,priceFormat:h.series.options().priceFormat,priceLineVisible:prefs.price,lastValueVisible:prefs.price},priceIndex);
   if(kind==='hlc')alternate.attachPrimitive(hlcBands(alternate));
   if(kind==='baseline'){
    referenceLine=alternate.createPriceLine({price:0,color:'#9cadc3',lineStyle:2,lineWidth:1,axisLabelVisible:true});
    gripFrame=requestAnimationFrame(positionBaseGrip);
   }
  }
  if(analysisMode&&(candles||kind==='bar')){
   levelSeries=alternate||h.series;
   levelSeries.attachPrimitive(tradeLevels);
  }
  if(rebuild&&loaded){
   const anchor=viewEnd<N?time(Math.floor((viewStart+viewEnd-1)/2)):null;
   cancelAnimationFrame(pending);pending=0;requested=null;
   prepareBarChange();data=next;refreshBars(anchor);
  }else{
   updatePriceData();
   if(range)ts.setVisibleLogicalRange(range);
   if(N)paint(viewStart,viewEnd);
  }
 }else{
  $(id).checked=value;
  const series=studySeries[id];
  if(series){
   if(value)styles[id].removed=false;
   series.applyOptions({visible:value});syncStudyRow(id);
  }
  else if(id==='grid'){
   c.applyOptions({grid:{vertLines:{visible:value},horzLines:{visible:value}}});
  }
  else if(id==='crosshair')c.applyOptions({crosshair:{mode:value?0:2}});
  else if(id==='price'){
   for(const s of [h.series,alternate])s?.applyOptions({priceLineVisible:value,lastValueVisible:value});
  }else{
   const panel=panelById[id];
   if(value&&panel.local&&!panelChecks.has(panel))registerPanelChoice(panel);
   panel.enabled=value&&(!panel.analysis||!!analysis&&data===sourceData&&!$(id).disabled);
   if(value)panel.style.hidden=false;
   configurePanels();syncStudyRow(id);
  }
 }
 if(loaded)label(lastVisible);
}
const historyEnabled=true;
const past=[],future=[];
let drawingState='[]',replaying=false;
function syncHistory(){
 for(const id of ['shotButton','exportButton','layoutExport'])$(id).disabled=!loaded;
 $('kind').disabled=!loaded;
 $('brickSize').disabled=!loaded;
 $('undo').disabled=!historyEnabled||!loaded||!past.length;
 $('redo').disabled=!historyEnabled||!loaded||!future.length;
}
function record(id,before,after){
 if(id!=='drawings')updateLayoutStatus();
 if(!historyEnabled||replaying||before===after)return;
 past.push({id,before,after});
 if(past.length>80)past.shift();
 future.length=0;syncHistory();
}
function change(id,value){
 const before=prefs[id];
 if(before!==value&&applyPreference(id,value)!==false)record(id,before,value);
}
function replay(forward){
 if(!historyEnabled)return;
 const source=forward?future:past;
 if(!loaded||busy||!source.length||manager.tool())return;
 const entry=source.at(-1),value=forward?entry.after:entry.before;
 replaying=true;
 try{
  if(entry.id==='drawings'){
   resetTool();manager.importJSON(value);

  }else if(applyPreference(entry.id,value)===false)return;
  (forward?past:future).push(source.pop());
 }finally{replaying=false;syncHistory()}
}
$('undo').onclick=()=>replay(false);
$('redo').onclick=()=>replay(true);
window.addEventListener('keydown',e=>{
 if($('library').open||!(e.ctrlKey||e.metaKey)||!['KeyZ','KeyY'].includes(e.code)||e.target.closest('input:not([type=checkbox]),textarea,[contenteditable]'))return;
 e.preventDefault();e.stopImmediatePropagation();replay(e.shiftKey||e.code==='KeyY');
},true);
const kindMenu=$('kindMenu');
const chartKinds=[
 ['bar','Çubuklar','M8 5v16M4 17h4M8 9h4M16 3v17M12 13h4M16 16h4'],
 ['candle','Mumlar','M6 2v4m0 13v3M4 6h4v13H4zM15 5v3m0 8v3M13 8h4v8h-4z'],
 null,
 ['line','Çizgi','M1 19l7-9 6 5 9-11'],
 ['marked','İşaretli çizgi','M1 19l6-8m3 0 3 3m3 0 7-10M10 10a2 2 0 1 1-4 0 2 2 0 1 1 4 0M16.5 15a2 2 0 1 1-4 0 2 2 0 1 1 4 0'],
 null,
 ['area','Alan','M1 17l8-9 5 5 9-9M1 21l8-9 5 5 9-9M4 21l5-5 5 5 9-9M8 21l1-1 1 1M18 21l5-5m-1 5 1-1'],
 ['hlc','HLC alanı','M2 12l6-6 5 5 8-8M2 16l6-6 5 5 8-8M2 20l6-6 5 5 8-8'],
 ['baseline','Temel çizgi','M1 12h22M1 19l3-5m2-4 3-5 3 5m2 4 2 4 2-4m2-4 3-6'],
 null,
 ['ha','Heikin Ashi','M7 5v3m0 11v3M5 8h4v11H5zM15 2v3m0 8v3M13 5h4v8h-4z'],
 ['renko','Renko','M5 16h4v6H5zM10 9h4v6h-4zM15 2h4v6h-4z']
];
for(const kind of chartKinds){
 if(!kind){kindMenu.append(document.createElement('hr'));continue}
 const [id,name,path]=kind,button=document.createElement('button');
 button.dataset.kind=id;button.setAttribute('role','menuitemradio');
 button.innerHTML='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+path+'"/></svg>';
 button.append(name);
 button.onclick=()=>{
  kindMenu.hidePopover();$('kind').focus();
  if(loaded&&!busy)change('kind',id);
 };
 kindMenu.append(button);
}
function showKind(id){
 for(const button of kindMenu.querySelectorAll('button')){
  const active=button.dataset.kind===id;
  button.setAttribute('aria-checked',String(active));
  if(!active)continue;
  $('kind').replaceChildren(button.firstElementChild.cloneNode(true));
  $('kind').title=button.textContent;
  $('kind').setAttribute('aria-label','Grafik tipi · '+button.textContent);
 }
}
showKind(prefs.kind);
kindMenu.addEventListener('toggle',e=>{
 if(e.newState==='open')kindMenu.querySelector('[aria-checked=true]').focus();
});
kindMenu.onkeydown=e=>{
 if(!['ArrowDown','ArrowUp','Home','End'].includes(e.key))return;
 e.preventDefault();e.stopPropagation();
 const items=[...kindMenu.querySelectorAll('button')],i=items.indexOf(document.activeElement);
 const index=e.key==='Home'?0:e.key==='End'?items.length-1:(i+(e.key==='ArrowDown'?1:-1)+items.length)%items.length;
 items[index].focus();
};
$('brickSize').onchange=e=>{
 if(!e.target.checkValidity()){e.target.reportValidity();return}
 change('brickSize',Number(e.target.value));
};
function toggle(menu,id,name,color){
 const label=document.createElement('label'),input=document.createElement('input');
 input.type='checkbox';input.id=id;input.checked=prefs[id];
 input.onchange=()=>{
  if(input.checked&&panelById[id]?.style.hidden)applyPreference(id,true);
  else change(id,input.checked);
 };
 if(color)label.style.color=color;
 label.append(input,name);$(menu).append(label);
}
toggle('studies','volume','Hacim');
const studySeries={volume:h.volumeSeries};
const studyDefaults={
 volume:{color:up,down,height:21,axis:true,values:true,removed:false}
};
const styles=structuredClone(studyDefaults),studyRows={};
for(const p of panels){
 studyDefaults[p.id]={...p.style};
 styles[p.id]=p.style;
 prefs[p.id]=p.enabled;
 toggle('studies',p.id,p.name,p.lines[0][1]);
}
const panelMenu=$('panelMenu'),panelPreset=$('panelPreset'),allPanels=$('allPanels');
if(playlist){
 panelPreset.options[0].text='Replay';
 panelPreset.add(new Option('Ana hesabın panelleri · '+replayName(0),'primary'),1);
}
const panelChecks=new Map();
const analysisPanels=panels.filter(p=>p.analysis);
const panelKey=p=>p.customPlot||p.local?p.id:panelNames[Number(p.id.slice(4))];
for(const option of panelPreset.options){
 if(panelNames.includes(option.value))option.hidden=!analysisPanels.some(p=>panelKey(p)===option.value);
}
for(const p of analysisMode?analysisPanels:panels)registerPanelChoice(p);
function registerPanelChoice(p){
 const label=document.createElement('label'),input=document.createElement('input');
 input.type='checkbox';
 input.value=panelKey(p);
 label.append(input,p.name);
 label.title=p.name;
 $('panelChoices').append(label);
 panelChecks.set(p,input);
}
function unregisterPanelChoice(p){
 const input=panelChecks.get(p);
 if(input){
  input.parentElement.remove();
  panelChecks.delete(p);
 }
}
function presetIncludes(mode,p){
 if(mode==='default')return panelRule(p.id).visible;
 if(mode==='primary')return !!p.analysis&&!p.replayPanel;
 if(mode==='full')return true;
 if(mode==='price')return false;
 const last=analysisPanels.findIndex(item=>panelKey(item)===mode);
 return !!p.analysis&&analysisPanels.indexOf(p)<=last;
}
function syncPanelChecks(){
 const active=[...panelChecks.keys()].filter(p=>!panelChecks.get(p).disabled);
 const count=active.filter(p=>panelChecks.get(p).checked).length;
 allPanels.checked=count===active.length;
 allPanels.indeterminate=count>0&&count<active.length;
 const matches=option=>!option.hidden&&option.value!=='custom'&&
  active.every(p=>presetIncludes(option.value,p)===panelChecks.get(p).checked);
 if(!matches(panelPreset.selectedOptions[0]))
  panelPreset.value=[...panelPreset.options].find(matches)?.value??'custom';
}
panelMenu.onbeforetoggle=e=>{if(e.newState==='open')readPanelChoices()};
function readPanelChoices(){
 $('panelParameters').hidden=!analysis?.canRun||data!==sourceData||analysis.indicators.size>0;
 for(const [p,input] of panelChecks){
  input.disabled=$(p.id).disabled;
  input.parentElement.hidden=input.disabled&&(p.customPlot||p.strategy);
  input.checked=p.enabled;
 }
 syncPanelChecks();
}
panelPreset.onchange=()=>{
 if(panelPreset.value==='custom')return;
 for(const [p,input] of panelChecks)input.checked=!input.disabled&&presetIncludes(panelPreset.value,p);
 applyPanelSelection();
};
allPanels.onchange=()=>{
 panelPreset.value=allPanels.checked?'full':'price';
 panelPreset.onchange();
};
$('panelChoices').onchange=e=>applyPanelSelection(e.target);
panelMenu.onkeydown=e=>e.stopPropagation();
function applyPanelSelection(changed=null){
 syncPanelChecks();
 for(const [p,input] of panelChecks){
  if(input.disabled||changed&&changed!==input)continue;
  p.enabled=prefs[p.id]=$(p.id).checked=input.checked;
  syncStudyRow(p.id);
 }
 configurePanels();
 div.scrollTop=0;
 if(loaded)label(lastVisible);
 updateLayoutStatus();
}
const optionsMenu=$('studyOptions');
function volumePoint(bar){
 const style=styles.volume;
 return {time:bar.time,value:bar.volume,color:(bar.close>=bar.open?style.color:style.down)+'85'};
}
// Grafik önizlemesi için yalnızca tür ve periyodu al. Özgün dizilere yazma.
function strategyMAParameters(){
 if(!indicatorNames.length)return [];
 const style=styles.pane14;
 return indicatorNames.map((source,j)=>({source,method:style['method'+j],period:style['period'+j]}))
  .filter(item=>item.method&&analysis?.indicators.has(item.source));
}
function refreshStrategyIndicators(){
 if(!analysis||data!==sourceData||!indicatorNames.length)return;
 const panel=panelById.pane14;
 analysis.plotIndicators=new Map(analysis.indicators);
 for(const {source,method,period} of strategyMAParameters()){
  const name=method+'('+period+')';
  panel.lines[indicatorNames.indexOf(source)][0]=name;
  const applied=analysis.applied?.get(source);
  const active=applied?applied.method+'('+applied.period+')':source;
  if(name!==active)analysis.plotIndicators.set(source,movingAverage(data,N,method,period));
 }
}
function movingAverage(src,n,method,period){
 const values=new Float64Array(n);
 values.fill(NaN,0,period-1);
 if(n<period)return values;
 const close=i=>src[4*n+i]/100;
 let sum=0,weighted=0;
 for(let i=0;i<period;i++){
  const price=close(i);
  sum+=price;
  weighted+=price*(i+1);
 }
 const divisor=period*(period+1)/2,alpha=2/(period+1);
 values[period-1]=method==='WMA'?weighted/divisor:sum/period;
 for(let i=period;i<n;i++){
  const price=close(i);
  if(method==='EMA')values[i]=(price-values[i-1])*alpha+values[i-1];
  else{
   weighted+=period*price-sum;
   sum+=price-close(i-period);
   values[i]=method==='WMA'?weighted/divisor:sum/period;
  }
 }
 return values;
}
const studyName=id=>panelById[id]?.name??'Hacim';
const studyIcons={
 eye:'M2 12Q12 -3 22 12Q12 27 2 12ZM15 12a3 3 0 1 1-6 0 3 3 0 1 1 6 0',
 settings:'M4 6h7m4 0h5M4 12h2m4 0h10M4 18h10m4 0h2M15 6a2 2 0 1 1-4 0 2 2 0 1 1 4 0M10 12a2 2 0 1 1-4 0 2 2 0 1 1 4 0M18 18a2 2 0 1 1-4 0 2 2 0 1 1 4 0',
 remove:'M4 6h16M9 6V3h6v3M6 6l1 15h10l1-15M10 10v7m4-7v7',
 more:'M4 12h1m6 0h1m6 0h1'
};
let indicatorSyncPending=false;
function syncIndicatorMenus(){
 if(indicatorSyncPending)return;
 indicatorSyncPending=true;
 queueMicrotask(()=>{
  indicatorSyncPending=false;
  if(panelMenu.matches(':popover-open'))readPanelChoices();
  if($('studies').matches(':popover-open'))readStudyChoices();
  if(library.open)updateLibrary();
  if(!$('treePanel').hidden){
   drawTree();
   if(loaded&&!$('dataRows').hidden){lastDataBar=null;label(lastVisible)}
  }
 });
}
function readStudyChoices(){
 const menu=$('studies');
 for(const el of menu.querySelectorAll('.copyChoice'))el.remove();
 for(const p of panels){
  if(p.temporary)continue;
  const input=$(p.id);
  input.checked=p.enabled&&!p.style.hidden;
  if(p.local)input.parentElement.hidden=!panelChecks.has(p);
 }
 for(const copy of placements.values()){
  const label=document.createElement('label'),input=document.createElement('input');
  label.className='copyChoice';input.type='checkbox';
  input.checked=!copy.hidden&&!!copy.series.length;
  input.onchange=()=>{
   if(!copy.series.length&&copy.target!=='price')applyPreference(copy.target,true);
   setCopyVisible(copy,input.checked);
  };
  label.append(input,placementName(copy.item)+' · '+panelTitle(copy.target));menu.append(label);
 }
}
$('studies').onbeforetoggle=e=>{if(e.newState==='open')readStudyChoices()};
function syncStudyRow(id){
 syncIndicatorMenus();
 const {row,title,output,eye}=studyRows[id],style=styles[id],name=studyName(id);
 const panel=panelById[id],visible=prefs[id]&&!style.hidden;
 if(!panel)row.hidden=style.removed;
 row.classList.toggle('muted',!visible);
 title.textContent=panel?.signals&&analysis?name+' · OHLC: '+panel.lines[analysis.price.account][0]:name;
 output.hidden=!visible||!style.values;
 if(panel?.strategy){
  panel.heading.textContent=analysis?.strategyName?'Strateji Göstergeleri · '+analysis.strategyName:'Strateji Göstergeleri';
  panel.settings.hidden=panel.run.hidden=!analysis?.canRun;
  const preview=panel.lines.some(([name],j)=>{
   const source=indicatorNames[j],active=analysis?.applied?.get(source);
   return analysis?.indicators.has(source)&&name!==(active?active.method+'('+active.period+')':source);
  });
  panel.result.textContent=preview?'Önizleme · Sonuçlar önceki koşuma ait':analysis?.summary??'';
  panel.rows.forEach(({row,title,output,eye},j)=>{
   const show=visible&&!style['hidden'+j];
   row.hidden=!analysis?.indicators.has(indicatorNames[j]);
   row.classList.toggle('muted',!show);
   title.textContent=panel.lines[j][0].replace(/^(EMA|SMA|WMA)\((\d+)\)$/,'$1 $2');
   output.hidden=!show||!style.values;
   output.style.color=style['color'+j];
   eye.title=show?'Gizle':'Göster';
   eye.setAttribute('aria-label',title.textContent+' · '+eye.title);
   eye.querySelector('path').setAttribute('d',studyIcons.eye+(show?'':'M3 3l18 18'));
  });
 }
 if(panel?.equity){
  const eq=panel.equityRow;
  eq.row.classList.toggle('muted',!style.showEquity);
  eq.output.hidden=!style.showEquity||!style.values;
  eq.output.style.color=style.color1;
  eq.eye.title=style.showEquity?'Gizle':'Göster';
  eq.eye.setAttribute('aria-label',panel.lines[1][0]+' · '+eq.eye.title);
  eq.eye.querySelector('path').setAttribute('d',studyIcons.eye+(style.showEquity?'':'M3 3l18 18'));
 }
 if(!panel)output.style.color=style.color;
 eye.title=visible?'Gizle':'Göster';
 eye.setAttribute('aria-label',name+' · '+eye.title);
 eye.querySelector('path').setAttribute('d',studyIcons.eye+(visible?'':'M3 3l18 18'));
 $(id).parentElement.lastChild.textContent=name;
 if(id!=='volume')$(id).parentElement.style.color=panel?style.color0:style.color;
}
function applyStudyStyle(id,recalculate=false){
 const style=styles[id],series=studySeries[id],panel=panelById[id];
 if(series)series.applyOptions({lastValueVisible:style.axis});
 if(panel){
  if(panel.separateScale&&panel.series.length){
   panel.series[0].priceScale().applyOptions({scaleMargins:{top:style.showEquity ? .35 : .21,bottom:.07}});
   panel.series[1].priceScale().applyOptions({visible:style.showEquity});
  }
  panel.series.forEach((s,j)=>s.applyOptions({visible:panel.equity&&j===1?style.showEquity:!style.hidden&&!style['hidden'+j],lastValueVisible:style.axis,
   color:style['color'+j],lineWidth:style['width'+j]??style.width}));
  if(panel.strategy&&recalculate)refreshStrategyIndicators();
  if(placements.size)refreshPlacements();
  if(N&&(panel.strategy&&recalculate||panel.equity||panel.lines.some(line=>line[3])))plotPanel(panel);
 }else if(id==='volume'){
  series.priceScale().applyOptions({scaleMargins:{top:1-style.height/100,bottom:0}});
  if(N)series.setData(buckets.map(volumePoint));
 }
 syncStudyRow(id);
 if(loaded){label(lastVisible);updateLayoutStatus()}
}
function studyMenu(id,button,more,lineIndex=null,placement=null){
 if(optionsMenu.matches(':popover-open'))optionsMenu.hidePopover();
 const style=styles[id],heading=document.createElement('strong');
 heading.textContent=studyName(id)+(more?' · Daha Fazla':' · Ayarlar');
 optionsMenu.replaceChildren(heading);
 function field(key,text,type,min,max){
  const label=document.createElement('label'),input=document.createElement(type==='select'?'select':'input');
  if(type==='select'){
   for(const method of ['EMA','SMA','WMA'])input.add(new Option(method,method));
  }else input.type=type;
  if(type==='checkbox')input.checked=style[key];
  else input.value=style[key];
  if(type==='number'){input.min=min;input.max=max;input.required=true}
  input.onchange=()=>{
   if(!input.checkValidity()){input.value=style[key];return}
   style[key]=type==='number'?input.valueAsNumber:type==='checkbox'?input.checked:input.value;
   applyStudyStyle(id,key.startsWith('period')||key.startsWith('method'));
  };
  if(type==='checkbox')label.append(input,text);else label.append(text,input);
  optionsMenu.append(label);
 }
 if(more){
  field('values','Başlıkta değeri göster','checkbox');
  field('axis','Eksende son değeri göster','checkbox');
  if(placement||panelById[id]?.local){
   const move=document.createElement('button');move.textContent='Taşı veya kopyala';
   move.onclick=()=>{
    optionsMenu.hidePopover();
    openStudyMove(placement?.item??panelById[id].indicator,placement?.target??id);
   };
   optionsMenu.append(move);
  }
  if(panelById[id]){
   const expand=document.createElement('button');
   expand.textContent=maximized?'Panelleri geri yükle':'Paneli büyüt';
   expand.onclick=()=>{optionsMenu.hidePopover();togglePane(placement?.target==='price'?priceIndex:panelById[placement?.target??id].index)};
   optionsMenu.append(expand);
  }
 }else if(panelById[id]?.strategy){
  indicatorNames.forEach((source,j)=>{
   if(!analysis?.indicators.has(source)||lineIndex!==null&&lineIndex!==j)return;
   const title=document.createElement('strong');
   const active=analysis.applied?.get(source);
   title.textContent='Strateji · '+(active?active.method+'('+active.period+')':source);
   optionsMenu.append(title);
   if(style['method'+j]){
    field('method'+j,'MA türü','select');
    field('period'+j,'Periyot','number',1,10000);
   }
   field('color'+j,'Çizgi rengi','color');
   field('width'+j,'Kalınlık','number',1,4);
  });
 }else if(panelById[id]){
  if(panelById[id].equity)field('showEquity',panelById[id].lines[1][0]+' çizgisini göster','checkbox');
  panelById[id].lines.forEach(([name,,,hist],j)=>{
   const signed=hist&&!isZigZagPanel(panelById[id]);
   field('color'+j,signed?'Pozitif histogram':name+' rengi','color');
   if(signed)field('down','Negatif histogram','color');
  });
  if(!panelById[id].negativeColor)field('width','Çizgi kalınlığı','number',1,4);
 }else if(id==='volume'){
  field('color','Yükselen hacim','color');field('down','Düşen hacim','color');
  field('height','Yükseklik (%)','number',5,80);
 }
 const reset=document.createElement('button');reset.textContent=panelById[id]?.strategy?'Strateji değerlerine dön':'Varsayılana dön';
 reset.onclick=()=>{
  if(lineIndex===null)Object.assign(style,studyDefaults[id]);
  else for(const key of ['method','period','width','color','hidden']){
   const field=key+lineIndex;
   if(field in studyDefaults[id])style[field]=studyDefaults[id][field];
  }
  if(panelById[id]?.strategy&&analysis?.applied){
   for(const [source,{method,period}] of analysis.applied){
    const j=indicatorNames.indexOf(source);
    if(lineIndex===null||lineIndex===j){style['method'+j]=method;style['period'+j]=period}
   }
  }
  applyStudyStyle(id,true);optionsMenu.hidePopover();
 };
 optionsMenu.append(reset);
 const rect=button.getBoundingClientRect();
 optionsMenu.style.left=Math.max(4,Math.min(rect.left,innerWidth-255))+'px';
 optionsMenu.style.top=Math.max(4,Math.min(rect.bottom+5,innerHeight-240))+'px';
 optionsMenu.showPopover();
 optionsMenu.style.top=Math.max(4,Math.min(rect.bottom+5,innerHeight-optionsMenu.offsetHeight-6))+'px';
 (button.closest('.studyRow')??studyRows[id].row).classList.add('editing');
}
optionsMenu.addEventListener('beforetoggle',e=>{
 if(e.newState==='closed')for(const row of document.querySelectorAll('.studyRow.editing'))row.classList.remove('editing');
});
for(const id of Object.keys(styles))registerStudyRow(id);
zz?.mountRows($('chartStudies'),studyActionFactory,studyIcons.eye,drawTree,draggableStudy);
function studyActionFactory(actions){
 return function action(icon,name,run,host=actions){
  const b=document.createElement('button');b.title=name;b.setAttribute('aria-label',name);
  b.innerHTML='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+studyIcons[icon]+'"/></svg>';
  b.onclick=()=>run(b);host.append(b);return b;
 }
}
function openSignalDialog(panel){
 if(!analysis||data!==sourceData)return;
 const dialog=document.createElement('dialog'),list=document.createElement('div');
 dialog.className='signalDialog';
 dialog.setAttribute('aria-label','Signals');
 dialog.innerHTML='<h2>Signals</h2><p>Sinyalleri ayrı ayrı gösterin. OHLC için tek hesap seçin.</p><header><span>Signals</span><span>OHLC</span></header>';
 const checks=[];
 function apply(){
  panel.style.hidden=false;
  checks.forEach((check,j)=>{panel.style['hidden'+j]=!check.checked});
  applyStudyStyle(panel.id);
 }
 panel.lines.forEach(([name],j)=>{
  const row=document.createElement('label'),check=document.createElement('input'),sample=document.createElement('i');
  check.type='checkbox';check.checked=!panel.style['hidden'+j];check.onchange=apply;
  sample.style.background=panel.style['color'+j];
  const entry=document.createElement('section'),radio=document.createElement('input');
  radio.type='radio';radio.name='ohlcAccount';radio.checked=analysis.price.account===j;
  radio.setAttribute('aria-label',name+' · OHLC');
  radio.onchange=()=>{
   if(!radio.checked)return;
   const range=ts.getVisibleLogicalRange();
   analysis.selectAccount(j);
   updateViewerButton();
   updatePriceData();
   if(range)ts.setVisibleLogicalRange(range);
   syncStudyRow(panel.id);
  };
  row.append(check,sample,name);entry.append(row,radio);list.append(entry);checks.push(check);
 });
 const footer=document.createElement('footer');
 function button(text,click){
  const b=document.createElement('button');b.textContent=text;b.onclick=click;footer.append(b);
 }
 button('Tümü',()=>{checks.forEach(input=>input.checked=true);apply()});
 button('Yalnız MainTrader',()=>{checks.forEach((input,j)=>input.checked=j===0);apply()});
 button('Kapat',()=>dialog.close());
 const close=document.createElement('button');
 close.type='button';close.className='signalClose';close.textContent='×';
 close.title='Kapat';close.setAttribute('aria-label','Kapat');
 close.onclick=()=>dialog.close();
 dialog.append(list,footer,close);dialog.onclose=()=>dialog.remove();
 document.body.append(dialog);dialog.showModal();
}
function registerStudyRow(id){
 const panel=panelById[id],row=panel&&!panel.equity&&!panel.strategy?panel.tag:document.createElement('div'),title=document.createElement('span');
 const output=document.createElement('output'),actions=document.createElement('div');
 row.classList.add('studyRow');row.tabIndex=0;actions.className='studyActions';
 if(panel?.customPlot)row.classList.add('plotReadout');
 output.id=id+'Value';output.setAttribute('aria-live','off');
 const action=studyActionFactory(actions);
 const eye=action('eye','Gizle',()=>{
  if(panel){panel.style.hidden=!panel.style.hidden;applyStudyStyle(id)}
  else change(id,!prefs[id]);
 });
 action('settings','Ayarlar',b=>{
  if(panel?.local)editIndicator(panel.indicator);
  else studyMenu(id,b,false);
 });
 const remove=action('remove','Kaldır',()=>{
  if(panel?.local){
   const item=panel.indicator;
   if(hasCopies(item)){
    clearLocalIndicators([],panel);
    showIndicatorPanel(item,false);
    unregisterPanelChoice(panel);
   }else removeIndicator(item);
   updateLayoutStatus();
   return;
  }
  if(panel)clearLocalIndicators([],panel);
  else styles[id].removed=true;
  change(id,false);syncStudyRow(id);updateLayoutStatus();
 });
 action('more','Daha Fazla',b=>studyMenu(id,b,true));
 if(panel?.strategy){
  panel.tag.classList.add('strategyLegend');
  panel.heading=document.createElement('strong');
  panel.settings=document.createElement('button');
  panel.settings.className='strategySettings';
  panel.settings.textContent='Parametreler';
  panel.settings.onclick=()=>openStrategyDialog(panel);
  panel.run=document.createElement('button');
  panel.run.type='button';
  panel.run.textContent='▶ Çalıştır';
  panel.run.title='Seçilen parametrelerle backtesti yeniden çalıştır';
  panel.run.onclick=()=>rerunStrategy(panel);
  panel.result=document.createElement('span');
  panel.result.setAttribute('role','status');
  panel.tag.append(panel.heading,panel.settings,panel.run,panel.result);
  panel.rows=indicatorNames.map((source,j)=>{
   const row=document.createElement('div'),title=document.createElement('span');
   const actions=document.createElement('div'),output=document.createElement('output');
   row.className='studyRow';row.tabIndex=0;actions.className='studyActions';
   const eye=action('eye','Gizle',()=>{
    const style=panel.style;
    style['hidden'+j]=!style.hidden&&!style['hidden'+j];
    style.hidden=false;
    applyStudyStyle(id);
   },actions);
   action('settings','Ayarlar',b=>studyMenu(id,b,false,j),actions);
   action('more','Daha Fazla',b=>studyMenu(id,b,true),actions);
   row.append(title,actions,output);
   panel.tag.append(row);
   draggableStudy(title,()=>studyList().find(item=>item.kind==='strategy'&&item.key===source),id);
   return {row,title,output,eye};
  });
 }
 if(panel?.equity){
  const eqRow=document.createElement('div'),eqTitle=document.createElement('span');
  const eqOutput=document.createElement('output'),eqActions=document.createElement('div');
  eqRow.className='studyRow';eqRow.tabIndex=0;
  eqActions.className='studyActions';eqTitle.textContent=panel.lines[1][0];
  const eqEye=action('eye','Göster',()=>{
   panel.style.showEquity=!panel.style.showEquity;
   applyStudyStyle(id);
  },eqActions);
  action('settings','Ayarlar',b=>studyMenu(id,b,false),eqActions);
  eqRow.append(eqTitle,eqActions,eqOutput);
  panel.equityRow={row:eqRow,output:eqOutput,eye:eqEye};
  panel.tag.append(row,eqRow);
 }
 if(panel?.signals){
  title.className='signalPicker';title.tabIndex=0;title.setAttribute('role','button');
  title.setAttribute('aria-haspopup','dialog');title.title='Sinyalleri göster veya gizle';
  title.onclick=()=>openSignalDialog(panel);
  title.onkeydown=e=>{
   if(e.key==='Enter'||e.key===' '){e.preventDefault();e.stopPropagation();title.click()}
  };
 }
 row.append(title,actions,output);
 if(panel&&isZigZagPanel(panel))row.append(zz.countScope);
 if(!panel)$('chartStudies').append(row);
 studyRows[id]={row,title,output,eye,remove};syncStudyRow(id);
 if(panel&&!panel.analysis)draggableStudy(title,()=>studyList().find(item=>item.id===id),id);
}
toggle('settings','grid','Izgara çizgileri');
toggle('settings','crosshair','Artı imleç');
toggle('settings','price','Son fiyat çizgisi ve etiketi');
const indicatorCatalog=JSON.parse($('indicatorCatalog').textContent);
const indicatorDialog=$('indicatorDialog'),indicatorForm=$('indicatorForm');
const localStudies=new Map();
const groupTitles={MA:'MA',Trend:'Trend',Momentum:'Momentum',Volatility:'Volatilite',VolumeInd:'Hacim',
 PriceAction:'Fiyat hareketi',SupportResistance:'Destek / direnç',Utils:'Hesaplamalar'};
const palette=[blue,gold,'#57dbc1','#c3a5ff','#f48fb1','#ff9968','#a8dd72'];
let nextStudy=0,indicatorJob=null;
const inputLabels={source:'Fiyat kaynağı',period:'Periyot',fastPeriod:'Hızlı periyot',slowPeriod:'Yavaş periyot',
 multiplier:'Çarpan',signalPeriod:'Sinyal periyodu',maMethod:'MA türü'};
function editIndicator(item){
 if(item.pine){openPineEditor();return}
 selectIndicator(item.def,item);
}
function indicatorStyleFields(item){
 const host=$('indicatorStyle');
 host.replaceChildren();
 if(!item)return;
 const p=item.panel;
 function field(text,type,value){
  const label=document.createElement('label'),input=document.createElement('input');
  input.type=type;input.value=value;input.required=true;label.append(text,input);host.append(label);
  return input;
 }
 for(const [j,line] of p.lines.entries()){
  const color=field(line[0]+' rengi','color',p.style['color'+j]);
  color.dataset.line=line[0];
 }
 const width=field('Çizgi kalınlığı','number',p.style.width);
 width.min=1;width.max=4;width.step=1;
}
function updateIndicator(item,key,name,lines,request){
 const p=item.panel;
 const colors=new Map([...$('indicatorStyle').querySelectorAll('[data-line]')].map(el=>[el.dataset.line,el.value]));
 p.style.width=Number($('indicatorStyle').querySelector('input[type=number]').value);
 const resized=lines.length!==p.lines.length;
 item.key=key;item.request=request;item.name=p.name=name;p.lines=lines;
 lines.forEach(([label,color],i)=>{
  p.style['color'+i]=colors.get(label)??color;
  studyDefaults[p.id]['color'+i]=color;
 });
 item.color=p.style.color0;
 const label=panelChecks.get(p)?.parentElement;
 if(label){label.title=name;label.lastChild.textContent=name}
 if(resized)configurePanels();
 else if(p.enabled)plotPanel(p);
 applyStudyStyle(p.id);
}
c.subscribeClick(e=>{
 if(intervalPricePoint(e))return;
 if(!loaded||busy||ruler||pickingCsv||manager.tool()||manager.hoveredId()||!e.hoveredSeries||indicatorDialog.open)return;
 for(const item of localStudies.values()){
  if(item.panel.series.includes(e.hoveredSeries)){editIndicator(item);return}
 }
 for(const {item,series} of placements.values()){
  if(item.kind==='added'&&series.includes(e.hoveredSeries)){editIndicator(item);return}
 }
});
function selectIndicator(def,editing=null){
 const saved=editing?.request;
 $('indicatorDestination').hidden=!!editing;
 $('indicatorAdd').textContent=editing?'Uygula':'Ekle';
 indicatorStyleFields(editing);
 const fields=$('indicatorFields'),outputs=$('indicatorOutputs');
 fields.replaceChildren();outputs.replaceChildren(outputs.querySelector('legend'));
 $('indicatorTitle').textContent=def.Name+(editing?.number>1?' #'+editing.number:'')+' · '+groupTitles[def.Group];
 $('indicatorStatus').textContent='';fillTargets($('indicatorTarget'));
 for(const field of def.Inputs){
  const label=document.createElement('label');
  const input=document.createElement(field.Choices.length?'select':'input');
  input.name=field.Name;
  if(field.Choices.length){
   for(const choice of field.Choices)input.add(new Option(choice,choice));
  }else{
   input.type='number';input.step='any';
   if(field.Type==='Int32'){input.min=1;input.max=Math.min(N,10000);input.step=1}
  }
  input.value=saved?.inputs[field.Name]??field.Value;input.required=true;
  label.append(inputLabels[field.Name]??field.Name,input);fields.append(label);
 }
 for(const [i,name] of def.Outputs.entries()){
  const label=document.createElement('label'),check=document.createElement('input');
  check.type='checkbox';check.value=name;check.checked=saved?saved.outputs.includes(name):i===0||(['BollingerBands','KeltnerChannel','DonchianChannel','MACD'].includes(def.Name)&&i<3);
  label.append(check,name);outputs.append(label);
 }
 outputs.hidden=def.Outputs.length===1;
 indicatorForm.onsubmit=e=>{e.preventDefault();requestIndicator(def,editing)};
 indicatorDialog.showModal();
 const first=fields.querySelector('input,select');
 if(first)first.focus();
}
$('indicatorCancel').onclick=()=>indicatorDialog.close();
indicatorDialog.onclose=()=>{indicatorJob?.abort();indicatorJob=null;$('indicatorAdd').disabled=false};
async function requestIndicator(def,editing=null){
 const status=$('indicatorStatus');
 const inputs=Object.fromEntries(new FormData(indicatorForm));
 const outputs=[...$('indicatorOutputs').querySelectorAll(':checked')].map(box=>box.value);
 if(!outputs.length){status.textContent='En az bir çizgi seçin.';return}
 if(!loaded||busy||data!==sourceData){status.textContent='Önce standart bar verisini yükleyin.';return}
 const target=$('indicatorTarget').value;
 const source=sourceData,request={symbol:sym,tf,id:def.Id,inputs,outputs};
 const key=JSON.stringify(request);
 const job=indicatorJob=new AbortController();
 $('indicatorAdd').disabled=true;status.textContent='Hesaplanıyor…';
 try{
  // Aynı hesaplamanın verisini paylaş, her Ekle işleminde yeni bir çizim oluştur.
  const cached=[...localStudies.values()].find(study=>study.key===key);
  let lines;
  if(cached)lines=cached.panel.lines.map(line=>line.slice());
  else{
   const response=await fetch('/indicator',{method:'POST',headers:{'Content-Type':'application/json'},
    body:key,signal:job.signal});
   if(!response.ok)throw Error(await response.text()||'Gösterge hesaplanamadı.');
   const raw=new Float64Array(await response.arrayBuffer());
   if(job.signal.aborted)return;
   if(source!==sourceData||data!==source||busy)throw Error('Grafik değişti. Göstergeyi tekrar ekleyin.');
   if(raw.length!==N*outputs.length)throw Error('Seri uzunluğu uyuşmuyor.');
   lines=outputs.map((name,j)=>{
    const values=raw.subarray(j*N,(j+1)*N);
    if(!values.some(Number.isFinite))throw Error(name+' için yeterli veri yok.');
    return [name,palette[j%palette.length],i=>data===source?values[i]:NaN];
   });
  }
  const number=editing?.number??nextInstanceNumber(def.Id);
  const args=Object.values(inputs).join(', ');
  const title=def.Name+(number===1?'':' #'+number)+(args?' ('+args+')':'')+
   (def.Outputs.length>1?' · '+outputs.join(', '):'');
  lines.forEach((line,j)=>line[1]=palette[(number-1+j)%palette.length]);
  if(editing){
   updateIndicator(editing,key,title,lines,request);
   if(library.open)updateLibrary();
  }else{
   // Tümü listesinde yeni kayıtlar kataloğun üstüne eklenir.
   const list=$('studyList'),results=list.parentElement;
   const scrollTop=results.scrollTop,oldHeight=list.offsetHeight;
   const item=registerIndicator(key,title,lines,def,request,number);
   if(target==='new')showIndicatorPanel(item,true);
   else{
    setPlacement(item,target,true);
    requestAnimationFrame(()=>{
     const index=target==='price'?priceIndex:panelById[target]?.index;
     c.panes()[index]?.getHTMLElement()?.scrollIntoView({block:'nearest'});
    });
   }
   if(library.open){
    updateLibrary();
    if(scrollTop>0)results.scrollTop=scrollTop+list.offsetHeight-oldHeight;
   }
  }
  indicatorDialog.close();
 }catch(err){
  if(!job.signal.aborted)status.textContent=err.message;
 }finally{
  if(indicatorJob===job)$('indicatorAdd').disabled=false;
 }
}
function nextInstanceNumber(defId){
 let number=1;
 for(const study of localStudies.values()){
  if(study.def.Id===defId)number=Math.max(number,study.number+1);
 }
 return number;
}
function registerIndicator(key,name,lines,def,request,number){
 const id='local'+(++nextStudy),tag=document.createElement('div');
 const style={width:2,values:true,axis:false,hidden:false,down,
  ...Object.fromEntries(lines.map((line,j)=>['color'+j,line[1]]))};
 const p={id,name,tag,style,lines,levels:[],series:[],enabled:false,local:true};
 tag.className='readout';tag.hidden=true;div.append(tag);
 panels.push(p);paneOrder.push(id);panelById[id]=p;styles[id]=style;studyDefaults[id]={...style};
 prefs[id]=false;toggle('studies',id,name,style.color0);registerStudyRow(id);
 const item={id,number,key,name,def,request,panel:p,source:'Bizim',kind:'added',color:style.color0};
 p.indicator=item;
 localStudies.set(id,item);
 return item;
}
function showIndicatorPanel(item,on){
 const p=item.panel;
 $(p.id).checked=on;
 applyPreference(p.id,on);
 if(on)requestAnimationFrame(()=>{div.scrollTop=div.scrollHeight});
}
function removeIndicator(item){clearLocalIndicators([item])}
function clearLocalIndicators(items=[...localStudies.values()],removedPanel=null){
 // Bir panel silinirse içindeki kopyaları kaldır. Başka bir konumu kalan örnekleri koru.
 const removed=new Set(items);
 const targets=new Set(items.map(item=>item.id));
 if(removedPanel)targets.add(removedPanel.id);
 const hosted=new Set();
 for(const copy of placements.values()){
  if(removed.has(copy.item)||targets.has(copy.target)){
   if(copy.item.kind==='added')hosted.add(copy.item);
   dropPlacement(copy);
  }
 }
 for(const item of hosted){
  if(!panelChecks.has(item.panel)&&!hasCopies(item))removed.add(item);
 }
 if(removed.size){
  for(const item of removed)item.panel.enabled=false;
  configurePanels();
  for(const {panel:p,id} of removed){
   if(p.indicator===pineStudy){
    if(pineFill){h.series.detachPrimitive(pineFill);pineFill=null}
    pineMarkers?.detach();pineMarkers=null;pineStudy=null;
    $('pineRemove').disabled=true;pineStatus('Pine göstergesi kaldırıldı.');
   }
   localStudies.delete(id);
   panels.splice(panels.indexOf(p),1);
   paneOrder.splice(paneOrder.indexOf(id),1);
   unregisterPanelChoice(p);
   p.tag.remove();$(id).parentElement.remove();
   for(const map of [prefs,styles,studyDefaults,studyRows,panelById])delete map[id];
  }
  const deleted=new Set([...removed].map(item=>item.id));
  for(const stack of [past,future])for(let i=stack.length-1;i>=0;i--)if(deleted.has(stack[i].id))stack.splice(i,1);
  syncHistory();
 }
 if(removed.size||removedPanel){
  syncIndicatorMenus();
  updateLayoutStatus();
 }
}
const library=$('library'),libraryNav=$('libraryNav'),libraryQuery=$('libraryQuery');
const favoriteStudies=new Set();
const favoriteStudyKey='algotrade.indicatorFavorites.v1';
try{
 const saved=JSON.parse(localStorage.getItem(favoriteStudyKey));
 if(Array.isArray(saved))for(const key of saved)favoriteStudies.add(key);
}catch{}
const studyCategories=[
 ['all','Tümü','M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z'],
 ['favorites','Favoriler','M12 2l3 6.5 7 1-5 5 1.2 7-6.2-3.4-6.2 3.4 1.2-7-5-5 7-1z'],
 ['added','Grafiğe eklenenler','M3 18h18M3 12h18M3 6h18'],
 ['strategy','Göstergeler','M3 18l5-8 5 4 8-10m-6 0h6v6'],
 ['localStrategies','Stratejiler','M4 6h16v12H4zM8 10l3 2-3 2m5 0h4'],
 ['builtIn','Göstergeler','M4 19V9m5 10V4m6 15v-7m5 7V7'],
 ['siteStrategies','Stratejiler','M4 6h16v12H4zM8 10l3 2-3 2m5 0h4'],
];
let studyCategory='all';
const studySources={local:true,site:true};
const studySourceKey='algotrade.studySources.v1';
try{
 const saved=JSON.parse(localStorage.getItem(studySourceKey));
 for(const key of Object.keys(studySources))studySources[key]=saved?.[key]!==false;
}catch{}
function sourceFor(kind){
 return ['builtIn','siteStrategies','pine'].includes(kind)?'site':'local';
}
function sourceSection(kind){
 return ['strategy','localStrategies','builtIn','siteStrategies'].includes(kind);
}
function addSourceFilter(key,name){
 const label=document.createElement('label'),input=document.createElement('input');
 label.className='studySource';
 input.type='checkbox';input.checked=studySources[key];input.id='studySource-'+key;
 input.onchange=()=>{
  studySources[key]=input.checked;
  try{localStorage.setItem(studySourceKey,JSON.stringify(studySources))}catch{}
  if(sourceSection(studyCategory)&&!studySources[sourceFor(studyCategory)]){
   studyCategory='all';$('indicatorGroup').value='';
  }
  updateLibrary();
 };
 label.append(input,name);libraryNav.append(label);
}
for(const [id,name,path] of studyCategories){
 if(id==='strategy'||id==='builtIn'){
  addSourceFilter(sourceFor(id),id==='strategy'?'Bizim':'OnSite');
 }
 const button=document.createElement('button');
 button.dataset.category=id;
 button.innerHTML='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+path+'"/></svg>';
 button.append(name,document.createElement('small'));
 button.onclick=()=>{studyCategory=id;$('indicatorGroup').value='';updateLibrary()};
 libraryNav.append(button);
}
function studyList(){
 const entries=[];
 if(analysis&&data===sourceData){
  if(analysis.strategyName)entries.push({id:'local:'+analysis.strategyName,name:analysis.strategyName,
   source:'Bizim',kind:'localStrategies',color:'#78e0c1'});
  for(const [i,name] of indicatorNames.entries()){
   if(!analysis.indicators.has(name))continue;
   const panel=panelById.pane14;
   entries.push({id:'strategy:'+name,name:panel.lines[i][0],source:analysis.strategyName||'Strateji',
    kind:'strategy',panel,index:i,key:name,color:panel.style['color'+i]});
  }
 }
 entries.unshift(...localStudies.values());
 entries.push({id:'pine-editor',kind:'pine',source:'OnSite',name:'Pine Script · Editör',color:'#52d3bc'});
 for(const def of indicatorCatalog)entries.push({id:def.Id,name:def.Name,source:groupTitles[def.Group],kind:'catalog',def,color:'#5ab3ff'});
 for(const p of panels){
  if(!p.temporary&&!p.analysis&&!p.local)entries.push({id:p.id,name:p.name,source:'OnSite',kind:'builtIn',panel:p,color:p.style.color0});
 }
 return entries;
}
function studyButton(text,title,click){
 const button=document.createElement('button');
 button.textContent=text;button.title=title;button.setAttribute('aria-label',title);
 button.onclick=()=>{click();updateLibrary()};
 return button;
}
function updateLibrary(){
 const query=libraryQuery.value.trim().toLowerCase();
 const group=$('indicatorGroup');group.hidden=studyCategory!=='strategy';
 const entries=studyList().filter(item=>studySources[item.pine?'site':sourceFor(item.kind)]&&(item.name+' '+item.source+' '+(item.def?.Group??'')).toLowerCase().includes(query));
 const matches=(item,id)=>id==='all'||(id==='builtIn'&&(item.kind==='pine'||item.pine))||(id==='strategy'&&item.kind==='catalog')||item.kind===id||(id==='favorites'&&favoriteStudies.has(item.id));
 for(const button of libraryNav.querySelectorAll('button')){
  const id=button.dataset.category;
  button.hidden=sourceSection(id)&&!studySources[sourceFor(id)];
  button.setAttribute('aria-pressed',String(studyCategory===id));
  button.lastElementChild.textContent=entries.filter(item=>matches(item,id)).length;
 }
 const list=$('studyList');list.replaceChildren();
 const visible=entries.filter(item=>matches(item,studyCategory)&&(group.hidden||!group.value||item.def?.Group===group.value));
 if(studyCategory==='all')visible.sort((a,b)=>Number(a.kind==='catalog')-Number(b.kind==='catalog'));
 for(const item of visible){
  const row=document.createElement('div');row.className='studyEntry';
  const fav=favoriteStudies.has(item.id);
  const star=studyButton(fav?'★':'☆',item.name+(fav?' favorilerden çıkar':' favorilere ekle'),()=>{
   if(fav)favoriteStudies.delete(item.id);else favoriteStudies.add(item.id);
   try{localStorage.setItem(favoriteStudyKey,JSON.stringify([...favoriteStudies]))}catch{}
  });
  star.className='studyStar';star.setAttribute('aria-pressed',String(fav));
  const name=document.createElement('strong'),source=document.createElement('small');
  name.textContent=item.name;name.style.setProperty('--study',item.color);source.textContent=item.source;
  name.title=item.name;source.title=item.source;
  if(item.kind==='pine'){
   const button=studyButton('Editörü aç','Pine Script v5/v6',openPineEditor);
   button.className='studyParameters';row.append(star,name,source,button);list.append(row);continue;
  }
  if(item.kind==='catalog'){
   const button=studyButton('+ Ekle',item.name+' parametrelerini seç',()=>selectIndicator(item.def));
   button.className='studyParameters';
   row.append(star,name,source,button);list.append(row);continue;
  }
  if(item.kind==='added'){
   name.classList.add('indicatorEdit');name.tabIndex=0;name.title=item.name+' · Parametreleri düzenle';
   name.onclick=()=>editIndicator(item);
   name.onkeydown=e=>{if(e.key==='Enter')name.click()};
   const active=item.panel.enabled&&!item.panel.style.hidden;
   const bottom=studyButton(active?'✓ Alt panel':'+ Alt panel',item.name+' alt panel',()=>showIndicatorPanel(item,!active));
   const links=[...placements.values()].filter(copy=>copy.item===item);
   const locations=[];
   if(panelChecks.has(item.panel))locations.push('Alt panel'+(active?'':' (gizli)'));
   for(const copy of links)locations.push(panelTitle(copy.target)+(copy.hidden||!copy.series.length?' (gizli)':''));
   source.textContent=source.title=locations.join(', ');
   const price=priceButton(item);
   bottom.setAttribute('aria-pressed',String(active));
   const remove=studyButton('×',item.name+' kaldır',()=>removeIndicator(item));
   row.append(remove,name,source,bottom,price);list.append(row);continue;
  }
  if(item.kind==='localStrategies'){
   const button=studyButton('Parametreler',item.name+' parametreleri',()=>{
    library.close();openStrategyDialog(analysis.indicators.size?panelById.pane14:standaloneControls);
   });
   button.className='studyParameters';
   button.disabled=!analysis.canRun||busy;
   row.append(star,name,source,button);list.append(row);continue;
  }
  const p=item.panel,active=p.enabled&&!p.style.hidden&&!p.style['hidden'+item.index];
  const panelButton=studyButton(active?'✓ Alt panel':'+ Alt panel',item.name+(active?' alt panelde gizle':' alt panelde göster'),()=>{
   if(item.kind==='strategy')setOriginal(item,!active);
   else{
    $(p.id).checked=!active;
    if(p.enabled&&p.style.hidden)applyPreference(p.id,true);else change(p.id,!active);
   }
   updateLayoutStatus();
  });
  panelButton.setAttribute('aria-pressed',String(active));
  row.append(star,name,source,panelButton);
  if(item.kind==='strategy')row.append(priceButton(item));
  list.append(row);
 }
 $('libraryEmpty').hidden=!!list.childElementCount;
 $('libraryEmpty').textContent=!studySources.local&&!studySources.site?'Listelemek için Bizim veya OnSite seçin.':query?'“'+query+'” için sonuç bulunamadı.':
  studyCategory==='favorites'?'Favorilere eklemek için göstergenin yanındaki yıldızı seç.':studyCategory==='added'?'Katalogdan bir gösterge ekleyin.':studyCategory==='siteStrategies'?'Henüz OnSite stratejisi eklenmedi.':'Bu grafikte aktif strateji verisi bulunamadı.';
}
for(const [id,title] of Object.entries(groupTitles)){
 const count=indicatorCatalog.filter(def=>def.Group===id).length;
 $('indicatorGroup').add(new Option(title+' ('+count+')',id));
}
$('indicatorGroup').onchange=updateLibrary;
libraryQuery.oninput=updateLibrary;
$('openLibrary').onclick=()=>{
 libraryQuery.value='';updateLibrary();library.showModal();libraryQuery.focus();
};
$('closeLibrary').onclick=()=>library.close();
library.onclick=e=>{
 if(e.target!==library)return;
 const r=library.getBoundingClientRect();
 if(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)library.close();
};
$('replayStart').onchange=e=>{
 $('replayDate').hidden=e.target.value!=='date';
};
// Each number is the number of cells in one row or column of the preview.
function layoutChoice(vertical,counts){
 const n=counts.length;
 let path='';
 for(let i=0;i<n;i++){
  const x=1+20*i/n,y=1+18*i/n;
  if(i)path+=vertical?'M'+x+' 1V19':'M1 '+y+'H21';
  for(let j=1;j<counts[i];j++){
   path+=vertical?'M'+x+' '+(1+18*j/counts[i])+'h'+20/n:
    'M'+(1+20*j/counts[i])+' '+y+'v'+18/n;
  }
 }
 const button=document.createElement('button');
 const title=counts.reduce((a,b)=>a+b,0)===1?'Tek grafik':
  (vertical?'Sütunlar':'Satırlar')+' · '+counts.join(' + ');
 button.title=title;button.setAttribute('aria-label',title);
 button.setAttribute('aria-pressed','false');
 button.innerHTML='<svg viewBox="0 0 22 20" aria-hidden="true"><rect x="1" y="1" width="20" height="18" rx="2"/><path d="'+path+'"/></svg>';
 button.onclick=()=>{
  $('layoutRows').querySelector('[aria-pressed=true]')?.setAttribute('aria-pressed','false');
  button.setAttribute('aria-pressed','true');
  $('openLayout').replaceChildren(button.firstElementChild.cloneNode(true));
  $('openLayout').title='Yerleşim · '+title;
  if(loaded)updateLayoutStatus();
  if($('layoutMenu').matches(':popover-open'))$('layoutMenu').hidePopover();
 };
 return button;
}
const cols=(...sizes)=>layoutChoice(true,sizes),rows=(...sizes)=>layoutChoice(false,sizes);
const grid=(width,height)=>rows(...Array(height).fill(width));
for(const [count,choices] of [
 [1,[grid(1,1)]],
 [2,[grid(2,1),grid(1,2)]],
 [3,[grid(3,1),grid(1,3),cols(1,2),cols(2,1),rows(2,1),rows(1,2)]],
 [4,[grid(2,2),grid(1,4),grid(4,1),cols(1,3),cols(3,1),rows(1,3),rows(3,1),cols(1,1,2),cols(2,1,1),rows(2,1,1)]],
 [5,[rows(1,4),grid(5,1),grid(1,5),cols(1,4),cols(4,1),rows(2,3),rows(3,2),rows(4,1),cols(1,2,2),cols(2,2,1)]],
 [6,[grid(3,2),grid(6,1),grid(1,6),grid(2,3),rows(2,4),rows(4,2)]],
 [7,[rows(4,3),grid(7,1),cols(3,4)]],
 [8,[grid(4,2),grid(2,4),grid(8,1),grid(1,8)]],
 [9,[grid(3,3),rows(5,4),grid(9,1),grid(1,9)]],
 [10,[grid(5,2),grid(10,1),grid(1,10)]],
 [12,[grid(6,2),grid(3,4),grid(12,1)]],
 [14,[grid(7,2)]],
 [16,[grid(8,2),grid(4,4)]]
]){
 const row=document.createElement('div'),group=document.createElement('div');
 row.className='layoutRow';group.className='layoutChoices';
 group.setAttribute('role','group');group.setAttribute('aria-label',count+' grafik');
 group.append(...choices);row.append(String(count),group);$('layoutRows').append(row);
}
$('layoutRows').querySelector('button').click();
function setLayoutName(name){
 $('activeLayoutName').textContent=name;
 $('currentLayoutName').textContent=name;
 $('openLayouts').setAttribute('aria-label',name+' · Yerleşimleri yönet');
}
setLayoutName($('activeLayoutName').textContent);
const layoutKey=playlist?'algotrade-replay-v1':confirmed?'algotrade-confirmed-v1':zz?'algotrade-zigzag-v1':signalChildren.length?'algotrade-multiple-v1':analysisMode?'algotrade-analysis-v1':'pylight-layout-v1',layoutName=$('activeLayoutName');
const splits=[...$('layoutRows').querySelectorAll('button')];
const syncOptions=[...$('layoutMenu').querySelectorAll('input')];
let savedState='',layoutReady=false;
const drawingChanges=new Map();
function layoutState(){
 const weights=(maximized?.weights??c.panes().map(p=>p.getStretchFactor())).filter((_,i)=>i!==returnPane?.index);
 const sum=weights.reduce((a,b)=>a+b,0);
 return JSON.stringify({sym,tf,prefs,styles,confirmedPalette:confirmed?2:undefined,deltaLast:confirmed||undefined,panelLayout,folded:document.body.classList.contains('studiesFolded'),
  ohlc:$('showOhlc').checked,infoView:$('infoView').value,paneOrder:paneOrder.filter(id=>id!=='intervalReturn'),weights:weights.map(w=>Math.round(w/sum*10000)),
  split:splits.findIndex(b=>b.getAttribute('aria-pressed')==='true'),
  sync:syncOptions.map(b=>b.checked),auto:$('autoLayout').checked});
}
function updateLayoutStatus(){
 if(!layoutReady||!loaded)return;
 const dirty=drawingChanges.size>0||layoutState()!==savedState;
 layoutName.classList.toggle('dirty',dirty);
 layoutName.title=layoutName.textContent+(dirty?' · Kaydedilmemiş değişiklikler · Kaydet (Ctrl+S)':' · Yerleşimi kaydet');
 $('saveLayout').disabled=!dirty;
 if(dirty&&$('autoLayout').checked)saveLayout();
}
function saveLayout(){
 if(!loaded||!layoutReady)return;
 const state=layoutState();
 try{localStorage.setItem(layoutKey,state)}
 catch{
  $('autoLayout').checked=false;
  alert('Yerleşim kaydedilemedi. Tarayıcı depolama iznini kontrol edin.');return;
 }
 drawingChanges.clear();savedState=state;updateLayoutStatus();
 if($('savedLayouts').matches(':popover-open'))$('savedLayouts').hidePopover();
}
layoutName.onclick=$('saveLayout').onclick=saveLayout;
$('autoLayout').onchange=saveLayout;
$('layoutMenu').addEventListener('change',updateLayoutStatus);
window.addEventListener('pointerup',()=>requestAnimationFrame(updateLayoutStatus));
window.addEventListener('keydown',e=>{
 if((e.ctrlKey||e.metaKey)&&!e.altKey&&!e.shiftKey&&e.code==='KeyS'&&!library.open&&!search.open){
  e.preventDefault();e.stopImmediatePropagation();saveLayout();
 }
},true);
function upgradeConfirmedPanels(stored){
 // Önceki ortak PnL panelinin kimliği gerçek hesapta kalır.
 for(const [actual,virtual] of Object.entries(virtualPnlPanels)){
  const id='pane'+actual,virtualId='pane'+virtual;
  if(virtualId in stored.prefs)continue;
  if(id in stored.prefs)stored.prefs[virtualId]=stored.prefs[id];
  const old=stored.styles?.[id];
  if(old){
   const {color0,color1,...shared}=old;
   stored.styles[virtualId]={...shared,color0};
   stored.styles[id]={...shared,color0:color1};
  }
  const index=stored.paneOrder?.indexOf(id)??-1;
  if(index>=0&&!stored.paneOrder.includes(virtualId))stored.paneOrder.splice(index,0,virtualId);
 }
 if(Array.isArray(stored.paneOrder)&&!stored.deltaLast){
  stored.paneOrder=stored.paneOrder.filter(id=>id!=='pane19');
  stored.paneOrder.push('pane19');
 }
}
function restoreLayout(){
 let stored;
 try{stored=JSON.parse(localStorage.getItem(layoutKey))}catch{}
 if(!stored?.prefs||!available.get(stored.sym)?.includes(stored.tf))return;

 if(confirmed)upgradeConfirmedPanels(stored);
 if(!catalog[0].defaultPeriod){sym=stored.sym;tf=stored.tf}
 setStudyFold(stored.folded===true);
 if(['inline','below','vertical','beside'].includes(stored.infoView))$('infoView').value=stored.infoView;
 showPriceTable(stored.infoView?stored.ohlc!==false:true);
 // Eski getiri panellerindeki ikinci seri özsermayeydi.
 const oldEquity=id=>confirmed&&stored.styles?.[id]?.showEquity!==undefined;
 for(const id of Object.keys(styles)){
  if(oldEquity(id))continue;
  const saved=stored.styles?.[id];
  if(!saved||(panelById[id]?.strategy||panelById[id]?.signals)&&saved.source!==studyDefaults[id].source)continue;
  for(const [key,value] of Object.entries(studyDefaults[id])){
   if(confirmed&&panelById[id]?.positionSignal&&key==='color0'){
    const tint=id==='pane4'&&saved.color1?saved.color1:saved.color0;
    const oldDefault=id==='pane4'?'#ffbe5b':'#ffffff';
    if(/^#[0-9a-f]{6}$/i.test(tint)&&(stored.confirmedPalette===2||tint.toLowerCase()!==oldDefault))styles[id].color0=tint;
    continue;
   }
   const panel=panelById[id];
   if(confirmed&&(panel?.splitPnl||panel?.lines[0]?.[0]==='Sanal')){
    if(key==='width'&&saved.width0===4&&saved.width===2)continue;
    if(stored.confirmedPalette!==2&&(key==='color0'||key==='color1')){
     const actual=key==='color1'||Number(id.slice(4)) in virtualPnlPanels;
     const defaults=actual
      ?['#f48fb1','#28c85a','#00ff00','#36e3bb','#c19aff']
      :['#9aafc5','#f1f5f9','#f23645','#ffbe5b','#ffd54a','#dc4646','#ff0000'];
     if(defaults.includes(String(saved[key]).toLowerCase()))continue;
    }
   }
   if(key.startsWith('method')&&['EMA','SMA','WMA'].includes(saved[key]))styles[id][key]=saved[key];
   if(typeof value==='boolean'&&typeof saved[key]==='boolean')styles[id][key]=saved[key];
   if(typeof value==='string'&&/^#[0-9a-f]{6}$/i.test(saved[key]))styles[id][key]=saved[key];
   if(typeof value==='number'&&Number.isInteger(saved[key])){
    const [min,max]={width:[1,4],height:[5,80],period:[1,10000]}[key.replace(/\d+$/,'')];
    styles[id][key]=clamp(saved[key],min,max);
   }
  }
  applyStudyStyle(id);
 }
 if(Array.isArray(stored.paneOrder)&&stored.paneOrder.length===paneOrder.length&&paneOrder.every(id=>stored.paneOrder.includes(id))){
  paneOrder=stored.paneOrder.slice();arrangePanes();
 }
 for(const [id,value] of Object.entries(prefs)){
  if(panelById[id]&&JSON.stringify(stored.panelLayout)!==JSON.stringify(panelLayout))continue;
  if(oldEquity(id))continue;
  const saved=stored.prefs[id];
  if(typeof value==='boolean'&&typeof saved==='boolean'&&value!==saved)applyPreference(id,saved);
 }
 if(Number.isFinite(stored.prefs.baseLevel))prefs.baseLevel=stored.prefs.baseLevel;
 if(chartKinds.some(k=>k?.[0]===stored.prefs.kind)&&stored.prefs.kind!==prefs.kind)
  applyPreference('kind',stored.prefs.kind);
 if(Number.isFinite(stored.prefs.brickSize)&&stored.prefs.brickSize>0)prefs.brickSize=stored.prefs.brickSize;
 if(JSON.stringify(stored.panelLayout)===JSON.stringify(panelLayout)&&Array.isArray(stored.weights)&&stored.weights.length===c.panes().length&&stored.weights.every(w=>Number.isFinite(w)&&w>0))
  c.panes().forEach((p,i)=>p.setStretchFactor(stored.weights[i]));
 splits[stored.split]?.click();
 syncOptions.forEach((b,i)=>{if(typeof stored.sync?.[i]==='boolean')b.checked=stored.sync[i]});
 $('autoLayout').checked=stored.auto===true;
}
$('savedLayouts').addEventListener('beforetoggle',()=>{
 $('layoutCaption').textContent=sym+', '+$('period').querySelector('.on')?.textContent;
});
for(const button of $('profileMenu').querySelectorAll('[data-icon]')){
 button.insertAdjacentHTML('afterbegin','<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+button.dataset.icon+'"/></svg>');
}
$('profileSearch').onclick=()=>{$('profileMenu').hidePopover();openSearch()};
$('profileSettings').onclick=()=>{$('profileMenu').hidePopover();$('settings').showPopover()};
$('profileFull').onclick=()=>{$('profileMenu').hidePopover();$('full').click()};
$('profileDraw').onclick=()=>{
 const hidden=document.body.classList.toggle('hideDrawTools');
 $('profileDraw').setAttribute('aria-pressed',String(!hidden));
};
if(confirmed)$('viewerButton').setAttribute('popovertarget','confirmedViewerMenu');
const menuAnchors=new Map();
function placeMenu(menu){
 if(!menu.matches(':popover-open'))return;
 const rect=menuAnchors.get(menu).getBoundingClientRect();
 const gap=6,top=rect.bottom+gap;
 menu.style.maxWidth=(document.documentElement.clientWidth-2*gap)+'px';
 menu.style.maxHeight='min(70vh, '+Math.max(0,innerHeight-top-gap)+'px)';
 const rightLimit=document.documentElement.clientWidth-menu.offsetWidth-gap;
 menu.style.left=Math.max(gap,Math.min(rect.left,rightLimit))+'px';
 menu.style.top=top+'px';
}
function placeMenus(){
 menuAnchors.forEach((button,menu)=>placeMenu(menu));
}
// Measure each popover when it becomes visible, after the period buttons have loaded.
const menuObserver=new ResizeObserver(entries=>{
 for(const entry of entries)placeMenu(entry.target);
});
for(const button of document.querySelectorAll('[popovertarget]:not([popovertarget="replay"]):not(.leftTools button)')){
 const menu=$(button.getAttribute('popovertarget'));
 if(!menu||menu===$('profileMenu')||menu===$('watchMenu'))continue;
 menuAnchors.set(menu,button);
 menuObserver.observe(menu);
 menu.addEventListener('toggle',()=>placeMenu(menu));
}
window.addEventListener('resize',placeMenus);
document.querySelector('header').addEventListener('scroll',placeMenus);
let noticeTimer;
// Sekme kapanınca ya da seri değişince bekleyen komut başka veriye uygulanmaz.
const chartSession=document.querySelector('meta[name="chart-session"]')?.content;
if(chartSession){
 window.algoTradeBridge=Object.freeze({
  run(scriptId,args={}){
   return new Promise((resolve,reject)=>{
    if(!loaded||busy||!N||data!==sourceData)throw new Error('Önce OHLC grafiğini açın.');
    const active=data,requestId=crypto.randomUUID();
    const request=JSON.stringify({version:1,operation:'runChart',requestId,scriptId,args});
    const socket=new WebSocket('ws://'+location.host+'/bridge/chart',chartSession);
    socket.onopen=()=>socket.send(request);
    socket.onclose=()=>reject(new Error('Grafik bağlantısı kapandı.'));
    socket.onerror=()=>reject(new Error('Grafik bağlantısı kurulamadı.'));
    socket.onmessage=event=>{
     try{
      const msg=JSON.parse(event.data);
      if(msg.requestId!==requestId||!loaded||busy||active!==data)throw new Error('Grafik oturumu değişti.');
      if(!msg.command){
       socket.close();
       if(msg.success)resolve(msg.result);else reject(new Error(msg.error));
      }else{
       let result;
       if(msg.command==='getCloses'){
        const {first,count}=msg.args;
        if(!Number.isInteger(first)||!Number.isInteger(count)||count<1||count>1024||first<0||first+count>N)
         throw new Error('Geçersiz kapanış aralığı.');
        result=Array.from({length:count},(_,i)=>val(4,first+i));
       }else if(msg.command==='clearOverlay'){
        clearCsxOverlay();
       }else if(msg.command==='setOverlay'){
        const {first,label,values,marker,text}=msg.args;
        if(!Number.isInteger(first)||first<0||!Array.isArray(values)||!values.length||values.length>1024||
           !values.every(Number.isFinite)||first+values.length>N||!Number.isInteger(marker)||marker<first||
           marker>=first+values.length||typeof label!=='string'||typeof text!=='string'||label.length>48||text.length>48)
         throw new Error('Geçersiz grafik serisi.');
        clearCsxOverlay();
        const line=c.addSeries(L.LineSeries,{title:label,color:'#f9b348',lineWidth:2,priceLineVisible:false});
        csxOverlay={source:data,first,values,marker,text,line,markers:L.createSeriesMarkers(line,[])};
        updateCsxOverlay();
       }else if(msg.command==='setVisibleRange'){
        const {first,last}=msg.args;
        if(!Number.isInteger(first)||!Number.isInteger(last)||first<0||first>last||last>=N)
         throw new Error('Geçersiz bar aralığı.');
        render(first,last+1);
       }else if(msg.command!=='getSelection')throw new Error('Bilinmeyen grafik komutu.');
       result??={symbol:sym,period:tf,count:N,first:viewStart,last:viewEnd-1};
       socket.send(JSON.stringify({requestId,number:msg.number,success:true,result}));
      }
     }catch(error){socket.close();reject(error);}
    };
   });
  }
 });
 const scripts=document.createElement('select');
 scripts.title='Kayıtlı grafik betiğini çalıştır';
 scripts.setAttribute('aria-label',scripts.title);
 scripts.add(new Option('CSX',''));
 for(const id of JSON.parse($('chartBridgeIds').textContent))scripts.add(new Option(id,id));
 scripts.onchange=async()=>{
  const id=scripts.value;
  if(!id)return;
  scripts.disabled=true;
  try{
   await window.algoTradeBridge.run(id);
   downloadNotice(id+' tamamlandı.');
  }catch(error){downloadNotice(error.message);}
  finally{scripts.selectedIndex=0;scripts.disabled=false;}
 };
 $('quickView').previousElementSibling.before(scripts);
}
function downloadNotice(text,delay=4000){
 const note=$('downloadNote');
 clearTimeout(noticeTimer);note.textContent=text;note.hidden=false;
 if(delay)noticeTimer=setTimeout(()=>note.hidden=true,delay);
}
function downloadBlob(blob,name){
 const link=document.createElement('a');
 link.href=URL.createObjectURL(blob);link.download=name;
 document.body.append(link);link.click();link.remove();
 setTimeout(()=>URL.revokeObjectURL(link.href),60000);
}
function chartPng(){
 const plot=c.takeScreenshot(false,false);
 const canvas=document.createElement('canvas'),scale=plot.width/h.wrapper.clientWidth||1;
 const head=Math.round(34*scale);
 canvas.width=plot.width;canvas.height=plot.height+head;
 const ctx=canvas.getContext('2d');
 ctx.fillStyle='#0c1420';ctx.fillRect(0,0,canvas.width,canvas.height);
 ctx.drawImage(plot,0,head);
 ctx.scale(scale,scale);ctx.fillStyle='#d8e6f7';ctx.font='600 14px Segoe UI';
 ctx.fillText([sym,$('period').querySelector('.on').title,$('kind').title,textTime(viewStart)+' – '+textTime(viewEnd-1)].join('   ·   '),12,22,canvas.width/scale-24);
 return new Promise((resolve,reject)=>canvas.toBlob(blob=>blob?resolve(blob):reject(Error('PNG oluşturulamadı.')),'image/png'));
}
async function screenshot(action){
 if(!loaded||busy)return;
 if($('shotMenu').matches(':popover-open'))$('shotMenu').hidePopover();
 const name=sym+'-'+tf+'.png';
 try{
  const png=chartPng();
  if(action==='save'){downloadBlob(await png,name);return}
  if(action==='open'){
   const tab=window.open('about:blank','_blank');
   if(!tab)throw Error('Tarayıcı yeni sekmeyi engelledi.');
   tab.opener=null;
   const url=URL.createObjectURL(await png);
   tab.location.replace(url);setTimeout(()=>URL.revokeObjectURL(url),60000);
   return;
  }
  if(action==='link'){
   const url=URL.createObjectURL(await png);
   try{await navigator.clipboard.writeText(url)}
   catch(err){URL.revokeObjectURL(url);throw err}
   downloadNotice('Yerel bağlantı kopyalandı. Aynı tarayıcıda, bu sayfa kapanana veya yenilenene kadar geçerli.',6500);
   return;
  }
  await navigator.clipboard.write([new ClipboardItem({'image/png':png})]);
  if(action==='share'){
   downloadNotice('Görsel kopyalandı. X ekranında Ctrl+V ile yapıştırabilirsin.',7000);
   const tab=window.open('https://x.com/intent/post','_blank');
   if(tab)tab.opener=null;
   else downloadNotice('Görsel kopyalandı. Tarayıcı X sekmesini engelledi.');
  }else downloadNotice('Görüntü kopyalandı.');
 }catch(err){downloadNotice('Görüntü işlemi tamamlanamadı. '+err.message)}
}
$('shotMenu').onclick=e=>{
 const button=e.target.closest('[data-shot]');
 if(button)screenshot(button.dataset.shot);
};
window.addEventListener('keydown',e=>{
 if(e.code!=='KeyS'||e.repeat||document.querySelector('dialog[open]')||e.target.closest('input,textarea,[contenteditable]'))return;
 const action=e.altKey?(e.ctrlKey?'save':'link'):e.ctrlKey&&e.shiftKey?'copy':null;
 if(action){e.preventDefault();e.stopImmediatePropagation();screenshot(action)}
},true);
let pickingCsv=false,csvInterval=null,exporting=false;
const pickMarks=[
 {line:$('pickLineStart'),button:$('pickStart'),name:'Başlangıç',index:null},
 {line:$('pickLineEnd'),button:$('pickEnd'),name:'Bitiş',index:null}
];
let pickFrame=0,pickDrag=null;
// CSV seçimi ile aynı sürüklenebilir sınırlar, ayrı bir hızlı analiz oturumu.
const intervalLayer=$('pickLayer'),intervalCursor=$('intervalCursor');
let copyingBars=false,singleCopy=true,selectedCopyBar=null;
let intervalOpen=false,choosing=-1,intervalExtremes=[],intervalDirty=false;
let intervalValues=null,returnPane=null;
const intervalTip=$('intervalTip'),intervalReference=$('intervalReference');
const intervalSigned=v=>(v>0?'+':'')+fmt.format(v);
function intervalPercent(value){
 const base=intervalValues?.start;
 return base?intervalSigned(100*(value-base)/base)+'%':'—';
}
let activeBound=0;
function labelSelection(index=pickMarks[activeBound].index??pickMarks[1-activeBound].index){
 if(loaded&&N)label(lastVisible,index);
}
function shiftInterval(which,sign){
 const m=pickMarks[which],stepInput=$('intervalStep');
 if(!intervalOpen||busy||m.index==null||!stepInput.reportValidity())return;
 const next=clamp(m.index+sign*stepInput.valueAsNumber,0,N-1);
 activeBound=which;
 m.index=intervalIndex(which,next);
 chooseInterval(-1);
 if(m.index<viewStart||m.index>=viewEnd)go(m.index);
 refreshInterval();
}
const intervalArrows=$('intervalBounds').querySelectorAll('[data-shift]');
for(const button of intervalArrows)button.onclick=()=>shiftInterval(+button.dataset.bound,+button.dataset.shift);
$('intervalStep').onkeydown=e=>e.stopPropagation();
$('intervalOptions').onchange=()=>{
 $('intervalPercents').disabled=!$('intervalPeaks').checked;
 intervalTip.hidden=true;
 intervalDirty=true;
};
function intervalBar(bar){
 if(!intervalValues||!bar)return;
 const {first,last}=intervalValues;
 const a=data.sourceIndices?.[bar.start]??bar.start;
 const b=data.sourceIndices?.[bar.end-1]??bar.end-1;
 if(a>last||b<first)return;
 const index=Math.min(b,last);
 return {index,close:sourceData[4*(sourceData.length/6)+index]/100};
}
// Yüzde sıfırı ilk kapanışa bağlanır. Fiyat ölçeğine ek seri veya eksen eklenmez.
function drawIntervalOverlay(target,pane){
 if(!$('intervalOverlay').checked||pane.paneIndex()!==priceIndex||!intervalValues?.start)return;
 const range=ts.getVisibleLogicalRange();
 if(!range||!buckets.length)return;
 const series=alternate||h.series;
 const zero=series.priceToCoordinate(intervalValues.start);
 if(zero==null)return;
 const first=Math.max(0,Math.floor(range.from)-1),last=Math.min(buckets.length-1,Math.ceil(range.to)+1);
 target.useMediaCoordinateSpace(({context:ctx,mediaSize})=>{
  ctx.save();
  ctx.lineJoin='round';ctx.lineCap='round';
  ctx.beginPath();
  let end=null;
  for(let i=first;i<=last;i++){
   const item=intervalBar(buckets[i]);
   if(!item)continue;
   const x=ts.logicalToCoordinate(i),y=series.priceToCoordinate(item.close);
   if(x==null||y==null)continue;
   if(end)ctx.lineTo(x,y);else ctx.moveTo(x,y);
   end={x,y,...item};
  }
  if(end){
   ctx.strokeStyle='#081420aa';ctx.lineWidth=4;ctx.stroke();
   const split=Math.max(0,Math.min(mediaSize.height,Math.round(zero)));
   ctx.lineWidth=2;
   for(const [top,height,color] of [[0,split,'#35edba'],[split,mediaSize.height-split,'#ff647e']]){
    if(height<=0)continue;
    const region=new Path2D();
    region.rect(0,top,mediaSize.width,height);
    ctx.save();ctx.clip(region);ctx.strokeStyle=color;ctx.stroke();ctx.restore();
   }
   if(end.index===intervalValues.last&&end.x>=0&&end.x<=mediaSize.width&&end.y>=0&&end.y<=mediaSize.height){
    const color=end.close>=intervalValues.start?'#35edba':'#ff8096';
    ctx.beginPath();ctx.arc(end.x,end.y,3.5,0,2*Math.PI);ctx.fillStyle=color;ctx.fill();
    if(!$('intervalCandles').checked){
     const text=intervalPercent(end.close);
     ctx.font='600 12px "Segoe UI"';ctx.textBaseline='middle';
     const width=ctx.measureText(text).width+12;
     const x=end.x+width+10<mediaSize.width?end.x+9:end.x-width-9;
     const y=clamp(end.y,12,mediaSize.height-12);
     ctx.fillStyle='#0a1527';ctx.fillRect(x,y-10,width,20);
     ctx.fillStyle=color;ctx.fillText(text,x+6,y);
    }
   }
  }
  ctx.restore();
 });
}
// Gruplu mumlarda imleç ve yüzde paneliyle aynı kapanışı kullan.
function drawBarChanges(target,pane){
 if(!$('intervalCandles').checked||pane.paneIndex()!==priceIndex||!intervalValues?.start)return;
 const range=ts.getVisibleLogicalRange();
 if(!range||!buckets.length)return;
 const first=Math.max(0,Math.floor(range.from)),last=Math.min(buckets.length-1,Math.ceil(range.to));
 const series=alternate||h.series,spacing=ts.width()/(range.to-range.from+1);
 // Başlangıca sabitlenen aralık, yakınlaştıkça ara mumları da gösterir.
 const stride=2**Math.max(0,Math.ceil(Math.log2(64/spacing)));
 const {first:start,last:end}=intervalValues;
 const highIndex=$('intervalPeaks').checked?intervalValues.high:-1;
 target.useMediaCoordinateSpace(({context:ctx,mediaSize})=>{
  ctx.save();
  ctx.font='600 11px "Segoe UI"';
  ctx.textAlign='center';
  ctx.textBaseline='middle';
  const labels=[];
  for(let i=first;i<=last;i++){
   const bar=buckets[i],item=intervalBar(bar);
   if(!item)continue;
   const raw=data.sourceIndices?.[bar.start]??bar.start;
   const boundary=raw<=start||item.index===end;
   if(!boundary&&Math.floor((bar.start-pickMarks[0].index)/step)%stride!==0)continue;
   const x=ts.logicalToCoordinate(i);
   const high=prefs.kind==='ha'?haBars[i].high:bar.high;
   const y=series.priceToCoordinate(high);
   if(x==null||x<0||x>mediaSize.width||y==null||y<0||y>mediaSize.height)continue;
   const value=intervalPercent(item.close),width=ctx.measureText(value).width+8;
   const peak=highIndex>=raw&&highIndex<=item.index;
   const center=clamp(x,width/2,mediaSize.width-width/2);
   const left=center-width/2,right=left+width;
   const previous=labels.at(-1);
   if(previous&&left<previous.right+12){
    if(!boundary)continue;
    if(previous.boundary&&left<previous.right+2)continue;
    if(!previous.boundary)labels.pop();
   }
   labels.push({left,right,center,width,boundary,value,close:item.close,y:Math.max(9,y-(peak?33:13))});
  }
  for(const label of labels){
   ctx.fillStyle='#0b1422e6';
   ctx.fillRect(label.left,label.y-8,label.width,16);
   ctx.fillStyle=label.close>intervalValues.start?'#48e5b2':label.close<intervalValues.start?'#ff8395':'#e0e7f2';
   ctx.fillText(label.value,label.center,label.y);
  }
  ctx.restore();
 });
}
let originalIntervalMargins=null;
function repaintBarChanges(){
 const scale=h.series.priceScale();
 if(intervalValues&&$('intervalCandles').checked){
  if(!originalIntervalMargins&&scale.options().autoScale){
   originalIntervalMargins={...scale.options().scaleMargins};
   const height=c.panes()[priceIndex]?.getHeight()||480;
   const top=Math.max(originalIntervalMargins.top,Math.min(.38,124/height));
   scale.applyOptions({scaleMargins:{...originalIntervalMargins,top}});
  }
 }else if(originalIntervalMargins){
  scale.applyOptions({scaleMargins:originalIntervalMargins});
  originalIntervalMargins=null;
 }
 for(const primitive of dividerPanes.values())primitive.redraw?.();
}
function plotInterval(p){
 const points=[],base=intervalValues?.start;
 if(base)for(const bar of buckets){
  const item=intervalBar(bar);
  if(item)points.push({time:bar.time,value:100*(item.close-base)/base});
 }
 p.series[0].setData(points);
}
function syncIntervalGraph(){
 const show=intervalOpen&&!!intervalValues&&$('intervalGraph').checked;
 if(show===!!returnPane){
  if(show)plotInterval(returnPane);
  return;
 }
 // Panel dizilimi yeniden kurulurken OHLC büyütmesini ve önceki düzeni koru.
 const focused=maximized?.index===priceIndex?maximized:null;
 const previous=new Map(focused?activeOrder().map((id,i)=>[id,focused.weights[i]]):[]);
 if(focused)restorePanes();
 if(show){
  const id='intervalReturn',tag=document.createElement('div');
  tag.className='readout';tag.textContent='Aralık değişimi %';div.append(tag);
  returnPane={id,tag,enabled:true,temporary:true,name:'Aralık değişimi %',series:[]};
  panels.push(returnPane);panelById[id]=returnPane;
  paneOrder.splice(paneOrder.indexOf('price')+1,0,id);
  configurePanels();
 }else{
  const {id,tag}=returnPane;
  returnPane.enabled=false;
  configurePanels();
  panels.splice(panels.indexOf(returnPane),1);
  paneOrder.splice(paneOrder.indexOf(id),1);
  delete panelById[id];tag.remove();returnPane=null;
 }
 if(focused&&c.panes().length>1){
  togglePane(priceIndex);
  maximized.scrollTop=focused.scrollTop;
  maximized.weights=activeOrder().map((id,i)=>previous.get(id)??maximized.weights[i]);
 }
}
// İki fiyat noktası ana aralığın bar sınırlarını değiştirmez.
const pointOverlay=$('pointOverlay'),pointResult=$('pointResult');
let pointMeasure=null;
function resetPointMeasure(){
 pointMeasure=null;
 pointOverlay.hidden=pointResult.hidden=true;
}
$('pointReset').onclick=resetPointMeasure;
$('pointEnabled').onchange=()=>{
 $('pointArrow').disabled=!$('pointEnabled').checked;
 resetPointMeasure();
 intervalDirty=true;
};
function intervalPricePoint(e){
 if(!intervalOpen||!intervalValues||choosing>=0||pickDrag||!$('pointEnabled').checked||
    !loaded||busy||ruler||manager.tool()||manager.hoveredId()||!zoomLayer.hidden||
    (e.paneIndex??0)!==priceIndex||!e.point||e.logical==null)return null;
 const bar=buckets[Math.round(e.logical)];
 if(!intervalBar(bar))return null;
 const price=(alternate||h.series).coordinateToPrice(e.point.y);
 if(!Number.isFinite(price))return null;
 const index=clamp(bar.end-1,pickMarks[0].index,pickMarks[1].index);
 return {index,price:Number(price.toFixed(fmt.resolvedOptions().maximumFractionDigits))};
}
function updatePointResult(){
 const {a,b,done}=pointMeasure;
 const delta=b.price-a.price;
 const pct=a.price===0?'—':intervalSigned(delta/a.price*100)+'%';
 const color=delta>0?'#49e2b3':delta<0?'#ff8296':'#8ec9ff';
 pointOverlay.style.color=pointResult.style.color=color;
 pointResult.hidden=false;
 pointResult.querySelector('small').textContent=fmt.format(a.price)+' → '+fmt.format(b.price);
 pointResult.querySelector('b').textContent=intervalSigned(delta)+' · '+pct;
 $('pointBadge').textContent=pct;
 $('pointArc').setAttribute('stroke-dasharray',done?'none':'5 4');
}
function clickIntervalPoint(e){
 const point=intervalPricePoint(e);
 if(!point)return false;
 intervalTip.hidden=true;
 lastRulerClick=performance.now();
 if(!pointMeasure||pointMeasure.done){
  pointMeasure={a:point,b:point,done:false};
 }else{
  pointMeasure.b=point;
  pointMeasure.done=true;
 }
 updatePointResult();
 return true;
}
// Hızlı iki tıklamayı da ayrı ayrı al. Sürükleyerek kaydırma ölçüm başlatmaz.
let pointPress=null;
function pointMouseEvent(e){
 const pane=c.panes()[priceIndex]?.getHTMLElement()?.getBoundingClientRect();
 if(!pane||!e.target.closest('canvas'))return null;
 const x=e.clientX-pickPlotLeft(),y=e.clientY-pane.top;
 if(x<0||x>=ts.width()||y<0||y>=pane.height)return null;
 return {point:{x,y},paneIndex:priceIndex,logical:ts.coordinateToLogical(x)};
}
surface.addEventListener('mousedown',e=>{
 pointPress=null;
 if(e.button!==0||!intervalOpen||!intervalValues)return;
 const event=pointMouseEvent(e);
 if(event&&intervalPricePoint(event))pointPress={x:e.clientX,y:e.clientY};
},true);
window.addEventListener('mousemove',e=>{
 if(pointPress&&Math.hypot(e.clientX-pointPress.x,e.clientY-pointPress.y)>4)pointPress=null;
},true);
window.addEventListener('mouseup',e=>{
 const press=pointPress;
 pointPress=null;
 if(!press||e.button!==0||!surface.contains(e.target)||Math.hypot(e.clientX-press.x,e.clientY-press.y)>4)return;
 const event=pointMouseEvent(e);
 if(event)clickIntervalPoint(event);
},true);
window.addEventListener('blur',()=>{pointPress=null});
function previewIntervalPoint(e){
 if(!pointMeasure||pointMeasure.done)return false;
 const point=intervalPricePoint(e);
 if(point&&(point.price!==pointMeasure.b.price||point.index!==pointMeasure.b.index)){
  pointMeasure.b=point;updatePointResult();
 }
 return true;
}
function positionPointMeasure(rect,width,pane){
 if(!pointMeasure)return;
 const {a,b}=pointMeasure,series=alternate||h.series;
 const x1=pickX(a.index,width),x2=pickX(b.index,width);
 const y1=series.priceToCoordinate(a.price),y2=series.priceToCoordinate(b.price);
 pointOverlay.hidden=!pane?.height||x1==null||x2==null||y1==null||y2==null||
  x1<0||x1>width||x2<0||x2>width||y1<0||y2<0||y1>pane.height||y2>pane.height;
 if(pointOverlay.hidden)return;
 Object.assign(pointOverlay.style,{top:(pane.top-rect.top)+'px',width:width+'px',height:pane.height+'px'});
 const dx=x2-x1,dy=y2-y1,length=Math.hypot(dx,dy);
 const mx=(x1+x2)/2,my=(y1+y2)/2;
 // Kısa ve dikey ölçümlerde de yayı okunabilir tarafta tut.
 const vertical=Math.abs(dy)>Math.abs(dx);
 const side=vertical?(mx>width/2?-1:1):(my<100?1:-1);
 const bend=side*clamp(length*.3,38,155);
 const cx=mx+(vertical?bend:0),cy=my+(vertical?0:bend);
 const arc=$('pointArc'),arrow=$('pointArrow').checked&&length>10;
 arc.style.display=arrow?'':'none';
 if(arrow)arc.setAttribute('d','M'+x1+' '+y1+' Q'+cx+' '+cy+' '+x2+' '+y2);
 $('pointOrigin').setAttribute('cx',x1);$('pointOrigin').setAttribute('cy',y1);
 $('pointDestination').setAttribute('cx',x2);$('pointDestination').setAttribute('cy',y2);
 const badge=$('pointBadge');
 const bx=arrow?(mx+cx)/2:x2,by=arrow?(my+cy)/2:y2-22;
 badge.style.left=clamp(bx,45,width-45)+'px';badge.style.top=clamp(by,15,pane.height-15)+'px';
}
function showIntervalTip(event,i){
 if(previewIntervalPoint(event)){intervalTip.hidden=true;return}
 const item=intervalBar(buckets[i]);
 if(!item||!event.point||event.logical==null||!$('intervalHover').checked||choosing>=0||pickDrag){
  intervalTip.hidden=true;return;
 }
 const {start,first}=intervalValues,delta=item.close-start;
 const pane=c.panes()[event.paneIndex??priceIndex]?.getHTMLElement()?.getBoundingClientRect();
 if(!pane){intervalTip.hidden=true;return}
 const x=pickPlotLeft()+event.point.x,y=pane.top+event.point.y;
 intervalTip.innerHTML='<small>'+sourceStamp(item.index)+' · '+int(item.index-first+1)+' bar</small>'+
  '<div>Başlangıç<b>'+fmt.format(start)+'</b></div><div>Kapanış<b>'+fmt.format(item.close)+'</b></div>'+
  '<div>Değişim<b style="color:'+(delta<0?'#ff798d':'#39d9a6')+'">'+intervalSigned(delta)+' · '+intervalPercent(item.close)+'</b></div>';
 intervalTip.hidden=false;
 const w=intervalTip.offsetWidth,h=intervalTip.offsetHeight;
 intervalTip.style.left=Math.max(4,x+w+22>pane.right?x-w-14:x+14)+'px';
 intervalTip.style.top=clamp(y+15,4,innerHeight-h-6)+'px';
}
function positionIntervalReference(rect,width){
 const pane=c.panes()[priceIndex]?.getHTMLElement()?.getBoundingClientRect();
 const y=(alternate||h.series).priceToCoordinate(intervalValues.start);
 const a=clamp(pickX(pickMarks[0].index,width),0,width),b=clamp(pickX(pickMarks[1].index,width),0,width);
 intervalReference.hidden=!pane||y==null||y<0||y>pane.height||b<=a;
 if(!intervalReference.hidden)Object.assign(intervalReference.style,{left:a+'px',width:b-a+'px',top:(pane.top-rect.top+y)+'px'});
}
const autoCopyBar=$('autoCopyBar');
function autoCopyActive(){return copyingBars&&singleCopy&&autoCopyBar.checked}
autoCopyBar.onchange=()=>chooseInterval(pickMarks[0].index==null?0:-1);
function chooseInterval(index){
 resetPointMeasure();
 intervalTip.hidden=true;
 choosing=index;
 intervalLayer.classList.toggle('selectInterval',index>=0&&!autoCopyActive());
 intervalCursor.hidden=true;
 intervalCursor.style.color=index===0?'#26d79e':'#ff6279';
 if(index>=0){cancelZoom();dismissRuler();resetTool()}
 intervalDirty=true;
}
function clearIntervalSelection(select){
 activeBound=0;
 pickDrag=null;
 for(const m of pickMarks){m.index=null;m.line.hidden=true}
 for(const el of [$('intervalHigh'),$('intervalLow')])el.hidden=true;
 intervalExtremes=[];intervalValues=null;intervalReference.hidden=true;syncIntervalGraph();repaintBarChanges();
 $('intervalStats').replaceChildren();
 chooseInterval(select?0:-1);
}
function showInterval(open,copy=false){
 if(open===intervalOpen&&copy===copyingBars)return;
 const previous=intervalOpen&&open?pickMarks.map(m=>m.index):[];
 cancelAnimationFrame(pickFrame);
 intervalOpen=open;
 copyingBars=copy;
 const bounds=$('intervalBounds'),actions=$('intervalActions');
 if(copy)$('copyBounds').append(bounds,actions);
 else $('intervalHint').after(bounds,actions);
 clearIntervalSelection(open);
 intervalLayer.hidden=!open;
 if(copy){
  const [a,b]=previous;
  const last=a??b??(previous.length?null:(data===sourceData?zz?.selectedBar():null)??selectedCopyBar);
  setCopyMode(a==null||b==null);
  if(last!=null){
   pickMarks[0].index=last;
   if(!singleCopy)pickMarks[1].index=b;
   chooseInterval(-1);
  }
 }else{
  $('intervalEnd').parentElement.hidden=false;
  if(open){
   const [a,b]=previous;
   const start=a??(previous.length?null:selectedCopyBar);
   if(start!=null||b!=null){
    pickMarks[0].index=start;
    pickMarks[1].index=b??null;
    chooseInterval(start==null?0:b==null?1:-1);
   }
  }else if(loaded&&N)label(lastVisible);
 }
 clearCopyPreview();
 if(open)drawPickLines();
}
function setCopyMode(single){
 if(single!==singleCopy)clearCopyPreview();
 singleCopy=single;
 $('autoCopyLabel').hidden=!single;
 $('copyOne').setAttribute('aria-pressed',String(single));
 $('copyRange').setAttribute('aria-pressed',String(!single));
 $('intervalEnd').parentElement.hidden=single;
 clearIntervalSelection(true);
}
$('copyOne').onclick=()=>setCopyMode(true);
$('copyRange').onclick=()=>setCopyMode(false);
$('barCopyClose').onclick=()=>openDock(null);
$('intervalClose').onclick=()=>openDock('intervalPanel');
$('intervalAgain').onclick=()=>clearIntervalSelection(true);
$('intervalClear').onclick=()=>{
 selectedCopyBar=null;
 clearIntervalSelection(false);
 if(copyingBars)clearCopyPreview();
};
$('intervalStart').onclick=()=>chooseInterval(0);
$('intervalEnd').onclick=()=>chooseInterval(1);
function intervalPoint(e){
 const x=e.clientX-intervalLayer.getBoundingClientRect().left;
 const logical=ts.coordinateToLogical(x);
 if(logical==null||!buckets.length)return null;
 const bar=buckets[clamp(Math.round(logical),0,buckets.length-1)];
 if(copyingBars&&singleCopy)return bar.end-1;
 return choosing===0?bar.start:bar.end-1;
}
intervalLayer.onpointermove=e=>{
 if(!intervalOpen||choosing<0||busy||pickDrag)return;
 const i=intervalPoint(e);
 if(i==null)return;
 labelSelection(i);
 intervalCursor.hidden=false;
 intervalCursor.style.left=pickX(i,ts.width())+'px';
};
intervalLayer.onpointerleave=()=>{intervalCursor.hidden=true;if(intervalOpen)labelSelection()};
intervalLayer.onpointerdown=e=>{
 if(!intervalOpen||choosing<0||busy||e.button!==0||e.target.closest('.pickLine'))return;
 const i=intervalPoint(e);
 if(i==null)return;
 e.preventDefault();
 activeBound=choosing;
 pickMarks[choosing].index=i;
 if(pickMarks[0].index!=null&&pickMarks[1].index!=null&&pickMarks[0].index>pickMarks[1].index){
  const first=pickMarks[0].index;
  pickMarks[0].index=pickMarks[1].index;pickMarks[1].index=first;activeBound=1-activeBound;
 }
 chooseInterval(copyingBars&&singleCopy?-1:pickMarks.findIndex(m=>m.index==null));
};
function intervalIndex(which,index){
 const other=pickMarks[1-which].index;
 return !intervalOpen||other==null?index:which?Math.max(index,other):Math.min(index,other);
}
function intervalSummary(a,b){
 const n=sourceData.length/6;
 const price=(field,i)=>sourceData[field*n+i]/100;
 const start=price(4,a),end=price(4,b);
 let high=a,low=a,peak=start,trough=start,dd=0,rise=0;
 for(let i=a;i<=b;i++){
  if(sourceData[2*n+i]>sourceData[2*n+high])high=i;
  if(sourceData[3*n+i]<sourceData[3*n+low])low=i;
  const close=price(4,i);
  peak=Math.max(peak,close);trough=Math.min(trough,close);
  if(peak>0)dd=Math.min(dd,(close-peak)/peak);
  if(trough>0)rise=Math.max(rise,(close-trough)/trough);
 }
 return {start,end,high,low,top:price(2,high),bottom:price(3,low),dd,rise};
}
function refreshInterval(){
 intervalDirty=false;
 const [a,b]=pickMarks.map(m=>m.index);
 const complete=a!=null&&b!=null;
 for(const button of intervalArrows){
  const which=+button.dataset.bound,index=pickMarks[which].index;
  button.disabled=index==null||intervalIndex(which,clamp(index+Number(button.dataset.shift),0,N-1))===index;
 }
 $('intervalHint').textContent=choosing>=0?'Grafikte '+(choosing?'bitiş':'başlangıç')+' barına tıkla.':complete?
  ($('pointEnabled').checked?'İki fiyata tıklayarak ölç. Aralığı ortadaki tutamaçla taşı.':'Aralığı ortadaki tutamaçla, sınırları yan çizgilerle taşı.'):'Başlamak için bir sınır seç.';
 for(const [j,{name,index,line}] of pickMarks.entries()){
  const button=$(j?'intervalEnd':'intervalStart');
  const raw=index==null?null:data.sourceIndices?.[index]??index;
  button.setAttribute('aria-pressed',String(choosing===j));
  button.innerHTML='<strong>'+(copyingBars&&singleCopy?'Bar':name)+'</strong><small>'+(raw==null?'Seç':'#'+raw)+'</small>'+
   (raw==null?'':'<time>'+sourceStamp(raw)+'</time><b>'+fmt.format(sourceData[4*(sourceData.length/6)+raw]/100)+'</b>');
  if(index==null)continue;
  line.querySelector('b').textContent='#'+raw+' · '+textTime(index);
  line.setAttribute('aria-valuemin',1);
  line.setAttribute('aria-valuemax',N);
  line.setAttribute('aria-valuenow',index+1);
  line.setAttribute('aria-valuetext',textTime(index));
 }
 labelSelection();
 if(copyingBars){
  const span=copySpan();
  if(singleCopy&&a!=null)selectedCopyBar=a;
  if(previewSpan&&(!span||previewSpan[0]!==span[0]||previewSpan[1]!==span[1]))clearCopyPreview();
  $('copyHint').textContent=autoCopyActive()&&!span?'Kopyalamak için grafikte bir muma tıkla.':choosing>=0?
   (singleCopy?'Grafikte bir muma tıkla.':'Grafikte '+(choosing?'bitiş':'başlangıç')+' barına tıkla.'):
   span?'#'+span[0]+' – #'+(span[1]-1)+' · '+int(span[1]-span[0])+' bar seçildi.':'Seçmek için bir sınır düğmesine bas.';
  $('copyToClipboard').disabled=!span||copyBusy;
  return;
 }
 if(!complete)return;
 const [first,endExclusive]=sourceInterval(a,b+1),last=endExclusive-1;
 if(last<first)return;
 const {start,end,high,low,top,bottom,dd,rise}=intervalSummary(first,last);
 intervalValues={start,first,last,high};
 repaintBarChanges();
 syncIntervalGraph();
 const signed=intervalSigned,percent=intervalPercent;
 const row=(name,value,v=0)=>'<div><span>'+name+'</span><b class="'+(v>0?'positive':v<0?'negative':'')+'">'+value+'</b></div>';
 const minutes=Math.round(sourceData[last]-sourceData[first]);
 const elapsed=[minutes>=1440?Math.floor(minutes/1440)+'g':'',minutes%1440>=60?Math.floor(minutes%1440/60)+'sa':'',minutes%60+'dk'].filter(Boolean).join(' ');
 const extreme=(name,value,index)=>row(name,fmt.format(value)+' · '+percent(value),value-start)+
  '<small>'+sourceStamp(index)+' · #'+index+'</small>';
 $('intervalStats').innerHTML='<h3>Seçilen Aralık</h3>'+row('Bar sayısı',int(last-first+1))+row('Geçen süre',elapsed)+
  '<h3>Fiyat Değişimi</h3>'+row('Kapanış farkı',signed(end-start),end-start)+row('Değişim',percent(end),end-start)+
  '<small>Yüzdeler ilk barın kapanışına göre hesaplanır.</small><h3>Fiyat Sınırları</h3>'+
  extreme('En yüksek',top,high)+extreme('En düşük',bottom,low)+row('Fiyat aralığı',fmt.format(top-bottom))+
  '<h3>Kapanış Bazlı Risk</h3>'+row('Maks. geri çekilme',signed(dd*100)+'%',dd)+row('Maks. yükseliş',signed(rise*100)+'%',rise);
 intervalExtremes=[[high,top,$('intervalHigh'),'▲ '],[low,bottom,$('intervalLow'),'▼ ']];
 for(const [,price,el,icon] of intervalExtremes)el.textContent=icon+fmt.format(price)+
  ($('intervalPercents').checked?' ('+percent(price)+')':'');
}
function positionExtremes(rect,width){
 if(!intervalExtremes.length)return;
 if($('intervalBase').checked)positionIntervalReference(rect,width);
 else intervalReference.hidden=true;
 const pane=c.panes()[priceIndex]?.getHTMLElement()?.getBoundingClientRect();
 for(const [raw,price,el] of intervalExtremes){
  const x=pickX(data===sourceData?raw:seek(sourceData[raw]*60),width);
  const y=(alternate||h.series).priceToCoordinate(price);
  el.hidden=!$('intervalPeaks').checked||!pane||x==null||x<0||x>width||y==null||y<0||y>pane.height;
  if(el.hidden)continue;
  const inset=el.offsetWidth/2+3;
  el.style.left=clamp(x,inset,width-inset)+'px';
  el.style.top=(pane.top-rect.top+y)+'px';
 }
}
// Convert displayed buckets (including Renko bricks) to original, half-open bar indices.
function sourceInterval(a,b){
 if(data===sourceData)return [a,b];
 const n=sourceData.length/6;
 function lowerBound(minute){
  let left=0,right=n;
  while(left<right){
   const mid=Math.floor((left+right)/2);
   if(sourceData[mid]<minute)left=mid+1;else right=mid;
  }
  return left;
 }
 return [lowerBound(Math.floor(data[a])),lowerBound(Math.floor(data[b-1])+1)];
}
// Panoya her zaman kaynak barları al. Görüntüde birleşen mumları tek satıra indirme.
let copyBusy=false,copiedPages=null,copyPage=0,copyRevision=0,previewSpan=null;
function clearCopyPreview(){
 copyRevision++;previewSpan=null;
 copiedPages=null;copyPage=0;
 $('copyPreview').hidden=true;
 $('copyGrid').firstChild.replaceChildren();
 $('copyPages').querySelector('span').textContent='';
 $('copyFormatNote').textContent='';
 $('copyDetails').hidden=true;
 $('copyRowValues').textContent='';
 $('copyRowStatus').textContent='';
 $('copyResult').classList.remove('error');
 $('copyResult').textContent='';
}
function copySpan(){
 const [a,b]=pickMarks.map(m=>m.index);
 if(a==null||(!singleCopy&&b==null))return null;
 return singleCopy?sourceInterval(a,a+1):sourceInterval(a,b+1);
}
const barFieldCount=11;
function copySeries(first){
 const src=sourceData,n=src.length/6,price=Math.max(2,h.series.options().priceFormat.precision);
 const change=i=>src[4*n+i]-src[4*n+i-1];
 // SingleTraderReport.SaveBars ile aynı sıra ve asgari genişlik.
 const columns=[
  ['BarNo',i=>i,null,7],
  ['Date',i=>new Date(Math.round(src[i]*60000)).toISOString().slice(0,10).replaceAll('-','.'),null,10],
  ['Time',i=>new Date(Math.round(src[i]*60000)).toISOString().slice(11,19),null,8],
  ...['Open','High','Low','Close'].map((name,j)=>[name,i=>src[(j+1)*n+i]/100,price,10]),
  ['Volume',i=>turnoverData?.[i],null,10],['Size',i=>src[5*n+i],null,10],
  ['Change',i=>i?change(i)/100:null,price,10],
  ['Change%',i=>i&&src[4*n+i-1]?100*change(i)/Math.abs(src[4*n+i-1]):null,2,10],
 ];
 return columns.concat(visibleExportColumns(first),[['Sembol',()=>sym],['Periyot',()=>tf]]);
}
function visibleExportColumns(first){
 const columns=[],raw=data===sourceData;
 // Her seriyi yalnız bir kez ekle. Profil veya panel gizli olsa da taşınmış kopyası görünür olabilir.
 const shown=new Set(),zzCopies=new Set();
 for(const {item,series,hidden} of placements.values()){
  if(hidden||!series.length)continue;
  if(item.kind==='zigzag')zzCopies.add(item.k);
  else series.forEach((line,j)=>{
   if(line.options().visible)shown.add(item.panel.lines[item.kind==='strategy'?item.index:j]);
  });
 }
 if(raw&&analysis)columns.push(['Pozisyon',i=>playlist?analysis.price.side[i]:analysis.side[i]]);
 for(const p of panels){
  if(p.temporary)continue;
  p.lines.forEach((line,j)=>{
   if(!shown.has(line)&&!p.series[j]?.options().visible)return;
   if(p.strategy&&!analysis?.indicators.has(indicatorNames[j]))return;
   const [name,,read]=line;
   const title=p.strategy?'Strateji · '+name:isZigZagPanel(p)?'ZigZag '+name:p.equity||p.name===name?name:p.name+' · '+name;
   const digits=p.strategy||p.customPlot||p.local?Math.max(3,h.series.options().priceFormat.precision)
    :p.analysis&&!p.positionSignal&&p.id!=='pane4'?2:null;
   columns.push([title,raw?read:i=>{
    // Renko'da aynı ham barda birden çok tuğla varsa sonuncunun değerini kullan.
    const indices=data.sourceIndices;
    let a=0,b=indices.length;
    while(a<b){const mid=(a+b)>>>1;if(indices[mid]<=i)a=mid+1;else b=mid;}
    return indices[a-1]===i?read(a-1):null;
   },digits]);
  });
 }
 if(zz&&raw)columns.push(...zz.copyColumns(first,zzCopies));
 return columns;
}
function copyCell(value,decimals){
 if(typeof value==='string'){
  const text=value.replace(/[\t\r\n]+/g,' ');
  return /^\s*[=+@-]/.test(text)?"'"+text:text;
 }
 if(!Number.isFinite(value))return '';
 if(decimals!=null)return value.toFixed(decimals).replace(/^-0(?=[.]0+$)/,'0');
 return String(+value.toPrecision(14));
}
function previewPage(page){
 if(!copiedPages)return;
 const {header,pages}=copiedPages;
 copyPage=clamp(page,0,pages.length-1);
 $('copyBack').disabled=copyPage===0;
 $('copyNext').disabled=copyPage===pages.length-1;
 $('copyPages').querySelector('span').textContent=(copyPage+1)+' / '+pages.length;
 const grid=$('copyGrid'),table=grid.firstChild;
 table.replaceChildren();
 const head=table.createTHead(),body=table.createTBody();
 function append(section,line,tag){
  const row=section.insertRow();
  for(const cell of line.split('\t'))row.appendChild(document.createElement(tag)).textContent=cell;
 }
 append(head,header,'th');
 for(const line of pages[copyPage].split('\r\n'))append(body,line,'td');
 grid.scrollTop=0;
 if(!copyPage)grid.scrollLeft=0;
}
$('copyRows').onclick=async()=>{
 const revision=copyRevision,text=$('copyRowValues').textContent;
 if(!text)return;
 try{
  await navigator.clipboard.writeText(text);
  if(revision===copyRevision)$('copyRowStatus').textContent='Bar bilgileri kopyalandı.';
 }catch{
  if(revision===copyRevision)$('copyRowStatus').textContent='Pano erişimi yok. Metni seçip Ctrl+C ile kopyalayın.';
 }
};
$('copyBack').onclick=()=>previewPage(copyPage-1);
$('copyNext').onclick=()=>previewPage(copyPage+1);
$('copyToClipboard').onclick=copySelectedBars;
async function copySelectedBars(){
 const span=copySpan();
 if(!span||!copyingBars||busy||copyBusy)return;
 const [first,end]=span,src=sourceData,view=data,snapshot=analysis;
 const button=$('copyToClipboard'),notice=$('copyResult');
 clearCopyPreview();
 const revision=copyRevision;
 previewSpan=span;
 copyBusy=true;button.disabled=true;
 notice.textContent='Tablo hazırlanıyor…';
 try{
  const aligned=$('copyFormat').value==='text',one=singleCopy&&end-first===1;
  const columns=copySeries(first),names=columns.map(([name])=>copyCell(name)),header=names.join('\t'),pages=[];
  const decimals=columns.map(([name,,precision])=>name.endsWith(' %')?2:precision);
  const widths=names.map((name,j)=>Math.max(name.length,columns[j][3]??0));
  const align=cells=>cells.map((cell,j)=>cell.padStart(widths[j])).join(' | ');
  async function build(){
   for(let start=first;start<end;start+=50){
    if(revision!==copyRevision||!copyingBars||sourceData!==src||data!==view||analysis!==snapshot)throw Error('Grafik değişti, tekrar seçin.');
    const stop=Math.min(start+50,end),lines=[];
    for(let i=start;i<stop;i++){
     const cells=columns.map(([,read],j)=>copyCell(read(i),decimals[j]));
     if(aligned)cells.forEach((cell,j)=>{widths[j]=Math.max(widths[j],cell.length);});
     lines.push(cells.join('\t'));
    }
    pages.push(lines.join('\r\n'));
    if(pages.length%40===0){
     notice.textContent='Tablo hazırlanıyor · %'+Math.round(100*(stop-first)/(end-first));
     await new Promise(resolve=>setTimeout(resolve,0));
    }
   }
   const heading=aligned?align(names):header;
   const parts=aligned?['='.repeat(heading.length),'\r\n',heading,'\r\n','-'.repeat(heading.length)]:[heading];
   for(let j=0;j<pages.length;j++){
    if(aligned&&j%40===0&&pages.length>40){
     notice.textContent='Sütunlar hizalanıyor · %'+Math.round(100*j/pages.length);
     await new Promise(resolve=>setTimeout(resolve,0));
     if(revision!==copyRevision||!copyingBars||sourceData!==src||data!==view)throw Error('Grafik değişti, tekrar seçin.');
    }
    const text=aligned?pages[j].split('\r\n').map(line=>align(line.split('\t'))).join('\r\n'):pages[j];
    parts.push(new Blob(['\r\n',text]));
   }
   return new Blob(parts,{type:'text/plain'});
  }
  if(navigator.clipboard?.write&&window.ClipboardItem){
   await navigator.clipboard.write([new ClipboardItem({'text/plain':build()})]);
  }else if(navigator.clipboard?.writeText){
   await navigator.clipboard.writeText(await (await build()).text());
  }else throw Error('Tarayıcı pano erişimini desteklemiyor.');
  if(revision!==copyRevision)return;
  copiedPages={header,pages};
  $('copyFormatNote').textContent=aligned?'Hizalı metin · Sabit genişlikli yazı tipinde görüntüleyin.':'Excel · Sekmelerle ayrılmış tablo · Ctrl+V ile yapıştır';
  if(one){
   const fields=names.slice(0,barFieldCount),values=pages[0].split('\t');
   const width=Math.max(...fields.map(name=>name.length));
   $('copyRowValues').textContent=fields.map((name,j)=>name.padEnd(width)+' | '+values[j]).join('\r\n');
   $('copyDetails').hidden=false;
  }
  previewPage(0);$('copyPreview').hidden=false;
  notice.textContent='#'+first+(end-first>1?' – #'+(end-1):'')+' · '+int(end-first)+' bar, '+columns.length+' sütun panoya kopyalandı.';
 }catch(err){
  if(revision!==copyRevision)return;
  notice.classList.add('error');
  notice.textContent=err.name==='NotAllowedError'?'Pano izni verilmedi. Tarayıcıda pano erişimine izin verin.':'Kopyalanamadı. '+err.message;
 }finally{
  copyBusy=false;button.disabled=!copyingBars||!copySpan();
 }
}
function sourceStamp(i){
 const t=sourceData[i]*60;
 return day(t)+(intraday()?' '+clock(t):'');
}
function stopCsvPick(){
 if(!pickingCsv)return;
 pickingCsv=false;zigZagPick=null;pickDrag=null;cancelAnimationFrame(pickFrame);
 $('pickLayer').hidden=true;
 document.body.classList.remove('pickingCsv');$('pickNotice').hidden=true;
}
function presentCsv(){
 $('csvSelection').hidden=$('csvRange').value!=='pick'||!csvInterval;
 if(csvInterval){
  const [from,end]=csvInterval;
  $('csvBounds').textContent=sourceStamp(from)+' – '+sourceStamp(end-1)+' · '+int(end-from)+' mum';
 }
 if(!$('csvDialog').open)$('csvDialog').showModal();
}
function startCsvPick(){
 if(intervalOpen)openDock(null);
 cancelZoom();
 resetTool();
 if($('replay').matches(':popover-open'))$('replay').hidePopover();
 $('csvDialog').close();
 pickingCsv=true;pickDrag=null;
 for(const mark of pickMarks)mark.index=null;
 document.body.classList.add('pickingCsv');$('pickNotice').hidden=false;
 $('pickLayer').hidden=false;updatePickControls();drawPickLines();
}
function finishZigZagPick(bounds){
 const done=zigZagPick;zigZagPick=null;
 stopCsvPick();done(bounds);
}
$('pickCancel').onclick=()=>{
 if(zigZagPick){finishZigZagPick(null);return}
 stopCsvPick();
 if(!csvInterval)$('csvRange').value='all';
 presentCsv();
};
window.addEventListener('keydown',e=>{
 if(!pickingCsv&&!intervalOpen)return;
 if(intervalOpen&&e.key==='Escape'){
  if(pointMeasure)resetPointMeasure();else if(choosing>=0)chooseInterval(-1);else openDock(null);
  e.preventDefault();e.stopImmediatePropagation();return;
 }
 if(intervalOpen&&!pickMarks.some(m=>m.line===e.target))return;
 if(e.key==='Escape'){e.preventDefault();$('pickCancel').click()}
 const mark=pickMarks.find(m=>m.line===e.target);
 if(mark&&['ArrowLeft','ArrowRight'].includes(e.key)){
  e.preventDefault();
  if(intervalOpen){shiftInterval(pickMarks.indexOf(mark),e.key==='ArrowRight'?1:-1);e.stopImmediatePropagation();return}
  mark.index=intervalIndex(pickMarks.indexOf(mark),clamp(mark.index+(e.key==='ArrowRight'?1:-1),0,N-1));
  if(mark.index<viewStart||mark.index>=viewEnd)go(mark.index);
  updatePickControls();
 }
 e.stopImmediatePropagation();
},true);
$('csvRange').onchange=()=>{
 if($('csvRange').value==='pick')startCsvPick();
 else $('csvSelection').hidden=true;
};
$('pickAgain').onclick=startCsvPick;
function updatePickControls(){
 if(intervalOpen){intervalDirty=true;return}
 const [a,b]=pickMarks.map(m=>m.index);
 const complete=a!=null&&b!=null;
 $('pickCapture').disabled=!complete||a>b;
 let prompt='Çizgileri ekle ve sürükle. Grafiği kaydırmak için boş alandan tut.';
 if(complete&&a>b)prompt='Başlangıç, bitişten sonra olamaz.';
 else if(complete){
  const [from,end]=sourceInterval(a,b+1);
  prompt=int(end-from)+' mum · Çizgileri sürükleyerek ayarla';
 }
 $('pickPrompt').textContent=prompt;
 for(const mark of pickMarks){
  const {line,button,index,name}=mark;
  button.textContent=index==null?'＋ '+name:name;
  button.title=index==null?name+' çizgisi ekle':'Seçilen muma git';
  line.hidden=index==null;
  if(index==null)continue;
  const stamp=textTime(index),caption=document.createElement('small');
  caption.textContent=stamp;button.append(caption);
  line.querySelector('b').textContent=stamp;
  line.setAttribute('aria-valuetext',stamp);line.setAttribute('aria-valuemin','1');
  line.setAttribute('aria-valuemax',N);line.setAttribute('aria-valuenow',index+1);
 }
}
// Store original bar indices, not pixels or indices in the moving display buffer.
function pickX(index,width){
 if(index==null||!buckets.length)return null;
 if(index<buckets[0].start)return -1;
 if(index>=buckets.at(-1).end)return width+1;
 let a=0,b=buckets.length-1;
 while(a<b){
  const mid=(a+b)>>1;
  if(buckets[mid].end<=index)a=mid+1;else b=mid;
 }
 return ts.logicalToCoordinate(a);
}
// Sol fiyat ekseni diğer panellerde açıkken çizim alanı kapsayıcının sağında başlayabilir.
function pickPlotLeft(){
 const pane=c.panes()[maximized?.index??priceIndex]?.getHTMLElement();
 const plot=pane?.querySelector('td:nth-child(2) canvas');
 return plot?.getBoundingClientRect().left??div.getBoundingClientRect().left;
}
const intervalMove=$('intervalMove');
function moveBothBounds(start,end,delta){
 const shift=clamp(delta,-start,N-1-end);
 if(pickMarks[0].index===start+shift)return;
 pickMarks[0].index=start+shift;
 pickMarks[1].index=end+shift;
 resetPointMeasure();
 intervalTip.hidden=true;
 intervalDirty=true;
}
intervalMove.onpointerdown=e=>{
 if(!intervalOpen||choosing>=0||busy||pickDrag||e.button!==0)return;
 const range=ts.getVisibleLogicalRange();
 if(!range||!ts.width())return;
 e.preventDefault();e.stopPropagation();
 const [start,end]=pickMarks.map(m=>m.index);
 pickDrag={id:e.pointerId,mark:intervalMove,start,end,x:e.clientX,barsPerPixel:(range.to-range.from+1)*step/ts.width()};
 intervalMove.focus({preventScroll:true});
 intervalMove.setPointerCapture(e.pointerId);
};
intervalMove.onpointermove=e=>{
 if(pickDrag?.mark!==intervalMove||pickDrag.id!==e.pointerId||busy)return;
 const {start,end,x,barsPerPixel}=pickDrag;
 moveBothBounds(start,end,Math.round((e.clientX-x)*barsPerPixel));
};
intervalMove.onpointerup=intervalMove.onpointercancel=intervalMove.onlostpointercapture=e=>{
 if(pickDrag?.mark===intervalMove&&pickDrag.id===e.pointerId)pickDrag=null;
};
intervalMove.onkeydown=e=>{
 if(!['ArrowLeft','ArrowRight'].includes(e.key)||busy||pickDrag)return;
 e.preventDefault();e.stopPropagation();
 const input=$('intervalStep');
 if(!input.reportValidity())return;
 moveBothBounds(pickMarks[0].index,pickMarks[1].index,(e.key==='ArrowLeft'?-1:1)*input.valueAsNumber);
};
function drawPickLines(){
 if(!pickingCsv&&!intervalOpen)return;
 if(intervalOpen&&intervalDirty)refreshInterval();
 pickFrame=requestAnimationFrame(drawPickLines);
 const layer=$('pickLayer'),rect=h.wrapper.getBoundingClientRect(),width=ts.width();
 const height=rect.height-ts.height();
 Object.assign(layer.style,{left:pickPlotLeft()+'px',top:rect.top+'px',width:width+'px',height:height+'px'});
 if(intervalOpen)positionExtremes(rect,width);
 const [left,right]=pickMarks.map(m=>pickX(m.index,width));
 const band=$('pickBand');
 band.hidden=left==null||right==null||left>=right;
 if(!band.hidden){
  band.style.left=clamp(left,0,width)+'px';
  band.style.width=(clamp(right,0,width)-clamp(left,0,width))+'px';
 }
 const pricePane=c.panes()[priceIndex]?.getHTMLElement()?.getBoundingClientRect();
 if(intervalOpen)positionPointMeasure(rect,width,pricePane);
 const visibleTop=Math.max(0,pricePane?.top-rect.top);
 const visibleBottom=Math.min(height,pricePane?.bottom-rect.top);
 const handleY=visibleBottom>visibleTop?(visibleTop+visibleBottom)/2:height/2;
 const moving=pickDrag?.mark===intervalMove;
 intervalMove.hidden=!intervalOpen||choosing>=0||left==null||right==null||(!moving&&(right<0||left>width));
 if(!intervalMove.hidden){
  const center=(clamp(left,0,width)+clamp(right,0,width))/2;
  const narrow=Math.min(width,right)-Math.max(0,left)<84;
  intervalMove.style.left=clamp(center,24,width-24)+'px';
  intervalMove.style.top=clamp(handleY-(narrow?48:0),14,height-14)+'px';
 }
 for(const [i,mark] of pickMarks.entries()){
  const x=i?right:left,line=mark.line;
  line.hidden=x==null||x<0||x>width;
  if(line.hidden)continue;
  line.style.left=x+'px';
  // Keep both lines reachable when zooming out puts them on the same pixel.
  const overlap=left!=null&&right!=null&&Math.abs(left-right)<16;
  line.classList.toggle('overlap',overlap);
  const shift=left!=null&&right!=null&&Math.abs(left-right)<30?(i?15:-15):0;
  line.style.setProperty('--handle-y',clamp(handleY+shift,12,height-12)+'px');
  const label=line.firstElementChild,w=label.offsetWidth;
  label.style.left=(8+clamp(x-w/2,0,Math.max(0,width-w))-x)+'px';
  label.style.marginTop=i&&left!=null&&Math.abs(right-left)<w+6?'-24px':'0';
 }
}
pickMarks.forEach((mark,i)=>{
 mark.button.onclick=()=>{
  if(mark.index!=null){go(mark.index);return}
  flush();
  mark.index=viewStart+Math.round((viewEnd-viewStart-1)*(i?0.75:0.25));
  updatePickControls();
 };
 const line=mark.line;
 line.onpointerdown=e=>{
  if(e.button!==0||pickDrag)return;
  e.preventDefault();line.focus({preventScroll:true});
  activeBound=i;
  if(intervalOpen)labelSelection();
  pickDrag={id:e.pointerId,mark};line.setPointerCapture(e.pointerId);
 };
 line.onpointermove=e=>{
  if(pickDrag?.id!==e.pointerId||pickDrag.mark!==mark||busy)return;
  const x=clamp(e.clientX-$('pickLayer').getBoundingClientRect().left,0,ts.width()-1);
  const logical=ts.coordinateToLogical(x);
  if(logical==null)return;
  const bar=buckets[clamp(Math.round(logical),0,buckets.length-1)];
  if(!bar)return;
  const index=intervalIndex(i,i||copyingBars&&singleCopy?bar.end-1:bar.start);
  if(index!==mark.index){if(intervalOpen)resetPointMeasure();mark.index=index;updatePickControls()}
 };
 line.onpointerup=line.onpointercancel=line.onlostpointercapture=e=>{
  if(pickDrag?.id===e.pointerId)pickDrag=null;
 };
});
$('pickCapture').onclick=()=>{
 const [a,b]=pickMarks.map(m=>m.index);
 if(a==null||b==null||a>b)return;
 if(zigZagPick){finishZigZagPick(sourceInterval(a,b+1));return}
 csvInterval=sourceInterval(a,b+1);
 stopCsvPick();presentCsv();
};
$('layoutExport').onclick=$('exportButton').onclick=()=>{
 if(!loaded||busy)return;
 stopCsvPick();csvInterval=null;$('csvRange').value='all';
 if($('savedLayouts').matches(':popover-open'))$('savedLayouts').hidePopover();
 $('csvSymbol').textContent=sym+' · '+$('period').querySelector('.on').title+' · '+int(sourceData.length/6)+' mum';
 presentCsv();
};
$('csvSave').onclick=async()=>{
 if(exporting||!loaded||busy)return;
 const range=$('csvRange').value;
 if(range==='pick'&&!csvInterval){startCsvPick();return}
 $('csvDialog').close();
 const src=sourceData,amount=turnoverData,n=src.length/6;
 const isoFormat=$('csvTime').value==='iso';
 const name=sym+'-'+tf+({all:'',view:'-gorunen',pick:'-secilen'})[range]+'.csv';
 const precision=h.series.options().priceFormat.precision;
 const [from,end]=range==='pick'?csvInterval:range==='view'?sourceInterval(viewStart,viewEnd):[0,n];
 const series=visibleExportColumns(from);
 const columns=['Zaman','Açılış','Yüksek','Düşük','Kapanış','Hacim','Lot',
  ...series.map(([title])=>'"'+copyCell(title).replaceAll('"','""')+'"')];
 const parts=['\uFEFF'+columns.join(';')+'\r\n'];
 const price=v=>(v/100).toFixed(precision);
 const digits=Math.max(6,precision);
 const indicator=v=>Number.isFinite(v)?v.toFixed(digits):'';
 exporting=true;$('csvSave').disabled=true;
 try{
  for(let start=from;start<end;start+=20000){
   if(src!==sourceData)throw Error('Grafik verisi değişti.');
   const stop=Math.min(end,start+20000),lines=[];
   for(let i=start;i<stop;i++){
    const wall=new Date(src[i]*60000).toISOString().slice(0,19);
    const stamp=isoFormat?wall:wall.replace('T',' ');
    lines.push([stamp,price(src[n+i]),price(src[2*n+i]),price(src[3*n+i]),price(src[4*n+i]),
     amount?String(amount[i]):'',String(src[5*n+i]),...series.map(([,read])=>indicator(read(i)))
    ].join(';')+'\r\n');
   }
   parts.push(new Blob([lines.join('')]));
   downloadNotice('CSV hazırlanıyor · %'+Math.round((stop-from)*100/(end-from)),0);
   await new Promise(resolve=>setTimeout(resolve,0));
  }
  downloadBlob(new Blob(parts,{type:'text/csv;charset=utf-8'}),name);
  downloadNotice(int(end-from)+' mum için CSV hazırlandı.');
 }catch(err){downloadNotice('CSV hazırlanamadı. '+err.message)}
 finally{exporting=false;$('csvSave').disabled=false}
};
$('full').onclick=async()=>{
 try{
  if(document.fullscreenElement)await document.exitFullscreen();
  else await document.documentElement.requestFullscreen();
 }catch{alert('Tarayıcı tam ekrana geçişe izin vermedi.')}
};
document.addEventListener('fullscreenchange',()=>{
 const full=!!document.fullscreenElement;
 $('full').title=full?'Tam ekrandan çık':'Tam ekran';
 $('full').setAttribute('aria-label',$('full').title);
 $('full').classList.toggle('on',full);resize();
});
manager.on('change',()=>{
 if(!loaded)return;
 syncList();
 const next=manager.exportJSON();
 const original=drawingChanges.get(key)??drawingState;
 record('drawings',drawingState,next);drawingState=next;
 try{
  if(!manager.drawings().length)localStorage.removeItem(key);
  else localStorage.setItem(key,next);
  if(next===original)drawingChanges.delete(key);
  else drawingChanges.set(key,original);
  updateLayoutStatus();
 }catch{$('busy').textContent='Çizimler tarayıcıya kaydedilemedi.'}
});
function restoreDrawings(){
 try{
  const saved=localStorage.getItem(key);
  if(saved)manager.importJSON(saved);
  for(const d of manager.drawings())if(d.image?.name){
   const src=localStorage.getItem(d.image.name);
   if(src){const img=new Image();img.onload=()=>{D.cacheImage(d.image.name,img);manager.redraw()};img.src=src}
  }
 }catch{$('busy').textContent='Kayıtlı çizimler açılamadı.'}
 syncList();
}

function readAnalysis(response,raw,n,{names,plots:definitions=[],childSignals:children=[],plotPanels,strategyName,canRun,parameters=[]}){
 const childStart=11+names.length+definitions.length;
 const extra=childStart+2*children.length;
 const count=extra+confirmationColumns;
 if(raw.length!==count*n)throw Error('Geçersiz analiz boyutu');
 const columns=Array.from({length:count},(_,i)=>raw.subarray(i*n,(i+1)*n));
 const positionStart=childStart+children.length;
 const virtual=columns.slice(extra);
 const positions=playlist
  ?playlist.labels.map((_,i)=>columns[11+names.length+i*playlist.width+playlist.position])
  :[columns[0],...columns.slice(positionStart,extra)];
 const painted=confirmed?new Int8Array(n):null;
 const price={account:0,side:columns[0],starts:new Int32Array(n)};
 function selectAccount(index){
  price.account=index;
  price.view=signalView;
  let side=positions[index];
  if(confirmed){
   // Bekleme sütunu yalnızca birleşik görünümde kullanılır.
   if(signalView==='virtual'){
    for(let i=0;i<n;i++)painted[i]=2*virtual[1][i];
    side=painted;
   }else if(signalView==='both'){
    for(let i=0;i<n;i++)painted[i]=columns[0][i]||2*virtual[0][i];
    side=painted;
   }else if(signalView==='off'){
    painted.fill(0);
    side=painted;
   }
  }
  price.side=side;
  for(let i=1;i<n;i++)price.starts[i]=side[i]===side[i-1]?price.starts[i-1]:i;
 }
 selectAccount(playlist&&signalView!=='off'?Number(signalView):0);
 const capital=Number(response.headers.get('X-Initial-Capital'));
 if(!Number.isFinite(capital)||capital<=0)throw Error('Invalid initial capital');
 const indicators=new Map(names.map((name,j)=>[name,columns[11+j]]));
 const plots=new Map();
 for(const [id,indices] of plotPanels??[])plots.set(id,indices.map(index=>columns[11+names.length+index]));
 const args=Object.fromEntries(parameters.map(p=>[p.Key,p.Value]));
 return {columns,virtual,childSignals:columns.slice(childStart,positionStart),side:columns[0],price,selectAccount,capital,strategyName,canRun,parameters,args,indicators,plotIndicators:indicators,plots,
  runId:response.headers.get('X-Run-Id')||''};
}

const standaloneControls={settings:$('panelParameters'),run:document.createElement('button'),result:document.createElement('span')};
$('panelParameters').onclick=()=>{
 panelMenu.hidePopover();
 openStrategyDialog(standaloneControls);
};
function strategyArguments(){
 const args={...analysis.args},averages=strategyMAParameters();
 for(const p of analysis.parameters){
  const ma=averages[p.AverageIndex];
  if(ma)args[p.Key]=p.Choices?ma.method:ma.period;
 }
 return args;
}
function runSnapshot(run){
 const last=i=>run.columns[i].at(-1);
 return {args:{...run.args},metrics:[last(4),last(5),last(6),last(8),last(9)]};
}
function showRunComparison(run){
 const section=$('runComparison'),body=$('comparisonRows');
 body.replaceChildren();
 section.hidden=!run.previous;
 if(section.hidden)return;
 const current=runSnapshot(run),before=run.previous;
 function add(label,left,right,delta){
  const row=body.insertRow();
  for(const value of [label,left,right,delta])row.insertCell().textContent=value;
 }
 ['Net getiri','Net getiri %','Brüt getiri','Komisyon','Gerçekleşen brüt'].forEach((name,i)=>{
  const left=before.metrics[i],right=current.metrics[i];
  add(name,num(left),num(right),num(right-left));
 });
 for(const p of run.parameters){
  const left=before.args[p.Key],right=current.args[p.Key];
  if(left!==right)add(p.Label,left,right,'—');
 }
 section.open=true;
}
function openStrategyDialog(panel){
 if(!analysis?.canRun||data!==sourceData||busy||panel.run.disabled)return;
 const dialog=$('strategyDialog'),form=dialog.querySelector('form'),hint=$('strategyHint');
 $('strategyTitle').textContent=analysis.strategyName+' · Parametreler';
 $('strategyContext').textContent=sym+' · '+tf+' · '+int(N)+' bar';
 hint.classList.remove('error');
 hint.textContent='Seçimler yalnızca bu grafik oturumunda kullanılır.';
 showRunComparison(analysis);
 const host=$('strategyFields'),current=strategyArguments();
 host.replaceChildren();
 const fields=analysis.parameters.map(p=>{
  const label=document.createElement('label'),input=document.createElement(p.Choices?'select':'input');
  if(p.Choices){
   for(const choice of p.Choices)input.add(new Option(choice,choice));
  }else if(typeof p.Value==='boolean')input.type='checkbox';
  else{
   input.type='number';input.required=true;input.step=p.Integer?'1':'any';
   if(p.Min!=null)input.min=p.Min;
   if(p.Max!=null)input.max=p.Max;
  }
  const set=value=>{if(input.type==='checkbox')input.checked=value;else input.value=value};
  const read=()=>input.type==='checkbox'?input.checked:p.Choices?input.value:input.valueAsNumber;
  input.name=p.Key;set(current[p.Key]);
  label.append(p.Label,input);host.append(label);
  return {p,set,read};
 });
 $('strategyReset').onclick=()=>{
  for(const {p,set} of fields)set(p.Value);
  hint.classList.remove('error');
  hint.textContent='İlk koşumun ayarları yüklendi.';
 };
 $('strategyCancel').onclick=()=>dialog.close();
 dialog.onkeydown=event=>event.stopPropagation();
 dialog.oncancel=event=>{if(panel.run.disabled)event.preventDefault()};
 form.onsubmit=async event=>{
  event.preventDefault();
  const args=Object.fromEntries(fields.map(({p,read})=>[p.Key,read()]));
  const previousSummary=panel.result.textContent;
  for(const el of form.elements)el.disabled=true;
  hint.classList.remove('error');
  hint.textContent='Strateji çalışıyor…';
  try{
   const success=await rerunStrategy(panel,args);
   if(success)dialog.close();
   else{
    hint.classList.add('error');
    hint.textContent=panel.result.textContent||'Koşum tamamlanamadı.';
    panel.result.textContent=previousSummary;
   }
  }finally{
   for(const el of form.elements)el.disabled=false;
  }
 };
 dialog.showModal();
}

async function rerunStrategy(panel,args=strategyArguments()){
 if(panel.run.disabled||!analysis?.canRun||data!==sourceData||busy)return;
 const before=JSON.stringify(strategyMAParameters());
 const seq=token,signal=controller.signal;
 panel.settings.disabled=panel.run.disabled=true;
 panel.run.textContent='Çalışıyor…';
 panel.result.textContent='';
 try{
  const response=await fetch('/rerun?'+new URLSearchParams({symbol:sym,tf,...reportQuery()}),{
   method:'POST',signal,headers:{'Content-Type':'application/json'},
   body:JSON.stringify(args)
  });
  if(!response.ok)throw Error(response.status===409?'Başka bir koşum sürüyor.':await response.text()||'Koşum başarısız.');
  const raw=new Float64Array(await response.arrayBuffer());
  if(seq!==token||data!==sourceData)return;
  if(before!==JSON.stringify(strategyMAParameters()))throw Error('Ayarlar değişti. Tekrar çalıştırın.');
  const group=periodGroup(currentRow(),tf);
  const next=readAnalysis(response,raw,N,group);
  next.previous=runSnapshot(analysis);
  next.args=args;
  const params=strategyMAParameters();
  for(const p of next.parameters){
   const ma=params[p.AverageIndex];
   if(ma)ma[p.Choices?'method':'period']=args[p.Key];
  }
  next.applied=new Map(params.map(({source,method,period})=>[source,{method,period}]));
  next.summary=int(Number(response.headers.get('X-Closed')))+' işlem · Net '+num(Number(response.headers.get('X-Net-Profit')))+
   ' · Δ Getiri '+num(next.columns[4].at(-1)-next.previous.metrics[0]);
  const range=ts.getVisibleLogicalRange();
  analysis=next;
  if(currentRow().periodStrategy&&cacheResults.checked){
   periodResults.set(periodKey(sym,tf),next);
   updateExecution();
  }
  for(const {source,method,period} of params){
   const j=indicatorNames.indexOf(source);
   panel.style['method'+j]=method;
   panel.style['period'+j]=period;
  }
  refreshStrategyIndicators();
  updatePriceData();
  panels.filter(p=>p.enabled).forEach(plotPanel);
  if(range)ts.setVisibleLogicalRange(range);
  if(panel.id)syncStudyRow(panel.id);
  label(lastVisible);
  manager.redraw();
  updateLayoutStatus();
  markLastUpdate();
  return true;
 }catch(error){
  if(seq===token)panel.result.textContent=error.message;
 }finally{
  panel.settings.disabled=panel.run.disabled=false;
  panel.run.textContent='▶ Çalıştır';
 }
}
// Grafik oturumuna ait sonuçlar. İlk koşum /bars üzerinden gelir ve bu kuyrukta yeniden üretilmez.
const executionConfig=chartSettings.StrategyExecution;
const reportOptions=JSON.parse($('reportOptions').textContent);
const reportsMenu=$('reportsMenu'),customReports=$('customReports');
let reportMode=executionConfig.WriteReports?String(executionConfig.ReportProfileId):'off';
let customFiles=[],reportWriting=false;
function reportTarget(){
 const label=$('period').querySelector('[aria-pressed=true]')?.textContent||tf;
 return sym+' · '+label;
}
function reportQuery(){
 return {reports:reportMode,...(reportMode==='custom'?{files:customFiles.join(',')}:{})};
}
if(reportOptions){
 const {profiles,files}=reportOptions;
 if(confirmed)reportsMenu.querySelector('strong').textContent='Sanal ve gerçek hesap raporları';
 if(!profiles.some(p=>String(p.Id)===reportMode))reportMode='off';
 const inputs=[];
 const addInput=(parent,type,value,text)=>{
  const label=document.createElement('label'),input=document.createElement('input');
  input.type=type;input.value=value;
  if(type==='radio')input.name='reportMode';
  label.append(input,document.createTextNode(text));$(parent).append(label);
  return input;
 };
 for(const profile of profiles){
  const radio=addInput('reportChoices','radio',profile.Id,profile.Name);
  radio.disabled=!profile.Files.length;
  if(radio.disabled&&radio.value===reportMode)reportMode='off';
 }
 for(const file of files)inputs.push(addInput('reportFiles','checkbox',file,file));
 customReports.disabled=!files.length;
 const selected=()=>inputs.filter(input=>input.checked).map(input=>input.value);
 const draftMode=()=>reportsMenu.querySelector('[name=reportMode]:checked').value;
 function updateApply(){
  const mode=draftMode();
  const chosen=mode==='custom'?selected():profiles.find(p=>String(p.Id)===mode)?.Files??[];
  const slow=chosen.some(name=>name.startsWith('Lists'));
  $('customOutput').hidden=mode!=='custom';
  $('applyReports').disabled=reportWriting||(mode==='custom'&&!chosen.length);
  $('reportHint').classList.toggle('slow',slow);
  const action=confirmed
   ?(chosen.length?'Her hesap için '+chosen.length+' rapor yazılacak.':'Rapor üretimi kapalı.')
   :analysis&&!busy&&chosen.length?chosen.length+' rapor şimdi üretilecek.':'Seçim sonraki hesaplamada geçerli.';
  $('reportHint').textContent=reportTarget()+' · '+action+(slow?' Bar listelerini yazmak uzun sürebilir.':'');
 }
 function refreshReports(){
  for(const radio of reportsMenu.querySelectorAll('[name=reportMode]'))radio.checked=radio.value===reportMode;
  const checks=customFiles.length?customFiles:profiles.find(p=>String(p.Id)===reportMode)?.Files??[];
  for(const input of inputs)input.checked=checks.includes(input.value);
  updateApply();
 }
 reportsMenu.addEventListener('beforetoggle',e=>{if(e.newState==='open')refreshReports()});
 reportsMenu.onchange=updateApply;
 for(const id of ['reportAll','reportNone'])$(id).onclick=()=>{
  for(const input of inputs)input.checked=id==='reportAll';
  updateApply();
 };
 $('cancelReports').onclick=()=>reportsMenu.hidePopover();
 $('applyReports').onclick=async()=>{
  reportMode=draftMode();
  if(reportMode==='custom')customFiles=selected();
  reportsMenu.hidePopover();
  if(reportMode==='off'){
   notifyPeriod('Rapor üretimi kapalı.');return;
  }
  if(!analysis||busy){
   notifyPeriod('Hazır koşum yok. Seçim sonraki hesaplamada geçerli.');return;
  }
  const target=reportTarget();
  const query=new URLSearchParams({symbol:sym,tf,run:analysis.runId,...reportQuery()});
  reportWriting=true;
  $('reportsButton').disabled=true;
  $('reportsButton').textContent='Reports …';
  clearTimeout(noteTimer);
  $('executionNote').hidden=false;
  $('executionNote').textContent=target+' · Raporlar üretiliyor…';
  let message;
  try{
   const response=await fetch('/reports?'+query,{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
   if(!response.ok)throw Error(await response.text()||'Rapor üretilemedi.');
   const result=await response.json();
   message=target+(confirmed?' · Sanal ve gerçek':'')+' · '+result.count+' rapor üretildi ✓';
  }catch(error){
   message=target+' · '+error.message;
  }finally{
   reportWriting=false;
   $('reportsButton').disabled=false;
   $('reportsButton').textContent='Reports ▾';
   notifyPeriod(message);
  }
 };
 refreshReports();
}
const executionMenu=$('executionMenu'),executionButton=$('executionButton'),cacheResults=$('cacheResults');
const periodResults=new Map(),periodStates=new Map(),periodJobs=new Map();
let executionMode=executionConfig.Mode,executionQueue=Promise.resolve(),noteTimer;
const periodKey=(symbol,period)=>JSON.stringify([symbol,period]);
const currentRow=()=>catalog.find(row=>row.symbol===sym);
const periodGroup=(row,period)=>row.indicators[period]??(row.periodStrategy?row.indicators[row.defaultPeriod]:null);
const stateLabels={idle:'Hesaplanmadı',queued:'Sırada',running:'Hesaplanıyor',done:'Hazır',failed:'Hesaplama hatası'};
cacheResults.checked=executionConfig.CacheResults;
function notifyPeriod(message){
 if(reportWriting)return;
 clearTimeout(noteTimer);
 const note=$('executionNote');
 note.textContent=message;note.hidden=!message;
 if(message)noteTimer=setTimeout(()=>note.hidden=true,3500);
}
const archiveScript=$('archiveScript');
archiveScript.onclick=async()=>{
 const symbol=sym,period=tf,selected=analysis,run=selected?.runId||'';
 archiveScript.disabled=true;
 try{
  const query=new URLSearchParams({symbol,tf:period,run});
  const response=await fetch('/archive-script?'+query,{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
  const text=await response.text();
  if(symbol===sym&&period===tf&&selected===analysis&&(analysis?.runId||'')===run){
   if(!response.ok)throw Error(text||'Script çalıştırılamadı.');
   const box=document.createElement('dialog'),body=document.createElement('pre'),close=document.createElement('button');
   body.textContent=text;close.textContent='Kapat';close.onclick=()=>box.close();
   const heading=document.createElement('h2');
   heading.className='chartGrip';heading.textContent='Script sonucu';
   box.onclose=()=>{movedPanels.unobserve(box);box.remove();};
   box.append(heading,body,close);document.body.append(box);box.showModal();
  }
 }catch(error){notifyPeriod(error.message)}
 finally{archiveScript.disabled=false}
};
const viewerButton=$('viewerButton');
if(confirmed){
 const menu=$('confirmedViewerMenu');
 for(const item of menu.querySelectorAll('[data-account]')){
  const index=Number(item.dataset.account);
  item.style.setProperty('--account-color',index===0?confirmedColors.virtual:confirmedColors.actual);
  item.onclick=()=>{
   menu.hidePopover();
   openReportViewer(index,item.textContent);
  };
 }
}else viewerButton.onclick=()=>openReportViewer(analysis?.price.account);
async function openReportViewer(account,label){
 const symbol=sym,period=tf;
 const name=label??(signalChildren.length?panelById.pane4.lines[account][0]:'');
 const target=reportTarget()+(name?' · '+name:'');
 viewerButton.disabled=true;
 try{
  if(!analysis&&periodJobs.has(periodKey(symbol,period))){
   notifyPeriod(target+' · Koşum tamamlanınca Report Viewer açılacak…');
   await periodJobs.get(periodKey(symbol,period)).done;
  }
  if(symbol!==sym||period!==tf||busy||!analysis)throw Error('Hazır koşum yok veya periyot değişti.');
  const query=new URLSearchParams({symbol,tf:period,run:analysis.runId||''});
  if(confirmed||signalChildren.length){
   query.set('account',account);
   notifyPeriod(target+' · Hesap raporu hazırlanıyor…');
  }
  const response=await fetch('/viewer?'+query,{method:'POST',headers:{'Content-Type':'application/json'},body:'{}'});
  if(!response.ok)throw Error(await response.text()||'Report Viewer açılamadı.');
  notifyPeriod(target+' · Report Viewer açılıyor…');
 }catch(error){notifyPeriod(target+' · '+error.message)}
 finally{viewerButton.disabled=false}
}
function updateViewerButton(){
 const group=currentRow().indicators[tf];
 viewerButton.hidden=viewerButton.dataset.enabled!=='true'||(!analysis&&!periodJobs.has(periodKey(sym,tf)))||
  (signalChildren.length>0&&!group?.viewerAccounts?.includes(analysis?.price.account));
 if(playlist)viewerButton.title='Report Viewer · '+replayName(0);
 if(signalChildren.length&&analysis)viewerButton.title='Report Viewer · '+panelById.pane4.lines[analysis.price.account][0];
}
function updateExecution(){
 archiveScript.hidden=archiveScript.dataset.enabled!=='true'||!analysis;
 updateViewerButton();
 const row=currentRow();
 $('reportsButton').hidden=!reportOptions||!(confirmed&&analysis||row.periodStrategy||row.indicators[tf]?.canRun);
 executionButton.hidden=!row.periodStrategy;
 if(!row.periodStrategy)return;
 const batch=executionMode==='AllPeriods'||executionMode==='SelectedPeriods';
 const pending=periodJobs.size;
 $('executionSelection').hidden=executionMode!=='SelectedPeriods';
 cacheResults.disabled=batch;
 cacheResults.checked=batch||executionConfig.CacheResults;
 $('runSelection').disabled=!$('periodChecks').querySelector('input:checked');
 const current=periodKey(sym,tf);
 $('runCurrent').disabled=busy||!!analysis||periodJobs.has(current)||tf===row.defaultPeriod;
 $('recalculate').disabled=busy||periodJobs.has(current)||!analysis||!analysis.canRun;
 $('clearResults').disabled=!periodResults.size&&!pending;
 $('executionProgress').textContent=pending?'Bekleyen ve çalışan: '+pending:'Önbellek: '+periodResults.size+' periyot';
 for(const button of $('period').querySelectorAll('button:not(:disabled)')){
  const period=button.dataset.k,id=periodKey(sym,period);
  const state=periodStates.get(id)??(period===row.defaultPeriod||periodResults.has(id)||period===tf&&analysis?'done':'idle');
  if(executionConfig.ShowPeriodStatus){
   button.dataset.state=state;
   button.title=button.title.split(' · ')[0]+' · '+stateLabels[state];
  }
 }
}
function setPeriodAnalysis(next){
 analysis=next;
 const style=styles.pane14;
 if(style){
  for(const [j,name] of indicatorNames.entries()){
   const ma=next?.applied?.get(name);
   if(studyDefaults.pane14['method'+j]){
    style['method'+j]=ma?.method??studyDefaults.pane14['method'+j];
    style['period'+j]=ma?.period??studyDefaults.pane14['period'+j];
   }
  }
 }
}
function displayPeriod(next){
 const range=ts.getVisibleLogicalRange();
 setPeriodAnalysis(next);
 refreshStrategyIndicators();
 syncAnalysisPanels();
 if(indicatorNames.length)syncStudyRow('pane14');
 updatePriceData();
 panels.filter(p=>p.enabled).forEach(plotPanel);
 if(range)ts.setVisibleLogicalRange(range);
 label(lastVisible);manager.redraw();updateLayoutStatus();
 if(next)markLastUpdate();
}
function queuePeriod(period){
 const row=currentRow(),symbol=row.symbol,id=periodKey(symbol,period);
 if(!row.periodStrategy||period===row.defaultPeriod||periodJobs.has(id))return;
 if(periodResults.has(id)){
  if(period===tf&&!analysis)displayPeriod(periodResults.get(id));
  return;
 }
 const job=new AbortController(),outputs=reportQuery();
 periodJobs.set(id,job);periodStates.set(id,'queued');updateExecution();
 job.done=executionQueue=executionQueue.then(async()=>{
  if(job.signal.aborted)return;
  const group=periodGroup(row,period);
  const caption=group.strategyName+' · '+symbol+' · '+period;
  try{
   periodStates.set(id,'running');updateExecution();
   notifyPeriod(caption+' · Hesaplanıyor…');
   const started=performance.now();
   const response=await fetch('/rerun?'+new URLSearchParams({symbol,tf:period,defaults:'1',...outputs}),{
    method:'POST',signal:job.signal,headers:{'Content-Type':'application/json'},body:'{}'
   });
   if(!response.ok)throw Error(await response.text()||'Koşum başarısız.');
   const raw=new Float64Array(await response.arrayBuffer());
   if(job.signal.aborted)return;
   const count=raw.length/(11+group.names.length+group.plots.length+2*(group.childSignals?.length??0)+confirmationColumns);
   if(!Number.isInteger(count)||count<1)throw Error('Geçersiz analiz boyutu.');
   const result=readAnalysis(response,raw,count,group);
   result.summary=int(Number(response.headers.get('X-Closed')))+' işlem · Net '+num(Number(response.headers.get('X-Net-Profit')));
   const current=loaded&&symbol===sym&&period===tf;
   if(current&&count!==N)throw Error('Bar sayısı uyuşmuyor.');
   if(cacheResults.checked)periodResults.set(id,result);
   if(current)displayPeriod(result);
   periodStates.delete(id);
   const source=response.headers.get('X-Run-Source');
   const origin=source==='archive'?'Arşivden':source==='memory'?'Bellekten':'Hesaplandı';
   notifyPeriod(caption+' · '+origin+' · '+Math.round(performance.now()-started)+' ms ✓');
  }catch(error){
   if(!job.signal.aborted){
    periodStates.set(id,'failed');
    notifyPeriod(caption+' · '+error.message);
   }
  }finally{
   if(periodJobs.get(id)===job)periodJobs.delete(id);
   updateExecution();
  }
 });
}
function cancelPeriodJobs(){
 for(const job of periodJobs.values())job.abort();
 periodJobs.clear();periodStates.clear();notifyPeriod('');
}
function runPeriodMode(){
 const row=currentRow();
 if(!row.periodStrategy||!loaded)return;
 if(executionMode==='AllPeriods')row.periods.forEach(queuePeriod);
 else if(executionMode==='OnDemand'&&!analysis)queuePeriod(tf);
}
for(const input of executionMenu.querySelectorAll('[name=execution]')){
 input.checked=input.value===executionMode;
 input.onchange=()=>{
  cancelPeriodJobs();
  executionMode=input.value;
  updateExecution();
  if(!cacheResults.checked)periodResults.clear();
  if(loaded&&tf!==currentRow().defaultPeriod)
   displayPeriod(executionMode==='DefaultOnly'?null:periodResults.get(periodKey(sym,tf))??null);
  runPeriodMode();updateExecution();
 };
}
for(const period of catalog[0].periods){
 if(period===catalog[0].defaultPeriod)continue;
 const label=document.createElement('label'),input=document.createElement('input');
 input.type='checkbox';input.value=period;input.onchange=updateExecution;
 label.append(input,period);$('periodChecks').append(label);
}
executionMenu.onbeforetoggle=updateExecution;
$('runSelection').onclick=()=>{
 for(const input of $('periodChecks').querySelectorAll('input:checked'))queuePeriod(input.value);
};
$('runCurrent').onclick=()=>{
 if(executionMode==='DefaultOnly')executionMenu.querySelector('[value=Manual]').click();
 queuePeriod(tf);
};
$('recalculate').onclick=()=>rerunStrategy(analysis.indicators.size?panelById.pane14:standaloneControls);
cacheResults.onchange=()=>{
 executionConfig.CacheResults=cacheResults.checked;
 if(!cacheResults.checked)periodResults.clear();
 updateExecution();
};
$('clearResults').onclick=()=>{
 cancelPeriodJobs();periodResults.clear();
 if(loaded&&tf!==currentRow().defaultPeriod)displayPeriod(null);
 updateExecution();
};
let controller,turnoverData=null;
async function readBars(symbol,period,signal){

  const response=await fetch('/bars?'+new URLSearchParams({symbol,tf:period}),{signal});
  if(!response.ok)throw Error(await response.text());
  const raw=new Float64Array(await response.arrayBuffer());
  const count=Number(response.headers.get('X-Columns'));
 const group=catalog.find(row=>row.symbol===symbol).indicators[period];
 const names=group?.names??[];
 if((count!==7&&count!==18+names.length+(group?.plots?.length??0)+2*(group?.childSignals?.length??0)+confirmationColumns)||raw.length%count)throw Error('Invalid bar data');
 const n=raw.length/count;
 if(!n)throw Error('Seçilen periyotta bar bulunamadı.');
 let trades=null;
 if(count>=18){
  trades=readAnalysis(response,raw.subarray(7*n),n,group);
 }
  return {values:raw.subarray(0,6*n),turnover:raw.subarray(6*n,7*n),trades,precision:Number(response.headers.get('X-Precision'))};

}
async function load(symbol,period){
 const choices=available.get(symbol);
 if(!choices)return;
 if(!choices.includes(period))period=choices[0];
 dismissRuler();
 clearZoom();
 stopCsvPick();csvInterval=null;
 const seq=++token;clearTimeout(job);
 const anchor=N&&symbol===sym&&viewEnd<N?time(Math.floor((viewStart+viewEnd-1)/2)):null;cancelAnimationFrame(pending);drag=requested=null;pending=0;tip.hidden=true;
 busy=true;loaded=false;syncHistory();$('busy').textContent=symbol+' yükleniyor…';
 controller?.abort();controller=new AbortController();
 let result;
 try{
  result=await readBars(symbol,period,controller.signal);
  if(zz)await zz.load();
 }catch(err){
  if(seq!==token)return;
  busy=false;loaded=!!N;syncHistory();
  $('busy').textContent=symbol+' · '+(err instanceof TypeError?'AlgoTrade.Console bağlantısını kontrol edin.':err.message);
  if(N)setTimeout(()=>{if(seq===token)$('busy').textContent=''},5000);
  return;
 }
 if(seq!==token)return;
 prepareBarChange();
 if(symbol!==sym)prefs.baseLevel=null;
 sym=symbol;tf=period;loadDividers();key='algo-draw-v1-'+sym+'-'+tf;
 $('symbolName').textContent=sym;
 showPeriods();
 updateInstrument();
 resetTool();
 clearLocalIndicators();
 manager.clear();sourceData=data=result.values;turnoverData=result.turnover;
 const row=currentRow();
 const cached=row.periodStrategy&&executionMode!=='DefaultOnly'?periodResults.get(periodKey(sym,tf)):null;
 if(row.periodStrategy)setPeriodAnalysis(cached??result.trades);
 else analysis=result.trades;
 if(cached)notifyPeriod(cached.strategyName+' · '+sym+' · '+tf+' · Önbellekten ✓');
 const precision=result.precision;
 fmt=new Intl.NumberFormat('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:precision});
 for(const s of [h.series,alternate])s?.applyOptions({priceFormat:{type:'price',precision,minMove:10**-precision}});
 if(layoutReady)prefs.brickSize=0;
 $('brickSize').value=prefs.brickSize||'';
 if(prefs.kind==='renko'){
  try{data=renko(sourceData,prefs.brickSize,precision)}
  catch(err){
   prefs.kind='candle';showKind('candle');$('renkoControls').hidden=true;
   h.series.applyOptions({wickVisible:true});alert(err.message+' Mum grafiğine dönüldü.');
  }
 }
 ts.applyOptions({timeVisible:intraday()});busy=false;refreshBars(anchor);
 past.length=future.length=0;
 $('busy').textContent='';restoreDrawings();
 drawingState=manager.exportJSON();
 loaded=true;syncHistory();
 markLastUpdate();
 updateExecution();runPeriodMode();

 if(!$('watchPanel').hidden){drawWatch();if(!watchQuotes.has(sym))refreshWatch()}
 if(!layoutReady){savedState=layoutState();layoutReady=true}
 updateLayoutStatus();
}
const search=$('symbolSearch'),query=$('symbolQuery'),matches=$('matches');
const marketTypes=new Map([
 ['IMKBH',['Hisse','#b9384a']],['VIP',['VİOP','#6154b2']],['FX',['Fx','#217b97']],
 ['CRP',['Kripto','#ac6616']],['IMKBX',['Endeks','#24795f']],['DFN',['Yurt Dışı','#4167ae']],
 ['KIYM',['Kıymetli Madenler','#917236']]
]);

const flags=new Set();
try{for(const name of JSON.parse(localStorage.getItem('pylight-flags')||'[]'))flags.add(name)}catch{}
function updateFlag(){
 const marked=flags.has(sym);
 $('plotFlag').setAttribute('aria-pressed',String(marked));
 $('plotFlag').title=marked?'İşareti kaldır':'Sembolü işaretle';
 $('plotFlag').setAttribute('aria-label',$('plotFlag').title);
}
const watermark=L.createTextWatermark(h.series.getPane(),{visible:false,lines:[]});
const watermarkButton=$('toggleWatermark');
watermarkButton.setAttribute('aria-pressed',String(chartSettings.ShowWatermark===1));
function updateWatermark(){
 const visible=watermarkButton.getAttribute('aria-pressed')==='true';
 const period=intraday()?(+tf%60===0?+tf/60+' saat':+tf+' dk'):$('period').querySelector('.on').title;
 watermark.applyOptions({visible,lines:[
  {text:sym,color:'rgba(170,198,232,0.16)',fontSize:68,fontFamily:'Segoe UI',fontStyle:'bold'},
  {text:period,color:'rgba(170,198,232,0.25)',fontSize:32,fontFamily:'Segoe UI'}
 ]});
 watermarkButton.title=visible?'Filigranı gizle':'Filigranı göster';
 watermarkButton.setAttribute('aria-label',watermarkButton.title);
}
watermarkButton.onclick=()=>{
 const visible=watermarkButton.getAttribute('aria-pressed')!=='true';
 watermarkButton.setAttribute('aria-pressed',String(visible));
 updateWatermark();
};
function updateInstrument(){
 updateWatermark();
 const [market,name]=instrumentInfo[sym]??[markets[sym],sym==='THYAO'?'TÜRK HAVA YOLLARI A.O.':sym];
 const exchange=({IMKBH:'BIST',IMKBX:'BIST',VIP:'VİOP',FX:'Fx'})[market]||market;
 const period=intraday()?tf:$('period').querySelector('.on')?.textContent;
 $('instrumentName').textContent=name;
 $('instrumentMarket').textContent=['',period,exchange].filter(v=>v!=null).join(' · ');
 $('instrumentBadge').textContent=sym[0];
 $('instrumentBadge').style.background=marketTypes.get(market)?.[1]||'#425b81';
 $('plotSymbol').title=sym+' · '+name+' — Sembolü değiştir';
 $('symbolActionTitle').textContent=sym;
 updateFlag();
}
function setStudyFold(folded){
 document.body.classList.toggle('studiesFolded',folded);
 const button=$('foldStudies');
 button.setAttribute('aria-expanded',String(!folded));
 button.title=folded?'Gösterge başlıklarını göster':'Gösterge başlıklarını gizle';
 button.setAttribute('aria-label',button.title);
}
$('foldStudies').onclick=()=>{
 setStudyFold(!document.body.classList.contains('studiesFolded'));
 updateLayoutStatus();
};
$('plotFlag').onclick=()=>{
 if(flags.has(sym))flags.delete(sym);else flags.add(sym);
 updateFlag();
 try{localStorage.setItem('pylight-flags',JSON.stringify([...flags]))}catch{}
 blueList.names.splice(0,blueList.names.length,...cleanNames([...flags]));
 if(currentList===blueList){drawWatch();refreshWatch()}
};
$('plotSymbol').onclick=()=>openSearch();
$('symbolActions').addEventListener('beforetoggle',e=>{
 if(e.newState!=='open')return;
 $('expandPrice').textContent=maximized?'Panelleri geri yükle':'Paneli büyüt';
 $('expandPrice').disabled=c.panes().length<2;
 $('copySymbol').textContent='Sembol kodunu kopyala';
 placeMenus();
});
$('replaceSymbol').onclick=()=>{$('symbolActions').hidePopover();openSearch()};
$('copySymbol').onclick=async()=>{
 try{await navigator.clipboard.writeText(sym);$('copySymbol').textContent='Kopyalandı'}
 catch{$('copySymbol').textContent='Kopyalanamadı · '+sym}
};
$('expandPrice').onclick=()=>{$('symbolActions').hidePopover();togglePane(priceIndex)};
// Leave room below the table only when it wraps underneath the symbol.
let legendFrame=null;
function alignLegend(){
 legendFrame=null;
 const display=$('priceDisplay');
 if(!display.classList.contains('beside'))return;
 const symbol=$('plotSymbol').getBoundingClientRect();
 const table=$('ohlc').getBoundingClientRect();
 display.classList.toggle('sameLine',table.top<symbol.bottom&&table.left-symbol.left>=200);
}
const legendObserver=new ResizeObserver(()=>{
 // Apply height changes after the browser finishes delivering resize notifications.
 if(legendFrame===null)legendFrame=requestAnimationFrame(alignLegend);
});
for(const id of ['legend','plotSymbol','priceDisplay','ohlc'])legendObserver.observe($(id));
function showPriceTable(visible){
 $('showOhlc').checked=visible;
 const mode=$('infoView').value,table=$('ohlc'),display=$('priceDisplay');
 display.className=mode;
 if(mode==='below')$('legend').after(table);
 else display.append(table);
 table.hidden=!visible||mode==='vertical';
 $('verticalInfo').hidden=!visible||mode!=='vertical';
 const button=$('foldOhlc');
 button.setAttribute('aria-controls',mode==='vertical'?'verticalInfo':'ohlc');
 button.setAttribute('aria-expanded',String(visible));
 button.title=visible?'Fiyat tablosunu gizle':'Fiyat tablosunu göster';
 button.setAttribute('aria-label',button.title);
}
$('infoView').onchange=()=>{showPriceTable(true);if(loaded)label(lastVisible);updateLayoutStatus()};
$('foldOhlc').onclick=()=>{showPriceTable(!$('showOhlc').checked);updateLayoutStatus()};
$('showOhlc').onchange=e=>{showPriceTable(e.target.checked);updateLayoutStatus()};
const symbols=Object.keys(markets);
let activeIndex=-1,addingSymbol=false,market='',prefilled=false;
function drawMarkets(){
 const codes=new Set(Object.values(markets));
 const ordered=[...marketTypes.keys()].filter(code=>codes.has(code));
 ordered.push(...[...codes].filter(code=>!marketTypes.has(code)).sort());
 if(!codes.has(market))market='';
 $('marketFilters').replaceChildren(...['',...ordered].map(code=>{
  const button=document.createElement('button');
  button.textContent=code?(marketTypes.get(code)?.[0]||code):'Tümü';
  button.setAttribute('aria-pressed',String(code===market));
  button.onclick=()=>{
   market=code;
   if(prefilled){query.value='';prefilled=false}
   for(const item of $('marketFilters').children)item.setAttribute('aria-pressed',String(item===button));
   filterSymbols();query.focus();
  };
  return button;
 }));
}
function highlight(index){
 const rows=matches.children;
 if(!rows.length){query.removeAttribute('aria-activedescendant');activeIndex=-1;return}
 rows[activeIndex]?.setAttribute('aria-selected','false');
 activeIndex=(index+rows.length)%rows.length;
 const row=rows[activeIndex];
 row.setAttribute('aria-selected','true');
 query.setAttribute('aria-activedescendant',row.id);
 row.scrollIntoView({block:'nearest'});
}
function filterSymbols(){
 const term=query.value.trim().toUpperCase().replaceAll('İ','I');
 const found=symbols.filter(name=>(!market||markets[name]===market)&&name.toUpperCase().includes(term));
 found.sort((a,b)=>Number(b.toUpperCase().startsWith(term))-Number(a.toUpperCase().startsWith(term))||a.localeCompare(b));
 $('clearQuery').disabled=!query.value;
 matches.replaceChildren(...found.map((name,i)=>{
  const row=document.createElement('div'),title=document.createElement('b'),info=document.createElement('small');
  row.id='match-'+i;row.setAttribute('role','option');row.dataset.symbol=name;
  const code=markets[name],[type,color]=marketTypes.get(code)||[code,'#546273'];
  const badge=document.createElement('span'),details=document.createElement('div'),venue=document.createElement('span');
  row.style.setProperty('--accent',color);
  badge.className='badge';badge.textContent=name[0];badge.setAttribute('aria-hidden','true');
  title.textContent=name;info.textContent=type;venue.className='venue';venue.textContent=code;
  if(name===sym&&loaded){row.className='current';row.title='Grafikte açık'}
  details.append(title,info);row.append(badge,details,venue);return row;
 }));
 $('noMatch').hidden=!!found.length;
 highlight(term?0:Math.max(0,found.indexOf(sym)));
}
async function openSearch(text='',adding=false){

 addingSymbol=adding;market='';prefilled=!adding&&!text;
 query.placeholder=adding?'Sembol ekle':'Sembol ara';
 search.setAttribute('aria-label',query.placeholder);
 query.value=prefilled?sym:text;
 search.showModal();query.focus();if(prefilled)query.select();
 drawMarkets();filterSymbols();

}
function chooseSymbol(row){
 if(!row)return;
 search.close();
 if(addingSymbol==='watch'){
  const name=row.dataset.symbol;
  addWatchSymbol(name);return;
 }
 if(addingSymbol){
  // The comparison renderer will consume this selection in a later step.
  search.dispatchEvent(new CustomEvent('symbol-add',{detail:row.dataset.symbol,bubbles:true}));
  return;
 }
 if(row.dataset.symbol!==sym||!loaded)load(row.dataset.symbol,tf);
}
$('symbolButton').onclick=()=>openSearch();
$('addSymbol').onclick=()=>openSearch('',true);
$('closeSearch').onclick=()=>search.close();
$('clearQuery').onclick=()=>{prefilled=false;query.value='';filterSymbols();query.focus()};
search.onclick=e=>{
 if(e.target!==search)return;
 const r=search.getBoundingClientRect();
 if(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)search.close();
};
matches.onclick=e=>chooseSymbol(e.target.closest('[role=option]'));
query.oninput=()=>{prefilled=false;filterSymbols()};
window.addEventListener('keydown',e=>{
 if(library.open||$('csvDialog').open||$('listBrowser').open||$('watchForm').open){e.stopImmediatePropagation();return}
 if(e.shiftKey&&e.code==='KeyW'&&!e.altKey&&!e.ctrlKey&&!e.metaKey&&!e.repeat&&!document.querySelector('dialog[open]')&&!e.target.closest('input,textarea,[contenteditable]')){
  e.preventDefault();e.stopImmediatePropagation();browseWatch();return;
 }
 if(search.open){
  e.stopImmediatePropagation();
  if(e.isComposing||e.target!==query)return;
  if(e.key==='Enter'){e.preventDefault();chooseSymbol(matches.children[activeIndex])}
  if(e.key==='ArrowDown'||e.key==='ArrowUp'){
   e.preventDefault();highlight(activeIndex+(e.key==='ArrowDown'?1:-1));
  }
  return;
 }
 if(!loaded||busy||e.ctrlKey||e.altKey||e.metaKey||e.isComposing||manager.tool()||
    e.target.closest('input,select,textarea,[contenteditable]')||!/^\p{L}$/u.test(e.key))return;
 e.preventDefault();e.stopImmediatePropagation();openSearch(e.key);
},true);
$('period').onclick=e=>{if(!e.target.disabled&&e.target.dataset.k&&e.target.dataset.k!==tf)load(sym,e.target.dataset.k)};
const datePicker=$('date'),dateText=$('dateText');
const dateUnits=[
 ['s','Sa','Saat',24],['d','G','Gün',30],['w','H','Hafta',12],['m','A','Ay',12],['y','Y','Yıl',20]
];
const dateChoices=$('dateChoices'),customSpan=$('dateCustom').querySelector('input');
const spanStorage='algotrade.quickDates.v1';
let selectedUnit=null;
const spanValues={};
try{Object.assign(spanValues,JSON.parse(localStorage.getItem(spanStorage)))}catch{}
function setSpan(unit,count){
 const [id,suffix,name]=unit;
 spanValues[id]=count;
 const button=$('quick-'+id);
 button.textContent=count+suffix;
 button.title='Son '+count+' '+(id==='d'?'işlem günü':name.toLowerCase());
 button.dataset.span=count+id;
}
function chooseSpan(count){
 setSpan(selectedUnit,count);
 try{localStorage.setItem(spanStorage,JSON.stringify(spanValues))}catch{}
 dateChoices.hidePopover();
 $('quick-'+selectedUnit[0]).click();
}
function openSpanMenu(unit,anchor){
 if(dateChoices.matches(':popover-open')){
  dateChoices.hidePopover();
  if(selectedUnit===unit)return;
 }
 selectedUnit=unit;
 const [id,suffix,name,max]=unit;
 const grid=$('dateGrid');
 dateChoices.querySelector('strong').textContent=name;
 grid.replaceChildren();
 for(let n=1;n<=max;n++){
  const option=document.createElement('button');
  option.textContent=n+suffix;
  option.classList.toggle('on',spanValues[id]===n);
  option.onclick=()=>chooseSpan(n);
  grid.append(option);
 }
 customSpan.value=spanValues[id];
 const rect=anchor.getBoundingClientRect();
 dateChoices.style.left=clamp(rect.left,4,Math.max(4,innerWidth-266))+'px';
 dateChoices.style.bottom=innerHeight-rect.top+6+'px';
 dateChoices.showPopover({source:anchor});
}
for(const unit of dateUnits){
 const [id,,name]=unit;
 const group=document.createElement('div'),apply=document.createElement('button'),arrow=document.createElement('button');
 group.className='datePair';apply.id='quick-'+id;
 arrow.textContent='▾';arrow.title=name+' seç';arrow.setAttribute('aria-label',arrow.title);
 arrow.setAttribute('aria-controls','dateChoices');
 arrow.onclick=()=>openSpanMenu(unit,arrow);
 group.append(apply,arrow);
 $('quickDates').insertBefore(group,$('quickDates').querySelector('[data-span="ytd"]'));
 const n=spanValues[id];
 setSpan(unit,Number.isInteger(n)&&n>0&&n<=9999?n:1);
}
$('dateCustom').onsubmit=e=>{e.preventDefault();chooseSpan(customSpan.valueAsNumber)};
function quickDateStart(span){
 const last=new Date(time(N-1)*1000);
 if(span==='ytd')return seek(Date.UTC(last.getUTCFullYear(),0,1)/1000);
 const unit=span.slice(-1),count=parseInt(span,10);
 if(unit==='s'||unit==='w')return seek(time(N-1)-count*(unit==='s'?3600:604800)+1);
 if(unit==='d'){
  let start=N;
  for(let days=count;days>0&&start>0;days--){
   start=seek(Math.floor(time(start-1)/86400)*86400);
  }
  return start;
 }
 const dayOfMonth=last.getUTCDate();
 last.setUTCDate(1);
 last.setUTCMonth(last.getUTCMonth()-count*(unit==='y'?12:1));
 const endOfMonth=new Date(Date.UTC(last.getUTCFullYear(),last.getUTCMonth()+1,0));
 last.setUTCDate(Math.min(dayOfMonth,endOfMonth.getUTCDate()));
 return seek(last.getTime()/1000);
}
$('quickDates').onclick=e=>{
 if(!loaded||busy||drag||!N)return;
 const button=e.target.closest('button');
 if(!button)return;
 const span=button.dataset.span;
 if(button.id==='quickCalendar'){
  if(datePicker.showPicker)datePicker.showPicker();
  else dateText.select();
 }else if(span){
  if(span==='full')$('fullData').click();
  else{
   const offset=quickDateStart(span);
   applyViewRange({mode:'range',offset,count:N-offset,exactStart:true});
  }
  activeDate?.button.removeAttribute('aria-pressed');
  activeDate={button,start:viewStart,end:viewEnd,data};
  button.setAttribute('aria-pressed','true');
 }
};
datePicker.onchange=()=>{
 if(!busy&&datePicker.value)go(seek(Date.parse(datePicker.value)/1000));
};
dateText.onkeydown=e=>{
 if(e.key==='Escape')dateText.value=datePicker.value.split('-').reverse().join('.');
 if(e.key==='Enter'||e.key==='Escape')dateText.blur();
};
dateText.onchange=()=>{
 const value=dateText.value.trim().split('.').reverse().join('-');
 const t=Date.parse(value)/1000;
 if(!busy&&Number.isFinite(t)&&iso(t)===value&&value>=datePicker.min&&value<=datePicker.max){
  go(seek(t));
 }else dateText.value=datePicker.value.split('-').reverse().join('.');
};
$('reset').onclick=()=>{
 if(appliedView)applyViewRange(appliedView);
 else{clearZoom();h.series.priceScale().applyOptions({autoScale:true});go((viewStart+viewEnd)/2,normalSpan())}
};
const plotNav=$('plotNav');
function hidePlotNav(){plotNav.classList.remove('near')}
// Detect proximity without placing an invisible hit area over the chart.
window.addEventListener('pointermove',e=>{
 if(e.buttons&&plotNav.contains(e.target))return;
 const bottom=innerHeight-e.clientY;
 const chartRect=$('container').getBoundingClientRect();
 const near=Math.abs(e.clientX-chartRect.left-chartRect.width/2)<155&&bottom>42&&bottom<154;
 plotNav.classList.toggle('near',near&&loaded&&!drag&&!manager.tool()&&!e.buttons&&
  !search.open&&!library.open&&!$('replay').matches(':popover-open'));
},{passive:true});
document.documentElement.addEventListener('pointerleave',hidePlotNav);
window.addEventListener('blur',hidePlotNav);
$('replay').addEventListener('beforetoggle',hidePlotNav);
plotNav.onclick=e=>navigatePlot(e.target.closest('button')?.dataset.nav);
function navigatePlot(action){
 if(!action||!loaded||busy||drag||!N)return;
 flush();
 if(action==='latest'||action==='first'){panChart(action==='latest'?'last':'first');return}
 if(action==='reset'){$('reset').click();return}
 const span=viewEnd-viewStart,center=(viewStart+viewEnd)/2;
 if(action==='in'||action==='out'){
  const size=action==='in'?Math.floor(span*.8):Math.ceil(span*1.25);
  go(center,size);
 }else{
  panChart(action==='left'?-1:1);
 }
};
function sideEl(tag,text='',cls=''){
 const el=document.createElement(tag);el.className=cls;el.textContent=text;return el;
}
function sideBadge(name){
 const badge=sideEl('i',name.slice(0,1),'sideBadge');
 badge.style.background=marketTypes.get(instrumentInfo[name]?.[0]||markets[name])?.[1]||'#40526e';
 return badge;
}
const watchKey='algotrade-watch';
let watchNames=symbols.slice();

try{
 const saved=JSON.parse(localStorage.getItem(watchKey));
 if(Array.isArray(saved))watchNames=[...new Set(saved.filter(name=>Object.hasOwn(instrumentInfo,name)))];
}catch{}
let watchEdit=false,watchSeq=0,watchQuotes=new Map();
const watchFold=new Set();
const watchStore=watchKey+'-lists';
const cleanNames=items=>[...new Set(items.filter(name=>typeof name==='string'&&Object.hasOwn(instrumentInfo,name)))];
const makeList=(type,name,names=[],sections=[])=>({type,name,names,sections});
const listCatalog=new Map();
function addListEntry(item){listCatalog.set(item.name,item);return item}
const defaultList=addListEntry(makeList('user','Watchlist',watchNames));
const redList=addListEntry(makeList('flag','Kırmızı liste'));
const blueList=addListEntry(makeList('flag','Açık mavi liste',cleanNames([...flags])));
const marketListLabels={IMKBH:'BIST Hisseleri',IMKBX:'BIST - Endeksler (Tüm)',VIP:'BIST Vadeliler',FX:'Döviz',CRP:'Kripto',DFN:'Yabancı Endeksler',KIYM:'Kıymetli Madenler'};
for(const [name,[market]] of Object.entries(instrumentInfo)){
 const title=marketListLabels[market];
 if(!title)continue;
 const entry=listCatalog.get(title)||addListEntry(makeList('market',title));
 entry.names.push(name);
}
let recentLists=[defaultList.name],watchTarget=null;
try{
 const saved=JSON.parse(localStorage.getItem(watchStore));
 if(saved&&Array.isArray(saved.lists)&&Array.isArray(saved.recent)){
  listCatalog.delete(defaultList.name);
  for(const item of saved.lists){
   if(!item?.name||!Array.isArray(item.names))continue;
   if(item.name===redList.name)redList.names=cleanNames(item.names);
   else if(!listCatalog.has(item.name)){
    const sections=(item.sections||[]).map(s=>({title:s.title,names:cleanNames(s.names)}));
    addListEntry(makeList('user',item.name,cleanNames(item.names),sections));
   }
  }
  recentLists=saved.recent.filter(name=>listCatalog.has(name));
 }
}catch{}
let currentList=listCatalog.get(recentLists[0])||listCatalog.values().next().value;
const watchMenu=$('watchMenu'),listBrowser=$('listBrowser'),watchForm=$('watchForm');
function saveWatch(){
 try{
  const lists=[...listCatalog.values()].filter(item=>item.type==='user'||item===redList);
  localStorage.setItem(watchStore,JSON.stringify({lists,recent:recentLists}));
 }catch{alert('İzleme listeleri tarayıcıya kaydedilemedi.')}
}
function setWatch(item,refresh=true){
 currentList=item;watchNames=item.names;watchTarget=null;watchFold.clear();
 recentLists=[item.name,...recentLists.filter(n=>n!==item.name)].slice(0,5);
 $('watchName').textContent=item.name;
 $('watchEdit').disabled=$('watchAdd').disabled=item.type==='market';
 watchEdit=false;$('watchEdit').textContent='•••';$('watchEdit').title='Listeyi düzenle';
 if(!refresh)return;
 saveWatch();$('watchRows').scrollTop=0;
 if($('watchPanel').hidden)openDock('watchPanel');
 else{drawWatch();refreshWatch()}
}
setWatch(currentList,false);
function updateWatchFlags(){
 if(currentList!==blueList)return;
 for(const name of [...flags])if(Object.hasOwn(instrumentInfo,name))flags.delete(name);
 for(const name of watchNames)flags.add(name);
 updateFlag();
 try{localStorage.setItem('pylight-flags',JSON.stringify([...flags]))}catch{}
}
function addWatchSymbol(name){
 if(!watchNames.includes(name))watchNames.push(name);
 for(const s of currentList.sections)s.names=s.names.filter(n=>n!==name);
 if(watchTarget)watchTarget.names.push(name);
 watchFold.delete(watchTarget||markets[name]);watchTarget=null;
 updateWatchFlags();saveWatch();drawWatch();refreshWatch();
}
function removeWatchSymbol(name){
 watchNames.splice(watchNames.indexOf(name),1);
 for(const s of currentList.sections)s.names=s.names.filter(n=>n!==name);
 updateWatchFlags();saveWatch();drawWatch();
}
const listTabs=[...document.querySelectorAll('#listMain nav button')];
function renderListBrowser(active=listTabs[1].getAttribute('aria-pressed')==='true'){
 listTabs.forEach((t,i)=>t.setAttribute('aria-pressed',String(i===Number(active))));
 const term=$('listQuery').value.trim().toLocaleLowerCase('tr-TR'),result=$('listResults');
 result.replaceChildren();
 const groups=active?[['market','Etkin listeler']]:[['flag','İşaretli listeler'],['user','Oluşturulan listeler']];
 for(const [type,label] of groups){
  const entries=[...listCatalog.values()].filter(l=>l.type===type&&l.name.toLocaleLowerCase('tr-TR').includes(term));
  if(!entries.length)continue;
  if(type!=='flag')entries.sort((a,b)=>a.name.localeCompare(b.name,'tr'));
  const title=sideEl('h4',label.toLocaleUpperCase('tr-TR'));
  if(!result.childElementCount)title.append(sideEl('small','SEMBOLLER'));
  result.append(title);
  for(const item of entries){
   const button=sideEl('button','','listChoice');
   if(type==='flag'){
    const flag=sideEl('i');flag.style.background=item===redList?'#ff5057':'#00cce7';button.append(flag);
   }
   button.append(sideEl('span',item.name),sideEl('small',String(item.names.length)));
   button.classList.toggle('current',item===currentList);
   button.onclick=()=>{listBrowser.close();setWatch(item)};
   result.append(button);
  }
 }
 if(!result.childElementCount)result.append(sideEl('p','Eşleşen liste bulunamadı.','sideNote'));
}
function browseWatch(){
 watchMenu.hidePopover();$('listQuery').value='';renderListBrowser(currentList.type==='market');
 listBrowser.showModal();$('listQuery').focus();
}
listTabs.forEach((tab,i)=>tab.onclick=()=>renderListBrowser(i===1));
$('listClose').onclick=()=>listBrowser.close();
$('listQuery').oninput=()=>renderListBrowser();
$('listQuery').onkeydown=e=>{if(e.key==='Enter')$('listResults').querySelector('button')?.click()};
listBrowser.onclick=e=>{
 const r=listBrowser.getBoundingClientRect();
 if(e.target===listBrowser&&(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom))listBrowser.close();
};
function watchPrompt(action,imported=[],fileName=''){
 const input=watchForm.querySelector('input'),msg=watchForm.querySelector('p');
 watchForm.querySelector('h2').textContent=({copy:'Kopya oluştur',rename:'Yeniden adlandır',section:'Bölüm ekle',new:'Yeni liste oluştur',upload:'Listeyi yükle'})[action];
 input.value=action==='copy'?currentList.name+' kopyası':action==='rename'?currentList.name:fileName;
 input.placeholder=action==='section'?'Bölüm adı':'Liste adı';
 msg.textContent=action==='upload'?imported.length+' sembol bulundu.':'';
 watchForm.querySelector('form').onsubmit=e=>{
  e.preventDefault();const name=input.value.trim();
  if(!name){msg.textContent='Ad girin.';return}
  if(action==='section'){
   if(currentList.sections.some(s=>s.title===name)){msg.textContent='Bölüm zaten var.';return}
   currentList.sections.push({title:name,names:[]});saveWatch();drawWatch();
   $('watchRows').scrollTop=$('watchRows').scrollHeight;
  }else{
   if([...listCatalog.values()].some(l=>!(action==='rename'&&l===currentList)&&l.name.localeCompare(name,'tr',{sensitivity:'accent'})===0)){
    msg.textContent='Bu ad zaten kullanılıyor.';return;
   }
   if(action==='rename'){
    listCatalog.delete(currentList.name);currentList.name=name;
    recentLists=recentLists.filter(n=>listCatalog.has(n));setWatch(addListEntry(currentList));
   }else{
    const copy=action==='copy';
    setWatch(addListEntry(makeList('user',name,copy?[...watchNames]:imported,copy?structuredClone(currentList.sections):[])));
   }
  }
  watchForm.close();
 };
 watchForm.showModal();input.select();
}
watchForm.querySelector('button').onclick=()=>watchForm.close();
$('watchFile').onchange=async e=>{
 const file=e.target.files[0];e.target.value='';if(!file)return;
 if(file.size>2000000){alert('Liste dosyası 2 MB sınırını aşıyor.');return}
 const tokens=(await file.text()).split(/[;,\s]+/).map(t=>t.replaceAll('"','').split(':').at(-1).toUpperCase());
 const names=cleanNames(tokens);
 if(!names.length){alert('Dosyada mevcut sembollerle eşleşen kayıt bulunamadı.');return}
 watchPrompt('upload',names,file.name.replace(/\.[^.]+$/,''));
};
for(const row of watchMenu.querySelectorAll('[data-path]')){
 row.insertAdjacentHTML('afterbegin','<svg viewBox="0 0 24 24"><path d="'+row.dataset.path+'"/></svg>');
}
watchMenu.onclick=e=>{
 const action=e.target.closest('button')?.dataset.act;if(!action)return;
 watchMenu.hidePopover();
 if(action==='open')browseWatch();
 else if(action==='upload')$('watchFile').click();
 else if(action==='clear'){
  if(confirm(currentList.name+' listesindeki bütün semboller ve bölümler kaldırılsın mı?')){
   watchNames.length=currentList.sections.length=0;updateWatchFlags();saveWatch();drawWatch();
  }
 }else watchPrompt(action);
};
$('watchTitle').popoverTargetElement=watchMenu;
$('watchTitle').onclick=e=>{
 e.preventDefault();
 if(watchMenu.matches(':popover-open')){watchMenu.hidePopover();return}
 const recent=$('watchRecent');recent.replaceChildren();
 for(const name of recentLists){
  const button=sideEl('button');button.append(sideEl('span',name));button.classList.toggle('current',name===currentList.name);
  button.onclick=()=>{watchMenu.hidePopover();setWatch(listCatalog.get(name))};recent.append(button);
 }
 for(const key of ['rename','section','clear'])watchMenu.querySelector('[data-act="'+key+'"]').disabled=currentList.type!=='user';
 const rect=$('watchTitle').getBoundingClientRect();
 watchMenu.style.left=Math.max(4,Math.min(rect.left,innerWidth-220))+'px';
 watchMenu.style.top=rect.bottom+4+'px';watchMenu.style.maxHeight=Math.max(60,innerHeight-rect.bottom-10)+'px';
 watchMenu.showPopover({source:$('watchTitle')});
};
watchMenu.ontoggle=()=>{ $('watchTitle').setAttribute('aria-expanded',String(watchMenu.matches(':popover-open'))) };
window.addEventListener('resize',()=>watchMenu.hidePopover());
function watchNum(value,signed=false){
 return value==null||!Number.isFinite(value)?'—':value.toLocaleString('en-US',{useGrouping:false,minimumFractionDigits:2,maximumFractionDigits:Math.abs(value)<100?5:2,signDisplay:signed?'exceptZero':'auto'});
}
function quoteFields(name){
 const [last,prev]=watchQuotes.get(name)||[];
 const diff=last!=null&&prev!=null?last-prev:null;
 return [watchNum(last),watchNum(diff),prev?watchNum(diff*100/prev)+'%':'—',diff>0?'up':diff<0?'down':''];
}
function drawWatch(){
 const rows=$('watchRows'),detail=$('watchDetail'),groups=new Map();
 const scroll=rows.scrollTop;
 const grouped=new Set(currentList.sections.flatMap(s=>s.names));
 for(const name of watchNames){
  if(grouped.has(name))continue;
  const market=instrumentInfo[name]?.[0]||markets[name];
  if(!groups.has(market))groups.set(market,[]);
  groups.get(market).push(name);
 }
 for(const group of currentList.sections)groups.set(group,group.names);
 rows.replaceChildren();
 for(const [market,names] of groups){
  const section=sideEl('details');section.open=!watchFold.has(market);
  const heading=sideEl('summary',market?.title||marketTypes.get(market)?.[0]||market);
  if(market?.title){
   const add=sideEl('button','＋','sectionAdd');add.title='Bölüme sembol ekle';
   add.onclick=e=>{e.preventDefault();watchTarget=market;openSearch('','watch')};
   heading.append(add);
  }
  section.append(heading);
  section.ontoggle=()=>{if(section.isConnected)section.open?watchFold.delete(market):watchFold.add(market)};
  for(const name of names){
   const [last,diff,pct,dir]=quoteFields(name),row=sideEl('button','','quote '+dir+(name===sym?' active':''));
   const symbol=sideEl('span');symbol.append(sideBadge(name),sideEl('b',name));
   row.append(symbol,sideEl('span',last),sideEl('span',diff),sideEl('span',watchEdit?'×':pct));
   row.title=watchEdit?name+' · Listeden kaldır':(instrumentInfo[name]?.[1]||name);
   row.onclick=()=>{
    if(watchEdit)removeWatchSymbol(name);
    else if(name!==sym||!loaded)load(name,tf);
   };
   section.append(row);
  }
  rows.append(section);
 }
 if(!watchNames.length)rows.append(sideEl('p','＋ ile sembol ekleyin.','sideNote'));
 rows.scrollTop=scroll;
 const [price,diff,pct,dir]=quoteFields(sym);
 const [,,volume,average,date]=watchQuotes.get(sym)||[];
 const head=sideEl('div','','sideHead');head.append(sideBadge(sym),sideEl('b',sym));
 const headline=sideEl('h2',price+'  ');
 headline.append(sideEl('small',(dir==='up'?'+':'')+diff+'  '+pct,dir==='up'?'positive':dir==='down'?'negative':''));
 const vol=sideEl('div','','sideLine');
 vol.append(sideEl('span','Hacim '+(volume==null?'—':measureVolume(volume))),sideEl('span','Ort. hacim (30G) '+(average==null?'—':measureVolume(average))));
 const track=sideEl('div','','volumeTrack'),fill=sideEl('div');
 fill.style.width=(volume+average?volume/(volume+average)*100:0)+'%';track.append(fill);
 detail.replaceChildren(head,sideEl('p',instrumentInfo[sym]?.[1]||sym),headline,sideEl('p',date?'Günlük kapanış · '+date:'Günlük veri yok'),vol);
 if(volume+average)detail.append(track);
}
async function refreshWatch(){
 const seq=++watchSeq,names=[...new Set([sym,...watchNames])];
 const quotes=new Map();
 $('watchRefresh').disabled=true;
 try{

   for(let i=0;i<names.length;i+=50){
    if(seq!==watchSeq||$('watchPanel').hidden)return;
    const args=new URLSearchParams();
    for(const name of names.slice(i,i+50))args.append('symbol',name);
    const response=await fetch('/watch?'+args);
    if(!response.ok)throw Error();
    for(const [name,quote] of Object.entries(await response.json()))quotes.set(name,quote);
   }

  if(seq===watchSeq){watchQuotes=quotes;drawWatch()}
 }catch{
  if(seq===watchSeq)$('watchDetail').textContent='Günlük veriler alınamadı. AlgoTrade.Console bağlantısını kontrol edin.';
 }finally{if(seq===watchSeq)$('watchRefresh').disabled=false}
}
$('watchEdit').onclick=()=>{
 watchEdit=!watchEdit;$('watchEdit').textContent=watchEdit?'✓':'•••';
 $('watchEdit').title=watchEdit?'Düzenlemeyi bitir':'Listeyi düzenle';drawWatch();
};
$('watchAdd').onclick=()=>{watchTarget=null;openSearch('','watch')};
$('watchRefresh').onclick=refreshWatch;
function treeRow(name,value='',path='M2 16l6-7 6 5 8-8'){
 const row=sideEl('div','','sideLine');
 row.innerHTML='<svg viewBox="0 0 24 24"><path d="'+path+'"/></svg>';
 row.append(sideEl('span',name),sideEl('strong',value));return row;
}
const eyeOff=studyIcons.eye+'M3 3l18 18';
const lockBody='M5 10h14v11H5ZM12 14v3';
function treeAction(row,title,path,run,pinned=false){
 const button=sideEl('button','','treeAction'+(pinned?' pinned':''));
 button.title=title;button.setAttribute('aria-label',title);
 button.innerHTML='<svg aria-hidden="true" viewBox="0 0 24 24"><path d="'+path+'"/></svg>';
 button.onclick=e=>{e.stopPropagation();run()};
 row.lastChild.append(button);
}
function studyTreeRow(id){
 const item=treeRow(studyName(id)),hidden=!prefs[id]||!!styles[id].hidden;
 item.classList.toggle('dim',hidden);
 treeAction(item,hidden?'Göster':'Gizle',hidden?eyeOff:studyIcons.eye,()=>studyRows[id].eye.click(),hidden);
 treeAction(item,'Kaldır',studyIcons.remove,()=>studyRows[id].remove.click());
 return item;
}

function placementTreeRow(copy){
 const row=treeRow(placementName(copy.item)+' · '+panelTitle(copy.target));
 row.classList.toggle('dim',copy.hidden);
 treeAction(row,copy.hidden?'Göster':'Gizle',copy.hidden?eyeOff:studyIcons.eye,()=>copy.eye.click(),copy.hidden);
 treeAction(row,'Kaldır',studyIcons.remove,()=>copy.remove.click());
 return row;
}
function instrumentTreeRow(){
 const market=instrumentInfo[sym]?.[0]||markets[sym];
 const exchange=({IMKBH:'BIST',IMKBX:'BIST',VIP:'VİOP',FX:'Fx'})[market]||market;
 const period=intraday()?tf:$('period').querySelector('.on')?.textContent;
 return treeRow([sym,period,exchange].filter(Boolean).join(' · '),'','M6 2v20M3 8h6v7H3ZM17 2v20M14 5h6v7h-6Z');
}
function drawTree(){
 if($('treePanel').hidden)return;
 const el=$('treeRows'),scroll=el.scrollTop;
 el.replaceChildren(instrumentTreeRow());
 function addStudy(id){
  if(panelById[id]?.temporary||styles[id].removed||panelById[id]&&!panelById[id].enabled)return;
  el.append(studyTreeRow(id));
 }
 function addCopies(target){
  for(const copy of placements.values())if(copy.target===target&&copy.series.length)el.append(placementTreeRow(copy));
 }
 addStudy('volume');addCopies('price');
 zz?.eachProfile((name,visible,toggle,k)=>{
  const row=treeRow(name);
  row.classList.toggle('dim',!visible);
  treeAction(row,visible?'Gizle':'Göster',visible?studyIcons.eye:eyeOff,toggle,!visible);
  treeAction(row,'Ayarlar',studyIcons.settings,()=>zz.edit(k));
  el.append(row);
 });
 for(const d of manager.drawings()){
  const item=treeRow(title(d.kind),'','M4 20L20 4M2 20a2 2 0 1 0 4 0a2 2 0 1 0-4 0M18 4a2 2 0 1 0 4 0a2 2 0 1 0-4 0');
  const locked=!!d.locked,hidden=!!d.hidden;
  item.classList.toggle('dim',hidden);item.classList.toggle('treeSelected',manager.selection().includes(d.id));
  treeAction(item,locked?'Kilidi aç':'Kilitle',lockBody+(locked?'M8 10V6a4 4 0 0 1 8 0v4':'M8 10V6a4 4 0 0 1 8 0'),()=>manager.update({...d,locked:!locked}),locked);
  treeAction(item,hidden?'Göster':'Gizle',hidden?eyeOff:studyIcons.eye,()=>manager.setHidden(d.id,!hidden),hidden);
  treeAction(item,'Kaldır',studyIcons.remove,()=>manager.remove(d.id));
  item.style.cursor='pointer';item.onclick=()=>manager.select([d.id]);el.append(item);
 }

 for(const id of activeOrder())if(id!=='price'){el.append(document.createElement('hr'));addStudy(id);addCopies(id)}
 el.scrollTop=scroll;
}
const dateLabel=new Intl.DateTimeFormat('tr-TR',{timeZone:'UTC',weekday:'short',month:'short',day:'numeric',year:'2-digit'});
let lastDataBar=null;
function lastDayDelta(){
 if(!sourceData||(!intraday()&&tf!=='G'))return null;
 const n=sourceData.length/6,latest=Math.floor(sourceData[n-1]/1440);
 let j=n-2;
 while(j>=0&&Math.floor(sourceData[j]/1440)===latest)j--;
 if(j<0)return null;
 const previous=sourceData[4*n+j]/100,delta=sourceData[5*n-1]/100-previous;
 if(!previous)return null;
 return {delta,text:(delta>0?'+':'')+num(delta)+' ('+percentFormat.format(delta/Math.abs(previous)*100)+'%)'};
}
function drawData(bar,cells,i,direction){
 if(bar===lastDataBar)return;
 lastDataBar=bar;
 const el=$('dataRows'),scroll=el.scrollTop,fragment=document.createDocumentFragment();
 function block(){
  const section=sideEl('div','','dataBlock');fragment.append(section);return section;
 }
 function pair(section,name,text,color){
  const row=sideEl('div','','dataPair'),value=sideEl('span',text);
  if(color)value.style.color=color;
  row.append(sideEl('span',name),value);section.append(row);
 }
 const date=block(),parts=Object.fromEntries(dateLabel.formatToParts(new Date(bar.time*1000)).map(p=>[p.type,p.value]));
 pair(date,'Tarih',parts.weekday+' '+parts.day+' '+parts.month+" '"+parts.year);
 pair(date,'Zaman',intraday()?clock(bar.time):'—');
 const price=block(),colorOf=v=>v>0?up:v<0?down:'#d1d3da',color=colorOf(direction);
 price.append(instrumentTreeRow());
 ['Açılış','Yüksek','Düşük','Kapat'].forEach((name,j)=>pair(price,name,cells[j],color));
 pair(price,'Değişim',cells[4]==='—'?'—':cells[4]+' ('+cells[5]+')',color);
 pair(price,'Hacim',measureVolume(bar.volume),color);
 const daily=lastDayDelta();
 pair(price,'Son gün değişimi',daily?.text??'—',colorOf(daily?.delta));
 for(const copy of placements.values()){
  if(!copy.series.length)continue;
  const section=block();section.append(placementTreeRow(copy));
  if(copy.hidden)continue;
  const {panel,index}=copy.item;
  panel.lines.forEach(([name,,read,hist],j)=>{
   if(index!=null&&index!==j)return;
   const value=read(i);
   pair(section,name,num(value),hist&&!isZigZagPanel(panel)&&value<0?panel.style.down:panel.style['color'+j]);
  });
 }
 for(const id of ['volume',...panels.filter(p=>p.enabled&&!p.temporary).map(p=>p.id)]){
  const style=styles[id],panel=panelById[id];
  if(style.removed)continue;
  const section=block();section.append(studyTreeRow(id));
  if(!prefs[id]||(style.hidden&&!style.showEquity))continue;
  if(id==='volume')pair(section,'Hacim',measureVolume(bar.volume),bar.close>=bar.open?style.color:style.down);
  else if(panel)panel.lines.forEach(([name,,read,hist],j)=>{
   if(panel.signals&&style['hidden'+j])return;
   if(panel.strategy&&(!analysis?.indicators.has(indicatorNames[j])||style['hidden'+j]))return;
   if(panel.equity&&(j===1?!style.showEquity:style.hidden))return;
   const value=read(i);
   pair(section,name,Number.isFinite(value)?num(value):'—',hist&&!isZigZagPanel(panel)&&value<0?style.down:style['color'+j]);
  });
 }
 el.replaceChildren(fragment);el.scrollTop=scroll;
}
let showLog=false,alarmReverse=false;
const alarmExamples=[
 ['THYAO','THYAO, 1s 340 seviyesini kesti'],
 ['THYAO',"THYAO, 1s'de 355 seviyesini yukarı kesti"],
 ['XU030D1!','Ema9 Ema55’i kesti XU030D1!, 60, Heikin Ashi’de'],
 ['XU030D1!','Moving Average Exponential (9, close) Yukarı kesme Moving Average Exponential (55, close)']
];
const logExamples=[
 ['17 ARALIK','15:30:00',3],['17 ARALIK','15:30:00',2],['16 ARALIK','12:30:00',2],
 ['15 ARALIK','14:30:00',2],['15 ARALIK','13:59:03',3],['15 ARALIK','11:30:00',2],
 ['11 ARALIK','20:30:02',2],['11 ARALIK','20:30:00',3],['10 ARALIK','19:30:01',2],
 ['10 ARALIK','17:30:00',3],['10 ARALIK','16:30:00',2],['10 ARALIK','09:31:25',2]
];
function drawAlarms(){
 const rows=$('alarmRows'),filter=$('alarmQuery').value.toLocaleLowerCase('tr-TR');
 rows.replaceChildren();
 const items=showLog?[...logExamples]:alarmExamples.map((_,i)=>['','',i]);
 if(alarmReverse)items.reverse();
 let lastDay='';
 for(const [date,at,i] of items){
  const [name,caption]=alarmExamples[i];
  if(!(caption+' '+date+' '+name).toLocaleLowerCase('tr-TR').includes(filter))continue;
  if(date!==lastDay)rows.append(sideEl('div',date,'sideHead'));
  lastDay=date;
  const row=sideEl('div','','alarmRow'),meta=sideEl('small');
  meta.append(sideBadge(name),name+', 1s · ',sideEl('span',showLog?at:'Aktif',showLog?'':'positive'));
  if(!showLog&&i>1)meta.append(' · Per 17 Ara ’26   15:30:00');
  row.title=caption;row.append(sideEl('div',caption),meta);rows.append(row);
 }
 if(!rows.childElementCount)rows.append(sideEl('p','Eşleşen kayıt yok.','sideNote'));
}
$('alarmQuery').oninput=drawAlarms;
$('alarmFind').onclick=()=>{
 const input=$('alarmQuery');input.hidden=!input.hidden;
 if(input.hidden){input.value='';drawAlarms()}else input.focus();
};
$('alarmSort').onclick=()=>{alarmReverse=!alarmReverse;drawAlarms()};
for(const tab of document.querySelectorAll('#sideDock .sideTabs button')){
 tab.onclick=()=>{
  for(const b of tab.parentElement.children)b.setAttribute('aria-pressed',String(b===tab));
  const second=tab===tab.parentElement.lastElementChild;
  if(tab.closest('#alarmPanel')){
   showLog=second;$('alarmAdd').textContent=second?'⌫':'＋';
   $('alarmAdd').title=second?'Kayıtları temizle':'Alarm oluştur';drawAlarms();
  }else{
   $('treeRows').hidden=second;$('dataRows').hidden=!second;
   if(second&&loaded){lastDataBar=null;label(lastVisible)}else drawTree();
  }
 };
}
const pineCode=$('pineCode'),pineMap=$('pinePreview'),pineMenu=$('pineOptions');
const pineKey='pylightcharts.pine.draft.v1';
pineCode.value=[
 '//@version=6',
 'indicator("SuperTrend - Örnek", overlay = true)',
 '',
 '// Trend ayarları',
 'atrPeriod = input.int(10, "ATR periyodu", minval = 1)',
 'factor = input.float(3.0, "Çarpan", minval = 0.1, step = 0.1)',
 'signals = input.bool(true, "Sinyalleri göster")',
 '',
 '// Trend yönü ve takip çizgisi',
 '[trend, direction] = ta.supertrend(factor, atrPeriod)',
 'rising = direction < 0',
 'falling = direction > 0',
 '',
 '// Fiyat grafiği',
 'upLine = plot(rising ? trend : na, "Yükseliş",',
 '    color = color.teal, style = plot.style_linebr)',
 'downLine = plot(falling ? trend : na, "Düşüş",',
 '    color = color.red, style = plot.style_linebr)',
 'middle = plot((open + close) / 2, display = display.none)',
 '',
 '// Trend alanını renklendir',
 'fill(middle, upLine, color.new(color.teal, 90), fillgaps = false)',
 'fill(middle, downLine, color.new(color.red, 90), fillgaps = false)',
 '',
 '// Yön değişimleri',
 'buy = ta.crossunder(direction, 0)',
 'sell = ta.crossover(direction, 0)',
 '',
 'plotshape(signals and buy, "Al", shape.triangleup,',
 '    location.belowbar, color.teal, size = size.small)',
 'plotshape(signals and sell, "Sat", shape.triangledown,',
 '    location.abovebar, color.red, size = size.small)',
 '',
 '// Alarm koşulları',
 'alertcondition(buy, "Al", "Trend yukarı döndü")',
 'alertcondition(sell, "Sat", "Trend aşağı döndü")'
].join('\n');
try{
 const draft=JSON.parse(localStorage.getItem(pineKey));
 if(typeof draft?.code==='string'&&typeof draft.name==='string'){
  pineCode.value=draft.code;$('pineName').textContent=draft.name;$('pineSaved').textContent='Yerel taslak';
 }
}catch{}
// A single applied study is replaced only after a successful calculation.
let pineTask=null,pineStudy=null,pineMarkers=null,pineFill=null;
function attachPineFill(study,fills){
 const view={zOrder:()=>'bottom',renderer:()=>({draw(target){
  const copy=placements.get(placementKey(study.id,'price')),range=ts.getVisibleLogicalRange();
  if(!copy||copy.hidden||!range)return;
  const start=Math.max(0,Math.floor(range.from)),end=Math.min(buckets.length-1,Math.ceil(range.to));
  target.useMediaCoordinateSpace(({context:ctx})=>{
   ctx.save();
   for(const fill of fills){
    ctx.fillStyle=fill.color;
    let last=null;
    for(let i=start;i<=end;i++){
     const k=buckets[i].end-1-study.pine.first;
     if(!Number.isFinite(fill.a[k])||!Number.isFinite(fill.b[k])){last=null;continue}
     const x=ts.logicalToCoordinate(i),a=h.series.priceToCoordinate(fill.a[k]),b=h.series.priceToCoordinate(fill.b[k]);
     if(x==null||a==null||b==null){last=null;continue}
     if(last){
      ctx.beginPath();ctx.moveTo(last.x,last.a);ctx.lineTo(x,a);
      ctx.lineTo(x,b);ctx.lineTo(last.x,last.b);ctx.closePath();ctx.fill();
     }
     last={x,a,b};
    }
   }
   ctx.restore();
  });
 }})};
 pineFill={paneViews:()=>[view]};
 h.series.attachPrimitive(pineFill);
}
function openPineEditor(){
 if(library.open)library.close();
 if($('pinePanel').hidden)openDock('pinePanel');
 else if(document.body.classList.contains('pineMini'))pineSize('');
 pineCode.focus();
}
function pineStatus(message,failed=false){
 $('pineResult').textContent=message;$('pineResult').dataset.error=String(failed);
}
function stopPine(message,failed=false){
 if(pineTask){clearTimeout(pineTask.timer);pineTask.worker.terminate();pineTask=null}
 $('pineApply').querySelector('span').textContent='Grafiğe Ekle';
 if(message)pineStatus(message,failed);
}
function refreshPineMarkers(){
 if(!pineStudy||!pineMarkers)return;
 const copy=placements.get(placementKey(pineStudy.id,'price'));
 const points=[];
 if(copy&&!copy.hidden){
  const {marks,first}=pineStudy.pine;
  let j=0;
  for(const bar of buckets){
   if(j===marks.length)break;
   while(j<marks.length&&marks[j].at+first<bar.end){
    const m=marks[j++];
    if(m.at+first>=bar.start)points.push({time:bar.time,position:m.below?'belowBar':'aboveBar',
     shape:m.below?'arrowUp':'arrowDown',color:m.color,text:m.name});
   }
  }
 }
 pineMarkers.setMarkers(points);
}
function pineText(s){return String(s??'').replace(/[<>\u0000-\u001f]/g,'').slice(0,80)}
function pineColor(s,j){return /^#[\da-f]{6}$/i.test(s)?s:palette[j%palette.length]}
function applyPine(result,source,first,count,target){
 if(result.error)throw Error(String(result.error));
 if(source!==data||busy)throw Error('Grafik değişti. Yeniden çalıştırın.');
 const onPrice=target==='auto'?result.overlay:target==='price';
 if(!Array.isArray(result.lines)||result.lines.length>12||!Array.isArray(result.marks)||result.marks.length>2000)
  throw Error('Geçersiz Pine çıktısı.');
 const lines=result.lines.map(({name,color,points,hist,broken},j)=>{
  if(!(points instanceof Float64Array)||points.length!==count)throw Error('Seri uzunluğu uyuşmuyor.');
  return [pineText(name),pineColor(color,j),i=>data===source?points[i-first]:NaN,!!hist,first,!!broken];
 });
 const marks=result.marks.map(m=>({at:m.at,below:!!m.below,name:pineText(m.name),color:pineColor(m.color,0)}));
 if(!lines.length){
  if(!marks.length||!onPrice)throw Error('İşaretler için OHLC üzerinde seçin.');
  lines.push(['İşaretler',palette[0],()=>NaN,false,first]);
 }
 if(pineStudy)removeIndicator(pineStudy);
 const name='Pine · '+pineText(result.name);
 pineStudy=registerIndicator('pine',name,lines,{Id:'pine',Group:'Pine'},null,1);
 pineStudy.pine={marks,first};pineStudy.source='OnSite';
 $('pineRemove').disabled=false;
 if(result.fills?.length)attachPineFill(pineStudy,result.fills);
 if(marks.length)pineMarkers=L.createSeriesMarkers(h.series,[]);
 if(onPrice)setPlacement(pineStudy,'price',true);
 else showIndicatorPanel(pineStudy,true);
 if(library.open)updateLibrary();
 const notes=[];
 if(result.fills?.length&&onPrice)notes.push(result.fills.length+' dolgu');
 if(result.ignored?.length)notes.push('Çizilmedi: '+result.ignored.join(', '));
 if(!onPrice&&result.fills?.length)notes.push('Dolgular yalnız OHLC üzerinde görünür');
 if(!onPrice&&marks.length)notes.push('İşaretler yalnız OHLC üzerinde görünür');
 pineStatus([name,(onPrice?'OHLC':'Alt panel'),count+' / '+N+' bar',result.lines.length+' çizgi',
  (onPrice?marks.length:0)+' işaret',...notes].join(' · '));
}
$('pineRemove').onclick=()=>{if(pineStudy)removeIndicator(pineStudy)};
$('pineApply').onclick=()=>{
 if(pineTask){stopPine('Durduruldu.');return}
 try{
  if(!loaded||busy||!N)throw Error('Verinin yüklenmesini bekleyin.');
  if(data!==sourceData)throw Error('Önce standart OHLC görünümüne dönün.');
  const limit=$('pineCount').valueAsNumber;
  if(!Number.isInteger(limit)||limit<1||limit>50000)throw Error('1 ile 50000 arasında bar seçin.');
  const count=Math.min(limit,N),first=N-count,source=data,code=pineCode.value,target=$('pineTarget').value;
  if(!code.trim()||code.length>100000)throw Error('1–100000 karakterlik gösterge kodu gerekli.');
  const values=new Float64Array(count*6);
  for(let i=0;i<6;i++)values.set(data.subarray(i*N+first,(i+1)*N),i*count);
  const worker=new Worker('/pine-worker.js');
  pineTask={worker,timer:setTimeout(()=>stopPine('20 saniye aşıldı. Daha az bar seçin.',true),20000)};
  $('pineApply').querySelector('span').textContent='Durdur';
  pineStatus(count+' bar hesaplanıyor…');
  worker.onmessage=e=>{
   if(pineTask?.worker!==worker)return;
   stopPine();
   if(code!==pineCode.value){pineStatus('Kod değişti. Yeniden çalıştırın.');return}
   try{applyPine(e.data,source,first,count,target)}catch(err){pineStatus(err.message,true)}
  };
  worker.onerror=e=>{if(pineTask?.worker===worker)stopPine(e.message||'PineTS başlatılamadı.',true)};
  worker.postMessage({code,values,symbol:sym,period:tf},[values.buffer]);
 }catch(e){stopPine(e.message,true)}
};
function savePine(){
 try{
  localStorage.setItem(pineKey,JSON.stringify({name:$('pineName').textContent,code:pineCode.value}));
  $('pineSaved').textContent='Yerel olarak kaydedildi';
 }catch{$('pineSaved').textContent='Kaydedilemedi'}
 pineMenu.hidden=true;
}
function pineCursor(){
 const at=pineCode.selectionDirection==='backward'?pineCode.selectionStart:pineCode.selectionEnd;
 const before=pineCode.value.slice(0,at);
 $('pinePosition').textContent='Satır '+before.split('\n').length+', Sütun '+(at-before.lastIndexOf('\n'));
}
let pineTokens=[],pineStep=3;
function pineScroll(){
 $('pineLines').scrollTop=$('pineInk').scrollTop=pineCode.scrollTop;
 $('pineInk').scrollLeft=pineCode.scrollLeft;
 if(!pineMap.clientHeight||!pineMap.clientWidth)return;
 const ctx=pineMap.getContext('2d');
 pineMap.width=92;pineMap.height=pineMap.clientHeight;
 pineStep=Math.min(3,pineMap.height/Math.max(1,pineTokens.length));
 pineTokens.forEach((tokens,i)=>{
  for(const [x,n,color] of tokens){
   ctx.fillStyle=color;ctx.fillRect(3+x,i*pineStep,n,Math.min(2,pineStep));
  }
 });
 ctx.fillStyle='#ffffff13';ctx.fillRect(0,pineCode.scrollTop/19*pineStep,92,pineCode.clientHeight/19*pineStep);
}
function renderPine(){
 const version=pineCode.value.match(/^\s*\/\/@version\s*=\s*(\d+)/m);
 $('pineVersion').textContent='Pine Script®'+(version?' v'+version[1]:'');
 const lines=pineCode.value.split('\n'),ink=document.createDocumentFragment();
 $('pineLines').textContent=lines.map((_,i)=>i+1).join('\n');
 pineTokens=lines.map(line=>{
  const runs=[];
  for(const m of line.matchAll(/\/\/.*|"(?:\\.|[^"\\])*"?|'(?:\\.|[^'\\])*'?|\d+(?:\.\d+)?|[a-zA-Z_]\w*|\s+|./gu)){
   const t=m[0],span=document.createElement('span');
   const color=t.startsWith('//')?'#858890':/^["']/.test(t)?'#70c59a':/^\d/.test(t)?'#ffb76a':
    /^(true|false|open|close|high|low|na)$/.test(t)?'#ff777c':
    /^(if|else|and|or|var|for|float|int|bool|string|color|ta|input)$/.test(t)?'#55cbcb':
    line[m.index+t.length]==='('?'#66aaff':'#dbdbdf';
   span.textContent=t;span.style.color=color;
   if(!m.index&&!t.trim())span.className='indent';
   if(t.trim())runs.push([m.index,t.length,color]);
   ink.append(span);
  }
  ink.append('\n');return runs;
 });
 $('pineInk').replaceChildren(ink);pineScroll();pineCursor();
}
pineCode.oninput=()=>{$('pineSaved').textContent='Kaydedilmedi';renderPine()};
pineCode.onscroll=pineScroll;
pineCode.onclick=pineCode.onkeyup=pineCode.onselect=pineCursor;
pineMap.onpointerdown=e=>{pineMap.setPointerCapture(e.pointerId);pineMap.onpointermove(e)};
pineMap.onpointermove=e=>{
 if(pineMap.hasPointerCapture(e.pointerId))pineCode.scrollTop=e.offsetY/pineStep*19-pineCode.clientHeight/2;
};
new ResizeObserver(()=>requestAnimationFrame(pineScroll)).observe(pineCode);
$('pineTitle').onclick=$('pineMore').onclick=()=>pineMenu.hidden=!pineMenu.hidden;
document.addEventListener('pointerdown',e=>{
 if(!e.target.closest('#pineOptions,#pineMore,#pineTitle'))pineMenu.hidden=true;
});
$('pineSave').onclick=savePine;
$('pineRename').onclick=()=>{
 pineMenu.hidden=true;
 const name=prompt('Komut dosyasının adı',$('pineName').textContent)?.trim();
 if(name){$('pineName').textContent=name;$('pineSaved').textContent='Kaydedilmedi'}
};
$('pineImport').onclick=()=>{pineMenu.hidden=true;$('pineFile').click()};
$('pineFile').onchange=async e=>{
 const file=e.target.files[0];e.target.value='';
 if(!file)return;
 try{
  if(file.size>400000)throw Error('Dosya çok büyük.');
  const code=await file.text();
  if(!code.trim()||code.length>100000)throw Error('1–100000 karakterlik gösterge kodu gerekli.');
  if($('pineSaved').textContent==='Kaydedilmedi'&&!confirm('Kaydedilmemiş kod değiştirilsin mi?'))return;
  if(pineTask)stopPine();
  pineCode.value=code;$('pineName').textContent=file.name.replace(/\.(pine|txt)$/i,'');
  pineCode.oninput();pineStatus('Dosya açıldı. Yalnız güvendiğiniz kodu çalıştırın.');
 }catch(err){pineStatus(err.message,true)}
};
$('pineDownload').onclick=()=>{
 const a=document.createElement('a');
 a.download=$('pineName').textContent+'.pine';
 a.href=URL.createObjectURL(new Blob([pineCode.value.replace(/\r\n?|\n/g,'\r\n')],{type:'text/plain;charset=utf-8'}));
 a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000);pineMenu.hidden=true;
};
function pineSize(mode){
 document.body.classList.toggle('pineFull',mode==='full');
 document.body.classList.toggle('pineMini',mode==='mini');
 paneLabel($('pineMin'),mode==='mini'?'Geri yükle':'Küçült');
 paneLabel($('pineMax'),mode==='full'?'Geri yükle':'Büyüt');
 pineMenu.hidden=true;
}
$('pineMin').onclick=()=>{pineSize(document.body.classList.contains('pineMini')?'':'mini');resize()};
$('pineMax').onclick=()=>{pineSize(document.body.classList.contains('pineFull')?'':'full');resize()};
$('pineClose').onclick=()=>openDock('pinePanel');
const dockButtons=document.querySelectorAll('#rightTools button[data-side],#openInterval,#openBarCopy');
function openDock(id){
 const selecting=id==='intervalPanel'||id==='barCopyPanel';
 if(selecting&&$(id).hidden&&(!loaded||busy||pickingCsv))return;
 const open=!!id&&$(id).hidden;
 pineSize('');
 document.body.classList.toggle('pineOpen',open&&id==='pinePanel');
 if(open&&id==='pinePanel')requestAnimationFrame(renderPine);
 for(const b of dockButtons){
  const chosen=open&&b.dataset.side===id;
  b.setAttribute('aria-expanded',String(chosen));$(b.dataset.side).hidden=!chosen;
 }
 $('sideDock').hidden=!open;document.body.classList.toggle('sideOpen',open);
 showInterval(open&&selecting,open&&id==='barCopyPanel');
 cancelZoom();resize();
 if(N)paint(viewStart,viewEnd);
 if(!open)return;
 if(id==='watchPanel'){drawWatch();refreshWatch()}
 if(id==='alarmPanel')drawAlarms();
 if(id==='treePanel'){lastDataBar=null;drawTree();if(loaded)label(lastVisible)}
}
for(const button of dockButtons){
 button.setAttribute('aria-expanded','false');button.setAttribute('aria-controls',button.dataset.side);
 button.onclick=()=>openDock(button.dataset.side);
}
// Grafik kütüphanesi hızlı tıklamaları çift tıklama olarak birleştirebilir.
// Her gerçek tıklamayı bir kez işle, kaydırma ve panel boyutlandırmayı atla.
let copyPress=null;
surface.addEventListener('pointerdown',e=>{
 copyPress=null;
 if(!autoCopyActive()||busy||ruler||manager.tool()||manager.hoveredId()||
    !e.isPrimary||e.button!==0||e.target.tagName!=='CANVAS')return;
 const rect=intervalLayer.getBoundingClientRect();
 if(e.clientX<rect.left||e.clientX>=rect.right||e.clientY<rect.top||e.clientY>=rect.bottom)return;
 const logical=ts.coordinateToLogical(e.clientX-rect.left);
 const bar=logical==null?null:buckets[Math.round(logical)];
 if(bar)copyPress={id:e.pointerId,x:e.clientX,y:e.clientY,index:bar.end-1};
},true);
window.addEventListener('pointermove',e=>{
 if(copyPress?.id===e.pointerId&&Math.hypot(e.clientX-copyPress.x,e.clientY-copyPress.y)>4)copyPress=null;
},true);
window.addEventListener('pointercancel',()=>{copyPress=null},true);
window.addEventListener('pointerup',e=>{
 if(copyPress?.id!==e.pointerId)return;
 const {x,y,index}=copyPress;
 copyPress=null;
 if(!autoCopyActive()||busy||Math.hypot(e.clientX-x,e.clientY-y)>4)return;
 activeBound=0;
 pickMarks[0].index=index;
 chooseInterval(-1);
 refreshInterval();
 copySelectedBars();
},true);
c.subscribeClick(e=>{
 if(autoCopyActive()||!loaded||busy||ruler||pickingCsv||manager.tool()||manager.hoveredId()||e.logical==null)return;
 const bar=buckets[Math.round(e.logical)];
 if(!bar)return;
 selectedCopyBar=bar.end-1;
 if(copyingBars&&singleCopy&&choosing<0){
  activeBound=0;
  pickMarks[0].index=selectedCopyBar;
  intervalDirty=true;
 }
});
if(zz){
 function identify(e){
  const pane=c.panes()[e.paneIndex??0],rect=pane?.getHTMLElement()?.getBoundingClientRect();
  if(!rect||!e.point||!loaded||busy||data!==sourceData||ruler||pickingCsv||manager.tool()||manager.hoveredId()){
   zz.hover([]);return [];
  }
  const left=pickPlotLeft(),x=e.sourceEvent?.clientX??left+e.point.x,y=e.sourceEvent?.clientY??rect.top+e.point.y;
  const lines=zz.near(pane,x-left,y-rect.top);
  zz.hover(lines,x,y);
  return lines;
 }
 c.subscribeCrosshairMove(identify);
 div.addEventListener('pointerleave',()=>zz.hover([]));
 div.addEventListener('scroll',()=>zz.hover([]));
 c.subscribeClick(e=>{
  if(!loaded||busy||copyingBars||data!==sourceData||ruler||pickingCsv||manager.tool()||manager.hoveredId()||e.logical==null)return;
  const bar=buckets[Math.round(e.logical)];
  if(bar)zz.select(Math.floor((bar.start+bar.end-1)/2),bar.end-bar.start>1,identify(e));
 });
}
showPriceTable(true);
applyPreference('kind',prefs.kind);
restoreLayout();
$('symbolName').textContent=sym;
load(sym,tf);
})();
