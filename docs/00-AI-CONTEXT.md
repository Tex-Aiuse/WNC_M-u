# 00 – AI CONTEXT (đọc file này đầu tiên)

> File trung tâm. Bất kỳ AI hoặc thành viên nào tiếp quản công việc chỉ cần đọc file này + đúng 1 task trong `01-LO-TRINH.md` là đủ để làm tiếp, không cần đọc lại toàn bộ lịch sử chat.

## 1. Dự án là gì

**Sắc Thảo Mộc** – cổng khám phá nhuộm màu thực vật tự nhiên và **dự đoán sắc độ / độ bền màu** trên vải.
Người dùng chọn nguyên liệu (chàm, củ nâu, lá bàng, vỏ lựu, hoa cúc…), loại sợi, chất cầm màu, thời gian ngâm → hệ thống dự đoán màu lên vải + độ bền, hiển thị trên một **tấm vải tương tác (Canvas)**.

- Môn học yêu cầu: ≥ 6 use case (có use case xem dự đoán), đa trang, có dữ liệu + thuật toán ML, không thiên về quản lý/thương mại, (tùy chọn) data mining từ API công khai.
- Actor: **Người nhuộm / thiết kế vải thủ công** (khách vãng lai, không cần tài khoản), **Người lưu trữ công thức** (dùng sổ tay), **Quản trị viên** (có đăng nhập).

## 2. Quyết định đã chốt (không tự đổi nếu chưa hỏi trưởng nhóm)

| Hạng mục | Quyết định |
|---|---|
| Backend | ASP.NET Core 10, MVC (Razor) + Web API trong cùng solution |
| Kiến trúc | 3 project: `Core` (entity, DTO, service, ML) · `Data` (EF Core, repository) · `Web` (MVC + API controller) + `Tests` |
| Database | Supabase PostgreSQL, truy cập bằng **EF Core + Npgsql** qua connection string (không dùng supabase-js) |
| Kiểu dữ liệu enum | Dùng `text` + `CHECK`, **không** dùng enum Postgres (EF Core đỡ phức tạp) |
| Front-end | Razor + CSS thuần (biến CSS) + JS module thuần (ES modules). **Không** React, không Tailwind build |
| Tấm vải | Canvas 2D, port từ `InteractiveClothCanvas.tsx` của prototype, có fallback tĩnh (CSS gradient) |
| ML | Tự cài đặt bằng C# (không ML.NET để dễ giải thích khi bảo vệ): **K-NN hồi quy** cho màu, **hồi quy logistic (softmax) + gradient descent** cho mức bền màu |
| Người dùng ẩn danh | Cookie `stm_anon` (GUID, HttpOnly) gắn với sổ tay và mẫu thử nghiệm. Không đăng ký tài khoản cho khách |
| Admin | Bảng `quan_tri_vien`, mật khẩu băm bằng `PasswordHasher`, cookie auth, policy `QuanTri` |
| API ngoài | The Color API (HEX/RGB/HSL + tên sắc độ), iNaturalist API (thực vật). Gọi **qua backend**, có cache bảng `cache_api_ngoai` + dữ liệu dự phòng khi lỗi mạng |
| Ngôn ngữ | Giao diện và tên bảng/cột bằng tiếng Việt không dấu (snake_case); tên class C# tiếng Việt không dấu PascalCase |

## 3. Cấu trúc thư mục

```
SacThaoMoc/
├─ docs/                      ← các file trung tâm (00 → 05)
├─ db/
│  ├─ 01-schema.sql
│  ├─ 02-seed-lookup.sql
│  ├─ 03-seed-nguyen-lieu.sql
│  └─ 04-seed-mau-thu-nghiem.sql      (sinh bằng tools/SinhDuLieuMau)
├─ tools/SinhDuLieuMau/       ← console app sinh dữ liệu huấn luyện
├─ src/
│  ├─ SacThaoMoc.Core/        Entities/ Dtos/ Services/ Ml/
│  ├─ SacThaoMoc.Data/        AppDbContext, Repositories/, Migrations/ (nếu dùng)
│  └─ SacThaoMoc.Web/
│     ├─ Controllers/         (MVC: trả View)
│     ├─ Controllers/Api/     (Web API: trả JSON)
│     ├─ Views/               Shared/_Layout, từng trang
│     └─ wwwroot/
│        ├─ css/              tokens.css, base.css, components.css, pages/*.css
│        ├─ js/shared/        api.js, anon.js, toast.js, cloth.js, color.js
│        └─ js/pages/         home.js, nguyen-lieu.js, chi-tiet.js, du-doan.js, so-sanh.js, so-tay.js, quan-tri.js
└─ tests/SacThaoMoc.Tests/
```

## 4. Quy ước

- **Nhánh:** `main` ← `develop` ← `feature/*`. Không push thẳng `main`/`develop`.
- **Commit:** một dòng, `loại(phạm vi): mô tả tiếng Việt`. Loại: `feat fix refactor chore docs test`.
  Ví dụ: `feat(du-doan): huấn luyện K-NN dự đoán sắc độ màu lên vải`
- **Mỗi task = 1 PR nhỏ** (≤ 400 dòng đổi nếu có thể), tiêu đề PR = commit chính.
- **Thành viên trang chỉ sửa file thuộc trang của mình** (xem cột "File được sửa" ở `01-LO-TRINH.md`). Cần sửa file dùng chung (`shared/`, `_Layout`, DTO) → báo trưởng nhóm.
- **Không đổi hợp đồng API** (`03-API-CONTRACT.md`) tùy tiện; muốn đổi thì sửa file đó trong PR riêng `docs(api): …` và báo cả nhóm.
- **Bí mật:** connection string, mật khẩu admin chỉ để trong `appsettings.Development.json`/biến môi trường, không commit.

## 5. Khi AI sắp hết token / đổi người làm

**Quy tắc bàn giao (làm trước khi dừng):**
1. Commit những gì đang chạy được (kể cả dở, ghi `wip`).
2. Thêm 1 dòng vào mục **Nhật ký bàn giao** bên dưới.
3. Cập nhật trạng thái task ở `01-LO-TRINH.md` (☐ → ◐ → ☑).

**Prompt mẫu để mở phiên AI mới:**

```
Bạn đang tiếp tục dự án "Sắc Thảo Mộc". Hãy đọc docs/00-AI-CONTEXT.md và đúng task <T-xxx>
trong docs/01-LO-TRINH.md. Chỉ đọc thêm file đặc tả liên quan (02 DB / 03 API / 04 UI / 05 ML)
nếu task yêu cầu. Chỉ sửa các file ở cột "File được sửa". Làm xong báo: file đã đổi,
cách kiểm tra, commit gợi ý (1 dòng, tiếng Việt). Không refactor ngoài phạm vi.
```

**Mẹo tiết kiệm token:** mỗi phiên chỉ giao **1 task**; dán kèm file đặc tả liên quan thay vì cả repo; yêu cầu AI trả về file hoàn chỉnh nhỏ thay vì diff dài.

### Nhật ký bàn giao (thêm dòng mới ở trên cùng)

| Ngày | Người/AI | Task | Trạng thái | Việc còn dở / lưu ý |
|---|---|---|---|---|
| _(điền)_ | | | | |

## 6. Bản đồ use case → trang → dữ liệu → API

| UC | Mô tả | Trang | Bảng chính | API chính | Nhánh |
|---|---|---|---|---|---|
| UC1 | Tra cứu nguyên liệu theo nhóm màu và mùa thu hái | `/nguyen-lieu-nhuom` | `nguyen_lieu`, `nhom_mau` | `GET /api/nguyen-lieu` | `feature/nguyen-lieu` |
| UC2 | Xem quy trình chiết xuất, chất cầm màu, sắc độ theo sợi | `/chi-tiet/{slug}` | `nguyen_lieu`, `mau_thu_nghiem` | `GET /api/nguyen-lieu/{slug}`, `/mau-theo-soi`, `/api/ngoai/*` | `feature/chi-tiet` |
| UC3 | **Xem dự đoán** sắc độ + độ bền màu | `/du-doan-len-mau` | `ket_qua_du_doan`, `mo_hinh_ml` | `POST /api/du-doan` | `feature/du-doan` |
| UC4 | So sánh một nguyên liệu trên hai loại sợi | `/so-sanh` | `mau_thu_nghiem`, `ket_qua_du_doan` | `POST /api/so-sanh` | `feature/so-sanh` |
| UC5 | Lưu công thức thành công vào sổ tay | `/so-tay-nhuom` | `so_tay_cong_thuc` | `GET/POST/DELETE /api/so-tay` | `feature/so-tay` |
| UC6 | Thêm mẫu thử nghiệm mới kèm tỷ lệ, ghi chú | `/so-tay-nhuom` (modal) | `mau_thu_nghiem` | `POST /api/mau-thu-nghiem` | `feature/so-tay` |
| UC7 | Lọc công thức theo nhóm màu | `/nguyen-lieu-nhuom`, `/so-tay-nhuom` | `nhom_mau` | `GET /api/nguyen-lieu?nhomMau=`, `GET /api/so-tay?nhomMau=` | `feature/nguyen-lieu` |
| Admin | Đăng nhập, quản lý dữ liệu, huấn luyện lại mô hình | `/quan-tri` | `quan_tri_vien`, `mo_hinh_ml` | `/api/admin/*` | `feature/admin` |

## Phiên bản 2.0
Nhánh làm việc: `develop-2.0` (`main` = 1.0, đóng băng). DB: Supabase project `sacthaomoc-v2`, migration thêm ở `db/v2/`.
Đặc tả: `docs/06-V2-LO-TRINH.md`. Mọi task 2.0 mã `V-xxx` / `A/B/C/D-xx`.
