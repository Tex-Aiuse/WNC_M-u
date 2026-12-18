import { TamVai3D } from '../shared/vai3d/index.js';
import { tenSoi } from '../shared/color.js';

const sp = new URLSearchParams(window.location.search);
const mau = sp.get('mau') || '#284664';
const mauPhai = sp.get('mauPhai') || null;
const soi = sp.get('soi') || 'lua';
const mauB = sp.get('mauB');
const soiB = sp.get('soiB');
const anhSangInit = sp.get('anhSang') || 'ban-ngay';
const phaiInit = sp.get('phai') === '1';
const ten = sp.get('ten') || '';
const returnUrl = sp.get('returnUrl') || '';

const metaEl = document.getElementById('demo3d-meta');
if (metaEl) {
  if (mauB && soiB) {
    metaEl.textContent = `${ten ? `${ten} · ` : ''}${tenSoi(soi)} (${mau}) vs ${tenSoi(soiB)} (${mauB})`;
  } else {
    metaEl.textContent = `${ten ? `${ten} · ` : ''}${tenSoi(soi)} · ${mau}`;
  }
}

const stage = document.getElementById('demo3d-stage');
const vaiCfg = mauB && soiB
  ? [{ maHex: mau, loaiSoi: soi }, { maHex: mauB, loaiSoi: soiB }]
  : [{ maHex: mau, maHexPhai: mauPhai, loaiSoi: soi }];

let canh = null;
TamVai3D.gan(stage, {
  vai: vaiCfg,
  anhSang: anhSangInit,
  gio: 0.35,
  gioThoi: 0.25,
  bongLa: true,
  phai: phaiInit,
}).then((inst) => {
  canh = inst;
});

document.getElementById('demo3d-back')?.addEventListener('click', () => {
  if (window.history.length > 1 && document.referrer) {
    window.history.back();
  } else if (returnUrl) {
    window.location.href = returnUrl;
  } else {
    window.location.href = '/';
  }
});

document.getElementById('demo3d-gust')?.addEventListener('click', () => {
  canh?.thaRoi();
});

const lightBtns = [...document.querySelectorAll('[data-demo-light]')];
lightBtns.forEach(btn => {
  btn.classList.toggle('is-active', btn.dataset.demoLight === anhSangInit);
  btn.addEventListener('click', () => {
    const mode = btn.dataset.demoLight;
    lightBtns.forEach(b => b.classList.toggle('is-active', b === btn));
    canh?.datAnhSang(mode);
  });
});

const fadeBtn = document.getElementById('demo3d-fade');
let phai = phaiInit;
if (fadeBtn) {
  fadeBtn.classList.toggle('is-active', phai);
  fadeBtn.setAttribute('aria-pressed', String(phai));
  fadeBtn.addEventListener('click', () => {
    phai = !phai;
    fadeBtn.classList.toggle('is-active', phai);
    fadeBtn.setAttribute('aria-pressed', String(phai));
    canh?.datPhai(phai);
  });
}

const windInput = document.getElementById('demo3d-wind');
const windVal = document.getElementById('demo3d-wind-val');
windInput?.addEventListener('input', () => {
  const pct = Number(windInput.value);
  if (windVal) windVal.textContent = `${pct}%`;
  canh?.datGioThoi(pct / 100);
});

const sunInput = document.getElementById('demo3d-sun');
const sunVal = document.getElementById('demo3d-sun-val');
sunInput?.addEventListener('input', () => {
  const v = Number(sunInput.value) / 100;
  if (sunVal) sunVal.textContent = v < 0.3 ? 'Sáng sớm' : v < 0.7 ? 'Giữa trưa' : 'Chiều muộn';
  canh?.datGio(v);
});
