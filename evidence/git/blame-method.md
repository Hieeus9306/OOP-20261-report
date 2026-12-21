# Phương pháp blame

Thu thập 2026-12-17 22:23 (+07:00), commit `df26a06`, bản clone `Goat-Duel-Simulator`. Script: `stats.py` (cùng thư mục), chạy `python -I stats.py`.

Lệnh cho từng tệp: `git blame -w -M -C --line-porcelain HEAD -- <tệp>`; đếm dòng nội dung (dòng bắt đầu bằng TAB trong porcelain) mà sau khi `strip()` không rỗng, gán cho trường `author`. `-w` bỏ qua khác biệt khoảng trắng; `-M`/`-C` theo dõi dòng di chuyển/sao chép trong và giữa các tệp.

Danh sách tệp: `git ls-files -z -- src tests`, lọc đuôi `.cs`.

| Phạm vi | Định nghĩa chính xác | Số tệp |
|---|---|---|
| (a) `a_logic` | `src/**/*.cs` trừ `src/GoatDuel.Godot/**` và `src/GoatDuel.Console/**`; trừ tệp có `/obj/` trong đường dẫn, `*.g.cs`, `*.Designer.cs` | 175 |
| (b) `b_all_src` | toàn bộ `src/**/*.cs` đã theo dõi | 215 |
| (c) `c_tests` | `tests/**/*.cs` đã theo dõi | 73 |

Kết quả (`blame.csv`):

| Phạm vi | Tong Manh Hung | Hieeus31205 | Tổng dòng không trống |
|---|---|---|---|
| (a) logic | 13.829 (58,7 %) | 9.718 (41,3 %) | 23.547 |
| (b) toàn bộ src | 15.848 (52,3 %) | 14.458 (47,7 %) | 30.306 |
| (c) tests | 8.403 (53,7 %) | 7.259 (46,3 %) | 15.662 |

Giới hạn cần ghi: (1) blame theo tài khoản Git, không theo người thật; (2) `-w -M -C` vẫn có thể gán sai cho người thực hiện commit tái cấu trúc/định dạng lại (ví dụ `3f20f37` đổi CRLF trên `DuelContext.cs`, `DuelEngine.cs`; `-w` bỏ qua khác biệt khoảng trắng nên ảnh hưởng nhỏ nhưng không kiểm chứng riêng); (3) lịch sử có `revert` ngày 2026-12-09 (`95a1836`) nên một số dòng được gán cho người thực hiện revert/khôi phục; (4) trong tệp `.cs` có comment/dòng XML-doc cũng được tính (chỉ loại dòng trống); (5) chênh lệch giữa (a) và (b) là phần Godot/Console.
