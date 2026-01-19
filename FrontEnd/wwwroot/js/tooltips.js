window.enableTooltips = function () {
    const list = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    list.forEach(el => {
        if (!el._tooltip) {
            el._tooltip = new bootstrap.Tooltip(el);
        }
    });
};
