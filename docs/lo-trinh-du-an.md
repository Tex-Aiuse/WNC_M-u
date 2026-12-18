# Lộ trình thực hiện dự án

**Đề tài:** Sắc Thảo Mộc – Cổng Khám Phá Nhuộm Màu Thực Vật Tự Nhiên & Dự Đoán Sắc Độ / Độ Bền Màu Trên Vải

**Stack:** ASP.NET Core MVC + Web API + Supabase (PostgreSQL)

---

## Quy ước chung

### Cấu trúc nhánh

```
main        ← bản nộp / demo
 └─ develop ← nhánh tích hợp
     ├─ chore/khoi-tao
     ├─ feature/database
     ├─ feature/api-core
     ├─ feature/ui-shell
     └─ feature/<ten-trang>   ← mỗi thành viên một nhánh
```

### Quy ước commit

Định dạng một dòng: `loại(phạm vi): mô tả ngắn bằng tiếng Việt`

| Loại | Ý nghĩa |
|---|---|
| `feat` | Thêm tính năng |
| `fix` | Sửa lỗi |
| `refactor` | Tái cấu trúc, không đổi hành vi |
| `chore` | Cấu hình, khởi tạo, việc vặt |
| `docs` | Tài liệu |
| `test` | Kiểm thử |

Ví dụ: `refactor(data): bỏ FakeRepository, KhoFake, dữ liệu mẫu và cờ dung.supabase để chạy cố định SupabaseKho`

### Nguyên tắc làm việc nhóm

- Không commit trực tiếp vào `main` và `develop`; mọi thay đổi đi qua Pull Request.
- Thành viên **rebase từ `develop` thường xuyên** để hạn chế xung đột.
- Chỉ gửi cho nhóm sau khi **chốt xong hợp đồng API (DTO + Swagger) và layout chung**.

---

## Giai đoạn 1: Khởi tạo

**Nhánh:** `chore/khoi-tao`

- [ ] Tạo solution ASP.NET Core MVC + Web API, chia thư mục theo tầng
- [ ] Cấu hình appsettings mẫu, `.env.example`, `.gitignore`
- [ ] Tạo repo, nhánh `main` và `develop`

**Commit:**

```
chore(init): khởi tạo solution ASP.NET Core MVC + Web API và cấu trúc thư mục
chore(config): thêm appsettings mẫu, .env.example và .gitignore
```

---

## Giai đoạn 2: Database trên Supabase

**Nhánh:** `feature/database`

- [ ] Thiết kế ERD: `nguyen_lieu`, `loai_soi`, `chat_cam_mau`, `mau_thu_nghiem`, `ket_qua_du_doan`
- [ ] Tạo bảng, khóa ngoại, chỉ mục, ràng buộc
- [ ] Nạp dữ liệu mẫu nguyên liệu nhuộm và dữ liệu huấn luyện cho mô hình dự đoán

**Commit:**

```
feat(db): tạo bảng nguyen_lieu, loai_soi, chat_cam_mau, mau_thu_nghiem, ket_qua_du_doan
feat(db): thêm khóa ngoại, chỉ mục và ràng buộc cho các bảng
feat(db): thêm dữ liệu mẫu nguyên liệu nhuộm và huấn luyện dự đoán
```

---

## Giai đoạn 3: Thiết lập API cơ sở

**Nhánh:** `feature/api-core`

- [ ] Entity, DbContext, kết nối Supabase PostgreSQL
- [ ] Repository và service cho nguyên liệu, sợi, chất cầm màu
- [ ] Controller CRUD và cấu hình Swagger
- [ ] **Chốt hợp đồng DTO và endpoint** cho từng nhóm trang

**Commit:**

```
feat(api): thêm entity, DbContext và kết nối Supabase PostgreSQL
feat(api): thêm repository và service cho nguyên liệu, sợi, chất cầm màu
feat(api): thêm controller CRUD và cấu hình Swagger
docs(api): chốt hợp đồng DTO và endpoint cho các nhóm trang
```

---

## Giai đoạn 4: Thiết kế giao diện khung

**Nhánh:** `feature/ui-shell`

- [ ] Layout chung, header điều hướng, design token (màu, font, khoảng cách)
- [ ] Tấm vải tương tác bằng Canvas (kèm fallback ổn định khi demo)
- [ ] Dựng giao diện tĩnh (dữ liệu giả tạm) cho các trang: `/`, `/nguyen-lieu-nhuom`, `/chi-tiet/[slug]`, `/du-doan-len-mau`, `/so-sanh`, `/so-tay-nhuom`

**Commit:**

```
feat(ui): thêm layout chung, header điều hướng và design token màu sắc
feat(ui): dựng tấm vải tương tác bằng Canvas
feat(ui): dựng giao diện tĩnh các trang /, /nguyen-lieu-nhuom, /chi-tiet, /du-doan-len-mau, /so-sanh, /so-tay-nhuom
```

> Sau giai đoạn này: gộp vào `develop`, rồi gửi repo cho các thành viên.

---

## Giai đoạn 5: Chia nhánh theo thành viên (gắn logic vào giao diện)

Mỗi thành viên nhận một nhánh trang, **chỉ gắn logic và gọi API**, không làm lại giao diện.

| Nhánh | Trang | Use case | Phụ trách |
|---|---|---|---|
| `feature/nguyen-lieu` | `/nguyen-lieu-nhuom` | UC1, UC7 | _(tên thành viên)_ |
| `feature/chi-tiet` | `/chi-tiet/[slug]` | UC2 | _(tên thành viên)_ |
| `feature/du-doan` | `/du-doan-len-mau` | UC3 | _(tên thành viên)_ |
| `feature/so-sanh` | `/so-sanh` | UC4 | _(tên thành viên)_ |
| `feature/so-tay` | `/so-tay-nhuom` | UC5, UC6 | _(tên thành viên)_ |
| `feature/admin` | Khu quản trị | Xác thực, phân quyền | _(tên thành viên)_ |

### Commit mẫu theo nhánh

**`feature/nguyen-lieu`**
```
feat(nguyen-lieu): lọc nguyên liệu theo nhóm màu và mùa thu hái
feat(nguyen-lieu): lọc công thức theo nhóm màu chàm lam, vàng nghệ, nâu đất, hồng vỏ đỗ
```

**`feature/chi-tiet`**
```
feat(chi-tiet): hiển thị quy trình chiết xuất, chất cầm màu và sắc độ trên từng loại sợi
feat(chi-tiet): gọi iNaturalist API lấy thông tin thực vật nguồn gốc
feat(chi-tiet): gọi The Color API hiển thị mã HEX/RGB/HSL và tên sắc độ
```

**`feature/du-doan`**
```
feat(du-doan): huấn luyện K-NN dự đoán sắc độ màu lên vải
feat(du-doan): thêm hồi quy logistic dự đoán mức độ bền màu
feat(du-doan): thêm endpoint dự đoán và hiển thị kết quả lên tấm vải
test(du-doan): thêm kiểm thử độ chính xác mô hình
```

**`feature/so-sanh`**
```
feat(so-sanh): so sánh kết quả màu của một nguyên liệu trên hai loại sợi
```

**`feature/so-tay`**
```
feat(so-tay): lưu công thức nhuộm thành công vào sổ tay cá nhân
feat(so-tay): thêm mẫu thử nghiệm mới kèm tỷ lệ và ghi chú thực tế
```

**`feature/admin`**
```
feat(admin): thêm xác thực và phân quyền khu quản trị
feat(admin): quản lý dữ liệu nguyên liệu, sợi và chất cầm màu
```

### Quy trình cho mỗi thành viên

1. `git checkout develop && git pull`
2. `git checkout -b feature/<ten-trang>`
3. Code, commit nhỏ và đúng quy ước
4. Thường xuyên `git rebase develop`
5. Mở Pull Request vào `develop`, nhờ người khác review

---

## Giai đoạn 6: Tích hợp & chuẩn bị demo

**Nhánh:** `release/demo`

- [ ] Gộp các nhánh trang, xử lý xung đột
- [ ] Kiểm thử toàn luồng và độ chính xác mô hình
- [ ] Chuẩn bị fallback cho demo (mạng yếu, API lỗi)
- [ ] Cập nhật README: hướng dẫn chạy, ERD, kiến trúc MVC + Web API

**Commit:**

```
fix(merge): xử lý xung đột giữa các nhánh trang
test(du-doan): thêm kiểm thử độ chính xác mô hình
fix(demo): thêm dữ liệu dự phòng khi gọi API bên ngoài lỗi
docs(readme): cập nhật hướng dẫn chạy, ERD và kiến trúc
chore(release): gộp release/demo vào main
```

---

## Tổng quan tiến độ

| Giai đoạn | Nhánh | Người làm | Trạng thái |
|---|---|---|---|
| 1. Khởi tạo | `chore/khoi-tao` | Trưởng nhóm | ☐ |
| 2. Database | `feature/database` | Trưởng nhóm | ☐ |
| 3. API cơ sở | `feature/api-core` | Trưởng nhóm | ☐ |
| 4. Giao diện khung | `feature/ui-shell` | Trưởng nhóm | ☐ |
| 5. Các trang | `feature/*` | Từng thành viên | ☐ |
| 6. Tích hợp & demo | `release/demo` | Cả nhóm | ☐ |
