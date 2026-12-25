# Promote 20 Hz production default

## Status and scope

**PASS — implementation and focused automated validation.** Neal's manual
acceptance of the implementation remains pending. The 20 Hz selection is a
manually accepted provisional PROJECT TRANSLATION, not a measured or
ROM-verified arcade cadence. No further MAME or ROM research was performed.

Starting state: `master`, HEAD
`1dd21014e189a25c1fb04a82ac60eff900ba97ea`, upstream `origin/master`,
empty index, and substantial pre-existing tracked and untracked work.
Existing modifications to Program, tests, and durable documentation were
preserved. Levels 1-99 are supported, 99 is terminal, and 100+ unsupported;
the explicitly authorized shared cadence change applies across that range.

## Changes and evidence

- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`: the existing shared
  scheduler default is 20 Hz; fixed-point scheduling and the shared governor
  were not changed. Its effective rate is quantized.
- `src/Tempest.Game/Program.cs`: help states the new default, and built-in
  Level 1 playback receives an explicitly supplied cadence override.
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`: new recordings always
  persist their cadence. Older version 1/2 recordings without cadence retain
  the previous runtime interpretation, 27.34375 Hz; explicitly recorded
  values remain authoritative. The existing pre-task file-playback override
  handling was preserved.
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs`,
  `GameplayRecordingTests.cs`, `DebugControllerTests.cs`, and
  `HeadlessPlayerMilestone5Tests.cs`: focused default, override, production
  progression, recording compatibility, and pre-existing test expectations.
  The existing Level 7 fixed-seed repeat-shot test now explicitly selects its
  original 27.34375 Hz scenario instead of relying on the changing default.
- `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md`: document
  the provisional decision, evidence boundary, recording compatibility, and
  pending implementation acceptance.
- Paired prompt:
  `AI-Logs/Prompts/2026-12-16-promote-20hz-production-default-prompt.md`.

Normal and direct startup use the shared default, including all 99 direct
production levels; a production 7-to-8 transition retains it. Test Player
startup uses the same configuration default. Existing shared firing tests
exercise Tankers, Flippers, and Spikers, while existing headless telemetry
also identifies Tanker-cargo Flippers. Explicit 24 and 27.34375 Hz values
remain available. Level 200 remains a diagnostic; its recording tests passed.

## Validation

- **PASS:** 102 focused xUnit tests, including shared firing, all direct-level
  defaults, production transition, command-line overrides, recording and
  playback, headless metadata and deterministic cadence scenarios.
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore
  --filter <focused-selector> --blame-hang-timeout 2min --verbosity minimal`;
  outer timeout 240 seconds.
- An intermediate Level 7 fixed-seed test **FAIL** at the new default exposed
  its implicit old-cadence dependency: no Tanker lifetime had multiple shots
  in those two 20 Hz runs. The test's original 27.34375 Hz scenario was made
  explicit without changing its repeat-shot assertion; the final focused run
  above passed.
- **PASS:** `dotnet build TempestCSharp.slnx -c Release --no-restore
  --no-incremental --verbosity minimal`, 0 warnings, 0 errors; outer timeout
  240 seconds.
- **PASS:** Release `--help` contains the 20 Hz default.
- **PASS:** `git diff --check` (with a pre-existing line-ending warning for
  the unrelated Test Player design plan).
- The full suite, campaign recording, statistical investigation, and
  interactive game were not run, as directed. The synthetic version 1/2
  recording tests verify the prior runtime fallback; recordings lacking
  cadence metadata cannot establish their original capture-time settings.

No staging, commit, or push was performed. Pre-existing unrelated changes
and untracked assets remain. The next step is Neal's manual gameplay
acceptance, using:

```powershell
dotnet run --project src\Tempest.Game
```
