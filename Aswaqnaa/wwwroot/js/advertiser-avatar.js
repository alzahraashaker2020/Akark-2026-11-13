(() => {
    document.addEventListener('error', event => {
        const image = event.target;
        if (image instanceof HTMLImageElement && image.matches('[data-advertiser-avatar],[data-profile-preview]')) image.hidden = true;
    }, true);
    document.querySelectorAll('[data-advertiser-avatar],[data-profile-preview]').forEach(image => { if(image.complete && !image.naturalWidth) image.hidden=true; });
    document.querySelectorAll('[data-profile-upload]').forEach(group => {
        const input = group.querySelector('[data-profile-file]');
        const preview = group.querySelector('[data-profile-preview]');
        const initial = preview.getAttribute('src');
        let url;
        input.addEventListener('change', () => {
            if (url) { URL.revokeObjectURL(url); url = null; }
            const file = input.files[0];
            if (!file) { if(initial) preview.src=initial; else preview.removeAttribute('src'); preview.hidden=!initial; return; }
            if (file.size > 5 * 1024 * 1024 || !['image/jpeg','image/png','image/webp'].includes(file.type)) { preview.hidden=true; return; }
            url=URL.createObjectURL(file); preview.src=url; preview.hidden=false;
        });
    });
})();
