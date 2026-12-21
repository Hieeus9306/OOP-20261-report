# evidence/git

Nhóm minh chứng lịch sử Git (brief M1-git). Nguồn: bản clone `Goat-Duel-Simulator`, commit `df26a069af891a7ac2d2b07e0af8d8c538c23426`. Thu thập 2026-12-17 22:23 (+07:00), Windows 10, Git Bash, Python 3.14 (`python -I`). Chỉ dùng lệnh git đọc; không fetch/checkout/sửa.

| Tệp | Nội dung |
|---|---|
| `summary.md` | tổng commit, merge, tác giả, tuần, 48 giờ/7 ngày cuối, branch/tag/PR, phân loại tiền tố |
| `commits-per-week.csv` | tuần (thứ Hai), tác giả, số commit không merge (sinh bởi `stats.py`) |
| `blame.csv` | blame theo tác giả cho ba phạm vi (a) logic, (b) toàn bộ src, (c) tests |
| `blame-method.md` | lệnh, định nghĩa phạm vi, giới hạn của blame |
| `fix-commits.md` | 14 commit `fix:` kèm Expected/Actual/Nguyên nhân, test; nhãn REG/BUG |
| `gitignore.txt` | bản sao `.gitignore` tại HEAD |
| `stats.py` | script sinh `commits-per-week.csv`, `blame.csv` và các con số tuần/48h/7d |
