(function(){
 'use strict';var root=document.querySelector('[data-registration-documents]');if(!root)return;
 var type=document.getElementById('ClientTypeId'),fields=root.querySelector('[data-document-fields]'),status=root.querySelector('[data-document-status]'),version=0;
 async function load(){var current=++version;fields.replaceChildren();status.textContent='';if(!type.value){fields.textContent=root.dataset.selectType;return;}
 try{var response=await fetch(root.dataset.url+'?id='+encodeURIComponent(type.value),{credentials:'same-origin'});if(!response.ok)throw Error();var markup=await response.text();if(current!==version)return;fields.innerHTML=markup;}
 catch(error){if(current===version)status.textContent=root.dataset.error;}}
 type.addEventListener('change',load);root.querySelector('[data-document-retry]').addEventListener('click',load);
})();
