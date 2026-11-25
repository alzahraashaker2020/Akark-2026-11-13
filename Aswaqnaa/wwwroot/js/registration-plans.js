(function(){
 const type=document.getElementById('ClientTypeId'),plan=document.getElementById('Id_FetureSubscription');
 const allowed=JSON.parse(document.getElementById('free-plan-types').textContent);
 function update(){const chosen=!!type.value,free=allowed.includes(Number(type.value));
 document.querySelectorAll('[data-free-plan]').forEach(el=>{const blocked=!chosen||(el.dataset.freePlan==='true'&&!free);el.hidden=blocked;if(el.tagName==='OPTION')el.disabled=blocked;});
 if(plan.selectedOptions[0]?.disabled){plan.value='';plan.dispatchEvent(new Event('change',{bubbles:true}));}}
 type.addEventListener('change',update);update();})();