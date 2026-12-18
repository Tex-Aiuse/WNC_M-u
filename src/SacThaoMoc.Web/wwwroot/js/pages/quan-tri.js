import { apiDelete, apiGet, apiPatch, apiPost, apiPut } from '../shared/api.js';
import { escapeHtml, formatDateVi, mucBenLabel, nhomMauLabel, tenCamMau, tenSoi } from '../shared/color.js';
import { taoModal } from '../shared/modal.js';
import { showToast } from '../shared/toast.js';

const loginBox = document.getElementById('admin-login-box');
const dashboard = document.getElementById('admin-dashboard');
const tabBtns = [...document.querySelectorAll('[data-adm-tab]')];
const modalNl = taoModal(document.getElementById('modal-adm-nl'));
const formNl = document.getElementById('form-adm-nl');

let csrfToken = '';
let nlRows = [];

async function layCsrf() {
  try {
    const res = await apiGet('/api/admin/csrf');
    csrfToken = res?.token || '';
  } catch {
    csrfToken = '';
  }
}

function csrfHeaders() {
  return csrfToken ? { 'X-CSRF-TOKEN': csrfToken } : {};
}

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

async function taiTrangThaiMoHinh() {
  try {
    const moHinh = await apiGet('/api/admin/mo-hinh');
    document.getElementById('adm-model-stats').innerHTML = `
      <div class="card"><span class="stat-card__label">Phiên bản</span><span class="stat-card__value">${escapeHtml(moHinh.phienBan)}</span></div>
      <div class="card"><span class="stat-card__label">Số mẫu huấn luyện</span><span class="stat-card__value">${moHinh.soMau}</span></div>
      <div class="card"><span class="stat-card__label">MAE màu (ΔE)</span><span class="stat-card__value">${moHinh.maeMau ?? '—'}</span></div>
      <div class="card"><span class="stat-card__label">Độ chính xác</span><span class="stat-card__value">${moHinh.doChinhXac != null ? `${Math.round(moHinh.doChinhXac * 100)}%` : '—'}</span></div>
      <div class="card"><span class="stat-card__label">Cập nhật lúc</span><span class="stat-card__value" style="font-size:1.1rem;">${escapeHtml(formatDateVi(moHinh.huanLuyenLuc))}</span></div>`;
    return moHinh;
  } catch (err) {
    showToast(err.message, 'error');
    return null;
  }
}

async function taiDanhSachNguyenLieu() {
  try {
    nlRows = await apiGet('/api/admin/nguyen-lieu');
    document.getElementById('adm-nl-count').textContent = `Tổng ${nlRows.length} nguyên liệu đang hiển thị`;
    document.getElementById('adm-nl-tbody').innerHTML = nlRows.map(nl => `
      <tr>
        <td><span class="swatch-inline" style="background:${escapeHtml(nl.maHexGoc)};"></span><strong>${escapeHtml(nl.ten)}</strong><div class="text-caption mono">${escapeHtml(nl.slug)}</div></td>
        <td><span class="badge badge--${escapeHtml(nl.nhomMau)}">${escapeHtml(nhomMauLabel(nl.nhomMau))}</span></td>
        <td><span class="badge badge--${escapeHtml(nl.mucBen)}">${nl.diemBenCoSo} · ${escapeHtml(mucBenLabel(nl.mucBen))}</span></td>
        <td>${escapeHtml(nl.boPhanDung)}</td>
        <td class="admin-row-actions">
          <button type="button" class="btn btn--secondary btn--sm" data-nl-edit="${escapeHtml(nl.id)}">Sửa</button>
          <button type="button" class="btn btn--danger btn--sm" data-nl-del="${escapeHtml(nl.id)}">Xóa</button>
        </td>
      </tr>`).join('') || '<tr><td colspan="5" class="text-muted">Chưa có nguyên liệu nào.</td></tr>';
  } catch (err) {
    document.getElementById('adm-nl-tbody').innerHTML = `<tr><td colspan="5">${escapeHtml(err.message)}</td></tr>`;
  }
}

async function taiHangDoiMau() {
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

async function taiBangDieuKhien() {
  await layCsrf();
  await Promise.all([taiTrangThaiMoHinh(), taiDanhSachNguyenLieu(), taiHangDoiMau()]);
}

function moModalNl(row = null, trigger = document.activeElement) {
  formNl.querySelectorAll('[data-nl-err]').forEach(el => { el.textContent = ''; });
  document.getElementById('modal-adm-nl-title').textContent = row ? 'Cập nhật nguyên liệu' : 'Thêm nguyên liệu mới';
  document.getElementById('nl-id').value = row?.id || '';
  document.getElementById('nl-slug').value = row?.slug || '';
  document.getElementById('nl-ten').value = row?.ten || '';
  document.getElementById('nl-khoa-hoc').value = row?.tenKhoaHoc || '';
  document.getElementById('nl-nhom').value = row?.nhomMau || 'cham-xanh';
  document.getElementById('nl-bo-phan').value = row?.boPhanDung || 'lá';
  document.getElementById('nl-hex').value = row?.maHexGoc || '#2F4A6D';
  document.getElementById('nl-diem').value = String(row?.diemBenCoSo ?? 70);
  document.getElementById('nl-tom-tat').value = row?.tomTat || '';
  modalNl?.mo(trigger);
}

document.getElementById('adm-add-nl-btn')?.addEventListener('click', (e) => moModalNl(null, e.currentTarget));

document.getElementById('adm-nl-tbody')?.addEventListener('click', async (e) => {
  const editBtn = e.target.closest('[data-nl-edit]');
  if (editBtn) {
    const row = nlRows.find(x => x.id === editBtn.dataset.nlEdit);
    if (row) moModalNl(row, editBtn);
    return;
  }

  const delBtn = e.target.closest('[data-nl-del]');
  if (delBtn) {
    if (!window.confirm('Xác nhận ẩn (xóa mềm) nguyên liệu này?')) return;
    try {
      await apiDelete(`/api/admin/nguyen-lieu/${delBtn.dataset.nlDel}`, { headers: csrfHeaders() });
      showToast('Đã xóa mềm nguyên liệu.', 'success');
      taiDanhSachNguyenLieu();
    } catch (err) {
      showToast(err.message, 'error');
    }
  }
});

formNl?.addEventListener('submit', async (e) => {
  e.preventDefault();
  formNl.querySelectorAll('[data-nl-err]').forEach(el => { el.textContent = ''; });

  const id = document.getElementById('nl-id').value;
  const payload = {
    slug: document.getElementById('nl-slug').value.trim(),
    ten: document.getElementById('nl-ten').value.trim(),
    tenKhoaHoc: document.getElementById('nl-khoa-hoc').value.trim() || null,
    nhomMau: document.getElementById('nl-nhom').value,
    boPhanDung: document.getElementById('nl-bo-phan').value.trim(),
    maHexGoc: document.getElementById('nl-hex').value.trim(),
    diemBenCoSo: Number(document.getElementById('nl-diem').value),
    tomTat: document.getElementById('nl-tom-tat').value.trim(),
  };

  try {
    if (id) {
      await apiPut(`/api/admin/nguyen-lieu/${id}`, payload, { headers: csrfHeaders() });
      showToast('Đã cập nhật nguyên liệu.', 'success');
    } else {
      await apiPost('/api/admin/nguyen-lieu', payload, { headers: csrfHeaders() });
      showToast('Đã thêm nguyên liệu mới.', 'success');
    }
    modalNl?.dong();
    taiDanhSachNguyenLieu();
  } catch (err) {
    if (err.errors) {
      Object.entries(err.errors).forEach(([k, arr]) => {
        const el = formNl.querySelector(`[data-nl-err="${k}"]`);
        if (el) el.textContent = Array.isArray(arr) ? arr[0] : String(arr);
      });
    }
    showToast(err.message, 'error');
  }
});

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
  } catch (err) {
    errEl.textContent = err.message || 'Thông tin đăng nhập không hợp lệ hoặc tài khoản tạm khóa.';
  }
});

document.getElementById('adm-logout-btn')?.addEventListener('click', async () => {
  try { await apiPost('/api/admin/dang-xuat', {}, { headers: csrfHeaders() }); } catch { /* ignore */ }
  dashboard.classList.add('an-tam');
  loginBox.classList.remove('an-tam');
  showToast('Đã đăng xuất.', 'info');
});

document.getElementById('adm-retrain-btn')?.addEventListener('click', async () => {
  try {
    const res = await apiPost('/api/admin/mo-hinh/huan-luyen', {}, { headers: csrfHeaders() });
    showToast(res?.thongBao || 'Đã bắt đầu huấn luyện lại.', 'success');
    window.setTimeout(taiTrangThaiMoHinh, 1500);
  } catch (err) {
    showToast(err.message, 'error');
  }
});

document.getElementById('adm-mau-tbody')?.addEventListener('click', async (e) => {
  const btn = e.target.closest('[data-approve]');
  if (!btn) return;
  try {
    await apiPatch(
      `/api/admin/mau-thu-nghiem/${btn.dataset.approve}`,
      { trangThai: btn.dataset.status },
      { headers: csrfHeaders() });
    showToast(`Đã cập nhật trạng thái: ${btn.dataset.status}.`, 'success');
    btn.closest('tr')?.remove();
  } catch (err) {
    showToast(err.message, 'error');
  }
});

tabBtns.forEach(b => b.addEventListener('click', () => chonTab(b.dataset.admTab)));

async function kiemTraPhienHienTai() {
  try {
    const user = await apiGet('/api/admin/toi');
    if (user) {
      document.getElementById('adm-user-name').textContent = user.hoTen;
      document.getElementById('adm-user-email').textContent = user.email;
      loginBox.classList.add('an-tam');
      dashboard.classList.remove('an-tam');
      taiBangDieuKhien();
    }
  } catch {
    // Chưa đăng nhập → giữ form login
  }
}

kiemTraPhienHienTai();
