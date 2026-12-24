# PT-03, PT-12, PT-13

Bản chạy lấy từ commit `7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b`. Các tệp bên cạnh báo cáo là kịch bản thử ngoài game và kết quả lấy từ lần chạy. Dùng thư mục người chơi thử riêng, không ghi đè dữ liệu đã có.

## Quy trình

- PT-03 khởi tạo lại trận với hai bộ Goat Beatdown và seed 42 cho mỗi mức AI. Kịch bản dừng nếu mã băm hoặc danh sách lựa chọn trước khi AI quyết định khác nhau. Đồng hồ đo đúng một lần gọi `RequestCommandAsync` cho mỗi mức, không tính thời gian nạp tài nguyên, chuyển động, hiển thị hay gửi lệnh. Mỗi lần chạy có một mẫu trên máy đang thực hiện nhiều tác vụ.
- PT-12 dùng một trận Easy gặp Easy. Lưu trận đã kết thúc qua `GameServices.Saves`, nạp lại cùng tệp hai lần, mỗi lần tạo engine và hàng đợi mới qua `CreateReplay`, hai `ReplayController` và `DuelSession`. Đối chiếu toàn bộ lệnh, băm cuối, lượt, nguyên nhân kết thúc, bên thắng và số lệnh dư. Thử nghiệm không đo thanh phát hoặc hiệu ứng hình ảnh.
- PT-13 chạy `Main.tscn` với Godot .NET 4.7.2 headless. Trong hồ sơ thử có `saves/autosave.json` chứa hai ký tự `{}` từ lúc mở menu. Kịch bản lần lượt ghi dữ liệu thiếu Version và JSON chưa đóng vào đúng tệp thử, phát tín hiệu nút Continue Duel và kiểm tra hộp thoại. Cách này kiểm tra logic giao diện, không đánh giá bố cục hiển thị hoặc thao tác con trỏ.

## Chạy lại

Dùng bản build Debug có các DLL của game trong thư mục `.godot/mono/temp/bin/Debug`. Tại thư mục sao chép các kịch bản, đặt `$dll` trỏ đến đường dẫn tuyệt đối của thư mục trên, `$data` trỏ đến dữ liệu dự án và `$godotProject` trỏ đến thư mục chứa project.godot của bản thử. Dùng một hồ sơ mới, chưa có dữ liệu cá nhân.

```powershell
dotnet build Session.csproj -p:DllPath="$dll"
dotnet bin/Debug/net10.0/Session.dll "$data" "$PWD/session-profile"
$env:GOATDUEL_DATA = $data
$env:GOATDUEL_USER = "$PWD/test-profile"
New-Item -ItemType Directory "$env:GOATDUEL_USER/saves"
Set-Content "$env:GOATDUEL_USER/saves/autosave.json" -Value '{}' -NoNewline -Encoding ascii
Godot_v4.7.2-stable_mono_win64_console.exe --path "$godotProject" --headless --audio-driver Dummy --script "$PWD/PT13.gd" --max-fps 30
```

## Kết quả

PT-03 tạo cùng trạng thái ban đầu `2e9b7822a80c16cc` với 52 lựa chọn ở cả ba mức. Cả sáu lần đều chọn lệnh hợp lệ và được engine chấp nhận. Thời gian trong bảng tính bằng mili giây. Các chỉ số ô theo đúng khóa lệnh, bắt đầu từ 0.

| Mức | Khóa lệnh cho cả hai lượt | Trong sandbox | Trực tiếp trên máy |
|---|---|---:|---:|
| Easy | `P1:setm:13::slot2` | 1071,037 | 187,343 |
| Medium | `P1:summon:13::slot0` | 5501,384 | 2537,871 |
| Hard | `P1:summon:13::slot0` | 4594,978 | 4036,238 |

PT-12 ghi nhận hai lần phát lại thành công trong mỗi lần chạy. Tất cả lần phát lại khớp đủ 434 lệnh, còn 0 lệnh trong hàng đợi. P2 thắng ở lượt 63 do LP về 0, mã băm cuối `1a0bc74566ce47d3`. Tệp `last_replay.json` đi kèm thuộc lần chạy trực tiếp trên máy.

PT-13 cho kết quả ở `PT13.log`. Lần đầu chạy trong sandbox dừng ở bước nạp dữ liệu sau 300 giây, chưa tiếp cận được ca thử. Lần chạy trực tiếp trên máy cho thấy cả hai lần bấm Continue Duel đều hiện Action Failed với lý do riêng, lần lượt là `missing required Version` và `malformed JSON`. Thông báo còn kèm đường dẫn tệp. Sau khi bấm OK, hộp thoại đóng, nội dung tệp không thay đổi, menu vẫn hiện và mở được Statistics.