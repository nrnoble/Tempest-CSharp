# Tempest Level 20 Ordinary-Flipper Selection Correction

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# SUBSTANTIAL-PROMPT PREFLIGHT

Before project action verify and record:

- exactly one valid standalone `TEMPEST-END-...` token;
- this is a bounded Level 20 implementation task;
- Levels 1–19 are the frozen compatibility zone;
- Level 21+ remains unsupported;
- the correction is limited to ordinary Level 20 Flipper selection semantics;
- Tanker cargo Flippers are not ordinary original Flippers;
- no enemy-count tuning from manual perception is authorized;
- accepted-contract tests may not be rewritten;
- the 32-checkpoint Levels 1–16 campaign profile is an early hard gate;
- source recording/profile regeneration is prohibited;
- no commit/push is authorized;
- manual Level 20 acceptance remains pending;
- scratchpad/editor-selection context is not authority.

If durable current instructions/checkpoint conflict with this scope, STOP before editing.

---

# Task

Correct one proven Level 20 wave-selection mismatch:

> The Atari ROM does not directly select an ordinary original Flipper on medium/default Level 20 because `min_flippers = 0`, while current C# `Level20WaveSelection.SelectOriginalType` may add ordinary Flipper to the remaining available pool whenever Flipper-related active/latent units are below the Level 20 maximum.

Implement the smallest Level-20-scoped semantic correction.

Do not change the total original supply.

Do not remove Tanker cargo Flippers.

Do not change Flipper maximum accounting used for cargo/availability.

Do not change Tanker, Spiker, Pulsar, or Fuseball parameters.

Do not tune composition to match Neal's subjective perception.

Do not change Levels 1–19.

Do not implement Level 21+.

Stop after automated validation and provide a neutral Level 20 manual handoff.

Do not stage, commit, or push.

---

# Immediate authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-creation-path-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-enemy-composition-rom-audit-report.md`

Also read current:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Read as needed:

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

`AI-Logs/Reports/2026-11-29-lvl1-16-campaign-profile-regression-infrastructure-report.md`

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

Inspect current:

- `Level20WaveSelection.cs`;
- `LevelConfiguration.Level20Production`;
- Level 20 wave/ledger initialization;
- Egg/admission pipeline;
- Tanker cargo;
- Level20 production tests;
- selector tests;
- recording/profile tests.

The ordinary-Flipper creation-path investigation is the immediate implementation authority.

Do not repeat the broad investigation unless current source materially contradicts it.

---

# Authority/freshness classification

Record:

## CURRENT

- Level 20 supply 23;
- physical envelope 7;
- Tanker 1–1;
- Spiker 1–2;
- Pulsar 2–2;
- Flipper min 0 / max 4;
- Fuseball 0–0;
- Tanker cargo two Flippers;
- Level 20 Spiker speed/envelope candidate;
- Shape 4 presentation candidate;
- Levels 1–19 accepted behavior;
- campaign profile baseline.

## CURRENT — mismatch finding

- ROM ordinary Level 20 selection skips Flipper when `min_flippers = 0`;
- current C# can directly select ordinary Flipper in remaining selection;
- this is a proven semantic mismatch.

## NOT A DEFECT

- visible Flippers originating from Tanker cargo;
- cargo re-entry;
- terminal Spiker→Tanker cargo relationships;
- `max_flippers = 4` existing as an availability/cargo constraint.

Do not collapse these categories.

---

# Manual observation boundary

Neal's subjective impression that Level 20 composition might differ was only the trigger for the audit.

Do not encode any manual target such as:

- fewer Flippers;
- more Spikers;
- more Pulsars;
- less total activity;
- fixed composition.

The correction is based solely on the proven ROM selector semantics.

---

# Frozen compatibility firewall

```
Levels 1–19 = frozen
Level 20 = candidate correction scope
Level 21+ = unsupported
```

Do not modify earlier wave selectors.

Do not refactor generic selection logic unless the current Level 20 correction can be expressed safely without changing frozen levels.

If an existing shared selector must change effective behavior for Levels 1–19:

STOP with:

`FROZEN-LEVEL COMPATIBILITY CONFLICT`

Do not rewrite earlier tests.

---

# Definition: ordinary original Flipper

For this task:

> An ordinary original Flipper is a Flipper selected directly as the species of one of Level 20's 23 ordinary original identities.

This does not include:

- Tanker latent cargo Flipper;
- Tanker-released cargo Flipper;
- cargo Egg;
- cargo re-entry;
- existing cargo identity after player death;
- Flipper cargo produced/represented through terminal Spiker→Tanker conversion;
- rendering-only Flipper representation.

The correction must affect only direct ordinary Level 20 type selection.

---

# Preserve Level 20 supply

Keep:

`OrdinaryEnemySupply = 23`

No identity should be removed from the 23-original wave merely because ordinary Flipper can no longer be selected.

The remaining original identities must still resolve through eligible ordinary species under the ROM selection rules.

Add tests proving:

- original supply remains 23;
- all ordinary identities remain representable;
- no selector deadlock is introduced;
- completion remains possible.

---

# Preserve Level 20 species parameters

Keep exactly:

```
Flipper:
  minimum 0
  maximum 4

Tanker:
  minimum 1
  maximum 1

Spiker:
  minimum 1
  maximum 2

Pulsar:
  minimum 2
  maximum 2

Fuseball:
  minimum 0
  maximum 0
```

Do not change these constants to make the selector work.

The correction is in **selection semantics**, not ROM parameter values.

---

# Implement ROM zero-minimum semantics

For Level 20 ordinary selection:

- species below required minimum remain higher-priority required choices;
- after minima are satisfied, a zero-minimum species is not directly selected by the remaining random-selection path;
- ordinary Flipper therefore must not be returned by Level 20's remaining ordinary selector when `MinimumFlippers == 0`;
- positive `MaximumFlippers`/availability does not independently make ordinary Flipper directly selectable;
- cargo accounting may still consume Flipper availability units where appropriate.

Prefer a semantic rule such as:

```
ordinary species selectable in remaining ROM random path
= minimum for that species is nonzero
  AND availability is nonzero
```

only within the appropriate Level 20 ROM-selection strategy.

Do not apply this globally to accepted earlier selectors without explicit authority.

---

# One-available-species behavior

Protect the ROM behavior discovered by the investigation.

If Flipper is the only species with remaining availability but:

```
MinimumFlippers == 0
```

the Level 20 ordinary selector must **not** create an ordinary Flipper merely to fill an open physical slot.

It may return no selection until another eligible condition/lifecycle state permits admission.

Do not introduce an arbitrary fallback.

Add a permanent test for this exact condition.

---

# Required deterministic selector test

Add a focused test reproducing the proven current mismatch state:

```
activeTankers = 1
activeSpikers = 2
activePulsars = 2
activeEnemyUnits = 4
activeFlipperUnitsIncludingLatentCargo = 0
```

All Tanker/Spiker/Pulsar minima and maxima are satisfied.

Expected after correction:

```
ordinary Flipper is NOT selected
```

If no other ROM-allowed ordinary species is available, selector result should follow the ROM-equivalent no-selection behavior.

Do not expect Flipper merely because physical capacity remains.

---

# Minimum-satisfaction tests

Protect required minima:

## Tanker

When active Tanker count is below 1:

- Tanker remains required/selectable.

## Spiker

When active Spiker count is below 1:

- Spiker remains required/selectable.

## Pulsar

When active Pulsar count is below 2:

- Pulsar remains required/selectable.

## Flipper

`MinimumFlippers == 0` means:

- ordinary Flipper never becomes a minimum-required choice.

Do not alter Spiker/Tanker/Pulsar priority merely to remove Flipper.

---

# Tanker cargo preservation

Level 20 Tanker remains:

- exactly one active constraint;
- two Flipper cargo identities;
- cargo identities separate from original supply;
- cargo release visible as Flippers;
- cargo re-entry preserved;
- cargo ownership/ordinal preserved;
- existing `$24` route preserved;
- Super Zapper and shot release preserved.

The correction must not remove visible cargo Flippers.

Add or retain tests proving:

- two cargo identities still exist;
- cargo is still Flipper type;
- cargo does not count as ordinary original Flipper selection;
- cargo availability still interacts with max-Flipper accounting as currently intended.

---

# Terminal Spiker conversion preservation

Preserve existing terminal:

```
Spiker → Tanker with two Flipper cargo
```

where currently supported by the Level 20 candidate.

Do not classify those cargo Flippers as ordinary direct selections.

Add/retain identity tests proving:

- original Spiker identity continuity;
- converted Tanker representation;
- cargo ownership;
- ordinary supply remains unchanged;
- cargo Flippers remain cargo.

---

# Death/re-entry preservation

Do not reroll an already committed identity merely because ordinary initial Flipper selection is removed.

Preserve:

- ordinary species identity where current project architecture does so;
- cargo identity ownership;
- cargo Flipper type;
- unresolved re-entry;
- death reconstruction;
- ledger accounting.

Add regression coverage where existing Level 20 tests expose this seam.

---

# Random selection

Preserve Level 20 random behavior among ROM-eligible remaining ordinary species.

Do not replace random selection with a hand-authored fixed sequence.

Do not attempt to make every fresh Level 20 wave composition identical.

The correction removes an invalid candidate species; it does not eliminate randomness.

Use current project random seam.

---

# Seed behavior

Do not modify:

- `Random.Shared` normal startup;
- recording-embedded deterministic seed;
- explicit test seeds;
- direct/natural RNG stream behavior.

Only the selector's eligible candidate set should change.

---

# Level 20 valid candidate species after minima

Trace the corrected selector and document which ordinary species may remain candidates after required minima are satisfied under each active-count state.

Do not assume all Tanker/Spiker/Pulsar species remain available when at maxima.

The selector must still respect availability and physical capacity.

---

# No broad final-composition claim

Do not claim that the correction proves an exact fixed 23-identity composition.

The audit established dynamic active selection semantics, not one static final species tuple.

Tests should prove:

- invalid ordinary Flipper direct selection is gone;
- allowed species stay within ROM bounds;
- supply/identity accounting remains valid.

Do not hard-code a final Flipper/Tanker/Spiker/Pulsar total unless the ROM directly establishes it.

---

# Level 20 candidate tests

Add bounded tests covering:

- `MinimumFlippers == 0`;
- no minimum-required ordinary Flipper;
- no remaining random ordinary Flipper;
- no Flipper-only fallback;
- Tanker minimum 1;
- Spiker minimum 1;
- Pulsar minimum 2;
- Fuseball remains absent;
- active maxima respected;
- physical envelope respected;
- cargo preserved;
- original supply remains 23;
- selector can legitimately return no type when only zero-min species remain;
- deterministic random selection among valid nonzero-min species;
- direct/natural production configuration unchanged.

Do not rewrite accepted earlier-level tests.

---

# Level 20 Spiker envelope freeze

Do not alter the newly validated narrow Spiker candidate:

- `RomNearRim` Level 20 strategy;
- `$D0` / `1.5f`;
- `$E0` starting Spikes;
- near-rim envelope;
- ordinary destroyability;
- projectile lead;
- lane selection;
- pending behavior;
- terminal conversion.

Run focused Level 20 Spiker tests after selector correction to prove no incidental change.

---

# Level 20 presentation freeze

Do not modify:

- Shape 4;
- Level 4↔20 projection equivalence;
- calibration;
- palette;
- HUD;
- entity rendering.

Run only focused presentation coverage if selector changes touch shared initialization unexpectedly.

---

# FAIL-FAST VALIDATION ORDER

Follow this order.

## Gate 1: focused selector tests

Run the new Level 20 selector tests.

Require the deterministic former-Flipper-only state to return no ordinary Flipper.

## Gate 2: Level 20 composition/configuration tests

Run Level20ProductionTests and related wave/ledger/cargo tests.

## Gate 3: Level 20 Spiker envelope freeze

Run the narrow Level 20 Spiker policy tests.

Any Spiker candidate regression is a STOP condition.

## Gate 4: accepted-contract tests

Run bounded earlier-level selector/admission/ledger tests.

If an accepted Levels 1–19 expectation changes:

STOP.

Do not edit the test.

## Gate 5: 32-checkpoint campaign profile — EARLY HARD GATE

Run:

`TEMP/GameplayRecordings/lvl1-16.json`

against:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Require:

- all 32 checkpoints exact;
- final 35,350 frames;
- `RecordingCompleted`;
- Level 17 Playing;
- score 134039;
- lives 9;
- profile unchanged;
- recording unchanged.

Any mismatch:

STOP immediately.

Do not regenerate profile.

## Gate 6: Level 17-origin recording

Require accepted current result:

- 2,609 frames;
- RecordingCompleted;
- Level 18 PlayerDying;
- score 8175;
- lives 8.

## Gate 7: broader focused validation

Run relevant Level 20/shared wave/identity/completion tests.

## Gate 8: full suite

Run complete solution tests with explicit hang timeout.

## Gate 9: Release build

Fresh non-incremental Release build.

Require zero errors; report warnings exactly.

## Gate 10: whitespace

Run:

`git diff --check`

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Campaign profile immutability

Do not modify:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Do not modify:

`TEMP/GameplayRecordings/lvl1-16.json`

The Level 20-only correction should have zero effect on all 32 checkpoints.

---

# Manual Level 20 handoff

Do not launch the game.

After all automated validation passes, provide:

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Optional natural transition:

```
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

Neutral observation checklist:

- Observe overall Level 20 enemy composition without targeting a preconceived count.
- Observe that visible Flippers can still appear through Tanker cargo.
- Observe Tanker cargo releasing Flippers normally.
- Observe Tanker, Spiker, and Pulsar population behavior remaining natural.
- Observe Fuseballs remaining absent.
- Observe Spiker near-rim behavior remaining correct.
- Observe starting Spikes and dynamic Spike interaction remaining correct.
- Observe firing pressure remaining natural.
- Observe wave completion remaining normal.
- Observe direct and natural Level 20 startup.
- Observe no obvious regression in Levels 1–19.

Do not ask Neal to count enemies manually.

Do not request replies to individual checklist items.

State:

> Automated Level 20 ordinary-Flipper selection correction is complete. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not update durable documentation to claim Level 20 acceptance.

Code comments may document the Level 20 zero-minimum ROM selection semantic if necessary for maintainability.

Durable behavioral documentation waits for manual acceptance/final closeout.

Do not stage, commit, or push.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-ordinary-flipper-selection-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`

Do not stage, commit, or push.

---

# Supersedes metadata

Include near the top of the report:

## Supersedes

- the Level 20 candidate assumption that positive Flipper availability below maximum makes ordinary original Flipper a valid remaining random choice.

## Does not supersede

- `min_flippers = 0`;
- `max_flippers = 4`;
- original supply 23;
- Tanker cargo two Flippers;
- Tanker 1–1;
- Spiker 1–2;
- Pulsar 2–2;
- Fuseball 0–0;
- Level 20 Spiker envelope candidate;
- Shape 4 presentation;
- Levels 1–19 accepted behavior;
- campaign profile.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. authority/freshness classification
5. supersedes/does-not-supersede
6. frozen compatibility zone
7. ROM mismatch authority
8. selector design before correction
9. corrected Level 20 semantic rule
10. ordinary-versus-cargo identity boundary
11. supply preservation
12. species parameter preservation
13. minimum-satisfaction behavior
14. remaining-selection behavior
15. one-available-species behavior
16. deterministic mismatch-state test
17. random-selection preservation
18. Tanker cargo preservation
19. terminal-conversion cargo preservation
20. death/re-entry preservation
21. Level 20 Spiker-envelope freeze
22. Level 20 presentation freeze
23. production files changed
24. tests added/changed
25. focused selector result
26. Level 20 production result
27. Spiker freeze result
28. accepted-contract result
29. campaign-profile result
30. first mismatch details if any
31. Level 17-origin recording
32. broader focused result
33. full-suite result
34. Release-build result
35. `git diff --check`
36. profile unchanged
37. recording unchanged
38. evidence classifications
39. manual launch command
40. neutral observation checklist
41. manual acceptance status
42. final Git/worktree state
43. stage/commit/push: none
44. Level 21+ untouched
45. recommended next step

Do not abbreviate because validation passes.

---

# Stop conditions

STOP rather than guess if:

- correction affects Levels 1–19;
- removing ordinary Flipper makes Level 20 selector unable to represent pending supply safely;
- supply 23 cannot resolve;
- Tanker cargo is suppressed;
- Spiker/Pulsar/Tanker minima regress;
- Level 20 Spiker envelope changes;
- campaign profile differs;
- profile regeneration would be required;
- recording differs;
- identity/completion becomes inconsistent;
- a fixed sequence would be required to avoid Flipper;
- commands stall or security blocks validation.

Do not broaden scope.

---

# Completion criteria

Complete only when:

- Level 20 no longer directly selects ordinary original Flipper;
- zero-minimum ROM semantics are represented correctly;
- 23 original supply remains intact;
- Tanker cargo Flippers remain intact;
- Tanker/Spiker/Pulsar parameters remain intact;
- Fuseballs remain absent;
- random selection among legitimate species remains;
- no fixed final composition is invented;
- Level 20 Spiker envelope remains unchanged;
- Levels 1–19 remain frozen;
- all 32 campaign checkpoints match;
- recordings remain unchanged;
- profile remains unchanged;
- focused and full tests pass;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- nothing is staged/committed/pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-ORDINARY-FLIPPER-SELECTION-CORRECTION-COMPLETE