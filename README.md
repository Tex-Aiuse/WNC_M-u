# Sắc Thảo Mộc

Cổng khám phá **nhuộm màu thực vật tự nhiên** và **dự đoán sắc độ / độ bền màu** trên vải bằng tấm vải tương tác (Canvas 2D) kết hợp mô hình ML tự cài đặt bằng C# thuần (**K-NN hồi quy** + **hồi quy logistic softmax**).

## Kiến trúc solution

- `src/SacThaoMoc.Core/` — Entity, DTO, Interface, Service nghiệp vụ (thuần C#, không phụ thuộc EF/ASP.NET).
- `src/SacThaoMoc.Data/` — `AppDbContext` (EF Core + Npgsql PostgreSQL) và Repositories.
- `src/SacThaoMoc.Web/` — ASP.NET Core MVC (Razor) + Web API + Swagger (`/swagger`).
- `tests/SacThaoMoc.Tests/` — Unit test (xUnit).
- `tools/SinhDuLieuMau/` — Console app sinh dữ liệu huấn luyện `db/04-seed-mau-thu-nghiem.sql`.
- `db/` — Schema SQL và dữ liệu seed cho Supabase PostgreSQL.
- `docs/` — Bộ tài liệu trung tâm (`00-AI-CONTEXT.md` → `05-ML-SPEC.md`).

## Yêu cầu môi trường

- .NET SDK **10.0**
- Project **Supabase PostgreSQL** (hoặc PostgreSQL cục bộ)

## Cài đặt & chạy nhanh (≤ 15 phút)

### 1. Tạo database & seed dữ liệu (nếu dựng DB mới)
Chạy lần lượt các file SQL sau trong Supabase SQL Editor hoặc `psql`:
1. `db/01-schema.sql` (10 bảng, khóa ngoại, chỉ mục, bật RLS)
2. `db/02-seed-lookup.sql` (4 nhóm màu, 4 loại sợi, 4 chất cầm màu)
3. `db/03-seed-nguyen-lieu.sql` (12 nguyên liệu nhuộm)
4. `db/04-seed-mau-thu-nghiem.sql` (437 mẫu thử nghiệm: `400 tong_hop` + `37 du_lieu_goc`)

### 2. Cấu hình chuỗi kết nối (không commit secret!)
Dùng **User Secrets** khi phát triển local:
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=<host>;Port=5432;Database=postgres;Username=<user>;Password=<mat-khau>;SSL Mode=Require;Trust Server Certificate=true" --project src/SacThaoMoc.Web
```
Hoặc đặt biến môi trường `ConnectionStrings__DefaultConnection` (xem `.env.example`).

### 3. Build, chạy ứng dụng & test
```powershell
dotnet build WNC_M-u.sln
dotnet test tests/SacThaoMoc.Tests/SacThaoMoc.Tests.csproj
dotnet run --project src/SacThaoMoc.Web
```
Mở trình duyệt:
- Trang web: `https://localhost:<port>/` (7 trang: `/`, `/nguyen-lieu-nhuom`, `/chi-tiet/{slug}`, `/du-doan-len-mau`, `/so-sanh`, `/so-tay-nhuom`, `/quan-tri`)
- Swagger API: `https://localhost:<port>/swagger`

### 4. Sinh lại dữ liệu huấn luyện & đánh giá mô hình (tùy chọn)
```powershell
dotnet run --project tools/SinhDuLieuMau
dotnet run --project tools/DanhGiaMoHinh
```

## Kết quả đánh giá mô hình ML (`tools/DanhGiaMoHinh`)

Tổng dữ liệu huấn luyện: **437 mẫu** (`400 tong_hop` + `37 du_lieu_goc`).

| Phép đo | MAE ΔE (màu) | Accuracy (mức bền) | Ghi chú |
|---|---:|---:|---|
| Chia 80/20 phân tầng (`Train=350, Test=87, k=3`) | **11.74** | **90.80%** | Đạt mục tiêu (`ΔE ≤ 12`, `Acc ≥ 75%`), Recall 3 lớp: 88.2% / 93.8% / 90.5% |
| Baseline (trung bình + lớp phổ biến) | 36.91 | 39.08% | Mô hình vượt trội rõ rệt |
| Train `tong_hop` (400) → Test riêng `du_lieu_goc` (37) | 15.57 | 83.78% | Kiểm chứng khả năng tổng quát hóa trên mẫu gốc |
| Hold-out nguyên liệu `cham-la-nho` | 15.46 | 87.50% | Dự đoán nguyên liệu chưa từng thấy |

## Triển khai Docker (tùy chọn)
```powershell
docker build -t sacthaomoc .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="..." -e AdminSeed__Email="..." -e AdminSeed__MatKhau="..." sacthaomoc
```

## Quy trình nhánh & commit (cho thành viên GĐ5)

- Nhánh: `main` ← `develop` ← `feature/<ten>`. **Không push thẳng vào `main` / `develop`.**
- Commit: một dòng, `<loại>(<phạm vi>): mô tả tiếng Việt` (`feat`, `fix`, `refactor`, `chore`, `docs`, `test`).
- Phân nhánh GĐ5 (xem chi tiết tại [docs/01-LO-TRINH.md](docs/01-LO-TRINH.md)):
  - M1: `feature/nguyen-lieu` (UC1 + UC7)
  - M2: `feature/chi-tiet` (UC2)
  - M3: `feature/du-doan` (UC3 – lõi ML)
  - M4: `feature/so-sanh` (UC4)
  - M5: `feature/so-tay` (UC5 + UC6)
  - M6: `feature/admin` (Quản trị)

> Thành viên chỉ sửa file thuộc trang/task của mình (tìm chú thích `TODO(Mx)` trong `src/SacThaoMoc.Web/wwwroot/js/pages/` và `Controllers/Api/*Stub*.cs`). Hợp đồng API đã đóng băng ở tag `api-contract-v1`.
