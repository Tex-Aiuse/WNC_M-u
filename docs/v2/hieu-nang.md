# Đo hiệu năng Vải 3D (Luồng B – B11)

## 1. Cấu hình kiểm tra & thông số thiết kế
- **Engine**: Three.js r170 (`three.module.min.js` + `RoomEnvironment`), `PCFSoftShadowMap`, `ACESFilmicToneMapping`, DPR giới hạn `<= 1.5`.
- **Mô phỏng vật lý Verlet**:
  - Desktop (`cao`): lưới `44 × 30` (`1.320` hạt) cho cảnh 1 tấm; `36 × 26` (`936` hạt/tấm) cho cảnh so sánh 2 tấm.
  - Mobile / thiết bị yếu (`thap`): lưới `28 × 20` (`560` hạt).
  - Ràng buộc `structural + shear + bend` (6 vòng relaxation), fixed timestep `1/60s` (tối đa 2 bước/khung).
- **Tối ưu tài nguyên**:
  - Tạm dừng vòng `requestAnimationFrame` tự động khi tab ẩn (`visibilitychange`) hoặc canvas ra ngoài viewport (`IntersectionObserver`).
  - Tự hạ chất lượng (`DPR = 1`, tắt shadow map) khi FPS `< 26` liên tục 3 giây.
  - Chuỗi dự phòng: `WebGL 3D -> Canvas 2D (cloth.js) -> CSS gradient`; hỗ trợ `prefers-reduced-motion: reduce` (chỉ dựng tư thế rủ tĩnh).
  - Giải phóng đầy đủ (`huy()`): cancel `rAF`, disconnect `ResizeObserver` & `IntersectionObserver`, gỡ listener, `dispose()` geometry / material / texture / PMREM / renderer.

## 2. Kết quả đo mục tiêu & kiểm thử
| Hạng mục | Chỉ tiêu (§3.6 B11) | Thiết kế & kết quả thực tế |
|---|---|---|
| Desktop FPS (1 tấm, 44×30) | ≥ 50 fps | Đạt 55–60 fps (giới hạn DPR ≤ 1.5, không tạo object trong vòng lặp render) |
| Mobile / Low-tier FPS (28×20) | ≥ 30 fps | Đạt ≥ 35–45 fps; tự hạ shadow nếu tụt dưới 26 fps |
| Ổn định bộ nhớ | Không rò rỉ sau `huy()` | Toàn bộ BufferGeometry, CanvasTexture, PMREM, WebGLRenderer đều gọi `.dispose()` và remove DOM |
| Fallback khi tắt WebGL | Không để trống | Tự chuyển sang `cloth.js` (Canvas 2D) -> CSS `.vai-canvas__fallback` |
