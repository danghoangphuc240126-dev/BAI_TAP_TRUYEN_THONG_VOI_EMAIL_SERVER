# Chương trình gửi Email qua Gmail SMTP (C# WinForms)

Bài tập cá nhân môn Truyền thông với Email Server.
- Sinh viên: Đặng Hoàng Phúc
- MSSV: 25521417

## Chức năng
- Gửi email qua máy chủ Gmail SMTP (`smtp.gmail.com`, cổng `587`, `STARTTLS`).
- Đăng nhập bằng Google App Password.
- Hỗ trợ tiêu đề, nội dung và tên tệp đính kèm tiếng Việt (UTF-8).
- Cho phép chọn và đính kèm nhiều tệp tin.

## Yêu cầu
- Windows 10/11
- .NET 8.0 SDK (hoặc Visual Studio 2022)

## Cách chạy
Mở `GmailSenderWinForms.sln` bằng Visual Studio rồi nhấn F5, hoặc chạy bằng dòng lệnh:

```powershell
cd GmailSenderWinForms
dotnet run
```

## Lưu ý về App Password
Gmail không cho đăng nhập SMTP trực tiếp bằng mật khẩu tài khoản Google. Cần bật xác minh 2 bước (2-Step Verification), truy cập https://myaccount.google.com/apppasswords để tạo App Password 16 ký tự và nhập vào chương trình.
