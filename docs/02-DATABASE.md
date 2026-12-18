# 02 – ĐẶC TẢ DATABASE (Supabase PostgreSQL)

Nguyên tắc: bảng/cột snake_case tiếng Việt không dấu · khóa chính `uuid` cho bảng nghiệp vụ, `smallint` cho bảng tra cứu · `text` + `CHECK` thay enum · mọi bảng có `created_at`.

## 1. Sơ đồ quan hệ (Mermaid)

```mermaid
erDiagram
  nhom_mau ||--o{ nguyen_lieu : "thuộc"
  chat_cam_mau ||--o{ nguyen_lieu : "mặc định"
  nguyen_lieu ||--o{ mau_thu_nghiem : "có"
  loai_soi ||--o{ mau_thu_nghiem : "nhuộm trên"
  chat_cam_mau ||--o{ mau_thu_nghiem : "dùng"
  mo_hinh_ml ||--o{ ket_qua_du_doan : "tạo ra"
  nguyen_lieu ||--o{ ket_qua_du_doan : "dự đoán cho"
  loai_soi ||--o{ ket_qua_du_doan : ""
  chat_cam_mau ||--o{ ket_qua_du_doan : ""
  nguyen_lieu ||--o{ so_tay_cong_thuc : "lưu"
  loai_soi ||--o{ so_tay_cong_thuc : ""
  chat_cam_mau ||--o{ so_tay_cong_thuc : ""
  ket_qua_du_doan ||--o| so_tay_cong_thuc : "nguồn"
```

Bảng độc lập: `quan_tri_vien`, `cache_api_ngoai`.

## 2. Danh sách bảng và vai trò

| # | Bảng | Vai trò | Dùng ở |
|---|---|---|---|
| 1 | `nhom_mau` | 4 nhóm màu (chàm-xanh, vàng-nghệ, nâu-đất, hồng-tím) | UC1, UC7 |
| 2 | `loai_soi` | Lụa, lanh, cotton, gai + hệ số vật lý/hấp thụ | UC2–4 |
| 3 | `chat_cam_mau` | Phèn chua, nước tro, bùn sắt, không cầm màu + độ lệch màu | UC2–4 |
| 4 | `nguyen_lieu` | Nguyên liệu thực vật | UC1, UC2 |
| 5 | `mau_thu_nghiem` | **Dữ liệu huấn luyện ML** + mẫu người dùng đóng góp | UC2, UC6, ML |
| 6 | `mo_hinh_ml` | Phiên bản mô hình, tham số, độ chính xác | UC3, Admin |
| 7 | `ket_qua_du_doan` | Lịch sử dự đoán | UC3, UC4 |
| 8 | `so_tay_cong_thuc` | Sổ tay cá nhân (theo `anon_id`) | UC5, UC7 |
| 9 | `quan_tri_vien` | Tài khoản admin | Admin |
| 10 | `cache_api_ngoai` | Cache Color API / iNaturalist + dữ liệu dự phòng | UC2 |

Tổng cộng **10 bảng**.

## 3. Schema SQL (`db/01-schema.sql`)

```sql
create extension if not exists pgcrypto;

-- ===== Bảng tra cứu =====
create table nhom_mau (
  id        smallint primary key,
  ma        text unique not null,          -- cham-xanh | vang-nghe | nau-dat | hong-tim
  ten       text not null,
  thu_tu    smallint not null default 0
);

create table loai_soi (
  id              smallint primary key,
  ma              text unique not null,    -- lua | lanh | cotton | gai
  ten             text not null,
  mo_ta           text,
  he_so_hap_thu   numeric(4,2) not null,   -- uptakeFactor (0.8–1.2)
  diem_cong_ben   smallint not null,       -- fastnessBonus
  do_bong         numeric(3,2) not null check (do_bong between 0 and 1),
  do_cung         numeric(3,2) not null check (do_cung between 0 and 1),
  do_tho          numeric(3,2) not null check (do_tho between 0 and 1),
  buoc_det        numeric(4,1) not null    -- weaveScale (cho Canvas)
);

create table chat_cam_mau (
  id              smallint primary key,
  ma              text unique not null,    -- phen-chua | nuoc-tro | bun-sat | khong
  ten             text not null,
  mo_ta           text,
  lech_hue        smallint not null,       -- độ dịch sắc (±)
  lech_bao_hoa    smallint not null,
  lech_sang       smallint not null,
  lech_ben        smallint not null,       -- cộng vào điểm bền
  ghi_chu_hoa_hoc text
);

-- ===== Nguyên liệu =====
create table nguyen_lieu (
  id                        uuid primary key default gen_random_uuid(),
  slug                      text unique not null,
  ten                       text not null,
  ten_khoa_hoc              text,
  bo_phan_dung              text not null,            -- rễ | vỏ | lá | hoa | củ | thân
  vung_mien                 text,
  nhom_mau_id               smallint not null references nhom_mau(id),
  ma_hex_goc                char(7) not null check (ma_hex_goc ~ '^#[0-9A-Fa-f]{6}$'),
  tom_tat                   text not null,
  cau_chuyen                text,
  dac_diem_sac_do           text,
  cam_giac_be_mat           text,
  luu_y_cham_soc            text,
  chat_cam_mau_mac_dinh_id  smallint references chat_cam_mau(id),
  gio_ngam_mac_dinh         smallint not null default 6  check (gio_ngam_mac_dinh between 1 and 24),
  so_lan_nhung_mac_dinh     smallint not null default 3  check (so_lan_nhung_mac_dinh between 1 and 6),
  ty_le_tren_kg             text,                     -- vd "1 kg nguyên liệu / 1 kg vải"
  khoang_nhiet_do           text,
  ghi_chu_cam_mau           text,
  diem_ben_co_so            smallint not null check (diem_ben_co_so between 0 and 100),
  muc_ben_co_so             text not null check (muc_ben_co_so in ('cao','vua','nhay_cam')),
  thang_thu_hai             smallint[] not null default '{}',   -- các tháng 1–12
  inaturalist_taxon_id      integer,
  anh_url                   text,
  la_do_nguoi_dung_them     boolean not null default false,
  da_xoa                    boolean not null default false,     -- xóa mềm
  created_at                timestamptz not null default now()
);
create index on nguyen_lieu (nhom_mau_id) where not da_xoa;
create index on nguyen_lieu using gin (thang_thu_hai);
create index on nguyen_lieu using gin (to_tsvector('simple', ten || ' ' || coalesce(ten_khoa_hoc,'')));

-- ===== Mẫu thử nghiệm = dữ liệu huấn luyện =====
create table mau_thu_nghiem (
  id              uuid primary key default gen_random_uuid(),
  nguyen_lieu_id  uuid not null references nguyen_lieu(id),
  loai_soi_id     smallint not null references loai_soi(id),
  chat_cam_mau_id smallint not null references chat_cam_mau(id),
  gio_ngam        smallint not null check (gio_ngam between 1 and 24),
  so_lan_nhung    smallint not null check (so_lan_nhung between 1 and 6),
  muc_phoi_sang   smallint not null check (muc_phoi_sang between 1 and 5),
  ty_le_ghi_chu   text,                          -- tỷ lệ người dùng nhập (UC6)
  ma_hex_ket_qua  char(7) not null check (ma_hex_ket_qua ~ '^#[0-9A-Fa-f]{6}$'),
  h               numeric(5,1) not null,         -- HSL của màu kết quả (0–360)
  s               numeric(4,1) not null,         -- 0–100
  l               numeric(4,1) not null,         -- 0–100
  diem_ben        smallint not null check (diem_ben between 0 and 100),
  muc_ben         text not null check (muc_ben in ('cao','vua','nhay_cam')),
  nguon           text not null check (nguon in ('du_lieu_goc','tong_hop','nguoi_dung')),
  trang_thai      text not null default 'da_duyet' check (trang_thai in ('cho_duyet','da_duyet','tu_choi')),
  anon_id         uuid,                          -- người đóng góp (nếu nguon = nguoi_dung)
  ghi_chu         text,
  created_at      timestamptz not null default now()
);
create index on mau_thu_nghiem (nguyen_lieu_id, loai_soi_id);
create index on mau_thu_nghiem (trang_thai, nguon);

-- ===== Mô hình ML =====
create table mo_hinh_ml (
  id              uuid primary key default gen_random_uuid(),
  phien_ban       text not null unique,          -- v1, v2…
  thuat_toan      text not null,                 -- 'knn-hoi-quy + logistic-softmax'
  so_mau          integer not null,
  mae_mau         numeric(5,2),                  -- sai số trung bình màu (ΔE)
  do_chinh_xac    numeric(5,4),                  -- accuracy mức bền (0–1)
  ma_tran_nham_lan jsonb,
  tham_so         jsonb not null,                -- k, scaler, trọng số logistic…
  dang_dung       boolean not null default false,
  huan_luyen_luc  timestamptz not null default now()
);
create unique index on mo_hinh_ml (dang_dung) where dang_dung;   -- chỉ 1 mô hình đang dùng

-- ===== Lịch sử dự đoán =====
create table ket_qua_du_doan (
  id              uuid primary key default gen_random_uuid(),
  anon_id         uuid,
  nguyen_lieu_id  uuid not null references nguyen_lieu(id),
  loai_soi_id     smallint not null references loai_soi(id),
  chat_cam_mau_id smallint not null references chat_cam_mau(id),
  gio_ngam        smallint not null,
  so_lan_nhung    smallint not null,
  muc_phoi_sang   smallint not null,
  mo_hinh_id      uuid references mo_hinh_ml(id),
  hex_du_doan     char(7) not null,
  hex_phai_mau    char(7) not null,              -- màu sau khi giặt/phơi nhiều
  ten_sac_do      text,
  diem_ben        smallint not null,
  muc_ben         text not null check (muc_ben in ('cao','vua','nhay_cam')),
  xac_suat_ben    jsonb not null,                -- {"cao":0.7,"vua":0.2,"nhay_cam":0.1}
  anh_huong       jsonb not null,                -- [{yeuTo, phanTram, giaiThich}]
  created_at      timestamptz not null default now()
);
create index on ket_qua_du_doan (anon_id, created_at desc);

-- ===== Sổ tay =====
create table so_tay_cong_thuc (
  id              uuid primary key default gen_random_uuid(),
  anon_id         uuid not null,
  tieu_de         text not null,
  nguyen_lieu_id  uuid not null references nguyen_lieu(id),
  loai_soi_id     smallint not null references loai_soi(id),
  chat_cam_mau_id smallint not null references chat_cam_mau(id),
  gio_ngam        smallint not null,
  so_lan_nhung    smallint not null,
  muc_phoi_sang   smallint not null,
  hex_du_doan     char(7) not null,
  ten_sac_do      text,
  muc_ben         text not null check (muc_ben in ('cao','vua','nhay_cam')),
  ghi_chu_ca_nhan text,
  ket_qua_du_doan_id uuid references ket_qua_du_doan(id) on delete set null,
  created_at      timestamptz not null default now()
);
create index on so_tay_cong_thuc (anon_id, created_at desc);

-- ===== Quản trị =====
create table quan_tri_vien (
  id            uuid primary key default gen_random_uuid(),
  email         text unique not null,
  mat_khau_hash text not null,
  ho_ten        text not null,
  vai_tro       text not null default 'quan_tri' check (vai_tro in ('quan_tri')),
  so_lan_sai    smallint not null default 0,
  khoa_den      timestamptz,
  created_at    timestamptz not null default now()
);

-- ===== Cache API ngoài =====
create table cache_api_ngoai (
  khoa        text primary key,                  -- vd 'color:#3A5BA0', 'inat:48521'
  noi_dung    jsonb not null,
  het_han     timestamptz not null,
  la_du_phong boolean not null default false     -- true = dữ liệu nạp sẵn cho demo
);

-- ===== Bảo mật: chặn truy cập trực tiếp bằng anon key =====
alter table nhom_mau          enable row level security;
alter table loai_soi          enable row level security;
alter table chat_cam_mau      enable row level security;
alter table nguyen_lieu       enable row level security;
alter table mau_thu_nghiem    enable row level security;
alter table mo_hinh_ml        enable row level security;
alter table ket_qua_du_doan   enable row level security;
alter table so_tay_cong_thuc  enable row level security;
alter table quan_tri_vien     enable row level security;
alter table cache_api_ngoai   enable row level security;
-- Không tạo policy → anon/authenticated không đọc được. Backend dùng connection string role postgres (bỏ qua RLS).
```

## 4. Dữ liệu seed

### 4.1 `02-seed-lookup.sql`

| Bảng | Giá trị |
|---|---|
| `nhom_mau` | 1 `cham-xanh` "Chàm & Xanh trầm" · 2 `vang-nghe` "Vàng & Nghệ ấm" · 3 `nau-dat` "Nâu đất & Gỗ/Vỏ" · 4 `hong-tim` "Hồng & Tím thảo mộc" |
| `loai_soi` | Lấy nguyên các hệ số từ `FIBER_PROFILES` trong `src/data/botanicalDyes.ts` của prototype (lụa: hấp thụ 1.08, bền +6; lanh: 0.96, +2; cotton: 0.92, 0; gai: 1.02, +5) |
| `chat_cam_mau` | Lấy từ `MORDANT_PROFILES` (phèn chua: hue +2, bão hòa +6, sáng +2, bền +14; nước tro: hue −9, +4, −5, +10; bùn sắt và "không" lấy tiếp theo file) |

### 4.2 `03-seed-nguyen-lieu.sql`
- Lấy toàn bộ nguyên liệu đang có trong `BOTANICAL_DYES` của prototype làm gốc, **bổ sung cho đủ 12–15**, mỗi nhóm màu ≥ 3 nguyên liệu.
- Bắt buộc có: chàm, củ nâu, lá bàng, vỏ lựu, hoa cúc (khớp đề bài), nghệ, gỗ vang.
- Với mỗi nguyên liệu điền: `thang_thu_hai` (tháng thu hái thực tế ở Việt Nam), `inaturalist_taxon_id` (tra trên inaturalist.org), `muc_ben_co_so`.
- Quy đổi `muc_ben_co_so` từ điểm: **≥ 70 → cao · 40–69 → vua · < 40 → nhay_cam** (đối chiếu lại với ngưỡng trong `dyePrediction.ts`).

### 4.3 `04-seed-mau-thu-nghiem.sql`
Xem `05-ML-SPEC.md` §2 (cách sinh dữ liệu và cách gắn nhãn nguồn).

## 5. Quy tắc truy vấn quan trọng

- **Danh sách nguyên liệu** luôn lọc `da_xoa = false`; lọc mùa dùng `thang_thu_hai @> ARRAY[:thang]::smallint[]`.
- **Tập huấn luyện** = `mau_thu_nghiem` có `trang_thai = 'da_duyet'`. Mẫu `nguoi_dung` chỉ vào tập huấn luyện sau khi admin duyệt.
- **Ma trận sắc độ theo sợi (UC2)**: `GROUP BY loai_soi_id, chat_cam_mau_id` trên mẫu `da_duyet` thuộc nguồn `du_lieu_goc` và `tong_hop` của nguyên liệu, lấy trung bình HSL và điểm bền; trả thêm số mẫu thật để giao diện gắn nhãn "dữ liệu tổng hợp" nếu ô chưa có mẫu thật.
- **Sổ tay & mẫu của khách**: luôn lọc theo `anon_id` từ cookie, **không** nhận `anon_id` từ body request.
