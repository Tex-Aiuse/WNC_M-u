// Dựng bề mặt vải, vân dệt procedural, AO giả, ánh xuyên & chuyển màu 320ms (B4 + B7)
import * as THREE from 'three';
import { layThongSoSoi } from './hang-so-soi.js';

const weaveCache = new Map();

function sinhVanDet(loaiSoi) {
  const key = layThongSoSoi(loaiSoi).van;
  if (weaveCache.has(key)) return weaveCache.get(key);

  const size = 128;
  const hCanvas = document.createElement('canvas');
  hCanvas.width = size;
  hCanvas.height = size;
  const hCtx = hCanvas.getContext('2d');

  const rCanvas = document.createElement('canvas');
  rCanvas.width = size;
  rCanvas.height = size;
  const rCtx = rCanvas.getContext('2d');

  const hImg = hCtx.createImageData(size, size);
  const rImg = rCtx.createImageData(size, size);

  const step = key === 'lua' ? 3 : key === 'cotton' ? 4 : key === 'lanh' ? 5 : 7;
  const amp = key === 'lua' ? 22 : key === 'cotton' ? 45 : key === 'lanh' ? 68 : 95;
  const baseRough = key === 'lua' ? 90 : key === 'cotton' ? 200 : key === 'lanh' ? 215 : 240;

  // Sinh height map vân dệt + slub (cho lanh/gai) + micro-wrinkle
  const heightBuf = new Float32Array(size * size);
  for (let y = 0; y < size; y++) {
    const slubY = (key === 'lanh' || key === 'gai') ? Math.sin(y * 0.43) * 0.35 + Math.cos(y * 1.1) * 0.2 : 0;
    for (let x = 0; x < size; x++) {
      const tx = Math.floor(x / step);
      const ty = Math.floor(y / step);
      const over = (tx + ty) % 2 === 0;
      const sx = (x % step) / step;
      const sy = (y % step) / step;
      const threadProfile = over ? Math.sin(sx * Math.PI) : Math.sin(sy * Math.PI);
      const microWrinkle = Math.sin((x + y) * 0.14) * 0.12 + Math.cos((x - y) * 0.09) * 0.08;
      const val = Math.max(0, Math.min(255, 128 + (threadProfile - 0.5 + slubY * 0.3 + microWrinkle) * amp));
      heightBuf[y * size + x] = val;

      const rough = Math.max(40, Math.min(255, baseRough + (0.5 - threadProfile) * 32));
      const p = (y * size + x) * 4;
      rImg.data[p] = rough;
      rImg.data[p + 1] = rough;
      rImg.data[p + 2] = rough;
      rImg.data[p + 3] = 255;
    }
  }

  // Chuyển heightBuf thành Normal Map chuẩn tangent-space
  const strength = key === 'lua' ? 1.1 : key === 'cotton' ? 1.8 : key === 'lanh' ? 2.4 : 3.2;
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const xm = (x - 1 + size) % size;
      const xp = (x + 1) % size;
      const ym = (y - 1 + size) % size;
      const yp = (y + 1) % size;
      const dx = ((heightBuf[y * size + xp] - heightBuf[y * size + xm]) / 255) * strength;
      const dy = ((heightBuf[yp * size + x] - heightBuf[ym * size + x]) / 255) * strength;
      const invLen = 1 / Math.hypot(dx, dy, 1);
      const nx = -dx * invLen;
      const ny = -dy * invLen;
      const nz = invLen;
      const p = (y * size + x) * 4;
      hImg.data[p] = Math.round((nx * 0.5 + 0.5) * 255);
      hImg.data[p + 1] = Math.round((ny * 0.5 + 0.5) * 255);
      hImg.data[p + 2] = Math.round((nz * 0.5 + 0.5) * 255);
      hImg.data[p + 3] = 255;
    }
  }
  hCtx.putImageData(hImg, 0, 0);
  rCtx.putImageData(rImg, 0, 0);

  const normalTex = new THREE.CanvasTexture(hCanvas);
  normalTex.wrapS = THREE.RepeatWrapping;
  normalTex.wrapT = THREE.RepeatWrapping;
  normalTex.repeat.set(10, 12);

  const roughTex = new THREE.CanvasTexture(rCanvas);
  roughTex.wrapS = THREE.RepeatWrapping;
  roughTex.wrapT = THREE.RepeatWrapping;
  roughTex.repeat.set(10, 12);

  const bundle = { normalTex, roughTex };
  weaveCache.set(key, bundle);
  return bundle;
}

function tinhMauPhaiMacDinh(hex) {
  const c = new THREE.Color(hex);
  const hsl = { h: 0, s: 0, l: 0 };
  c.getHSL(hsl);
  c.setHSL(hsl.h, Math.max(0.06, hsl.s * 0.62), Math.min(0.86, hsl.l + 0.14));
  return c;
}

export function taoTamVaiMesh(sim, { maHex = '#2A4F8A', maHexPhai = null, loaiSoi = 'lua', phai = false } = {}) {
  const { cot, hang } = sim;
  const soHat = cot * hang;

  const geo = new THREE.BufferGeometry();
  const positions = new Float32Array(soHat * 3);
  const colors = new Float32Array(soHat * 3);
  const uvs = new Float32Array(soHat * 2);

  for (let r = 0; r < hang; r++) {
    for (let c = 0; c < cot; c++) {
      const i = r * cot + c;
      uvs[i * 2] = c / (cot - 1);
      uvs[i * 2 + 1] = 1 - r / (hang - 1);
      colors[i * 3] = 1;
      colors[i * 3 + 1] = 1;
      colors[i * 3 + 2] = 1;
    }
  }

  const indices = [];
  for (let r = 0; r < hang - 1; r++) {
    for (let c = 0; c < cot - 1; c++) {
      const a = r * cot + c;
      const b = a + 1;
      const d = a + cot;
      const e = d + 1;
      indices.push(a, d, b, b, d, e);
    }
  }

  geo.setAttribute('position', new THREE.BufferAttribute(positions, 3));
  geo.setAttribute('color', new THREE.BufferAttribute(colors, 3));
  geo.setAttribute('uv', new THREE.BufferAttribute(uvs, 2));
  geo.setIndex(indices);

  const mat = new THREE.MeshPhysicalMaterial({
    color: new THREE.Color(maHex),
    vertexColors: true,
    side: THREE.DoubleSide,
    roughness: 0.5,
    metalness: 0.0,
    sheen: 0.5,
    sheenRoughness: 0.45,
    sheenColor: new THREE.Color('#ffffff'),
    normalScale: new THREE.Vector2(0.55, 0.55),
  });

  // Làm mặt sau tối hơn ~12% và thêm backlight nhẹ cho sợi óng (lụa)
  let backlightFactor = 0.25;
  mat.onBeforeCompile = (shader) => {
    shader.uniforms.uBacklight = { value: backlightFactor };
    mat.userData.shader = shader;
    shader.fragmentShader = shader.fragmentShader.replace(
      '#include <dithering_fragment>',
      `
      if (!gl_FrontFacing) {
        gl_FragColor.rgb *= 0.88;
      } else {
        gl_FragColor.rgb += diffuseColor.rgb * (0.06 * uBacklight);
      }
      #include <dithering_fragment>
      `,
    );
    shader.fragmentShader = `uniform float uBacklight;\n` + shader.fragmentShader;
  };

  const mesh = new THREE.Mesh(geo, mat);
  mesh.castShadow = true;
  mesh.receiveShadow = true;

  let mauGoc = new THREE.Color(maHex);
  let mauPhai = maHexPhai ? new THREE.Color(maHexPhai) : tinhMauPhaiMacDinh(maHex);
  let dangPhai = Boolean(phai);
  let mauHienTai = (dangPhai ? mauPhai : mauGoc).clone();
  let mauBatDau = mauHienTai.clone();
  let mauDich = mauHienTai.clone();
  let tweenElapsed = 1;
  const tweenDur = 0.32;

  function apDungSoi(ma) {
    const ts = layThongSoSoi(ma);
    const van = sinhVanDet(ma);
    mat.roughness = ts.roughness;
    mat.sheen = ts.sheen;
    mat.sheenRoughness = ts.ma === 'lua' ? 0.32 : 0.65;
    mat.normalMap = van.normalTex;
    mat.roughnessMap = van.roughnessTex;
    mat.normalScale.set(ts.ma === 'lua' ? 0.38 : 0.75, ts.ma === 'lua' ? 0.38 : 0.75);
    backlightFactor = ts.ma === 'lua' ? 1.0 : ts.ma === 'cotton' ? 0.35 : 0.15;
    if (mat.userData.shader) {
      mat.userData.shader.uniforms.uBacklight.value = backlightFactor;
    }
    mat.needsUpdate = true;
  }

  function datMau({ maHex: hexMoi, maHexPhai: phaiMoi, phai: phaiFlag } = {}) {
    if (hexMoi) {
      mauGoc = new THREE.Color(hexMoi);
      mauPhai = phaiMoi ? new THREE.Color(phaiMoi) : tinhMauPhaiMacDinh(hexMoi);
    } else if (phaiMoi) {
      mauPhai = new THREE.Color(phaiMoi);
    }
    if (typeof phaiFlag === 'boolean') dangPhai = phaiFlag;

    mauBatDau = mauHienTai.clone();
    mauDich = (dangPhai ? mauPhai : mauGoc).clone();
    mat.sheenColor.copy(mauDich).lerp(new THREE.Color('#ffffff'), 0.65);
    tweenElapsed = 0;
  }

  function capNhatHinhHoc(dt) {
    // Chuyển màu mượt 320ms
    if (tweenElapsed < tweenDur) {
      tweenElapsed = Math.min(tweenDur, tweenElapsed + dt);
      const t = tweenElapsed / tweenDur;
      const ease = 1 - Math.pow(1 - t, 3);
      mauHienTai.copy(mauBatDau).lerp(mauDich, ease);
      mat.color.copy(mauHienTai);
    }

    const posAttr = geo.attributes.position;
    posAttr.array.set(sim.pos);
    posAttr.needsUpdate = true;
    geo.computeVertexNormals();

    // AO giả trong nếp gấp dựa trên độ sâu z và độ cong pháp tuyến
    const nrm = geo.attributes.normal.array;
    const colAttr = geo.attributes.color;
    const colArr = colAttr.array;
    for (let i = 0; i < soHat; i++) {
      const z = sim.pos[i * 3 + 2];
      const nz = Math.abs(nrm[i * 3 + 2]);
      const foldShadow = Math.max(0.76, Math.min(1.04, 0.86 + (z + 0.08) * 0.85 + (nz - 0.8) * 0.25));
      colArr[i * 3] = foldShadow;
      colArr[i * 3 + 1] = foldShadow;
      colArr[i * 3 + 2] = foldShadow;
    }
    colAttr.needsUpdate = true;
  }

  apDungSoi(loaiSoi);
  mat.color.copy(mauHienTai);
  capNhatHinhHoc(1);

  return {
    mesh,
    apDungSoi,
    datMau,
    capNhatHinhHoc,
    dispose() {
      geo.dispose();
      mat.dispose();
    },
  };
}
