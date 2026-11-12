(function () {
 'use strict';
 document.querySelectorAll('[data-property-search]').forEach(function (form) {
  var status=form.querySelector('[data-search-status]'), versions=new WeakMap();
  function reset(select) { select.replaceChildren(new Option(form.dataset.all, '')); }
  async function load(source,target,url) {
   var version=(versions.get(target)||0)+1;versions.set(target,version);reset(target);status.textContent='';
   if(!source.value){target.disabled=false;return;} target.disabled=true;
   try {var response=await fetch(url+'?id='+encodeURIComponent(source.value),{credentials:'same-origin'});if(!response.ok)throw Error();var items=await response.json();if(versions.get(target)!==version)return;items.forEach(function(item){target.add(new Option(item.name,item.id));});}
   catch(error){if(versions.get(target)===version)status.textContent=form.dataset.error;}
   finally{if(versions.get(target)===version)target.disabled=false;}
  }
  var governorate=form.querySelector('#Gover_Id'),city=form.querySelector('#IdCity'),area=form.querySelector('#IdArea'),category=form.querySelector('#IdCategory'),product=form.querySelector('#IdProudct');
  governorate.addEventListener('change',function(){versions.set(area,(versions.get(area)||0)+1);reset(area);area.disabled=false;load(governorate,city,form.dataset.cityUrl);});
  city.addEventListener('change',function(){load(city,area,form.dataset.areaUrl);});
  category.addEventListener('change',function(){load(category,product,form.dataset.productUrl);});
 });
})();
