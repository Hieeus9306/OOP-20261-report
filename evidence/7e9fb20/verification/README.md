# Kiểm chứng bổ sung trên bản 7e9fb20

Các phép đo ngày 24/12/2026 bổ sung cho Chương V và Phụ lục B.7–B.8, không cộng vào 800 lượt kiểm thử hoặc 16 ca playtest. Bản Godot dùng để đo là bản thử riêng. 222 tệp C# trong phần sản phẩm trùng nội dung với kho game khi bỏ qua khác biệt xuống dòng.

## Trọng số LP

[Nhật ký](weights.log) ghi ba lần nạp cấu hình trong cùng một tiến trình .NET 10. [Chương trình đối chiếu](Weights.cs) gọi JsonConfigProvider và BoardEvaluator từ thư viện đã dựng, chỉ thay tệp trial.json trong thư mục tạm. Khi kiểm tra lại, sao chép Weights.cs và Weights.csproj sang thư mục trống. Truyền DllPath trỏ đến thư mục bản dựng chứa thư viện AI, Domain và Infrastructure. Đối số duy nhất khi chạy là đường dẫn tuyệt đối đến data/config/ai_profiles.json.

## Mở trận và phát lại

| Giới hạn khi chạy | Mẫu RAM | Thao tác | Đầu ra Godot |
| --- | --- | --- | --- |
| 30 FPS | [CSV](30-ram.csv) | [Menu](30-menu.log) | [Console](30-console.log) |
| 60 FPS | [CSV](60-ram.csv) | [Menu](60-menu.log) | [Console](60-console.log) |

[Trình chạy trên máy đo](cycle.py) dùng Python và psutil, với đường dẫn cục bộ đến Godot và bản dựng thử. Biến SAMPLE_FPS nhận 30 hoặc 60. Kịch bản [menu-check.gd](menu-check.gd) phát tín hiệu đến các nút của giao diện. Mỗi lần dùng hồ sơ riêng và bản sao [tệp Replay PT-12](../playtest/save/last_replay.json). Mỗi vòng mở rồi thoát khỏi hai màn đấu, không đợi chơi hết ván. Mẫu 0 lấy khi Menu sẵn sàng, các mẫu 1–20 lấy sau khi quay lại Menu. Bộ nhớ thường trú tính bằng rss_bytes chia 1.048.576. Các mẫu không đo bộ nhớ GPU hoặc chất lượng âm thanh. Thời gian nạp trên máy phát triển không xác nhận yêu cầu máy sạch.

## Đối chiếu điểm

[Phiếu tự đánh giá](../../../outputs/Checklist-Nhom-76.xlsx) dùng bản sao mẫu Excel. Mức đề xuất theo tài liệu hiện có là 8,875/10 trước khi áp cổng. Mức 9,0 là kết quả làm tròn khi giữ giả định mặc định của mẫu. Xem [chi tiết từng tiêu chí](../../checklist-regrading-final-check.json). Nhóm cần trình diễn trực tiếp phần gỡ lỗi, mở rộng lớp và tiêm lỗi. Kịch bản chạy tự động không xác nhận việc chơi chéo trực tiếp.
