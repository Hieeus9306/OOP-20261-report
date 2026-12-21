# Đếm tĩnh test (commit df26a06)

Lệnh: grep trên tests/GoatDuel.Tests (grep -cE '^\s*\[Fact' / '\[Theory' / 'Substitute.For<' / 'REG|BUG'). Thời điểm: Fri Dec 18 12:18:08 SEAST 2026. Môi trường: Git Bash, Windows 10.

## Theo thư mục (tên thư mục = namespace GoatDuel.Tests.<thư mục>; KHÔNG có [Trait]/[Category] nào trong code test)
| Thư mục | Tệp test | [Fact] | [Theory] | Dòng [InlineData/MemberData/ClassData] | Lượt chạy (TRX) |
|---|---|---|---|---|---|
| TV1 | 5 | 29 | 6 | 15 | 50 |
| TV2 | 5 | 55 | 14 | 44 | 99 |
| Integration | 63 | 270 | 72 | 214 | 484 |
| Tổng | 73 | 354 | 92 | 273 | 633 |

Ghi chú: 'lượt chạy' = số kết quả trong TRX (mỗi dòng dữ liệu Theory là một lượt; MemberData có thể sinh nhiều lượt hơn số dòng InlineData).
Tệp TV1/TV2 có TraceabilityMatrix.md ở tests/GoatDuel.Tests (không đọc/ không dùng làm nguồn số liệu ở đây).

## Fact/Theory theo tệp (Fact Theory Tệp)
```
== TV1
2 0 TV1/DeckListInvariantTests.cs
0 1 TV1/DomainEventVisitorTests.cs
2 0 TV1/DuelEngineFactoryTests.cs
4 0 TV1/FlagEffectStateTests.cs
21 5 TV1/TV1_Domain_Tests.cs
== TV2
2 0 TV2/AiControllerTests.cs
19 0 TV2/AiDecisionTests.cs
6 7 TV2/AiEvaluationTests.cs
7 6 TV2/AiHeuristicTests.cs
21 1 TV2/TV2_Cards_AI_Online_Tests.cs
== Integration
7 0 Integration/ActionMenuModelTests.cs
2 0 Integration/AiActionGroupingTests.cs
1 2 Integration/AlternateWinIntegrationTests.cs
2 3 Integration/AttackRedirectIntegrationTests.cs
4 0 Integration/BattleMechanicsIntegrationTests.cs
3 3 Integration/BattlePermissionIntegrationTests.cs
0 1 Integration/BattlePositionIntegrationTests.cs
4 0 Integration/CardPoolAcceptanceTests.cs
18 3 Integration/ChainEventHandlerIntegrationTests.cs
1 1 Integration/ContinuousEventIntegrationTests.cs
2 1 Integration/ControlIntegrationTests.cs
1 1 Integration/CountLimitIntegrationTests.cs
9 3 Integration/CounterCardIntegrationTests.cs
3 1 Integration/DamageCalculationIntegrationTests.cs
2 0 Integration/DarkNecrofearIntegrationTests.cs
0 1 Integration/DeckSummonProcedureTests.cs
2 2 Integration/DefenderTargetIntegrationTests.cs
2 0 Integration/DelayedPhaseIntegrationTests.cs
0 3 Integration/DelayedScriptRegistrationIntegrationTests.cs
7 0 Integration/DuelEngineFlowTests.cs
8 1 Integration/DuelRuleFlowTests.cs
3 1 Integration/EquipControlIntegrationTests.cs
1 2 Integration/EquipTransferIntegrationTests.cs
1 2 Integration/EquippedUnionIntegrationTests.cs
5 1 Integration/EventPacingTests.cs
2 0 Integration/ExodiaChainTimingIntegrationTests.cs
0 1 Integration/ExtraAttackIntegrationTests.cs
1 1 Integration/EyesRestrictIntegrationTests.cs
1 0 Integration/FaceDownBanishIntegrationTests.cs
10 1 Integration/FieldAdjustmentIntegrationTests.cs
1 0 Integration/FlagEffectIntegrationTests.cs
1 1 Integration/FusionIntegrationTests.cs
4 1 Integration/HandVisibilityIntegrationTests.cs
1 0 Integration/InsectQueenIntegrationTests.cs
12 1 Integration/Integration_Regression_Tests.cs
0 1 Integration/KishidoSpiritIntegrationTests.cs
7 1 Integration/LingeringEffectIntegrationTests.cs
2 0 Integration/LingeringStatLayerTests.cs
2 2 Integration/LinkedControlIntegrationTests.cs
1 1 Integration/LinkedSummonIntegrationTests.cs
2 0 Integration/MirageKnightIntegrationTests.cs
23 3 Integration/MissingApiIntegrationTests.cs
1 1 Integration/MothSummonIntegrationTests.cs
0 1 Integration/MovementEventIntegrationTests.cs
0 1 Integration/MultiAttributeIntegrationTests.cs
13 4 Integration/NegationLockIntegrationTests.cs
10 0 Integration/OnlineAiBehaviorTests.cs
0 1 Integration/OriginalToonIntegrationTests.cs
9 0 Integration/PersistenceReplayTests.cs
11 1 Integration/PlayerEffectIntegrationTests.cs
1 1 Integration/PositionEffectIntegrationTests.cs
2 0 Integration/PossessedDarkSoulIntegrationTests.cs
3 0 Integration/PriorityWindowIntegrationTests.cs
0 5 Integration/RemainOnFieldIntegrationTests.cs
0 1 Integration/RitualIntegrationTests.cs
22 2 Integration/SharedGateSmokeTests.cs
5 2 Integration/SharedLuaSupportTests.cs
2 0 Integration/SpecialWinIntegrationTests.cs
6 1 Integration/SpellTargetNegationIntegrationTests.cs
6 0 Integration/SpellTrapRestrictionIntegrationTests.cs
15 2 Integration/SummonLockIntegrationTests.cs
4 3 Integration/SummonProcedureIntegrationTests.cs
2 0 Integration/TokenIntegrationTests.cs
```

## NSubstitute: tệp test -> interface bị thay thế (số lần Substitute.For)
```
      1 Integration/ActionMenuModelTests.cs|IDuelCommand
      5 Integration/ActionMenuModelTests.cs|IDuelSimulator
      2 Integration/AiActionGroupingTests.cs|IScriptLibraryFetcher
      4 Integration/BattleMechanicsIntegrationTests.cs|IActivatableEffect
      1 Integration/BattleMechanicsIntegrationTests.cs|ICardCatalog
      1 Integration/BattleMechanicsIntegrationTests.cs|IEffectProvider
      1 Integration/BattlePositionIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/CardPoolAcceptanceTests.cs|IScriptLibraryFetcher
      1 Integration/ChainEventHandlerIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/ContinuousEventIntegrationTests.cs|IScriptLibraryFetcher
      3 Integration/ControlIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/CountLimitIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/CounterCardIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/DelayedPhaseIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/DuelEngineFlowTests.cs|ICardCatalog
      2 Integration/DuelEngineFlowTests.cs|IDuelCommand
      1 Integration/DuelEngineFlowTests.cs|IEffectProvider
      2 Integration/DuelRuleFlowTests.cs|ICardCatalog
      1 Integration/DuelRuleFlowTests.cs|IDuelCommand
      2 Integration/DuelRuleFlowTests.cs|IEffectProvider
      1 Integration/DuelRuleFlowTests.cs|IScriptRuntime
      1 Integration/DuelRuleFlowTests.cs|IScriptRuntimeFactory
      1 Integration/FieldAdjustmentIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/FlagEffectIntegrationTests.cs|IScriptLibraryFetcher
      2 Integration/FusionIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/Integration_Regression_Tests.cs|ICardCatalog
      1 Integration/Integration_Regression_Tests.cs|IDuelCommand
      1 Integration/Integration_Regression_Tests.cs|IDuelSimulator
      1 Integration/Integration_Regression_Tests.cs|IDuelStateView
      1 Integration/LingeringEffectIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/LinkedControlIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/MissingApiIntegrationTests.cs|IScriptLibraryFetcher
      2 Integration/NegationLockIntegrationTests.cs|IScriptLibraryFetcher
      3 Integration/OnlineAiBehaviorTests.cs|IDeckValidator
      6 Integration/OnlineAiBehaviorTests.cs|IDuelCommand
      2 Integration/OnlineAiBehaviorTests.cs|IDuelEngine
      7 Integration/OnlineAiBehaviorTests.cs|IDuelEngineFactory
      6 Integration/OnlineAiBehaviorTests.cs|IDuelSimulator
      1 Integration/OnlineAiBehaviorTests.cs|IDuelStateView
      1 Integration/OnlineAiBehaviorTests.cs|IRandom
      1 Integration/PersistenceReplayTests.cs|ICardCatalog
      1 Integration/PersistenceReplayTests.cs|IDeckValidator
      1 Integration/PersistenceReplayTests.cs|IEffectProvider
      1 Integration/PlayerEffectIntegrationTests.cs|IScriptLibraryFetcher
      2 Integration/PositionEffectIntegrationTests.cs|IScriptLibraryFetcher
      1 Integration/PriorityWindowIntegrationTests.cs|IActivatableEffect
      1 Integration/PriorityWindowIntegrationTests.cs|ICardCatalog
      1 Integration/PriorityWindowIntegrationTests.cs|IEffectProvider
      1 Integration/RitualIntegrationTests.cs|IScriptLibraryFetcher
     24 Integration/SharedGateSmokeTests.cs|IScriptLibraryFetcher
      7 Integration/SharedLuaSupportTests.cs|IScriptLibraryFetcher
      1 Integration/SummonProcedureIntegrationTests.cs|IScriptLibraryFetcher
      2 TV1/DuelEngineFactoryTests.cs|ICardCatalog
      2 TV1/DuelEngineFactoryTests.cs|IDeckValidator
      1 TV1/DuelEngineFactoryTests.cs|IEffectProvider
      1 TV2/AiControllerTests.cs|IAIStrategy
      1 TV2/AiControllerTests.cs|IDuelCommand
      1 TV2/AiControllerTests.cs|IDuelSimulator
      1 TV2/AiDecisionTests.cs|IActionHeuristic
      1 TV2/AiDecisionTests.cs|IDuelCommand
      1 TV2/AiDecisionTests.cs|IDuelStateView
      2 TV2/AiHeuristicTests.cs|IDuelCommand
      2 TV2/TV2_Cards_AI_Online_Tests.cs|ICardCatalog
      1 TV2/TV2_Cards_AI_Online_Tests.cs|IDuelStateView
```

## Nhãn REG/BUG (tệp tests/GoatDuel.Tests/Integration/Integration_Regression_Tests.cs; lớp RegressionTests)
- dòng 2:// TC-ID: INT-01..INT-08  |  REG-01..REG-03
- dòng 8://   REG-01..REG-03 — Regression: LP clamp, Chain LIFO, RoomCode parse
- dòng 316:// REG-01..REG-03 — Regression Tests (từ Bug Log)
- dòng 321:/// Bug Log: BUG-001 (LP âm không clamp), BUG-002 (Chain không LIFO), BUG-003 (RoomCode nhận ký tự cấm).
- dòng 325:    // REG-01 — BUG-001: LP âm phải clamp về 0, không ném exception
- dòng 335:            "BUG-001: LP âm phải clamp về 0 để WinCondition phát hiện đúng IsZero = true");
- dòng 339:    // REG-02 — BUG-002: Chain.PopLast phải trả mắt xích cuối (LIFO), không phải đầu tiên
- dòng 356:            "BUG-002: Chain phải resolve LIFO — mắt xích cuối thêm vào phải resolve trước");
- dòng 359:    // REG-03 — BUG-003: RoomCode không được nhận ký tự '0', '1', 'O', 'I' (dễ nhầm khi đọc)
- dòng 373:            $"BUG-003: ký tự '{code[2]}' phải bị cấm để tránh nhầm mã phòng khi đọc");
- dòng 393:| REG-01    | TV1       | Regression  | BUG-001: LP âm clamp về 0                   | LifePoints(-1)               | Value=0, IsZero=true             | WinConditio
- dòng 394:| REG-02    | TV1       | Regression  | BUG-002: Chain PopLast = LIFO               | 2 mắt xích thêm vào          | Trả mắt xích thứ 2               | Go
- dòng 395:| REG-03    | TV2       | Regression  | BUG-003: RoomCode cấm '0','1','O','I'       | code có ký tự cấm            | ProtocolException                | Online

Phương thức test mang nhãn: Regression_LifePoints_NegativeValueClampsToZero_NotNegative (dòng 328, REG-01/BUG-001); Regression_Chain_PopLast_ReturnsLastAdded_NotFirstAdded (dòng 342, REG-02/BUG-002); Regression_RoomCode_ForbidsAmbiguousCharacters (Theory, dòng 366, REG-03/BUG-003). Chỉ tệp này chứa nhãn REG/BUG trong test (grep toàn thư mục).

## Test phụ thuộc symlink (môi trường)
File.CreateSymbolicLink / Directory.CreateSymbolicLink: Integration/SummonProcedureIntegrationTests.cs:37-38 (hàm khởi tạo), Integration/NegationLockIntegrationTests.cs:43 (UnbanForTest). Cần đặc quyền tạo symlink trên Windows (Developer Mode hoặc quyền admin).
