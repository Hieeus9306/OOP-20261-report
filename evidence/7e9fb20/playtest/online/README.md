# PT-04 và PT-14 · Phiên mạng cục bộ

Ngày 24/12/2026, hai tiến trình .NET 10 độc lập dùng cùng bản game 7e9fb20 trên một máy, hai thư mục người chơi mới và TCP 127.0.0.1. Phiên chạy qua OnlineRoom, OnlineHostSession, OnlineGuestSession, PeerLink, TcpTransport và bộ luật thực. Hai bộ điều khiển AI tạo lệnh hợp lệ. Phép thử xác minh giao thức và trạng thái trận, chưa đo trải nghiệm hai người chơi qua giao diện hoặc kết nối giữa hai máy.

- PT-04 dùng phòng DUEL42, giao thức 6, seed 42 và bộ Goat Beatdown ở cả hai ghế. Host P1 dùng Easy và guest P2 dùng Medium. Hai bản SETUP khớp, toàn bộ 90 dòng STATE khớp, bao gồm trạng thái khởi tạo và 89 lệnh được chấp nhận. P2 thắng ở Battle lượt 8 khi LP đối thủ về 0. Mã băm cuối là 8a46739bb26dfaf1.
- PT-14 chạy một ván mới với cùng cấu hình. Cầu nối kiểm thử nội bộ thay một lệnh mới bằng đúng bản tin cũ dựa trên seq 4. Host từ chối ở seq 5. Guest ghi nhận từ chối với cùng mã d608806f31a712fa. Hai lệnh hợp lệ tiếp theo được xử lý. Cầu nối đóng hai đầu TCP sau khi guest đã xác nhận seq 7, trước khi chuyển lệnh tiếp theo. Hai tiến trình ghi ConnectionLostException và không ghi kết quả thắng thua. Cả 8 dòng STATE khớp, mã cuối fd9162a1a8907580.

Đối chiếu các tệp host và guest theo từng dòng SETUP, STATE và RESULT hoặc OFFLINE. Tệp PT-14-link.log ghi thứ tự bản tin, thời điểm phát lại và cắt kết nối. Tệp summary.json do kịch bản sinh sau khi các điều kiện so sánh đã đạt. Tệp libraries.csv ghi phiên bản và SHA-256 của DLL dùng để chạy.

## Tái hiện

Thư mục runner chứa bản sao kịch bản ngoài mã nguồn game. Chạy trong bản sao dự án để giữ nguyên bằng chứng gốc, vì đường dẫn đầu ra của kịch bản cố định. Đặt các tệp của runner trong Report/agent-work/pt-online và mở PowerShell từ thư mục đó. Cần Python 3, .NET SDK 10 và thư mục Debug của phiên bản trên. Các lệnh sau giả định thư mục Debug đã được dựng sẵn trong bản sao kiểm thử.

```powershell
$bin = (Resolve-Path '../pt-ui/fresh/src/GoatDuel.Godot/.godot/mono/temp/bin/Debug').Path
& 'C:/Program Files/dotnet/dotnet.exe' build Player.csproj -p:GameBin="$bin" -o run2
python run.py PT-04 PT-14
```

Mã băm từng lần chạy có thể thay đổi nếu đầu vào hay lựa chọn AI khác. Cần so sánh hai đầu của cùng phiên.