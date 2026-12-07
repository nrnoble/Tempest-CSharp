# Levels 44–48 ROM Configuration Investigation

Date: 2026-12-06

## Executive result

**ROM investigation: COMPLETE; arcade-effective Pulsar maximum and practical
Spiker-speed translation remain unresolved.** No Levels 44–48 implementation
was performed.

The local disassembly independently selects effective parameter levels `$2C`
through `$30` for displayed Levels 44–48. Its medium/default `wave_enemies`
row gives 33, 34, 35, 36, and 37 original pending units, respectively. The
ROM per-type maximum rows give Tankers 2 on Level 44 and 3 on Levels 45–48;
Flippers 5; Pulsars 3; Fuseballs (ROM name: Fuzzballs) 3; and Spikers 1.
Spiker raw speed is `$D8` for all five levels.

Two conflicts must be preserved for Neal's later decision:

1. The ROM Pulsar maximum row is 3 on Levels 44–48, while accepted Levels
   40–43 use a maximum of 5 supplied by Neal. The ROM row is clear, but the
   effective arcade maximum for the new levels is **UNRESOLVED**; do not
   extrapolate either value from neighboring levels.
2. The ROM speed row is `$D8` on Levels 44–48. Existing C# has a tested
   `$D8`-to-`1.5625f` project translation on earlier levels, but the accepted
   Levels 39–43 path currently reuses Level 27's `$D0` / `1.5f` mapping.
   The practical Levels 44–48 speed choice is therefore **UNRESOLVED**.

## Scope and conduct

- **IN SCOPE:** ROM-backed total ordinary supply, individual ROM species
  maxima, and Spiker speed for each of Levels 44–48.
- **OUT OF SCOPE:** all Spiker lifecycle/behavior, presentation, other enemy
  behavior, and unrelated later levels. Level 43's accepted behavior was not
  reconsidered.
- The only files created were this report and the paired prompt:
  [investigation prompt](../Prompts/2026-12-06-level44-48-rom-configuration-investigation-prompt.md).
- No production code, tests, configuration, or durable accepted-behavior
  document was changed. No game or MAME was launched; no raw ROM copy,
  screenshot, video, protected recording, or private scratchpad was inspected.
- No tests or builds were required or run for this read-only investigation.
- Nothing was staged, committed, or pushed.

## Starting state, authority, and freshness

- Branch: `master`; HEAD: `eb06d33832dcde1fbd7f4eb808a5b10037cfbff9`;
  upstream: `origin/master`.
- Starting index was empty.
- Pre-existing unrelated state was preserved: modified `.gitignore`;
  untracked `.cursor/`, the 2026-12-04 workspace-normalization prompt and
  reports, and `tests/Tempest.Game.Tests/TestResults/` diagnostics including
  hang dumps.
- The current accepted checkpoint is Levels 1–43, Level 43 terminal, and
  Level 44+ unsupported. The user's task explicitly freezes Levels 1–43.
- Primary evidence was the local [Atari ROM-derived disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md), especially its `$9607` parameter table, parameter dispatcher, and the consumers described below.
- The current [Level 43 final closeout](2026-12-06-level43-final-closeout-report.md)
  and [Levels 39–43 implementation report](2026-12-06-level39-43-bounded-production-implementation-report.md)
  were used only to identify accepted-state constraints and cross-level
  conflicts, not as proof of unknown Levels 44–48 values.
- The [Level 34 supply correction](2026-12-05-level34-supply-investigation-report.md)
  is the current corrective evidence for interpreting the wave-supply row:
  it establishes that range bounds are hexadecimal and that the prior Level
  33 `$1B-$27` interpretation as decimal Levels 31–40 was wrong. Its
  supersedence is limited to the specified earlier Level 33 supply finding;
  it does not authorize changing frozen levels.
- No independent raw-ROM verification was performed. Findings below are
  **ROM-BACKED by the project-local disassembly**, not newly
  **ARCADE-OBSERVED**.

## Implementation-readiness table

The supply column is medium/default base supply; hard-mode results are shown
in parentheses. Pulsar cells distinguish the decoded ROM cap from the
unresolved arcade-effective cap. Spiker speed cells distinguish raw ROM data
from the unconfirmed host translation.

| Level | Total enemy supply/count | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Spiker speed | Evidence / confidence |
|---|---:|---:|---:|---:|---:|---:|---|---|
| 44 | 33 (hard: 37) | 2 | 5 | 3 ROM; arcade-effective **UNRESOLVED** | 3 | 1 | raw `$D8`; host mapping **UNRESOLVED** | ROM rows HIGH; Pulsar and host-speed conflict MEDIUM |
| 45 | 34 (hard: 38) | 3 | 5 | 3 ROM; arcade-effective **UNRESOLVED** | 3 | 1 | raw `$D8`; host mapping **UNRESOLVED** | ROM rows HIGH; Pulsar and host-speed conflict MEDIUM |
| 46 | 35 (hard: 39) | 3 | 5 | 3 ROM; arcade-effective **UNRESOLVED** | 3 | 1 | raw `$D8`; host mapping **UNRESOLVED** | ROM rows HIGH; Pulsar and host-speed conflict MEDIUM |
| 47 | 36 (hard: 41) | 3 | 5 | 3 ROM; arcade-effective **UNRESOLVED** | 3 | 1 | raw `$D8`; host mapping **UNRESOLVED** | ROM rows HIGH; Pulsar and host-speed conflict MEDIUM |
| 48 | 37 (hard: 42) | 3 | 5 | 3 ROM; arcade-effective **UNRESOLVED** | 3 | 1 | raw `$D8`; host mapping **UNRESOLVED** | ROM rows HIGH; Pulsar and host-speed conflict MEDIUM |

`MaximumFlippers` is an explicit ROM maximum of 5; it is not an inference
from the aggregate actor limit. The minimum-Flipper row is zero for these
levels, so the ROM ordinary selector does not directly choose Flippers in its
minimum-gated random-selection path. Tanker cargo can still consume Flipper
availability. The ROM writes “Fuzzball”; “Fuseball” is the project's species
name.

## ROM table decoding and interpretation

### Effective-level mapping

The level-parameter setup at `$92C5-$92D4` uses the current level and adds one
to form the effective parameter level. Thus displayed Levels 44–48 select
`$2C`, `$2D`, `$2E`, `$2F`, and `$30`. The `$9607` table dispatcher selects
the parameter rows; the ranges below are inclusive hexadecimal ranges.

### Total ordinary supply

The `wave_enemies` row is table `$9607_4F`, stored at `$015B`. Its relevant
entry is at `$95CF`: `.chunk 5 ; 08 28 30 1D 01`. The established `$08` row
form is a start value plus one for each succeeding level across `$28-$30`.
Evaluating it at `$2C-$30` gives `$21-$25`, or 33–37 decimal.

This value is the base/medium pending supply, not a simultaneous population
or a fixed species composition:

- `$9233-$9237` copies `wave_enemies` into `enemies_pending`.
- `$9250-$926C` initializes one pending descriptor for each pending entry.
- A successful admission decrements `enemies_pending` at `$993C`.
- Hard difficulty adds the result of the ROM shift/carry calculation at
  `$936E-$9377`; Easy and Medium/default do not modify this supply.
- Cargo identities, active actors, simultaneous actors, recycled/re-entering
  actors, and visible actors over a wave are not this scalar.

Hard results in the table are calculated from the code's
`wave_enemies + floor(wave_enemies / 8) + bit2(wave_enemies)` operation.
No fixed whole-wave species totals are inferred.

**Cross-level discrepancy:** current accepted C# documentation gives supply
31 for Levels 39–40 and 35 for Levels 41–43. Applying the corrected local
table interpretation to effective `$27-$2B` instead yields 27, 29, 30, 31,
and 32. This report does not revise or reopen accepted Levels 39–43; the
discrepancy is recorded because the current C# values are not proof of the new
ROM rows. The Level 34 supply correction independently documents the relevant
hexadecimal range-reading correction.

### Per-type concurrency maxima

The `$9607` maximum rows and decoded values for the target range are:

| ROM field | Target row | Levels 44–48 | Meaning / qualification |
|---|---|---:|---|
| `max_tankers` | `$9517`: `$21-$2C => 2`; `$951B`: `$2D-$63 => 3` | 2 on 44; 3 on 45–48 | Explicit Tanker creation cap; the change is at Level 45. |
| `max_flippers` | `$94E6`: `$1A-$63 => 5` | 5 | Explicit Flipper availability cap; cargo can consume this species allowance. |
| `max_pulsars` | `$953C`: `$21-$63 => 3` | 3 ROM | Explicit ROM cap. Arcade-effective value unresolved because accepted Levels 40–43 use 5. |
| `max_fuzzballs` | `$955E`: `$28-$63 => 3` | 3 | Explicit ROM Fuzzball cap; corresponding project species is Fuseball. |
| `max_spikers` | `$94C8`: `$2B-$63 => 1` | 1 | Explicit ROM Spiker cap. No lifecycle behavior was investigated. |

These are per-type creation/availability caps: the selector at `$99A5-$99BE`
calculates `max_* - n_*`, and `$99DF-$99F9` limits available type counts by
remaining aggregate capacity. The independent aggregate gate is
`enemies_in + enemies_top >= max_enm` at `$98A7-$98B7`; the `max_enm` row
`$9607_4B` is 6 for `$01-$63`. Enemy records are indexed through 6, but the
active admission threshold is six. Neither aggregate fact replaces any
per-type maximum, and the per-type values must not be added together as a
claim that all maxima can coexist.

The minimum rows also show Tanker 1, Pulsar 1, Fuseball 1, and Spiker 1 for
the target ranges, so these maximum rows are active rather than dormant.
Flipper minimum is zero throughout the target range; its maximum remains an
explicit species-availability cap, not evidence that the ordinary selector
directly admits Flippers.

**Pulsar conflict and confidence:** confidence that the local ROM table
encodes 3 is HIGH. Confidence in the arcade-effective Levels 44–48 maximum
is MEDIUM / unresolved because the current accepted Levels 40–43 report
records maxima of 5 for Levels 40–43 as **ARCADE-OBSERVED / SUPPLIED BY
NEAL**, despite the same ROM `$21-$63` row encoding 3. Those observations
do not establish Levels 44–48; neither value is extrapolated.

## Spiker speed

The `spd_spiker_lsb` parameter is table `$9607_5F`, written through the
`$9663` pointer. Its rows include `$21-$30 => $D8` (`$9455`), so each target
level has raw speed `$D8`; the raw value is constant across Levels 44–48.
Initialization at `$9382-$938B` calls `crack_speed` at `$93E0`, which
produces the per-type fixed-point movement pair; the listing's shift/rotate
sequence yields `$FEC0` (MSB `$FE`, LSB `$C0`) for input `$D8`. The generic
movement action uses the per-type speed values at `$9C63-$9C73`. This
establishes a movement speed input, not a new Spiker lifecycle claim.

The project has an existing `$D8` **PROJECT TRANSLATION** to `1.5625f` in
Levels 28, 30, and 31, with production tests asserting those constants
(`Level28WaveSelection`, `Level30WaveSelection`, `Level31WaveSelection` and
their production tests). It is a host-unit translation, not the ROM byte or
a claim of direct numeric equivalence.

The current accepted Levels 39–43 Spiker creation path in `TempestGame.cs`
instead reuses `Level27WaveSelection.SpikerSpeedRaw` `$D0` and
`MediumSpikerSpeed` `1.5f`. Level 43's active ROM speed row is `$D8`.
Accepted Level 43 behavior remains protected; this investigation neither
changes it nor reopens its lifecycle. Since the task requests the speed and
also requires reuse of accepted Level 43 behavior, the exact Level 44–48
practical C# speed cannot be selected from that current path alone.

**Result:** ROM raw speed **$D8, HIGH confidence**, unchanged for all five
levels. Existing host candidate **1.5625f, PROJECT TRANSLATION**, but its
application to Levels 44–48 is **UNRESOLVED** against the accepted Level 43
path. No screenshot/video speed calibration was attempted.

## Cross-level findings and manual MAME follow-up

### Identical ROM values across Levels 44–48

- Medium/default supply does **not** stay constant; it increases by one each
  level, from 33 to 37.
- Maximum Flippers 5, Maximum Pulsars 3 (ROM row), Maximum Fuseballs 3, and
  Maximum Spikers 1 are constant in their decoded table rows.
- Maximum Tankers changes from 2 at Level 44 to 3 beginning at Level 45.
- Spiker raw speed remains `$D8` for all five levels.

### Manual MAME observations Neal should decide before implementation

Only the following arcade-effective items remain unresolved:

1. **Pulsar cap:** on each of Levels 44, 45, 46, 47, and 48, record the
   largest simultaneous number of active Pulsars reached during a normal
   wave. Record the total active-enemy count at that point so a six-enemy
   aggregate admission gate is not mistaken for the Pulsar-specific cap.
   This directly distinguishes the ROM row's 3 from any higher arcade
   maximum; do not infer the result from visible actors on a typical frame.
2. **Practical Spiker speed:** compare a Spiker's movement over the same
   fixed number of MAME update frames on Level 43 and Levels 44–48, at
   equivalent along-tube positions and difficulty. If using the debugger,
   sample the Spiker record's along coordinate across a fixed update count;
   avoid lifecycle transitions. This settles whether Levels 44–48 should use
   the existing D8 host translation or preserve the accepted Level 43 C#
   speed path. Do not retune growth, retreat, firing, or lane behavior.

No manual observation is required to decode the ROM table bytes or base
supplies; the recommendations above are limited to the unresolved
arcade-effective cap and practical host-speed choice.

## Required exclusions and disposition

- Spiker lifecycle and behavior were **not reinvestigated**. Only its
  maximum and speed input were decoded.
- No implementation, production/test/configuration edit, game launch, or MAME
  launch occurred.
- **Disposition:** bounded investigation complete; stop pending Neal's
  manual decisions above. Do not begin Levels 44–48 implementation
  automatically.

## Final Git/worktree state

Only the two authorized AI-Logs files were added:

- `AI-Logs/Prompts/2026-12-06-level44-48-rom-configuration-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-06-level44-48-rom-configuration-investigation-report.md`

HEAD remains `eb06d33832dcde1fbd7f4eb808a5b10037cfbff9` on `master`; the index
remains empty. The pre-existing `.gitignore`, `.cursor/`, workspace
normalization records, and test-result diagnostics remain untouched.
