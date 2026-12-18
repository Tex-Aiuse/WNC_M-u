import { apiGet, apiPost } from '../shared/api.js';
import { TamVai } from '../shared/cloth.js';
import { escapeHtml, mucBenLabel, tenSoi } from '../shared/color.js';
import { showToast } from '../shared/toast.js';

const nlSelect = document.getElementById('cmp-nl');
const soiASelect = document.getElementById('cmp-soi-a');
const soiBSelect = document.getElementById('cmp-soi-b');
const cmSelect = document.getElementById('cmp-cm');
const ngamInput = document.getElementById('cmp-ngam');
const nhungInput = document.getElementById('cmp-nhung');
const phoiInput = document.getElementById('cmp-phoi');
const warnEl = document.getElementById('cmp-warn');
const lightBtns = [...document.querySelectorAll('[data-cmp-light]')];
const windBtn = document.getElementById('cmp-wind');

const vaiA = TamVai.gan(document.getElementById('cmp-cloth-a'), { maHex: '#2A4F8A', loaiSoi: 'lua', anhSang: 'ban-ngay' });
const vaiB = TamVai.gan(document.getElementById('cmp-cloth-b'), { maHex: '#3E6294', loaiSoi: 'lanh', anhSang: 'ban-ngay' });

let anhSang = 'ban-ngay';
let gio = false;
let cheDo = 'don';
let thanhPhan = null;
let activeController = null;
let debounceTimer = 0;

function docUrl() {
  const sp = new URLSearchParams(window.location.search);
  cheDo = sp.get('cheDo') || 'don';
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
  return sp.get('nl') || '';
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
    const res = await apiPost('/api/so-sanh', {
      nguyenLieu: nlSelect.value || 'cham-tu-nhien',
      cheDo,
      thanhPhan: cheDo === 'don' ? null : thanhPhan,
      soiA,
      soiB,
      chatCamMau: cmSelect.value,
      gioNgam: Number(ngamInput.value),
      soLanNhung: Number(nhungInput.value),
      mucPhoiSang: Number(phoiInput.value),
    }, { signal });

    vaiA.capNhat({ maHex: res.a.maHex, loaiSoi: soiA, anhSang, gio });
    vaiB.capNhat({ maHex: res.b.maHex, loaiSoi: soiB, anhSang, gio });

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
  const nlFromUrl = docUrl();
  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=50');
    const items = data?.items || [];
    nlSelect.innerHTML = items.map(nl => `<option value="${escapeHtml(nl.slug)}">${escapeHtml(nl.ten)}</option>`).join('');
    if (nlFromUrl && items.some(i => i.slug === nlFromUrl)) nlSelect.value = nlFromUrl;
  } catch (err) {
    showToast(err.message, 'error');
  }
  chaySoSanh();
}

[nlSelect, soiASelect, soiBSelect, cmSelect].forEach(el => el?.addEventListener('change', chaySoSanh));
[ngamInput, nhungInput, phoiInput].forEach(el => el?.addEventListener('input', () => {
  capNhatNhan();
  lenLichSoSanh();
}));

lightBtns.forEach(btn => btn.addEventListener('click', () => {
  anhSang = btn.dataset.cmpLight;
  lightBtns.forEach(b => b.classList.toggle('is-active', b === btn));
  vaiA.capNhat({ anhSang });
  vaiB.capNhat({ anhSang });
}));

windBtn?.addEventListener('click', () => {
  gio = !gio;
  windBtn.classList.toggle('is-active', gio);
  windBtn.setAttribute('aria-pressed', String(gio));
  vaiA.capNhat({ gio });
  vaiB.capNhat({ gio });
});

khoiTao();
