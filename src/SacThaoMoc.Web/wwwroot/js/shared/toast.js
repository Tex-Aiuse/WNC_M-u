const region = () => {
  let el = document.getElementById('toast-region');
  if (!el) {
    el = document.createElement('div');
    el.id = 'toast-region';
    el.className = 'toast-region';
    el.setAttribute('aria-live', 'polite');
    el.setAttribute('aria-atomic', 'false');
    document.body.appendChild(el);
  }
  return el;
};

export function showToast(message, type = 'info', durationMs = 4000) {
  if (!message) return;
  const host = region();
  const item = document.createElement('div');
  item.className = `toast toast--${type}`;
  item.setAttribute('role', 'status');
  item.textContent = message;
  host.appendChild(item);

  window.setTimeout(() => {
    item.style.opacity = '0';
    item.style.transition = 'opacity 180ms ease';
    window.setTimeout(() => item.remove(), 200);
  }, durationMs);
}
