# PT-16 · Kiểm tra trực tiếp qua cửa sổ Godot

**PT-16 đạt.** Hai ván ngày 24/12/2026 cho thấy bài được chia liên tục và từng lá đối thủ úp có nhịp riêng. Khi xác nhận triệu hồi ngửa của người chơi, game không thêm một nhịp chờ sau hoạt ảnh đặt lá.

## Căn cứ đánh giá

- **Hành vi của game.** Trong [EventPacing.cs](https://github.com/dracognize/Goat-Duel-Simulator/blob/7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b/src/GoatDuel.Godot/Screens/Duel/EventPacing.cs#L161-L162), sự kiện xác nhận triệu hồi ngửa của người chơi trả về thời gian chờ bổ sung 0 ms. [Phép thử For_ViewerNormalSummonsFaceUp_DoesNotWait](https://github.com/dracognize/Goat-Duel-Simulator/blob/7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b/tests/GoatDuel.Tests/Integration/EventPacingTests.cs#L116-L126) đã đạt theo [nhật ký kiểm thử](../../test-runs.csv).
- **Đo trên máy thử.** Trong ván B, từ lúc thả chuột đến khung đầu tiên nhận diện lá trên sân mất 206,515 ms với Battle Ox và 69,208 ms với Luster Dragon. Battle Ox xuất hiện muộn hơn khoảng 137 ms và gần như đã ở đích. Hai số đo này bao gồm thời gian xử lý và vẽ trước khi xác nhận triệu hồi.
- **Đối chiếu rubric.** Trong Checklist_BTL_Game_v2026.xlsx, trang Nhóm 02 người, các dòng 12, 14 và 26 không đặt ngưỡng mili giây riêng cho Normal Summon. Các phép đo trên cùng máy được giữ làm minh chứng hiệu năng. Kết luận chỉ áp dụng cho hành vi đã kiểm tra.

## Phạm vi và thao tác

Trên bản Debug `7e9fb20` của Godot 4.7.2 Mono, trợ lý dùng chuột trên cửa sổ Windows để chọn Play vs AI, PT-40 (40 lá chính) gặp zombies (41 lá), Medium, đi trước. Giới hạn 60 khung/giây và cấu hình AI 700 ms. Chế độ cửa sổ yêu cầu 1024 × 576, trình điều khiển âm thanh Dummy. Mỗi ván dừng sau khi triệu hồi ở lượt 3, được lưu vào hồ sơ riêng. Các tệp monitor.gd bên ngoài kho game ghi quan sát, không chọn lệnh, thay đổi luật hoặc đặt trạng thái bàn. Hai ván không thay cho biên bản chơi chéo của sinh viên.

- **Ván A** lưu [ảnh thiết lập](view01-77548992.png), [sau khi chia bài](view02-84312451.png), [Opticlops ở lượt 1](view03-97980306.png), [đầu lượt 3](view07-183611696.png), [Battle Ox và một lá đối thủ úp](view09-204773157.png), [bản lưu](autosave.json) và [nhật ký vẽ](frames.tsv). Sau Creature Swap, đối thủ điều khiển Opticlops. Có một lá từ tay đi vào vùng phép và bẫy ở mốc 163479345 µs và ổn định tại 163652061 µs. Ảnh chụp khi màn hình ổn định, không dùng để suy ra khoảng từ lúc bấm đến lúc hiện bài.
- **Ván B** dùng [nhật ký thả chuột và xử lý](../direct16b/events.tsv), [nhật ký vẽ](../direct16b/frames.tsv), [nhật ký trận](../direct16b/game.log) và [bản lưu](../direct16b/autosave.json). Bộ ghi không lưu PNG khi đo. AI dùng Lightning Vortex rồi úp hai lá. Cả hai lần úp đều quan sát được chuyển động riêng. Mốc đầu hai lần cách nhau 1.096,535 ms, gồm thời gian suy nghĩ của AI.
- [Bảng số đo](timing.csv) chứa các mốc gốc tính bằng micro giây từ khi chạy từng tiến trình. Không lấy hiệu giữa hai ván. Giá trị trong CSV dùng dấu chấm thập phân.

## Diễn giải

| Sự kiện ở ván B | Đo được | Ý nghĩa |
|---|---:|---|
| Thả Start đến lần đầu ghi xáo và chia | 1.055,192 ms | Gồm khởi tạo trận. Không quy toàn bộ cho hoạt ảnh xáo. |
| Chia bài đến đầu lượt 1 | 87 khoảng vẽ, dài nhất 45,368 ms | Hai bộ xáo xong cùng đợt bắt đầu chia. Không tách được thời điểm bắt đầu xoay của từng chồng bài. |
| Hai lá AI úp | 176,063 và 169,529 ms | Lần lượt 10 và 8 vị trí được ghi nhận từ lúc chuyển vùng đến khi đứng yên. |
| Thả chuột chọn ô đến khi thấy Battle Ox | 206,515 ms | Hai vị trí. Đã gần như đến đích ở vị trí đầu. |
| Thả chuột chọn ô đến khi thấy Luster Dragon | 69,208 ms | Sáu vị trí. Chuyển động dễ theo dõi hơn. |

Đo bằng cách lấy thời điểm frame_post_draw đầu tiên có tên quái trong thông tin ô sân trừ thời điểm window_input ghi nhận thả nút chọn ô. Đây là thời gian tới khung Godot vẽ, chưa tính độ trễ màn hình vật lý. Khi lá đã hiện, nhật ký còn chờ xác nhận triệu hồi lần lượt 973 và 1.146 ms. Trong hai đoạn này có 59 và 68 mốc process_frame. Game bật LowProcessorUsageMode, nên khoảng cách dài giữa hai lần vẽ cảnh tĩnh không tự chứng minh game bị treo. Không đặt ngưỡng đạt tùy ý cho độ mượt. Hai lần thử trên hai quái vật ở hai lượt khác nhau chưa đủ để xác định nguyên nhân hay khái quát cho mọi cấu hình.
