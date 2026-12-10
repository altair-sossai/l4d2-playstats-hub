var draftBannerConfig = JSON.parse(document.getElementById("draft-banner-config").textContent);

(function () {
    var prefix = 'draft-banner-hidden-until-';

    function hiddenUntil(id) {
        try {
            return parseInt(localStorage.getItem(prefix + id) || '0', 10);
        } catch (e) {
            return 0;
        }
    }

    function hiddenFor(banner) {
        var hours = parseInt(banner.getAttribute('data-banner-hidden-hours') || '', 10);

        return isNaN(hours) ? draftBannerConfig.values.hiddenMilliseconds : hours * 3600000;
    }

    Array.prototype.forEach.call(document.querySelectorAll('[data-draft-banner]'), function (banner) {
        var id = banner.getAttribute('data-draft-banner');

        if (Date.now() >= hiddenUntil(id))
            banner.classList.remove('hidden');

        banner.querySelector('.draft-banner-close').addEventListener('click', function () {
            banner.classList.add('hidden');

            try {
                localStorage.setItem(prefix + id, String(Date.now() + hiddenFor(banner)));
            } catch (e) {
            }
        });
    });
})();
