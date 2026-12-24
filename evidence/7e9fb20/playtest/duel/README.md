# Nhật ký trận đấu PT-06, PT-07, PT-08, PT-11 và PT-15

Hai tiến trình .NET 10.0.11 cùng chạy kịch bản ngoài trò chơi trên bản 7e9fb202ed7ff8c6b0f1a66211884bdb0aee1b1b. Mỗi lượt mở GameServices với dữ liệu thật, kiểm hai bộ bài 40 lá rồi gọi Start và Submit. Chỉ hai thao tác thử từ chối ở PT-15 sử dụng lệnh đã hết hiệu lực. Không sửa LP, vị trí bài hay kết quả trong bộ nhớ. Các bộ bài được thiết kế để kiểm thử, không dùng để đánh giá độ cân bằng. Đây là kiểm tra qua lệnh, chưa xác nhận thao tác trên màn hình hoặc danh tính người chơi.

- Trong duels.log và duels-repeat.log, dòng Run cho biết thời điểm và fingerprint. Sau đó là phiên bản cùng SHA-256 của thư viện và danh sách ID bộ bài. Khi bỏ dòng thời gian, hai nhật ký trùng nhau từng dòng.
- Tìm BEGIN Practice40 để xem PT-06, PT-07, PT-11 và PT-15. P1 triệu hồi Beautiful Headhuntress ở lượt 3 và tấn công khi P2 để trống sân. Tìm REJECT để kiểm hai lệnh không hợp lệ. Mỗi dòng lệnh có độ dài nhật ký và hash trước và sau.
- Tìm BEGIN Combo40 để xem PT-08. Seed 51 là lần chia đầu tiên từ seed 42 có cả Dian Keto the Cure Master và Jar of Greed. P1 úp Jar ở lượt 1, sau đó kích hoạt hai lá ở lượt 3. Đối chiếu ChainLinkAdded, ChainLinkResolved, LifePointsChanged và CardMoved.

## Chạy lại trên Windows

Chép Program.cs và Play.csproj vào một thư mục thử mới nằm ở Report/agent-work/ten-thu-muc. Mở PowerShell tại đó. Đặt biến DllPath thành đường dẫn tuyệt đối của thư mục bin/Debug chứa các DLL của bản Godot .NET 7e9fb20 cùng runtimes/win-x64/native. Chạy hai lệnh sau. Hồ sơ thử được ghi vào pt-profile ở ngay thư mục mới.

~~~powershell
dotnet build Play.csproj -p:DllPath="$DllPath"
dotnet bin/Debug/net10.0/Play.dll
~~~