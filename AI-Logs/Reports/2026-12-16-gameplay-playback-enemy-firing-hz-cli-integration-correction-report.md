# 2026-12-16 Gameplay Playback Enemy-Firing-Hz CLI Integration Correction

## 1. Executive disposition

**AUTOMATED IMPLEMENTATION PASS; MANUAL INTERACTIVE HANDOFF PENDING.**

- Root cause: `TryParseGameplayFileCommand` scans all arguments after selecting playback or recording mode and rejects `--enemy-firing-hz` through its fail-closed unknown-option branch.
- The gameplay-file parser now delegates cadence validation to `TryParseEnemyFiringOpportunityHz` and consumes the option/value as an established global pass-through option.
- Playback startup precedence is now explicit:
  - without `--enemy-firing-hz`, recording startup metadata is preserved;
  - with `--enemy-firing-hz`, the dedicated parser result overrides recording startup metadata.
- The 20 Hz recording stores 20 Hz metadata; the 27.34375 Hz recording omits metadata and restores the existing default.
- No firing behavior, governor, scheduler, probabilities, delays, holdoffs, default cadence, Test Player, recording, RNG, or production level configuration was changed.
- No staging, commit, or push was performed.

## 2. Starting state and scope

- Branch: `master`
- HEAD: `1dd21014e189a25c1fb04a82ac60eff900ba97ea`
- Upstream: `origin/master`
- Starting tracked modifications were preserved, including `.gitignore` and existing Headless milestone test files.
- Existing unrelated untracked material was preserved.
- Required prompt: `AI-Logs/Prompts/2026-12-16-gameplay-playback-enemy-firing-hz-cli-integration-correction-prompt.md`
- The protected firing-pilot recordings were not modified.

## 3. Root-cause evidence

`TryParseGameplayFileCommand` found the complete argument collection after locating `--playback-file` or `--record-gameplay`. Its loop allowed established global presentation and startup-adjacent options, but it had no branch for `--enemy-firing-hz`, so the numeric option and value fell through to:

`Unknown gameplay file option or argument '--enemy-firing-hz'.`

The dedicated parser remains the only numeric validator. The parser now validates it once before gameplay-file pass-through scanning, and the pass-through branch consumes its following value without parsing it into separate state.

## 4. Precedence semantics

The existing recording architecture serializes non-default cadence metadata and restores 27.34375 Hz when the metadata field is omitted.

The restored design is:

1. Load the recording startup configuration.
2. If `--enemy-firing-hz` is absent, retain the recording cadence metadata.
3. If `--enemy-firing-hz` is present, the existing dedicated parser supplies the explicit finite positive cadence and `Program.cs` overrides the loaded startup configuration.

This is tested for both argument orders and for both firing-pilot files. It creates no silent conflict: explicit CLI cadence is intentionally the override.

## 5. Source changes

- `src/Tempest.Game/Debug/DebugController.cs`
  - calls `TryParseEnemyFiringOpportunityHz` during gameplay-file command validation;
  - accepts and consumes `--enemy-firing-hz <value>` in both recording and playback modes;
  - retains fail-closed rejection of unsupported options.
- `src/Tempest.Game/Program.cs`
  - preserves recording cadence metadata when the option is absent;
  - applies explicit parsed cadence when the option is present.
- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
  - adds parser composition, both argument orders, invalid cadence, duplicate, unknown option, recording mode, metadata, and startup-session integration coverage.

## 6. Focused validation

Command:

`dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj -c Debug --filter "FullyQualifiedName~DebugControllerTests|FullyQualifiedName~EnemyFiringGovernorTests|FullyQualifiedName~GameplayPlaybackSessionTests|FullyQualifiedName~GenerateAndValidateMatchedSeedOriginalPilotPlaybackPair|FullyQualifiedName~MatchedSeedOriginalPilotRunBoundaryCensoringCountsLifetimeEpisodes"`

Result:

- **PASS**
- 141 tests passed, 0 failed.

The 20 Hz matched recording replay passed:

- duration: 12,000 ticks
- final displayed level: 10
- remaining lives: 1
- outcome: Timeout
- deaths: 2

The 27.34375 Hz matched recording replay passed:

- duration: 5,795 ticks
- final displayed level: 8
- remaining lives: 0
- outcome: GameOver
- deaths: 3

## 7. Build and diff

- Release build: **PASS**, 0 warnings, 0 errors.
- `git diff --check`: **PASS**.
- Full solution suite: **NOT RUN**. The correction is a parser/startup composition change with focused and matched replay coverage, and the task did not require a full suite for this narrow defect.

## 8. Visible CLI startup validation disposition

The automated parser and startup-session tests prove the argument collection reaches the dedicated parser and the resulting cadence reaches `GameplayStartupConfiguration` and `TempestGame`.

No interactive Raylib window was launched by this session. Project rules prohibit using the interactive game as manual acceptance. Consequently, a live visible-window startup observation is explicitly still pending Neal's manual launch.

The previous diagnostic record's manual commands were not previously validated against the interactive CLI parser. This report adds the parser regression that covers those exact invocations and distinguishes the successful automated replay from the unlaunched interactive window.

## 9. Manual handoff

The parser and playback startup are mechanically verified for:

20 Hz:

```powershell
dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-20hz-original-pilot-test-player.json --enemy-firing-hz 20
```

27.34375 Hz:

```powershell
dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-27.34375hz-original-pilot-test-player.json --enemy-firing-hz 27.34375
```

Manual acceptance remains pending. Do not launch the interactive game for this report's automated closeout; use the commands above only for Neal's manual review.

## 10. Repository disposition

- Changed source: `src/Tempest.Game/Debug/DebugController.cs`
- Changed composition root: `src/Tempest.Game/Program.cs`
- Changed tests: `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- Added prompt: `AI-Logs/Prompts/2026-12-16-gameplay-playback-enemy-firing-hz-cli-integration-correction-prompt.md`
- Added this report.
- Protected recordings and unrelated tracked/untracked files were preserved.
- Nothing was staged, committed, or pushed.
