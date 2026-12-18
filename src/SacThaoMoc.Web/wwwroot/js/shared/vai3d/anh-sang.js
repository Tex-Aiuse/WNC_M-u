// Tường trát ấm, ánh sáng theo giờ/môi trường, bóng đổ vải -> tường & bóng lá SpotLight.map (B1 + B6)
import * as THREE from 'three';

function taoTextureTuongTrat() {
  const size = 256;
  const c = document.createElement('canvas');
  c.width = size;
  c.height = size;
  const ctx = c.getContext('2d');

  ctx.fillStyle = '#efe6d5';
  ctx.fillRect(0, 0, size, size);

  // Vệt trát vữa ấm và hạt nhỏ tự nhiên
  for (let i = 0; i < 1600; i++) {
    const x = Math.random() * size;
    const y = Math.random() * size;
    const r = 0.6 + Math.random() * 1.8;
    const v = 225 + Math.floor((Math.random() - 0.5) * 24);
    ctx.fillStyle = `rgba(${v}, ${v - 10}, ${v - 25}, 0.18)`;
    ctx.beginPath();
    ctx.arc(x, y, r, 0, Math.PI * 2);
    ctx.fill();
  }

  for (let i = 0; i < 24; i++) {
    const g = ctx.createRadialGradient(
      Math.random() * size, Math.random() * size, 4,
      Math.random() * size, Math.random() * size, 55,
    );
    g.addColorStop(0, 'rgba(214, 198, 174, 0.12)');
    g.addColorStop(1, 'rgba(214, 198, 174, 0)');
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, size, size);
  }

  const tex = new THREE.CanvasTexture(c);
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.repeat.set(3, 2);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

function taoMapBongLa() {
  const size = 256;
  const c = document.createElement('canvas');
  c.width = size;
  c.height = size;
  const ctx = c.getContext('2d');

  ctx.fillStyle = '#ffffff';
  ctx.fillRect(0, 0, size, size);

  // Vẽ cành lá tối màu trên nền trắng để SpotLight.map chiếu bóng lá mềm lên tường
  ctx.save();
  ctx.filter = 'blur(3.5px)';
  ctx.fillStyle = 'rgba(42, 36, 28, 0.72)';

  const veLa = (cx, cy, rx, ry, angle) => {
    ctx.save();
    ctx.translate(cx, cy);
    ctx.rotate(angle);
    ctx.beginPath();
    ctx.ellipse(0, 0, rx, ry, 0, 0, Math.PI * 2);
    ctx.fill();
    ctx.restore();
  };

  veLa(62, 68, 42, 14, -0.5);
  veLa(112, 46, 48, 15, -0.2);
  veLa(168, 62, 44, 14, 0.35);
  veLa(85, 118, 40, 13, -0.7);
  veLa(148, 108, 46, 15, 0.15);
  veLa(204, 96, 38, 13, 0.55);
  veLa(186, 152, 42, 14, 0.42);
  veLa(52, 165, 36, 12, -0.8);
  ctx.restore();

  const tex = new THREE.CanvasTexture(c);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

export function taoAnhSangVaTuong(scene, { tuongZ = -0.32, bongLa = true, anhSang = 'ban-ngay', gio = 0.35 } = {}) {
  const wallTex = taoTextureTuongTrat();
  const wallGeo = new THREE.PlaneGeometry(12, 8);
  const wallMat = new THREE.MeshStandardMaterial({
    map: wallTex,
    roughness: 0.94,
    metalness: 0.0,
    color: new THREE.Color('#f7efe2'),
  });
  const wall = new THREE.Mesh(wallGeo, wallMat);
  wall.position.set(0, 0.1, tuongZ);
  wall.receiveShadow = true;
  scene.add(wall);

  const hemi = new THREE.HemisphereLight('#fff9ef', '#c9b89c', 0.95);
  scene.add(hemi);

  const keyLight = new THREE.DirectionalLight('#fff5e4', 1.65);
  keyLight.position.set(2.4, 2.8, 3.2);
  keyLight.castShadow = true;
  keyLight.shadow.mapSize.set(1024, 1024);
  keyLight.shadow.camera.near = 0.5;
  keyLight.shadow.camera.far = 10;
  keyLight.shadow.camera.left = -2.4;
  keyLight.shadow.camera.right = 2.4;
  keyLight.shadow.camera.top = 2.4;
  keyLight.shadow.camera.bottom = -2.4;
  keyLight.shadow.bias = -0.0005;
  keyLight.shadow.normalBias = 0.025;
  scene.add(keyLight);

  const fillLight = new THREE.DirectionalLight('#e8eff8', 0.42);
  fillLight.position.set(-2.2, 0.6, 2.4);
  scene.add(fillLight);

  const leafTex = taoMapBongLa();
  const leafSpot = new THREE.SpotLight('#fff0d6', bongLa ? 2.4 : 0, 12, Math.PI / 4.2, 0.55, 1.0);
  leafSpot.position.set(-2.0, 2.4, 3.0);
  leafSpot.target.position.set(0.3, -0.1, tuongZ);
  leafSpot.map = leafTex;
  scene.add(leafSpot, leafSpot.target);

  let modeHienTai = anhSang;
  let gioHienTai = gio;
  let tLac = 0;

  function capNhatMoiTruong() {
    const g = Math.max(0, Math.min(1, gioHienTai));
    const angle = (g - 0.5) * 1.45;
    const x = Math.sin(angle) * 3.1 + 0.6;
    const y = 1.6 + Math.cos(angle) * 1.5;
    keyLight.position.set(x, y, 3.0);

    if (modeHienTai === 'sang-som') {
      keyLight.color.set('#ffe4be');
      keyLight.intensity = 1.55;
      hemi.color.set('#fff3e0');
      hemi.intensity = 0.9;
      wallMat.color.set('#f6ead7');
      leafSpot.color.set('#ffdcb0');
    } else if (modeHienTai === 'den-vang') {
      keyLight.color.set('#ffcc88');
      keyLight.intensity = 1.45;
      hemi.color.set('#ffe6c4');
      hemi.groundColor.set('#9e8569');
      hemi.intensity = 0.72;
      wallMat.color.set('#eedcc4');
      leafSpot.color.set('#ffcf91');
    } else {
      keyLight.color.set('#fff8ed');
      keyLight.intensity = 1.68;
      hemi.color.set('#ffffff');
      hemi.groundColor.set('#cbb99d');
      hemi.intensity = 0.96;
      wallMat.color.set('#f7efe2');
      leafSpot.color.set('#fff2dc');
    }
  }

  function datAnhSang(mode) {
    modeHienTai = mode || 'ban-ngay';
    capNhatMoiTruong();
  }

  function datGio(v) {
    gioHienTai = Number.isFinite(v) ? v : 0.35;
    capNhatMoiTruong();
  }

  function datBongLa(bat) {
    leafSpot.intensity = bat ? 2.4 : 0;
  }

  function buoc(dt, gioThoi = 0.25) {
    if (leafSpot.intensity <= 0.01) return;
    tLac += dt * (0.9 + gioThoi * 2.2);
    leafSpot.target.position.x = 0.3 + Math.sin(tLac) * (0.04 + gioThoi * 0.14);
    leafSpot.target.position.y = -0.1 + Math.cos(tLac * 0.8) * (0.02 + gioThoi * 0.08);
    leafSpot.target.updateMatrixWorld();
  }

  capNhatMoiTruong();

  return {
    datAnhSang,
    datGio,
    datBongLa,
    buoc,
    dispose() {
      wallGeo.dispose();
      wallMat.dispose();
      wallTex.dispose();
      leafTex.dispose();
      keyLight.shadow.map?.dispose();
    },
  };
}
