import { apiGet, apiPost } from '../shared/api.js';
import { taoBoPhaMau } from '../shared/bo-pha-mau.js';
import { TamVai } from '../shared/cloth.js';
import { escapeHtml, mucBenLabel, tenSoi } from '../shared/color.js';
import { showToast } from '../shared/toast.js';

const soiASelect = document.getElementById('cmp-soi-a');
const soiBSelect = document.getElementById('cmp-soi-b');
const cmSelect = document.getElementById('cmp-cm');
const ngamInput = document.getElementById('cmp-ngam');
const nhungInput = document.getElementById('cmp-nhung');
const phoiInput = document.getElementById('cmp-phoi');
const warnEl = document.getElementById('cmp-warn');
const cachPhaEl = document.getElementById('cmp-cach-pha');
const lightBtns = [...document.querySelectorAll('[data-cmp-light]')];
const windBtn = document.getElementById('cmp-wind');

const vaiA = TamVai.gan(document.getElementById('cmp-cloth-a'), { maHex: '#2A4F8A', loaiSoi: 'lua', anhSang: 'ban-ngay' });
const vaiB = TamVai.gan(document.getElementById('cmp-cloth-b'), { maHex: '#3E6294', loaiSoi: 'lanh', anhSang: 'ban-ngay' });
const cmpDemoBtn = document.getElementById('cmp-demo-btn');
let lastHexA = '#2A4F8A';
let lastHexB = '#3E6294';

function capNhatLinkDemo() {
  if (!cmpDemoBtn) return;
  const qs = new URLSearchParams({
    mau: lastHexA,
    soi: soiASelect.value,
    mauB: lastHexB,
    soiB: soiBSelect.value,
    anhSang,
    ten: 'So sánh 2 sợi',
    returnUrl: window.location.pathname + window.location.search,
  });
  cmpDemoBtn.href = `/demo-vai?${qs.toString()}`;
}

let anhSang = 'ban-ngay';
let gio = false;
let activeController = null;
let debounceTimer = 0;

const boPhaMau = taoBoPhaMau(document.getElementById('cmp-bo-pha-mau'), {
  nguyenLieus: [],
  onChange: () => lenLichSoSanh(),
});

function docUrl() {
  const sp = new URLSearchParams(window.location.search);
  const cheDo = sp.get('cheDo') || 'don';
  let thanhPhan = null;
  if (sp.get('tp')) {
    try { thanhPhan = JSON.parse(sp.get('tp')); } catch { thanhPhan = null; }
  }
  const soiFromUrl = sp.get('soi');
  if (soiFromUrl && [...soiASelect.options].some(o => o.value === soiFromUrl)) {
    soiASelect.value = soiFromUrl;
    if (soiBSelect.value === soiFromUrl) {
      soiBSelect.value = soiFromUrl === 'lanh' ? 'lua' : 'lanh';
    }
  }
  if (sp.get('cm')) cmSelect.value = sp.get('cm');
  if (sp.get('ngam')) ngamInput.value = sp.get('ngam');
  if (sp.get('nhung')) nhungInput.value = sp.get('nhung');
  if (sp.get('phoi')) phoiInput.value = sp.get('phoi');
  capNhatNhan();
  return { nl: sp.get('nl') || '', cheDo, thanhPhan };
}

function capNhatNhan() {
  document.getElementById('cmp-val-ngam').textContent = `${ngamInput.value} giờ`;
  document.getElementById('cmp-val-nhung').textContent = `${nhungInput.value} lần`;
  document.getElementById('cmp-val-phoi').textContent = `${phoiInput.value} / 5`;
}

function lenLichSoSanh() {
  clearTimeout(debounceTimer);
  debounceTimer = window.setTimeout(chaySoSanh, 180);
}

async function chaySoSanh() {
  const soiA = soiASelect.value;
  const soiB = soiBSelect.value;

  document.getElementById('cmp-title-a').textContent = tenSoi(soiA);
  document.getElementById('cmp-title-b').textContent = tenSoi(soiB);
  document.getElementById('cmp-th-a').textContent = tenSoi(soiA);
  document.getElementById('cmp-th-b').textContent = tenSoi(soiB);

  const trung = soiA === soiB;
  warnEl.classList.toggle('an-tam', !trung);
  if (trung) {
    document.getElementById('cmp-verdict').textContent = 'Vui lòng chọn hai loại sợi khác nhau để xem nhận định chênh lệch.';
    return;
  }

  if (activeController) activeController.abort();
  activeController = new AbortController();
  const { signal } = activeController;

  try {
    const mix = boPhaMau.layDuLieu();
    const res = await apiPost('/api/so-sanh', {
      nguyenLieu: mix.nguyenLieu || 'cham-tu-nhien',
      cheDo: mix.cheDo,
      thanhPhan: mix.thanhPhan,
      soiA,
      soiB,
      chatCamMau: cmSelect.value,
      gioNgam: Number(ngamInput.value),
      soLanNhung: Number(nhungInput.value),
      mucPhoiSang: Number(phoiInput.value),
    }, { signal });

    if (cachPhaEl) {
      cachPhaEl.textContent = res.a.cachPha ? `Cách pha: ${res.a.cachPha}` : '';
      cachPhaEl.classList.toggle('an-tam', !res.a.cachPha);
    }

    lastHexA = res.a.maHex;
    lastHexB = res.b.maHex;
    vaiA.capNhat({ maHex: res.a.maHex, loaiSoi: soiA, anhSang, gio });
    vaiB.capNhat({ maHex: res.b.maHex, loaiSoi: soiB, anhSang, gio });
    capNhatLinkDemo();

    const badgeA = document.getElementById('cmp-badge-a');
    badgeA.className = `badge badge--${res.a.mucBen}`;
    badgeA.textContent = `${mucBenLabel(res.a.mucBen)} (${res.a.diemBen})`;

    const badgeB = document.getElementById('cmp-badge-b');
    badgeB.className = `badge badge--${res.b.mucBen}`;
    badgeB.textContent = `${mucBenLabel(res.b.mucBen)} (${res.b.diemBen})`;

    document.getElementById('cmp-table-body').innerHTML = `
      <tr>
        <td>Màu dự đoán</td>
        <td><span class="swatch-inline" style="background:${escapeHtml(res.a.maHex)};"></span><span class="mono">${escapeHtml(res.a.maHex)}</span></td>
        <td><span class="swatch-inline" style="background:${escapeHtml(res.b.maHex)};"></span><span class="mono">${escapeHtml(res.b.maHex)}</span></td>
        <td class="mono">ΔE ${res.chenhLech.deltaE}</td>
      </tr>
      <tr>
        <td>Tên sắc độ</td>
        <td>${escapeHtml(res.a.tenSacDo)}</td>
        <td>${escapeHtml(res.b.tenSacDo)}</td>
        <td>—</td>
      </tr>
      <tr>
        <td>Điểm bền màu</td>
        <td><strong>${res.a.diemBen}</strong> / 100</td>
        <td><strong>${res.b.diemBen}</strong> / 100</td>
        <td>${res.chenhLech.diemBen} điểm</td>
      </tr>
      <tr>
        <td>Tỉ lệ giữ màu</td>
        <td>${res.a.tiLeGiuMauPhanTram}%</td>
        <td>${res.b.tiLeGiuMauPhanTram}%</td>
        <td>${res.chenhLech.doPhai}%</td>
      </tr>`;

    document.getElementById('cmp-verdict').textContent = res.chenhLech.nhanDinh;
  } catch (err) {
    if (signal.aborted) return;
    showToast(err.message, 'error');
  }
}

async function khoiTao() {
  const urlState = docUrl();
  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=50');
    const items = data?.items || [];
    boPhaMau.setNguyenLieus(items);
    if (urlState.cheDo !== 'don' && Array.isArray(urlState.thanhPhan) && urlState.thanhPhan.length >= 2) {
      boPhaMau.setState({
        cheDo: urlState.cheDo,
        items: urlState.thanhPhan.map(tp => ({
          slug: tp.nguyenLieu,
          tiLe: tp.tiLe ?? 50,
          soLanNhung: tp.soLanNhung ?? 2,
        })),
      });
    } else if (urlState.nl && items.some(i => i.slug === urlState.nl)) {
      boPhaMau.setState({ cheDo: 'don', items: [{ slug: urlState.nl, tiLe: 100, soLanNhung: 2 }] });
    }
  } catch (err) {
    showToast(err.message, 'error');
  }
  chaySoSanh();
}

[soiASelect, soiBSelect, cmSelect].forEach(el => el?.addEventListener('change', chaySoSanh));
[ngamInput, nhungInput, phoiInput].forEach(el => el?.addEventListener('input', () => {
  capNhatNhan();
  lenLichSoSanh();
}));

lightBtns.forEach(btn => btn.addEventListener('click', () => {
  anhSang = btn.dataset.cmpLight;
  lightBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  vaiA.capNhat({ anhSang });
  vaiB.capNhat({ anhSang });
  capNhatLinkDemo();
}));

windBtn?.addEventListener('click', () => {
  gio = !gio;
  windBtn.classList.toggle('is-active', gio);
  windBtn.setAttribute('aria-pressed', String(gio));
  vaiA.capNhat({ gio });
  vaiB.capNhat({ gio });
});

khoiTao();
