# Fresh Level 24 ROM/Configuration Investigation

Date: 2026-11-30

## 1. Disposition

**READY FOR BOUNDED LEVEL 24 IMPLEMENTATION**

No implementation blocker was found. Level 24's active ROM rows establish its
configuration, including ordinary selection constraints, fixed `$01` Tanker
cargo, and the required actor parameters. The accepted actor, identity,
presentation, Egg, progression, and deterministic-simulation architecture can
support it primarily through a new level configuration and selection data.

Enemy Composition Verification is **PARTIALLY VERIFIED - NON-BLOCKING**:
eligibility, core accounting, bounds, cargo, and selector semantics are
established. Exact whole-wave outcomes are variable, and the C# Fuseball actor
does not consume the Level 24 raw movement flag/probability directly; their
observable equivalence is not established here and no new behavior is inferred.

**LEVEL 24 WORKFLOW CONVERGING**

## 2. Scope and starting state

- Branch `master`, HEAD `503c4eadb8bb9ad36afaed90cdae1c6c039f98b2`,
  upstream `origin/master`.
- No staged or tracked worktree changes were present.
- Unrelated untracked `Reference/arcade/MBUCOD.V05.txt` was left untouched and
  was not opened or used.
- Only this report and its paired prompt were created. Production source,
  tests, recordings, profiles, durable documentation, ROMs, and protected
  material were not changed.
- No tests/builds were run because this was a read-only investigation. The
  interactive game was not launched. Manual gameplay acceptance remains
  necessary after any future implementation.

Evidence uses the project-local
[Atari ROM disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
its active parameter-table consumer, and current accepted architecture.
Level 23 is not used as a source for Level 24 values.

## 3. Displayed/internal/effective identity

**ROM-BACKED**

| Identity | Level 24 value |
|---|---:|
| Displayed level | 24 decimal |
| Progression index | 23 decimal |
| `curlevel` before parameter setup | `$17` |
| Effective parameter level after setup increments it | `$18` (24 decimal) |

The setup copies `curlevel`, increments the effective table index, and uses it
for the parameter lookups. The mapping is independently derived from the
[ROM setup and table loader](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2550).
The values below are base medium/default settings unless explicitly noted;
shared difficulty adjustments remain the accepted existing behavior.

## 4. Canonical tube, presentation owner, and palette

**ROM-BACKED / PROJECT ARCHITECTURE**

- `((24 - 1) & 15) = 7`: Level 24 maps to canonical **shape row 7** (one-based
  Shape 8), Board index 7.
- The first-cycle owner is displayed **Level 8**. Shape 8 is open. The
  canonical geometry/definition and its established presentation transform,
  model-frame mapping, projection, calibration, placement, and local offsets
  must be reused. No Level-24-specific tube calibration or compensation is
  appropriate.
- Palette/cycle index is **1**, the second 16-level palette cycle. Palette/HUD
  role colors remain independent of shape and geometry.
- The current `ResolveShapeRow` guard ends at 23 because Level 24 is not yet
  supported. A future implementation must extend that supported-level bound;
  the modulo-16 mapping then resolves Level 24 to row 7. Existing metadata and
  calibration dispatch route repeated levels through the first displayed
  owner of the canonical row.
- The generic production presentation test discovers repeated pairs from
  `LevelProgression.GetLastProductionLevel()`. After Level 24 is added and the
  shape-map bound is extended, it will enroll **Level 8 / Level 24** and compare
  row, metadata, calibration, model points, and captured production renderer
  output. No architectural conflict was found.

The mapping and palette rules are in
[RomPresentationMetadata.cs](../../src/Tempest.Game/Levels/RomPresentationMetadata.cs#L50);
the owner configuration is
[LevelConfiguration.Level8Production](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L481);
calibration resolves repeated rows through their first-cycle owner in
[AtariPresentationCalibration.cs](../../src/Tempest.Game/Rendering/AtariPresentationCalibration.cs#L31).
The dynamic renderer-equivalence safeguard is
[RepeatedProductionShapePairs](../../tests/Tempest.Game.Tests/Level19ProductionTests.cs#L13)
and
[RepeatedCanonicalShapesProduceEquivalentProductionPresentation](../../tests/Tempest.Game.Tests/Level19ProductionTests.cs#L180).

## 5. Enemy Composition Verification

### ROM indices, active rows, and accounting

Effective level `$18` is independently applied to the active rows for ordinary
`wave_enemies`, `max_enm`, all five species' minimum/maximum counts, Tanker
cargo, starting Spike height, movement values, and firing parameters. The row
definitions and active table pointers are at the
[ROM parameter tables](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L2699).
The selector and its active-count/cargo accounting are at
[the enemy-selection consumer](../../Reference/arcade/Tempest%20Rom%20Source%20code.md#L3335).

- **Ordinary original supply: 27** (`$1B`). The `$11-$1A` `wave_enemies` row
  starts at `$14` and increments by one per effective level; at `$18` it is
  `$1B`. Setup copies this value to pending ordinary enemies.
- **Physical enemy-record envelope: 7.** `max_enm` is `$06`; the selector and
  record loops address indices zero through six (`max_enm + 1`).
- Ordinary supply, active actor counts, Egg/reserve state, Tanker cargo
  identities, and Spike/lane state remain separate. The starting Spikes are
  written to all 16 lane records and are not ordinary enemies or extra
  `enemy_along` records.

Confidence: **HIGH** for supply, physical envelope, and their distinction.

### Eligibility and species min/max semantics

The active selector computes availability from per-species maxima and live
counts, caps availability by remaining record capacity, and first attempts
available unmet minima. Minima are not final whole-wave totals. After minima,
the remaining selection path scans types with both nonzero minimum and
availability; a positive maximum by itself does not make ordinary Flippers
selectable. Tanker cargo contributes to its type's availability accounting.

| Species | Eligibility | ROM minimum | ROM maximum | Effective Level 24 meaning |
|---|---|---:|---:|---|
| Flipper | Ordinary Flipper selection **excluded**; remains eligible as Tanker cargo. | 0 — HIGH | 5 — HIGH | The zero-minimum branch excludes ordinary Flippers in both the one-type and random-scan paths; max is not proof of ordinary eligibility. |
| Tanker | Eligible. | 1 — HIGH | 1 — HIGH | One required active Tanker; no ordinary selection above its cap. |
| Spiker | Eligible. | 1 — HIGH | 2 — HIGH | One required; another may be admitted while available. |
| Pulsar | Eligible. | 2 — HIGH | 2 — HIGH | Two required; no ordinary selection above the cap. |
| Fuseball (ROM Fuzzball) | Eligible. | 1 — HIGH | 1 — HIGH | One required; no ordinary selection above the cap. |

Minimum/maximum consumer semantics and eligibility confidence are **HIGH** for
each species. The Level 24 ROM inputs are:

- Flippers: `min=0` for `$05-$63`; `max=5` for `$1A-$63`.
- Tankers: `min=1` for `$11-$20`; `max=1` for `$1B-$20`.
- Spikers: `min=1` for `$14-$20`; `max=2` for `$14-$19`.
- Pulsars: `min=2` and `max=2` for the applicable `$11-$20` rows.
- Fuseballs: `min=1` and `max=1` for `$16-$19`.

The ROM's single-type path also checks the minimum before creating a species;
the post-minimum scan explicitly skips a zero minimum. Therefore Flipper
`max=5` does not permit ordinary Flipper admission here. This does not disable
Flipper cargo.

### Tanker cargo, identity sources, and randomness

`tanker_load[0]` and `[1]` are initialized to `$01`; both active Level 24 table
rows for `tanker_load[2]` and `[3]` also resolve to `$01` (`$01-$20` ranges).
Thus the cargo vector is **`[$01,$01,$01,$01]`**. Established semantics resolve
`$01` as a homogeneous pair of Flippers. Tanker load selection uses POKEY1
randomness among the four entries, but every entry is identical, so the
resulting cargo group is fixed. Level 24 does not select `$02` (Pulsars) or
`$03` (Fuseballs); no new cargo-type representation is needed.

Ordinary originals come from the 27-identity supply and species selector.
Tanker cargo identities are cargo-owned and do not consume ordinary supply.
Released cargo, Eggs/reserve, and accepted reconstruction/conversion
identities remain separate under the existing ledger and lifecycle. No new
Level 24 identity source is established.

After unmet minima, the selector's Spiker/Tanker choice depends on the shortest
Spike height and the shared comparison threshold; its remaining scan starts
at a POKEY2-derived type and cycles through eligible types. POKEY2 therefore
affects admission order/identity. POKEY1 also selects the initial pending
lane; for Tanker cargo it selects only among identical groups. C# seeded
recording/playback remains deterministic under the existing architecture;
fresh-run ROM selection is variable. Exhaustive wave enumeration or claims
about exact whole-wave totals are not warranted.

**Composition classification: MIXED FIXED/VARIABLE COMPOSITION.** Required
active minima are fixed constraints. Further admissions and their order depend
on live availability, Spike state, and random scan start. This is not a fixed
final species tuple.

### C# representability, confidence, and unresolved items

- The existing Level 23 production architecture already represents the same
  actor set, Flipper cargo, ordinary Flipper exclusion seam, record-capacity
  accounting, Eggs, ledger identities, conversions, and deterministic
  selection/playback. Level 24 needs its own ROM-derived configuration and
  selection values; no actor lifecycle redesign is indicated.
- C# equivalence is **HIGH** for ordinary/cargo identity separation, the
  selected `$01` cargo group, the required species constraints, and the
  physical limit. C# equivalence is **MEDIUM** for exact random weighting and
  complete-wave outcomes; the ROM control flow is established, but no static
  final tuple is asserted.
- Fuseball movement flag/probability are ROM-backed fields (`$40` / `$C0`).
  Existing C# production Fuseballs are represented, but the actor does not
  consume these raw fields directly and their exact observable mapping is not
  established by this investigation. This is **PARTIAL — NON-BLOCKING**:
  reuse accepted behavior; do not invent a new strategy from the differing
  byte.

**Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING**

## 6. Level 24 actor and level-specific configuration

These are Level 24 table selections, not a reconstruction of accepted actor
fundamentals.

| Actor/configuration | Level 24 ROM value | Accepted architecture / confidence |
|---|---|---|
| Ordinary Flipper | `min=0`, `max=5`; movement selector byte `$19`. | Ordinary Flippers are not selectable, as established by consumer flow. `$19` selects the already represented Level 8 constant-flip route; stop at that existing semantic strategy. Cargo Flippers remain a separate identity source. |
| Flipper/Tanker speed | Raw `$9A` from row `08 $11 $19 $AF $FD`; signed `crack_speed` result `$FC.D0`, magnitude **3.1875**. | Existing shared Flipper/Tanker speed mapping is reusable; host speed is a project translation. |
| Tanker | Eligible 1-1; cargo group `$01` (two Flippers). | Existing Tanker and cargo accounting represent it. |
| Spiker | Eligible 1-2; raw speed `$D0`, decoded signed `$FE.80`, magnitude **1.5**. | Existing shared Spiker translation; no distinct movement lifecycle. |
| Pulsar | Eligible 2-2; threshold `$A0`; pulse beat `$04`; flip rate `$28`; medium/default firing disabled (`$00`). | Existing Pulsar parameter seam and shared movement mapping; no new strategy or lifecycle. ROM common speed is `$FE.A0` (magnitude 1.375); host motion remains the accepted project translation. |
| Fuseball | Eligible 1-1; movement flag `$40`; movement probability `$C0`; common ROM speed is twice the Flipper speed. | Actor and identity are represented. Raw flag/probability equivalence remains partial and is not promoted to new behavior. |

The `$9A` Flipper/Tanker speed is obtained directly from the effective `$18`
lookup: `$18` lies within the inclusive `$11-$19` linear row, so
`$AF + 7 * $FD = $9A`. The adjacent `$1A-$20` row is not active for Level 24.
This confirms the ROM row's inclusive-range/linear-step interpretation for
Level 24 only; it does not reopen or alter the frozen Level 22 discrepancy.

The Flipper movement row uses opcode `$06`, which indexes the effective level's
position within its 16-level block; Level 24 resolves to `$19`. `$19` is an
already represented semantic route, so no p-code trace is needed.
The Fuseball movement flag row uses its existing alternating selection opcode;
effective `$18` selects `$40`. The movement probability row resolves to `$C0`.
These raw Fuseball values do not establish another behavioral class.

### Firing

- Medium/default shot holdoff raw `$14`; the existing C# tick translation is
  20 ticks.
- Enemy-shot maximum raw field `$02`; the accepted last-slot convention
  represents three active slots.
- Enemy-shot speed raw `$C0`; existing host translation is +3 depth units per
  tick.
- Medium/default Pulsar fire field is `$00`; the ROM table enables it at
  effective `$3C` and above, while the shared hard-difficulty initializer may
  OR `$40`.
- Other species retain the accepted shared firing policy.

Confidence is **HIGH** for the selected ROM fields and **MEDIUM** for existing
host translations and unenumerated random firing order.

## 7. Eggs and starting hazards

No Level-24-specific Egg/admission row or distinct rule was found. Reuse the
accepted shared configuration: four initial active Eggs, maximum four active,
maximum two approaching, 50-tick reserve-release and hatch-selection
intervals, lanes 0-15, and direction sequence `+1,-1`. These are existing
project/architecture values, not newly claimed ROM measurements.

`wave_spikeht` cycle position 8 (zero-based index 7) selects raw **`$C8`**.
The ROM setup writes the starting value to all 16 lanes. The existing C#
PROJECT TRANSLATION gives
`(0xF0 - 0xC8) * Level.Depth / 224 = 40 * 400 / 224`, approximately
**71.42857** host units. This matches the established Level 8 cycle-position
translation. Confidence is **HIGH** for the raw payload and the existing
conversion formula, not for literal ROM/host spatial equivalence. Spikes are
hazard/lane state and do not add enemy records.

## 8. Natural progression, direct startup, and terminal boundary

Current production ends at Level 23; the direct-start lookup follows the same
production chain, and a request beyond the terminal returns unsupported.
For a future bounded Level 24 implementation, required campaign scope is:

- natural `Level 23 -> ExitZoom -> Level 24 Approach -> Level 24 Playing`;
- accepted direct startup through existing CLI forms;
- Level 24 terminal for that implementation milestone;
- Level 25 and later unsupported;
- Levels 1-23 frozen;
- existing deterministic recording/playback and configuration identity retained.

No transition, recording-format, or actor-fundamental redesign is indicated.
The present support boundary and progression chain are in
[LevelProgression.cs](../../src/Tempest.Game/Levels/LevelProgression.cs#L6)
and
[LevelConfiguration.Level23Production](../../src/Tempest.Game/Levels/LevelConfiguration.cs#L957).

## 9. Confidence and implementation-readiness classifications

- **BLOCKING:** None.
- **PARTIAL — NON-BLOCKING:** Fuseball raw movement flag/probability
  equivalence; exact random weighting and whole-wave totals; project host-speed
  and presentation translations still require later manual acceptance.
- **NO LONGER RELEVANT:** `$02`/`$03` cargo extensions, independent Level 24
  tube calibration, and re-investigating accepted actor, collision, death,
  ledger, Egg, completion, or transition fundamentals.

Manual gameplay acceptance has not occurred and remains required after any
future implementation. No follow-up investigation is required before bounded
implementation; preserve the Fuseball uncertainty rather than spawning one.

## 10. Workflow convergence assessment

- **Implementation blockers found:** None.
- **Accepted actor fundamentals reused:** Yes; none were re-investigated.
- **Enemy Composition Verification completed:** Yes — **PARTIALLY VERIFIED -
  NON-BLOCKING**; required eligibility, minima/maxima semantics, supply,
  physical envelope, identity separation, and selector controls are established.
- **Tanker cargo resolved through established semantics:** Yes; `$01` is a
  homogeneous pair of Flippers.
- **Repeated-shape presentation resolved automatically:** Yes, after Level 24
  joins the supported progression and the intentional 23-level shape-map guard
  is extended; the existing dynamic test will include Level 8/24.
- **ROM tracing remained configuration-focused:** Yes; active Level 24 rows
  and the selector/cargo consumer only.
- **Another investigation actually required:** No.
- **Manual acceptance:** Still required after implementation; not performed.

**READY FOR BOUNDED LEVEL 24 IMPLEMENTATION**

**LEVEL 24 WORKFLOW CONVERGING**
