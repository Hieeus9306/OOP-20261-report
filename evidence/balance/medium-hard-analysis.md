# Vì sao Medium và Hard cho kết quả gần trùng với cùng seed

Nguồn: code tại commit căn cứ trong bản clone (chỉ đọc), `results.csv` và `run-*.log` cùng thư mục. Không chạy trận mới.

## Kết luận ngắn
Không có lỗi ánh xạ nào làm Hard chạy thành Medium. Sự trùng hợp có hai nguyên nhân đã chứng minh từ code (AI Medium/Hard hoàn toàn tất định; Hard dùng cùng bộ chấm, cùng luật kinh nghiệm và cùng cách chấm nút lá với Medium) và một nguyên nhân khả dĩ chưa kiểm (Hard hết hạn giờ 1 s nên suy biến về chấm tĩnh).

## Đã chứng minh từ code
Đường dẫn tính từ `src/` của bản clone.

1. Ánh xạ dòng lệnh đúng. `--ai1/--ai2` đi qua `ParseDifficulty` dùng `Enum.TryParse<Difficulty>` (GoatDuel.Console/Program.cs:205-206, 226-229); `CreateAi` ánh xạ Easy -> `RandomFilteredStrategy`, Medium -> `GreedyUtilityStrategy`, còn lại -> `LookaheadStrategy` (GoatDuel.Composition/GameServices.cs:168-177). `Level` của hai lớp là Medium (GoatDuel.AI/Strategies/Strategies.cs:221) và Hard (:305). Hard dùng tham số mặc định depth=3, beam=5, nodeBudget=400, deadline 1000 ms (Strategies.cs:293, 291); `CreateAi` không truyền tham số nào khác.
2. Medium và Hard không dùng RNG. `seed` truyền vào `CreateAi` chỉ được dùng cho Easy (`new SeededRandom(seed ^ 0xA1A1A1A1UL)`, GameServices.cs:173). Console đặt AI P1 = seed, AI P2 = seed+1 (Program.cs:115-116) nhưng điều đó vô nghĩa với Medium/Hard. Cùng seed nghĩa là cùng xáo bài và cùng thế mở đầu; hai chiến lược tất định chỉ rẽ nhánh ở quyết định mà chúng chọn khác nhau. Vì vậy các cặp MM/MH/HM/HH cùng seed giống nhau cho tới điểm rẽ nhánh đầu tiên, và hash trận trùng khi không có điểm rẽ nào (xem bảng dưới).
3. Cùng thành phần chấm. Cả hai dùng cùng `BoardEvaluator` (AiWeights), cùng danh sách luật kinh nghiệm `CreateAiHeuristics()` (GameServices.cs:174-175, 181-182), cùng `ActionBias`, cùng `ActionGrouping.IgnoringSlot` (Strategies.cs:229, 231, 321, 415, 426). `data/config/ai_profiles.json` chỉ có một bộ trọng số dùng chung, không phân theo mức.
4. Nút lá của Hard gần như là điểm của Medium. Medium chấm một action bằng `ApplyAndSettle` + `AnswerPrompts` + `FinishTurn` + `Evaluate` (Strategies.cs:248-258). Hard khi `depth <= 0`, hết node, hết giờ hoặc `pending == null` cũng chạy `FinishTurn` (lượt mình) rồi `Evaluate` (Strategies.cs:351-367); `EvaluateSettled` dùng `Evaluate` sau `Settle` (:389-395). Phần Hard thêm so với Medium: đối thủ chơi lượt kế bằng quái đang thấy (:359-366), min/max nhiều tầng (:370-385), chỉ giữ K=5 con. Phần thêm này chỉ làm đổi lựa chọn khi nó đổi thứ tự xếp hạng của các action.
5. Beam gốc xếp hạng bằng cùng điểm kiểu Medium. Ở gốc, các con được xếp theo `EvaluateSettled + ActionBias + Adjustment` rồi chỉ giữ 5 con đầu (Strategies.cs:424-426, 441-443). Nếu action tốt nhất của Medium nằm trong 5 con này và không bị nhánh sâu hơn đảo thứ tự, Hard chọn giống Medium.
6. Hard phụ thuộc đồng hồ thật. `TimeUp` dùng `TimeProvider.System` (Strategies.cs:298, 397). Khi hết giờ: `Expand` ngừng fork thêm (chỉ giữ các con đã thử theo thứ tự legal action, :419), và `Search` rơi vào nhánh nút lá (:351) nên các nhánh còn lại chỉ chấm tĩnh kiểu Medium, không tìm sâu. `Choose` vẫn trả "nước tốt nhất đã thấy" (:334) nên không có lỗi/ngoại lệ, chỉ giảm chất lượng tìm kiếm.
7. Medium cũng có hạn giờ 1 s nhưng chỉ chặn việc thử thêm câu trả lời; hết giờ vẫn chấm một lần mỗi action (Strategies.cs:203-204, 252, 260). Nên Medium không bị suy giảm theo cách Hard bị.

## Số liệu log cùng seed (results.csv, run-*.log)
Tên cặp theo (ghế P1)(ghế P2). Ô: thắng, lượt, số command.

| seed | MM | MH | HM | HH |
|---|---|---|---|---|
| 2000 | P1, 11, 116 | P1, 9, 108 | P1, 11, 115 | P1, 9, 108 |
| 2001 | P2, 16, 168 | P2, 16, 168 | P2, 16, 165 | P2, 16, 165 |
| 2002 | P1, 9, 108 | P1, 9, 112 | P1, 9, 108 | P1, 9, 108 |
| 2003 | P1, 9, 101 | P1, 9, 99 | P1, 9, 101 | (không chạy) |
| 2004 | P2, 10, 112 | P2, 10, 113 | P2, 10, 112 | (không chạy) |
| 2005 | P1, 7, 83 | P1, 7, 82 | P1, 7, 83 | (không chạy) |

Từ các dòng `commands=... hash=...` trong log:
- Seed 2003 và 2004: hash HM trùng hoàn toàn hash MM (f4f667d7cb580a8e, 3d6fde7482f25767). Nghĩa là Hard ở ghế P1 chơi y hệt Medium ở mọi command của cả trận.
- Seed 2001: hash HM trùng hash HH (9c02fa833688469a); MM và MH khác hash (8643c3e0d2a1a362 so với 3a767b762f4dc71a) nhưng cùng 168 command.
- Các seed còn lại: số command lệch 1-4, nghĩa là có điểm rẽ nhánh nhưng kết quả cuối vẫn trùng. Mẫu rất nhỏ: 6 seed, và Hard-Hard chỉ có 3 trận.

Log chỉ ghi `commands` và `hash`, không ghi lựa chọn từng quyết định, nên không xác định được điểm rẽ nhánh đầu tiên hay số lần Hard hết giờ.

## Giả thuyết chưa kiểm
- H1: Hard hết hạn giờ 1 s ở nhiều quyết định. Căn cứ gián tiếp: thời gian trung vị mỗi command 350-760 ms ở các cặp có Medium/Hard (M1-balance-perf.md), máy i5-6300U 2 nhân có tải nền; mỗi `Fork` trên engine có Lua phải phát lại, và `Expand` ở gốc đã fork từng action (Strategies.cs:421). Nếu H1 đúng thì Hard suy biến về chấm tĩnh từng action như Medium, giải thích hash trùng. Kiểm bằng cách đếm số lần `TimeUp` trong `Choose` (cần log hoặc công cụ, không có sẵn) hoặc chạy Hard với deadline lớn hơn trên máy rảnh và so hash.
- H2: ở các thế bài Goat Beatdown vs Control của các seed này, hàm chấm một bước đã đủ phân biệt nước tốt nhất nên tìm sâu không đổi lựa chọn. Kiểm bằng tập seed và deck rộng hơn.
- H3: Kết quả Medium vs Hard 6-6 (12 trận) không đủ để kết luận Hard mạnh hơn hoặc yếu hơn Medium; Wilson 25-75% đã nêu ở summary.md.

## Hệ quả cho báo cáo
Không nên viết rằng Hard mạnh hơn Medium. Nên ghi đúng: Hard thiết kế thêm tìm kiếm minimax có beam, nhưng thực nghiệm nhỏ không tách được hai mức; nguyên nhân khả dĩ là dùng chung bộ chấm và hạn giờ 1 s trên máy yếu (chưa kiểm).
