// A6: Thanh tiến trình cuộn mảnh dưới header
export function khoiTaoProgress() {
  let wrap = document.getElementById('fx-scroll-progress');
  if (!wrap) {
    wrap = document.createElement('div');
    wrap.id = 'fx-scroll-progress';
    wrap.className = 'fx-scroll-progress';
    wrap.setAttribute('aria-hidden', 'true');
    wrap.innerHTML = '<div class="fx-scroll-progress__bar" id="fx-scroll-progress-bar"></div>';
    document.body.appendChild(wrap);
  }

  const bar = document.getElementById('fx-scroll-progress-bar');
  if (!bar) return;

  const update = () => {
    const doc = document.documentElement;
    const max = Math.max(1, doc.scrollHeight - window.innerHeight);
    const ratio = Math.max(0, Math.min(1, (window.scrollY || 0) / max));
    bar.style.transform = `scaleX(${ratio.toFixed(4)})`;
  };

  window.addEventListener('scroll', update, { passive: true });
  window.addEventListener('resize', update, { passive: true });
  update();
}
