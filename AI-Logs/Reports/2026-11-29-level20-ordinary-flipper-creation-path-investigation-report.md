# Level 20 Ordinary-Flipper Creation-Path Read-Only Investigation

Date: 2026-11-29

Status: **COMPLETE - ROM/C# mismatch proven at selector semantics**

## 1. Executive summary

The ROM does **not** directly select an ordinary original Flipper for Level 20.
`min_flippers = 0` has two effects: it excludes Flipper from the minimum
unsatisfied scan and the later random remaining scan. The same zero minimum
also prevents Flipper from qualifying in the one-available-species
minimum-only branch. A direct Flipper species dispatch exists in the ROM jump
table, but this investigation found no normal Level 20 call path that enters
that dispatch with an ordinary Flipper identity while `min_flippers = 0`.

Visible Level 20 Flippers can still come from Tanker cargo and possibly from
re-entry/reconstruction of existing Flipper or cargo identities. The Spiker
terminal conversion path converts a Spiker to a Tanker holding two Flipper
cargo identities; it does not allocate an ordinary original Flipper.

The current C# selector is more permissive: once Tanker, Spiker, and Pulsar
minima are satisfied, `available` includes ordinary Flipper when its unit
count is below four and physical capacity exists. This is a **MISMATCH**.

No production, test, campaign, gameplay-recording, screenshot, or protected
reference change was made.

## 2. Prompt preflight

- Exactly one standalone valid completion token was verified in the substantive
  prompt: `TEMPEST-END-LEVEL20-ORDINARY-FLIPPER-CREATION-PATH-INVESTIGATION-COMPLETE`.
- This was a read-only Level 20 investigation.
- Levels 1-19 remained frozen.
- Level 21+ remained unsupported.
- No implementation or enemy-composition tuning was authorized or performed.
- No commit or push was authorized or performed.
- Personal scratchpads and incidental editor context were not inspected.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes at starting inspection
- Existing tracked modifications were present in campaign/presentation/Level
  20/test files.
- Existing untracked Level 20 prompts, reports, selectors, tests, and protected
  local reference material were present.
- Protected `TEMP/`, `UserData/`, `Videos/`, gameplay recordings, screenshots,
  and ROM assets were not modified or inspected.

## 4. Current authority/freshness classification

- **CURRENT READ-ONLY AUTHORITY:** the 2026-11-29 enemy-composition ROM audit
  report for supply 23, Tanker 1-1, Spiker 1-2, Pulsar 2-2, Flipper 0-4,
  Fuseball 0-0, cargo two Flippers, and the unresolved mismatch hypothesis.
- **ROM-BACKED:** Level 20 effective row, parameters, pending-identity
  admission, selector control flow, and Tanker cargo loading.
- **PROJECT TRANSLATION:** C# physical-slot and active/latent cargo accounting.
- **UNRESOLVED HYPOTHESIS RESOLVED HERE:** C# ordinary Flipper permissiveness
  is semantically mismatch; it is not merely a final-total concern.

## 5. Definition of ordinary Flipper

An **ordinary original Flipper** is a Flipper identity assigned directly to an
original enemy slot by ordinary Level 20 admission/species selection.

Excluded:

- Tanker latent cargo or released cargo Flippers;
- cargo re-entry identities;
- reconstructed/re-entered original identities;
- a Tanker or Spiker converted to Tanker cargo ownership;
- rendering-only or visual representations.

## 6. Level 20 Flipper parameters

The effective medium/default Level 20 values are:

```text
Minimum Flippers: 0
Maximum Flippers: 4
Ordinary supply: 23
Physical envelope: 7
Active/unit count: at most 4 Flipper-related units
```

`min_flippers` means the ROM requires no ordinary Flipper identity.
`max_flippers` caps availability at four units. It does not imply that a
Flipper must be created. `avl_flippers` is the ROM's computed remaining
availability after maxima, active counts, Tanker cargo, and physical capacity.
It can be positive even for `min_flippers = 0`, but independent availability
does not cause the Level 20 ordinary Flipper to be admitted by the
minimum/random routines.

## 7. Ordinary type-selection entry

The ROM pending-actor routine `$9923` calls `$99a5` to select a type before
materializing an actor. `$99a5`:

1. initializes all `avl_*`;
2. computes `avl_* = max_* - n_*`;
3. subtracts two availability units for each Tanker holding cargo;
4. limits every availability to remaining physical capacity;
5. counts species with nonzero availability;
6. handles no available type;
7. handles exactly one available type;
8. satisfies unsatisfied minima;
9. applies special Spiker/Tanker logic;
10. scans remaining types randomly.

This is the relevant ordinary admission path. It is not a final-total counter;
it is repeated while pending identities remain.

## 8. Minimum-satisfaction path

For any type x:

```text
if avl[x] == 0:
    skip
else if n[x] < min[x]:
    try to create x
```

For Flipper x=0 on Level 20:

```text
min_flippers = 0
n_flippers >= 0
```

Therefore `$9a32-$9a35` cannot find Flipper unsatisfied and `$9a37` cannot
dispatch an ordinary Flipper for minimum satisfaction. A zero minimum is also
not a special unsigned/negative case that makes it unsatisfied.

## 9. Random remaining-selection path

The routine at `$9a61-$9a82` starts from `pokey2_rand & 3`, increments to a
species, then scans up to five entries, wrapping at x=0.

Faithful pseudocode:

```text
x = (pokey2_rand & 3) + 1
for four-or-five list attempts:
    if min[x] == 0:
        skip
    if avl[x] == 0:
        skip
    try_create(x)
    if success:
        return
    x--
    if x < 0:
        x = 4
```

For Level 20:

- Tanker minimum 1;
- Pulsar minimum 2;
- Spiker minimum 1;
- Flipper minimum 0;
- Flipper is skipped regardless of positive availability.

The scan can wrap, but wrapping cannot later convert a zero-minimum Flipper
entry into a candidate: the `min[x] == 0` check remains decisive. The positive
`avl_flippers` value is independently insufficient.

## 10. Single-available-species path

The ROM at `$9a0e-$9a24` handles exactly one available type. It still requires:

```text
avl[x] != 0
min[x] != 0
```

before dispatching. It does not create a lone species with minimum zero.
Consequently, if Flipper is the only nonzero-availability type and
`min_flippers = 0`, the routine skips the Flipper entry and does nothing.

## 11. Explicit Flipper creation call sites

The ROM jump table at `$9a93-$9a9d` dispatches a Flipper when `x=0` reaches
`$9a87`. Relevant normal call sites are:

- one-available species branch: requires `min[x] != 0`, so excludes Flipper;
- minimum-unsatisfied branch: requires `n[x] < min[x]`, so excludes Flipper;
- random remaining branch: requires `min[x] != 0`, so excludes Flipper;
- Tanker-specific cargo branch: creates cargo Flippers, not ordinary originals;
- reconstruction/re-entry routine: lifecycle state, not ordinary selection.

The result is no proven normal ordinary-admission call to Flipper dispatch
from Level 20 parameterized `$99a5` logic.

## 12. Egg hatch behavior

ROM pending identities are not assigned a species permanently at Egg/lane
initialization. `$9923-$992e` calls the ordinary selector when the pending
Egg is admitted, and `$994d-$999d` materializes the selected actor.

Therefore, Level 20 Egg hatching uses the ordinary selector state at admission,
not a separate post-hatch species chooser. It does not provide an alternate
Level 20 Flipper hatch path. Cargo Eggs are separate identities and cargo
ownership/lifecycle, not ordinary Egg reassignment.

## 13. Tanker cargo

Tanker selection is ordinary: a Level 20 Tanker is an ordinary original
identity. The ROM sets `tanker_load+0` and `tanker_load+1` to type `01`
(Flipper) in the level setup path.

- Cargo count: two Flipper cargo identities per Tanker;
- Ordinary Tanker identity: consumes a separate original identity;
- Cargo identity namespace: separate from the 23 ordinary supply;
- Release: visible cargo Flippers can look ordinary;
- Cargo re-entry: remains cargo-owned in C# and is not retyped ordinary.

The C# implementation tracks exactly two cargo units per Tanker and exposes
`IsTankerCargo`.

## 14. Death/re-entry

ROM ordinary pending and active accounting decrements/returns unresolved
enemy state through pending/materialization routines. `a06f-a0f6` and
`9b07` account for reaches, reversals, reconstruction, and terminal cargo
relationships. The ordinary re-entry path is lifecycle reconstruction, not
a new ordinary identity assignment.

No ROM evidence establishes that an originally unselected or non-Flipper
identity is randomly rerolled into an ordinary Flipper on Level 20 re-entry.
Preservation/reconstruction of an already committed ordinary species is a
separate case from initial selection.

Cargo re-entry preserves cargo identity ownership and cargo Flipper type.
It does not become an ordinary original Flipper.

## 15. Spiker terminal conversion relationship

At `$9ffb-$a027`, when a Spiker reaches the terminal state and no pending
enemy remains, the ROM changes it into a `1`-typed Tanker holding cargo.
This is a converted/repackaged actor state:

- The existing Spiker original identity becomes Tanker presentation/state;
- it owns/holds Flipper cargo where the Tanker load applies;
- cargo is two Flipper identities tied to the Tanker relationship;
- neither identity is an ordinary original Flipper assigned by the
  `min_flippers = 0` remaining-selection path.

This is a proven visible-Tanker-to-cargo-Flipper source, not ordinary
Flipper admission.

## 16. Other Flipper conversion paths

Other ROM pathways inspected:

- Tanker destruction/release: materializes or re-enters cargo Flippers;
- Egg hatching: uses ordinary pending selection, with no alternate species
  reroll;
- reserve reconstruction: re-entry/lifecycle reconstruction, not initial
  ordinary Flipper selection;
- Zapper reconstruction: removal/rerouting of unresolved actors, not a proven
  Flipper conversion;
- pending shot cargo: cargo activation, not ordinary original identity;
- Tanker load: cargo Flipper ownership.

No other proven Level 20 path was found that initially assigns ordinary
Flipper identity when `min_flippers = 0`.

## 17. Complete ROM Flipper source inventory

| Source | Identity category | Level 20 applicability |
|---|---|---|
| Ordinary pending selector | Ordinary original Flipper | Not selectable by ROM when min=0 |
| Tanker cargo release | Tanker cargo Flipper | Applicable; two cargo units |
| Cargo re-entry | Re-entered cargo Flipper | Applicable for unresolved cargo |
| Ordinary re-entry | Re-entered/reconstructed original | No proved Flipper reroll |
| Spiker terminal conversion | Converted state/Tanker cargo | Applicable; creates/reveals cargo ownership |
| Egg post-hatch reroll | None found | Not applicable |
| Zapper conversion | None found | Not applicable |

## 18. ROM selectable/not-selectable/ambiguous conclusion

## ROM LEVEL 20 ORDINARY FLIPPERS ARE NOT DIRECTLY SELECTABLE

The disassembly proves the ordinary remaining-selection routine ignores
zero-minimum types. It also proves the minimum-unsatisfied and
single-available branches exclude them. Visible Flippers can still appear
through Tanker cargo, cargo re-entry, and terminal conversion cargo
relationships. Those Flippers are cargo/reconstruction Flippers, not ordinary
original identities.

## 19. Current C# selection path

`Level20WaveSelection.SelectOriginalType` adds required choices for active
Spikers, Tankers, and Pulsars below minima. Once required choices are empty,
it adds Tanker/Spiker/Pulsar/Flipper to `available` below their maxima.
Ordinary Flipper is returned uniformly through `available` whenever
`activeFlipperUnitsIncludingLatentCargo < 4` and physical capacity exists.

For a Level 20 state with all minima satisfied and no remaining maxima:

```text
activeTankers = 1
activeSpikers = 2
activePulsars = 2
activeEnemyUnits = 4
activeFlipperUnitsIncludingLatentCargo = 0
```

all required choices are empty. Available contains only Flipper, and
`randomInclusive(0,0)` deterministically returns Flipper. The same state
consumes one original identity and one physical slot if admitted.

## 20. ROM/C# MATCH/MISMATCH

## MISMATCH

The C# remaining pool explicitly permits ordinary Flipper where the ROM
random remaining scan skips `min_flippers = 0`. The mismatch is Level 20
selector semantics, not Tanker cargo or supply 23.

## 21. Bounded C# demonstration if performed

A code-level deterministic demonstration is available without modification:

```text
call SelectOriginalType((0,0)=>0,
    activeTankers:1,
    activeSpikers:2,
    activePulsars:2,
    activeEnemyUnits:4,
    activeFlipperUnitsIncludingLatentCargo:0)
```

It returns `Level3OriginalType.Flipper`. This state satisfies all Level 20
Tankers/Spikers/Pulsars minima and maxima, leaves Flipper units below four,
and has three open physical slots. No dedicated test or runtime modification
was needed. The existing Level 20 test class passed 22 tests but does not
contain a distinct assertion for this exact all-maxima Flipper-only state.

## 22. Manual-observation interpretation

Visible Flippers after a Level 20 manual launch may come from Tanker cargo,
Tanker cargo re-entry, or terminal Spiker conversion. They do not prove that
the ROM directly selected an ordinary Level 20 Flipper identity.

This report does not reinterpret or assign quantity/severity to Neal's
subjective observation. It separates identity source from visual appearance.

## 23. Confidence table

| Claim | Confidence | Evidence |
|---|---|---|
| `min_flippers = 0` | HIGH | ROM parameter table and C# constant agree |
| `max_flippers = 4` | HIGH | ROM parameter table and C# constant agree |
| Ordinary direct selection conclusion | HIGH | `$9a0e`, `$9a26`, `$9a61` zero-minimum exclusions traced |
| Cargo Flipper source | HIGH | Tanker load `01`, ROM cargo branch, C# cargo ledger |
| Re-entry species preservation | MEDIUM | ROM reconstruction routines are broad; lifecycle identity namespace is clear |
| Terminal conversion cargo source | HIGH | ROM `$9ffb-$a027` explicitly converts terminal Spiker to Tanker state |
| C# mismatch | HIGH | `available` source directly includes zero-minimum Flipper |

## 24. Exact unresolved issues

- Exact live-ROM random-state and full 23-identity composition enumeration;
- exact ROM reconstruction preservation of an ordinary already-committed
  identity versus C# stable-identity translation;
- no live ROM oracle was used, only the local ROM-derived disassembly;
- no manual arcade observation was added to this read-only report.

None of these unresolved items prevents the ordinary direct-selection
conclusion.

## 25. Smallest future correction seam if needed

If an authorized future fix is accepted:

- change only Level 20 ordinary selection eligibility;
- remove ordinary Flipper from `available` when `MinimumFlippers == 0`;
- preserve `MaximumFlippers` for latent/released cargo accounting;
- preserve ordinary supply 23;
- preserve Tanker cargo;
- preserve Tanker/Spiker/Pulsar ranges;
- do not alter Levels 1-19;
- add a candidate test for the all-minima/all-other-maxima Flipper-only state;
- add an early 32-checkpoint campaign profile gate;
- perform manual Level 20 acceptance after implementation.

No correction was implemented.

## 26. Frozen-level implications

- Levels 1-19: frozen and unchanged.
- Level 20: audit candidate; ordinary Flipper mismatch proven.
- Level 21+: unsupported and untouched.

## 27. Files/resources inspected

- `AI-Logs/Reports/2026-11-29-level20-enemy-composition-rom-audit-report.md`
- `.github/copilot-instructions.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/Level.cs`
- `src/Tempest.Game/Levels/Level3WaveLedger.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `Reference/arcade/Tempest Rom Source code.md`

Protected scratchpads, recordings, screenshots, videos, and raw ROM directories
were not inspected beyond the report's declared current authority.

## 28. Commands/calculations

Starting state:

```powershell
git --no-pager status --short --branch
git --no-pager rev-parse --show-toplevel
git --no-pager rev-parse --abbrev-ref HEAD
```

Read-only targeted test:

```powershell
dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --filter 'FullyQualifiedName~Level20ProductionTests' --no-restore
```

Result: PASS - 22 passed, 0 failed, 0 skipped.

## 29. Production changed: no

No source, configuration, or executable behavior was changed.

## 30. Tests changed: no

No test source was changed. The existing Level 20 production test class was
run as read-only validation.

## 31. Docs changed: no

No project behavior spec or development notes were changed. The required
AI-Logs prompt/report artifacts were created.

## 32. Recordings/profile changed: no

No gameplay recording, screenshot, video, or campaign profile was changed.

## 33. Stage/commit/push: none

No files were staged or committed. No push was performed.

## 34. Level 20 acceptance status

Level 20 remains pending manual acceptance. This investigation establishes
only ROM/C# ordinary-identity selector semantics.

## 35. Level 21+ untouched

Level 21 and later levels remain unsupported and untouched.

## 36. Recommended next step

Do not implement a correction in this task. If Neal authorizes correction,
use the smallest Level 20-only selector seam described above, preserve cargo
and supply, add the candidate all-minima test, run a campaign profile gate,
and seek manual Level 20 acceptance.

TEMPEST-END-LEVEL20-ORDINARY-FLIPPER-CREATION-PATH-INVESTIGATION-COMPLETE
