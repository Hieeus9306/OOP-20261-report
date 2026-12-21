# Tóm tắt hiệu năng (console AI đấu AI)

Môi trường: xem env.txt (i5-6300U 2 nhân/4 luồng, 7,89 GB RAM, Windows 10, .NET SDK 10.0.400, Release). Commit df26a06.

## Điều kiện đo (quan trọng)
- Đo ngày 18/12/2026 từ 12:14 đến khoảng 13:00, một tiến trình tại một thời điểm (không song song). Lúc bắt đầu không có tiến trình dotnet/testhost nào (tasklist). Không có dotnet test của Điều phối chạy lúc đo (Điều phối báo chạy test từ 17:12 cùng ngày, sau khi đo xong).
- Tuy vậy máy KHÔNG rảnh: tải CPU tổng 60-100% (WMI LoadPercentage đo trước mỗi lần chạy khởi động, cột cpu_load_before_pct) do các ứng dụng nền khác (trình duyệt, VS Code, tiến trình hệ thống). Mọi số liệu dưới đây là số đo trên máy có tải nền, chưa phải máy rảnh hoàn toàn.
- Ma trận cân bằng (balance/results.csv, cột duel_ms) chạy hai tiến trình song song và lúc đầu có agent khác chạy dotnet test: số đo thời gian ở đó KHÔNG dùng làm số chính; số chính là các bảng dưới.

## (a) Thời gian một duel theo cặp mức AI (perf/measurements.csv)
Cách đo: một tiến trình `dotnet GoatDuel.Console.dll --duels n --seed 2000` mỗi cặp, deck goat_beatdown (P1) vs goat_control (P2); runner Python gắn mốc thời gian (perf_counter) vào từng dòng stdout. duel_ms = từ dòng "[i/n] seed=..." đến dòng "winner=..." (gồm tạo engine, hai AI và toàn bộ duel; không gồm khởi động tiến trình). n = 10 (Easy-Easy) hoặc 4 (các cặp còn lại), nên số liệu thô, chỉ có tính tham khảo. Tổng hợp: trung vị, min, max theo trận.

| P1 | P2 | n | median ms | min | max | median ms/command | median commands | startup ms (1 tien trinh) |
|---|---|---|---|---|---|---|---|---|
| easy | easy | 10 | 1100 | 797 | 3164 | 3 | 420 | 26152 |
| easy | medium | 4 | 36583 | 21479 | 78591 | 348 | 102 | 11825 |
| medium | easy | 4 | 43273 | 13794 | 74950 | 416 | 76 | 46360 |
| medium | medium | 4 | 69477 | 62325 | 81762 | 599 | 112 | 16439 |
| medium | hard | 4 | 69212 | 44311 | 90064 | 538 | 110 | 63155 |
| hard | medium | 4 | 61330 | 41416 | 89038 | 536 | 110 | 17292 |
| hard | hard | 4 | 89686 | 72849 | 108922 | 756 | 110 | 14391 |
| easy | hard | 4 | 61914 | 33462 | 75897 | 566 | 104 | 20664 |
| hard | easy | 4 | 32522 | 23966 | 50861 | 444 | 74 | 19233 |

ms/command = duel_ms / số command của trận (gồm cả thời gian ra quyết định của AI cho mọi command, kể cả command của đối thủ).

## (b) Khởi động và nạp dữ liệu (perf/startup.csv)
Cách đo: `dotnet GoatDuel.Console.dll --list-decks`, thời gian tường từ lúc gọi đến khi thoát, 5 lần liên tiếp. Phép đo gồm khởi động host .NET, nạp cards.cdb, thư viện script, nạp danh sách 64 deck; không gồm duel. Kết quả (ms): 379794, 20287, 8761, 17033, 21601. Lần 1 là ngoại lệ (nguội, tải nền 93%); lần 2-5: trung vị 18660 ms, min 8761, max 21601. Tải nền biến động (61-100%) nên độ phân tán lớn. Thời gian đến dòng "[1/n]" của các tiến trình chạy duel (cột process_startup_ms) từ 11,8 đến 63,2 giây, cùng khoảng phân tán.

## (c) Thời gian ra quyết định của AI mỗi lượt
Không đo được trực tiếp bằng công cụ có sẵn: console không in mốc thời gian từng quyết định. Chỉ có số suy ra ms/command ở bảng (a), trộn lẫn thời gian AI và engine. Hard dùng deadline 1.000 ms mỗi quyết định theo cấu hình; không có số đo độc lập xác nhận.

## Đính chính (Điều phối, 18/12/2026)

Deadline 1000 ms của mức Khó (và Trung bình) là tham số mặc định trong mã (`src/GoatDuel.AI/Strategies/Strategies.cs:291`), không có trong `data/config/ai_profiles.json`. Các chỗ ghi "theo cấu hình" ở trên hiểu theo nghĩa này.
