# Level 31 Serialized Enemy-Admission Investigation

Date: 2026-12-03

## Executive summary

**LEVEL 31 ADMISSION DEFECT CAUSE IDENTIFIED — READY FOR BOUNDED CORRECTION.**

The manual failure reproduces through `TempestGame` production initialization,
Egg release/approach, selector dispatch, hatch admission, and the production
Spiker resolution path. Level 31 sets both
`UsesLevel11ParameterDevelopmentBaseline` and `UsesLevel31RomWavePolicy`.
`CreateLevel3MixedEnemy` checks the Level 11 baseline first, so Level 31 never
reaches `Level31WaveSelection.SelectOriginalType`.

The Level 11 selector forces a Spiker while fewer than two are active. The
Level 31 production guard separately rejects a Spiker when one is already
active (`MaximumSpikers = 1`). Rejected Eggs remain unselected and wait; when
the active Spiker is destroyed, the next identity is again selected as a
Spiker. This causes the observed serialized sequence. It is not a one-slot,
Egg-timer, or physical-capacity defect.

No production code or permanent test was changed. The temporary diagnostic
test was removed. The bounded trace stopped after establishing the repeated
Spiker and identity transition; it did not run the full 31-identity wave.

## Authority, status, and scope

- Neal's reported manual Level 31 failure is the primary discrepancy authority:
  repeated single Spikers, with other configured species absent until late.
  This report does not claim independent arcade observation.
- The [2026-12-02 Level 31 implementation report](./2026-12-02-bounded-level31-implementation-report.md)
  is historical candidate evidence only. Its manual-acceptance-pending status
  is superseded by Neal's current `FAIL`; its selector assumptions were
  checked against current production rather than defended.
- The accepted Level 30 behavior and configuration in the
  [behavior spec](../../TEMPEST-BEHAVIOR-SPEC.md#L4407) and
  [development notes](../../TEMPEST-DEVELOPMENT-NOTES.md#L5457) were used as
  the bounded A/B control. Levels 1-30 remain frozen; Level 31 is candidate
  scope; Level 32+ remains unsupported.
- `MaximumPulsars = 4` and `MaximumFuseballs = 1` were not changed or reopened.
- No MAME or interactive game was launched. No Spiker, Tanker, Pulsar, or
  Fuseball fundamental behavior and no speed behavior was investigated.
- Current start state was `master` at
  `87d5853412f65b584d169d0b0b5d6afaa0b662cc`, tracking `origin/master`.
  The index was empty. The worktree was already substantially dirty, including
  the untracked Level 31 candidate source/test and other tracked and untracked
  project work. All pre-existing work was preserved; no files were staged,
  committed, or pushed.

## Diagnostic and reproduction

A temporary test drove direct-start Levels 30 and 31 through
`TempestGame.RunOneStep`; it did not construct enemies directly. It exercised
the production Egg and factory path
([`HatchEggs`/`CreateLevel3MixedEnemy`](../../src/Tempest.Game/TempestGame.cs#L950),
[`Level` Egg lifecycle](../../src/Tempest.Game/Levels/Level.cs#L20)).
The test used seeded `Random` instances and stopped at the first Spiker,
destroyed that Spiker through its production zap-resolution update, and
captured the next admitted original. A second bounded observation waited 100
ticks on Level 31 to inspect blocked Eggs before resolving the Spiker.

**Focused diagnostic: PASS — two bounded executions, each 1/1; both levels exercised.**

### Startup and observed state

| State | Level 30 accepted control | Level 31 candidate |
|---|---:|---:|
| Displayed / effective / progression / board | 30 / 30 / 29 / 13 | 31 / 31 / 30 / 14 |
| Ordinary identities / unresolved at startup | 29 / 29 | 31 / 31 |
| Initial Eggs / reserve | 4 / 25 | 4 / 27 |
| Active actors / physical slots free at startup | 0 / 7 | 0 / 7 |
| First observed active Spiker | tick 180, original ID 3 | tick 42, original ID 0 |
| State when first Spiker observed | F2 / T0 / S1 / P1 / B1; 2 physical slots free | F0 / T0 / S1 / P0 / B0; 6 physical slots free |
| Spiker destruction | ID 3 became `Destroyed`; unresolved 28 → 27 | ID 0 became `Destroyed`; unresolved 31 → 30 |
| Next new original admitted | ID 4, Spiker, after 147 steps; other species remained concurrently active | ID 1, Spiker, after 10 steps; it was the only active actor |

`F/T/S/P/B` denotes active Flippers/Tankers/Spikers/Pulsars/Fuseballs.
Level 30's two active Flippers were counted as physical units; Tankers reserve
two physical units when present.

On the additional Level 31 wait, one Spiker remained active while six physical
slots were free and multiple ordinary Eggs existed. After 100 more steps there
were 15 Eggs in flight, including two `ReadyToHatch` Eggs; all were still
`Unselected/Egg`. The bounded run then destroyed Spiker ID 0. Its identity
became terminal, and the next distinct identity, ID 1, entered as a Spiker.
The same behavior was observed in the matched immediate-destruction comparison.

## Required Level 30 / Level 31 A/B comparison

| Stage | Level 30 accepted | Level 31 candidate | First meaningful difference? |
|---|---|---|---|
| Startup ledger | 29 unresolved; IDs 0-3 begin as Eggs; 25 in reserve; all unselected | 31 unresolved; IDs 0-3 begin as Eggs; 27 in reserve; all unselected | Only the configured supply differs; both start with four Eggs and seven free physical slots. |
| Species eligibility / dispatch | `Level30WaveSelection` is reached. Its required set reflects the active Level 30 minima. | Level 31 has its own bounds, but the Level 11 baseline branch intercepts selection first. Level 11 does not consider Pulsars and has `MinimumSpikers = 2`. | **Yes — wrong selector dispatch at the production factory.** |
| First selector result | The live selector admitted multiple species during the bounded trace; by tick 180 active Pulsar, Fuseball, Spiker, and two Flippers were present. | The factory's Level 11 selector returns Spiker while active Spikers are below two; original ID 0 was committed as Spiker. | **Yes — Level 31's own selector is bypassed.** |
| Active count / concurrency | Multiple active units coexist; 2 physical slots remained free at the captured state. | One active Spiker, 6 physical slots free; active-count limit is 6, physical envelope is 7. | **Yes — species-specific rejection, not global concurrency.** |
| First Spiker destruction | ID 3 became `Destroyed`; ID 4 later became an active Spiker while other species remained active. | ID 0 became `Destroyed`; unresolved identities decreased by one; it was not returned to reserve. | Identity resolution itself is functioning in both levels. |
| Next admission | Distinct ID 4 became Spiker after 147 steps; other species remained concurrently present. | Distinct ID 1 became Spiker after 10 steps; it was the only active actor. | **Yes — Level 31 repeats the forced minimum after active Spiker count returns to zero.** |
| Repeated-Spiker state | Not serialized; other species and cargo Flippers were active before and after the Spiker resolution. | At one active Spiker, ready Eggs are retried, receive Spiker from the wrong selector, then fail the Level 31 one-Spiker guard and remain unselected Eggs. After destruction, the next identity is admitted as Spiker. | **Yes — selector minimum and admission maximum conflict.** |
| Late Tanker transition | Not reached; unnecessary for the Level 31 first-divergence finding. | The production conversion path is conditionally described below; the reported late event was not replayed to completion. | Conditional source path identified; the specific manual event was not independently reproduced. |

## Selector, admission, and first divergence

### Configuration and selection index

Level 31's current configuration is displayed/effective level 31,
progression index 30, and Board index 14. The selector consumer does not
calculate a selector row from those numeric indexes: it dispatches on policy
flags. The problem is the overlapping flags in
[`Level31Production`](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L1315):
both the Level 11 parameter baseline and Level 31 wave policy are enabled.
No displayed/effective/progression/Board index mismatch was found.

### First incorrect branch

In [`CreateLevel3MixedEnemy`](../../src/Tempest.Game/TempestGame.cs#L987),
the branch for `UsesLevel11RomWavePolicy ||
UsesLevel11ParameterDevelopmentBaseline` at lines 1187-1200 precedes the
Level 31 branch at lines 1347-1359. Level 31 therefore calls
`Level11WaveSelection.SelectOriginalType`, not
`Level31WaveSelection.SelectOriginalType`.

The Level 11 selector immediately returns Spiker whenever
`activeSpikers < MinimumSpikers` and a Spiker is available; its minimum is 2,
maximum 3, Pulsar minimum/maximum are 0, and Fuseball minimum/maximum are 1.
This forced Spiker result occurs before its Tanker/Fuseball required checks.
With zero active Spikers, a deterministic minimum-choice comparison returned
`L11=Spiker`; Level 31's own selector returned `Pulsar` from its applicable
minimum set. With one active Spiker, the same comparison again returned
`L11=Spiker`, while the Level 31 selector returned `Pulsar`. Those direct
selector comparisons are diagnostic inputs/outputs; the production result
was independently confirmed by the live admitted actor and its ledger state.

Level 31's own selector correctly uses its configured active-count minima and
maxima (including Spiker 1-1, Pulsar 1-4, and Fuseball 1-1); it is not invoked
on this path. Its 1-1 Spiker bounds do not encode a one-total-Spiker limit:
the selector compares active species counts. After a Spiker is destroyed, an
active count of zero can make Spiker eligible again, but the proper Level 31
selector also considers its other unsatisfied minima. The defect is that the
Level 11 selector forces Spiker until two are active while the Level 31
admission guard allows at most one.

After selection, the Level 31 Spiker check at
[`TempestGame.cs`](../../src/Tempest.Game/TempestGame.cs#L1480) rejects
admission when `spikers.Count >= MaximumSpikers`. This return occurs before
the ledger commits the Egg as a Spiker. The blocked identity consequently
remains `Unselected/Egg`; it is not consumed, recycled, or rewritten as a
Spiker obligation. When ID 0 is destroyed, the active count returns to zero
and distinct unresolved ID 1 is selected and committed as Spiker.

## Concurrency, Eggs, and identity accounting

- Level 31 starts with four ordinary Eggs and 27 original identities in
  reserve. The production ledger assigns IDs to each released Egg.
- The production Egg release path periodically releases batches; the
  `MaximumActiveEggs` value does not serialize this production-ledger path.
  `HatchReadyMixedEnemies` attempts every ready Egg; a factory `null` leaves
  that Egg in place.
- The Level 11 baseline's global active-count guard permits up to six active
  enemies, with a seven-slot physical envelope. At the captured one-Spiker
  state, six physical slots remained free and multiple Eggs were waiting.
  The admission timer, physical slots, and global active limit were not the
  blocking gates.
- `UpdateLevel3MixedEggs` permits multiple approaching Eggs; the test observed
  multiple ready/waiting Eggs. It does not impose a one-active-actor policy.
- Selector minima/maxima are evaluated from current active counts, not from
  an unresolved-per-species ledger total. The ledger accurately recorded ID 0
  as `Destroyed`; ID 1 remained a separate Egg identity until its admission.
- A Spiker destroyed through the production zap-resolution path is terminal.
  The repeated identities therefore represent distinct originals, not reuse
  of one unresolved identity.

## Tanker transition and cargo disposition

The full late-wave event was intentionally not simulated after the first
causal state was established. Current source does contain a Level 11-derived
terminal conversion path, which Level 31 reaches because its baseline flag is
enabled:

1. A retreating Spiker is restarted with the same identity while generic
   original obligations remain.
2. When no generic reserve/Egg obligations remain, the shared Level 11
   conversion condition converts that active Spiker's **same original ID**
   to Tanker, and the ledger allocates its two cargo identities.
3. If the Spiker is instead destroyed, the zap-resolution branch marks that
   ID destroyed and skips retreat conversion.

Thus a final Spiker that naturally reaches the terminal retreat boundary can
become a Tanker (Possibility A, same identity); a Spiker destroyed through the
kill path cannot become that Tanker. The bounded test did not reach zero
pending obligations or replay Neal's late event, so the exact event in the
manual session remains **not independently established**; the visual sequence
alone was not used to infer conversion.

The Tanker cargo path is separate from the admission defect. Production
validates a two-Flipper release; player-shot destruction queues both cargo
identities for activation and creates the two cargo Flippers. This confirms
the configured normal release path at source level, not by a new cargo
simulation. No cargo movement was investigated.

## First divergence and bounded correction readiness

**First divergence:** Level 31's overlapping Level 11 baseline flag selects
the Level 11 admission algorithm before the Level 31-specific selector is
considered. Its two-Spiker minimum conflicts with the Level 31 maximum-one
post-selector gate, producing one-at-a-time Spiker admission and leaving
other Egg identities unselected.

**Affected seam:** selector dispatch inside `CreateLevel3MixedEnemy`.

**Expected correction surface:** make Level 31's admission selector take
precedence for Level 31 without removing the Level 11 parameter baseline from
other shared behavior that Level 31 deliberately reuses. Keep the manually
verified Level 31 caps unchanged.

**Regression risk:** the selector flags share a factory with accepted
Levels 1-30; Level 15 also uses the Level 11 parameter baseline. A correction
must preserve that baseline's existing consumers and prove Level 30 remains
unchanged. This investigation made no correction.

`LEVEL 31 ADMISSION DEFECT CAUSE IDENTIFIED — READY FOR BOUNDED CORRECTION`

## Separate speed concern

`LEVEL 31 SPEED TRANSLATION — SEPARATE FOLLOW-UP CONCERN.` Neal's report that
enemy climb speed appears consistent across Levels 17-32 was not measured or
investigated here. No speed correction or speed-related configuration change
was made.

## Validation and final disposition

| Check | Result |
|---|---|
| Bounded headless Level 31 production reproduction | **PASS** — one active Spiker; ready Eggs remain unselected; a destroyed original is followed by a distinct Spiker original |
| Matched Level 30 production control | **PASS** — multiple species coexist; two physical slots remained free at the captured snapshot, and post-destruction admission did not serialize the active field |
| Temporary diagnostic test | **PASS — 2 bounded executions, each 1/1**; diagnostic source removed |
| Full 31-identity wave | **NOT RUN** — unnecessary for first-cause identification |
| MAME / interactive game | **NOT RUN** |
| Production or permanent test changes by this investigation | **NONE** |
| `git diff --check` | **PASS** |
| Stage / commit / push | **NONE** |

The pre-existing Level 31 candidate source and permanent candidate tests remain
in the worktree exactly as they were at task start; they are not investigation
changes. No manual game command is provided because this read-only
investigation made no correction and Neal's manual test already established
failure. Proceed only with a separately authorized bounded correction.
