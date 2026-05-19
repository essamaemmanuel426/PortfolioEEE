// ===== NAVBAR SCROLL =====
const nav = document.getElementById('mainNav');
window.addEventListener('scroll', () => {
    nav?.classList.toggle('scrolled', window.scrollY > 50);
});

// ===== MENU MOBILE =====
const toggle = document.getElementById('navToggle');
const links = document.getElementById('navLinks');
toggle?.addEventListener('click', () => {
    links?.classList.toggle('open');
});

// ===== LIENS ACTIFS NAVBAR =====
const navAnchors = document.querySelectorAll('.nav-links a');
window.addEventListener('scroll', () => {
    let current = '';
    document.querySelectorAll('section[id]').forEach(s => {
        if (window.scrollY >= s.offsetTop - 100) current = s.id;
    });
    navAnchors.forEach(a => {
        a.classList.toggle('active', a.getAttribute('href')?.includes(current));
    });
});

// ===== FADE IN AU SCROLL =====
const observer = new IntersectionObserver((entries) => {
    entries.forEach((e, i) => {
        if (e.isIntersecting) {
            setTimeout(() => {
                e.target.classList.add('visible');
            }, i * 80);
            observer.unobserve(e.target);
        }
    });
}, { threshold: 0.1 });
document.querySelectorAll('.fade-in').forEach(el => observer.observe(el));

// ===== ANIMATION BARRES COMPÉTENCES =====
const skillObserver = new IntersectionObserver((entries) => {
    entries.forEach(e => {
        if (e.isIntersecting) {
            e.target.querySelectorAll('.skill-fill').forEach(bar => {
                const width = bar.style.width;
                bar.style.width = '0';
                setTimeout(() => { bar.style.width = width; }, 100);
            });
            skillObserver.unobserve(e.target);
        }
    });
}, { threshold: 0.3 });
document.querySelectorAll('.skill-card').forEach(el => skillObserver.observe(el));

// ===== COMPTEUR ANIMÉ POUR LES STATS =====
function animateCounter(el) {
    const target = el.innerText.replace(/[^0-9]/g, '');
    if (!target) return;
    const suffix = el.innerText.replace(/[0-9]/g, '');
    let count = 0;
    const duration = 1500;
    const steps = 60;
    const increment = parseInt(target) / steps;
    const timer = setInterval(() => {
        count += increment;
        if (count >= parseInt(target)) {
            el.innerText = target + suffix;
            clearInterval(timer);
        } else {
            el.innerText = Math.floor(count) + suffix;
        }
    }, duration / steps);
}

const statsObserver = new IntersectionObserver((entries) => {
    entries.forEach(e => {
        if (e.isIntersecting) {
            e.target.querySelectorAll('.stat-num').forEach(animateCounter);
            statsObserver.unobserve(e.target);
        }
    });
}, { threshold: 0.5 });
document.querySelectorAll('.hero-stats-bar').forEach(el => statsObserver.observe(el));

// ===== EFFET TYPING SUR LE TITRE HERO =====
const greetingEl = document.querySelector('.hero-greeting');
if (greetingEl) {
    const text = greetingEl.innerText;
    greetingEl.innerText = '';
    greetingEl.style.borderRight = '2px solid var(--accent)';
    greetingEl.style.whiteSpace = 'pre';
    let i = 0;
    const typing = setInterval(() => {
        greetingEl.innerText += text[i];
        i++;
        if (i >= text.length) {
            clearInterval(typing);
            setTimeout(() => {
                greetingEl.style.borderRight = 'none';
            }, 800);
        }
    }, 60);
}

// ===== PARALLAX LÉGER SUR LE HERO =====
window.addEventListener('scroll', () => {
    const hero = document.querySelector('.hero-grid-bg');
    const glow = document.querySelector('.hero-glow');
    if (hero) hero.style.transform = `translateY(${window.scrollY * 0.15}px)`;
    if (glow) glow.style.transform = `translateY(${window.scrollY * 0.08}px)`;
});

// ===== CURSOR GLOW EFFECT =====
const cursor = document.createElement('div');
cursor.id = 'cursor-glow';
cursor.style.cssText = `
    position: fixed;
    width: 300px;
    height: 300px;
    border-radius: 50%;
    background: radial-gradient(circle, rgba(0,229,160,0.04), transparent 70%);
    pointer-events: none;
    z-index: 9999;
    transform: translate(-50%, -50%);
    transition: opacity 0.3s;
`;
document.body.appendChild(cursor);
document.addEventListener('mousemove', e => {
    cursor.style.left = e.clientX + 'px';
    cursor.style.top = e.clientY + 'px';
});
document.addEventListener('mouseleave', () => cursor.style.opacity = '0');
document.addEventListener('mouseenter', () => cursor.style.opacity = '1');

// ===== CARDS TILT EFFECT =====
document.querySelectorAll('.card-dark').forEach(card => {
    card.addEventListener('mousemove', e => {
        const rect = card.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;
        const cx = rect.width / 2;
        const cy = rect.height / 2;
        const rotX = ((y - cy) / cy) * 3;
        const rotY = ((x - cx) / cx) * -3;
        card.style.transform = `perspective(600px) rotateX(${rotX}deg) rotateY(${rotY}deg) translateY(-3px)`;
    });
    card.addEventListener('mouseleave', () => {
        card.style.transform = '';
    });
});

// ===== SMOOTH SCROLL POUR LES ANCRES =====
document.querySelectorAll('a[href^="#"]').forEach(a => {
    a.addEventListener('click', e => {
        const target = document.querySelector(a.getAttribute('href'));
        if (target) {
            e.preventDefault();
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
});