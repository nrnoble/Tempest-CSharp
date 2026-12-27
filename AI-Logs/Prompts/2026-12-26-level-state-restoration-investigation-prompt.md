# Tempest: Read-Only Investigation of Deterministic Level-State Restoration

## Objective

Investigate the feasibility of restoring the original game and adaptive Test
Player state at the beginning of a selected level, allowing Neal to reproduce a
previously observed headless campaign death directly in the normal visible
game.

This is a read-only investigation. Do not implement changes.

## Original user requirements

1. Run independent unattended headless campaigns outside VS Code and record the
   seeds and levels where Blaster deaths occur.
2. Reproduce a death by launching the visible adaptive Test Player directly at
   the level where the death occurred, without playing through all preceding
   levels.

Milestone 1 already provides independent unattended campaign execution and
result reporting.

The current Milestone 2 implementation records complete campaign input
histories and supports visible playback. However, replaying from Level 1 does
not satisfy the second requirement when a death occurs at a much higher level.

Determine the smallest reliable way to reproduce the original level's gameplay
without requiring visible execution of earlier levels.

## 1. Examine the current architecture

Inspect only the relevant code paths:

- Headless campaign runner and session management.
- Adaptive Test Player and its persistent state.
- TempestGame simulation and level transitions.
- Random-number generation and seed handling.
- Direct-level startup.
- Existing gameplay recording and playback.
- Failure/death reporting.
- Relevant deterministic regression tests.

Use the current active repository source, including accepted uncommitted
Milestone 2 changes.

Ignore unrelated open editor files and repository artifacts. Do not revisit
completed Milestone 1 investigations.

## 2. Identify required restoration state

Determine which state must be preserved to reproduce gameplay beginning at an
arbitrary level. Investigate:

### Game state

- Current level and tube configuration.
- Score and remaining lives.
- Super Zapper availability.
- Persistent campaign progression.
- Enemy supply and lifecycle state.
- Other gameplay state carried across level transitions.

### Randomness

- RNG implementation.
- RNG state at level entry.
- Whether all gameplay randomness is deterministic.
- Whether RNG state can be captured and restored.
- Whether headless and visible execution consume randomness identically.

### Adaptive Test Player

- Persistent controller state.
- Target selection and movement history.
- Internal timers, cooldowns, or decision state.
- Whether the controller naturally resets at level boundaries.
- Whether state must be restored independently from game state.

### Simulation

- Fixed-step timing.
- Level-entry initialization.
- Pending events or transitions.
- Any dependencies on previous levels.

Distinguish state that genuinely affects future gameplay from state that can
safely be reconstructed. Do not assume that every runtime field requires
serialization.

## 3. Evaluate practical approaches

Compare at least these alternatives.

### A. Fresh direct-level initialization

Start the desired level using the original campaign seed. Determine whether
this can reproduce the original level's gameplay and identify unavoidable
differences caused by inherited campaign state.

### B. Level-entry state capture and restoration

Capture the minimum necessary state when a campaign enters a level and restore
it when launching the visible adaptive Test Player. Assess complexity,
reliability, and maintenance implications.

### C. Fast headless reconstruction followed by visible continuation

Use the original seed and deterministic controller to simulate preceding
levels without rendering, then transition into normal visible gameplay at the
requested level. Determine whether this can reuse the existing game and
controller instances without resetting inherited state. Evaluate the time
required to reach higher levels and whether the approach avoids a persistent
snapshot format.

### D. Existing recorded-input reconstruction

Determine whether the existing Milestone 2 recording can reconstruct the
original state by replaying prior inputs headlessly, then switch to visible
presentation at the selected level. Consider whether this preserves original
controller decisions more reliably than recalculating them. Do not assume it
is necessary merely because recording infrastructure exists.

## 4. Important distinction: Level entry versus death location

The preferred reproduction point is the beginning of the level where the death
occurred, not one frame before death. Avoid unnecessary per-frame snapshotting
or arbitrary save-state functionality. Determine whether a level-entry
checkpoint is sufficient for deterministic reproduction.

## 5. Assess determinism and performance

Investigate whether:

1. Identical seeds and starting configurations produce identical campaign
   trajectories.
2. Headless and visible modes share the same simulation behavior.
3. Adaptive controller decisions remain deterministic.
4. Restored or reconstructed level-entry state produces the same subsequent
   gameplay.
5. Fast reconstruction could reach Level 99 within a practical time.

Use existing evidence and tests where possible. Do not launch large seed
sweeps, full campaigns, or interactive gameplay. Any optional diagnostic
execution must be bounded and must not modify repository contents. If evidence
is insufficient, identify the specific later validation needed. Do not claim
exact reproducibility without evidence.

## 6. Preserve existing functionality

Do not modify adaptive controller decisions or capabilities, gameplay
mechanics or timing, enemy behavior, level configurations, recording formats,
independent campaign runner behavior, visible playback controls, or production
presentation. Do not create a new snapshot system. Do not stage, commit, or
push. Preserve unrelated tracked and untracked files. Do not inspect visual
assets.

## 7. Required investigation report

Produce a concise technical report covering:

### A. Feasibility

Can Tempest reliably reproduce a high-level campaign death without visibly
replaying preceding levels? Answer Yes, No, or Conditionally feasible, and
explain the evidence.

### B. State requirements

Identify the minimum state required for accurate level-entry restoration.
Separate essential persistent state, reconstructible state, irrelevant
presentation state, and unresolved dependencies. Reference relevant classes
and methods.

### C. Alternative comparison

Compare approaches A-D by deterministic reliability, implementation
complexity, runtime overhead, memory and storage requirements, maintenance
burden, and compatibility with the existing architecture.

### D. Recommendation

Recommend one preferred approach. Favor the smallest reliable
implementation. Prefer fast headless reconstruction if sufficient; otherwise
identify the minimum viable checkpoint design.

### E. Proposed implementation scope

Provide a bounded implementation plan, expected file changes, validation
strategy, manual acceptance procedure, risks, and unresolved questions.
Do not implement.

## 8. Completion requirements

Save this prompt and its paired report in the date-prefixed AI-Logs directories.
Do not modify historical reports or durable behavior documentation. Report the
conclusion, preferred approach, expected accuracy and performance, remaining
uncertainties, and whether implementation is ready for authorization. Stop
after the investigation.

TEMPEST-END-LEVEL-STATE-RESTORATION-INVESTIGATION
