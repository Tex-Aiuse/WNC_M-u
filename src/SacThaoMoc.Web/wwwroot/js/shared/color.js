export function hexToRgb(hex) {
  const clean = String(hex || '#2F4A6D').trim().replace(/^#/, '');
  const full = clean.length === 3
    ? clean.split('').map(c => c + c).join('')
    : clean.padEnd(6, '0').slice(0, 6);
  const num = parseInt(full, 16);
  if (Number.isNaN(num)) return { r: 47, g: 74, b: 109 };
  return { r: (num >> 16) & 255, g: (num >> 8) & 255, b: num & 255 };
}

export function rgbToHex({ r, g, b }) {
  const c = v => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, '0');
  return `#${c(r)}${c(g)}${c(b)}`.toUpperCase();
}

export function rgbToHsl({ r, g, b }) {
  const rn = r / 255, gn = g / 255, bn = b / 255;
  const max = Math.max(rn, gn, bn), min = Math.min(rn, gn, bn);
  const l = (max + min) / 2;
  let h = 0, s = 0;

  if (max !== min) {
    const d = max - min;
    s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
    switch (max) {
      case rn: h = (gn - bn) / d + (gn < bn ? 6 : 0); break;
      case gn: h = (bn - rn) / d + 2; break;
      default: h = (rn - gn) / d + 4; break;
    }
    h *= 60;
  }

  return { h: Math.round(h), s: Math.round(s * 100), l: Math.round(l * 100) };
}

export function hexToHsl(hex) {
  return rgbToHsl(hexToRgb(hex));
}

export function hslToHex({ h, s, l }) {
  const sn = s / 100, ln = l / 100;
  const c = (1 - Math.abs(2 * ln - 1)) * sn;
  const x = c * (1 - Math.abs(((h / 60) % 2) - 1));
  const m = ln - c / 2;
  let r = 0, g = 0, b = 0;
  if (h < 60) [r, g, b] = [c, x, 0];
  else if (h < 120) [r, g, b] = [x, c, 0];
  else if (h < 180) [r, g, b] = [0, c, x];
  else if (h < 240) [r, g, b] = [0, x, c];
  else if (h < 300) [r, g, b] = [x, 0, c];
  else [r, g, b] = [c, 0, x];
  return rgbToHex({ r: (r + m) * 255, g: (g + m) * 255, b: (b + m) * 255 });
}

export const NHOM_MAU_MAP = {
  'cham-xanh': { ten: 'Chàm & Xanh trầm', mau: '#2F4A6D' },
  'vang-nghe': { ten: 'Vàng & Nghệ ấm', mau: '#D9A441' },
  'nau-dat': { ten: 'Nâu đất & Gỗ/Vỏ', mau: '#8B5E3C' },
  'hong-tim': { ten: 'Hồng & Tím thảo mộc', mau: '#B76E79' },
};

export const MUC_BEN_MAP = {
  cao: 'Bền cao',
  vua: 'Bền vừa',
  nhay_cam: 'Nhạy cảm',
};

export const LOAI_SOI_MAP = {
  lua: 'Lụa tơ tằm',
  lanh: 'Vải lanh (Linen)',
  cotton: 'Cotton thô',
  gai: 'Sợi gai truyền thống',
};

export const CHAT_CAM_MAU_MAP = {
  'phen-chua': 'Phèn chua (Alum)',
  'nuoc-tro': 'Nước tro tự nhiên',
  'bun-sat': 'Bùn / Sắt tự nhiên',
  khong: 'Không dùng / Nhuộm mộc',
};

export function nhomMauLabel(ma) {
  return NHOM_MAU_MAP[ma]?.ten || ma || '';
}

export function mucBenLabel(muc) {
  return MUC_BEN_MAP[muc] || muc || '';
}

export function tenSoi(ma) {
  return LOAI_SOI_MAP[ma] || ma || '';
}

export function tenCamMau(ma) {
  return CHAT_CAM_MAU_MAP[ma] || ma || '';
}

export function formatMua(thangs) {
  if (!Array.isArray(thangs) || thangs.length === 0) return 'Quanh năm';
  const sorted = [...thangs].sort((a, b) => a - b);
  return sorted.length <= 4
    ? `T${sorted.join(', T')}`
    : `T${sorted[0]}–T${sorted[sorted.length - 1]} (${sorted.length} tháng)`;
}

export function escapeHtml(str) {
  return String(str ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

export function formatDateVi(iso) {
  if (!iso) return '';
  try {
    return new Date(iso).toLocaleDateString('vi-VN', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
    });
  } catch {
    return String(iso);
  }
}
