// Thông số vật lý & chất liệu theo từng loại sợi (§3.3)
export const THONG_SO_SOI = {
  lua: {
    ma: 'lua',
    ten: 'Lụa tơ tằm',
    khoiLuong: 0.6,
    doCung: 0.15,
    giamChan: 0.985,
    roughness: 0.35,
    sheen: 1.0,
    van: 'lua',
  },
  cotton: {
    ma: 'cotton',
    ten: 'Cotton thô',
    khoiLuong: 1.0,
    doCung: 0.40,
    giamChan: 0.975,
    roughness: 0.80,
    sheen: 0.10,
    van: 'cotton',
  },
  lanh: {
    ma: 'lanh',
    ten: 'Vải lanh (Linen)',
    khoiLuong: 1.0,
    doCung: 0.55,
    giamChan: 0.970,
    roughness: 0.85,
    sheen: 0.15,
    van: 'lanh',
  },
  gai: {
    ma: 'gai',
    ten: 'Sợi gai truyền thống',
    khoiLuong: 1.4,
    doCung: 0.75,
    giamChan: 0.960,
    roughness: 0.95,
    sheen: 0.0,
    van: 'gai',
  },
};

export function layThongSoSoi(loaiSoi) {
  return THONG_SO_SOI[loaiSoi] || THONG_SO_SOI.cotton;
}
