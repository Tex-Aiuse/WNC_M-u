// Bộ pha màu nhiều nguyên liệu 2.0 (Luồng C7): Một loại | Trộn chung | Chồng lớp
import { escapeHtml } from './color.js';

export function taoBoPhaMau(container, { nguyenLieus = [], onChange = () => {} } = {}) {
  if (!container) return null;
  container.classList.add('mix-box');

  const state = {
    cheDo: 'don', // don | tron | chong_lop
    items: [
      { slug: nguyenLieus[0]?.slug || 'nghe-vang', tiLe: 70, soLanNhung: 2 },
      { slug: nguyenLieus[1]?.slug || 'cham-tu-nhien', tiLe: 30, soLanNhung: 3 },
    ],
  };

  const timNl = (slug) => nguyenLieus.find(x => x.slug === slug) || nguyenLieus[0] || {
    slug,
    ten: slug,
    maHexGoc: '#2F4A6D',
  };

  function chuanHoaTiLe(changedIdx = -1) {
    if (state.cheDo !== 'tron' || state.items.length < 2) return;
    const n = state.items.length;
    if (changedIdx < 0) {
      const base = Math.floor(100 / n / 5) * 5;
      state.items.forEach((it, i) => {
        it.tiLe = i === 0 ? 100 - base * (n - 1) : base;
      });
      return;
    }

    const maxThis = 100 - 10 * (n - 1);
    state.items[changedIdx].tiLe = Math.max(10, Math.min(maxThis, Math.round(state.items[changedIdx].tiLe / 5) * 5));
    let rem = 100 - state.items[changedIdx].tiLe;
    const others = state.items.map((_, idx) => idx).filter(idx => idx !== changedIdx);
    const prevOtherSum = others.reduce((s, idx) => s + state.items[idx].tiLe, 0) || others.length * 10;

    let allocated = 0;
    others.forEach((idx, pos) => {
      if (pos === others.length - 1) {
        state.items[idx].tiLe = Math.max(10, rem - allocated);
      } else {
        const raw = Math.round((rem * (state.items[idx].tiLe / prevOtherSum)) / 5) * 5;
        const maxAllow = rem - allocated - 10 * (others.length - 1 - pos);
        const val = Math.max(10, Math.min(maxAllow, raw));
        state.items[idx].tiLe = val;
        allocated += val;
      }
    });
  }

  function layDuLieu() {
    if (state.cheDo === 'don') {
      return {
        cheDo: 'don',
        nguyenLieu: state.items[0]?.slug || 'cham-tu-nhien',
        thanhPhan: null,
      };
    }

    return {
      cheDo: state.cheDo,
      nguyenLieu: state.items[0]?.slug || 'cham-tu-nhien',
      thanhPhan: state.items.map(it => ({
        nguyenLieu: it.slug,
        tiLe: state.cheDo === 'tron' ? it.tiLe : 100,
        soLanNhung: state.cheDo === 'chong_lop' ? it.soLanNhung : null,
      })),
    };
  }

  function setNguyenLieus(list) {
    nguyenLieus = list || [];
    if (nguyenLieus.length > 0) {
      state.items.forEach((it, idx) => {
        if (!nguyenLieus.some(n => n.slug === it.slug)) {
          it.slug = nguyenLieus[idx % nguyenLieus.length].slug;
        }
      });
    }
    render();
  }

  function setState(next) {
    if (next.cheDo) state.cheDo = next.cheDo;
    if (Array.isArray(next.items) && next.items.length > 0) {
      state.items = next.items.slice(0, 3).map(x => ({
        slug: x.slug,
        tiLe: Number(x.tiLe) || 50,
        soLanNhung: Number(x.soLanNhung) || 2,
      }));
    }
    const sum = state.items.reduce((s, it) => s + it.tiLe, 0);
    if (state.cheDo === 'tron' && sum !== 100) {
      chuanHoaTiLe();
    }
    render();
  }

  function notify() {
    renderPaletteOnly();
    onChange(layDuLieu());
  }

  function renderPaletteOnly() {
    const bar = container.querySelector('.mix-palette-bar');
    if (!bar) return;
    const activeItems = state.cheDo === 'don' ? [state.items[0]] : state.items;
    bar.innerHTML = activeItems.map(it => {
      const nl = timNl(it.slug);
      const flex = state.cheDo === 'tron' ? it.tiLe : 1;
      return `<span class="mix-palette-seg" style="flex:${flex};background:${escapeHtml(nl.maHexGoc)};" title="${escapeHtml(nl.ten)}"></span>`;
    }).join('');
  }

  function render() {
    const activeItems = state.cheDo === 'don' ? [state.items[0]] : state.items;
    const usedSlugs = new Set(activeItems.map(x => x.slug));
    const canAdd = state.cheDo !== 'don' && state.items.length < 3 && nguyenLieus.length > state.items.length;

    container.innerHTML = `
      <div class="mix-head">
        <span class="field__label" style="margin:0;">Chế độ nhuộm</span>
        <div class="vai-controls" role="group" aria-label="Chọn chế độ phối nguyên liệu">
          <button type="button" class="toggle-pill ${state.cheDo === 'don' ? 'is-active' : ''}" data-mix-mode="don">Một loại</button>
          <button type="button" class="toggle-pill ${state.cheDo === 'tron' ? 'is-active' : ''}" data-mix-mode="tron">Trộn chung</button>
          <button type="button" class="toggle-pill ${state.cheDo === 'chong_lop' ? 'is-active' : ''}" data-mix-mode="chong_lop">Chồng lớp</button>
        </div>
      </div>

      <div class="mix-palette-bar" aria-hidden="true"></div>

      <div class="mix-list">
        ${activeItems.map((it, idx) => {
          const nl = timNl(it.slug);
          const opts = nguyenLieus.map(opt => {
            const disabled = opt.slug !== it.slug && usedSlugs.has(opt.slug);
            return `<option value="${escapeHtml(opt.slug)}" ${opt.slug === it.slug ? 'selected' : ''} ${disabled ? 'disabled' : ''}>${escapeHtml(opt.ten)} (${escapeHtml(opt.maHexGoc)})</option>`;
          }).join('');

          return `
            <div class="mix-row" data-idx="${idx}">
              <div class="mix-row__top">
                <span class="swatch-inline" style="background:${escapeHtml(nl.maHexGoc)};"></span>
                ${state.cheDo === 'chong_lop' ? `<span class="badge badge--neutral">Lớp ${idx + 1}</span>` : ''}
                <select class="field__select" data-mix-select="${idx}" aria-label="Nguyên liệu ${idx + 1}">${opts}</select>
                ${state.cheDo === 'chong_lop' && idx > 0 ? `<button type="button" class="btn btn--ghost btn--sm" data-mix-up="${idx}" title="Đưa lên lớp trước">↑</button>` : ''}
                ${state.cheDo !== 'don' && state.items.length > 2 ? `<button type="button" class="btn btn--ghost btn--sm" data-mix-del="${idx}" title="Bỏ nguyên liệu">✕</button>` : ''}
              </div>
              ${state.cheDo === 'tron' ? `
                <div class="mix-row__sub">
                  <input type="range" min="10" max="${100 - 10 * (state.items.length - 1)}" step="5" value="${it.tiLe}" data-mix-ratio="${idx}" aria-label="Tỉ lệ ${escapeHtml(nl.ten)}" />
                  <span class="mono text-small" data-mix-ratio-val="${idx}">${it.tiLe}%</span>
                </div>` : ''}
              ${state.cheDo === 'chong_lop' ? `
                <div class="mix-row__sub">
                  <span class="text-caption">Số lần nhúng lớp ${idx + 1}:</span>
                  <input type="range" min="1" max="6" step="1" value="${it.soLanNhung}" data-mix-nhung="${idx}" aria-label="Số lần nhúng lớp ${idx + 1}" />
                  <span class="mono text-small" data-mix-nhung-val="${idx}">${it.soLanNhung} lần</span>
                </div>` : ''}
            </div>`;
        }).join('')}
      </div>

      ${canAdd ? `<button type="button" class="btn btn--secondary btn--sm" data-mix-add>+ Thêm nguyên liệu (tối đa 3)</button>` : ''}
    `;

    renderPaletteOnly();

    container.querySelectorAll('[data-mix-mode]').forEach(btn => {
      btn.addEventListener('click', () => {
        state.cheDo = btn.dataset.mixMode;
        if (state.cheDo !== 'don' && state.items.length < 2 && nguyenLieus.length >= 2) {
          const second = nguyenLieus.find(n => n.slug !== state.items[0].slug);
          if (second) state.items.push({ slug: second.slug, tiLe: 30, soLanNhung: 3 });
        }
        chuanHoaTiLe();
        render();
        onChange(layDuLieu());
      });
    });

    container.querySelectorAll('[data-mix-select]').forEach(sel => {
      sel.addEventListener('change', () => {
        const idx = Number(sel.dataset.mixSelect);
        state.items[idx].slug = sel.value;
        render();
        onChange(layDuLieu());
      });
    });

    container.querySelectorAll('[data-mix-ratio]').forEach(inp => {
      inp.addEventListener('input', () => {
        const idx = Number(inp.dataset.mixRatio);
        state.items[idx].tiLe = Number(inp.value);
        chuanHoaTiLe(idx);
        state.items.forEach((it, i) => {
          const rEl = container.querySelector(`[data-mix-ratio="${i}"]`);
          const vEl = container.querySelector(`[data-mix-ratio-val="${i}"]`);
          if (rEl && i !== idx) rEl.value = String(it.tiLe);
          if (vEl) vEl.textContent = `${it.tiLe}%`;
        });
        notify();
      });
    });

    container.querySelectorAll('[data-mix-nhung]').forEach(inp => {
      inp.addEventListener('input', () => {
        const idx = Number(inp.dataset.mixNhung);
        state.items[idx].soLanNhung = Number(inp.value);
        const vEl = container.querySelector(`[data-mix-nhung-val="${idx}"]`);
        if (vEl) vEl.textContent = `${state.items[idx].soLanNhung} lần`;
        notify();
      });
    });

    container.querySelectorAll('[data-mix-up]').forEach(btn => {
      btn.addEventListener('click', () => {
        const idx = Number(btn.dataset.mixUp);
        if (idx > 0) {
          [state.items[idx - 1], state.items[idx]] = [state.items[idx], state.items[idx - 1]];
          render();
          onChange(layDuLieu());
        }
      });
    });

    container.querySelectorAll('[data-mix-del]').forEach(btn => {
      btn.addEventListener('click', () => {
        const idx = Number(btn.dataset.mixDel);
        if (state.items.length > 2) {
          state.items.splice(idx, 1);
          chuanHoaTiLe();
          render();
          onChange(layDuLieu());
        }
      });
    });

    container.querySelector('[data-mix-add]')?.addEventListener('click', () => {
      const next = nguyenLieus.find(n => !state.items.some(it => it.slug === n.slug));
      if (next && state.items.length < 3) {
        state.items.push({ slug: next.slug, tiLe: 20, soLanNhung: 2 });
        chuanHoaTiLe();
        render();
        onChange(layDuLieu());
      }
    });
  }

  render();
  return { layDuLieu, setNguyenLieus, setState };
}
