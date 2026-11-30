# Level 20 Spiker Speed and Destroyability Root-Cause Investigation

Date: 2026-11-28

Status: **READ-ONLY INVESTIGATION COMPLETE - NO PRODUCTION CHANGE**

## 1. Executive summary

The Level 20 candidate's zero effective Spiker speed is rejected. The ROM
table lookup does not resolve the Level 20 Spiker raw value to `$00`: Level
20 falls in the `$15-$20` range, whose Spiker speed byte is `$D0`.

The ROM fixes `spd_spiker_lsb/msb` with `crack_speed`, and the Spiker P-code
`eact_0c` uses the shared enemy speed tables. In the ROM's signed 8.8
representation, `$D0` becomes `$FE80`, which is a climb displacement of
`1.5` along units per active P-code pass. The enemy-shot byte `$C0` becomes
`$FE00`, or `2.0` per active shot pass. Therefore the ROM-active invariant
is projectile progress `2.0 >` Spiker progress `1.5`.

The C# candidate instead supplied `MediumSpikerSpeed = 0f` and so produced
the stationary-deep-end defect. The ordinary shot collision method remains
able to destroy a normally moving Spiker. The independent collision rules
are not the root cause: movement into positive combat depth is missing.

ROM eligibility reconciles with Neal's MAME boundary observations. The
malformed ROM max-Spiker range near `$35-$27` does not establish a 35-42
Spiker eligibility: the ROM comment and subsequent `$2b-$63` range establish
no Spikers through 42 and eligibility at 43.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Tracked modifications: present across the existing Level 20 candidate and
  unrelated campaign/presentation work
- Relevant untracked files: `src/Tempest.Game/Levels/Level20WaveSelection.cs`,
  `tests/Tempest.Game.Tests/Level20ProductionTests.cs`, and existing Level 20
  prompt/report files
- Protected TEMP, UserData, Videos, recordings, screenshots, and ROM assets:
  not modified or used

## 3. Manual Level 20 defect evidence

**MAME-OBSERVED / MANUAL:** Neal reports that Level 20 Spikers remain at the
bottom/deep end, never climb, ordinary shots do not destroy them, Super Zapper
does destroy them, and the remaining stationary Spikers can deadlock a wave.
This behavior is manually rejected and requires a normal-moving Spiker
correction, not a completion or Zapper exception.

## 4. MAME eligibility evidence

**MAME-OBSERVED SPIKER ELIGIBILITY AND BEHAVIOR:**

- Levels 1-3: no Spikers
- Levels 4-16: Spikers present
- Levels 17-19: no Spikers
- Levels 20-32: Spikers present
- Levels 33-42: no Spikers
- Level 43: Spikers return

Neal also reports that whenever Spikers are present, movement is greater than
zero and Level 20 Spikers must climb/grow and become normally shootable.

## 5. ROM eligibility table

Primary ROM eligibility data is in `min_spikers` and `max_spikers` at
`9607_2b` and `9607_2f`.

| Region | Displayed level range | Internal/ROM range | Min | Max/presence rule | Classification |
|---|---:|---:|---:|---:|---|
| No Spikers | 1-3 | `$01-$03` | 0 | 0 | ROM MATCHES MAME |
| Spiker tier 1 | 4-16 | `$04-$10` | 1 or 2 by range | 2-4 varying | ROM MATCHES MAME |
| Dormant tier | 17-19 | `$11-$13` | 0 | 0 | ROM MATCHES MAME |
| Active tier | 20-32 | `$14-$20` | 1-32 range | 1-2 typical, max values vary | ROM MATCHES MAME |
| Dormant tier | 33-42 | `$21-$2a` | 0, except table gaps | 0 through the malformed/decoding boundary | ROM MATCHES MAME |
| Return | 43+ | `$2b+` | 0 at 43, 1 above | 1 | ROM MATCHES MAME |

The ROM-level index is `lev = curlevel + 1`, and cycle-local parameter lookup
uses `((lev-1)&15)+1`.

The source comment states the malformed `$35/$27` entry is conjectural and
that the table as written does not obtain Spikers until Level 43. That
explanation reconciles the 42-to-43 boundary.

## 6. ROM/MAME boundary reconciliation

| Boundary | Result | Basis |
|---|---|---|
| 1→4 | ROM MATCHES MAME | ROM minimum changes from 0 to 1 |
| 16→17 | ROM MATCHES MAME | Both min and max become 0 |
| 19→20 | ROM MATCHES MAME | Minimum and maximum become eligible |
| 32→33 | ROM MATCHES MAME | ROM max/min drops out for 33-34/33-42 |
| 42→43 | ROM MATCHES MAME | `$2b-$63` max Spiker range begins at 43 |

No stopping conflict remains for the requested Levels 1-43 regions.

## 7. Complete Spiker raw-speed inventory

From `9607_5f`, `9451`, `9455`, and `9459`:

| ROM effective level | Raw | Active/dormant |
|---|---:|---|
| `$01-$14` | `$00` | Active Levels 1-20 depending on eligibility; overlapping `$15-$20` override applies to 15-20 |
| `$15-$20` | `$D0` | Active for eligible Levels 15-20 |
| `$21-$30` | `$D8` | Active for eligible Levels 21-32 |
| `$31-$63` | `$D0` | Active for eligible levels 49-99; dormant through 33-42 |

A raw value in an ineligible level is dormant and cannot establish active
movement. Therefore the raw `$00` used only by Levels 1-14 is not evidence
for ineligible Levels 17-19, and it is not the Level 20 raw value.

## 8. Active versus dormant classification

- Levels 1-3: dormant by eligibility
- Levels 4-16: active
- Levels 17-19: dormant
- Levels 20-32: active
- Levels 33-42: dormant
- Level 43+: active where the ROM max/min rule admits it

## 9. Exact ROM speed-consumer trace

At level setup:

1. The parameter loader walks the `9607` range chunks.
2. The loader places the matching Spiker raw speed into
   `spd_spiker_lsb`.
3. `crack_speed($spd_spiker_lsb)` returns fixed-point MSB/LSB data.
4. The caller stores the returned low/high pair in `spd_spiker_lsb` and
   `spd_spiker_msb`.
5. It also stores a hit tolerance in `$0154`.

During enemy P-code execution:

1. `move_enemies` runs the P-code in `enm_move_pc`.
2. The Spiker initial P-code begins with action `$0c`.
3. `eact_0c` reads the enemy type in `$0283,x & $07`.
4. Spiker type index `3` selects the third entry after
   `spd_flipper_lsb` in the contiguous ROM speed array.
5. The low/high bytes are added to `enemy_along_lsb` and `enemy_along`.
6. The P-code then executes Spiker growth/reversal/terminal action `$0e`.

This trace establishes that the Spiker does not read raw `$D0` without
conversion, and it also does not move solely as a host interpretation of the
source byte. Its effective displacement comes from the cracked signed 16-bit
fixed-point value.

## 10. `$00` semantic meaning

For eligible Levels 4-14, raw `$00` is **an active table input**, not a
dormant marker. `crack_speed($00)` produces the ROM negative fixed-point
pair `$F800`, meaning signed 8.8 `-8.0`; ascent toward lower along coordinates
is positive progress. It is not the Level 20 raw value.

For eligible Level 20, `$00` is absent from the selected range after the
`$15-$20` `$D0` override is considered. Dormant raw `$00` data at 17-19 must
not be reused.

## 11. Effective ROM movement arithmetic

The ROM's `enemy_along` is signed 8.8. The established conversion in this
disassembly yields:

| Raw | Cracked pair | High-byte magnitude | Per active pass |
|---|---|---|---|
| `$00` | `$F800` | -8.0 signed | 8.0 climb progress |
| `$D0` | `$FE80` | -1.5 signed | 1.5 climb progress |
| `$D8` | `$FED0` | -1.25 signed | 1.25 climb progress |
| `$C0` projectile | `$FE00` | -2.0 signed | 2.0 rimward progress |

The 16-bit pair decreases `enemy_along` during ascent, so negative fixed-point
values represent positive rimward/Spiker movement.

## 12. Levels 4-16 active matrix

The ROM active family is shared, while C# uses project translations/calibrations:

| Level | ROM eligibility | ROM Spiker raw | ROM effective motion | C# effective production seam |
|---|---|---|---|---|
| 4-14 | Eligible | `$00` for table range | 8.0 fixed-point climb progress | Generic/random formula or level-specific policies |
| 15 | Eligible | `$D0` | 1.5 climb progress | Production candidate uses level policy outside raw zero |
| 16 | Eligible | `$D0` | 1.5 climb progress | Level 16 shared policy |

The project does not claim that ROM's 8.0 is an exact C# host speed; existing
C# accepted/calibrated behavior remains frozen unless a demonstrated bug is
authorized. The task establishes that the active-level family always uses
positive motion rather than interpreting `$00` as a zero host speed.

## 13. Levels 17-19 dormant matrix

| Level | Eligible | Raw in table | C# retained state |
|---|---|---|---|
| 17 | No | `$00` in lower range/dormant | Maximum Spikers 0; no actor |
| 18 | No | `$00`/dormant | Maximum Spikers 0 |
| 19 | No | `$00`/dormant | Maximum Spikers 0 |

The Level 17 correction correctly separated zero/dormant Spike and Spiker
eligibility from a parameter payload. It did not establish that raw `$00`
means zero active movement. The later Level 20 implementation erroneously
promoted the dormant/incorrect host mapping of `$00` into active Level 20
configuration.

## 14. Level 20 active trace

Level 20 resolves:

- Effective ROM level `$14`
- Spiker minimum 1
- Spiker maximum 2
- Raw Spiker speed `$D0`
- Cracked fixed-point speed `$FE80`
- Movement pass: `enemy_along -= 1.5`
- Growth P-code: update Spike lane
- Reverse: subtract negative speed? In the reverse branch, the accumulated
  fixed-point state moves back/deeper
- Terminal conversion: when pending originals are exhausted, convert to the
  existing flipper-holding Tanker path

## 15. Level 20 effective movement

**ROM-BACKED movement:** 1.5 signed 8.8 along units per active P-code pass.

**PROJECT TRANSLATION recommendation:** 1.5 C# depth units per equivalent
active update, but only after the generic semantic resolver is implemented.
It is a direct ROM-derived magnitude for the active Level 20 row, not an
arbitrary visual tuning value.

## 16. Comparison to earlier active levels

Level 20 uses the repeated 16-level parameter table and the shared P-code
engine. It is not a special Level 20 actor or algorithm. Its active path
matches the existing active `$D0` 15-20 policy; the later 21-30 row changes
to `$D8`, and 31+ to `$D0`.

Accepted C# calibrations for Levels 7 and 9 remain separate project decisions;
they must not be rewritten by this readonly finding.

## 17. Current C# `Spiker` state machine

`Spiker.cs` supports:

- `Initializing` -> `Building`
- Building climb by `Speed`
- Spike creation/growth
- Growth threshold -> `Retreating`
- Retreat at `Speed * 0.90`
- `ReturnedToReserve`
- pending-supply restart to Building
- ordinary player-shot hit test

The constructor accepts zero safely, and no internal invariant enforces
positive active Spiker speed.

## 18. Zero-speed candidate change

Level 20's `MediumSpikerSpeed = 0f` is a direct candidate change that masks
missing ROM resolution. It is mechanically valid only as tolerance for a
dormant/unreachable Spiker configuration. It must not be treated as a valid
active-level actor speed. The future generic resolver should reject or isolate
zero effective speed whenever eligibility is true.

## 19. Current C# speed-selection matrix

| Level/range | Eligible | C# selection seam | Effective speed |
|---|---|---|---|
| 4-6 | ROM yes | Generic formula/random in `TempestGame` | Formula-derived accepted candidate; not ROM D0 |
| 7 | Yes | Level 7 override or Tanker development speed | Calibrated/project path |
| 8 | Yes | Generic formula/random | Formula-derived |
| 9 | Yes | Level 9 override or 2.0 | Project calibration |
| 11-16 | Yes | Level 11-16 wave policies/generic special cases | Existing project values |
| 17-19 | No | Dormant constants/policies | No actor |
| 20 | Yes | `Level20WaveSelection.MediumSpikerSpeed` | Incorrect 0.0 |

## 20. Accepted prior Spiker evidence

Existing reports/tests establish manual/accepted production activity for
earlier levels but do not establish a source-backed universal numeric host
speed. The relevant project invariant is that active Spikers climb/grow,
retreat, fire, convert, and are destroyed by ordinary shots.

## 21. Projectile relative-speed analysis

The ROM active Level 20 pair is:

```text
effective projectile progress = 2.0
effective Spiker progress = 1.5
```

Thus the projectile remains ahead. The existing C# enemy shot speed is
`3.0`, while the future Spiker 1.5 path preserves projectile-leads-Spiker.

## 22. Ordinary player-shot destroyability trace

`Shot.Height` starts at the player/rim and decreases toward 0/deep web.
`Spiker.IsHitBy` requires `shot.EdgeIndex == spiker.EdgeIndex` and
`shot.Height < spiker.Height`.

When `Spiker.Height == 0`, a shot in the lane sees `shot.Height < 0` only
after the shot is already beyond the Spiker/deep coordinate. The normal
intersection test therefore misses the stationary actor. Once the Spiker
grows to positive height, normal shots can cross below its current height
and destroy it. Spike collision is ordered separately but does not provide
the independent Spiker hit root cause.

## 23. Destroyability root-cause classification

## DESTROYABILITY IS CONSEQUENCE OF ZERO-MOVEMENT BUG

The existing ordinary collision method can destroy a positive-height active
Spiker. No independent collision exclusion or geometry requirement was found
for this defect. Zero effective movement leaves the Spiker at the deep endpoint
and prevents normal shot intersection.

## 24. Completion deadlock trace

At current Level 20:

1. The original Spiker remains unresolved.
2. `Height == 0` and `Speed == 0`.
3. Ordinary shots cannot satisfy `shot.Height < 0` as a positive Spiker hit.
4. Super Zapper can still use the shared zap path.
5. `RemainingEnemies` and active-ledger identity remain unresolved.
6. There is no movement-driven terminal/retreat lifecycle.
7. Completion stays blocked rather than correctly converting or clearing.

This is an infinite state until movement is restored or the user consumes
the Zapper. It must not be resolved by weakening completion accounting.

## 25. Super Zapper result

Neal's manual result is consistent with the existing shared `TryZap` path:
Super Zapper can destroy/resolve Spiker identity. This does not establish that
normal collision is correct and is not evidence for a Zapper or completion
waiver.

## 26. Level 17 historical-fix audit

- Eligibility fix: **correct**
- Dormant/zero parameter cleanup: **correct for no-actor levels**
- Documentation gap: prior active/dormant $00 semantics were not clearly
  separated
- Active-speed semantic gap: remains

The Level 17 fix established that `$00` can be a dormant Spiker-height
parameter. It did not prove that `$00` means zero Spiker movement. The
Level 20 implementation then conflated this with the raw Level 20 table.

## 27. Generic speed-semantic recommendation

Create one active-Spiker speed resolver driven by ROM effective level and
eligibility. For Level 20, it should resolve the `$15-$20` raw `$D0` row to
`1.5` effective C# movement. Keep ineligible levels actor-free and do not
consult raw speed bytes for dormant levels.

Preserve accepted Levels 4-16 and Level 7/9 project calibrations unless their
own evidence establishes a shared defect. Diagnostic overrides remain
development-only.

## 28. Invariant/test design

Permanent tests should cover:

- eligibility: 1-3, 17-19, 33-42 inactive; 4-16 and 20-32 active; 43 boundary
- active movement `> 0`
- dormant raw speed irrelevant/no actor
- Level 20 effective movement `1.5` or an explicit named ROM-translation
  constant
- projectile `3.0 > 1.5`
- ordinary positive-height Spiker is destroyed without Zapper
- only-remaining-Spiker wave resolves normally
- no stationary Level 20 Spiker deadlock
- Level 7/9 and accepted 11-16 regression outputs remain frozen

## 29. Bounded implementation recommendation

1. Add an eligibility-gated generic active-Spiker resolver.
2. Translate Level 20 via the ROM `$D0` row to a positive 1.5 effective step.
3. Remove `MediumSpikerSpeed = 0f` or reclassify it as unreachable/dormant.
4. Add Level 20 player-shot and completion tests.
5. Add projectile relation tests.
6. Preserve earlier speed calibrations.
7. Update the behavior spec and development notes after manual acceptance.

No source change is made by this investigation.

## 30. Evidence classifications

- **ROM-BACKED:** eligibility ranges, table ranges, P-code movement, fixed-point
  crack and action flow
- **MAME-OBSERVED:** Level 20 and cross-boundary Spiker presence/movement
- **PROJECT TRANSLATION:** C# 1.5 host-unit mapping from ROM `$D0`
- **EXISTING ACCEPTED PROJECT BEHAVIOR:** prior Level 7/9/11-16 policies
- **DEVELOPMENT-ONLY:** synthetic test and candidate diagnostics
- **UNRESOLVED:** exact post-Level-43 behavior beyond established eligibility
  boundaries is left to ROM evidence

## 31. Remaining uncertainties

- Exact C# equivalent cadence for ROM P-code state passes is existing
  architecture-specific and should be part of implementation mechanics.
- Easy/hard difficulty variants for Level 20 remain outside medium/default scope.
- Per-level post-43 speed/eligibility details need no implementation under this
  bounded task.

## 32. Readiness result

## READY FOR BOUNDED GENERIC SPIKER CORRECTION

## 33. Exact blockers

None for eligibility/speed/destroyability classification. The remaining
implementation is explicitly bounded to a generic active-Spiker positive-speed
resolver and regression coverage.

## 34. Files/resources inspected

- `AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Gameplay/EnemyBullet.cs`
- `src/Tempest.Game/Gameplay/Shot.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/Level17WaveSelection.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level7SpikerProjectileRelativeSpeedDiagnosticTests.cs`
- `tests/Tempest.Game.Tests/Level9SpikerProjectileRelativeSpeedTests.cs`
- `Reference/arcade/Tempest Rom Source code.md`

## 35. Commands/calculations run

Read-only Git state commands:

```text
git branch --show-current
git rev-parse HEAD
git status --short --branch
git remote -v
```

No build, test, game launch, recording, or ROM-content command was run.

Key ROM calculations:

```text
effective Level 20 = 20
selected Spiker table range = 15-20
selected raw Spiker speed = D0
cracked pair = FE80
signed 8.8 movement = -1.5
rimward climb magnitude = 1.5
enemy shot raw C0 = FE00 = -2.0
rimward shot magnitude = 2.0
2.0 > 1.5
```

## 36. Production changed

No.

## 37. Tests changed

No.

## 38. Docs changed

No production/durable documentation was changed. This paired report and the
required prompt are the only AI-Log artifacts created.

## 39. Stage/commit/push

None.

## 40. Level 21+ implementation

None.

## 41. Recommended next step

Authorize a separate bounded generic Spiker correction that resolves active
ROM speed, preserves the accepted prior-level paths, removes the active
Level 20 zero mapping, and adds only the minimum eligibility, movement,
destroyability, projectile-relative-speed, and completion regression tests.
