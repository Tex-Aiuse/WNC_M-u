# 03 – HỢP ĐỒNG API v1

Đây là **nguồn sự thật** cho cả backend và giao diện. Muốn đổi → PR riêng `docs(api): …` và báo cả nhóm.

## 0. Quy ước chung

- Gốc: `/api`. JSON **camelCase**. Thời gian ISO 8601 UTC.
- Mã tra cứu dùng **`ma`** (chuỗi), không dùng id số, ví dụ `"loaiSoi": "lua"`.
- Lỗi theo **ProblemDetails** (RFC 7807), thêm `errors` khi 422:
  ```json
  { "type": "validation", "title": "Dữ liệu không hợp lệ", "status": 422,
    "errors": { "gioNgam": ["Giờ ngâm phải từ 1 đến 24"] } }
  ```
- Mã trạng thái: 200 · 201 · 204 · 400 · 401 · 403 · 404 · 422 · 429 · 500.
- Người dùng ẩn danh: cookie `stm_anon` do server tự cấp; **client không gửi `anonId` trong body**.
- Phân trang: `?trang=1&kichThuoc=12` → `{ "items": [...], "trang": 1, "kichThuoc": 12, "tongSo": 37 }`.

### Bảng mã dùng chung

| Trường | Giá trị hợp lệ |
|---|---|
| `nhomMau` | `cham-xanh` · `vang-nghe` · `nau-dat` · `hong-tim` |
| `loaiSoi` | `lua` · `lanh` · `cotton` · `gai` |
| `chatCamMau` | `phen-chua` · `nuoc-tro` · `bun-sat` · `khong` |
| `mucBen` | `cao` · `vua` · `nhay_cam` |
| `anhSang` (giao diện) | `ban-ngay` · `sang-som` · `den-vang` |

## 1. Tra cứu (công khai) – LEAD, GĐ2

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/nhom-mau` | Danh sách nhóm màu |
| GET | `/api/loai-soi` | Danh sách sợi + hệ số vật lý |
| GET | `/api/chat-cam-mau` | Danh sách chất cầm màu |

```json
// GET /api/loai-soi → 200
[{ "ma": "lua", "ten": "Lụa tơ tằm", "moTa": "…", "heSoHapThu": 1.08, "diemCongBen": 6,
   "doBong": 0.72, "doCung": 0.22, "doTho": 0.14, "buocDet": 3.5 }]
```

## 2. Nguyên liệu – LEAD (GĐ2), M1 mở rộng, M2 thêm `mau-theo-soi`

### `GET /api/nguyen-lieu`
Query: `nhomMau` · `mua` (tháng 1–12) · `q` · `sapXep` (`ten`|`moiNhat`|`benNhat`) · `trang` · `kichThuoc`

```json
{ "items": [{
    "slug": "cham", "ten": "Chàm", "tenKhoaHoc": "Indigofera tinctoria",
    "boPhanDung": "lá", "nhomMau": "cham-xanh", "maHexGoc": "#2F4A6D",
    "tomTat": "…", "mucBen": "cao", "thangThuHai": [8, 9, 10], "soCongThuc": 14
  }], "trang": 1, "kichThuoc": 12, "tongSo": 13 }
```

### `GET /api/nguyen-lieu/{slug}` → 200 | 404
```json
{ "slug": "cham", "ten": "Chàm", "tenKhoaHoc": "Indigofera tinctoria",
  "boPhanDung": "lá", "vungMien": "Trung du miền núi phía Bắc",
  "nhomMau": "cham-xanh", "maHexGoc": "#2F4A6D",
  "tomTat": "…", "cauChuyen": "…", "dacDiemSacDo": "…", "camGiacBeMat": "…", "luuYChamSoc": "…",
  "quyTrinh": { "chatCamMauMacDinh": "phen-chua", "gioNgam": 6, "soLanNhung": 3,
                "tyLeTrenKg": "…", "khoangNhietDo": "70–85°C", "ghiChuCamMau": "…" },
  "diemBenCoSo": 78, "mucBen": "cao", "thangThuHai": [8, 9, 10],
  "inaturalistTaxonId": 12345, "anhUrl": "/img/cham.jpg" }
```

### `GET /api/nguyen-lieu/{slug}/mau-theo-soi` (M2)
```json
{ "slug": "cham",
  "maTran": [{ "loaiSoi": "lua", "chatCamMau": "phen-chua",
                "maHex": "#2A4F8A", "tenSacDo": "Xanh chàm sâu", "diemBen": 84,
                "mucBen": "cao", "soMau": 9, "soMauThat": 2 }] }
```
`soMauThat` = số mẫu nguồn `du_lieu_goc`; bằng 0 thì giao diện gắn nhãn "Dữ liệu tổng hợp".

## 3. API ngoài (qua backend) – LEAD, GĐ2

| Method | Đường dẫn | Nguồn | Cache |
|---|---|---|---|
| GET | `/api/ngoai/mau/{hex}` (hex không có `#`) | The Color API | 30 ngày |
| GET | `/api/ngoai/thuc-vat/{taxonId}` | iNaturalist | 7 ngày |

```json
// GET /api/ngoai/mau/2F4A6D → 200
{ "hex": "#2F4A6D", "rgb": { "r": 47, "g": 74, "b": 109 },
  "hsl": { "h": 213, "s": 40, "l": 31 }, "tenSacDo": "Yale Blue", "nguon": "thecolorapi", "laDuPhong": false }

// GET /api/ngoai/thuc-vat/12345 → 200
{ "taxonId": 12345, "tenKhoaHoc": "Indigofera tinctoria", "tenPhoBien": "True indigo",
  "anhUrl": "https://…", "gioiThieu": "…", "nguon": "inaturalist", "laDuPhong": false }
```
Khi API ngoài lỗi/timeout (3 giây) → trả bản cache hoặc dữ liệu dự phòng với `"laDuPhong": true`, **không** trả 5xx.

## 4. Dự đoán – M3 (GĐ5)

### `POST /api/du-doan` → 200 | 422
```json
// Request
{ "nguyenLieu": "cham", "loaiSoi": "lua", "chatCamMau": "phen-chua",
  "gioNgam": 6, "soLanNhung": 3, "mucPhoiSang": 3 }
```
Ràng buộc: `gioNgam` 1–24 · `soLanNhung` 1–6 · `mucPhoiSang` 1–5 (1 = trong bóng râm, 5 = giặt/phơi nắng thường xuyên).

```json
// Response
{ "id": "uuid", "moHinh": "v1",
  "maHex": "#2A4F8A", "maHexPhaiMau": "#5B7BA8", "tenSacDo": "Xanh chàm sâu",
  "moTaThiGiac": "…",
  "diemBen": 82, "mucBen": "cao", "xacSuatBen": { "cao": 0.78, "vua": 0.19, "nhay_cam": 0.03 },
  "tiLeGiuMauPhanTram": 71,
  "loiKhuyenChamSoc": "…",
  "anhHuong": [{ "yeuTo": "Chất cầm màu", "phanTram": 34, "giaiThich": "…" },
               { "yeuTo": "Loại sợi", "phanTram": 27, "giaiThich": "…" },
               { "yeuTo": "Số lần nhúng", "phanTram": 22, "giaiThich": "…" },
               { "yeuTo": "Giờ ngâm & ánh nắng", "phanTram": 17, "giaiThich": "…" }],
  "vatLySoi": { "doRu": "Rủ mềm", "doBong": "Óng nhẹ" } }
```
`anhHuong[].phanTram` cộng lại = 100.

## 5. So sánh – M4

### `POST /api/so-sanh` → 200 | 422
```json
// Request
{ "nguyenLieu": "cham", "soiA": "lua", "soiB": "lanh", "chatCamMau": "phen-chua",
  "gioNgam": 6, "soLanNhung": 3, "mucPhoiSang": 3 }

// Response
{ "a": { /* cùng cấu trúc phản hồi của /api/du-doan, loaiSoi = "lua" */ },
  "b": { /* … loaiSoi = "lanh" */ },
  "chenhLech": { "deltaE": 9.4, "diemBen": 7, "doPhai": 5,
                 "nhanDinh": "Lụa bắt màu sâu và bền hơn lanh khoảng 7 điểm …" } }
```
`soiA` ≠ `soiB`, nếu trùng → 422.

## 6. Sổ tay & mẫu thử nghiệm – M5

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/so-tay?nhomMau=` | Danh sách công thức của cookie hiện tại, mới nhất trước |
| POST | `/api/so-tay` | Lưu công thức → 201 |
| DELETE | `/api/so-tay/{id}` | Xóa (chỉ của chính mình, sai chủ → 404) → 204 |
| POST | `/api/mau-thu-nghiem` | Đóng góp mẫu thử nghiệm → 201, `trangThai = "cho_duyet"` |

```json
// POST /api/so-tay
{ "tieuDe": "Chàm trên lụa – lần 1", "nguyenLieu": "cham", "loaiSoi": "lua",
  "chatCamMau": "phen-chua", "gioNgam": 6, "soLanNhung": 3, "mucPhoiSang": 3,
  "ketQuaDuDoanId": "uuid-hoac-null", "ghiChuCaNhan": "Nhúng thêm lần 4 thì ra màu đậm hơn" }

// 201 / GET item
{ "id": "uuid", "tieuDe": "…", "nguyenLieu": { "slug": "cham", "ten": "Chàm", "nhomMau": "cham-xanh" },
  "loaiSoi": "lua", "chatCamMau": "phen-chua", "gioNgam": 6, "soLanNhung": 3, "mucPhoiSang": 3,
  "maHexDuDoan": "#2A4F8A", "tenSacDo": "Xanh chàm sâu", "mucBen": "cao",
  "ghiChuCaNhan": "…", "taoLuc": "2026-12-18T05:00:00Z" }

// POST /api/mau-thu-nghiem
{ "nguyenLieu": "cham", "loaiSoi": "lua", "chatCamMau": "phen-chua",
  "gioNgam": 6, "soLanNhung": 3, "mucPhoiSang": 3,
  "tyLeGhiChu": "1 kg lá chàm / 1 kg vải", "maHexKetQua": "#2B4E88",
  "diemBen": 80, "ghiChu": "Nhuộm ngày nắng, vải phơi 2 giờ" }
```
Giới hạn ghi: 10 request/phút/`stm_anon` → 429.

## 7. Quản trị – M6 (cần đăng nhập, policy `QuanTri`)

| Method | Đường dẫn | Mô tả |
|---|---|---|
| POST | `/api/admin/dang-nhap` | `{ "email", "matKhau" }` → set cookie phiên, 401 nếu sai |
| POST | `/api/admin/dang-xuat` | Xóa phiên → 204 |
| GET | `/api/admin/toi` | Thông tin admin hiện tại |
| GET/POST/PUT/DELETE | `/api/admin/nguyen-lieu[/{id}]` | CRUD nguyên liệu (xóa mềm) |
| GET | `/api/admin/mau-thu-nghiem?trangThai=cho_duyet` | Hàng đợi duyệt |
| PATCH | `/api/admin/mau-thu-nghiem/{id}` | `{ "trangThai": "da_duyet" \| "tu_choi" }` |
| GET | `/api/admin/mo-hinh` | Trạng thái mô hình đang dùng |
| POST | `/api/admin/mo-hinh/huan-luyen` | Huấn luyện lại (chạy nền) → 202 |

```json
// GET /api/admin/mo-hinh
{ "phienBan": "v3", "thuatToan": "knn-hoi-quy + logistic-softmax", "soMau": 436,
  "maeMau": 8.7, "doChinhXac": 0.82, "huanLuyenLuc": "2026-12-18T05:00:00Z", "dangHuanLuyen": false }
```

## 8. Trang MVC (trả HTML)

| Đường dẫn | Controller.Action | View |
|---|---|---|
| `/` | `Home.Index` | `Views/Home/Index.cshtml` |
| `/nguyen-lieu-nhuom` | `NguyenLieu.Index` | `Views/NguyenLieu/Index.cshtml` |
| `/chi-tiet/{slug}` | `ChiTiet.Index` | `Views/ChiTiet/Index.cshtml` |
| `/du-doan-len-mau?nl=&soi=&cm=` | `DuDoan.Index` | `Views/DuDoan/Index.cshtml` |
| `/so-sanh` | `SoSanh.Index` | `Views/SoSanh/Index.cshtml` |
| `/so-tay-nhuom` | `SoTay.Index` | `Views/SoTay/Index.cshtml` |
| `/quan-tri` | `QuanTri.Index` | `Views/QuanTri/Index.cshtml` (chuyển hướng đăng nhập nếu chưa có phiên) |

## 9. Checklist khi thêm/đổi endpoint
- [ ] Đã sửa file này · [ ] DTO ở `Core/Dtos` khớp · [ ] Swagger hiển thị đúng · [ ] Có test ít nhất 1 trường hợp lỗi 422/404.
