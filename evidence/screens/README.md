# Ảnh chạy giao diện thật

Commit: `069c194367cf7987452ba9bc16651e290fe52af7`. Người thực hiện: trợ lý, 18/12/2026; không phải playtest chéo của thành viên. Game build bằng `dotnet build src/GoatDuel.Godot/GoatDuel.Godot.csproj --no-restore`: thành công, 0 lỗi, 0 cảnh báo; dùng .NET SDK 10.0.400/Godot 4.7.2 .NET, Windows, đồ họa Compatibility/ANGLE.

## Điều kiện và khởi chạy

- Biến `GOATDUEL_USER` trỏ tới thư mục `user-data/` ở đây, tách dữ liệu cá nhân có sẵn. Không chỉnh mã game. Dữ liệu card/script lấy từ bản clone hiện có. Game có ảnh card nạp được; không suy ra ảnh có sẵn trong clone sạch.
- Khởi chạy Godot với `--path <CLONE>/src/GoatDuel.Godot`; các lần thử đầu bị ẩn hoặc còn splash không được dùng làm ảnh sản phẩm. Log lần chạy có giao diện: `agent-work/game-ui.log`, lần mở mới: `agent-work/game-restart.log` trong thư mục Report.
- Ảnh chụp nguyên cửa sổ bằng `@oai/sky`, lưu JPEG tại `contents/images/screens/`. Không dựng lại hoặc chỉnh nội dung ảnh.
- Deck mặc định ancient_gears và zombies, người đi trước. Ảnh HUD đầu dùng Easy; lượt Save/Load và kết quả dùng Medium. Không coi ảnh này là xác nhận mọi deck đạt Goat chuẩn.

## Chuỗi quan sát

1. Menu → Play vs AI → New Duel → Start → HUD → Pause. Chụp menu, chọn ván, HUD và tạm dừng.
2. Ở lượt Save, chọn Sangan → Normal Summon → ô Monster đầu. Save and Quit to Menu làm Continue khả dụng. Autosave có 3 command, hash `9ff9a992b3e80f5d`. Bản sao: `autosave-before-restart.json`.
3. Mở tiến trình game mới, thoát tiến trình cũ qua hộp thoại Quit rồi Continue trong tiến trình mới. LP, turn, phase, Sangan, tay và deck quan sát được khớp. Tệp sau nạp lưu ở `autosave-after-load.json`; so sánh trong `save-load-comparison.json`. Việc tệp autosave không đổi không tự chứng minh mọi trường engine bằng nhau.
4. Đầu hàng sau Load để đi tới Result: 1 turn, 4 command, LP còn 8000/8000. Đây là kiểm nhánh đầu hàng, không phải chơi trọn một duel battle. Mở Watch Replay từ Result; chỉ mô tả ảnh được chụp, không suy ra đã so hash cuối Replay.

## Chưa xác nhận

Chưa chạy 16 ca playtest chéo, hai client TCP, chain dài, battle, banish, prompt giữa Save, âm thanh bằng nghe, lưu/mở lại cấu hình âm lượng, FPS, hoặc debugger. Không sửa trạng thái các PT trong Chương V. Không dùng màn Online làm bằng chứng kết nối thành công.
