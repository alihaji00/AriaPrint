(function () {
    var btn = document.getElementById('relatedMore');
    var list = document.getElementById('relatedList');
    if (!btn || !list) return;                       // خبر بیشتری نیست

    var pageSize = parseInt(list.dataset.pageSize, 10) || 4;

    btn.addEventListener('click', function (e) {
        e.preventDefault();                          // لینک # صفحه رو بالا نبره

        // خبرهایی که هنوز مخفی‌ان
        var hidden = list.querySelectorAll('.related-item[hidden]');

        // ۴ تای اول مخفی‌ها رو نشون بده
        for (var i = 0; i < pageSize && i < hidden.length; i++) {
            hidden[i].hidden = false;
        }

        // اگه همه‌ی مخفی‌ها الان نشون داده شدن، دکمه دیگه لازم نیست
        if (hidden.length <= pageSize) btn.remove();
    });
})();