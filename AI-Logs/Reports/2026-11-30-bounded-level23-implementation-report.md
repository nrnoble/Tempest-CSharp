# Bounded Level 23 Production Implementation Report

Date: 2026-11-30

Prompt:
- `AI-Logs/Prompts/2026-11-30-bounded-level23-implementation-prompt.md`

Status: **IMPLEMENTED — AUTOMATED VALIDATION PASS; MANUAL ACCEPTANCE PENDING**

## Scope and authority

Implemented displayed Level 23 from the completed local configuration
investigation at
`AI-Logs/Reports/2026-11-30-fresh-level23-rom-configuration-investigation-report.md`.
No new ROM or fundamental actor investigation was performed. Level 23 remains
the terminal production level for this milestone; Level 24+ remains
unsupported.

Neal authorized updating only existing test assertions whose sole purpose was
enforcing the former Level 22 terminal boundary. Those test-only boundary
updates preserve Levels 1–22 gameplay and configuration expectations. No
Level 22 gameplay, presentation, configuration, or speed translation was
changed.

## Implementation

- Added the Level 23 wave selector and production configuration: ordinary
  supply 26; maximum physical-record envelope 7; ordinary Flippers excluded;
  Tanker 1, Spikers 1–2, Pulsars 2, Fuseball 1; Tanker cargo remains the
  existing two-Flipper group.
- Wired Level 23 into direct startup, Level 22→23 progression, terminal
  completion, shared actor admission/retreat/firing policies, and production
  identity accounting. Level 24+ remains rejected.
- Reused canonical Level 7 / Shape 7 geometry and cycle-1 palette. The
  repeated-shape production safeguard verified Level 7 and Level 23 output
  equivalence without a Level 23-specific presentation offset.
- Applied the investigation's Level 23 speed and actor inputs through existing
  host translations. Fuseball raw movement flag `$00` remains an explicit
  non-blocking partial translation; no new Fuseball behavior was inferred.
- Updated only stale Level 23 terminal-boundary test expectations, including
  startup, CLI recording, and presentation metadata checks. Level 24 rejection
  remains covered.

The fresh Level 23 ROM lookup exposed the already accepted Level 22 raw-speed
discrepancy. It is recorded as:

`FROZEN EARLIER-LEVEL EVIDENCE DISCREPANCY — NOT IN CURRENT SCOPE`

No durable behavior-specification change was made because Neal's manual
acceptance remains pending. Update the accepted behavior record only after that
acceptance.

## Validation

- Level 23 focused tests: **PASS, 7/7**.
- Combined Level 23, repeated-shape, startup, and affected production
  regressions: **PASS, 225/225**.
- Frozen Level 1–22 contract filter: **PASS, 943/943**.
- Level 23 presentation metadata and gameplay-recording tests: **PASS, 69/69**.
- CLI input diagnostics: **PASS, 9/9**.
- Accepted Level 1–16 campaign profile: **PASS, 5/5**; the profile and
  recording were not modified.
- Protected Level 17-origin headless recording:
  **PASS — RecordingCompleted, 2609/2609 frames**; the recording was not
  modified.
- Full solution test suite: **PASS, 2154/2154**.
- Fresh non-incremental Release solution build: **PASS, 0 warnings, 0 errors**.
- `git diff --check`: **PASS**.

During validation, stale tests first rejected Level 23 metadata, recording
startup, and CLI recording. Only those Level 23 boundary cases were updated;
Level 24 remains rejected. The subsequent full test run passed.

## Acceptance and repository state

No interactive game was launched. Manual gameplay, presentation, controller,
and timing acceptance remains for Neal. Do not treat automated test or
recording results as arcade-fidelity acceptance.

Suggested manual commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 23 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 22 --lives 10
```

Work remains unstaged and uncommitted; no commit or push was attempted.
Pre-existing investigation records and unrelated local reference material were
preserved.

**LEVEL 23 IMPLEMENTATION IS STABLE ENOUGH FOR MANUAL TESTING**
