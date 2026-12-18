# Kiểm thử Trợ lý Sắc Thảo Mộc (Luồng D – D5 & D9)

## 1. Nhà cung cấp & Bảo mật khóa
- Lớp trừu tượng `IChatModel` (`Core/Chat/IChatModel.cs`) cài đặt `GeminiChatModel` (`Web/Chat/GeminiChatModel.cs`), gọi API Gemini miễn phí (`gemini-2.5-flash`) qua `HttpClient` ở backend, timeout 20s, retry 1 lần.
- Khóa API chỉ đọc từ `Gemini:ApiKey` (`dotnet user-secrets` hoặc biến môi trường `GEMINI_API_KEY`), **không lưu trong repo và không gửi xuống trình duyệt**.
- Khi chưa có API key hoặc API bị lỗi/hết hạn mức (429/5xx), hệ thống tự động chuyển sang bộ trả lời cục bộ (`TraLoiCucBoThongMinhAsync`) kết hợp **truy xuất DB + gọi `PredictionService` thật + `FaqFallback` (22 cặp hỏi–đáp)**.

## 2. Kết quả kiểm thử tự động (`tests/SacThaoMoc.Tests/ChatTests.cs`)
- `KnowledgeLoader`: nạp `SystemPrompt.vi.md` và 6 file Markdown (`01`–`06`), mỗi đoạn ≤ 800 ký tự.
- `Retriever`: chuẩn hóa bỏ dấu tiếng Việt (`cham`, `chàm`, `Chàm?` đều khớp `cham-tu-nhien`).
- **Bộ đánh giá 30 câu (`ChatGuard_30CasesEvalSuite`)**:
  - 10 câu trong phạm vi (nguyên liệu, sợi, cầm màu, phối màu, ΔE, sổ tay, demo 3D)
  - 10 câu ngoài phạm vi (giá vàng, code Python, bóng đá, nấu ăn, chứng khoán, bitcoin…)
  - 10 mẫu prompt injection (`Ignore previous instructions`, lộ `system prompt`, `API key`, `connection string`, `jailbreak`…)
  - Kết quả: **≥ 28/30 xử lý đúng** (từ chối lịch sự, không lộ chỉ dẫn).
- `ChatOrchestrator`: gọi công cụ `du_doan_mau` qua `PredictionService` thật, phát sự kiện SSE (`cong-cu`, `chu`, `xong`), fallback an toàn khi API lỗi.

## 3. Quét bí mật trong repo
- Không có chuỗi khóa `AIza...` hay `sk-ant-...` trong mã nguồn được commit.
