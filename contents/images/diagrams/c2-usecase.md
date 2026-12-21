# Bố cục Use Case tổng

12 use case chia thành hai cột trong biên hệ thống. Cột trái gồm các UC dùng
chung với đối thủ và kết thúc duel; cột phải gồm thiết lập, chọn chế độ,
lưu/tiếp tục, Replay và thống kê. Người chơi ở trên, nối theo khoảng trống
giữa hai cột. Đối thủ Online và AI ở ngoài cạnh trái, gần nhóm UC-04 đến UC-08.
Người chơi và Đối thủ Online dùng hình người; AI dùng hình chữ nhật `«actor»`.
Các liên kết là association không hướng; giữ nguyên 21 quan hệ ban đầu.

Nguồn ngữ nghĩa: `c2-usecase.puml`. Nguồn chỉnh sửa vị trí: `c2-usecase.drawio`.
Hình PDF/SVG/PNG hiện dùng bố cục tọa độ cố định, không dùng auto-layout của PlantUML.
Xuất lại bằng `python agent-work/tools/draw_usecase_layout.py` từ thư mục Report.
Script đối chiếu đủ nhãn và quan hệ với bản trước khi sửa, xuất bằng vector cục bộ.
Script tạo lại bố cục mặc định; các chỉnh sửa thủ công trong draw.io cần xuất từ draw.io.

Các đường nối không chạy qua use case khác và không dùng chung đoạn thẳng.
Một số association ở lề trái còn giao cắt do giữ đủ liên kết của hai actor;
điểm giao không có nút và không biểu thị quan hệ giữa các association.
Bản trước khi chỉnh nằm trong `agent-work/backups/usecase-layout/`.
