// Thanh treo đồng, hai đầu bi, giá đỡ tường, vòng & kẹp vải bằng InstancedMesh (B2)
import * as THREE from 'three';

export function taoThanhTreoDong({ chieuRong = 2.4, viTriY = 1.27, viTriZ = -0.05, tuongZ = -0.32 } = {}) {
  const group = new THREE.Group();

  const dongMat = new THREE.MeshStandardMaterial({
    color: new THREE.Color('#c09352'),
    metalness: 0.94,
    roughness: 0.26,
  });

  const toiMat = new THREE.MeshStandardMaterial({
    color: new THREE.Color('#8c6735'),
    metalness: 0.88,
    roughness: 0.36,
  });

  // Thanh ngang đồng
  const rodGeo = new THREE.CylinderGeometry(0.022, 0.022, chieuRong, 20);
  rodGeo.rotateZ(Math.PI / 2);
  const rod = new THREE.Mesh(rodGeo, dongMat);
  rod.position.set(0, viTriY, viTriZ);
  rod.castShadow = true;
  group.add(rod);

  // Hai đầu bi đồng
  const finialGeo = new THREE.SphereGeometry(0.044, 18, 14);
  const finialL = new THREE.Mesh(finialGeo, dongMat);
  finialL.position.set(-chieuRong / 2, viTriY, viTriZ);
  finialL.castShadow = true;
  const finialR = finialL.clone();
  finialR.position.x = chieuRong / 2;
  group.add(finialL, finialR);

  // Hai giá đỡ gắn tường
  const bracketLen = Math.max(0.1, viTriZ - tuongZ);
  const bracketGeo = new THREE.CylinderGeometry(0.014, 0.016, bracketLen, 12);
  bracketGeo.rotateX(Math.PI / 2);
  const plateGeo = new THREE.CylinderGeometry(0.036, 0.036, 0.014, 16);
  plateGeo.rotateX(Math.PI / 2);

  [-chieuRong * 0.42, chieuRong * 0.42].forEach((bx) => {
    const br = new THREE.Mesh(bracketGeo, toiMat);
    br.position.set(bx, viTriY, tuongZ + bracketLen / 2);
    br.castShadow = true;
    const pl = new THREE.Mesh(plateGeo, toiMat);
    pl.position.set(bx, viTriY, tuongZ + 0.007);
    group.add(br, pl);
  });

  // Vòng & kẹp InstancedMesh (tối đa 16 vòng cho chế độ 1 hoặc 2 tấm)
  const MAX_RINGS = 16;
  const ringGeo = new THREE.TorusGeometry(0.034, 0.006, 10, 20);
  ringGeo.rotateY(Math.PI / 2);
  const rings = new THREE.InstancedMesh(ringGeo, dongMat, MAX_RINGS);
  rings.castShadow = true;

  const clipGeo = new THREE.BoxGeometry(0.022, 0.042, 0.016);
  const clips = new THREE.InstancedMesh(clipGeo, toiMat, MAX_RINGS);
  clips.castShadow = true;

  group.add(rings, clips);

  const dummy = new THREE.Object3D();

  function capNhatMoc(danhSachGhim) {
    const count = Math.min(MAX_RINGS, danhSachGhim.length);
    rings.count = count;
    clips.count = count;
    for (let i = 0; i < count; i++) {
      const p = danhSachGhim[i];
      dummy.position.set(p.x, viTriY, viTriZ);
      dummy.rotation.set(0, 0, 0);
      dummy.updateMatrix();
      rings.setMatrixAt(i, dummy.matrix);

      dummy.position.set(p.x, p.y + 0.022, p.z);
      dummy.updateMatrix();
      clips.setMatrixAt(i, dummy.matrix);
    }
    rings.instanceMatrix.needsUpdate = true;
    clips.instanceMatrix.needsUpdate = true;
  }

  return {
    group,
    capNhatMoc,
    dispose() {
      rodGeo.dispose();
      finialGeo.dispose();
      bracketGeo.dispose();
      plateGeo.dispose();
      ringGeo.dispose();
      clipGeo.dispose();
      dongMat.dispose();
      toiMat.dispose();
    },
  };
}
