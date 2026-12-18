import { apiGet } from '../shared/api.js';
import { TamVai } from '../shared/cloth.js';
import { escapeHtml, formatMua, mucBenLabel, nhomMauLabel, tenCamMau, tenSoi } from '../shared/color.js';

const root = document.getElementById('detail-root');
const slug = root?.dataset.slug || '';
const content = document.getElementById('detail-content');
const tabBtns = [...document.querySelectorAll('.tab-btn[data-tab]')];
const lightBtns = [...document.querySelectorAll('[data-light]')];

let vai = null;
let loadedMatrix = false;
let loadedOrigin = false;
let currentTaxonId = null;

function datTrangThai(mode, msg = '') {
  document.getElementById('detail-tt-loading')?.classList.toggle('an-tam', mode !== 'loading');
  document.getElementById('detail-tt-rong')?.classList.toggle('an-tam', mode !== 'rong');
  const loi = document.getElementById('detail-tt-loi');
  loi?.classList.toggle('an-tam', mode !== 'loi');
  if (mode === 'loi' && loi) {
    const p = loi.querySelector('[data-loi-text]');
    if (p) p.textContent = msg;
  }
}

function chonTab(tab) {
  const valid = ['quy-trinh', 'sac-do', 'nguon-goc'].includes(tab) ? tab : 'quy-trinh';
  tabBtns.forEach(b => {
    const active = b.dataset.tab === valid;
    b.classList.toggle('is-active', active);
    b.setAttribute('aria-selected', String(active));
  });
  document.getElementById('tab-quy-trinh')?.classList.toggle('an-tam', valid !== 'quy-trinh');
  document.getElementById('tab-sac-do')?.classList.toggle('an-tam', valid !== 'sac-do');
  document.getElementById('tab-nguon-goc')?.classList.toggle('an-tam', valid !== 'nguon-goc');
  window.history.replaceState(null, '', `#${valid}`);

  if (valid === 'sac-do' && !loadedMatrix) taiMaTran();
  if (valid === 'nguon-goc' && !loadedOrigin) taiNguonGoc();
}

async function taiMaTran() {
  const grid = document.getElementById('matrix-grid');
  grid.innerHTML = '<p class="text-small text-muted">Đang tải ma trận sắc độ…</p>';
  try {
    const data = await apiGet(`/api/nguyen-lieu/${encodeURIComponent(slug)}/mau-theo-soi`);
    const rows = data?.maTran || [];
    loadedMatrix = true;
    if (rows.length === 0) {
      grid.innerHTML = '<p class="text-small text-muted">Chưa có mẫu thử nghiệm nào cho nguyên liệu này.</p>';
      return;
    }
    grid.innerHTML = rows.map(r => `
      <button type="button" class="matrix-cell" data-hex="${escapeHtml(r.maHex)}" data-soi="${escapeHtml(r.loaiSoi)}">
        <span class="matrix-cell__swatch" style="background:${escapeHtml(r.maHex)};"></span>
        <strong>${escapeHtml(tenSoi(r.loaiSoi))} · ${escapeHtml(tenCamMau(r.chatCamMau))}</strong>
        <span class="text-caption">${escapeHtml(r.tenSacDo)} · ${escapeHtml(r.maHex)}</span>
        <span class="the-nguyen-lieu__meta">
          <span class="badge badge--${escapeHtml(r.mucBen)}">${r.diemBen} điểm</span>
          <span>${r.soMauThat > 0 ? `${r.soMauThat} mẫu thật` : 'Dữ liệu tổng hợp'}</span>
        </span>
      </button>`).join('');

    grid.querySelectorAll('.matrix-cell').forEach(cell => {
      cell.addEventListener('click', async () => {
        grid.querySelectorAll('.matrix-cell').forEach(c => c.classList.remove('is-active'));
        cell.classList.add('is-active');
        const hex = cell.dataset.hex;
        vai?.capNhat({ maHex: hex, loaiSoi: cell.dataset.soi });
        const box = document.getElementById('color-api-card');
        box.classList.remove('an-tam');
        try {
          const info = await apiGet(`/api/ngoai/mau/${encodeURIComponent(hex.replace('#', ''))}`);
          box.innerHTML = `
            <strong>${escapeHtml(info.tenSacDo)}</strong>
            <span class="badge badge--neutral" style="margin-left:8px;">${info.laDuPhong ? 'Dự phòng' : info.nguon}</span>
            <div class="text-caption mono" style="margin-top:4px;">
              ${escapeHtml(info.hex)} · RGB(${info.rgb.r}, ${info.rgb.g}, ${info.rgb.b}) · HSL(${info.hsl.h}°, ${info.hsl.s}%, ${info.hsl.l}%)
            </div>`;
        } catch {
          box.textContent = `Mã màu: ${hex}`;
        }
      });
    });
  } catch (err) {
    grid.innerHTML = `<p class="text-small" style="color:var(--canh-bao);">${escapeHtml(err.message)}</p>`;
  }
}

async function taiNguonGoc() {
  const box = document.getElementById('origin-box');
  if (!currentTaxonId) {
    loadedOrigin = true;
    box.innerHTML = '<p class="text-small text-muted" style="margin:0;">Loài thực vật này chưa có mã taxon trên iNaturalist.</p>';
    return;
  }
  try {
    const info = await apiGet(`/api/ngoai/thuc-vat/${currentTaxonId}`);
    loadedOrigin = true;
    const imgHtml = info.anhUrl
      ? `<img class="origin-card__img fx-mask-reveal" data-fx="mask-reveal" src="${escapeHtml(info.anhUrl)}" alt="${escapeHtml(info.tenKhoaHoc)}" />`
      : `<div class="origin-card__img" style="display:flex;align-items:center;justify-content:center;color:var(--muc-nhat);font-size:0.85rem;">Không có ảnh ngoại tuyến</div>`;
    box.innerHTML = `
      <div class="origin-card">
        ${imgHtml}
        <div>
          <span class="badge badge--neutral" style="margin-bottom:8px;">${info.laDuPhong ? 'Dữ liệu dự phòng' : 'Nguồn: iNaturalist'}</span>
          <h3 style="margin-bottom:4px;">${escapeHtml(info.tenPhoBien || info.tenKhoaHoc)}</h3>
          <p class="detail-sci">${escapeHtml(info.tenKhoaHoc)}</p>
          <p class="text-small text-muted" style="margin-bottom:0;">${info.gioiThieu || 'Chưa có mô tả chi tiết.'}</p>
        </div>
      </div>`;
    window.FX?.quet(box);
  } catch (err) {
    box.innerHTML = `<p class="text-small" style="color:var(--canh-bao);margin:0;">${escapeHtml(err.message)}</p>`;
  }
}

async function taiChiTiet() {
  if (!slug) {
    datTrangThai('rong');
    return;
  }
  content.classList.add('an-tam');
  datTrangThai('loading');

  try {
    const nl = await apiGet(`/api/nguyen-lieu/${encodeURIComponent(slug)}`);
    document.title = `${nl.ten} – Sắc Thảo Mộc`;
    document.getElementById('detail-crumb').textContent = nl.ten;
    document.getElementById('detail-ten').textContent = nl.ten;
    document.getElementById('detail-sci').textContent = nl.tenKhoaHoc || '';
    document.getElementById('detail-tom-tat').textContent = nl.tomTat;
    document.getElementById('detail-bo-phan').textContent = nl.boPhanDung;
    document.getElementById('detail-vung').textContent = nl.vungMien || '—';
    document.getElementById('detail-mua').textContent = formatMua(nl.thangThuHai);

    const nhomBadge = document.getElementById('detail-nhom-badge');
    nhomBadge.className = `badge badge--${nl.nhomMau}`;
    nhomBadge.textContent = nhomMauLabel(nl.nhomMau);
    window.FX?.datNen(nl.nhomMau || '');

    const benBadge = document.getElementById('detail-ben-badge');
    benBadge.className = `badge badge--${nl.mucBen}`;
    benBadge.textContent = `${mucBenLabel(nl.mucBen)} (${nl.diemBenCoSo})`;

    document.getElementById('detail-cau-chuyen').textContent = nl.cauChuyen || '';
    document.getElementById('detail-sac-do').textContent = nl.dacDiemSacDo ? `Sắc độ: ${nl.dacDiemSacDo}` : '';
    document.getElementById('detail-be-mat').textContent = nl.camGiacBeMat ? `Cảm giác bề mặt: ${nl.camGiacBeMat}` : '';
    document.getElementById('detail-cham-soc').textContent = nl.luuYChamSoc ? `Lưu ý chăm sóc: ${nl.luuYChamSoc}` : '';

    const qt = nl.quyTrinh || {};
    document.getElementById('qt-ty-le').textContent = qt.tyLeTrenKg || '—';
    document.getElementById('qt-nhiet-do').textContent = qt.khoangNhietDo || '—';
    document.getElementById('qt-cam-mau').textContent = tenCamMau(qt.chatCamMauMacDinh) || '—';
    document.getElementById('qt-ngam-nhung').textContent = `${qt.gioNgam ?? 6} giờ · ${qt.soLanNhung ?? 3} lần nhúng`;
    document.getElementById('qt-ghi-chu').textContent = qt.ghiChuCamMau || '';

    const predictParams = new URLSearchParams({
      nl: nl.slug,
      cm: qt.chatCamMauMacDinh || 'phen-chua',
      ngam: String(qt.gioNgam ?? 6),
      nhung: String(qt.soLanNhung ?? 3),
    });
    document.getElementById('btn-go-predict').href = `/du-doan-len-mau?${predictParams.toString()}`;
    document.getElementById('btn-go-compare').href = `/so-sanh?nl=${encodeURIComponent(nl.slug)}`;

    currentTaxonId = nl.inaturalistTaxonId || null;

    content.classList.remove('an-tam');
    datTrangThai('ok');

    vai = TamVai.gan(document.getElementById('detail-cloth'), {
      maHex: nl.maHexGoc,
      loaiSoi: 'lua',
      anhSang: 'ban-ngay',
    });

    const hashTab = (window.location.hash || '#quy-trinh').replace('#', '');
    chonTab(hashTab);
  } catch (err) {
    if (err.status === 404) datTrangThai('rong');
    else datTrangThai('loi', err.message);
  }
}

tabBtns.forEach(b => b.addEventListener('click', () => chonTab(b.dataset.tab)));

lightBtns.forEach(btn => {
  btn.addEventListener('click', () => {
    lightBtns.forEach(b => b.classList.toggle('is-active', b === btn));
    vai?.capNhat({ anhSang: btn.dataset.light });
  });
});

document.querySelector('#detail-tt-loi [data-retry]')?.addEventListener('click', taiChiTiet);
taiChiTiet();
