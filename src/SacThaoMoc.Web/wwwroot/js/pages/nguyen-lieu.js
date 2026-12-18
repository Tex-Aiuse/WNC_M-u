import { apiGet } from '../shared/api.js';
import { escapeHtml, formatMua, mucBenLabel, nhomMauLabel } from '../shared/color.js';
import { showToast } from '../shared/toast.js';

const grid = document.getElementById('catalog-grid');
const countEl = document.getElementById('catalog-count');
const paginationEl = document.getElementById('catalog-pagination');
const resetBtn = document.getElementById('filter-reset');
const qInput = document.getElementById('filter-q');
const muaSelect = document.getElementById('filter-mua');
const sortSelect = document.getElementById('filter-sort');
const chips = [...document.querySelectorAll('#nhom-mau-chips .chip-loc')];

const state = {
  nhomMau: '',
  mua: '',
  q: '',
  sapXep: 'ten',
  trang: 1,
  kichThuoc: 12,
};

let activeController = null;

function datTrangThai(mode, msg = '') {
  document.getElementById('catalog-tt-loading')?.classList.toggle('an-tam', mode !== 'loading');
  document.getElementById('catalog-tt-rong')?.classList.toggle('an-tam', mode !== 'rong');
  const loi = document.getElementById('catalog-tt-loi');
  loi?.classList.toggle('an-tam', mode !== 'loi');
  if (mode === 'loi' && loi) {
    const p = loi.querySelector('[data-loi-text]');
    if (p) p.textContent = msg;
  }
}

function docUrl() {
  const sp = new URLSearchParams(window.location.search);
  state.nhomMau = sp.get('nhomMau') || '';
  state.mua = sp.get('mua') || '';
  state.q = sp.get('q') || '';
  state.sapXep = sp.get('sapXep') || 'ten';
  state.trang = Math.max(1, parseInt(sp.get('trang') || '1', 10) || 1);

  qInput.value = state.q;
  muaSelect.value = state.mua;
  sortSelect.value = state.sapXep;
  chips.forEach(c => c.classList.toggle('is-active', c.dataset.nhom === state.nhomMau));
}

function buildUrlQuery() {
  const sp = new URLSearchParams();
  if (state.nhomMau) sp.set('nhomMau', state.nhomMau);
  if (state.mua) sp.set('mua', state.mua);
  if (state.q) sp.set('q', state.q);
  if (state.sapXep && state.sapXep !== 'ten') sp.set('sapXep', state.sapXep);
  if (state.trang > 1) sp.set('trang', String(state.trang));
  return sp.toString();
}

function ghiUrl(push = false) {
  const qs = buildUrlQuery();
  const nextUrl = qs ? `?${qs}` : window.location.pathname;
  const currentUrl = `${window.location.pathname}${window.location.search}`;
  if (nextUrl === currentUrl || (qs && `?${qs}` === window.location.search)) return;
  if (push) {
    window.history.pushState({ ...state }, '', nextUrl);
  } else {
    window.history.replaceState({ ...state }, '', nextUrl);
  }
}

function renderCard(nl) {
  const muc = nl.mucBen || 'vua';
  const width = muc === 'cao' ? 84 : muc === 'vua' ? 60 : 34;
  return `
    <a class="the-nguyen-lieu" data-fx="tilt spotlight reveal" href="/chi-tiet/${encodeURIComponent(nl.slug)}">
      <div class="the-nguyen-lieu__top">
        <span class="giot-mau" style="background: ${escapeHtml(nl.maHexGoc)};" aria-hidden="true"></span>
        <div>
          <h2 class="the-nguyen-lieu__title">${escapeHtml(nl.ten)}</h2>
          <p class="the-nguyen-lieu__sci">${escapeHtml(nl.tenKhoaHoc || '')}</p>
        </div>
      </div>
      <p class="the-nguyen-lieu__summary">${escapeHtml(nl.tomTat)}</p>
      <div class="the-nguyen-lieu__meta">
        <span class="badge badge--${escapeHtml(nl.nhomMau)}">${escapeHtml(nhomMauLabel(nl.nhomMau))}</span>
        <span class="badge badge--${escapeHtml(muc)}">${escapeHtml(mucBenLabel(muc))}</span>
        <span>Bộ phận: ${escapeHtml(nl.boPhanDung)}</span>
      </div>
      <div class="thanh-ben thanh-ben--${escapeHtml(muc)}">
        <div class="thanh-ben__head">
          <span>Thu hái: ${escapeHtml(formatMua(nl.thangThuHai))}</span>
          <span>${nl.soCongThuc ?? 0} công thức</span>
        </div>
        <div class="thanh-ben__track"><div class="thanh-ben__fill" style="width:${width}%;"></div></div>
      </div>
    </a>`;
}

function renderPagination(trang, kichThuoc, tongSo) {
  const totalPages = Math.max(1, Math.ceil(tongSo / kichThuoc));
  if (totalPages <= 1) {
    paginationEl.innerHTML = '';
    return;
  }
  const btns = [];
  btns.push(`<button type="button" class="page-btn" data-page="${trang - 1}" ${trang <= 1 ? 'disabled' : ''}>←</button>`);
  for (let i = 1; i <= totalPages; i++) {
    btns.push(`<button type="button" class="page-btn ${i === trang ? 'is-active' : ''}" data-page="${i}">${i}</button>`);
  }
  btns.push(`<button type="button" class="page-btn" data-page="${trang + 1}" ${trang >= totalPages ? 'disabled' : ''}>→</button>`);
  paginationEl.innerHTML = btns.join('');
}

async function taiDanhSach(pushHistory = false) {
  if (activeController) {
    activeController.abort();
  }
  activeController = new AbortController();
  const { signal } = activeController;

  ghiUrl(pushHistory);
  const hasFilter = Boolean(state.nhomMau || state.mua || state.q);
  resetBtn?.classList.toggle('an-tam', !hasFilter);

  grid.innerHTML = '';
  paginationEl.innerHTML = '';
  datTrangThai('loading');

  const sp = new URLSearchParams({ trang: String(state.trang), kichThuoc: String(state.kichThuoc) });
  if (state.nhomMau) sp.set('nhomMau', state.nhomMau);
  if (state.mua) sp.set('mua', state.mua);
  if (state.q) sp.set('q', state.q);
  if (state.sapXep) sp.set('sapXep', state.sapXep);

  try {
    const data = await apiGet(`/api/nguyen-lieu?${sp.toString()}`, { signal });
    const items = data?.items || [];
    const tongSo = data?.tongSo ?? 0;
    const tongCongThuc = items.reduce((sum, nl) => sum + (nl.soCongThuc ?? 0), 0);
    const nhomText = state.nhomMau ? ` thuộc nhóm "${nhomMauLabel(state.nhomMau)}"` : '';
    countEl.textContent = `Hiển thị ${items.length} / ${tongSo} nguyên liệu${nhomText} · ${tongCongThuc} công thức mẫu`;

    if (items.length === 0) {
      datTrangThai('rong');
      return;
    }

    grid.innerHTML = items.map(renderCard).join('');
    renderPagination(data.trang, data.kichThuoc, tongSo);
    datTrangThai('ok');
    window.FX?.datNen(state.nhomMau || '');
    window.FX?.quet(grid);
  } catch (err) {
    if (signal.aborted) return;
    countEl.textContent = 'Không tải được dữ liệu';
    datTrangThai('loi', err.message);
    showToast(err.message, 'error');
  }
}

chips.forEach(chip => {
  chip.addEventListener('click', () => {
    state.nhomMau = chip.dataset.nhom || '';
    state.trang = 1;
    chips.forEach(c => c.classList.toggle('is-active', c === chip));
    taiDanhSach(true);
  });
});

let searchTimer = 0;
qInput?.addEventListener('input', () => {
  clearTimeout(searchTimer);
  searchTimer = window.setTimeout(() => {
    state.q = qInput.value.trim();
    state.trang = 1;
    taiDanhSach(true);
  }, 300);
});

muaSelect?.addEventListener('change', () => {
  state.mua = muaSelect.value;
  state.trang = 1;
  taiDanhSach(true);
});

sortSelect?.addEventListener('change', () => {
  state.sapXep = sortSelect.value;
  state.trang = 1;
  taiDanhSach(true);
});

paginationEl?.addEventListener('click', (e) => {
  const btn = e.target.closest('[data-page]');
  if (!btn || btn.disabled) return;
  state.trang = Number(btn.dataset.page);
  taiDanhSach(true);
  window.scrollTo({ top: 0, behavior: 'smooth' });
});

resetBtn?.addEventListener('click', () => {
  state.nhomMau = '';
  state.mua = '';
  state.q = '';
  state.sapXep = 'ten';
  state.trang = 1;
  qInput.value = '';
  muaSelect.value = '';
  sortSelect.value = 'ten';
  chips.forEach(c => c.classList.toggle('is-active', c.dataset.nhom === ''));
  taiDanhSach(true);
});

window.addEventListener('popstate', () => {
  docUrl();
  taiDanhSach(false);
});

document.querySelector('#catalog-tt-loi [data-retry]')?.addEventListener('click', () => taiDanhSach(false));

docUrl();
taiDanhSach(false);
