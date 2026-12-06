# Patch notes

Các bản cập nhật được ghi mới nhất ở đầu file. Thời gian dùng giờ Việt Nam (ICT, UTC+07:00), định dạng 24 giờ.

## 2026-12-06 · 20:15:29 ICT

### Thu gọn giao diện chính

- Giảm kích thước mặc định cửa sổ xuống 520×310, cho phép thu đến 430×235 và vẫn thay đổi kích thước được.
- Bỏ các dòng mô tả và chân trang ít cần thiết; giữ danh sách, chế độ, nút điều khiển, số lượng giả lập và Settings.
- Thu gọn hàng, lề, nút và tiêu đề cột để bảng vẫn dễ đọc trên màn hình nhỏ.

**Tệp:** `SnipBasic/MainWindow.xaml`  
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:10:32 ICT

### Cải thiện giao diện chính

- Căn giữa cửa sổ, cho phép thay đổi kích thước và bố trí lại theo dạng tiêu đề, danh sách giả lập, chân trang.
- Làm rõ tên cột và tăng khoảng cách các hàng để dễ đọc.
- Dùng màu riêng cho trạng thái Bắt đầu, Dừng và Cảnh báo.
- Thêm số lượng giả lập, thông báo khi danh sách trống và nút Settings ở vị trí dễ thấy.
- Giữ danh sách DataGrid gắn trực tiếp với collection để tránh gán lại mỗi lần dò giả lập.

**Tệp:** `SnipBasic/MainWindow.xaml`, `SnipBasic/MainWindow.xaml.cs`  
**Build:** Debug thành công, 0 lỗi.

## Quy ước ghi cập nhật

Mỗi lần sửa tiếp theo sẽ được thêm thành một mục mới ở đầu file, ghi ngày giờ ICT chính xác, phần thay đổi, các tệp liên quan và kết quả build nếu có.
