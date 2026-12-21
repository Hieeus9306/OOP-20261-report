# Tóm tắt cân bằng (AI đấu AI)

- Công cụ: `src/GoatDuel.Console` Release, commit df26a069af891a7ac2d2b07e0af8d8c538c23426 (worktree riêng). Lệnh từng cell: xem dòng `# cmd` đầu mỗi `run-*.log`.
- Cặp deck: `goat_beatdown` (P1) vs `goat_control` (P2), cố định. Seed cơ sở 2000, trận i dùng seed 2000+i (cùng bộ seed cho mọi cặp mức). AI P1 seed = seed, AI P2 seed = seed+1 (theo Program.cs).
- Đổi ghế: mỗi cặp mức chạy cả hai chiều (A ở P1 rồi A ở P2); deck không đổi ghế, nên mỗi mức chơi cả hai bộ bài. Gộp hai chiều khử được lợi thế ghế/bộ bài.
- Chạy: 22:51–23:24 ngày 17/12/2026, hai tiến trình song song trên máy 2 nhân/4 luồng, trong khi một agent khác chạy dotnet test lúc đầu (xem report). Hard bị giới hạn thời gian suy nghĩ (deadline 1.000 ms theo cấu hình), nên kết quả Hard có thể phụ thuộc tải máy; chưa kiểm.
- Cỡ mẫu nhỏ (do thời gian chạy 40-240 giây mỗi trận Medium/Hard): khoảng tin cậy rộng, chỉ kết luận được chiều lớn.

| Ghế P1 (beatdown) | Ghế P2 (control) | Số trận | P1 thắng | P2 thắng | Hòa/lỗi | P1 thắng % (Wilson 95%) |
|---|---|---|---|---|---|---|
| easy | medium | 8 | 0 | 8 | 0 | 0% (0-32) |
| medium | hard | 6 | 4 | 2 | 0 | 67% (30-90) |
| medium | easy | 8 | 8 | 0 | 0 | 100% (68-100) |
| hard | medium | 6 | 4 | 2 | 0 | 67% (30-90) |
| easy | hard | 6 | 0 | 6 | 0 | 0% (0-39) |
| hard | easy | 6 | 6 | 0 | 0 | 100% (61-100) |
| medium | medium | 8 | 6 | 2 | 0 | 75% (41-93) |
| easy | easy | 30 | 10 | 20 | 0 | 33% (19-51) |
| hard | hard | 3 | 2 | 1 | 0 | 67% (21-94) |

Gộp hai ghế theo cặp mức (thắng của mức đầu trên tổng trận; mức đó chơi cả hai bộ bài):

| Cặp | Số trận | Thắng mức A | Thắng mức B | A thắng % (Wilson 95%) |
|---|---|---|---|---|
| easy vs medium | 16 | 0 | 16 | 0% (0-19) |
| medium vs hard | 12 | 6 | 6 | 50% (25-75) |
| easy vs hard | 12 | 0 | 12 | 0% (0-24) |
| medium vs medium | 8 | 6 | 2 | 75% (41-93) |
| easy vs easy | 30 | 10 | 20 | 33% (19-51) |
| hard vs hard | 3 | 2 | 1 | 67% (21-94) |

Lý do kết thúc: {'LifePointsZero': 57, 'DeckOut': 24}
Tổng 81 trận; mọi trận hoàn thành, exit code khác 0: 0

## Phát hiện

- Easy thua 28/28 trận trước Medium và Hard (Medium 16/16 thắng, Hard 12/12 thắng): phân tách Easy với hai mức còn lại rõ.
- Medium và Hard không tách được: Medium vs Hard 6-6 trên 12 trận (Wilson 25-75%).
- Với cùng seed, người thắng và số lượt gần như trùng giữa Medium-Medium, Medium-Hard, Hard-Medium, Hard-Hard (ví dụ seed 2001: P2 thắng ở lượt 16 trong cả bốn cặp, 165-168 command). Kết quả Medium-Medium và Hard-Hard cùng seed trùng người thắng ở 3/3 seed có đủ hai bên. Chưa tìm nguyên nhân (cần đọc chiến lược/giới hạn thời gian); không kết luận Hard mạnh hơn Medium từ dữ liệu này.
- Easy vs Easy: P2 (control) thắng 20/30; 24 trận kết thúc bằng DeckOut, toàn bộ nằm ở cặp Easy-Easy (63-67 lượt, khoảng 400-460 command); mọi cặp có Medium/Hard kết thúc bằng LifePointsZero trong 5-32 lượt.
- Không trận nào chạm giới hạn command, lỗi hay exception (81/81 hoàn thành, exit code 0).
