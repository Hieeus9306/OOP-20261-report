# Commit `fix:` (14 commit) và nguyên liệu Bug Log

Thu thập 2026-12-17 22:23 (+07:00), commit căn cứ `df26a06`. Lệnh: `git log --format='%h|%an|%ad|%s' | grep -iE '\|fix'` (subject bắt đầu `fix`, kể cả `fix(...)`), sau đó `git show -s --format=%B <hash>`, `git show --stat <hash>`, `git show -U0 <hash> -- tests`. Thứ tự: mới nhất trước. Tác giả là tên tài khoản Git, không gán cho TV1/TV2.

Quy ước: "(msg)" = lấy từ message commit; "(suy ra từ diff)" = người thu thập suy ra từ diff; "không xác định được" = commit không đủ thông tin.

Lưu ý chung cho Điều phối:
- 12 commit do Tong Manh Hung (toàn bộ ngày 2026-12-15 và 2026-12-16, đều có body giải thích); 2 commit do Hieeus31205 (2026-11-28, **không có body**).
- Test của 2 commit ngày 11-28 nằm trong `tests/GoatDuel.Duel.Tests/*` và `tests/GoatDuel.Integration.Tests/*`; các tệp `DuelRestorerTests.cs`, `RejectedCommandTests.cs`, `ScriptedSaveLoadTests.cs` đã bị xoá ở `a25fe16` (2026-11-30 "clean code + modify deck builder UIUX"); tại `df26a06` trong `tests/` chỉ còn project `GoatDuel.Tests` + `PlaytestChecklist.md`, và không còn test tên `Restore_HashMismatch_DisposesEngine`, `Run_TopActionRejected_AiPicksNextActionAndLoopEnds`, `Fork_ScriptedEngine_SameHashAndIndependent`, `SaveLoad_ScriptedChain_ReplaysToSameHash` (grep trong `tests/` không có kết quả). Vì vậy Regression cho hai commit này **không chạy lại được ở commit căn cứ**; muốn chứng minh phải checkout commit cũ trong worktree (việc của agent Test, ngoài brief này).
- Toàn bộ test của 12 commit ngày 12-15/12-16 còn tồn tại ở HEAD (các tệp `tests/GoatDuel.Tests/TV2/AiDecisionTests.cs`, `.../TV2/AiControllerTests.cs`, `.../Integration/ChainEventHandlerIntegrationTests.cs`, `.../Integration/PlayerEffectIntegrationTests.cs`, `.../Integration/AiActionGroupingTests.cs`); đã grep tên method trong `tests/` (xem mục kiểm tra cuối tệp); chưa chạy các test này.
- Thư mục `TV2/` trong đường dẫn test là tên thư mục thật trong repo (tên tệp); không dùng để suy ra người viết.

---

## 1. `3f20f37` — 2026-12-16 — Tong Manh Hung
- Hash đầy đủ: `3f20f37f19ca6208e3dceee02cdb0181a847f3f2`
- Subject: `fix: restore CRLF line endings in DuelContext and DuelEngine`
- Body: không có.
- Tệp (stat): `src/GoatDuel.Duel/Engine/DuelContext.cs` (650 dòng đổi), `src/GoatDuel.Duel/Engine/DuelEngine.cs` (918); 784 thêm / 784 xoá.
- Diff: số dòng thêm = số dòng xoá, tên commit nói về kết thúc dòng; đây là thay đổi định dạng, **không phải lỗi hành vi** (suy ra từ stat và subject).
- Test thêm/sửa: không có.
- Expected / Actual / Bước tái hiện / Nguyên nhân gốc: không xác định được hành vi lỗi; nếu dùng cho Bug Log thì chỉ ghi là sửa định dạng (CRLF bị đổi sang LF ở commit trước, `c7083a6` cùng ngày, **suy đoán**, chưa kiểm). **Không nên đưa vào Bug Log hành vi.**

## 2. `de849e0` — 2026-12-16 — Tong Manh Hung
- Hash: `de849e033586f7ad9bd189d784eb7004c22bd149`
- Subject: `fix(scripting): support player locks that last for the rest of the duel`
- Body (msg): Cursed Seal of the Forbidden Spell negate một Spell rồi đăng ký `EFFECT_CANNOT_ACTIVATE` cho tên lá đó không có reset. Player lock trước đây chỉ nhận khi có reset theo phase, nên lúc resolve ván kết thúc bằng script error (3/4 ván test Mask Lock). Player-target lock không có reset flag nay không bao giờ hết hạn.
- Tệp: `src/GoatDuel.Scripting/Runtime/ScriptRuntime.PlayerEffects.cs` (+5/-1), `tests/GoatDuel.Tests/Integration/ChainEventHandlerIntegrationTests.cs` (+25); 30 thêm / 1 xoá.
- Diff (suy ra từ diff + msg): trước = từ chối đăng ký lock người chơi không có reset phase; sau = chấp nhận và coi là không hết hạn.
- Test thêm: `ChainEventHandlerIntegrationTests.CursedSeal_NegatesASpell_AndThatSpellCannotBeActivatedAgain`.
- Expected: Spell bị negate không thể kích hoạt lại, ván không dừng (msg). Actual: ván kết thúc bằng script error (msg). Bước tái hiện: chơi bộ có Cursed Seal of the Forbidden Spell, chain/negate một Spell (msg, "ván test Mask Lock"). Nguyên nhân gốc (msg): `Duel.RegisterEffect` cho player lock yêu cầu reset phase; Cursed Seal đăng ký không reset.

## 3. `b5e4cb5` — 2026-12-16 — Tong Manh Hung
- Hash: `b5e4cb571eeb715d8e0e733591498d972c9ed615`
- Subject: `fix(ai): do not change a monster's position when the board is no better`
- Body (msg): đổi thế của Sheep Token 0/0 không đổi điểm bàn; hành động đổi thế đứng trước "kết thúc phase" trong danh sách nên Medium và Hard lật token mỗi lượt và để lộ ở Attack Position. Nay đổi thế có penalty nhỏ.
- Tệp: `src/GoatDuel.AI/Evaluation/BoardEvaluator.cs` (+2), `tests/GoatDuel.Tests/TV2/AiDecisionTests.cs` (+40); 42 thêm.
- Test thêm: `AiDecisionTests.Medium_DoesNotChangeAPosition_ThatLeavesTheBoardScoreUnchanged`, `AiDecisionTests.Hard_DoesNotChangeAPosition_ThatLeavesTheBoardScoreUnchanged`.
- Expected: AI chỉ đổi thế khi bàn tốt hơn. Actual: AI lật Sheep Token mỗi lượt. Bước tái hiện: AI Medium/Hard có Sheep Token trên sân (msg). Nguyên nhân gốc (msg): điểm bàn bằng nhau, tie-break theo thứ tự danh sách hành động.

## 4. `a4eb4b7` — 2026-12-16 — Tong Manh Hung
- Hash: `a4eb4b749561432dbe20811df28ff2615fec55e9`
- Subject: `fix: engine and AI problems found by playing tournament decks`
- Body (msg): ba lỗi:
  1. Big Shield Gardna gọi `Duel.GetChainInfo` với `CHAININFO_TYPE` chưa cài đặt, Spell có target kết thúc ván bằng script error. Nay hỗ trợ `CHAININFO_TYPE` và `CHAININFO_EXTTYPE`.
  2. `SET_ATTACK` của Mirror Wall đọc ATK của chính attacker; rule query coi là vòng lặp và ném ngoại lệ khỏi đánh giá của AI, làm sập tiến trình. Nay đọc stat đang tính của cùng lá trả giá trị tính tới lúc đó.
  3. Prompt select-or-unselect (Soul of Purity and Light) đưa lại lá đã chọn, chọn lại nghĩa là bỏ chọn; Medium chọn/bỏ chọn cùng lá 600 lần. `AIController` không chọn lại lá vừa chọn ở quyết định trước trừ khi hết lựa chọn.
- Tệp: `src/GoatDuel.AI/AIController.cs` (+/-: 20), `src/GoatDuel.Duel/Rules/RuleQuery.cs` (23), `src/GoatDuel.Scripting/Api/ChainApi.cs` (4), `ChainEventHandlerIntegrationTests.cs` (+41), `TV2/AiControllerTests.cs` (+66); 149 thêm / 5 xoá.
- Test thêm: `ChainEventHandlerIntegrationTests.BigShieldGardna_FaceDown_NegatesASpellThatTargetsIt`, `ChainEventHandlerIntegrationTests.MirrorWall_HalvesTheAttackersAttack_ForTheDirectAttackDamage`, `AiControllerTests.RequestCommand_RightAfterPickingACard_DoesNotPickTheSameCardAgain`, `AiControllerTests.RequestCommand_WhenTheSameCardIsTheOnlyChoice_StillPicksIt` (lớp `AiControllerTests` mới).
- Ba lỗi, ba cặp Expected/Actual (msg): (1) Expected: Gardna úp negate Nobleman of Crossout; Actual: script error kết thúc ván. (2) Expected: Mirror Wall giảm nửa ATK attacker; Actual: ngoại lệ trong đánh giá AI, tiến trình sập. (3) Expected: AI chọn lá khác/kết thúc prompt; Actual: chọn-bỏ chọn cùng lá 600 lần. Bước tái hiện (msg): chơi một ván AI với mỗi bộ bài tournament mới.
- Nguyên nhân gốc (msg): (1) API chưa cài; (2) truy vấn quy tắc coi tự tham chiếu là vòng; (3) prompt chọn/bỏ chọn đưa lại lá đã chọn.

## 5. `fa3e83c` — 2026-12-15 — Tong Manh Hung
- Hash: `fa3e83cf2c3e96d0ed1a81c5aa816d47b435e841`
- Subject: `fix(ai): give Medium a one-second budget for trying prompt answers`
- Body (msg): Medium thử tới 6 đáp án cho prompt của chính nó, sâu 2 mức, mỗi đáp án là một fork (fork replay từ đầu: 16 ms ở lượt 2, 50 ms ở lượt 13). Với bộ combo (Empty Jar) mỗi quyết định mất 8-13 s, ván không xong trong 4 phút. Sau 1 s Medium thôi thử, trả lời các prompt còn lại bằng lựa chọn đầu; quyết định chậm nhất còn ~3 s, cả ván 98 s.
- Tệp: `src/GoatDuel.AI/Strategies/Strategies.cs` (+16/-), `TV2/AiDecisionTests.cs` (+51); 65 thêm / 2 xoá.
- Test thêm: `AiDecisionTests.Medium_WithTimeLeft_TriesEveryAnswerToItsOwnPrompt`, `AiDecisionTests.Medium_OutOfTime_AnswersItsOwnPromptWithTheFirstOptionOnly` (kèm lớp trợ giúp `SteppingTime : TimeProvider`).
- Expected: một quyết định của AI không quá vài giây. Actual: 8-13 s/quyết định, ván không xong trong 4 phút (msg; số đo do tác giả commit nêu, chưa kiểm lại). Bước tái hiện: AI Medium với bộ Empty Jar (msg). Nguyên nhân gốc (msg): số fork nhân theo (6 đáp án)^(2 mức) và chi phí fork tăng theo độ dài ván.

## 6. `7fe5fb5` — 2026-12-15 — Tong Manh Hung
- Hash: `7fe5fb5ec499021209077d70cf6ca156fc8ff14f`
- Subject: `fix(scripting): support conditional player locks and STATUS_OPPO_BATTLE`
- Body (msg): hai lỗ hổng script: (1) Non Aggression Area đăng ký `EFFECT_CANNOT_SUMMON/MSET/SPECIAL_SUMMON` lên đối thủ kèm condition; `Duel.RegisterEffect` chỉ nhận condition cho `EFFECT_SKIP_BP`, ván kết thúc bằng script error. Nay player-target lock có condition nếu không có target filter. (2) D.D. Assailant kiểm `STATUS_OPPO_BATTLE`; `Card.IsStatus` ném ngoại lệ, engine từ chối pass của đối thủ, AI không còn hành động khác đầu hàng. Nay status đúng khi lá đang chiến đấu với quái do người chơi kia điều khiển.
- Tệp: `src/GoatDuel.Scripting/Api/CardQueryApi.cs` (14), `Runtime/ScriptRuntime.PlayerEffects.cs` (3), `ChainEventHandlerIntegrationTests.cs` (+25), `Integration/PlayerEffectIntegrationTests.cs` (+28); 67 thêm / 3 xoá.
- Test thêm: `ChainEventHandlerIntegrationTests.DDAssailant_DestroyedByAnOpponentsAttacker_BanishesTheAttacker`, `PlayerEffectIntegrationTests.NonAggressionArea_StopsTheOpponentFromSummoningDuringItsNextTurn`.
- Expected/Actual (msg): (1) Non Aggression Area chặn đối thủ triệu hồi lượt kế / script error; (2) D.D. Assailant banish attacker / ngoại lệ ở `IsStatus`, AI đầu hàng. Bước tái hiện: chơi ván với bộ tournament có hai lá này (msg). Nguyên nhân gốc (msg): đăng ký lock người chơi từ chối condition; `STATUS_OPPO_BATTLE` chưa cài.

## 7. `38ef103` — 2026-12-15 — Tong Manh Hung
- Hash: `38ef103a6388d3b5e437750d9230c40d2e069d5b`
- Subject: `fix(ai): keep hidden cards hidden from Hard and score Medium at turn end`
- Body (msg): Hard: trong tìm kiếm đối thủ không được kích hoạt lá AI không thấy (trên tay, trong deck, úp trên sân); trước đó Hard bỏ đòn đánh trực tiếp vì "biết" lá úp là Mirror Force. Medium: mọi nhánh được chơi tới cuối lượt rồi mới chấm; trước đó "Go to End" chấm sau lượt rút của đối thủ, các hành động khác dừng giữa lượt, nên kết thúc lượt luôn thấp hơn một lá; Medium hồi máu bằng Dian Keto khi 8000 LP. Nay chỉ hồi khi thấp (500-600 LP trong ván đã trace).
- Tệp: `Strategies.cs` (24), `TV2/AiDecisionTests.cs` (+58); 77 thêm / 5 xoá.
- Test thêm: `AiDecisionTests.Hard_DoesNotLetTheOpponentActivateACardItCannotSee`, `AiDecisionTests.Medium_ScoresEveryBranchAtTheEndOfTheTurn`.
- Expected: Hard chỉ giả định đối thủ dùng thông tin công khai; Medium không hồi máu ở LP đầy. Actual: Hard lộ thông tin ẩn; Medium hồi máu với Dian Keto ở 8000 LP (msg). Nguyên nhân gốc (msg): đối thủ giả lập được phép kích hoạt lá ẩn; điểm chấm các nhánh ở thời điểm khác nhau.

## 8. `8df21e6` — 2026-12-15 — Tong Manh Hung
- Hash: `8df21e692879efb1d7d0274f215c551d38a043c9`
- Subject: `fix(ai): score activations after Medium answers its own prompts`
- Body (msg): kích hoạt lá cần target trả quyết định kế về AI (chọn lá, yes/no, chọn option); Medium chấm bàn tại prompt, trước khi hiệu ứng xảy ra, cộng bias +3 cho kích hoạt, nên dùng Book of Moon lên quái của chính mình. Nay Medium thử từng đáp án (2 mức, 6 option) và giữ kết quả tốt nhất; prompt vượt mức trả lời bằng option đầu cho tới khi hết (chuỗi Book of Moon chain Dust Tornado không bị chấm giữa chừng).
- Tệp: `Strategies.cs` (41), `AiDecisionTests.cs` (+70); 109 thêm / 2 xoá.
- Test thêm: `AiDecisionTests.Medium_AnswersItsOwnTargetPromptBeforeScoringAnActivation`, `...Hard_AnswersItsOwnTargetPromptBeforeScoringAnActivation`, `...Medium_FinishesALongPromptChainBeforeScoring`.
- Expected: AI không dùng Book of Moon lên quái của mình. Actual: có (msg). Nguyên nhân gốc (msg): chấm điểm trước khi chọn target.

## 9. `e0a6e26` — 2026-12-15 — Tong Manh Hung
- Hash: `e0a6e261060fcb7a167aff887d5e1acadd0011bd`
- Subject: `fix(ai): stop slot variants from filling Hard's root beam`
- Body (msg): đặt một lá có một hành động cho mỗi ô trống; beam gốc của Hard xếp hạng không có penalty nên 5 hành động "Set Upstart Goblin to zone N" chiếm hết beam, "Go to End" không được tìm. Sửa: `ActionGrouping.IgnoringSlot` giữ một hành động mỗi nhóm đặt chỗ (Medium, Hard dùng; giảm số fork); beam gốc xếp hạng kèm điều chỉnh heuristic; test double `IDuelCommand` có key duy nhất theo hợp đồng.
- Tệp: `src/GoatDuel.AI/Strategies/ActionGrouping.cs` (+24), `Strategies.cs` (13), `Integration/AiActionGroupingTests.cs` (+49, tệp mới), `Integration/OnlineAiBehaviorTests.cs` (+5), `TV2/AiDecisionTests.cs` (+21); 107 thêm / 5 xoá.
- Test thêm: `AiActionGroupingTests.IgnoringSlot_KeepsOnePlacementPerCardAndActionKind_ForRealEngineActions`, `AiDecisionTests.Hard_RanksRootBeamWithHeuristics_SoAPenalizedActionCannotCrowdOutTheRest`; `OnlineAiBehaviorTests` sửa 5 dòng (test double, không thêm method mới).
- Expected: beam có các hành động đa dạng, "Go to End" được tìm. Actual: beam bị 5 biến thể ô chiếm hết (msg). Nguyên nhân gốc (msg): xếp hạng beam thiếu heuristic và không gom biến thể theo ô.

## 10. `2bd4f9a` — 2026-12-15 — Tong Manh Hung
- Hash: `2bd4f9ab483d03bd850882316c73eb3686e61a5d`
- Subject: `fix(ai): compare Hard search leaves at the end of the current turn`
- Body (msg): Hard ưa nước vô ích như Set Upstart Goblin: nhánh kết thúc lượt tiêu độ sâu vào lượt đối thủ (minimizer làm hại), nhánh trì hoãn dùng độ sâu cho nước của mình nên không thấy đối thủ hành động. Sửa: tìm kiếm ở trong lượt hiện tại; mọi lá được chơi tới hết lượt (mọi người pass) trước khi đánh giá; đối thủ chỉ phản hồi khi đang tấn công/chain; ở cửa sổ priority tự do thì pass như trong play-out.
- Tệp: `Strategies.cs` (50), `AiDecisionTests.cs` (61); 106 thêm / 5 xoá.
- Test thêm: `AiDecisionTests.Hard_DoesNotStallWithAUselessMove_ToKeepTheOpponentsTurnOutOfSight`, `AiDecisionTests.Hard_DoesNotStall_ToKeepTheOpponentsFreePriorityWindowOutOfSight`.
- Expected: Hard chọn nước có lợi. Actual: Hard chọn nước vô ích để né lượt đối thủ (msg). Nguyên nhân gốc (msg): các nhánh được so sánh dưới giả định khác nhau (độ sâu tiêu vào lượt đối thủ).

## 11. `ab322db` — 2026-12-15 — Tong Manh Hung
- Hash: `ab322dba4c0e94a91530403adcc087570dd311fc`
- Subject: `fix(ai): evaluate Hard search leaves after the battle resolves`
- Body (msg): Hard chấm lá và beam trên bàn như hiện tại nên tìm kiếm dừng giữa lúc tấn công không thấy sát thương; nay lá giữa battle/chain được chấm trên một fork đã cho các cửa sổ phản hồi đi qua.
- Tệp: `Strategies.cs` (13), `AiDecisionTests.cs` (16); 27 thêm / 2 xoá.
- Test thêm: `AiDecisionTests.Hard_DoesNotAttackIntoAStrongerMonster_WhenTheSearchStopsMidBattle`.
- Expected: Hard không tấn công vào quái mạnh hơn. Actual: không thấy sát thương nên đánh giá sai (msg). Nguyên nhân gốc (msg): chấm lá chưa resolve battle.

## 12. `31a98f1` — 2026-12-15 — Tong Manh Hung
- Hash: `31a98f19ceef730a0ca68fa3509d99b8c552e006`
- Subject: `fix(ai): let Medium see the outcome of its own attacks`
- Body (msg): sau khi tuyên bố tấn công, attacker có priority trước nên `ApplyAndSettle` dừng trước battle, Medium chấm mọi đòn tấn công là vô hại, kể cả vào quái mạnh hơn. Nay khi battle/chain đang diễn ra, vòng settle cũng pass cho AI tới khi kết quả có trên bàn.
- Tệp: `Strategies.cs` (27), `AiDecisionTests.cs` (+118); 141 thêm / 4 xoá.
- Test thêm: `AiDecisionTests.Medium_DoesNotAttackIntoAStrongerMonster_WhenItsOwnPriorityComesFirst` (cũng thêm trong cùng commit: `ScriptedSimulator`, `Node` và khai báo lớp `AiDecisionTests` — trợ giúp/khung test).
- Expected: Medium không tấn công vào quái mạnh hơn. Actual: chấm mọi đòn là vô hại (msg). Nguyên nhân gốc (msg): `ApplyAndSettle` dừng trước battle.

## 13. `f7e5802` — 2026-11-28 — Hieeus31205
- Hash: `f7e5802e2456aaa7ac52eb7132af6e78b64040e7` (cha: `bce3dc9`)
- Subject: `fix(duel): reject invalid scripted save replay`
- Body: **không có**.
- Tệp: `src/GoatDuel.Domain/Contracts/PersistenceContracts.cs` (10), `src/GoatDuel.Duel/Session/DuelRestorer.cs` (37), `DuelSession.cs` (27), `tests/GoatDuel.Duel.Tests/DuelRestorerTests.cs` (+75), `ForkTests.cs` (+180), `tests/GoatDuel.Integration.Tests/ScriptedSaveLoadTests.cs` (+241); 554 thêm / 16 xoá.
- Diff (suy ra từ diff): `SaveGame` thêm trường `ScriptLibraryHash`, `CurrentVersion` 2 -> 3; `DuelRestorer.Restore` nhận `currentLibraryHash`, từ chối save khác hash thư viện script, từ chối command bị engine không chấp nhận khi replay (`result.Accepted` false), giải phóng engine (`Dispose`) khi restore thất bại; `DuelSession.RunAsync` được sửa liên quan (xem commit sau).
- Test thêm (đã bị xoá ở `a25fe16`): `DuelRestorerTests.Restore_InvalidCommand_DisposesEngine`, `Restore_HashMismatch_DisposesEngine`, `Restore_RejectedCommandWithMatchingHash_ThrowsAndDisposesEngine`; `ForkTests.Fork_ScriptedEngine_SameHashAndIndependent`, `Fork_DuringPendingQuestion_SameQuestion`, `Dispose_Fork_DisposesOnlyTheForksRuntime`, `Dispose_Engine_DisposesItsRuntime`, `Fork_EngineWithoutScriptedCards_ClonesWithoutNewRuntime`; `ScriptedSaveLoadTests.SaveLoad_ScriptedChain_ReplaysToSameHash`, `SaveLoad_PendingScriptQuestion_RestoresQuestionAndOutcome`, `Restore_DifferentLibraryHash_Throws`, `PlayableSetHash_DifferentExclusionList_RestoreThrowsAndJoinRejected`, `Restore_Version2Save_Throws`.
- Expected (suy ra từ diff): save/replay có script phải bị từ chối khi thư viện script khác hoặc command bị từ chối khi phát lại. Actual (suy ra từ diff): trước đó bỏ qua `result.Accepted` khi replay và không kiểm hash thư viện script; engine bị rò (không Dispose) khi restore lỗi. Bước tái hiện: không xác định được từ commit (không có message; suy luận: tạo save có script, đổi thư viện/lệnh rồi nạp). Nguyên nhân gốc: (suy ra từ diff) `Restore` không kiểm kết quả `Submit` và không có hash thư viện.

## 14. `bce3dc9` — 2026-11-28 — Hieeus31205
- Hash: `bce3dc965b4c733966a45b614549bdb2b0831d7f`
- Subject: `fix(duel): roll back rejected script commands`
- Body: **không có**.
- Tệp: `src/GoatDuel.Domain/Exceptions/GoatDuelException.cs` (+27), `src/GoatDuel.Duel/Engine/DuelEngine.cs` (130), `tests/GoatDuel.Integration.Tests/RejectedCommandTests.cs` (+96); 243 thêm / 10 xoá.
- Diff (suy ra từ diff): `DuelEngine.Submit` bọc thực thi trong try/catch `ScriptException`: khi script lỗi giữa command, dựng lại engine từ setup + log cũ (`RestoreFromLog`) và trả `CommandResult.Reject("Card script error: ...")`; thêm `ReplayDesyncException`, `ScriptException`, `ScriptApiNotImplementedException`; thêm `Fork()` replay khi có lá script; `DuelSession.RunAsync` (ở commit `f7e5802`) loại key bị từ chối khỏi danh sách hỏi lại. Chú thích trong code: "Spec 5.6: không bao giờ để lại effect làm dở".
- Test thêm (đã bị xoá ở `a25fe16`): `RejectedCommandTests.Run_TopActionRejected_AiPicksNextActionAndLoopEnds`, `Run_EveryActionRejected_SurfacesErrorInsteadOfLooping`.
- Expected (suy ra từ diff): script lỗi giữa command không để lại effect làm dở và vòng chạy ván không lặp vô hạn. Actual (suy ra từ diff): trước đó ngoại lệ script lan ra khỏi `Submit` sau khi đã đổi state một phần; `RunAsync` có thể gửi lại cùng key bị từ chối. Bước tái hiện: không xác định được. Nguyên nhân gốc: (suy ra từ diff) không có cơ chế rollback ở `Submit` khi `ScriptException`.

---

# Nhãn REG-xx / BUG-xxx trong `tests/`

Tìm bằng `grep -rnoE '\b(REG|BUG)-[0-9A-Za-z]+' tests`. Xuất hiện ở:
- `tests/GoatDuel.Tests/Integration/Integration_Regression_Tests.cs` (lớp `RegressionTests`, dòng 316-395): `REG-01` (BUG-001), `REG-02` (BUG-002), `REG-03` (BUG-003).
- `tests/GoatDuel.Tests/TraceabilityMatrix.md` (dòng 77, 178-180).

| Nhãn | Test (tệp:dòng khoảng) | Nội dung theo comment trong test |
|---|---|---|
| REG-01 / BUG-001 | `RegressionTests.Regression_LifePoints_NegativeValueClampsToZero_NotNegative` (`Integration_Regression_Tests.cs`:~325-336) | `LifePoints(-1)` phải clamp về 0, `IsZero` true |
| REG-02 / BUG-002 | `RegressionTests.Regression_Chain_PopLast_ReturnsLastAdded_NotFirstAdded` (~339-357) | `Chain.PopLast` trả mắt xích cuối (LIFO) |
| REG-03 / BUG-003 | `RegressionTests.Regression_RoomCode_ForbidsAmbiguousCharacters` (Theory 4 InlineData: `0`, `1`, `O`, `I`) (~359-375) | `RoomCode` cấm ký tự dễ nhầm |

**Liên kết với commit `fix:`: KHÔNG có.** `git log -S"BUG-001|BUG-002|BUG-003|REG-01" -- tests` chỉ trả về `b6f7449` (2026-12-01, Hieeus31205, "update auto tests"), không phải commit `fix:`. Không có commit `fix:` nào sửa `LifePoints`, `Chain.PopLast` hay `RoomCode` (14 commit `fix:` ở trên không chạm các lớp này; lịch sử `Chain`/`RoomCode` chỉ có các commit `feat`/khác). Các dòng "Lỗi cũ: ..." trong comment test là mô tả, **không có commit bug-fix tương ứng trong lịch sử Git**. Vì vậy ba mục BUG-001..003 không nên được trình bày như lỗi thật đã gặp và sửa; nếu dùng thì ghi đúng là test hồi quy mô tả lỗi giả định/phòng ngừa, hoặc [THIẾU MINH CHỨNG: lỗi thật tương ứng BUG-001..003 — nhật ký playtest/Issue].
Không tìm thấy nhãn `BUG-` hay `REG-` nào khác trong `src/` hay `tests/` (chỉ grep `tests/` ở lượt này; grep `src/` chưa chạy).

# Chép chú ý: bảng tóm tắt các commit `fix:`

| # | Hash7 | Ngày | Tác giả | Phạm vi | Có test cùng commit | Test còn ở HEAD |
|---|---|---|---|---|---|---|
| 1 | `3f20f37` | 12-16 | Tong Manh Hung | định dạng CRLF | không | (không áp dụng) |
| 2 | `de849e0` | 12-16 | Tong Manh Hung | scripting | có (1) | có |
| 3 | `b5e4cb5` | 12-16 | Tong Manh Hung | AI | có (2) | có |
| 4 | `a4eb4b7` | 12-16 | Tong Manh Hung | engine+AI+scripting | có (4) | có |
| 5 | `fa3e83c` | 12-15 | Tong Manh Hung | AI | có (2) | có |
| 6 | `7fe5fb5` | 12-15 | Tong Manh Hung | scripting | có (2) | có |
| 7 | `38ef103` | 12-15 | Tong Manh Hung | AI | có (2) | có |
| 8 | `8df21e6` | 12-15 | Tong Manh Hung | AI | có (3) | có |
| 9 | `e0a6e26` | 12-15 | Tong Manh Hung | AI | có (2) | có |
| 10 | `2bd4f9a` | 12-15 | Tong Manh Hung | AI | có (2) | có |
| 11 | `ab322db` | 12-15 | Tong Manh Hung | AI | có (1) | có |
| 12 | `31a98f1` | 12-15 | Tong Manh Hung | AI | có (1) | có |
| 13 | `f7e5802` | 11-28 | Hieeus31205 | duel/save | có (13) | **không** (đã xoá ở `a25fe16`) |
| 14 | `bce3dc9` | 11-28 | Hieeus31205 | duel/script | có (2) | **không** |

# Kiểm tra tồn tại test ở HEAD

Đã `grep -rl <tên method> tests` cho 22 method test của 12 commit ngày 12-15/12-16 (mục 2 đến 12): cả 22 đều có trong `tests/` tại `df26a06` (2026-12-17). Đây chỉ kiểm tên tồn tại, **chưa chạy** test.
