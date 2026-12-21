# evidence/balance
- results.csv: một dòng mỗi trận (label, seed, deck1, deck2, ai1, ai2, winner, reason, turn, commands, duel_ms, ...). duel_ms đo khi chạy 2 tiến trình song song, chỉ tham khảo.
- run-<cặp>.log: log thô có mốc thời gian; dòng `# cmd` là lệnh, `# start` là thời điểm (17/12/2026 22:51-23:24).
- summary.md: bảng tỷ lệ thắng, Wilson 95%, phát hiện.
- tools/: runner.py, matrix.sh, perf.sh, summ.py, psumm.py (script đã dùng; đường dẫn tuyệt đối theo máy này).
Commit df26a069af891a7ac2d2b07e0af8d8c538c23426; build Release trong worktree; deck goat_beatdown (P1) vs goat_control (P2); seed 2000+i.
