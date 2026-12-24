# Kết quả 16 kịch bản trên bản dựng 7e9fb20

Ngày chạy 24/12/2026. Đối chiếu theo mã trong Phụ lục B.4 của báo cáo. Bảng [playtest.csv](playtest.csv) liệt kê kết quả và các đường dẫn tương đối phân cách bằng dấu `|`. **16/16 ca playtest đạt**, bao gồm [PT-16](direct16/README.md). Hai ván kiểm tra bổ sung dùng chuột trên cửa sổ game. Các phép thử theo kịch bản trước đó được giữ riêng. Chưa có xác nhận chơi chéo trực tiếp của sinh viên.

| Phạm vi | Mã | Minh chứng |
|---|---|---|
| Chơi trực tiếp trên Godot | PT-16 | [Hai ván và số đo](direct16/README.md) |
| Giao diện Godot theo kịch bản | PT-01, 02, 05, 09, 10, 16 | [Nhật ký cùng ảnh chụp](ui/README.md) |
| Lệnh đấu trên engine | PT-06, 07, 08, 11, 15 | [Hai lượt với các seed cố định](duel/README.md) |
| Hai tiến trình qua TCP loopback | PT-04, 14 | [Nhật ký host, guest và kết nối](online/README.md) |
| Quyết định AI, phát lại và xử lý tệp lỗi | PT-03, 12, 13 | [Hai lượt đo, bản ghi trận và hộp thoại Godot headless](save/README.md) |

Các kịch bản thử nằm ngoài kho game. Để tái hiện, dùng thư mục riêng cho dữ liệu người chơi, giữ nguyên thư mục dữ liệu đầu vào và đọc hướng dẫn từng nhóm. Dùng [SHA256SUMS.txt](SHA256SUMS.txt) để đối chiếu nội dung tệp. Các lượt này được ghi riêng với bộ 800 lượt kiểm thử tự động ban đầu.
