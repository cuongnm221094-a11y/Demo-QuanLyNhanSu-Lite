# Demo Quản lý nhân sự Lite

**Phiên bản rút gọn (Lite)** của hệ thống Quản lý nhân sự Windows (WPF · .NET 10), được tinh gọn tối đa để tập trung vào **6 phân hệ nhân sự cốt lõi**, gọn nhẹ, trực quan và sẵn sàng vận hành ngay bằng **kho Ngoại tuyến (SQLite)** hoặc **Google Sheets & Google Drive**.

---

## 6 Phân hệ cốt lõi trong phiên bản Lite

1. **Hồ sơ nhân sự 360°**
   - Quản lý lý lịch, thông tin công việc, giấy tờ pháp lý (CCCD, MST, BHXH), học vấn, liên hệ, tài liệu đính kèm và dòng thời gian sự nghiệp.
   - Chế độ **Danh sách / Xem nhanh** trực tiếp bên cạnh.
   - **Xuất Hồ sơ cá nhân PDF chuẩn A4** (QuestPDF), in Sơ yếu lý lịch HTML, xuất Giấy xác nhận công tác (`.docx` / HTML) và nhập/xuất Excel.
2. **Tuyển dụng**
   - Quản lý ứng viên theo phễu tuyển dụng (Mới ứng tuyển → Sàng lọc → Phỏng vấn → Offer → Đã nhận việc).
   - Xuất **Thư mời nhận việc (Offer Letter)** bản `.docx` Word hoặc HTML.
   - Nút **Tiếp nhận thành NV** tạo ngay hồ sơ nhân sự 360° chỉ với 1 chạm.
3. **Hợp đồng lao động**
   - Quản lý hợp đồng thử việc, xác định thời hạn, không xác định thời hạn, phụ lục và trạng thái ký.
   - Ký mới / tái ký kế thừa từ hợp đồng cũ, tự động đồng bộ quá trình công tác, cảnh báo sắp hết hạn / chồng lấn hợp đồng và xuất văn bản hợp đồng (`.docx` / HTML).
4. **Quá trình công tác**
   - Ghi nhận điều chuyển, bổ nhiệm, miễn nhiệm, tiếp nhận chính thức, tạm nghỉ, đi làm trở lại và nghỉ việc (tùy chọn chấm dứt hợp đồng liên quan).
   - Xuất Quyết định công tác (`.docx` / HTML) và lưu lịch sử dòng thời gian minh bạch.
5. **Khen thưởng / Kỷ luật**
   - Theo dõi quyết định khen thưởng và vụ việc kỷ luật, mức thưởng/phạt, người xử lý, tiến độ và cảnh báo kỷ luật cần xử lý.
   - Xuất Quyết định khen thưởng / kỷ luật (`.docx` / HTML).
6. **Cơ cấu tổ chức**
   - Quản lý danh mục Phòng ban, Chức danh, Quản lý trực tiếp và **Sơ đồ tổ chức trực quan** (bấm vào phòng ban hoặc nhân sự để lọc / mở thẳng hồ sơ 360°).

### Các tiện ích điều hành đi kèm
- **Tổng quan điều hành (Executive Dashboard Lite)**: 4 thẻ KPI, Trung tâm nghiệp vụ nhanh 6 phân hệ, biểu đồ phân bổ nhân sự theo phòng ban (bấm lọc trực tiếp), biểu đồ tròn vector 4 góc nhìn (Trạng thái / Thâm niên / Hợp đồng / Giới tính), Phễu tuyển dụng & Biến động tháng, Sức khỏe hồ sơ nhân sự, Sinh nhật & Mới gia nhập, danh sách nhắc việc ưu tiên.
- **Trung tâm Thông báo (Chuông)**: Bấm trực tiếp trên thanh tiêu đề để lọc và nhảy thẳng tới hồ sơ/hợp đồng cần xử lý.
- **Trợ lý AI tích hợp**: Hỗ trợ Google Gemini (Miễn phí), Groq (Miễn phí · siêu nhanh 1–2s), OpenAI, Claude và Ollama cục bộ — tự động ẩn PII (CCCD, STK, MST, BHXH, SĐT, Email) và tôn trọng phân quyền `viewer`.
- **Phân quyền 3 vai trò (`admin`, `hr`, `viewer`)**, Nhật ký thao tác, Sao lưu / Khôi phục `.zip`, và hỗ trợ chạy song song độc lập với bản đầy đủ (`%LOCALAPPDATA%\DemoQuanLyNhanSuLite`).

---

## Cài đặt & Sử dụng nhanh trên Windows

1. Tải gói `Demo-QuanLyNhanSu-Lite-1.0.0-win-x64.zip` (từ mục **Releases** hoặc build từ mã nguồn bằng `Build-EXE.cmd`).
2. Giải nén và mở `DemoQuanLyNhanSuLite.exe` để dùng ngay, hoặc nhấp đúp `Cai-Dat.cmd` để cài và tạo lối tắt Desktop / Start Menu.
3. Chọn chế độ lưu trữ ngay tại màn hình đăng nhập:
   - **Ngoại tuyến · Máy này**: Tự tạo tài khoản quản trị đầu tiên (không cài sẵn tài khoản/mật khẩu mẫu).
   - **Trực tuyến · Google**: Làm theo hướng dẫn trong `THIET-LAP-GOOGLE.html` với tệp `Google/DemoQuanLyNhanSuLiteGoogle.gs`.

---

## Build & Kiểm thử từ mã nguồn

Yêu cầu **.NET 10 SDK** và **Node.js 22+**:

```powershell
# Build bản Release Windows EXE đóng gói kèm Google Apps Script
./Build-Windows.ps1

# Chạy kiểm thử Server & PDF / AI
dotnet test tests/ServerTests/ServerTests.csproj -c Release

# Chạy kiểm thử Google Apps Script
node tests/google-setup.mjs
node tests/google-core.mjs
node tests/google-domain.mjs
node tests/google-operations.mjs
```
