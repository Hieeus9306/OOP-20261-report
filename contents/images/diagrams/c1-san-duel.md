# Bố cục sân duel Goat Format

Nguồn chỉnh sửa: `c1-san-duel.drawio` (mở bằng diagrams.net/draw.io).
Các bản xuất: PDF vector cho LaTeX, SVG và PNG 1800 px để xem trước.

Sơ đồ khái quát các vùng; không mô phỏng chi tiết giao diện game.
Mỗi hàng Monster Zone và Spell/Trap Zone được gom thành một khối ghi rõ 5 ô.
Hand là một khối, không vẽ lá bài. Không đánh số từng vị trí.
Hai nửa sân đối xứng; Monster gần tâm sân, Spell/Trap phía sau;
các vùng phụ giữ phía tương ứng với `FieldLayout.cs` trong game.
Khoảng cách và kích thước được giản lược để hình gọn trong báo cáo.
Sắc xám chỉ giúp phân biệt hai hàng, không biểu thị trạng thái bài.

Sinh lại toàn bộ hình bằng `python agent-work/tools/redraw_duel_field.py` từ thư mục Report.
Script sinh draw.io rồi xuất SVG/PDF/PNG bằng renderer vector cục bộ;
không gửi dữ liệu lên dịch vụ bên ngoài. Renderer hỗ trợ các hình chữ nhật,
nhãn và đường thẳng sử dụng trong hình này.

Bản Salt cũ và ảnh cũ được lưu tại `agent-work/backups/duel-field-redesign/`.
