# Tổng quan lịch sử Git

Nguồn: bản clone `D:/StudyMaterials/OOP/FinalTermProject/Goat-Duel-Simulator`, HEAD = `df26a069af891a7ac2d2b07e0af8d8c538c23426` (`df26a06`), master = origin/master.
Thời điểm thu thập: 2026-12-17 22:23 (+07:00), Windows 10, Git Bash. Lệnh chính: `git rev-list --count`, `git log --format`, `git shortlog`; tính toán bằng `stats.py` (cùng thư mục).
Lưu ý: bản clone đang có thay đổi chưa commit ở `README.md`, `data/README.md` và thư mục chưa theo dõi `docs/.claude/` (không ảnh hưởng số liệu commit/blame vì blame chạy trên HEAD).

## Chỉ số chính

| Chỉ số | Giá trị | Lệnh / nguồn |
|---|---|---|
| Tổng commit (kể cả merge) | 187 | `git rev-list --count HEAD` |
| Commit không phải merge | 178 | `git rev-list --count --no-merges HEAD` |
| Merge commit | 9 | `git rev-list --count --merges HEAD` |
| Ngày commit đầu (ngày tác giả) | 2026-11-23 21:09:30 +07:00 (`677d912` "Initial Commit") | `git log --reverse` |
| Ngày commit cuối | 2026-12-16 23:09:20 +07:00 (`df26a06`) | `git log -1` |
| Số tuần ISO có commit | 4 (ISO 2026-W48, W49, W50, W51; tuần bắt đầu 23/11, 30/11, 7/12, 14/12). Không tuần nào trong khoảng bị trống. | `stats.py` |
| Số ngày dương lịch có commit (không merge) | 13 (11-23, 24, 25, 28, 29, 30; 12-01, 02, 03, 04, 09, 15, 16) | `git log --no-merges --format=%ad --date=short \| sort -u` |
| Tag | không có | `git tag` |
| Branch local | `master`, `claude/auto-test-case-check-27165a` (cùng trỏ `df26a06`) | `git branch -a` |
| Remote refs | `origin/master`, `origin/HEAD` -> `origin/master` (cùng `df26a06`) | `git for-each-ref` |
| Số tệp `.cs` trong `src/` (đã theo dõi) | 215 | `git ls-files` |
| Số tệp `.cs` trong `tests/` | 73 | `git ls-files` |

## Commit theo tài khoản Git (đúng như trong log; không gán cho TV1/TV2)

| Tên tác giả (email trong log) | Không merge | Kể cả merge |
|---|---|---|
| Tong Manh Hung (`hechbroshung@gmail.com`) | 105 | 107 |
| Hieeus31205 (`hieudt311205@gmail.com`) | 73 | 79 |
| dracognize (`90709073+dracognize@users.noreply.github.com`) | 0 | 1 (merge PR #1, do GitHub tạo) |
| Tổng | 178 | 187 |

Mỗi tên chỉ có một email; không có người dùng nhiều tên trong log.

## Commit theo tuần ISO (không merge; chi tiết `commits-per-week.csv`)

| Tuần bắt đầu (thứ Hai) | Hieeus31205 | Tong Manh Hung | Cộng |
|---|---|---|---|
| 2026-11-23 | 33 | 39 | 72 |
| 2026-11-30 | 11 | 9 | 20 |
| 2026-12-07 | 29 | 27 | 56 |
| 2026-12-14 | 0 | 30 | 30 |

Phân bố theo ngày (không merge): 11-23 (1), 11-24 (36), 11-25 (7), 11-28 (15), 11-29 (13), 11-30 (2), 12-01 (3), 12-02 (9), 12-03 (4), 12-04 (2), 12-09 (56), 12-15 (14), 12-16 (16).
Ngày 12-09 có 56 commit (29 + 27): đây là ngày có `revert: restore source tree to clean code (3916223)` (`95a1836`) và nhiều `feat(...)` liên tiếp, nên số commit ngày này phản ánh việc dựng lại lịch sử/tái cấu trúc, không nên diễn giải là một ngày làm việc thông thường (không kiểm chứng thêm nguyên nhân).

## Tỷ lệ commit cuối kỳ (so với commit cuối `df26a06`, 2026-12-16 23:09:20)

| Cửa sổ | Không merge | Kể cả merge | Tỷ lệ (không merge / 178) | Tỷ lệ (kể cả merge / 187) |
|---|---|---|---|---|
| 48 giờ cuối (từ 2026-12-14 23:09:20) | 30 | 31 | 16,9 % | 16,6 % |
| 7 ngày cuối (từ 2026-12-09 23:09:20) | 30 | 31 | 16,9 % | 16,6 % |

Hai cửa sổ trùng nhau vì không có commit nào trong khoảng 2026-12-10 đến 2026-12-14. Toàn bộ 30 commit đó thuộc tài khoản Tong Manh Hung, từ 2026-12-15 đến 2026-12-16. Commit cuối cùng tính theo ngày tác giả.

## Merge commit (9)

| Hash | Tác giả | Ngày | Subject |
|---|---|---|---|
| `1944ed9` | Tong Manh Hung | 2026-12-16 | Merge branch 'refactor/rubric-cleanup' |
| `12b6caa` | Tong Manh Hung | 2026-12-02 | Merge remote-tracking branch 'origin/master' |
| `42b5650` | Hieeus31205 | 2026-11-29 | Merge branch 'master' of https://github.com/dracognize/Goat-Duel-Simulator |
| `8b7b7d3` | dracognize | 2026-11-28 | Merge pull request #1 from dracognize/tv1/phase2-rule-duel |
| `49ac856`, `87706bf`, `8b3627a`, `a70948d`, `37b6800` | Hieeus31205 | 2026-11-24 | Merge branch 'master' of https://github.com/dracognize/Goat-Duel-Simulator |

## Pull request

- Trong message merge chỉ có **#1** (`8b7b7d3`, nhánh nguồn `dracognize/tv1/phase2-rule-duel`). Quét `git log --all` tìm `#<số>` chỉ thấy `#1`.
- `gh` không có trên máy (`gh: command not found`) nên không truy cập được `gh pr list`; số PR không có merge commit (đã đóng không merge, hoặc còn mở) **không xác định được**. Cần kiểm tra thủ công trên GitHub nếu báo cáo muốn nêu số PR. [THIẾU MINH CHỨNG: tổng số PR trên GitHub — danh sách PR từ GitHub web/gh]
- Nhánh `refactor/rubric-cleanup` đã merge cục bộ ở `1944ed9`, không phải PR GitHub (theo message).

## Phân loại Conventional Commit theo subject (không phân biệt hoa thường; tất cả commit)

feat 58, test 22, fix 14, docs 8, refactor 3, chore 2, revert 1 (cộng 108); phần còn lại (79 commit, gồm 9 merge) có subject không theo tiền tố này (ví dụ "Initial Commit", "update auto tests", "clean code + ..."). Lệnh: `git log --format=%s | grep -iEo '^(feat|fix|...)' | sort | uniq -c`.

## Commit liên kết cố định

HEAD hiện tại = `df26a069af891a7ac2d2b07e0af8d8c538c23426` = commit căn cứ (khớp CLAUDE.md). `git ls-remote origin HEAD` chưa chạy trong lượt này (nhiệm vụ chỉ dùng lệnh đọc trong clone; không fetch). Điều phối kiểm tra trước khi điền link.

## Tệp `.gitignore`

Sao chép nguyên văn sang `gitignore.txt`: bỏ qua `bin/`, `obj/`, `.vs/`, `*.user`, `TestResults/`, `saves/`, `.godot/`, `data/scripts`, `build/`, `data/cards.cdb` (CSDL bài bên thứ ba), `data/pics/`, `tools/`, `data/scripts/`.
