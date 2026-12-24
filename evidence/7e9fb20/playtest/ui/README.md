# Giao diện Godot 4.7.2 trên Windows

Lượt được ghi trong [screen.log](screen.log) dùng bản Debug từ commit `7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b`. Tín hiệu được phát trên điều khiển thật của cảnh `Main.tscn`, gồm nút bấm, ô tìm kiếm, chọn bộ bài và chọn hành động. Ảnh PNG được lưu từ khung hình của game ở 1024 × 576. Âm thanh dùng trình điều khiển Dummy. Thời gian trong nhật ký tính bằng mili giây từ khi tiến trình Godot bắt đầu.

## Đối chiếu bộ bài

- PT-01 và PT-02. [Sau khi thêm Fusion](PT02-fusion.png), [lưu bộ bài](PT01-save.png) và [tệp PT-40](PT-40.json). Thousand-Eyes Restrict có ID 63519819, xuất hiện một lần ở Extra. Main vẫn có 40 lá.
- PT-05. Sau thao tác New, chọn lại PT-40 trong danh sách. [Tên trên giao diện](PT05-reload.png) trùng tên tệp đã lưu. Hai mảng Main và Extra của [bản lưu lại với tên khác](PT-40-reloaded.json) trùng từng phần tử với bản đầu, gồm ID, số lượng và thứ tự. 
- PT-09. [39 lá](PT09-39.png) bị báo thiếu. [40 lá](PT10-one.png) và [60 lá](PT09-60.png) hợp lệ. Thử [thêm Jar of Greed](PT09-61.png) giữ nguyên số lượng 60.
- PT-10. [Pot of Greed lần đầu](PT10-one.png) đưa Main lên 40. [Lần hai](PT10-two.png) báo tối đa một bản. [Dark Hole](PT10-forbidden.png) xuất hiện trong kết quả tìm nhưng bị cấm thêm.

## PT-16 theo kịch bản ban đầu

Kết quả kiểm tra bằng chuột sau đó có trong [biên bản hai ván bổ sung](../direct16/README.md).

- Trận PT-40 gặp goat_control, AI Medium. [Thiết lập](PT16-setup.png), [sau chia bài](PT16-open.png), [sau triệu hồi](PT16-summon.png) và [đầu lượt 3](PT16-after.png). Mốc 278007 đã có thông báo xáo 40/40 của hai bộ và chia bài. Mốc 307227 và 308427 ghi hai lần đối thủ chuyển lá từ tay vào vùng Spell & Trap. Khoảng cách 1200 ms có cả thời gian quyết định của AI. Ở lượt 3, [Trap Hole](PT16-summon-turn3.png) phản ứng với Archfiend Soldier.
- Trận tiếp theo. Mốc 382884 chọn vị trí. Ô có thông tin Opticlops tại 382941. Nhật ký xác nhận triệu hồi tại 383783. Nút End khả dụng tại 384623. [Ảnh sau triệu hồi](PT16-summon-match2.png). Ba khoảng kể từ khi chọn ô lần lượt là 57, 899 và 1739 ms.
- Trận cuối. Hai chồng bài còn đang xoay trong lúc chia bài ở mốc 397129 và 397165. Mốc 397185 không còn góc xoay của hai chồng bài. Các mốc này chỉ bao quát phần cuối hoạt ảnh. Không dùng chúng để ước tính tổng thời lượng xáo.
- Chưa có ngưỡng định lượng cho cảm giác khựng hoặc trễ trong kịch bản. Nhật ký xác nhận thứ tự, phản hồi và khoảng thời gian quan sát được trên máy này.

## Cách tái hiện ngoài kho game

Dựng bản sao 7e9fb20 với .NET 10 và Godot 4.7.2 Mono. Chép các tệp trong `runner` vào thư mục chứa `project.godot` của bản sao thử nghiệm. Đặt `GOATDUEL_DATA` trỏ tới dữ liệu game, `GOATDUEL_USER` tới thư mục hồ sơ mới, `PT_OUT` tới thư mục trống dành cho kết quả và `PT_CASE` là `screen`. Chạy từ thư mục dự án Godot bằng lệnh sau.

```
godot --script res://pt.gd --audio-driver Dummy --resolution 1024x576 --windowed --max-fps 45
```

Tệp pt.gd lần lượt nạp trial3 đến trial13. Bản ghi thực tế có thời gian chờ giữa các bước để kiểm tra từng màn hình. Ván đấu qua giao diện có ngẫu nhiên, tên lá, kết quả và thời gian có thể khác. Nếu xuất hiện hộp thoại khác, cần đối chiếu lại trạng thái trước khi tiếp tục. Không dùng hồ sơ chơi chính hoặc ghi đè thư mục kết quả gốc.
