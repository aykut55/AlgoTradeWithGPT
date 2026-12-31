'use strict';
function simulate({profits,capital,count,seed,threshold},report){
    if(!Number.isInteger(count)||count<1||count>100000||!Number.isInteger(seed)||seed<0||seed>4294967295||
       !Number.isFinite(threshold)||threshold<0||!(capital>0)||profits.length<2||!profits.every(Number.isFinite))
        throw Error('Pozitif sermaye, en az iki kapalı işlem ve geçerli ayarlar gerekiyor.');
    const random=()=>{
        seed=(seed+0x6D2B79F5)>>>0;
        let x=Math.imul(seed^(seed>>>15),1|seed);
        x^=x+Math.imul(x^(x>>>7),61|x);
        return ((x^(x>>>14))>>>0)/4294967296;
    };
    const values=Float64Array.from(profits);
    function measure(){
        let equity=capital,peak=capital,dd=0;
        for(const v of values){
            equity+=v;
            peak=Math.max(peak,equity);
            dd=Math.max(dd,100*(peak-equity)/peak);
        }
        return dd;
    }
    const original=measure(),samples=[];
    let hits=0,ruin=0;
    for(let i=0;i<count;i++){
        values.set(profits);
        for(let j=values.length-1;j>0;j--){
            const k=Math.floor(random()*(j+1)),v=values[j];
            values[j]=values[k];values[k]=v;
        }
        const d=measure();
        samples.push(d);
        if(d>=threshold)hits++;
        if(d>=100)ruin++;
        if((i+1)%Math.ceil(count/100)===0)report(i+1);
    }
    const sorted=samples.slice().sort((a,b)=>a-b);
    const q=p=>sorted[Math.ceil(p*count)-1];
    return {original,samples,hits,ruin,stats:[original,sorted[0],q(.5),q(.95),q(.99),sorted.at(-1),100*hits/count,100*ruin/count]};
}
if(typeof self!=='undefined')self.onmessage=e=>{
    try{self.postMessage(simulate(e.data,n=>self.postMessage(n)))}
    catch(error){self.postMessage({error:error.message})}
};
