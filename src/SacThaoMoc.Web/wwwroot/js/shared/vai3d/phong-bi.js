// Lõi mô phỏng vật lý vải Verlet mass-spring (B3)
import { layThongSoSoi } from './hang-so-soi.js';

function nhieuGio(x, y, t) {
  return (
    Math.sin(t * 1.4 + x * 1.9 + y * 0.8) * 0.55 +
    Math.cos(t * 2.3 - x * 1.1 + y * 1.5) * 0.30 +
    Math.sin(t * 3.7 + x * 2.8) * 0.15
  );
}

export function taoMoPhongVai({
  chieuRong = 1.65,
  chieuCao = 2.05,
  tamX = 0,
  viTriYTop = 1.18,
  viTriZ = -0.05,
  tuongZ = -0.32,
  cot = 44,
  hang = 30,
  loaiSoi = 'lua',
  soMoc = 6,
} = {}) {
  let thongSo = layThongSoSoi(loaiSoi);
  const soHat = cot * hang;
  const pos = new Float32Array(soHat * 3);
  const prev = new Float32Array(soHat * 3);
  const pinned = new Uint8Array(soHat);
  const restPos = new Float32Array(soHat * 3);

  const dx = chieuRong / (cot - 1);
  const dy = chieuCao / (hang - 1);

  // Các cột được ghim vào vòng treo trên thanh đồng
  const cotGhim = [];
  for (let i = 0; i < soMoc; i++) {
    const c = Math.round((i * (cot - 1)) / Math.max(1, soMoc - 1));
    if (!cotGhim.includes(c)) cotGhim.push(c);
  }

  for (let r = 0; r < hang; r++) {
    for (let c = 0; c < cot; c++) {
      const idx = r * cot + c;
      const x = tamX - chieuRong / 2 + c * dx;
      const y = viTriYTop - r * dy;
      // Tạo nếp rủ nhẹ ban đầu theo sóng sin để vải vào form tự nhiên ngay từ frame đầu
      const waveZ = viTriZ + Math.sin(c * 0.55) * 0.025 * (r / hang);
      pos[idx * 3] = x;
      pos[idx * 3 + 1] = y;
      pos[idx * 3 + 2] = waveZ;
      prev[idx * 3] = x;
      prev[idx * 3 + 1] = y;
      prev[idx * 3 + 2] = waveZ;
      restPos[idx * 3] = x;
      restPos[idx * 3 + 1] = y;
      restPos[idx * 3 + 2] = viTriZ;

      if (r === 0 && cotGhim.includes(c)) {
        pinned[idx] = 1;
      }
    }
  }

  // Danh sách ràng buộc: [a, b, restLen, type(0=struct, 1=shear, 2=bend)]
  const constraints = [];
  const addC = (a, b, type) => {
    const ax = restPos[a * 3], ay = restPos[a * 3 + 1], az = restPos[a * 3 + 2];
    const bx = restPos[b * 3], by = restPos[b * 3 + 1], bz = restPos[b * 3 + 2];
    const dist = Math.hypot(bx - ax, by - ay, bz - az);
    constraints.push(a, b, dist, type);
  };

  for (let r = 0; r < hang; r++) {
    for (let c = 0; c < cot; c++) {
      const idx = r * cot + c;
      if (c + 1 < cot) addC(idx, idx + 1, 0);
      if (r + 1 < hang) addC(idx, idx + cot, 0);
      if (c + 1 < cot && r + 1 < hang) {
        addC(idx, idx + cot + 1, 1);
        addC(idx + 1, idx + cot, 1);
      }
      if (c + 2 < cot) addC(idx, idx + 2, 2);
      if (r + 2 < hang) addC(idx, idx + cot * 2, 2);
    }
  }

  let dragIdx = -1;
  let dragTarget = [0, 0, 0];
  let gustStrength = 0;
  let thoiGian = 0;

  function datLoaiSoi(ma) {
    thongSo = layThongSoSoi(ma);
  }

  function datGioBat(v) {
    gustStrength = Math.max(gustStrength, v);
  }

  function batDauKeo(wx, wy, wz) {
    let best = -1;
    let bestD2 = 0.28 * 0.28;
    for (let i = 0; i < soHat; i++) {
      if (pinned[i]) continue;
      const px = pos[i * 3] - wx;
      const py = pos[i * 3 + 1] - wy;
      const pz = pos[i * 3 + 2] - wz;
      const d2 = px * px + py * py + pz * pz;
      if (d2 < bestD2) {
        bestD2 = d2;
        best = i;
      }
    }
    dragIdx = best;
    dragTarget = [wx, wy, Math.max(tuongZ + 0.06, wz)];
    return dragIdx >= 0;
  }

  function keoDen(wx, wy, wz) {
    if (dragIdx < 0) return;
    dragTarget[0] = wx;
    dragTarget[1] = wy;
    dragTarget[2] = Math.max(tuongZ + 0.06, Math.min(0.65, wz));
  }

  function thaKeo() {
    dragIdx = -1;
  }

  function thaRoi() {
    dragIdx = -1;
    gustStrength = 0.65;
    for (let i = 0; i < soHat; i++) {
      if (pinned[i]) continue;
      prev[i * 3 + 2] = pos[i * 3 + 2] - 0.008;
    }
  }

  function buoc(dt, gioThoi = 0.25) {
    thoiGian += dt;
    gustStrength *= 0.94;
    const cuongDoGio = Math.min(1.4, gioThoi + gustStrength);
    const giamChan = thongSo.giamChan;
    const gravity = -9.6 * (0.72 + thongSo.khoiLuong * 0.28);
    const dt2 = dt * dt;

    for (let i = 0; i < soHat; i++) {
      if (pinned[i]) continue;
      const i3 = i * 3;
      const x = pos[i3], y = pos[i3 + 1], z = pos[i3 + 2];
      const vx = (x - prev[i3]) * giamChan;
      const vy = (y - prev[i3 + 1]) * giamChan;
      const vz = (z - prev[i3 + 2]) * giamChan;

      prev[i3] = x;
      prev[i3 + 1] = y;
      prev[i3 + 2] = z;

      let ax = 0;
      let ay = gravity;
      let az = 0;

      if (cuongDoGio > 0.005) {
        const w = nhieuGio(x, y, thoiGian);
        const windAmp = (2.1 + cuongDoGio * 5.2) / Math.max(0.65, thongSo.khoiLuong);
        ax += (0.55 + w * 0.5) * windAmp * cuongDoGio;
        az += (0.45 + w * 0.85) * windAmp * cuongDoGio;
        ay += Math.abs(w) * 0.6 * windAmp * cuongDoGio;
      }

      pos[i3] = x + vx + ax * dt2;
      pos[i3 + 1] = y + vy + ay * dt2;
      pos[i3 + 2] = z + vz + az * dt2;
    }

    const bendStiff = 0.12 + thongSo.doCung * 0.68;
    const iterations = 6;
    for (let it = 0; it < iterations; it++) {
      // Kéo mềm hạt đang giữ chuột
      if (dragIdx >= 0 && !pinned[dragIdx]) {
        const d3 = dragIdx * 3;
        pos[d3] += (dragTarget[0] - pos[d3]) * 0.45;
        pos[d3 + 1] += (dragTarget[1] - pos[d3 + 1]) * 0.45;
        pos[d3 + 2] += (dragTarget[2] - pos[d3 + 2]) * 0.45;
      }

      for (let k = 0; k < constraints.length; k += 4) {
        const a = constraints[k];
        const b = constraints[k + 1];
        const rest = constraints[k + 2];
        const type = constraints[k + 3];

        const a3 = a * 3, b3 = b * 3;
        const dxC = pos[b3] - pos[a3];
        const dyC = pos[b3 + 1] - pos[a3 + 1];
        const dzC = pos[b3 + 2] - pos[a3 + 2];
        const dist = Math.hypot(dxC, dyC, dzC) || 1e-6;
        const diff = (dist - rest) / dist;

        const stiff = type === 2 ? bendStiff : type === 1 ? 0.65 : 1.0;
        const corr = diff * stiff;

        const pinA = pinned[a];
        const pinB = pinned[b];
        if (pinA && pinB) continue;
        if (pinA) {
          pos[b3] -= dxC * corr;
          pos[b3 + 1] -= dyC * corr;
          pos[b3 + 2] -= dzC * corr;
        } else if (pinB) {
          pos[a3] += dxC * corr;
          pos[a3 + 1] += dyC * corr;
          pos[a3 + 2] += dzC * corr;
        } else {
          const half = corr * 0.5;
          pos[a3] += dxC * half;
          pos[a3 + 1] += dyC * half;
          pos[a3 + 2] += dzC * half;
          pos[b3] -= dxC * half;
          pos[b3 + 1] -= dyC * half;
          pos[b3 + 2] -= dzC * half;
        }
      }

      // Va chạm mặt phẳng tường
      const minZ = tuongZ + 0.03;
      for (let i = 0; i < soHat; i++) {
        if (pos[i * 3 + 2] < minZ) {
          pos[i * 3 + 2] = minZ;
        }
      }
    }
  }

  function layViTriGhim() {
    return cotGhim.map(c => ({
      x: pos[c * 3],
      y: pos[c * 3 + 1],
      z: pos[c * 3 + 2],
    }));
  }

  // Khởi tạo vài bước tĩnh để vải rủ sẵn đẹp ngay khi mở trang
  for (let i = 0; i < 22; i++) buoc(1 / 60, 0.08);

  return {
    cot,
    hang,
    pos,
    buoc,
    datLoaiSoi,
    datGioBat,
    batDauKeo,
    keoDen,
    thaKeo,
    thaRoi,
    layViTriGhim,
  };
}
