(function(){
    var timer;
    function update(){
        if(timer)clearTimeout(timer);
        var next=2147483647;
        document.querySelectorAll('[data-featured-until]').forEach(function(badge){
            var until=Date.parse(badge.getAttribute('data-featured-until'));
            if(!Number.isFinite(until))return;
            var remaining=until-Date.now();
            if(remaining<=0){var card=badge.closest('.bf-featured-card');badge.remove();if(card&&!card.querySelector('[data-featured-until]'))card.classList.remove('bf-featured-card');}
            else next=Math.min(next,remaining);
        });
        if(document.querySelector('[data-featured-until]'))timer=setTimeout(update,Math.min(2147483647,Math.max(1,next)));
    }
    update();document.addEventListener('visibilitychange',function(){if(!document.hidden)update();});
})();
