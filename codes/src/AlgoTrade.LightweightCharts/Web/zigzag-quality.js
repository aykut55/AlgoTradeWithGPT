// Filtre kararları ve ölçümler C# tarafında, tüm profillerin özgün dönüşleriyle hesaplanır.
window.createZigZagQuality=function(profiles,defaults,commit){
 const $=id=>document.getElementById(id);
 const integer=n=>n.toLocaleString('tr-TR');
 const metrics=[
  ['Consensus','Ortak profil','Aynı yönde dönüş bildiren ayrı profil sayısı.',profiles.length,true],
  ['WeightedConsensusPct','Ağırlıklı katılım (%)','Katılan profillerin sapma yüzdeleri toplamının tüm profillere oranı.',100],
  ['PriceChangePct','Fiyat değişimi |%|','Aynı profilin önceki ham dönüşünden itibaren mutlak değişim. Etikette işaret korunur.'],
  ['BarDistance','Bar mesafesi','Aynı profilin bir önceki ham dönüşünden geçen bar sayısı.',2147483647,true],
  ['ConfirmationDelay','Teyit gecikmesi','Dönüşten teyide kadar geçen bar sayısı.',2147483647,true],
  ['Strength','Dönüş gücü','Deneysel puan. Ortak profil oranı %50, ağırlıklı katılım %25 ve hareket büyüklüğü %25.',100],
  ['MfePct','MFE · lehte (%)','Dönüşten sonraki pencerede en büyük lehte hareket. Dipte yükseliş, tepede düşüş.'],
  ['MaePct','MAE · aleyhte (%)','Dönüşten sonraki pencerede en büyük aleyhte hareket. Dipte düşüş, tepede yükseliş.']
 ];
 const panel=document.createElement('dialog');
 panel.id='zzQualityDialog';panel.setAttribute('aria-labelledby','zzQualityTitle');
 panel.innerHTML=`<form>
  <div class="zqHead chartGrip"><strong id="zzQualityTitle">ZigZag Kalite Filtreleri</strong>
   <button type="button" id="zqClose" aria-label="Kapat">×</button></div>
  <div id="zqCounts" aria-live="polite"></div>
  <div class="zqWindow">
   <label>Tolerans (± bar)<input id="zqTolerance" type="number" min="0" max="2147483647" required></label>
   <label>MFE / MAE (ileri bar)<input id="zqForward" type="number" min="1" max="2147483647" required></label>
  </div>
  <div id="zqGrid"><small>Ölçüm</small><small>En az</small><small>En çok</small></div>
  <small id="zqHelp">Boş sınırlar uygulanmaz. Toleransta aynı profil, her yön için bir oy verir. MFE ve MAE gelecek barları kullanır.</small>
  <output id="zqMessage" role="status"></output>
  <div class="zqActions"><button id="zqReset" type="button">Sıfırla</button>
   <button id="zqDefault" type="button">Koşum ayarları</button><button id="zqApply">Uygula</button></div>
 </form>`;
 document.body.append(panel);
 const form=panel.firstChild,grid=$('zqGrid'),message=$('zqMessage'),button=$('zzQuality');
 const controls=new Map();
 for(const [key,label,help,max,whole] of metrics){
  const name=document.createElement('span');
  name.textContent=label;name.title=help;
  grid.append(name);
  const fields=['Min','Max'].map((bound,i)=>{
   const input=document.createElement('input');
   input.id='zq'+key+bound;input.type='number';input.min=key==='Consensus'?1:0;
   if(max!=null)input.max=max;
   input.step=whole?'1':'any';input.placeholder='—';input.title=help;
   input.setAttribute('aria-label',label+(i?' en çok':' en az'));
   input.oninput=()=>input.setCustomValidity('');
   grid.append(input);return input;
  });
  controls.set(key,fields);
 }
 let applied=structuredClone(defaults),busy=false,info=new WeakMap(),total=0,kept=0;
 function resetValues(){
  const values={ToleranceBars:0,ForwardBars:20};
  for(const [key] of metrics)values[key]={Min:key==='Consensus'?1:null,Max:null};
  return values;
 }
 function fill(q){
  $('zqTolerance').value=q.ToleranceBars;$('zqForward').value=q.ForwardBars;
  for(const [key,[min,max]] of controls){
   min.value=q[key].Min??'';max.value=q[key].Max??'';
   min.setCustomValidity('');max.setCustomValidity('');
  }
  message.textContent='';
 }
 function read(){
  const q={ToleranceBars:$('zqTolerance').valueAsNumber,ForwardBars:$('zqForward').valueAsNumber};
  for(const [key,[min,max]] of controls){
   const a=min.value===''?null:min.valueAsNumber,b=max.value===''?null:max.valueAsNumber;
   if(a!=null&&b!=null&&a>b){
    max.setCustomValidity('Üst sınır alt sınırdan küçük olamaz.');
    max.reportValidity();return null;
   }
   q[key]={Min:a,Max:b};
  }
  return q;
 }
 function filtered(){
  if(applied.ToleranceBars!==0||applied.ForwardBars!==20)return true;
  return metrics.some(([key])=>{
   const {Min,Max}=applied[key];
   return Max!=null||(Min!=null&&(key!=='Consensus'||Min>1));
  });
 }
 function decode(buffer){
  const ints=new Int32Array(buffer),floats=new Float32Array(buffer);
  if(ints[0]!==0x31515a5a||ints[1]!==profiles.length)throw Error('Kalite verisi geçersiz.');
  let at=2,raw=0,accepted=0,dips=0;
  const map=new WeakMap();
  const series=profiles.map(()=>{
   const count=ints[at++],n=ints[at++];
   if(!Number.isInteger(n)||n<0||n>count||at+n*9>ints.length)throw Error('Eksik ZigZag ölçümleri.');
   raw+=count;accepted+=n;
   const s=new Int32Array(n*2);
   map.set(s,{at,ints,floats});
   for(let i=0;i<n;i++,at+=9){
    s[2*i]=ints[at];s[2*i+1]=ints[at+1];
    if(s[2*i]<0)dips++;
   }
   return s;
  });
  if(at!==ints.length)throw Error('Beklenmeyen ZigZag verisi.');
  return {series,map,raw,accepted,dips};
 }
 function sync(){
  const summary=integer(kept)+' / '+integer(total);
  button.textContent='Kalite'+(filtered()?' · '+integer(kept):'');
  button.classList.toggle('on',filtered());
  button.title='Eşleşen / toplam dönüş · '+summary;
  $('zzMin').value=applied.Consensus.Min??1;
  $('zzMin').max=applied.Consensus.Max??profiles.length;
 }
 async function apply(q,values=profiles,valid=()=>true){
  if(busy)throw Error('Hesaplama sürüyor.');
  busy=true;
  const inputs=[...form.querySelectorAll('input,button'),button,$('zzMin'),$('zzExport')];
  inputs.forEach(el=>el.disabled=true);
  message.textContent='Dönüşler hesaplanıyor…';
  button.textContent='Hesaplanıyor…';
  try{
   const response=await fetch('/zigzag/quality',{method:'POST',headers:{'Content-Type':'application/json'},
    body:JSON.stringify({profiles:values,quality:q})});
   if(!response.ok)throw Error(await response.json().catch(()=> 'Kalite verisi alınamadı.'));
   const result=decode(await response.arrayBuffer());
   if(!valid())return false;
   info=result.map;applied=structuredClone(q);kept=result.accepted;total=result.raw;
   values.forEach((v,i)=>profiles[i]=v);
   $('zqCounts').innerHTML='<b>'+integer(kept)+'</b> / '+integer(total)+' dönüş · '+profiles.length+
    ' profil <span>'+integer(result.dips)+' dip</span> <span>'+integer(kept-result.dips)+' tepe</span>';
   commit(result.series);
   message.textContent=kept?'Filtreler uygulandı.':'Hiçbir dönüş eşleşmedi. Sınırları genişletin.';
   return true;
  }finally{
   busy=false;inputs.forEach(el=>el.disabled=false);sync();
  }
 }
 function metric(s,j){
  const {at,ints,floats}=info.get(s),i=at+j*9;
  return {count:ints[i+2],weighted:floats[i+3],change:floats[i+4],distance:ints[i+5],
   strength:floats[i+6],mfe:floats[i+7],mae:floats[i+8]};
 }
 function details(s,j){
  const m=metric(s,j),num=n=>Number.isFinite(n)?n.toFixed(2):'—';
  return '<div class="zqValues"><span>Ortak '+m.count+'/'+profiles.length+'</span><span>Ağırlık '+num(m.weighted)+'%</span>'+
   '<span>Mesafe '+(m.distance<0?'—':m.distance)+'</span><span>Güç '+num(m.strength)+'</span>'+
   '<span>MFE % '+num(m.mfe)+'</span><span>MAE % '+num(m.mae)+'</span></div>';
 }
 function open(){
  fill(applied);panel.showModal();
 }
 button.onclick=open;
 $('zqClose').onclick=()=>panel.close();
 panel.oncancel=e=>{if(busy)e.preventDefault();};
 form.onkeydown=e=>e.stopPropagation();
 form.oninput=()=>{message.textContent='';for(const [,fields] of controls)fields[1].setCustomValidity('');};
 form.onsubmit=async e=>{
  e.preventDefault();
  const q=read();
  if(q)try{await apply(q);}catch(err){message.textContent=err.message;}
 };
 function replace(q){fill(q);form.requestSubmit();}
 $('zqReset').onclick=()=>replace(resetValues());
 $('zqDefault').onclick=()=>replace(defaults);
 $('zzMin').onchange=async e=>{
  const q=structuredClone(applied);
  q.Consensus.Min=Math.min(q.Consensus.Max??profiles.length,Math.max(1,Math.round(+e.target.value)||1));
  try{await apply(q);}catch(err){$('zzStatus').textContent=err.message;}
 };
 return {apply,details,metric,filtered,current:()=>applied};
};
