// Chuỗi dự phòng: WebGL 3D -> Canvas 2D (cloth.js) -> CSS gradient + reduced-motion (B9)
import { TamVai } from '../cloth.js';

export function hoTroWebGL() {
  try {
    const c = document.createElement('canvas');
    return Boolean(window.WebGLRenderingContext && (c.getContext('webgl2') || c.getContext('webgl')));
  } catch {
    return false;
  }
}

export function uuTienGiamChuyenDong() {
  return Boolean(window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches);
}

export function taoDuPhong2D(container, firstVai = {}, opts = {}) {
  try {
    const inst = TamVai.gan(container, {
      maHex: firstVai.maHex || '#2A4F8A',
      maHexPhai: firstVai.maHexPhai || firstVai.maHex || '#5B7BA8',
      loaiSoi: firstVai.loaiSoi || 'lua',
      anhSang: opts.anhSang || 'ban-ngay',
      gio: (opts.gioThoi ?? 0) > 0.05,
      phai: Boolean(opts.phai),
    });

    return {
      capNhat(idxOrOpts, maybeOpts) {
        const next = typeof idxOrOpts === 'number' ? maybeOpts : idxOrOpts;
        if (next) inst.capNhat(next);
      },
      datGio() {},
      datGioThoi(v) { inst.capNhat({ gio: v > 0.05 }); },
      datPhai(b) { inst.capNhat({ phai: Boolean(b) }); },
      datAnhSang(m) { inst.capNhat({ anhSang: m }); },
      thaRoi() {},
      chup() {
        const c = container.querySelector('canvas');
        return c ? c.toDataURL('image/png') : '';
      },
      on() {},
      huy() { inst.huy(); },
    };
  } catch {
    return {
      capNhat() {},
      datGio() {},
      datGioThoi() {},
      datPhai() {},
      datAnhSang() {},
      thaRoi() {},
      chup() { return ''; },
      on() {},
      huy() {},
    };
  }
}
