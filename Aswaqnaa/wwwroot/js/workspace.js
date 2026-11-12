(function(){
 'use strict';
 var shell=document.querySelector('.bf-workspace');if(!shell)return;
 shell.querySelectorAll('.bf-workspace-content table.table').forEach(function(table){if(table.closest('.bf-legacy-table,.bf-table-wrap,.table-responsive'))return;var wrapper=document.createElement('div');wrapper.className='bf-legacy-table';table.parentNode.insertBefore(wrapper,table);wrapper.appendChild(table);});
 var navigation=shell.querySelector('.bf-workspace-navigation');
 if(navigation){var mobile=window.matchMedia('(max-width:999px)');function resizeNavigation(){navigation.open=!mobile.matches;}resizeNavigation();if(mobile.addEventListener)mobile.addEventListener('change',resizeNavigation);else mobile.addListener(resizeNavigation);}
})();
