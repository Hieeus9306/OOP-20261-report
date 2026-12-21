# evidence/tests — kết quả test tự động (M1-tests)

Commit: df26a069af891a7ac2d2b07e0af8d8c538c23426 (HEAD của bản clone, README.md/data/README.md sửa bố cục chưa commit). Máy: xem env.txt. Chạy ngày 17/12/2026 (giờ máy, UTC+7).

Lệnh toàn bộ (cwd = bản clone):
`dotnet test tests/GoatDuel.Tests/GoatDuel.Tests.csproj --logger "trx;LogFileName=full.trx" --results-directory <đây>/trx-full --verbosity normal`
Bắt đầu 22:19, kết thúc 23:01.

| Tệp | Mô tả |
|---|---|
| env.txt | commit, SDK/runtime/OS, CPU, RAM |
| run-start.txt, run-end.txt | giờ bắt đầu/kết thúc lần chạy đầy đủ |
| run-full.log | log console lần chạy đầy đủ |
| trx-full/full.trx | TRX lần chạy đầy đủ |
| trx-summary.txt | tổng hợp từ TRX (tổng, theo thư mục, thời điểm) |
| tests-all.csv, tests-by-class.csv | từ full.trx (script đọc TRX) |
| failed-summary.txt | các test FAIL, gộp theo phương thức |
| run-rerun-hostsession.log, trx-rerun-hostsession/ | chạy lại riêng HostSession_WhenTheLocalPlayerQuits_TellsTheGuestItLeft (`--no-build --filter "FullyQualifiedName~HostSession_WhenTheLocalPlayerQuits_TellsTheGuestItLeft"`) |
| run-rerun-symlink.log, trx-rerun-symlink/ | chạy lại SummonProcedureIntegrationTests + ImperialOrder (`--no-build --filter "FullyQualifiedName~SummonProcedureIntegrationTests|FullyQualifiedName~ImperialOrder_Negates"`) |
| static-counts.md | đếm tĩnh Fact/Theory, NSubstitute, nhãn REG/BUG, test dùng symlink |
