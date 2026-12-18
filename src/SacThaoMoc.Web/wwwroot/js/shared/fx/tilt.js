// A4: 3D Tilt thẻ (chỉ bật khi pointer: fine & hover: hover)
export function apTilt(root = document, { enabled = true } = {}) {
  if (!enabled) return;
  const els = root.querySelectorAll('[data-fx*="tilt"]');

  els.forEach(el => {
    if (el.dataset.fxTiltDone === '1') return;
    el.dataset.fxTiltDone = '1';

    let raf = 0;
    let rx = 0, ry = 0;

    const apply = () => {
      raf = 0;
      el.style.transform = `perspective(780px) rotateX(${rx.toFixed(2)}deg) rotateY(${ry.toFixed(2)}deg) translateY(-2px)`;
    };

    el.addEventListener('pointermove', (e) => {
      if (document.body.classList.contains('fx-light')) return;
      const rect = el.getBoundingClientRect();
      if (rect.width <= 0 || rect.height <= 0) return;
      const px = (e.clientX - rect.left) / rect.width - 0.5;
      const py = (e.clientY - rect.top) / rect.height - 0.5;
      rx = -py * 6;
      ry = px * 7;
      if (!raf) raf = window.requestAnimationFrame(apply);
    });

    el.addEventListener('pointerleave', () => {
      if (raf) window.cancelAnimationFrame(raf);
      raf = 0;
      el.style.transform = '';
    });
  });
}
