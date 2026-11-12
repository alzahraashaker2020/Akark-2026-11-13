(function(){
    var links=document.querySelectorAll('[data-interest-unread-url]');
    function refreshCounts(){if(document.hidden)return;links.forEach(function(link){var url=link.getAttribute('data-interest-unread-url');if(!url)return;fetch(url,{credentials:'same-origin',headers:{'Accept':'application/json'}}).then(function(r){if(!r.ok)throw Error();return r.json();}).then(function(data){var badge=link.querySelector('.bf-interest-count');if(badge && Number.isInteger(data.count)){badge.textContent=data.count;badge.hidden=data.count===0;}}).catch(function(){});});}
    if(links.length){setInterval(refreshCounts,30000);document.addEventListener('visibilitychange',refreshCounts);}
    var updates=document.querySelector('[data-interest-updates-url]');
    function checkThread(){if(!updates || document.hidden)return;fetch(updates.getAttribute('data-interest-updates-url'),{credentials:'same-origin',headers:{'Accept':'application/json'}}).then(function(r){if(!r.ok)throw Error();return r.json();}).then(function(data){if(data.lastMessageId!==Number(updates.getAttribute('data-last-message')) || data.lastEventId!==Number(updates.getAttribute('data-last-event')) || data.status!==Number(updates.getAttribute('data-status')))updates.hidden=false;}).catch(function(){});}
    if(updates){setInterval(checkThread,15000);document.addEventListener('visibilitychange',checkThread);}
    var read=document.querySelector('[data-interest-read]');
    if(read){fetch(read.action,{method:'POST',credentials:'same-origin',body:new FormData(read),headers:{'Accept':'application/json'}}).then(function(r){if(!r.ok)throw Error();return r.json();}).then(function(data){if(data.rowVersion){document.querySelectorAll('input[name="rowVersion"]').forEach(function(input){input.value=data.rowVersion;});}refreshCounts();}).catch(function(){});}
})();
