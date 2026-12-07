# Tempest Levels 49–64 ROM Configuration Investigation

Date: 2026-12-07

## Executive result

**Requested configuration: COMPLETE.** The project-local disassembly directly
provides a usable configuration for every displayed Level 49–64. No requested
field is unresolved and no pattern-based candidate is needed.

- Medium/default ordinary supply increases from 31 on Level 49 to 46 on
  Level 64. Hard supply is determined by the ROM's shift-and-carry adjustment
  and is listed per level below.
- Per-species ROM maxima are constant throughout: Tankers 3, Flippers 5,
  Pulsars 3, Fuzzballs/Fuseballs 3, Spikers 1.
- Per-species minimum/admission parameters are constant throughout:
  Tankers 1, Flippers 0, Pulsars 1, Fuzzballs 1, Spikers 1.
- Spiker raw speed is `$D0` for all 16 levels. The existing
  `$D0` → `1.5f` C# **PROJECT TRANSLATION** is available and already used by
  production levels.

The evidence supports treating Levels 49–64 as one combined configuration
milestone rather than 16 unrelated parameter classes. This report is an
investigation, not implementation authorization or manual acceptance.

## Scope and exclusions

- Investigated only displayed Levels 49–64: ordinary base/medium and Hard
  supply, the requested five species' minimum/admission and maximum rows, and
  Spiker raw speed plus an existing host translation.
- Did not investigate palette/color, the supplied screenshots, Spiker
  behavior, Flipper behavior, broader selection algorithms, cargo probabilities
  or lifecycle, or Levels 65+.
- Did not launch Tempest or MAME. Did not inspect screenshots, raw ROM copies,
  gameplay recordings, or private scratchpads.
- No production code, tests, configuration, or accepted durable behavior
  documentation was changed. No implementation occurred.
- No test or build was needed for this read-only ROM-table investigation.
- No files were staged, committed, or pushed.

## Starting state, authority, and freshness

- Branch: `master`; HEAD: `c4905ede1ca8f59360244115d147e3e8f3f57724`;
  upstream: `origin/master` (`master...origin/master`).
- Starting index was empty.
- Pre-existing unrelated state was preserved: modified `.gitignore`;
  untracked `.cursor/`, the 2026-12-04 workspace-normalization prompt/reports,
  and `tests/Tempest.Game.Tests/TestResults/` diagnostics, including hang
  dumps.
- Current accepted checkpoint: Levels 1–48 accepted; Level 48 terminal;
  Level 49+ unsupported. The starting production tree and the
  [Levels 44–48 final closeout](2026-12-07-level44-48-final-closeout-report.md)
  support that checkpoint.
- Primary source: the local [Atari ROM-derived disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
  especially the `$9607` parameter tables and their consumers.
- The [Levels 44–48 ROM investigation](2026-12-06-level44-48-rom-configuration-investigation-report.md)
  supplies the already-validated table/consumer interpretation and effective
  level mapping. Its initial Pulsar and Spiker-translation uncertainties were
  resolved for Levels 44–48 by the subsequent
  [Levels 44–48 implementation report](2026-12-06-level44-48-bounded-production-implementation-report.md)
  and accepted closeout; the old unresolved claims were not carried forward
  as current evidence for Levels 49–64.
- The [Level 34 supply correction](2026-12-05-level34-supply-investigation-report.md)
  remains the current correction for interpreting the table's bounds as
  hexadecimal parameter-level values, not decimal displayed-level ranges.
- No raw-ROM verification was performed. Findings are **ROM-BACKED by the
  local disassembly listing**, not newly **ARCADE-OBSERVED**.

## Per-level implementation-readiness table

Supply is the base/medium ordinary pending supply; Hard supply is the result
after the ROM difficulty adjustment. Per-type maxima are individual
ROM-backed creation/availability caps, not values that can all be summed and
assumed to coexist.

| Displayed level | Base/medium supply | Hard supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs (ROM Fuzzballs) | Max Spikers | Spiker raw speed | Existing C# translation | Evidence / confidence |
|---:|---:|---:|---:|---:|---:|---:|---:|---|---|---|
| 49 | 31 | 35 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 50 | 32 | 36 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 51 | 33 | 37 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 52 | 34 | 38 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 53 | 35 | 39 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 54 | 36 | 41 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 55 | 37 | 42 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 56 | 38 | 43 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 57 | 39 | 44 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 58 | 40 | 45 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 59 | 41 | 46 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 60 | 42 | 47 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 61 | 43 | 48 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 62 | 44 | 50 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 63 | 45 | 51 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |
| 64 | 46 | 52 | 3 | 5 | 3 | 3 | 1 | `$D0` | `1.5f` | ROM rows HIGH; existing translation |

## Minimum/admission parameters

All rows below directly cover every target parameter level `$31–$40`, so a
range summary avoids duplicating identical values 16 times.

| ROM parameter | Table row/range | Levels 49–64 | Qualification |
|---|---|---:|---|
| `min_tankers` | `$94FE`, `$28–$63` | 1 | ROM minimum/admission parameter; not a final whole-wave total |
| `min_flippers` | `$94D1`, `$05–$63` | 0 | Zero means this minimum-gated selector does not require Flippers; it does not by itself prove every other route is ineligible |
| `min_pulsars` | `$9524`, `$21–$63` | 1 | ROM minimum/admission parameter; not a final whole-wave total |
| `min_fuzzballs` | `$9549`, `$1B–$63` | 1 | ROM minimum/admission parameter; project species name is Fuseball |
| `min_spikers` | `$94A0`, `$2C–$63` | 1 | ROM minimum/admission parameter; no Spiker lifecycle was investigated |

The listing's comment at `$9607` describes these as desired minima used to
choose a type when its active count is below the parameter. The consumer at
`$9A2F–$9A3C` checks unsatisfied minima, and the random-priority loop at
`$9A61–$9A7A` skips zero-minimum types. These values therefore describe
selection/admission parameters, not fixed totals over an entire wave. This
bounded investigation did not reverse-engineer the remaining selection
algorithm.

## ROM table decoding and interpretation

### Displayed-level to parameter-level mapping

At `$92C5–$92D4`, the ROM loads `curlevel` and increments it to form the
effective parameter level in `$2B`; the 16-level target values are `$31–$40`.
The 16-level table dispatcher at `$92D6` reads the pointers starting at
`$9607`. The target effective parameter levels are exactly the hexadecimal
indices shown in the table ranges below; they are not decimal ranges written
as hexadecimal.

### Ordinary supply and Hard difficulty

`wave_enemies` is table `$9607_4F`, written through the `$9653` pointer to
`$015B`. Its target row at `$95D4` is:

```text
08 31 40 1F 01
```

The established `$08` row form yields the starting value `$1F` at `$31` and
adds one for each succeeding parameter level through `$40`. Thus displayed
Levels 49–64 receive base/medium supplies 31–46 inclusive.

This value is ordinary pending supply, not simultaneous actors or fixed
species composition. New-wave setup copies `wave_enemies` to
`enemies_pending` at `$9233–$9237`, initializes pending descriptors beginning
at `$9250`, and successful admission decrements the pending count at `$993C`.
Cargo identities, active actors, recycled/re-entering actors, and visible
actors over the full wave must not be equated with this scalar.

For Hard difficulty, `$936E–$9377` shifts `wave_enemies` right three times
and adds the shifted value back with the final shift's carry. For base supply
`n`, the result is:

`n + floor(n / 8) + bit2(n)`

Here `bit2(n)` is the value of bit 2 of `n`, conveyed by the carry from the
third right shift. Easy and Medium/default leave this supply unchanged. The
Hard values in the main table apply that operation to each base value; no
fixed whole-wave species totals are inferred.

### Per-species maxima

| ROM parameter | Table row/range | Levels 49–64 | Interpretation |
|---|---|---:|---|
| `max_tankers` | `$951B`, `$2D–$63` | 3 | Explicit per-type creation/availability cap |
| `max_flippers` | `$94E6`, `$1A–$63` | 5 | Explicit per-type creation/availability cap |
| `max_pulsars` | `$953C`, `$21–$63` | 3 | Explicit per-type creation/availability cap |
| `max_fuzzballs` | `$955E`, `$28–$63` | 3 | ROM calls these Fuzzballs; project calls them Fuseballs |
| `max_spikers` | `$94C8`, `$2B–$63` | 1 | Explicit per-type creation/availability cap |

The availability calculation at `$99A5–$99BE` subtracts each current type
count from that type's maximum. The ROM has a separate aggregate active-enemy
gate; `max_enm` at `$9607_4B` is 6 for `$01–$63`, and the admission gate is at
`$98A7–$98B7`. Neither aggregate capacity nor the sum of species maxima
replaces any individual row. The listing's maximum-row comment cautions that
the value is the count at which creation stops; this report does not claim
that all maxima coexist or audit every exceptional identity/cargo path.

The later Levels 44–48 accepted configuration also uses Pulsar maximum 3;
that accepted result is a consistency check only. Levels 49–64's value is
independently established by their own active ROM parameter range
`$31–$40` within `$953C`'s `$21–$63` range.

### Spiker speed and existing translation

`spd_spiker_lsb` is table `$9607_5F`, selected through the `$9663` pointer.
The row at `$9459` is `0A 31 63 D0`; therefore every target parameter level
`$31–$40` uses raw Spiker speed `$D0`. It is constant across the target range.
Initialization at `$9382–$938B` passes this value to `crack_speed` at
`$93E0`; the established cracked pair for `$D0` is `$FE80`.

The existing C# **PROJECT TRANSLATION** is `1.5f` for raw `$D0`, present in
[Level27WaveSelection](../../src/Tempest.Game/Levels/Level27WaveSelection.cs)
and asserted by
[Level27ProductionTests](../../tests/Tempest.Game.Tests/Level27ProductionTests.cs).
`ActiveSpikerSpeedResolver` maps raw `$D0` to cracked pair `$FE80`. This is the
project's practical host movement value, not a claim that floating-point host
units numerically equal the ROM fixed-point representation. The accepted
Level 43 implementation also retains the C# `$D0` / `1.5f` path, but that
accepted path does not change the ROM row for Level 43. Levels 44–48 instead
use raw `$D8` / `1.5625f`; their accepted values are not evidence for the
target range, whose raw row is directly `$D0`.

## Parameter-transition summary

- **Base/medium supply:** changes at every level: 31 at Level 49, then +1 per
  displayed level, ending at 46 at Level 64. The direct row boundary is
  `$31–$40` (`$95D4`).
- **Hard supply:** changes at every level as the base rises, with ROM
  shift/carry increments visible in the table (for example 39 → 41 between
  Levels 53–54 and 48 → 50 between Levels 61–62).
- **Maximum Tankers:** constant 3 throughout; the applicable range starts at
  `$2D`, before this target range.
- **Maximum Flippers, Pulsars, Fuseballs, and Spikers:** respectively 5, 3,
  3, and 1 throughout; their applicable rows all cover `$31–$40`.
- **Minimum/admission values:** Tankers 1, Flippers 0, Pulsars 1, Fuseballs 1,
  Spikers 1 throughout; each direct row covers the entire target range.
- **Spiker raw speed:** constant `$D0` throughout the range. The adjacent
  Level 48 row is `$D8` through `$30`; `$D0` begins at `$31` (Level 49).
- No investigated maximum, minimum, or speed row changes inside Levels
  49–64. Only the supply fields vary level by level.

## Enemy Composition Verification

This bounded configuration investigation independently establishes the active
`$31–$40` supply, minimum, and maximum table values requested above, and
records the aggregate `max_enm` value. It does **not** establish fixed versus
variable whole-wave composition, ordinary-versus-cargo identity accounting,
all exceptional identity sources, or the complete physical-record envelope;
those broader analyses were expressly outside this task's selection/cargo
scope.

**Result: PARTIALLY VERIFIED.** The requested configuration is directly
supported and no requested supply or species parameter is unknown. This
section is not a claim of full enemy-composition equivalence and does not
replace any additional composition verification required by project policy
before a later production implementation.

## Unresolved results and pattern-based candidates

- **Requested fields unresolved:** none.
- **PATTERN-BASED CANDIDATE suggestions:** none. All reported numbers come
  directly from active disassembly ranges and the established difficulty
  operation; no extrapolated candidate was needed.
- Broader composition questions listed above remain outside this investigation,
  rather than being presented as resolved by the parameter values.
- **Manual MAME observations:** no specific MAME observation is needed to
  settle a requested ROM-table field. No MAME/gameplay investigation was
  performed. Neal's eventual manual gameplay acceptance remains a later
  implementation gate, not a ROM-data uncertainty identified here.

## Implementation-readiness assessment

**READY** for the requested Levels 49–64 configuration evidence: supply,
Hard adjustment, all requested species minimum/maximum parameters, raw Spiker
speed, and an existing practical translation are established directly or by
an existing validated project translation. These values fit a combined
range-based implementation, with per-level supply as the only changing
configuration.

This is not implementation authorization. The broader composition items
identified above must be covered by applicable existing evidence or the
project-required verification in any later implementation task; this
investigation deliberately did not start that separate work. No Neal decision
is needed for any requested configuration value.

## Required exclusions and disposition

- Color/palette was **not investigated**.
- The supplied `TEMP\Screenshots\Level-49 MAME` screenshots were **not
  inspected or enumerated**.
- Spiker lifecycle/behavior was **not reinvestigated**; only its speed
  parameter and existing translation were examined.
- No implementation, production/test/configuration edit, game launch, or MAME
  launch occurred.
- The paired records created for this task are the substantive user prompt
  and this report.

## Final Git/worktree state

- Branch remains `master`; HEAD remains
  `c4905ede1ca8f59360244115d147e3e8f3f57724`; upstream remains
  `origin/master`.
- No files were staged; no commit or push was made.
- Only the authorized paired AI-Logs records were added:
  `AI-Logs/Prompts/2026-12-07-level49-64-rom-configuration-investigation-prompt.md`
  and
  `AI-Logs/Reports/2026-12-07-level49-64-rom-configuration-investigation-report.md`.
- The pre-existing `.gitignore` modification, `.cursor/`, workspace
  normalization records, and `TestResults/` diagnostics remain untouched.
- Levels 49–64 remain unimplemented; Level 65 work was not started.
