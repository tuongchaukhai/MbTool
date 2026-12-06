# Patch notes

## 2026-12-06 · 20:32:10 ICT

### Đặt và hiển thị version 1.0

- Hiển thị `v1.0` cạnh tên SnipBasic trên giao diện chính.
- Đồng bộ informational version, assembly/file version và application version về 1.0 (metadata dạng số là `1.0.0.0`).
- Ghi vào README quy định mỗi lần sửa phải cập nhật version ứng dụng và thêm mục mới vào đầu `PATCH_NOTES.md` với thời gian ICT, nội dung, tệp liên quan và kết quả build.

**Tệp:** `README.md`, `PATCH_NOTES.md`, `SnipBasic/MainWindow.xaml`, `SnipBasic/Properties/AssemblyInfo.cs`, `SnipBasic/SnipBasic.csproj`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:28:42 ICT

### Sửa lỗi khởi tạo nguồn ảnh

- Khởi tạo bảng ánh xạ tên ảnh mẫu trước các thuộc tính ảnh static. Trước đó `GetImage()` được gọi trước khi bảng sẵn sàng, làm `IMGSource` ném lỗi type initializer và các tác vụ dừng ngay lúc bắt đầu.

**Tệp:** `SnipBasic/IMGSource.cs`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:25:59 ICT

### Thêm cửa sổ live log

- Thêm nút icon mở cửa sổ log cạnh Settings; cửa sổ chỉ nhận sự kiện khi đang mở.
- Chỉ ghi nhận ảnh ở lần chuyển sang trạng thái phát hiện, kèm tên giả lập, vùng quét, tọa độ tâm và điểm khớp. Những lần không thấy ảnh không tạo dòng log; khoảng nghỉ giữa hai lần phát hiện được hiển thị khi có.
- Ghi click đã gửi/thất bại, trạng thái chạy/dừng và lỗi tác vụ hoặc chụp cửa sổ; giới hạn log lặp và giữ tối đa 400 dòng trong giao diện.
- Có nút xóa và xuất thủ công TXT/CSV. Đóng cửa sổ sẽ ngắt nhận log và xóa bộ đệm phiên.
- Khi cửa sổ log đóng, đường dò ảnh không tạo nội dung log và không lưu ra đĩa.

**Tệp:** `SnipBasic/RuntimeLogService.cs`, `SnipBasic/RuntimeLogWindow.cs`, `SnipBasic/MainWindow.xaml`, `SnipBasic/MainWindow.xaml.cs`, `SnipBasic/IMGSearch.cs`, `SnipBasic/IMGSource.cs`, `SnipBasic/Action.cs`, `SnipBasic/TimerSet.cs`, `SnipBasic/Phone.cs`, `SnipBasic/SnipBasic.csproj`
**Build:** Debug thành công, 0 lỗi.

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
