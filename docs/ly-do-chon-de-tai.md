# Lý do chọn đề tài

**Đề tài:** Phương án B (Riêng đề tài 44) – Cổng Khám Phá Nhuộm Màu Thực Vật Tự Nhiên & Dự Đoán Sắc Độ / Độ Bền Màu Trên Vải

---

## 1. Bài toán thực tế rõ ràng

Nhuộm thủ công bằng lá bàng, củ nâu, chàm, vỏ lựu, hoa cúc… tạo ra sắc màu tự nhiên độc đáo, nhưng kết quả lên màu và độ bền giặt/nắng thay đổi mạnh tùy:

- **Chất liệu vải:** cotton, lụa, lanh, gai.
- **Chất cầm màu:** phèn chua, nước tro, bùn sắt.

Hệ thống giúp người nhuộm chọn đúng công thức **trước khi** nhuộm mẻ lớn, tiết kiệm nguyên liệu và công sức.

**Actor:** Người thực hành nhuộm tự nhiên / Thiết kế vải thủ công, Người lưu trữ công thức nhuộm.

---

## 2. Đáp ứng đầy đủ yêu cầu cơ bản của môn học

| Yêu cầu | Đề tài đáp ứng như thế nào |
|---|---|
| Ý tưởng và dàn ý rõ ràng | Có bài toán, actor, danh sách use case và cấu trúc trang con cụ thể |
| Không thiên về quản lý/thương mại | Là cổng tra cứu, khám phá và dự đoán, không phải hệ thống bán hàng hay quản lý cửa hàng |
| Tối thiểu 6 use case, có ít nhất 1 use case xem dự đoán | Có **7 use case**, trong đó use case 3 là xem dự đoán sắc độ màu và độ bền màu |
| Đa trang | Có các trang con: `/`, `/nguyen-lieu-nhuom`, `/chi-tiet/[slug]`, `/du-doan-len-mau`, `/so-sanh`, `/so-tay-nhuom` |
| (Tùy chọn) Data mining từ API công khai | Dùng **The Color API** (HEX/RGB/HSL, tên sắc độ) và **iNaturalist API** (thông tin thực vật nguồn gốc) |
| Có dữ liệu và áp dụng thuật toán AI/ML | Dự đoán bằng **K-NN / Hồi quy logistic** theo nguyên liệu, chất cầm màu, thời gian ngâm và chất liệu sợi |

---

## 3. Phù hợp với yêu cầu cá nhân của nhóm

- **Tránh cảm giác "xa rời thực tế / quá nặng phần dựng hình":** chỉ cần **1 tấm vải tương tác** thay vì nhiều hình khối đa dạng, giúp giảm rủi ro kẹt asset/hình học ngay từ đầu (cách tiếp cận *Achievable*).
- **Đất diễn cho gu thẩm mỹ & hiệu ứng thị giác:** có thể đầu tư vào animation, chuyển động mượt, ánh sáng và chất liệu. Vải nhuộm tự nhiên cho phép kết hợp trực tiếp *màu sắc thực vật + vân sợi + ánh sáng* mà không gượng ép.
- **Phù hợp nhịp làm việc & stack quen thuộc:** ASP.NET Core MVC + Web API + Supabase (PostgreSQL). Khách vào xem không cần tài khoản, khu vực quản trị tách biệt bằng xác thực/phân quyền.

---

## 4. Thuận lợi khi chấm điểm (rubric báo cáo & bảo vệ)

- **Bài toán & dự đoán có lý do ra quyết định rõ:** giảng viên thường đánh giá thấp các mô hình ML "làm cho có". Ở đề tài này, dự đoán sắc độ lên vải và độ bền màu gắn thẳng với việc chọn nguyên liệu, chất cầm màu, thời gian ngâm và loại sợi trước khi làm thật.
- **Dữ liệu & ERD sạch, dễ giải thích:** các thực thể cốt lõi (*nguyên liệu thực vật, loại sợi vải, chất cầm màu, mẫu/lần thử nghiệm, kết quả dự đoán*) có quan hệ tự nhiên, ít bị "lai căng" hai miền dữ liệu như ghép gốm điêu khắc với khí tượng.
- **Phân tầng giao diện đúng nghiệp vụ (MVC + Web API):** lớp hiển thị mặc định gọn cho người xem phổ thông, nhưng vẫn mở được thông số/mức độ ảnh hưởng cho người cần đối chiếu. Vừa đúng tính ứng dụng thực tế, vừa đủ bằng chứng kỹ thuật khi chấm API/ML/bảo mật.
- **An toàn khi demo trên lớp:** một tấm vải mô phỏng bằng Canvas/CSS/shader nhẹ + fallback ổn định, ít "toang" vì lỗi mô hình 3D hay mạng chập chờn lúc chấm điểm trực tiếp.

---

## 5. Kết luận

Đề tài vừa **có ý nghĩa thực tế**, vừa **đáp ứng đủ yêu cầu môn học**, vừa **khả thi** với stack và thế mạnh của nhóm (giao diện, hiệu ứng thị giác), đồng thời **giảm rủi ro** khi triển khai và bảo vệ.
