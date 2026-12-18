// A6: Parallax nhẹ cho bóng lá & khối [data-fx*="parallax"]
export function khoiTaoParallax({ enabled = true } = {}) {
  if (!enabled) return { dung() {} };
  const els = [...document.querySelectorAll('[data-fx-parallax], [data-fx*="parallax"]')];
  if (els.length === 0) return { dung() {} };

  let raf = 0;
  const update = () => {
    raf = 0;
    if (document.body.classList.contains('fx-light')) return;
    const y = window.scrollY || 0;
    els.forEach(el => {
      const speed = parseFloat(el.dataset.fxParallax || '0.08');
      el.style.transform = `translate3d(0, ${(y * speed).toFixed(1)}px, 0)`;
    });
  };

  const onScroll = () => {
    if (!raf) raf = window.requestAnimationFrame(update);
  };

  window.addEventListener('scroll', onScroll, { passive: true });
  return {
    dung() {
      window.removeEventListener('scroll', onScroll);
      els.forEach(el => { el.style.transform = ''; });
    },
  };
}
