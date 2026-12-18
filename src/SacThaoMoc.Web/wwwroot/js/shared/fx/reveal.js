// A3: Text Reveal, Stagger & Image Mask Reveal (GSAP + ScrollTrigger)
export function apReveal(root = document, { enabled = true } = {}) {
  const els = [...root.querySelectorAll('[data-fx*="reveal"], [data-fx*="mask-reveal"]')];
  if (els.length === 0) return;

  const gsap = window.gsap;
  const ScrollTrigger = window.ScrollTrigger;
  if (!enabled || !gsap) return;
  if (ScrollTrigger && !gsap.plugins?.scrollTrigger) {
    gsap.registerPlugin(ScrollTrigger);
  }

  els.forEach((el, idx) => {
    if (el.dataset.fxRevealDone === '1') return;
    el.dataset.fxRevealDone = '1';

    const isMask = (el.dataset.fx || '').includes('mask-reveal');
    const delay = Math.min(0.32, (idx % 4) * 0.06);

    const fromVars = isMask
      ? { clipPath: 'inset(12% 0% 12% 0% round 14px)', opacity: 0.2 }
      : { y: 18, opacity: 0 };

    const toVars = isMask
      ? { clipPath: 'inset(0% 0% 0% 0% round 14px)', opacity: 1, duration: 0.72, delay, ease: 'power3.out', clearProps: 'clipPath,opacity' }
      : { y: 0, opacity: 1, duration: 0.56, delay, ease: 'power2.out', clearProps: 'transform,opacity' };

    if (ScrollTrigger) {
      toVars.scrollTrigger = {
        trigger: el,
        start: 'top 92%',
        once: true,
      };
    }

    gsap.fromTo(el, fromVars, toVars);
  });
}
