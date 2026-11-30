# Level 22 Final Closeout Resume Report

Date: 2026-11-30

Status: **COMPLETE**

Prompt: [2026-11-30-level22-final-closeout-resume-prompt.md](../Prompts/2026-11-30-level22-final-closeout-resume-prompt.md)

Prior records, retained unchanged:

- [Blocked Level 22 closeout report](./2026-11-30-level22-final-closeout-report.md)
- [Level 16 presentation reconciliation report](./2026-11-30-level16-presentation-test-reconciliation-report.md)

## Blocker resolution

The former Level 16 presentation-test failure was reconciled as test-only
interference through mutable process-global projection state
(`Projection.K` / `Projection.ZOffset`). The actual-production presentation
test classes for Levels 16, 19, and 22 now use the existing non-parallel xUnit
collection `Level 2 tests`. No production source, Level 16 calibration,
assertion, or behavioral oracle changed. No Level 22 gameplay or presentation
production source was changed during this resumed closeout. The Level 16
presentation oracle remains valid; the transient full-suite failure was not
a production regression.

## Manual acceptance

**LEVEL 22 MANUAL ACCEPTANCE — PASS.**

Neal's manual acceptance remains valid. Level 22 gameplay and presentation,
enemy composition, two-Flipper Tanker cargo, Spikers, Pulsars, Fuseballs, and
wave completion/playability are accepted. No remaining Level 22 blocker is
reported. No further manual Level 22 test was requested or performed solely
because the closeout was interrupted by test-state interference.

## Accepted Level 22 configuration

### Identity and presentation

- Displayed level 22; effective gameplay parameter `$16` (decimal 22).
- Canonical Shape 6 / Level 6; ROM shape row 5; Board 5; palette cycle 1.
- Shape 6 presentation is shared by every level using Shape 6. Level 22 has no
  level-specific presentation calibration.

### Wave and actors

- Ordinary supply: 25; physical enemy envelope: 7.
- Flippers 0-4; Tankers 1-2; Spikers 1-2; Pulsars 1-3; Fuseballs 1-1.
- Composition remains mixed fixed/variable under the accepted selector
  semantics.
- Starting Spikes use raw `$D4`, translated to approximately 28.571428 host
  units.
- Flipper movement program `$0B` is `EightAdvanceTurn`; raw Flipper/Tanker
  speed `$94` uses the accepted 3.375 host translation.
- Spikers use raw speed `$D8` and the accepted shared Spiker lifecycle.
- Pulsars use threshold `$A0`, pulse beat `$04`, flip rate `$14`, and have
  medium/default firing disabled.
- Ordinary Fuseballs use movement flag `$40` and probability `$C0`, with the
  accepted shared Fuseball lifecycle. They are separate from Tanker cargo.

### Tanker cargo and firing

The controlling ROM-backed result is
`tanker_load = [$01,$01,$01,$01]`: a Level 22 Tanker carries two Flippers.
Reusable cargo-group semantics are `$01` -> two Flippers, `$02` -> two
Pulsars, and `$03` -> two Fuseballs (ROM Fuzzballs). One Tanker produces a
homogeneous pair through this path. This does not claim which later levels
select `$02` or `$03`, and does not claim mixed cargo.

Accepted medium/default firing configuration: raw holdoff `$14` translates to
20 host ticks; last-slot raw `$02` yields three active enemy-shot slots; raw
shot speed `$C0` translates to +3 depth units per tick. These host values are
project translations, not literal ROM numeric equivalence.

### Progression boundary

Natural progression is:

`Level 21 -> ExitZoom -> Level 22 Approach -> Level 22 Playing`

Level 22 is terminal accepted production. The durable checkpoint records
accepted production Levels 1-22, no current candidate, terminal Level 22, and
Level 23+ unsupported. Earlier Level 21 terminal wording in the durable
development notes and behavior specification was replaced with this boundary.
No Level 23 acceptance is inferred.

## Fresh final validation

All required gates completed from the reconciled worktree with zero failures:

| Gate | Result |
|---|---|
| Focused Level 22 closeout gate | **PASS — 319/319** |
| Level 16 presentation tests | **PASS — 17/17** |
| Actual-production repeated-shape output tests | **PASS — 8/8** |
| Frozen Levels 1-21 accepted-contract coverage | **PASS — 944/944** |
| Levels 1-16 campaign profile exact | **PASS — 5/5** |
| Level 17-origin recording exact | **PASS — 2,609/2,609 frames, `RecordingCompleted`; final Level 18 (`PlayerDying`), score 8,175, lives 8** |
| Full Debug solution suite with bounded hang timeout | **PASS — 2,146/2,146** |
| Fresh non-incremental Release solution build | **PASS — 0 warnings, 0 errors** |
| Full Release suite with bounded hang timeout | **PASS — 2,146/2,146** |
| `git diff --check` | **PASS** |

The accepted campaign profile and Level 17-origin recording were checked, not
regenerated.

## Staging, commit, and push

The reviewed production closeout staged only the Level 22 production and tests,
required progression/presentation metadata, Level 16/19/22 test-isolation
correction, durable documentation, `Copilot.txt`, and related legitimate
AI-Logs prompts/reports. Protected and unrelated local material was excluded.

- Production closeout commit: `b714723b04fa3a93f78db50c86219206922df14e`
- Message: `Complete accepted Level 22 production`
- Branch: `master`
- Push: **PASS** — pushed normally to configured `origin/master`; no force push.

The required resume report is recorded in a separate report-artifact commit
after the production commit so it can include the actual production commit SHA.

## Independent GitHub verification

GitHub independently confirmed the production commit SHA and message and
showed it in `master` history. Remote files fetched from `master` confirmed:

- Level 22 production source and `Level22ProductionTests.cs` exist.
- `Level22WaveSelection.TankerCargoType` is `$01`; the production test checks
  the two-Flipper cargo count, and `Tanker.cs` defines
  `CarriedFlipperCount = 2`.
- Level 22 ordinary Fuseball support and its movement settings are present.
- Level 16, 19, and 22 actual-production presentation test classes use the
  shared non-parallel collection.
- Durable development notes record accepted production Levels 1-22, terminal
  Level 22, and Level 23+ unsupported; the behavior specification records the
  accepted Level 22 behavior, cargo semantics, and Shape 6 reuse.

The final report-artifact push and report file were also verified before
completion.

## Final repository state

The `master` branch contains the production closeout and this report. Tracked
worktree changes are **none**. The pre-existing untracked
`Reference/arcade/MBUCOD.V05.txt` remains untouched and excluded from staging.

Level 22 is accepted terminal production; Level 23+ remains unsupported.
