# 4.6 · Thử hai điểm mở rộng của Goat Duel Simulator

**Phạm vi.** Phiên thử kỹ thuật có trợ lý AI, dùng mã tại `7e9fb20`, .NET SDK 10.0.400 và dữ liệu trò chơi cục bộ. [Nhật ký](comparison.log) ghi ba lần biên dịch thành công và hành vi của các lệnh trên engine. Chưa đánh giá khả năng tự viết lớp khi tắt AI, phần hỏi chéo hoặc việc hiển thị thông báo trên giao diện Godot. Không suy ra điểm vấn đáp từ kết quả này.

| Ca đối chứng | Bản gốc | Bản mở rộng |
|---|---|---|
| Ambush Power 40 lá | Vào ván | Vào ván |
| Thêm lá 66788016, tổng 41 | Vào ván | Từ chối với `EXACT_40` |
| Thay một lá trong bộ 40 bằng 83764718 | `BANNED_CARD` | `BANNED_CARD` |
| AI Vừa, chưa có lệnh tấn công | Triệu hồi 32 ô 0 | Triệu hồi 32 ô 0 |
| AI Vừa, quái 500 ATK đối diện 1.850 ATK | Chuyển sang Main 2 | Tuyên bố tấn công |

[ExactForty](deck.diff) bọc `IDeckValidator` và giữ lỗi gốc. Hai dạng `Validate` dùng cho Deck Builder và khởi tạo trận trả kết quả thống nhất với `EngineFactory.Create` và `Start`. Nếu phát hiện lỗi khi khởi tạo, ván bị chặn trước `Start`.

[AttackFirst](attack.diff) bọc `IAIStrategy` ở nhánh Medium của `GameServices.CreateResumableAi`. Dùng hai bộ quái thường hợp lệ để dựng trường hợp phân biệt rõ ưu tiên tấn công. Với seed 42, tám lệnh đầu đưa hai bản tới cùng mã trạng thái `d6084a4f2a166abc` và bốn lựa chọn. Engine nhận cả hai quyết định khác nhau. Việc ưu tiên tấn công có thể bất lợi khi đối thủ mạnh hơn. Mục tiêu phép thử là xác minh thay đổi hành vi.

## Cách tái lập

1. Dùng ba thư mục độc lập cùng cấp `baseline`, `deck`, `attack`, mỗi thư mục chứa `src` và `Directory.Build.props` tại commit trên. Áp từng diff vào bản sao cùng tên. Mỗi diff chỉ thêm một lớp và đổi một dòng đăng ký trong `GameServices`.
2. Trong mỗi thư mục tạo `probe/Program.cs` từ [chương trình đối chứng](probe.cs.txt) và `probe/Check.csproj` từ [dự án gốc](baseline.csproj.txt) hoặc [dự án biến thể](variant.csproj.txt). Dự án biến thể biên dịch lại các lớp Composition cùng chương trình thử và dùng lại bảy thư viện đã biên dịch từ bản gốc. Mỗi bản dùng thư mục người dùng mới.
3. Biên dịch bản gốc trước bằng `dotnet build probe/Check.csproj -m:1` để tạo đủ thư viện. Khi đã có thư viện, lệnh dùng cho lượt ghi kết quả là `dotnet build probe/Check.csproj -v:q -m:1 -p:BuildInParallel=false -p:NuGetAudit=false -p:BuildProjectReferences=false`. Chạy lần lượt `dotnet probe/bin/Debug/net10.0/Check.dll <baseline|deck|attack> <đường-dẫn-data> <thư-mục-người-dùng-riêng>` từ từng thư mục.
4. Đối chiếu dấu vân tay dữ liệu, chuỗi lệnh và kết quả với nhật ký. [Kiểm tra toàn vẹn](integrity.log) xác nhận sau hoàn tác, toàn bộ 275 tệp nguồn của mỗi bản sao khớp bản đối chứng. Kết quả chỉ mô tả phiên bản đã thử.
