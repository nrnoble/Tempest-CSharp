# Tempest Level 24 Final Closeout Report

Date: 2026-11-30
Slug: level24-final-closeout

Status: **CLOSED — MANUAL ACCEPTANCE AND REQUIRED AUTOMATED VALIDATION PASS**

## Scope and authority

Closed manually accepted Level 24 using the
[bounded implementation report](2026-11-30-bounded-level24-implementation-report.md)
as immediate production authority and the
[fresh ROM/configuration investigation report](2026-11-30-fresh-level24-rom-configuration-investigation-report.md)
for provenance and explicit uncertainties. Level 24 investigation and
implementation were not reopened. No gameplay or presentation source was
patched during closeout.

## Manual acceptance

Neal reports Level 24 passes manual testing, no regressions, no new bugs, and
visible playback of `lvl1-16.json` works as expected.

**LEVEL 24 MANUAL ACCEPTANCE — PASS**

The accepted scope includes Level 24 gameplay and presentation; natural
Level 23 -> 24 progression; enemy composition; Tanker/two-Flipper cargo;
Spiker, Pulsar, and Fuseball behavior; firing, playability, and completion.
No remaining Level 24 blocker is reported. This acceptance does not include
Level 25.

## Accepted Level 24 configuration

- **Identity/presentation:** displayed Level 24, effective parameter level
  `$18`, canonical Shape 8 / Level 8, ROM shape row 7, Board 7, palette cycle
  1. No Level-24-specific tube calibration exists. Canonical Shape 8
  presentation remains shared by every displayed level using Shape 8.
- **Wave:** ordinary original supply 27; physical enemy envelope 7. Bounds:
  Flipper 0-5, Tanker 1-1, Spiker 1-2, Pulsar 2-2, Fuseball 1-1. Ordinary
  Flippers are excluded while minimum is zero. Composition remains mixed
  fixed/variable under accepted selector semantics.
- **Tanker cargo:** `tanker_load = [$01,$01,$01,$01]`, meaning a homogeneous
  pair of two Flippers. No Pulsar, Fuseball, or mixed cargo. Cargo Flippers use
  accepted Tanker cargo behavior.
- **Starting Spikes:** raw `$C8` -> accepted host translation approximately
  71.42857.
- **Flipper/Tanker movement:** ordinary movement selector `$19`; ordinary
  Flippers remain excluded at minimum zero. Raw speed `$9A` has ROM magnitude
  3.1875 and uses the accepted 3.1875 host-speed translation.
- **Spikers:** minimum 1, maximum 2, raw speed `$D0`, accepted host translation
  1.5, and the shared fundamental lifecycle. No Level-24-specific Spiker
  behavior.
- **Pulsars:** minimum/maximum 2-2, threshold `$A0`, pulse beat `$04`, flip
  rate `$28`, ROM common speed magnitude 1.375, and medium/default firing
  disabled. Preserve the accepted shared project movement translation.
- **Fuseball:** minimum/maximum 1-1; movement flag `$40`, probability `$C0`,
  and accepted shared Fuseball behavior. Exact observable mapping of those
  raw values remains a non-blocking project-translation uncertainty; no new
  behavior claim is made.
- **Firing:** medium/default holdoff raw `$14` -> 20-tick project translation;
  capacity raw `$02` -> 3 simultaneous enemy-shot slots; shot speed raw `$C0`
  -> accepted +3 host translation. Pulsar firing is disabled; other eligible
  actors use accepted shared firing policy.

These host-space values are accepted project translations, not claims of
literal ROM/host numeric equivalence.

## Progression, terminal boundary, and frozen discrepancy

Natural progression is:

```text
Level 23
-> ExitZoom
-> Level 24 Approach
-> Level 24 Playing
```

Level 24 is terminal accepted production. The established terminal-boundary
advancement rule remains in force. Level 25 and later remain unsupported.

**FROZEN EARLIER-LEVEL EVIDENCE DISCREPANCY — NOT IN CURRENT SCOPE.** Level 22
was not reopened. The independently derived Level 24 `$9A` row provenance
remains in the Level 24 investigation report; it does not change accepted
Level 22 behavior, configuration, or speed values. Level 22 source/configuration
were unchanged. Its necessary terminal/next-level test assertions only advance
the production boundary.

## Durable checkpoint

The development checkpoint now records accepted production Levels 1-24,
Level 24 terminal, no current candidate, and Level 25+ unsupported. The
behavior specification records Level 24 manual acceptance and configuration,
canonical Shape 8 reuse, two-Flipper Tanker cargo, ordinary Fuseball support,
project translations, visible Levels 1-16 playback acceptance, and the
terminal boundary.

## Validation

- Focused Level 24 configuration/integration, natural progression and
  unsupported Level 25, composition/cargo, accepted actor integration,
  frozen Level 22/23 boundary coverage, and repeated-shape actual-production
  rendering: **PASS, 28/28**. All supported repeated pairs ran, including
  Level 8 / Level 24.
- Levels 1-16 campaign profile/checkpoint tests:
  **PASS, 5/5**. No profile was regenerated.
- Protected Level 17-origin recording, read-only headless playback:
  **PASS, 2,609/2,609 frames**, `RecordingCompleted`; starts at Level 17 and
  ends at Level 18 (`PlayerDying`), score 8,175, lives 8. The recording was
  not modified.
- Full solution suite, including frozen Levels 1-23 accepted-contract
  coverage: **PASS, 2,163/2,163**.
- Fresh non-incremental Release solution build: **PASS, 0 warnings, 0 errors**.
- `git diff --check` and staged-diff check: **PASS**.
- No gameplay patching, profile regeneration, or interactive game launch
  occurred.

## Staging, commit, push, and GitHub verification

The production closeout commit staged only these 29 authorized paths:

```text
AI-Logs/Copilot.txt
AI-Logs/Prompts/2026-11-30-bounded-level24-implementation-prompt.md
AI-Logs/Prompts/2026-11-30-fresh-level24-rom-configuration-investigation-prompt.md
AI-Logs/Prompts/2026-11-30-level24-final-closeout-prompt.md
AI-Logs/Reports/2026-11-30-bounded-level24-implementation-report.md
AI-Logs/Reports/2026-11-30-fresh-level24-rom-configuration-investigation-report.md
TEMPEST-BEHAVIOR-SPEC.md
TEMPEST-DEVELOPMENT-NOTES.md
src/Tempest.Game/Levels/Level24WaveSelection.cs
src/Tempest.Game/Levels/LevelConfiguration.cs
src/Tempest.Game/Levels/LevelProgression.cs
src/Tempest.Game/Levels/RomPresentationMetadata.cs
src/Tempest.Game/Rendering/AtariPresentationAdapter.cs
src/Tempest.Game/Rendering/VectorRenderer.cs
src/Tempest.Game/TempestGame.cs
tests/Tempest.Game.Tests/Level24ProductionTests.cs
tests/Tempest.Game.Tests/DebugControllerTests.cs
tests/Tempest.Game.Tests/DirectLevelStartupTests.cs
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

Commit: `26858a3fbda792b33a7fb9c8b4c5ee804dc60aa5`

Message: `Complete accepted Level 24 production`

Push: **PASS** — pushed to `origin/master`; no force push.

Independent GitHub verification:

- Immediately after the production push, GitHub's `master` tip matched the
  exact production commit SHA and message. The production commit remains in
  `master` history after this report-only follow-up.
- GitHub returns the Level 24 production source and test files at `master`.
- Remote `Level24ProductionTests` verifies Shape 8 / Level 8 definition reuse,
  cycle-1 palette, Level 24 natural progression/terminal behavior, Tanker
  cargo count of two Flippers, and one ordinary Fuseball.
- Remote `Level24WaveSelection` contains the Level 24 bounds, cargo type
  `$01`, Fuseball selector support, and accepted raw values.
- Remote `LevelConfiguration.Level24Production` selects
  `Level8Production.Definition`, has no per-Level-24 calibration, and uses
  the Level 24 production policy.
- Remote `TEMPEST-DEVELOPMENT-NOTES.md` records accepted Levels 1-24, Level 24
  terminal, and Level 25+ unsupported.

The closeout report is recorded in a separate AI-log follow-up commit so it
can include the production commit and independent verification outcomes.

## Final state

Levels 1-24 are accepted production. Level 24 is terminal; Level 25+ remains
unsupported. Canonical Shape 8 reuse, two-Flipper Tanker cargo, ordinary
Fuseball support, and the frozen Level 22 accepted state remain intact.
`Reference/arcade/MBUCOD.V05.txt` remains untouched and unstaged. Protected
recordings, screenshots/videos, ROM/reference assets, and private scratchpads
were not staged.
