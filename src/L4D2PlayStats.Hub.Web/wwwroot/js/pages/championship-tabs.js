(function () {
    var tabs = document.querySelector('.championship-tabs');
    var active = tabs && tabs.querySelector('li.active');

    if (!active || tabs.scrollWidth <= tabs.clientWidth)
        return;

    tabs.scrollLeft = Math.max(0, active.offsetLeft - (tabs.clientWidth - active.offsetWidth) / 2);
})();
