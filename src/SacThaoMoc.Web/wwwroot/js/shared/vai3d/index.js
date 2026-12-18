// Giao diện công khai TamVai3D.gan (hợp đồng §3.4, B8 + B9)
import { taoKhungCanhThree } from './scene.js';
import { taoAnhSangVaTuong } from './anh-sang.js';
import { taoMoPhongVai } from './phong-bi.js';
import { taoTamVaiMesh } from './vat-lieu.js';
import { taoThanhTreoDong } from './thanh-treo.js';
import { ganTuongTacVai } from './tuong-tac.js';
import { hoTroWebGL, taoDuPhong2D, uuTienGiamChuyenDong } from './fallback.js';

function xacDinhChatLuong(yeuCau) {
  if (yeuCau === 'cao' || yeuCau === 'thap') return yeuCau;
  const isMobile = window.matchMedia && window.matchMedia('(max-width: 768px)').matches;
  const lowCores = (navigator.hardwareConcurrency || 4) <= 2;
  return (isMobile || lowCores) ? 'thap' : 'cao';
}

export const TamVai3D = {
  async gan(container, options = {}) {
    if (!container) return null;

    const vaiList = Array.isArray(options.vai) && options.vai.length > 0
      ? options.vai.slice(0, 2)
      : [{ maHex: options.maHex || '#2A4F8A', maHexPhai: options.maHexPhai || null, loaiSoi: options.loaiSoi || 'lua' }];

    if (!hoTroWebGL()) {
      return taoDuPhong2D(container, vaiList[0], options);
    }

    const listeners = { fps: [], 'chat-luong': [] };
    const emit = (ev, val) => (listeners[ev] || []).forEach(fn => { try { fn(val); } catch {} });

    let chatLuong = xacDinhChatLuong(options.chatLuong || 'tu-dong');
    let gioThoi = Number.isFinite(options.gioThoi) ? options.gioThoi : 0.25;
    let phai = Boolean(options.phai);
    let destroyed = false;
    let fallbackInstance = null;

    const soTam = vaiList.length;
    const cot = chatLuong === 'cao' ? (soTam > 1 ? 36 : 44) : 28;
    const hang = chatLuong === 'cao' ? (soTam > 1 ? 26 : 30) : 20;

    const TUONG_Z = -0.32;
    const VAI_Z = -0.05;
    const ROD_Y = 1.24;

    const ctx = taoKhungCanhThree(container, { soTamVai: soTam });
    const env = taoAnhSangVaTuong(ctx.scene, {
      tuongZ: TUONG_Z,
      bongLa: options.bongLa !== false,
      anhSang: options.anhSang || 'ban-ngay',
      gio: Number.isFinite(options.gio) ? options.gio : 0.35,
    });

    const thanhTreo = taoThanhTreoDong({
      chieuRong: soTam > 1 ? 3.25 : 2.15,
      viTriY: ROD_Y,
      viTriZ: VAI_Z,
      tuongZ: TUONG_Z,
    });
    ctx.scene.add(thanhTreo.group);

    const clothWidth = soTam > 1 ? 1.22 : 1.56;
    const clothHeight = soTam > 1 ? 1.85 : 1.98;
    const gap = soTam > 1 ? 0.24 : 0;

    const danhSachVai = vaiList.map((cfg, idx) => {
      const tamX = soTam === 1 ? 0 : (idx === 0 ? -(clothWidth / 2 + gap / 2) : (clothWidth / 2 + gap / 2));
      const sim = taoMoPhongVai({
        chieuRong: clothWidth,
        chieuCao: clothHeight,
        tamX,
        viTriYTop: ROD_Y - 0.06,
        viTriZ: VAI_Z,
        tuongZ: TUONG_Z,
        cot,
        hang,
        loaiSoi: cfg.loaiSoi || 'lua',
        soMoc: soTam > 1 ? 5 : 6,
      });
      const visual = taoTamVaiMesh(sim, {
        maHex: cfg.maHex || '#2A4F8A',
        maHexPhai: cfg.maHexPhai || null,
        loaiSoi: cfg.loaiSoi || 'lua',
        phai,
      });
      ctx.scene.add(visual.mesh);
      return { sim, visual, mesh: visual.mesh };
    });

    const capNhatToanBoMoc = () => {
      const pins = danhSachVai.flatMap(v => v.sim.layViTriGhim());
      thanhTreo.capNhatMoc(pins);
    };
    capNhatToanBoMoc();

    const tuongTac = ganTuongTacVai({
      canvas: ctx.canvas,
      container,
      camera: ctx.camera,
      danhSachVai,
    });

    // Tạm dừng khi tab ẩn hoặc canvas cuộn ra ngoài màn hình
    let isVisible = true;
    let isInViewport = true;
    const io = new IntersectionObserver((entries) => {
      isInViewport = entries.some(e => e.isIntersecting);
    }, { threshold: 0.05 });
    io.observe(container);

    const onVisChange = () => { isVisible = !document.hidden; };
    document.addEventListener('visibilitychange', onVisChange);

    // Xử lý mất WebGL context -> chuyển ngay sang Canvas 2D
    const onContextLost = (e) => {
      e.preventDefault();
      if (destroyed) return;
      huyThree();
      fallbackInstance = taoDuPhong2D(container, vaiList[0], options);
    };
    ctx.canvas.addEventListener('webglcontextlost', onContextLost);

    const giamChuyenDong = uuTienGiamChuyenDong();
    let rafId = 0;
    let lastTime = performance.now();
    let accumulator = 0;
    let frameCounter = 0;
    let fpsWindowStart = lastTime;
    let lowFpsStreak = 0;

    function tick(now) {
      if (destroyed || fallbackInstance) return;
      rafId = window.requestAnimationFrame(tick);

      if (!isVisible || !isInViewport) {
        lastTime = now;
        return;
      }

      const dt = Math.min(0.05, Math.max(0.001, (now - lastTime) / 1000));
      lastTime = now;

      // Fixed timestep 1/60s, tối đa 2 bước mỗi khung
      accumulator += dt;
      let steps = 0;
      const FIXED_DT = 1 / 60;
      while (accumulator >= FIXED_DT && steps < 2) {
        danhSachVai.forEach(v => v.sim.buoc(FIXED_DT, gioThoi));
        accumulator -= FIXED_DT;
        steps++;
      }

      if (steps > 0) {
        danhSachVai.forEach(v => v.visual.capNhatHinhHoc(dt));
        env.buoc(dt, gioThoi);
      }

      tuongTac.buocConTro();
      ctx.renderer.render(ctx.scene, ctx.camera);

      // Giám sát FPS & tự hạ chất lượng khi tụt lâu
      frameCounter++;
      if (now - fpsWindowStart >= 1000) {
        const fps = Math.round((frameCounter * 1000) / (now - fpsWindowStart));
        emit('fps', fps);
        if (fps < 26 && chatLuong === 'cao') {
          lowFpsStreak++;
          if (lowFpsStreak >= 3) {
            chatLuong = 'thap';
            ctx.renderer.setPixelRatio(1);
            ctx.renderer.shadowMap.enabled = false;
            emit('chat-luong', 'thap');
          }
        } else {
          lowFpsStreak = 0;
        }
        frameCounter = 0;
        fpsWindowStart = now;
      }
    }

    if (giamChuyenDong) {
      // Reduced motion: chỉ vẽ tư thế rủ tĩnh 1 lần
      ctx.renderer.render(ctx.scene, ctx.camera);
    } else {
      rafId = window.requestAnimationFrame(tick);
    }

    function renderStaticIfNeeded() {
      if (giamChuyenDong && !destroyed && !fallbackInstance) {
        danhSachVai.forEach(v => v.visual.capNhatHinhHoc(1));
        ctx.renderer.render(ctx.scene, ctx.camera);
      }
    }

    function huyThree() {
      if (rafId) window.cancelAnimationFrame(rafId);
      io.disconnect();
      document.removeEventListener('visibilitychange', onVisChange);
      ctx.canvas.removeEventListener('webglcontextlost', onContextLost);
      tuongTac.huy();
      danhSachVai.forEach(v => v.visual.dispose());
      thanhTreo.dispose();
      env.dispose();
      ctx.dispose();
    }

    return {
      capNhat(idxOrOpts, maybeOpts) {
        if (fallbackInstance) return fallbackInstance.capNhat(idxOrOpts, maybeOpts);
        const idx = typeof idxOrOpts === 'number' ? idxOrOpts : 0;
        const next = typeof idxOrOpts === 'number' ? (maybeOpts || {}) : (idxOrOpts || {});
        const target = danhSachVai[idx];
        if (!target) return;

        if (next.loaiSoi) {
          target.sim.datLoaiSoi(next.loaiSoi);
          target.visual.apDungSoi(next.loaiSoi);
        }
        if (next.maHex || next.maHexPhai || typeof next.phai === 'boolean') {
          if (typeof next.phai === 'boolean') phai = next.phai;
          target.visual.datMau({ maHex: next.maHex, maHexPhai: next.maHexPhai, phai });
        }
        if (next.anhSang) env.datAnhSang(next.anhSang);
        if (typeof next.gio === 'number') env.datGio(next.gio);
        else if (typeof next.gio === 'boolean') gioThoi = next.gio ? 0.42 : 0.08;
        if (typeof next.gioThoi === 'number') gioThoi = Math.max(0, Math.min(1, next.gioThoi));
        renderStaticIfNeeded();
      },
      datGio(v) {
        if (fallbackInstance) return fallbackInstance.datGio(v);
        env.datGio(v);
        renderStaticIfNeeded();
      },
      datGioThoi(v) {
        if (fallbackInstance) return fallbackInstance.datGioThoi(v);
        gioThoi = Math.max(0, Math.min(1, Number(v) || 0));
      },
      datPhai(b) {
        if (fallbackInstance) return fallbackInstance.datPhai(b);
        phai = Boolean(b);
        danhSachVai.forEach(v => v.visual.datMau({ phai }));
        renderStaticIfNeeded();
      },
      datAnhSang(mode) {
        if (fallbackInstance) return fallbackInstance.datAnhSang(mode);
        env.datAnhSang(mode);
        renderStaticIfNeeded();
      },
      thaRoi() {
        if (fallbackInstance) return fallbackInstance.thaRoi();
        danhSachVai.forEach(v => v.sim.thaRoi());
      },
      chup() {
        if (fallbackInstance) return fallbackInstance.chup();
        ctx.renderer.render(ctx.scene, ctx.camera);
        return ctx.canvas.toDataURL('image/png');
      },
      on(ev, fn) {
        if (listeners[ev] && typeof fn === 'function') listeners[ev].push(fn);
      },
      huy() {
        if (destroyed) return;
        destroyed = true;
        if (fallbackInstance) {
          fallbackInstance.huy();
          fallbackInstance = null;
        } else {
          huyThree();
        }
      },
    };
  },
};
