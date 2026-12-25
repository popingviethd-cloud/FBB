# Facebook Lite for Windows 10

Ứng dụng Facebook chuyên dụng cho Windows, dùng C# WinForms và Microsoft Edge WebView2.

## Tính năng hiện có
- Mở Facebook Web chính thức.
- Thanh điều hướng: quay lại, tiến tới, tải lại, trang chủ.
- Thanh địa chỉ hỗ trợ URL HTTP/HTTPS.
- Cửa sổ Messenger riêng tại messenger.com.
- Hồ sơ/cookie lưu cục bộ trong `%LOCALAPPDATA%\FacebookLite`.
- Giao diện thanh công cụ tự đổi sáng/tối theo thiết lập ứng dụng Windows.
- Tắt DevTools và thanh trạng thái để giữ giao diện gọn.

## Yêu cầu
- Windows 10 64-bit.
- .NET 8 SDK để build.
- Microsoft Edge WebView2 Evergreen Runtime trên máy chạy ứng dụng.
- Inno Setup 6 để tạo file cài đặt Setup.exe.

## Build trên Windows 10
1. Cài .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
2. Cài WebView2 Runtime: https://developer.microsoft.com/microsoft-edge/webview2/
3. Mở PowerShell trong thư mục dự án.
4. Chạy:
   `Set-ExecutionPolicy -Scope Process Bypass`
   `.\build-win10.ps1`
5. Cài Inno Setup 6: https://jrsoftware.org/isinfo.php
6. Mở `installer.iss` bằng Inno Setup Compiler và bấm Compile.
7. File cài đặt nằm trong `installer-output\FacebookLite-Setup-x64.exe`.

## Ghi chú về hiệu năng
WebView2 dùng chung nền tảng Edge Runtime của Windows, nhưng Facebook là trang web nhiều nội dung và vẫn có thể tiêu thụ RAM/CPU đáng kể. Cửa sổ Messenger riêng có thể tạo thêm renderer. Ứng dụng không thể đảm bảo một mức RAM cố định.

## Bảo mật và giới hạn
- Đăng nhập trực tiếp trên trang Facebook/Messenger chính thức.
- Không thu thập, đọc hoặc gửi mật khẩu/cookie ra ngoài.
- Dữ liệu đăng nhập nằm trong hồ sơ WebView2 cục bộ.
- Tính năng gọi, thông báo, Reels và các tính năng khác phụ thuộc Meta, WebView2 và thiết bị.
- Đây là trình duyệt chuyên dụng, không phải ứng dụng được Meta phát hành hoặc bảo trợ.


## Tự động tạo file cài đặt bằng GitHub Actions (không cần Windows build tools trên máy bạn)
1. Tạo repository GitHub mới và tải toàn bộ nội dung thư mục dự án lên repository.
2. Chọn tab **Actions**.
3. Chọn workflow **Build Facebook Lite for Windows**.
4. Nhấn **Run workflow** (hoặc push nhánh `main`).
5. Khi workflow chạy xanh, mở lần chạy đó và tải artifact **FacebookLite-Windows-Installer** trong phần Artifacts.
6. Giải nén artifact để lấy `FacebookLite-Setup-x64.exe`.

Workflow dùng runner Windows của GitHub để biên dịch và đóng gói. GitHub có thể yêu cầu đăng nhập và áp dụng giới hạn phút chạy theo tài khoản.
