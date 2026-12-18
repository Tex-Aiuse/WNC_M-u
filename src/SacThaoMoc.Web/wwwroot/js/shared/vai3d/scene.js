// Khung cảnh Three.js: renderer, camera nghiêng nhẹ, RoomEnvironment PMREM, resize & pause khi ẩn (B1 + B9)
import * as THREE from 'three';
import { RoomEnvironment } from 'three/environments/RoomEnvironment.js';

export function taoKhungCanhThree(container, { soTamVai = 1 } = {}) {
  const rect = container.getBoundingClientRect();
  const width = Math.max(240, rect.width || container.clientWidth || 480);
  const height = Math.max(200, rect.height || container.clientHeight || 360);

  const renderer = new THREE.WebGLRenderer({
    antialias: true,
    alpha: false,
    powerPreference: 'high-performance',
  });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.5));
  renderer.setSize(width, height, false);
  renderer.outputColorSpace = THREE.SRGBColorSpace;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.04;
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFSoftShadowMap;

  renderer.domElement.className = 'vai-canvas__el';
  container.appendChild(renderer.domElement);

  const scene = new THREE.Scene();
  scene.background = new THREE.Color('#efe6d5');

  // Environment map ấm cho thanh đồng và vòng treo phản chiếu
  const pmrem = new THREE.PMREMGenerator(renderer);
  const envTex = pmrem.fromScene(new RoomEnvironment(), 0.04).texture;
  scene.environment = envTex;
  scene.environmentIntensity = 0.55;

  // Camera nghiêng nhẹ nhìn từ hơi chếch phải để thấy chiều sâu nếp vải & bóng đổ tường
  const fov = soTamVai > 1 ? 42 : 38;
  const camera = new THREE.PerspectiveCamera(fov, width / height, 0.1, 20);
  camera.position.set(soTamVai > 1 ? 0.14 : 0.18, 0.18, soTamVai > 1 ? 4.45 : 3.72);
  camera.lookAt(0, 0.04, -0.08);

  const ro = new ResizeObserver(() => {
    const r = container.getBoundingClientRect();
    const w = Math.max(200, r.width);
    const h = Math.max(180, r.height);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
    renderer.setSize(w, h, false);
  });
  ro.observe(container);

  return {
    renderer,
    scene,
    camera,
    canvas: renderer.domElement,
    dispose() {
      ro.disconnect();
      envTex.dispose();
      pmrem.dispose();
      renderer.dispose();
      renderer.domElement.remove();
    },
  };
}
