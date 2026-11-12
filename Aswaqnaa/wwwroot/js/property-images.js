(function(){
    document.querySelectorAll('[data-property-image]').forEach(function(image){
        function fallback(){ image.onerror=null; image.src='/images/property-placeholder.svg'; }
        image.addEventListener('error',fallback,{once:true});
        if(image.complete && image.naturalWidth===0)fallback();
    });
})();
