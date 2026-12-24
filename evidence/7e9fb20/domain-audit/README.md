# Đối chiếu quy ước mã và bất biến miền

Số liệu gốc ứng với `7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b`. Số liệu sau hiệu chỉnh là bản làm việc dựa trên commit đó. Giữ nguyên quy trình chọn lá, kiểm tra bộ bài và thiết kế giao diện.

## Kiểm toán C#

[Chương trình Roslyn](roslyn/Program.cs) duyệt các tệp C# dưới `src`, bỏ `obj`, `bin` và `.godot`. Chạy `dotnet run --project roslyn/Audit.csproj -- <đường-dẫn-src>` trên từng phiên bản trong thư mục độc lập. Tệp [trước](roslyn-before.log) và [sau](roslyn-after.log) ghi thẳng số đếm của trình phân tích cú pháp.

- Đối chiếu tiền tố tên trường private không phải static hoặc const với quy tắc `^_[a-z]`. Kiểm tra dấu ngoặc rỗng trên phương thức override.
- Đếm trường hợp tên phương thức private chỉ xuất hiện một lần trong toàn bộ từ tố định danh. Tên quá tải, mã gián tiếp và mã gọi qua phản chiếu giới hạn phép lọc này. Không suy ra mọi đường chạy đều có thể thực thi.
- So sánh chuỗi từ tố của toàn bộ thân phương thức dài từ 50 từ tố, kể cả dạng biểu thức, bỏ khoảng trắng và chú thích. Đây là ngưỡng của phép rà, không phải ngưỡng trong Excel. Không phát hiện đầy đủ các đoạn trùng một phần hoặc đã đổi tên biến.
- Cặp trùng gồm `DuelScreen.ChainCardColor` và `CardView.FrameColor`. Sau hiệu chỉnh, màu thẻ trong chuỗi hiệu ứng do cùng hàm `CardView.FrameColor` quyết định. Không thay biểu thức chọn màu.
- Phép rà ép kiểu chỉ xét `DuelSession`, `AIController`, `GuiHumanController` và `ReplayController`. Con số 0 áp dụng cho các biểu thức ép kiểu tường minh, `is` và `as` của bốn lớp này.

## Đầu vào và giới hạn của phép thử

[Chương trình đối chứng](probe/Program.cs) chạy với .NET 10 trên Windows, hồ sơ riêng và dữ liệu của dự án. Để lặp lại, sao chép thư mục `probe` sang nơi thử riêng rồi chạy `dotnet run --project DomainProbe.csproj -p:DllPath="<thư mục DLL Godot Debug>" -- "<thư mục data>"`. Thư mục đầu vào cần các DLL của game và thư viện native như bản dựng Godot .NET. Nếu cần đổi phiên bản, dùng thư mục chạy mới. Nhật ký có SHA-256 của các DLL và dấu tương thích dữ liệu.

- [Đối chứng ban đầu](probe-before.log) giữ phần số liệu từ khi khởi tạo đến hết thử quyền ghi. Đầu vào là hai bản vật lý khác nhau của cùng lá Umi. Mỗi tình huống dùng trạng thái mới. Kiểm tra kết quả đảo thứ tự, truyền chính danh sách, lặp mã thực thể, mã lạ, thiếu và thừa. Phép thử trên dữ liệu miền cô lập, chưa xác lập cách gây lỗi qua giao diện.
- Thử ghi qua `IList` trên giao diện `IDuelStateView` bằng giá trị mặc định hoặc null. Danh sách đối chứng là `DraftTargets`, `PendingTriggers` và `PickedSoFar`. Mỗi trường có trạng thái riêng và một bản sao tạo trước thao tác.
- Thử giới hạn với 5 bộ đúng 40 lá, 2 mã thẻ dùng chung mã luật 22702055. Cột `add_gate` mô phỏng các điều kiện trích từ `DeckBuilderScreen.AddCard`, bỏ hiệu ứng giao diện. Cột `validated` gọi trực tiếp bộ kiểm tra của game. Việc cho phép soạn tạm khác với việc chấp nhận bộ bài cho ván đấu.
- Chạy đối chứng 3 bộ điều khiển qua `IPlayerController` trên cùng hai bộ 40 lá thông thường, seed 42. Ghi 24 lệnh từ AI Vừa, cấp lại đúng các khóa lệnh cho `GuiHumanController.Choose` và `ReplayController`. Mỗi lần so cả khóa và mã băm ngay sau lệnh. Trước mỗi lệnh, gửi một lệnh sai người để kiểm tra từ chối, không phát sự kiện, không đổi mã băm và chiều dài nhật ký. Thử ở ranh giới bộ điều khiển, không thao tác chuột và không suy rộng sang toàn ván.

## Kết quả sau hiệu chỉnh

[Phép đối chứng sau sửa](probe-after.log) thay đúng DLL miền bằng bản vừa dựng. Giữ nguyên 8 DLL ứng dụng còn lại để cô lập thay đổi, gồm cả DLL giao diện. Phép thử này không dùng để kết luận về hình ảnh trên màn hình. So sánh mã băm các thư viện và dấu tương thích ở đầu hai nhật ký.

- Cả 12 tình huống sắp xếp bảo toàn đúng vùng bài. Năm danh sách cần gia cố và ba danh sách đối chứng đều chặn thao tác thêm.
- Ba bộ điều khiển cho cùng kết quả sau từng lệnh, kết thúc đoạn 24 lệnh tại mã băm `f14d7ac9f4a699b9`. Tổng cộng 72 lệnh sai người đều bị từ chối, giữ nguyên mã băm, không thêm nhật ký và không phát sự kiện.
- Giới hạn ba bản theo mã luật được bảo vệ ở bước xác nhận. Mô phỏng bước thêm cho phép tỷ lệ 3+1 và 1+3, bước xác nhận từ chối cả hai. Không thay đổi cách xây dựng bộ bài dở.

[Ca hồi quy xUnit](guard-tests.trx) gồm ba lượt của hai phương thức trong `DuelStateInvariantTests.cs`. Từ thư mục dự án chạy `dotnet test tests/GoatDuel.Tests/GoatDuel.Tests.csproj --filter FullyQualifiedName~DuelStateInvariantTests`. Hai lượt kiểm tra vùng bài, lượt còn lại kiểm tra thêm, thay, xóa, cập nhật hợp lệ và độc lập bản sao. Cả ba lượt đạt trên bản làm việc.

## Đường thực thi của bốn lớp

Chạy Microsoft.CodeCoverage 17.11.1 ở cấu hình Debug, .NET 10 trên bản làm việc. Đọc [danh sách dòng đã chạy](coverage.csv) từ [TRX và XML Cobertura](coverage.zip). Cả 29 lượt chọn đều đạt. Đây là tập kiểm tra tập trung, gồm ba lượt bất biến ở trên. Không cộng lại vào tổng số lượt chạy mặc định.

| Lớp trực tiếp trong XML | Dòng có lượt thực thi | Dòng được công cụ ghi nhận | Ví dụ phương thức được gọi |
|---|---:|---:|---|
| DeckValidator | 51 | 56 | Validate |
| ChainResolver | 157 | 270 | Pass, ResolveChain |
| ActionGenerator | 98 | 201 | Generate |
| BoardEvaluator | 42 | 81 | Evaluate |

Đếm số dòng nguồn riêng biệt có `hits > 0` trong `class/lines/line`, theo tên lớp chính xác. Không cộng các lớp lồng hoặc phương thức sinh mã thuộc lớp khác. Từng dòng trong CSV chỉ gồm số dòng đã chạy của phương thức tương ứng. Không cộng theo phương thức để suy ra tổng lớp. Các dòng chưa chạy trong tập con có thể nằm ở nhánh khác. Chỉ dùng kết quả để chứng minh các lớp có tham gia thực thi.

Từ thư mục dự án sau khi dựng phiên bản Debug, chạy với bộ lọc dưới đây. Đổi thư mục kết quả sang thư mục thử nghiệm riêng.

```powershell
dotnet test tests/GoatDuel.Tests/GoatDuel.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~DeckValidatorTests|FullyQualifiedName~BoardEvaluatorTests|FullyQualifiedName~DuelRuleFlowTests|FullyQualifiedName~PriorityWindowIntegrationTests|FullyQualifiedName~DuelStateInvariantTests" --collect:"Code Coverage;Format=Cobertura" --results-directory "<output>" --logger "trx;LogFileName=focused.trx"
```

## Đối chiếu phương thức khai báo private

[Phân tích ký hiệu](symbols/Program.cs) theo từng dự án của bản làm việc bổ sung cho phép lọc tên. Dùng `dotnet run --project symbols/Audit.csproj -- "<thư mục src>" "<thư mục DLL>"` với các thư viện của phép đối chứng sau sửa. Roslyn lập mô hình ngữ nghĩa tách riêng cho từng dự án. Phép đếm xét các phương thức có từ khóa `private` tường minh. Một phương thức được tính có tham chiếu trực tiếp khi một biểu thức tên bên ngoài thân phương thức và ngoài `nameof` được Roslyn phân giải tới cùng khai báo gốc. Có tính cả việc truyền phương thức cho delegate.

[Nhật ký](symbols.log) ghi 732/738 phương thức có tham chiếu trực tiếp. Sáu trường hợp còn lại có căn cứ riêng trong mã nguồn.

| Cơ chế | Vị trí | Kết quả đối chiếu |
|---|---|---|
| Điểm vào chương trình | `GoatDuel.Console/Program.cs` dòng 12 | Một phương thức `Main` của dự án Exe |
| Gọi trì hoãn theo tên | `GoatDuel.Godot/Main.cs` dòng 124, 155 và `SettingsScreen.cs` dòng 284, 314 | Bốn callback của `CallDeferred` dùng `nameof` |
| Phản chiếu | `GoatDuel.Scripting/Binding/LuaBinder.cs` dòng 78 | `GetMethod` tra `ThrowMissingApi` theo tên |

Không còn phương thức private thiếu căn cứ tham chiếu trong tập này. Phép phân tích không xác minh rằng mọi nhánh đều được chạy, không xét toàn bộ thành viên public, lớp sinh tự động hoặc khả năng tiếp cận từ mọi điểm vào.
