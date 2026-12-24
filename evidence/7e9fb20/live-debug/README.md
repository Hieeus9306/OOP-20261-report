# Kiểm tra luồng và độ nhạy của ca kiểm thử

Commit `7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b` · Windows · .NET SDK 10.0.400 · Debug, net10.0 · 24/12/2026.

## 4.2 · Luồng chạy trên bản sao có gắn điểm dừng

Dùng bản dựng riêng từ các tệp C# của commit, giữ số dòng gốc và thêm phép ghi ngay trước lệnh dừng. Trình điều khiển dùng cơ chế gỡ lỗi Win32 cho duy nhất tiến trình thử do nó tạo. Với mỗi mốc, mã đo ghi các biến và tối đa 10 khung gọi .NET bằng `StackTrace`, gọi `DebugBreak` rồi chờ trình điều khiển tiếp tục. Tệp [debug-base.events](debug-base.events) ghi số thứ tự, PID, TID và sự kiện. Trong 52 sự kiện `EXCEPTION_BREAKPOINT`, số 0 thuộc lúc khởi động tiến trình. 51 sự kiện tiếp theo khớp 51 cặp WATCH và STACK ở 12 vị trí trong [debug-base.txt](debug-base.txt). Khung gần điểm dừng nhất đứng đầu.

| Luồng | Dòng nhật ký | Quan sát |
|---|---|---|
| SD-01 | 18–19, 42–44 | `FirstTurnCanAttack=False` trong cả hai lượt. Ca kiểm tra xác nhận Main1 lượt 1 không có Battle, Main1 lượt 2 có Battle. |
| SD-02 | 49–62 | P2 bỏ qua ở mắt xích 1. Quyền về P1 với bộ đếm 1. Khi P1 tạo mắt xích 2, bộ đếm về 0 và quyền về P2. |
| SD-03 | 63–67 | Sau hai lần bỏ qua, `DuelEngine.Submit → PassPriorityCommand.Execute → ChainResolver.Pass → ResolveChain`. Sau `PopLast`, lần đầu lấy số 2 còn 1, lần sau lấy số 1 còn 0. Pha cuối ca là Draw. |
| SD-04 | 89–97 | Dấu vân tay trùng nhau. Phòng ABCDEF từ chối ZZZZZZ, giải phóng liên kết và nhận ABCDEF ở lần sau. |
| TC-I-20 | 86–88 | P2 gửi lệnh khi chờ P1. Nhật ký có 0 lệnh trước kiểm tra. Lệnh bị từ chối và mã băm trạng thái không đổi. |
| TC-U-02 | 98–100 | `DeckValidator` nhận bộ 39 lá, ngưỡng cấu hình là 40. |
| TC-U-11 | 101–109 | Cờ đã triệu hồi của P1 giữ nguyên khi P2 vào lượt và chuyển từ đúng sang sai khi P1 vào lượt. |

TC-I-21 dùng Quick Spell giả và ưu tiên ở pha Draw để kiểm tra thứ tự, không đo hiệu ứng của lá bài thật. TC-I-13 dùng kênh trong bộ nhớ. Các khung gọi bất đồng bộ có thể hiện dưới tên `MoveNext`. TC-I-20 gọi trực tiếp engine. Nhãn TC-U-11 ở điểm dừng dùng chung biểu thị vị trí quan sát của `StartTurn`, chỉ dòng 101–109 thuộc lượt gọi trực tiếp của ca này. Các nhãn SD-02 ở `Pass` cũng xuất hiện khi chưa có mắt xích. Đây là kiểm tra tự động tại các nhánh chọn trước. Năng lực tự đặt breakpoint và đọc biến trực tiếp trong IDE vẫn phải kiểm tra khi vấn đáp.

## 5.3 · Tiêm lỗi độc lập trên bản sao dùng xUnit

[Thống kê](runs.csv) lưu thời điểm và SHA-256 của từng TRX. [Danh sách](cases.csv) đối chiếu tên và kết quả từng lượt. [Chi tiết thất bại](failures.txt) trích thông báo và ngăn xếp của xUnit. [Tệp gốc](trx.zip) chứa năm TRX. [Kết quả đối chiếu nguồn](restore.txt) ghi số tệp kiểm tra và mã băm hai tệp sau khi khôi phục.

Cả năm lần chạy cùng 139 phương thức, 185 lượt gồm cả dữ liệu tham số, không bỏ qua lượt nào. Không dùng các thư viện có điểm dừng ở mục 4.2 cho năm lần chạy này.

| Lượt | Đạt | Hỏng | Thay đổi và kết luận |
|---|---:|---:|---|
| base | 185 | 0 | Bản sao gốc. |
| deck-red | 184 | 1 | `DeckValidator.cs:32` đổi điều kiện thành `count < config.MinMainDeck - 1`. TC-U-02 thất bại vì mất `DECK_TOO_SMALL`. Do ca dùng 39 bản MonsterA, `TOO_MANY_COPIES` vẫn tồn tại. |
| deck-green | 185 | 0 | Khôi phục điều kiện gốc và dựng lại. |
| turn-red | 184 | 1 | `DuelState.cs:529` bỏ `GetPlayer(player).ResetTurn()`. TC-U-11 phát hiện cờ của P1 vẫn đúng khi trở lại lượt. |
| turn-green | 185 | 0 | Khôi phục lời gọi và dựng lại. |

Bộ lọc gồm hai namespace kiểm thử và bốn lớp tích hợp. Cả ba ca gỡ đăng ký sự kiện của `DuelEngineFlowTests` đều đạt. Chúng chỉ kiểm chứng xử lý sự kiện bên trong engine. Không dùng kết quả này để kết luận mức giải phóng tài nguyên của toàn bộ giao diện.

Lệnh từ thư mục gốc bản sao, thay `<out>` bằng đường dẫn lưu TRX và `<run>` bằng tên lượt. Lượt đầu khôi phục phụ thuộc. Bốn lượt sau thay `-p:NuGetAudit=false` bằng `--no-restore -m:1`. Mã thoát lần lượt 0, 1, 0, 1, 0.

```powershell
dotnet test tests/GoatDuel.Tests/GoatDuel.Tests.csproj -p:NuGetAudit=false --verbosity quiet --filter 'FullyQualifiedName~GoatDuel.Tests.TV1.|FullyQualifiedName~GoatDuel.Tests.TV2.|FullyQualifiedName~DuelEngineFlowTests|FullyQualifiedName~DuelRuleFlowTests|FullyQualifiedName~PriorityWindowIntegrationTests|FullyQualifiedName~OnlineAiBehaviorTests' --results-directory '<out>' --logger 'trx;LogFileName=<run>.trx'
```

Phạm vi giới hạn ở tập lọc. Đây là lượt thực hành bằng công cụ, chưa xác minh năng lực tự tiêm lỗi, gỡ lỗi và hỏi chéo trong buổi vấn đáp.
