// A4: Cursor Spotlight & Spotlight Border
export function apSpotlight(root = document, { enabled = true } = {}) {
  if (!enabled) return;
  const els = root.querySelectorAll('[data-fx*="spotlight"]');

  els.forEach(el => {
    if (el.dataset.fxSpotDone === '1') return;
    el.dataset.fxSpotDone = '1';

    el.addEventListener('pointermove', (e) => {
      if (document.body.classList.contains('fx-light')) return;
      const rect = el.getBoundingClientRect();
      const x = ((e.clientX - rect.left) / Math.max(1, rect.width)) * 100;
      const y = ((e.clientY - rect.top) / Math.max(1, rect.height)) * 100;
      el.style.setProperty('--spot-x', `${x.toFixed(1)}%`);
      el.style.setProperty('--spot-y', `${y.toFixed(1)}%`);
      el.style.setProperty('--spot-opacity', '1');
    });

    el.addEventListener('pointerleave', () => {
      el.style.setProperty('--spot-opacity', '0');
    });
  });
}
