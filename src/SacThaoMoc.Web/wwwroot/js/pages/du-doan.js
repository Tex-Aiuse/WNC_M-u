import { apiGet, apiPost } from '../shared/api.js';
import { TamVai } from '../shared/cloth.js';
import { taoBoPhaMau } from '../shared/bo-pha-mau.js';
import { escapeHtml, hexToHsl, hexToRgb, mucBenLabel } from '../shared/color.js';
import { taoModal } from '../shared/modal.js';
import { showToast } from '../shared/toast.js';

const soiBtns = [...document.querySelectorAll('#ctrl-soi .option-btn')];
const cmBtns = [...document.querySelectorAll('#ctrl-cm .option-btn')];
const ngamInput = document.getElementById('ctrl-ngam');
const nhungInput = document.getElementById('ctrl-nhung');
const phoiInput = document.getElementById('ctrl-phoi');
const lightBtns = [...document.querySelectorAll('[data-light]')];
const windBtn = document.getElementById('toggle-wind');
const fadeBtn = document.getElementById('toggle-fade');
const modeBtns = [...document.querySelectorAll('.mode-switch[aria-label="Chế độ hiển thị"] button')];
const resultCard = document.getElementById('result-card');
const modalSave = taoModal(document.getElementById('modal-save'));

const state = {
  nguyenLieu: 'cham-tu-nhien',
  cheDo: 'don',
  thanhPhan: null,
  loaiSoi: 'lua',
  chatCamMau: 'phen-chua',
  gioNgam: 6,
  soLanNhung: 3,
  mucPhoiSang: 3,
  anhSang: 'ban-ngay',
  gio: false,
  phai: false,
  lastResult: null,
};

const predictDemoBtn = document.getElementById('predict-demo-btn');

const vai = TamVai.gan(document.getElementById('predict-cloth'), {
  maHex: '#2A4F8A',
  maHexPhai: '#5B7BA8',
  loaiSoi: state.loaiSoi,
  anhSang: state.anhSang,
  gio: false,
  phai: false,
});

function capNhatLinkDemo(res) {
  if (!predictDemoBtn) return;
  const qs = new URLSearchParams({
    mau: res?.maHex || '#2A4F8A',
    mauPhai: res?.maHexPhaiMau || '#5B7BA8',
    soi: state.loaiSoi,
    anhSang: state.anhSang,
    phai: state.phai ? '1' : '0',
    ten: res?.tenSacDo || '',
    returnUrl: window.location.pathname + window.location.search,
  });
  predictDemoBtn.href = `/demo-vai?${qs.toString()}`;
}

const boPhaMau = taoBoPhaMau(document.getElementById('bo-pha-mau'), {
  onChange: (mix) => {
    state.cheDo = mix.cheDo;
    state.nguyenLieu = mix.nguyenLieu;
    state.thanhPhan = mix.thanhPhan;
    const nhungWrap = nhungInput?.closest('.field');
    nhungWrap?.classList.toggle('an-tam', state.cheDo === 'chong_lop');
    lenLichDuDoan();
  },
});

function docUrl() {
  const sp = new URLSearchParams(window.location.search);
  if (sp.get('nl')) state.nguyenLieu = sp.get('nl');
  if (sp.get('cheDo')) state.cheDo = sp.get('cheDo');
  if (sp.get('soi')) state.loaiSoi = sp.get('soi');
  if (sp.get('cm')) state.chatCamMau = sp.get('cm');
  if (sp.get('ngam')) state.gioNgam = Number(sp.get('ngam')) || 6;
  if (sp.get('nhung')) state.soLanNhung = Number(sp.get('nhung')) || 3;
  if (sp.get('phoi')) state.mucPhoiSang = Number(sp.get('phoi')) || 3;

  ngamInput.value = String(state.gioNgam);
  nhungInput.value = String(state.soLanNhung);
  phoiInput.value = String(state.mucPhoiSang);
  soiBtns.forEach(b => b.classList.toggle('is-active', b.dataset.soi === state.loaiSoi));
  cmBtns.forEach(b => b.classList.toggle('is-active', b.dataset.cm === state.chatCamMau));
  capNhatNhanSlider();
}

function ghiUrl() {
  const sp = new URLSearchParams({
    nl: state.nguyenLieu,
    cheDo: state.cheDo,
    soi: state.loaiSoi,
    cm: state.chatCamMau,
    ngam: String(state.gioNgam),
    nhung: String(state.soLanNhung),
    phoi: String(state.mucPhoiSang),
  });
  if (state.thanhPhan && state.cheDo !== 'don') {
    sp.set('tp', JSON.stringify(state.thanhPhan));
  }
  window.history.replaceState(null, '', `?${sp.toString()}`);
  document.getElementById('btn-compare-link').href = `/so-sanh?${sp.toString()}`;
}

function capNhatNhanSlider() {
  document.getElementById('val-ngam').textContent = `${state.gioNgam} giờ`;
  document.getElementById('val-nhung').textContent = `${state.soLanNhung} lần`;
  document.getElementById('val-phoi').textContent = `${state.mucPhoiSang} / 5`;
}

function renderKetQua(res) {
  state.lastResult = res;
  window.ChatboxSacThaoMoc?.datDuDoanId(res.id);
  const displayHex = state.phai ? res.maHexPhaiMau : res.maHex;
  const rgb = hexToRgb(displayHex);
  const hsl = hexToHsl(displayHex);

  vai.capNhat({
    maHex: res.maHex,
    maHexPhai: res.maHexPhaiMau,
    loaiSoi: state.loaiSoi,
    anhSang: state.anhSang,
    gio: state.gio,
    phai: state.phai,
  });
  capNhatLinkDemo(res);

  const box = document.getElementById('readout-box');
  box.style.background = displayHex;
  const clothEl = document.getElementById('predict-cloth');
  if (clothEl) clothEl.style.setProperty('--glow-color', `${displayHex}58`);
  document.documentElement.style.setProperty('--bong-colored', `0 14px 32px -10px ${displayHex}66`);

  document.getElementById('readout-name').textContent = res.tenSacDo;
  document.getElementById('readout-codes').textContent =
    `${displayHex} · RGB(${rgb.r}, ${rgb.g}, ${rgb.b}) · HSL(${hsl.h}°, ${hsl.s}%, ${hsl.l}%)`;
  document.getElementById('readout-visual').textContent = res.moTaThiGiac || '';

  document.getElementById('res-diem').textContent = String(res.diemBen);
  const mucEl = document.getElementById('res-muc');
  mucEl.className = `badge badge--${res.mucBen}`;
  mucEl.textContent = mucBenLabel(res.mucBen);

  const barWrap = document.getElementById('res-bar-wrap');
  barWrap.className = `thanh-ben thanh-ben--${res.mucBen}`;
  document.getElementById('res-giu').textContent = `${res.tiLeGiuMauPhanTram}%`;
  document.getElementById('res-bar').style.width = `${res.diemBen}%`;

  const probs = res.xacSuatBen || {};
  document.getElementById('res-probs').innerHTML = `
    <div class="prob-item"><span>Bền cao</span><strong>${Math.round((probs.cao || 0) * 100)}%</strong></div>
    <div class="prob-item"><span>Bền vừa</span><strong>${Math.round((probs.vua || 0) * 100)}%</strong></div>
    <div class="prob-item"><span>Nhạy cảm</span><strong>${Math.round((probs.nhay_cam || 0) * 100)}%</strong></div>`;
  document.getElementById('res-model-meta').textContent =
    `Mô hình: ${res.moHinh} · Đặc tính sợi: ${res.vatLySoi?.doRu || '—'}, ${res.vatLySoi?.doBong || '—'}`;

  document.getElementById('res-anh-huong').innerHTML = (res.anhHuong || []).map(item => `
    <div class="anh-huong-row">
      <div class="anh-huong-row__top">
        <span>${escapeHtml(item.yeuTo)}</span>
        <span class="mono">${item.phanTram}%</span>
      </div>
      <div class="anh-huong-row__track">
        <div class="anh-huong-row__fill" style="width:${item.phanTram}%;"></div>
      </div>
      <p class="anh-huong-row__desc">${escapeHtml(item.giaiThich)}</p>
    </div>`).join('');

  const cachPhaEl = document.getElementById('res-cach-pha');
  if (cachPhaEl) cachPhaEl.textContent = res.cachPha || '';
  document.getElementById('res-care').textContent = res.loiKhuyenChamSoc || '';
}

let debounceTimer = 0;
let activeController = null;
function lenLichDuDoan() {
  ghiUrl();
  clearTimeout(debounceTimer);
  debounceTimer = window.setTimeout(goiDuDoan, 180);
}

async function goiDuDoan() {
  if (activeController) activeController.abort();
  activeController = new AbortController();
  const { signal } = activeController;

  resultCard.classList.add('mo-tam');
  try {
    const res = await apiPost('/api/du-doan', {
      nguyenLieu: state.nguyenLieu,
      cheDo: state.cheDo,
      thanhPhan: state.cheDo === 'don' ? null : state.thanhPhan,
      loaiSoi: state.loaiSoi,
      chatCamMau: state.chatCamMau,
      gioNgam: state.gioNgam,
      soLanNhung: state.soLanNhung,
      mucPhoiSang: state.mucPhoiSang,
    }, { signal });
    renderKetQua(res);
  } catch (err) {
    if (signal.aborted) return;
    showToast(err.message, 'error');
  } finally {
    if (!signal.aborted) resultCard.classList.remove('mo-tam');
  }
}

async function taiNguyenLieu() {
  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=50');
    const items = data?.items || [];
    boPhaMau?.setNguyenLieus(items);
    const secondSlug = items.find(i => i.slug !== state.nguyenLieu)?.slug || items[1]?.slug || 'cham-tu-nhien';
    boPhaMau?.setState({
      cheDo: state.cheDo,
      items: [
        { slug: state.nguyenLieu, tiLe: 70, soLanNhung: 2 },
        { slug: secondSlug, tiLe: 30, soLanNhung: 3 },
      ],
    });
    const mix = boPhaMau?.layDuLieu();
    if (mix) {
      state.cheDo = mix.cheDo;
      state.nguyenLieu = mix.nguyenLieu;
      state.thanhPhan = mix.thanhPhan;
    }
  } catch (err) {
    showToast(err.message, 'error');
  }
  goiDuDoan();
}

soiBtns.forEach(btn => btn.addEventListener('click', () => {
  state.loaiSoi = btn.dataset.soi;
  soiBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  lenLichDuDoan();
}));

cmBtns.forEach(btn => btn.addEventListener('click', () => {
  state.chatCamMau = btn.dataset.cm;
  cmBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  lenLichDuDoan();
}));

[ngamInput, nhungInput, phoiInput].forEach(input => input?.addEventListener('input', () => {
  state.gioNgam = Number(ngamInput.value);
  state.soLanNhung = Number(nhungInput.value);
  state.mucPhoiSang = Number(phoiInput.value);
  capNhatNhanSlider();
  lenLichDuDoan();
}));

lightBtns.forEach(btn => btn.addEventListener('click', () => {
  state.anhSang = btn.dataset.light;
  lightBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  vai.capNhat({ anhSang: state.anhSang });
  capNhatLinkDemo(state.lastResult);
}));

windBtn?.addEventListener('click', () => {
  state.gio = !state.gio;
  windBtn.classList.toggle('is-active', state.gio);
  windBtn.setAttribute('aria-pressed', String(state.gio));
  vai.capNhat({ gio: state.gio });
});

fadeBtn?.addEventListener('click', () => {
  state.phai = !state.phai;
  fadeBtn.classList.toggle('is-active', state.phai);
  fadeBtn.setAttribute('aria-pressed', String(state.phai));
  if (state.lastResult) renderKetQua(state.lastResult);
  else vai.capNhat({ phai: state.phai });
  capNhatLinkDemo(state.lastResult);
});

modeBtns.forEach(btn => btn.addEventListener('click', () => {
  modeBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  document.getElementById('detail-extra')?.classList.toggle('an-tam', btn.dataset.mode !== 'detail');
}));

document.getElementById('btn-ask-result')?.addEventListener('click', () => {
  const r = state.lastResult;
  const q = r
    ? `Giải thích kết quả dự đoán ${r.tenSacDo} (${r.maHex}), điểm bền ${r.diemBen}/100 trên ${state.loaiSoi}?`
    : 'Giải thích kết quả dự đoán hiện tại giúp mình';
  window.ChatboxSacThaoMoc?.hoi(q);
});

document.getElementById('btn-save-notebook')?.addEventListener('click', (e) => {
  const titleInput = document.getElementById('save-title');
  const label = state.cheDo === 'don'
    ? state.nguyenLieu
    : (state.thanhPhan || []).map(x => x.nguyenLieu).join(' + ');
  titleInput.value = `${label} (${state.loaiSoi})`;
  modalSave?.mo(e.currentTarget);
});

document.getElementById('form-save')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const title = document.getElementById('save-title').value.trim();
  const errEl = document.getElementById('err-save-title');
  if (!title) {
    errEl.textContent = 'Vui lòng nhập tiêu đề công thức';
    return;
  }
  errEl.textContent = '';

  try {
    await apiPost('/api/so-tay', {
      tieuDe: title,
      nguyenLieu: state.nguyenLieu,
      cheDo: state.cheDo,
      thanhPhan: state.cheDo === 'don' ? null : state.thanhPhan,
      loaiSoi: state.loaiSoi,
      chatCamMau: state.chatCamMau,
      gioNgam: state.gioNgam,
      soLanNhung: state.soLanNhung,
      mucPhoiSang: state.mucPhoiSang,
      ketQuaDuDoanId: state.lastResult?.id || null,
      ghiChuCaNhan: document.getElementById('save-note').value.trim() || null,
    });
    modalSave?.dong();
    showToast('Đã lưu công thức vào sổ tay!', 'success');
  } catch (err) {
    showToast(err.message, 'error');
  }
});

docUrl();
taiNguyenLieu();
