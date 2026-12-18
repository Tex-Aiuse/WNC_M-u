// TamVai – Tấm vải tương tác Canvas 2D có fallback CSS (T-304)
// Giao diện công khai: TamVai.gan(el, opts) -> { capNhat(opts), huy() }
import { hexToRgb, rgbToHex, tenSoi } from './color.js';

const MAC_DINH_SOI = {
  lua: { doBong: 0.72, doCung: 0.22, doTho: 0.14, buocDet: 3.5 },
  lanh: { doBong: 0.24, doCung: 0.56, doTho: 0.55, buocDet: 6.2 },
  cotton: { doBong: 0.14, doCung: 0.44, doTho: 0.34, buocDet: 4.8 },
  gai: { doBong: 0.18, doCung: 0.72, doTho: 0.78, buocDet: 7.5 },
};

const ANH_SANG_MAP = {
  'ban-ngay': { r: 1.0, g: 1.0, b: 1.0, gloss: 0.26 },
  'sang-som': { r: 1.08, g: 1.02, b: 0.92, gloss: 0.32 },
  'den-vang': { r: 1.12, g: 0.96, b: 0.76, gloss: 0.22 },
};

const mix = (a, b, t) => a + (b - a) * t;
const clamp = (v, min, max) => Math.max(min, Math.min(max, v));

function phaMauPhai(rgb) {
  return {
    r: mix(rgb.r, 212, 0.36),
    g: mix(rgb.g, 206, 0.36),
    b: mix(rgb.b, 196, 0.36),
  };
}

function apAnhSang(rgb, anhSang) {
  const l = ANH_SANG_MAP[anhSang] || ANH_SANG_MAP['ban-ngay'];
  return {
    r: clamp(rgb.r * l.r, 0, 255),
    g: clamp(rgb.g * l.g, 0, 255),
    b: clamp(rgb.b * l.b, 0, 255),
    gloss: l.gloss,
  };
}

function gan(container, initial = {}) {
  if (!container) return { capNhat() {}, huy() {} };

  const reducedMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  const state = {
    maHex: initial.maHex || '#2F4A6D',
    maHexPhai: initial.maHexPhai || null,
    loaiSoi: initial.loaiSoi || 'lua',
    anhSang: initial.anhSang || 'ban-ngay',
    gio: Boolean(initial.gio),
    phai: Boolean(initial.phai),
    heSoSoi: initial.heSoSoi || null,
  };

  let fallbackEl = container.querySelector('.vai-canvas__fallback');
  if (!fallbackEl) {
    fallbackEl = document.createElement('div');
    fallbackEl.className = 'vai-canvas__fallback';
    container.prepend(fallbackEl);
  }

  let badgeEl = container.querySelector('.vai-canvas__badge');
  if (!badgeEl && !container.hasAttribute('data-no-badge')) {
    badgeEl = document.createElement('span');
    badgeEl.className = 'vai-canvas__badge';
    container.appendChild(badgeEl);
  }

  let canvas = container.querySelector('.vai-canvas__el');
  if (!canvas) {
    canvas = document.createElement('canvas');
    canvas.className = 'vai-canvas__el';
    canvas.setAttribute('aria-hidden', 'true');
    container.appendChild(canvas);
  }

  let ctx = null;
  try {
    ctx = canvas.getContext('2d', { alpha: true });
  } catch {
    ctx = null;
  }

  const getTargetRgb = () => {
    const baseHex = state.phai && state.maHexPhai ? state.maHexPhai : state.maHex;
    const rgb = hexToRgb(baseHex);
    return state.phai && !state.maHexPhai ? phaMauPhai(rgb) : rgb;
  };

  let currentRgb = getTargetRgb();
  let startRgb = { ...currentRgb };
  let targetRgb = { ...currentRgb };
  let transitionStart = 0;
  const transitionMs = reducedMotion ? 0 : 320;

  let mouseX = 0.35;
  let mouseY = 0.3;
  let width = 0;
  let height = 0;
  let rafId = 0;
  let lastFrame = 0;
  let running = true;
  let inView = true;
  let pageVisible = !document.hidden;
  let destroyed = false;

  const capNhatFallback = () => {
    const hex = rgbToHex(targetRgb);
    fallbackEl.style.setProperty('--vai-mau', hex);
    container.setAttribute('data-anh-sang', state.anhSang);
    if (badgeEl) {
      const nhanPhai = state.phai ? ' · Sau phai' : '';
      badgeEl.textContent = `${tenSoi(state.loaiSoi)}${nhanPhai} · ${hex}`;
    }
  };

  const laySoi = () => state.heSoSoi || MAC_DINH_SOI[state.loaiSoi] || MAC_DINH_SOI.lua;

  const resize = () => {
    const rect = container.getBoundingClientRect();
    const dpr = Math.min(window.devicePixelRatio || 1, 1.5);
    width = Math.max(1, Math.round(rect.width));
    height = Math.max(1, Math.round(rect.height));
    canvas.width = Math.max(1, Math.round(width * dpr));
    canvas.height = Math.max(1, Math.round(height * dpr));
    if (ctx) ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  };

  const ve = (now) => {
    if (!ctx || destroyed) return;

    const soi = laySoi();
    if (transitionMs > 0 && transitionStart > 0) {
      const raw = clamp((now - transitionStart) / transitionMs, 0, 1);
      const eased = 1 - Math.pow(1 - raw, 3);
      currentRgb = {
        r: mix(startRgb.r, targetRgb.r, eased),
        g: mix(startRgb.g, targetRgb.g, eased),
        b: mix(startRgb.b, targetRgb.b, eased),
      };
      if (raw >= 1) transitionStart = 0;
    } else {
      currentRgb = { ...targetRgb };
    }

    const lit = apAnhSang(currentRgb, state.anhSang);
    const t = state.gio && !reducedMotion ? now * 0.0014 : 0;

    ctx.clearRect(0, 0, width, height);

    // 1. Nền vải chính
    ctx.fillStyle = `rgb(${Math.round(lit.r)}, ${Math.round(lit.g)}, ${Math.round(lit.b)})`;
    ctx.fillRect(0, 0, width, height);

    // 2. Nếp rủ (dựa trên độ cứng của sợi + sóng gió sin)
    const numFolds = Math.max(3, Math.round(6 - soi.doCung * 3));
    const foldAmp = (1 - soi.doCung * 0.55) * 0.16;
    for (let i = 0; i < width; i += 6) {
      const nx = i / width;
      const wave =
        Math.sin(nx * Math.PI * numFolds + t * 1.4) * 0.65 +
        Math.sin(nx * Math.PI * (numFolds * 0.5) - t * 0.8 + 1.2) * 0.35;
      const shade = wave * foldAmp;
      if (shade > 0) {
        ctx.fillStyle = `rgba(255, 250, 240, ${clamp(shade, 0, 0.24).toFixed(3)})`;
      } else {
        ctx.fillStyle = `rgba(20, 16, 12, ${clamp(-shade, 0, 0.28).toFixed(3)})`;
      }
      ctx.fillRect(i, 0, 6, height);
    }

    // 3. Vân dệt sợi ngang/dọc theo bước dệt (buocDet) và độ thô (doTho)
    const step = clamp(Math.round(soi.buocDet * 1.1), 3, 10);
    const warpAlpha = 0.04 + soi.doTho * 0.08;
    const weftAlpha = 0.03 + soi.doTho * 0.07;

    ctx.fillStyle = `rgba(0, 0, 0, ${warpAlpha.toFixed(3)})`;
    for (let x = 0; x < width; x += step) {
      const sway = state.gio && !reducedMotion ? Math.sin(t * 2 + x * 0.025) * 1.2 : 0;
      ctx.fillRect(x + sway, 0, 1, height);
    }

    ctx.fillStyle = `rgba(255, 252, 245, ${weftAlpha.toFixed(3)})`;
    for (let y = 0; y < height; y += step) {
      const sway = state.gio && !reducedMotion ? Math.cos(t * 1.6 + y * 0.03) * 1.1 : 0;
      ctx.fillRect(0, y + sway, width, 1);
    }

    // 4. Độ bóng nghiêng theo ánh sáng (rõ nhất trên lụa tơ tằm)
    const sheenX = width * clamp(mouseX + (state.gio ? Math.sin(t * 0.9) * 0.08 : 0), 0.1, 0.9);
    const sheenY = height * clamp(mouseY, 0.1, 0.9);
    const sheenGrad = ctx.createRadialGradient(
      sheenX, sheenY, Math.min(width, height) * 0.05,
      sheenX, sheenY, Math.max(width, height) * 0.72
    );
    const sheenStrength = soi.doBong * lit.gloss;
    sheenGrad.addColorStop(0, `rgba(255, 250, 238, ${clamp(sheenStrength, 0.04, 0.38).toFixed(3)})`);
    sheenGrad.addColorStop(0.5, `rgba(255, 250, 238, ${(sheenStrength * 0.25).toFixed(3)})`);
    sheenGrad.addColorStop(1, 'rgba(0, 0, 0, 0.18)');
    ctx.fillStyle = sheenGrad;
    ctx.fillRect(0, 0, width, height);

    // 5. Viền đổ bóng mềm tạo chiều sâu tấm vải
    const vignette = ctx.createLinearGradient(0, 0, 0, height);
    vignette.addColorStop(0, 'rgba(255, 255, 255, 0.05)');
    vignette.addColorStop(0.82, 'rgba(0, 0, 0, 0)');
    vignette.addColorStop(1, 'rgba(20, 16, 12, 0.22)');
    ctx.fillStyle = vignette;
    ctx.fillRect(0, 0, width, height);
  };

  const canLoop = () => running && inView && pageVisible && !destroyed && (state.gio || transitionStart > 0);

  const tick = (now) => {
    rafId = 0;
    if (destroyed) return;
    if (now - lastFrame >= 16) {
      lastFrame = now;
      ve(now);
    }
    if (canLoop()) {
      rafId = window.requestAnimationFrame(tick);
    }
  };

  const kick = () => {
    if (!ctx || destroyed) return;
    if (!rafId) {
      rafId = window.requestAnimationFrame(tick);
    }
  };

  const onPointerMove = (e) => {
    if (reducedMotion) return;
    const rect = container.getBoundingClientRect();
    if (rect.width > 0 && rect.height > 0) {
      mouseX = (e.clientX - rect.left) / rect.width;
      mouseY = (e.clientY - rect.top) / rect.height;
      kick();
    }
  };

  const onVisibility = () => {
    pageVisible = !document.hidden;
    if (pageVisible) kick();
  };

  const onResize = () => {
    resize();
    ve(performance.now());
  };

  let observer = null;
  if ('IntersectionObserver' in window) {
    observer = new IntersectionObserver((entries) => {
      inView = entries.some(entry => entry.isIntersecting);
      if (inView) kick();
    }, { threshold: 0.05 });
    observer.observe(container);
  }

  let resizeObserver = null;
  if ('ResizeObserver' in window) {
    resizeObserver = new ResizeObserver(onResize);
    resizeObserver.observe(container);
  } else {
    window.addEventListener('resize', onResize);
  }

  container.addEventListener('pointermove', onPointerMove);
  document.addEventListener('visibilitychange', onVisibility);

  // Fallback thuần CSS khi không có Canvas hoặc bật giảm chuyển động
  capNhatFallback();
  if (!ctx || reducedMotion) {
    canvas.style.display = 'none';
  } else {
    resize();
    ve(performance.now());
  }

  const capNhat = (next = {}) => {
    const prevHex = rgbToHex(targetRgb);
    Object.assign(state, next);
    const nextTarget = getTargetRgb();
    capNhatFallback();

    if (prevHex !== rgbToHex(nextTarget)) {
      startRgb = { ...currentRgb };
      targetRgb = nextTarget;
      transitionStart = transitionMs > 0 ? performance.now() : 0;
    }

    if (ctx && !reducedMotion) {
      canvas.style.display = 'block';
      kick();
    }
  };

  const huy = () => {
    destroyed = true;
    running = false;
    if (rafId) window.cancelAnimationFrame(rafId);
    container.removeEventListener('pointermove', onPointerMove);
    document.removeEventListener('visibilitychange', onVisibility);
    if (observer) observer.disconnect();
    if (resizeObserver) resizeObserver.disconnect();
    else window.removeEventListener('resize', onResize);
  };

  return { capNhat, huy };
}

export const TamVai = { gan };
window.TamVai = TamVai;
