# NT106 Email Sender

> Ứng dụng C# WinForms gửi email tiếng Việt có dấu kèm tệp đính kèm qua Gmail SMTP.

## Chức năng chính
- Kết nối và gửi email qua máy chủ Gmail SMTP (`smtp.gmail.com`) với cổng `587 (STARTTLS)` hoặc `465 (SSL/TLS)` bằng thư viện `MailKit`.
- Gửi tiêu đề và nội dung tiếng Việt có dấu (UTF-8) đến một hoặc nhiều người nhận.
- Đính kèm một hoặc nhiều tệp tin (hiển thị tổng dung lượng, kiểm tra giới hạn 25 MB của Gmail).
- Xem trực tiếp nhật ký giao thức SMTP (`EHLO`, `STARTTLS`, `AUTH`, `MAIL FROM`, `RCPT TO`, `DATA`, mã `250`), tự động che mật khẩu và lưu ra tệp `.txt`.

## Lưu ý
- Đăng nhập bằng **Gmail App Password (16 ký tự)** tạo tại [myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords), không dùng mật khẩu tài khoản Google.