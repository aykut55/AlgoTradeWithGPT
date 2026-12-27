// Bu iki pencere yalnızca kullanıcı açtığında analiz ister.
window.setupZigZagAnalysis=function(api,profiles,quality,selected,select){
 const $=id=>document.getElementById(id);
 const number=new Intl.NumberFormat('en-US',{useGrouping:false,maximumFractionDigits:2});
 const fmt=x=>x==null?'—':number.format(x);
 const rate=(a,b)=>b?'%'+fmt(100*a/b):'—';
 const link=i=>i==null?'—':'<button type="button" data-bar="'+i+'">#'+i+'</button>';
 const table=(headers,rows)=>'<div class="zaRows"><table><thead><tr>'+headers.map(h=>'<th>'+h+'</th>').join('')+
  '</tr></thead><tbody>'+rows.map(r=>'<tr>'+r.map(v=>'<td>'+v+'</td>').join('')+'</tr>').join('')+'</tbody></table></div>';
 const panel=document.createElement('dialog');
 panel.id='zzAnalysisDialog';panel.setAttribute('aria-labelledby','zaTitle');
 panel.innerHTML=`<div class="chartGrip zqHead"><strong id="zaTitle"></strong><button type="button" title="Kapat" aria-label="Kapat">×</button></div>
  <div id="zaTabs"></div><section id="zaContent"></section>`;
 document.body.append(panel);
 const tabs=$('zaTabs'),body=$('zaContent');
 panel.querySelector('button').onclick=()=>panel.close();
 body.onclick=e=>{
  const button=e.target.closest('[data-bar]');
  if(button){panel.close();select(+button.dataset.bar,true);}
 };
 function stats(data,n){
  const forward=quality.current().ForwardBars;
  const note='<small>Tüm veri · Kalite filtresinden geçen teyitli dönüşler. Başarı, teyit kapanışından '+forward+
   ' bar sonra dipte daha yüksek, tepede daha düşük kapanış oranıdır. Eksik pencereler değerlendirmeye girmez.</small>';
  function summary(rows,band){
   const titles=[band?'Güç':'Profil','Dönüş','Ölçülen','Başarı','Ort. ↑ %','Ort. ↓ %','Mesafe','Teyit'];
   body.innerHTML=table(titles,rows.map((r,i)=>[band?['0 – &lt;25','25 – &lt;50','50 – &lt;75','75 – 100'][i]:'%'+fmt(r.profile),
    fmt(r.count),fmt(r.evaluated),rate(r.successes,r.evaluated),fmt(r.rise),fmt(r.fall),fmt(r.distance),fmt(r.delay)]))+
    '<small>Mesafe ve teyit bar ortalamasıdır.'+(band?' Güç hesaplanamayan dönüşler dışarıda kalır.':'')+'</small>'+note;
  }
  function distribution(){
   body.innerHTML=table(['Profil','MFE medyan %','MFE P90 %','MAE medyan %','MAE P90 %'],
    data.profiles.map(r=>['%'+fmt(r.profile),fmt(r.mfe50),fmt(r.mfe90),fmt(r.mae50),fmt(r.mae90)]))+
    '<small>Tüm veri · Dönüş fiyatından sonraki '+forward+' bar. P90, ölçümlerin en az %90’ının aşmadığı değerdir. Eksik pencereler dışarıda kalır.</small>';
  }
  function early(){
   const targets=[...new Set(data.early.map(r=>r.target))].sort((a,b)=>a-b);
   body.innerHTML='<div class="zaLine"><label>Hedef profil <select></select></label><span>#'+n+' kapanışına kadar</span></div><section></section>'+
    '<small>Aynı bar ve yönde, hedef profilden önce teyit edilen ham dönüşler. Yakalama = eşleşme / hedef dönüşleri. İsabet = eşleşme / küçük profil uyarıları. Eşzamanlı teyitler erken sayılmaz.</small>'+
    '<strong>#'+n+' kapanışında erken dönüş adayları</strong><div class="zaLine" id="zaAlerts"></div>'+
    '<small>Hedeften küçük profillerin bu kapanıştaki yeni teyitleri gösterilir. Hedef aynı dönüşü zaten teyit etmişse aday elenir. Kalite filtresi ve gelecek barlar kullanılmaz.</small>';
   const choice=body.querySelector('select');
   for(const t of targets)choice.add(new Option('%'+fmt(t),t));
   if(targets.length)choice.value=targets.includes(5)?5:targets.at(-1);
   choice.onchange=()=>{
    const target=+choice.value;
    const rows=data.early.filter(r=>r.target===target).sort((a,b)=>a.source-b.source);
    const alerts=data.alerts.filter(a=>a.target===target);
    $('zaAlerts').innerHTML=alerts.map(a=>'<span>%'+fmt(a.profile)+(a.peak?' Tepe ':' Dip ')+link(a.bar)+'</span>').join('')||'Yeni aday yok.';
    body.querySelector('section').innerHTML=rows.length?table(['Profil','Uyarı','Hedef','Eşleşme','Yakalama','İsabet','Ort. erken (bar)'],
     rows.map(r=>['%'+fmt(r.source),fmt(r.alerts),fmt(r.targets),fmt(r.matches),rate(r.matches,r.targets),rate(r.matches,r.alerts),fmt(r.lead)])):
     'Karşılaştırma için en az iki profil gerekli.';
   };
   choice.onchange();
  }
  for(const [name,draw] of [['Profiller',()=>summary(data.profiles,false)],['Güç grupları',()=>summary(data.strengthGroups,true)],['MFE / MAE',distribution],['Erken teyit',early]]){
   const button=document.createElement('button');button.textContent=name;
   button.onclick=()=>{
    for(const b of tabs.children)b.setAttribute('aria-pressed',String(b===button));
    draw();
   };
   tabs.append(button);
  }
  tabs.firstChild.click();
 }
 function reversals(data){
  const zone=z=>z?api.num(z.price)+' ('+z.count+' nokta)':'—';
  const sign=x=>x>0?'+'+x:String(x);
  body.innerHTML='<div class="zaLine"><strong>Yön puanı '+sign(data.score)+' / '+data.methods.length+'</strong>'+
   '<span>Destek '+zone(data.support)+'</span><span>Direnç '+zone(data.resistance)+'</span></div>'+
   table(['Yöntem','Yön','Bar','Teyit','Fiyat','Oy'],data.methods.map(m=>{
    const p=m.latest;
    return [m.name,p?(p.direction>0?'↑':p.direction<0?'↓':'Çift'):'—',link(p?.bar),link(p?.confirmation),
     p&&p.direction?api.num(p.price):'—',sign(m.vote)];
   }))+
   '<div class="zaLine"><span>ATR '+fmt(data.atr)+'</span><span>Donchian '+fmt(data.channelLow)+' – '+fmt(data.channelHigh)+'</span><span>Hacim '+fmt(data.volumeRatio)+' ×</span></div>'+
   '<small>Bar numarasına tıklayarak grafiğe git. Fractal, Swing, ATR ve uyumsuzluklarda son 20 barda teyit edilen son yön oy verir. Kanal, hacim ve bölge teması yalnızca seçili barda ölçülür.</small>'+
   '<small>+1 yukarı, −1 aşağı. Puan −8 ile +8 arasındadır. Destek ve direnç son 250 bardaki en az iki yakın fractal noktasından oluşur. Yalnızca bu kapanışa kadar bilinen veriler kullanılır.</small>';
 }
 function overview(data){
  function direction(rows){
   const up=rows.filter(r=>r.direction==='Up').length,down=rows.filter(r=>r.direction==='Down').length;
   const flat=rows.filter(r=>r.direction==='Flat').length;
   const name=!rows.length?'Profil yok':!up&&!down&&!flat?'Veri yetersiz':
    up>down?'Yükseliş':down>up?'Düşüş':flat>up?'Yatay':'Dengeli';
   return {name,net:up-down,row:[name,up,down,flat,rows.length-up-down-flat]};
  }
  const all=direction(data.trends),score=data.score;
  const headline=all.name==='Veri yetersiz'?'Trend için henüz yeterli teyit yok.':
   !all.net?'Yükseliş ve düşüş yönünde belirgin bir ağırlık yok.':
   (all.net>0?'Yükseliş':'Düşüş')+' ağırlıklı. '+(!score?'Dönüş yöntemlerinin oyları dengede.':
    score*all.net>0?'Dönüş yöntemleri de aynı yönde ağırlık gösteriyor.':
    'Dönüş yöntemleri ters yönde ağırlık gösteriyor. Trend değişimi henüz doğrulanmadı.');
  const group=(label,match)=>[label,...direction(data.trends.filter(r=>match(r.profile))).row];
  const zone=z=>z?api.num(z.price)+' ('+z.count+' nokta)':'bulunamadı';
  const turns=data.turns.map(t=>[t.peak?'Tepe':'Dip','%'+fmt(t.profile),link(t.bar),api.num(t.price),fmt(t.strength)]);
  body.innerHTML='<strong>'+headline+'</strong><div class="zaLine"><span>Kapanış '+api.num(data.close)+'</span>'+
   '<span>Trend gücü '+rate(Math.abs(all.net),data.trends.length)+'</span><span>Yön puanı '+(score>0?'+':'')+score+' / '+data.methodCount+'</span></div>'+
   table(['Ölçek','Trend','Yukarı','Aşağı','Yatay','Yetersiz'],[
    group('Kısa · ≤ %1',p=>p<=1),group('Orta · %1 &lt; sapma &lt; %5',p=>p>1&&p<5),group('Uzun · ≥ %5',p=>p>=5),
    ['Tümü',...all.row]])+
   '<div class="zaLine"><span>Destek '+zone(data.support)+'</span><span>Direnç '+zone(data.resistance)+'</span></div>'+
   '<strong>Bu kapanışta teyit edilen dönüşler</strong>'+
   (turns.length?table(['Tür','Profil','Dönüş barı','Fiyat','Güç / 100'],turns):'<p>Yeni dip veya tepe teyidi yok.</p>')+
   '<small>Ölçekler aynı grafikteki sapma yüzdelerine göre ayrılır. Trend gücü, yükselen ve düşen profil sayıları farkının mutlak değerinin tüm profillere oranıdır. Dönüş gücü yalnızca o ana kadar aynı barda teyit edilmiş aynı yönlü profilleri sayar. Kalite filtresi uygulanmaz.</small>';
 }
 const buttons=[$('zzStats'),$('zzReversals'),$('zzOverview')];
 async function open(kind){
  if(!api.ready())return;
  const n=selected();
  buttons.forEach(b=>b.disabled=true);
  $('zaTitle').textContent=kind==='statistics'?'ZigZag İstatistikleri':
   (kind==='overview'?'Genel Değerlendirme':'Dönüş Analizi')+' · #'+n+' · '+api.date(n);
  tabs.replaceChildren();body.textContent='Hesaplanıyor…';panel.showModal();
  try{
   const payload=kind==='statistics'?{profiles,quality:quality.current()}:profiles;
   const options=kind==='reversals'?{}:{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(payload)};
   const response=await fetch('/zigzag/'+kind+'?bar='+n,options);
   const result=await response.json();
   if(!response.ok)throw Error(result);
   if(kind==='statistics')stats(result,n);
   else if(kind==='overview')overview(result);
   else reversals(result);
  }catch(error){body.textContent='Analiz tamamlanamadı. '+error.message;}
  finally{buttons.forEach(b=>b.disabled=false);}
 }
 $('zzStats').onclick=()=>open('statistics');
 $('zzReversals').onclick=()=>open('reversals');
 $('zzOverview').onclick=()=>open('overview');
};
