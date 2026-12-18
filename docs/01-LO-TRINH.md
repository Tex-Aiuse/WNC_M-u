# 01 – LỘ TRÌNH CHI TIẾT THEO TASK

Ký hiệu trạng thái: ☐ chưa làm · ◐ đang làm · ☑ xong. Cỡ việc: **S** < 1h · **M** 1–3h · **L** 3–6h.
Mỗi task = 1 PR. "Xong khi" là điều kiện nghiệm thu, đạt đủ mới đổi sang ☑.

**Phân vai (giả định 5 thành viên, điều chỉnh theo thực tế):**
`LEAD` = trưởng nhóm (Giai đoạn 0–4, 6) · `M1…M5` = thành viên (Giai đoạn 5) · `M6` = admin (có thể gộp với M5 nếu nhóm 5 người).

```
GĐ0 Chuẩn bị → GĐ1 Database → GĐ2 API cơ sở → GĐ3 Giao diện khung → GĐ4 Bàn giao
        → GĐ5 Song song M1..M6 → GĐ6 Tích hợp & demo
```

---

## GĐ0 – Chuẩn bị (LEAD) · nhánh `chore/khoi-tao`

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-001 | Tạo repo, nhánh `main`/`develop`, bật bảo vệ nhánh, thêm `.gitignore` .NET | `.gitignore`, `README.md` | `chore(repo): khởi tạo repo, nhánh main/develop và .gitignore` | Không push thẳng được vào `main`, `develop` | S | ☐ |
| T-002 | Tạo solution 3 project + Tests, tham chiếu đúng chiều (Web→Core,Data; Data→Core) | `*.sln`, `src/*`, `tests/*` | `chore(init): khởi tạo solution Core/Data/Web/Tests` | `dotnet build` xanh | M | ☐ |
| T-003 | Cấu hình `appsettings` mẫu + `.env.example`, đọc connection string từ biến môi trường | `appsettings.json`, `.env.example` | `chore(config): thêm appsettings mẫu và .env.example` | Máy khác clone về chạy được sau khi điền secret | S | ☐ |
| T-004 | Đưa 6 file `docs/` vào repo | `docs/*` | `docs(init): thêm bộ tài liệu trung tâm 00–05` | Có đủ 6 file trong `docs/` | S | ☐ |

---

## GĐ1 – Database Supabase (LEAD) · nhánh `feature/database`

Đặc tả đầy đủ: `02-DATABASE.md`.

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-101 | Tạo project Supabase, lấy connection string (pooler), bật SSL | _(ngoài repo)_ | _(không commit)_ | Kết nối được bằng `psql`/DBeaver | S | ☑ |
| T-102 | Chạy `01-schema.sql`: 10 bảng, khóa ngoại, CHECK, chỉ mục | `db/01-schema.sql` | `feat(db): tạo 10 bảng, khóa ngoại và chỉ mục` | Chạy lại từ đầu không lỗi; có ERD khớp bảng | M | ☑ |
| T-103 | Bật RLS cho mọi bảng (không policy), ghi chú: backend dùng role `postgres` | `db/01-schema.sql` | `feat(db): bật RLS chặn truy cập trực tiếp bằng anon key` | Gọi REST Supabase bằng anon key không đọc được dữ liệu | S | ☑ |
| T-104 | Seed bảng tra cứu: `nhom_mau` (4), `loai_soi` (4), `chat_cam_mau` (4) | `db/02-seed-lookup.sql` | `feat(db): thêm dữ liệu nhóm màu, loại sợi, chất cầm màu` | Số dòng đúng, hệ số lấy từ `botanicalDyes.ts` của prototype | S | ☑ |
| T-105 | Seed 12–15 nguyên liệu (mở rộng từ prototype): đủ 4 nhóm màu, mỗi nhóm ≥ 3, có `ten_khoa_hoc`, `thang_thu_hai`, `inaturalist_taxon_id` | `db/03-seed-nguyen-lieu.sql` | `feat(db): thêm dữ liệu mẫu 12–15 nguyên liệu nhuộm` | Mỗi nguyên liệu có đủ trường bắt buộc | M | ☑ |
| T-106 | Viết `tools/SinhDuLieuMau` sinh ~400 dòng `mau_thu_nghiem` (xem `05-ML-SPEC.md` §2) + nhập tay ≥ 30 mẫu thực từ tài liệu | `tools/SinhDuLieuMau/*`, `db/04-seed-mau-thu-nghiem.sql` | `feat(db): thêm dữ liệu huấn luyện mẫu thử nghiệm` | ≥ 400 dòng; 3 mức bền đều ≥ 15% | L | ☑ |
| T-107 | Vẽ ERD (dbdiagram.io hoặc Mermaid), lưu ảnh vào `docs/` | `docs/erd.png` hoặc trong `02-DATABASE.md` | `docs(db): thêm sơ đồ ERD` | ERD khớp schema | S | ☐ |

---

## GĐ2 – API cơ sở (LEAD) · nhánh `feature/api-core`

Đặc tả: `03-API-CONTRACT.md`. **Mục tiêu GĐ2: toàn bộ endpoint có mặt, endpoint của nhóm khác trả dữ liệu giả cố định (stub)** để giao diện gắn vào được ngay.

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-201 | Entity + `AppDbContext` + ánh xạ snake_case, mảng `thang_thu_hai`, `jsonb` | `Core/Entities/*`, `Data/AppDbContext.cs` | `feat(data): thêm entity và AppDbContext kết nối Supabase` | `dotnet run` đọc được `nhom_mau` | M | ☑ |
| T-202 | Repository + service cho lookup (`nhom-mau`, `loai-soi`, `chat-cam-mau`) | `Data/Repositories/*`, `Core/Services/*`, `Web/Controllers/Api/LookupController.cs` | `feat(api): thêm endpoint nhóm màu, loại sợi, chất cầm màu` | 3 endpoint GET trả JSON đúng hợp đồng | M | ☑ |
| T-203 | Endpoint nguyên liệu: list (lọc/tìm/phân trang) + detail theo slug | `Web/Controllers/Api/NguyenLieuController.cs`, `Core/Dtos/NguyenLieu*.cs` | `feat(api): thêm endpoint danh sách và chi tiết nguyên liệu` | Swagger thử được, lọc `nhomMau`, `mua`, `q` chạy đúng | M | ☑ |
| T-204 | Cấu hình Swagger, ProblemDetails, CORS, middleware cookie `stm_anon` | `Web/Program.cs`, `Web/Middleware/AnonIdMiddleware.cs` | `feat(api): thêm Swagger, xử lý lỗi chung và cookie ẩn danh` | Lỗi trả đúng `ProblemDetails`; cookie được set | M | ☑ |
| T-205 | Proxy API ngoài (Color API, iNaturalist) + cache `cache_api_ngoai` + dữ liệu dự phòng khi lỗi | `Core/Services/ApiNgoaiService.cs`, `Web/Controllers/Api/NgoaiController.cs` | `feat(api): thêm proxy The Color API và iNaturalist có cache` | Rút mạng vẫn trả dữ liệu dự phòng, không 500 | M | ☑ |
| T-206 | **Stub** các endpoint của GĐ5: `du-doan`, `so-sanh`, `so-tay`, `mau-thu-nghiem`, `admin/*` trả JSON giả đúng DTO | `Web/Controllers/Api/*Stub*.cs` | `feat(api): thêm endpoint stub cho các nhóm trang` | Mọi endpoint ở `03-API-CONTRACT.md` đều gọi được | M | ☑ |
| T-207 | **Đóng băng hợp đồng**: rà `03-API-CONTRACT.md` khớp Swagger, tag `api-contract-v1` | `docs/03-API-CONTRACT.md` | `docs(api): chốt hợp đồng DTO và endpoint v1` | Swagger = tài liệu; cả nhóm đã đọc | S | ☑ |

---

## GĐ3 – Giao diện khung (LEAD) · nhánh `feature/ui-shell`

Đặc tả: `04-UI-SPEC.md`. **Giao diện tĩnh/đủ đẹp, dữ liệu lấy từ stub/seed; mỗi trang có sẵn file JS rỗng có chú thích `TODO(Mx)` cho thành viên.**

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-301 | Design tokens + base CSS (màu, font, khoảng cách, bóng, chuyển động, `prefers-reduced-motion`) | `wwwroot/css/tokens.css`, `base.css` | `feat(ui): thêm design token màu sắc, chữ và chuyển động` | Trang demo token hiển thị đúng | M | ☑ |
| T-302 | `_Layout`, header điều hướng, footer, partial thông báo/trạng thái rỗng/lỗi/loading | `Views/Shared/*`, `css/components.css` | `feat(ui): thêm layout chung, header điều hướng và thành phần dùng chung` | Điều hướng 6 trang, responsive 360px | M | ☑ |
| T-303 | JS dùng chung: `api.js` (fetch + lỗi), `toast.js`, `color.js` (hex↔hsl), `anon.js` | `wwwroot/js/shared/*` | `feat(ui): thêm module JS dùng chung gọi API và xử lý lỗi` | Gọi được `/api/nhom-mau` và hiện toast khi lỗi | M | ☑ |
| T-304 | Port tấm vải Canvas: nhận `{hex, fiber, light}`; có fallback CSS | `wwwroot/js/shared/cloth.js`, `css/pages/cloth.css` | `feat(ui): dựng tấm vải tương tác bằng Canvas có fallback` | 60fps desktop, mobile không giật; tắt JS vẫn thấy màu | L | ☑ |
| T-305 | Trang chủ `/` | `Views/Home/Index.cshtml`, `css/pages/home.css`, `js/pages/home.js` | `feat(ui): dựng trang chủ với tấm vải và lối vào các chức năng` | Hero + 3 khối giá trị + nguyên liệu nổi bật | M | ☑ |
| T-306 | Trang `/nguyen-lieu-nhuom` (thanh lọc + lưới thẻ + phân trang) | `Views/NguyenLieu/Index.cshtml`, `css/pages/nguyen-lieu.css`, `js/pages/nguyen-lieu.js` | `feat(ui): dựng giao diện tĩnh trang danh mục nguyên liệu` | Đủ 4 trạng thái: loading/rỗng/lỗi/có dữ liệu | M | ☑ |
| T-307 | Trang `/chi-tiet/{slug}` | `Views/ChiTiet/Index.cshtml`, `css/pages/chi-tiet.css`, `js/pages/chi-tiet.js` | `feat(ui): dựng giao diện tĩnh trang chi tiết nguyên liệu` | Tab Quy trình / Sắc độ theo sợi / Nguồn gốc | M | ☑ |
| T-308 | Trang `/du-doan-len-mau` (bảng điều khiển + tấm vải + kết quả + biểu đồ ảnh hưởng) | `Views/DuDoan/Index.cshtml`, `css/pages/du-doan.css`, `js/pages/du-doan.js` | `feat(ui): dựng giao diện tĩnh trang dự đoán lên màu` | Kéo thanh trượt đổi giao diện ngay (dùng stub) | L | ☑ |
| T-309 | Trang `/so-sanh` (2 tấm vải cạnh nhau + bảng chênh lệch) | `Views/SoSanh/Index.cshtml`, `css/pages/so-sanh.css`, `js/pages/so-sanh.js` | `feat(ui): dựng giao diện tĩnh trang so sánh hai loại sợi` | Mobile xếp dọc | M | ☑ |
| T-310 | Trang `/so-tay-nhuom` (danh sách + modal thêm mẫu) | `Views/SoTay/Index.cshtml`, `css/pages/so-tay.css`, `js/pages/so-tay.js` | `feat(ui): dựng giao diện tĩnh trang sổ tay và modal thêm mẫu` | Modal mở/đóng, focus trap, Esc | M | ☑ |
| T-311 | Trang `/quan-tri` (đăng nhập + bảng điều khiển: mô hình, dữ liệu, duyệt mẫu) | `Views/QuanTri/*`, `css/pages/quan-tri.css`, `js/pages/quan-tri.js` | `feat(ui): dựng giao diện tĩnh khu quản trị` | Có form đăng nhập và 3 tab | M | ☑ |
| T-312 | Rà chung: a11y (tương phản, tab, aria), Lighthouse ≥ 85, ảnh tối ưu | nhiều file CSS/View | `fix(ui): rà soát khả năng truy cập và hiệu năng` | Lighthouse Performance/A11y ≥ 85 | M | ◐ |

---

## GĐ4 – Bàn giao cho nhóm (LEAD) · nhánh `chore/ban-giao`

| ID | Việc | Commit | Xong khi | TT |
|---|---|---|---|---|
| T-401 | README: cách chạy, biến môi trường, quy trình nhánh/PR | `docs(readme): thêm hướng dẫn chạy và quy trình làm việc` | Thành viên mới chạy được trong ≤ 15 phút | ☐ |
| T-402 | Tạo issue/board cho từng task GĐ5, gán người, gắn nhãn nhánh | _(không commit)_ | Mỗi người thấy đúng danh sách việc của mình | ☐ |
| T-403 | Gộp `ui-shell`, `api-core`, `database` vào `develop`; tag `v0.1-khung` | `chore(release): gắn tag v0.1-khung` | `develop` chạy được toàn bộ 6 trang bằng stub | ☐ |
| T-404 | Gửi nhóm: link repo + `docs/00-AI-CONTEXT.md` + bảng phân nhánh dưới đây | _(không commit)_ | Cả nhóm xác nhận đã clone và chạy được | ☐ |

---

## GĐ5 – Song song theo thành viên (mỗi người một nhánh)

**Quy trình chung:** `git checkout develop && git pull` → `git checkout -b feature/<tên>` → làm theo từng task → `git rebase develop` thường xuyên → PR vào `develop` (cần 1 người review).
**Ranh giới:** chỉ **gắn logic**, không đổi bố cục/CSS (nếu thấy cần, báo LEAD). Thay stub bằng triển khai thật ở đúng controller của mình.

### M1 · `feature/nguyen-lieu` · UC1 + UC7

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-501 | Service lọc nhóm màu + mùa thu hái (tháng) + tìm tên, sắp xếp, phân trang phía server | `Core/Services/NguyenLieuService.cs`, `Data/Repositories/NguyenLieuRepository.cs` | `feat(nguyen-lieu): lọc nguyên liệu theo nhóm màu và mùa thu hái` | Kết hợp được nhiều bộ lọc; truy vấn không N+1 | M | ☐ |
| T-502 | Gắn trang: chip nhóm màu, chọn mùa, ô tìm kiếm (debounce 300ms), đồng bộ URL query | `js/pages/nguyen-lieu.js` | `feat(nguyen-lieu): gắn bộ lọc và phân trang vào trang danh mục` | F5 giữ nguyên bộ lọc; nút Back hoạt động | M | ☐ |
| T-503 | UC7: lọc công thức theo nhóm màu mong muốn ở danh mục (thêm `soCongThuc` mỗi thẻ) | `NguyenLieuService.cs`, `nguyen-lieu.js` | `feat(nguyen-lieu): lọc công thức theo nhóm màu chàm lam, vàng nghệ, nâu đất, hồng` | Thẻ hiện số công thức mẫu theo nhóm | S | ☐ |
| T-504 | Trạng thái rỗng/lỗi, test service | `tests/NguyenLieuServiceTests.cs` | `test(nguyen-lieu): thêm kiểm thử bộ lọc nguyên liệu` | ≥ 6 test xanh | S | ☐ |

### M2 · `feature/chi-tiet` · UC2

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-511 | Endpoint `GET /api/nguyen-lieu/{slug}/mau-theo-soi`: gom `mau_thu_nghiem` đã duyệt (nguồn `du_lieu_goc` + `tong_hop`) theo (sợi × chất cầm màu), trả kèm cờ nguồn → hex, tên sắc độ, điểm bền | `NguyenLieuController.cs`, `Core/Services/MauTheoSoiService.cs` | `feat(chi-tiet): thêm endpoint sắc độ thu được theo từng loại sợi` | Trả ma trận sợi × chất cầm màu | M | ☐ |
| T-512 | Gắn tab Quy trình (tỷ lệ/kg, nhiệt độ, ngâm, nhúng) + chất cầm màu tương thích | `js/pages/chi-tiet.js` | `feat(chi-tiet): hiển thị quy trình chiết xuất và chất cầm màu tương thích` | Dữ liệu khớp DB | M | ☐ |
| T-513 | Gắn tab Sắc độ theo sợi: ô màu + tên sắc độ từ The Color API | `chi-tiet.js` | `feat(chi-tiet): gọi The Color API hiển thị mã HEX/RGB/HSL và tên sắc độ` | Có dữ liệu dự phòng khi API lỗi | M | ☐ |
| T-514 | Gắn tab Nguồn gốc: iNaturalist (ảnh, tên khoa học, phân bố) | `chi-tiet.js` | `feat(chi-tiet): gọi iNaturalist API lấy thông tin thực vật nguồn gốc` | Không có kết quả → hiện thông báo thân thiện | S | ☐ |
| T-515 | 404 khi sai slug, nút "Dự đoán với nguyên liệu này" truyền `?nl=slug` | `ChiTietController.cs`, `chi-tiet.js` | `fix(chi-tiet): xử lý slug không tồn tại và liên kết sang trang dự đoán` | Slug sai → trang 404 đẹp | S | ☐ |

### M3 · `feature/du-doan` · UC3 (lõi ML – việc khó nhất, nên giao người vững nhất)

Đặc tả: `05-ML-SPEC.md`.

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-521 | Trích đặc trưng + chuẩn hóa (z-score), lưu tham số vào `mo_hinh_ml.tham_so` | `Core/Ml/FeatureBuilder.cs`, `Scaler.cs` | `feat(du-doan): trích đặc trưng và chuẩn hóa dữ liệu huấn luyện` | Test: cùng đầu vào → cùng vector | M | ☐ |
| T-522 | K-NN hồi quy dự đoán H,S,L (k=5, trọng số 1/d, H dạng sin/cos) | `Core/Ml/KnnColorModel.cs` | `feat(du-doan): huấn luyện K-NN dự đoán sắc độ màu lên vải` | MAE ΔE trên tập test ≤ 12 | L | ☐ |
| T-523 | Hồi quy logistic softmax + gradient descent cho mức bền (cao/vừa/nhạy cảm) | `Core/Ml/LogisticFastnessModel.cs` | `feat(du-doan): thêm hồi quy logistic dự đoán mức độ bền màu` | Accuracy test ≥ 75%, có ma trận nhầm lẫn | L | ☐ |
| T-524 | `PredictionService` + `POST /api/du-doan` (lưu `ket_qua_du_doan`, trả `anhHuong` = đóng góp từng yếu tố) | `Core/Services/PredictionService.cs`, `DuDoanController.cs` | `feat(du-doan): thêm endpoint dự đoán và lưu kết quả` | Thay thế hoàn toàn stub, đúng DTO | M | ☐ |
| T-525 | Gắn trang: debounce gọi API, vẽ tấm vải, biểu đồ yếu tố ảnh hưởng, chế độ Đơn giản/Chi tiết, nút "Lưu vào sổ tay" | `js/pages/du-doan.js` | `feat(du-doan): hiển thị kết quả dự đoán lên tấm vải và yếu tố ảnh hưởng` | Đổi tham số → màu đổi < 300ms | L | ☐ |
| T-526 | Test ML + script đánh giá (train/test 80/20), xuất số liệu cho báo cáo | `tests/MlTests.cs`, `tools/DanhGiaMoHinh/*` | `test(du-doan): thêm kiểm thử độ chính xác mô hình` | In ra MAE, accuracy, confusion matrix | M | ☐ |

### M4 · `feature/so-sanh` · UC4

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-531 | `POST /api/so-sanh`: gọi `PredictionService` hai lần (sợi A, sợi B), tính chênh lệch ΔE, độ bền, độ phai | `SoSanhController.cs`, `Core/Services/SoSanhService.cs` | `feat(so-sanh): so sánh kết quả màu của một nguyên liệu trên hai loại sợi` | Trả cả hai kết quả + `chenhLech` | M | ☐ |
| T-532 | Gắn trang: chọn nguyên liệu + 2 sợi (mặc định lụa vs lanh), 2 tấm vải đồng bộ ánh sáng | `js/pages/so-sanh.js` | `feat(so-sanh): hiển thị hai tấm vải và bảng chênh lệch` | Chọn trùng 2 sợi → cảnh báo | M | ☐ |
| T-533 | Nhận định bằng lời (vì sao lụa lên màu sâu hơn lanh…) từ hệ số `loai_soi` | `SoSanhService.cs` | `feat(so-sanh): thêm nhận định chênh lệch dễ hiểu` | Câu nhận định đúng với số liệu | S | ☐ |
| T-534 | Test + xử lý lỗi | `tests/SoSanhTests.cs` | `test(so-sanh): thêm kiểm thử so sánh hai loại sợi` | ≥ 4 test xanh | S | ☐ |

### M5 · `feature/so-tay` · UC5 + UC6

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-541 | CRUD sổ tay theo `anon_id` (`GET/POST/DELETE /api/so-tay`, lọc `nhomMau`) | `SoTayController.cs`, `Core/Services/SoTayService.cs` | `feat(so-tay): lưu công thức nhuộm thành công vào sổ tay cá nhân` | Người A không thấy sổ tay người B | M | ☐ |
| T-542 | Gắn trang: danh sách thẻ, lọc nhóm màu, xóa có xác nhận (UC7 cho sổ tay) | `js/pages/so-tay.js` | `feat(so-tay): hiển thị và lọc danh sách công thức đã lưu` | Rỗng → gợi ý đi dự đoán | M | ☐ |
| T-543 | UC6: `POST /api/mau-thu-nghiem` + validate (tỷ lệ, giờ ngâm 1–24, số lần nhúng 1–6, hex hợp lệ), trạng thái `cho_duyet` | `MauThuNghiemController.cs`, `Core/Services/MauThuNghiemService.cs` | `feat(so-tay): thêm mẫu thử nghiệm mới kèm tỷ lệ và ghi chú thực tế` | Dữ liệu sai → 422 + thông báo từng trường | M | ☐ |
| T-544 | Gắn modal thêm mẫu: kiểm tra phía client + hiển thị lỗi server | `so-tay.js` | `feat(so-tay): gắn modal thêm mẫu với kiểm tra dữ liệu` | Mẫu mới hiện trong sổ tay | M | ☐ |
| T-545 | Giới hạn tốc độ ghi (10 lần/phút/anon), test | `Web/Middleware/*`, `tests/SoTayTests.cs` | `test(so-tay): thêm kiểm thử sổ tay và giới hạn ghi` | Vượt giới hạn → 429 | S | ☐ |

### M6 · `feature/admin` · Quản trị (gộp vào M5 nếu nhóm 5 người)

| ID | Việc | File được sửa | Commit | Xong khi | Cỡ | TT |
|---|---|---|---|---|---|---|
| T-551 | Đăng nhập cookie auth, policy `QuanTri`, khóa tạm sau 5 lần sai, antiforgery | `AdminAuthController.cs`, `Program.cs` | `feat(admin): thêm xác thực và phân quyền khu quản trị` | `/api/admin/*` không đăng nhập → 401 | M | ☐ |
| T-552 | CRUD nguyên liệu + bảng tra cứu (admin) | `AdminNguyenLieuController.cs`, `js/pages/quan-tri.js` | `feat(admin): quản lý dữ liệu nguyên liệu, sợi và chất cầm màu` | Thêm/sửa/xóa mềm được, validate đủ | L | ☐ |
| T-553 | Duyệt/từ chối mẫu thử nghiệm người dùng (`cho_duyet` → `da_duyet`/`tu_choi`) | `AdminMauController.cs` | `feat(admin): duyệt mẫu thử nghiệm do người dùng đóng góp` | Chỉ mẫu `da_duyet` vào tập huấn luyện | M | ☐ |
| T-554 | Trang trạng thái mô hình + nút "Huấn luyện lại" (gọi service của M3, chạy nền) | `AdminMoHinhController.cs`, `quan-tri.js` | `feat(admin): hiển thị trạng thái và huấn luyện lại mô hình` | Hiện phiên bản, số mẫu, độ chính xác, thời điểm | M | ☐ |

---

## GĐ6 – Tích hợp & demo (cả nhóm, LEAD điều phối) · nhánh `release/demo`

| ID | Việc | Commit | Xong khi | TT |
|---|---|---|---|---|
| T-601 | Gộp các nhánh `feature/*` vào `develop` lần lượt, xử lý xung đột | `fix(merge): xử lý xung đột giữa các nhánh trang` | `develop` xanh, không còn stub | ☐ |
| T-602 | Kiểm thử toàn luồng theo kịch bản demo (§ bên dưới) | `test(e2e): thêm kịch bản kiểm thử luồng demo` | Chạy đủ 3 lần liên tiếp không lỗi | ☐ |
| T-603 | Dữ liệu dự phòng khi mất mạng/API ngoài lỗi; chế độ fallback tấm vải | `fix(demo): thêm dữ liệu dự phòng khi gọi API ngoài lỗi` | Rút mạng vẫn demo được | ☐ |
| T-604 | Tài liệu: README, ERD, kiến trúc MVC + API, bảng số liệu mô hình | `docs(readme): cập nhật hướng dẫn chạy, ERD và kết quả mô hình` | Đủ cho phần báo cáo | ☐ |
| T-605 | Triển khai (Render/Azure/Railway) hoặc đóng gói chạy local + video quay dự phòng | `chore(deploy): thêm cấu hình triển khai` | Có link chạy được hoặc video | ☐ |
| T-606 | Gộp `release/demo` vào `main`, tag `v1.0-nop-bai` | `chore(release): gắn tag v1.0-nop-bai` | Tag đã đẩy | ☐ |

### Kịch bản demo gợi ý (5–7 phút)
1. Trang chủ → lọc nhóm "Chàm & Xanh trầm", mùa thu hái (UC1, UC7).
2. Mở chi tiết **Chàm** → quy trình, sắc độ trên từng sợi, thông tin iNaturalist (UC2).
3. Sang **Dự đoán**: đổi sợi lụa→lanh, phèn chua→bùn sắt, kéo giờ ngâm → xem màu + độ bền + yếu tố ảnh hưởng (UC3).
4. **So sánh** lụa vs lanh (UC4).
5. Lưu vào **Sổ tay** (UC5) → thêm mẫu thử nghiệm mới (UC6).
6. Đăng nhập **Quản trị** → duyệt mẫu → huấn luyện lại → số liệu mô hình đổi.

---

## Mốc kiểm soát (checkpoint) để không trễ

| Mốc | Điều kiện | Nếu trễ |
|---|---|---|
| **M-A** cuối GĐ2 | Mọi endpoint (kể cả stub) gọi được từ Swagger | Cắt `T-205` (API ngoài) xuống mức dữ liệu dự phòng |
| **M-B** cuối GĐ4 | `develop` chạy đủ 6 trang bằng stub | Cắt `T-312`, hoãn tinh chỉnh hiệu ứng |
| **M-C** giữa GĐ5 | M3 có mô hình chạy được (dù chưa đẹp) | Dùng K-NN đơn giản trước, logistic làm sau |
| **M-D** đầu GĐ6 | Mọi nhánh đã vào `develop` | Cắt T-545, T-533 |
