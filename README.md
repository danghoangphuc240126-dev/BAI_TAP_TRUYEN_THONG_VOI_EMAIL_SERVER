# Ứng Dụng Gửi Email Qua Gmail SMTP (C# WinForms)

Bài tập cá nhân — Truyền thông với Email Server  
- **Sinh viên:** Đặng Hoàng Phúc  
- **MSSV:** 25521417  

## Tính năng chính
- Gửi email qua máy chủ **Gmail SMTP** (`smtp.gmail.com`, port `587`, mã hóa `STARTTLS`/`SSL`).
- Xác thực an toàn bằng **Google App Password** (không lưu cứng mật khẩu trong mã nguồn).
- Hỗ trợ đầy đủ **tiếng Việt có dấu (`UTF-8`)** cho tên hiển thị, tiêu đề, nội dung và tên tệp đính kèm.
- Hỗ trợ đính kèm **nhiều tệp tin** cùng lúc, hiển thị dung lượng và quản lý danh sách tệp.
- Gửi email bất đồng bộ (`SendMailAsync`) không gây treo giao diện, hỗ trợ cả văn bản thuần và HTML.

## Yêu cầu môi trường
- Windows 10/11
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) hoặc Visual Studio 2022

## Hướng dẫn chạy chương trình
### Cách 1: Dùng .NET CLI
```powershell
cd GmailSenderWinForms
dotnet run
```

### Cách 2: Mở bằng Visual Studio 2022
Mở tệp `GmailSenderWinForms.sln` và nhấn **F5** để build và chạy.

## Hướng dẫn tạo Gmail App Password
1. Bật **2-Step Verification** (Xác minh 2 bước) cho tài khoản Google.
2. Truy cập https://myaccount.google.com/apppasswords.
3. Tạo một App Password (16 ký tự) và nhập vào ô **App Password** trên giao diện ứng dụng.
