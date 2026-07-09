(function () {
    'use strict';

    document.querySelectorAll('[data-tilt]').forEach(function (card) {
        card.addEventListener('mousemove', function (e) {
            const rect = card.getBoundingClientRect();
            const x = (e.clientX - rect.left) / rect.width - 0.5;
            const y = (e.clientY - rect.top) / rect.height - 0.5;
            card.style.transform = `perspective(600px) rotateX(${-y * 8}deg) rotateY(${x * 8}deg) translateY(-4px)`;
        });
        card.addEventListener('mouseleave', function () {
            card.style.transform = '';
        });
    });

    const items = document.querySelectorAll('.product-item');
    items.forEach(function (item, i) {
        item.style.transitionDelay = (i * 0.08) + 's';
    });
})();
