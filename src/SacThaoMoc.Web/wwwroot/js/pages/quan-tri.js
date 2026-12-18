// TODO(M6): thay stub bằng cookie auth + CRUD + duyệt mẫu + huấn luyện lại thật (T-551..T-554)
import { apiGet, apiPatch, apiPost } from '../shared/api.js';
import { escapeHtml, mucBenLabel, nhomMauLabel, tenCamMau, tenSoi } from '../shared/color.js';
import { showToast } from '../shared/toast.js';

const loginBox = document.getElementById('admin-login-box');
const dashboard = document.getElementById('admin-dashboard');
const tabBtns = [...document.querySelectorAll('[data-adm-tab]')];

function chonTab(tab) {
  tabBtns.forEach(b => {
    const active = b.dataset.admTab === tab;
    b.classList.toggle('is-active', active);
    b.setAttribute('aria-selected', String(active));
  });
  document.getElementById('adm-panel-mo-hinh')?.classList.toggle('an-tam', tab !== 'mo-hinh');
  document.getElementById('adm-panel-du-lieu')?.classList.toggle('an-tam', tab !== 'du-lieu');
  document.getElementById('adm-panel-duyet-mau')?.classList.toggle('an-tam', tab !== 'duyet-mau');
}

async function taiBangDieuKhien() {
  try {
    const moHinh = await apiGet('/api/admin/mo-hinh');
    document.getElementById('adm-model-stats').innerHTML = `
      <div class="card"><span class="stat-card__label">Phiên bản</span><span class="stat-card__value">${escapeHtml(moHinh.phienBan)}</span></div>
      <div class="card"><span class="stat-card__label">Số mẫu huấn luyện</span><span class="stat-card__value">${moHinh.soMau}</span></div>
      <div class="card"><span class="stat-card__label">MAE màu (ΔE)</span><span class="stat-card__value">${moHinh.maeMau ?? '—'}</span></div>
      <div class="card"><span class="stat-card__label">Độ chính xác</span><span class="stat-card__value">${moHinh.doChinhXac != null ? `${Math.round(moHinh.doChinhXac * 100)}%` : '—'}</span></div>`;
  } catch (err) {
    showToast(err.message, 'error');
  }

  try {
    const data = await apiGet('/api/nguyen-lieu?kichThuoc=50');
    const items = data?.items || [];
    document.getElementById('adm-nl-tbody').innerHTML = items.map(nl => `
      <tr>
        <td><span class="swatch-inline" style="background:${escapeHtml(nl.maHexGoc)};"></span><strong>${escapeHtml(nl.ten)}</strong></td>
        <td><span class="badge badge--${escapeHtml(nl.nhomMau)}">${escapeHtml(nhomMauLabel(nl.nhomMau))}</span></td>
        <td><span class="badge badge--${escapeHtml(nl.mucBen)}">${escapeHtml(mucBenLabel(nl.mucBen))}</span></td>
        <td>${nl.soCongThuc ?? 0}</td>
        <td><a class="btn btn--secondary btn--sm" href="/chi-tiet/${encodeURIComponent(nl.slug)}">Xem</a></td>
      </tr>`).join('');
  } catch (err) {
    document.getElementById('adm-nl-tbody').innerHTML = `<tr><td colspan="5">${escapeHtml(err.message)}</td></tr>`;
  }

  try {
    const mau = await apiGet('/api/admin/mau-thu-nghiem?trangThai=cho_duyet');
    document.getElementById('adm-mau-tbody').innerHTML = (mau || []).map(m => `
      <tr>
        <td>${escapeHtml(m.nguyenLieu)}</td>
        <td>${escapeHtml(tenSoi(m.loaiSoi))} · ${escapeHtml(tenCamMau(m.chatCamMau))}</td>
        <td><span class="swatch-inline" style="background:${escapeHtml(m.maHexKetQua)};"></span>${m.diemBen} điểm</td>
        <td class="text-small text-muted">${escapeHtml(m.ghiChu || '')}</td>
        <td class="admin-row-actions">
          <button type="button" class="btn btn--primary btn--sm" data-approve="${escapeHtml(m.id)}" data-status="da_duyet">Duyệt</button>
          <button type="button" class="btn btn--danger btn--sm" data-approve="${escapeHtml(m.id)}" data-status="tu_choi">Từ chối</button>
        </td>
      </tr>`).join('') || '<tr><td colspan="5" class="text-muted">Không có mẫu nào chờ duyệt.</td></tr>';
  } catch (err) {
    document.getElementById('adm-mau-tbody').innerHTML = `<tr><td colspan="5">${escapeHtml(err.message)}</td></tr>`;
  }
}

document.getElementById('admin-login-form')?.addEventListener('submit', async (e) => {
  e.preventDefault();
  const errEl = document.getElementById('adm-login-error');
  errEl.textContent = '';
  try {
    const user = await apiPost('/api/admin/dang-nhap', {
      email: document.getElementById('adm-email').value.trim(),
      matKhau: document.getElementById('adm-pass').value,
    });
    document.getElementById('adm-user-name').textContent = user.hoTen;
    document.getElementById('adm-user-email').textContent = user.email;
    loginBox.classList.add('an-tam');
    dashboard.classList.remove('an-tam');
    taiBangDieuKhien();
  } catch {
    errEl.textContent = 'Thông tin đăng nhập không hợp lệ hoặc tài khoản tạm khóa.';
  }
});

document.getElementById('adm-logout-btn')?.addEventListener('click', async () => {
  try { await apiPost('/api/admin/dang-xuat', {}); } catch { /* ignore */ }
  dashboard.classList.add('an-tam');
  loginBox.classList.remove('an-tam');
  showToast('Đã đăng xuất.', 'info');
});

document.getElementById('adm-retrain-btn')?.addEventListener('click', async () => {
  try {
    const res = await apiPost('/api/admin/mo-hinh/huan-luyen', {});
    showToast(res?.thongBao || 'Đã bắt đầu huấn luyện lại.', 'success');
  } catch (err) {
    showToast(err.message, 'error');
  }
});

document.getElementById('adm-mau-tbody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('[data-approve]');
  if (!btn) return;
  try {
    await apiPatch(`/api/admin/mau-thu-nghiem/${btn.dataset.approve}`, { trangThai: btn.dataset.status });
    showToast(`Đã cập nhật trạng thái: ${btn.dataset.status}.`, 'success');
    btn.closest('tr')?.remove();
  } catch (err) {
    showToast(err.message, 'error');
  }
});

tabBtns.forEach(b => b.addEventListener('click', () => chonTab(b.dataset.admTab)));
