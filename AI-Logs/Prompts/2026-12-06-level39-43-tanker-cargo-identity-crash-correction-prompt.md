READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, opening files, running commands, changing files, or taking repository action:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete standalone completion token beginning with `TEMPEST-END-`.
3. Automatically appended VS Code/agent context after the token does not invalidate it.
4. This check detects an incomplete/truncated user task, not appended agent context.
5. If exactly one valid token cannot be found, STOP before any project or repository action.

# Levels 39–43 Tanker Cargo Identity Crash Correction

## Manual failure evidence

The Levels 39–43 candidate does not pass manual testing.

Neal has now manually established:

- Level 39: runtime cargo-identity exception occurs.
- Level 40: same runtime cargo-identity exception occurs.
- Level 41: same runtime cargo-identity exception occurs.
- Level 42: same runtime cargo-identity exception occurs.
- Level 43: same runtime cargo-identity exception occurs.

The exception is:

`System.InvalidOperationException: Tanker cargo identities do not match released cargo.`

Observed production stack path includes:

- `Tempest.Game.TempestGame.ReleaseTankerCargo`
- `TempestGame.cs`, approximately line 3456 in the current candidate
- `CheckShotAgainstDevelopmentTargets`
- `UpdatePlayerShots`
- `RunOneStep`

Neal also manually tested these controls:

- Level 38: no runtime error.
- Level 34: no runtime error.
- Level 23: no runtime error.
- Level 22: no runtime error.

Treat those controls as important boundary evidence.

Do not assume the root cause solely from the fact that failure begins at Level 39.

## Current disposition

Accepted production remains:

`Levels 1–38`

Levels 39–43 remain unaccepted candidates.

Do not stage, commit, or push.

Do not modify accepted Levels 1–38 gameplay to make the candidate pass.

## Required authority

Before doing anything else physically open and read:

- `.github/copilot-instructions.md`
- `AI-Logs/Reports/2026-12-06-level39-43-bounded-production-implementation-report.md`
- the paired Levels 39–43 implementation prompt
- current Level 39–43 selector/configuration source
- current Tanker source
- current typed-cargo ledger/identity source
- current `ReleaseTankerCargo`
- current Blaster-shot Tanker destruction path
- current cargo materialization/re-entry paths
- Levels 33–38 typed-cargo tests and accepted implementation.

Do not repeat Level 39–43 configuration extraction.

Do not reopen enemy maxima, supply, presentation, speed, Spike, Spiker, or Flipper investigations.

## Objective

Reproduce the exact real production failure across the new Levels 39–43 with deterministic fail-first coverage.

Determine why the Tanker's selected/released cargo species and its two owned typed cargo identities become inconsistent on the new candidate levels while accepted controls remain valid.

Implement the smallest maintainable correction.

The cargo-identity validation must remain active.

Do not suppress, catch, bypass, or weaken the exception merely to prevent the crash.

## Fail-first production reproduction

Create deterministic fail-first coverage that exercises the real production path.

For each failing candidate level where needed:

- Level 39
- Level 40
- Level 41
- Level 42
- Level 43

the test must exercise:

1. the actual production level configuration;
2. the actual production selector/admission path;
3. Tanker construction and cargo identity ownership;
4. Blaster-shot Tanker destruction;
5. real `ReleaseTankerCargo`;
6. validation of the released species against the Tanker's two typed cargo identities.

The fail-first test must reproduce the current exception before correction.

Do not create a synthetic setup that bypasses the candidate selector/ledger behavior responsible for the manual defect.

## Frozen control coverage

Use at least:

- Level 38 as the immediate accepted boundary control;
- Level 34 as an earlier typed-cargo control;
- Level 23 and/or Level 22 where useful given Neal's manual checks;
- relevant existing Level 33–38 typed-cargo regressions.

Prove these controls remain valid before and after the correction.

Do not change their accepted configuration.

## Narrow root-cause investigation

Inspect only the data flow between:

- candidate selector cargo choice;
- availability fallback/cycling;
- Tanker runtime selected cargo;
- allocation of the two typed cargo identities;
- mapping between vector value/index and `TankerCargoSpecies`;
- storage of the cargo species on the Tanker;
- ledger ownership/species;
- `ReleaseTankerCargo`'s expected species;
- release materialization.

Specifically compare failing Levels 39–43 against accepted Level 38.

Check whether the candidate introduced any mismatch involving:

- cargo-vector indexing;
- duplicate vector entries;
- vector value versus array-index interpretation;
- selector availability fallback;
- cargo species chosen at one stage and a different species assigned to identities;
- Tanker constructor/default cargo species;
- shared selector configuration;
- enum mapping after Pulsar cargo was added;
- candidate-specific ledger allocation.

These are questions, not assumed causes.

Establish root cause from source and fail-first evidence.

## Level-specific cargo evidence remains unchanged

Do not modify source-backed cargo vectors merely to eliminate the crash.

The current candidate report establishes:

### Level 39

Cargo vector:

`[0x01, 0x01, 0x03, 0x03]`

Valid homogeneous cargo species:

- Flipper
- Fuseball

No Pulsar cargo on Level 39.

### Levels 40–43

Cargo vector:

`[0x01, 0x01, 0x02, 0x03]`

Valid homogeneous cargo species:

- Flipper
- Pulsar
- Fuseball

Do not add mixed cargo.

Do not remove Pulsar cargo from Levels 40–43 merely because it complicates the failing path.

Do not add Pulsar cargo to Level 39.

## Required identity invariants

After correction every Tanker must satisfy:

- exactly two cargo identities;
- both identities have the same selected cargo species;
- runtime Tanker cargo species agrees with both cargo identities;
- both identities retain the Tanker/original owner;
- child ordinals remain distinct and correct;
- release does not allocate replacement ordinary identities;
- species remains stable through the lifecycle.

Preserve identity through:

- latent ownership;
- release;
- pending activation;
- active actor;
- destruction;
- Super Zapper/stillborn;
- player-death reconstruction;
- re-entry;
- all-rim completion;
- terminal resolution.

## Release geometry and actor behavior

Preserve established release behavior:

- Tanker owns release geometry;
- cargo materializes at Tanker cargo release position/depth;
- Flipper cargo uses existing Flipper actor;
- Pulsar cargo uses existing Pulsar actor;
- Fuseball cargo uses existing Fuseball actor.

Do not alter release geometry to fix an identity mismatch.

Do not spawn cargo at ordinary bottom-entry positions.

## Candidate configuration is frozen for this correction

Do not modify:

- Level 39–43 ordinary supplies;
- physical envelope;
- Neal-supplied maxima;
- default starting Spikes;
- Spiker eligibility;
- Pulsar/Fuseball maxima;
- canonical presentation;
- repeated Flipper behavior;
- cycle-2 palette;
- practical speed;
- projectile policy;
- progression;
- terminal boundary.

The task is the cargo-identity crash only.

If investigation establishes that one candidate selector implementation is incorrectly representing its already-approved cargo vector, correct that representation narrowly.

## Required regression tests

After correction prove:

### Level 39

- Flipper Tanker destruction releases matching Flipper identities.
- Fuseball Tanker destruction releases matching Fuseball identities.
- No cargo-identity exception.

### Levels 40–43

Where available through deterministic selector control:

- Flipper pair release;
- Pulsar pair release;
- Fuseball pair release;
- no mixed cargo;
- no identity exception.

### Release modes

Protect:

- Blaster-shot Tanker destruction;
- natural Tanker rim/top release;
- delayed activation where applicable.

### Lifecycle

Protect:

- species accounting;
- destruction;
- Super Zapper/stillborn;
- death reconstruction;
- re-entry;
- all-rim completion;
- runtime identity validation.

### Accepted controls

Protect:

- Level 38;
- Level 34;
- relevant Level 33–38 cargo regressions;
- Level 22/23 where current architecture makes them meaningful controls.

## Validation ladder

After fail-first reproduction and correction run:

1. exact Levels 39–43 fail-first regressions;
2. all new cargo-pair production-path tests;
3. accepted Level 38 boundary control;
4. Level 34 typed-cargo control;
5. shared Flipper/Pulsar/Fuseball cargo lifecycle tests;
6. Levels 39–43 focused configuration/selector tests;
7. reconstruction/Super Zapper/completion regressions;
8. accepted Levels 1–38 relevant contracts;
9. protected Levels 1–16 campaign/profile;
10. protected Level 17-origin playback through the established bounded route;
11. complete solution suite with bounded hang timeout;
12. fresh clean non-incremental Release build;
13. `git diff --check`.

Do not launch the game.

Do not launch MAME.

Do not regenerate protected assets.

Canceled, timed-out, stalled, hung, security-blocked, invalid, or incomplete work is not a pass.

## Manual handoff

If and only if automated validation passes, provide direct retest commands for Levels:

- 39
- 40
- 41
- 42
- 43

using:

`dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level N --lives 10`

Manual retest focus:

- destroy multiple Tankers with Blaster shots;
- verify no `Tanker cargo identities do not match released cargo` exception;
- observe normal homogeneous cargo release;
- verify gameplay continues after release;
- test death/re-entry;
- test Super Zapper naturally where practical;
- verify each wave can complete.

Do not require rare Pulsar cargo to appear during every short manual run.

Levels 39–43 manual acceptance remains pending until Neal explicitly retests them.

## Prompt/report preservation

Save this prompt as:

`AI-Logs/Prompts/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-report.md`

The report must contain:

- manual failure evidence for Levels 39–43;
- passing manual controls at Levels 38, 34, 23, and 22;
- fail-first reproduction;
- exact root cause;
- correction;
- source/test files changed;
- explanation of why identity validation remains active;
- per-species release evidence;
- accepted-control regression results;
- lifecycle/reconstruction/Super Zapper results;
- protected profile/playback;
- full-suite results;
- Release result;
- `git diff --check`;
- manual retest commands;
- manual acceptance pending;
- index/worktree state;
- NOT COMMITTED / NOT PUSHED status.

End with exactly one:

`LEVELS 39–43 CARGO CRASH CORRECTED — READY FOR MANUAL RETEST`

or

`LEVELS 39–43 CARGO CRASH NOT CORRECTED`

## Repository boundary

Do not stage, commit, or push.

Preserve the rest of the unaccepted Levels 39–43 candidate.

Preserve all unrelated local material.

Do not absorb private, editor, workspace-normalization, ROM/MAME, screenshot/video, TEMP/UserData, protected-recording, cache, build-output, or unrelated AI files.

## Completion criteria

Complete only when:

- failure is reproduced through real candidate production;
- root cause is established;
- Levels 39–43 selected cargo agrees with owned typed identities;
- Level 39 Flipper/Fuseball cargo releases correctly;
- Levels 40–43 Flipper/Pulsar/Fuseball cargo releases correctly where deterministic coverage exercises it;
- mixed cargo remains invalid;
- validation exception remains active;
- no release-time replacement identities are created;
- release geometry remains correct;
- accepted Level 38 and earlier controls remain unchanged;
- candidate Level 39–43 configuration remains otherwise unchanged;
- protected assets remain unchanged;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- manual acceptance remains pending;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-LEVEL39-43-CARGO-IDENTITY-CRASH-CORRECTION-20261206