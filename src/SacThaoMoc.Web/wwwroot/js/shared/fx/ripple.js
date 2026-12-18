// A4: Ripple giọt thuốc nhuộm loang khi bấm
export function apRipple(root = document, { enabled = true } = {}) {
  if (!enabled) return;
  const els = root.querySelectorAll('[data-fx*="ripple"]');

  els.forEach(el => {
    if (el.dataset.fxRippleDone === '1') return;
    el.dataset.fxRippleDone = '1';

    el.addEventListener('pointerdown', (e) => {
      if (document.body.classList.contains('fx-light')) return;
      const rect = el.getBoundingClientRect();
      const size = Math.max(rect.width, rect.height) * 2.1;
      const drop = document.createElement('span');
      drop.className = 'fx-ripple-drop';
      drop.style.width = `${size}px`;
      drop.style.height = `${size}px`;
      drop.style.left = `${e.clientX - rect.left}px`;
      drop.style.top = `${e.clientY - rect.top}px`;

      const mau = el.dataset.fxMau || window.getComputedStyle(el).backgroundColor || '#2F4A6D';
      drop.style.background = mau;
      el.appendChild(drop);
      window.setTimeout(() => drop.remove(), 600);
    });
  });
}
