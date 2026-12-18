// Chatbox nổi Sắc Thảo Mộc (Luồng D7) — SSE streaming + fallback JSON + XSS-safe markdown
const root = document.getElementById('chatbox-root');
const fab = document.getElementById('chatbox-fab');
const panel = document.getElementById('chatbox-panel');
const closeBtn = document.getElementById('chatbox-close');
const clearBtn = document.getElementById('chatbox-clear');
const chipsEl = document.getElementById('chatbox-chips');
const msgBox = document.getElementById('chatbox-messages');
const form = document.getElementById('chatbox-form');
const input = document.getElementById('chatbox-input');
const sendBtn = document.getElementById('chatbox-send');

const STORAGE_KEY = 'stm_chat_history_v2';
let history = [];
let currentDuDoanId = null;
let busy = false;

function trangHienTai() {
  const p = window.location.pathname.toLowerCase();
  if (p.startsWith('/du-doan')) return 'du-doan';
  if (p.startsWith('/so-sanh')) return 'so-sanh';
  if (p.startsWith('/so-tay')) return 'so-tay';
  if (p.startsWith('/nguyen-lieu') || p.startsWith('/chi-tiet')) return 'nguyen-lieu';
  if (p.startsWith('/demo-vai')) return 'demo-vai';
  return 'trang-chu';
}

function goiYTheoTrang() {
  const t = trangHienTai();
  if (t === 'du-doan') return [
    'Nghệ vàng chồng chàm trên lụa ra màu gì?',
    'Phèn chua và bùn sắt khác nhau thế nào?',
    'Giải thích kết quả hiện tại',
  ];
  if (t === 'so-sanh') return [
    'ΔE bao nhiêu thì mắt thường thấy rõ?',
    'Lụa và lanh khác nhau thế nào khi nhuộm?',
  ];
  if (t === 'so-tay') return [
    'Sổ tay lưu công thức ở đâu?',
    'Chế độ trộn chung và chồng lớp khác gì nhau?',
  ];
  return [
    'Lá chàm tự nhiên có bền màu không?',
    'Nghệ vàng trộn củ nâu trên cotton ra màu gì?',
    'Cách dùng Demo vải 3D?',
  ];
}

function escapeHtml(s) {
  return String(s)
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

// Markdown rút gọn an toàn (đã escape HTML trước)
function renderSafeMarkdown(text) {
  let html = escapeHtml(text || '');
  html = html.replace(/`([^`]+)`/g, '<code class="mono">$1</code>');
  html = html.replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>');
  html = html.replace(/\*([^*]+)\*/g, '<em>$1</em>');
  html = html.replace(/\n/g, '<br>');
  return html;
}

function luuLichSu() {
  try {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(history.slice(-16)));
  } catch {}
}

function napLichSu() {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    const arr = raw ? JSON.parse(raw) : [];
    if (Array.isArray(arr)) history = arr;
  } catch {
    history = [];
  }
}

function veTinNhan() {
  if (!msgBox) return;
  if (history.length === 0) {
    msgBox.innerHTML = '<div class="chat-msg chat-msg--bot">Xin chào! Mình là Trợ lý Sắc Thảo Mộc. Bạn cần tra cứu nguyên liệu, chất cầm màu hay ước lượng màu nhuộm nào?</div>';
    return;
  }
  msgBox.innerHTML = history.map(m => `
    <div class="chat-msg ${m.vaiTro === 'user' ? 'chat-msg--user' : 'chat-msg--bot'}">${renderSafeMarkdown(m.noiDung)}</div>
  `).join('');
  msgBox.scrollTop = msgBox.scrollHeight;
}

function veChips() {
  if (!chipsEl) return;
  chipsEl.innerHTML = goiYTheoTrang()
    .map(q => `<button type="button" class="chatbox-chip" data-chip="${escapeHtml(q)}">${escapeHtml(q)}</button>`)
    .join('');
}

function moPanel(open) {
  if (!panel || !fab) return;
  panel.classList.toggle('is-open', open);
  panel.setAttribute('aria-hidden', String(!open));
  fab.setAttribute('aria-expanded', String(open));
  if (open) setTimeout(() => input?.focus(), 60);
}

async function guiTinNhan(text) {
  const clean = (text || '').trim();
  if (!clean || busy) return;
  busy = true;
  if (sendBtn) sendBtn.disabled = true;

  const lichSuGui = history.slice(-8);
  history.push({ vaiTro: 'user', noiDung: clean });
  luuLichSu();
  veTinNhan();

  const botEl = document.createElement('div');
  botEl.className = 'chat-msg chat-msg--bot';
  const statusEl = document.createElement('div');
  statusEl.className = 'chat-msg__status';
  statusEl.textContent = 'Đang suy nghĩ…';
  const bodyEl = document.createElement('div');
  botEl.append(statusEl, bodyEl);
  msgBox?.appendChild(botEl);
  if (msgBox) msgBox.scrollTop = msgBox.scrollHeight;

  let accText = '';
  try {
    const resp = await fetch('/api/chat', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Accept: 'text/event-stream',
      },
      body: JSON.stringify({
        tinNhan: clean,
        lichSu: lichSuGui,
        nguCanh: {
          trang: trangHienTai(),
          duDoanId: currentDuDoanId,
        },
      }),
    });

    const contentType = resp.headers.get('content-type') || '';
    if (!contentType.includes('text/event-stream')) {
      const json = await resp.json();
      accText = json.traLoi || json.thongBao || 'Không thể phản hồi lúc này.';
      statusEl.remove();
      bodyEl.innerHTML = renderSafeMarkdown(accText);
    } else {
      const reader = resp.body.getReader();
      const decoder = new TextDecoder('utf-8');
      let buffer = '';
      let evName = 'message';

      while (true) {
        const { value, done } = await reader.read();
        if (done) break;
        buffer += decoder.decode(value, { stream: true });
        const lines = buffer.split('\n');
        buffer = lines.pop() || '';

        for (const rawLine of lines) {
          const line = rawLine.trimEnd();
          if (!line) { evName = 'message'; continue; }
          if (line.startsWith('event:')) {
            evName = line.slice(6).trim();
          } else if (line.startsWith('data:')) {
            const dataStr = line.slice(5).trim();
            try {
              const payload = JSON.parse(dataStr);
              if (evName === 'cong-cu') {
                statusEl.textContent = `Đang tra cứu (${payload.ten})…`;
              } else if (evName === 'chu') {
                statusEl.remove();
                accText += payload.t || '';
                bodyEl.innerHTML = renderSafeMarkdown(accText);
                if (msgBox) msgBox.scrollTop = msgBox.scrollHeight;
              } else if (evName === 'loi') {
                statusEl.remove();
                accText = payload.thongBao || 'Đã có lỗi xảy ra.';
                bodyEl.innerHTML = renderSafeMarkdown(accText);
              }
            } catch {}
          }
        }
      }
      statusEl.remove();
    }
  } catch {
    statusEl.remove();
    accText = 'Mất kết nối tới máy chủ. Bạn thử lại sau nhé.';
    bodyEl.innerHTML = renderSafeMarkdown(accText);
  } finally {
    if (accText) {
      history.push({ vaiTro: 'assistant', noiDung: accText });
      luuLichSu();
    }
    busy = false;
    if (sendBtn) sendBtn.disabled = false;
    if (msgBox) msgBox.scrollTop = msgBox.scrollHeight;
  }
}

if (root) {
  napLichSu();
  veChips();
  veTinNhan();

  fab?.addEventListener('click', () => moPanel(!panel?.classList.contains('is-open')));
  closeBtn?.addEventListener('click', () => moPanel(false));
  clearBtn?.addEventListener('click', () => {
    history = [];
    luuLichSu();
    veTinNhan();
  });

  chipsEl?.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-chip]');
    if (!btn) return;
    moPanel(true);
    guiTinNhan(btn.dataset.chip);
  });

  form?.addEventListener('submit', (e) => {
    e.preventDefault();
    const val = input?.value || '';
    if (input) input.value = '';
    guiTinNhan(val);
  });

  window.ChatboxSacThaoMoc = {
    datDuDoanId(id) { currentDuDoanId = id || null; },
    hoi(cauHoi) {
      moPanel(true);
      guiTinNhan(cauHoi);
    },
  };
}
