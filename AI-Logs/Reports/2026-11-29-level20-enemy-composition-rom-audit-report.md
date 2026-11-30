# Level 20 Enemy Composition, ROM-Row, and Selection-Variability Read-Only Audit

Date: 2026-11-29

Status: **PARTIALLY VERIFIED - no production correction implemented**

## 1. Executive summary

Level 20 is medium/default effective gameplay level 20. The indexed ROM supply
is 23 ordinary identities and the ROM physical enemy envelope is seven
records. The independently verified active species parameters are Tankers
1-1, Pulsars 2-2, Spikers 1-2, Flippers 0-4, and Fuseballs 0-0. Each
Tanker carries two cargo Flipper identities.

The key distinction is that ROM and C# maxima are not final wave totals. They
bound active or selectable quantities and available physical units. Ordinary
identity supply is separate and remains 23 even though only seven physical
enemy records exist. Species totals can therefore vary through selection,
destruction, reserve return, and Tanker cargo/re-entry.

The most important potential mismatch is ordinary Flipper selection:

- the ROM remaining-selection routine gives random remaining selections only
  to types whose minimum is nonzero;
- Level 20 has `min_flippers = 0`;
- C# `Level20WaveSelection.available` includes ordinary Flippers after
  minima are satisfied;
- C# can therefore add ordinary Flippers in the uniform remaining-choice
  list even when the ROM routine would skip ordinary Flippers.

This is a semantically specific defect candidate, not a conclusion that
Level 20 has the wrong total or that Flippers are too numerous or scarce.

## 2. Prompt preflight

- Exactly one valid standalone `TEMPEST-END-LEVEL20-ENEMY-COMPOSITION-ROM-AUDIT-COMPLETE` token was verified.
- This was a read-only audit.
- Level 20 was the only candidate scope.
- Levels 1-19 remained frozen.
- Level 21+ remained unsupported.
- No production or test modification was authorized or performed.
- No commit or push was authorized or performed.
- No gameplay launch was performed.
- No screenshot or video analysis was performed.
- Historical findings were classified before reuse.
- Neal's subjective concern was used only as an audit trigger.
- Personal scratchpads and incidental editor context were not inspected.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Existing tracked modifications were present in campaign, presentation,
  Level 20, and test files.
- Existing untracked Level 20 selectors, tests, reports, prompts, and
  protected local reference material were present.
- Protected TEMP, UserData, Videos, gameplay recordings, screenshots, and ROM
  assets were not modified or inspected.

## 4. Current checkpoint

The current checkpoint agrees with the requested scope:

- Levels 1-19 are accepted and frozen.
- Level 20 is candidate.
- Level 20 presentation and general gameplay are not known to be defective.
- Level 20 Spiker envelope, speed, eligibility, and destroyability are
  candidate-corrected but not manually accepted.
- Level 20 composition remains a neutral audit topic.
- Level 21+ is unsupported.

## 5. Neutral manual audit trigger

Neal perceives that enemy types or quantities may differ from the arcade or
remain constant across repeats, but has identified no specific excess,
shortage, wrong species, exact total, or fixed-versus-variable rule. That
perception was not converted into a target.

## 6. Authority/freshness classification

- **CURRENT:** `.github/copilot-instructions.md`, the current checkpoint,
  the narrow-Spiker implementation and frozen-controls reports.
- **CURRENT:** `2026-11-29-authority-freshness-regression-hardening-report.md`
  for process and evidence rules.
- **CURRENT:** implementation report for the unrelated 2026-11-29 Spiker
  envelope correction.
- **HISTORICAL ONLY:** the earlier composition conclusions in the 2026-11-26
  ROM investigation, because they are hypotheses requiring re-verification
  against current source and ROM control flow.
- **CURRENT CANDIDATE:** `Level20WaveSelection.cs`,
  `LevelConfiguration.Level20Production`, and `Level20ProductionTests`.
- **ROM-BACKED:** effective level, table payloads, consumer control flow,
  supply, and active species ranges established below.
- **PROJECT TRANSLATION:** C# physical-slot accounting and active-actor
  semantics that are not literal ROM storage representations.

## 7. Level 20 indexing

The independent arithmetic is:

```text
Displayed level         = 20
Progression index       = 19
ROM curlevel            = $13
Effective one-based lev = $14 = 20
Cycle zero-based        = (lev - 1) / 16 = 19 / 16 = 1
Cycle-local position    = ((lev - 1) & 15) + 1 = 4
Zero-based remap index  = (lev - 1) & 15 = 3
```

The ROM parameter routines use effective `lev`, not the displayed geometry
level and not a separate tube/palette index. At `$9607`, table entries use
one-based level ranges or cycle-local predicates according to the jump-table
encoding at `$968f-$969b`.

Relevant independent indices:

- Shape: cycle-local remap index 3, canonical shape 4.
- Palette: cycle index 1, palette block 1.
- Spike-height table: cycle-local position 4, raw `$E0`.
- Effective composition/supply: effective level $14 / 20.
- Tanker/Spiker/Pulsar/Flipper/Fuseball parameter tables: effective level $14.

## 8. ROM composition tables/consumers

Primary local source locations:

- Table definitions: ROM source lines around `min_*`, `max_*`, `avl_*`,
  `n_*`, `wave_spikeht`, and `wave_enemies`.
- Table computation and pointer dispatch: `$9607-$9675`.
- Level-parameter jump encoding: `$968f-$969b`.
- Wave initialization: `set_enm_and_spikes` at `$9234-$9245`.
- Pending/enemy-slot initialization: `$9246-$926e`.
- Supply/hard/medium difficulty adjustment: `$9359-$937a`.
- Wave-supply table: `9607_4f` at source lines `$2840-$2848`.
- Species availability/minimum selection: `$99a5-$9a82`.
- Single-type creation/remaining selection: `$9a87-$9aee`.
- Tanker cargo and remaining species dispatch: `$9abb-$9acf`.

## 9. Total original supply

Medium/default effective Level 20 resolves `wave_enemies` to decimal 23 from
the `08 41 50 23 01` range.

- Base: 23
- Level/cycle increment: no later-cycle Level 20 increment is shown in this
  entry; the entry is explicit for levels 41-50 decimal.
- C# medium: 23
- Tanker cargo: excluded from original supply
- Starting Spikes: excluded from original supply
- Pulsars/Spikers: ordinary original identities, not cargo or lane state
- Terminal conversion: does not create a new ordinary identity obligation;
  it is a reconstruction/terminal routing of existing supply

Confidence: **HIGH** for 23 original identities. The ROM source table and C#
configuration agree. The medium/difficulty adjustment path does not change
the 23 medium value in the Level 20 range.

## 10. Physical envelope

The ROM table `9607_4b` resolves `max_enm = 6` for levels 1-99, meaning
indices 0 through 6 exist: an exact seven-slot physical envelope.

- Eggs occupy physical/approaching record state.
- Active Eggs count toward the same constrained admission state.
- Approaching Eggs are separately bounded by C# to two.
- Tanker latent cargo is not a Tanker original identity, but it consumes
  carrier plus child/release capacity in C# unit accounting.
- Active cargo occupies/re-enters the Flipper namespace after release.
- Starting Spikes are lane state and do not occupy enemy records.
- Enemy bullets are separate shot records and do not consume enemy slots.
- Different species use different original and physical-unit interpretations;
  a Tanker is a carrier plus two cargo identities in C# accounting.

Confidence: **HIGH** for seven records and **MEDIUM** for exact ROM active
Egg/cargo unit semantics because C# uses a project translation rather than
6502 storage layout.

## 11. Species eligibility

| Species | ROM minimum | ROM maximum | Eligibility |
|---|---:|---:|---|
| Flipper | 0 | 4 | Eligible, no required minimum |
| Tanker | 1 | 1 | Eligible, exactly one active constraint |
| Spiker | 1 | 2 | Eligible, 1-2 active |
| Pulsar | 2 | 2 | Eligible, exactly two active |
| Fuseball | 0 | 0 | Ineligible |

Raw/effective C# values agree:

```text
Flipper minimum 0, maximum 4
Tanker minimum 1, maximum 1
Spiker minimum 1, maximum 2
Pulsar minimum 2, maximum 2
Fuseball minimum 0, maximum 0
```

A dormant parameter does not mean eligibility. Here, the Fuseball maximum zero
and no C# Fuseball selection exist, so it is inactive. Zero Flipper minimum
means no required minimum, not ineligibility, because the separate Flipper
maximum is 4.

## 12. Species min/max

ROM comments define:

- `min_*`: desired minimum active/resolved counts used to force creation.
- `max_*`: number at which enemy creation stops creating that corresponding
  type.
- `avl_*`: available count for each type based on maxima and active counts.
- `n_*`: active counts of the species.

Therefore, the values are primarily dynamic selection bounds, not final exact
totals over all 23 original identities. C# expresses the same concept as
active Tanker/Spiker/Pulsar counts and active/latent Flipper units.

## 13. Min/max semantic meaning

For Level 20:

- Tanker: maintain exactly one active identity under the current availability
  accounting.
- Pulsar: maintain exactly two active identities.
- Spiker: maintain one required and at most two active identities.
- Flipper: no minimum; stop ordinary/latent unit selection at four units.
- Fuseball: no availability.

The C# selector builds:

1. `required` choices for species below a minimum.
2. `available` choices for species below maxima.
3. Uniform selection only if no minimum remains.

This is a semantic C# translation, not a literal copy of 6502 table storage.

## 14. Minimum-satisfaction algorithm

ROM `$99a5-$9a82`:

1. Compute each species availability.
2. Count Tanker cargo as enemy-type units.
3. Limit each type by remaining physical capacity.
4. Count types with availability.
5. If none, return no enemy.
6. If exactly one is possible, create it if its minimum is unsatisfied.
7. In the hard/multiple case, scan species for unsatisfied minima and create
   one of the first unsatisfied eligible type.
8. Only after minima are satisfied use the remaining random selection path.

Level 20 therefore has required Tanker, Pulsar, and Spiker admission. C# uses
the same broad rule: required choices override available choices until active
counts meet their minima.

## 15. Remaining-selection algorithm

The ROM after minima:

- first has a special Spike-height branch if both Spiker and Tanker
  availability remain;
- otherwise reads `pokey2_rand`, masks two random bits, starts at a species,
  and scans at most one full species list;
- but it tests only species with nonzero `min_*` values;
- it also requires `avl_* > 0`;
- a failed species attempt changes the next species in the scan, not a
  species minimum.

For Level 20, the random remaining scan considers Tanker, Pulsar, and Spiker
because those minima are nonzero. It does not include ordinary Flippers,
whose minimum is zero, in that remaining loop.

C# instead adds `Level3OriginalType.Flipper` to `available` whenever
`activeFlipperUnitsIncludingLatentCargo < 4` and a slot is available, then
uniformly chooses among Tanker/Spiker/Pulsar/Flipper in `available`.

This is a **potential ROM/C# semantic mismatch**. Exact Flipper activation
total and random weighting require a full seed-input audit, but ordinary
Flipper inclusion is clearly more permissive in C#.

## 16. Fixed-versus-variable conclusion

- Total original supply: fixed at 23 for medium Level 20.
- Species active totals: variable within ROM bounds.
- Species original totals: variable over the whole wave/re-entry lifecycle,
  not directly proved by static min/max values.
- Admission order: variable and state-dependent.
- Lane selection: variable.
- Timing: variable.
- Tanker cargo: fixed two Flipper cargo identities for the current carrier
  configuration.
- Terminal conversion: state-dependent, not additional supply.

Conclusion: **some species are fixed and others vary**. Tanker and Pulsar
active constraints are exact; Spiker is 1-2; Flipper is 0-4 active/unit
bounded; Fuseballs are absent.

## 17. ROM random-state behavior

The ROM uses hardware/random registers, including `pokey1_rand` and
`pokey2_rand`, for lane selection and species-selection branches.

Species minima are independent of random state. Random state affects:

- remaining choice/order;
- lane choices;
- Tanker cargo/lane details;
- many later actor decisions.

The source does not establish one persistent seeded PRNG. Fresh arcade power
or reset state can differ with hardware random-register state. A repeated
starting state could reproduce a composition only if random state and player
actions coincide. Player actions can indirectly change active counts,
destroyed species, re-entry, and timing.

## 18. C# RNG/seed behavior

- Normal `TempestGame` startup with no injected seed uses `Random.Shared`.
- Normal direct `--start-level 20` and `--level 20` in the no-recording path
  also receive `Random.Shared` unless a different deterministic path supplies
  a seed.
- Recording mode generates `Random.Shared.Next()` and embeds that seed in the
  recording startup configuration.
- Recording/playback reconstructs `new Random(recordingRandomSeed)`.
- Tests commonly pass `new Random(explicitSeed)` or deterministic `Random`
  subclasses.
- The `GameplayStartupConfiguration` seed is used by
  `CreateStartupRandom`.
- A default `Random` constructor is not used for startup except explicit C#
  constructors; the production normal path is system-random.

Repeated fresh C# starts without a recording seed are expected to differ
when random choices are reached. Repeated C# starts with the same explicit
seed and starting configuration consume the same deterministic stream.

Neal's perception of constant composition could come from repeated identical
recordings/seeds or because most visible active composition is constrained,
but that is a hypothesis, not proof.

## 19. natural/direct/test seed comparison

- Direct/natural Level 20 resolve the same `Level20Production`.
- Direct start and natural Level 19→20 initialization do not differ in wave
  configuration.
- Direct/natural RNG state differs by startup stream and prior consumed
  random values:
  - direct start starts the stream at Level 20 initialization;
  - natural Level 19→20 carries the same stream through Levels 19 and 19→20.
- Explicit test seeds start at the test's chosen state.
- Recording playback embeds one seed and replay state.

These differences can alter species choices/order but do not authorize
different wave configuration.

## 20. Total versus visible concurrency

Manual observation cannot reveal all 23 identities simultaneously:

- reserve identities are not active;
- Eggs are approaching/reserve identities;
- active envelope is seven slots;
- Tanker cargo is latent until release;
- enemies can die and release re-entry reserves;
- a destroyed/re-entered unresolved identity can change visible species;
- Super Zapper may destroy active actors and alter timing;
- terminal Spiker conversion can change the visible actor species;
- starting/dynamic Spikes are lane state, not original identities.

This is not treated as an excuse to reject the subjective concern. It is
accounting that must be separated from wave composition.

## 21. Valid composition space

ROM static bounds establish:

```text
Tanker  exact active count: 1
Pulsar  exact active count: 2
Spiker  active range:      1-2
Fuseball exact:            0
Flipper active/unit max:   4
```

A unique total-composition tuple of original identities cannot be safely
enumerated from static min/max tables alone. The ROM:

- has 23 total originals;
- uses dynamic active counts;
- re-enters unresolved identities;
- can select/terminal convert state over time;
- applies physical capacity and Tanker cargo.

Therefore no exact minimum/maximum original-identity Flipper, Tanker, Spiker,
Pulsar, or Fuseball totals are claimed. Exact enumeration would require a
bounded ROM reconstruction or full live-state trace, both outside the
audited ROM consumer evidence and not established by the current C# sampling.

## 22. Bounded C# sampling method

Existing `Level20ProductionTests.SelectorSatisfiesSpikerTankerAndPulsarMinima`
uses:

- explicit seeds 0 through 23;
- `Random(seed)`;
- seven selector admission iterations;
- Tanker cargo units, Spiker, Pulsar, and occupied-unit accounting;
- assertions for one Tanker, one to two Spikers, and exactly two Pulsars.

No production or test source was changed for this audit.

## 23. Bounded C# sampling results

The focused Level 20 test run passed:

```text
Passed: 22
Failed: 0
Skipped: 0
```

Across the test's seed loop:

- every seed 0-23 satisfied the C# Tanker exact count;
- every seed satisfied C# Spiker 1-2;
- every seed satisfied C# Pulsar exactly 2;
- no Fuseball was selected;
- no in-range violation was observed for the bounded seven-admission
  physical/latency sample.

This is not exhaustive proof of 23-original composition. It does not trace
the whole Egg/lifecycle or enumerate final original-identity totals.

## 24. ROM versus C# comparison

Agreement:

- 23 medium originals;
- seven-slot C# ROM-envelope translation;
- Tanker exact 1;
- Pulsar exact 2;
- Spiker 1-2;
- Fuseball absent;
- two cargo Flippers for Tankers;
- direct/natural Level 20 production configuration.

Mismatch candidate:

- C# includes ordinary Flippers in `available` after minima;
- ROM remaining random selection explicitly tries only types with nonzero
  minimum, and Level 20's ordinary Flipper minimum is zero.

This may make C# remaining selection more permissive in original Flippers
than the ROM. Until a live 23-identity ROM-equivalence trace establishes
otherwise, semantic equivalence is **not fully verified**.

## 25. Cargo accounting

- one Tanker is an ordinary identity;
- it carries two distinct cargo Flipper identities;
- cargo is separate from the 23 ordinary supply;
- cargo is counted in C# active/latent Flipper-unit accounting;
- C# cargo release/re-entry uses the shared Tanker cargo ledger;
- the ROM counts Tanker cargo against Flipper availability in the
  availability routine.

Cargo is therefore not included in `OrdinaryEnemySupply = 23`.

## 26. Starting Spikes/accounting separation

The Level 20 Spike-height entry is raw `$E0`; C# maps it to
`28.571428f`. All sixteen lane Spike records receive it. They are lane
state, not ordinary identities and not seven-slot enemy units.

Dynamic Spikers can grow lane Spike state, but that remains separate from
the 23-original ledger.

## 27. Current test audit

The existing Level 20 tests prove:

- Level 20 direct/natural identity and Shape 4 reuse;
- 23 supply;
- seven-slot envelope constants;
- active species ranges;
- starting Spike initialization;
- sample minima for Tanker/Spiker/Pulsar;
- Spiker speed/envelope/destroyability;
- direct/natural configuration parity;
- cargo route and movement;
- Pulsar threshold.

Coverage gaps:

- no exhaustive 23-original identity conservation trace;
- no exact final composition enumeration;
- no ROM-rule test proving that remaining selection excludes ordinary
  Flippers when `minimumFlippers == 0`;
- no live direct/natural composition comparison over bounded explicit seeds;
- no seed range sufficient to represent arcade random-state equivalence;
- no ROM final-total composition oracle.
- no test distinguishes active counts from final original identity totals.

## 28. Field-level confidence table

| Claim | Confidence | Supporting evidence | Unresolved uncertainty / increase confidence |
|---|---|---|---|
| Total original supply 23 | HIGH | ROM `9607_4f`, C# `OrdinaryEnemySupply` | Full medium/hard difficulty consumer trace would increase confidence |
| Physical envelope seven | HIGH | ROM `9607_4b`, C# seven-slot constant | Exact Egg/cargo unit alias semantics |
| Flipper eligibility/range | MEDIUM | ROM min0/max4, C# selector | Whether remaining Flippers are ever ROM-created; trace or live ROM oracle |
| Tanker eligibility/range | HIGH | ROM min1/max1, C# exact1 | Cargo/active accounting timing |
| Spiker eligibility/range | HIGH | ROM min1/max1-2, C# 1-2 | Final original identity count vs active range |
| Pulsar eligibility/range | HIGH | ROM min2/max2, C# exact2 | Dynamic re-entry and final identity counts |
| Fuseball absence | HIGH | ROM min0/max0, C# no Fuseball | No live source state issue |
| Cargo type/count | HIGH | ROM cargo tables, C# one Tanker/two cargo | Terminal and re-entry timing |
| Min/max interpretation | HIGH | ROM comments and `$99a5` routine | Exact final identity semantics |
| Remaining-selection algorithm | MEDIUM | ROM `$9a61-$9a82`, C# `available` | Full live trace for all random states |
| Fixed-versus-variable conclusion | HIGH | ROM supply fixed, active maxima and random path variable | Exact composition tuple space |
| C# ROM-row correctness | HIGH | Effective level and table ranges agree | One possible remaining-selection mismatch |
| C# semantic equivalence | LOW/MEDIUM | Minima/supply generally agree | Ordinary Flipper remaining selection mismatch |
| Direct/natural parity | HIGH | Both use `Level20Production` | RNG stream state difference only |

## 29. Unresolved uncertainties

- Does the ROM ever create ordinary Level 20 Flippers through an alternate
  branch despite `min_flippers = 0`?
- Does C# ordinary Flipper inclusion overrepresent an allowed active species,
  or does C# count active units in a way that exactly corresponds to ROM
  availability?
- What exact tuple of 23 original identities can occur over destruction and
  re-entry?
- Is the ROM's remaining random selection fixed, weighted, or only
  minimum-type rotation under a hardware random seed?
- How many unique compositions are reachable for fresh repeated plays?

## 30. Mismatch classification

## LEVEL 20 COMPOSITION PARTIALLY VERIFIED

The fixed supply and tested species bounds are verified. The remaining
ordinary-Flipper selection path remains semantically unresolved and differs
between ROM control flow and C# `available` construction.

## 31. Exact mismatches if any

One mismatch candidate is established:

- `Level20WaveSelection.SelectOriginalType` adds `Level3OriginalType.Flipper`
  to the remaining `available` choices whenever active/latent Flipper units
  are below 4.
- ROM routine `$9a61-$9a82` random remaining selection only tries species
  whose `min_*` is nonzero.
- Level 20 ordinary Flipper minimum is zero.

This may introduce an ordinary Flipper choice that ROM remaining selection
does not make.

No mismatch is established for 23 supply, Tanker, Pulsar, Spiker, Fuseball,
Tanker cargo, or direct/natural configuration.

## 32. Smallest future correction seam

If live trace proves the mismatch, the smallest future seam is in
`Level20WaveSelection.SelectOriginalType`: control ordinary Flipper inclusion
with an explicit semantic ROM rule rather than generic remaining `available`
behavior.

It should not change existing earlier-level selectors unless shared evidence
shows the same defect. Level 20 can opt into a corrected available-species
rule while preserving the frozen Levels 1-19 configuration.

## 33. Frozen-level implications

No frozen Level 1-19 change is recommended. If ordinary remaining selection
is changed, it should be Level 20-specific or demonstrated as a shared
mechanism defect before reopening accepted levels.

## 34. Files/resources inspected

- `.github/copilot-instructions.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`
- `AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Levels/Level.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `Reference/arcade/Tempest Rom Source code.md`

## 35. Commands/calculations

Commands:

```text
git --no-pager status --short --branch
git --no-pager diff --stat -- [project exclusions]
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Level20ProductionTests" --no-restore
```

Key arithmetic:

```text
20 - 1 = 19 = $13
$13 + 1 = $14 = effective 20
(20 - 1) / 16 floor = cycle 1
((20 - 1) & 15) + 1 = cycle-local 4
```

## 36. production changed: no

No production file was changed.

## 37. tests changed: no

No test file was changed.

## 38. docs changed: no

No durable documentation was changed.

## 39. recordings changed: no

No gameplay recording or protected media was changed.

## 40. stage/commit/push: none

No staging, commit, or push occurred.

## 41. Level 20 acceptance status

Level 20 remains pending manual acceptance. The composition audit is not a
request to tune or alter the wave.

## 42. Level 21+ untouched

Level 21+ remains unsupported and unmodified.

## 43. Recommended next step

Run a bounded live ROM/C# state-trace or a small, read-only C# 23-identity
seed simulation that traces final original-identity totals and ordinary
Flipper selections. It should focus on the one candidate mismatch above.
Do not tune, change, or add diagnostics until that trace establishes an exact
ROM behavior and a concrete C# mismatch.
