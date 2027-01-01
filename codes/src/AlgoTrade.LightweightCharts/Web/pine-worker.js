// PineTS 0.13.2, LuxAlgo. Only explicitly submitted local indicators run here.
self.onmessage=async ({data:{code,symbol,period,values}})=>{
 try{
  const body=code.replace(/"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|\/\/[^\n]*/g,' ');
  if(/\b(?:strategy|library)\s*\(|\brequest\s*\.|^\s*import\s/m.test(body))
   throw Error('Yalnız yerel göstergeler destekleniyor. Strateji, import ve request kullanılamaz.');
  if(!/^\s*\/\/@version\s*=\s*[56]\s*$/m.test(code)||!/\bindicator\s*\(/.test(body))
   throw Error('Pine v5 veya v6 için //@version ve indicator(...) gerekli.');
  const size=values.length/6;
  const tf=({G:'D',H:'W',A:'M',Y:'12M'})[period]||String(Number(period)||period);
  const interval=({D:1440,W:10080,M:43200,'12M':525600})[tf]||Number(tf)||1;
  const bars=Array.from({length:size},(_,i)=>{
   const openTime=values[i]*60000;
   return {openTime,closeTime:openTime+interval*60000-1,open:values[size+i]/100,
    high:values[2*size+i]/100,low:values[3*size+i]/100,close:values[4*size+i]/100,volume:values[5*size+i]};
  });
  const result=await new PineTS(bars,symbol,tf,size).run(code);
  const lines=[],marks=[],fills=[],ignored=new Set();
  const color=c=>typeof c==='string'&&/^#[\da-f]{6}([\da-f]{2})?$/i.test(c)?c.slice(0,7):null;
  for(const [name,plot] of Object.entries(result.plots)){
   const opt=plot.options||{},style=opt.style||'style_line';
   if(style==='fill'){
    const first=result.plots[opt.plot1],second=result.plots[opt.plot2];
    if(!first||!second||fills.length>=6||!/^#[\da-f]{6}([\da-f]{2})?$/i.test(opt.color)){
     ignored.add('fill');continue;
    }
    const side=p=>{
     const points=new Float64Array(size).fill(NaN);
     p.data.forEach((point,i)=>{
      if(Number.isFinite(point.value))points[i+size-p.data.length+(Number(p.options?.offset)||0)]=point.value;
     });
     return points;
    };
    fills.push({a:side(first),b:side(second),color:opt.color});continue;
   }
   if(opt.display==='none')continue;
   if(name.startsWith('__')){
    if(plot.data?.some(p=>p.value?.length))ignored.add(style);
    continue;
   }
   if(!['shape','style_line','style_linebr','style_histogram','style_columns','stepline','style_stepline'].includes(style)){
    ignored.add(style);continue;
   }
   const points=new Float64Array(size).fill(NaN);
   for(let i=0;i<plot.data.length;i++){
    const point=plot.data[i],at=i+size-plot.data.length+(Number(opt.offset)||0);
    if(at<0||at>=size)continue;
    if(style==='shape'){
     if(point.value&&marks.length<2000)marks.push({at,below:opt.location==='BelowBar',color:color(opt.color),name});
     else if(point.value)ignored.add('2000 üzeri işaret');
    }else if(Number.isFinite(point.value))points[at]=point.value;
   }
   if(style!=='shape'&&points.some(Number.isFinite)){
    if(lines.length>=12)throw Error('En fazla 12 çizgi eklenebilir.');
    lines.push({name,color:color(opt.color),points,broken:style==='style_linebr',hist:style==='style_histogram'||style==='style_columns'});
   }
  }
  if(!lines.length&&!marks.length)throw Error('Görünür plot veya plotshape sonucu yok. Bar sayısını ve periyotları kontrol edin.');
  self.postMessage({name:result.indicator?.title||'Pine',overlay:!!result.indicator?.overlay,
   lines,fills,marks:marks.sort((a,b)=>a.at-b.at),ignored:[...ignored]},lines.map(l=>l.points.buffer));
 }catch(e){self.postMessage({error:String(e.message||e).slice(0,400)})}
};
