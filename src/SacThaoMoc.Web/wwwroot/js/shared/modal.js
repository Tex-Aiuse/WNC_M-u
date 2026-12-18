const FOCUSABLE = 'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

export function taoModal(modalEl) {
  if (!modalEl) return null;
  if (modalEl.parentElement !== document.body) {
    document.body.appendChild(modalEl);
  }
  let lastTrigger = null;

  const getFocusables = () => [...modalEl.querySelectorAll(FOCUSABLE)]
    .filter(el => el.offsetParent !== null);

  function onKeyDown(e) {
    if (e.key === 'Escape') {
      e.preventDefault();
      dong();
      return;
    }
    if (e.key === 'Tab') {
      const items = getFocusables();
      if (items.length === 0) return;
      const first = items[0];
      const last = items[items.length - 1];
      if (e.shiftKey && document.activeElement === first) {
        e.preventDefault();
        last.focus();
      } else if (!e.shiftKey && document.activeElement === last) {
        e.preventDefault();
        first.focus();
      }
    }
  }

  function mo(triggerEl = document.activeElement) {
    lastTrigger = triggerEl;
    modalEl.classList.add('is-open');
    modalEl.setAttribute('aria-hidden', 'false');
    document.body.style.overflow = 'hidden';
    document.addEventListener('keydown', onKeyDown);
    const items = getFocusables();
    if (items.length > 0) items[0].focus();
  }

  function dong() {
    modalEl.classList.remove('is-open');
    modalEl.setAttribute('aria-hidden', 'true');
    document.body.style.overflow = '';
    document.removeEventListener('keydown', onKeyDown);
    if (lastTrigger && typeof lastTrigger.focus === 'function') {
      lastTrigger.focus();
    }
  }

  modalEl.querySelectorAll('[data-modal-close]').forEach(el => {
    el.addEventListener('click', () => dong());
  });

  return { mo, dong };
}
