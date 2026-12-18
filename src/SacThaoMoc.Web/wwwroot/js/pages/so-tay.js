import { apiDelete, apiGet, apiPost } from '../shared/api.js';
import { taoBoPhaMau } from '../shared/bo-pha-mau.js';
import { escapeHtml, formatDateVi, mucBenLabel, nhomMauLabel, tenCamMau, tenSoi } from '../shared/color.js';
import { taoModal } from '../shared/modal.js';
import { showToast } from '../shared/toast.js';

const grid = document.getElementById('nb-grid');
const chips = [...document.querySelectorAll('#nb-chips .chip-loc')];
const modalExp = taoModal(document.getElementById('modal-exp'));
const formExp = document.getElementById('form-exp');
const colorPicker = document.getElementById('exp-color-picker');
const hexInput = document.getElementById('exp-hex');
const expBoPhaMau = taoBoPhaMau(document.getElementById('exp-bo-pha-mau'), { nguyenLieus: [] });

let nhomMau = '';

function datTrangThai(mode, msg = '') {
  document.getElementById('nb-tt-loading')?.classList.toggle('an-tam', mode !== 'loading');
  document.getElementById('nb-tt-rong')?.classList.toggle('an-tam', mode !== 'rong');
  const loi = document.getElementById('nb-tt-loi');
  loi?.classList.toggle('an-tam', mode !== 'loi');
  if (mode === 'loi' && loi) {
    const p = loi.querySelector('[data-loi-text]');
    if (p) p.textContent = msg;
  }
}

async function taiSoTay() {
  grid.innerHTML = '';
  datTrangThai('loading');
  const qs = nhomMau ? `?nhomMau=${encodeURIComponent(nhomMau)}` : '';
  try {
    const items = await apiGet(`/api/so-tay${qs}`);
    if (!items || items.length === 0) {
      datTrangThai('rong');
      return;
    }

    grid.innerHTML = items.map(item => {
      const cheDoLabel = item.cheDo === 'tron' ? 'Trộn chung' : item.cheDo === 'chong_lop' ? 'Chồng lớp' : '';
      const tpHtml = Array.isArray(item.thanhPhan) && item.thanhPhan.length > 1
        ? `<div class="chip-group">${item.thanhPhan.map(tp =>
            `<span class="badge badge--neutral"><span class="swatch-inline" style="width:10px;height:10px;background:${escapeHtml(tp.maHexGoc)};"></span>${escapeHtml(tp.ten)} ${item.cheDo === 'tron' ? `${tp.tiLe}%` : `(${tp.soLanNhung}n)`}</span>`
          ).join('')}</div>`
        : '';
      return `
      <article class="card notebook-card fx-shadow-layered" data-fx="tilt spotlight reveal" data-id="${escapeHtml(item.id)}">
        <div class="notebook-card__head">
          <span class="giot-mau giot-mau--sm" style="background:${escapeHtml(item.maHexDuDoan)};" aria-hidden="true"></span>
          <div>
            <h3 style="margin:0;font-size:1.05rem;">${escapeHtml(item.tieuDe)}</h3>
            <div class="notebook-card__meta">${escapeHtml(item.nguyenLieu?.ten || '')} · ${escapeHtml(tenSoi(item.loaiSoi))}</div>
          </div>
        </div>
        <div class="chip-group">
          <span class="badge badge--${escapeHtml(item.nguyenLieu?.nhomMau || 'neutral')}">${escapeHtml(nhomMauLabel(item.nguyenLieu?.nhomMau))}</span>
          <span class="badge badge--${escapeHtml(item.mucBen)}">${escapeHtml(mucBenLabel(item.mucBen))}</span>
          ${cheDoLabel ? `<span class="badge badge--neutral">${cheDoLabel}</span>` : ''}
        </div>
        ${tpHtml}
        <p class="text-small text-muted" style="margin:0;">
          ${escapeHtml(tenCamMau(item.chatCamMau))} · Ngâm ${item.gioNgam}h · Nhúng ${item.soLanNhung} lần · Phơi ${item.mucPhoiSang}/5
        </p>
        ${item.ghiChuCaNhan ? `<p class="text-small" style="margin:0;">${escapeHtml(item.ghiChuCaNhan)}</p>` : ''}
        <div class="notebook-card__footer">
          <span>${escapeHtml(formatDateVi(item.taoLuc))}</span>
          <button type="button" class="btn btn--danger btn--sm" data-delete="${escapeHtml(item.id)}">Xóa</button>
        </div>
      </article>`;
    }).join('');

    datTrangThai('ok');
    window.FX?.quet(grid);
  } catch (err) {
    datTrangThai('loi', err.message);
  }
}

grid?.addEventListener('click', async (e) => {
  const btn = e.target.closest('[data-delete]');
  if (!btn) return;
  if (!window.confirm('Bạn có chắc muốn xóa công thức này khỏi sổ tay?')) return;
  try {
    await apiDelete(`/api/so-tay/${btn.dataset.delete}`);
    btn.closest('.notebook-card')?.remove();
    showToast('Đã xóa công thức.', 'success');
    if (grid.children.length === 0) datTrangThai('rong');
  } catch (err) {
    showToast(err.message, 'error');
  }
});

chips.forEach(chip => chip.addEventListener('click', () => {
  nhomMau = chip.dataset.nhom || '';
  chips.forEach(c => c.classList.toggle('is-active', c === chip));
  taiSoTay();
}));

async function taiNguyenLieuChoModal() {
  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=50');
    expBoPhaMau?.setNguyenLieus(data?.items || []);
  } catch {
    expBoPhaMau?.setNguyenLieus([{ slug: 'cham-tu-nhien', ten: 'Lá Chàm Bản Địa', maHexGoc: '#284664' }]);
  }
}

colorPicker?.addEventListener('input', () => {
  hexInput.value = colorPicker.value.toUpperCase();
});

hexInput?.addEventListener('input', () => {
  if (/^#[0-9A-Fa-f]{6}$/.test(hexInput.value.trim())) {
    colorPicker.value = hexInput.value.trim();
  }
});

function xoaLoiForm() {
  formExp.querySelectorAll('[data-err]').forEach(el => { el.textContent = ''; });
}

function hienLoiTruong(field, msg) {
  const el = formExp.querySelector(`[data-err="${field}"]`);
  if (el) el.textContent = msg;
}

formExp?.addEventListener('submit', async (e) => {
  e.preventDefault();
  xoaLoiForm();

  const mix = expBoPhaMau?.layDuLieu() || { cheDo: 'don', nguyenLieu: 'cham-tu-nhien', thanhPhan: null };
  const payload = {
    nguyenLieu: mix.nguyenLieu,
    cheDo: mix.cheDo,
    thanhPhan: mix.thanhPhan,
    loaiSoi: document.getElementById('exp-soi').value,
    chatCamMau: document.getElementById('exp-cm').value,
    gioNgam: Number(document.getElementById('exp-ngam').value),
    soLanNhung: Number(document.getElementById('exp-nhung').value),
    mucPhoiSang: Number(document.getElementById('exp-phoi').value),
    diemBen: Number(document.getElementById('exp-diem').value),
    maHexKetQua: hexInput.value.trim(),
    tyLeGhiChu: document.getElementById('exp-ty-le').value.trim() || null,
    ghiChu: document.getElementById('exp-ghi-chu').value.trim() || null,
  };

  let hopLe = true;
  if (payload.gioNgam < 1 || payload.gioNgam > 24) { hienLoiTruong('gioNgam', 'Giờ ngâm phải từ 1 đến 24'); hopLe = false; }
  if (payload.soLanNhung < 1 || payload.soLanNhung > 6) { hienLoiTruong('soLanNhung', 'Số lần nhúng phải từ 1 đến 6'); hopLe = false; }
  if (payload.mucPhoiSang < 1 || payload.mucPhoiSang > 5) { hienLoiTruong('mucPhoiSang', 'Mức phơi phải từ 1 đến 5'); hopLe = false; }
  if (payload.diemBen < 0 || payload.diemBen > 100) { hienLoiTruong('diemBen', 'Điểm bền phải từ 0 đến 100'); hopLe = false; }
  if (!/^#[0-9A-Fa-f]{6}$/.test(payload.maHexKetQua)) { hienLoiTruong('maHexKetQua', 'Mã HEX phải dạng #RRGGBB'); hopLe = false; }
  if (!hopLe) return;

  try {
    await apiPost('/api/mau-thu-nghiem', payload);
    modalExp?.dong();
    formExp.reset();
    expBoPhaMau?.setState({ cheDo: 'don' });
    hexInput.value = '#2B4E88';
    colorPicker.value = '#2B4E88';
    showToast('Đã gửi mẫu thử nghiệm (chờ quản trị duyệt).', 'success');
  } catch (err) {
    if (err.errors) {
      Object.entries(err.errors).forEach(([k, arr]) => hienLoiTruong(k, Array.isArray(arr) ? arr[0] : String(arr)));
    }
    showToast(err.message, 'error');
  }
});

document.getElementById('btn-open-exp')?.addEventListener('click', (e) => modalExp?.mo(e.currentTarget));
document.querySelector('#nb-tt-loi [data-retry]')?.addEventListener('click', taiSoTay);

taiNguyenLieuChoModal();
taiSoTay();
