(() => {
    const form=document.querySelector('[data-ad-batch]');if(!form)return;
    const services=[...form.querySelectorAll('input[name="ServiceIds"]')];
    const select=form.querySelector('[data-ad-area-select]'),search=form.querySelector('#ad-area-search');
    const areaResults=form.querySelector('[data-ad-area-options]'),selectedList=form.querySelector('[data-ad-area-selected]');
    const areaStatus=form.querySelector('[data-ad-area-status]'),submit=form.querySelector('[data-ad-submit]');
    const status=form.querySelector('[data-ad-quote-status]'),total=form.querySelector('[data-ad-quote-total]'),lines=form.querySelector('[data-ad-quote-lines]');
    const quoteValue=form.querySelector('[name="QuotedTotal"]'),order=form.querySelector('[name="OrderId"]'),brief=form.querySelector('[name="Brief"]');
    const selected=new Map([...select.selectedOptions].map(o=>[Number(o.value),o.text]));
    let results=[],timer,searchTimer,request,areaRequest,revision=0;
    select.hidden=true;
    function sync(){
        const chosen=services.filter(c=>c.checked&&!c.disabled);
        const needs=chosen.some(c=>c.dataset.listing==='true'),regional=chosen.some(c=>c.dataset.regional==='true'),details=chosen.some(c=>c.dataset.listing!=='true');
        form.querySelector('[data-ad-listing]').hidden=!needs;order.disabled=!needs;order.required=needs;
        form.querySelector('[data-ad-regions]').hidden=!regional;select.disabled=!regional;
        form.querySelector('[data-ad-brief]').hidden=!details;brief.disabled=!details;brief.required=details;
        const included=form.querySelector('[data-ad-included]');if(included){const available=chosen.some(c=>c.dataset.project==='true');included.hidden=!available;included.querySelector('input').disabled=!available;if(!available)included.querySelector('input').checked=false;}
    }
    function dirty(){revision++;request?.abort();submit.disabled=true;quoteValue.value='';total.textContent='— EGP';clearTimeout(timer);sync();timer=setTimeout(quote,450);}
    function renderAreas(){
        select.replaceChildren();selectedList.replaceChildren();areaResults.replaceChildren();
        selected.forEach((text,id)=>{const option=new Option(text,id,true,true);select.add(option);const button=document.createElement('button');button.type='button';button.className='bf-ad-area-chip';button.textContent=text+' ×';button.addEventListener('click',()=>{selected.delete(id);renderAreas();dirty();});selectedList.append(button);});
        results.forEach(item=>{const label=document.createElement('label'),input=document.createElement('input'),text=document.createElement('span');input.type='checkbox';input.value=item.id;input.checked=selected.has(item.id);text.textContent=item.text;input.addEventListener('change',()=>{if(input.checked)selected.set(item.id,item.text);else selected.delete(item.id);renderAreas();dirty();});label.append(input,text);areaResults.append(label);});
        areaStatus.textContent=selected.size?form.dataset.count+': '+selected.size:'';
    }
    async function loadAreas(){
        areaRequest?.abort();areaRequest=new AbortController();
        try{const response=await fetch(form.dataset.areasUrl+'?term='+encodeURIComponent(search.value),{signal:areaRequest.signal,headers:{'Accept':'application/json'}});if(!response.ok)throw Error();results=await response.json();renderAreas();if(!results.length)areaStatus.textContent=form.dataset.empty;}
        catch(error){if(error.name!=='AbortError')areaStatus.textContent=form.dataset.error;}
    }
    async function quote(){
        clearTimeout(timer);const version=revision;request?.abort();request=new AbortController();submit.disabled=true;quoteValue.value='';status.textContent=form.dataset.loading;lines.replaceChildren();
        try{const response=await fetch(form.dataset.quoteUrl,{method:'POST',body:new FormData(form),signal:request.signal,headers:{'Accept':'application/json'}});if(!response.ok)throw Error();const data=await response.json();if(version!==revision)return;if(!data.ok){status.textContent=data.message;return;}
            data.lines.forEach(line=>{const row=document.createElement('p');row.className='bf-ad-quote-row';const label=document.createElement('span'),price=document.createElement('b');label.textContent=line.name+(line.perArea?' ('+line.areaCount+' × '+line.unitPrice+' EGP)':'');price.dir='ltr';price.textContent=new Intl.NumberFormat(document.documentElement.lang,{maximumFractionDigits:2}).format(line.price)+' EGP';row.append(label,price);lines.append(row);});
            total.textContent=new Intl.NumberFormat(document.documentElement.lang,{maximumFractionDigits:2}).format(data.total)+' EGP';quoteValue.value=String(data.total);status.textContent='';submit.disabled=false;
        }catch(error){if(error.name!=='AbortError'&&version===revision)status.textContent=form.dataset.error;}
    }
    search.addEventListener('input',()=>{clearTimeout(searchTimer);searchTimer=setTimeout(loadAreas,300);});
    form.addEventListener('input',event=>{if(event.target!==search&&event.target.name!=='QuotedTotal')dirty();});
    form.addEventListener('change',event=>{if(event.target.name==='ServiceIds'||event.target.name==='OrderId'||event.target.name==='UseIncluded')dirty();});
    form.querySelector('[data-ad-refresh]').addEventListener('click',quote);
    form.addEventListener('submit',event=>{if(submit.disabled||!quoteValue.value){event.preventDefault();quote();}else submit.disabled=true;});
    renderAreas();sync();loadAreas();dirty();
})();
