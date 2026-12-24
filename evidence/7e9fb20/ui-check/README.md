# Đo Godot có cửa sổ ngày 24/12/2026

Hai đợt độc lập dùng Godot 4.7.2 Mono, Windows, .NET 10, ANGLE Intel HD Graphics 520, 1024 × 576, giới hạn 60 FPS, âm thanh Dummy. Hai ghế Hard, bộ ambush_power và zombies. Mỗi đợt dựng trên bản sao có gắn bộ đo trong timing.diff, chạy window.gd bằng SceneTree. Các bản sao đã khôi phục mã sau khi đo. Không đưa bộ đo vào sản phẩm.

- [load](load/run.log) là đợt tại 7e9fb20, quan sát mỗi ván 12 giây sau 10 khung khởi động. Có một lần mở Log bằng chuột. Godot thoát mã 0. Trình bọc gặp lỗi in ký tự mũi tên ra console sau khi đóng tệp và thoát game. Số đo đã ghi đủ.
- [work](work/run.log) là đợt trên bản làm việc đã gia cố, quan sát mỗi ván 9,4 giây. Sau năm lượt về Menu, mở màn chuẩn bị, đợi thêm sáu giây rồi quay lại. Bản đo này ghi thêm tải CPU và RAM toàn máy. Godot và trình bọc đều thoát mã 0.
- Để chạy lại, dùng một bản sao tương ứng, áp dụng phần ghi đo trong timing.diff rồi dựng dự án Godot Debug. Biến GOATDUEL_DATA trỏ đến data của game, GOATDUEL_USER tới hồ sơ riêng, PT_OUT tới thư mục mới và PT_CASE đặt là run. Khởi chạy Godot với --path trỏ đến thư mục dự án, --script trỏ đến window.gd, --windowed --resolution 1024x576 --max-fps 60 --audio-driver Dummy. Ghi stdout và lấy mẫu tiến trình bên ngoài mỗi 0,25 giây.

## Cách đọc số đo

Mỗi thư mục chứa ticks.txt, picks.csv, samples.csv và run.log. OPEN ghi đồng hồ Stopwatch, tần số và mã luồng. PICK đo từ trước khi chọn đến khi có lệnh, không tính chờ cấp luồng. FRAME ghi lúc vào DuelScreen._Process. Đếm các mốc FRAME nằm giữa đầu và cuối từng PICK. Dùng các cặp FRAME liên tiếp không xen sự kiện khác để tính khoảng cập nhật theo mili giây, lấy trung vị và phân vị 95 bằng statistics.quantiles. Số lần cập nhật không thay thế số khung vẽ thực tế.

EXIT ghi thứ tự từ 0, thời gian đến lúc có nút Quit to Menu và đến frame_post_draw theo micro giây. Đây là tín hiệu nút được kích hoạt bằng kịch bản. GC_MENU ghi số màn đã đóng, số WeakReference còn sống sau thu gom chủ động và số byte managed. Ván cuối có lần chọn lệnh kết thúc sau CLOSE, nên cần kiểm tra lại sau khi tác vụ kết thúc. RSS tính theo MiB. Tải nền, xuất nhật ký và thu gom chủ động có thể ảnh hưởng phép đo. Không dùng số liệu để suy ra không rò rỉ ở mọi tình huống.

Rà 222 tệp C# và ba tệp JSON trong data/config để tìm ký tự ổ đĩa, UNC hoặc đường dẫn thư mục người dùng tuyệt đối. Không phát hiện đường dẫn máy phát triển theo các mẫu này. Các hằng về giới hạn tìm kiếm và thời gian mạng vẫn giữ nguyên. Xem [đối chứng thay trọng số](../verification/weights.log) và [số liệu không mở cửa sổ](../verification/README.md).
