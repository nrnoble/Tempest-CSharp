# Tempest Levels 97-99 ROM Identity and Endgame-Selection Reconciliation

Date: 2026-12-07

## Executive result

- Displayed Levels 97 and 98 reuse canonical tube/shape positions 0 and 1,
  matching the canonical Level 81/82 cycle positions.
- The ROM parameter dispatcher provides a 16-level alias mechanism: effective
  `$61` uses the same low-position 1 and parity behavior as effective `$51`;
  effective `$62` uses the same low-position 2 and parity behavior as `$52`.
  This supports **VERIFIED COMPLETE REUSE** of raw Level 81/82 parameter
  semantics for 97/98.
- Displayed Level 99 freezes at internal `$62`. Normal wave completion does not
  increment it and enters ordinary setup again.
- Level 99 parameter setup is **VERIFIED 65-96**:
  POKEY2 `(rand & $1F) | $40`, then increment, yields `$41-$60`.
- Level 99 parameter selection and tube selection are independent POKEY2/POKEY1
  selections.
- No repeat rejection or history mechanism was found.
- Normal setup carries/later resets score/lives/Zapper state through the
  existing state paths.

No production source, test, configuration, rendering, or durable document was
changed.

## Supersedence relationship

Supersedes only the unresolved 97-99 findings in:

- `AI-Logs/Reports/2026-12-07-level81-99-final-rom-configuration-speed-endgame-investigation-report.md`

Does not supersede:

- the previously established Levels 81-96 composition/supply findings;
- the 65-80 timing-fidelity deferral.

## Starting repository state and freshness

- Branch: `master`
- HEAD: `525d1e730c44fa5383e7af2f1fa32e53acfa557d`
- Starting worktree had modified `.gitignore`, `.cursor/`, workspace-normalization
  logs, prior 81-99 AI-Logs, and `TestResults/`; all unrelated state was left
  untouched.
- Primary evidence: current instructions and
  `Reference/arcade/Tempest Rom Source code.md`.
- Protected raw ROMs, recordings, screenshots, private scratchpads, MAME, and
  interactive Tempest were not used.

## Exact evidence inspected

- Setup loader/effective identity:
  `Reference/arcade/Tempest Rom Source code.md:2547-2556`
- Parameter P-code ranges/dispatcher:
  `Reference/arcade/Tempest Rom Source code.md:2688-2955`,
  `Reference/arcade/Tempest Rom Source code.md:9588-9688`
- Recovered `lev_remap` table:
  `AI-Logs/Reports/2026-11-08-level8-rev2-rom-geometry-continuation-report.md:89-93`
- Tube selector:
  `Reference/arcade/Tempest Rom Source code.md:8285-8314`
- Terminal progression:
  `Reference/arcade/Tempest Rom Source code.md:9181-9200`
- Normal setup/reset:
  `Reference/arcade/Tempest Rom Source code.md:9008-9024`,
  `Reference/arcade/Tempest Rom Source code.md:5229-5239`

## 97-98 reconciliation

The project uses zero-based `p1_level`/`curlevel`; the setup loader increments
to effective `$2b`.

| Displayed level | `p1_level` | `curlevel` | Effective parameter |
|---:|---:|---:|---:|
| 96 | `$5F` | `$5F` | `$60` |
| 97 | `$60` | `$60` | `$61` |
| 98 | `$61` | `$61` | `$62` |
| 99 | `$62` | `$62` | random `$41-$60` |

The `$62` compare is a parameter-setup boundary and the terminal progression
boundary. It is internal 99, not displayed 98.

### Tube/shape mapping

Recovered table:

`lev_remap = 00 01 02 03 04 05 06 07 0D 09 08 0C 0E 0F 0A 0B`

`get_tube_no` reduces the level to a 16-position value:

- Displayed 97 `$60` -> index 0 -> `lev_remap[0]=$00`.
- Displayed 98 `$61` -> index 1 -> `lev_remap[1]=$01`.

This matches canonical Level 81/82 shape-cycle positions. Confidence: HIGH.

### Complete gameplay/configuration reuse

The P-code dispatcher has 16-position and parity consumers in addition to late
numeric ranges. Effective `$61` is in position 1 like `$51`; effective `$62`
is in position 2 like `$52`.

#### Displayed Level 97

| Field | Result |
|---|---|
| Supply | 43 medium / 48 hard |
| Composition/eligibility | late stable `$51-$63` family |
| Tanker/Flipper | `$60` family |
| Fuseball | twice Flipper |
| Pulsar | $A0/FE, threshold $C0, beat $08, 10 interval |
| Spiker | $D0 late range |
| Enemy shot | $C0 late range |
| Holdoff/capacity | 10 holdoff / medium index 3 |
| Tube/palette cycle | position 1 |

**VERIFIED COMPLETE REUSE** of effective raw Level 81 semantics.

#### Displayed Level 98

| Field | Result |
|---|---|
| Supply | 43 medium / 48 hard |
| Composition/eligibility | late stable `$51-$63` family |
| Tanker/Flipper | `$41` family |
| Fuseball | twice Flipper |
| Pulsar | $A0/FE, threshold $C0, beat $08, 20 interval |
| Spiker | $D0 late range |
| Enemy shot | $C0 late range |
| Holdoff/capacity | 10 holdoff / medium index 3 |
| Tube/palette cycle | position 2 |

**VERIFIED COMPLETE REUSE** of effective raw Level 82 semantics.

Confidence is HIGH for raw ROM reuse and remains MEDIUM/DEFERRED for exact host
timing units.

## Level 99 identity layers

| Layer | Possible values/pool | Selection mechanism | Reselected when | Evidence | Confidence |
|---|---|---|---|---|---|
| Displayed level | 99 | `p1_level >= $62` freeze | never incremented after terminal waves | `$C98E-$C998` | HIGH |
| `curlevel` | `$62` | terminal state load | remains bounded for setup | `$C970-$C975` | HIGH |
| Effective parameter | `$41-$60` / 65-96 | POKEY2 mask/OR/increment | every Level 99 setup | `$92C5-$92D4` | HIGH |
| Canonical tube | 16 remapped rows | POKEY1 mask `$5F`, modulo-16, lev_remap | setup/render tube selection | `$C2E8-$C30C` | HIGH |
| Palette/cycle | canonical 16-cycle identity | cycle/shape lookup | active setup | $C198- $C225 | MEDIUM |

## Level 99 parameter pool

At `$92C5-$92D4`:

1. `curlevel < $62`: copy curlevel; increment `$2b`.
2. `curlevel >= $62`: read POKEY2.
3. `POKEY2_random & $1F` yields `$00-$1F`.
4. OR `$40` yields `$40-$5F`.
5. Increment `$2b` yields `$41-$60`.
6. No remap, clamp, or alias follows.
7. `$2b` is passed to the ordinary parameter dispatcher.

Explicit pool:

`65,66,...,95,96` / `$41,$42,...,$5F,$60`.

Classification: **VERIFIED 65-96**

This conflicts with Neal's supplied 81-96 understanding. The static ROM setup
does not contain an 81-only clamp or remap. It does not establish that fresh
arcade play is 81-96; Neal's manual observation remains authoritative for
acceptance but does not replace the literal ROM evidence.

## Level 99 tube versus parameter identity

POKEY2 selects the parameter identity. POKEY1 independently selects the tube
identity. No correspondence or shared notional-level mapping was found.

## Randomness and repeat semantics

- POKEY2 supplies parameter selection.
- POKEY1 supplies tube selection.
- Both are consulted during normal setup.
- No history/rejection mechanism was found.
- Immediate parameter or tube repeats are allowed.
- Uniform distribution over candidates is not independently established by the
  disassembly, only the mask/modulo control flow.

`SAVE-STATE EFFECT ON RNG: NOT ESTABLISHED; FRESH-RUN MANUAL OBSERVATION PREFERRED.`

No MAME or save-state internals were inspected.

## Level 99 state carry

| State | Result | Evidence/confidence |
|---|---|---|
| Score | **VERIFIED NORMAL CARRY** | `$C98E-$C9AC`; HIGH |
| Remaining Blasters/lives | **VERIFIED NORMAL CARRY** | `$C98E-$C9E8`; HIGH |
| Displayed Level 99 | **VERIFIED NORMAL CARRY** / terminal freeze | `$C98E-$C998`; HIGH |
| Super Zapper | **VERIFIED RESET/RECHARGE** | normal setup calls `reset_sz`; HIGH |

## Level 99 composition implications

Level 99 delegates to ordinary parameter-table dispatch. No separate Level 99
composition mechanism was found.

- 65-80 parameter rows may be selected.
- 81-96 stable late rows may be selected.
- 97-99 introduces no separate species/min/max/cargo row.

Enemy Composition Verification: no distinct Level 99 mechanism requires a
rerun; already-investigated delegated 65-96 rows remain unchanged.

## Fresh-run manual observation plan

This plan is needed only to reconcile the 65-96 ROM pool with arcade
observation.

### Level 97
- Record the visible tube/shape and compare with Level 81.
- Record an observable 81 marker such composition or alternating
  Flipper/Fuseball/Pulsar behavior.

### Level 98
- Record the visible tube/shape and compare with Level 82.
- Record an observable 82 marker using alternating or composition behavior.

### Each completed Level 99 wave
- Record displayed 99, next tube, and immediate tube repeat yes/no.
- Record only clean 65-80 versus 81-96 markers:
  supply/composition family or clearly visible alternating speed behavior.
- Do not count enemies or measure host units.

Begin from a fresh no-save-state run at preset Level 81.

## Readiness disposition

### Levels 97-98

- READY

### Level 99

- READY AFTER NEAL DECISION

### Overall Levels 81-99 final implementation

- READY AFTER NEAL DECISION

The 65-96 versus 81-96 arcade pool remains a manual acceptance decision.
Deferred exact 81-96 host timing and 65-80 timing fidelity remain outside this
identity reconciliation and are not implementation blockers.

## Final Git/worktree state

- Branch: `master`
- HEAD: `525d1e730c44fa5383e7af2f1fa32e53acfa557d`
- Production source, tests, configuration, rendering, and durable documents
  unchanged.
- Required prompt/report files are present at the task-authorized paths.
- Existing unrelated worktree state remains untouched.
- No staging, commit, push, MAME launch, Tempest launch, or implementation
  occurred.

## Confirmation

This was a bounded read-only reconciliation. Levels 97-99 were not implemented.
