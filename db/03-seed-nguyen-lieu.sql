-- =====================================================================
-- 03-seed-nguyen-lieu.sql · Sắc Thảo Mộc · 12 nguyên liệu nhuộm (T-105)
-- 8 nguyên liệu đầu: lấy nguyên từ INITIAL_BOTANICAL_DYES của prototype.
-- 4 nguyên liệu cuối (cham-la-nho, cay-lam, mac-nua, dau-biec): nhóm bổ sung
--   cho đủ mỗi nhóm màu >= 3. Giá trị là ƯỚC LƯỢNG của nhóm, cần đối chiếu tài liệu.
-- Phải chạy SAU 02-seed-lookup.sql (cần nhom_mau, chat_cam_mau).
-- Id chất cầm màu: 1 = phèn chua · 2 = nước tro · 3 = bùn sắt · 4 = không
-- muc_ben_co_so: >= 70 cao · 40–69 vua · < 40 nhay_cam
-- inaturalist_taxon_id: TODO, điền bằng khối UPDATE ở cuối file.
-- CHỈ DÙNG KHI PHÁT TRIỂN (truncate ... cascade xóa luôn mẫu thử nghiệm).
-- =====================================================================

truncate table nguyen_lieu cascade;

insert into nguyen_lieu
  (slug, ten, ten_khoa_hoc, bo_phan_dung, vung_mien, nhom_mau_id, ma_hex_goc,
   tom_tat, cau_chuyen, dac_diem_sac_do, cam_giac_be_mat, luu_y_cham_soc,
   chat_cam_mau_mac_dinh_id, gio_ngam_mac_dinh, so_lan_nhung_mac_dinh,
   ty_le_tren_kg, khoang_nhiet_do, ghi_chu_cam_mau,
   diem_ben_co_so, muc_ben_co_so, thang_thu_hai, inaturalist_taxon_id)
values
-- ---------- Nhóm 1 · Chàm & Xanh trầm ----------
('cham-tu-nhien', 'Lá Chàm Bản Địa', 'Strobilanthes cusia', 'lá',
 'Cao Bằng · Hà Giang · Sơn La', 1, '#284664',
 'Cho sắc xanh chàm sâu lắng, càng nhúng nhiều nước càng trầm dày và bền màu theo năm tháng.',
 'Chàm là linh hồn của nghề nhuộm vùng núi phía Bắc. Qua quá trình ngâm ủ lá lấy cao chàm và nuôi bể lên men tự nhiên, sắc xanh không bám gắt trên bề mặt mà thấm từng lớp mỏng, tạo chiều sâu dịu mắt dưới mọi nguồn sáng.',
 'Xanh chàm thẫm hơi ánh khói, chuyển từ xanh da trời nhạt (1 nước) sang xanh đêm sâu (4–6 nước).',
 'Mặt vải mềm dịu dần sau nhiều lần vò xả, giữ nguyên độ thoáng khí tự nhiên của lanh và sợi gai.',
 'Giặt riêng nước đầu bằng nước mát, dùng xà phòng trung tính và phơi nơi thoáng gió tránh nắng trưa gắt.',
 2, 6, 3,
 '1.2 kg cao chàm bể khử / 1 kg vải khô', '25°C – 32°C (bể lên men nguội)',
 'Bể chàm dùng vôi tôi và tro bếp tạo môi trường kiềm khử oxy giúp sắc tố ngấm vào lõi sợi.',
 84, 'cao', '{5,6,7,8,9,10}', null),

('cham-la-nho', 'Chàm Lá Nhỏ', 'Indigofera tinctoria', 'lá',
 'Miền Trung · Tây Nguyên · Nam Bộ', 1, '#2F4F82',
 'Cây chàm bụi cho sắc xanh lam sáng hơn chàm núi, lên màu nhanh sau vài lần nhúng và oxy hóa.',
 'Chàm lá nhỏ là nguồn chàm quen thuộc ở nhiều vùng nhiệt đới. Lá được ủ lên men lấy bột chàm, rồi nhúng vải nhiều lần để xanh hiện dần khi gặp không khí.',
 'Xanh lam tươi đến xanh hải quân khi nhúng nhiều lần.',
 'Vải giữ độ thoáng, hơi đanh tay ở lần nhuộm đầu rồi mềm dần sau giặt.',
 'Giặt nước mát, tránh chất tẩy mạnh; phơi nơi thoáng gió.',
 2, 6, 3,
 '1.0 kg bột chàm / 1 kg vải khô', '25°C – 35°C',
 'Cần môi trường kiềm khử; tro bếp hoặc vôi giúp ổn định bể.',
 80, 'cao', '{6,7,8,9}', null),

('cay-lam', 'Cây Lam (Chàm Nhật)', 'Persicaria tinctoria', 'lá',
 'Miền núi phía Bắc · Đồng bằng Bắc Bộ', 1, '#3A6A8F',
 'Cho sắc xanh lam trầm hơi ánh xanh ngọc, hợp lụa và lanh mỏng.',
 'Cây lam là một trong những cây chàm của vùng ôn đới và cận nhiệt đới. Lá tươi được ủ lên men để lấy sắc tố indigo tương tự các loại chàm khác.',
 'Xanh lam trầm, hơi ngả xanh ngọc khi nhúng ít nước.',
 'Giữ độ mịn của lụa, lanh vẫn thoáng và nhẹ.',
 'Giặt tay nước mát, phơi râm.',
 2, 5, 3,
 '1.0 kg lá lam / 1 kg vải khô', '25°C – 32°C',
 'Dùng môi trường kiềm nhẹ từ tro bếp để giữ màu ổn định.',
 74, 'cao', '{6,7,8,9}', null),

-- ---------- Nhóm 2 · Vàng & Nghệ ấm ----------
('nghe-vang', 'Củ Nghệ Vàng', 'Curcuma longa', 'củ',
 'Hưng Yên · Quảng Nam · Tây Nguyên', 2, '#CF8E26',
 'Mang lại sắc vàng rực ấm áp như nắng sớm trên lụa, cần phơi râm để giữ độ tươi lâu dài.',
 'Nghệ vàng cho sắc tố curcumin bắt màu rất nhanh mà không cần đun nấu phức tạp. Tuy nhiên, đặc tính tự nhiên của nghệ là nhạy với tia nắng gắt và chất tẩy kiềm mạnh, nên rất hợp với những tấm khăn lụa hoặc vải nội thất ít phơi nắng trực tiếp.',
 'Vàng nghệ tươi ấm, chuyển sang vàng hổ phách trầm nếu có nước tro nhẹ.',
 'Giữ nguyên độ óng mềm mượt của tơ tằm, tạo cảm giác ấm áp và giàu sức sống.',
 'Nên giặt tay nước lạnh, phơi trong bóng râm hoàn toàn để hạn chế phai vàng do tia UV.',
 1, 4, 2,
 '1.5 kg nghệ tươi / 1 kg vải khô', '55°C – 70°C',
 'Phèn chua giúp tăng liên kết lên lụa; tránh xà phòng kiềm vì dễ làm màu nghệ ngả đỏ nâu.',
 52, 'vua', '{12,1,2,3}', null),

('vo-luu-kho', 'Vỏ Lựu Phơi Khô', 'Punica granatum', 'vỏ',
 'Ninh Thuận · Lạng Sơn', 2, '#B68934',
 'Giàu tanin giúp tạo sắc vàng đồng dịu mắt và bền màu vượt trội so với các loại hoa vàng thông thường.',
 'Vỏ lựu khô là một trong những nguồn nhuộm vàng bền bỉ nhất của nghề nhuộm thực vật. Nhờ lượng tanin tự nhiên dồi dào, vỏ lựu vừa đóng vai trò chất tạo màu vàng mật, vừa giúp nền vải bắt các màu khác tốt hơn.',
 'Vàng rơm mật ong ấm với phèn chua, chuyển xanh rêu cổ điển đầy chiều sâu khi gặp sắt.',
 'Bề mặt lanh và cotton giữ được độ mềm tự nhiên, sắc màu lì mịn không chói.',
 'Bền màu tốt ở điều kiện giặt dịu nhẹ, giữ được sắc vàng đồng qua nhiều mùa sử dụng.',
 1, 8, 2,
 '0.8 kg vỏ lựu khô / 1 kg vải khô', '70°C – 85°C',
 'Phản ứng rất nhạy với bùn/sắt để tạo tông ô-liu xám rêu bền ánh sáng.',
 78, 'cao', '{8,9,10,11}', null),

('cuc-van-tho', 'Hoa Cúc Vạn Thọ', 'Tagetes erecta', 'hoa',
 'Lâm Đồng · Đồng bằng sông Cửu Long', 2, '#D8A23B',
 'Tạo sắc vàng hoa cúc ấm dịu và dễ thấm đều trên vải lanh, cotton khi cầm màu bằng phèn chua.',
 'Hoa cúc vạn thọ giàu sắc tố lutein tự nhiên, dễ nấu chiết ở nhiệt độ vừa và cho nước nhuộm trong veo. Màu lên vải không quá chói gắt mà ấm như nắng hanh cuối thu.',
 'Vàng cúc ấm dịu, chuyển vàng ô-liu nhẹ khi phối thêm một chút nước sắt.',
 'Bắt đều trên thớ cotton và lanh, bề mặt giữ vẻ tự nhiên không bị cứng sợi.',
 'Phơi nơi có bóng râm tán xạ, tránh phơi trực tiếp dưới nắng gắt giữa trưa.',
 1, 6, 2,
 '1.4 kg hoa tươi / 1 kg vải khô', '65°C – 80°C',
 'Phèn chua giúp màu vàng tươi ổn định và bám đều hơn rõ rệt.',
 67, 'vua', '{11,12,1,2,3}', null),

-- ---------- Nhóm 3 · Nâu đất & Gỗ/Vỏ ----------
('cu-nau', 'Củ Nâu Rừng', 'Dioscorea cirrhosa', 'củ',
 'Phú Thọ · Hòa Bình · Đồng bằng Bắc Bộ', 3, '#7A472B',
 'Sắc nâu đất ấm nồng giàu tanin tự nhiên, giúp sợi vải đanh chắc và bền màu rất tốt dưới nắng nhẹ.',
 'Gắn liền với tấm áo nâu sòng và vải mặc bền của người Việt xưa, củ nâu chứa hàm lượng tanin cực cao. Khi nhuộm xong đem phơi sương hoặc nắng dịu, sắc nâu chín dần từ đỏ gạch sang nâu trầm mật ong.',
 'Nâu đất nung ấm áp, ngả nâu sẫm gần như cánh gián hoặc đen mộc nếu kết hợp ngâm bùn ao.',
 'Tạo độ đanh dẻo đặc trưng cho vải cotton và lanh, giảm sờn sợi khi sử dụng lâu dài.',
 'Rất bền màu với giặt thường; nắng sớm giúp màu nâu ổn định và chín sắc hơn.',
 3, 10, 3,
 '2.0 kg củ nâu tươi / 1 kg vải khô', '30°C – 55°C',
 'Lượng tanin cao tự cầm màu tốt; nhúng thêm bùn sắt cho sắc đen nâu cổ truyền bền vững.',
 88, 'cao', '{10,11,12,1,2,3}', null),

('la-bang-gia', 'Lá Bàng Chín Rụng', 'Terminalia catappa', 'lá',
 'Ven biển miền Trung · Đồng bằng Nam Bộ', 3, '#8E7347',
 'Tận dụng lá rụng tự nhiên để tạo gam vàng rêu đến nâu khói thanh lịch, bền màu trên sợi lanh và gai.',
 'Lá bàng chuyển sắc đỏ vàng trước khi rụng chứa lượng lớn ellagitannin. Nấu nhẹ lá bàng thu được nước nhuộm dịu mắt, mang hơi thở của gỗ mục, rêu phong và ánh nắng cuối chiều.',
 'Vàng nâu mật nhạt khi dùng phèn, ngả xám khói trầm hoặc xanh đen ô-liu với bùn sắt.',
 'Làm nổi rõ đường vân dệt thô của lanh và gai, tạo vẻ mộc mạc thanh tịnh.',
 'Giữ màu ổn định khi giặt tay nước mát và phơi nơi râm thoáng.',
 3, 8, 2,
 '1.8 kg lá bàng tươi / 1 kg vải khô', '75°C – 90°C',
 'Tanin trong lá bàng kết hợp sắt cho độ bền giặt và bền ánh sáng cao.',
 76, 'cao', '{12,1,2,3}', null),

('mac-nua', 'Quả Mặc Nưa', 'Diospyros mollis', 'quả',
 'Miền núi phía Bắc · Bắc Trung Bộ', 3, '#4A3B32',
 'Dịch quả giàu tanin cho sắc nâu đen trầm, vải đanh và bền màu.',
 'Mặc nưa là nguyên liệu nhuộm nâu đen truyền thống của nhiều vùng dân tộc. Quả giã lấy nhựa, ngâm vải rồi phơi để màu chín dần từ nâu sang nâu đen.',
 'Nâu cánh gián đến nâu đen, ngả đen khi gặp bùn sắt.',
 'Vải đanh, cứng tay lúc đầu rồi mềm lại sau nhiều lần giặt.',
 'Giặt riêng vài lần đầu, phơi nơi có nắng dịu để màu chín đều.',
 3, 8, 2,
 '1.5 kg quả mặc nưa / 1 kg vải khô', 'Nhiệt độ thường – 40°C',
 'Tanin cao nên tự bắt màu tốt; bùn sắt làm đen và bền hơn.',
 82, 'cao', '{6,7,8,9}', null),

-- ---------- Nhóm 4 · Hồng & Tím thảo mộc ----------
('canh-hong-co', 'Cánh Hoa Hồng Cổ', 'Rosa chinensis', 'hoa',
 'Sa Đéc · Đà Lạt · Nam Định', 4, '#B66F75',
 'Cho sắc hồng tro nhẹ nhàng và tím khói thơ mộng trên nền lụa, hợp đồ mặc dịu nhẹ giữ gìn kỹ.',
 'Sắc tố anthocyanin trong cánh hoa hồng đỏ thẫm tạo nên gam màu hồng phấn cổ điển hoặc tím hoa cà dịu dàng. Vì sắc hoa mỏng manh, mỗi mẻ nhuộm là sự cân chỉnh khéo léo giữa nhiệt độ ấm vừa phải và thời gian ngâm êm.',
 'Hồng đất dịu hoặc tím tro khói tinh tế, ánh sắc thay đổi nhẹ theo ánh sáng sớm và tối.',
 'Tạo bề mặt lụa mềm mại, mang lại cảm giác nhẹ bẫng và thư thái.',
 'Tránh nước nóng và chất tẩy có tính kiềm/axit mạnh; giặt nhẹ nước mát và phơi râm.',
 1, 5, 2,
 '1.6 kg cánh hoa tươi / 1 kg vải khô', '50°C – 65°C',
 'Phèn chua giữ tông hồng tro dịu; nước tro làm màu ngả tím xám hoặc xanh khói.',
 60, 'vua', '{10,11,12,1,2}', null),

('go-vang-to-moc', 'Gỗ Vang (Tô Mộc)', 'Biancaea sappan', 'thân',
 'Thừa Thiên Huế · Quảng Trị · Tây Nguyên', 4, '#9E3E4B',
 'Từ lõi gỗ tô mộc tạo sắc đỏ cánh sen ấm sang đến tím rượu vang trầm khi gặp nước tro hoặc sắt.',
 'Tô mộc là nguyên liệu quý trong bảng màu truyền thống Á Đông. Sắc tố brazilein từ lõi gỗ thay đổi kỳ diệu theo độ pH của bể nhuộm: trung tính cho đỏ cam san hô, kiềm nhẹ từ nước tro chuyển sang đỏ tía rượu vang sâu thẳm.',
 'Đỏ hồng cánh sen ấm khi cầm phèn, chuyển tím mận trầm sang trọng với nước tro.',
 'Lụa nhuộm gỗ vang bắt sáng óng nhẹ; vải lanh cho sắc đỏ đất lắng đọng.',
 'Bền màu khá tốt với giặt dịu; tránh ngâm lâu trong nước xà phòng có tính kiềm cao.',
 2, 9, 3,
 '0.6 kg dăm gỗ vang / 1 kg vải khô', '80°C – 95°C',
 'Rất nhạy pH: phèn chua giữ đỏ hồng san hô, nước tro chuyển tím mận đậm.',
 71, 'cao', '{11,12,1,2,3,4}', null),

('dau-biec', 'Hoa Đậu Biếc', 'Clitoria ternatea', 'hoa',
 'Trồng phổ biến khắp cả nước', 4, '#6B5CA5',
 'Cho sắc tím xanh dịu, đổi sắc rõ theo độ pH nhưng kém bền ánh sáng.',
 'Cánh hoa đậu biếc giàu anthocyanin nên nước chiết có màu xanh tím đẹp. Màu chuyển tím hoặc hồng khi gặp chất chua và xanh lục khi gặp kiềm.',
 'Tím xanh dịu, chuyển tím hồng khi có chất chua.',
 'Bề mặt lụa mềm, nhẹ; màu thiên về tông pastel.',
 'Giặt nhẹ nước lạnh, phơi râm, tránh nắng gắt vì màu dễ phai.',
 1, 3, 2,
 '1.2 kg hoa tươi / 1 kg vải khô', '40°C – 60°C',
 'Phèn chua giúp giữ sắc tím; môi trường kiềm làm ngả xanh lục.',
 38, 'nhay_cam', '{6,7,8,9,10}', null);

-- =====================================================================
-- TODO: điền inaturalist_taxon_id (tra tại inaturalist.org, số cuối của URL /taxa/<số>-...).
-- Thay số ??? rồi chạy khối này, hoặc dán vào lệnh UPDATE từng dòng.
-- =====================================================================
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'cham-tu-nhien';   -- Strobilanthes cusia
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'cham-la-nho';     -- Indigofera tinctoria
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'cay-lam';         -- Persicaria tinctoria
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'cu-nau';          -- Dioscorea cirrhosa
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'la-bang-gia';     -- Terminalia catappa
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'mac-nua';         -- Diospyros mollis
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'nghe-vang';       -- Curcuma longa
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'vo-luu-kho';      -- Punica granatum
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'cuc-van-tho';     -- Tagetes erecta
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'canh-hong-co';    -- Rosa chinensis
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'go-vang-to-moc';  -- Biancaea sappan
-- update nguyen_lieu set inaturalist_taxon_id = ??? where slug = 'dau-biec';        -- Clitoria ternatea
