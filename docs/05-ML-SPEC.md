# 05 – ĐẶC TẢ MÔ HÌNH DỰ ĐOÁN (ML)

Mục tiêu: từ **(nguyên liệu, sợi, chất cầm màu, giờ ngâm, số lần nhúng, mức phơi/giặt)** dự đoán
1. **Màu lên vải** (HSL → HEX) → thuật toán **K-NN hồi quy**
2. **Mức bền màu** (cao / vừa / nhạy cảm) → **Hồi quy logistic (softmax) + gradient descent**

Cài đặt **bằng C# thuần** trong `Core/Ml/` (không ML.NET) để giải thích được từng dòng khi bảo vệ.

## 1. Đặc trưng (16 chiều) – `FeatureBuilder`

| Nhóm | Đặc trưng | Lấy từ |
|---|---|---|
| Nguyên liệu (5) | `sin(h0)`, `cos(h0)`, `s0`, `l0`, `diem_ben_co_so` | `ma_hex_goc` → HSL; `nguyen_lieu` |
| Sợi (4) | `he_so_hap_thu`, `diem_cong_ben`, `do_bong`, `do_tho` | `loai_soi` |
| Chất cầm màu (4) | `lech_hue`, `lech_bao_hoa`, `lech_sang`, `lech_ben` | `chat_cam_mau` |
| Quy trình (3) | `gio_ngam`, `so_lan_nhung`, `muc_phoi_sang` | đầu vào |

- Dùng **hệ số số học** thay vì one-hot → mô hình tổng quát hóa sang nguyên liệu/sợi mới do admin thêm mà không phải đổi cấu trúc.
- **Chuẩn hóa z-score** theo trung bình/độ lệch chuẩn của tập huấn luyện; lưu `mean[]`, `std[]` vào `mo_hinh_ml.tham_so`.
- Hue là góc tròn → mã hóa `sin/cos` cho đặc trưng, và khi dự đoán hue dùng **trung bình vòng** (xem dưới).

## 2. Dữ liệu huấn luyện (`mau_thu_nghiem`)

Có hai nguồn, **phải ghi rõ trong báo cáo**:

| Nguồn (`nguon`) | Số lượng | Cách có |
|---|---|---|
| `du_lieu_goc` | ≥ 30 | Nhập tay từ tài liệu nhuộm thực vật / kinh nghiệm nghệ nhân / thử nghiệm của nhóm. Ghi nguồn vào `ghi_chu` |
| `tong_hop` | ≈ 400 | `tools/SinhDuLieuMau` sinh từ **mô hình chuyên gia** (port công thức trong `dyePrediction.ts` của prototype sang C#) + nhiễu |

**Cách sinh `tong_hop`:**
1. Lấy ngẫu nhiên có phân tầng tổ hợp: nguyên liệu × 4 sợi × 4 chất cầm màu × giờ ngâm {2,6,12,24} × số lần nhúng {1,2,3,4,6} × mức phơi {1,2,3,4,5}.
2. Tính (H,S,L) và điểm bền bằng công thức chuyên gia.
3. Thêm nhiễu: H ±4°, S ±4, L ±3, điểm bền ±5 (phân phối chuẩn, seed cố định `42` để tái lập).
4. Gán `muc_ben`: **≥ 70 → cao · 40–69 → vua · < 40 → nhay_cam**; cân bằng để mỗi lớp ≥ 15%.

> ⚠ **Rủi ro chấm điểm:** nếu chỉ có dữ liệu tổng hợp từ cùng một công thức, giảng viên có thể xem việc ML "học lại công thức" là vòng lặp. Cách giảm rủi ro: (1) có tập `du_lieu_goc` làm **tập kiểm thử riêng**, báo cáo số liệu cho cả hai tập; (2) thêm đóng góp thật qua UC6 + duyệt admin; (3) nói rõ trong báo cáo đây là **bài toán xấp xỉ tri thức chuyên gia + dữ liệu thực**, mô hình có ích vì nội suy được các tổ hợp chưa ai thử.

## 3. Mô hình 1 – K-NN hồi quy màu (`KnnColorModel`)

- Khoảng cách Euclid trên vector đã chuẩn hóa. **k = 5**, trọng số `w = 1 / (d + ε)`, `ε = 1e-6`.
- Mục tiêu `(H, S, L)`:
  - `S`, `L` = trung bình có trọng số.
  - `H` = `atan2(Σ w·sin H, Σ w·cos H)` (trung bình vòng), đưa về [0, 360).
- Chọn `k` bằng **k-fold (5-fold)** trên tập huấn luyện trong `{3,5,7,9}`, lưu `k` tốt nhất vào `tham_so`.
- Kết quả `HSL → HEX` rồi gọi `ten_sac_do` (tra The Color API qua cache hoặc bảng tên gần nhất trong `Core/Ml/TenSacDo.cs`).

## 4. Mô hình 2 – Hồi quy logistic softmax (`LogisticFastnessModel`)

- 3 lớp: `cao`, `vua`, `nhay_cam`. Tham số `W ∈ R^{3×16}`, `b ∈ R^3`.
- `p = softmax(W·x + b)`; **loss** = cross-entropy + `λ‖W‖²` với `λ = 0.01`.
- **Gradient descent theo lô:** `W ← W − η · ∂L/∂W`, `η = 0.1`, tối đa 3000 vòng, dừng sớm khi loss giảm < `1e-6`.
- Đầu ra: `xacSuatBen` (3 xác suất), `mucBen = argmax`, `diemBen = round(0.85·p_cao·100 + 0.55·p_vua·100 + 0.25·p_nhay·100)` → điểm và nhãn luôn nhất quán.
- Lưu `W`, `b`, siêu tham số vào `mo_hinh_ml.tham_so` (jsonb) để nạp lại, không phải huấn luyện mỗi lần khởi động.

## 5. Hậu xử lý (quy tắc, **không phải ML** – ghi rõ khi báo cáo)

- `tiLeGiuMauPhanTram = clamp(diemBen × (1 − 0.08 × (mucPhoiSang − 1)), 5, 98)`.
- `maHexPhaiMau`: nội suy từ màu dự đoán về màu nhạt/xám hơn theo `(1 − tiLeGiuMau/100)` (giảm S, tăng L).
- `loiKhuyenChamSoc`: tra theo `mucBen` + `loaiSoi` từ bảng mẫu câu (đặt trong `Core/Ml/LoiKhuyen.cs`).

## 6. Giải thích yếu tố ảnh hưởng (`anhHuong`)

Phương pháp **hoán vị/vô hiệu hóa nhóm đặc trưng** (dễ giải thích, không phụ thuộc thuật toán):
1. Với mỗi nhóm {chất cầm màu, loại sợi, số lần nhúng, (giờ ngâm + phơi nắng)}: đặt các đặc trưng của nhóm về giá trị trung bình huấn luyện (z = 0).
2. Đo thay đổi `Δ` của điểm bền và ΔE màu so với dự đoán gốc.
3. `phanTram` = `Δ_nhóm / ΣΔ × 100`, làm tròn sao cho **tổng đúng 100**.
4. `giaiThich` lấy từ mẫu câu theo nhóm + hướng thay đổi.

## 7. Đánh giá (phục vụ báo cáo) – `tools/DanhGiaMoHinh`

| Chỉ số | Cách đo | Mục tiêu |
|---|---|---|
| **MAE ΔE** (màu) | Chuyển HSL→Lab, ΔE76 giữa dự đoán và thực, tập test | ≤ 12 |
| **Accuracy** (mức bền) | Tập test | ≥ 75% |
| **Ma trận nhầm lẫn** 3×3 | Tập test | không lớp nào recall < 60% |
| **Baseline** | Luôn đoán trung bình / lớp phổ biến | Mô hình phải hơn rõ rệt |
| **Hold-out theo nguyên liệu** | Bỏ hẳn 1 nguyên liệu khỏi train, test trên nó | Báo cáo mức suy giảm (độ tổng quát hóa) |

- Chia **train/test = 80/20**, seed cố định, **phân tầng theo `muc_ben`**.
- Báo cáo **riêng** kết quả trên tập `du_lieu_goc` (§2).
- Kết quả lưu vào `mo_hinh_ml` (`mae_mau`, `do_chinh_xac`, `ma_tran_nham_lan`) và hiện ở tab Mô hình của admin.

## 8. Vòng đời mô hình

```
Khởi động ứng dụng → nạp mo_hinh_ml có dang_dung = true (nếu chưa có → huấn luyện ngay từ DB)
Admin bấm "Huấn luyện lại" → lấy mẫu da_duyet → huấn luyện nền → ghi mo_hinh_ml (phien_ban mới)
→ đạt ngưỡng (accuracy ≥ 70%) mới chuyển dang_dung sang bản mới; không đạt → giữ bản cũ + báo admin
```

- Dự đoán là **hàm thuần** (cùng đầu vào + cùng phiên bản → cùng kết quả) để test được.
- Cache mô hình trong bộ nhớ (singleton), thay bằng bản mới khi `dang_dung` đổi.
- Độ trễ mục tiêu `POST /api/du-doan` < 150ms với ~500 mẫu.

## 9. Test bắt buộc (`tests/MlTests.cs`)
- [ ] Cùng đầu vào → cùng vector đặc trưng.
- [ ] K-NN: dự đoán trên mẫu huấn luyện (k=1) trả đúng mẫu đó.
- [ ] Trung bình vòng của hue: 350° và 10° → ≈ 0°, không phải 180°.
- [ ] Softmax: tổng xác suất = 1; loss giảm sau mỗi vài vòng.
- [ ] `anhHuong` tổng = 100.
- [ ] Tăng `lech_ben` (phèn chua so với không cầm màu) không làm giảm điểm bền.
