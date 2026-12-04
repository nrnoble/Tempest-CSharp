READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading files, running commands, changing files, staging, committing, pushing, switching branches, or modifying worktrees:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete standalone completion token beginning with `TEMPEST-END-`.
3. Automatically appended VS Code/agent context after the token does not invalidate it.
4. This check detects an incomplete/truncated user task, not appended agent context.
5. If exactly one valid token cannot be found, STOP before project or repository action.

# Tempest Level 33 Final Closeout and Production Push

## TASK TYPE

```
FINAL CLOSEOUT OF MANUALLY ACCEPTED LEVEL
```

## Current accepted candidate

Neal reports:

```
LEVEL 33 MANUAL GAMEPLAY ACCEPTANCE — PASS
```

This acceptance occurred after correction of:

- the Straight07 fresh-cargo re-entry crash;
- Level 33 Fuseball-cargo release behavior;
- Fuseball-cargo release placement;
- MaximumFuseballs correction to 5.

The later cycle-aware Blaster-shot architecture intentionally preserves the existing visible shot colors and therefore does not invalidate Neal's Level 33 gameplay acceptance.

The latest presentation-architecture milestone records:

```
CYCLE-AWARE BLASTER-SHOT COLOR ARCHITECTURE COMPLETE
— LEVEL 33 READY FOR CLOSEOUT
```

The purpose of this task is to close, commit, adopt, push, and independently verify the entire coherent accepted Level 33 candidate.

Do not implement Level 34.

Do not perform new gameplay investigation.

Do not perform new arcade/ROM/MAME investigation.

Do not reopen deferred Blaster-shot color fidelity research.

---

# Starting repository situation

The accepted Level 33 candidate currently resides in:

```
C:\Users\nrnob\source\repos\Tempest-Level33
```

The candidate worktree has historically been a detached linked worktree based on production master commit:

```
8df8ded499074418b9658d54eb56020ae3b784c6
```

with the complete Level 33 candidate represented by unstaged/uncommitted tracked and untracked changes.

The original worktree:

```
C:\Users\nrnob\source\repos\Tempest
```

contains unrelated local changes and must remain protected.

Do not assume any of these facts remain current without verifying them.

---

# Repository preflight

Before staging or modifying Git history:

1. Inspect the Level 33 linked worktree:

- HEAD
- branch/detached status
- complete tracked diff
- untracked files
- staging/index state.
2. Inspect the original Tempest worktree without modifying it:

- branch
- HEAD
- dirty tracked files
- untracked files.
3. Run a non-destructive fetch of remote refs.
4. Verify:

- current local `master`;
- `origin/master`;
- their relationship;
- whether production master still contains the adopted post-Level-32 architecture.
5. Verify that the Level 33 candidate is based on the intended adopted production checkpoint.

Do NOT blindly use VS Code **Sync Changes**.

Do NOT:

- reset;
- clean;
- stash;
- discard files;
- overwrite unrelated changes;
- force-push;
- rewrite history.

If current `master` has advanced with substantive production changes after the Level 33 candidate base, STOP and report the exact relationship rather than automatically reconciling.

---

# Required Level 33 authority

Read completely:

- `AI-Logs/Reports/2026-12-03-level33-implementation-report.md`
- `AI-Logs/Reports/2026-12-04-level33-straight07-reentry-runtime-correction-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-cargo-release-behavior-correction-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-population-accounting-investigation-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-release-position-investigation-report.md`
- `AI-Logs/Reports/2026-12-04-cycle2-blaster-shot-color-architecture-check-report.md`
- `AI-Logs/Reports/2026-12-04-cycle-aware-blaster-shot-color-architecture-report.md`
- current `TEMPEST-BEHAVIOR-SPEC.md`
- current `TEMPEST-DEVELOPMENT-NOTES.md`
- current `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- current Level 33 candidate source/tests.

Use the latest superseding evidence for each issue.

Historical reports remain historical records.

Do not rewrite them merely because later work superseded a finding.

---

# Final Level 33 manual disposition

Record durably:

```
LEVEL 33 MANUAL GAMEPLAY ACCEPTANCE — PASS
```

Accepted gameplay includes the corrected candidate after manual retesting:

- normal Level 33 play;
- no Spikers;
- no starting Spikes;
- Pulsar maximum 3;
- Fuseball maximum 5;
- homogeneous Flipper or Fuseball Tanker cargo;
- no Pulsar cargo;
- no mixed cargo;
- Fuseball-carrying Tanker center marker;
- Fuseball cargo release;
- Fuseball cargo release in adjacent lanes at the Tanker release depth;
- existing Fuseball behavior after release;
- corrected Straight07 death/re-entry behavior;
- practical enemy speed;
- positive Tanker projectile lead;
- Level 33 presentation;
- wave completion;
- Level 33 terminal behavior.

Do not require another manual gameplay run solely for closeout.

---

# Final Level 33 production configuration

Verify from current candidate source and record the accepted configuration.

At minimum preserve:

```
Displayed level:
33

Progression index:
32

Effective gameplay parameter:
33 / $21

Ordinary supply:
33

Canonical tube/presentation:
Level 1

Palette cycle:
2

Starting Spikes:
none

Spikers:
none

Flippers:
minimum 0
maximum 5
ordinary direct admission disabled

Tankers:
minimum 1
maximum 2

Pulsars:
minimum 1
maximum 3

Fuseballs:
minimum 1
maximum 5

Tanker cargo:
exactly two homogeneous Flippers
OR
exactly two homogeneous Fuseballs

Pulsar cargo:
none

Mixed cargo:
none

Flipper/Tanker practical host speed:
3.09375

Enemy projectile:
5

Level 33:
terminal

Level 34+:
unsupported
```

Use current candidate source for any additional accepted Level 33 parameters.

Do not redo Level 33 investigation.

---

# Typed Tanker cargo — final accepted design

Durably record the approved project translation:

```
Tanker owns two typed cargo identities.

Each cargo identity preserves:
- Tanker/original owner;
- child ordinal;
- cargo species;
- lifecycle state.
```

Valid Level 33 Tanker cargo:

```
Flipper + Flipper

or

Fuseball + Fuseball
```

Fuseball cargo materializes the existing Fuseball actor.

Flipper cargo materializes the existing Flipper actor.

No Level-33-specific Fuseball behavior exists.

Preserve cargo species through:

- latent Tanker ownership;
- release;
- pending activation;
- active representation;
- destruction;
- Super Zapper/stillborn state;
- death reconstruction;
- re-entry;
- terminal resolution.

Do not create additional cargo architecture during closeout.

---

# Fuseball cargo release placement — final correction

Record the manually accepted correction.

Before correction, Fuseball cargo materialized using:

```
DestinationLane
ordinary Fuseball depth 0
```

instead of accepted Tanker cargo release placement.

Correct behavior:

```
Tanker.ReleaseCargo owns release geometry.

Fuseball cargo uses:
spawn.SourceLane
spawn.Height
```

This matches working Flipper cargo semantics.

For a closed tube, the two cargo children appear in the two adjacent lanes using the accepted previous/next lane helpers and inherit the Tanker's current release depth.

Preserve production-path coordinate regressions for:

- Blaster-shot Tanker destruction;
- natural rim/top release;
- closed-tube lane wraparound;
- Flipper cargo controls.

Do not reopen this issue during closeout.

---

# Fuseball population accounting

Preserve:

```
MaximumFuseballs = 5
```

Latent Fuseball cargo identities participate in species-availability accounting.

Do not revert to the earlier incorrect maximum 2.

Do not reintroduce release-time identity allocation.

Released cargo is an existing identity changing representation.

---

# Straight07 fresh-cargo re-entry correction

Preserve the accepted generic correction:

```
fresh Straight07 / Level17Straight07 cargo re-entry
→ begins on straight-climb leg
→ does not require a nonexistent Tanker-release transition
```

Newly released Tanker children retain their actual release transition through the separate live-release path.

Preserve the established cross-level regression protecting the affected accepted levels.

Do not convert this into a Level-33-specific workaround.

---

# Fuseball-carrying Tanker presentation

Preserve the Level 33 cargo-dependent Tanker rendering:

```
Flipper Tanker:
existing Tanker appearance

Fuseball Tanker:
existing cyan/turquoise Tanker outline
+
small multicolor Fuseball-like center marker
```

The center marker uses the accepted Level 33 visual project translation based on Neal's MAME observation.

The marker is presentation only.

Do not create a separate Tanker gameplay actor.

---

# Cycle-2 host palette

Preserve the accepted Level 33 cycle-2 host-color PROJECT TRANSLATION.

Do not recover the raw Atari palette bytes.

That investigation was explicitly abandoned because it was not useful enough to justify further effort.

Use Neal's direct MAME visual evidence/project translation.

Do not claim host RGB values are recovered ROM palette bytes.

---

# Cycle-aware Blaster-shot architecture

Preserve the completed presentation architecture.

Player-shot vector geometry is shared independently from cycle-owned colors.

Use the 16-level color-cycle ownership:

```
Cycle 0:
Levels 1–16

Cycle 1:
Levels 17–32

Cycle 2:
Levels 33–48
```

Current temporary project decision:

all three cycles use the same existing two accepted player-shot colors.

Do not change those visible values during closeout.

Actual arcade per-cycle Blaster-shot color research remains deferred.

A future cycle-2 correction belongs in the shared cycle-2 player-shot palette seam rather than a Level 33 branch.

Do not implement Levels 34–48.

---

# Level 32→33 progression

Preserve:

```
Level 32
→ ExitZoom
→ Level 33 Approach
→ Level 33 Playing
```

After closeout:

```
Accepted production:
Levels 1–33

Terminal:
Level 33

Level 34+:
unsupported
```

Do not add Level 34 support.

---

# LevelPolicyValidator

Preserve adopted architecture and Level 33 integration.

The validator/capability inventory should report the final Level 33 configuration consistently, including:

- displayed/effective identity;
- Level 33 wave policy;
- supply;
- species bounds;
- cargo types;
- Level 1 canonical presentation owner;
- shape row;
- palette cycle 2;
- Flipper program;
- projectile/firing configuration;
- reconstruction capability;
- terminal status.

Update only stale final Level 33 expectations if necessary.

Do not use closeout to redesign the validator.

---

# Durable documentation

Update the durable authorities concisely.

## `TEMPEST-DEVELOPMENT-NOTES.md`

Record:

- Levels 1–33 accepted production;
- Level 33 manual acceptance;
- typed Flipper/Fuseball Tanker cargo;
- Fuseball maximum 5;
- no Spikers/starting Spikes;
- corrected Fuseball cargo release placement;
- Straight07 fresh-cargo correction;
- cycle-2 palette project translation;
- cycle-aware Blaster-shot ownership;
- actual per-cycle shot colors deferred;
- Level 33 terminal;
- Level 34+ unsupported.

## `TEMPEST-BEHAVIOR-SPEC.md`

Record actual durable accepted Level 33 behavior and evidence classifications.

Keep implementation chronology out of the behavior specification.

Preserve:

- arcade-observed facts;
- ROM-backed facts;
- project translations;
- project decisions

as distinct evidence classes.

Do not rewrite historical Level 33 investigation reports.

---

# Architecture effectiveness disposition

The Level 33 implementation was the first new-level milestone under the adopted post-Level-32 architecture.

Record a concise factual result in the final closeout report:

- extension-safety guidance helped separate presentation, gameplay, cargo, and tuning responsibilities;
- capability inventory reduced some rediscovery;
- typed cargo required coordinated shared lifecycle changes;
- automated validation did not prevent every Level 33 manual defect;
- manual testing exposed the Straight07 re-entry defect and Fuseball cargo placement defect;
- capability-oriented regressions were added after those bugs were identified;
- no unsupported claim should be made that the architecture eliminated regressions.

Do not reopen architecture redesign during closeout.

---

# Final validation

Run a fresh closeout ladder against the complete final candidate.

At minimum:

1. Level 33 production/configuration tests.
2. Level 33 selector ownership.
3. Level 33 composition/caps.
4. typed Flipper/Fuseball cargo.
5. Fuseball cargo release coordinates for Blaster destruction and rim/top release.
6. MaximumFuseballs = 5 accounting.
7. Straight07 fresh re-entry regression.
8. Super Zapper/cargo reconstruction regressions.
9. Tanker projectile lead.
10. cycle-2 palette.
11. cycle-aware player-shot color tests.
12. representative canonical Level 1/16/17/32/33 presentation tests.
13. `LevelPolicyValidatorTests`.
14. relevant accepted Levels 1–32 cargo/lifecycle regressions.
15. campaign profile using the protected accepted recording through the already established temporary read-only junction mechanism if necessary.
16. protected Level 17-origin playback.
17. full solution suite with bounded hang timeout.
18. fresh non-incremental Release build.
19. `git diff --check`.
20. complete pre-staging diff/status review.

Do not regenerate or modify protected recordings/profiles.

Remove any temporary recording junction after validation.

Canceled, timed-out, hung, stalled, or security-blocked work is not a pass.

---

# No interactive launch during closeout

Do not launch the interactive game.

Neal has already manually accepted the final gameplay candidate.

If final validation reveals a new gameplay failure:

STOP.

Do not patch gameplay during closeout.

---

# AI continuity artifacts

Preserve the final closeout prompt as:

`AI-Logs/Prompts/2026-12-04-level33-final-closeout-prompt.md`

Create:

`AI-Logs/Reports/2026-12-04-level33-final-closeout-report.md`

The final report must summarize and supersede the current Level 33 candidate status without rewriting historical reports.

Include:

- manual acceptance;
- final configuration;
- typed cargo;
- corrected maximum Fuseballs 5;
- release placement correction;
- Straight07 correction;
- palette;
- cycle-aware Blaster-shot architecture;
- progression;
- final validation;
- documentation updates;
- architecture-effectiveness observation;
- staged inventory;
- excluded unrelated files;
- adoption/commit mechanism;
- production commit SHA/message;
- push result;
- independent GitHub verification;
- final master/origin state;
- linked-worktree disposition;
- Level 34 unsupported.

---

# Determine safe adoption mechanism

The candidate currently exists as a large unstaged/uncommitted diff in the isolated Level 33 linked worktree.

Do not blindly copy the entire directory into the original worktree.

Do not assume a merge is possible because the candidate is detached and uncommitted.

After final validation:

1. Identify every intended Level 33/correction/presentation file in the candidate.
2. Identify every unrelated/pre-existing file in both worktrees.
3. Build a clean adoption context from current `master`.
4. Transfer only the intended coherent Level 33 candidate into that clean context using the safest Git/file mechanism available.
5. Review the complete resulting diff against pre-Level-33 master.
6. Confirm no unrelated original-worktree modifications are absorbed.

If the candidate cannot be cleanly isolated from unrelated changes:

STOP.

Do not commit mixed provenance.

---

# Expected coherent adoption set

Determine from actual diff, but expect the coherent Level 33 checkpoint to include as applicable:

- Level 33 production/configuration/selector/progression source;
- typed cargo source changes;
- Fuseball cargo factory/placement changes;
- generic Straight07 fresh-cargo correction;
- Level 33 palette and Tanker marker presentation;
- cycle-aware player-shot architecture;
- Level 33 tests;
- shared regressions required by the generic corrections;
- validator updates;
- durable behavior/development documentation;
- relevant Level 33 AI prompts/reports required by current project continuity policy.

Do not include unrelated MAME assets, screenshots, videos, TEMP content, UserData, scratch files, Process Audits unless project policy explicitly requires them, Session Thoughts, or unrelated historical local modifications.

---

# Staged review

Before commit verify the staged candidate contains:

```
MaximumFuseballs = 5

MaximumPulsars = 3

no Spikers

no starting Spikes

Flipper-or-Fuseball homogeneous Tanker cargo only

no Pulsar cargo

no mixed cargo

Fuseball cargo release uses adjacent SourceLane + Tanker release Height

Straight07 fresh re-entry correction

Flipper/Tanker speed 3.09375

projectile speed 5

cycle-2 Level 33 palette

cycle-aware player-shot ownership

Level 33 terminal

Level 34 unsupported
```

Also verify no unrelated files are staged.

---

# Commit

Suggested production closeout message:

`Complete accepted Level 33 production`

Use one coherent production commit for the accepted Level 33 milestone where practical.

If a strictly documentary report synchronization commit is required afterward, keep it separately identifiable and do not confuse it with the production commit.

Do not force-push.

---

# Push

Push the production closeout to:

```
master → origin/master
```

Do not push the detached linked worktree as a separate production branch unless the safe adoption mechanism explicitly requires a temporary branch and current project policy allows it.

Do not overwrite remote history.

If push fails:

STOP and report the exact failure.

---

# Independent GitHub verification

After push, independently verify through a working read-only GitHub path:

- `master` contains the Level 33 production commit;
- SHA/message match;
- Level 33 production selector/configuration exists remotely;
- MaximumFuseballs = 5;
- MaximumPulsars = 3;
- no Level 33 Spikers/starting Spikes;
- typed Flipper/Fuseball cargo implementation exists;
- no Pulsar or mixed cargo;
- Fuseball cargo placement correction exists;
- Straight07 generic correction exists;
- cycle-2 palette exists;
- cycle-aware player-shot ownership exists;
- durable docs record Levels 1–33 accepted;
- Level 33 terminal;
- Level 34 unsupported.

If one GitHub retrieval surface fails because of session/tooling problems, use another already available read-only GitHub path where possible.

Do not infer remote verification from a successful local push alone.

If remote verification cannot be completed:

record the exact tooling limitation, but still capture final local Git state.

---

# Final local state

Always capture:

```
branch
HEAD
origin/master
ahead/behind
staging state
tracked worktree status
remaining intentional local modifications
linked-worktree state
```

Do not falsely claim the original worktree is clean if unrelated local edits remain.

The goal is:

- production `master` safely contains Level 33;
- original unrelated local work remains untouched;
- Level 33 candidate no longer depends on an uncommitted detached worktree.

---

# Linked Level 33 worktree cleanup

Do not remove:

```
C:\Users\nrnob\source\repos\Tempest-Level33
```

until:

- production adoption is committed;
- push succeeds;
- GitHub verification succeeds or is explicitly blocked only by tooling;
- final local master state is captured;
- all intended candidate files are confirmed preserved in production history.

After those gates pass, the temporary Level 33 linked worktree may be removed safely.

Do not delete user assets outside that linked worktree.

---

# Report synchronization discipline

After each terminal Git action:

```
production commit succeeds
→ update final report immediately

push succeeds
→ update report immediately

GitHub verification completes
→ update report immediately

final Git state captured
→ update report immediately
```

Do not repeat earlier closeout bookkeeping where a completed action remained reported as pending.

If a report-only follow-up commit is necessary, identify it clearly and perform it once.

Do not enter an infinite report-sync loop.

---

# Deferred work after closeout

Explicitly record:

```
Blaster/player-shot per-cycle arcade color fidelity:
DEFERRED

Scope when revisited:
shared presentation cycles,
especially Levels 33–48 cycle 2

Current cycle 0/1/2 values:
intentional equal PROJECT TRANSLATION
```

Do not investigate that fidelity issue during Level 33 closeout.

Do not begin Level 34.

---

# Completion criteria

Complete only when:

- Level 33 manual acceptance is durably recorded;
- Levels 1–33 are accepted production;
- MaximumFuseballs = 5;
- MaximumPulsars = 3;
- no Spikers/starting Spikes;
- typed homogeneous Flipper/Fuseball Tanker cargo is preserved;
- Fuseball cargo placement correction is preserved;
- Straight07 reconstruction correction is preserved;
- Fuseball Tanker marker is preserved;
- practical speed/projectile lead is preserved;
- cycle-2 palette is preserved;
- cycle-aware player-shot ownership is preserved;
- actual per-cycle shot-color fidelity remains explicitly deferred;
- Level 32→33 progression works;
- Level 33 terminal;
- Level 34+ unsupported;
- fresh final validation passes;
- protected deterministic assets remain unchanged;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- intended candidate is cleanly isolated;
- production commit succeeds;
- push succeeds;
- independent GitHub verification succeeds or is accurately reported blocked by tooling;
- final production state is documented;
- original unrelated work remains preserved;
- temporary Level 33 linked worktree is removed only after adoption safety gates pass.

Then STOP.

Successful final disposition:

```
LEVEL 33 CLOSED — ACCEPTED PRODUCTION LEVELS 1–33
```

TEMPEST-END-LEVEL33-FINAL-CLOSEOUT-20261204