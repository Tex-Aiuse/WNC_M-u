-- =====================================================================
-- 02-seed-lookup.sql · Sắc Thảo Mộc · Dữ liệu tra cứu (T-104)
-- Nguồn: botanicalDyes.ts của prototype (FIBER_PROFILES, MORDANT_PROFILES)
-- Chạy được nhiều lần: xóa dữ liệu cũ của 3 bảng rồi nạp lại.
-- CHỈ DÙNG KHI PHÁT TRIỂN (truncate ... cascade xóa luôn dữ liệu bảng con).
-- =====================================================================

truncate table nhom_mau, loai_soi, chat_cam_mau cascade;

-- ===== nhom_mau (4) =====
insert into nhom_mau (id, ma, ten, thu_tu) values
  (1, 'cham-xanh', 'Chàm & Xanh trầm',    1),
  (2, 'vang-nghe', 'Vàng & Nghệ ấm',      2),
  (3, 'nau-dat',   'Nâu đất & Gỗ/Vỏ',     3),
  (4, 'hong-tim',  'Hồng & Tím thảo mộc', 4);

-- ===== loai_soi (4) =====
-- he_so_hap_thu = uptakeFactor · diem_cong_ben = fastnessBonus
-- do_bong = sheen · do_cung = stiffness · do_tho = roughness · buoc_det = weaveScale
insert into loai_soi
  (id, ma, ten, mo_ta, he_so_hap_thu, diem_cong_ben, do_bong, do_cung, do_tho, buoc_det) values
  (1, 'lua',    'Lụa tơ tằm',
   'Sợi protein tự nhiên bắt màu sâu, óng ả nhẹ dưới ánh sáng nghiêng và rủ mềm thanh thoát.',
   1.08, 6, 0.72, 0.22, 0.14, 3.5),
  (2, 'lanh',   'Vải lanh (Linen)',
   'Sợi lanh dệt hơi xốp thoáng, lộ thớ sợi mộc mạc rõ nét với độ đứng dáng dịu dàng.',
   0.96, 2, 0.24, 0.56, 0.55, 6.2),
  (3, 'cotton', 'Cotton thô',
   'Sợi bông mộc cân bằng, bề mặt lì dịu, thân thiện khi nhuộm nhiều nước và dễ giữ sắc ổn định.',
   0.92, 0, 0.14, 0.44, 0.34, 4.8),
  (4, 'gai',    'Sợi gai truyền thống',
   'Thớ sợi dệt tay chắc khỏe, thấm sâu thuốc nhuộm thực vật, tôn lên vẻ mộc và chiều sâu của màu.',
   1.02, 5, 0.18, 0.72, 0.78, 7.5);

-- ===== chat_cam_mau (4) =====
-- lech_hue = hueShiftDeg · lech_bao_hoa = saturationDelta
-- lech_sang = lightnessDelta · lech_ben = fastnessDelta
insert into chat_cam_mau
  (id, ma, ten, mo_ta, lech_hue, lech_bao_hoa, lech_sang, lech_ben, ghi_chu_hoa_hoc) values
  (1, 'phen-chua', 'Phèn chua (Alum)',
   'Giúp màu bám sợi chắc hơn mà vẫn giữ sắc độ tươi sáng, trong trẻo gần với màu gốc thực vật.',
   2, 6, 2, 14,
   'Ion Al3+ tạo cầu nối bền giữa sợi và sắc tố thực vật (8–12% trọng lượng vải khô).'),
  (2, 'nuoc-tro', 'Nước tro tự nhiên',
   'Môi trường kiềm nhẹ từ tro bếp giúp làm ấm sắc vàng/đỏ và mở thớ sợi để màu thấm đều hơn.',
   -9, 4, -5, 10,
   'pH kiềm 8.5–9.5 dịch chuyển sắc tố anthocyanin/tanin sang tông ấm trầm.'),
  (3, 'bun-sat', 'Bùn / Sắt tự nhiên',
   'Kéo sắc màu ngả sang tông trầm cổ điển (rêu, xám tro, nâu đen), tăng độ đằm và độ bền ánh sáng.',
   14, -18, -18, 18,
   'Ion Fe2+ phản ứng mạnh với tanin thực vật tạo phức màu sẫm bền vững.'),
  (4, 'khong', 'Không dùng / Nhuộm mộc',
   'Giữ nguyên phản ứng mộc thuần túy giữa dịch chiết lá/củ và sợi vải, lên màu dịu nhẹ và tự nhiên.',
   0, -6, 7, -10,
   'Chỉ dựa vào ái lực tự nhiên và tanin sẵn có trong nguyên liệu thực vật.');
