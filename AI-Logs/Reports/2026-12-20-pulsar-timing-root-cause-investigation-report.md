# Pulsar Timing Root-Cause Investigation

Date: 2026-12-20

## A. Executive conclusion

**Disposition: ROOT CAUSE ESTABLISHED IN C#; ELAPSED ARCADE CADENCE REMAINS
NOMINAL/UNMEASURED.**

The excessive Level 65-99 behavior is not caused by Pulsar update duplication.
The global pulse clock advances once per active-play fixed step, before enemy
updates and collision. It is caused by the legacy production timing path
combining a ROM-derived counter step with an unrelated, fixed 39-tick hazard
countdown.

- Levels 17-32 and diagnostic Level 200 use the accepted configured 120/16 clock:
  2,000 ms cycle, 266.667 ms hazard, 1,733.333 ms safe.
- Levels 33-99 fall through to the legacy clock. It advances a 0-180 phase,
  triggers a pulse in the `71..109` window, then runs a constant 39-tick
  hazard countdown independently of the phase.
- Levels 33-64 retain the default phase step 1.
- Levels 65-99 use the ROM raw `pulse_beat` byte `$08` as a direct C# phase step.
  The 39-tick countdown then occupies almost the entire accelerated recurrence:
  39 active ticks plus 7 safe ticks, repeating every 46 fixed updates.

That produces 1.304 Hz events with an approximately 650 ms destructive phase and
only 116.667 ms safe at Levels 65+. The player therefore receives almost no lane-
change opportunity. This accounts for the manual Level 65+ observation without
changing Pulsar counts, movement, damage, or Blaster speed.

The issue is shared by the legacy production path, but its expression differs:

- Level 17-32 has the accepted 120/16 configured behavior.
- Level 33-48 and 49-64 use the same 181/39 legacy clock because level-specific
  ROM `pulse_beat` values 4 and 6 are not wired into `PulseAccumulatorStep`.
- Level 65-99 wire raw `$08` into the legacy phase, creating the severe 39/46
  active/safe failure.

Recommended action: authorize a later correction milestone that replaces the
legacy 33-99 pulse window/countdown combination with one centralized,
cadence-aware production oscillator. Preserve the existing Level 200 120/16
override and keep the accepted 17-32 policy unchanged unless explicitly
authorized. Do not "fix" this by merely changing 8 to 1 or increasing an
arbitrary delay.

## B. Current C# timing

### Production path

- The simulation is fixed at 60 Hz:
  [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:29).
- `AdvancePulseClock` runs exactly once in the active-play branch:
  [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:902).
- `UpdatePulsars` runs once afterward:
  [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:945),
  [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:3822).
- Collision reads the shared `Pulsing` state once:
  [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:3870).
- `Pulsar.Update` is an actor lifecycle/movement function; it does not advance
  pulse timing: [Pulsar.cs](../../src/Tempest.Game/Gameplay/Pulsar.cs:102).

The configured path is selected only for displayed Levels 17-32 and Level 200:
[LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs:99).
Its 120-cycle/16-hazard values are defined in
[Pulsar.cs](../../src/Tempest.Game/Gameplay/Pulsar.cs:28).

The legacy path is in
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs:3719):

1. `pulsePhase += PulseAccumulatorStep`;
2. wrap only when `pulsePhase > 180`;
3. trigger when `pulsePhase` is 71 through 109;
4. set `productionPulseUpdatesRemaining` to the constant 39;
5. remain destructive for 39 simulation updates even if phase wraps;
6. play one audio event on entry to the trigger window.

The 39/181 constants are in
[DebugController.cs](../../src/Tempest.Game/Debug/DebugController.cs:119).
Levels 65-99 explicitly assign raw `$08` to `PulseAccumulatorStep`:
[LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs:2401),
[LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs:2454),
[Level65Through80WaveSelection.cs](../../src/Tempest.Game/Levels/Level65Through80WaveSelection.cs:26),
[Level81Through99WaveSelection.cs](../../src/Tempest.Game/Levels/Level81Through99WaveSelection.cs:28).
The Level 49-64 factory does not assign a pulse step, so it retains the default
1: [LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs:2268).

### Representative production results

Values below are deterministic C# results at 60 fixed updates/second after the
shared clock is in steady state. "Complete cycle" is the active-to-active
recurrence actually produced by the implementation.

| level(s) | step / path | cycle updates | hazard | safe | cycle | hazard | safe | frequency |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 17 | configured 120/16 | 120 | 16 | 104 | 2,000.000 ms | 266.667 ms | 1,733.333 ms | 0.500 Hz |
| 33 | legacy step 1 | 181 | 39 | 142 | 3,016.667 ms | 650.000 ms | 2,366.667 ms | 0.331 Hz |
| 49 | legacy step 1 | 181 | 39 | 142 | 3,016.667 ms | 650.000 ms | 2,366.667 ms | 0.331 Hz |
| 65 | legacy step 8 | 46 | 39 | 7 | 766.667 ms | 650.000 ms | 116.667 ms | 1.304 Hz |
| 81 | legacy step 8 | 46 | 39 | 7 | 766.667 ms | 650.000 ms | 116.667 ms | 1.304 Hz |

The Level 65+ sequence starts a hazard at update 9, ends it at update 48, and
starts the next hazard at update 55 (relative to the steady-state probe).
Although the internal 0-180 phase itself wraps every 23 updates for step 8,
the independent 39-update hazard suppresses retriggering through one wrap and
produces the 46-update observable recurrence.

The legacy clock also runs while there are no Pulsars. By contrast, the 17-32
configured clock resets when none exist and starts the first admitted Pulsar
at a safe boundary. That is a secondary lifecycle inconsistency, not a cause of
duplicate clock advancement.

### Level 200

Level 200 is a direct-start development diagnostic cloned from Level 17. It
uses the same configured `AdvanceConfiguredPulsarPulseClock` path, the same
120/16 baseline, and a 5-Pulsar cap:
[LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs:958).
Its 2,000/266.667/1,733.333 ms values are accepted project diagnostic behavior.
They isolate oscillator and audiovisual behavior, but are not automatically
arcade timing authority. A future production correction must preserve these
Level 200 values and its existing audio preparation.

## C. Atari ROM evidence

The ROM uses a signed 8-bit global `pulsing` value and a direction-changing
`pulse_beat`. They are described at
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:207).
After enemy movement, `move_enemies` performs:

`pulsing += pulse_beat`

then reverses the beat at the positive `$0F` and negative `$C1` bounds:
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:3554).
The sign of `pulsing` supplies the destructive condition in `eact_22`, while
`eact_26` derives the shared Pulsar pulse/lane-flip condition from the current
and next sign:
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:3690),
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:3749).

The level table in
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:2728)
establishes:

- Levels 1-48: `$04`;
- Levels 49-64: `$06`;
- Levels 65-99: `$08`.

Simulating the literal 8-bit signed oscillator from initialization `$FF`
gives:

| ROM beat / levels | full cycle passes | destructive passes | safe passes | destructive duty |
|---:|---:|---:|---:|---:|
| `$04` / 17-48 | 40 | 7 | 33 | 17.5% |
| `$06` / 49-64 | 28 | 5 | 23 | 17.9% |
| `$08` / 65-99 | 20 | 3 | 17 | 15.0% |

This is a materially different model from C#'s 181/39 phase/countdown. In
particular, ROM high-level destructive duty is 15%; C# Level 65+ is 39/46, or
84.8%.

The disassembly's normal loop waits for `$53 >= 9`, clears it, and dispatches
`state_04`; `state_04` calls `move_enemies` once. The interrupt increments `$53`
once:
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:8924),
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md:10565).
The prior bounded project reconciliation of the MAME configuration establishes
a nominal 246.09375 IRQ/s and therefore `246.09375 / 9 = 27.34375` `state_04`
passes/s, or 36.571429 ms/pass. This is a nominal upper cadence, not a runtime-
measured effective rate.

Using that nominal cadence, ROM-equivalent durations are:

| levels | cycle | hazard | safe | frequency |
|---|---:|---:|---:|---:|
| 17-48 | 1,462.857 ms | 256.000 ms | 1,206.857 ms | 0.684 Hz |
| 49-64 | 1,024.000 ms | 182.857 ms | 841.143 ms | 0.977 Hz |
| 65-99 | 731.429 ms | 109.714 ms | 621.714 ms | 1.367 Hz |

Classification:

- **ROM-BACKED:** signed accumulator, `$0F`/`$C1` bounds, beat values by level,
  `state_04` calling `move_enemies` once, and `$53 >= 9` gating.
- **NOMINAL MAME/ROM TRANSLATION:** the 27.34375-Hz elapsed conversion and all
  table durations above. Runtime delay/backlog can reduce the effective pass
  rate.
- **UNKNOWN:** exact effective elapsed arcade cadence without a fresh bounded
  runtime measurement.

The 17-32 2,000/266.667 ms C# project calibration is close to the ROM nominal
hazard but intentionally slower in total cycle. It is a **PROJECT DECISION**,
not evidence that the configured clock is literal ROM arithmetic.

## D. MAME evidence

**No new MAME measurements were performed.**

No MAME execution was necessary to establish the C# mechanism: the C# source and
ROM signed-counter arithmetic independently expose the defect. The existing
local cadence reconciliation was reused, with its qualification that the
27.34375-Hz figure is nominal rather than runtime measured. A fresh bounded MAME
measurement would be useful only to select final elapsed-time constants and
confirm effective cycle variation under load, not to identify the C# root cause.

If performed later, the smallest useful measurement is one steady Level 65 (or
Level 81) observation of three consecutive positive/negative `pulsing` sign
intervals, with emulated-state timestamps. No Test Player or visual gameplay
automation is required.

## E. Recommended correction

The smallest justified implementation is a centralized production Pulse
oscillator that expresses ROM semantics directly:

1. Keep the single call per `RunOneStep`.
2. Preserve a level-derived beat (`$04`, `$06`, `$08`) and signed boundary
   behavior, rather than applying the raw beat to the current 181-unit positive
   phase.
3. Preserve equivalent state using a fractional/fixed-point accumulator so one
   ROM pass is advanced at the calibrated `state_04` cadence relative to C#'s
   60 Hz. Do not truncate ROM beat timing into "raw byte equals C# update."
4. Derive `Pulsing` from that oscillator state. Remove the independent 39-tick
   `productionPulseUpdatesRemaining` hazard as the production source of truth.
5. Retain existing collision, damage, actor movement, enemy identity, supply,
   lane behavior, and audio event-entry semantics.
6. Keep the Level 200 120/16 override and its audio preparation unchanged.
7. Keep the accepted Level 17-32 120/16 policy unchanged in the first correction
   unless a later separate milestone explicitly reopens its project calibration.
8. Add explicit production policies for 33-48, 49-64, and 65-99. A nominal
   60-Hz integer approximation would be 88/15, 61/11, and 44/7 updates for
   cycle/hazard respectively, but exact phase accumulation is preferable to
   avoid recurring rounding drift. Final elapsed constants should be checked
   against the bounded MAME measurement described above before acceptance.

Expected effect: Level 65-99 returns from an 84.8% destructive duty cycle with
117 ms safe gaps to roughly a 15% destructive duty cycle with about 622 ms safe
at nominal arcade cadence. Levels 33-64 receive level-correct beat behavior
instead of both using the default step-1 legacy recurrence. Level 17-32 and
Level 200 remain behaviorally frozen.

Principal risk: the exact effective `state_04` cadence remains runtime
unmeasured, so a fixed 60-Hz integer translation could over- or under-correct
elapsed timing. A fractional ROM-pass model plus a direct MAME timing oracle
reduces that risk. Per-level delay tuning, changing Pulsar counts, or adding
lane immunity would obscure the demonstrated cause and are not recommended.

## F. Validation plan

Focused tests should be added in a later implementation milestone:

1. Exact configured cycle, destructive, and safe updates for policy ranges
   17-32, 33-48, 49-64, 65-99, and Level 200.
2. Exact transition boundaries, including last safe update, first hazard
   update, last hazard update, and next safe update.
3. Three or more consecutive cycles with no accumulator drift.
4. Deterministic fixed-step behavior across ordinary update, PlayerDying freeze,
   death/re-entry, and safe-cycle materialization.
5. Representative levels 17, 33, 49, 65, and 81.
6. ROM beat scaling and 15-18% destructive duty by level range.
7. Level 200 remains exactly 120/16 and its audio-preparation duration remains
   unchanged.
8. The pulse clock advances once per active-play step and never updates during
   PlayerDying.
9. No unrelated Flipper, Tanker, Spiker, Fuseball, enemy-shot, enemy supply, or
   concurrency timing changes.
10. Pulsar death, Super Zapper resolution, Tanker cargo release, reconstruction,
    and lifecycle identity remain unchanged.

Reuse existing coverage in:

- `PulsarBehaviorProductionTests` for 17-32 configured phases and production
  identity/reconstruction;
- `Level200PulsarDiagnosticTests` for 120/16 boundaries, overrides, audio, and
  preserved diagnostic behavior;
- `AudioEventTests` for one event per hazard entry;
- `SimulationTests` for shared-lane collision and the single shared clock;
- Level 18+ production tests for actor lifecycle and collision behavior.

Manual acceptance must be performed by Neal after a future implementation.
Use direct Level 17, 33, 49, 65, and 81 normal gameplay, with Level 65 and 81
the primary acceptance gates. Neal must be able to change lanes during safe
intervals without the existing near-continuous hazard; Pulsars must remain
dangerous. Invincibility may support observation but cannot establish
playability.

## G. Repository status

Starting state:

- branch: `master`;
- tracking: `origin/master`;
- HEAD: `3b1487766fca2b2b4a355a8b00b902a5648d4e4d`;
- the worktree and index already contained numerous unrelated modifications and
  untracked files, including the currently changed `TempestGame.cs`;
- the index was empty.

Investigation outcome:

- No production or test file was modified by this task.
- No ROM, recording, MAME, or protected user/reference file was modified.
- The only files created by this task are this report and its paired prompt:
  - `AI-Logs/Prompts/2026-12-20-pulsar-timing-root-cause-investigation-prompt.md`
  - `AI-Logs/Reports/2026-12-20-pulsar-timing-root-cause-investigation-report.md`
- No files were staged.
- No commit or push occurred.
- No interactive game, MAME session, build, or test suite was run.
