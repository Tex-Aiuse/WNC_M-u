// A4: Magnetic nút chính (chỉ bật khi pointer: fine)
export function apMagnetic(root = document, { enabled = true } = {}) {
  if (!enabled) return;
  const els = root.querySelectorAll('[data-fx*="magnetic"]');

  els.forEach(el => {
    if (el.dataset.fxMagDone === '1') return;
    el.dataset.fxMagDone = '1';

    el.addEventListener('pointermove', (e) => {
      if (document.body.classList.contains('fx-light')) return;
      const rect = el.getBoundingClientRect();
      const dx = (e.clientX - (rect.left + rect.width / 2)) * 0.16;
      const dy = (e.clientY - (rect.top + rect.height / 2)) * 0.16;
      el.style.transform = `translate3d(${dx.toFixed(1)}px, ${dy.toFixed(1)}px, 0)`;
    });

    el.addEventListener('pointerleave', () => {
      el.style.transform = '';
    });
  });
}
