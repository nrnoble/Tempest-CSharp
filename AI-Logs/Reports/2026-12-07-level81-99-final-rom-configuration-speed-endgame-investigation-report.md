# Tempest Levels 81-99 Final ROM Configuration, Speed, Composition, and Endgame Investigation

Date: 2026-12-07

## Executive summary

The investigation establishes a stable ROM late-game composition envelope and
a number of 81-96 parameter transitions, but it does **not** establish exact
host timing translations or complete 97-99 reuse semantics. The authoritative
disassembly is incomplete in places and has an unresolved table/identity
boundary around 97-99.

Overall disposition: **NOT READY** until two areas are resolved:

1. Exact host translations for the 81-96 movement, flip, pulse, firing, and
   projectile fields.
2. Exact 97-98 complete reuse/identity and Level 99 underlying pool semantics
   (the ROM random-effective-level formula conflicts with the supplied
   81-96-only pool description).

No production implementation occurred.

## Starting state and authority

- Starting branch: `master`
- Starting HEAD: `525d1e730c44fa5383e7af2f1fa32e53acfa557d`
- Starting worktree was dirty: modified `.gitignore`, untracked `.cursor/`,
  three workspace-normalization AI-Logs, and `TestResults/`.
- The task was read-only for production/test/source/durable documents.
- Primary source: `Reference/arcade/Tempest Rom Source code.md`.
- Freshness result: the 65-80 investigation and closeout remain
  `CURRENT` for 65-80 findings. They do not authorize correcting their deferred
  timing. Later evidence was not used to reopen accepted 65-80 behavior.
- Private `TEMP/myNotes.md` was not inspected.

## Scope and exclusions

Investigated Levels 81-99, the 80-to-81 boundary, local ROM disassembly,
current Level 80 terminal policy, and exactly five authorized Level 81
screenshots. Did not inspect raw ROMs, protected recordings, any other
screenshots, or private scratchpads.

## Enemy Composition Verification

### ROM identity and active rows

The setup path at `$92C5-$92D4` increments `curlevel` into effective level
`$2B`. Below `$62`, effective levels advance directly. At and above `$62`,
the setup selects a random effective level with
`POKEY2_rand & $1F | $40`, then increments it.

This places ordinary 81-96 parameter setup in the late row ranges:
`$51-$63` for `wave_enemies`, aggregate/maxima, and late species data.
The relevant disassembly sections are
`Reference/arcade/Tempest Rom Source code.md:2547-2556`,
`Reference/arcade/Tempest Rom Source code.md:2698-2950`, and
`Reference/arcade/Tempest Rom Source code.md:9597-9675`.

### Ordinary supply and Hard supply

- Base/medium `wave_enemies`: **43** for every 81-96 target row
  (`$51-$63`, raw `$2B`).
- Hard-mode supply: the hard branch adds `n >> 3` to `n`; for 43 this yields
  **48** under the direct ROM arithmetic. The existing 65-80 report's formula
  does not add a separately demonstrated extra term for this value.
- Exact hard-mode formula confidence: **HIGH for the displayed arithmetic**,
  **MEDIUM for any 6502 carry/sign nuance not independently replayed**.

### Physical and aggregate envelope

- Enemy storage is seven indexed slots.
- `max_enm` is 6 for levels 1-99.
- The ROM computes remaining aggregate capacity as `max_enm + 1` minus alive
  species counts.
- Tanker-held cargo reduces availability of two cargo identities.
- Supply 43 is pending/enemies-to-admit, not an expected simultaneous count.

### Per-species eligibility

| Species | Minimum | Maximum | ROM evidence |
|---|---:|---:|---|
| Tanker | 1 | 3 | `$94FE`, `$951B` |
| Flipper | 0 | 5 | `$94D1`, `$94E6` |
| Pulsar | 1 | 3 | `$9524`, `$953C` |
| Fuseball/Fuzzball | 1 | 3 | `$9549`, `$955E` |
| Spiker | 1 | 1 | `$94A0`, `$94C8` |

Positive maxima establish availability; they do not establish fixed whole-wave
totals. The Flipper minimum 0 does not prove that Flippers are absent.

The host-architecture name for the ROM fuzzball remains **Fuseball**.

### Selection and minima

The ROM:

1. subtracts alive counts from type maxima;
2. counts Tankers as holding two cargo units;
3. caps availability by aggregate remaining capacity;
4. satisfies unsatisfied minimum values first;
5. uses spike height to choose Spiker versus Tanker when both are available;
6. otherwise starts at a POKEY-2 random type and cycles candidates.

Source: `Reference/arcade/Tempest Rom Source code.md:3333-3464`.

### Cargo and identity sources

- Late Tanker cargo rows cover `$21-$28` and `$29-$63`.
- The disassembly separately identifies Tanker load entries but does not
  completely label every later cargo byte species in the inspected excerpt.
- Ordinary identities are selected by the randomized admission routine.
- Tanker cargo, released cargo/re-entry, and reconstruction remain distinct
  identity sources in the ROM.
- Starting Spike height is initialized from `wave_spikeht` and is lane state,
  not ordinary enemy supply.

### Fixed/variable result

**MIXED FIXED/VARIABLE COMPOSITION**

Supply, minima, maxima, and aggregate envelope are fixed for the late row.
Ordinary type selection and Tanker cargo are variable under POKEY RNG.

Confidence:

- Ordinary supply: HIGH
- Physical envelope: HIGH
- Species eligibility: HIGH
- Minimum/maximum semantics: HIGH for availability/minimum consumer behavior
- Remaining random selection: HIGH
- Cargo exact type/count: MEDIUM
- Reconstruction/conversion accounting: MEDIUM
- C# semantic equivalence: READY AFTER host-level parameter mapping and cargo
  identity confirmation

## Required Levels 81-96 configuration table

| Level | Effective ROM identity | Base/Medium supply | Hard supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Composition |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 81 | `$51` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 82 | `$52` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 83 | `$53` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 84 | `$54` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 85 | `$55` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 86 | `$56` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 87 | `$57` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 88 | `$58` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 89 | `$59` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 90 | `$5A` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 91 | `$5B` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 92 | `$5C` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 93 | `$5D` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 94 | `$5E` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 95 | `$5F` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |
| 96 | `$60` | 43 | 48 | 3 | 5 | 3 | 3 | 1 | Mixed fixed/variable |

Minimum/admission range across all rows: Tankers 1, Flippers 0, Pulsars 1,
Fuseballs 1, Spikers 1. Aggregate `max_enm = 6`.

## Levels 81-96 speed and timing

Source relationships:

- `spd_flipper` and `spd_tanker` share the cracked Flipper table value.
- Fuseball/Fuzzball speed is twice the Flipper fixed-point value.
- Spiker speed uses its own D0 table value and is constant across 81-96.
- Enemy-shot speed uses the separate C0 table.
- Pulsar has fixed retreat LSB A0/MSB FE, plus a threshold C0 and Flipper-speed
  deep-side movement leg.
- Shot holdoff and capacity are separate from projectile speed.
- Difficulty transforms Flipper LSB, maximum shots, Pulsar fire, and supply
  before the exact host values are interpreted.

### Speed/timing table

| Level/range | Tanker move | Flipper move | Flipper flip timing | Pulsar move | Pulsar pulse | Pulsar lane-flip | Fuseball move | Spiker move | Shot speed/holdoff/capacity | Translation status |
|---|---|---|---|---|---|---|---|---|---|---|
| 81 | Alternating raw family starts `$60` | `$60` cracked family | Top ×3; in-tube cadence unresolved | Fixed FE/A0 plus Flipper `$60` leg at threshold C0 | Beat `$08` | 10 ticks at odd effective step | 2× Flipper | `$D0` constant | C0 separate raw; holdoff 10; medium index 3 | Raw HIGH; host UNKNOWN |
| 82 | Raw `$41` family | `$41` cracked family | Top ×3; in-tube cadence unresolved | Fixed FE/A0 plus Flipper `$41` leg at threshold C0 | Beat `$08` | 20 ticks at even effective step | 2× Flipper | `$D0` constant | C0 separate raw; holdoff 10; medium index 3 | Raw HIGH; host UNKNOWN |
| 83 | `$60` | `$60` | Top ×3; unresolved | Alternates `$60` leg | `$08` | 10 | 2× | `$D0` | C0/10/3 | Raw HIGH; host UNKNOWN |
| 84 | `$41` | `$41` | Top ×3; unresolved | Alternates `$41` leg | `$08` | 20 | 2× | `$D0` | C0/10/3 | Raw HIGH; host UNKNOWN |
| 85-96 | Alternate `$60`/`$41` | Alternate `$60`/`$41` | Top ×3; in-tube value unresolved | Alternate legs | `$08` | Alternate 10/20 | 2× Flipper | `$D0` constant | C0/10/3 medium | Raw HIGH; host UNKNOWN |

Exact per-level values should not be inferred by extrapolating the C# 65-80
translation. The 81-96 in-tube lane-change cadence is not decoded by a host
unit in this report.

## Level 80 to 81 comparison

| Field | Level 80 | Level 81 | Result |
|---|---|---|---|
| Supply | 50 medium / 56 hard | 43 medium / 48 hard | 80→81 decreases |
| Species eligibility/min/max | 1/0/1/1/1 minima; 3/5/3/3/1 maxima | Same | Constant |
| Physical/aggregate envelope | 7 indexed / max_enm 6 | Same | Constant |
| Tanker/Flipper movement | `$41` family | `$60` family | Changes back to speed-family A |
| Flipper flip | Top ×3; in-tube unresolved | Top ×3; in-tube unresolved | No proven cadence change |
| Pulsar fixed/threshold | Fixed FE/A0; threshold C0 | Fixed FE/A0; threshold C0 | Constant at late range |
| Pulsar pulse beat | `$08` | `$08` | Constant |
| Pulsar lane-flip | 20 ticks | 10 ticks | Changes alternate state |
| Fuseball | 2× Level 80 `$41` family | 2× Level 81 `$60` family | Changes with Flipper family |
| Spiker | `$D0` | `$D0` | Constant |
| Enemy/Tanker shot | C0 raw independent table | C0 raw independent table | Constant raw field |
| Holdoff/capacity | 10 / medium 3 index | 10 / medium 3 index | Constant |

Further transitions inside 81-96 are the alternating 60/41 Flipper/Fuseball
family and 10/20 Pulsar lane-flip family. Composition and other late-row fields
remain constant.

## Tanker projectile invariant

**ROM-BACKED SOURCE RELATION:** The ROM stores Tanker/Flipper climb speed in
the Flipper table and enemy-shot speed in separate C0 table data.

Neal's implementation invariant remains: Tanker projectiles must move faster
than the Tanker that fired them.

Raw evidence establishes separate parameter sources, not a calibrated host
speed. The C0 projectile fixed-point value and host translation remain
**UNKNOWN**. A defensible pattern candidate is to preserve a strict host
projectile-faster-than-Tanker invariant and measure by host coordinate
movement, but this is **INFERENCE / PATTERN-BASED CANDIDATE**, not ROM-backed
host equivalence.

Exact MAME observation that settles it: frame step one mover while firing a
Tanker at 81 and 82, measure screen-space or ROM-coordinate advance per
identical update, including the Tanker and cargo-shot pair.

## Pattern-based candidates and unresolved fields

Candidates:

- Alternate raw `$60/$41` as 81-96 Tanker/Flipper and 2× Fuzzball movement
  families.
- Alternate 10/20 lane-flip interval while retaining raw pulse beat `$08`.
- Retain fixed Pulsar A0/FE retreat speed and C0 Flipper-leg threshold.
- Retain 10-tick holdoff and medium-shot capacity three index (four slots).

These candidates are advisory only.

Unresolved:

- Exact host units and update cadence for every speed family.
- Exact in-tube Flipper lane-change interpreter cadence.
- Exact whole-wave/cargo totals.
- Exact cargo species per late Tanker.
- Exact Hardsupply carry behavior beyond direct arithmetic.
- Exact 97-98 effective parameter reuse.
- Exact 99 probability and selection history beyond uniform masked modulo result.
- Level 99 score, lives, and Super Zapper carry semantics from the inspected
  excerpts.

## Levels 97-98 reuse findings

Neal supplied ARCADE-OBSERVED reuse: 97 repeats 81 and 98 repeats 82.

The ROM tube loader calls `get_tube_no`, which remaps a level number through
`lev_remap` for levels below 98 and uses POKEY 1 RNG at 98 or higher.
This establishes a direct shape/remap control path, but the disassembly does
not contain the actual 16-byte `lev_remap` values in decoded text.

The setup path for 97 uses the normal effective-level increment and 97 remains
below the random `$62` branch. It does not prove that Level 97 loads the exact
81 effective parameter level. Likewise 98 is at the random branch boundary,
while 98 in user-facing progression may be the 82 reuse observation.

**Result: PARTIALLY VERIFIED / PARTIALLY CONFLICTING**

- Neal observation: 97→81, 98→82 — ARCADE-OBSERVED/SUPPLIED.
- ROM shape/remap path: supports direct level-to-tube remap — ROM-BACKED.
- Complete gameplay/configuration/ timing reuse: UNRESOLVED.
- Palette: direct palette block is shared for levels 81-99, exact pairwise
  role selection is unresolved.

## Level 99 terminal-loop findings

The ROM at `$C98E-$C998` compares `p1_level` to `$62` (98 decimal) after
completing a wave. If below 98, it increments displayed level and curlevel;
at 98 it does not increment. It then starts the next-level state.

Thus Level 99 display/progression stops at 99 and repeating waves do not
advance beyond 99.

At setup, `curlevel >= $62`:

- effective level = `(POKEY2_random & $1F) | $40`;
- then effective level is incremented;
- result is effective hex `$41-$60`, decimal 65-96.

For Level 99 tube selection, `get_tube_no` masks POKEY1 by `$5F`, producing
the routine's 16 canonical remap values through modulo-16 conversion.

This establishes a random selection at Level 99 wave setup, with reselection
for each new Level 99 wave. Immediate repeats are not excluded. It does not
establish exclusion of a repeated candidate.

Conflict: Neal supplied an underlying pool of exactly Levels 81-96.
The inspected setup formula instead yields effective Levels 65-96, including
65-80, if the disassembly constants and increment are interpreted literally.
This report classifies the pool conflict as **BLOCKING / UNRESOLVED** until
MAME or a bounded verified ROM trace confirms effective identity.

Other state:

- Score and player life transitions use existing ROM paths.
- The inspection did not establish a separate Level 99 score/life/super-zapper
  carry mechanism.
- Completing a Level 99 wave starts state 18 and reloads the terminal level,
  rather than incrementing to 100.
- Player death decrements lives and enters the normal two-player/Game Over
  branch; no Level 99-only terminal death mechanism was established.

## Level 99 composition implications

Level 99 delegates to an effective setup if the setup formula is the ordinary
parameter loader. It does not introduce a separate composition row in the
inspected code. However, the exact selected pool is unresolved:

- Neal observation/prompt: 81-96 pool.
- ROM setup formula: effective `$41-$60` = 65-96 pool.

If 81-96 is confirmed as the intended pool, that would be a project/ROM
interpretation decision requiring the selector to restrict the effective
range. It is not safe to claim that the inspected ROM already does that.

## Authorized screenshot and palette findings

Only files:

- `Level-81-MAME-0039.png`
- `Level-81-MAME-0040.png`
- `Level-81-MAME-0041.png`
- `Level-81-MAME-0042.png`
- `Level-81-MAME-0043.png`

were inspected.

Directly visible:

- Five screenshots show ordinary rails/rim-like green vector strokes.
- Player/Blaster appears as red vector geometry.
- Enemy and shot families include cyan, blue, magenta, red, yellow, and green.
- HUD text and life indicators include blue and red elements.
- The visible tube is an ordinary 16-lane circular/polygonal wireframe.

Ambiguities:

- Five images do not establish the full 16-level palette cycle or every
  transient/special-vector role.
- Green rim/rail strokes and blue lane strokes appear in the cycle but exact
  assignment to C# semantic roles should remain a project translation.

Palette architecture recommendation:

- Use the existing cycle-block palette architecture.
- For Levels 81-96, reuse canonical shape identity and the existing
  persistent semantic-role palette switch, while keeping shape and palette
  independent.
- A recommended PROJECT TRANSLATION is to express one palette block for
  Levels 81-99, but do not claim ROM palette recovery for exact roles.

## Visible-tube and reusable geometry recommendation

Neal's observation that ordinary tubes become visible again at 81 is compatible
with preserving the canonical shape geometry and removing the current 65-80
rendering-only suppression for 81+.

No evidence in the inspected data requires recalibration of:

- tube model geometry;
- projection;
- model frame;
- entity/lane presentation dispatch;
- 65-80 shape topology.

Candidate implementation seam: keep 65-80 wireframe suppression local and
restore ordinary rails/rims at 81. If the 97-98 reuse observation is accepted,
also key canonical shape/effective presentation by shape identity rather than
displayed level.

## 80-to-81 deferred continuity findings

- Composition changes from 50/56 supply to 43/48 but does not change species
  maxima or aggregate envelope.
- Flipper raw family changes from `$41` at 80 to `$60` at 81.
- Pulsar lane flip changes 20 to 10 ticks.
- Other fields remain constant.
- This evidence should be retained for a post-Level-99 shared timing repair,
  but it does not establish exact host tick translations.

No 65-80 Flipper flip or Pulsar pulse correction was made.

## Implementation-readiness assessment

### Levels 81-96

**READY AFTER NEAL DECISIONS**

Core composition, table ranges, 80-to-81 boundaries, and 81-96 stable rows
are sufficiently established for implementation planning. Exact host
timing/translation decisions and MAME settlements remain required.

### Levels 97-98 reuse

**NOT READY**

Neal's observation establishes the intended mapping, but exact ROM complete
reuse and effective parameter identities are not established in the inspected
source.

### Level 99 terminal loop

**NOT READY**

The terminal/no-increment and reselection mechanics are established, but the
underlying pool conflict (ROM effective 65-96 versus Neal-observed 81-96),
random weighting, state carry, and repeat semantics need a decision/trace.

### Overall single Levels 81-99 milestone

**NOT READY**

The composition and stable table envelope are sufficient for the 81-96
implementation family, but the combined milestone is blocked by unresolved
97-99 identity/selection semantics and host timing decisions. It is not
recommended to split solely because 19 displayed levels are involved.

## Final Git/worktree state

- Branch: `master`
- HEAD: `525d1e730c44fa5383e7af2f1fa32e53acfa557d`
- No source/test/configuration/durable-document changes made.
- Added only:
  - `AI-Logs/Prompts/2026-12-07-level81-99-final-rom-configuration-speed-endgame-investigation-prompt.md`
  - `AI-Logs/Reports/2026-12-07-level81-99-final-rom-configuration-speed-endgame-investigation-report.md`
- Existing `.gitignore`, `.cursor/`, workspace normalization logs, and
  `TestResults/` remained untouched and untracked/modified as at start.
- No staging, commit, push, or interactive game launch occurred.

## Confirmation

This was a read-only investigation. Levels 81-99 are not implemented.

TEMPEST-END-LEVEL81-99-FINAL-ROM-CONFIGURATION-SPEED-ENDGAME-INVESTIGATION-COMPLETE
