# evidence/cards — số liệu card (C07-02)

- Tạo bởi: agent Tra cứu (M1-inventory-periphery), 2026-12-17 22:22 (giờ máy, SEAST).
- Commit nguồn: `df26a069af891a7ac2d2b07e0af8d8c538c23426` (HEAD của bản clone `Goat-Duel-Simulator`; `git status` chỉ có `README.md`, `data/README.md` sửa bố cục và `docs/.claude/` chưa theo dõi, không ảnh hưởng tệp được đếm).
- Môi trường: Windows 10, Git Bash, Python (miniconda) chạy `python -I`. Không chạy game, không chạy test.

## Tệp

| Tệp | Nội dung |
| --- | --- |
| `count_cards.py` | Script đếm (chỉ đọc `data/` và `tests/GoatDuel.Tests/reports/` của bản clone). |
| `card_counts_output.txt` | Kết quả chạy script, nguyên văn. |

## Lệnh đã chạy

```
cd "Báo cáo/evidence/cards"
python -I count_cards.py "D:/StudyMaterials/OOP/FinalTermProject/Goat-Duel-Simulator" "."
```

## Đơn vị của từng số (không ghép số giữa các nguồn)

| Nguồn | Số | Đơn vị |
| --- | --- | --- |
| `data/goat_cards.json` | 1703 | mục trong mảng `cards` (mỗi mục một tên lá, tên không trùng); 1320 mục có trường `script`, 383 không có |
| `tests/GoatDuel.Tests/reports/CardIdCoverage.csv` | 1699 | dòng dữ liệu = Card ID phân biệt đã nạp vào catalog (không tính dòng tiêu đề) |
| `tests/GoatDuel.Tests/reports/LuaApiGaps.csv` | 45 dòng; 39 Card ID phân biệt | mỗi dòng một API Lua còn thiếu; cột `BlockedCards` cộng lại 67 (một Card ID có thể ở nhiều dòng) |
| `data/decks/*.json` | 64 | tệp deck mẫu; 9 deck có Fusion Deck (`extra`); kích thước Main 40–42 |
| `data/banlist.json` | 17 / 41 / 15 | tên lá Forbidden / Limited / Semi-Limited |
| `data/effects.json` | 53 lá, 54 định nghĩa effect; 9 lá continuous, 11 định nghĩa | 30 loại `op` khác nhau, 59 lần dùng; 2 loại op chi phí |
| `data/script_overrides` | 82 tệp `c*.lua`; `excluded_scripts.json` 0 mục; `phase3_scripts.json` 105 mục; `phase4_scripts.json` 78 mục | tệp / mục `Cards` |

Chênh lệch chưa giải thích: `goat_cards.json` 1703 mục, CSV 1699 dòng. Bốn tên có trong pool nhưng không có trong CSV: Ancient Gear, Exarion Universe, Generation Shift, Next to be Lost (cả bốn có trong `cards.cdb`). Chưa xác định nguyên nhân (không chạy bộ test sinh CSV).

## Bo sung boi W-A2 (2026-12-17/18)
- `effect_source_counts.py`, `effect-source-counts.txt`: dem card chay effect bang Lua (EffectSource.Script) / JSON / khong effect. Ket qua CSV cu da commit (1699 dong, STALE): Script 1166, JSON 2. CSV sinh lai (1703 dong): xem cuoi `effect-source-counts.txt` (Script 1320, JSON 0, NoOwnEffect 345, thu tuc chuan 38; 52 card co JSON deu co script).
- `regen-CardIdCoverage.csv`: CSV sinh lai tu worktree tam tai df26a06 (da xoa), may Windows 10, dotnet test ~9 phut. Test CardPool_ValidatesAtLeast800... FAIL tai Assert.Equal(1700, dong) vi thuc te 1704 dong (1703 card + tieu de): bo so cung trong test da loi thoi.
