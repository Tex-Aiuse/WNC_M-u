# Mô hình dự đoán & Giới hạn trung thực
- **Mô hình**: Sắc Thảo Mộc dùng hồi quy K-NN (K=5 trên vector 20 chiều) để dự đoán màu HSL/HEX và hồi quy Logistic đa lớp để phân loại độ bền (`cao`, `vua`, `nhay_cam`).
- **Phối nhiều nguyên liệu**: Hỗ trợ `don` (1 loại), `tron` (2–3 loại trộn chung bể, tổng tỉ lệ = 100%, bước 5%, mỗi phần ≥ 10%) và `chong_lop` (2–3 lớp nhuộm nối tiếp, thứ tự lớp có ảnh hưởng kết quả, ví dụ nghệ rồi chàm ra xanh lá).
- **Giới hạn**: Đây là ước lượng từ tập mẫu thử nghiệm (~773 mẫu trong CSDL v2), không thay thế hoàn toàn thử nghiệm thực tế vì chất lượng nước, độ pH, mùa thu hái và nguồn nguyên liệu ngoài đời luôn có sai số.
