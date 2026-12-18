// A5: Hạt phấn hoa / bụi sáng (tối đa 36 hạt, tự dừng khi ẩn tab hoặc chế độ Nhẹ)
export function khoiTaoParticles(host, { maxCount = 36 } = {}) {
  if (!host) return { dung() {}, chay() {} };

  let canvas = host.querySelector('.fx-particles-canvas');
  if (!canvas) {
    canvas = document.createElement('canvas');
    canvas.className = 'fx-particles-canvas';
    host.appendChild(canvas);
  }

  const ctx = canvas.getContext('2d');
  if (!ctx) return { dung() {}, chay() {} };

  let w = 0, h = 0, raf = 0, active = true;
  const count = Math.min(40, maxCount);
  const motes = Array.from({ length: count }, () => ({
    x: Math.random(),
    y: Math.random(),
    r: 1.2 + Math.random() * 2.2,
    vx: (Math.random() - 0.5) * 0.00028,
    vy: -0.00018 - Math.random() * 0.00032,
    alpha: 0.14 + Math.random() * 0.24,
    phase: Math.random() * Math.PI * 2,
  }));

  const resize = () => {
    const dpr = Math.min(window.devicePixelRatio || 1, 1.5);
    w = window.innerWidth;
    h = window.innerHeight;
    canvas.width = Math.round(w * dpr);
    canvas.height = Math.round(h * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  };

  const tick = (t) => {
    raf = 0;
    if (!active || document.hidden || document.body.classList.contains('fx-light')) return;

    ctx.clearRect(0, 0, w, h);
    for (const m of motes) {
      m.x += m.vx + Math.sin(t * 0.0008 + m.phase) * 0.00012;
      m.y += m.vy;
      if (m.y < -0.02) { m.y = 1.02; m.x = Math.random(); }
      if (m.x < -0.02) m.x = 1.02;
      if (m.x > 1.02) m.x = -0.02;

      const px = m.x * w;
      const py = m.y * h;
      ctx.beginPath();
      ctx.arc(px, py, m.r, 0, Math.PI * 2);
      ctx.fillStyle = `rgba(217, 164, 65, ${m.alpha.toFixed(3)})`;
      ctx.fill();
    }

    raf = window.requestAnimationFrame(tick);
  };

  const chay = () => {
    active = true;
    if (!raf) raf = window.requestAnimationFrame(tick);
  };

  const dung = () => {
    active = false;
    if (raf) window.cancelAnimationFrame(raf);
    raf = 0;
    ctx.clearRect(0, 0, w, h);
  };

  resize();
  window.addEventListener('resize', resize);
  document.addEventListener('visibilitychange', () => {
    if (document.hidden) dung();
    else if (!document.body.classList.contains('fx-light')) chay();
  });

  chay();
  return { dung, chay };
}
