# Chỉ mục minh chứng cho báo cáo

**Phiên bản** `7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b`. Công cụ đo là .NET SDK 10.0.400, runtime 10.0.11, Windows x64. Bản dựng và dữ liệu người dùng thử nghiệm nằm ngoài kho game.

| Đối chiếu | Tệp tham khảo | Phạm vi |
|---|---|---|
| Căn cứ | [Rubric](rubric-excel.csv), [điều kiện](rules-extra.csv) | Trích Excel từ sheet Nhóm 02 người và Rubric A-F & Vấn đáp |
| Nội dung và UML | [Bộ bài](deck-inventory.csv), [combo](combos.csv), [kiểu C#](source-types.csv), [phụ thuộc](dependencies.csv) | Phân biệt dữ liệu, kiểu trong sản phẩm và các lớp tham gia sơ đồ |
| Kiểm thử | [Build](build.log), [TRX](full.trx), [theo lớp](test-classes.csv), [từng lượt](test-runs.csv) | 800 lượt ở cấu hình mặc định. Bảng test-selection.csv là mẫu 28 phương thức để kiểm toán độc lập, có phạm vi riêng so với 58 dòng TC-U và TC-I ở Phụ lục B |
| Hồi quy | [Tên lịch sử](bug-log.csv), [danh sách phương thức](test-methods.csv) | Tên cũ không được coi là PASS khi không tìm thấy trong bản chốt |
| Phép thử riêng | [Xuất CSV](coverage.trx), [dữ liệu](CardIdCoverage.csv), [API miền](probe.log) | Xuất CSV lỗi sau khi ghi tệp. Bất biến miền đã thử độc lập trên dữ liệu giả lập |
| Khôi phục | [Ghi](write.log), [đọc](read.log), [deck](sample.json), [checkpoint](checkpoint.json), [kết quả](end.json) | Hồ sơ tạm, hai tiến trình. Không xác nhận thay cho thao tác giao diện |
| Kiểm chứng bổ sung | [Trọng số AI, chuyển màn và bảng điểm](verification/README.md) | Đo riêng trên bản thử. Không cộng vào kết quả bộ kiểm thử mặc định. |
| Playtest | [16 kịch bản](playtest/playtest.csv), [cách đối chiếu](playtest/README.md) | 16/16 ca đạt trong phạm vi thử. Số đo PT-16 và trạng thái đối chiếu ở Phụ lục B.4, tách khỏi 800 lượt tự động. |
| Cân bằng | [Từng trận](matches.csv), sáu tệp log theo tên cặp | Mỗi hàng trỏ đến tệp p1-p2.log và seed tương ứng. Không gộp với 81 trận cũ |
| Lịch sử | [Commit](git-commits.csv), [theo tuần](git-weeks.csv), [mẫu diff](git-sample.csv), [blame](git-blame-files.csv) | Thời gian tác giả. Chỉ tính các dòng không trống cho blame |
| Kiểm tra PDF | [Biên bản](report-audit.json) | Kiểm tra đường dẫn mã theo tệp cục bộ, đích tham chiếu, tràn lề và các mã phân công trong phần văn bản |

## Tái lập loạt trận

Tại bản sao có đủ dữ liệu, chạy từng cặp có thứ tự khác mức trong ba mức Easy, Medium, Hard. Ví dụ sau dùng PowerShell và thư mục hồ sơ tạm mới.

```powershell
$profileDir = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
dotnet src/GoatDuel.Console/bin/Release/net10.0/GoatDuel.Console.dll --data ./data --user $profileDir --deck1 goat_beatdown --deck2 goat_beatdown --ai1 Easy --ai2 Medium --seed 42 --duels 3 --max-commands 2000
```

Console chạy seed 42, 43, 44. Chỉ số wall_ms tính tổng thời gian từ lúc gọi tiến trình đến khi kết thúc ba trận, bao gồm nạp thư viện. Ngân sách tìm kiếm dựa trên đồng hồ thực nên cùng seed vẫn có thể cho kết quả khác giữa các lần chạy. Các tệp log và TRX chứa đường dẫn máy đo. 
