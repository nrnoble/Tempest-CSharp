# Tempest Level 23 Final Closeout Report

Date: 2026-11-30

Status: **CLOSED — MANUAL ACCEPTANCE AND REQUIRED AUTOMATED VALIDATION PASS**

## Scope and authority

Closed the manually accepted Level 23 production milestone using the
[fresh Level 23 investigation report](2026-11-30-fresh-level23-rom-configuration-investigation-report.md)
and
[bounded implementation report](2026-11-30-bounded-level23-implementation-report.md).
The implementation report was treated as immediate production authority; the
investigation report remains provenance for ROM selections and unresolved
evidence. No Level 23 implementation or investigation was reopened, and no
accepted gameplay was changed during closeout.

## Manual acceptance

Neal reports: “Passes all manual tests.”

**LEVEL 23 MANUAL ACCEPTANCE — PASS**

The accepted scope includes Level 23 gameplay and presentation; natural
Level 22 -> 23 progression; enemy composition; Tanker/two-Flipper cargo;
Spikers/Spikes; Pulsars; ordinary Fuseball behavior; firing, playability, and
completion. No remaining Level 23 blocker is reported. This acceptance does
not include Level 24.

## Accepted Level 23 configuration

- **Identity/presentation:** displayed Level 23, effective parameter level
  `$17`, canonical Shape 7 / Level 7, ROM shape row 6, Board 6, palette cycle
  1. No Level-23-specific tube calibration exists. Canonical Shape 7
  presentation is shared by all levels using Shape 7.
- **Wave:** ordinary original supply 26; physical enemy envelope 7. Bounds:
  Flipper 0-4, Tanker 1-1, Spiker 1-2, Pulsar 2-2, Fuseball 1-1. Ordinary
  Flippers are excluded at minimum zero; table value `$24` does not enable
  ordinary Flipper admission. Composition remains mixed fixed/variable under
  accepted selector semantics.
- **Tanker cargo:** `tanker_load = [$01,$01,$01,$01]`, meaning two Flippers.
  No Pulsar cargo, Fuseball cargo, or mixed cargo. Cargo Flippers use accepted
  Tanker cargo behavior, not dormant ordinary-Flipper admission.
- **Starting Spikes:** raw `$D0` -> accepted host translation 57.142857.
- **Flipper/Tanker movement:** ordinary Flipper table value `$24`; ordinary
  Flippers remain ineligible. Level 23 raw Flipper/Tanker speed `$9D` has ROM
  magnitude 3.09375 and uses the accepted 3.09375 host-speed translation.
- **Spikers:** minimum 1, maximum 2, raw speed `$D0`, accepted 1.5 host
  translation, using shared fundamental behavior. No Level-23-specific
  lifecycle was introduced.
- **Pulsars:** minimum 2, maximum 2, threshold `$A0`, pulse beat `$04`, flip
  rate `$14`; medium/default firing disabled under the accepted shared policy.
- **Fuseball:** ordinary minimum/maximum 1-1, movement flag `$00`, movement
  probability `$C0`, using the accepted shared lifecycle. Exact raw-flag
  semantics remain unresolved and are not promoted to a new behavior claim.
- **Firing:** medium/default holdoff raw `$14` -> 20-tick translation;
  capacity raw `$02` -> 3 active enemy-shot slots; shot speed raw `$C0` ->
  accepted +3 host translation. Pulsar firing is disabled; other eligible
  actors use accepted shared firing policy.

These host values are project translations, not claims of literal ROM/host
numeric equivalence.

## Frozen Level 22 discrepancy and boundary rule

**FROZEN EARLIER-LEVEL EVIDENCE DISCREPANCY — NOT IN CURRENT SCOPE.** The
fresh Level 23 investigation records that its table interpretation suggests
different raw Level 22 Flipper/Tanker and Spiker speed inputs than the accepted
Level 22 closeout. The discrepancy remains in that investigation report as
provenance; no Level 22 source, speed, configuration, or accepted behavior was
reopened or changed. The only Level 22 test changes are the immediate
terminal/next-level assertions required to advance the campaign boundary.
Level 22 remains manually accepted.

Added the requested narrow campaign-boundary rule to
`.github/copilot-instructions.md`: implementing Level N implicitly authorizes
only the immediately preceding terminal/unsupported-next-level assertions
needed to advance from N-1 to N; it does not authorize changing N-1 gameplay,
presentation, configuration, or other accepted behavior. Existing frozen-level
policy was not duplicated.

## Durable checkpoint

The development checkpoint now records accepted production Levels 1-23,
Level 23 terminal, no current candidate, and Level 24+ unsupported. The
behavior specification records the same accepted Level 23 boundary and
configuration. Level 24 was not inferred or accepted.

## Validation

- Focused Level 23 configuration, actor, cargo, firing, startup, natural
  progression, and terminal-boundary tests: **PASS, 7/7**.
- All supported repeated-shape actual-production presentation pairs,
  including Level 7/23: **PASS, 7/7**.
- Accepted Levels 1-16 campaign profile/checkpoint test group:
  **PASS, 5/5**. No profile was regenerated.
- Protected Level 17-origin recording:
  **PASS — 2,609/2,609 frames, `RecordingCompleted`; final Level 18
  (`PlayerDying`), score 8,175, lives 8.** Recording was not modified.
- Full solution suite, including frozen Levels 1-22 accepted-contract coverage:
  **PASS, 2,154/2,154**.
- Fresh non-incremental Release solution build: **PASS, 0 warnings, 0 errors**.
- `git diff --check` and staged-diff check: **PASS**.
- No interactive game was launched. No profile or gameplay recording was
  regenerated or modified.

## Staging, commit, push, and GitHub verification

The production closeout commit staged only the following 23 paths:

```text
.github/copilot-instructions.md
TEMPEST-BEHAVIOR-SPEC.md
TEMPEST-DEVELOPMENT-NOTES.md
src/Tempest.Game/Levels/Level23WaveSelection.cs
src/Tempest.Game/Levels/LevelConfiguration.cs
src/Tempest.Game/Levels/LevelProgression.cs
src/Tempest.Game/Levels/RomPresentationMetadata.cs
src/Tempest.Game/Rendering/AtariPresentationAdapter.cs
src/Tempest.Game/TempestGame.cs
tests/Tempest.Game.Tests/DebugControllerTests.cs
tests/Tempest.Game.Tests/DirectLevelStartupTests.cs
tests/Tempest.Game.Tests/GameplayRecordingTests.cs
tests/Tempest.Game.Tests/InputDiagnosticTests.cs
tests/Tempest.Game.Tests/Level12ProductionTests.cs
tests/Tempest.Game.Tests/Level13ProductionTests.cs
tests/Tempest.Game.Tests/Level15TubeCandidateTests.cs
tests/Tempest.Game.Tests/Level20ProductionTests.cs
tests/Tempest.Game.Tests/Level21ProductionTests.cs
tests/Tempest.Game.Tests/Level22ProductionTests.cs
tests/Tempest.Game.Tests/Level23ProductionTests.cs
tests/Tempest.Game.Tests/LevelConfigurationTests.cs
tests/Tempest.Game.Tests/RomPresentationMetadataTests.cs
tests/Tempest.Game.Tests/StartLevelTests.cs
```

Commit: `b73e5f54c7a013577654d1323b0d2f61332909f6`

Message: `Complete accepted Level 23 production`

Push: **PASS** — pushed to `origin/master`; no force push.

Independent GitHub verification:

- Immediately after the production push, the `master` branch pointed to
  `b73e5f54c7a013577654d1323b0d2f61332909f6`.
- GitHub returned that exact SHA and commit message.
- Remote `Level23WaveSelection.cs` and `Level23ProductionTests.cs` exist at
  `refs/heads/master`. The test verifies canonical Level 7 definition reuse,
  the two-Flipper Tanker cargo count, and ordinary Fuseball selection.
- Remote `TEMPEST-DEVELOPMENT-NOTES.md` records accepted Levels 1-23, Level 23
  terminal, and Level 24+ unsupported, along with manual acceptance and Shape
  7 reuse.
- Remote `.github/copilot-instructions.md` contains the terminal-boundary
  assertion rule.

All legitimate current Level 23 prompts/reports and `AI-Logs/Copilot.txt` are
included in the closeout's AI-Log follow-up. Its staged paths are:

```text
AI-Logs/Copilot.txt
AI-Logs/Prompts/2026-11-30-bounded-level23-implementation-prompt.md
AI-Logs/Prompts/2026-11-30-fresh-level23-rom-configuration-investigation-prompt.md
AI-Logs/Prompts/2026-11-30-level23-final-closeout-prompt.md
AI-Logs/Reports/2026-11-30-bounded-level23-implementation-report.md
AI-Logs/Reports/2026-11-30-fresh-level23-rom-configuration-investigation-report.md
AI-Logs/Reports/2026-11-30-level23-final-closeout-report.md
```

Unrelated untracked `Reference/arcade/MBUCOD.V05.txt` was not opened, altered,
staged, or committed.
No screenshots, recordings, videos, ROM assets, or private scratchpads were
staged.

## Final state

Levels 1-23 are accepted production. Level 23 is terminal. Level 24+ remains
unsupported. Canonical Shape 7 reuse, two-Flipper Tanker cargo, ordinary
Fuseball support, and frozen Level 22 acceptance remain intact. After the
AI-Log follow-up commit/push, the tracked worktree and index are clean; only
the unrelated protected untracked `Reference/arcade/MBUCOD.V05.txt` remains.
