# Tempest Level 22 Final Closeout Report

Date: 2026-11-30

Prompt:
- `AI-Logs/Prompts/2026-11-30-level22-final-closeout-prompt.md`

Status: **BLOCKED — full solution presentation regression**

## Scope and manual acceptance

The user reports **LEVEL 22 MANUAL ACCEPTANCE — PASS**. Neal accepts Level 22
gameplay and presentation for production. Enemy behavior, Tanker cargo,
Spikers, Pulsars, Fuseballs, and wave completion/playability are accepted; no
Level 22 blocker is reported. No gameplay or investigation was reopened.

## Accepted Level 22 configuration

- Displayed level 22; effective parameter level `$16` / 22; canonical Shape 6 /
  Level 6; ROM shape row 5; Board 5; cycle-1 palette.
- Shape 6 presentation is shared across levels using Shape 6. No Level-22-
  specific presentation calibration exists.
- Ordinary supply 25; physical enemy envelope 7; Flippers 0-4, Tankers 1-2,
  Spikers 1-2, Pulsars 1-3, Fuseballs 1-1. Composition is mixed
  fixed/variable under the accepted selector semantics.
- Tanker cargo: two Flippers. Investigation 2 is controlling:
  `tanker_load = [$01,$01,$01,$01]`. The earlier
  `[$01,$01,$03,$03]` result is rejected as a wrong table-range interpretation.
- Permanent ROM-backed cargo-group semantics: `$01` -> two Flippers, `$02` ->
  two Pulsars, `$03` -> two Fuseballs. One Tanker selects one group and creates
  a homogeneous pair. No later-level group selections are claimed. Level 22
  ordinary Fuseballs are distinct from Tanker cargo.
- Starting Spikes raw `$D4`; accepted host translation approximately 28.571428.
- Flipper program `$0B` / EightAdvanceTurn; raw Flipper/Tanker speed `$94`,
  accepted host translation 3.375.
- Spikers 1-2, raw speed `$D8`, accepted shared Spiker lifecycle.
- Pulsars 1-3; threshold `$A0`, pulse beat `$04`, flip rate `$14`;
  medium/default Pulsar firing disabled.
- Fuseballs 1-1; movement flag `$40`, probability `$C0`, accepted shared
  Fuseball lifecycle.
- Medium/default firing uses raw holdoff `$14` translated to 20 ticks; raw
  last slot `$02` resolves to three active shots; raw shot speed `$C0` uses the
  accepted +3 depth-units/tick host translation. These host values are project
  translations, not literal ROM numeric equivalence.
- Intended natural boundary: Level 21 -> ExitZoom -> Level 22 Approach ->
  Level 22 Playing. Level 22 terminal; Level 23+ unsupported.

## Worktree baseline and changes

- Starting branch: `master`; starting HEAD: `fe55b22be5558b7c91785703c8f9e42ca147f955`; upstream: `origin/master`.
- The worktree already contained the uncommitted Level 22 production changes,
  related tests, and four untracked Level 22 prompt/report pairs. An unrelated
  untracked `Reference/arcade/MBUCOD.V05.txt` was preserved and not inspected or
  staged.
- No gameplay source, tests, durable checkpoint, or behavior documentation
  were changed during this blocked closeout. Only this paired prompt/report
  was added.

## Validation

PASS:

- Focused Level 22, progression/approach, boundary, configuration, actor,
  Fuseball, campaign-profile, and related regression filter: 226 passed,
  0 failed.
- Level-named contract filter: 943 passed, 0 failed.
- Accepted Level 17-origin recording, `TEMP\GameplayRecordings\lvl-17-test.json`:
  2,609/2,609 frames, `RecordingCompleted`; final Level 18 (`PlayerDying`),
  score 8,175, lives 8.

FAIL — full solution suite:

- Command: `dotnet test TempestCSharp.slnx --no-restore --verbosity minimal`
- Result: 2,144 passed, 1 failed.
- Failure: `Tempest.Game.Tests.Level16AtariPresentationTests.DepthYGainChangesOnlyLevelSixteenDepthDependentModelYProjection`
- Location: `tests/Tempest.Game.Tests/Level16AtariPresentationTests.cs:315`
- Expected `<363.63635, 502.5>`; actual `<95.2381, 1259.0477>`.

The required stop condition applies. The failure was not investigated or
patched, and no further validation was run after it. The Level 22-specific
manual acceptance reported by Neal remains recorded above, but this closeout
cannot promote the supported-production checkpoint while the required full
suite fails.

## Blocked closeout items

Not completed because the failing presentation test stops the closeout:

- Durable checkpoint and behavior-document updates.
- Fresh non-incremental Release build and `git diff --check`.
- Staging and staged-diff review.
- Commit, push, and independent GitHub verification.
- Final clean-worktree verification.

No files were staged; no commit or push was attempted. The pre-existing
uncommitted Level 22 candidate and unrelated local reference remain preserved.

## Next action

Neal must decide how to address or reconcile the Level 16 presentation test
failure before restarting the Level 22 closeout. Do not change production
behavior as part of this blocked report.
