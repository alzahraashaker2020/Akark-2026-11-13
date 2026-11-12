(function(){
    function cycle(root,months){
        root.querySelectorAll('[data-price-cycle]').forEach(function(el){el.hidden=el.dataset.priceCycle!==String(months);});
        root.querySelectorAll('[data-billing-cycle]').forEach(function(el){el.setAttribute('aria-pressed',String(el.dataset.billingCycle===String(months)));});
    }
    function selected(root,id){root.querySelectorAll('[data-plan-card]').forEach(function(card){var active=card.dataset.planCard===String(id);card.classList.toggle('is-selected',active);var button=card.querySelector('[data-plan-choose]');if(button)button.setAttribute('aria-pressed',String(active));});}
    document.querySelectorAll('[data-package-cards]').forEach(function(root){
        var period=root.dataset.cycleSelect?document.getElementById(root.dataset.cycleSelect):null;
        var plan=root.dataset.planSelect?document.getElementById(root.dataset.planSelect):null;
        root.querySelectorAll('[data-billing-cycle]').forEach(function(button){button.addEventListener('click',function(){var months=button.dataset.billingCycle;cycle(root,months);if(period){period.value=months;period.dispatchEvent(new Event('change',{bubbles:true}));}});});
        root.querySelectorAll('[data-plan-choose]').forEach(function(button){button.addEventListener('click',function(){if(plan){plan.value=button.dataset.planChoose;plan.dispatchEvent(new Event('change',{bubbles:true}));selected(root,plan.value);}});});
        if(period){period.addEventListener('change',function(){cycle(root,period.value);});cycle(root,period.value);}else cycle(root,root.dataset.initialCycle||1);
        if(plan){plan.addEventListener('change',function(){selected(root,plan.value);});selected(root,plan.value);}
    });
    document.querySelectorAll('form[data-single-submit]').forEach(function(form){form.addEventListener('submit',function(event){if(event.defaultPrevented||!form.checkValidity())return;var buttons=form.querySelectorAll('button[type=submit]');setTimeout(function(){if(!event.defaultPrevented)buttons.forEach(function(b){b.disabled=true;});},0);});});
    window.addEventListener('pageshow',function(){document.querySelectorAll('form[data-single-submit] button[type=submit]').forEach(function(button){button.disabled=false;});});
})();
