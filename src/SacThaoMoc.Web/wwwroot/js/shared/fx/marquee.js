// A7: Marquee tên nguyên liệu + tên khoa học chạy chậm, dừng khi hover
export function khoiTaoMarquee(root = document) {
  const els = root.querySelectorAll('[data-fx*="marquee"]');
  els.forEach(el => {
    if (el.dataset.fxMarqueeDone === '1') return;
    el.dataset.fxMarqueeDone = '1';
    const track = el.querySelector('.fx-marquee__track');
    if (track && track.children.length > 0) {
      // Nhân đôi nội dung để cuộn vòng liên tục không khựng
      track.innerHTML += track.innerHTML;
    }
  });
}
