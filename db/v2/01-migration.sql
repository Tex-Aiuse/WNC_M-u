-- =====================================================================
-- db/v2/01-migration.sql · Sắc Thảo Mộc 2.0 (Luồng C + D)
-- Chỉ thêm bảng/cột mới có giá trị mặc định, tương thích ngược hoàn toàn 1.0.
-- Chạy được lặp lại nhiều lần (idempotent).
-- =====================================================================

alter table mau_thu_nghiem
  add column if not exists che_do text not null default 'don'
  check (che_do in ('don', 'tron', 'chong_lop'));

create table if not exists mau_thu_nghiem_thanh_phan (
  mau_thu_nghiem_id uuid not null references mau_thu_nghiem(id) on delete cascade,
  thu_tu            smallint not null check (thu_tu between 1 and 3),
  nguyen_lieu_id    uuid not null references nguyen_lieu(id),
  ti_le             smallint not null check (ti_le between 10 and 100),
  so_lan_nhung      smallint check (so_lan_nhung between 1 and 6),
  primary key (mau_thu_nghiem_id, thu_tu)
);

alter table ket_qua_du_doan
  add column if not exists che_do text not null default 'don'
  check (che_do in ('don', 'tron', 'chong_lop'));

alter table ket_qua_du_doan
  add column if not exists thanh_phan jsonb;

alter table so_tay_cong_thuc
  add column if not exists che_do text not null default 'don'
  check (che_do in ('don', 'tron', 'chong_lop'));

alter table so_tay_cong_thuc
  add column if not exists thanh_phan jsonb;

create table if not exists chat_nhat_ky (
  id           uuid primary key default gen_random_uuid(),
  anon_id      uuid,
  trang_nguon  text,
  cau_hoi      text not null,
  tra_loi      text,
  so_token_vao integer,
  so_token_ra  integer,
  bi_tu_choi   boolean not null default false,
  created_at   timestamptz not null default now()
);

create index if not exists idx_chat_nhat_ky_anon_created
  on chat_nhat_ky (anon_id, created_at desc);

alter table mau_thu_nghiem_thanh_phan enable row level security;
alter table chat_nhat_ky enable row level security;
