# Patch notes

## 2026-12-07 · 19:14:13 ICT

### Khôi phục cách dò ảnh trước đó

- Hoàn tác phần bù offset khung cửa sổ trong `IMGSearch` vì làm luồng dò ảnh không hoạt động trên cấu hình giả lập hiện tại.
- Trở lại dò trực tiếp vùng theo tọa độ đã dùng trước thay đổi; giữ các log phát hiện ảnh/lỗi hiện có.
- Giữ các chỉnh sửa UI cột, căn chữ và màu nút; version vẫn là 1.0.

**Tệp:** `SnipBasic/IMGSearch.cs`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-07 · 19:09:40 ICT

### Căn tên giả lập và phân biệt màu nút

- Căn `TextBlock` tên giả lập vào giữa hàng theo chiều dọc và thêm dấu ba chấm khi tên dài hơn cột.
- Dùng nền xanh lá chữ trắng cho BẮT ĐẦU, đỏ chữ trắng cho DỪNG và cam chữ trắng cho CẢNH BÁO để phân biệt trạng thái rõ hơn.
- Giữ version ứng dụng ở 1.0.

**Tệp:** `SnipBasic/MainWindow.xaml`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-07 · 18:49:51 ICT

### Thu cột, căn trạng thái trống và căn tọa độ dò ảnh

- Bỏ giới hạn tối thiểu của cả ba cột; chuyển sang tỷ lệ co giãn để cột giả lập thu nhỏ khi cửa sổ hẹp.
- Đổi bố cục header để tên và version nằm ở vùng Auto riêng, không bị cột nút đè khi thu nhỏ; giảm MinWidth cửa sổ xuống 320 px.
- Căn “Chưa thấy giả lập” vào giữa phần thân bảng bên dưới hàng tiêu đề.
- Dò ảnh trước đây lấy bitmap từ toàn bộ cửa sổ ngoài, trong khi click dùng tọa độ client. Nay tính offset mép cửa sổ và đọc vùng ảnh tương ứng với client, để tọa độ dò và click cùng gốc. `Confirm.bmp` có trong output Debug (29×11), được dò trong ROI (440,410)-(525,440) với ngưỡng 0.96 sau chuỗi click Buy.
- Không có cửa sổ giả lập đang mở để đối chiếu trực tiếp ảnh `Confirm.bmp` trên màn hình; vì vậy nguyên nhân lệch gốc đã sửa theo code, nhưng cần xác nhận runtime khi giả lập mở. Version giữ ở 1.0.

**Tệp:** `SnipBasic/MainWindow.xaml`, `SnipBasic/IMGSearch.cs`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:54:44 ICT

### Ghi nhớ kích thước cửa sổ

- Lưu chiều rộng và chiều cao cửa sổ chính sau khi resize (ghi trễ 350 ms để tránh ghi file liên tục trong lúc kéo).
- Khôi phục kích thước ở lần chạy tiếp theo, giới hạn theo kích thước tối thiểu của UI và vùng làm việc màn hình.
- Lưu trong `%LocalAppData%\SnipBasic\window-size.ini`; không lưu vị trí hay trạng thái giả lập.
- Giữ version ứng dụng ở 1.0.

**Tệp:** `SnipBasic/WindowSizeStore.cs`, `SnipBasic/MainWindow.xaml.cs`, `SnipBasic/SnipBasic.csproj`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:52:00 ICT

### Bỏ phần trống sau cột điều khiển

- Bỏ giới hạn tối đa của cột tên để cột tự dùng phần chiều ngang còn lại, tránh khoảng trống sau cột điều khiển.
- Giảm MinWidth cột giả lập từ 110 xuống 100 px để cửa sổ hẹp vẫn bố trí được.
- Giữ version ứng dụng ở 1.0.

**Tệp:** `SnipBasic/MainWindow.xaml`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:50:20 ICT

### Cân lại độ rộng bảng chính

- Giảm chiều cao mặc định xuống 440×210 để bớt khoảng trống dưới hàng giả lập.
- Cho cột tên giãn theo không gian nhưng giới hạn tối đa 190 px; giảm vùng trống lệch bên phải mà không để cột tên chiếm quá nhiều chiều ngang.
- Giữ version ứng dụng ở 1.0.

**Tệp:** `SnipBasic/MainWindow.xaml`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

## 2026-12-06 · 20:48:04 ICT

### Thu gọn giao diện chính

- Giữ version ứng dụng ở 1.0 và thu cửa sổ mặc định từ 520×310 xuống 440×225; giảm kích thước tối thiểu để phù hợp màn hình nhỏ.
- Giảm độ rộng cột tên giả lập từ co giãn toàn bộ sang 145 px; thu cột chế độ/nút điều khiển, chiều cao hàng và tiêu đề.
- Giảm lề và padding quanh header/bảng; bỏ một Grid lồng không cần thiết. Khoảng trống lớn bên dưới hàng dữ liệu giảm theo chiều cao cửa sổ, còn vùng bảng vẫn tự mở rộng nếu người dùng có nhiều giả lập.

**Tệp:** `SnipBasic/MainWindow.xaml`, `PATCH_NOTES.md`
**Build:** Debug thành công, 0 lỗi.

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
