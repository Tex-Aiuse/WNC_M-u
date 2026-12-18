// A2: Quản lý 4 lớp trang trí nền (L0 mesh+grain, L1 bóng lá / đường đồng mức, L3 hạt phấn hoa)
export function khoiTaoLayers(options = {}) {
  const { isAdmin = false, hasTopo = false, hasParticles = false } = options;

  let l0 = document.getElementById('fx-layer-l0');
  if (!l0) {
    l0 = document.createElement('div');
    l0.id = 'fx-layer-l0';
    l0.className = 'fx-layer-l0';
    l0.setAttribute('aria-hidden', 'true');
    document.body.prepend(l0);
  }

  if (isAdmin) return { l0, l1: null, l3: null };

  let l1 = document.getElementById('fx-layer-l1');
  if (!l1) {
    l1 = document.createElement('div');
    l1.id = 'fx-layer-l1';
    l1.className = 'fx-layer-l1';
    l1.setAttribute('aria-hidden', 'true');

    if (hasTopo) {
      const topo = document.createElement('div');
      topo.className = 'fx-topo-bg';
      l1.appendChild(topo);
    }

    const leaf1 = document.createElement('img');
    leaf1.src = '/img/la-bang.svg';
    leaf1.alt = '';
    leaf1.className = 'fx-leaf-shadow fx-leaf-shadow--1';
    leaf1.setAttribute('data-fx-parallax', '0.06');

    const leaf2 = document.createElement('img');
    leaf2.src = '/img/la-say.svg';
    leaf2.alt = '';
    leaf2.className = 'fx-leaf-shadow fx-leaf-shadow--2';
    leaf2.setAttribute('data-fx-parallax', '-0.05');

    l1.append(leaf1, leaf2);
    l0.after(l1);
  }

  let l3 = document.getElementById('fx-layer-l3');
  if (hasParticles && !l3) {
    l3 = document.createElement('div');
    l3.id = 'fx-layer-l3';
    l3.className = 'fx-layer-l3';
    l3.setAttribute('aria-hidden', 'true');
    document.body.appendChild(l3);
  }

  return { l0, l1, l3 };
}

export function datNen(nhomMau) {
  if (nhomMau) document.body.dataset.nen = nhomMau;
  else delete document.body.dataset.nen;
}
