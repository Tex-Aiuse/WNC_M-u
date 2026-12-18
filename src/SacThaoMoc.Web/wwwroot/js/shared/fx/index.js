// Điều phối hiệu ứng & ngân sách hiệu năng 2.0 (A1–A10)
import { khoiTaoLayers, datNen } from './layers.js';
import { apReveal } from './reveal.js';
import { apTilt } from './tilt.js';
import { apMagnetic } from './magnetic.js';
import { apSpotlight } from './spotlight.js';
import { apRipple } from './ripple.js';
import { khoiTaoParticles } from './particles.js';
import { khoiTaoParallax } from './parallax.js';
import { khoiTaoProgress } from './progress.js';
import { khoiTaoMarquee } from './marquee.js';

const STORAGE_KEY = 'stm_fx_mode';

function docCheDoLuu() {
  try {
    return window.localStorage.getItem(STORAGE_KEY) || 'full';
  } catch {
    return 'full';
  }
}

function ghiCheDoLuu(mode) {
  try {
    window.localStorage.setItem(STORAGE_KEY, mode);
  } catch {
    // bỏ qua nếu trình duyệt chặn storage
  }
}

const reducedMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
const finePointer = window.matchMedia && window.matchMedia('(hover: hover) and (pointer: fine)').matches;

const isAdmin = document.body.dataset.fxAdmin === 'true';
const hasTopo = document.body.dataset.fxTopo === 'true';
const hasParticles = document.body.dataset.fxParticles === 'true';

let isLight = isAdmin || reducedMotion || docCheDoLuu() === 'light';
document.body.classList.toggle('fx-light', isLight);

const { l3 } = khoiTaoLayers({ isAdmin, hasTopo, hasParticles });

let particleCtrl = null;
let parallaxCtrl = null;

function batTatDong(enable) {
  if (enable && !isAdmin && !reducedMotion) {
    if (hasParticles && l3) {
      particleCtrl ??= khoiTaoParticles(l3);
      particleCtrl.chay();
    }
    parallaxCtrl ??= khoiTaoParallax({ enabled: true });
  } else {
    particleCtrl?.dung();
    parallaxCtrl?.dung();
    parallaxCtrl = null;
  }
}

if (!isAdmin && !reducedMotion) {
  khoiTaoProgress();
}

function quet(root = document) {
  if (isAdmin) return;
  const full = !isLight && !reducedMotion;
  apReveal(root, { enabled: full });
  apRipple(root, { enabled: full });
  khoiTaoMarquee(root);
  if (full && finePointer) {
    apTilt(root, { enabled: true });
    apMagnetic(root, { enabled: true });
    apSpotlight(root, { enabled: true });
  }
}

function capNhatNutToggle() {
  const btn = document.getElementById('fx-mode-toggle');
  if (!btn) return;
  btn.textContent = isLight ? 'Hiệu ứng: Nhẹ' : 'Hiệu ứng: Đầy đủ';
  btn.setAttribute('aria-pressed', String(!isLight));
}

function datCheDo(lightMode, save = true) {
  isLight = Boolean(lightMode) || isAdmin || reducedMotion;
  document.body.classList.toggle('fx-light', isLight);
  if (save && !isAdmin && !reducedMotion) {
    ghiCheDoLuu(isLight ? 'light' : 'full');
  }
  batTatDong(!isLight);
  capNhatNutToggle();
  if (!isLight) quet(document);
}

// Tự hạ chất lượng nếu FPS trung bình < 40 trong 2 giây liên tục (A10)
function batGiamSatFps() {
  if (isLight || isAdmin || reducedMotion) return;
  let frames = 0;
  let start = performance.now();
  let lowStreak = 0;

  const check = (now) => {
    if (isLight || document.hidden) return;
    frames++;
    const elapsed = now - start;
    if (elapsed >= 1000) {
      const fps = (frames * 1000) / elapsed;
      lowStreak = fps < 40 ? lowStreak + 1 : 0;
      frames = 0;
      start = now;
      if (lowStreak >= 2) {
        datCheDo(true, false);
        return;
      }
    }
    window.requestAnimationFrame(check);
  };
  window.requestAnimationFrame(check);
}

document.getElementById('fx-mode-toggle')?.addEventListener('click', () => {
  datCheDo(!isLight, true);
});

batTatDong(!isLight);
capNhatNutToggle();
quet(document);
batGiamSatFps();

export const FX = { quet, datNen, datCheDo };
window.FX = FX;
