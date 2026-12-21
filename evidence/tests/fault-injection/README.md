# Kết quả tiêm lỗi đã lưu

Người thực hiện: trợ lý trong lượt trước; không tính là lượt của thành viên. Căn cứ `df26a06`; worktree tạm đã gỡ theo nhật ký bàn giao. Không thực hiện đợt tiêm lỗi mới trong phiên tiếp nhận.

## Dữ liệu máy đọc từ TRX

- `baseline`: {"total": "44", "executed": "44", "passed": "44", "failed": "0", "error": "0", "timeout": "0", "aborted": "0", "inconclusive": "0", "passedButRunAborted": "0", "notRunnable": "0", "notExecuted": "0", "disconnected": "0", "warning": "0", "completed": "0", "inProgress": "0", "pending": "0"}; FAIL: 

- `fault-2`: {"total": "44", "executed": "44", "passed": "43", "failed": "1", "error": "0", "timeout": "0", "aborted": "0", "inconclusive": "0", "passedButRunAborted": "0", "notRunnable": "0", "notExecuted": "0", "disconnected": "0", "warning": "0", "completed": "0", "inProgress": "0", "pending": "0"}; FAIL: GoatDuel.Tests.TV1.ChainTests.Chain_AddLinkWithLowerSpeed_ThrowsInvalidChainLinkException

- `fault-3`: {"total": "44", "executed": "44", "passed": "43", "failed": "1", "error": "0", "timeout": "0", "aborted": "0", "inconclusive": "0", "passedButRunAborted": "0", "notRunnable": "0", "notExecuted": "0", "disconnected": "0", "warning": "0", "completed": "0", "inProgress": "0", "pending": "0"}; FAIL: GoatDuel.Tests.TV2.DeckValidatorTests.Validate_DeckWith39Cards_ReturnsDeckTooSmall


## Diễn giải

- Baseline: 44/44 PASS, 0 FAIL, 0 skip (TRX), 18/12/2026 22:13–22:21 theo tệp `.time`.
- Lỗi 1: `Chain.PopLast` đổi lấy và xóa mắt xích cuối sang mắt xích đầu (LIFO thành FIFO). `Chain_PopLast_ReturnsLastLinkAndRemovesIt` đã FAIL: Source kỳ vọng 1, thực tế 0 (`fault-1.log`, dòng assertion ở test 233). **Không có `fault-1.trx`, log chưa có dòng tổng kết; tệp `.time` chỉ có một mốc 22:35:58. Không khẳng định 43 PASS/1 FAIL/44 cho lượt này.** Bản thử trước đó không biên dịch do unreachable code (`fault-1-attempt1-compile-error.log`), không được tính là test FAIL. Dùng diff chuẩn hóa vì diff gốc đổi toàn tệp do xuống dòng.
- Lỗi 2: `Chain.AddLink` hạ kiểm tra từ MinimumNextSpeed xuống Spell Speed 1; `AddScriptedLink` giữ nguyên. TRX: 43 PASS, 1 FAIL trên 44. Test `Chain_AddLinkWithLowerSpeed_ThrowsInvalidChainLinkException` không nhận ngoại lệ như kỳ vọng.
- Lỗi 3: `DeckValidator.Validate` hạ ngưỡng Main Deck tối thiểu đi 10 card. TRX: 43 PASS, 1 FAIL trên 44. Test `Validate_DeckWith39Cards_ReturnsDeckTooSmall` không còn nhận DECK_TOO_SMALL.
- Chưa có lượt chạy xanh sau khi hoàn tác trong bộ tệp lưu. Baseline là mốc xanh trước khi tiêm, không được diễn giải thành kết quả sau sửa.

## Khả năng tái lập

Brief cũ yêu cầu chạy cùng bộ lọc các lớp liên quan nhưng log không lưu chuỗi lệnh đầy đủ. TRX lưu tên 44 lượt thực thi, có thể dựng lại tập ca từ `baseline.trx`. Không chép một lệnh đoán thành lệnh đã chạy. Các tệp gốc được giữ nguyên; báo cáo chỉ diễn giải bằng lời.
