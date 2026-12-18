import { apiGet } from '../shared/api.js';
import { TamVai } from '../shared/cloth.js';
import { escapeHtml, formatMua, mucBenLabel, nhomMauLabel } from '../shared/color.js';

const HERO_SWATCHES = [...document.querySelectorAll('.hero-swatch-btn')];
const clothEl = document.getElementById('hero-cloth');
const clothLabel = document.getElementById('hero-cloth-label');
const windBtn = document.getElementById('hero-wind-btn');

const heroDemoBtn = document.getElementById('hero-demo-btn');

let activeIdx = 0;
let gioBat = true;
const vai = TamVai.gan(clothEl, {
  maHex: '#284664',
  loaiSoi: 'lua',
  anhSang: 'ban-ngay',
  gio: true,
});

function chonSwatch(idx) {
  activeIdx = idx % HERO_SWATCHES.length;
  HERO_SWATCHES.forEach((b, i) => b.classList.toggle('is-active', i === activeIdx));
  const btn = HERO_SWATCHES[activeIdx];
  vai.capNhat({ maHex: btn.dataset.hex, loaiSoi: btn.dataset.soi });
  if (heroDemoBtn) {
    const qs = new URLSearchParams({
      mau: btn.dataset.hex,
      soi: btn.dataset.soi,
      ten: btn.dataset.ten || '',
      returnUrl: '/',
    });
    heroDemoBtn.href = `/demo-vai?${qs.toString()}`;
  }
  window.FX?.datNen(btn.dataset.nhom || '');
  const clothBox = document.getElementById('hero-cloth');
  if (clothBox) clothBox.style.setProperty('--glow-color', `${btn.dataset.hex}55`);
  if (clothLabel) clothLabel.textContent = `Nhóm: ${btn.dataset.ten}`;
}

HERO_SWATCHES.forEach((btn, i) => {
  btn.addEventListener('click', () => {
    chonSwatch(i);
    clearInterval(timer);
    timer = window.setInterval(() => chonSwatch(activeIdx + 1), 4500);
  });
});

let timer = window.setInterval(() => chonSwatch(activeIdx + 1), 4500);

windBtn?.addEventListener('click', () => {
  gioBat = !gioBat;
  windBtn.classList.toggle('is-active', gioBat);
  windBtn.setAttribute('aria-pressed', String(gioBat));
  vai.capNhat({ gio: gioBat });
});

function datTrangThai(prefix, state, loiText = '') {
  const loading = document.getElementById(`${prefix}-loading`);
  const rong = document.getElementById(`${prefix}-rong`);
  const loi = document.getElementById(`${prefix}-loi`);
  loading?.classList.toggle('an-tam', state !== 'loading');
  rong?.classList.toggle('an-tam', state !== 'rong');
  loi?.classList.toggle('an-tam', state !== 'loi');
  if (state === 'loi' && loi) {
    const p = loi.querySelector('[data-loi-text]');
    if (p) p.textContent = loiText || 'Đã xảy ra sự cố kết nối.';
  }
}

function renderCard(nl) {
  const muc = nl.mucBen || 'vua';
  const score = muc === 'cao' ? 84 : muc === 'vua' ? 60 : 34;
  return `
    <a class="the-nguyen-lieu" data-fx="tilt spotlight reveal" href="/chi-tiet/${encodeURIComponent(nl.slug)}">
      <div class="the-nguyen-lieu__top">
        <span class="giot-mau" style="background: ${escapeHtml(nl.maHexGoc)};" aria-hidden="true"></span>
        <div>
          <h3 class="the-nguyen-lieu__title">${escapeHtml(nl.ten)}</h3>
          <p class="the-nguyen-lieu__sci">${escapeHtml(nl.tenKhoaHoc || '')}</p>
        </div>
      </div>
      <p class="the-nguyen-lieu__summary">${escapeHtml(nl.tomTat)}</p>
      <div class="the-nguyen-lieu__meta">
        <span class="badge badge--${escapeHtml(nl.nhomMau)}">${escapeHtml(nhomMauLabel(nl.nhomMau))}</span>
        <span class="badge badge--${escapeHtml(muc)}">${escapeHtml(mucBenLabel(muc))}</span>
      </div>
      <div class="thanh-ben thanh-ben--${escapeHtml(muc)}">
        <div class="thanh-ben__head">
          <span>Thu hái: ${escapeHtml(formatMua(nl.thangThuHai))}</span>
          <span>${nl.soCongThuc ?? 0} mẫu</span>
        </div>
        <div class="thanh-ben__track"><div class="thanh-ben__fill" style="width:${score}%;"></div></div>
      </div>
    </a>`;
}

async function taiNoiBat() {
  const grid = document.getElementById('featured-grid');
  if (!grid) return;
  grid.innerHTML = '';
  datTrangThai('featured-tt', 'loading');

  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=12');
    const items = data?.items || [];
    if (items.length === 0) {
      datTrangThai('featured-tt', 'rong');
      return;
    }

    // Ưu tiên chọn đủ 4 nhóm màu (mỗi nhóm 1 nguyên liệu)
    const picked = [];
    const seen = new Set();
    for (const item of items) {
      if (!seen.has(item.nhomMau)) {
        seen.add(item.nhomMau);
        picked.push(item);
      }
      if (picked.length === 4) break;
    }

    grid.innerHTML = (picked.length > 0 ? picked : items.slice(0, 4)).map(renderCard).join('');
    datTrangThai('featured-tt', 'ok');
    window.FX?.quet(grid);
  } catch (err) {
    datTrangThai('featured-tt', 'loi', err.message);
  }
}

document.querySelector('#featured-tt-loi [data-retry]')?.addEventListener('click', taiNoiBat);
taiNoiBat();
