(function () {
    'use strict';

    const hero = document.getElementById('heroProduct');
    const heroSection = document.getElementById('hero');
    if (!hero || !heroSection) return;

    // 3D tilt on mouse move
    heroSection.addEventListener('mousemove', function (e) {
        const rect = heroSection.getBoundingClientRect();
        const x = (e.clientX - rect.left) / rect.width - 0.5;
        const y = (e.clientY - rect.top) / rect.height - 0.5;
        const rotateY = x * 18;
        const rotateX = -y * 12;
        hero.style.transform = `perspective(800px) rotateX(${rotateX}deg) rotateY(${rotateY}deg)`;
    });

    heroSection.addEventListener('mouseleave', function () {
        hero.style.transform = 'perspective(800px) rotateX(0) rotateY(0)';
    });

    // Light particles
    const particles = document.querySelector('.hero-particles');
    if (particles) {
        for (let i = 0; i < 20; i++) {
            const p = document.createElement('span');
            p.className = 'particle';
            p.style.cssText = `
                position:absolute;
                width:${Math.random() * 4 + 2}px;
                height:${Math.random() * 4 + 2}px;
                background:rgba(201,162,39,${Math.random() * 0.4 + 0.1});
                border-radius:50%;
                left:${Math.random() * 100}%;
                top:${Math.random() * 100}%;
                animation: particleFloat ${Math.random() * 8 + 6}s ease-in-out infinite;
                animation-delay:${Math.random() * 5}s;
            `;
            particles.appendChild(p);
        }
    }

    const style = document.createElement('style');
    style.textContent = `
        @keyframes particleFloat {
            0%, 100% { transform: translateY(0) translateX(0); opacity: 0.3; }
            50% { transform: translateY(-30px) translateX(10px); opacity: 0.8; }
        }
    `;
    document.head.appendChild(style);

    // Parallax on scroll
    window.addEventListener('scroll', function () {
        const scrolled = window.scrollY;
        const bg = document.querySelector('.hero-bg');
        if (bg) bg.style.transform = `translateY(${scrolled * 0.3}px)`;
    });
})();
