# Personal Task Tracker - C# File IO

Dự án này là một ứng dụng quản lý công việc cá nhân chạy trên Console, tập trung vào kỹ năng xử lý luồng dữ liệu (File Stream) trong C#.

## 🚀 Tính năng
- **Thêm công việc:** Lưu nội dung công việc và thời gian tạo.
- **Lưu trữ bền vững:** Dữ liệu được ghi trực tiếp vào file `tasks.txt`, không bị mất khi tắt chương trình.
- **Xem danh sách:** Đọc dữ liệu từ file và hiển thị lên màn hình.

## 🛠 Kỹ thuật sử dụng
- **System.IO:** Sử dụng `StreamWriter` và `StreamReader` để xử lý file.
- **Xử lý ngoại lệ (Exception Handling):** Đảm bảo chương trình không crash nếu file bị hỏng hoặc không tìm thấy.