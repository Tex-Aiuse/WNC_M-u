# 04 – ĐẶC TẢ GIAO DIỆN

Phong cách: **thủ công – mộc – ấm**, nền kem như giấy/vải mộc, màu nhấn lấy từ chính thuốc nhuộm (chàm, nghệ, nâu đất, hồng vỏ), chuyển động chậm và mượt như vải rủ. Tấm vải là nhân vật chính của mọi trang.

## 1. Design tokens (`wwwroot/css/tokens.css`)

```css
:root {
  /* Nền & chữ */
  --nen:        #F6F1E7;   /* kem vải mộc */
  --nen-noi:    #FBF8F1;   /* thẻ, panel */
  --muc:        #2B2A26;   /* chữ chính */
  --muc-nhat:   #6B675D;   /* chữ phụ */
  --vien:       #E3DCCB;

  /* Màu nhấn theo nhóm nhuộm (dùng cho chip, viền thẻ, biểu đồ) */
  --cham:       #2F4A6D;
  --nghe:       #D9A441;
  --dat:        #8B5E3C;
  --hong:       #B76E79;
  --xanh-la:    #5E7D4F;   /* trạng thái tốt / độ bền cao */
  --canh-bao:   #C0562F;   /* độ bền nhạy cảm / lỗi */

  /* Chữ */
  --font-tieu-de: "Fraunces", "Playfair Display", Georgia, serif;
  --font-noi-dung: "Inter", system-ui, -apple-system, "Segoe UI", sans-serif;

  /* Khoảng cách / bo góc / bóng */
  --kc-1: .25rem; --kc-2: .5rem; --kc-3: .75rem; --kc-4: 1rem; --kc-6: 1.5rem; --kc-8: 2rem; --kc-12: 3rem;
  --bo-goc: 14px; --bo-goc-lon: 22px;
  --bong-nhe:  0 1px 2px rgba(43,42,38,.06), 0 4px 14px rgba(43,42,38,.06);
  --bong-noi:  0 10px 30px rgba(43,42,38,.14);

  /* Chuyển động */
  --ease-vai: cubic-bezier(.22,.61,.36,1);
  --t-nhanh: 160ms; --t-vua: 320ms; --t-cham: 640ms;
}
@media (prefers-reduced-motion: reduce) { :root { --t-nhanh: 0ms; --t-vua: 0ms; --t-cham: 0ms; } }
```

- Cỡ chữ: tiêu đề `clamp(1.75rem, 4vw, 3rem)`, nội dung 16px, chú thích 13px. Tương phản chữ/nền ≥ 4.5:1.
- Breakpoint: 360 · 768 · 1100 (thiết kế mobile-first). Chiều rộng nội dung tối đa 1200px.
- Chỉ dùng **một** kiểu bóng nổi (`--bong-noi`) cho modal và thẻ đang hover.

## 2. Thành phần dùng chung (`css/components.css`, `Views/Shared/`)

| Thành phần | Ghi chú |
|---|---|
| `header` | Logo "Sắc Thảo Mộc" + 5 liên kết (Nguyên liệu, Dự đoán, So sánh, Sổ tay) + liên kết Quản trị nhỏ ở footer. Mobile: menu trượt. Trang hiện tại có gạch chân màu nhấn |
| `the-nguyen-lieu` | Ô màu gốc (hình tròn như giọt thuốc) + tên + tên khoa học + chip nhóm màu + thanh độ bền; hover nâng nhẹ |
| `chip-loc` | Chip chọn một/nhiều, trạng thái đang chọn đổ màu nhóm tương ứng |
| `thanh-ben` | Thanh 0–100, đổi màu theo `mucBen` (xanh lá / nghệ / cam đất) |
| `vai-canvas` | Container tấm vải (xem §3), tỉ lệ 4:3, bo góc lớn |
| `modal` | Focus trap, đóng bằng Esc/nhấn nền, trả focus về nút mở, `aria-modal` |
| `toast` | Góc dưới, tự tắt 4s, `role="status"` |
| `trang-thai` | 3 biến thể dùng chung: **loading** (skeleton), **rong** (minh họa + gợi ý hành động), **loi** (thông báo + nút Thử lại) |
| `bieu-do-anh-huong` | Thanh ngang 4 yếu tố, tổng 100% (CSS thuần, không thư viện) |

**Mọi trang có dữ liệu bất đồng bộ phải có đủ 3 trạng thái loading / rỗng / lỗi.**

## 3. Tấm vải (`js/shared/cloth.js`)

Port từ `InteractiveClothCanvas.tsx` của prototype, bỏ phụ thuộc React.

```js
// Giao diện công khai (không đổi để các trang cùng dùng)
const vai = TamVai.gan(document.querySelector('.vai-canvas'), {
  maHex: '#2A4F8A', loaiSoi: 'lua',          // màu + sợi (lấy hệ số từ /api/loai-soi)
  anhSang: 'ban-ngay', gio: false, phai: false // ánh sáng, gió nhẹ, xem màu sau khi phai
});
vai.capNhat({ maHex: '#5B7BA8' });            // đổi màu có chuyển dần 320ms
vai.huy();
```

- Vẽ: lưới sợi (vân dệt theo `buocDet`), độ bóng (`doBong`) theo ánh sáng nghiêng, nếp rủ nhẹ theo `doCung`, gió nhẹ bằng sóng sin.
- **Hiệu năng/an toàn khi demo:** giới hạn 60fps, tạm dừng khi tab ẩn (`visibilitychange`) hoặc ngoài màn hình (`IntersectionObserver`), giảm độ phân giải trên mobile (`devicePixelRatio ≤ 1.5`).
- **Fallback:** nếu Canvas lỗi hoặc `prefers-reduced-motion` → hiện `<div>` nền `linear-gradient` theo màu + họa tiết CSS; không bao giờ để trống.

## 4. Từng trang

### 4.1 Trang chủ `/` · T-305
1. **Hero:** tiêu đề "Màu của cây cỏ, bền đến đâu trên vải?" + tấm vải lớn tự đổi màu chậm giữa 4 nhóm + 2 nút (Khám phá nguyên liệu · Dự đoán màu).
2. **3 khối giá trị:** Tra cứu nguyên liệu · Dự đoán sắc độ & độ bền · Lưu công thức.
3. **Nguyên liệu nổi bật:** 4 thẻ (mỗi nhóm màu một thẻ) từ `GET /api/nguyen-lieu?kichThuoc=4`.
4. **Cách hoạt động:** 3 bước (chọn → dự đoán → lưu), ghi rõ mô hình dùng K-NN + hồi quy logistic và độ chính xác lấy từ `/api/admin/mo-hinh` công khai rút gọn (nếu M3 mở endpoint; không bắt buộc).

### 4.2 Danh mục `/nguyen-lieu-nhuom` · T-306 (M1 gắn logic)
- Thanh lọc dính trên: chip **nhóm màu** (4 + Tất cả), chọn **mùa thu hái** (dropdown tháng 1–12 hoặc 4 mùa), ô tìm kiếm, sắp xếp.
- Lưới thẻ 1/2/3/4 cột theo breakpoint, 12 thẻ/trang, phân trang cuối trang.
- Thẻ: ô màu gốc, tên, tên khoa học, bộ phận dùng, thanh độ bền, badge "Thu hái: T8–T10", số công thức.
- Bấm thẻ → `/chi-tiet/{slug}`.
- JS: `js/pages/nguyen-lieu.js` — `// TODO(M1): gọi GET /api/nguyen-lieu theo bộ lọc, đồng bộ URL query`.

### 4.3 Chi tiết `/chi-tiet/{slug}` · T-307 (M2)
- Đầu trang: tấm vải nhỏ (màu gốc) + tên + tên khoa học + chip nhóm màu + nút **Dự đoán với nguyên liệu này** + **Thêm vào so sánh**.
- 3 tab (giữ trạng thái trong `#hash`: `#quy-trinh`, `#sac-do`, `#nguon-goc`):
  - **Quy trình:** các bước chiết xuất (từ `quyTrinh`), tỷ lệ/kg, nhiệt độ, giờ ngâm, số lần nhúng, chất cầm màu tương thích kèm lý do.
  - **Sắc độ theo sợi:** bảng sợi × chất cầm màu, mỗi ô là ô màu + tên sắc độ + điểm bền; chọn một ô → tấm vải đổi theo.
  - **Nguồn gốc:** ảnh + tên khoa học + giới thiệu từ iNaturalist, nhãn "Dữ liệu dự phòng" nếu `laDuPhong`.
- 404 → trang "Không tìm thấy nguyên liệu" kèm gợi ý quay lại danh mục.

### 4.4 Dự đoán `/du-doan-len-mau` · T-308 (M3) — trang quan trọng nhất
Bố cục 2 cột (mobile: tấm vải trên, điều khiển dưới):
- **Trái – Tấm vải lớn** + thanh công tắc: *Ánh sáng* (ban ngày/sáng sớm/đèn vàng), *Gió nhẹ*, *Xem sau khi phai*. Dưới vải: ô màu dự đoán (HEX/RGB/HSL), tên sắc độ.
- **Phải – Bảng điều khiển:** chọn nguyên liệu (dropdown có ô màu) · loại sợi (4 nút có hình mẫu vân) · chất cầm màu (4 nút) · thanh trượt *Giờ ngâm* (1–24) · *Số lần nhúng* (1–6) · *Mức phơi nắng/giặt* (1–5).
- **Kết quả:** vòng/thanh **độ bền** + nhãn mức bền + xác suất 3 mức · biểu đồ **yếu tố ảnh hưởng** · lời khuyên chăm sóc · công tắc **Đơn giản / Chi tiết** (Chi tiết mở thêm xác suất, mô hình, số mẫu dùng).
- Nút **Lưu vào sổ tay** (mở modal đặt tiêu đề + ghi chú) và **So sánh với sợi khác** (chuyển `/so-sanh` giữ tham số).
- Hành vi: đổi tham số → debounce 250ms → `POST /api/du-doan`; trong lúc chờ giữ kết quả cũ mờ 60%; lỗi → toast + nút thử lại. Tham số đồng bộ lên URL (`?nl=&soi=&cm=&ngam=&nhung=&phoi=`) để chia sẻ.

### 4.5 So sánh `/so-sanh` · T-309 (M4)
- Hàng chọn: nguyên liệu · sợi A · sợi B (mặc định lụa vs lanh) · chất cầm màu · 3 thanh trượt dùng chung.
- Hai tấm vải cạnh nhau (mobile: xếp dọc), **ánh sáng và gió đồng bộ**.
- Bảng chênh lệch: màu, sắc độ, điểm bền, tỉ lệ giữ màu, ΔE; dưới bảng là **nhận định bằng lời**.

### 4.6 Sổ tay `/so-tay-nhuom` · T-310 (M5)
- Đầu trang: chip lọc **nhóm màu** (UC7) + nút **Thêm mẫu thử nghiệm**.
- Danh sách thẻ công thức: ô màu, tiêu đề, nguyên liệu · sợi · chất cầm màu, ghi chú, ngày lưu, nút xóa (xác nhận).
- Modal **Thêm mẫu thử nghiệm**: nguyên liệu, sợi, chất cầm màu, giờ ngâm, số lần nhúng, mức phơi, **tỷ lệ**, **màu kết quả** (chọn màu + nhập HEX), điểm bền ước lượng, ghi chú; lỗi hiện dưới từng trường.
- Rỗng → minh họa + nút "Đi đến Dự đoán".
- Dòng lưu ý nhỏ: "Sổ tay lưu theo trình duyệt này, xóa cookie sẽ mất".

### 4.7 Quản trị `/quan-tri` · T-311 (M6)
- Chưa đăng nhập: form email + mật khẩu (thông báo lỗi chung, không nói sai ở trường nào).
- Đã đăng nhập: 3 tab — **Mô hình** (phiên bản, số mẫu, MAE, accuracy, ma trận nhầm lẫn, nút Huấn luyện lại) · **Dữ liệu** (bảng nguyên liệu CRUD) · **Duyệt mẫu** (hàng đợi `cho_duyet`, nút Duyệt/Từ chối).
- Khu này dùng giao diện gọn, ít trang trí hơn; có nhãn rõ "Khu vực quản trị".

## 5. Ánh xạ từ prototype (tham khảo, không copy nguyên)

| Prototype | Dùng cho | Ghi chú |
|---|---|---|
| `components/InteractiveClothCanvas.tsx` | `js/shared/cloth.js` | Port logic vẽ, bỏ React/state |
| `components/FabricSwatchPreview.tsx` | `fallback` của cloth | Ô màu tĩnh |
| `components/LibraryView.tsx` | Trang 4.2 | Bố cục thẻ + lọc |
| `components/DetailView.tsx` | Trang 4.3 | Nội dung các tab |
| `components/SimulatorView.tsx` | Trang 4.4 | Bố cục điều khiển, chế độ Đơn giản/Chi tiết |
| `components/CompareView.tsx` | Trang 4.5 | |
| `components/NotebookView.tsx`, `ExperimentModal.tsx` | Trang 4.6 | |
| `components/AdminModalAndPanel.tsx` | Trang 4.7 | |
| `utils/dyePrediction.ts` | Nguồn công thức sinh dữ liệu mẫu | **Không** chạy ở client; dự đoán thật do server (M3) |
| `data/botanicalDyes.ts` | Seed DB | |

## 6. Tiêu chí hoàn thành giao diện (Definition of Done)
- [ ] Đúng token, không hard-code màu/cỡ chữ ngoài `tokens.css`.
- [ ] Dùng được từ 360px đến 1440px, không cuộn ngang.
- [ ] Điều hướng bàn phím đầy đủ, có `:focus-visible`, ảnh có `alt`, tương phản ≥ 4.5:1.
- [ ] Đủ trạng thái loading / rỗng / lỗi.
- [ ] Tắt JS hoặc Canvas lỗi vẫn thấy nội dung chính (tấm vải fallback).
- [ ] Lighthouse Performance và Accessibility ≥ 85.
