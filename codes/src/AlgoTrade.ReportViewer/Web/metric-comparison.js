'use strict';
// Aynı adaylar ve filtreler tüm grafikleri besler. Koşum numarası seçim anahtarıdır.
const metricComparison=(()=>{
 const confirmed=['/confirmed-optimization','/confirmed-multiple-optimization'].includes(location.pathname);
 const runMetrics=confirmed?
  ['NetReturnPercent','DeltaReturn','NetProfit','DeltaPnL','Entries','CoveragePercent','MaxDrawdownPercent','MissedEntries']:
  ['NetReturnPercent','GrossReturnPercent','ProfitFactor','GrossProfitFactor',
  'Trades','Commission','MaxDrawdownPercent','GrossMaxDrawdownPercent'];
 const defaults=['MaxDrawdownPercent',confirmed?'Entries':'Trades','Commission','ProfitFactor'];
 const labels={DeltaReturn:'Getiri farkı (puan)',DeltaPnL:'Net kâr farkı',Entries:'Giriş sayısı',
  CoveragePercent:'Teyit oranı %',MissedEntries:'Kaçırılan giriş',Number:'Koşum No',MaxDrawdownPercent:'Net MaxDD %',GrossMaxDrawdownPercent:'Brüt MaxDD %',MaxDrawdown:'MaxDD (TL)',Trades:'İşlem Sayısı',
  ClosedTrades:'Kapanan İşlem Sayısı',Commission:'Komisyon (TL)',ProfitFactor:'Net Profit Factor',
  NetReturnPercent:'Net Getiri %',NetProfit:'Net Getiri (TL)',GrossProfit:'Brüt Getiri (TL)',
  GrossReturnPercent:'Brüt Getiri %',WinRate:'Kazanma Oranı %',GrossProfitFactor:'Brüt Profit Factor'};
 const label=k=>labels[k]||k;
 const tick=new Intl.NumberFormat('en-US',{useGrouping:false,maximumSignificantDigits:5});
 const modes={run:'Koşum Bazlı',metric:'Metrik Bazlı',free:'Bağımsız'};
 const windows=new Map();
 let mode,axes,large,selected,guide;
 function reset(){
  windows.clear();
  mode='run';large=null;selected=null;guide='cross';
  axes={
   run:{x:runMetrics.map(()=>'Number'),y:[...runMetrics]},
   metric:{x:[...defaults],y:Array(4).fill('NetReturnPercent')},
   free:{x:[...defaults],y:Array(4).fill('NetReturnPercent')}
  };
 }
 reset();
 function bounds(values){
  let lo=Infinity,hi=-Infinity;
  for(const v of values)if(Number.isFinite(v)){lo=Math.min(lo,v);hi=Math.max(hi,v);}
  if(lo===Infinity)return [0,1];
  const pad=(hi-lo||Math.abs(lo)||1)*.055;
  return [lo-pad,hi+pad];
 }
 function plot(canvas,points,xRange,yRange,color,numberAxis,numberY,sharedX){
  const w=canvas.clientWidth,h=canvas.clientHeight,dpr=window.devicePixelRatio||1;
  canvas.width=Math.round(w*dpr);canvas.height=Math.round(h*dpr);
  const ctx=canvas.getContext('2d');ctx.scale(dpr,dpr);
  ctx.font='12px Segoe UI';ctx.fillStyle='#adbed2';
  const [xmin,xmax]=xRange,[ymin,ymax]=yRange;
  const ticks=(a,b,n)=>Array.from({length:n+1},(_,i)=>a+(b-a)*i/n);
  function axisTicks(a,b,n,integer){
   const values=ticks(a,b,n);
   return integer?[...new Set(values.map(Math.round))].filter(v=>v>=1&&v>=a&&v<=b):values;
  }
  const yt=axisTicks(ymin,ymax,Math.min(8,Math.max(3,Math.floor(h/55))),numberY);
  const width=v=>ctx.measureText(tick.format(v)).width;
  const left=sharedX?82:Math.ceil(Math.max(...yt.map(width)))+12,right=w-Math.max(26,width(xmax)/2+5);
  const X=v=>left+(right-left)*(v-xmin)/(xmax-xmin),Y=v=>12+(h-42)*(ymax-v)/(ymax-ymin);
  function line(x1,y1,x2,y2,stroke='#283649'){
   ctx.strokeStyle=stroke;ctx.beginPath();ctx.moveTo(x1,y1);ctx.lineTo(x2,y2);ctx.stroke();
  }
  ctx.textAlign='right';
  for(const v of yt){line(left,Y(v),right,Y(v));ctx.fillText(numberY?String(v):tick.format(v),left-8,Y(v)+4);}
  ctx.textAlign='center';
  const count=Math.max(1,Math.min(9,Math.floor((right-left)/100)));
  const xt=axisTicks(xmin,xmax,count,numberAxis);
  for(const v of xt){
   line(X(v),12,X(v),h-30);ctx.fillText(numberAxis?String(v):tick.format(v),X(v),h-8);
  }
  if(ymin<0&&ymax>0)line(left,Y(0),right,Y(0),'#869bb5');
  ctx.fillStyle=color;ctx.globalAlpha=.76;
  const radius=points.length>3000?1.8:3.1;
  for(const p of points){
   p.px=X(p.x);p.py=Y(p.y);
   ctx.beginPath();ctx.arc(p.px,p.py,radius,0,Math.PI*2);ctx.fill();
  }
  if(!points.length){
   ctx.globalAlpha=1;ctx.fillStyle='#adbed2';ctx.fillText('Görünür aralıkta nokta yok',w/2,h/2);
  }
  return {left,right,X,top:12,bottom:h-30,
   xValue:px=>xmin+(px-left)*(xmax-xmin)/(right-left),
   yValue:py=>ymax-(py-12)*(ymax-ymin)/(h-42)};
 }
 function visibleRange(key,full){
  return windows.get(key)??full;
 }
 function setRange({key,full},low,high){
  const tolerance=(full[1]-full[0])*1e-9;
  if(Math.abs(low-full[0])<=tolerance&&Math.abs(high-full[1])<=tolerance)windows.delete(key);
  else if(Number.isFinite(low)&&Number.isFinite(high)&&high>low)windows.set(key,[low,high]);
 }
 function bindPanelZoom(canvas,area,xAxis,yAxis,nearest){
  const {left,right,top,bottom,xValue,yValue}=area;
  const box=canvas.parentElement.querySelector('.metricZoomBox');
  function update(axis,[low,high],center,factor){
   const span=axis.full[1]-axis.full[0];
   const width=high-low;
   if(width<=0)return;
   // Kaydırılmış görünümde de imlecin altındaki değeri yerinde tut.
   const size=Math.min(span,Math.max(axis.integer?1:0,span/256,width*factor));
   if(factor>1&&size>=span*.999999)windows.delete(axis.key);
   else{
    const start=center-(center-low)*size/width;
    setRange(axis,start,start+size);
   }
  }
  function axisAt({offsetX:x,offsetY:y}){
   if(x<left&&y>=top&&y<=bottom)return 'y';
   if(y>bottom&&x>=left&&x<=right)return 'x';
   return null;
  }
  function cursor(axis){
   canvas.style.cursor=axis==='x'?'ew-resize':axis==='y'?'ns-resize':'crosshair';
  }
  canvas.ondblclick=e=>{
   const axis=axisAt(e);
   if(axis){
    windows.delete(axis==='x'?xAxis.key:yAxis.key);
    show();
   }else if(!canvas.skipClick){
    const n=nearest(e);
    if(n!==null)pick([n],true,2).catch(handleError);
   }
  };
  canvas.onwheel=e=>{
   const {offsetX:x,offsetY:y}=e;
   if(e.ctrlKey||!e.deltaY||x<left||x>right||y<top||y>bottom)return;
   if(e.deltaY>0&&!windows.has(xAxis.key)&&!windows.has(yAxis.key))return;
   e.preventDefault();
   if(canvas.zoomStart)return;
   const factor=e.deltaY<0?1/1.4:1.4;
   update(xAxis,xAxis.range,xValue(x),factor);
   update(yAxis,yAxis.range,yValue(y),factor);
   show();
  };
  function panAxis(axis,fraction){
   const [low,high]=axis.range;
   const shift=(high-low)*fraction;
   setRange(axis,low+shift,high+shift);
  }
  canvas.onmousedown=e=>{if(e.button===1)e.preventDefault();};
  canvas.onpointerdown=e=>{
   canvas.skipClick=false;
   const {offsetX:x,offsetY:y}=e;
   if((e.button!==0&&e.button!==1)||canvas.zoomStart)return;
   const axis=axisAt(e);
   if(!axis&&(x<left||x>right||y<top||y>bottom))return;
   if(axis&&e.button===1)return;
   const start=canvas.zoomStart={x,y,id:e.pointerId,axis};
   if(!axis&&(e.shiftKey||e.button===1)){
    e.preventDefault();
    canvas.skipClick=true;
    canvas.style.cursor='grabbing';
    // İlk görünür aralığı kullanarak sürükleme boyunca ölçeği koru.
    start.move=event=>{
     panAxis(xAxis,(x-event.offsetX)/(right-left));
     panAxis(yAxis,(event.offsetY-y)/(bottom-top));
    };
   }else if(axis){
    canvas.skipClick=true;
    cursor(axis);
    // Her hareketi ilk basıştaki ölçeğe göre hesapla.
    start.scale=axis==='x'?xAxis:yAxis;
    start.anchor=axis==='x'?xValue(x):yValue(y);
    start.move=event=>resizeAxis(start,event);
   }
   canvas.setPointerCapture(e.pointerId);
  };
  function region(e){
   const start=canvas.zoomStart;
   if(!start||start.id!==e.pointerId)return null;
   const x=clamp(e.offsetX,left,right),y=clamp(e.offsetY,top,bottom);
   const horizontal=Math.abs(start.x-x)>=8,vertical=Math.abs(start.y-y)>=8;
   if(!horizontal&&!vertical)return null;
   return {horizontal,vertical,l:horizontal?Math.min(start.x,x):left,r:horizontal?Math.max(start.x,x):right,
    t:vertical?Math.min(start.y,y):top,b:vertical?Math.max(start.y,y):bottom};
  }
  function resizeAxis(start,e){
   const distance=start.axis==='x'?e.offsetX-start.x:start.y-e.offsetY;
   update(start.scale,start.scale.range,start.anchor,2**(-distance/100));
  }
  canvas.onpointermove=e=>{
   const start=canvas.zoomStart;
   if(!start){
    if(e.shiftKey&&!axisAt(e))canvas.style.cursor='grab';
    else cursor(axisAt(e));
    return;
   }
   if(start.id!==e.pointerId)return;
   if(start.move){
    start.move(e);
    if(!start.frame)start.frame=requestAnimationFrame(()=>{
     start.frame=null;
     if(canvas.zoomStart===start&&canvas.isConnected)show();
    });
    return;
   }
   const rect=region(e);
   box.hidden=!rect;
   if(rect)Object.assign(box.style,{left:rect.l+'px',top:rect.t+'px',width:(rect.r-rect.l)+'px',height:(rect.b-rect.t)+'px'});
  };
  function cancel(){
   if(canvas.zoomStart?.frame)cancelAnimationFrame(canvas.zoomStart.frame);
   canvas.zoomStart=null;
   box.hidden=true;
   cursor(null);
  }
  canvas.onpointercancel=canvas.onlostpointercapture=cancel;
  canvas.onpointerup=e=>{
   const start=canvas.zoomStart;
   if(!start||start.id!==e.pointerId)return;
   if(start.move){
    start.move(e);
    canvas.pointer={offsetX:e.offsetX,offsetY:e.offsetY};
    cancel();
    cursor(axisAt(e));
    show();
    return;
   }
   const rect=region(e);
   cancel();
   if(!rect)return;
   canvas.skipClick=true;
   canvas.pointer={offsetX:e.offsetX,offsetY:e.offsetY};
   const {horizontal,vertical,l,r,t,b}=rect;
   if(horizontal)update(xAxis,[xValue(l),xValue(r)],xValue((l+r)/2),1);
   if(vertical)update(yAxis,[yValue(b),yValue(t)],yValue((t+b)/2),1);
   show();
  };
 }
 function show(){
  const list=completedRows;
  if(!list.length){$('view').innerHTML=empty('Metrik Karşılaştırma','Tamamlanmış aday yok.');return;}
  const fields=[...new Set(['NetReturnPercent','NetProfit',...defaults,...heat.names,...shortcuts.map(a=>a[0]),...hiddenMetrics,...keys])]
   .filter(k=>!['Number','Status','Message'].includes(k)&&list.some(r=>Number.isFinite(num(val(r,k)))));
  if(!fields.length){$('view').innerHTML=empty('Metrik Karşılaştırma','Sayısal alan bulunamadı.');return;}
  const sharedX=mode==='run',sharedY=mode==='metric';
  const config=axes[mode],xFields=['Number',...fields];
  const available=k=>k==='Trades'&&!fields.includes(k)&&fields.includes('ClosedTrades')?'ClosedTrades':k;
  const xs=config.x.map(available),ys=config.y.map(available);
  const allRuns=sharedX?list.map(number).sort((a,b)=>a-b):[];
  const runPad=sharedX?Math.max(.5,(allRuns.at(-1)-allRuns[0])*.015):0;
  const runFull=sharedX?[Math.max(.5,allRuns[0]-runPad),allRuns.at(-1)+runPad]:null;
  const runRange=sharedX?visibleRange('runX',runFull):null;
  const runs=sharedX?allRuns.filter(n=>n>=runRange[0]&&n<=runRange[1]):[];
  function closestRun(value){
   if(!runs.length)return null;
   let a=0,b=runs.length-1;
   while(a<b){const mid=(a+b)>>1;if(runs[mid]<value)a=mid+1;else b=mid;}
   return a&&value-runs[a-1]<=runs[a]-value?runs[a-1]:runs[a];
  }
  const selector=(id,axis)=>'<label>'+axis+' <select id="'+id+'"></select></label>';
  function bindAxis(select,axis,key,options,change){
   const sync=()=>{
    const html=(options.includes(key)?'':'<option disabled selected>'+esc(label(key))+' · veri yok</option>')+
     options.map(f=>option(f,label(f))).join('');
    if(select.dataset.options!==html){
     select.innerHTML=html;
     select.dataset.options=html;
    }
    if(options.includes(key)&&select.value!==key)select.value=key;
    select.setAttribute('aria-label',axis+' ekseni '+label(key));
   };
   // Canlı koşumda yeni bir metrik ilk kez değer kazanabilir. Açık listeye
   // dokunma, odak ayrıldığında en güncel seçenekleri uygula.
   select.onblur=sync;
   select.onchange=e=>{
    select.setAttribute('aria-label',axis+' ekseni '+label(e.target.value));
    windows.clear();
    change(e.target.value);
    show();
   };
   if(document.activeElement!==select)sync();
  }
  const panels=large===null?xs.map((_,i)=>i):[large];
  const byId=new Map(list.map(r=>[number(r),r]));
  // Yalnızca görünüm veya panel sayısı değiştiğinde denetimleri yeniden kur.
  const layer=name=>'<div class="metricGuide '+name+'" hidden><span></span><span></span></div><b class="'+name+'" hidden></b>';
  const layout=mode+'-'+large;
  if($('view').firstElementChild?.dataset.layout!==layout){
   const common=sharedX?'<strong>X · Koşum No</strong>':sharedY?selector('compareY','Y'):'';
   const toggle=Object.entries(modes).map(([key,name])=>btn(name,'data-mode="'+key+'" aria-pressed="'+(mode===key)+'"')).join('');
   $('view').innerHTML='<section class="metricCompare" data-layout="'+layout+'"><div class="row"><div class="actions">'+
    btn('↺ Varsayılana Dön','id="compareReset" title="Tüm eksenleri ve kılavuzu sıfırla, sekiz grafiğe dön. Ortak filtreler korunur."')+
    '<div class="compareModes" role="group" aria-label="Eksen düzeni">'+toggle+'</div>'+common+
    '<label>Kılavuz <select id="compareGuide"><option value="cross">Artı (+)</option><option value="vertical">Dikey</option></select></label>'+
    btn(sharedX?'2 × 4':'2 × 2','id="compareGrid" aria-pressed="'+(large===null)+'"')+btn('Tek grafik','id="compareSingle" aria-pressed="'+(large!==null)+'"')+
    btn('Tam Görünüm','id="compareFit" title="Tüm grafiklerde yakınlaştırmayı kaldır"')+
    '</div><div class="actions"><span id="compareCount"></span>'+
    btn('Seçimi kaldır','id="compareClear"')+btn('Koşumu incele →','id="compareDetail"')+'</div></div>'+
    '<div id="compareInfo"><div id="compareHover"></div><div id="comparePinned"></div></div><div class="metricPanels'+(large===null?'':' single')+'">'+panels.map(i=>
     '<article><div class="row"><div class="actions"><i style="background:'+palette[i]+'"></i>'+
     (sharedX?'':selector('compareX'+i,'X'))+
     (sharedY?'':selector('compareY'+i,'Y'))+
     '<small id="countX'+i+'"></small></div>'+btn(large===null?'Büyüt ↗':'Tüm grafikler','id="expandX'+i+'"')+
     '</div><div class="metricPlot"><canvas tabindex="0" id="scatter'+i+'" aria-label="'+esc(label(ys[i])+' / '+label(xs[i]))+'"></canvas>'+layer('hover')+layer('pinned')+'<div class="metricZoomBox" hidden></div></div></article>'
    ).join('')+'</div></section>';
   $('compareGuide').value=guide;
   $('compareGuide').onchange=e=>{guide=e.target.value;show();};
   for(const button of document.querySelectorAll('.compareModes button')){
    button.onclick=()=>{
     if(mode!==button.dataset.mode)windows.clear();
     mode=button.dataset.mode;
     if(large!==null&&large>=axes[mode].x.length)large=null;
     show();
    };
   }
   $('compareGrid').onclick=()=>{large=null;show();};
   $('compareSingle').onclick=()=>{large??=0;show();};
   $('compareFit').onclick=()=>{windows.clear();show();};
   $('compareReset').onclick=()=>{reset();$('view').replaceChildren();show();};
  }
  $('compareCount').textContent=fmt(list.length)+' aday';
  if(sharedY)bindAxis($('compareY'),'Y',ys[0],fields,key=>config.y.fill(key));
  const markers=[];
  const infoKeys=[...new Set([...heat.names,...panels.flatMap(i=>[xs[i],ys[i]])])].filter(k=>k!=='Number');
  function drawGuide(layerName,n,active=null,mouse=null){
   const row=byId.get(n);
   for(const item of markers){
    const {canvas,positions,area,numberAxis,numberY}=item;
    const {marker,lines}=item[layerName];
    const p=positions.get(n),cursor=canvas===active?mouse:null;
    marker.hidden=!p;
    if(p){marker.style.left=p.px+'px';marker.style.top=p.py+'px';}
    // Eksik Y değerinde yalnızca ortak koşum çizgisini göster.
    const onlyX=sharedX&&row&&!p&&n>=runRange[0]&&n<=runRange[1];
    lines.hidden=!cursor&&!p&&!onlyX;
    if(!lines.hidden){
     const {px,py}=cursor||p||{px:area.X(n),py:0};
     const x=cursor?area.xValue(px):onlyX?n:p.x,yValue=cursor?area.yValue(py):p?.y;
     const [vertical,horizontal]=lines.children;
     vertical.style.left=px+'px';
     vertical.style.setProperty('--shift',px>area.right-28?'-85%':'-50%');
     vertical.dataset.value=numberAxis?String(Math.max(1,Math.round(x))):fmt(x);
     horizontal.hidden=guide==='vertical'||!!onlyX;
     horizontal.style.top=py+'px';
     if(!horizontal.hidden)horizontal.dataset.value=numberY?String(Math.round(yValue)):tick.format(yValue);
    }
   }
   return row;
  }
  function info(title,n,row,hint){
   const value=k=>{
    const raw=val(row,k);
    let text=raw;
    if(typeof raw==='string'&&raw.startsWith('"')&&raw.endsWith('"')){
     try{text=JSON.parse(raw)}catch{ /* Eski kayıttaki metni koru. */ }
    }
    return esc(label(k))+' <b>'+fmt(text)+'</b>';
   };
   return '<strong>'+title+(n==null?'':' · #'+n)+'</strong> '+(row?infoKeys.map(value).join(' · '):hint);
  }
  let lastHover;
  function hover(n,canvas,mouse){
   const row=drawGuide('hover',n,canvas,mouse);
   if(n!==lastHover){
    lastHover=n;
    $('compareHover').innerHTML=info('Fare',n,row,'Tekerlekle yakınlaştır · Ekseni sürükleyerek ölçekle · Grafikte bölge seç · Shift + sürükle veya orta tuşla kaydır · Tıkla ve sabitle · Çift tıkla ve incele');
   }
  }
  function pin(n){
   selected=n;
   const row=drawGuide('pinned',n);
   $('compareDetail').disabled=!row;
   $('compareClear').disabled=n===null;
   $('comparePinned').innerHTML=info('Sabit',n,row,n===null?'Bir koşum seçmek için grafiğe tıkla.':'Koşum filtre dışında.');
  }
  $('compareClear').onclick=()=>pin(null);
  $('compareDetail').onclick=()=>pick([selected],true,2).catch(handleError);
  for(const i of panels){
   const x=xs[i],y=ys[i],canvas=$('scatter'+i);
   for(const axis of ['x','y']){
    const select=$('compare'+axis.toUpperCase()+i);
    if(!select)continue;
    const key=axis==='x'?x:y;
    const options=axis==='x'||mode==='free'?xFields:fields;
    bindAxis(select,axis.toUpperCase(),key,options,value=>{config[axis][i]=value;});
   }
   canvas.setAttribute('aria-label',label(y)+' / '+label(x));
   $('expandX'+i).onclick=()=>{large=large===null?i:null;show();};
   const data=[];
   for(const r of list){
    const a=num(val(r,x)),b=num(val(r,y));
    if(Number.isFinite(a)&&Number.isFinite(b))data.push({x:a,y:b,n:number(r)});
   }
   const missing=list.length-data.length;
   const numberAxis=x==='Number',numberY=y==='Number';
   const xFull=runFull||bounds(data.map(p=>p.x));
   const yFull=bounds(list.map(r=>num(val(r,y))));
   if(numberAxis&&data.length)xFull[0]=Math.max(.5,xFull[0]);
   const xKey=sharedX?'runX':'x'+i,yKey=sharedY?'metricY':'y'+i;
   const range=runRange||visibleRange(xKey,xFull),yRange=visibleRange(yKey,yFull);
   const points=data.filter(p=>p.x>=range[0]&&p.x<=range[1]&&p.y>=yRange[0]&&p.y<=yRange[1]);
   $('countX'+i).textContent=(points.length<data.length?fmt(points.length)+' / ':'')+fmt(data.length)+' nokta'+(missing?' · '+fmt(missing)+' veri eksik':'');
   const area=plot(canvas,points,range,yRange,palette[i],numberAxis,numberY,sharedX);
   bindPanelZoom(canvas,area,{key:xKey,range,full:xFull,integer:numberAxis},
    {key:yKey,range:yRange,full:yFull,integer:numberY},nearest);
   const positions=new Map(points.map(p=>[p.n,p]));
   function guideLayer(name){
    const lines=canvas.parentElement.querySelector('.metricGuide.'+name);
    lines.style.setProperty('--left',area.left+'px');
    lines.style.setProperty('--right',area.right+'px');
    return {lines,marker:lines.nextElementSibling};
   }
   markers.push({canvas,area,numberAxis,numberY,positions,hover:guideLayer('hover'),pinned:guideLayer('pinned')});
   function nearest(e){
    if(sharedX){
     if(e.offsetX<area.left||e.offsetX>area.right||e.offsetY<area.top||e.offsetY>area.bottom)return null;
     return closestRun(area.xValue(e.offsetX));
    }
    let n=null,best=121;
    for(const p of points){
     const d=(p.px-e.offsetX)**2+(p.py-e.offsetY)**2;
     if(d<best){best=d;n=p.n;}
    }
    return n;
   }
   canvas.onmousemove=e=>{
    if(canvas.zoomStart)return;
    const px=e.offsetX,py=e.offsetY;
    canvas.pointer={offsetX:px,offsetY:py};
    if(px>=area.left&&px<=area.right&&py>=area.top&&py<=area.bottom)
     hover(nearest(e),canvas,sharedX?null:{px,py});
    else hover(null);
   };
   canvas.onkeydown=e=>{
    if(e.altKey||e.ctrlKey||e.metaKey||e.shiftKey)return;
    const step={ArrowLeft:[-1,0],ArrowRight:[1,0],ArrowUp:[0,-1],ArrowDown:[0,1]}[e.key];
    if(e.key==='Escape'){e.preventDefault();pin(null);}
    if(!step)return;
    if(sharedX&&step[0]&&runs.length){
     e.preventDefault();e.stopPropagation();
     const at=runs.indexOf(selected);
     selected=at<0?runs[0]:runs[at+step[0]]??selected;
     pin(selected);
     return;
    }
    if(!points.length)return;
    e.preventDefault();e.stopPropagation();
    const current=positions.get(selected);
    if(!current)selected=points[0].n;
    else{
     const [dx,dy]=step;
     let best=Infinity;
     for(const p of points){
      const a=p.px-current.px,b=p.py-current.py,forward=a*dx+b*dy;
      if(forward<=0)continue;
      const score=forward+2*Math.abs(a*dy-b*dx);
      if(score<best){best=score;selected=p.n;}
     }
    }
    pin(selected);
   };
   canvas.onmouseleave=()=>{canvas.pointer=null;hover(null);};
   canvas.onclick=e=>{if(canvas.skipClick)return;canvas.onmousemove(e);pin(nearest(e));};
  }
  $('compareFit').disabled=!windows.size;
  pin(selected);
  const active=markers.find(({canvas})=>canvas.pointer&&canvas.matches(':hover'));
  if(active)active.canvas.onmousemove(active.canvas.pointer);
  else hover(null);
 }
 return {show,reset};
})();
