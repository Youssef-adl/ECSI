/* ===== MICROSOFT BLOG — EDITORIAL JS ===== */
document.addEventListener('DOMContentLoaded', () => {
  'use strict';

  /* --- Reveal on Scroll (IntersectionObserver) --- */
  const revealEls = document.querySelectorAll('.reveal, [data-aos]');
  if (revealEls.length) {
    const revealObs = new IntersectionObserver((entries) => {
      entries.forEach(e => { if (e.isIntersecting) { e.target.classList.add('visible'); revealObs.unobserve(e.target); } });
    }, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });
    revealEls.forEach(el => revealObs.observe(el));
  }

  /* --- Navbar scroll effect --- */
  const header = document.querySelector('.site-header');
  if (header) {
    let lastScroll = 0;
    window.addEventListener('scroll', () => {
      const y = window.scrollY;
      header.classList.toggle('scrolled', y > 20);
      lastScroll = y;
    }, { passive: true });
  }

  /* --- Mobile Menu --- */
  const hamburger = document.querySelector('.hamburger-btn');
  const overlay = document.querySelector('.site-menu-overlay');
  const closeMenu = document.querySelector('.close-menu');
  if (hamburger && overlay) {
    const toggleMenu = () => { overlay.classList.toggle('active'); document.body.style.overflow = overlay.classList.contains('active') ? 'hidden' : ''; };
    hamburger.addEventListener('click', toggleMenu);
    if (closeMenu) closeMenu.addEventListener('click', toggleMenu);
    overlay.querySelectorAll('a').forEach(a => a.addEventListener('click', () => { overlay.classList.remove('active'); document.body.style.overflow = ''; }));
  }

  /* --- FAQ Accordion --- */
  document.querySelectorAll('.faq-trigger').forEach(trigger => {
    trigger.addEventListener('click', () => {
      const item = trigger.closest('.faq-item');
      if (!item) return;
      const wasActive = item.classList.contains('active');
      const parent = item.parentElement;
      if (parent) parent.querySelectorAll('.faq-item.active').forEach(i => { i.classList.remove('active'); const c = i.querySelector('.faq-content'); if (c) c.style.maxHeight = '0'; });
      if (!wasActive) { item.classList.add('active'); const content = item.querySelector('.faq-content'); if (content) content.style.maxHeight = content.scrollHeight + 'px'; }
    });
  });

  /* --- Counter Animation --- */
  const counters = document.querySelectorAll('.stat-number[data-count]');
  if (counters.length) {
    const counterObs = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (!entry.isIntersecting) return;
        const el = entry.target;
        const target = parseInt(el.dataset.count, 10);
        const duration = 2000;
        const start = performance.now();
        const animate = (now) => {
          const progress = Math.min((now - start) / duration, 1);
          const eased = 1 - Math.pow(1 - progress, 3);
          el.textContent = Math.floor(eased * target);
          if (progress < 1) requestAnimationFrame(animate);
          else el.textContent = target;
        };
        requestAnimationFrame(animate);
        counterObs.unobserve(el);
      });
    }, { threshold: 0.5 });
    counters.forEach(c => counterObs.observe(c));
  }

  /* --- City Selector (Contact) --- */
  document.querySelectorAll('.btn-ville').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.btn-ville').forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      const city = btn.dataset.city;
      document.querySelectorAll('.city-info').forEach(el => { el.classList.toggle('d-none', !el.classList.contains(city)); });
    });
  });

  /* --- Smooth Scroll --- */
  document.querySelectorAll('a[href^="#"]').forEach(a => {
    a.addEventListener('click', e => {
      const id = a.getAttribute('href');
      if (!id || id === '#') return;
      const target = document.querySelector(id);
      if (target) { e.preventDefault(); target.scrollIntoView({ behavior: 'smooth', block: 'start' }); }
    });
  });

  /* --- Newsletter Form AJAX --- */
  const newsForm = document.getElementById('newsForm');
  if (newsForm) {
    newsForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const btn = document.getElementById('btn-news');
      const ok = document.querySelector('.sent-message3');
      const err = document.querySelector('.error-message3');
      if (btn) btn.disabled = true;
      try {
        const res = await fetch(newsForm.action, { method: 'POST', body: new FormData(newsForm) });
        const data = await res.json();
        if (data.success) { if (ok) { ok.textContent = data.message || 'Inscrit !'; ok.classList.remove('d-none'); } if (err) err.classList.add('d-none'); newsForm.reset(); }
        else throw new Error(data.errors?.join(', ') || 'Erreur');
      } catch (ex) { if (err) { err.textContent = ex.message; err.classList.remove('d-none'); } if (ok) ok.classList.add('d-none'); }
      finally { if (btn) btn.disabled = false; }
    });
  }

  /* --- Contact Form AJAX --- */
  const contactForm = document.getElementById('contactForm');
  if (contactForm) {
    contactForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const btn = document.getElementById('btn-save');
      const ok = document.querySelector('.sent-message2');
      const err = document.querySelector('.error-message2');
      if (btn) { btn.disabled = true; btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Envoi...'; }
      try {
        const res = await fetch(contactForm.action, { method: 'POST', body: new FormData(contactForm) });
        const data = await res.json();
        if (data.success) { if (ok) { ok.textContent = data.message || 'Message envoyé !'; ok.style.display = 'block'; } if (err) err.style.display = 'none'; contactForm.reset(); }
        else throw new Error(data.errors?.join(', ') || 'Erreur');
      } catch (ex) { if (err) { err.textContent = ex.message; err.style.display = 'block'; } if (ok) ok.style.display = 'none'; }
      finally { if (btn) { btn.disabled = false; btn.innerHTML = 'Envoyer <i class="bi bi-send ms-2"></i>'; } }
    });
  }

  /* --- Init first FAQ item --- */
  const firstFaq = document.querySelector('.faq-item.active .faq-content');
  if (firstFaq) firstFaq.style.maxHeight = firstFaq.scrollHeight + 'px';

  /* --- Swiper Init --- */
  if (typeof Swiper !== 'undefined') {
    document.querySelectorAll('.init-swiper').forEach(el => {
      const configEl = el.querySelector('.swiper-config');
      if (!configEl) return;
      try { const config = JSON.parse(configEl.textContent); new Swiper(el, config); } catch (e) { console.warn('Swiper init error:', e); }
    });
  }

  /* --- Editorial Carousel (Home Hero) --- */
  const carouselSection = document.querySelector('.hero-carousel-editorial');
  if (carouselSection) {
    const items = carouselSection.querySelectorAll('.carousel-editorial-item');
    const dots = carouselSection.querySelectorAll('.carousel-editorial-dots .dot');
    const prevBtn = carouselSection.querySelector('.prev-editorial');
    const nextBtn = carouselSection.querySelector('.next-editorial');
    let current = 0;
    let autoTimer = null;

    const goTo = (idx) => {
      items[current].classList.remove('active');
      if (dots[current]) dots[current].classList.remove('active');
      current = (idx + items.length) % items.length;
      items[current].classList.add('active');
      if (dots[current]) dots[current].classList.add('active');
      // Re-trigger reveal animations inside the new slide
      const reveals = items[current].querySelectorAll('.reveal');
      reveals.forEach(r => { r.classList.remove('visible'); void r.offsetWidth; r.classList.add('visible'); });
    };

    const startAuto = () => { autoTimer = setInterval(() => goTo(current + 1), 6000); };
    const resetAuto = () => { clearInterval(autoTimer); startAuto(); };

    if (prevBtn) prevBtn.addEventListener('click', () => { goTo(current - 1); resetAuto(); });
    if (nextBtn) nextBtn.addEventListener('click', () => { goTo(current + 1); resetAuto(); });
    dots.forEach((dot, i) => dot.addEventListener('click', () => { goTo(i); resetAuto(); }));

    // Kick off first slide reveals & auto-play
    const firstReveals = items[0]?.querySelectorAll('.reveal');
    if (firstReveals) firstReveals.forEach(r => r.classList.add('visible'));
    startAuto();
  }

  /* --- Contact Form AJAX (Home page variant) --- */
  const contactFormHome = document.getElementById('contactForm');
  const contactBtnHome = document.getElementById('btn-submit-contact');
  if (contactFormHome && contactBtnHome) {
    contactFormHome.addEventListener('submit', async (e) => {
      e.preventDefault();
      const ok = contactFormHome.closest('.ms-card')?.querySelector('.sent-message') || document.querySelector('.sent-message');
      const err = contactFormHome.closest('.ms-card')?.querySelector('.error-message') || document.querySelector('.error-message');
      contactBtnHome.disabled = true;
      contactBtnHome.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Envoi...';
      try {
        const res = await fetch(contactFormHome.action, { method: 'POST', body: new FormData(contactFormHome) });
        const data = await res.json();
        if (data.success) {
          if (ok) { ok.textContent = data.message || 'Message envoyé avec succès !'; ok.classList.remove('d-none'); }
          if (err) err.classList.add('d-none');
          contactFormHome.reset();
        } else {
          throw new Error(data.errors?.join(', ') || 'Erreur');
        }
      } catch (ex) {
        if (err) { err.textContent = ex.message; err.classList.remove('d-none'); }
        if (ok) ok.classList.add('d-none');
      } finally {
        contactBtnHome.disabled = false;
        contactBtnHome.innerHTML = 'Envoyer la demande <i class="bi bi-send ms-2"></i>';
      }
    });
  }
});
