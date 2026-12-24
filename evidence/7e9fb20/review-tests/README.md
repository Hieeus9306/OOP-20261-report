# Đối chiếu sáu tiêu chí ngày 24/12/2026

[Báo cáo](../../../outputs/main.pdf) · [Phiếu tự đánh giá](../../../outputs/Checklist-Nhom-76.xlsx)

| Mục | Trang in | Hồ sơ kiểm tra |
|---|---|---|
| 2.3 | 96–97, 134, 136 | [Hai đợt đo Godot](../ui-check/README.md) |
| 2.4 | 86–87, 135 | [Phân tích mã](../domain-audit/README.md), [tham chiếu phương thức](../domain-audit/symbols.log), [dòng đã chạy](../domain-audit/coverage.csv) |
| 4.2 | 56–61, 111, 134 | [Ngăn xếp gọi, giá trị biến và vị trí dừng](../live-debug/README.md) |
| 4.4 | 87–89, 135 | [Kết quả thử trên miền](../domain-audit/probe-after.log), [hồi quy](../domain-audit/guard-tests.trx) |
| 4.6 | 70, 136 | [Thử thay hai triển khai](../ocp-check/README.md) |
| 5.3 | 110–111, 134 | [Năm lần chạy](../live-debug/runs.csv), [chi tiết lỗi](../live-debug/failures.txt), [hoàn nguyên](../live-debug/restore.txt) |

## Thao tác cần tự trình diễn

- **4.2**. Đặt điểm dừng trên luồng trạng thái và luồng tuần tự theo Bảng 105. Theo dõi người có quyền quyết định, lượt, số lần bỏ qua và mắt xích cuối. Thử gửi lệnh sai quyền. Chỉ ra điểm chặn trước khi trạng thái bị ghi.
- **4.6**. Tắt trợ lý AI, dùng bản sao sạch, tự thêm biến thể và đăng ký tại điểm lắp ráp. Chạy cùng đầu vào trước và sau, giải thích vai trò của các lớp, chi phí của hai cách mở rộng và câu hỏi chéo. Không thay lõi xử lý ván.
- **5.3**. Dùng bản sao riêng, chạy tối thiểu 26 ca rồi tiêm từng lỗi. Với TC-U-02, chỉ ra mã vi phạm biến mất. Với TC-U-11, theo dõi cờ khi quay lại lượt P1. Giải thích nguyên nhân qua Call Stack và Watch, trả lời về ca của luồng còn lại, khôi phục từng thay đổi và chạy lại đến khi tất cả đạt.

## Kiểm thử bản làm việc

Mã nền 7e9fb20. Tệp SHA256SUMS.txt ghi sáu tệp khác với mốc Git. Bốn tệp sản phẩm bảo vệ bất biến và dùng lại hàm màu. Hai tệp kiểm thử bổ sung hồi quy và sửa phép đếm dòng cố định. Không dùng số liệu toàn bộ bộ thử gốc để suy ra số ca đã chạy trên bản làm việc.

Chạy từ thư mục Goat-Duel-Simulator, dùng .NET SDK 10.0.400 và bộ Debug đã dựng. Trỏ biến thư mục xuất và --results-directory đến nơi lưu riêng khi lặp lại.

```powershell
$env:GOAT_CARD_COVERAGE_REPORT_DIR = (Resolve-Path '../Report/Báo cáo/evidence/7e9fb20/review-tests').Path
dotnet test tests/GoatDuel.Tests/GoatDuel.Tests.csproj --no-build -m:1 -c Debug --filter 'FullyQualifiedName~CardPoolAcceptanceTests|FullyQualifiedName~DuelStateInvariantTests|FullyQualifiedName~DuelEngineFlowTests|FullyQualifiedName~DuelRuleFlowTests|FullyQualifiedName~PriorityWindowIntegrationTests|FullyQualifiedName~DeckValidatorTests|FullyQualifiedName~DuelStateTests|FullyQualifiedName~ChainResolverTests|FullyQualifiedName~AiControllerTests' --results-directory $env:GOAT_CARD_COVERAGE_REPORT_DIR --logger 'trx;LogFileName=focused.trx' --verbosity quiet
```

Passed: 44, Failed: 0, Skipped: 0

Kết quả từng ca ở [focused.trx](focused.trx). Tám lớp có lượt chạy. Bộ lọc có cả ChainResolverTests nhưng không có lớp cùng tên trong kết quả. Xem phép đo thực thi ChainResolver trong [coverage.csv](../domain-audit/coverage.csv). Các tập có ca trùng nhau, không cộng dồn tổng. [CardIdCoverage.csv](CardIdCoverage.csv) có 1.703 mã phân biệt và tiêu đề. [LuaApiGaps.csv](LuaApiGaps.csv) chỉ có tiêu đề trong lần xuất này. Đây là kết quả của tập lá và điều kiện lọc đã chạy.
