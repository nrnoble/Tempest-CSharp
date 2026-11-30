# Tempest Level 20 Generic Active-Spiker Speed, Destroyability, and Completion Correction

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after `TEMPEST-END-`.
4. VS Code or agent-generated reminders, tagged-file information, attachment metadata, and other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one valid standalone token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Implement the bounded generic Spiker correction established by the completed read-only root-cause investigation.

The Level 20 candidate currently assigns an effective Spiker speed of zero. Neal manually demonstrated that this causes Spikers to remain permanently at the deep end, prevents ordinary Blaster shots from destroying them, and can leave the wave permanently unwinnable when only unresolved Spikers remain.

The root-cause investigation established:

- Level 20 Spikers are eligible.
- Level 20 selects the ROM `$15-$20` Spiker-speed range.
- The correct Level 20 raw Spiker-speed value is `$D0`, not `$00`.
- ROM `crack_speed($D0)` produces signed 8.8 value `$FE80`.
- This represents positive rimward Spiker progress with magnitude `1.5` per active ROM movement pass.
- The Level 20 enemy-shot raw value `$C0` produces magnitude `2.0` per active ROM shot pass.
- The ROM relationship is projectile progress `2.0` greater than Spiker progress `1.5`.
- The bounded C# project translation for Level 20 is effective Spiker movement `1.5f`.
- Existing C# enemy-shot movement remains `3.0f`, preserving projectile lead.
- Ordinary shot destroyability is not an independent collision defect. The collision path works when the Spiker reaches positive tube height.
- The completion deadlock is caused by the stationary unresolved Spiker, not by incorrect completion accounting.
- Levels 17–19 remain Spiker-ineligible.
- Accepted Levels 4–16 must remain behaviorally frozen unless validation demonstrates an actual regression.

Implement the smallest generic correction.

Do not create a Level 20-specific Spiker actor.

Do not weaken completion accounting.

Do not alter ordinary player-shot collision merely to hit a stationary deep-end Spiker.

Do not use Super Zapper as the normal resolution.

Do not remove Spikers from Level 20.

Do not visually calibrate a speed.

Do not implement Level 21+.

Stop after automated validation and a neutral manual Level 20 handoff.

---

# Required authorities

Read completely:

`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

Read as needed:

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

`AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`

Relevant accepted reports for:

- Level 4–16 Spiker behavior;
- Level 7 Spiker movement/projectile relationship;
- Level 9 Spiker movement/projectile relationship;
- Level 11 Spiker lifecycle;
- Level 15 terminal Spiker behavior;
- Level 16 Spiker behavior.

Read current:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`.github/copilot-instructions.md`

Inspect current production:

- `Spiker.cs`;
- `TempestGame.cs`;
- `LevelConfiguration.cs`;
- `Level20WaveSelection.cs`;
- applicable Level 4–20 configuration/wave-selection sources;
- player-shot collision;
- enemy-shot implementation;
- Spike lane state;
- identity/ledger/reconstruction/completion;
- relevant tests.

Use the root-cause report as the immediate authority.

Do not repeat the broad investigation unless current source materially contradicts it.

---

# Manual rejection to record

Record:

**MANUAL REJECTION — LEVEL 20 ZERO-SPEED SPIKER CANDIDATE**

Neal manually observed:

- Level 20 otherwise looked good and generally played as expected.
- Spikers remained at the tube bottom/deep end.
- Spikers never grew or climbed up the tube.
- Ordinary Blaster shots fired down the same lane did not destroy the stationary Spiker.
- Super Zapper did destroy visible Spikers.
- A wave could become unwinnable when the remaining enemies were the stationary Spikers and normal shooting could not resolve them.

Therefore:

- Level 20 is not manually accepted.
- The zero-effective-speed Spiker behavior is rejected.
- The candidate must remain uncommitted and unpushed.
- Manual acceptance remains pending after this correction.

---

# MAME and ROM authority boundary

Preserve the following MAME-observed eligibility evidence from Neal:

- Levels 1–3: no Spikers.
- Levels 4–16: Spikers present.
- Levels 17–19: no Spikers.
- Levels 20–32: Spikers present.
- Levels 33–42: no Spikers.
- Level 43: Spikers return.
- Whenever Spikers are present, their effective movement is greater than zero.

The root-cause report found the relevant ROM boundaries consistent with these observations.

The ROM remains authoritative for:

- exact eligibility;
- table ranges;
- movement arithmetic;
- difficulty effects;
- P-code behavior.

Do not extrapolate unsupported later-level details beyond the ROM evidence.

---

# Starting repository protection

Before changing anything, record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- staged state;
- tracked modifications;
- untracked relevant files;
- current Level 20 candidate ownership;
- current investigation prompt/report artifacts;
- unrelated protected material.

The Level 20 candidate is intentionally uncommitted.

Preserve all existing Level 20 work.

Do not clean, reset, restore, stash, delete, move, or overwrite unrelated content.

Preserve:

- `Reference/arcade/MBUCOD.V05.txt`;
- ROM/reference material;
- TEMP;
- recordings;
- screenshots;
- videos;
- user files;
- existing AI-Logs.

If unrelated tracked changes cannot be distinguished safely, STOP before editing.

---

# Scope

This task authorizes:

- generic active-Spiker speed semantics;
- correction of Level 20 raw/effective Spiker speed;
- eligibility-gated active-speed validation;
- removal or narrowing of the zero-active-speed candidate behavior;
- Level 20 movement/growth/retreat validation;
- normal Blaster-shot Spiker destruction validation;
- projectile-relative-speed validation;
- wave-completion/deadlock regression coverage;
- focused regression coverage for accepted Spiker levels;
- automated validation;
- paired prompt/report artifacts.

This task does not authorize:

- Level 21+;
- broad recalibration of Levels 4–16;
- changing accepted Level 7 or Level 9 speed calibrations;
- collision redesign;
- player-shot geometry changes;
- Super Zapper changes;
- completion waivers;
- removal of Level 20 Spikers;
- changing starting Spikes;
- changing Level 20 presentation;
- changing Flipper/Tanker/Pulsar behavior;
- screenshot/video analysis;
- interactive game launch;
- staging;
- commit;
- push.

---

# Architectural requirement: eligibility before active speed

Implement a semantic distinction between:

- raw/dormant Spiker-speed data; and
- effective active production Spiker movement.

Required rule:

> A production Spiker speed is required only when Spikers are eligible. When Spikers are eligible, the resolved effective movement must be finite and greater than zero.

For ineligible levels:

- no Spiker actor is instantiated;
- dormant table values do not establish active behavior;
- no effective production Spiker speed is required.

Do not apply a positive-speed requirement to an ineligible level merely because a raw speed byte exists.

Do not allow an eligible production Spiker to receive zero effective movement.

---

# ROM active-Spiker speed resolution

Implement or reuse the smallest generic semantic resolver that can express the proven active ROM ranges without introducing actor-level displayed-level checks.

The resolver must distinguish:

- eligibility;
- selected ROM speed range;
- raw input;
- cracked/effective ROM magnitude;
- accepted project translations/calibrations.

For Level 20:

- effective ROM level: 20 / `$14`;
- eligible Spikers: minimum 1, maximum 2;
- applicable raw speed range: `$15-$20`;
- raw speed: `$D0`;
- cracked ROM pair: `$FE80`;
- ROM climb magnitude: `1.5`;
- C# project translation: `1.5f`.

Do not use the lower `$01-$14` raw `$00` range for Level 20.

Do not translate raw `$00` directly to host zero.

---

# Accepted earlier levels remain frozen

The root-cause investigation established that C# Spiker speed handling contains accepted project calibrations and historical policies that are not all literal ROM-unit translations.

Preserve accepted outputs for:

- Levels 4–6;
- Level 7;
- Level 8;
- Level 9;
- Levels 10–16 where Spikers are eligible.

In particular:

- retain Level 7 accepted production/calibration behavior;
- retain Level 9 accepted `2.0` project calibration behavior;
- retain accepted Level 11–16 behavior;
- retain development-only diagnostic overrides where still supported;
- do not convert every earlier active level to a new literal ROM magnitude during this correction.

The generic resolver/configuration seam may centralize active eligibility and Level 20 resolution, but it must not silently rewrite prior accepted speeds.

If centralization would require broad prior-level behavior changes, keep the correction narrower and document the remaining architecture debt.

---

# Levels 17–19 remain ineligible

Preserve:

- Level 17 Spiker min/max `0/0`;
- Level 18 Spiker min/max `0/0`;
- Level 19 Spiker min/max `0/0`;
- no Spiker actor;
- no dynamic Spike growth;
- no Spiker firing;
- no terminal conversion.

Any dormant speed constants or table values must remain behaviorally irrelevant.

Do not reintroduce the old Level 17 eligibility defect.

Add permanent tests proving these levels remain actor-free.

---

# Level 20 effective speed correction

Replace the candidate Level 20 effective speed of `0f` with the bounded project translation:

`1.5f`

The source should preserve provenance:

- raw `$D0`: ROM-BACKED;
- cracked magnitude `1.5`: ROM-BACKED;
- using `1.5f` as host depth units per equivalent active update: PROJECT TRANSLATION.

Do not label the host unit mapping as literal arcade timing.

Do not tune from visual observation.

Do not create an override option solely for Level 20.

---

# Zero-speed handling

Inspect the candidate change that made `Spiker` accept zero speed safely.

Determine the smallest appropriate correction.

Acceptable outcomes include:

- restore constructor/runtime validation requiring positive finite speed for active Spikers;
- retain low-level tolerance only where the actor is demonstrably never instantiated;
- move validation to the semantic active-Spiker resolver/configuration boundary;
- another narrowly justified shared validation seam.

Required behavioral invariant:

> No eligible production Spiker actor may be constructed with a nonfinite, zero, or negative effective speed.

Do not break development-only diagnostic paths unnecessarily.

If a diagnostic explicitly allows zero for an unrelated purpose, isolate it from production actor construction and describe the boundary.

---

# Shared Spiker movement lifecycle

Preserve the existing shared lifecycle:

- Initializing;
- Building;
- positive climb;
- Spike creation/growth;
- growth threshold;
- Retreating;
- return to reserve;
- pending-supply restart;
- firing;
- terminal Tanker conversion;
- shared identity;
- destruction;
- reconstruction;
- completion.

The correction should restore movement through this lifecycle.

Do not add a Level 20 state.

Do not add a Level 20 movement branch inside `Spiker.Update`.

---

# Spike-lane behavior

Preserve the accepted Level 20 Spike arrangement:

- starting Spikes on all 16 lanes;
- raw starting height `$E0`;
- existing host height translation;
- starting/dynamic Spike state share one lane-state representation;
- Spike lanes are not ordinary enemy identities;
- Spike geometry does not consume physical enemy slots;
- Level 20 Spikers interact with existing Spike lanes through shared mechanics.

Do not change starting Spike height or Spike eligibility while correcting Spiker movement.

---

# Ordinary Blaster-shot destroyability

Do not change player-shot collision unless tests prove an independent defect after movement is corrected.

The root-cause investigation classified:

**DESTROYABILITY IS CONSEQUENCE OF ZERO-MOVEMENT BUG**

Add a deterministic normal-combat test proving:

1. an eligible Level 20 Spiker receives positive speed;
2. the Spiker advances to positive tube height;
3. a player shot in the same lane crosses the normal hit condition;
4. the ordinary shot destroys/resolves the Spiker;
5. the path does not use Super Zapper;
6. identity/remaining-enemy accounting updates normally.

Use the existing public/internal production collision path where practical.

Do not directly mark the Spiker destroyed merely to satisfy the test.

---

# Super Zapper preservation

Preserve existing Super Zapper behavior.

Add or retain coverage showing the shared zap path can resolve a Spiker.

Do not use Super Zapper as the only completion path.

Do not modify zap target selection or damage semantics.

---

# Projectile relationship

Preserve Level 20:

- Spiker effective host movement: `1.5f`;
- enemy-shot host movement: `3.0f`.

Add a deterministic effective-progress test over equivalent active updates proving:

`projectile progress > Spiker progress`

Do not compare constants alone if cadence differs.

The test should use actual production movement methods/cadence where practical.

Preserve corresponding accepted relative-speed tests for Levels 7 and 9.

---

# Completion deadlock regression

Add a deterministic production-path regression for the rejected deadlock.

Scenario:

- Level 20;
- unresolved Spiker identities remain;
- other ordinary enemies are already resolved;
- Super Zapper is unavailable or not invoked;
- Spikers use normal positive movement;
- one or more Spikers advance into combat space;
- ordinary player shots resolve the remaining Spiker identities;
- completion then proceeds through the normal generic path.

Required assertions:

- completion remains blocked while a Spiker identity is unresolved;
- no completion waiver is added;
- no timeout auto-kill is added;
- normal movement/shooting resolves the obligation;
- completion becomes available only after ordinary identity resolution.

Do not construct an impossible hidden-state shortcut.

---

# Terminal Spiker conversion

Preserve the existing shared pending-supply/terminal Tanker-conversion behavior.

Add focused coverage proving positive Level 20 movement does not break:

- pending-positive Spiker growth/retreat;
- pending-zero terminal conversion;
- identity continuity;
- Tanker representation;
- cargo ownership;
- completion.

Do not add Level 20 conversion code.

---

# Eligibility boundary tests

Add permanent tests based on ROM-derived eligibility, not solely Neal's observations.

At minimum protect supported/relevant boundaries:

- Levels 1–3: no Spikers;
- Levels 4–16: eligible according to existing supported configuration;
- Levels 17–19: no Spikers;
- Level 20: eligible.

For later unsupported levels:

- ROM table/helper tests may cover 21–32, 33–42, and Level 43 only if the current architecture already has a safe read-only table seam;
- do not create production Level 21+ configurations;
- do not extend progression/direct start;
- do not implement later levels.

The tests should distinguish eligibility from dormant speed data.

---

# Active-speed invariant tests

For every currently supported production level with eligible Spikers:

- effective speed is finite;
- effective speed is greater than zero.

For levels with no eligible Spikers:

- no Spiker actor is created;
- dormant speed data is irrelevant;
- tests must not demand a production movement value.

Do not use reflection/string inspection when a semantic configuration seam can be tested directly.

---

# Level 20 focused tests

Add or update Level 20 permanent coverage for:

- correct raw `$D0`;
- correct cracked magnitude `1.5`;
- effective host `1.5f`;
- positive movement from deep end;
- Spike growth;
- retreat;
- firing;
- ordinary-shot destruction;
- Super Zapper preservation;
- projectile lead;
- terminal conversion;
- death/re-entry reconstruction;
- remaining-Spikers-only completion;
- no stationary deadlock.

Remove or correct any test that establishes zero movement as expected behavior.

Do not merely loosen assertions.

---

# Prior-level regression protection

Run focused tests for:

- Levels 4–6 Spikers;
- Level 7 Spiker movement/projectile;
- Level 8 Spikers;
- Level 9 accepted speed/projectile;
- Levels 10–16 applicable Spiker behavior;
- Levels 17–19 ineligibility;
- Level 20 starting Spikes/Spikers;
- Tanker conversion/cargo;
- identity/ledger;
- reconstruction;
- completion;
- player shots;
- Super Zapper;
- firing.

Do not reopen accepted numeric calibrations unless a test fails because the correction unintentionally changed them.

---

# Level 20 gameplay freeze outside Spikers

Preserve:

- canonical Shape 4 presentation;
- repeated-shape equivalence;
- cycle-1 palette;
- HUD;
- 23 original supply;
- species ranges;
- starting Spike height;
- `$24` Flipper route;
- Tanker cargo;
- Flipper/Tanker speed;
- Pulsar configuration;
- firing holdoff/capacity;
- Level 19→20 progression;
- direct Level 20 startup;
- terminal Level 20;
- Level 21 unsupported.

Do not alter unrelated Level 20 behavior.

---

# Recording regression

Run unmodified:

`TEMP/GameplayRecordings/lvl1-16.json`

Require the currently accepted complete result.

Run unmodified:

`TEMP/GameplayRecordings/lvl-17-test.json`

Require the currently accepted Level 18 result.

Neither recording currently exercises Level 20.

Do not modify recordings.

Do not add playback compatibility behavior.

---

# Automated validation

After focused tests pass:

1. run the full solution test suite with explicit VSTest hang timeout;
2. run a fresh non-incremental Release build;
3. run `git diff --check`.

Require:

- no failed tests;
- zero build errors;
- warnings reported accurately;
- no whitespace errors.

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Manual Level 20 handoff

Do not launch the game.

After automated validation, provide:

`dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10`

Optional natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10`

Neutral observation checklist:

- Observe Level 20 Spikers advancing from the deep end instead of remaining stationary.
- Observe Spikers growing/interacting with Spike lanes through normal shared behavior.
- Observe ordinary Blaster shots destroying Spikers after they enter combat space.
- Observe Spiker projectiles visibly pulling ahead of the firing Spiker.
- Observe Spiker retreat and repeated lifecycle behavior where encountered.
- Observe the remaining-Spikers-only case remaining completable without Super Zapper.
- Observe Super Zapper still resolving Spikers normally.
- Observe terminal Spiker conversion where encountered.
- Observe starting Spikes, Flippers, Tankers, Pulsars, firing pressure, presentation, and progression remaining unchanged.
- Observe no regression in Levels 4–16 or Spiker-free Levels 17–19.

Do not phrase these as questions.

Do not ask Neal to answer individual checklist items.

State:

> Automated generic Spiker correction is complete. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not update durable documentation to claim Level 20 acceptance.

The correction report may record:

- ROM-derived root cause;
- implementation;
- automated validation;
- manual acceptance pending.

Durable behavior/specification updates should wait for Neal's manual acceptance and final closeout, except for code comments necessary to prevent the raw-range error from recurring.

Do not stage, commit, or push.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-28-level20-generic-spiker-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`

Do not stage, commit, or push.

---

# Required correction report contents

1. Executive summary
2. Starting Git/worktree state
3. Manual rejection evidence
4. Root-cause investigation authority
5. ROM/MAME eligibility reconciliation
6. active versus dormant speed semantics
7. Level 20 incorrect candidate path
8. correct Level 20 raw row/value
9. ROM `crack_speed` result
10. effective host translation
11. generic active-Spiker resolver design
12. zero-active-speed validation boundary
13. prior accepted-level preservation
14. Levels 17–19 ineligibility preservation
15. Level 20 movement correction
16. Spike growth result
17. retreat result
18. firing result
19. projectile-relative-speed result
20. ordinary-shot destroyability result
21. Super Zapper preservation
22. completion-deadlock regression
23. terminal conversion result
24. death/reconstruction result
25. files changed
26. tests added/changed
27. focused Level 4–16 regression
28. focused Level 17–19 regression
29. Level 20 focused result
30. Level 20 non-Spiker freeze result
31. Levels 1–16 recording result
32. Level 17-origin recording result
33. full-suite result
34. Release-build result
35. `git diff --check`
36. evidence classifications
37. manual launch commands
38. neutral observation checklist
39. manual acceptance status: pending
40. remaining uncertainties
41. final Git/worktree state
42. stage/commit/push: none
43. Level 21+ untouched
44. recommended next step

Do not abbreviate because validation passes.

---

# Stop conditions

STOP rather than guessing if:

- current source materially contradicts the root-cause report;
- Level 20 cannot resolve `$D0` generically;
- eligible Spikers still receive zero/nonfinite movement;
- implementing the resolver changes accepted prior-level speeds;
- ordinary destroyability still fails after positive movement;
- an independent collision defect appears;
- completion requires a waiver;
- projectile no longer outruns Spiker;
- Level 17–19 eligibility regresses;
- Level 20 presentation or other gameplay regresses;
- recordings diverge unexpectedly;
- commands stall or Windows security blocks validation.

Do not compensate with arbitrary tuning.

---

# Completion criteria

Complete only when:

- Level 20 uses the correct `$D0` active speed row;
- Level 20 effective Spiker movement is positive and configured as `1.5f`;
- no eligible production Spiker can receive zero/nonfinite movement;
- prior accepted active-level speed outputs remain unchanged;
- Levels 17–19 remain Spiker-free;
- Spikers climb/grow/retreat through shared behavior;
- ordinary Blaster shots can destroy active Spikers;
- Spiker projectiles remain faster;
- remaining-Spikers-only waves cannot deadlock when played normally;
- Super Zapper remains unchanged;
- terminal conversion remains shared;
- focused tests pass;
- recordings pass;
- full suite passes;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- nothing is staged, committed, or pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-GENERIC-SPIKER-CORRECTION-COMPLETE