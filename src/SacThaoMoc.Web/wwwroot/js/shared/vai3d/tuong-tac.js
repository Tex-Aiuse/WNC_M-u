// Tương tác Pointer Events (kéo/thả vải, vòng tròn con trỏ mờ, chạm đôi thổi gió) (B5)
import * as THREE from 'three';

export function ganTuongTacVai({ canvas, container, camera, danhSachVai, onDoubleGust = () => {} }) {
  const raycaster = new THREE.Raycaster();
  const pointer = new THREE.Vector2();
  const dragPlane = new THREE.Plane(new THREE.Vector3(0, 0, 1), 0);
  const hitPoint = new THREE.Vector3();

  // Vòng tròn mờ theo con trỏ (DOM)
  const cursorRing = document.createElement('div');
  cursorRing.className = 'vai-3d-cursor';
  cursorRing.style.cssText = [
    'position:absolute',
    'left:0',
    'top:0',
    'width:34px',
    'height:34px',
    'border-radius:50%',
    'border:1.5px solid rgba(43,42,38,0.45)',
    'background:rgba(255,252,246,0.22)',
    'backdrop-filter:blur(2px)',
    'pointer-events:none',
    'transform:translate(-50%,-50%) scale(1)',
    'opacity:0',
    'transition:opacity 180ms ease, transform 140ms ease',
    'z-index:4',
  ].join(';');
  container.appendChild(cursorRing);

  let ringX = 0, ringY = 0, targetX = 0, targetY = 0, ringVisible = false;
  let draggingVai = null;
  let activePointerId = null;

  function capNhatPointer(e) {
    const rect = canvas.getBoundingClientRect();
    targetX = e.clientX - rect.left;
    targetY = e.clientY - rect.top;
    pointer.x = ((e.clientX - rect.left) / rect.width) * 2 - 1;
    pointer.y = -((e.clientY - rect.top) / rect.height) * 2 + 1;
  }

  function onPointerDown(e) {
    capNhatPointer(e);
    raycaster.setFromCamera(pointer, camera);
    const meshes = danhSachVai.map(v => v.mesh);
    const hits = raycaster.intersectObjects(meshes, false);
    if (hits.length === 0) return;

    const hit = hits[0];
    const targetVai = danhSachVai.find(v => v.mesh === hit.object);
    if (!targetVai) return;

    if (targetVai.sim.batDauKeo(hit.point.x, hit.point.y, hit.point.z)) {
      draggingVai = targetVai;
      activePointerId = e.pointerId;
      dragPlane.setFromNormalAndCoplanarPoint(
        camera.getWorldDirection(new THREE.Vector3()).negate(),
        hit.point,
      );
      canvas.setPointerCapture?.(e.pointerId);
      cursorRing.style.transform = 'translate(-50%,-50%) scale(0.72)';
    }
  }

  function onPointerMove(e) {
    capNhatPointer(e);
    if (!ringVisible) {
      ringVisible = true;
      ringX = targetX;
      ringY = targetY;
      cursorRing.style.opacity = '1';
    }

    if (draggingVai && e.pointerId === activePointerId) {
      raycaster.setFromCamera(pointer, camera);
      if (raycaster.ray.intersectPlane(dragPlane, hitPoint)) {
        draggingVai.sim.keoDen(hitPoint.x, hitPoint.y, hitPoint.z);
      }
    }
  }

  function onPointerUp(e) {
    if (draggingVai && (activePointerId === null || e.pointerId === activePointerId)) {
      draggingVai.sim.thaKeo();
      draggingVai = null;
      activePointerId = null;
      cursorRing.style.transform = 'translate(-50%,-50%) scale(1)';
    }
  }

  function onPointerLeave() {
    ringVisible = false;
    cursorRing.style.opacity = '0';
    if (draggingVai) {
      draggingVai.sim.thaKeo();
      draggingVai = null;
      activePointerId = null;
    }
  }

  function onDblClick() {
    danhSachVai.forEach(v => v.sim.datGioBat(0.85));
    onDoubleGust();
  }

  canvas.style.touchAction = 'none';
  canvas.addEventListener('pointerdown', onPointerDown);
  canvas.addEventListener('pointermove', onPointerMove);
  canvas.addEventListener('pointerup', onPointerUp);
  canvas.addEventListener('pointercancel', onPointerUp);
  canvas.addEventListener('pointerleave', onPointerLeave);
  canvas.addEventListener('dblclick', onDblClick);

  function buocConTro() {
    if (!ringVisible) return;
    ringX += (targetX - ringX) * 0.28;
    ringY += (targetY - ringY) * 0.28;
    cursorRing.style.left = `${ringX}px`;
    cursorRing.style.top = `${ringY}px`;
  }

  return {
    buocConTro,
    huy() {
      canvas.removeEventListener('pointerdown', onPointerDown);
      canvas.removeEventListener('pointermove', onPointerMove);
      canvas.removeEventListener('pointerup', onPointerUp);
      canvas.removeEventListener('pointercancel', onPointerUp);
      canvas.removeEventListener('pointerleave', onPointerLeave);
      canvas.removeEventListener('dblclick', onDblClick);
      cursorRing.remove();
    },
  };
}
