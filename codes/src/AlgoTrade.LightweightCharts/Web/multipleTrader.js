// Bu bölüm yalnızca MultipleTrader şablonunun grafik kapsamına eklenir.
(()=>{
 const dialog=$('mtTable'),grid=$('mtGrid'),input=$('mtNumber'),status=$('mtRange');
 const firstButton=$('mtFirst'),lastButton=$('mtLast');
 const menu=$('mtMenu'),full=$('mtFull'),prev=$('mtPrev'),next=$('mtNext');
 let page=null,selected=0,request=null;
 const titles={BarNo:'Bar',Date:'Tarih',Time:'Saat',Open:'Açılış',High:'Yüksek',Low:'Düşük',Close:'Kapanış',
  Volume:'Hacim',Size:'Miktar',Change:'Fark','Change%':'Fark %',VoteSource:'Oy kaynağı',
  BuyVotes:'AL',SellVotes:'SAT',FlatVotes:'FLAT',Consensus:'Bileşke',Target:'İletilen hedef',
  AppliedCommand:'Uygulanan',Exit:'Çıkış',EntryBlock:'Giriş engeli',ReEntryLock:'Giriş kilidi',ReEntryBlocked:'Engellendi'};
 const signals={Buy:'AL',Sell:'SAT',Flat:'FLAT',None:'—',StopLoss:'SL',TakeProfit:'TP',EndOfSession:'Seans sonu',
  ReverseSignal:'Ters yön',Skip:'Atla',Long:'Long',Short:'Short'};
 function jump(index){
  if(!busy&&data===sourceData){
   dialog.close();selectedCopyBar=index;
   go(index,Math.min(160,capacity()));
   label(lastVisible,index);
  }else status.textContent='Grafiğe gitmek için normal bar görünümünü açın.';
 }
 function paint(){
  if(!page)return;
  const {columns,accounts,rows,start,first,last}=page;
  const head=document.createElement('tr'),body=document.createDocumentFragment();
  const fields=[];
  function add(index,title,kind=''){
   const th=document.createElement('th');th.textContent=title;th.title=columns[index];
   head.append(th);fields.push({index,kind});
  }
  for(const i of [0,1,2,6])add(i,titles[columns[i]]);
  add(13,accounts[0]+(full.checked?' · Sinyal':''),'direction');
  add(14,accounts[0]+' · Pozisyon','direction');
  const decisions=['Consensus','Target','AppliedCommand','EntryBlock'];
  for(const key of decisions){
   const i=columns.indexOf(key);
   if(i>=0)add(i,titles[key],key);
  }
  if(full.checked){
   for(const i of [3,4,5,7,8,9,10])add(i,titles[columns[i]]);
  }
  accounts.forEach((name,j)=>{
   const k=11+j*4;
   if(full.checked){
    add(k,name+' · Yön','action');add(k+1,name+' · Seviye');
   }
   if(j>0){
    add(k+2,name+(full.checked?' · Sinyal':''),'direction');
    if(full.checked)add(k+3,name+' · Pozisyon','direction');
   }
  });
  for(let i=11+accounts.length*4;i<columns.length;i++){
   const key=columns[i];
   if(decisions.includes(key)||(!full.checked&&['VoteSource','ReEntryBlocked'].includes(key)))continue;
   add(i,titles[key]||key,key);
  }
  for(const row of rows){
   const index=Number(row[0]),tr=document.createElement('tr');
   if(index===selected)tr.className='mtSelected';
   for(const {index:i,kind} of fields){
    const value=row[i],td=document.createElement('td');
    if(i===0){
     const link=document.createElement('button');link.textContent=value;link.title='Grafikte göster';
     link.onclick=()=>jump(index);td.append(link);
    }else{
     let text=value||'—';
     if(kind==='ReEntryBlocked')text=value==='1'?'Evet':'—';
     else if(kind==='direction')text=value==='1'?'+1':value;
     else if(kind)text=signals[value]??text;
     if(kind==='direction'||['Consensus','Target','AppliedCommand','action'].includes(kind)){
      if(['Buy','Long','1'].includes(value))td.className='mtBuy';
      if(['Sell','Short','-1'].includes(value))td.className='mtSell';
     }
     if(kind==='ReEntryLock'&&value!=='None'||kind==='ReEntryBlocked'&&value==='1'||kind==='Exit'&&value!=='None')td.className='mtAlert';
     td.textContent=text;
    }
    tr.append(td);
   }
   body.append(tr);
  }
  grid.querySelector('thead').replaceChildren(head);
  grid.querySelector('tbody').replaceChildren(body);
  grid.querySelector('.mtSelected')?.scrollIntoView({block:'center',inline:'nearest'});
  firstButton.disabled=prev.disabled=start===first;lastButton.disabled=next.disabled=start+rows.length>last;
  status.textContent=start+' – '+(start+rows.length-1)+' / '+(last-first+1)+' bar';
  $('mtMeta').textContent=sym+' · '+tf+' · '+analysis.strategyName+' · Oy kaynağı: '+page.source;
 }
 async function show(index){
  request?.abort();
  const controller=request=new AbortController();
  status.textContent='Yükleniyor…';firstButton.disabled=lastButton.disabled=prev.disabled=next.disabled=true;
  try{
   const response=await fetch('/multipleTrader/bars?bar='+index,{signal:controller.signal});
   if(!response.ok)throw Error('Tablo yüklenemedi.');
   const result=await response.json();
   if(controller.signal.aborted)return;
   page=result;selected=clamp(index,page.first,page.last);
   input.min=page.first;input.max=page.last;input.value=selected;
   paint();
  }catch(error){
   if(!controller.signal.aborted)status.textContent=error.message;
  }
 }
 $('mtOpen').onclick=()=>{
  menu.hidePopover();
  if(!loaded||busy||!analysis){notifyPeriod('Koşum henüz hazır değil.');return}
  const index=data===sourceData?selectedCopyBar??Math.floor((viewStart+viewEnd-1)/2):0;
  dialog.showModal();show(index);
 };
 // Teyitli grafikte OHLC seçimini Entry Confirmation menüsü yönetir.
 $('mtSignals').hidden=confirmed;
 $('mtSignals').onclick=()=>{menu.hidePopover();openSignalDialog(panelById.pane4)};
 $('mtFind').onsubmit=e=>{e.preventDefault();show(input.valueAsNumber)};
 firstButton.onclick=()=>show(page.first);
 lastButton.onclick=()=>show(page.last);
 prev.onclick=()=>show(Math.max(page.first,page.start-51));
 next.onclick=()=>show(Math.min(page.last,page.start+page.rows.length+50));
 full.onchange=paint;
 $('mtClose').onclick=()=>dialog.close();
 dialog.onclose=()=>request?.abort();
})();
